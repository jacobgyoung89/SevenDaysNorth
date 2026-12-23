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

        public bool BoardKayak()
        {
            if(Afloat || ChangingSeat || Blocked || Action.Busy || Sitting || Camp.inside || preview ||
               !focus.CanReach(Kayak.hull) || (transform.position-Boat.point).sqrMagnitude>4.84f ||
               !Kayak.motion.Clear(Boat.point,Boat.heading))return false;
            var eyes=hiker.eyes.transform;
            Kayak.hull.enabled=false;
            body.enabled=false;
            if(Physics.Linecast(eyes.position,Kayak.View,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                body.enabled=Kayak.hull.enabled=true;
                return false;
            }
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

        public bool Landing(out Vector3 point)
        {
            point=zero;
            if(!Afloat || ChangingSeat || Boat.velocity.sqrMagnitude>1.21f)return false;
            float best=float.PositiveInfinity;
            var frame=Kayak.transform;
            for(int j=0;j<5;j++)
            for(int side=-1;side<=1;side+=2)
            {
                float dz=j==0?0:(j%2==1?-1:1)*((j+1)/2)*.62f;
                var p=frame.TransformPoint(new Vector3(side*Kayak.landingReach,0,dz));
                float depth=lake.DepthAt(p);
                if(depth>=best || depth>Min(.42f,hiker.Water.Limit-.045f) ||
                   !lake.bed.Raycast(new Ray(p+up*3,down),out var hit,5) ||
                   hit.normal.y<.87f || Abs(hit.point.y-lake.SurfaceHeight)>.48f ||
                   !owner.wildlifeMap.ClearAt(hit.point,.42f))continue;
                p=hit.point+up*.09f;
                if(Physics.CheckCapsule(p+up*.35f,p+up*1.5f,.34f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    || Physics.Linecast(Kayak.View,p+up*1.56f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    || Physics.Linecast(Boat.point+up*.3f,p+up*.35f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                best=depth;point=p;
            }
            return float.IsFinite(best);
        }

        public bool LandKayak()
        {
            if(Blocked || Framing || !Landing(out var shore))return false;
            startView=hiker.eyes.transform.position;startAim=hiker.eyes.transform.rotation;
            seatTime=Transfer;
            Kayak.Halt();
            ExitFinder();Equip(Gear.None);
            Boat.velocity=zero;Boat.turn=0;
            Boat.aboard=Boat.launched=false;
            Kayak.hull.enabled=true;
            transform.SetPositionAndRotation(shore,Quaternion.Euler(0,Boat.heading+Boat.look,0));
            body.height=1.8f;body.center=up*.9f;
            body.enabled=true;
            hiker.RestoreLook(12);
            hiker.eyes.transform.SetPositionAndRotation(startView,startAim);
            ConsumedFrame=Time.frameCount;
            Report("LandKayak");Report("ExitKayak");
            Say("Landed   /   Kayak secured");
            return true;
        }
        void BoatKeys(Keyboard kb)
        {
            if(ChangingSeat)return;
            if(kb.pKey.wasPressedThisFrame){Kayak.Halt();Toggle(Gear.Camera);return;}
            if(kb[Keys.lower].wasPressedThisFrame){Equip(Gear.None);return;}
            if(Framing)return;
            if(kb[Keys.interact].wasPressedThisFrame)
            {
                if(!LandKayak()) Say("Slow down beside a clear, shallow bank.");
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
            eyes.SetPositionAndRotation(Vector3.Lerp(startView,Kayak.View,t),
                Quaternion.Slerp(startAim,transform.rotation*Quaternion.Euler(waterPitch,0,0),t));
        }
        void BoatFrame(float dt)
        {
            if(Blocked)return;
            seatTime=Max(0,seatTime-dt);
            if(!Afloat)
            {
                Kayak.Pose(Boat,dt);
                if(seatTime>0)
                {
                    float t=SmoothStep(0,1,1-seatTime/Transfer);
                    hiker.eyes.transform.SetPositionAndRotation(Vector3.Lerp(startView,transform.position+up*1.65f,t),
                        Quaternion.Slerp(startAim,transform.rotation*Quaternion.Euler(12,0,0),t));
                }
                return;
            }
            var kb=Keyboard.current;
            var mouse=Mouse.current;
            bool control=!ChangingSeat && Cursor.lockState==CursorLockMode.Locked && kb!=null;
            if(control && mouse!=null)
            {
                var delta=mouse.delta.ReadValue()*hiker.sensitivity;
                Boat.look=Clamp(Boat.look+delta.x,-125,125);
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
        void PaddleHands()
        {
            for(int i=-1;i<=1;i+=2)
            {
                var hand=transform.InverseTransformPoint(shaft.TransformPoint(right*(i*.31f)));
                var angle=Quaternion.Inverse(transform.rotation)*shaft.rotation*Quaternion.Euler(0,0,-90*i);
                arms.Pose(i<0,TrailArms.Grip.Torch,hand,angle);
            }
        }
    }
}
