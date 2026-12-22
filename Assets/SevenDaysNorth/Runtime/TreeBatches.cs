using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SevenDaysNorth
{
    public sealed class TreeBatches : MonoBehaviour
    {
        sealed class Stand
        {
            public Mesh near,far;
            public readonly List<Matrix4x4> trees=new List<Matrix4x4>();
        }
        readonly Dictionary<Mesh,Stand> stands=new Dictionary<Mesh,Stand>();
        readonly Matrix4x4[] close=new Matrix4x4[256], distant=new Matrix4x4[256];
        Material surface;
        public bool CastBeamShadows { get; set; }
        float rangeSquared;
        Camera eyes;
        readonly Plane[] planes=new Plane[6];

        internal void Add(Material material,Mesh near,Mesh far,Matrix4x4 transformMatrix,float range)
        {
            surface=material;
            rangeSquared=range*range;
            if(!stands.TryGetValue(near,out var group)) stands[near]=group=new Stand{near=near,far=far};
            group.trees.Add(transformMatrix);
        }

        void LateUpdate() => Submit();

        public void Submit()
        {
            if(!eyes) eyes=Camera.main;
            if(!eyes) return;
            Vector3 origin=eyes.transform.position;
            GeometryUtility.CalculateFrustumPlanes(eyes,planes);
            var settings=new RenderParams(surface){shadowCastingMode=CastBeamShadows?ShadowCastingMode.On:ShadowCastingMode.Off,
                receiveShadows=false,lightProbeUsage=LightProbeUsage.Off};
            foreach(var group in stands.Values)
            {
                int a=0,b=0;
                foreach(var matrix in group.trees)
                {
                    Vector3 p=matrix.GetColumn(3);
                    float d=(origin-p).sqrMagnitude;
                    if(d>62*62) continue;
                    var bounds=new Bounds(p+Vector3.up*8,new Vector3(14,22,14));
                    if(!GeometryUtility.TestPlanesAABB(planes,bounds)) continue;
                    if(d<rangeSquared) close[a++]=matrix;
                    else distant[b++]=matrix;
                    if(a==close.Length){Graphics.RenderMeshInstanced(settings,group.near,0,close,a);a=0;}
                    if(b==distant.Length){Graphics.RenderMeshInstanced(settings,group.far,0,distant,b);b=0;}
                }
                if(a>0) Graphics.RenderMeshInstanced(settings,group.near,0,close,a);
                if(b>0) Graphics.RenderMeshInstanced(settings,group.far,0,distant,b);
            }
        }
    }
}
