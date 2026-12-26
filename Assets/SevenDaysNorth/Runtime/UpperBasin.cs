using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        [Header("Valley vegetation")]
        [Range(.55f,1.35f)] public float detailDistance=.9f;
        public bool bloom=true;
        Material soil,grove;
        Texture2D grain;
        Volume tone;
        const int Size=4000,Grid=64;
        Color32[] mask;
        readonly List<Stand> stands=new();
        readonly Plane[] planes=new Plane[6];
        readonly Matrix4x4[] close=new Matrix4x4[256],distant=new Matrix4x4[256];
        public int VisibleInstances {get; private set;}
        public int Planted {get; private set;}

        static float BasinWeight(float x,float z)=>SmoothStep(0,1,Min(150-Abs(x+10),119-Abs(z+674))/17);
        sealed class Stand
        {
            public Mesh near,far;
            public bool rigid;
            public int minX=Grid,minZ=Grid,maxX=-1,maxZ=-1;
            public float reach,radius;
            // Skip whole 32 m cells before looking at individual ground-cover transforms.
            public List<Matrix4x4>[] cells=new List<Matrix4x4>[Grid*Grid];
        }
        Stand Stock(Mesh mesh,float reach,float radius,Mesh far=null)
        {
            owned.Add(mesh);
            if(far)owned.Add(far);
            var s=new Stand{near=mesh,far=far,reach=reach,radius=radius};
            stands.Add(s);
            return s;
        }
        void Place(Stand s,Vector3 p,float yaw,Vector3 scale)
        {
            if(streaming)
            {
                if(LandingLane(p,.63f))return;
                if((s.far || s==layer[3] || s==layer[6]) && (Inside(p,-269,-755,3.8f) ||
                   Inside(p,179,-220,5) || Inside(p,493,126,4) || Inside(p,-43,208,6)))return;
                if(s==layer[3] || s.far)
                {
                    int at=TreadIndex(p);
                    if(at>=2000 && at<tread.Length-2000 &&
                       (tread[at-1]>100 || tread[at+1]>100 || tread[at-2000]>100 || tread[at+2000]>100))return;
                }
            }
            int x=Cell(p.x),z=Cell(p.z);
            s.minX=Min(s.minX,x);s.maxX=Max(s.maxX,x);
            s.minZ=Min(s.minZ,z);s.maxZ=Max(s.maxZ,z);
            int cell=x+Grid*z;
            var items=s.cells[cell]??=streaming && freeBatches.Count>0?freeBatches.Pop():new List<Matrix4x4>();
            items.Add(Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),scale));
            if(!streaming)Planted++;
        }
        void BasinLight(Vector3 p)
        {
            UpdateRange(p);
            UpdateDetails(p);
            ApplyStudy(Max(BasinWeight(p.x,p.z),MillLight(p)));
            VisibleInstances=0;
            GeometryUtility.CalculateFrustumPlanes(lens,planes);
            var draw=new RenderParams(grove){camera=lens,shadowCastingMode=ShadowCastingMode.Off,
                lightProbeUsage=LightProbeUsage.Off,receiveShadows=false};
            foreach(var s in stands)
            {
                draw.material=s.rigid?wood:grove;
                int a=0,b=0;
                float range=s.reach*(s.reach>=180?treeRange:groundRange);
                float lod=16*groundRange;
                bool canopy=s.far;
                int span=CeilToInt(range/32);
                int cx=Cell(p.x),cz=Cell(p.z);
                for(int z=Max(s.minZ,cz-span);z<=Min(s.maxZ,cz+span);z++)
                for(int x=Max(s.minX,cx-span);x<=Min(s.maxX,cx+span);x++)
                {
                    int k=z*Grid+x;
                    var items=s.cells[k];
                    if(items==null)continue;
                    float dx=Max(0,Abs(p.x+1008-32*x)-16);
                    float dz=Max(0,Abs(p.z+1008-32*z)-16);
                    if(dx*dx+dz*dz>range*range)continue;
                    foreach(var matrix in items)
                    {
                        Vector3 center=matrix.GetColumn(3);
                        float d=(center-p).sqrMagnitude;
                        if(d>range*range)continue;
                        if(canopy)center.y+=7;
                        bool visible=true;
                        for(int i=0;i<6;i++)
                            if(planes[i].GetDistanceToPoint(center)<-s.radius){visible=false;break;}
                        if(!visible)continue;
                        VisibleInstances++;
                        // Keep paper bark and trunk markings readable at the Three Birches approach.
                        bool signature=canopy && center.z>831 && center.z<849 && center.x>20 && center.x<26;
                        if(canopy && d>(signature?2304:lod*lod))distant[b++]=matrix;
                        else close[a++]=matrix;
                        if(a==256){Graphics.RenderMeshInstanced(draw,s.near,0,close,a);a=0;}
                        if(b==256){Graphics.RenderMeshInstanced(draw,s.far,0,distant,b);b=0;}
                    }
                }
                if(a>0)Graphics.RenderMeshInstanced(draw,s.near,0,close,a);
                if(b>0)Graphics.RenderMeshInstanced(draw,s.far,0,distant,b);
            }
        }

        // Half-metre atlas. Red records tread, green canopy occlusion, blue wetness, alpha gravel.
        static int Pixel(Vector3 p)=>Clamp((int)((p.z+1000)*2),0,Size-1)*Size+Clamp((int)((p.x+1000)*2),0,Size-1);
        void Stamp(Vector3 p,float radius,bool trail,float strength=1)
        {
            float x=(p.x+1000)*2-.5f,z=(p.z+1000)*2-.5f;
            float r=radius*2;
            for(int j=Max(0,(int)(z-r));j<=Min(z+r,Size-1);j++)
            for(int i=Max(0,(int)(x-r));i<=Min(x+r,Size-1);i++)
            {
                float t=1-((i-x)*(i-x)+(j-z)*(j-z))/(r*r);
                if(t<=0)continue;
                int k=j*Size+i;
                byte v=(byte)(255*t*strength);
                if(trail)mask[k].r=(byte)Max(mask[k].r,v);
                else mask[k].g=(byte)Max(mask[k].g,v);
            }
        }
        void BuildBasin()
        {
            stands.Clear();Planted=0;
            grove=Surface("NorthGrove");
            grove.enableInstancing=true;
            grove.EnableKeyword("NORTH_CANOPY");
            soil=Surface("ForestFloor");
            tone=generated.AddComponent<Volume>();
            tone.isGlobal=true;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            owned.Add(profile);
            tone.sharedProfile=profile;
            var grade=grading=profile.Add<ColorAdjustments>();
            grade.contrast.Override(6);grade.saturation.Override(6);
            glowStudy=null;
            if(bloom)
            {
                var glow=glowStudy=profile.Add<Bloom>();
                glow.threshold.Override(.92f);glow.intensity.Override(.12f);
            }
            lens.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            var random=new System.Random(345);
            var bytes=new byte[256*256];random.NextBytes(bytes);
            grain=new Texture2D(256,256,TextureFormat.R8,true,true);
            grain.SetPixelData(bytes,0);grain.Apply(true,true);owned.Add(grain);
            soil.SetTexture("_Grain",grain);
            grove.SetTexture("_Brush",grain);
            PrepareStudy();
            mask=new Color32[Size*Size];
            PaintBanks();
            foreach(var path in Survey.paths)
            for(int i=1;i<path.points.Length;i++)
            {
                if(IsMillPath(path))continue;
                var a=path.points[i-1].Flat;var b=path.points[i].Flat;
                var side=Cross(up,(b-a).normalized);
                int count=CeilToInt(Distance(a,b)*4);
                for(int j=0;j<count;j++)
                {
                    var v=Vector3.Lerp(a,b,j/(float)count);
                    if(path.name=="Miller loop")Road(v,2.55f);
                    float bend=Sin(j*.05f)*Sin(PI*j/count);
                    Stamp(v+side*bend*.51f,(path==Survey.paths[0]?1.72f:1.12f)+.21f*Sin(j*.11f),true);
                }
            }
            Plant();
            DressFalls();
            CreateStocks(false);
            PlantValley();
            var texture=new Texture2D(Size,Size,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels32(mask);texture.Apply(true,true);owned.Add(texture);
            soil.SetTexture("_Habitat",texture);
            grove.SetTexture("_Habitat",texture);
            wood.SetTexture("_Habitat",texture);
            mask=null;
        }

        void CreateStocks(bool local)
        {
            trees=new Stand[18];
            for(int i=0;i<18;i++)
            {
                var kind=(Species)(i%9);
                int variant=i==13 || i==12 || i==14?2:0;
                trees[i]=Stock(new ForestForms(702+i).Tree(kind,variant,false,false,local?autumn:null),207,17,
                    new ForestForms(702+i).Tree(kind,variant,true,true,local?autumn:null));
            }
            layer=new Stand[9];stones=new Stand[8];
            for(int i=0;i<9;i++)layer[i]=Stock(BasinForms.Patch(i,local),new[]{31,55,26,45,15,16,76,49,23}[i],i==6?6:2);
            for(int i=0;i<8;i++)
            {
                stones[i]=Stock(BasinForms.Stone(30+i,i>=4,local),i>=4?202:72,i>=4?16:4);
                stones[i].rigid=local;
            }
            if(local)layer[6].rigid=layer[7].rigid=layer[8].rigid=true;
        }
        void Plant()
        {
            CreateStocks(true);
            var r=new ForestForms(9104);
            Stand Pick(Stand[] list,int start,int count)=>list[start+(int)r.R(0,count)];
            Vector3 At(float x,float z)=>Ground(new Vector3(x,0,z));
            void Tree(Vector3 p,int index,float scale)
            {
                float angle=r.R(0,360),width=scale*r.R(.9f,1.24f);
                if(p.x>-1 && p.x<24 && Abs(p.z+608)<11)return;
                if(Inside(p,-81,-664,3.3f))return;
                Place(trees[index],p,angle,new Vector3(width,scale,scale));
                Stamp(p,1.8f*scale,false);
                Stamp(p+new Vector3(-2,0,2)*scale,4.1f*scale,false,.78f);
            }
            void Rock(Vector3 p,float radius,float height,bool bed=false)
            {
                var mesh=Pick(stones,bed?4:0,4);
                float yaw=r.R(0,360),depth=radius*r.R(.52f,.96f);
                if(bed && p.x<0 && p.z>-691)height*=.58f;
                if(!bed && p.x>-50 && p.x<-15 && Abs(p.z+670)<14 && height>.5f)height*=.39f;
                if(!bed && radius>.28f)
                {
                    float slope=Max(Abs(Ground(p+right).y-p.y),Abs(Ground(p+forward).y-p.y));
                    p.y-=Min(height*.31f,slope*radius*.42f);
                    if(Abs(p.y-Level(p.z))<height+1 && Margin(p)<1)
                        foamRocks.Add(new Vector3(p.x,p.z,radius));
                }
                Place(mesh,p,yaw,new Vector3(radius,height,depth));
                if(bed && height>1.25f && Margin(p)>-3)
                {
                    var ledge=new GameObject("Cliff core");
                    ledge.transform.SetParent(generated.transform,false);
                    ledge.transform.SetPositionAndRotation(p+up*height*.33f,Quaternion.Euler(0,yaw,0));
                    ledge.AddComponent<BoxCollider>().size=new Vector3(radius*1.36f,height*1.08f,depth*1.36f);
                }
                if(radius>.53f)Stamp(p,radius*1.48f,false);
            }
            float Margin(Vector3 p)
            {
                var c=Survey.Channel(p.z);
                return Abs(p.x-c.x)-c.y;
            }
            // Frame the plunge pool from both survey spurs. Keep the river bend open.
            bool View(Vector3 p)=>p.x>-57 && p.x<90 && p.z>-701 && p.z<-655-(p.x+54)*.075f;
            Tree(At(-52,-665),3,1.32f);
            Tree(At(-49,-667),12,.94f);
            Tree(At(-49,-655),0,1.56f);
            Tree(At(-44,-656),13,.92f);
            Tree(At(-29,-685),2,1.25f);
            Tree(At(-25,-660),3,1.23f);
            Tree(At(-113,-683),13,1.12f);
            for(float z=-791;z<-556;z+=3.65f)
            for(float x=-159;x<139;x+=3.65f)
            {
                var p=At(x+r.R(-1.68f,1.68f),z+r.R(-1.68f,1.68f));
                float bank=Margin(p);
                if(bank<1 || BasinWeight(p.x,p.z)<.08f || View(p) || mask[Pixel(p)].r>0)continue;
                float groveNoise=PerlinNoise(8+x*.038f,60+z*.038f);
                if(r.R()>groveNoise+.28f || Abs(p.y-Ground(p+forward).y)>.85f)continue;
                bool birch=Abs(x+100)<19 && Abs(z+671)<24;
                int species=bank<8?(r.R()<.65f?1:2):birch && r.R()<.74f?3:
                    groveNoise>.61f?(r.R()<.68f?8:2):new[]{0,0,1,2,3,4,4,5,7,8}[(int)r.R(0,10)];
                if(r.R()<.033f)species=6;
                if(r.R()<(species>=3 && species<=5?.23f:.5f))species+=9;
                Tree(p,species,r.R(.78f,1.64f)*(bank<5?.72f:1));
            }
            // Shade, bank moisture and slope separate the fern understory from sunny grass and scree.
            for(int i=0;i<5100;i++)
            {
                var center=At(r.R(-155,137),r.R(-789,-558));
                float margin=Margin(center);
                if(margin<-5)continue;
                float slope=Max(Abs(Ground(center+right).y-center.y),Abs(Ground(center+forward).y-center.y));
                bool damp=margin<5;
                float shade=mask[Pixel(center)].g/255f;
                int patch=damp?1:shade>.48f || center.y<23?2:0;
                int count=r.R()<.26f?10:4;
                for(int j=0;j<count;j++)
                {
                    var p=Ground(center+Radial(r.R(0,6.28f))*r.R(0,3.56f));
                    if(BasinWeight(p.x,p.z)<.2f)continue;
                    float tread=mask[Pixel(p)].r/255f;
                    float bank=Margin(p);
                    float coin=r.R();
                    if(tread>.34f)
                    {
                        if(coin<.42f)Place(layer[5],p,r.R(0,360),one*r.R(.44f,1.08f));
                        else if(coin<.5f)Place(layer[8],p,r.R(0,360),one*.8f);
                        else Rock(p,r.R(.045f,.21f),r.R(.03f,.095f));
                        continue;
                    }
                    if(bank<-.4f || slope>.46f || coin<.095f)
                    {
                        float size=r.R(.18f,1.24f)*(damp?1.65f:1);
                        Rock(p,size,size*r.R(.33f,.89f));
                        continue;
                    }
                    if(j==0 && coin>.82f && !View(p))
                    {
                        if(coin>.91f)Tree(p,(int)r.R(0,6),r.R(.21f,.51f));
                        else Place(layer[coin>.87f?6:7],p,r.R(0,360),one*r.R(.78f,1.28f));
                        continue;
                    }
                    int type=coin<.16f?5:coin<.19f?8:coin<.22f && shade>.36f?4:coin<.39f?3:patch;
                    // Keep the gap over the pool low without moving the path or shifting the seed.
                    float along=p.x+54;
                    bool opening=along>0 && along<23 && Abs(p.z+659+along*.4f)<2.4f;
                    Place(layer[type],p,r.R(0,360),one*r.R(.57f,1.45f)*(opening && type==3?.34f:1));
                }
            }
            // Tight trail verges and scattered litter across the tread.
            for(int j=0;j<640;j+=2)
            for(int i=0;i<640;i+=2)
            {
                int k=(j+332)*Size+i+1660;
                if(mask[k].r==0 || BasinWeight(i*.5f-169.75f,j*.5f-833.75f)<.32f)continue;
                var p=At(i*.5f-169.75f,j*.5f-833.75f);
                if(mask[k].r<146)
                    Place(layer[r.R()<.33f?2:0],p,r.R(0,360),one*r.R(.58f,1.13f));
                else if(r.R()<.34f)Place(layer[5],p,r.R(0,360),one*.85f);
            }
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<40;i++)
            {
                float z=r.R(-716,-673);
                var c=Survey.Channel(z);
                var p=At(c.x+side*(c.y+r.R(-2,9)),z);
                float width=r.R(2,8);
                // Recess ledges into the escarpment and leave the shallow shelf accessible.
                float h=width*r.R(.43f,.93f);
                if(side<0 && z>-691){width*=.46f;h*=.28f;}
                Rock(p-up*h*.34f,width,h,true);
            }
            for(int i=0;i<23;i++)
            {
                float x=r.R(-8,96);
                Rock(new Vector3(x,17,-690+r.R(-2,12)),r.R(1,4),r.R(1,3.5f),true);
            }
            foreach(float x in new[]{-6f,0,22,67,90,96})
                Rock(new Vector3(x,32.2f,-700),r.R(2,5),r.R(1.88f,3),true);
        }
    }
}
