using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.TimberKit;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        void Crossing(bool rail)
        {
            var mid=Survey.Find(rail?"bridge.north":"bridge.south").Flat+up*22;
            int half=rail?63:54;
            float width=rail?2.78f:2.16f;
            var k=new TimberKit();var bolts=new TimberKit();
            for(int i=-half*4;i<half*4;i++)
            {
                float x=(i+.5f)*.25f;
                k.Box(P(x,-.081f,0),.243f,.16f,width*2,i%7==0?Pine:Oak);
                if(i%4==0)for(int side=-1;side<=1;side+=2)
                    bolts.Bolt(P(x,0,side*(width-.37f)),up);
                if(rail && i%3==0)k.Box(P(x,.05f,1.41f),.22f,.11f,2.35f,Dark);
            }
            for(int j=-2;j<=2;j++)k.Box(P(0,-.33f,width*j*.43f),2*half,.36f,.31f,Dark);
            foreach(int s in new[]{-1,1})
            {
                float z=s*(width-.12f);
                k.Box(P(0,1.16f,z),2*half,.14f,.17f,Pine);
                k.Box(P(0,.54f,z),2*half,.11f,.12f,Oak);
                if(rail)
                {
                    float rz=1.41f+s*.72f;
                    k.Box(P(0,.19f,rz),2*half,.17f,.092f,Rust);
                    k.Box(P(0,.279f,rz),2*half,.04f,.14f,Iron);
                }
                else k.Box(P(0,3.82f,z),2*half,.34f,.31f,Dark);
                for(int i=-half;i<=half;i+=3)
                {
                    var foot=P(i,-.38f,z);
                    k.Bar(foot,P(i,rail?1.31f:3.79f,z),.21f,.25f,Oak,true);
                    k.Box(P(i,1.12f,z),.25f,.21f,.29f,Iron);
                    bolts.Bolt(P(i,1.12f,z-s*.15f),back*s,.057f);
                    if(i==half || rail)continue;
                    bool lean=(i/3)%2==0;
                    k.Bar(P(i,lean?.18f:3.65f,z),P(i+3,lean?3.65f:.18f,z),.21f,.26f,Pine);
                    if(i%6==0)k.Box(P(i,3.68f,0),.21f,.23f,width*2,Oak);
                }
            }
            var piers=Anchor(rail?"Trestle bents":"Truss bents",mid);
            int supports=rail?14:12;
            for(int j=0;j<=supports;j++)
            {
                float x=-half+j*9;
                if(Abs(x)<8)continue;
                k.Box(P(x,-.65f,0),.52f,.31f,2*width+.51f,Dark);
                float floor=Ground(mid+right*x).y-22-.48f;
                if(floor>-.92f)floor=-.92f;
                for(int s=-1;s<=1;s+=2)
                {
                    float z=s*width*.82f;
                    k.Rod(P(x,floor,z),P(x,-.72f,z),.28f,Dark);
                    Solid(piers,P(x,(floor-.72f)*.5f,z),.56f,-floor-.72f,.56f);
                    k.Box(P(x,floor+.14f,z),1,.69f,1,0x686156);
                    k.Bar(P(x,floor+.34f,z),P(x,-.8f,-z),.19f,.2f,Oak);
                    if(rail && x> -half && x<half)
                        k.Bar(P(x,-2.46f,z),P(x+s*2.7f,-.41f,z),.22f,.21f,Dark);
                }
            }
            var go=Section(rail?"North railroad trestle":"South timber truss",k,mid);
            Section("Bridge pegs",bolts,mid,104);
            Solid(go,down*.15f,2*half,.3f,2*width);
            for(int s=-1;s<=1;s+=2)
                Solid(go,P(0,.63f,s*(width-.12f)),2*half,1.26f,.26f);
            if(rail)Solid(go,P(0,.12f,1.42f),2*half,.24f,1.93f);
        }

        void Railway()
        {
            var k=new TimberKit();
            var yard=Anchor("Freight siding",zero);
            void Tie(Vector3 a,Vector3 b,bool ties=true)
            {
                var side=Cross(up,(b-a).normalized);
                if(ties)k.Bar(a-side*1.23f,a+side*1.23f,.22f,.13f,Dark);
                for(int s=-1;s<=1;s+=2)
                {
                    var d=side*s*.72f;
                    k.Bar(a+d+up*.12f,b+d+up*.12f,.084f,.17f,Rust);
                    k.Bar(a+d+up*.21f,b+d+up*.21f,.144f,.045f,Iron);
                }
            }
            Vector3 Rail(float z,float x=374)=>P(x,RailY(z)+.04f,z);
            for(int i=0;i<160;i++)
            {
                float z=-424+i*.75f;
                Tie(Rail(z),Rail(z+.75f));
                if(z>=-408 && z< -336)
                {
                    Vector3 Branch(float at)=>Rail(at,374-5*SmoothStep(0,1,Min(at+408,-336-at)/21));
                    Tie(Branch(z),Branch(z+.75f),Branch(z).x<372);
                }
            }
            Vector3 Turn(float a)=>P(358+16*Cos(a),22.04f,-304+25.41f*Sin(a));
            for(int i=0;i<52;i++)Tie(Turn(i*PI/104),Turn((i+1)*PI/104));
            // The last ties overlap the trestle approach.
            Vector3 Exit(float x)=>SoilAt(x,-278.59f)+up*.12f;
            for(int i=0;i<24;i++)Tie(Exit(232-i*.75f),Exit(232-(i+1)*.75f));
            for(int s=-1;s<=1;s+=2)
            {
                var stop=Exit(214)+forward*s*.72f;
                k.Bar(stop,stop+up*1.1f,.18f,.21f,Dark);
                k.Bar(stop+right*1.24f,stop+up*.92f,.16f,.16f,Rust);
            }
            k.Box(Exit(214)+up*.93f,.24f,.25f,2.14f,Red);
            for(int i=0;i<2;i++)
            {
                float z=i==0?-406:-338;
                var p=Rail(z,376);
                k.Rod(p,p+up*1.3f,.08f,Iron);
                k.Bar(p+up*.4f,p+P(.6f,1,0),.08f,.09f,Rust);
                k.Box(p+up*1.2f,.53f,.27f,.07f,Red);
            }
            var car=Rail(-389,369);
            k.Box(car+up*1.01f,3,.42f,11,Dark);
            for(int j=0;j<36;j++)k.Box(car+P(0,1.28f,-5.25f+j*.3f),3.18f,.14f,.29f,Oak);
            foreach(int s in new[]{-1,1})
            {
                foreach(float z in new[]{-4.4f,-3.3f,3.3f,4.4f})
                    k.Wheel(car+P(s*.74f,.63f,z),.42f,7);
                for(int j=-4;j<=4;j+=2)k.Box(car+P(s*1.46f,2,j),.11f,2.2f,.16f,Rust);
                k.Box(car+P(0,.89f,s*5.85f),.42f,.4f,1,Iron);
            }
            for(int i=0;i<6;i++)
            {
                var p=car+P(i<4?i*.61f-.98f:i*.61f-3.06f,i<4?1.66f:2.21f,-4.7f+i*.15f);
                k.Rod(p,p+forward*8.9f,.3f,Dark);
                k.Rod(p,p+back*.018f,.26f,Pine);
            }
            Solid(yard,car+up*1.32f,3.24f,2.65f,11.8f);
            var deck=P(361,25.9f,-393);
            k.Box(deck,6,.35f,18,Oak);
            Solid(yard,deck+down*.42f,6,1.18f,18);
            for(int i=0;i<12;i++)
            {
                for(int j=0;j<2;j++)k.Box(deck+P(j*5-2.5f,-1,-8+i*1.44f),.31f,2,.31f,Dark);
                k.Box(deck+P(0,.26f+i*.17f,-4),4.7f,.15f,5.5f,i%3==0?Oak:Pine);
            }
            var lip=deck+P(-3,.15f,6);
            var low=Ground(deck+P(-8,0,6));
            k.Bar(lip,low,2,.17f,Oak);
            var slope=Anchor("Freight ramp",(lip+low)*.5f);
            slope.transform.rotation=Quaternion.FromToRotation(right,(lip-low).normalized);
            Solid(slope,zero,Distance(lip,low),.17f,2);
            Solid(yard,deck+P(0,1.13f,-4),4.7f,2,5.5f);
            var mast=deck+P(1,.15f,2);
            k.Rod(mast,mast+up*8,.28f,Dark);
            k.Bar(mast+up*2,mast+P(9,6,0),.39f,.35f,Oak);
            k.Rod(mast+up*8,mast+P(9,6,0),.045f,Iron);
            k.Rod(mast+P(9,6,0),mast+P(9,3.2f,0),.032f,Iron);
            k.Wheel(mast+P(9,3.2f,0),.28f,5);
            k.Rod(mast+up,mast+up+right,.41f,Iron);
            k.Lantern(deck+P(2,.18f,7.5f));
            for(int i=0;i<6;i++)k.Crate(deck+P(-2+i%3, .2f,4+i/3));
            Section("Transfer crane, freight and switch",k,zero);
        }

        void Wharf()
        {
            var k=new TimberKit();
            var p=P(246,19.26f,-400);
            for(int i=0;i<48;i++)k.Box(p+P(-5+i*.25f,0,0),.242f,.18f,5.3f,i%6==0?Dark:Oak);
            for(int i=-5;i<8;i+=3)
            for(int s=-1;s<=1;s+=2)
            {
                var foot=p+P(i,0,s*2.52f);
                k.Rod(foot+down*5,foot+up*.83f,.17f,Dark);
                for(int n=0;n<4;n++)k.Rod(foot+up*(.41f+n*.056f),foot+up*(.45f+n*.056f),.19f,Pine);
            }
            for(int s=-1;s<=1;s+=2)
            {
                k.Box(p+P(1,-.27f,s*2),12,.37f,.27f,Dark);
                var a=P(242,18.11f,-395+s*1.6f);var b=P(249,18.15f,-389+s*1.6f);
                k.Rod(a,b,.22f,Dark);k.Rod(a,p+P(-5,.48f,2.5f),.041f,Pine);
            }
            // Side haul from the log boom to the mill intake.
            var start=P(249,18.32f,-394);var end=P(290,25.1f,-394);
            for(int s=-1;s<=1;s+=2)
                k.Bar(start+forward*s*1.46f,end+forward*s*1.46f,.25f,.43f,Oak);
            for(int i=0;i<34;i++)
            {
                var a=Vector3.Lerp(start,end,i/34f);
                k.Rod(a-forward*1.6f,a+forward*1.6f,.19f,Rust);
                if(i%3==0)for(int s=-1;s<=1;s+=2)
                {
                    var top=a+forward*s*1.42f;
                    k.Bar(Ground(top)+down*.5f,top,.29f,.31f,Dark);
                }
            }
            k.Rod(start+up*.68f+right*4,start+up*2.18f+right*13,.44f,Dark);
            var go=Section("Log boom and haul",k,zero);
            Solid(go,p+right,12,.18f,5.3f);
            var land=SoilAt(258,-400);
            var edge=p+P(6.85f,.09f,0);
            var ramp=new TimberKit();
            ramp.Bar(edge+down*.07f,land+down*.07f,2.4f,.14f,Oak);
            Section("Wharf apron",ramp,zero);
            var collider=Anchor("Wharf ramp",Vector3.Lerp(edge,land,.5f));
            collider.transform.rotation=Quaternion.FromToRotation(right,(land-edge).normalized);
            Solid(collider,down*.07f,Distance(land,edge),.14f,2.4f);
        }
    }
}
