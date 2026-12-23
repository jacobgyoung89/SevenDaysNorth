using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        RiverProfile River=>owner.river;
        public bool Carrying=>State!=null && Boat.carrying;
        public bool OnRiver=>State!=null && Boat.river;
        float stuckTime,nextImpact;
        bool BuildRiver()
        {
            if(lake.course!=null)return true;
            if(!River.Valid()){Say("Check river stations and portage limits.");return false;}
            lake.route=River;
            lake.course=new RiverScene(owner,soundscape);
            return true;
        }
        TrekState CopyWalk()=>JsonUtility.FromJson<TrekState>(JsonUtility.ToJson(State));
        public bool VisitRiver()
        {
            if(Action.Busy || ChangingSeat || Camp.inside || Sitting || preview || !BuildRiver())return false;
            var copy=CopyWalk();
            if(!OnRiver)
            {
                if(Afloat){Say("Land before travelling to the river.");return false;}
                copy.homeBoat=copy.boat;
                copy.homeFeet=transform.position;
                copy.homeYaw=transform.eulerAngles.y;
                copy.boat=new BoatState{river=true,placed=true,point=River.Moor(River.launch)};
                copy.position=River.Bank(River.launch)+up*.1f;
                copy.yaw=90;
            }
            else
            {
                copy.boat=copy.homeBoat;copy.homeBoat=new BoatState();
                copy.position=copy.homeFeet;copy.yaw=copy.homeYaw;
            }
            copy.held=Gear.None;copy.beam=false;copy.pitch=20;
            if(!Restore(copy)){Say("Travel blocked. Check the landing.");return false;}
            if(OnRiver)Report("EnterRiver","training");
            Say(OnRiver?"Board with E   /   Follow the current north":"Back at Loon Lake");
            return true;
        }
        public bool RecoverRiver()
        {
            if(!OnRiver || Action.Busy)return false;
            var copy=CopyWalk();
            var b=copy.boat;
            float z=b.riverStage>=3?River.putIn:b.riverStage==2?River.takeOut:
                b.riverStage==1?River.checkpoint:River.launch;
            b.point=River.Moor(z);
            b.heading=b.turn=b.look=b.carry=0;
            b.velocity=zero;b.launched=b.aboard=b.carrying=false;
            copy.held=Gear.None;copy.beam=false;
            copy.position=River.Bank(z)+up*.12f;copy.yaw=90;copy.pitch=21;
            if(!Restore(copy))return false;
            stuckTime=0;
            Say("Recovered on the bank   /   Gear and journal retained");
            return true;
        }
        void MarkRiver(int stage,string action,string target,string text)
        {
            if(Boat.riverStage>=stage)return;
            Boat.riverStage=stage;
            Report(action,target);pendingSave=true;
            Say(text);
        }
        void RiverTravel(float distance)
        {
            float z=Boat.point.z;
            if(z>=River.checkpoint)MarkRiver(1,"RiverCheckpoint","upper","Rapids ahead   /   Steer between the boulders");
            if(z>River.takeOut-4)MarkRiver(2,"CompleteRapids","chute","Land on the left by the amber post   /   K  Carry");
            var motion=Kayak.motion;
            if(motion.blocked && Time.time>nextImpact)
            {
                nextImpact=Time.time+1.6f;
                var a=lake.course.impact;
                a.transform.position=Boat.point;
                var clip=River.impact?River.impact:soundscape.Spray;
                if(clip)a.PlayOneShot(clip,.5f);
            }
            stuckTime=motion.blocked && distance<.012f?stuckTime+Time.deltaTime:0;
            if(stuckTime>2){Say("Backspace  Push off   /   F10  Recover on shore");stuckTime=-3;}
        }
        void RiverLanding(Vector3 p)
        {
            if(Boat.riverStage==2 && AtTakeout(p))
            {
                Report("RiverLanding","portage");
                Say("Face the kayak   /   K  Carry around the falls");
            }
            if(Boat.riverStage==3 && p.z>=River.finish-3)
            {
                Report("RiverLanding","end");
                MarkRiver(4,"DownstreamDestination","end","River complete   /   F9  Return to Loon Lake");
            }
        }
        bool AtTakeout(Vector3 p)=>Abs(p.z-River.takeOut)<=3.5f && p.x<River.originX-3;
        bool SeeFalls(Camera lens)
        {
            var p=lake.course.falls.transform.position+down*River.drop*.5f+forward*.62f;
            var v=lens.WorldToViewportPoint(p);
            if(v.z<=0 || v.z>34 || v.x<.06f || v.x>.94f || v.y<.06f || v.y>.94f)return false;
            return !Physics.Linecast(lens.transform.position,p,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ||
                hit.collider.gameObject==lake.course.falls.gameObject;
        }
        void RiverFrame(float dt)
        {
            if(lake.course==null)return;
            var course=lake.course;
            var s=River.At(transform.position.z);
            float gain=OnRiver?owner.ambience:0;
            course.stream.volume=MoveTowards(course.stream.volume,gain*(.12f+s.volume*.25f),dt*.38f);
            course.rough.volume=MoveTowards(course.rough.volume,gain*s.volume*.65f,dt*.42f);
            if(!OnRiver || Blocked)return;
            if((Boat.discoveries&1)==0 && SeeFalls(hiker.eyes))
            {
                Boat.discoveries|=1;Report("DiscoverWaterfall","copper");
                pendingSave=true;
            }
            if(Carrying)
            {
                var k=Keyboard.current;
                if(k!=null && Cursor.lockState==CursorLockMode.Locked)
                    WalkPortage(k[Keys.forward].ReadValue()-k[Keys.back].ReadValue(),dt);
            }
            else if(transform.position.y < -7 || !float.IsFinite(transform.position.sqrMagnitude) ||
                (Afloat && (!lake.River(Boat.point) || lake.DepthAt(Boat.point)<=0)))RecoverRiver();
        }
#if UNITY_EDITOR
        public void FinishTransfer(){for(int i=0;i<20 && ChangingSeat;i++)BoatFrame(1f/30);}
#endif
        public bool BeginCarry()
        {
            if(!OnRiver || Boat.riverStage!=2 || Afloat || Blocked || ChangingSeat || Action.Busy ||
                Carrying || Framing || !AtTakeout(transform.position) || !focus.CanReach(Kayak.hull) ||
                (transform.position-Boat.point).sqrMagnitude>5)return false;
            Equip(Gear.None);Retrieve();ExitFinder();
            Boat.fromX=transform.position.x;Boat.fromZ=transform.position.z;
            body.enabled=Kayak.hull.enabled=false;
            if(!ClearCarry(Boat,0))
            {body.enabled=Kayak.hull.enabled=true;return false;}
            Boat.carrying=true;Boat.carry=0;
            Hands.shaft=null;Hands.portageGrip=true;
            hiker.RestoreLook(8);
            CarryPose();
            Report("BeginPortage","copper");pendingSave=true;
            Say("W / S   Follow trail     K   Place at lower post");
            return true;
        }
        Vector3 TrailPoint(BoatState b,float t)
        {
            var start=new Vector3(b.fromX,0,b.fromZ);
            var end=River.Bank(River.putIn);
            var a=new Vector3(River.originX-8,0,River.takeOut+2);
            var c=new Vector3(a.x,0,River.putIn-2);
            var p=t<.2f?Vector3.Lerp(start,a,t*5):t>.8f?Vector3.Lerp(c,end,(t-.8f)*5):
                Vector3.Lerp(a,c,(t-.2f)/.6f);
            p.y=River.Height(p.x,p.z)+.12f;
            return p;
        }
        bool ClearCarry(BoatState b,float t)
        {
            var p=TrailPoint(b,t);
            var mid=p+right*.73f+up*1.16f;
            return !Physics.CheckCapsule(mid-forward*1.65f,mid+forward*1.65f,.39f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                && !Physics.CheckCapsule(p+up*.36f,p+up*1.5f,.32f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
        public void WalkPortage(float direction,float dt)
        {
            if(!Carrying)return;
            float t=Clamp01(Boat.carry+Clamp(direction,-1,1)*Min(dt,.06f)*.062f);
            if(t!=Boat.carry && ClearCarry(Boat,t))Boat.carry=t;
            CarryPose();
        }
        void CarryPose()
        {
            var p=TrailPoint(Boat,Boat.carry);
            transform.SetPositionAndRotation(p,Quaternion.identity);
            hiker.eyes.transform.localPosition=up*1.64f;
            Kayak.transform.SetPositionAndRotation(p+right*.73f+up*1.16f,Quaternion.Euler(0,0,78));
        }
        public bool EndCarry()
        {
            if(!Carrying || Boat.carry<.999f || Blocked)return false;
            var dock=River.Moor(River.putIn);
            if(!Kayak.motion.Clear(dock,0) || !ClearCarry(Boat,1) ||
                !lake.course.bed.Raycast(new Ray(TrailPoint(Boat,1)+up*2,down),out var hit,3) || hit.normal.y<.87f)return false;
            Hands.portageGrip=false;
            Boat.point=dock;Boat.carrying=false;Boat.heading=Boat.turn=Boat.look=0;
            Boat.velocity=zero;
            Kayak.ResetPose(Boat);
            body.enabled=true;
            transform.rotation=Quaternion.Euler(0,90,0);
            hiker.RestoreLook(23);
            MarkRiver(3,"CompletePortage","copper","E  Board   /   Paddle north to the last post");
            return true;
        }
        void RiverOverlay()
        {
            if(!OnRiver || Blocked || Framing)return;
            if(Carrying)GUI.Box(new Rect(Screen.width/2-152,26,304,30),
                Boat.carry>=.999f?"K   Place at launch":"Portage    "+RoundToInt(Boat.carry*100)+"%    /    W  Forward    S  Back");
            if(!Debug.isDebugBuild || !River.debug)return;
            var s=River.At(transform.position.z);
            var v=Kayak.motion.Current(transform.position);
            GUI.Box(new Rect(12,140,360,132),$"{s.kind}   /   checkpoint {Boat.riverStage}\nCurrent {v:F2}   {v.magnitude:F2} m/s\nVelocity {Boat.velocity:F2}\nSurface {s.elevation:F2}   Heave {Kayak.deck.localPosition.y:F3}\nTurbulence {s.turbulence:F2}   Blocked {Kayak.motion.blocked}\nGrounded {Kayak.motion.grounded}   Stuck {stuckTime:F1}s");
        }
    }
}
