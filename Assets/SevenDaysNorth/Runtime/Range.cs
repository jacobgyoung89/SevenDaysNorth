using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.Northwoods;
using static SevenDaysNorth.BehaviourMode;
using Rand=UnityEngine.Random;

namespace SevenDaysNorth
{
    public enum Density { Off, Sparse, Normal, Rich }
    [System.Serializable] public class Ecology
    {
        public bool debugWildlife,customEvidence;
        [Range(.0003f,.02f)] public float minPhotoFraction=.0012f;
        [Range(.1f,1)] public float spawnScale=.62f;
        public Density density=Density.Normal;
        public AnimalProfile[] profiles={
            new AnimalProfile(WildKind.Whitetail,Habitat.Woods|Habitat.Clearing|Habitat.Shore,.84f,22,1,2),
            new AnimalProfile(WildKind.Squirrel,Habitat.Woods|Habitat.Rock|Habitat.Clearing,.76f,9,.7f,2){callSeconds=17},
            new AnimalProfile(WildKind.Loon,Habitat.Shallows|Habitat.Lake,.56f,15,.88f){end=23},
            new AnimalProfile(WildKind.Moose,Habitat.Marsh|Habitat.Shore|Habitat.Shallows,.67f,24,.065f){caution=1.28f},
            new AnimalProfile(WildKind.Bear,Habitat.Woods|Habitat.Rock,.7f,29,.018f){caution=1.43f,feed=.68f}
        };
    }
    public sealed partial class Backpack
    {
        sealed class Resident
        {
            internal AudioSource source;
            internal Animal rig;
            internal float thought,decision,speed,lastPose,nextCall,check,avoidUntil;
            internal Vector3 goal,sample,blocked;
            internal int side;
            internal bool moving,backing;
            internal float yaw,bend,travelled,distance,curve,nextChange;
            internal readonly WildlifePerception senses=new();
            internal bool awake;
            internal BehaviourMode lastSoundMode;
            internal float soundAt,nextSite,variation=1,diveUntil,nextDive;
            internal Place site;
        }
        readonly System.Collections.Generic.List<Resident> residents=new();
        readonly Collider[] vicinity=new Collider[24];
        int testIndex;
        float survey,forestCall=12;
        AudioSource distantCall;

