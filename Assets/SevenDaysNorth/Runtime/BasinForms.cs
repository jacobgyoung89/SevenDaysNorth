using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    // Small reusable patches, built once in local space. The origin sits at soil level.
    internal static class BasinForms
    {
        public static Mesh Stone(int seed,bool shelf,bool study=false)
        {
            var r=new ForestForms(seed);
            var f=new Facets();
            var edge=new Vector3[11];
            var last=new Vector3[11];
            for(int i=0;i<11;i++)edge[i]=Radial(i*2*PI/11)*r.R(.75f,1.19f);
            if(study)
            {
                for(int i=0;i<11;i++)
                    edge[i]=shelf?edge[i]*(i==seed%11?.61f:1):Vector3.Lerp(edge[i],edge[i].normalized,.48f);
            }
            float[] widths=shelf?new[]{.85f,1,.94f,.98f,.97f,.84f,.97f,.91f,.73f}:new[]{.65f,1,.89f,.46f};
            float[] steps=shelf?new[]{-.35f,.15f,.32f,.34f,.55f,.58f,.62f,.91f,.98f}:new[]{-.4f,.27f,.64f,.92f};
            var color=Paint(shelf?0x895d43:seed%2==0?0x847366:0x645955);
            for(int k=0;k<steps.Length;k++)
            {
                var next=new Vector3[11];
                for(int i=0;i<11;i++)
                    next[i]=edge[i]*widths[k]+up*(steps[k]+edge[i].x*.08f+edge[i].z*.047f+r.R(-.014f,.014f))+right*.16f*steps[k];
                if(study && shelf)
                    for(int i=0;i<11;i++)
                        next[i]+=forward*(k>4?.12f:0)+edge[i]*Sin(i*2.2f+k*.8f)*.046f;
                for(int i=0;i<11;i++)
                {
                    int j=(i+1)%11;
                    var c=color*((k==2 || k==5)?.57f:k==1?.69f:k==3?1.22f:1)*r.R(.89f,1.13f);
                    if(study)
                    {
                        if(shelf)c=Color.Lerp(c,Paint(k==5 || k==2?0x573937:0xb16643),.36f);
                        if(k==steps.Length-1 && seed%3==0 && i%4!=0)c=Paint(0x62713e)*r.R(.8f,1.12f);
                    }
                    if(k>0)
                    {
                        f.Triangle(last[i],next[i],next[j],c);
                        f.Triangle(last[i],next[j],last[j],c);
                    }
                    if(k==steps.Length-1)
                        f.Triangle(next[j],next[i],up*1.02f,seed%3==0?Paint(0x697039)*r.R(.77f,1.15f):color*1.14f);
                }
                last=next;
            }
            return f.Finish(shelf?"Sandstone beds":"Glacial cobble");
        }

        public static Mesh Patch(int type,bool study=false)
        {
            var r=new ForestForms(918+type);
            var f=new Facets();
            var bark=Paint(0x554032);
            for(int i=0;i<32;i++)
            {
                var d=Radial(i*2.4f);
                var side=Cross(d,up);
                var p=d*r.R(.01f,.55f)-up*.065f;
                var green=Paint(i%3==0?0x859744:0x526a30)*r.R(.76f,1.24f);
                if(study)
                {
                    green=Color.Lerp(green,Paint(type==1?0xb8a361:type==2?0x417048:0x798346),r.R(.19f,.63f));
                    if(type==3 && i%4==0)green=Paint(0xa75a36);
                }
                if(type==0 || type==1)
                {
                    float h=r.R(.23f,.59f)*(type==1?2:1);
                    var knee=p+up*h*.66f+d*h*.17f;
                    var tip=p+up*h+d*h*(study?r.R(.24f,.86f):.54f);
                    var w=side*r.R(.018f,.05f);
                    f.Triangle(p-w,knee+w*.55f,p+w,green*.64f);
                    f.Triangle(p-w,knee-w*.55f,knee+w*.55f,green*.8f);
                    f.Triangle(knee-w*.55f,tip,knee+w*.55f,i%7==0?Paint(0xb4aa61):green*1.24f);
                    if(type==1 && i%5==0)
                    {
                        Limb(f,p,tip,.012f,.008f,green,3);
                        Limb(f,tip,tip+up*.17f,.021f,.015f,bark);
                    }
                }
                if(type==2 && i<9)
                {
                    float len=r.R(.36f,.78f)*(study?1.17f:1);
                    Vector3 Arc(float t)=>d*t*len+up*(len*(1.79f*t-1.27f*t*t)-.035f);
                    for(int j=0;j<9;j++)
                    {
                        float t=j/9f;
                        var a=Arc(t);var b=Arc(t+.12f);
                        f.Triangle(a-side*.009f,b,a+side*.009f,green);
                        if(j<2)continue;
                        for(int s=-1;s<=1;s+=2)
                            f.Triangle(a,a+side*s*len*(1-t)*.29f+d*.085f+up*.021f,b,green*(.72f+t*.6f));
                    }
                }
                if(type==3 && i<14)
                {
                    var tip=p+up*r.R(.44f,1.08f)+d*.26f;
                    Limb(f,p*.41f,tip,.021f,.006f,bark,3);
                    r.Tuft(f,tip,new Vector3(.32f,.22f,.3f),green,6);
                    for(int j=0;j<11;j++)
                    {
                        var leaf=tip+Radial(j*2.4f)*.28f+up*r.R(-.1f,.16f);
                        f.Triangle(leaf-side*.088f,leaf+up*.16f+d*.076f,leaf+side*.088f,green*1.22f);
                    }
                    if(i%2==0)r.Tuft(f,tip+d*.31f,one*.035f,Paint(0xb92f1c),4);
                }
                if(type==4 && i<6)
                {
                    p.y=-.045f;
                    var cap=p+up*r.R(.12f,.24f);
                    Limb(f,p,cap,.027f,.012f,Paint(0xe7dcb4));
                    r.Tuft(f,cap,new Vector3(.087f,.058f,.087f),Paint(0xc16a2a));
                }
                if(type==5)
                {
                    p.y=.028f;
                    var c=Paint(i%4==0?0xc46323:i%3==0?0xd3a333:0x875131);
                    var w=side*r.R(.012f,.054f);
                    f.Triangle(p-w,p+d*.12f+up*.02f,p+w,c);
                    f.Triangle(p-w,p+w,p-d*.05f,c*.85f);
                }
            }
            if(type==6 || type==7)
            {
                var end=type==6?right*3.7f+up*.24f:up*.65f;
                var root=type==6?up*.2f:down*.18f;
                if(study)
                {
                    for(int i=0;i<7;i++)
                    {
                        var d=type==6?up*Cos(i*.48f)+forward*Sin(i*.48f):Radial(i*.9f);
                        Limb(f,root+d*.3f,end+d*.218f,.033f,.017f,Paint(i%2==0?0x735039:0x352d29),3);
                        r.Tuft(f,root+d*.28f+up*.23f,new Vector3(.23f,.11f,.19f),Paint(0x78843e),5);
                    }
                }
                Limb(f,root,end,.32f,.23f,bark,11);
                Limb(f,end,end+(end-root).normalized*.023f,.21f,0,Paint(0xb68c57),11);
                for(int i=0;i<8;i++)
                {
                    var a=Vector3.Lerp(root,end,r.R(.25f,.86f));
                    Limb(f,a,type==6?a+Radial(i*2.4f)*.56f+up*.44f:Radial(i*2.4f)*.89f-up*.16f,.085f,.02f,bark);
                    r.Tuft(f,a+up*.27f,new Vector3(.25f,.08f,.19f),Paint(0x607432));
                }
            }
            if(type==8)
            {
                Limb(f,down*.07f,right*.61f+up*.077f,.078f,.041f,bark);
                Limb(f,right*.61f+up*.077f,right*1.44f+up*.014f,.041f,.009f,bark);
                Limb(f,right*.54f+up*.064f,right*.91f+forward*.42f,.028f,.01f,bark);
            }
            return f.Finish("Forest layer "+type);
        }
    }
}
