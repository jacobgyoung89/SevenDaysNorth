using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        public CampState Camp=>State.camp;
        readonly CampPoint[] points=new CampPoint[4];
        readonly Collider[] obstacles=new Collider[48];
        GameObject door,quilt;
        Transform shelterMesh;
        CampPoint preview,working;
        int rotationStep;
        static Gear Equipment(Site s)=>s==Site.Stove?Gear.Stove:s==Site.Fire?Gear.Fire:s==Site.Tent?Gear.Tent:Gear.Pack;
        Footprint plan;
        bool allowed;
        string problem;
        Job operation;
        readonly Job[] jobs=new Job[16];
        readonly string[] labels=new string[16];
        int options;
        public bool LockedInPlace=>Carrying || Afloat || ChangingSeat || Sitting || Action.Verb==FieldVerb.Camp || Camp.inside;
        public bool InvalidPreview=>preview && !allowed;
        public bool ContextOnly=>preview || Camp.inside;
        public Vector3 CabinEye=>Camp.At(Site.Tent)+up*.72f;
        public float Carried=>load;

        GameObject Art(string title,Craft model,Transform parent)
        {
            var go=owner.Draw(title,model.f,false);
            go.transform.SetParent(parent,false);
            return go;
        }
        CampPoint MakeSite(Site type,Craft art,Vector3 size,int index=0)
        {
            var go=owner.Draw(type.ToString(),art.f,false);
            var box=go.AddComponent<BoxCollider>();
            box.size=size; box.center=up*(size.y*.5f);
            var point=go.AddComponent<CampPoint>();
            point.site=type; point.pack=this; point.index=index;
            if(type<=Site.Stove)
            {
                points[(int)type]=point;
                go.SetActive(false);
            }
            return point;
        }
        void BuildCamp()
        {
            var bag=new Craft(); bag.Rucksack();
            MakeSite(Site.Pack,bag,new Vector3(.44f,.7f,.45f));
            var tent=new Craft(); tent.Shelter();
            var t=owner.Box("Tent",zero,new Vector3(1.64f,1.26f,2.2f)).transform;
            t.GetComponent<BoxCollider>().center=up*.63f;
            var entrance=t.gameObject.AddComponent<CampPoint>();
            entrance.site=Site.Tent;
            entrance.pack=this;
            points[(int)Site.Tent]=entrance;
            shelterMesh=Art("Amber fly",tent,t).transform;
            t=shelterMesh;
            var flap=new Craft(); flap.Door(); door=Art("Zip entrance",flap,t);
            var bedroll=new Craft(); bedroll.Quilt(); quilt=Art("Down quilt",bedroll,t);
            BuildHearth();
            BuildKitchen();
            Seats();
            SyncCamp();
        }

        void SyncCamp()
        {
            for(int i=0;i<points.Length;i++)
            {
                var node=points[i];
                if(!node) continue;
                var spot=Camp.spots[i];
                node.gameObject.SetActive(spot.placed);
                node.GetComponent<Collider>().enabled=spot.placed;
                if(!spot.placed) continue;
                node.transform.SetPositionAndRotation(spot.point,Quaternion.Euler(0,spot.yaw,0));
                node.transform.localScale=one;
            }
            shelterMesh.localScale=one;
            KitchenView();
            foreach(var node in sticks) if(node) node.gameObject.SetActive((Camp.collected & (1<<node.index))==0);
            door.SetActive(!Camp.open);
            quilt.SetActive(Camp.bed);
            load=State.Weight(Kit);
        }

        public bool Suitable(Site site,Vector3 p,float yaw,out Vector3 anchor,out string why)
        {
            anchor=p;
            why="Find dry ground";
            bool tent=site==Site.Tent;
            float w=tent?.86f:site==Site.Fire?.54f:.26f,h=tent?1.13f:w;
            if(Abs(p.x)>40 || Abs(p.z)>44) return false;
            var rot=Quaternion.Euler(0,yaw,0);
            float low=100, high=-100;
            for(int x=-1;x<=1;x++) for(int z=-1;z<=1;z++)
            {
                var q=p+rot*new Vector3(w*x,0,h*z);
                if(Northwoods.Shore(q.x,q.z)<.68f ||
                    !lake.bed.Raycast(new Ray(new Vector3(q.x,12,q.z),down),out var hit,24)) return false;
                low=Min(low,hit.point.y); high=Max(high,hit.point.y);
                if(x==0 && z==0) anchor=hit.point;
            }
            why="Find flatter ground";
            if(high-low>(tent?.36f:site==Site.Stove?.105f:.21f)) return false;
            // Keep cookware level. The small base spans much less than the
            // obstacle footprint. Sink its lower rim into the local soil.
            if(site==Site.Stove) anchor.y+=.004f;
            else if(site==Site.Pack || site==Site.Fire) anchor.y=Mathf.Max(anchor.y,high-.08f);
            else anchor.y=high+.008f;
            why="Leave more space";
            int n=Physics.OverlapBoxNonAlloc(anchor+up*.75f,new Vector3(w,.77f,h),obstacles,rot,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(n>=obstacles.Length) return false;
            for(int i=0;i<n;i++) if(obstacles[i]!=lake.bed) return false;
            for(int i=0;i<points.Length;i++)
            {
                var other=(Site)i;
                if(!Camp.Out(other)) continue;
                float limit=Separation(site,other);
                var delta=Camp.At(other)-anchor;
                if(delta.x*delta.x+delta.z*delta.z<limit*limit) return false;
            }
            if(site==Site.Fire || tent || site==Site.Stove)
            {
                why="Clear of brush and fallen timber";
                foreach(var bush in owner.brush)
                {
                    var d=bush-anchor;
                    if(d.x*d.x+d.z*d.z<(tent?1.7f:site==Site.Fire?1.44f:.33f)) return false;
                }
                if(site==Site.Fire && Physics.CheckSphere(anchor+up*1.28f,1.14f,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                {
                    // Check only upright vegetation here. Sloped terrain can enter the sphere.
                    int hits=Physics.OverlapSphereNonAlloc(anchor+up*1.28f,1.14f,obstacles);
                    for(int i=0;i<hits;i++) if(obstacles[i].name=="Bole") return false;
                }
            }
            why=null;
            return true;
        }
        static float Separation(Site a,Site b)
        {
            bool tent=a==Site.Tent || b==Site.Tent;
            bool fire=a==Site.Fire || b==Site.Fire;
            return tent?(fire?3.6f:2.12f):fire?1.65f:.85f;
        }

        public void Preview(Site site)
        {
            if(Camp.Out(site)) { Locate(site); return; }
            if(OnRiver){Say("Return to the lake to set up camp.");return;}
            if(LockedInPlace || Blocked && panel!=Panel.Pack || hiker.Water.Wet) { Say("Stand on dry ground."); return; }
            Open(Panel.Walk);
            rotationStep=0;
            Equip(Equipment(site));
            preview=points[(int)site];
            preview.gameObject.SetActive(true);
            preview.GetComponent<Collider>().enabled=false;
            AimSite();
        }

        void Locate(Site site)
        {
            Vector3 d=Camp.At(site)-transform.position;
            Say($"{site}   {d.magnitude:F0} m   /   bearing {FieldPaper.Bearing(Atan2(d.x,d.z)*Rad2Deg,Settings.northYaw):000}");
        }
        void AimSite()
        {
            var site=preview.site;
            var t=transform;
            var center=t.position+t.forward*(site==Site.Tent?2.32f:1.34f);
            plan.yaw=Mathf.Repeat(t.eulerAngles.y+rotationStep*30,360);
            allowed=Suitable(site,center,plan.yaw,out plan.point,out problem);
            if(allowed && !focus.ClearTo(plan.point+up*.23f)) { allowed=false; problem="Path blocked"; }
            if(hiker.Water.Wet) { allowed=false; problem="Stand on dry ground"; }
            preview.transform.SetPositionAndRotation(plan.point,Quaternion.Euler(0,plan.yaw,0));
            door.SetActive(site==Site.Tent || !Camp.open);
            quilt.SetActive(Camp.bed);
        }

        public bool SpecialFocus(bool pressed,out string text)
        {
            text=null;
            if(preview)
            {
                AimSite();
                text=(allowed?Keys.interact+"  Place "+preview.site:"Blocked  /  "+problem)+"   "+Keys.use+" Rotate   "+Keys.lower+" Cancel";
                if(pressed && allowed) BeginJob(preview,Job.Place);
                return true;
            }
            if(Camp.inside)
            {
                var node=points[(int)Site.Tent];
                text=Keys.interact+" — "+Describe(node);
                if(pressed) Interact(node);
                return true;
            }
            return false;
        }
        void CancelSite()
        {
            if(preview)
            {
                preview.transform.localScale=one;
                preview.gameObject.SetActive(false);
            }
            preview=working=null;
            SyncCamp();
        }

        void Offer(Job job,string label)
        {
            jobs[options]=job;
            labels[options++]=label;
        }
        void Choices(CampPoint node)
        {
            options=0;
            if(Sitting) { Offer(Job.Stand,"Stand"); return; }
            switch(node.site)
            {
                case Site.Seat: Offer(Job.Sit,"Sit and rest"); break;
                case Site.Branch: Offer(Job.Gather,"Gather fallen wood"); break;
                case Site.Fire: FireOptions(); break;
                case Site.Stove: CookOptions(Site.Stove); break;
                case Site.Pack:
                    Offer(Job.Browse,"Open pack");
                    Offer(Job.Wear,"Wear pack");
                    Offer(Job.Sit,"Sit by pack");
                    break;
                case Site.Tent:
                    if(Camp.inside)
                    {
                        if(CanSleep) Offer(Job.Sleep,"Sleep "+Settings.sleepHours+" hours");
                        if(Camp.open) Offer(Job.Exit,"Step outside");
                        Offer(Camp.open?Job.Close:Job.Open,Camp.open?"Zip door":"Unzip door");
                        Offer(Camp.bed?Job.Roll:Job.Bed,Camp.bed?"Roll sleeping bag":"Lay sleeping bag");
                    }
                    else
                    {
                        if(Camp.open) Offer(Job.Enter,"Enter tent");
                        Offer(Camp.open?Job.Close:Job.Open,Camp.open?"Zip door":"Unzip door");
                        if(Camp.bed) Offer(Job.Roll,"Roll sleeping bag");
                        else { Offer(Job.Bed,"Lay sleeping bag"); Offer(Job.Pack,"Pack tent"); }
                    }
                    break;
            }
            Prioritize(node.site);
        }
        public string Describe(CampPoint node)
        {
            Choices(node);
            return options==0?"Unavailable":labels[0]+"   /   "+Keys.cycle+" Actions";
        }
        public string Interact(CampPoint node)
        {
            Choices(node);
            return options==0?null:SelectJob(node,jobs[0]);
        }
        public string SelectJob(CampPoint node,Job job)
        {
            Choices(node);
            if(System.Array.IndexOf(jobs,job,0,options)<0) return "Action no longer available";
            if(job==Job.Sit || job==Job.Stand) { StartSeat(job==Job.Sit); working=node; return null; }
            if(job==Job.Status && node.site==Site.Fire && Camp.wood==0 && Camp.burn==0) return "Look for forked sticks along the trail.";
            if(job==Job.Status) return Cook.meal!=Recipe.None?"Cooking "+FloorToInt(Cook.progress*100)+"%":WaterLabel();
            if(job==Job.Browse) Open(Panel.Pack);
            else BeginJob(node,job);
            return null;
        }

        void BeginJob(CampPoint node,Job job)
        {
            if(Action.Busy || Blocked) return;
            float seconds=job==Job.Place && node.site==Site.Tent?3.5f:job==Job.Pack?1.8f:1.12f;
            if(job==Job.Pour || job==Job.Serve || job==Job.Decant || job==Job.Fill) seconds=2.05f;
            if(job==Job.Sleep)
            {
                if(!CanSleep || !Action.Begin(FieldVerb.Camp,Gear.None,4.6f*Settings.actionDuration,.54f)) return;
                State.Equip(Gear.None);
            }
            else
            {
                Gear vessel=job==Job.Kettle?Gear.Kettle:job==Job.Pan?Gear.Pan:job==Job.Pot?Gear.Pot:Gear.None;
                Hands.handoff=vessel!=Gear.None && State.held==vessel;
                if(Hands.handoff)
                {
                    Hands.landing=node.transform.position+up*Support(node.site);
                    Hands.alignment=node.transform.rotation;
                }
                Gear prop=Hands.handoff?vessel:Gear.Work;
                if(!Action.Begin(FieldVerb.Camp,prop,seconds*Settings.actionDuration,.72f)) return;
            }
            operation=job;
            working=node;
            Hands.Task=job;
            Hands.Subject=node.site;
            Cue(paper);
        }
        void CampEvent()
        {
            if(operation==Job.Sit || operation==Job.Stand || operation==Job.Sleep) { RestEvent(); return; }
            if(!working) return;
            var site=working.site;
            if(operation!=Job.Place)
            {
                if(!Camp.inside && !focus.CanReach(working.GetComponent<Collider>())) { Say("Out of reach."); return; }
                Choices(working);
                if(System.Array.IndexOf(jobs,operation,0,options)<0) return;
            }
            switch(operation)
            {
                case Job.Place:
                    if(!preview || Camp.Out(site) || !focus.ClearTo(plan.point+up*.23f) || !Suitable(site,plan.point,plan.yaw,out _,out _)) return;
                    if(site==Site.Fire) { Camp.burn=Camp.reserve; Camp.reserve=0; }
                    plan.placed=true;
                    Camp.spots[(int)site]=plan;
                    if(site==Site.Tent) Report("EstablishCamp");
                    preview=null;
                    State.Equip(Gear.None);
                    break;
                case Job.Gather:
                    int bit=1<<working.index;
                    if((Camp.collected&bit)!=0) return;
                    Camp.collected|=bit;
                    Camp.woodKg=Settings.branchKg;
                    Camp.wood+=Settings.sticksPerBundle;
                    Say("Fuel wood   × "+Camp.wood);
                    break;
                case Job.Feed:
                    if(Camp.wood<=0) return;
                    Camp.wood--;
                    if(Camp.wood==0 && State.held==Gear.Wood) State.Equip(Gear.None);
                    Camp.burn+=Settings.burnMinutes;
                    break;
                default: CookEvent(site,operation); break;
                case Job.Wear:
                case Job.Pack:
                    if(site==Site.Tent) Camp.open=false;
                    if(site==Site.Fire)
                    {
                        Camp.reserve=Camp.burn;
                        Camp.burn=Camp.glow=0;
                    }
                    Camp.spots[(int)site].placed=false;
                    if(operation==Job.Pack) State.Equip(Equipment(site));
                    break;
                case Job.Bed: Camp.bed=true;
                    if(State.held==Gear.Bag) State.Equip(Gear.None);
                    break;
                case Job.Roll: Camp.bed=false; State.Equip(Gear.Bag); break;
                case Job.Open: Camp.open=true; break;
                case Job.Close: Camp.open=false; break;
                case Job.Enter:
                    Camp.inside=true;
                    transform.rotation=Quaternion.Euler(0,Camp.spots[1].yaw,0);
                    hiker.RestoreLook(8);
                    if(Camp.lit || Cook.gas) Say("Extinguish heat sources before sleeping.");
                    break;
                case Job.Exit: Camp.inside=false; break;
            }
            Cue(click);
            SyncCamp();
        }
    }
}