        void ForestVoices(float now,float hour)
        {
            if(now<forestCall) return;
            forestCall=now+Rand.Range(36,84);
            if(!distantCall)
            {
                distantCall=owner.Child("Distant calls").AddComponent<AudioSource>();
                distantCall.spatialBlend=1;distantCall.minDistance=7;distantCall.maxDistance=50;
            }
            distantCall.transform.position=transform.position+Quaternion.Euler(0,Rand.value*360,0)*Vector3.forward*Rand.Range(12,27)+Vector3.up*6;
            distantCall.pitch=Rand.Range(.84f,1.1f);
            distantCall.PlayOneShot(Call(hour<6 || hour>=20?5:6),owner.ambience*.62f);
        }
        static Vector3 Flat(Vector3 v){v.y=0;return v;}
        bool GroundPoint(AnimalProfile s,ref Vector3 p)
        {
            if(Abs(p.x)>41 || Abs(p.z)>45) return false;
            if(s.aquatic)
            {
                p.y=lake.SurfaceHeight;
                if(Shore(p.x,p.z)>-Max(s.radius,s.shoreBuffer)) return false;
                float depth=lake.DepthAt(p);
                return depth>.16f && !float.IsInfinity(depth);
            }
            p=Ground(p.x,p.z);
            if(s.wadeDepth>0 && Shore(p.x,p.z)<=s.radius)
            {
                float depth=lake.DepthAt(p);
                return depth<=s.wadeDepth && p.y>=lake.SurfaceHeight-s.wadeDepth;
            }
            return p.y>.05f && Shore(p.x,p.z)>s.radius;
        }
        bool Room(Resident self,AnimalProfile s,Vector3 p)
        {
            float r=s.radius;
            float gapToPlayer=r+body.radius+.15f;
            float separation=Flat(p-transform.position).magnitude;
            if(separation<gapToPlayer && (self==null || separation<=Flat(self.rig.root.position-transform.position).magnitude)) return false;
            if(!owner.wildlifeMap.ClearAt(p,r)) return false;
            foreach(var other in residents)
            {
                if(other==self || !other.awake) continue;
                var spec=other.rig.spec;
                float gap=r+spec.radius+Max(s.personalSpace,spec.personalSpace);
                if(Flat(other.rig.root.position-p).sqrMagnitude<gap*gap) return false;
            }
            // Ignore the walkable bed, player and evidence triggers. Trees, scenery
            // and deployed camp objects remain normal scene colliders.
            int count=Physics.OverlapSphereNonAlloc(p+Vector3.up*r,r+.035f,vicinity,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(count>=vicinity.Length) return false;
            for(int i=0;i<count;i++) if(vicinity[i]!=lake.bed && vicinity[i]!=body) return false;
            return true;
        }
        bool Segment(Resident a,Vector3 dir,float distance,out Vector3 end)
        {
            var s=a.rig.spec;
            end=a.rig.root.position;
            int n=Max(1,CeilToInt(distance/Min(.32f,s.radius)));
            float step=distance/n;
            for(int i=0;i<n;i++)
            {
                var next=end+dir*step;
                if(!GroundPoint(s,ref next) || Abs(next.y-end.y)>.84f*step || !Room(a,s,next)) return false;
                end=next;
            }
            return true;
        }
        // Heading is a function of distance along the route. A stopped animal
        // cannot swivel, and the peak curvature of SmoothStep is 1.5 * angle / length.
        static float Heading(Resident a,float metres)=>a.yaw+a.bend*SmoothStep(0,1,metres/a.curve);
        static Vector3 Direction(Resident a,float metres)=>Quaternion.Euler(0,Heading(a,metres),0)*
            (a.backing?Vector3.back:Vector3.forward);
        bool PathStep(Resident a,Vector3 start,float from,float length,out Vector3 end)
        {
            var s=a.rig.spec;
            end=start;
            int n=Max(1,CeilToInt(length/Min(.2f,s.radius)));
            float step=length/n;
            var player=transform.position;
            float margin=s.radius+body.radius+Max(.26f,s.playerSpace*.24f);
            for(int i=0;i<n;i++)
            {
                var q=end+Direction(a,from+step*(i+.5f))*step;
                float gap=Flat(q-player).sqrMagnitude;
                if(gap<margin*margin && gap<Flat(end-player).sqrMagnitude) return false;
                if(!GroundPoint(s,ref q) || Abs(q.y-end.y)>.84f*step || !Room(a,s,q)) return false;
                end=q;
            }
            return true;
        }
        bool Route(Resident a,Vector3 desired,float length,float now)
        {
            var t=a.rig.root; var s=a.rig.spec;
            a.yaw=t.eulerAngles.y;
            for(int pass=0;pass<3;pass++)
            for(int i=0;i<(pass==2?1:12);i++)
            {
                int turn=(i+1)/2*(i%2==1?1:-1)*a.side;
                a.backing=pass==2;
                var dir=a.backing?-t.forward:Quaternion.Euler(0,turn*30,0)*desired;
                if(now<a.avoidUntil && Vector3.Dot(dir,a.blocked)>.65f) continue;
                a.bend=a.backing?0:Vector3.SignedAngle(t.forward,dir,Vector3.up);
                if(Abs(a.bend)<s.headingDeadZone) a.bend=0;
                a.curve=Max(.75f,1.5f*Abs(a.bend)*Deg2Rad*s.turnRadius);
                a.distance=pass==0?Max(length,a.curve+.75f):Min(length,1.25f);
                if(!PathStep(a,t.position,0,a.distance,out var end)) continue;
                if((a.rig.mode==Fleeing || a.rig.mode==Retreating) &&
                    Flat(end-transform.position).sqrMagnitude<Flat(t.position-transform.position).sqrMagnitude) continue;
                a.goal=end;a.travelled=0;a.moving=true;a.sample=t.position;
                a.check=now+2.5f;
                if(turn!=0) a.side=turn>0?1:-1;
                return true;
            }
            return false;
        }
        void Recover(Resident a,float now)
        {
            a.site=null;
            a.blocked=Flat(a.goal-a.rig.root.position).normalized;
            a.avoidUntil=now+5;
            a.moving=false; a.speed=0;
            a.rig.mode=Recovery;
            a.decision=now+Rand.Range(.82f,1.55f);
        }
        void Decide(Resident a,float now,float dist,Vector3 away)
        {
            var animal=a.rig;var s=animal.spec;var t=animal.root;
            a.thought=now+Rand.Range(.18f,.32f)*(dist>24?2.5f:1);
            Listen(a,now,dist);
            var sense=a.senses;
            sense.Observe(animal,body,hiker.eyes.transform.position,owner.wildlifeMap,travel,Sprinting,body.height<1.5f,now);
            Vector3 toward=Flat(sense.stimulus-t.position).normalized;
            bool close=dist<s.playerSpace;
            if(close) toward=-Flat(away).normalized;
            animal.look=Clamp(Vector3.SignedAngle(t.forward,toward,Vector3.up),-64,64);
            if(animal.mode==Recovery && now<a.decision) return;
            bool escape=animal.mode==Fleeing || animal.mode==Retreating;
            bool urgent=close || sense.level==3;
            if(a.moving && escape) return;
            if(now<a.nextChange && !urgent) return;
            if(!urgent && (a.moving || now<a.decision) && sense.level==0 && animal.mode!=Alert && animal.mode!=Cautious) return;
            if(!urgent && sense.level==0 && animal.mode!=Recovery && !a.moving)
            {
                a.site=null;
                if(Visit(a,now)) return;
                if(s.aquatic && now>a.nextDive && lake.DepthAt(t.position)>1.45f && Rand.value<.45f)
                {
                    a.nextDive=now+Rand.Range(24,54);
                    a.diveUntil=a.decision=now+Rand.Range(3.2f,5.5f);
                    animal.mode=Diving;animal.dive=1;return;
                }
            }
            Vector3 dir=t.forward;
            BehaviourMode mode;
            if(urgent)
            {
                mode=s.kind==WildKind.Moose || s.kind==WildKind.Bear || s.aquatic?Retreating:Fleeing;
                dir=-toward;
            }
            else if(sense.level>=2) mode=Alert;
            else if(sense.level==1)
            {
                mode=s.kind==WildKind.Bear && !sense.visible && dist>s.playerSpace*1.6f?Investigating:Cautious;
                dir=toward;
            }
            else if(animal.mode==Recovery)
            {
                mode=Traveling;
                dir=s.aquatic?Flat(new Vector3(20,0,6)-t.position).normalized:Quaternion.Euler(0,95*a.side,0)*t.forward;
            }
            else
            {
                float roll=Rand.value;
                var habitat=HabitatAt(t.position);
                bool graze=s.kind!=WildKind.Whitetail || habitat==Habitat.Clearing;
                if(s.aquatic) mode=roll<.72f?Traveling:Idle;
                else if(s.kind==WildKind.Bear && habitat==Habitat.Clearing && roll>s.rest) mode=Traveling;
                else mode=roll<s.rest?Resting:graze && roll<s.rest+s.feed?
                    (Shore(t.position.x,t.position.z)<1.45f && s.kind!=WildKind.Squirrel?Drinking:Foraging):
                    roll<.85f?Traveling:roll<.94f?Investigating:Idle;
                dir=Quaternion.Euler(0,Rand.Range(-68,68),0)*t.forward;
            }
            if(mode==animal.mode && (a.moving || now<a.decision)) return;
            a.site=null;animal.dive=0;
            animal.mode=mode;a.nextChange=now+Rand.Range(.85f,1.45f);
            a.decision=now+Rand.Range(2.1f,6.2f);
            if(mode!=Traveling && mode!=Investigating && mode!=Retreating && mode!=Fleeing)
            {
                // Coast to a stop along the already checked path.
                if(a.moving) a.distance=Min(a.distance,a.travelled+a.speed*a.speed/(2*s.acceleration)+s.stoppingDistance);
                return;
            }
            if(dir.sqrMagnitude<.1f) dir=t.forward;
            float length=Rand.Range(2.3f,5.4f)*(mode==Fleeing?1.45f:1);
            if(!Route(a,dir,length,now)) Recover(a,now);
        }
        float AdvanceResident(Resident a,float dt,float now)
        {
            if(!a.moving || dt<=0) return 0;
            var animal=a.rig; var s=animal.spec; var t=animal.root;
            if(now>=a.check)
            {
                if(Flat(t.position-a.sample).sqrMagnitude<.012f){Recover(a,now);return 0;}
                a.sample=t.position;a.check=now+1.45f;
            }
            float remaining=a.distance-a.travelled-s.stoppingDistance;
            if(remaining<=.003f)
            {
                a.moving=false;a.speed=0;
                if(a.site!=null){UseSite(a,now);return 0;}
                if(animal.mode!=Alert && animal.mode!=Cautious)
                {a.decision=now+Rand.Range(.65f,1.45f); animal.mode=Idle;}
                return 0;
            }
            float factor=animal.mode switch { Fleeing=>3,Retreating=>1.55f,Investigating=>.55f,_=>1 };
            float limit=a.backing?.65f:s.speed*factor*a.variation;
            if(s.aquatic) limit*=1+.16f*Sin(now*.83f+a.variation*25);
            else if(s.wadeDepth>0 && t.position.y<lake.SurfaceHeight) limit*=.62f;
            if(a.travelled<a.curve && a.bend!=0) limit=Min(limit,s.turnRate*Deg2Rad*s.turnRadius);
            float target=Min(limit,Sqrt(2*s.acceleration*remaining));
            a.speed=MoveTowards(a.speed,target,s.acceleration*dt);
            float step=Min(remaining,a.speed*dt);
            if(a.bend!=0 && a.travelled<a.curve) step=Min(step,s.turnRate*Deg2Rad*s.turnRadius*dt);
            if(!PathStep(a,t.position,a.travelled,step,out var next)){Recover(a,now);return 0;}
            a.travelled+=step;
            animal.SetPose(next,Quaternion.Euler(0,Heading(a,a.travelled),0));
            return step/dt;
        }
        Habitat TerrainAt(Vector3 p,int cover)
        {
            float bank=Shore(p.x,p.z);
            if(p.y>Ground(p.x,p.z).y+4) return Habitat.Sky;
            if(bank<0) return bank< -2.5f?Habitat.Lake:Habitat.Shallows;
            if(bank<2) return Habitat.Shore;
            if(bank<6 && p.z>4) return Habitat.Marsh;
            if(p.y>3.3f) return Habitat.Rock;
            return cover>=2?Habitat.Woods:Habitat.Clearing;
        }
        bool PlaceAnimal(AnimalProfile s,bool test,Vector3? near=null)
        {
            int count=0;
            foreach(var r in residents) if(r.awake && r.rig.spec==s) count++;
            if(count>=s.populationLimit) return false;
            bool swims=s.aquatic;
            var eye=hiker.eyes.transform;
            for(int i=0;i<75;i++)
            {
                var point=near??(swims?new Vector3(20,0,6):transform.position);
                float r=near.HasValue?Rand.Range(2,5):swims?Rand.Range(5,12):Rand.Range(test?5:16,test?11:38);
                // Prefer a visible test subject, then search the sides and back
                // when the test camera faces an obstacle or open water.
                float yaw=(test && i<18?eye.eulerAngles.y+Rand.Range(-27,27):Rand.value*360)*Deg2Rad;
                var p=Ground(point.x+Sin(yaw)*r,point.z+Cos(yaw)*r);
                if(Abs(p.x)>39 || Abs(p.z)>43 || !GroundPoint(s,ref p) || !Room(null,s,p)) continue;
                if(!test && ((HabitatAt(p)&s.habitat)==0 || Flat(transform.position-p).magnitude<s.minimumPlayerDistance)) continue;
                bool crowded=false;
                foreach(var other in residents)
                    if(other.awake && Flat(other.rig.root.position-p).magnitude<Max(s.minimumSeparation,other.rig.spec.minimumSeparation)) crowded=true;
                if(crowded) continue;

                if(!test && Vector3.Dot(eye.forward,(p-eye.position).normalized)>.4f) continue;
                if(swims) p.y=lake.SurfaceHeight;
                Resident a=null;
                foreach(var other in residents) if(!other.awake && other.rig.spec==s){a=other;break;}
                if(a==null){a=new Resident{rig=new Animal(owner,s)}; residents.Add(a);}
                a.nextCall=Time.time+Rand.Range(3,14); a.awake=true; a.rig.root.gameObject.SetActive(true);
                a.soundAt=0;a.lastSoundMode=Idle;a.diveUntil=0;
                a.variation=Rand.Range(.88f,1.12f);a.nextSite=a.nextDive=Time.time+Rand.Range(3,9);
                a.site=null;a.rig.dive=0;
                a.senses.Reset(Time.time);a.nextChange=0;
                a.rig.SetPose(p,Quaternion.Euler(0,Rand.Range(0,360),0));
                a.side=Rand.value<.5f?-1:1;
                a.moving=false; a.speed=a.avoidUntil=0;
                a.decision=Time.time+Rand.Range(.5f,2.4f);a.thought=0; a.lastPose=Time.time;
                a.rig.mode=Idle; a.rig.Pose(.01f,0);
                if(test) Say("Field check   /   "+s.kind);
                if(!test && !near.HasValue)
                    for(int j=1;j<s.group && Rand.value<.58f;j++) if(!PlaceAnimal(s,false,p)) break;
                return true;
            }
            return false;
        }
        #if UNITY_EDITOR
        public Transform SampleAnimal(int index,Vector3 location,float dt)
        {
            var spec=Settings.ecology.profiles[index];
            Resident found=null;
            foreach(var r in residents) if(r.rig.spec==spec) {found=r;break;}
            if(found==null)
            {
                found=new Resident{rig=new Animal(owner,spec)};
                residents.Add(found);
            }
            found.awake=true;
            var animal=found.rig;
            animal.root.gameObject.SetActive(true);
            animal.SetPose(location,Quaternion.identity);
            animal.mode=Traveling;
            animal.Pose(dt,spec.speed);
            return animal.root;
        }
#endif
        void Survey(float dt)
        {
            var env=Settings.ecology;
            if(OnRiver || env.density==Density.Off || env.profiles.Length==0)
            {
                foreach(var resident in residents) if(resident.awake)
                {resident.awake=false;resident.rig.root.gameObject.SetActive(false);}
                return;
            }
            if(Blocked) return;
            float now=Time.time,hour=State.Clock/60f;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(UnityEngine.InputSystem.Keyboard.current?.f8Key.wasPressedThisFrame==true)
            {
                int shown=0;
                foreach(var a in residents){a.awake=false;a.rig.root.gameObject.SetActive(false);}
                foreach(var s in env.profiles) if(PlaceAnimal(s,true)) shown++;
                Say("Field check   /   "+shown+" species placed");
            }
            else if(UnityEngine.InputSystem.Keyboard.current?.f7Key.wasPressedThisFrame==true)
            {
                var s=env.profiles[testIndex++%env.profiles.Length];
                foreach(var a in residents) if(a.rig.spec==s){a.awake=false;a.rig.root.gameObject.SetActive(false);}
                if(!PlaceAnimal(s,true)) Say("No clear habitat");
            }
#endif
            ForestVoices(now,hour);
            if(now>=survey)
            {
                survey=now+12;
                foreach(var s in env.profiles)
                {
                    bool exists=false;
                    foreach(var a in residents) if(a.awake && a.rig.spec==s) exists=true;
                    bool active=s.start<s.end?hour>=s.start && hour<s.end:hour>=s.start || hour<s.end;
                    if(!exists && active && Rand.value<s.chance*(int)env.density*.5f*env.spawnScale)
                        PlaceAnimal(s,false);
                }

            }
            foreach(var a in residents)
            {
                if(!a.awake) continue;
                var animal=a.rig; var t=animal.root; var s=animal.spec;
                var away=t.position-transform.position;
                float d=away.magnitude;
                bool dormant=s.start<s.end?hour<s.start || hour>=s.end:hour<s.start && hour>=s.end;
                if(d>62 || dormant && d>25 && Vector3.Dot(hiker.eyes.transform.forward,away)<0)
                { t.gameObject.SetActive(false); a.awake=false; continue; }
                if(d>44) continue;
                if(d>25 && now-a.lastPose<.11f) continue;
                float elapsed=d>25?Min(.17f,now-a.lastPose):dt;
                if(now>=a.diveUntil) animal.dive=0;
                if(now>=a.thought) Decide(a,now,d,away);
                float v=AdvanceResident(a,Min(.17f,elapsed),now);
                animal.Pose(elapsed,v,a.backing);a.lastPose=now;
            }
        }
    }
}
