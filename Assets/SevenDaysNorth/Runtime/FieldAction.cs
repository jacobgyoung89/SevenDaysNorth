using UnityEngine;

namespace SevenDaysNorth
{
    public enum FieldVerb { Idle, Equip, Unequip, Inspect, Consume, Drink, PickUp, Stow, Open, Close, Read, Collect, Use, Camp, Sip, Dine }

    // One finite action at a time. The midpoint is an explicit gameplay event.
    // Progress waits for the required grip, so a slow draw cannot skip the event.
    public sealed class FieldAction
    {
        public FieldVerb Verb {get;private set;}
        public Gear Prop {get;private set;}
        public float Phase {get;private set;}
        public bool Committed {get;private set;}
        public bool Busy => Verb!=FieldVerb.Idle;
        float duration,eventPhase;

        public bool Begin(FieldVerb verb,Gear prop,float seconds,float commit)
        {
            if(Busy || verb==FieldVerb.Idle || seconds<=0 || commit<=0 || commit>1) return false;
            Verb=verb;
            Prop=prop;
            duration=seconds;
            eventPhase=commit;
            Committed=false;
            Phase=0;
            return true;
        }

        public bool Advance(float dt,bool ready)
        {
            if(!Busy || !ready) return false;
            Phase=Mathf.Clamp01(Phase+dt/duration);
            if(!Committed && Phase>=eventPhase)
            {
                Committed=true;
                return true;
            }
            return false;
        }

        public void End()
        {
            Phase=0;
            Verb=FieldVerb.Idle;
            Prop=Gear.None;
            Committed=false;
        }

        public float Window(float start,float end) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,Phase));
    }
}
