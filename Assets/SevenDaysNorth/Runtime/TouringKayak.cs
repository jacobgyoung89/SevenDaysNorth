using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class TouringKayak:MonoBehaviour,IInspectable
    {
        public Vector3 seat=new(0,.14f,-.3f),eye=new(0,.88f,-.32f);
        [Range(2,4)] public float landingReach=3.8f;
        [Range(.3f,1.2f)] public float landingSearch=.85f;
        public bool landingDebug,landingGizmos;
        internal Transform deck,paddle;
        internal CapsuleCollider hull;
        internal Watercraft motion;
        internal Vector3 launch;
        internal const float StartYaw=25;
        Backpack trip;
        void OnDrawGizmosSelected(){if(trip && landingGizmos)trip.DrawLanding();}
        WaterBody lake;
        Paddling cfg;
        WildlifeMap cover;
        Wake wake;
        float phase,steering,effort,heave,liftSpeed,roll,pitch;
        int side=1;
        bool stroking,dipDue,dripDue,strong;
        float tuck,strokeDirection=1;
        Vector3 dodge;
        Quaternion deflect=Quaternion.identity;
        public Transform LeftGrip {get;private set;}
        public Transform RightGrip {get;private set;}
        public bool Obstructed {get;private set;}
        public FieldVerb Verb=>FieldVerb.Inspect;
        public string Prompt=>trip.OnRiver && trip.State.boat.riverStage==2?"Board kayak   /   K  Carry at portage":"Board kayak";
        public string Inspect()=>trip.BoardKayak()?null:"Stand beside the cockpit with a clear path.";
        public Vector3 View=>deck.TransformPoint(eye);

        internal void Setup(Trailhead root,Backpack rider,WaterBody water)
        {
            trip=rider;lake=water;cfg=root.paddling;cover=root.wildlifeMap;
            hull=GetComponent<CapsuleCollider>();
            deck=root.Draw("Copper touring hull",TouringArt.Hull(),false).transform;
            deck.SetParent(transform,false);
            paddle=root.Draw("Double blade",TouringArt.Paddle(),false).transform;
            paddle.SetParent(deck,false);
            Transform Grip(string label,int sign)
            {
                var anchor=new GameObject(label).transform;
                anchor.SetParent(paddle,false);
                anchor.SetLocalPositionAndRotation(right*(.297f*sign),Quaternion.AngleAxis(-68,right)*Quaternion.AngleAxis(90*sign,forward));
                return anchor;
            }
            LeftGrip=Grip("Left grip",-1);
            RightGrip=Grip("Right grip",1);
            rider.Hands.grips=new[]{LeftGrip,RightGrip};
            wake=new Wake(root,transform,cfg,rider.GetComponent<ForestSound>());
            var zones=new System.Collections.Generic.List<WaterCurrent>(FindObjectsByType<WaterCurrent>());
            if(cfg.testCurrent)
            {
                var zone=root.Child("Gentle current • north");
                zone.transform.position=new Vector3(20,water.SurfaceHeight,6);
                zones.Add(zone.AddComponent<WaterCurrent>());
            }
            var stone=new Facets();
            var reef=new Vector3(24,water.SurfaceHeight,11);
            new ForestForms(808).Tuft(stone,reef,new Vector3(.86f,.69f,.79f),ForestForms.Paint(0x807970),9);
            var rock=root.Draw("Glacial erratic",stone,false);
            var obstacle=rock.AddComponent<SphereCollider>();
            obstacle.center=reef;obstacle.radius=.84f;
            Physics.SyncTransforms();
            motion=new Watercraft(lake,cfg,root.wildlifeMap,hull,rider.GetComponent<CharacterController>(),
                zones.ToArray());
            launch=new Vector3(10.82f,water.SurfaceHeight,-.5f);
            for(int i=0;i<12 && !motion.Clear(launch,StartYaw);i++)launch.x+=.1f;
            ResetPose(rider.State.boat);
        }
        internal void ResetPose(BoatState b)
        {
            if(!b.placed){b.point=launch;b.heading=StartYaw;b.placed=true;}
            hull.enabled=!b.aboard;
            transform.SetPositionAndRotation(b.point,Quaternion.Euler(0,b.heading,0));
            motion.Reset();
            tuck=0;dodge=zero;deflect=Quaternion.identity;
            dipDue=dripDue=false;
            phase=steering=effort=heave=liftSpeed=roll=pitch=0;
            stroking=false;
            deck.SetLocalPositionAndRotation(zero,Quaternion.identity);
            Pose(b,0);
            wake.Clear();
        }
        internal void Halt()
        {
            stroking=false;
            steering=effort=phase=0;dipDue=dripDue=false;
        }

        internal float Advance(BoatState b,float seconds,float input,float steer,bool hard)
        {
            float travel=0;
            // Limit each step to 11 cm even at peak river speed.
            for(float remaining=Min(seconds,.25f);remaining>0;)
            {
                float dt=Min(remaining,1f/60);
                remaining-=dt;
                if(!stroking && (input!=0 || steer!=0))
                {
                    stroking=true;
                    strokeDirection=input<0?-1:1;
                    side=steer==0?-side:(steer>0?-1:1);
                    phase=0;
                }
                if(stroking)
                {
                    float old=phase;
                    phase+=dt*(hard?1.9f:1.38f);
                    if(old<.24f && phase>=.24f && (input!=0 || steer!=0))
                    {dipDue=true;strong=hard;}
                    if(old<.73f && phase>=.73f)dripDue=true;
                    if(phase>=1){phase=0;stroking=false;}
                }
                float pulse=Sin(PI*Clamp01((phase-.17f)/.62f));
                effort=MoveTowards(effort,hard?1.45f:1,dt*4);
                steering=MoveTowards(steering,steer,dt*6);
                travel+=motion.Step(b,dt,input,pulse,steer,hard);
            }
            transform.SetPositionAndRotation(b.point,Quaternion.Euler(0,b.heading,0));
            Pose(b,seconds);
            return travel;
        }

        bool PaddleClear(Vector3 mid,Quaternion angle,out int obstruction)
        {
            Vector3 center=deck.TransformPoint(mid);
            Vector3 axis=deck.rotation*angle*right;
            for(int i=-1;i<=1;i+=2)
            {
                obstruction=i;
                var blade=center+axis*(.79f*i);
                var tip=center+axis*(1.16f*i);
                if(Physics.CheckCapsule(center,blade,.039f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ||
                   Physics.CheckCapsule(blade,tip,.102f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ||
                   !cover.ClearAt(tip,.12f,true) || !cover.ClearAt(blade,.14f,true))return false;
            }
            obstruction=0;
            return true;
        }

        void ProtectPaddle(ref Vector3 mid,ref Quaternion angle,float dt)
        {
            float blend=MoveTowards(tuck,0,dt*4);
            var pos=mid+dodge*blend;
            var rot=Quaternion.Slerp(angle,deflect,blend);
            if(PaddleClear(pos,rot,out int sideHit))
            {
                mid=pos;angle=rot;tuck=blend;
                Obstructed=tuck>.05f;
                return;
            }
            // Try a raised brace, then draw the obstructed blade alongside the deck.
            Obstructed=true;
            for(int j=0;j<6;j++)
            {
                var offset=up*(j==0?.09f:.16f)-right*sideHit*(j<2?.1f:.18f);
                var redirect=Quaternion.Euler(0,(j%2==0?1:-1)*sideHit*(j/2)*27,sideHit*14);
                if(!PaddleClear(mid+offset,redirect,out _))continue;
                tuck=1;dodge=offset;deflect=redirect;
                mid+=offset;angle=redirect;
                return;
            }
            // In a slot narrower than a full stroke, tuck fore and aft.
            tuck=1;dodge=up*.12f;deflect=Quaternion.Euler(0,sideHit*83,0);
            mid+=dodge;angle=deflect;
        }

        internal void Pose(BoatState b,float dt)
        {
            var axis=transform.forward;
            float Wave(Vector3 p)=>trip.LandingActive?0:lake.Swell(p,Time.time)*cfg.waveResponse;
            float bow=Wave(b.point+axis*1.45f),stern=Wave(b.point-axis*1.45f);
            float t=1-Exp(-5*dt);
            if(b.river) { bow+=lake.Level(b.point+axis*1.45f)-b.point.y;stern+=lake.Level(b.point-axis*1.45f)-b.point.y; }
            if(dt>0)heave=SmoothDamp(heave,(bow+stern)*.5f,ref liftSpeed,.23f,.22f,dt);
            pitch=Lerp(pitch,(stern-bow)*19.7f,t);
            float bank=(Wave(b.point-transform.right*.36f)-Wave(b.point+transform.right*.36f))*48;
            roll=Lerp(roll,Clamp(bank-b.turn*.021f,-4,4),t);
            deck.SetLocalPositionAndRotation(up*heave,Quaternion.Euler(pitch,0,roll));
            bool handsFree=b.aboard && !trip.LandingActive && trip.State.held==Gear.None && trip.Hands.Visible==Gear.None;
            float dip=Sin(PI*phase);
            float sweep=Sin(2*PI*phase)*strokeDirection;
            var mid=handsFree?new Vector3(0,.469f+.064f*dip,.15f+.058f*sweep):new Vector3(.33f,.297f,.04f);
            Quaternion angle=handsFree?Quaternion.Euler(0,-side*sweep*(19+Abs(steering)*6),
                -side*dip*(32+4*effort)):Quaternion.Euler(0,-90,0);
            if(handsFree)ProtectPaddle(ref mid,ref angle,dt);
            else {tuck=0;dodge=zero;deflect=Quaternion.identity;Obstructed=false;}
            paddle.SetLocalPositionAndRotation(mid,angle);
            var tip=paddle.TransformPoint(right*side*1.14f);
            float level=lake.Level(tip);
            if(handsFree && !Obstructed && tip.y<level+.14f)
            {
                if(dipDue)wake.Dip(new Vector3(tip.x,level,tip.z),strong);
                if(dripDue)wake.Drip(tip);
            }
            dipDue=dripDue=false;
            wake.Tick(b,dt,transform);
        }
    }
}
