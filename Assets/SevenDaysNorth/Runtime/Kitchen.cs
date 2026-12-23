using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public enum Vessel { None, Kettle, Pot, Pan }

    [System.Serializable]
    public sealed partial class Kitchen
    {
        public Vessel vessel;
        public Site host;
        public int ml;
        public bool raw,gas,boiled;
        public float heat, fuel=90;
        public bool On(Site site)=>vessel!=Vessel.None && host==site;
        public bool PourIn(TrekState state)
        {
            if(vessel==Vessel.None || state.waterMl==0 || ml!=0) return false;
            ml=Min(state.waterMl,vessel==Vessel.Kettle?state.waterMl:250);
            raw=state.untreated;
            state.waterMl-=ml;
            if(state.waterMl==0) state.untreated=false;
            boiled=false;
            heat=0;
            return true;
        }
        public bool ReturnWater(TrekState state,TrekSettings cfg)
        {
            if(raw || ml<=0 || state.untreated) return false;
            int amount=Min(ml,cfg.capacityMl-state.waterMl);
            if(amount<=0) return false;
            state.waterMl+=amount;
            ml-=amount;
            if(ml==0) { boiled=false; heat=0; }
            return true;
        }
    }

    internal sealed partial class CookArt
    {
        internal static Craft Burner()
        {
            var s=new Craft();
            s.Drum(0,.094f,.016f,0x453f39);
            s.Drum(.016f,.091f,.109f,0xc44e20);
            s.Drum(.125f,.091f,.031f,0xe78132,.042f);
            s.Drum(.156f,.038f,.067f,0x574833);
            s.Drum(.22f,.044f,.017f,0x313731,.06f);
            s.Rod(up*.182f,up*.182f+back*.103f,.011f,0xab7741);
            for(int i=0;i<3;i++)
            {
                var ray=ForestForms.Radial(i*PI*2/3);
                s.Rod(up*.21f,ray*.113f+up*.274f,.008f,0x8e8b7f);
            }
            return s;
        }

        internal static Craft Make(Vessel v)
        {
            var a=new Craft();
            bool kettle=v==Vessel.Kettle,pan=v==Vessel.Pan;
            float h=pan?.048f:.145f,r=pan?.159f:.117f;
            a.Drum(0,r*.88f,h,pan?0x403d36:kettle?0x486560:0x87928f,r);
            a.Drum(h,r+.004f,.008f,0xd7dac5);
            if(kettle)
            {
                a.Drum(h+.008f,r,.025f,0x334f4b,.077f);
                a.Drum(h+.033f,.022f,.025f,0x302c22);
                a.Rod(left*.08f+up*.06f,left*.194f+up*.17f,.029f,0x657d75);
                for(int i=-1;i<=1;i+=2)
                    a.Rod(right*.102f*i+up*.09f,right*.059f*i+up*.252f,.007f,0x30302a);
                a.Rod(left*.061f+up*.252f,right*.061f+up*.252f,.014f,0x965732);
            }
            else
            {
                a.Drum(h+.008f,r-.007f,.001f,0x282e2e);
                a.Rod(right*r+up*h,right*(r+.19f)+up*(h+.028f),.017f,0x563b27);
            }
            return a;
        }
    }

    public sealed partial class Backpack
    {
        public Kitchen Cook=>Camp.kitchen;
        Transform blue,steam;
        readonly Transform[] pans=new Transform[4];
        AudioSource hiss,bubbles;
        AudioClip gasTrack,boilTrack,pourTrack,clink;

        void BuildKitchen()
        {
            var stove=MakeSite(Site.Stove,CookArt.Burner(),new Vector3(.37f,.42f,.37f)).transform;
            var burner=new Craft();
            for(int i=0;i<10;i++) burner.f.Round(ForestForms.Radial(i*.628f)*.045f,.013f,.066f,
                ForestForms.Paint(0x74ceff),0,5);
            blue=Art("Blue jets",burner,stove).transform;
            blue.localPosition=up*.237f;
            var mist=new Craft();
            for(int i=0;i<4;i++)
                mist.f.Round(new Vector3(.011f*i,.025f*i,.006f*i),.009f,.06f,ForestForms.Paint(0xe7e9db),.003f);
            steam=Art("Steam",mist,stove.parent).transform;
            steam.gameObject.SetActive(false);
            for(int i=1;i<=3;i++)
            {
                pans[i]=Art(((Vessel)i).ToString(),CookArt.Make((Vessel)i),stove.parent).transform;
                pans[i].gameObject.SetActive(false);
            }
            gasTrack=Noise("Gas hiss",2,.66f,0);
            boilTrack=Noise("Simmer",3,.17f,75);
            pourTrack=Noise("Pour",.68f,.23f,56);
            clink=Noise("Enamel",.27f,.02f,0,1465);
            hiss=Loop(stove,gasTrack);
            bubbles=Loop(steam,boilTrack);
        }

        void CookOptions(Site site)
        {
            bool fire=site==Site.Fire;
            bool burning=fire?Camp.lit:Cook.gas;
            if(Cook.On(site))
            {
                FoodMenu();
                bool reserved=Cook.filter || Cook.waiting || Cook.meal!=Recipe.None;
                if(!reserved && Cook.ml==0 && State.waterMl>0) Offer(Job.Fill,"Pour water into "+Cook.vessel);
                if(!burning && !fire && Cook.fuel>0) Offer(Job.Light,"Light stove");
                if(!reserved && Cook.ml>0)
                {
                    if(!Cook.raw && !State.untreated && State.waterMl<Settings.capacityMl)
                        Offer(Job.Decant,"Return water to bottle");
                    Offer(Job.Status,WaterLabel());
                    Offer(Job.Empty,"Discard water");
                }
                if(!reserved && Cook.ml==0) Offer(Job.Clear,"Lift off "+Cook.vessel);
            }
            else if(Cook.vessel==Vessel.None)
            {
                Offer(Job.Kettle,"Set kettle");
                Offer(Job.Pot,"Set pot");
                Offer(Job.Pan,"Set frying pan");
            }
            if(burning) Offer(Job.Quench,fire?"Extinguish":"Close gas valve");
            else if(!Cook.On(site))
            {
                if(!fire && Cook.fuel>0) Offer(Job.Light,"Light stove");
                Offer(Job.Pack,fire?"Clear fire ring":"Pack stove");
            }
        }

        string WaterLabel()=>Cook.ml+" ml  "+(Cook.boiled?"Boiled":Cook.raw?"Untreated":"Potable")+
            "   "+FloorToInt(Cook.heat*100)+"%";
        bool Burn(Site site)=>site==Site.Fire?Camp.lit:Cook.gas;

        void CookEvent(Site site,Job job)
        {
            switch(job)
            {
                default: FoodEvent(job); break;
                case Job.Kettle:
                case Job.Pan:
                case Job.Pot:
                    if(Cook.vessel!=Vessel.None) return;
                    Cook.vessel=job==Job.Kettle?Vessel.Kettle:job==Job.Pot?Vessel.Pot:Vessel.Pan;
                    Cook.host=site;
                    Cue(clink);
                    break;
                case Job.Clear:
                    if(!Cook.On(site)) return;
                    if(Cook.ml>0) { Say("Return the water or empty cookware first."); return; }
                    Cook.vessel=Vessel.None;
                    Cue(clink);
                    break;
                case Job.Empty:
                    Cook.ml=0; Cook.raw=Cook.boiled=false; Cook.heat=0;
                    break;
                case Job.Fill:
                    if(Cook.PourIn(State)) { Cue(pourTrack); Say(WaterLabel()); }
                    break;
                case Job.Decant:
                    if(Cook.ReturnWater(State,Settings)) { Cue(pourTrack); Say(State.waterMl+" ml in bottle"); }
                    break;
                case Job.Light:
                    if(site==Site.Fire) Camp.lit=Camp.burn>0;
                    else Cook.gas=Cook.fuel>0;
                    break;
                case Job.Quench:
                    if(site==Site.Fire) Camp.lit=false;
                    else Cook.gas=false;
                    break;
            }
        }

        void KitchenView()
        {
            for(int i=1;i<pans.Length;i++) pans[i].gameObject.SetActive(i==(int)Cook.vessel);
            if(Cook.vessel!=Vessel.None)
            {
                var pan=pans[(int)Cook.vessel];
                var heat=points[(int)Cook.host].transform;
                pan.SetPositionAndRotation(heat.position+up*(Cook.host==Site.Fire?.33f:.276f),heat.rotation);
            }
            blue.gameObject.SetActive(Cook.gas);
            FoodView();
        }
        public void Heat(float minutes)
        {
            if(Cook.gas && (Camp.At(Site.Stove)-transform.position).sqrMagnitude>144)
            {
                Cook.gas=false;
                Say("Leaving camp. Stove shut off.");
            }
            if(Cook.gas)
            {
                Cook.fuel=Max(0,Cook.fuel-minutes*Settings.gasRate);
                if(Cook.fuel==0) { Cook.gas=false; Say("Canister empty."); }
            }
            blue.gameObject.SetActive(Cook.gas);
            if(Cook.gas) blue.localScale=new Vector3(1,.88f+Sin(Time.time*21)*.14f,1);
            Fade(hiss,Cook.gas?.32f*owner.ambience:0);
            bool hot=Cook.vessel!=Vessel.None && Burn(Cook.host);
            if(hot && Cook.ml>0 && !Cook.boiled)
            {
                Cook.heat=Clamp01(Cook.heat+minutes/Settings.boilMinutes);
                if(Cook.heat>=1)
                {
                    Cook.raw=false;
                    Cook.boiled=true;
                    Say("Boiled   /   potable in game");
                    Cue(clink);
                }
            }
            if(hot && Cook.meal!=Recipe.None && !Cook.Ready)
            {
                Cook.progress=Clamp01(Cook.progress+minutes/Settings.cookMinutes);
                if(Cook.Ready) { Cue(clink); Say("Meal ready"); }
            }
            bool pouring=Action.Verb==FieldVerb.Camp && (operation==Job.Pour || operation==Job.Decant);
            bool vapor=hot && !pouring && (Cook.heat>.55f || Cook.progress>.35f);
            steam.gameObject.SetActive(vapor);
            if(vapor)
            {
                steam.position=pans[(int)Cook.vessel].position+up*(.18f+Repeat(Time.time*.17f,.13f))+
                    right*(Sin(Time.time*3)*.016f);
                Fade(bubbles,Max(Cook.heat,Cook.progress)*owner.ambience*.76f);
            }
        }
    }
}
