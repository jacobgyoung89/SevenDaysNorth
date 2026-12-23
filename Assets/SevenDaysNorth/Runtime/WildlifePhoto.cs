using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    [System.Serializable] public sealed class WildlifePhoto
    {
        public string id;
        public int day,minute;
        public Vector3 location;
        public WildKind species;
        public float distance,frameFraction;
    }

    public sealed partial class Backpack
    {
        // Shutter only. Measure the pixels actually contributed by each candidate
        // against a second exposure from the same lens without that resident.
        WildlifePhoto Subject(Camera cam,RenderTexture frame,Texture2D photo,string id)
        {
            WildlifePhoto best=null;
            int w=frame.width,h=frame.height;
            Color32[] original=null;
            Texture2D comparison=null;
            try
            {
                foreach(var a in residents)
                {
                    var rig=a.rig;
                    if(!a.awake || !rig.root.gameObject.activeInHierarchy || rig.dive>0 ||
                        rig.body.position.y<lake.SurfaceHeight-.12f && rig.spec.aquatic) continue;
                    var bounds=rig.body.GetComponent<Renderer>().bounds;
                    bounds.Encapsulate(rig.neck.GetComponent<Renderer>().bounds);
                    float distance=Vector3.Distance(cam.transform.position,bounds.center);
                    var center=cam.WorldToViewportPoint(bounds.center);
                    if(center.z<cam.nearClipPlane || center.z>cam.farClipPlane) continue;
                    float left=1,right=0,top=0,bottom=1;
                    for(int i=0;i<8;i++)
                    {
                        var p=cam.WorldToViewportPoint(bounds.center+Vector3.Scale(bounds.extents,
                            new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                        if(p.z<=0 || !float.IsFinite(p.x) || !float.IsFinite(p.y)) continue;
                        // Projection is unbounded. Intersect with the image before
                        // computing coverage or converting to row-major indices.
                        float u=Clamp01(p.x),v=Clamp01(p.y);
                        left=Min(left,u);right=Max(right,u);
                        top=Max(top,v);bottom=Min(bottom,v);
                    }
                    float threshold=Settings.ecology.minPhotoFraction;
                    if(right<=left || top<=bottom || (right-left)*(top-bottom)<threshold) continue;
                    int x0=Clamp(FloorToInt(left*w),0,w), x1=Clamp(CeilToInt(right*w),0,w);
                    int y0=Clamp(FloorToInt(bottom*h),0,h), y1=Clamp(CeilToInt(top*h),0,h);
                    if(x0>=x1 || y0>=y1) continue;
                    original??=photo.GetPixels32();
                    if(!comparison) comparison=new Texture2D(w,h,TextureFormat.RGB24,false);
                    var parts=rig.root.GetComponentsInChildren<Renderer>();
                    var previous=System.Array.ConvertAll(parts,r=>r.forceRenderingOff);
                    try
                    {
                        foreach(var part in parts) part.forceRenderingOff=true;
                        cam.Render();
                        RenderTexture.active=frame;
                        comparison.ReadPixels(new Rect(0,0,w,h),0,0);
                    }
                    finally
                    {
                        for(int j=0;j<parts.Length;j++) parts[j].forceRenderingOff=previous[j];
                    }
                    var without=comparison.GetPixels32();
                    int pixels=0;
                    for(int y=y0;y<y1;y++)
                    for(int x=x0;x<x1;x++)
                    {
                        int k=y*w+x;
                        var p=original[k]; var q=without[k];
                        if(Abs(p.r-q.r)+Abs(p.g-q.g)+Abs(p.b-q.b)>32) pixels++;
                    }
                    float fraction=pixels/(float)(w*h);
                    if(fraction<threshold || best!=null && fraction<=best.frameFraction) continue;
                    best=new WildlifePhoto{id=id,day=State.WorldDay,minute=State.Clock,location=cam.transform.position,
                        species=rig.spec.kind,distance=distance,frameFraction=fraction};
                }
                return best;
            }
            finally {if(comparison) Destroy(comparison);}
        }
    }
}
