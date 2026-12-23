using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    [RequireComponent(typeof(CapsuleCollider))]
    public sealed class TouringKayak:MonoBehaviour,IInspectable
    {
        public Vector3 seat=new(0,.14f,-.3f),eye=new(0,.88f,-.32f);
        public float landingReach=1.35f;
        internal Transform deck,paddle;
        internal CapsuleCollider hull;
        internal Watercraft motion;
        internal Vector3 launch;
        internal const float StartYaw=25;
        Backpack trip;
        WaterBody lake;
        Paddling cfg;
        Wake wake;
        float phase,drive,steering,effort,heave,liftSpeed,roll,pitch;
        int side=1;
        bool stroking;
        public FieldVerb Verb=>FieldVerb.Inspect;
        public string Prompt=>"Board touring kayak";
        public string Inspect()=>trip.BoardKayak()?null:"Stand beside the cockpit with a clear path.";
        public Vector3 View=>deck.TransformPoint(eye);

        internal void Setup(Trailhead root,Backpack rider,WaterBody water)
        {
            trip=rider;lake=water;cfg=root.paddling;
            hull=GetComponent<CapsuleCollider>();
            deck=root.Draw("Copper touring hull",TouringArt.Hull(),false).transform;
            deck.SetParent(transform,false);
            paddle=root.Draw("Double blade",TouringArt.Paddle(),false).transform;
            paddle.SetParent(deck,false);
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
            phase=drive=steering=effort=heave=liftSpeed=roll=pitch=0;
            stroking=false;
            deck.SetLocalPositionAndRotation(zero,Quaternion.identity);
            Pose(b,0);
            wake.Clear();
        }
        internal void Halt()
        {
            stroking=false;
            drive=steering=effort=phase=0;
        }

        internal float Advance(BoatState b,float seconds,float input,float steer,bool hard)
        {
            float travel=0;
            // Limit each step to at most 10 cm even at maximum configured speed.
            for(float remaining=Min(seconds,.25f);remaining>0;)
            {
                float dt=Min(remaining,1f/60);
                remaining-=dt;
                if(!stroking && (input!=0 || steer!=0))
                {
                    stroking=true;
                    side=steer==0?-side:(steer>0?-1:1);
                    phase=0;
                }
                if(stroking)
                {
                    float old=phase;
                    phase+=dt*(hard?1.9f:1.38f);
                    if(old<.24f && phase>=.24f && (input!=0 || steer!=0))
                        wake.Dip(deck.TransformPoint(new Vector3(side*.91f,0,.44f)),hard);
                    if(old<.73f && phase>=.73f)wake.Drip(deck.TransformPoint(new Vector3(side*.98f,.09f,-.12f)));
                    if(phase>=1){phase=0;stroking=false;}
                }
                float pulse=Sin(PI*Clamp01((phase-.17f)/.62f));
                effort=MoveTowards(effort,hard?1.45f:1,dt*4);
                drive=input*(input<0?.72f:1)*effort;
                steering=steer;
                travel+=motion.Step(b,dt,drive*pulse,steer*(.32f+.68f*pulse));
            }
            transform.SetPositionAndRotation(b.point,Quaternion.Euler(0,b.heading,0));
            Pose(b,seconds);
            return travel;
        }

        internal void Pose(BoatState b,float dt)
        {
            var axis=transform.forward;
            float Wave(Vector3 p)=>lake.Swell(p,Time.time)*cfg.waveResponse;
            float bow=Wave(b.point+axis*1.45f),stern=Wave(b.point-axis*1.45f);
            float t=1-Exp(-5*dt);
            if(dt>0)heave=SmoothDamp(heave,(bow+stern)*.5f,ref liftSpeed,.23f,.22f,dt);
            pitch=Lerp(pitch,(stern-bow)*19.7f,t);
            float bank=(Wave(b.point-transform.right*.36f)-Wave(b.point+transform.right*.36f))*48;
            roll=Lerp(roll,Clamp(bank-b.turn*.021f,-4,4),t);
            deck.SetLocalPositionAndRotation(up*heave,Quaternion.Euler(pitch,0,roll));
            bool handsFree=b.aboard && trip.State.held==Gear.None && trip.Hands.Visible==Gear.None;
            float dip=Sin(PI*phase);
            float sweep=Sin(2*PI*phase)*(drive<0?-1:1);
            var mid=handsFree?new Vector3(0,.461f+.028f*dip,.15f+.058f*sweep):new Vector3(.33f,.297f,.04f);
            Quaternion angle=handsFree?Quaternion.Euler(0,-side*sweep*(19+Abs(steering)*6),
                -side*dip*(32+4*effort)):Quaternion.Euler(0,-90,0);
            if(handsFree && stroking)
            {
                var dir=deck.rotation*angle*right*side;
                if(Physics.SphereCast(deck.TransformPoint(mid),.083f,dir,out var hit,1.19f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.collider!=lake.bed)
                    angle=Quaternion.Euler(0,-side*65,0);
            }
            paddle.SetLocalPositionAndRotation(mid,angle);
            wake.Tick(b,dt,transform);
        }
    }
}
