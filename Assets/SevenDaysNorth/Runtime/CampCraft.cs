using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    // Metres, local +Z away from the entrance. Group static parts into one mesh per prop.
    internal sealed class Craft
    {
        internal readonly Facets f=new Facets();
        public void Rod(Vector3 a,Vector3 b,float r,int color)=>Limb(f,a,b,r,r,Paint(color),8);
        public void Drum(float y,float radius,float height,int color,float top=-1)=>
            f.Round(up*y,radius,height,Paint(color),top<0?radius:top,16);
        public void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col)
        {
            var p=Paint(col);
            f.Triangle(a,b,c,p); f.Triangle(a,c,d,p);
            f.Triangle(c,b,a,p); f.Triangle(d,c,a,p);
        }
        public void Block(Vector3 mid,Vector3 size,int color)
        {
            Vector3 x=right*size.x/2,y=up*size.y/2,z=forward*size.z/2;
            void Pair(Vector3 a,Vector3 b,Vector3 c)
            {
                foreach(int sign in new[]{-1,1})
                {
                    var p=mid+a*sign;
                    Panel(p-b-c,p+b-c,p+b+c,p-b+c,color);
                }
            }
            Pair(x,y,z); Pair(z,x,y); Pair(y,z,x);
        }
        public void Rucksack()
        {
            Drum(0,.18f,.09f,0x263329,.215f);
            Drum(.09f,.215f,.43f,0x4f6542,.19f);
            Drum(.52f,.20f,.085f,0x2e493a,.175f);
            Block(new Vector3(0,.24f,-.19f),new Vector3(.26f,.235f,.105f),0x6c704b);
            Block(new Vector3(0,.35f,-.20f),new Vector3(.276f,.044f,.11f),0x364c38);
            for(int i=-1;i<=1;i+=2)
            {
                float x=i*.095f;
                Rod(new Vector3(x,.1f,.17f),new Vector3(x,.42f,.31f),.029f,0x252f24);
                Rod(new Vector3(x,.42f,.31f),new Vector3(x,.55f,.13f),.029f,0x252f24);
                Block(new Vector3(x,.437f,-.185f),new Vector3(.034f,.29f,.026f),0x302e23);
                Block(new Vector3(x,.39f,-.207f),new Vector3(.048f,.046f,.027f),0xc88a49);
            }
            Rod(new Vector3(-.26f,.65f,0),new Vector3(.26f,.65f,0),.085f,0xb58149);
        }
        public void Shelter()
        {
            Block(down*.16f,new Vector3(1.66f,.39f,2.26f),0x443e32);
            Vector3 Arch(float t,float z)=>new Vector3(.82f*Cos(t),.04f+1.25f*Sin(t),z);
            for(int i=0;i<12;i++)
            {
                float a=i*PI/12,b=(i+1)*PI/12;
                var l=Arch(a,-1.1f); var r=Arch(b,-1.1f);
                var m=Arch(a,1.1f); var n=Arch(b,1.1f);
                Panel(l,r,n,m,i<2||i>=10?0x90421f:i%3==0?0xcc5d25:0xe17a2e);
                Panel(m,n,forward*1.1f,forward*1.1f,0xb55322);
                Rod(l,r,.024f,0x382e27); Rod(m,n,.021f,0x362e22);
                Rod(Arch(a,0),Arch(b,0),.014f,0xe4c296);
                if(i==2||i==10) Rod(l,m,.012f,0x673623);
            }
            Rod(new Vector3(0,1.29f,-1.13f),new Vector3(0,1.29f,1.13f),.021f,0x533d30);
            for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
            {
                var stake=new Vector3(1.04f*x,0,1.15f*z);
                Rod(stake-up*.09f,stake+up*.085f,.014f,0x999587);
                Rod(stake+up*.07f,new Vector3(.71f*x,.67f,1.09f*z),.006f,0xeccc82);
            }
        }
        public void Door()
        {
            for(int i=0;i<12;i++)
            {
                Vector3 Edge(int j)=>new Vector3(.82f*Cos(j*PI/12),.04f+1.25f*Sin(j*PI/12),-1.10f);
                Panel(Edge(i),Edge(i+1),back*1.10f,back*1.10f,i<6?0xc45721:0xbb501e);
            }
            Rod(back*1.105f,back*1.105f+up*1.29f,.017f,0x36291e);
            Block(new Vector3(0,.42f,-1.13f),new Vector3(.038f,.12f,.017f),0xffcc77);
        }
        public void Quilt()
        {
            for(int i=0;i<14;i++)
            {
                float z=-.88f+i*.13f,w=.24f+.12f*i/14;
                Rod(new Vector3(-w,.115f,z),new Vector3(w,.115f,z),.08f,i%2==0?0x386268:0x416e70);
            }
            Block(new Vector3(0,.14f,.91f),new Vector3(.57f,.17f,.3f),0xd2ad72);
        }
    }
}
