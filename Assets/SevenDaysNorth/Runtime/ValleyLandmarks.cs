using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        // Build worn timber between two survey anchors. Independent faces pick up the sun.
        static void Beam(Facets f,Vector3 a,Vector3 b,float width,float depth,int color)
        {
            var axis=(b-a).normalized;
            var s=Cross(axis,Abs(axis.y)>.99f?forward:up).normalized*width*.5f;
            var h=Cross(axis,s).normalized*depth*.5f;
            var c=Paint(color);
            void Face(Vector3 center,Vector3 u,Vector3 v)
            {
                f.Triangle(center-u-v,center+u-v,center+u+v,c);
                f.Triangle(center+u+v,center-u+v,center-u-v,c);
            }
            var m=(a+b)*.5f;var d=(b-a)*.5f;
            Face(a,h,s);Face(b,s,h);Face(m+s,h,d);Face(m-s,d,h);Face(m+h,d,s);Face(m-h,s,d);
        }
        Vector3 SoilAt(float x,float z)=>Ground(new Vector3(x,0,z));
        void Timbers(Facets f,string name)=>Draw(name,f.Finish(name),land);
        void BuildLandmarks()
        {
            foreach(var i in Survey.islands)Bridge(i);
            Trailhead();
            BuildSettlement();
            ScenicSites();
        }
        void Bridge(ValleySurvey.Island island)
        {
            var f=new Facets();
            var c=Survey.Channel(island.z);
            var mid=new Vector3(c.x,Level(island.z)+DeckHeight,island.z);
            float span=c.y+7;
            int count=CeilToInt(span*2/.37f);
            var r=new ForestForms((int)island.z+431);
            for(int i=0;i<count;i++)
            {
                var p=mid+right*((i+.5f)*span*2/count-span)-up*.065f;
                Beam(f,p-back*1.5f,p+back*r.R(1.48f,1.56f),span*2/count-.01f,.13f,i%4==0?0x856243:0x966f48);
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                var side=mid+forward*sign*1.34f;
                for(float x=-span;x<=span;x+=4)
                {
                    var p=side+right*x;
                    Limb(f,p-up*4,p+up*1.12f,.131f,.082f,Paint(0x62452e),7);
                    if(x+4<=span)Beam(f,p-up*.27f,p+right*4-up*1.82f,.14f,.17f,0x684730);
                }
                foreach(float y in new[]{-.22f,.47f,1.03f})
                    for(int bank=-1;bank<=1;bank+=2)
                        Beam(f,side+right*bank*island.r*.66f+up*y,side+right*bank*span+up*y,.14f,.13f,0x73472b);
            }
            var go=Draw("Footbridge",f.Finish("Crossing"),land);
            var box=go.AddComponent<BoxCollider>();
            box.center=mid-up*.12f;box.size=new Vector3(span*2,.24f,3);
            for(int sign=-1;sign<=1;sign+=2)
            {
                var rail=go.AddComponent<BoxCollider>();
                rail.center=mid+up*.52f+forward*sign*1.36f;
                // Open rail gaps across the island.
                rail.size=new Vector3(span-island.r*.66f,1.04f,.13f);
                rail.center+=right*(span-rail.size.x*.5f);
                var other=go.AddComponent<BoxCollider>();
                other.size=rail.size;other.center=rail.center-right*(2*span-rail.size.x);
            }
        }
        void Trailhead()
        {
            var f=new Facets();
            void Board(Vector3 p,bool roof)
            {
                float w=roof?1.49f:.71f;
                for(int s=-1;s<=1;s+=2)
                {
                    var a=p+forward*w*s;
                    Beam(f,a-up*.29f,a+up*2.35f,.19f,.2f,0x624329);
                }
                for(int i=0;i<(roof?7:3);i++)
                {
                    var a=p+up*(roof?.84f+i*.2f:1.47f+i*.23f);
                    Beam(f,a-forward*w,a+forward*w,.128f,.19f,i%2==0?0x8a5c32:0x99673c);
                }
                if(roof)
                {
                    var a=p+up*2.4f;
                    Beam(f,a-forward*1.82f,a+forward*1.82f,.95f,.16f,0x3b5146);
                    for(int i=-1;i<=1;i++)
                    {
                        var b=p+up*1.55f-right*.086f+forward*i*.8f;
                        Beam(f,b-forward*.31f,b+forward*.31f,.034f,.85f,i==0?0xe3d4a9:0xb5be91);
                        for(int j=0;j<4;j++)
                        {
                            var q=b+left*.022f+up*(.21f-j*.113f);
                            Beam(f,q-forward*.2f,q+forward*(.11f+.035f*j),.024f,.029f,0x48583d);
                        }
                    }
                }
                else
                {
                    var q=p+up*1.82f+left*.09f;
                    Beam(f,q-back*.46f,q+back*.39f,.025f,.075f,0xffdf9f);
                    for(int s=-1;s<=1;s+=2)Beam(f,q+forward*.5f,q+forward*.22f+up*s*.21f,.03f,.073f,0xffdf9f);
                }
            }
            Board(SoilAt(-601,-900),true);Board(SoilAt(-633,-903),false);
            Board(SoilAt(-637,-911),true);
            for(int i=0;i<9;i++)
            {
                var p=SoilAt(-658+i*4,-919);
                Beam(f,p-left*1.34f+up*.12f,p+left*1.34f+up*.12f,.25f,.23f,0x736550);
                Beam(f,p+down*.18f,p+up*.84f,.16f,.18f,0x604733);
            }
            for(int i=0;i<2;i++)
            {
                var p=SoilAt(-631,-913+i*1.35f);
                Beam(f,p+up*.68f-left*1.61f,p+up*.68f+left*1.61f,1.05f,.15f,0x9a7347);
                foreach(int side in new[]{-1,1})Beam(f,p+right*side,p+right*side+up*.67f,.24f,.66f,0x61422b);
            }
            Timbers(f,"Trailhead • signs, bays and packing benches");
        }
        void ScenicSites()
        {
            var r=new ForestForms(681);
            void Rock(float x,float z,float w,float h,bool shelf=false)
            {
                Place(stones[shelf?6:0],SoilAt(x,z)-up*h*.17f,r.R(0,360),new Vector3(w,h,w*r.R(.54f,1.02f)));
            }
            void Tree(float x,float z,int species,float h)=>Place(trees[species],SoilAt(x,z),r.R(0,360),one*h);
            void Seat(float x,float z,float angle)=>Place(layer[6],SoilAt(x,z),angle,one);
            Seat(-35,219,26);Seat(25,815,79);Seat(630,52,120);Seat(492,122,-43);
            foreach(var p in campSpots)Seat(p.x+5,p.z-5,54);
            Tree(24,833,3,1.49f);Tree(25,840,12,1.28f);Tree(22,847,3,1.55f);
            Tree(130,748,4,1.53f);Tree(164,-211,7,1.47f);Tree(188,-229,1,1.04f);
            Tree(-58,211,8,1.46f);Tree(-36,215,3,1.33f);Tree(-65,228,1,1.5f);
            Tree(-76,247,8,1.52f);
            Tree(171,655,3,1.42f);Tree(176,671,0,1.3f);
            for(int i=0;i<64;i++)
            {
                float x=r.R(-93,-22),z=i%2==0?r.R(251,261):r.R(222,229);
                if(x< -53 || z>240)Rock(x,z,r.R(1,4),r.R(1.6f,5),i%3==0);
                var p=SoilAt(r.R(-68,-23),r.R(215,229));
                if(Shore(p)>.1f)Place(layer[2],p,r.R(0,360),one*r.R(.89f,1.6f));
            }
            for(int i=0;i<24;i++)
            {
                Rock(r.R(-72,-62),i%2==0?r.R(229,234):r.R(246,251),r.R(1,3.5f),r.R(1.3f,4),true);
                Rock(r.R(610,630),r.R(31,46),r.R(2.2f,6),r.R(1.4f,5),true);
                Rock(r.R(-429,-417),r.R(-309,-292),r.R(.7f,3),r.R(1,3));
            }
            foreach(float lip in new[]{648f,688f})
            {
                var c=Survey.Channel(lip);
                for(int i=0;i<38;i++)
                {
                    float offset=i%3==0?-28:i%3==1?6:25;
                    float x=c.x+offset+r.R(-5,5),z=lip+r.R(-4,7);
                    float h=Level(z)-Ground(new Vector3(x,0,z)).y+r.R(.45f,2.4f);
                    Rock(x,z,r.R(1.4f,4),Max(1.1f,h*1.21f),true);
                }
            }
            foreach(var i in Survey.islands)
            {
                Tree(i.x-4,i.z+5,1,.91f);Tree(i.x+4,i.z-5,3,.87f);
                for(int j=0;j<12;j++)Rock(i.x+r.R(-9,9),i.z+Sign(Sin(j))*i.length*.8f,1.25f,.89f);
            }
            // The landing is a scenic reservation only.
            var f=new Facets();
            foreach(string id in new[]{"launch","dock.east","dock.fern","east.cedar"})
            {
                var p=Survey.Find(id).Flat;
                var c=Survey.Channel(p.z);
                float side=Sign(p.x-c.x);
                var end=new Vector3(c.x+side*(c.y-4),Level(p.z)+.56f,p.z);
                // A short sloping apron keeps the dry end above either side of a diagonal bank.
                var apron=end+right*side*9.1f;
                float rise=Max(0,Max(Ground(apron+forward*1.35f).y,Ground(apron-forward*1.35f).y)+.14f-end.y);
                for(int i=0;i<27;i++)
                {
                    var a=end+right*side*i*.35f+up*(rise*i/26);
                    Beam(f,a-forward*1.28f,a+forward*1.28f,.336f,.13f,i%3==0?0x886444:0x997753);
                    if(i%8==0)for(int s=-1;s<=1;s+=2)
                    {
                        var b=a+forward*s*1.28f;
                        Limb(f,b-up*2,b+up*.59f,.118f,.091f,Paint(0x665340),7);
                    }
                }
            }
            Timbers(f,"Landing reservations");
        }
    }
}
