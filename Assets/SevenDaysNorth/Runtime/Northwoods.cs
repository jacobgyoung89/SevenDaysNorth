using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    internal sealed partial class Northwoods
    {
        readonly Trailhead owner;
        readonly int level;
        readonly Material woods;
        readonly Mesh[,] models = new Mesh[21,2];
        readonly ForestForms forms = new ForestForms(3207);
        readonly float[,] shade=new float[181,197];
        readonly List<Vector3> trunks=new List<Vector3>();
        readonly ForestForms sites=new ForestForms(709);
        TreeBatches batches;
        float R(float lo=0,float hi=1) => sites.R(lo,hi);
        static readonly Vector3 Y=Vector3.up;

        public Northwoods(Trailhead root)
        {
            owner=root;
            level=(int)owner.quality;
            woods=owner.Surface("NorthGrove");
            woods.enableInstancing=SystemInfo.supportsInstancing;
        }

        public static float Trail(float z) => 5*Sin(z*.12f)+2*Sin(z*.23f);
        public static float Width(float z) => .68f+.1f*Sin(z*.76f)+.105f*Sin(z*.29f);
        public static float Shore(float x,float z) =>
            (Sqrt(Pow((x-20)/12,2)+Pow((z-6)/17,2))-1)*13+
            .47f*Sin(z*.7f)+.41f*Cos(x*.93f+z*.17f)+.16f*Sin(x*1.7f+z*1.1f);
        static float Noise(float x,float z,float scale) => PerlinNoise(91+x*scale,57+z*scale);
        public static Vector3 Ground(float x,float z)
        {
            float dist=Abs(x-Trail(z));
            float hill=1.95f+Sin(x*.13f+z*.06f)+.68f*Cos(z*.15f)
                +SmoothStep(0,1,dist*.35f)*(.74f*(Noise(x,z,.18f)-.5f)+.09f*Sin(x*2+z));
            float beach=Shore(x,z);
            // Preserve the beach and continue the slope into a deeper, rounded basin.
            float h=Lerp(Min(beach*.245f,2),hill,SmoothStep(0,1,beach/8));
            if (beach < -3)
            {
                float radial=Pow((x-20)/12,2)+Pow((z-6)/17,2);
                h=Lerp(h,-3.8f+3.4f*radial,SmoothStep(0,1,(-beach-3)/6));
            }
            return new Vector3(x,h,z);
        }
        public static Vector3 Spawn => Ground(Trail(-36),-36)+Y*.15f;
        public static void LightScene(Light sun)
        {
            sun.color=new Color(1,.845f,.665f);
            sun.intensity=1.52f;
            RenderSettings.fogColor=new Color(.79f,.81f,.78f);
            RenderSettings.fogStartDistance=10;
            RenderSettings.fogEndDistance=54;
        }

        public void Build()
        {
            if(Application.isPlaying && woods.enableInstancing)
                batches=owner.Child("Instanced trees").AddComponent<TreeBatches>();
            Forest();
            var bed=GroundMesh();
            Understory();
            var lake=new Facets();
            var a=new Vector3(6,0,-13);
            var b=a+Vector3.forward*38;
            lake.Triangle(a,b,a+Vector3.right*28,Color.white);
            lake.Triangle(a+Vector3.right*28,b,b+Vector3.right*28,Color.white);
            var water=owner.Child("Lake");
            Render(water,owner.Own(lake.Finish("Water")),owner.Surface("NorthLake"));
            water.AddComponent<WaterBody>().bed=bed;
            var sign=new Facets();
            var post=Ground(Trail(-34)+1.25f,-34);
            sign.Round(post-Y*.22f,.114f,1.9f,Paint(0x69442e),.105f);
            sign.Round(post+Y*1.31f,.118f,.22f,Paint(0xf4c050),.118f);
            owner.Draw("Blaze",sign,false);
            owner.Box("Read marker",post+Y*.8f,new Vector3(.38f,1.8f,.38f)).AddComponent<TrailSign>();
            for(int s=-1;s<=1;s+=2)
            {
                owner.Box("Limit",new Vector3(s*43,3,0),new Vector3(1,18,96));
                owner.Box("Limit",new Vector3(0,3,s*47),new Vector3(88,18,1));
            }
        }

        static Renderer Render(GameObject go,Mesh mesh,Material m,bool solid=false)
        {
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=m;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            if(solid) go.AddComponent<MeshCollider>().sharedMesh=mesh;
            return renderer;
        }

        // One soft footprint at the roots and another along the sun's projected direction.
        void Shadow(Vector3 p,float r,float weight)
        {
            int u=RoundToInt(2*(p.x+45)),v=RoundToInt(2*(p.z+49)),n=CeilToInt(2*r);
            for(int i=Max(0,u-n);i<=Min(180,u+n);i++)
            for(int j=Max(0,v-n);j<=Min(196,v+n);j++)
            {
                float t=Clamp01(1-((i-u)*(i-u)+(j-v)*(j-v))/(4*r*r));
                shade[i,j]=1-(1-shade[i,j])*(1-weight*t*t);
            }
        }

        void Forest()
        {
            for(int i=0;i<1150*owner.density;i++)
            {
                float x=R(-44,44),z=R(-48,48),wet=Shore(x,z);
                float crowd=Noise(x,z,.069f);
                if(wet<1.35f || Abs(x-Trail(z))<2.22f || R()>Clamp01((crowd-.23f)*2.8f)) continue;
                var p=Ground(x,z);
                bool close=false;
                foreach(var q in trunks) if((p-q).sqrMagnitude<5.1f){close=true;break;}
                if(close) continue;
                trunks.Add(p);
                float patch=Noise(x,z,.034f)+R(-.13f,.13f);
                int kind=wet<4?1:patch<.35f?2:patch<.46f?0:patch<.55f?3:patch<.66f?4:5;
                if(R()<.045f) kind=6;
                int variant=(int)R(0,3),key=kind*3+variant;
                float age=R(.59f,1.24f),w=age*R(.76f,1.18f);
                var scale=new Vector3(w,age,w);
                var rot=Quaternion.Euler(0,R(0,360),0);
                if(!models[key,0])
                {
                    for(int j=0;j<2;j++)
                        models[key,j]=owner.Own(new ForestForms(241+key).Tree((Species)kind,variant,j==1));
                }
                float range=16+8*level;
                if(batches!=null)
                    batches.Add(woods,models[key,0],models[key,1],Matrix4x4.TRS(p,rot,scale),range);
                else
                {
                    var go=owner.Child(((Species)kind).ToString());
                    go.transform.SetPositionAndRotation(p,rot);
                    go.transform.localScale=scale;
                    var lod=go.AddComponent<LODGroup>();
                    var near=owner.Child("Branches");
                    var far=owner.Child("Silhouette");
                    near.transform.SetParent(go.transform,false);
                    far.transform.SetParent(go.transform,false);
                    lod.SetLODs(new[]{new LOD(.34f-level*.074f,new[]{Render(near,models[key,0],woods)}),
                        new LOD(.044f,new[]{Render(far,models[key,1],woods)})});
                    lod.RecalculateBounds();
                }
                float size=(kind==4?.42f:.31f)*w;
                owner.Box("Bole",p+Y*2,new Vector3(size,5,size));
                Shadow(p,1.85f*w,.68f);
                if(kind!=6)
                {
                    Shadow(p+new Vector3(-3,0,3.4f)*age,4.35f*w,.76f);
                    Shadow(p+new Vector3(-1.6f,0,1.7f)*age,1.12f*w,.56f);
                }
            }
        }

        MeshCollider GroundMesh()
        {
            const int nx=177,nz=193;
            var verts=new Vector3[nx*nz];
            var colors=new Color32[verts.Length];
            var tris=new int[(nx-1)*(nz-1)*6];
            int t=0;
            bool linear=QualitySettings.activeColorSpace==ColorSpace.Linear;
            for(int j=0;j<nz;j++)
            for(int i=0;i<nx;i++)
            {
                float x=i*.5f-44,z=j*.5f-48;
                int k=i+nx*j;
                verts[k]=Ground(x,z);
                float grit=Noise(x,z,1.24f),patch=Noise(x,z,.24f);
                float edge=Abs(x-Trail(z))+(grit-.5f)*.37f-Width(z);
                Color turf=Color.Lerp(Paint(0x505e35),Paint(0xa48b51),patch);
                turf=Color.Lerp(turf,Paint(0x7e4a27),SmoothStep(0,.71f,(Noise(x,z,.45f)-.49f)*3));
                Color soil=Color.Lerp(Paint(0x946140),Paint(0xd3ac77),.38f*grit+.62f*patch);
                Color c=Color.Lerp(soil,turf,SmoothStep(0,1,(edge+.31f)/.7f));
                c=Color.Lerp(Paint(0x45645c),Color.Lerp(Paint(0xbba67d),c,SmoothStep(0,1,Shore(x,z)/1.65f)),
                    Clamp01(1+Shore(x,z)));
                float shadow=shade[i+2,j+2]*(.74f+.27f*grit);
                c*=Color.Lerp(Color.white,new Color(.48f,.57f,.68f),shadow)*(.91f+.17f*grit);
                colors[k]=linear?c.linear:c;
                if(i==0||j==0) continue;
                tris[t++]=k-nx-1; tris[t++]=k-1; tris[t++]=k;
                tris[t++]=k-nx-1; tris[t++]=k; tris[t++]=k-nx;
            }
            var mesh=owner.Own(new Mesh{name="Forest floor",hideFlags=HideFlags.DontSave});
            mesh.vertices=verts;
            mesh.colors32=colors;
            mesh.triangles=tris;
            mesh.RecalculateNormals();
            return Render(owner.Child("Footpath"),mesh,woods,true).GetComponent<MeshCollider>();
        }
    }
}
