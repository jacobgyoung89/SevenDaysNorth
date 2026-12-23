using UnityEngine;

namespace SevenDaysNorth
{
    public sealed class StoryCache:MonoBehaviour,IInspectable
    {
        internal Backpack pack;
        internal CacheSpec spec;
        public FieldVerb Verb=>FieldVerb.Inspect;
        public string Prompt=>"Inspect "+spec.label;
        public string Inspect()=>pack.InspectCache(spec);
    }
}
