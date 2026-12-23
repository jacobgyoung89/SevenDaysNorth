using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenDaysNorth
{
    // Objects describe their verb. Immediate actions can return a message, timed ones
    // delegate to the player's action clock and return null.
    public interface IInspectable
    {
        FieldVerb Verb { get; }
        string Prompt { get; }
        string Inspect();
    }

    public sealed class Focus : MonoBehaviour
    {
        public Camera eyes;
        Backpack trip;
        readonly RaycastHit[] near=new RaycastHit[24];
        readonly RaycastHit[] sight=new RaycastHit[24];
        string prompt, message, prefix, pickupPrompt;
        GUIStyle label;
        float until;
        Key key;
        Collider focused;
        bool fill,waitForRelease;
        Trailhead settings;
        public bool ShowDot=>trip && !trip.Blocked && !trip.Framing && !trip.Sleeping && !trip.ChangingSeat;
        float Range => trip?trip.Settings.interactionDistance:3.5f;

        void Start()
        {
            settings=GetComponentInParent<Trailhead>();
            trip=GetComponent<Backpack>();
            key=trip?trip.Keys.interact:Key.E;
            prefix=key+" — ";
            pickupPrompt="Oat bar\n"+prefix+"Pick up";
        }

        // The controller can intercept a downward ray a few cm from the eyes.
        // NonAlloc hits are unordered. Keep the nearest non-player hit, including scenery.
        Collider FirstWorldHit(Vector3 eye,Vector3 direction,float length)
        {
            int count=Physics.RaycastNonAlloc(eye,direction,sight,length,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
            if(count==sight.Length) return null; // Unknown ordering on overflow, fail closed.
            Collider first=null;
            float nearest=float.PositiveInfinity;
            for(int i=0;i<count;i++)
            {
                var hit=sight[i];
                if(hit.collider.isTrigger && !hit.collider.TryGetComponent<IInspectable>(out _)) continue;
                if(hit.distance>=nearest || hit.collider.transform.IsChildOf(transform)) continue;
                nearest=hit.distance;
                first=hit.collider;
            }
            return first;
        }

        // The broad pass offers aim assistance only. A thin ray to the actual
        // collider is mandatory, so a nearby trunk cannot be selected through.
        public Collider Find(Vector3 eye,Vector3 forward)
        {
            float range=Range;
            // Match the assisted exit span only for a direct hull hit.
            if(trip && trip.Kayak && trip.Kayak.hull.enabled &&
                FirstWorldHit(eye,forward,trip.Kayak.landingReach+1.5f)==trip.Kayak.hull)
                return trip.Kayak.hull;
            // Standing eye height shouldn't consume a low item's walking radius.
            const float maxDrop=1.7f;
            float length=trip?Mathf.Sqrt(range*range+maxDrop*maxDrop):range;
            int count=Physics.SphereCastNonAlloc(eye,trip?.16f:.04f,forward,near,length,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
            Collider best=null;
            float bestScore=float.PositiveInfinity;
            for(int i=0;i<count;i++)
            {
                var candidate=near[i].collider;
                if(!candidate.TryGetComponent<IInspectable>(out var action) || candidate.isTrigger && !(action is Spoor || action is StoryCache)) continue;
                if(action is TouringKayak && FirstWorldHit(eye,forward,length)!=candidate)continue;
                var bounds=candidate.bounds;
                Vector3 delta=bounds.center-eye;
                bool camp=action is CampPoint || action is TouringKayak;
                if(camp) delta=candidate.ClosestPoint(eye)-eye;
                float along=Vector3.Dot(delta,forward);
                if(along<=0) continue;
                Vector3 aim=eye+forward*along;
                Vector3 target=candidate.ClosestPoint(aim);
                if(camp && candidate.Raycast(new Ray(eye,forward),out var centerHit,length))
                {
                    aim=target=centerHit.point;
                }
                float error=(target-aim).sqrMagnitude;
                bool pickup=trip && (camp || action is StoryCache || action is Spoor || action.Verb==FieldVerb.PickUp);
                float reach=pickup?delta.x*delta.x+delta.z*delta.z:(target-eye).sqrMagnitude;
                float score=error+.00025f*delta.sqrMagnitude;
                if(score>=bestScore) continue;
                if(reach>range*range || (pickup && Mathf.Abs(delta.y)>(action is Spoor?2.25f:maxDrop)))
                {
                    Reject(candidate,"outside reach");
                    continue;
                }
                if(error>.0256f || error>along*along*.04f)
                {
                    Reject(candidate,"aim closer");
                    continue;
                }
                Vector3 point=Vector3.Lerp(target,bounds.center,.03f);
                var hit=FirstWorldHit(eye,point-eye,length);
                if(hit!=candidate)
                {
                    Reject(candidate,hit?"blocked by "+hit.name:"no sight line");
                    continue;
                }
                bestScore=score;
                best=candidate;
            }
            return best;
        }

        public bool ClearTo(Vector3 position)
        {
            var delta=position-eyes.transform.position;
            return delta.sqrMagnitude>.001f && !FirstWorldHit(eyes.transform.position,delta.normalized,delta.magnitude);
        }

        public bool CanReach(Collider item) => item && item.enabled && item.gameObject.activeInHierarchy &&
            Find(eyes.transform.position,eyes.transform.forward)==item;

        void Reject(Collider candidate,string why)
        {
            if(!debug || observed) return;
            observed=candidate;
            reason="no - "+why;
        }

        IInspectable pending;
        float downAt;

        bool Route(IInspectable target,Collider hit,Keyboard keyboard,ref bool pressed)
        {
            if(target==null || !trip) { pending=null; return false; }
            if(pending!=target) pending=null;
            if(keyboard==null) return false;
            var control=keyboard[key];
            if(control.wasPressedThisFrame)
            {
                pending=target;
                downAt=Time.unscaledTime;
                pressed=false;
            }
            if(keyboard[trip.Keys.cycle].wasPressedThisFrame ||
                (pending!=null && control.isPressed && Time.unscaledTime-downAt>=.32f))
            {
                pending=null;
                prompt=null;
                trip.ShowActions(target,hit);
                return true;
            }
            if(pending!=null && control.wasReleasedThisFrame)
            {
                pending=null;
                pressed=true;
            }
            return false;
        }

        void LateUpdate()
        {
            bool blocked=trip && (trip.Carrying || trip.Afloat || trip.ChangingSeat || trip.Blocked || trip.Action.Busy || trip.Framing);
            bool locked=Cursor.lockState==CursorLockMode.Locked;
            bool available=eyes && eyes.isActiveAndEnabled && locked && !blocked;
            var keyboard=Keyboard.current;
            var mouse=Mouse.current;
            var scan=available && !(trip && (trip.CanFill || trip.ContextOnly));
            if(Debug.isDebugBuild && keyboard!=null && keyboard.f3Key.wasPressedThisFrame) debug=!debug;
            if(debug)
            {
                reason=null;
                observed=direct=null;
                if(eyes) direct=FirstWorldHit(eyes.transform.position,eyes.transform.forward,8);
            }
            focused=scan?Find(eyes.transform.position,eyes.transform.forward):null;
            if(focused && focused.TryGetComponent<TouringKayak>(out _) && !trip.CanBoard())focused=null;
            bool full=focused && trip && focused.TryGetComponent<FieldStop>(out var stop) && stop.food &&
                trip.State.counts[(int)Gear.Food]>=trip.Kit[Gear.Food].limit;
            if(debug)
            {
                var c=focused?focused:observed?observed:direct;
                if(c && eyes)
                {
                    var d=c.bounds.center-eyes.transform.position;
                    if(c.TryGetComponent<FieldStop>(out var target) && target.food) d.y=0;
                    distance=d.magnitude;
                }
                if(!eyes || !eyes.isActiveAndEnabled) reason="no - camera inactive";
                else if(blocked) reason=trip.Blocked?"no - menu open":"no - action running";
                else if(!locked) reason="no - click Game view";
                else if(!scan) reason=trip.ContextOnly?"camp interaction":"water interaction";
                else if(full) reason="no - food pouch full";
                else if(focused) reason=null;
                else if(!observed && direct) reason=direct.TryGetComponent<IInspectable>(out _)?
                    "no - outside reach":"no - no interaction on center hit";
            }
            if(!available || (trip && trip.ConsumedFrame==Time.frameCount))
            {
                pending=null;
                prompt=trip && trip.Afloat && !trip.Blocked && !trip.Framing && locked && trip.Landing(out _)?
                    prefix+"Land kayak":null;
                fill=false;
                waitForRelease=true;
                return;
            }
            bool pressed=(keyboard!=null && keyboard[key].wasPressedThisFrame) ||
                (!waitForRelease && mouse!=null && mouse.leftButton.wasPressedThisFrame);
            if(mouse==null || !mouse.leftButton.isPressed) waitForRelease=false;
            var targetAction=trip && trip.Interior?(IInspectable)trip.Interior:focused?focused.GetComponent<IInspectable>():null;
            if(Route(targetAction,focused,keyboard,ref pressed)) return;
            if(trip && trip.ContextOnly && trip.SpecialFocus(pressed,out prompt)) { fill=false; return; }
            if(!scan)
            {
                if(!fill) prompt=prefix+trip.FillPrompt;
                fill=true;
                if(pressed) { trip.Fill(); fill=false; prompt=null; }
                return;
            }
            fill=false;
            if(!focused) { prompt=null; return; }
            var action=targetAction;
            prompt=action.Verb==FieldVerb.PickUp?(full?"Oat bar\nFood pouch full":pickupPrompt):prefix+action.Prompt;
            if(pressed && !full)
            {
                message=action.Inspect();
                until=Time.time+3.4f;
            }
        }

        bool debug;
        Collider observed, direct;
        string reason;
        float distance;

        void DrawDebug()
        {
            if(!debug) return;
            var c=focused?focused:observed?observed:direct;
            var action=c?c.GetComponent<IInspectable>():null;
            string layer=c?$"{LayerMask.LayerToName(c.gameObject.layer)} ({c.gameObject.layer})":"-";
            string detail=c?$"{c.name} / {c.GetType().Name} / {layer}":"none";
            string result=reason??(focused?"yes":"no - no interactable in aim");
            string info=$"F3  Interaction   |   {(eyes?eyes.name:"no camera")}   |   {key} / LMB\n"+
                $"Center ray: {(direct?direct.name:"none")}\nCollider: {detail}\n"+
                $"Component: {action?.GetType().Name??"none"}   |   Distance: {(c?distance.ToString("F2")+" m":"-")}   |   Range: {Range:F2} m\n"+
                $"Eligible: {result}";
            GUI.color=new Color(.03f,.08f,.06f,.94f);
            GUI.DrawTexture(new Rect(10,10,Mathf.Min(510,Screen.width-20),118),Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.Label(new Rect(20,14,Mathf.Min(490,Screen.width-40),111),info);
        }
        void OnGUI()
        {
            DrawDebug();
            if(ShowDot && settings)
            {
                float d=settings.dotSize;
                var c=settings.dotColor;c.a*=settings.dotOpacity;
                var r=new Rect((Screen.width-d)*.5f,(Screen.height-d)*.5f,d,d);
                GUI.color=new Color(0,0,0,.42f*c.a);
                GUI.DrawTexture(new Rect(r.x-1,r.y-1,d+2,d+2),Texture2D.whiteTexture,
                    ScaleMode.StretchToFill,true,0,Color.white,0,d);
                GUI.color=c;
                GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Color.white,0,d);
                GUI.color=Color.white;
            }
            if(trip && (trip.Blocked || trip.Action.Busy || trip.Framing)) return;
            string note=Time.time<until && message!=null?message:trip?trip.Hint:null;
            float center=Screen.width*.5f;
            if(prompt!=null)
            {
                if(label==null) label=new GUIStyle(GUI.skin.label) {
                    alignment=TextAnchor.MiddleCenter,fontSize=15,fontStyle=FontStyle.Bold
                };
                bool twoLines=prompt.Contains("\n");
                float width=twoLines?176:Mathf.Min(Screen.width,380);
                float height=twoLines?52:32;
                var box=new Rect(center-width/2,Screen.height*.66f,width,height);
                GUI.color=new Color(.055f,.14f,.115f,.94f);
                GUI.DrawTexture(box,Texture2D.whiteTexture);
                GUI.color=Color.white;
                label.normal.textColor=trip && trip.InvalidPreview?new Color(1,.42f,.2f):new Color(1,.96f,.84f);
                GUI.Label(box,prompt,label);
            }
            if(note!=null) GUI.Box(new Rect(center-225,Screen.height*.82f,450,30),note);
        }
    }
}
