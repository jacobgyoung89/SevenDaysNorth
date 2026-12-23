using UnityEngine;

namespace SevenDaysNorth
{
    // Local XZ rectangle. Aquatic routes still require actual navigable water.
    public sealed class WildlifeHabitat : MonoBehaviour
    {
        public Habitat habitat=Habitat.Clearing;
        public Vector2 size=new Vector2(12,12);
        internal bool Contains(Vector3 p)
        {
            var local=transform.InverseTransformPoint(p);
            return Mathf.Abs(local.x)<=size.x*.5f && Mathf.Abs(local.z)<=size.y*.5f;
        }
        void OnDrawGizmosSelected()
        {
            var original=Gizmos.matrix;
            Gizmos.matrix=transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero,new Vector3(size.x,1,size.y));
            Gizmos.matrix=original;
        }
    }
}
