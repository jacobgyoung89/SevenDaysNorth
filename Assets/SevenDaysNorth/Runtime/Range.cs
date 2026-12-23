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
        public Density density=Density.Normal;
        public AnimalProfile[] profiles={
            new AnimalProfile(WildKind.Whitetail,Habitat.Woods|Habitat.Clearing|Habitat.Shore,.84f,22,1,2),
            new AnimalProfile(WildKind.Squirrel,Habitat.Woods|Habitat.Rock|Habitat.Clearing,.76f,9,.7f,2){callSeconds=17},
            new AnimalProfile(WildKind.Loon,Habitat.Shallows,.56f,15,.88f){end=23},
            new AnimalProfile(WildKind.Moose,Habitat.Marsh|Habitat.Shore,.8f,24,.065f){caution=1.28f},
            new AnimalProfile(WildKind.Bear,Habitat.Woods|Habitat.Rock,.7f,29,.018f){caution=1.43f,feed=.68f}
        };
    }
    public sealed partial class Backpack
    {
        sealed class Resident
        {
            internal AudioSource source;
            internal Animal rig;
            internal float thought,decision,angle,speed,lastPose,nextCall;
            internal bool awake;
        }
        readonly System.Collections.Generic.List<Resident> residents=new();
        readonly Collider[] vicinity=new Collider[24];
        int testIndex;
        float survey,forestCall=12;
        AudioSource distantCall;
        bool firstSurvey=true;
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
        bool Free(Vector3 p,float radius,out int cover)
        {
            cover=0;
            int n=Physics.OverlapSphereNonAlloc(p,3,vicinity,~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<n;i++)
            {
                var c=vicinity[i];
                if(c==lake.bed || c==body) continue;
                if(c.bounds.SqrDistance(p+Vector3.up*radius)<radius*radius) return false;
                cover++;
            }
            return n<vicinity.Length;
        }
        Habitat TerrainAt(Vector3 p,int cover)
        {
            float bank=Shore(p.x,p.z);
            if(p.y>Ground(p.x,p.z).y+4) return Habitat.Sky;
            if(bank<0) return Habitat.Shallows;
            if(bank<2) return Habitat.Shore;
            if(bank<6 && p.z>4) return Habitat.Marsh;
            if(p.y>3.3f) return Habitat.Rock;
            return cover>=2?Habitat.Woods:Habitat.Clearing;
        }
        bool PlaceAnimal(AnimalProfile s,bool test,Vector3? near=null)
        {
            bool swims=s.kind==WildKind.Loon;
            var eye=hiker.eyes.transform;
            for(int i=0;i<75;i++)
            {
                var point=near??(swims?new Vector3(20,0,6):transform.position);
                float r=near.HasValue?Rand.Range(2,5):swims?Rand.Range(5,12):Rand.Range(test?5:16,test?11:38);
                float yaw=(test?eye.eulerAngles.y+Rand.Range(-27,27):Rand.value*360)*Deg2Rad;
                var p=Ground(point.x+Sin(yaw)*r,point.z+Cos(yaw)*r);
                if(Abs(p.x)>39 || Abs(p.z)>43 || !Free(p,.68f,out int trees)) continue;
                if(!test && (TerrainAt(p,trees)&s.habitat)==0) continue;
                if(swims!=(p.y<-.16f) || !swims && p.y<.1f) continue;
                if(!test && !firstSurvey && Vector3.Dot(eye.forward,(p-eye.position).normalized)>.45f) continue;
                if(swims) p.y=lake.SurfaceHeight;
                Resident a=null;
                foreach(var other in residents) if(!other.awake && other.rig.spec==s){a=other;break;}
                if(a==null){a=new Resident{rig=new Animal(owner,s)}; residents.Add(a);}
                a.nextCall=Time.time+Rand.Range(3,14); a.awake=true; a.rig.root.gameObject.SetActive(true);
                a.rig.root.position=p; a.angle=eye.eulerAngles.y+105;
                a.decision=a.thought=0; a.lastPose=Time.time;
                a.rig.mode=Foraging; a.rig.Pose(.01f,0);
                if(test) Say("Field check   /   "+s.kind);
                if(!test && !near.HasValue && s.group>1 && Rand.value<.58f) PlaceAnimal(s,false,p);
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
            var animal=found.rig;
            animal.root.gameObject.SetActive(true);
            animal.root.SetPositionAndRotation(location,Quaternion.identity);
            animal.mode=Traveling;
            animal.Pose(dt,spec.speed);
            return animal.root;
        }
#endif
        void Survey(float dt)
        {
            var env=Settings.ecology;
            if(Blocked || env.density==Density.Off || env.profiles.Length==0) return;
            float now=Time.time,hour=State.Clock/60f;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if(UnityEngine.InputSystem.Keyboard.current?.f7Key.wasPressedThisFrame==true)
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
                    if(!exists && hour>=s.start && hour<s.end && Rand.value<s.chance*(int)env.density*.5f)
                        PlaceAnimal(s,false);
                }
                firstSurvey=false;
            }
            foreach(var a in residents)
            {
                if(!a.awake) continue;
                var animal=a.rig; var t=animal.root; var s=animal.spec;
                var away=t.position-transform.position;
                float d=away.magnitude;
                if(d>62 || (hour<s.start || hour>=s.end) && d>25 && Vector3.Dot(hiker.eyes.transform.forward,away)<0)
                { t.gameObject.SetActive(false); a.awake=false; continue; }
                if(d>44) continue;
                if(d>25 && now-a.lastPose<.11f) continue;
                float elapsed=d>25?Min(.17f,now-a.lastPose):dt;
                bool swims=s.kind==WildKind.Loon;
                if(now>=a.thought)
                {
                    a.thought=now+(d>24?.75f:.2f);
                    Listen(a,now,d);
                    var head=animal.neck.position;
                    bool sees=Vector3.Dot(t.forward,away.normalized)<.5f && focus.ClearTo(head);
                    float noise=Sprinting?1.45f:travel>.18f?.8f:.12f;
                    float reach=s.range*s.caution*Max(noise*s.hearing,sees?s.sight:0)*(body.height<1.5f?.55f:1);
                    if(d<Max(2,reach))
                    {
                        animal.mode=d<reach*.53f || d<3?Fleeing:d<reach*.78f?Retreating:Alert;
                        a.angle=Atan2(away.x,away.z)*Rad2Deg+(animal.mode==Alert?180:0);
                        a.decision=now+2;
                    }
                    else if(now>a.decision)
                    {
                        a.decision=now+Rand.Range(3,9);
                        float roll=Rand.value;
                        animal.mode=roll<s.rest?Resting:roll<s.rest+s.feed?
                            (Shore(t.position.x,t.position.z)<.8f && !swims?Drinking:Foraging):
                            roll<.85f?Traveling:roll<.94f?Investigating:Idle;
                        a.angle+=Rand.Range(-95,95);
                    }
                    float factor=animal.mode switch { Fleeing=>3,Retreating=>1.55f,Traveling=>1,Investigating=>.55f,_=>0 };
                    a.speed=s.speed*factor;
                }
                t.rotation=Quaternion.RotateTowards(t.rotation,Quaternion.Euler(0,a.angle,0),elapsed*145);
                float v=a.speed*Clamp01(Vector3.Dot(t.forward,Quaternion.Euler(0,a.angle,0)*Vector3.forward)*2);
                if(v>0)
                {
                    var q=t.position+t.forward*(elapsed*v);
                    q=Ground(q.x,q.z);
                    if(swims) q.y=lake.SurfaceHeight;
                    if(Abs(q.x)>41 || Abs(q.z)>45 || (swims?Shore(q.x,q.z)>-.5f:q.y<.04f) ||
                        Abs(q.y-t.position.y)>elapsed*v*.85f || !Free(q,.46f,out _))
                    { a.angle+=110; a.speed=v=0; a.decision=now+.55f; }
                    else t.position=q;
                }
                animal.Pose(elapsed,v);a.lastPose=now;
            }
        }
    }
}
