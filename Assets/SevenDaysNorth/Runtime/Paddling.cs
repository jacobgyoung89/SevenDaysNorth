using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        public TouringKayak Kayak {get;private set;}
        BoatState Boat=>State.boat;
        public bool Afloat=>State!=null && Boat.aboard;
        public bool ChangingSeat=>seatTime>0;
        float seatTime,waterPitch;
        Vector3 startView;
        Quaternion startAim;
        const float Transfer=.56f;

#if UNITY_EDITOR
        public string LandingStatus=>rejection??"eligible";
        public bool TestDotModes()
        {
            Open(Panel.Pause);
            bool hidden=!focus.ShowDot;
            Open(Panel.Notes);
            hidden &= !focus.ShowDot;
            Open(Panel.Walk);
            Hands.eyeBlend=1;
            hidden &= Framing && !focus.ShowDot;
            Hands.eyeBlend=0;
            return hidden && focus.ShowDot;
        }
        public bool TestPushOff()=>Kayak.motion.PushOff(Boat);
        public void TestStroke(float power,float turn,bool hard=false)
        {
            seatTime=0;
            float distance=Kayak.Advance(Boat,1f/30,power,turn,hard);
            SeatView();TrackWater(distance);
            Hands.shaft=State.held==Gear.None?Kayak.paddle:null;
            PoseRest(1f/30);
            Animate(1f/30,0,false);
        }
