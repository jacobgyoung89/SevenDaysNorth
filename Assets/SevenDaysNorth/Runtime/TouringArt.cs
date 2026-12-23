using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    internal static class TouringArt
    {
        const int Ember=0xcb4d1e,Sun=0xf18c32,Bone=0xffdc94,Rubber=0x232e30,Slate=0x435353;
        public static Facets Hull()
        {
            var a=new Craft();
            // Keel, chine, sheer stripe, deck and recessed oval coaming.
            Vector3 Station(int i,int k,int side)
            {
                float z=i*.1f,t=Abs(z)/2;
                float w=.376f*(1-.97f*Pow(t,2.3f));
                float y=.165f+.14f*t*t*t;
                float opening=Clamp01(1-Pow((z-.03f)/.72f,2));
                float lip=.297f*Sqrt(opening);
                float x=k==0?0:k==1?w*.72f:k==2?w*.98f:k==3?w:k==4?w*.92f:lip;
                float h=k==0?-.142f+.35f*Pow(t,4):k==1?-.07f+.3f*Pow(t,4):
                    k==2?y-.09f:k==3?y-.063f:k==4?y:k==5?y+.044f:k==6?y+.074f:.032f;
                return new Vector3(side*x,h,z);
            }
            int[] palette={0x91341b,Ember,Bone,Ember,Sun,Rubber,Slate};
            for(int side=-1;side<=1;side+=2)
            for(int i=-20;i<20;i++)
            {
                for(int k=0;k<(i>=-7 && i<8?7:5);k++)
                    a.Panel(Station(i,k,side),Station(i+1,k,side),Station(i+1,k+1,side),Station(i,k+1,side),palette[k]);
                if(i>=-7 && i<8) a.Rod(Station(i,6,side),Station(i+1,6,side),.018f,Rubber);
                a.Rod(Station(i,3,side),Station(i+1,3,side),.009f,Slate);
            }
            foreach(int s in new[]{-1,1})
            {
                a.Oval(new Vector3(0,.252f,1.27f*s),new Vector3(.19f,.032f,.203f),Rubber);
                a.Oval(new Vector3(0,.271f,1.27f*s),new Vector3(.16f,.024f,.168f),Slate);
                for(int i=-1;i<=1;i+=2)
                {
                    a.Rod(new Vector3(i*.223f,.217f,.83f*s),new Vector3(-i*.19f,.235f,1.09f*s),.009f,Rubber);
                    a.Rod(new Vector3(i*.14f,.259f,1.51f*s),new Vector3(i*.033f,.329f,1.92f*s),.008f,Bone);
                }
                a.Rod(new Vector3(-.07f,.323f,1.89f*s),new Vector3(.07f,.323f,1.89f*s),.021f,Rubber);
            }
            a.Oval(new Vector3(0,.031f,.05f),new Vector3(.31f,.045f,.73f),Rubber);
            a.Oval(new Vector3(0,.083f,-.28f),new Vector3(.243f,.06f,.26f),Slate);
            a.Oval(new Vector3(0,.219f,-.52f),new Vector3(.234f,.165f,.069f),Rubber);
            return a.f;
        }
        public static Facets Paddle()
        {
            var a=new Craft();
            a.Rod(left*.95f,right*.95f,.016f,Rubber);
            for(int i=-1;i<=1;i+=2)
            {
                var d=right*i;
                a.Rod(d*.25f,d*.39f,.018f,Slate);
                a.Rod(d*.72f,d*.74f,.037f,Rubber);
                a.Rod(d*.79f,d*1.08f,.014f,Bone);
                for(int j=0;j<12;j++)
                {
                    Vector3 Edge(int n,int side)
                    {
                        float t=n/12f;
                        return d*(.79f+t*.403f)+up*(side*.091f*Pow(Max(0,Sin(PI*t)),.54f))+
                            forward*(.022f*t*t);
                    }
                    a.Panel(Edge(j,-1),Edge(j,1),Edge(j+1,1),Edge(j+1,-1),j>9?Bone:j==9?Rubber:Sun);
                }
            }
            return a.f;
        }
    }
}
