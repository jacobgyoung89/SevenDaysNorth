using UnityEngine;

namespace SevenDaysNorth
{
    public sealed class FieldStop : MonoBehaviour,IInspectable
    {
        public Backpack trip;
        public bool food;
        public string Prompt => food?"Pick up oat bar":"Inspect the trail register";
        public string Inspect()
        {
            if(!food)
            {
                trip.Discover(2);
                return "A pencil note in the margin. Two loons, just after dawn.";
            }
            if(!trip.TakeBar()) return "No room in the food pouch.";
            gameObject.SetActive(false);
            return "Packed one oat bar.";
        }
    }
}
