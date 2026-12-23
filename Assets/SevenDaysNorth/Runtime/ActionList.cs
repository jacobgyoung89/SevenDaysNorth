using UnityEngine;
using UnityEngine.InputSystem;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        CampPoint menuPoint;
        IInspectable single;
        Collider menuCollider;
        int highlight;
        public int ConsumedFrame {get;private set;}=-1;
        public CampPoint Interior=>Camp.inside?points[(int)Site.Tent]:null;

        // Keep a stable ordering while the list owns the pointer. Recheck the
        // selected verb against current world state before starting its action.
        public void ShowActions(IInspectable target,Collider collider)
        {
            if(Blocked || Action.Busy || target==null) return;
            menuPoint=target as CampPoint;
            menuCollider=collider;
            single=target;
            highlight=0;
            if(menuPoint) Choices(menuPoint);
            else { options=1; labels[0]=target.Prompt; }
            if(options>0) Open(Panel.Actions);
        }
        void Dismiss()
        {
            ConsumedFrame=Time.frameCount;
            Open(Panel.Walk);
        }
        void Confirm(int i)
        {
            if(i<0 || i>=options || panel!=Panel.Actions) return;
            var job=jobs[i];
            Dismiss();
            if(!Camp.inside && !focus.CanReach(menuCollider)) { Say("Out of reach"); return; }
            string note=menuPoint?SelectJob(menuPoint,job):single.Inspect();
            if(note!=null) Say(note);
        }
        void ListInput(Keyboard kb)
        {
            if(kb[Keys.menu].wasPressedThisFrame || kb[Keys.lower].wasPressedThisFrame ||
               kb[Keys.cycle].wasPressedThisFrame) { Dismiss(); return; }
            for(int i=0;i<options && i<9;i++)
                if(kb[(Key)((int)Key.Digit1+i)].wasPressedThisFrame) { Confirm(i); return; }
            float wheel=Mouse.current?.scroll.y.ReadValue()??0;
            if(wheel!=0 || kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
                highlight=(highlight+options+(wheel>0 || kb.upArrowKey.wasPressedThisFrame?-1:1))%options;
            if(kb.enterKey.wasPressedThisFrame || kb[Keys.interact].wasPressedThisFrame) Confirm(highlight);
        }
        string Constraint()
        {
            if(!menuPoint) return null;
            var s=menuPoint.site;
            if(s==Site.Tent)
            {
                if(Camp.inside && !CanSleep) return Camp.lit || Cook.gas?"Sleep requires both fires out":!Camp.bed?"Unroll the bag to sleep":"Zip the door to sleep";
                if(Camp.bed) return "Roll the bag before packing";
            }
            if(Cook.On(s) && Cook.meal==Recipe.None)
            {
                if(Cook.portion!=Recipe.None && Cook.Choice!=Recipe.None) return "Finish your prepared meal first";
                if(Cook.ml==0 && State.waterMl==0 && !Cook.waiting) return "Collect water with your bottle";
                if(Cook.Choice!=Recipe.None && Cook.Available(Cook.Choice)<=0) return "No portions left for this vessel";
                if(Cook.Choice!=Recipe.None && Cook.ml>0 && Cook.ml<250) return "A serving needs 250 ml";
                if(Cook.CanBrew && !Cook.filter && Cook.grounds==0) return "No coffee grounds remaining";
                if(Cook.mug>0 && !Cook.waiting) return "Finish your mug before brewing";
            }
            if(s==Site.Fire && !Camp.lit && Camp.burn<=0) return "Add wood to ignite";
            if(s==Site.Stove && Cook.fuel<=0) return "Canister empty";
            if(s==Site.Fire || s==Site.Stove)
            {
                if(Cook.On(s) && Cook.ml>0) return Cook.raw?"Untreated water   /   boil before use":"Empty cookware before retrieval";
                if(Cook.vessel!=Vessel.None && !Cook.On(s)) return "Cookware attached to "+Cook.host;
                if(BurnAt(s)) return "Extinguish before packing";
            }
            return null;
        }
        void DrawActions()
        {
            float scale=Mathf.Min(1,Screen.height/(options*36f+128),Screen.width/395f);
            var old=GUI.matrix;
            float h=options*36+101;
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-178*scale,(Screen.height-h*scale)*.5f,0),
                Quaternion.identity,new Vector3(scale,scale,1));
            Ink(new Rect(0,0,356,h),Pine);
            Ink(new Rect(0,0,356,4),Brass);
            Type(new Rect(16,8,322,31),(menuPoint?menuPoint.site.ToString():menuCollider.name).ToUpperInvariant()+"    /    ACTIONS",bold,Card);
            int picked=-1;
            var mouse=Mouse.current;
            for(int i=0;i<options;i++)
            {
                var row=new Rect(9,43+i*36,338,34);
                if(row.Contains(Event.current.mousePosition) && (mouse?.delta.ReadValue().sqrMagnitude??0)>0) highlight=i;
                bool selectedRow=i==highlight;
                Ink(row,selectedRow?Card:Dark);
                Type(new Rect(18,row.y,29,34),(i+1).ToString(),small,selectedRow?Copper:Brass);
                Type(new Rect(49,row.y,296,34),labels[i],bold,selectedRow?Pine:Card);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none)) picked=i;
            }
            Type(new Rect(15,h-57,328,31),Constraint()??"Scroll to choose    /    Enter to confirm",small,Brass);
            Type(new Rect(15,h-30,328,25),"1–9 Select    /    "+Keys.lower+" or Esc Close",small,Card);
            GUI.matrix=old;
            if(picked>=0) Confirm(picked);
        }

        public int ActionCount(CampPoint node) { Choices(node); return options; }
        public string ActionLabel(int index)=>labels[index];
        public Job ActionAt(int index)=>jobs[index];

        void Prioritize(Site site)
        {
            Gear g=State.held;
            Job preferred=g switch
            {
                Gear.Wood=>Job.Feed, Gear.Kettle=>Job.Kettle, Gear.Pot=>Job.Pot, Gear.Pan=>Job.Pan,
                Gear.Mug=>Job.Pour, Gear.Bag=>Job.Bed, Gear.Fire=>Job.Light, Gear.Bottle=>Job.Fill,
                _=>Job.Status
            };
            if(preferred==Job.Status && !(Cook.On(site) && Cook.boiled && !Cook.waiting && !Cook.filter)) return;
            int index=System.Array.IndexOf(jobs,preferred,0,options);
            if(index<=0) return;
            (jobs[0],jobs[index])=(jobs[index],jobs[0]);
            (labels[0],labels[index])=(labels[index],labels[0]);
        }
    }
}
