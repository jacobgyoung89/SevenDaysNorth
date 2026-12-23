using UnityEngine;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        static readonly string[] steps={"Set up heat","Equip kettle","Attach kettle","Add water",
            "Boil water","Prepare grounds","Pour coffee","Lift mug","Drink coffee"};
        bool guiding;
        public void StartBrew()
        {
            if(!Settings.coffeeGuide) return;
            guiding=!guiding;
            Open(Panel.Walk);
        }

        public int BrewStep(out string why)
        {
            string list=Keys.cycle+"  Actions";
            if(Cook.waiting) { why="Mug ready at "+Cook.host+"   /   "+list; return 7; }
            if(Cook.mug>0)
            {
                why=State.held==Gear.Mug?Keys.use+"  Sip   /   "+Cook.mug+" ml":Keys.mug+"  Raise your full mug";
                return 8;
            }
            if(!Camp.Out(Site.Fire) && !Camp.Out(Site.Stove))
            {
                why=State.held==Gear.Stove || State.held==Gear.Fire?Keys.use+" Preview, then "+Keys.interact+" place":"Pack > Cooking > Portable stove";
                return 0;
            }
            if(Cook.vessel!=Vessel.None && Cook.vessel!=Vessel.Kettle)
            {
                why="Clear the "+Cook.vessel+" on "+Cook.host+" first";
                return 1;
            }
            if(Cook.vessel==Vessel.None)
            {
                if(State.held!=Gear.Kettle) { why="Pack > Cooking > Kettle > Equip"; return 1; }
                why="Aim at burner or ring   /   "+Keys.interact+" Place";
                return 2;
            }
            if(Cook.ml<250)
            {
                why=Cook.ml>0?"Empty kettle. Need at least 250 ml":
                    State.waterMl<250?"Fill empty bottle in shallow water":"Kettle empty   /   "+list+" at "+Cook.host;
                return 3;
            }
            if(!Cook.boiled)
            {
                if(Burn(Cook.host)) why="Heating   "+Mathf.FloorToInt(Cook.heat*100)+"%"+(Cook.raw?"   /   Untreated":"");
                else if(Cook.host==Site.Stove && Cook.fuel<=0) why="Stove empty. Use the fire ring";
                else if(Cook.host==Site.Fire && Camp.burn<=0) why="Add firewood at the ring";
                else why=(Cook.raw?"Untreated   /   ":"")+list+" to ignite";
                return 4;
            }
            if(!Cook.filter)
            {
                why=Cook.grounds==0?"Out of grounds":list+" > Prepare coffee";
                return 5;
            }
            why=list+" > Pour coffee";
            return 6;
        }
        void DrawGuide()
        {
            if(!guiding || !Settings.coffeeGuide || Blocked || Sleeping) return;
            int n=BrewStep(out string next);
            var old=GUI.matrix;
            float scale=Mathf.Min(1,Screen.width/875f,Screen.height/480f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width-303*scale,14,0),Quaternion.identity,new Vector3(scale,scale,1));
            Ink(new Rect(0,0,288,113),Pine);
            Type(new Rect(13,4,262,23),"TRAIL COFFEE     /     "+(n+1)+" OF 9",small,Brass);
            for(int i=0;i<9;i++) Ink(new Rect(14+i*29,31,25,4),i<n?Card:i==n?Brass:Dark);
            Type(new Rect(14,39,264,25),(n==0?"Start":steps[n-1]+"  ✓")+"    /    "+steps[n],small,Card);
            Type(new Rect(14,63,263,44),next,small,Brass);
            GUI.matrix=old;
        }
    }
}
