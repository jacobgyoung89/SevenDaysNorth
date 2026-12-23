#if UNITY_EDITOR
using UnityEngine;
using static UnityEngine.Vector3;
using static SevenDaysNorth.BehaviourMode;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        void CheckEncounters()
        {
            void Check(bool ok,string label)
            {
                if(!ok) throw new System.Exception("Encounter "+label);
            }
            void PlayerAt(Vector3 p)
            {
                body.enabled=false;
                transform.position=Northwoods.Ground(p.x,p.z)+up*.075f;
                body.enabled=true;
                hiker.eyes.transform.localPosition=up*1.65f;
                Physics.SyncTransforms();
            }
            var obstruction=owner.Box("Sight test",zero,new Vector3(1,4,.3f));
            obstruction.SetActive(false);
            foreach(var kind in new[]{WildKind.Moose,WildKind.Bear,WildKind.Whitetail})
            {
                var s=System.Array.Find(Settings.ecology.profiles,x=>x.kind==kind);
                var a=new Resident{rig=new Animal(owner,s),awake=true,side=1};
                residents.Add(a);
                var rig=a.rig;
                var t=rig.root;
                Vector3 origin=zero;
                bool found=false;
                PlayerAt(Northwoods.Spawn);
                for(float z=-19;z<23 && !found;z+=1)
                {
                    origin=Northwoods.Ground(Northwoods.Trail(z),z);
                    rig.SetPose(origin,Quaternion.identity);
                    if(Room(a,s,origin) && Segment(a,forward,3.6f,out _) && Segment(a,back,1.5f,out _)) found=true;
                }
                Check(found,"clear corridor "+kind);
                Check(Route(a,forward,3.5f,0),"initial route");
                for(int i=0;i<6;i++) AdvanceResident(a,.05f,i*.05f);
                Check(t.position.z>origin.z,"moving before interception");
                PlayerAt(origin+forward*3.55f);
                for(int i=6;i<150 && a.moving;i++)
                {
                    AdvanceResident(a,.05f,i*.05f);
                    Check(Flat(t.position-transform.position).magnitude>s.radius+body.radius,"late interception "+kind);
                }
                Check(!a.moving && rig.mode==Recovery,"stop for player "+kind);
                rig.SetPose(origin,Quaternion.identity);
                a.avoidUntil=0;
                rig.mode=Traveling;
                PlayerAt(origin+forward*3);
                Check(!Physics.GetIgnoreLayerCollision(body.gameObject.layer,t.gameObject.layer),"matrix");
                Check(!Segment(a,forward,3.5f,out _),"player clearance");
                Check(Route(a,forward,3.5f,0),"detour");
                for(int i=0;i<180 && a.moving;i++)
                {
                    AdvanceResident(a,.05f,i*.05f);
                    Check(Flat(t.position-transform.position).magnitude>s.radius+body.radius,"approach "+kind);
                }
                rig.SetPose(origin,Quaternion.identity);
                PlayerAt(origin+forward*2.4f);
                for(int i=0;i<40;i++) body.Move(back*.095f+down*.02f);
                float gap=Flat(transform.position-origin).magnitude;
                Check(gap>.55f && gap<1.65f && transform.position.z>origin.z,"controller "+kind+" gap "+gap);
                Debug.Log("North QA controller blocked by "+kind+" at "+gap);
                PlayerAt(origin+forward*3);
                var sense=a.senses;
                void Observe(float now,float speed,bool low)=>sense.Observe(rig,body,hiker.eyes.transform.position,owner.wildlifeMap,speed,speed>4,low,now);
                sense.Reset(0);Observe(.5f,1,true);
                Check(sense.visible,"clear sight");
                float quiet=sense.awareness;
                sense.Reset(0);Observe(.5f,5,false);
                Check(sense.awareness>quiet,"running vs crouch");
                obstruction.transform.position=origin+forward*1.5f+up;
                obstruction.SetActive(true);Physics.SyncTransforms();
                sense.Reset(0);Observe(.5f,0,false);
                Check(!sense.visible,"occluded");
                obstruction.SetActive(false);
                rig.SetPose(origin,Quaternion.LookRotation(back));
                sense.Reset(0);Observe(.5f,5,false);
                Check(!sense.visible && sense.awareness>0,"hearing behind");
                float heard=sense.awareness;
                WildlifeNoise(transform.position,1);
                Observe(.8f,0,false);
                Check(sense.awareness>heard && !sense.visible,"noise event");
                rig.SetPose(origin,Quaternion.identity);
                a.moving=false;a.speed=0;a.decision=a.nextChange=a.avoidUntil=0;
                rig.mode=Foraging;
                sense.Reset(0);
                Decide(a,.5f,3,origin-transform.position);
                Check(sense.awareness>0 && rig.mode==(kind==WildKind.Whitetail?Fleeing:Retreating),"response "+kind+" "+rig.mode);
                PlayerAt(new Vector3(-39,0,-41));
                a.moving=false;rig.mode=Alert;
                for(int i=1;i<=25;i++) Decide(a,i,52,origin-transform.position);
                Check(sense.level==0 && sense.awareness==0 && rig.mode!=Alert,"calm");
                a.awake=false;t.gameObject.SetActive(false);
            }
            Debug.Log("North QA player avoidance, posture, occlusion, hearing, reactions and calming passed");
        }
        void CheckFieldLife()
        {
            void Test(bool ok,string name){if(!ok)throw new System.Exception("Field "+name);}
            var deer=residents.Find(r=>r.rig.spec.kind==WildKind.Whitetail);

            var moose=residents.Find(r=>r.rig.spec.kind==WildKind.Moose);
            var bird=residents.Find(r=>r.rig.spec.kind==WildKind.Loon);
            var water=new Vector3(20,0,6);
            Test(!GroundPoint(moose.rig.spec,ref water),"deep moose");
            bool wade=false;
            foreach(var p in places) if(p.use==Activity.Wade)
            {
                var q=p.point;
                if(GroundPoint(moose.rig.spec,ref q) && !GroundPoint(deer.rig.spec,ref q)){wade=true;break;}
            }
            Test(wade,"shallows");
            bird.rig.SetPose(new Vector3(20,0,6),Quaternion.identity);
            bird.rig.dive=1;bird.rig.Pose(1,0);
            Test(bird.rig.body.position.y<-.5f,"dive");
            bird.rig.dive=0;bird.rig.Pose(1,0);
            Test(bird.rig.body.position.y>0,"surface");
            bool visited=false;
            deer.awake=true;deer.rig.root.gameObject.SetActive(true);
            foreach(var site in places)
            {
                if(site.use!=Activity.Graze || site.manual) continue;
                var p=site.point-Vector3.forward*3;
                if(!GroundPoint(deer.rig.spec,ref p) || !Room(deer,deer.rig.spec,p)) continue;
                deer.rig.SetPose(p,Quaternion.identity);
                deer.nextSite=0;deer.moving=false;deer.site=null;
                if(!Visit(deer,100) || !deer.moving) continue;
                Test(!CanUse(new Resident{rig=deer.rig},deer.site),"reservation");
                for(int i=1;i<400 && deer.moving;i++) AdvanceResident(deer,.05f,100+i*.05f);
                if(deer.site!=null && !deer.moving){visited=true;break;}
            }
            Test(visited,"reachable site");
            deer.awake=false;deer.rig.root.gameObject.SetActive(false);
            PlayerAtLake();
            Test(PlaceAnimal(bird.rig.spec,true),"test loon");
            Test(!PlaceAnimal(bird.rig.spec,true),"loon population limit");
            var swimmer=residents.Find(r=>r.awake && r.rig.spec.aquatic);
            AnimalSound(swimmer,Time.time+30,10);
            Test(swimmer.source && swimmer.source.spatialBlend==1,"spatial source");
            Debug.Log("North QA wading, dive, surface, reserved activity, population and spatial audio passed");
            void PlayerAtLake()
            {
                body.enabled=false;
                transform.position=Northwoods.Ground(7,6)+up*.075f;
                body.enabled=true;
                Physics.SyncTransforms();
            }
        }

        // Only run at the end of the editor scene suite. Use the actual terrain,
        // population controller, moving collision checks and generated tree boxes.
        public void CheckRoutes()
        {
            void Require(bool ok,string label)
            {
                if(!ok) throw new System.Exception("Wildlife "+label);
            }
            foreach(var r in residents) {r.awake=false;r.rig.root.gameObject.SetActive(false);}
            Resident Make(WildKind kind)
            {
                var s=System.Array.Find(Settings.ecology.profiles,x=>x.kind==kind);
                var a=new Resident{rig=new Animal(owner,s),awake=true,side=1};
                residents.Add(a);
                return a;
            }
            void Walk(Resident a,float start)
            {
                var t=a.rig.root;
                var initial=t.position;
                for(int i=1;i<=230 && a.moving;i++)
                {
                    var old=t.position;
                    var turn=t.rotation;
                    AdvanceResident(a,.05f,start+i*.05f);
                    var p=t.position;
                    Require(GroundPoint(a.rig.spec,ref p) && Room(a,a.rig.spec,p),"clearance");
                    Require(Quaternion.Angle(turn,t.rotation)*Mathf.Deg2Rad*a.rig.spec.turnRadius<=Flat(old-p).magnitude+.002f,"turn radius");
                    Require(Flat(old-p).magnitude<.2f && Quaternion.Angle(turn,t.rotation)<=a.rig.spec.turnRate*.05f+.1f,"motion bounds");
                }
                Require(!a.moving && Flat(initial-t.position).magnitude>.75f,"progress "+a.rig.spec.kind);
                var stopped=t.rotation;
                for(int i=0;i<35;i++) AdvanceResident(a,.05f,start+12+i*.05f);
                Require(stopped==t.rotation,"idle rotation");
            }
            var deer=Make(WildKind.Whitetail);
            var at=deer.rig.root;
            bool tested=false;
            foreach(var tree in owner.GetComponentsInChildren<BoxCollider>())
            {
                if(tree.name!="Bole") continue;
                var p=tree.bounds.center-left*2;
                if(!GroundPoint(deer.rig.spec,ref p) || !Room(deer,deer.rig.spec,p)) continue;
                at.position=p;
                if(Segment(deer,left,2,out _) || !Route(deer,left,3,0)) continue;
                Require(Mathf.Abs(deer.goal.z-p.z)>.3f || deer.goal.x>p.x,"tree detour");
                Walk(deer,0);tested=true;break;
            }
            Require(tested,"tree case");
            deer.awake=false;
            var bird=Make(WildKind.Loon);
            var b=bird.rig.root;
            var water=new Vector3(20,0,6);
            for(int i=0;i<100;i++)
            {
                var next=water+left*.14f;
                if(!GroundPoint(bird.rig.spec,ref next) || !Room(bird,bird.rig.spec,next)) break;
                water=next;
            }
            b.position=water;
            Require(!Segment(bird,left,3,out _) && Route(bird,left,3,0),"shore turn");
            Walk(bird,0);
            var other=Make(WildKind.Loon);
            b.SetPositionAndRotation(new Vector3(17,lake.SurfaceHeight,6),Quaternion.LookRotation(right));
            other.rig.root.rotation=Quaternion.LookRotation(left);
            other.rig.root.position=b.position+right*5;
            Require(Route(bird,right,3.45f,20) && Route(other,left,3.45f,20),"opposing routes");
            for(int i=0;i<150;i++)
            {
                AdvanceResident(bird,.05f,20+i*.05f);
                AdvanceResident(other,.05f,20+i*.05f);
                Require(Room(bird,bird.rig.spec,b.position),"animal separation");
            }
            var stuck=bird.rig.mode==Recovery?bird:other;
            Require(stuck.rig.mode==Recovery,"blocked recovery");
            float retry=stuck.decision;
            var away=stuck.rig.root.position-transform.position;
            Decide(stuck,retry-.1f,100,away);
            Require(!stuck.moving,"cooldown");
            Decide(stuck,retry+.1f,100,away);
            Require(stuck.moving,"alternate route");
            Walk(stuck,retry+.1f);
            stuck.moving=true;stuck.goal=stuck.rig.root.position+right*2;
            stuck.check=50;stuck.sample=stuck.rig.root.position;
            AdvanceResident(stuck,.02f,51);
            Require(stuck.rig.mode==Recovery && !stuck.moving,"progress timeout");
            bird.awake=other.awake=false;
            bird.rig.root.gameObject.SetActive(false); other.rig.root.gameObject.SetActive(false);
            CheckEncounters();
            CheckFieldLife();
            Debug.Log("North QA tree, shore, opposing traffic, idle, cooldown and recovery passed");
        }
    }
}
#endif
