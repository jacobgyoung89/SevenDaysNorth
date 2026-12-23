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
        string prompt, message, prefix;
        float until;
        Key key;
        Collider focused;
        bool fill,waitForRelease;
        float Range => trip?trip.Settings.interactionDistance:3.5f;

        void Start()
        {
            trip=GetComponent<Backpack>();
            key=trip?trip.Keys.interact:Key.E;
            prefix=key+"  —  ";
        }

        // The broad pass offers aim assistance only. A thin ray to the actual
        // collider is mandatory, so a nearby trunk cannot be selected through.
        public Collider Find(Vector3 eye,Vector3 forward)
        {
            float range=Range;
            int count=Physics.SphereCastNonAlloc(eye,trip?.145f:.04f,forward,near,range,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            Collider best=null;
            float bestScore=float.PositiveInfinity;
            for(int i=0;i<count;i++)
            {
                var candidate=near[i].collider;
                if(!candidate.TryGetComponent<IInspectable>(out _)) continue;
                var bounds=candidate.bounds;
                float along=Vector3.Dot(bounds.center-eye,forward);
                if(along<=0) continue;
                Vector3 aim=eye+forward*along;
                Vector3 target=candidate.ClosestPoint(aim);
                Vector3 delta=target-eye;
                float error=(target-aim).sqrMagnitude;
                if(error>.0225f || error>along*along*.027f || delta.sqrMagnitude>range*range) continue;
                float score=error+.00025f*delta.sqrMagnitude;
                if(score>=bestScore) continue;
                // Move a fraction inside the box to avoid grazing-edge precision loss.
                Vector3 point=Vector3.Lerp(target,bounds.center,.03f);
                if(!Physics.Raycast(eye,point-eye,out var hit,range,Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) || hit.collider!=candidate) continue;
                bestScore=score;
                best=candidate;
            }
            return best;
        }

        public bool CanReach(Collider item) => item && item.enabled && item.gameObject.activeInHierarchy &&
            Find(eyes.transform.position,eyes.transform.forward)==item;

        void LateUpdate()
        {
            if(Cursor.lockState!=CursorLockMode.Locked || (trip && (trip.Blocked || trip.Action.Busy)))
            {
                focused=null;
                prompt=null;
                fill=false;
                waitForRelease=true;
                return;
            }
            var mouse=Mouse.current;
            bool pressed=(Keyboard.current!=null && Keyboard.current[key].wasPressedThisFrame) ||
                (!waitForRelease && mouse!=null && mouse.leftButton.wasPressedThisFrame);
            if(mouse==null || !mouse.leftButton.isPressed) waitForRelease=false;
            if(trip && trip.CanFill)
            {
                if(!fill) prompt=prefix+trip.FillPrompt;
                fill=true;
                focused=null;
                if(pressed) { trip.Fill(); fill=false; prompt=null; }
                return;
            }
            var next=Find(eyes.transform.position,eyes.transform.forward);
            if(fill || next!=focused)
            {
                fill=false;
                focused=next;
                prompt=next?prefix+next.GetComponent<IInspectable>().Prompt:null;
            }
            if(pressed && next)
            {
                message=next.GetComponent<IInspectable>().Inspect();
                until=Time.time+3.4f;
            }
        }

        void OnGUI()
        {
            if(trip && (trip.Blocked || trip.Action.Busy)) return;
            string note=Time.time<until && message!=null?message:trip?trip.Hint:null;
            float center=Screen.width*.5f;
            if(prompt!=null)
            {
                GUI.color=new Color(1,.92f,.69f,.9f);
                GUI.DrawTexture(new Rect(center-2,Screen.height*.5f-2,4,4),Texture2D.whiteTexture);
                GUI.color=Color.white;
                GUI.Box(new Rect(center-180,Screen.height*.70f,360,28),prompt);
            }
            if(note!=null) GUI.Box(new Rect(center-225,Screen.height*.82f,450,30),note);
        }
    }
}
