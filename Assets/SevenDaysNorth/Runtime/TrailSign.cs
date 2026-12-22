using UnityEngine;

namespace SevenDaysNorth
{
    public sealed class TrailSign : MonoBehaviour, IInspectable
    {
        public string Prompt => "Read trail marker";
        public string Inspect() => "North trail  /  Keep the lake on your right.";
    }
}
