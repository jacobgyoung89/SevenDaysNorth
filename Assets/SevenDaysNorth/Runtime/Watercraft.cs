using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    [System.Serializable] public class Paddling
    {
        [Range(1,6)] public float maxSpeed=3.6f;
        [Range(2,4)] public float cruise=2.95f;
        [Range(1,2.5f)] public float reverse=1.82f;
        [Range(.5f,2)] public float upstream=1.1f;
        [Range(0,1)] public float assistance=.85f;
        [Range(0,1)] public float pivotBoost=.67f;
        [Range(0,2)] public float draw=.92f;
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
        public bool placed,aboard,launched,river,carrying;
        public int riverStage;
        public float carry,fromX,fromZ;
        public int discoveries;
        public Vector3 point,velocity;
        public float heading,turn,look,metres;
        public bool Valid()=>!placed?!aboard && !launched:
            (river?point.x>80 && point.x<10000:Abs(point.x)<50) && Abs(point.z)<50 && Abs(point.y)<8 && Abs(heading)<=360 &&
            riverStage>=0 && riverStage<=4 && carry>=0 && carry<=1 && (!carrying || river && !aboard && riverStage==2) &&
            velocity.sqrMagnitude<=(river?50:37) && velocity.y==0 && Abs(turn)<=100 && Abs(look)<=180 &&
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

        public bool blocked,grounded;
        public bool Clear(Vector3 p,float yaw)
        {
            bool river=water.River(p);
            if(river)p.y=water.Level(p);
            Vector3 axis=Quaternion.Euler(0,yaw,0)*forward;
            Vector3 middle=p+up*.25f;
            int n=Physics.OverlapCapsuleNonAlloc(middle-axis*Half,middle+axis*Half,Radius,overlaps,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(n==overlaps.Length) return false;
            for(int i=0;i<n;i++)
                if(overlaps[i]!=hull && overlaps[i]!=walker && overlaps[i]!=water.Bed(p)) return false;
            if(!Headroom(p)) return false;
            for(int i=-3;i<=3;i++)
            {
                var q=p+axis*(i*.61f);
                if(river && water.course.falls.Blocks(q))return false;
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
            if(water.River(p))return water.route.Flow(p,Time.time);
            Vector3 v=zero;
            foreach(var zone in currents) if(zone && zone.isActiveAndEnabled)v+=zone.Sample(p,Time.time);
            return ClampMagnitude(v,cfg.maxSpeed);
        }
        readonly RaycastHit[] hits=new RaycastHit[16];
        Vector3 normal,escape;
        float contact,stalled,assist;
        public void Reset()
        {
            normal=escape=zero;
            contact=stalled=assist=0;
            blocked=grounded=false;
        }

        // The active hull is a query capsule. Vertical support comes from the bed samples.
        bool Sweep(Vector3 p,Vector3 axis,Vector3 delta,out RaycastHit nearest)
        {
            nearest=default;
            float length=delta.magnitude;
            if(length<.000001f)return false;
            var c=p+up*.25f;
            int n=Physics.CapsuleCastNonAlloc(c-axis*Half,c+axis*Half,Radius,delta/length,hits,length+.002f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float best=float.PositiveInfinity;
            for(int i=0;i<n;i++)
            {
                var h=hits[i];
                if(h.collider==walker || h.collider==hull || h.collider==water.Bed(p) ||
                    h.distance>=best || Dot(h.normal,delta)>=0)continue;
                best=h.distance;nearest=h;
            }
            return nearest.collider;
        }

        public bool CanGlide(BoatState b,Vector3 next)=>
            !Sweep(b.point,Quaternion.Euler(0,b.heading,0)*forward,next-b.point,out _) && Clear(next,b.heading);

        Vector3 BankNormal(Vector3 p,Vector3 axis,Vector3 travel)
        {
            var q=p;float min=float.PositiveInfinity;
            for(int i=-3;i<=3;i++)
            {
                var sample=p+axis*(i*.61f);
                float d=water.DepthAt(sample);
                if(d<min){min=d;q=sample;}
            }
            grounded=min<cfg.draft+.12f;
            if(!grounded)return -travel.normalized;
            var dx=right*.14f;var dz=forward*.14f;
            var gradient=new Vector3(water.DepthAt(q+dx)-water.DepthAt(q-dx),0,
                water.DepthAt(q+dz)-water.DepthAt(q-dz));
            return gradient.sqrMagnitude>.00001f?gradient.normalized:-travel.normalized;
        }

        Vector3 FreeDirection(BoatState b,Vector3 intent)
        {
            float best=0;
            Vector3 choice=zero;
            for(int i=0;i<12;i++)
            {
                var d=Quaternion.Euler(0,i*30,0)*forward;
                if(Dot(d,normal)<-.05f)continue;
                float reach=0;
                for(int j=1;j<=5;j++)
                {
                    if(!Clear(b.point+d*(j*.16f),b.heading))break;
                    reach+=.16f;
                }
                float score=reach*(1+.5f*Dot(intent,d)+.2f*Dot(normal,d)+.22f*Abs(Dot(Cross(up,normal),d)));
                if(score>best){best=score;choice=d;}
            }
            return choice;
        }

        public float Step(BoatState b,float dt,float input,float pulse,float steer,bool hard)
        {
            var axis=Quaternion.Euler(0,b.heading,0)*forward;
            var flow=Current(b.point);
            float speed=Dot(b.velocity,axis);
            float low=1-Clamp01(Abs(speed)/2.8f);
            float target=steer*cfg.turnRate*(.86f+low*cfg.pivotBoost)*(hard?1.18f:1);
            if(b.river)target+=water.route.At(b.point.z).turbulence*Sin(Time.time*3+b.point.z)*4;
            b.turn=MoveTowards(b.turn,Clamp(target,-96,96),dt*cfg.turnRate*4);
            float yaw=Repeat(b.heading+b.turn*dt,360);
            bool jam=yaw!=b.heading && !Clear(b.point,yaw);
            if(jam){yaw=b.heading;b.turn=0;}
            b.heading=yaw;
            axis=Quaternion.Euler(0,yaw,0)*forward;
            var side=Cross(up,axis);
            // Limit adverse flow only along the requested stroke. Unpowered boats drift freely.
            float along=Dot(flow,axis);
            float desired=along;
            if(input!=0)
            {
                float cruise=(input>0?cfg.cruise:cfg.reverse)*(hard?1.24f:1);
                float goal=Max(cfg.upstream*(hard?1.35f:1),cruise+Sign(input)*along);
                desired=Sign(input)*goal;
            }
            float response=input==0?cfg.drag:cfg.thrust*(.27f+.54f*pulse)*(hard?1.2f:1);
            float longitudinal=Lerp(Dot(b.velocity,axis),desired,1-Exp(-response*dt));
            float draw=steer*cfg.draw*(.6f+.5f*low)*(hard?1.45f:1);
            float lateral=Lerp(Dot(b.velocity,side),Dot(flow,side)+draw,1-Exp(-4*dt));
            var v=axis*longitudinal+side*lateral;
            contact-=dt;
            if(contact>0)v-=normal*Min(0,Dot(v,normal));
            if(assist>0)
            {
                assist-=dt;
                v+=escape*Min(3.4f*dt,Max(0,1.1f-Dot(v,escape)));
            }
            float limit=b.river?Min(6.6f,cfg.maxSpeed+flow.magnitude):cfg.maxSpeed;
            v=ClampMagnitude(v,limit);
            var delta=v*dt;
            bool solid=Sweep(b.point,axis,delta,out var hit);
            blocked=solid || !Clear(b.point+delta,yaw);
            grounded=false;
            if(blocked)
            {
                normal=solid?ProjectOnPlane(hit.normal,up).normalized:BankNormal(b.point+delta,axis,delta);
                if(normal.sqrMagnitude<.5f || Dot(normal,delta)>0)normal=-delta.normalized;
                contact=.14f;
                float into=Max(0,-Dot(v,normal));
                v+=normal*into;
                // Keep tangent speed and a small clearance so the next stroke can pivot.
                v=v*.985f+normal*Min(.16f,into*.12f);
                if(solid && Abs(Dot(v,Cross(up,normal)))<.33f && into>.35f)
                {
                    var tangent=Cross(up,normal);
                    float sign=Dot(tangent,side*steer+flow+v);
                    v+=tangent*Sign(sign)*Min(.55f,into*.32f)*cfg.assistance;
                }
                delta=v*dt;
                if(!Clear(b.point+delta,yaw) || Sweep(b.point,axis,delta,out _))delta=v=zero;
            }
            bool trying=input!=0 || Abs(steer)>.1f || flow.magnitude>.65f;
            stalled=trying && (jam || v.sqrMagnitude<.13f && (contact>0 || blocked))?stalled+dt:0;
            if(stalled>.36f && assist<=0 && cfg.assistance>0)
            {
                escape=FreeDirection(b,(axis*input+side*steer+flow*.25f).normalized)*cfg.assistance;
                assist=.7f;stalled=0;
            }
            b.velocity=v;
            b.point+=delta;
            if(b.river)b.point.y=water.Level(b.point);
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
            Reset();
            b.velocity=push*Min(cfg.maxSpeed,1.65f);b.turn=0;
            return true;
        }
    }
}
