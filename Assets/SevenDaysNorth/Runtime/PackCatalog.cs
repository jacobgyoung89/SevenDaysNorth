using UnityEngine;

namespace SevenDaysNorth
{
    // Split the existing kits at the presentation boundary. Keep the v2 counts
    // and their aggregate mass as the ownership record for old and new walks.
    public sealed partial class Backpack
    {
        readonly Gear[][] sections={
            new[]{Gear.Map,Gear.Compass,Gear.Light,Gear.Journal,Gear.Rod,Gear.Camera,Gear.Tackle,Gear.Aid},
            new[]{Gear.Pack,Gear.Tent,Gear.Bag,Gear.Fire,Gear.Wood},
            new[]{Gear.Stove,Gear.Gas,Gear.Kettle,Gear.Pot,Gear.Pan,Gear.Mug,Gear.Spoon,Gear.Grounds},
            new[]{Gear.Bottle,Gear.Food,Gear.Oats,Gear.Hash,Gear.Meal,Gear.Wood,Gear.Grounds,Gear.Fish}
        };
        readonly string[] tabs={"Gear","Camp","Cooking","Supplies"};
        int section;

        ItemSpec Entry(Gear g)
        {
            if(g<=Gear.Fire) return Kit[g];
            var item=new ItemSpec{category=tabs[section],count=1};
            void Set(string name,float mass,string description,int count=1)
            {
                item.name=name; item.kg=mass; item.description=description; item.count=count;
            }
            switch(g)
            {
                case Gear.Camera: Set("Digital camera",.23f,"P to raise. Right mouse aims. Zoom with + / − or scroll. R resets. Left click to shoot. N opens your field journal."); break;
                case Gear.Tackle: Set("Tackle",0,Settings.fishery.tackle+" • reusable lures carried in the rod sleeve.",State.book.tackle); break;
                case Gear.Stove: Set("Portable stove",.15f,"Fold-out burner. Place on clear, level ground. The fuel canister travels with it."); break;
                case Gear.Gas: Set("Fuel canister",.16f,"Screws onto the stove. Check fuel before heating water or starting dinner."); break;
                case Gear.Kettle: Set("Kettle",.115f,"Set on a stove or fire ring. Add water and boil before brewing or returning it to your bottle."); break;
                case Gear.Pot: Set("Cooking pot",.12f,"For maple oats. Place on either heat source, add 250 ml of drinking water and stir in oats."); break;
                case Gear.Pan: Set("Frying pan",.115f,"For potato hash. Set over heat with 250 ml of drinking water and add the dried potatoes."); break;
                case Gear.Mug: Set("Enamel mug",.075f,"Holds one 250 ml pour-over. Use the kettle to fill it. Take five sips at your own pace."); break;
                case Gear.Spoon: Set("Cooking spoon",.065f,"Travels with the cookware. Comes out automatically when you eat a prepared meal."); break;
                case Gear.Wood: Set("Firewood",Camp.woodKg,"Collect forked bundles along the trail. Add a stick to the ring before striking the ferro rod.",Camp.wood); break;
                case Gear.Grounds: Set("Coffee grounds",.012f,"One measure per cup. Prepare a filter at the kettle after the water boils.",Cook.grounds); break;
                case Gear.Oats: Set("Maple oats",.084f,"One serving. Use the pot with treated water.",Cook.oats); break;
                case Gear.Meal: Set("Prepared meal",Cook.portion==Recipe.Fish?.45f:Cook.portion==Recipe.Hash?.352f:.334f,"Retrieve supper from the heat source, then use it to eat.",Cook.portion==Recipe.None?0:1); break;
                case Gear.Fish: Set("Lake fish",.2f,"Prepare one portion. Attach the frying pan, pour 250 ml drinking water, then add fish and heat.",Cook.fish); break;
                case Gear.Hash: Set("Potato hash",.102f,"One serving. Use the frying pan with treated water.",Cook.hash); break;
            }
            return item;
        }
        static Site? Deployable(Gear g)=>g switch {
            Gear.Tent=>Site.Tent,Gear.Stove=>Site.Stove,Gear.Pack=>Site.Pack,Gear.Fire=>Site.Fire,_=>null
        };
        Site? Location(Gear g)
        {
            if(g==Gear.Bag && Camp.bed) return Site.Tent;
            if(g==Gear.Gas && Camp.Out(Site.Stove)) return Site.Stove;
            if(g==Gear.Mug && Cook.waiting) return Cook.host;
            if(Cook.vessel!=Vessel.None && g==VesselGear(Cook.vessel)) return Cook.host;
            var d=Deployable(g);
            return d.HasValue && Camp.Out(d.Value)?d:null;
        }
        static Gear VesselGear(Vessel v)=>v==Vessel.Pot?Gear.Pot:v==Vessel.Pan?Gear.Pan:Gear.Kettle;
        string Status(Gear g)
        {
            if(State.held==g) return "HELD";
            var where=Location(g);
            if(where.HasValue)
            {
                if(BurnAt(where.Value)) return "IN USE";
                return Deployable(g).HasValue?"DEPLOYED":"ATTACHED";
            }
            if(g==Gear.Pack) return "WORN";
            if(g==Gear.Grounds && Cook.filter || g==Gear.Oats && Cook.meal==Recipe.Oats ||
                g==Gear.Hash && Cook.meal==Recipe.Hash) return "IN USE";
            return Quantity(g)==0?"EMPTY":"PACKED";
        }
        bool BurnAt(Site s)=>s==Site.Fire?Camp.lit:s==Site.Stove && Cook.gas;
        int Quantity(Gear g)=>g<=Gear.Fire?State.counts[(int)g]:Entry(g).count;
        void Categories()
        {
            for(int j=0;j<4;j++)
            {
                Rect tab=new Rect(18+j*94,107,91,37);
                Ink(tab,j==section?Brass:Dark);
                Type(new Rect(tab.x+9,tab.y,82,37),tabs[j],small,j==section?Dark:Card);
                if(GUI.Button(tab,GUIContent.none,GUIStyle.none))
                {
                    section=j; selected=sections[j][0]; emptyConfirm=false;
                }
            }
            for(int i=0;i<sections[section].Length;i++)
            {
                Gear g=sections[section][i];
                float y=161+i*54;
                Rect row=new Rect(19,y,368,50);
                bool chosen=g==selected;
                if(chosen || row.Contains(Event.current.mousePosition)) Ink(row,chosen?Sand:Dark);
                Type(new Rect(31,y,194,50),Entry(g).name,bodyText,chosen?Dark:Card);
                Type(new Rect(225,y,103,50),Status(g),small,chosen?Copper:Brass);
                Type(new Rect(332,y,56,50),"x"+Quantity(g),small,chosen?Copper:Card);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none)) { selected=g; emptyConfirm=false; }
            }
            Type(new Rect(31,606,352,39),Camp.Out(Site.Pack)?"ON GROUND   /   personal load shown":"WORN   /   includes food and water",small,Brass);
        }
        void CampControls()
        {
            var site=Location(selected);
            string info=Status(selected)+"    /    "+(site.HasValue?site.Value.ToString():Quantity(selected)+" remaining");
            if(selected==Gear.Stove || selected==Gear.Gas) info+="    /    "+Cook.fuel.ToString("F1")+" fuel";
            if(selected==Gear.Mug) info+="    /    "+Cook.mug+" ml";
            if(selected==Gear.Kettle && site.HasValue) info+="    /    "+WaterLabel();
            Type(new Rect(440,224,530,35),info,bold,Copper);
            if(Settings.coffeeGuide && (selected==Gear.Mug || selected==Gear.Grounds || selected==Gear.Kettle))
                if(Button(729,274,223,guiding?"Stop coffee guide":"Make coffee")) StartBrew();
            if(selected==Gear.Meal && Cook.portion!=Recipe.None && Button(590,274,130,"Eat"))
            {
                Open(Panel.Walk); Equip(Gear.Meal); Use(Gear.Meal);
            }
            if(selected==Gear.Fish && Cook.fish>0 && Button(440,274,238,Cook.prepareFish?"Cancel preparation":"Prepare fish"))
            {
                Cook.prepareFish=!Cook.prepareFish;
                Cue(paper);
                Say(Cook.prepareFish?"Use a frying pan and drinking water":"Fish put away");
            }
            var target=Deployable(selected);
            if(site.HasValue)
            {
                if(Button(440,274,186,"Locate "+site)) Locate(site.Value);
                if(selected==Gear.Fire && Button(637,274,196,"Hold striker"))
                { Equip(Gear.Fire); Open(Panel.Walk); }
            }
            else if(TrekState.Handheld(selected) && Camp.Available(selected))
            {
                bool held=State.held==selected;
                if(Button(440,274,130,held?"Stow":"Equip"))
                {
                    Toggle(selected);
                    Open(Panel.Walk);
                    if(!held) Say(selected==Gear.Camera?"Right mouse  Aim    N  Journal":target.HasValue?Keys.use+"  Placement preview":"Look at a compatible camp object");
                }
                if(target.HasValue && Button(583,274,130,"Place")) Preview(target.Value);
            }
            else if(selected==Gear.Gas && Button(440,274,195,"Equip stove"))
            { Equip(Gear.Stove); Open(Panel.Walk); }
        }
    }
}