#endif
        void LaunchSite()
        {
            var station=owner.Child("West bank launch");
            Kayak=Instantiate(Resources.Load<TouringKayak>("TouringKayak"),station.transform);
            Kayak.Setup(owner,this,lake);
        }

        readonly RaycastHit[] transfers=new RaycastHit[16];
        internal bool CanBoard()
        {
            if(Afloat || Carrying || ChangingSeat || Blocked || Framing || Action.Busy || Sitting || Camp.inside || preview ||
                !Kayak.hull.enabled || ProjectOnPlane(transform.position-Boat.point,up).sqrMagnitude>Kayak.landingReach*Kayak.landingReach ||
                !Kayak.motion.Clear(Boat.point,Boat.heading))return false;
            var start=hiker.eyes.transform.position;
            var span=Kayak.View-start;
            int n=Physics.RaycastNonAlloc(start,span.normalized,transfers,span.magnitude,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++)if(transfers[i].collider!=Kayak.hull && transfers[i].collider!=body)return false;
            return n<transfers.Length;
        }

        public bool BoardKayak()
        {
            if(!CanBoard() || !focus.CanReach(Kayak.hull))return false;
            var eyes=hiker.eyes.transform;
            Kayak.hull.enabled=false;
            body.enabled=false;
            startView=eyes.position;startAim=eyes.rotation;
            seatTime=Transfer;
            ExitFinder();Retrieve();Equip(Gear.None);
            Boat.aboard=true;Boat.look=0;
            waterPitch=13;
            Sprinting=false;
            ConsumedFrame=Time.frameCount;
            Report("EnterKayak");
            Say("W / S  Paddle    A / D  Turn    E  Land    P  Camera");
            return true;
        }

        // Lock a world-space foothold only after E repeats the prompt query.
        internal bool LandingActive {get;private set;}
        Vector3 shore,rayStart,rayEnd,candidate;
        readonly Vector3[] probes=new Vector3[17];
        int probeCount;
        string rejection,clearance;
        float slope,depth;
        Collider rayTarget;
        const int Solid=Physics.DefaultRaycastLayers;
        const QueryTriggerInteraction IgnoreTriggers=QueryTriggerInteraction.Ignore;

        bool RejectLanding(string why)
        {
            rejection=why;
            return false;
        }

        public bool Landing(out Vector3 point)
        {
            point=zero;
            if(!Afloat || ChangingSeat || Blocked || Framing)return false;
            var eye=hiker.eyes.transform;
            rayStart=eye.position;
            rayEnd=rayStart+eye.forward*Kayak.landingReach;
            probeCount=0;
            rayTarget=null;
            slope=depth=float.NaN;
            clearance="not checked";
            if(!Physics.Raycast(rayStart,eye.forward,out var hit,Kayak.landingDebug?12:Kayak.landingReach,Solid,IgnoreTriggers))
                return RejectLanding("No hit within reach");
            rayTarget=hit.collider;
            rayEnd=hit.point;
            if(hit.distance>Kayak.landingReach)return RejectLanding("Target outside landing reach");
            if(rayTarget!=lake.Bed(rayEnd))return RejectLanding("First hit is not terrain");
            depth=lake.Level(rayEnd)-rayEnd.y;
            slope=Angle(hit.normal,up);
            if(depth>.08f)return RejectLanding("Open water");
            if(depth<-.95f || slope>48)return RejectLanding("High or steep target");
            if(NearFalls(rayEnd))return RejectLanding("Falls exclusion");
            if(!Kayak.motion.Clear(Boat.point,Boat.heading))return RejectLanding("Hull cannot moor here");

            // Two rings, biased toward the boat so a wide aim still gives a short step.
            var inward=ProjectOnPlane(Boat.point-rayEnd,up).normalized;
            for(int i=0;i<probes.Length;i++)
            {
                var offset=i==0?zero:Quaternion.Euler(0,(i-1)*45,0)*inward*
                    (Kayak.landingSearch*(i<=8?.5f:1));
                if(!Footing(rayEnd+offset,Boat.point,out point))continue;
                rejection=null;
                return true;
            }
            point=zero;
            return false;
        }

        bool NearFalls(Vector3 p)=>Boat.river && Abs(p.z-owner.river.lip)<4;

        bool Footing(Vector3 target,Vector3 boat,out Vector3 feet)
        {
            feet=zero;
            clearance="not checked";
            var bed=lake.Bed(target);
            if(!bed || !bed.enabled || !bed.Raycast(new Ray(target+up,down),out var hit,2))
                return RejectLanding("No ground support");
            candidate=hit.point;
            probes[probeCount++]=candidate;
            slope=Angle(hit.normal,up);
            depth=lake.Level(candidate)-candidate.y;
            if(depth>.005f)return RejectLanding("Footing submerged");
            if(depth<-.9f || Abs(candidate.y-boat.y)>1)return RejectLanding("Step too high");
            if(slope>Min(38,body.slopeLimit))return RejectLanding("Slope above limit");
            if(NearFalls(candidate))return RejectLanding("Falls exclusion");
            if(ProjectOnPlane(candidate-boat,up).sqrMagnitude>Kayak.landingReach*Kayak.landingReach)
                return RejectLanding("Beyond boarding reach");
            var local=Quaternion.Euler(0,-Boat.heading,0)*(candidate-boat);
            local.z-=Clamp(local.z,-Watercraft.Half,Watercraft.Half);
            if(local.x*local.x+local.z*local.z<.76f*.76f)return RejectLanding("Inside hull footprint");
            if(!owner.wildlifeMap.ClearAt(candidate,body.radius))return RejectLanding("Solid vegetation");
            // Require room for both feet even when a thin shelf has a level top.
            for(int i=0;i<4;i++)
            {
                var edge=candidate+(i<2?right:forward)*(i%2==0?.22f:-.22f);
                if(!bed.Raycast(new Ray(edge+up*.3f,down),out var support,.6f) ||
                    Abs(support.point.y-candidate.y)>.23f)return RejectLanding("Unstable ledge");
            }
            // Lift the upright capsule just enough to clear the uphill half of its base.
            float radius=body.radius+.01f;
            feet=candidate+up*(.04f+radius*(1/hit.normal.y-1));
            var low=feet+up*radius;
            var high=feet+up*(1.8f-radius);
            clearance="blocked";
            if(Physics.CheckCapsule(low,high,radius,Solid,IgnoreTriggers))
                return RejectLanding("Standing capsule blocked");
            var travel=low-(boat+up*.45f);
            var view=feet+up*1.65f;
            if(Physics.CapsuleCast(boat+up*.45f,boat+up*.95f,radius,travel.normalized,out _,travel.magnitude,Solid,IgnoreTriggers)
                || Physics.Linecast(view,Kayak.View,Solid,IgnoreTriggers)
                || Physics.SphereCast(rayStart,.16f,(view-rayStart).normalized,out _,Distance(view,rayStart),Solid,IgnoreTriggers))
                return RejectLanding("Transfer path blocked");
            clearance="clear";
            return true;
        }

        public bool LandKayak()
        {
            if(!Landing(out var destination))return false;
            shore=destination;
            startView=rayStart;startAim=hiker.eyes.transform.rotation;
            LandingActive=true;
            seatTime=Transfer;
            Kayak.Halt();
            ExitFinder();Equip(Gear.None);
            ConsumedFrame=Time.frameCount;
            return true;
        }

        void LandingFrame(float dt)
        {
            // Suspend drive and current. Only glide while the entire hull and exit stay safe.
            float oldSpeed=Boat.velocity.magnitude;
            Boat.velocity=MoveTowards(Boat.velocity,zero,dt*14);
            Boat.turn=MoveTowards(Boat.turn,0,dt*240);
            probeCount=0;
            var bank=ProjectOnPlane(shore-Boat.point,up);
            if((oldSpeed>0 || bank.magnitude>2) && seatTime>Transfer*.55f)
            {
                var draw=bank.normalized*Clamp(bank.magnitude-2,0,.65f);
                var delta=ClampMagnitude((Boat.velocity+draw)*dt,.1f);
                var next=Boat.point+delta;
                next.y=lake.Level(next);
                if(Kayak.motion.CanGlide(Boat,next) && Footing(shore,next,out _))
                {
                    Boat.point=next;
                    transform.position=Kayak.transform.position=next;
                }
                else Boat.velocity=zero;
            }
            Kayak.Pose(Boat,dt);
            var eyes=hiker.eyes.transform;
            bool supported=Footing(shore,Boat.point,out var checkedFeet);
            if(supported && Distance(checkedFeet,shore)>.04f)supported=RejectLanding("Ground shifted");
            if(supported && !Kayak.motion.Clear(Boat.point,Boat.heading))supported=RejectLanding("Mooring blocked");
            if(!supported)
            {
                LandingActive=false;
                startView=eyes.position;startAim=eyes.rotation;
                seatTime=Transfer;
                return;
            }
            rejection=null;
            float t=SmoothStep(0,1,1-seatTime/Transfer);
            var rotation=Quaternion.Euler(0,Boat.heading+Boat.look,0);
            eyes.SetPositionAndRotation(Vector3.Lerp(startView,shore+up*1.65f,t),
                Quaternion.Slerp(startAim,rotation*Quaternion.Euler(12,0,0),t));
            if(seatTime>0)return;
            LandingActive=false;
            Boat.velocity=zero;Boat.turn=0;
            Boat.aboard=Boat.launched=false;
            Kayak.motion.Reset();
            Kayak.hull.enabled=true;
            transform.SetPositionAndRotation(shore,rotation);
            body.height=1.8f;body.center=up*.9f;
            body.enabled=true;
            hiker.RestoreLook(12);
            ConsumedFrame=Time.frameCount;
            Report("LandKayak");Report("ExitKayak");
            Say("Landed   /   Kayak secured");
            if(Boat.river)RiverLanding(shore);
        }

        void LandingOverlay()
        {
            if(!Afloat || !Kayak || !Kayak.landingDebug || Blocked || Framing)return;
            var flow=Kayak.motion.Current(Boat.point);
            string span=rayTarget?$"{Distance(rayStart,rayEnd):F2} m":"--";
            string target=rayTarget?$"{rayTarget.name} / {LayerMask.LayerToName(rayTarget.gameObject.layer)} ({rayTarget.gameObject.layer})":"none";
            GUI.Box(new Rect(12,Screen.height-156,540,144),
                $"Kayak {Boat.velocity.magnitude:F2}   Current {flow.magnitude:F2}   Relative {(Boat.velocity-flow).magnitude:F2} m/s\n"+
                $"Ray {target}   Distance {span}\n"+
                $"Slope {slope:F1} deg   Depth (+ underwater) {depth:F2} m\n"+
                $"Exit {(probeCount>0?candidate.ToString("F2"):"none")}   Clearance {clearance}\n"+
                $"Landing {(LandingActive?"in progress":ChangingSeat?"seat transfer":rejection??"eligible")}");
        }

        internal void DrawLanding()
        {
            if(!Kayak || !Kayak.landingGizmos || !Afloat)return;
            Gizmos.color=Color.cyan;
            Gizmos.DrawLine(rayStart,rayEnd);
            for(int i=0;i<probeCount;i++)
            {
                Gizmos.color=i==probeCount-1 && rejection==null?Color.green:Color.red;
                Gizmos.DrawWireSphere(probes[i],.1f);
            }
        }

        void BoatKeys(Keyboard kb)
        {
            if(ChangingSeat)return;
            if(kb.pKey.wasPressedThisFrame){Kayak.Halt();Toggle(Gear.Camera);return;}
            if(kb[Keys.lower].wasPressedThisFrame){Equip(Gear.None);return;}
            if(Framing)return;
            if(kb[Keys.interact].wasPressedThisFrame)
            {
                LandKayak();
                return;
            }
            if(kb.backspaceKey.wasPressedThisFrame)
                Say(Kayak.motion.PushOff(Boat)?"Pushing clear":"Turn or reverse to clear the bank.");
            if(State.held==Gear.Camera && !(Mouse.current?.rightButton.isPressed??false) &&
               (kb[Keys.forward].isPressed || kb[Keys.back].isPressed || kb[Keys.left].isPressed || kb[Keys.right].isPressed))
                Equip(Gear.None);
            if(State.held==Gear.Camera && kb[Keys.use].wasPressedThisFrame)Use(Gear.Camera);
        }
        void SeatView()
        {
            transform.SetPositionAndRotation(Boat.point,Quaternion.Euler(0,Boat.heading+Boat.look,0));
            var eyes=hiker.eyes.transform;
            float t=SmoothStep(0,1,1-seatTime/Transfer);
            var view=Kayak.View;
            var aim=transform.rotation*Quaternion.Euler(waterPitch,0,0);
            if(Boat.river)
            {
                float motion=owner.river.reduceMotion?0:owner.river.cameraMotion;
                view=Vector3.Lerp(Kayak.transform.TransformPoint(Kayak.eye),view,motion);
                aim=Quaternion.Slerp(Quaternion.identity,Kayak.deck.rotation*Quaternion.Inverse(Kayak.transform.rotation),motion*.55f)*aim;
            }
            eyes.SetPositionAndRotation(Vector3.Lerp(startView,view,t),Quaternion.Slerp(startAim,aim,t));
        }
        void BoatFrame(float dt)
        {
            if(Blocked)return;
            seatTime=Max(0,seatTime-dt);
            if(LandingActive){LandingFrame(dt);return;}
            if(!Afloat){Kayak.Pose(Boat,dt);return;}
            var kb=Keyboard.current;
            var mouse=Mouse.current;
            bool control=!ChangingSeat && Cursor.lockState==CursorLockMode.Locked && kb!=null;
            if(control && mouse!=null)
            {
                var delta=mouse.delta.ReadValue()*hiker.sensitivity;
                Boat.look=Clamp(Boat.look+delta.x,-180,180);
                waterPitch=Clamp(waterPitch-delta.y,-65,68);
            }
            bool stroke=control && !kb.spaceKey.isPressed && State.held==Gear.None && Hands.Visible==Gear.None;
            float thrust=stroke?kb[Keys.forward].ReadValue()-kb[Keys.back].ReadValue():0;
            float steer=stroke?kb[Keys.right].ReadValue()-kb[Keys.left].ReadValue():0;
            float distance=Kayak.Advance(Boat,dt,thrust,steer,stroke && kb[Keys.sprint].isPressed && !State.tired);
            SeatView();
            TrackWater(distance);
        }
        internal void TrackWater(float distance)
        {
            if(Boat.river)RiverTravel(distance);
            if(!Boat.launched && distance>.0001f){Boat.launched=true;Report("LaunchKayak");}
            Boat.metres+=distance;
            while(Boat.metres>=1){Boat.metres--;Report("PaddleMetre");}
            foreach(var mark in Today.landmarks)
            {
                if(!mark.water || Story.places.Contains(mark.id) || !Story.Done(Today,mark.requires) ||
                    (mark.Point-Boat.point).sqrMagnitude>mark.radius*mark.radius)continue;
                Story.places.Add(mark.id);
                Report(mark.shoreline?"DiscoverShoreline":"ReachWater",mark.id);
                pendingSave=true;
            }
        }
    }
    public sealed partial class HeldGear
    {
        internal Transform shaft;
        internal Transform[] grips;
        void PaddleHands()
        {
            for(int i=-1;i<=1;i+=2)
            {
                var anchor=grips[i<0?0:1];
                var hand=transform.InverseTransformPoint(anchor.position);
                var angle=Quaternion.Inverse(transform.rotation)*anchor.rotation;
                arms.Pose(i<0,TrailArms.Grip.Paddle,hand,angle);
            }
        }
    }
}
