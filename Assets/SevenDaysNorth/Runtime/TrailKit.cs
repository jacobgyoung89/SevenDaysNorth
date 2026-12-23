using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    // Slot numbers are part of save version 1 and match TrailKit.json.
    public enum Gear { None=-1, Pack, Map, Compass, Bottle, Food, Light, Journal, Tent, Bag, Coffee, Cook, Rod, Aid, Fire, Watch, Work, Mug, Meal, Stove, Gas, Kettle, Pot, Pan, Spoon, Grounds, Wood, Oats, Hash, Fish, Camera, Tackle }

    [Serializable]
    public class Bindings
    {
        public Key forward=Key.W, back=Key.S, left=Key.A, right=Key.D, sprint=Key.LeftShift, crouch=Key.LeftCtrl;
        public Key interact=Key.E, pack=Key.Tab, map=Key.M, compass=Key.C, light=Key.F,
            journal=Key.J, bottle=Key.B, use=Key.R, lower=Key.Q, sit=Key.Z, wait=Key.Y, mug=Key.G, cycle=Key.X, watch=Key.T, menu=Key.Escape;
        public bool Valid()
        {
            var used=new System.Collections.Generic.HashSet<Key>();
            foreach(var field in typeof(Bindings).GetFields())
            {
                var key=(Key)field.GetValue(this);
                if(key==Key.None || !Enum.IsDefined(typeof(Key),key) || !used.Add(key)) return false;
            }
            return true;
        }
    }

    [Serializable]
    public class TrekSettings
    {
        public bool toggleCameraAim;
        [Range(.5f,6)] public float keyboardZoomRate=2;
        [Range(1,8)] public float maxZoom=4;
        [Range(.1f,1)] public float zoomStep=.5f;
        [Range(.08f,.65f)] public float raiseSeconds=.24f;
        [Range(480,1920)] public int photoWidth=960;
        [Range(1,120)] public int photoLimit=36;
        public Fishery fishery=new Fishery();
        public Ecology ecology=new Ecology();
        public Bindings keys=new Bindings();
        [Range(1.2f,3.5f)] public float interactionDistance=2.05f;
        [Range(0,1.4f)] public float handlingMotion=1;
        [Range(0,1)] public float cameraMotion=.3f;
        [Range(-180,180)] public float northYaw;
        public bool coffeeGuide=true;
        public bool showPosition, highBeamShadows;
        public string trailLabel="Trailhead", lakeLabel="Loon Lake", bendLabel="Birch Bend";
        [Range(.4f,2)] public float actionDuration=1;
        [Range(.05f,1)] public float branchKg=.32f;
        [Range(1,4)] public int sticksPerBundle=2;
        [Range(5,90)] public float burnMinutes=34;
        [Range(.25f,4)] public float gasRate=1;
        [Range(.3f,10)] public float boilMinutes=1.6f;
        [Range(.5f,12)] public float cookMinutes=2;
        [Range(1,12)] public int sleepHours=8;
        [Range(2,45)] public float restMinutesPerSecond=17;
        [Min(100)] public int capacityMl=1000;
        [Min(1)] public int sipMl=200;
        [Min(1)] public float batterySeconds=900;
        [Min(0)] public float gameMinutesPerSecond=.2f;
        [Min(0)] public float waterPerHour=5, nutritionPerHour=3.5f, fatiguePerHour=4, restPerHour=4;
        [Min(0)] public float seatedWater=2.6f,seatedFood=2,seatedEnergy=2,sleepWater=1.7f,sleepFood=1.25f,sleepEnergy=10;
        [Min(0)] public float sprintCost=6, recovery=7, walkCost=.3f, loadPenalty=.006f;
        [Range(1,50)] public float lowThreshold=25;
        [Range(1,50)] public float resumeSprint=20;
        [Min(0)] public float hydrationPerLitre=65, nutritionPerBar=24;
    }

    [Serializable]
    public class ItemSpec
    {
        public string name,category,description;
        public float kg;
        public int count,limit;
    }

    [Serializable]
    public class TrailKit
    {
        public ItemSpec[] items;
        public ItemSpec this[Gear gear] => items[(int)gear];
        public static TrailKit Read()
        {
            var kit=JsonUtility.FromJson<TrailKit>(Resources.Load<TextAsset>("TrailKit").text);
            if(kit.items.Length!=(int)Gear.Fire+1) throw new InvalidOperationException("TrailKit slot mismatch");
            foreach(var i in kit.items)
                if(i.count<1 || i.count>i.limit || i.kg<0 || string.IsNullOrEmpty(i.name))
                    throw new InvalidOperationException("Invalid starting equipment");
            return kit;
        }
    }

    [Serializable]
    public class TrekState
    {
        public BoatState boat=new BoatState(),homeBoat=new BoatState();
        public Vector3 homeFeet;
        public float homeYaw;
        public Journey journey=new Journey();
        public Notebook book=new Notebook();
        public CampState camp=new CampState();
        public int WorldDay => 1+(int)((480+minutes)/1440);
        public int Clock => (480+(int)minutes)%1440;
        public int version, day, page, discoveries, waterMl;
        public int[] counts;
        public Gear held;
        public bool untreated, beam, pickedUp, tired;
        public float hydration, nutrition, energy, stamina, battery, minutes;
        public Vector3 position;
        public float yaw,pitch;

        public static TrekState New(TrailKit kit,TrekSettings cfg,Vector3 start,float heading)
        {
            return new TrekState {
                version=4,day=1,held=Gear.None,position=start,yaw=heading,
                counts=Array.ConvertAll(kit.items,i=>i.count),waterMl=cfg.capacityMl,
                battery=cfg.batterySeconds,hydration=80,nutrition=78,energy=90,stamina=100
            };
        }

        public bool Valid(TrailKit kit,TrekSettings cfg)
        {
            if(version!=4 || boat==null || !boat.Valid() || journey==null || !journey.Valid() || book==null || !book.Valid() || camp==null || !camp.Valid(this,cfg) || day!=1 || counts==null || counts.Length!=kit.items.Length ||
                discoveries<0 || discoveries>7 || page<0 || page>2 ||
                waterMl<0 || waterMl>cfg.capacityMl || (untreated && waterMl==0) ||
                !In(battery,cfg.batterySeconds) || !In(minutes,10000000) ||
                !In(stamina,100) || !In(nutrition,100) || !In(energy,100) || !In(hydration,100) ||
                !(boat.river?position.x>80 && position.x<10000:In(Abs(position.x),42.4f)) || !In(Abs(position.z),46.4f) || !In(Abs(position.y),8) ||
                !In(Abs(pitch),85) || !In(Abs(yaw),360) || (held!=Gear.None && !Handheld(held)) ||
                (beam && (held!=Gear.Light || battery<=0))) return false;
            if(boat.river && (homeBoat==null || !homeBoat.Valid() || homeBoat.river || homeBoat.aboard || camp.inside || camp.seated || boat.carrying && held!=Gear.None))return false;
            if(boat.aboard && (camp.seated || camp.inside || held!=Gear.None && held!=Gear.Camera ||
                (position-boat.point).sqrMagnitude>.04f)) return false;
            for(int i=0;i<counts.Length;i++)
                if(counts[i]<0 || counts[i]>kit.items[i].limit || (i!=(int)Gear.Food && counts[i]!=1)) return false;
            return true;
        }

        static bool In(float value,float max) => value>=0 && value<=max;
        public static bool Handheld(Gear g) => g==Gear.Camera || g==Gear.Rod || g==Gear.Map || g==Gear.Compass || g==Gear.Bottle ||
            g==Gear.Light || g==Gear.Journal || g==Gear.Watch || g==Gear.Mug || g==Gear.Meal || Portable(g);
        public static bool Portable(Gear g)=>g==Gear.Tent || g==Gear.Bag || g==Gear.Fire || g==Gear.Pack ||
            g==Gear.Stove || g==Gear.Kettle || g==Gear.Pot || g==Gear.Pan || g==Gear.Wood;
        public bool Equip(Gear g)
        {
            if(g!=Gear.None && (!Handheld(g) || (g<=Gear.Fire && counts[(int)g]<1))) return false;
            if(!camp.Available(g)) return false;
            held=g;
            if(g!=Gear.Light) beam=false;
            return true;
        }

        public bool Add(Gear g,int amount,TrailKit kit)
        {
            int i=(int)g;
            if(i<0 || i>=counts.Length || amount<1 || amount>kit[g].limit-counts[i]) return false;
            counts[i]+=amount;
            return true;
        }

        public float Weight(TrailKit kit)
        {
            float kg=waterMl*.001f;
            for(int i=0;i<counts.Length;i++) kg+=kit.items[i].kg*counts[i];
            return camp.Carried(kg,kit,waterMl)+.23f+(camp.Out(Site.Pack) && held==Gear.Rod?kit[Gear.Rod].kg:0);
        }

        public bool Eat(TrekSettings cfg)
        {
            if(counts[(int)Gear.Food]<=0 || nutrition>=100) return false;
            counts[(int)Gear.Food]--;
            nutrition=Min(100,nutrition+cfg.nutritionPerBar);
            return true;
        }

        public bool Drink(TrekSettings cfg)
        {
            if(untreated || waterMl<=0 || hydration>=100) return false;
            int sip=Min(waterMl,cfg.sipMl);
            waterMl-=sip;
            hydration=Min(100,hydration+cfg.hydrationPerLitre*sip*.001f);
            return true;
        }

        public bool Collect(TrekSettings cfg)
        {
            if(held!=Gear.Bottle || waterMl!=0) return false;
            waterMl=cfg.capacityMl;
            untreated=true;
            return true;
        }

        public float Pace(float load,TrekSettings cfg) =>
            Clamp(1-load*cfg.loadPenalty,.82f,1)*Lerp(.88f,1,energy/cfg.lowThreshold);

        public void Rest(float elapsed,bool sleep,TrekSettings cfg)
        {
            minutes+=elapsed;
            camp.kitchen.alert=Max(0,camp.kitchen.alert-elapsed);
            float hours=elapsed/60;
            hydration=Max(0,hydration-hours*(sleep?cfg.sleepWater:cfg.seatedWater));
            nutrition=Max(0,nutrition-hours*(sleep?cfg.sleepFood:cfg.seatedFood));
            energy=Min(100,energy+hours*(sleep?cfg.sleepEnergy:cfg.seatedEnergy));
            stamina=Min(100,stamina+elapsed*cfg.recovery*.5f);
            if(stamina>=cfg.resumeSprint) tired=false;
        }

        public void Tick(float dt,bool moving,bool running,float load,TrekSettings cfg)
        {
            float elapsed=dt*cfg.gameMinutesPerSecond;
            minutes+=elapsed;
            camp.kitchen.alert=Max(0,camp.kitchen.alert-elapsed);
            float hours=elapsed/60;
            hydration=Max(0,hydration-hours*(camp.seated?cfg.seatedWater:cfg.waterPerHour)*(running?1.6f:1));
            nutrition=Max(0,nutrition-hours*(camp.seated?cfg.seatedFood:cfg.nutritionPerHour));
            energy=Clamp(energy+hours*(moving?-cfg.fatiguePerHour*(camp.kitchen.alert>0?.8f:1):camp.seated?cfg.seatedEnergy:cfg.restPerHour),0,100);
            float recharge=cfg.recovery*Lerp(.45f,1,Min(energy,Min(hydration,nutrition))/cfg.lowThreshold);
            float cost=running?cfg.sprintCost*(1+load*cfg.loadPenalty*2):
                moving?cfg.walkCost-recharge*.55f:-recharge;
            stamina=Clamp(stamina-dt*cost,0,100);
            if(stamina<=0) tired=true;
            if(stamina>=cfg.resumeSprint) tired=false;
            if(beam)
            {
                battery=Max(0,battery-dt);
                if(battery==0) beam=false;
            }
        }
    }
}
