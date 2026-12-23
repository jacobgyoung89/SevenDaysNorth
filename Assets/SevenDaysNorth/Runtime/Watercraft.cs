using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    [System.Serializable] public class Paddling
    {
        [Range(1,6)] public float maxSpeed=3.6f;
        [Range(.2f,2)] public float drag=.72f;
        [Range(.5f,6)] public float thrust=3.8f;
        [Range(15,85)] public float turnRate=56;
        [Range(0,2)] public float waveResponse=1;
        [Range(.1f,.24f)] public float draft=.15f;
        [Range(0,1)] public float volume=.55f;
        [Range(0,1)] public float effects=.75f;
        public AudioClip stroke,drip,hull,flow;
        public bool testCurrent=true;
    }

    [System.Serializable] public class BoatState
    {
        public bool placed,aboard,launched;
        public Vector3 point,velocity;
        public float heading,turn,look,metres;
        public bool Valid()=>!placed?!aboard && !launched:
            Abs(point.x)<50 && Abs(point.z)<50 && Abs(point.y)<8 && Abs(heading)<=360 &&
            velocity.sqrMagnitude<=37 && velocity.y==0 && Abs(turn)<=100 && Abs(look)<=125 &&
            metres>=0 && metres<1 && (aboard || !launched);
    }

    // Planar motion is integrated separately from heave. The physical footprint
    // stays at water level even when the visual hull rolls.
    internal sealed class Watercraft
    {
        readonly WaterBody water;
        readonly WaterCurrent[] currents;
        readonly Paddling cfg;
        readonly WildlifeMap cover;
        readonly Collider[] overlaps=new Collider[24];
        readonly Collider hull,walker;
        public const float Half=1.62f,Radius=.39f;
        public Watercraft(WaterBody lake,Paddling settings,WildlifeMap map,Collider boat,Collider player,WaterCurrent[] zones)
        {water=lake;cfg=settings;cover=map;hull=boat;walker=player;currents=zones;}

        public bool Clear(Vector3 p,float yaw)
        {
            Vector3 axis=Quaternion.Euler(0,yaw,0)*forward;
            Vector3 middle=p+up*.25f;
            int n=Physics.OverlapCapsuleNonAlloc(middle-axis*Half,middle+axis*Half,Radius,overlaps,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(n==overlaps.Length) return false;
            for(int i=0;i<n;i++)
                if(overlaps[i]!=hull && overlaps[i]!=walker && overlaps[i]!=water.bed) return false;
            if(!Headroom(p)) return false;
            for(int i=-3;i<=3;i++)
            {
                var q=p+axis*(i*.61f);
                float depth=water.DepthAt(q);
                if(!float.IsFinite(depth) || depth<cfg.draft || !cover.ClearAt(q,.46f)) return false;
            }
            var side=Cross(up,axis)*.33f;
            for(int j=-1;j<=1;j++)
            for(int i=-1;i<=1;i+=2)
            {
                float d=water.DepthAt(p+side*i+axis*(j*.88f));
                if(!float.IsFinite(d) || d<cfg.draft*.6f)return false;
            }
            return true;
        }
        bool Headroom(Vector3 p)
        {
            int n=Physics.OverlapCapsuleNonAlloc(p+up*.41f,p+up*.98f,.31f,overlaps,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++) if(overlaps[i]!=walker && overlaps[i]!=hull)return false;
            return n<overlaps.Length;
        }
        public Vector3 Current(Vector3 p)
        {
            Vector3 v=zero;
            foreach(var zone in currents) if(zone && zone.isActiveAndEnabled)v+=zone.Sample(p,Time.time);
            return ClampMagnitude(v,cfg.maxSpeed);
        }
        public float Step(BoatState b,float dt,float power,float steer)
        {
            var axis=Quaternion.Euler(0,b.heading,0)*forward;
            var flow=Current(b.point);
            var relative=b.velocity-flow;
            float speed=Dot(relative,axis);
            float target=steer*cfg.turnRate/(1+.19f*Abs(speed));
            b.turn=MoveTowards(b.turn,target,dt*cfg.turnRate*2.15f);
            float yaw=Repeat(b.heading+b.turn*dt,360);
            if(yaw!=b.heading && !Clear(b.point,yaw)){yaw=b.heading;b.turn=0;}
            b.heading=yaw;
            var lateral=relative-axis*speed;
            speed+=power*cfg.thrust*dt;
            speed/=1+dt*(cfg.drag+.088f*Abs(speed));
            b.velocity=ClampMagnitude(flow+axis*speed+lateral/(1+dt*4),cfg.maxSpeed);
            Vector3 delta=b.velocity*dt;
            if(!Clear(b.point+delta,yaw))
            {
                // Slide along a bank if possible. Discard blocked momentum.
                Vector3 x=right*delta.x,z=forward*delta.z;
                var first=Abs(delta.x)>Abs(delta.z)?x:z;
                var second=delta-first;
                delta=first.sqrMagnitude>1e-9f && Clear(b.point+first,yaw)?first:
                    second.sqrMagnitude>1e-9f && Clear(b.point+second,yaw)?second:zero;
                b.velocity=delta/dt*.78f;
            }
            b.point+=delta;
            return delta.magnitude;
        }

        public bool PushOff(BoatState b)
        {
            float best=-1;
            Vector3 push=zero;
            for(int i=0;i<16;i++)
            {
                var d=Quaternion.Euler(0,i*22.5f,0)*forward;
                float score=0;
                for(int j=1;j<=8;j++)
                {
                    var p=b.point+d*(j*.1f);
                    if(!Clear(p,b.heading)) break;
                    score+=1+Min(1,water.DepthAt(p));
                }
                if(score>best){best=score;push=d;}
            }
            if(best<=0)return false;
            b.velocity=push*Min(cfg.maxSpeed,1.65f);b.turn=0;
            return true;
        }
    }
}
