using UnityEngine;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        bool emptyConfirm;
        const int Pine=0x203e35, Dark=0x172e27, Card=0xf6efd9, Sand=0xe6ddbf,
            Copper=0xa44624, Brass=0xe6b572, Sage=0xa4b09a;
        GUIStyle small,bodyText,bold,title;
        static GUIStyle MakeStyle(int size,bool heavy=false) => new GUIStyle(GUI.skin.label){
            fontSize=size, fontStyle=heavy?FontStyle.Bold:FontStyle.Normal,
            alignment=TextAnchor.MiddleLeft,wordWrap=true,padding=new RectOffset(0,0,0,0)
        };

        static void Ink(Rect r,int c)
        {
            GUI.color=Paint(c);
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        static void Type(Rect r,string text,GUIStyle style,int color)
        {
            style.normal.textColor=Paint(color);
            GUI.Label(r,text,style);
        }

        bool Button(float x,float y,float width,string text,bool dark=false)
        {
            var rect=new Rect(x,y,width,42);
            Ink(rect,rect.Contains(Event.current.mousePosition)?Copper:dark?Dark:Pine);
            Type(new Rect(x+14,y,width-19,42),text,bold,Card);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void OnGUI()
        {
            if(State==null) return;
            DrawDayTitle();
            RiverOverlay();
            LandingOverlay();
            FadeSleep();
            if(Framing){FinderOverlay();return;}
            if(!Blocked && !guiding) return;
            if(small==null)
            {
                small=MakeStyle(14,true);
                bodyText=MakeStyle(18);
                bold=MakeStyle(17,true);
                title=MakeStyle(34,true);
            }
            if(!Blocked) { DrawGuide(); return; }
            if(panel==Panel.Actions) { DrawActions(); return; }
            GUI.color=new Color(.035f,.07f,.05f,.66f);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;
            var before=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1060f,Screen.height/716f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1000*scale)/2,(Screen.height-664*scale)/2,0),
                Quaternion.identity,Vector3.one*scale);
            if(panel==Panel.Notes) DrawJournal();
            else if(panel==Panel.Pack) DrawPack();
            else DrawPause();
            GUI.matrix=before;
        }

        void DrawPack()
        {
            Ink(new Rect(0,0,1000,664),Card);
            Ink(new Rect(0,0,402,664),Pine);
            Ink(new Rect(0,0,6,664),Brass);
            Type(new Rect(30,18,340,26),"SEVEN DAYS NORTH    /    01",small,Brass);
            Type(new Rect(30,49,220,46),"Trail pack",title,Card);
            Type(new Rect(265,54,126,42),load.ToString("0.00")+" kg",bold,Card);
            Categories();
            var spec=Entry(selected);
            Type(new Rect(441,22,355,34),spec.category.ToUpperInvariant()+"   /   "+(spec.kg*1000).ToString("0")+" g EACH",small,Copper);
            if(Button(851,18,119,"Close   x")) Open(Panel.Walk);
            Type(new Rect(440,71,525,50),spec.name,title,Pine);
            Ink(new Rect(440,134,525,2),Sand);
            Type(new Rect(440,147,514,72),spec.description,bodyText,Dark);
            string info=selected==Gear.Bottle?State.waterMl+" / "+Settings.capacityMl+" ml    "+
                (State.untreated?"UNTREATED   /   DO NOT DRINK":State.waterMl==0?"EMPTY":"DRINKING WATER"):
                selected==Gear.Light?"Charge   "+(100*State.battery/Settings.batterySeconds).ToString("0")+"%":
                selected==Gear.Food?State.counts[(int)Gear.Food]+" remaining":
                selected==Gear.Journal?"Day "+Today.day+"   /   Page "+(State.page+1):
                TrekState.Handheld(selected) && !TrekState.Portable(selected) && selected<=Gear.Fire?"Hold right mouse to inspect":"";
            Type(new Rect(440,224,530,35),info,bold,Copper);
            if(Afloat || Carrying) Type(new Rect(440,274,520,42),"Inventory   /   Land to use supplies. P equips the camera.",bodyText,Pine);
            else if(selected==Gear.Rod && !FishingAllowed)
                Type(new Rect(440,274,520,42),"Fishing is closed for this chapter.",bold,Copper);
            else if(TrekState.Handheld(selected) && !TrekState.Portable(selected) && selected<=Gear.Fire)
            {
                bool held=State.held==selected;
                if(Button(440,274,144,held?"Stow":"Equip"))
                {
                    Toggle(selected);
                    if(!held) Open(Panel.Walk);
                }
                if(selected!=Gear.Rod && Button(594,274,159,selected==Gear.Light?"Switch":selected==Gear.Bottle?"Drink":"Inspect"))
                {
                    if(selected==Gear.Bottle) Use(selected);
                    else
                    {
                        if(!held) Equip(selected);
                        Open(Panel.Walk);
                        if(selected==Gear.Light) Use(selected);
                        else inspect=true;
                    }
                }
                if(selected==Gear.Bottle && State.waterMl>0 && Button(763,274,197,emptyConfirm?"Confirm empty":"Empty bottle",true))
                {
                    if(emptyConfirm)
                    {
                        State.waterMl=0;
                        State.untreated=false;
                        load=State.Weight(Kit);
                        emptyConfirm=false;
                    }
                    else emptyConfirm=true;
                }
            }
            else if(selected==Gear.Food)
            {
                if(Button(440,274,156,"Eat one")) Use(selected);
            }
            else CampControls();
            Type(new Rect(440,324,520,42),Hint??"",bodyText,Copper);
            Ink(new Rect(440,385,525,2),Sand);
            Type(new Rect(440,400,530,36),"TRAIL CONDITIONS",small,Copper);
            Meter(440,449,"Hydration",State.hydration);
            Meter(721,449,"Nutrition",State.nutrition);
            Meter(440,520,"Energy",State.energy);
            Meter(721,520,"Stamina",State.stamina);
            Type(new Rect(440,599,528,43),Keys.use+"  Use      "+Keys.lower+"  Stow      "+Keys.menu+"  Close      "+Keys.interact+"  Interact",small,Pine);
        }

        void Meter(float x,float y,string name,float value)
        {
            Type(new Rect(x,y,161,27),name,bold,Pine);
            Type(new Rect(x+174,y,65,27),value.ToString("0")+"%",bodyText,Pine);
            Ink(new Rect(x,y+36,233,6),Sand);
            Ink(new Rect(x,y+36,233*value/100,6),value<Settings.lowThreshold?Copper:Pine);
        }

        void DrawPause()
        {
            Ink(new Rect(240,55,520,545),Card);
            Ink(new Rect(240,55,520,8),Copper);
            Type(new Rect(280,86,440,30),Today.dayLabel+"   /   "+Today.location,small,Copper);
            Type(new Rect(280,128,440,52),panel==Panel.Reset?"Restart walk?":"Trail break",title,Pine);
            if(panel==Panel.Reset)
            {
                Type(new Rect(280,192,440,84),"Return to the trailhead with a fresh pack. Unsaved progress will be lost. Your saved walk stays available.",bodyText,Dark);
                if(Button(280,312,202,"Restart walk"))
                {
                    if(Restore(Fresh())) { Open(Panel.Walk); ShowDayTitle(); Say("Back at the trailhead."); }
                    else Say("Trailhead blocked.");
                }
                if(Button(502,312,218,"Cancel")) panel=Panel.Pause;
            }
            else
            {
                if(Button(18,198,204,OnRiver?"Return to lake":"River practice"))
                {if(VisitRiver())Open(Panel.Walk);return;}
                if(OnRiver && Button(18,251,204,"Recover to bank"))
                {if(RecoverRiver())Open(Panel.Walk);return;}
                if(OnRiver && Button(18,304,204,River.reduceMotion?"Motion reduced":"Reduce motion")) River.reduceMotion=!River.reduceMotion;
                if(Button(18,357,204,"Load river checkpoint"))
                {
                    if(Restore(riverCheckpoint.Read(Kit,Settings)))Open(Panel.Walk);
                    else Say("No valid river checkpoint.");
                    return;
                }
                if(Button(280,495,440,"Load story checkpoint"))
                {
                    if(Restore(checkpoint.Read(Kit,Settings))) { Open(Panel.Walk); Say("Checkpoint restored."); }
                    else Say("No valid checkpoint here.");
                }
                if(Button(280,197,440,"Resume")) Open(Panel.Walk);
                if(Button(280,258,209,"Save walk")) Say(Save(saves)?"Walk saved locally.":"Could not save here.");
                if(Button(510,258,210,"Load walk"))
                {
                    if(Restore(saves.Read(Kit,Settings))) { Open(Panel.Walk); Say("Walk restored."); }
                    else Say("No valid save or the location is blocked.");
                }
                if(Button(280,319,440,"Map position marker     /     "+(Settings.showPosition?"ON":"OFF")))
                    Settings.showPosition=!Settings.showPosition;
                if(Button(280,380,440,"Restart from trailhead...",true)) panel=Panel.Reset;
                if(Button(280,438,440,"Coffee guide    /    "+(Settings.coffeeGuide?"Enabled":"Disabled")))
                {
                    Settings.coffeeGuide=!Settings.coffeeGuide;
                    if(!Settings.coffeeGuide) guiding=false;
                }
            }
            Type(new Rect(280,548,440,44),Hint??"",bold,Copper);
        }
    }
}
