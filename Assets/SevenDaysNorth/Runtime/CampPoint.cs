using UnityEngine;

namespace SevenDaysNorth
{
    public enum Site { Pack, Tent, Fire, Stove, Branch, Seat }
    public enum Job { Place, Wear, Browse, Pack, Open, Close, Enter, Exit, Bed, Roll,
        Gather, Feed, Light, Quench, Kettle, Pot, Pan, Fill, Decant, Brew, Pour, Lift, Add, Serve, Clear, Status, Empty, Sip, Sit, Sleep, Stand }

    [System.Serializable]
    public struct Footprint
    {
        public bool placed;
        public Vector3 point;
        public float yaw;
    }

    [System.Serializable]
    public sealed partial class CampState
    {
        public Footprint[] spots=new Footprint[4];
        public Kitchen kitchen=new Kitchen();
        public bool seated;
        public Vector3 seat;
        public bool open,inside,bed,lit;
        public int wood,collected;
        public float reserve,burn,woodKg=.32f;
        [System.NonSerialized] public float glow;
        public bool Out(Site id)=>spots[(int)id].placed;
        public Vector3 At(Site id)=>spots[(int)id].point;

        public bool Available(Gear item)
        {
            switch(item)
            {
                case Gear.Pack: return !Out(Site.Pack);
                case Gear.Stove: return !Out(Site.Stove);
                case Gear.Bag: return !bed;
                case Gear.Tent: return !Out(Site.Tent);
                case Gear.Wood: return wood>0;
                case Gear.Meal: return kitchen.portion!=Recipe.None;
                case Gear.Mug: return !kitchen.waiting;
                case Gear.Kettle: return kitchen.vessel!=Vessel.Kettle;
                case Gear.Pan: return kitchen.vessel!=Vessel.Pan;
                case Gear.Pot: return kitchen.vessel!=Vessel.Pot;
                default: return true;
            }
        }
        public float Carried(float total,TrailKit kit,int waterMl)
        {
            float cup=kitchen.waiting?0:kitchen.mug*.001f;
            if(kitchen.portion!=Recipe.None) cup+=kitchen.portion==Recipe.Fish?.45f:kitchen.portion==Recipe.Hash?.352f:.334f;
            // The bottle, navigation tools, torch and gathered sticks stay on the hiker.
            if(Out(Site.Pack)) return cup+waterMl*.001f+wood*woodKg+
                kit[Gear.Map].kg+kit[Gear.Compass].kg+kit[Gear.Bottle].kg+kit[Gear.Light].kg+kit[Gear.Journal].kg;
            total+=.2f*kitchen.fish+cup+.012f*kitchen.grounds+.084f*kitchen.oats+.102f*kitchen.hash;
            total+=wood*woodKg;
            if(Out(Site.Stove)) total-=.31f;
            if(kitchen.vessel!=Vessel.None) total-=kitchen.vessel==Vessel.Pot?.12f:.115f;
            if(kitchen.waiting || kitchen.filter) total-=.075f;
            if(Out(Site.Tent)) total-=kit[Gear.Tent].kg;
            if(bed) total-=kit[Gear.Bag].kg;
            return total;
        }
    }

    public sealed class CampPoint : MonoBehaviour,IInspectable
    {
        public Backpack pack;
        public Site site;
        public int index;
        public FieldVerb Verb=>FieldVerb.Camp;
        public string Prompt=>pack.Describe(this);
        public string Inspect()=>pack.Interact(this);
    }
}
