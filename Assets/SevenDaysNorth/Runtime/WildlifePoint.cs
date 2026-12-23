using UnityEngine;

namespace SevenDaysNorth
{
    public enum Activity { Graze,Drink,Forage,Rest,Wade,Observe }

    // Optional hand-authored sites supplement terrain-derived opportunities.
    public sealed class WildlifePoint : MonoBehaviour
    {
        public Activity activity;
        public WildKind[] species;
        [Min(.25f)] public float radius=1.6f;
        [Range(1,6)] public int capacity=1;
        public Vector2 seconds=new Vector2(4,10);
        public bool Accepts(WildKind k)=>species==null || species.Length==0 || System.Array.IndexOf(species,k)>=0;
        void OnDrawGizmosSelected(){ Gizmos.color=Color.green;Gizmos.DrawWireSphere(transform.position,radius); }
    }
}
