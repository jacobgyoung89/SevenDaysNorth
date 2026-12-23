using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    // The understory is batched. Index solid footprints without changing player physics.
    internal sealed class WildlifeMap
    {
        struct Footprint { public Vector2 start,span; public float radius,top; }
        readonly Dictionary<Vector2Int,List<Footprint>> cells=new();
        public void Clear()=>cells.Clear();
        static int Cell(float f)=>FloorToInt(f/4);
        public void Add(Vector3 a,Vector3 b,float radius)
        {
            var shape=new Footprint{start=new Vector2(a.x,a.z),span=new Vector2(b.x-a.x,b.z-a.z),radius=radius,top=Max(a.y,b.y)+radius};
            for(int x=Cell(Min(a.x,b.x)-radius);x<=Cell(Max(a.x,b.x)+radius);x++)
            for(int z=Cell(Min(a.z,b.z)-radius);z<=Cell(Max(a.z,b.z)+radius);z++)
            {
                var key=new Vector2Int(x,z);
                if(!cells.TryGetValue(key,out var list)) cells[key]=list=new List<Footprint>();
                list.Add(shape);
            }
        }
        public bool ClearAt(Vector3 p,float radius,bool sight=false)
        {
            for(int x=Cell(p.x-radius);x<=Cell(p.x+radius);x++)
            for(int z=Cell(p.z-radius);z<=Cell(p.z+radius);z++)
            {
                if(!cells.TryGetValue(new Vector2Int(x,z),out var list)) continue;
                foreach(var f in list)
                {
                    if(sight && p.y>f.top) continue;
                    var offset=new Vector2(p.x,p.z)-f.start;
                    float t=Clamp01(Vector2.Dot(offset,f.span)/Max(.0001f,f.span.sqrMagnitude));
                    if((offset-t*f.span).sqrMagnitude<(radius+f.radius)*(radius+f.radius)) return false;
                }
            }
            return true;
        }
    }
}
