using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    // Local-space joinery. One mesh per section, including ironwork and fasteners.
    internal sealed class TimberKit
    {
        internal const int Oak=0x866247, Pine=0xae8458, Dark=0x503e32, Iron=0x484947, Rust=0x894a32,
            Slate=0x526363, Brass=0xd49a48, Paper=0xe2cb98, Moss=0x627043, Black=0x292b29, Red=0x904231;
        readonly Facets f=new();
        readonly ForestForms rng=new(713);
        public Mesh Finish(string name)=>f.Finish(name);
        public static Vector3 P(float x,float y,float z)=>new(x,y,z);
        public void Tri(Vector3 a,Vector3 b,Vector3 c,int tint)=>f.Triangle(a,b,c,Paint(tint));
        public void Box(Vector3 p,float w,float h,float d,int tint)=>Bar(p-right*w*.5f,p+right*w*.5f,d,h,tint);
        public void Bar(Vector3 a,Vector3 b,float w,float h,int tint,bool chamfer=false)
        {
            var axis=(b-a).normalized;
            var u=Cross(axis,Abs(axis.y)>.999f?forward:up).normalized*w*.5f;
            var v=Cross(u,axis).normalized*h*.5f;
            var color=Paint(tint)*rng.R(.88f,1.06f);
            Vector3 Edge(int i)
            {
                int j=chamfer?i/2:i;
                float x=j==0||j==3?-1:1,y=j<2?-1:1;
                if(chamfer){if((i+j)%2==0)x*=.82f;else y*=.82f;}
                return u*x+v*y;
            }
            int n=chamfer?8:4;
            for(int i=0;i<n;i++)
            {
                var l=Edge(i);var r=Edge((i+1)%n);
                var c=color*(chamfer && i%2==0?1.1f:1);
                f.Triangle(a+l,b+l,b+r,c);f.Triangle(a+l,b+r,a+r,c);
                f.Triangle(a,a+l,a+r,color*.84f);f.Triangle(b,b+r,b+l,color*.84f);
            }
        }
        public void Rod(Vector3 a,Vector3 b,float r,int tint,int n=9)
        {
            var c=Paint(tint);
            Limb(f,a,b,r,r,c,n);
            var axis=(b-a).normalized;
            var x=Cross(axis,Abs(axis.y)>.9f?right:up).normalized*r;
            var y=Cross(x,axis);
            var last=x;
            for(int j=1;j<=n;j++)
            {
                float t=2*PI*j/n;
                var next=x*Cos(t)+y*Sin(t);
                f.Triangle(a,a+last,a+next,c*.89f);f.Triangle(b,b+next,b+last,c);
                last=next;
            }
        }
        public void Bolt(Vector3 p,Vector3 n,float radius=.036f)=>Rod(p,p+n*.039f,radius,Iron,6);
        public void Wheel(Vector3 p,float radius,int spokes,bool saw=false)
        {
            int count=saw?52:24;
            Vector3 At(int i)=>up*Cos(2*PI*i/count)+forward*Sin(2*PI*i/count);
            if(saw)Rod(p-left*.029f,p+left*.029f,radius*.88f,0x83837a,32);
            for(int i=0;i<count;i++)
            {
                var a=At(i);var b=At(i+1);
                Bar(p+a*radius*.89f,p+b*radius*.89f,saw?.07f:.16f,radius*.135f,saw?0xaaa99b:Rust);
                if(saw)
                {
                    var tip=p+(a*1.03f+(b-a)*.84f)*radius;
                    Tri(p+a*radius*.86f,p+b*radius*.92f,tip,i%7==0?Rust:0xbcb9a3);
                }
            }
            for(int i=0;i<spokes;i++)
            {
                var q=p+At(i*count/spokes)*radius*.88f;
                if(!saw)Bar(p,q,.1f,.09f,Iron);
                else Bolt(Vector3.Lerp(p,q,.27f)+right*.037f,right);
            }
            Rod(p-left*.13f,p+left*.13f,radius*.16f,Rust,16);
            Rod(p-left*.18f,p+left*.18f,radius*.08f,Black);
        }
        public void Barrel(Vector3 p,bool iron=false)
        {
            Rod(p,p+up*.96f,.36f,iron?Slate:Oak,14);
            foreach(float h in new[]{.09f,.44f,.85f})Rod(p+up*h,p+up*(h+.054f),.38f,iron?Rust:Iron,14);
            Rod(p+up*.955f,p+up*.98f,.31f,Dark,14);
        }
        public void Crate(Vector3 p)
        {
            Box(p+up*.42f,.91f,.84f,.83f,Pine);
            foreach(int s in new[]{-1,1})
            {
                Box(p+up*.43f+right*s*.38f,.1f,.87f,.89f,Oak);
                Bar(p+right*.39f+up*.08f+forward*s*.43f,p-right*.39f+up*.78f+forward*s*.43f,.05f,.086f,Dark);
            }
        }
        public void Lantern(Vector3 p)
        {
            Rod(p,p+up*.08f,.115f,Iron);
            Rod(p+up*.08f,p+up*.31f,.087f,Brass);
            Rod(p+up*.31f,p+up*.38f,.11f,Black);
            for(int j=-1;j<=1;j+=2)
                Bar(p+right*j*.12f,p+up*.52f,.018f,.018f,Iron);
        }
        public void Bench(Vector3 p,float w,float h,float depth)
        {
            Box(p+up*(h-.06f),w,.12f,depth,Pine);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Box(p+P(i*(w*.5f-.12f),h*.5f,j*(depth*.5f-.09f)),.1f,h,.1f,Dark);
        }
    }
}
