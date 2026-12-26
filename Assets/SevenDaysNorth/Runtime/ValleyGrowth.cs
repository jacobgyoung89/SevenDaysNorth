using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        public enum Foliage { Low, Medium, High }
        public Foliage environment=Foliage.Medium;
        [Range(.6f,1.2f)] public float canopyDensity=1;
        [Range(12,65)] public float shadeDistance=42;
        [Tooltip("Keep large trees clear of these authored positions (world X, Z, radius).")]
        public Vector3[] clearings=new Vector3[0];
        Stand[] trees,layer,stones;
        float treeRange,groundRange;
        int previousCell=-1;
        Foliage lastQuality;
        bool streaming;
        byte[] tread;
        readonly List<int> activeCells=new();
        readonly Stack<int[]> recycled=new();
        readonly int[][] baseCounts=new int[Grid*Grid][];
        static int Cell(float v)=>Clamp((int)((v+1024)/32),0,Grid-1);
        static int TreadIndex(Vector3 p)=>Clamp((int)(p.z+1000),0,1999)*2000+Clamp((int)(p.x+1000),0,1999);

        readonly Stack<List<Matrix4x4>> freeBatches=new();
        bool LandingLane(Vector3 p,float padding)
        {
            foreach(var i in Survey.islands)
                if(Abs(p.z-i.z)<2+padding && Abs(p.x-i.x)<Survey.Channel(i.z).y+14+padding)return true;
            return (Abs(p.z+220)<2.7f+padding && Abs(p.x-185)<13+padding) ||
                   (Abs(p.z-152)<2+padding && Abs(p.x-425)<10+padding) ||
                   (Abs(p.z-360)<2+padding && Abs(p.x-160)<10+padding);
        }
        bool ObscuresTrail(Vector3 p)
        {
            if(LandingLane(p,2.4f) || Inside(p,-403,-322,5) || Inside(p,-269,-755,4.6f))return true;
            // A few metres either side of the centre line are needed for low, broad boughs.
            int at=Pixel(p);
            if(at<Size*5 || at>=Size*(Size-5))return false;
            return mask[at-4].r>64 || mask[at+4].r>64 ||
                   mask[at-4*Size].r>64 || mask[at+4*Size].r>64;
        }

        void PaintBanks()
        {
            for(int j=0;j<Size;j++)
            {
                float z=j*.5f-999.75f;
                var c=Survey.Channel(z);
                int first=Max(0,(int)((1000+c.x-c.y-13)*2));
                for(int i=first;i<Size && i<(1013+c.x+c.y)*2;i++)
                {
                    float x=i*.5f-999.75f;
                    float margin=Max(Abs(x-c.x)-c.y,IslandMargin(x,z));
                    mask[j*Size+i].b=(byte)(255*Clamp01(1-margin/12));
                }
                if(Abs(z-240)<25)
                    for(int i=1792;i<2536;i++)
                    {
                        float x=i*.5f-999.75f;
                        mask[j*Size+i].b=(byte)(255*Clamp01(1-Shore(new Vector3(x,0,z))/6));
                    }
            }
        }
        void Road(Vector3 p,float radius)
        {
            int x=(int)((p.x+1000)*2),z=(int)((p.z+1000)*2),r=CeilToInt(radius*2);
            for(int j=Max(0,z-r);j<=Min(Size-1,z+r);j++)
            for(int i=Max(0,x-r);i<=Min(Size-1,x+r);i++)
            {
                int k=j*Size+i;
                float v=1-((i-x)*(i-x)+(j-z)*(j-z))/(radius*radius*4);
                if(v>0)mask[k].a=(byte)Max(mask[k].a,(int)(255*v));
            }
        }
        static bool Inside(Vector3 p,float x,float z,float radius)
        {
            float dx=p.x-x,dz=p.z-z;
            return dx*dx+dz*dz<radius*radius;
        }
        bool Open(Vector3 p)
        {
            foreach(var c in clearings)if(Inside(p,c.x,c.y,c.z))return true;
            if(Inside(p,-485,-440,52) || Inside(p,-433,-715,13) ||
               Inside(p,-220,-298,9) || Inside(p,630,52,14) || Inside(p,493,126,11))return true;
            if(p.z>790 && p.x<100)
            {
                if(Radius(p.x,p.z,13,840,38,20)<1)return true;
                for(int i=0;i<campSpots.Length;i++)if(Inside(p,campSpots[i].x,campSpots[i].z,13))return true;
            }
            if(p.x>-53 && p.x< -20 && p.z>203 && p.z<230)return true;
            if(p.x> -79 && p.x< -37 && p.z>213 && p.z<248)return true;
            if(p.x>169 && p.x<228 && Abs(p.z+220)<16)return true;
            if(p.x>149 && p.x<210 && Abs(p.z-665)<30)return true;
            if(p.x>100 && p.x<178 && Abs(p.z-753)<16)return true;
            return false;
        }
        Vector3[] campSpots;
        void PlantValley()
        {
            campSpots=new Vector3[4];
            for(int i=0;i<4;i++)campSpots[i]=Survey.Find("tent."+(i+1)).Flat;
            previousCell=-1;activeCells.Clear();streaming=false;
            System.Array.Clear(baseCounts,0,baseCounts.Length);
            for(float x=-1000;x< -629;x+=.75f)Road(new Vector3(x,0,-919+8*Sin((x+694)*.019f)),4.7f);
            for(int x=-659;x<=-622;x++)Road(new Vector3(x,0,-910),13);
            var r=new ForestForms(7611);
            for(float z=-998;z<999;z+=4.1f)
            for(float x=-998;x<999;x+=4.1f)
            {
                var p=Ground(new Vector3(x+r.R(-1.9f,1.9f),0,z+r.R(-1.9f,1.9f)));
                if(BasinWeight(p.x,p.z)>.06f || Open(p))continue;
                var m=mask[Pixel(p)];
                if(m.r>0 || m.a>0)continue;
                float shore=Shore(p);
                if(shore<1.15f || Abs(p.y-Ground(p+forward).y)>.78f)continue;
                float old=oldGrowth.Influence(x,z),birch=meadow.Influence(x,z),wet=marsh.Influence(x,z);
                float noise=PerlinNoise(110+x*.026f,105+z*.026f);
                float cover=1+(oldGrowth.density-1)*old+(meadow.density-1)*birch+(marsh.density-1)*wet;
                if(r.R()>(.26f+noise)*cover*canopyDensity)continue;
                bool grove=birch>.25f || PerlinNoise(x*.008f+12,z*.008f+41)>.67f;
                float v=r.R();
                int kind=shore<8 || wet>.5f?(v<.56f?1:8):old>.45f?(v<.37f?8:v<.7f?0:2):
                    grove?(v<.61f?3:v<.87f?5:4):v<.25f?0:v<.42f?2:v<.59f?7:v<.72f?4:v<.79f?5:v<.88f?3:8;
                if(r.R()<.039f+old*.053f)kind=6;
                if(r.R()<(kind>=3 && kind<=5?.24f:.48f))kind+=9;
                float h=r.R(.82f,1.53f)*(1+old*(oldGrowth.stature-1)+birch*(meadow.stature-1)+wet*(marsh.stature-1));
                if(shore<5)h*=.75f;
                float yaw=r.R(0,360),width=h*r.R(.85f,1.23f);
                if(ObscuresTrail(p) && (kind%9==1 || kind%9==2 || kind%9==8 || LandingLane(p,2.4f)))continue;
                Place(trees[kind],p,yaw,new Vector3(width,h,h));
                Stamp(p,1.62f*h,false);
                Stamp(p+new Vector3(-1.8f,0,1.85f)*h,3.66f*h,false,.74f);
            }
            PaintSettlement();
            tread=new byte[4000000];
            for(int j=0;j<2000;j++)
            for(int i=0;i<2000;i++)
            {
                var m=mask[(j*2+1)*Size+i*2+1];
                tread[j*2000+i]=(byte)Max(m.r,m.a);
            }
        }

        void UpdateRange(Vector3 p)
        {
            float local=BasinWeight(p.x,p.z);
            treeRange=Lerp(environment==Foliage.Low?.60f:environment==Foliage.High?1:.81f,1,local);
            groundRange=detailDistance*Lerp(environment==Foliage.Low?.7f:environment==Foliage.High?1.16f:1,1,local);
            if(environment==Foliage.Low){treeRange*=1-.25f*local;groundRange*=1-.34f*local;}
            if(environment==Foliage.High)groundRange*=1+.18f*local;
            float old=oldGrowth.Influence(p.x,p.z);
            RenderSettings.fogStartDistance=27-12*old;
            RenderSettings.fogEndDistance=215*treeRange;
            RenderSettings.fogColor=Color.Lerp(Color.Lerp(Paint(0xa3b9ba),Paint(0x839f9e),old),
                Paint(0xe1bd93),meadow.Influence(p.x,p.z));
            tone.weight=1;
            lens.farClipPlane=223*treeRange;
            soil.SetFloat("_ShadeRange",shadeDistance);
            int x=Cell(p.x),z=Cell(p.z),id=x+Grid*z;
            if(previousCell==id && lastQuality==environment)return;
            previousCell=id;
            // Only the ground layer streams. Remember the permanent prefix in each
            // batch so border crossings cannot erase landmarks or duplicate plants.
            int range=environment==Foliage.High?4:3;
            for(int j=activeCells.Count-1;j>=0;j--)
            {
                int k=activeCells[j];
                if(lastQuality==environment && Abs(k%Grid-x)<=range && Abs(k/Grid-z)<=range)continue;
                for(int a=0;a<stands.Count;a++)
                {
                    var items=stands[a].cells[k];
                    int n=baseCounts[k][a];
                    if(items==null || items.Count==n)continue;
                    if(n==0)
                    {
                        items.Clear();
                        freeBatches.Push(items);
                        stands[a].cells[k]=null;
                    }
                    else items.RemoveRange(n,items.Count-n);
                }
                recycled.Push(baseCounts[k]);baseCounts[k]=null;
                activeCells.RemoveAt(j);
            }
            lastQuality=environment;
            streaming=true;
            for(int v=Max(0,z-range);v<=Min(Grid-1,z+range);v++)
            for(int u=Max(0,x-range);u<=Min(Grid-1,x+range);u++)
            {
                int k=u+v*Grid;
                if(baseCounts[k]!=null)continue;
                activeCells.Add(k);
                var counts=baseCounts[k]=recycled.Count>0?recycled.Pop():new int[stands.Count];
                for(int a=0;a<stands.Count;a++)counts[a]=stands[a].cells[k]?.Count??0;
                GrowCell(k,u*32-1024,v*32-1024);
            }
            streaming=false;
        }

        void GrowCell(int id,int x,int z)
        {
            var r=new ForestForms(191+id*17117);
            int count=environment==Foliage.Low?53:environment==Foliage.High?108:81;
            for(int i=0;i<count;i++)
            {
                var center=new Vector3(x+r.R(0,32),0,z+r.R(0,32));
                if(Abs(center.x)>999 || Abs(center.z)>999 || BasinWeight(center.x,center.z)>.12f)continue;
                float bank=Shore(center);
                if(bank< -3)continue;
                float shade=oldGrowth.Influence(center.x,center.z);
                bool yard=MillYard(center);
                bool creek=Inside(center,-56,231,43);
                int family=bank<2?1:creek || r.R()<.19f+shade*.54f?2:0;
                int group=r.R()<.29f?9:4;
                for(int j=0;j<group;j++)
                {
                    var p=center+Radial(r.R(0,6.283f))*r.R(0,3.4f);
                    // Keep additions within the cell which will retire them.
                    if(p.x<x || p.x>=x+32 || p.z<z || p.z>=z+32)continue;
                    p=Ground(p);
                    if(MillClear(p))continue;
                    float roll=r.R(),angle=r.R(0,360),scale=r.R(.59f,1.35f);
                    int foot=tread[TreadIndex(p)];
                    if(foot>54)
                    {
                        if(roll<.4f)Place(layer[5],p,angle,one*.84f);
                        else if(roll<.58f)Place(stones[2],p,angle,new Vector3(.13f,.056f,.16f)*scale);
                        continue;
                    }
                    if(bank<0 || roll<.096f)
                    {
                        float size=scale*(bank<4?1.2f:.59f);
                        Place(stones[(int)r.R(0,4)],p,angle,new Vector3(size,size*.64f,size*.84f));
                        continue;
                    }
                    if(j==0 && (yard || roll>.84f) && (yard || !Open(p)))
                    {
                        if(roll>.94f || yard && roll<.35f)Place(trees[1],p,angle,one*scale*.32f);
                        else Place(layer[roll>.9f || yard?7:6],p,angle,one*scale);
                        continue;
                    }
                    int type=roll<.15f?8:roll<.21f && (shade>.28f || creek)?4:roll<.31f?3:family;
                    Place(layer[type],p,angle,one*scale);
                }
            }
            // Follow edges of both maintained and hidden tracks.
            for(int j=0;j<32;j++)
            for(int i=0;i<32;i++)
            {
                var p=new Vector3(x+i+.5f,0,z+j+.5f);
                if(MillClear(p))continue;
                byte value=tread[TreadIndex(p)];
                if(value<1 || value>135 || BasinWeight(p.x,p.z)>.1f || Shore(p)<0)continue;
                Place(layer[r.R()<.3f?2:0],Ground(p),r.R(0,360),one*r.R(.58f,1.13f));
            }
        }
    }
}
