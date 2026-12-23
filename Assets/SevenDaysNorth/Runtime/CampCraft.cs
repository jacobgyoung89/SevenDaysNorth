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
        public void Oval(Vector3 p,Vector3 radius,int color,int count=12)
        {
            Vector3 V(int i,int j)
            {
                float u=i*PI*2/count,v=j*PI/6;
                return p+Vector3.Scale(radius,new Vector3(Cos(u)*Sin(v),Cos(v),Sin(u)*Sin(v)));
            }
            for(int i=0;i<count;i++) for(int j=0;j<6;j++)
            {
                var a=V(i,j); var b=V(i+1,j); var c=V(i+1,j+1); var d=V(i,j+1);
                f.Triangle(a,b,c,Paint(color)); f.Triangle(a,c,d,Paint(color));
            }
        }
        public void Hoop(float y,float radius,float thickness,int color,int n=20)
        {
            for(int j=0;j<n;j++) Rod(up*y+Radial(j*2*PI/n)*radius,up*y+Radial((j+1)*2*PI/n)*radius,thickness,color);
        }
        public void Rucksack()
        {
            Oval(up*.31f,new Vector3(.198f,.36f,.152f),0x485e3f);
            Oval(up*.123f,new Vector3(.201f,.117f,.163f),0x263d34);
            Oval(up*.55f,new Vector3(.213f,.116f,.173f),0x587052);
            Oval(up*.32f+back*.107f,new Vector3(.152f,.184f,.10f),0x687050);
            Oval(up*.431f+back*.165f,new Vector3(.143f,.054f,.046f),0x344839);
            for(int i=-1;i<=1;i+=2)
            {
                var x=right*(i*.093f);
                Oval(x*1.91f+up*.224f,new Vector3(.067f,.146f,.084f),0x394b33);
                for(int j=0;j<10;j++)
                {
                    Vector3 Strap(float t)=>x+up*(.11f+.43f*t)+forward*(.106f+.138f*Sin(PI*t));
                    Rod(Strap(j*.1f),Strap((j+1)*.1f),.024f,0x28342b);
                }
                Rod(x+up*.38f+back*.189f,x+up*.56f+back*.149f,.012f,0x242a20);
                Rod(x+up*.56f+back*.149f,x+up*.65f,.012f,0x282b26);
                Block(x+up*.405f+back*.199f,new Vector3(.039f,.048f,.019f),0xc69956);
                Block(x+up*.405f+back*.211f,new Vector3(.022f,.021f,.007f),0x282921);
                for(int j=0;j<4;j++)
                    Rod(right*(.066f*i)+up*(.21f+.051f*j)+back*.193f,left*(.066f*i)+up*(.261f+.051f*j)+back*.193f,.0045f,0xbbb082);
            }
            Rod(left*.244f+up*.66f,right*.244f+up*.66f,.073f,0xb88249);
            foreach(int i in new[]{-1,1})
            {
                var end=right*.245f*i+up*.66f;
                Oval(end,new Vector3(.005f,.073f,.073f),0x986034);
                for(int j=0;j<29;j++)
                {
                    Vector3 P(int k)=>end+right*.006f*i+(up*Cos(.49f*k)+forward*Sin(.49f*k))*(k*.0024f);
                    Rod(P(j),P(j+1),.004f,0xdeb471);
                }
                Rod(right*i*.095f+up*.66f,right*i*.119f+up*.66f,.078f,0x323327);
            }
        }
        // Tensioned tunnel with a swept front arch and low rear hoop.
        static Vector3 Fly(int j,int row)
        {
            float a=PI*j/16,t=row/8f;
            float span=.805f-.21f*t+.048f*Sin(PI*t);
            float h=1.09f-.45f*t+.285f*Sin(PI*t);
            float tension=.018f*Sin(a*6)*Sin(PI*t);
            return new Vector3((span+tension)*Cos(a),.065f+Sin(a)*(h+tension),
                -1.1f+2.2f*t+(.24f-.36f*t)*Sin(a));
        }
        public void Shelter()
        {
            for(int i=0;i<16;i++)
            {
                for(int k=0;k<8;k++)
                {
                    var a=Fly(i,k); var b=Fly(i+1,k); var c=Fly(i+1,k+1); var d=Fly(i,k+1);
                    Panel(a,b,c,d,i<2||i>=14?0x913e21:(i+k)%4==0?0xd86828:0xdf732c);
                    if(i==2||i==14||i==8) Rod(a,d,.007f,0x7b351c);
                    if(k==0||k==3||k==7)
                    {
                        Rod(a,b,.015f,0x393532);
                        Rod(a+up*.009f,b+up*.009f,.006f,0xc49867);
                    }
                }
                var e=Fly(i,8); var g=Fly(i+1,8);
                var center=new Vector3(0,.055f,1.1f);
                var l=Vector3.Lerp(e,center,.36f); var r=Vector3.Lerp(g,center,.36f);
                Panel(e,g,r,l,i>=5 && i<=10?0x424747:0xc45823);
                Panel(l,r,center,center,0xba5221);
                Rod(l,r,.006f,0x693421);
            }
            for(int k=0;k<8;k++)
            {
                var a=Fly(0,k); var b=Fly(16,k); var c=Fly(16,k+1); var d=Fly(0,k+1);
                Panel(a,b,c,d,0x3c3931);
                foreach(int j in new[]{0,16})
                {
                    a=Fly(j,k); b=Fly(j,k+1);
                    Panel(a,b,b+down*.42f,a+down*.42f,0x423b2f);
                    Rod(a,b,.014f,0x292b22);
                }
            }
            foreach(int k in new[]{0,8})
            {
                var a=Fly(0,k); var b=Fly(16,k);
                Panel(a,b,b+down*.4f,a+down*.4f,0x44382e);
                foreach(int j in new[]{2,14})
                {
                    var p=Fly(j,k);
                    var stake=new Vector3(j==2?1.038f:-1.038f,0,k==0?-1.14f:1.14f);
                    Rod(stake+down*.27f,stake+up*.063f,.013f,0x857d6c);
                    Rod(stake+up*.05f,p,.005f,0xf4c064);
                    Rod(p,Vector3.Lerp(p,stake,.17f),.009f,0x633820);
                }
            }
        }
        public void Door()
        {
            var center=new Vector3(0,.066f,-1.1f);
            for(int i=0;i<16;i++)
            {
                var a=Fly(i,0); var b=Fly(i+1,0);
                var l=Vector3.Lerp(a,center,.24f); var r=Vector3.Lerp(b,center,.24f);
                Panel(a,b,r,l,i>=4&&i<12?0x393f3b:0xa84922);
                Panel(l,r,center,center,i<8?0xce6026:0xdc712c);
                Rod(l+back*.005f,r+back*.005f,.011f,0x532c21);
                if(i>=4&&i<12)
                    for(int n=0;n<4;n++)
                    {
                        float u=n*.25f;
                        Rod(Vector3.Lerp(a,b,u),Vector3.Lerp(l,r,u),.002f,0x776f5a);
                    }
            }
            var tip=Fly(8,0)+back*.012f;
            Rod(center+back*.012f,tip,.013f,0x382a24);
            for(int j=0;j<23;j++)
            {
                var p=Vector3.Lerp(center,tip,j/24f)+back*.014f;
                Rod(p-left*.008f,p+left*.008f,.003f,0xb5a28c);
            }
            var zip=Vector3.Lerp(center,tip,.43f)+back*.02f;
            Rod(zip,zip+down*.071f+right*.03f,.006f,0xffc34c);
            Rod(zip,zip+down*.071f+left*.012f,.006f,0xffc34c);
        }

        public void Quilt()
        {
            // Separate crown and side widths keep the footbox rounded and the back flat.
            Vector3 Shell(float t,float a)
            {
                float width=.205f+.162f*SmoothStep(0,1,t*1.46f);
                float end=Sqrt(Clamp01(Min(t*15,(1-t)*9)));
                float loft=.10f+.022f*Sin(PI*t)+.016f*Sin(PI*26*t);
                return new Vector3(width*Cos(a)*end,.171f+loft*end*Sin(a),-1.035f+2.045f*t);
            }
            for(int k=0;k<52;k++)
            {
                float t=k/52f,s=(k+1)/52f;
                for(int i=0;i<16;i++)
                {
                    float a=i*PI/8,b=(i+1)*PI/8;
                    var p=Shell(t,a); var q=Shell(t,b);
                    Panel(p,q,Shell(s,b),Shell(s,a),k>43?0x223b42:i>=8?0x23383a:k%4<2?0x35676b:0x41777a);
                    if(k%4==3 && i<8) Rod(p,q,.0025f,0x233e43);
                }
                if(k>6 && k<44) Rod(Shell(t,.42f),Shell(s,.42f),.009f,0xe7ac55);
            }
            for(int j=0;j<24;j++)
            {
                Vector3 Hood(float a)=>new Vector3(.26f*Cos(a),.274f+.045f*Sin(a),.727f+.217f*Sin(a));
                Rod(Hood(j*PI/12),Hood((j+1)*PI/12),.072f,0x406e72);
            }
            Rod(new Vector3(.324f,.226f,.58f),new Vector3(.337f,.247f,.51f),.012f,0xf8c05e);
        }
        public void Roll()
        {
            for(int j=0;j<6;j++) Rod(left*(.15f-j*.05f),left*(.098f-j*.05f),.085f+.004f*Sin(j),0x396568);
            foreach(float x in new[]{-.106f,.106f}) Rod(right*x,right*(x+.019f),.092f,0x243331);
            for(int i=0;i<45;i++)
            {
                Vector3 Spiral(int n)=>new Vector3(.154f,.0018f*n*Sin(n*.42f),.0018f*n*Cos(n*.42f));
                Rod(Spiral(i),Spiral(i+1),.005f,0x80a29b);
            }
        }
    }
}
