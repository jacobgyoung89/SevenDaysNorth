using UnityEngine;

namespace SevenDaysNorth
{
    public sealed class FieldStop : MonoBehaviour,IInspectable
    {
        public Backpack trip;
        public bool food;
        public FieldVerb Verb => food?FieldVerb.PickUp:FieldVerb.Inspect;
        public string Prompt => food?"Pick up oat bar":"Inspect the trail register";
        public string Inspect()
        {
            if(!food)
            {
                trip.Discover(2);
                return "A pencil note in the margin. Two loons, just after dawn.";
            }
            return trip.ReachFor(GetComponent<Collider>())?null:"Move closer or check the food pouch.";
        }
    }
}
