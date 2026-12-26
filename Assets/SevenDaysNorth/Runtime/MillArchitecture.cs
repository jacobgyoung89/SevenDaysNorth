using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.TimberKit;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        void RaiseHall(Hall hall,int id)
        {
            bool mill=id==0, ruin=id>=5,metal=mill || id==4 || id==5;
            float w=hall.w*.5f,d=hall.d,h=hall.h,rise=w*(metal?.37f:.56f);
            float gap=mill?2.35f:ruin?1.6f:1.18f, lintel=mill?4:2.52f;
            var shell=new TimberKit();var trim=new TimberKit();var distant=new TimberKit();
            var body=Anchor(hall.name+" frame",hall.Door);
            int siding=id switch{1=>0x88583e,2=>0xad8158,3=>0x954c38,4=>0x685748,_=>0x8b6b50};
            var r=new ForestForms(260+id);
            // Pier footings, sill, floor and two low steps.
            Solid(body,P(0,-.14f,d/2),2*w,.28f,d);
            for(int i=0;i<2;i++)
            {
                var p=P(0,-.4f+.16f*i,-.9f+.6f*i);
                Solid(body,p,2*gap+.68f,.16f,.6f);
                shell.Box(p,2*gap+.68f,.16f,.6f,Oak);
                trim.Box(p+P(0,.049f,-.301f),2*gap+.71f,.061f,.061f,Pine);
            }
            for(int i=0;i<d*4;i++)shell.Box(P(0,-.066f,.125f+i*.25f),w*2,.13f,.245f,i%5==0?Oak:Pine);
            int bays=RoundToInt(d/3);
            for(int j=0;j<=bays;j++)
            {
                float z=d*j/bays;
                shell.Box(P(0,h,z),w*2+.5f,.21f,.21f,Dark);
                shell.Box(P(0,h+rise*.5f,z),.16f,rise,.16f,Oak);
                for(int s=-1;s<=1;s+=2)
                {
                    var post=P(s*w,0,z);
                    shell.Box(post+down*.47f,.69f,1,.69f,0x645d4f);
                    shell.Bar(post,post+up*h,.3f,.3f,Dark,true);
                    var eave=post+up*h;
                    shell.Bar(eave-right*s*1.7f,eave+down*1.37f,.17f,.17f,Oak);
                    shell.Bar(eave+right*s*.68f+down*.22f,P(0,h+rise,z),.2f,.23f,Pine);
                    shell.Bar(P(0,h,z),P(s*w*.52f,h+rise*.48f,z),.15f,.17f,Oak);
                    trim.Box(eave,.34f,.31f,.33f,Iron);
                    trim.Bolt(eave+back*.17f,back,.063f);
                    if(j==bays)continue;
                    float span=d/bays;
                    Solid(body,post+P(0,1.25f,span*.5f),.26f,2.5f,span);
                    shell.Box(post+P(0,-.24f,span*.5f),.38f,.32f,span,Dark);
                    bool window=(j+id)%3!=0 || mill;
                    for(int row=0;row<RoundToInt(h/.24f);row++)
                    {
                        float y=.12f+row*.24f;
                        if(window && y>1.05f && y<(mill?4.42f:2.42f))continue;
                        if(ruin && j==1 && s==1 && row>5)continue;
                        var p=post+P(0,y,span*.5f);
                        if(id==1)shell.Rod(p-forward*span*.5f,p+forward*span*.5f,.135f,row%2==0?siding:Oak,7);
                        else shell.Box(p,.145f,.235f,span,row<2?Dark:siding);
                    }
                    if(!window)continue;
                    float top=mill?4.42f:2.42f;
                    foreach(float level in new[]{1.04f,top})
                        shell.Box(post+P(0,level,span*.5f),.31f,.12f,span,Oak);
                    for(int l=1;l<4;l++)
                    {
                        var p=post+forward*(l*span/4);
                        float high=(l+j+id)%5==0?1.43f:top;
                        trim.Box(p+up*(high+1.04f)*.5f,.09f,high-1.04f,.066f,Dark);
                        if(high<top)trim.Tri(p+up*1.1f,p+forward*.49f+up*1.1f,p+forward*.18f+up*1.52f,0x809c99);
                    }
                    trim.Box(post+P(0,(top+1)*.5f,span*.5f),.085f,.058f,span,Oak);
                    if(j%3==0)trim.Bar(post+up*1.28f+right*s*.14f,post+P(s*.14f,2.2f,span),.065f,.21f,Oak);
                }
            }
            foreach(int s in new[]{-1,1})
            {
                float x=s*(w+gap)/2;
                Solid(body,P(x,1.45f,0),w-gap,2.9f,.26f);
                shell.Box(P(s*gap,lintel/2,0),.26f,lintel,.32f,Dark);
                float pane=mill?4.5f:1.58f;
                float sill=1.2f,top=mill?3.6f:2.4f;
                for(int row=0;row<h/.24f;row++)
                {
                    float y=.12f+row*.24f;
                    if(!ruin && y>sill && y<top)
                    {
                        float strip=(w-gap-pane)*.5f;
                        for(int side=-1;side<=1;side+=2)
                            shell.Box(P(x+side*(strip+pane)*.5f,y,0),strip,.239f,.18f,siding);
                    }
                    else shell.Box(P(x,y,0),w-gap,.239f,.18f,row<2?Dark:siding);
                }
                if(!ruin)
                {
                    foreach(float y in new[]{sill,top})shell.Box(P(x,y,-.114f),pane+.35f,.14f,.23f,Dark);
                    int muntins=mill?7:3;
                    for(int j=0;j<=muntins;j++)
                    {
                        float px=x-pane*.5f+pane*j/muntins;
                        shell.Box(P(px,(sill+top)*.5f,-.09f),j==0||j==muntins?.145f:.067f,top-sill,.14f,Dark);
                    }
                    shell.Box(P(x,(sill+top)*.5f,-.08f),pane,.074f,.13f,Oak);
                    if(s<0 || id==4)
                        trim.Bar(P(x-pane*.54f,sill+.2f,-.24f),P(x+pane*.54f,top-.31f,-.24f),.07f,.18f,Oak);
                    shell.Box(P(s*w,h*.5f,-.12f),.32f,h,.32f,Dark);
                    shell.Bar(P(s*(w-1.42f),h,-.19f),P(s*w,h-1.48f,-.19f),.2f,.21f,Dark);
                }
                // Corrugated iron or staggered shakes with daylight through the missing sheets.
                for(float z=-.48f;z<d+.45f;z+=.86f)
                {
                    var a=P(s*(w+.7f),h-.18f,z);var b=P(0,h+rise+.14f,z);
                    if((mill && s<0 && z>7 && z<10) || (ruin && s>0 && z>2) || (id==4 && z>8 && z<9))continue;
                    int roof=metal?(r.R()<.22f?0x814933:0x566364):0x544539;
                    shell.Bar(a,b,.87f,.105f,roof);
                    if(metal)for(int j=-2;j<=2;j++)
                        trim.Bar(a+P(0,.07f,j*.17f),b+P(0,.07f,j*.17f),.037f,.045f,roof);
                    else for(int j=1;j<9;j++)
                        trim.Box(Vector3.Lerp(a,b,j/9f)+up*.072f,.08f,.055f,.88f,Dark);
                }
                distant.Bar(P(s*(w+.6f),h-.2f,d/2),P(0,h+rise,d/2),d+1,.16f,metal?Slate:Dark);
                for(int i=0;i<35;i++)
                {
                    float z=r.R(0,d);
                    trim.Box(P(s*(w+.105f),r.R(.03f,.35f),z),.048f,r.R(.06f,.27f),r.R(.13f,.49f),i%3==0?Moss:0x535534);
                }
            }
            Solid(body,P(0,1.5f,d),2*w,3,.22f);
            shell.Box(P(0,h*.5f,d),2*w,h,.17f,siding);
            for(int i=0;i<=w*2;i++)trim.Box(P(i-w,h*.5f,d-.1f),.065f,h,.069f,Dark);
            shell.Box(P(0,(h+lintel)*.5f,0),2*gap,h-lintel,.2f,siding);
            shell.Box(P(0,lintel,0),2*gap+.6f,.27f,.39f,Dark);
            for(float y=.12f;y<rise;y+=.24f)
                foreach(float z in new[]{0,d})shell.Box(P(0,h+y,z),Max(.1f,2*w*(1-y/rise)),.23f,.14f,siding);
            shell.Box(P(0,h,-.15f),2*w+.4f,.28f,.26f,Dark);
            for(int s=-1;s<=1;s+=2)
            {
                shell.Bar(P(s*(w+.56f),h-.24f,-.49f),P(0,h+rise+.16f,-.49f),.21f,.26f,Dark);
                shell.Bar(P(0,h,-.23f),P(s*w*.52f,h+rise*.48f,-.23f),.14f,.16f,Oak);
                shell.Box(P(s*w*.83f,.26f,-.21f),.14f,.71f,.13f,Oak);
            }
            shell.Box(P(0,h+rise*.44f,-.17f),1.45f,rise*.54f,.18f,Black);
            for(int l=0;l<6;l++)shell.Box(P(0,h+rise*(.21f+l*.087f),-.29f),1.57f,rise*.052f,.17f,Oak);
            if(mill)
            {
                // Staggered cut stock and a broken loading canopy at the head of the tramway.
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=0;j<6;j++)trim.Box(P(7.86f*s,-.31f+j*.174f,-.85f),r.R(3.5f,4.48f),.16f,1.37f,j%2==0?Pine:Oak);
                    Solid(body,P(7.86f*s,.16f,-.85f),4.3f,1.08f,1.37f);
                    shell.Bar(P(3.44f*s,-.7f,-2.81f),P(3.44f*s,3.94f,-2.81f),.26f,.27f,Dark,true);
                    shell.Bar(P(3.44f*s,3.9f,-3.3f),P(3.44f*s,4.26f,0),.23f,.26f,Oak);
                }
                for(int i=-6;i<=6;i++)
                    if(i!=4)trim.Bar(P(i*.65f,4,-3.35f),P(i*.65f,4.39f,0),.65f,.096f,i%4==0?Rust:Slate);
            }
            float face=mill?-3.4f:id>=1 && id<=3?-2.59f:-.18f;
            float crest=mill?4.13f:face<-1?2.84f:lintel+.51f;
            shell.Box(P(0,crest,face),4.2f,.66f,.12f,0x31443c);
            Letter(hall.Door+P(0,crest,face-.081f),hall.name.ToUpperInvariant(),0,.31f);
            if(!ruin)
            {
                var door=new TimberKit();
                for(int i=0;i<12;i++)door.Box(P((i-5.5f)*gap/6,lintel/2,0),gap/6-.006f,lintel,.13f,Oak);
                for(int s=-1;s<=1;s+=2)
                {
                    door.Box(P(0,lintel*.5f+s*(lintel*.5f-.24f),-.086f),gap*2,.18f,.09f,Dark);
                    door.Bar(P(-gap,.2f,-.122f),P(gap,lintel-.2f,-.122f),.067f,.16f,Dark);
                    door.Bolt(P(.78f*gap*s,.22f,-.14f),back,.056f);
                }
                door.Rod(P(-gap+.24f,.97f,-.19f),P(-gap+.24f,1.42f,-.19f),.042f,Iron);
                var shut=hall.Door+back*.3f;
                var leaf=Section(hall.name+" sliding door",door,shut+right*gap*2.14f);
                Solid(leaf,up*lintel*.5f,2*gap,lintel,.17f);
                gates.Add((leaf.transform,shut,gap*2.14f,true));
                shell.Box(P(gap,lintel+.11f,-.32f),gap*4.3f,.11f,.15f,Iron);
            }
            if(id==2 || id==3 || id==1)
            {
                shell.Box(P(0,2.8f,-1.24f),w*1.38f,.13f,2.53f,Slate);
                for(int s=-1;s<=1;s+=2)shell.Box(P(s*w*.64f,1.18f,-2.25f),.18f,3.36f,.18f,Dark);
            }
            distant.Box(P(0,h*.5f-.3f,d/2),w*2,h+.6f,d,siding);
            var near=Section(hall.name,shell,hall.Door);
            var far=Section(hall.name+" silhouette",distant,hall.Door);
            var lod=body.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.125f,new Renderer[]{near.GetComponent<Renderer>()}),
                new LOD(.025f,new Renderer[]{far.GetComponent<Renderer>()})});
            lod.RecalculateBounds();
            Section(hall.name+" joinery",trim,hall.Door,63);
            var contents=new TimberKit();
            if(mill)Machinery(contents,body,hall.Door);
            else Furnish(id,contents,body,hall.Door);
            var interior=Section(hall.name+" contents",contents,hall.Door,mill?86:51);
            var block=new MaterialPropertyBlock();
            block.SetVector("_Hall",new Vector4(w,d,h,mill?1:0));
            near.GetComponent<Renderer>().SetPropertyBlock(block);
            interior.GetComponent<Renderer>().SetPropertyBlock(block);
        }
    }
}
