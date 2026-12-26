using UnityEngine;
using static UnityEngine.Vector3;
using static SevenDaysNorth.TimberKit;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        void Furnish(int id,TimberKit k,GameObject room,Vector3 origin)
        {
            void Table(Vector3 p,float w,float h,float d)
            {
                k.Bench(p,w,h,d);Solid(room,p+up*h*.5f,w,h,d);
            }
            void Stove(Vector3 p)
            {
                k.Box(p+up*.67f,1.56f,1.28f,1.2f,Iron);
                k.Box(p+P(0,.65f,-.63f),1.19f,.76f,.11f,Black);
                k.Box(p+P(.35f,.78f,-.72f),.34f,.06f,.07f,Brass);
                k.Box(p+up*1.32f,1.77f,.12f,1.29f,Black);
                k.Rod(p+P(.51f,1,.41f),p+P(.51f,9,.41f),.19f,Rust);
                k.Rod(p+P(.51f,8.73f,.41f),p+P(.51f,9,.41f),.24f,Iron);
                Solid(room,p+up*.7f,1.75f,1.4f,1.27f);
            }
            void Rack(Vector3 p)
            {
                for(int i=-1;i<=1;i+=2)k.Box(p+P(1.44f*i,1.32f,0),.12f,2.64f,.45f,Dark);
                for(int i=0;i<5;i++)
                {
                    var shelf=p+up*(.36f+i*.52f);
                    k.Box(shelf,3,.08f,.55f,Oak);
                    for(int j=0;j<5;j++)
                    {
                        var item=shelf+right*(j*.29f-.96f+i*.1f);
                        if(id==3)k.Box(item+up*.2f,.19f,.36f,.32f,(i+j)%2==0?Red:Slate);
                        else k.Rod(item+up*.04f,item+up*.3f,.126f,(i+j)%2==0?Iron:Brass);
                    }
                }
                Solid(room,p+up*1.25f,3,2.5f,.56f);
            }
            if(id==1)
            {
                foreach(int s in new[]{-1,1})
                for(int i=0;i<4;i++)
                {
                    var p=P(4.67f*s,0,2.1f+i*2.91f);
                    for(int j=-1;j<=1;j+=2)
                    for(int m=-1;m<=1;m+=2)k.Box(p+P(j*.68f,1.23f,m*1.1f),.11f,2.46f,.11f,Dark);
                    for(int j=0;j<2;j++)
                    {
                        var bed=p+up*(.44f+j*1.28f);
                        k.Box(bed,1.49f,.16f,2.28f,Oak);
                        k.Box(bed+up*.14f,1.31f,.16f,2.09f,Paper);
                        k.Box(bed+P(0,.27f,.79f),1.11f,.14f,.42f,0xc5b396);
                        k.Box(bed+P(0,.25f,-.31f),1.4f,.09f,1.29f,(i+j)%3==0?Red:Slate);
                        k.Box(bed+P(-s*.694f,.08f,-.31f),.05f,.39f,1.28f,Slate);
                        for(int t=0;t<3;t++)k.Box(bed+P(0,.305f,-.18f+.075f*t),1.42f,.012f,.03f,Paper);
                    }
                    k.Box(p+P(-s*.55f,.19f,0),.91f,.35f,1.42f,Dark);
                    Solid(room,p+up*1.2f,1.86f,2.4f,2.33f);
                }
                Stove(P(-1.66f,0,12));Table(P(1.91f,0,10),2,.82f,1);
                k.Lantern(P(1.6f,.83f,10));
                for(int i=0;i<4;i++)
                {
                    var p=P(1+i*.74f,0,13.39f);
                    k.Box(p+up*1.1f,.71f,2.2f,.72f,Slate);
                    for(int j=0;j<4;j++)k.Box(p+P(0,1.8f+j*.055f,-.37f),.42f,.02f,.03f,Black);
                    k.Box(p+P(.23f,1,-.39f),.05f,.26f,.06f,Brass);
                }
                Solid(room,P(2,1,13.39f),3.6f,2,.8f);
                for(int i=0;i<2;i++)
                {
                    var p=P(-3.28f+i*.27f,0,3);
                    k.Box(p+up*.095f,.22f,.19f,.45f,Dark);k.Rod(p+forward*.11f,p+forward*.11f+up*.42f,.12f,Dark);
                }
                exhibits.Add((origin+P(-3,.49f,3),"Inspect boots","Mud has dried inside the heels. One lace is tied to its mate."));
            }
            else if(id==2)
            {
                for(int i=-1;i<=1;i+=2)
                for(int j=0;j<2;j++)
                {
                    var p=P(i*3.51f,0,3+j*4.25f);
                    Table(p,4.4f,.86f,1.39f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Table(p+forward*s*1.12f,4.12f,.45f,.43f);
                        for(int n=-1;n<=1;n++)
                        {
                            var a=p+P(n*1.24f,.87f,s*.43f);
                            k.Rod(a,a+up*.045f,.21f,Paper,13);
                            k.Rod(a+right*.38f,a+right*.38f+up*.18f,.081f,Slate);
                        }
                    }
                }
                Rack(P(-4.3f,0,12.52f));Stove(P(3.9f,0,11.63f));
                Table(P(-1,0,10.47f),4.18f,.94f,1);
                k.Barrel(P(5.9f,0,11));
                for(int j=0;j<3;j++)
                {
                    var p=P(3.36f+j*.49f,1.4f,11.4f);
                    k.Rod(p,p+up*.29f,.224f,Iron);k.Rod(p+up*.29f,p+up*.3f,.19f,Black);
                    k.Box(p+P(0,.17f,-.39f),.07f,.07f,.36f,Dark);
                }
            }
            else if(id==3)
            {
                var desk=P(-1.94f,0,4.82f);
                Table(desk,3.2f,.91f,1.52f);
                Table(desk+forward*1.35f,.64f,.51f,.65f);
                k.Box(desk+P(0,.89f,1.66f),.62f,.86f,.1f,Oak);
                k.Lantern(desk+P(1.28f,.93f,-.39f));
                for(int j=0;j<8;j++)
                {
                    k.Box(desk+P(-1.13f,.93f+j*.017f,0),.58f,.016f,.78f,j%3==0?Red:Paper);
                    k.Box(desk+P(0,.93f+j*.001f,j*.074f-.38f),1.05f,.008f,.079f,Paper);
                    k.Box(desk+P(-.14f,.945f,j*.074f-.38f),.56f,.004f,.012f,Dark);
                }
                exhibits.Add((origin+desk+P(0,1,-.43f),"Read tally","Pine  42    •    Hemlock  18    •    Two bundles held for the spur"));
                Rack(P(-2.87f,0,8.47f));
                k.Box(P(1.52f,1.94f,8.82f),3.18f,2.18f,.07f,Paper);
                for(int i=0;i<10;i++)
                {
                    var a=P(.25f+i*.25f,1.45f+.42f*Mathf.Sin(i),8.77f);
                    k.Bar(a,P(a.x+.25f,1.45f+.42f*Mathf.Sin(i+1),a.z),.021f,.06f,Slate);
                }
                k.Bar(P(.24f,1.21f,8.74f),P(2.87f,2.72f,8.74f),.02f,.034f,Red);
                for(int j=0;j<5;j++)
                {
                    k.Box(P(3.88f,.25f+j*.42f,7.55f),1,.39f,1,Slate);
                    k.Box(P(3.88f,.25f+j*.42f,7),.3f,.08f,.11f,Brass);
                }
                Solid(room,P(3.88f,1,7.55f),1,2,1);
                k.Box(P(3.89f,2.67f,8.73f),.95f,1.04f,.08f,Paper);
                Letter(origin+P(3.89f,2.95f,8.66f),"OCT",0,.16f);
                for(int j=0;j<31;j++)k.Box(P(3.56f+j%7*.11f,2.76f-j/7*.11f,8.67f),.056f,.057f,.015f,Dark);
                for(int j=0;j<2;j++)
                {
                    var p=desk+P(.47f*j+.23f,1.21f,.49f);
                    k.Box(p,.4f,.44f,.04f,Dark);k.Box(p+back*.03f,.34f,.37f,.02f,Paper);
                    k.Tri(p+P(-.16f,-.15f,-.05f),p+P(.03f,.09f,-.05f),p+P(.16f,-.15f,-.05f),Oak);
                }
            }
            else if(id==4)
            {
                for(int j=0;j<9;j++)
                for(int i=0;i<6;i++)k.Box(P(-5+i*.49f+(j%2)*.19f,.13f+j*.24f,9.88f),.47f,.22f,1.61f,j%4==0?Dark:Red);
                Solid(room,P(-3.63f,1,9.88f),3.3f,2,1.7f);
                k.Box(P(-3.62f,1.58f,9),1.77f,.77f,.28f,Black);
                k.Box(P(-3.62f,4.68f,10),1.2f,5.6f,1.18f,Red);
                var a=P(-2.4f,0,5);
                k.Rod(a,a+up*.76f,.56f,Dark);
                k.Box(a+up*.91f,.53f,.42f,.4f,Iron);k.Box(a+up*1.16f,1.05f,.19f,.48f,Iron);
                k.Bar(a+P(.49f,1.15f,0),a+P(.94f,1.21f,0),.19f,.11f,Iron);
                Solid(room,a+up*.59f,1.25f,1.2f,.78f);
                Table(P(4,0,5.8f),4.5f,.96f,1.31f);
                Rack(P(3,0,11.5f));k.Wheel(P(-5.4f,1,4),1,7,true);
                k.Barrel(P(5.8f,0,10.3f),true);
                for(int j=0;j<5;j++)
                {
                    var b=P(2.42f+j*.54f,1.01f,5.62f);
                    k.Rod(b,b+forward*.67f,.036f,Oak);
                    k.Box(b+forward*.61f,j%2==0?.35f:.22f,.14f,j%2==0?.11f:.25f,Iron);
                }
                k.Box(P(3,1.72f,11),3.5f,.29f,.052f,Iron);
                for(int j=0;j<33;j++)k.Tri(P(1.33f+j*.1f,1.6f,10.94f),P(1.43f+j*.1f,1.6f,10.94f),P(1.36f+j*.1f,1.48f,10.94f),Iron);
                k.Box(P(5.48f,1.13f,5.56f),.5f,.33f,.38f,Slate);
                k.Box(P(5.48f,1.32f,5.56f),.53f,.06f,.4f,Rust);
                exhibits.Add((origin+P(5.48f,1.27f,5.34f),"Inspect lunch tin","A dented lid. A shallow spoon still fits beneath the strap."));
            }
            else
            {
                for(int j=0;j<3;j++){k.Crate(P(-2,0,2+j));k.Barrel(P(2,0,2+j),true);}
                Solid(room,P(-2,.5f,3),1,1,3);Solid(room,P(2,.5f,3),1,1,3);
                if(id==6)k.Bar(P(1,0,1),P(3,1.8f,4),.19f,.2f,Dark);
            }
        }
    }
}
