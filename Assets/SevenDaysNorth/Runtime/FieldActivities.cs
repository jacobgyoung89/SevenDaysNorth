using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.Northwoods;
using static SevenDaysNorth.BehaviourMode;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        sealed class Place
        {
            public Vector3 point;
            public Activity use;
            public float radius;
            public WildlifePoint manual;
        }
        readonly System.Collections.Generic.List<Place> places=new();
        WildlifeHabitat[] regions;
        void ReadHabitat()
        {
            regions=FindObjectsByType<WildlifeHabitat>();
            foreach(var site in FindObjectsByType<WildlifePoint>())
                places.Add(new Place{point=site.transform.position,use=site.activity,radius=site.radius,manual=site});
            // Sample broad clearings and shoreline strips once per generated walk.
            for(int x=-38;x<=38;x+=6)
            for(int z=-41;z<=41;z+=6)
            {
                var p=Ground(x,z);
                if(p.y<.05f) continue;
                var habitat=HabitatAt(p);
                Activity use=habitat==Habitat.Clearing?Activity.Graze:habitat==Habitat.Rock?Activity.Observe:Activity.Rest;
                places.Add(new Place{point=p,use=use,radius=2.25f});
            }
            for(int i=0;i<48;i++)
            {
                float angle=i*PI/24;
                for(float r=.78f;r<1.28f;r+=.025f)
                {
                    var p=Ground(20+12*r*Cos(angle),6+17*r*Sin(angle));
                    float bank=Shore(p.x,p.z);
                    if(bank<-.85f || bank>1.45f) continue;
                    if(bank<-.51f || bank>.97f)
                        places.Add(new Place{point=p,use=bank<0?Activity.Wade:Activity.Drink,radius=.9f});
                }
            }
            int stride=Max(1,owner.brush.Count/200);
            for(int i=0;i<owner.brush.Count;i+=stride)
                places.Add(new Place{point=owner.brush[i],radius=2.1f,use=Activity.Forage});
        }
        Habitat HabitatAt(Vector3 p)
        {
            foreach(var zone in regions) if(zone && zone.isActiveAndEnabled && zone.Contains(p)) return zone.habitat;
            int count=Physics.OverlapSphereNonAlloc(p,3,vicinity,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            int trees=0;
            for(int i=0;i<count;i++) if(vicinity[i].name=="Bole") trees++;
            return TerrainAt(p,trees);
        }
        bool CanUse(Resident a,Place site)
        {
            var s=a.rig.spec;
            if(site.manual && (!site.manual.isActiveAndEnabled || !site.manual.Accepts(s.kind))) return false;
            if(site.use==Activity.Graze && s.kind!=WildKind.Whitetail ||
                site.use==Activity.Wade && s.wadeDepth<=0 ||
                site.use==Activity.Forage && s.kind==WildKind.Whitetail ||
                site.use==Activity.Drink && s.kind==WildKind.Squirrel) return false;
            int free=site.manual?site.manual.capacity:1;
            foreach(var other in residents)
                if(other.awake && other!=a && other.site==site && --free<=0) return false;
            return true;
        }
        bool AtSite(Resident a,Place site,Vector3 point)
        {
            float bank=Shore(point.x,point.z);
            if(site.use==Activity.Drink && (bank<0 || bank>1.6f) ||
                site.use==Activity.Wade && lake.DepthAt(point)<.04f) return false;
            if(site.use==Activity.Graze && HabitatAt(point)!=Habitat.Clearing) return false;
            if(Flat(site.point-point).sqrMagnitude>site.radius*site.radius) return false;
            foreach(var other in residents)
            {
                if(other==a || !other.awake || other.site==null) continue;
                float gap=a.rig.spec.radius+other.rig.spec.radius+.25f;
                if(Flat((other.moving?other.goal:other.rig.root.position)-point).sqrMagnitude<gap*gap) return false;
            }
            return true;
        }
        void UseSite(Resident a,float now)
        {
            var site=a.site;
            if(site==null || !AtSite(a,site,a.rig.root.position))
            {a.site=null;a.rig.mode=Idle;a.decision=now+1;return;}
            a.rig.mode=site.use switch {
                Activity.Rest=>Resting, Activity.Drink=>Drinking, Activity.Observe=>Idle,
                Activity.Wade=>Drinking, _=>Foraging };
            Vector2 hold=site.manual?site.manual.seconds:new Vector2(4,10);
            a.decision=now+Random.Range(hold.x,hold.y);
            a.nextChange=now+.6f;
            a.nextSite=a.decision+Random.Range(2,6);
        }
        bool Visit(Resident a,float now)
        {
            var s=a.rig.spec;var t=a.rig.root;
            if(s.aquatic || now<a.nextSite || a.moving) return false;
            a.nextSite=now+Random.Range(3,6);
            Place chosen=null;
            float best=100;
            foreach(var site in places)
            {
                var delta=Flat(site.point-t.position);
                if(delta.sqrMagnitude>64 || !CanUse(a,site)) continue;
                bool preferred=site.use==Activity.Forage && s.kind==WildKind.Bear ||
                    site.use==Activity.Graze && s.kind==WildKind.Whitetail ||
                    (site.use==Activity.Drink || site.use==Activity.Wade) && s.kind==WildKind.Moose;
                float score=delta.magnitude*(preferred?.44f:1)+Random.value*3-(site.manual?5:0);
                if(score<best){chosen=site;best=score;}
            }
            if(chosen==null) return false;
            if(AtSite(a,chosen,t.position)){a.site=chosen;UseSite(a,now);return true;}
            // Accept only a checked curved route whose stopping point is inside the site.
            var diff=Flat(chosen.point-t.position);
            a.yaw=t.eulerAngles.y;a.backing=false;
            float angle=Vector3.SignedAngle(t.forward,diff,Vector3.up);
            for(int i=0;i<4;i++)
            {
                a.bend=Clamp(angle*(i%2==0?1:1.35f),-180,180);
                a.curve=Max(.75f,1.5f*Abs(a.bend)*Deg2Rad*s.turnRadius);
                float distance=Max(.1f,diff.magnitude-(i<2?0:chosen.radius*.76f));
                if(!PathStep(a,t.position,0,distance,out var end) || !AtSite(a,chosen,end)) continue;
                a.distance=distance+s.stoppingDistance;a.travelled=0;a.goal=end;
                a.sample=t.position;a.check=now+2.5f;a.moving=true;a.site=chosen;
                a.rig.mode=Traveling;a.nextChange=now+.7f;
                return true;
            }
            return false;
        }
    }
}
