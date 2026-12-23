using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public enum Recipe { None, Oats, Hash, Fish }
    public sealed partial class Kitchen
    {
        public int fish;
        public bool prepareFish;
        public int grounds=5, oats=3, hash=2, mug;
        public bool filter,waiting;
        public float alert,progress;
        public Recipe meal,portion;
        public bool Ready=>meal!=Recipe.None && progress>=1;
        public bool CanBrew=>vessel==Vessel.Kettle && boiled && !raw && ml>=250 && mug==0;
        public int Available(Recipe dish)=>dish==Recipe.Oats?oats:dish==Recipe.Fish?fish:hash;
        public Recipe Choice=>vessel==Vessel.Pot?Recipe.Oats:vessel==Vessel.Pan?(meal==Recipe.Fish || meal==Recipe.None && prepareFish?Recipe.Fish:Recipe.Hash):Recipe.None;
        public bool AddMeal()
        {
            if(portion!=Recipe.None || Choice==Recipe.None || meal!=Recipe.None || Available(Choice)<=0 || ml<250 || raw) return false;
            meal=Choice;
            if(meal==Recipe.Oats) oats--; else if(meal==Recipe.Fish){fish--; prepareFish=false;} else hash--;
            ml-=250;
            progress=heat=0;
            boiled=false;
            return true;
        }
    }

    internal sealed partial class CookArt
    {
        public static Craft Cup(bool full)
        {
            var mug=new Craft();
            mug.Drum(0,.051f,.096f,0xf1e4c8,.056f);
            mug.Drum(.093f,.057f,.007f,0x244a49);
            mug.Drum(.10f,.051f,.001f,full?0x4e2713:0xb9ae96);
            mug.Drum(.008f,.052f,.007f,0x245050);
            Vector3 last=new Vector3(.052f,.084f,0);
            for(int i=1;i<=9;i++)
            {
                float a=i*PI/9;
                Vector3 p=new Vector3(.052f+.048f*Sin(a),.051f+.033f*Cos(a),0);
                mug.Rod(last,p,.007f,0x274646); last=p;
            }
            for(int i=-1;i<=1;i++) mug.f.Round(new Vector3(i*.015f,.028f,-.054f),.013f,
                i==0?.049f:.031f,Paint(0x25554d),0,5);
            mug.Hoop(.098f,.054f,.0038f,0x254445);
            mug.Hoop(.004f,.051f,.0028f,0x364c47);
            return mug;
        }
        public static Craft Steam()
        {
            var c=new Craft();
            for(int i=0;i<7;i++)
                c.Rod(new Vector3(.009f*Sin(i),.014f*i,0),new Vector3(.009f*Sin(i+1),.014f*(i+1),0),
                    .0026f,0xe3ddc8);
            return c;
        }
        public static Craft Dish()
        {
            var c=new Craft();
            c.Drum(0,.062f,.072f,0x316464,.104f);
            c.Drum(.072f,.105f,.006f,0xede3bf);
            c.Drum(.078f,.097f,.004f,0xbb8241);
            for(int j=0;j<19;j++) c.f.Round(Radial(j*2.39f)*(.019f*Sqrt(j))+up*.082f,
                .014f,.011f,Paint(j%3==0?0x8e3c23:0xe1b364),.009f);
            return c;
        }
    }

    public sealed partial class Backpack
    {
        Transform waitingCup,dripper,contents,fillet,browned;
        void FoodView()
        {
            if(!waitingCup)
            {
                var parent=points[0].transform.parent;
                waitingCup=Art("Enamel mug",CookArt.Cup(true),parent).transform;
                var cone=new Craft();
                cone.Drum(0,.036f,.09f,0xdbc497,.07f);
                cone.Drum(.09f,.065f,.003f,0x472619);
                dripper=Art("Filter",cone,parent).transform;
                contents=Art("Supper",CookArt.Dish(),parent).transform;
                Transform Fillet(int color)
                {
                    var a=new Craft();
                    for(int i=-1;i<=1;i+=2)
                        a.Oval(right*i*.042f,new Vector3(.038f,.016f,.094f),color,9);
                    return Art("Pan fish",a,contents).transform;
                }
                fillet=Fillet(0xffbba4);browned=Fillet(0xce7a35);
            }
            waitingCup.gameObject.SetActive(Cook.waiting || (Cook.filter && State.held!=Gear.Mug));
            dripper.gameObject.SetActive(Cook.filter && State.held!=Gear.Mug);
            contents.gameObject.SetActive(Cook.meal!=Recipe.None);
            contents.GetComponent<MeshRenderer>().enabled=Cook.meal!=Recipe.Fish;
            fillet.localPosition=browned.localPosition=up*.066f;
            fillet.gameObject.SetActive(Cook.meal==Recipe.Fish && !Cook.Ready);
            browned.gameObject.SetActive(Cook.meal==Recipe.Fish && Cook.Ready);
            if(Cook.vessel==Vessel.None) return;
            var pan=pans[(int)Cook.vessel];
            var origin=points[(int)Cook.host].transform;
            waitingCup.position=origin.position+origin.right*(Cook.host==Site.Fire?.59f:.24f);
            if(lake.bed.Raycast(new Ray(waitingCup.position+up*2,down),out var ground,4)) waitingCup.position=ground.point;
            dripper.position=waitingCup.position+up*.1f;
            contents.position=pan.position+up*(Cook.vessel==Vessel.Pot?.08f:-.013f);
        }
        void FoodMenu()
        {
            if(Cook.waiting) Offer(Job.Lift,"Pick up coffee");
            else if(Cook.filter) Offer(Job.Pour,"Pour coffee");
            else if(Cook.CanBrew && Cook.grounds>0) Offer(Job.Brew,"Prepare coffee");
            if(Cook.meal!=Recipe.None)
                Offer(Cook.Ready?Job.Serve:Job.Status,Cook.Ready?"Take "+Cook.meal:"Cooking "+FloorToInt(Cook.progress*100)+"%");
            else if(Cook.portion==Recipe.None && Cook.Choice!=Recipe.None && Cook.ml>=250 && !Cook.raw && Cook.Available(Cook.Choice)>0)
                Offer(Job.Add,Cook.Choice==Recipe.Oats?"Add maple oats":Cook.Choice==Recipe.Fish?"Add fish":"Add potato hash");
        }
        void FoodEvent(Job job)
        {
            switch(job)
            {
                case Job.Brew:
                    if(!Cook.CanBrew || Cook.grounds<=0 || Cook.filter) return;
                    Cook.grounds--; Cook.filter=true;
                    break;
                case Job.Pour:
                    if(!Cook.filter || !Cook.CanBrew) return;
                    Cook.ml-=250;
                    if(Cook.ml==0) { Cook.boiled=false; Cook.heat=0; }
                    Cook.filter=false; Cook.waiting=true; Cook.mug=250;
                    if(State.held==Gear.Mug) State.Equip(Gear.None);
                    Cue(pourTrack);
                    break;
                case Job.Lift:
                    if(!Cook.waiting) return;
                    Cook.waiting=false;
                    State.Equip(Gear.Mug);
                    Cue(clink);
                    Say("Use "+Keys.use+" to sip   /   "+Keys.mug+" for mug");
                    break;
                case Job.Add: Cook.AddMeal(); break;
                case Job.Serve:
                    if(!Cook.Ready) return;
                    Cook.portion=Cook.meal;
                    Cook.meal=Recipe.None; Cook.progress=0;
                    State.Equip(Gear.Meal);
                    Cue(clink);
                    Say(Keys.use+"  Eat "+Cook.portion);
                    break;
            }
        }
        void EatMeal()
        {
            if(State.held==Gear.Meal && Cook.portion!=Recipe.None)
            {
                State.nutrition=Min(100,State.nutrition+(Cook.portion==Recipe.Oats?36:46));
                Cook.portion=Recipe.None;
                State.Equip(Gear.None);
                Cue(bite);
                Say("Warm meal   /   "+State.nutrition.ToString("F0")+"% nutrition");
            }
        }
        void Sip()
        {
            if(State.held!=Gear.Mug || Cook.mug<=0 || Cook.waiting) return;
            Cook.mug-=50;
            guiding=false;
            State.hydration=Min(100,State.hydration+2);
            Cook.alert=45;
            Cue(swallow);
            if(Cook.mug==0) State.Equip(Gear.None);
            Say(Cook.mug==0?"Last sip   /   mug stowed":Cook.mug+" ml coffee");
        }
    }
}
