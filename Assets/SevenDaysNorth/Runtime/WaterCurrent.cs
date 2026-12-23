using UnityEngine;

namespace SevenDaysNorth
{
    // Local +Z is downstream. A rotated volume can overlap its neighbours.
    public sealed class WaterCurrent:MonoBehaviour
    {
        public Vector3 size=new(10,3,9);
        [Range(0,4)] public float speed=.38f;
        [Range(.1f,5)] public float feather=2;
        [Range(0,.5f)] public float turbulence=.06f;
        public bool gizmos=true;

        public Vector3 Sample(Vector3 world,float time)
        {
            var p=transform.InverseTransformPoint(world);
            float edge=Mathf.Min(size.x*.5f-Mathf.Abs(p.x),size.z*.5f-Mathf.Abs(p.z));
            edge=Mathf.Min(edge,(size.y*.5f-Mathf.Abs(p.y))*4);
            float t=Mathf.SmoothStep(0,1,edge/Mathf.Max(.01f,feather));
            var v=transform.forward+transform.right*(turbulence*Mathf.Sin(p.z+time*.85f));
            return Vector3.ProjectOnPlane(v,Vector3.up)*speed*t;
        }
        void OnDrawGizmos()
        {
            if(!gizmos)return;
            var old=Gizmos.matrix;
            Gizmos.matrix=transform.localToWorldMatrix;
            Gizmos.color=Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero,size);
            var tip=Vector3.forward*speed*3;
            Gizmos.DrawLine(Vector3.zero,tip);
            foreach(int i in new[]{-1,1}) Gizmos.DrawLine(tip,tip+new Vector3(i*.25f,0,-.4f));
            Gizmos.matrix=old;
        }
    }
}
