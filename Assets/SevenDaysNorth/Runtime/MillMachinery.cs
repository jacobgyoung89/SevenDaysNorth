using UnityEngine;
using static UnityEngine.Vector3;
using static SevenDaysNorth.TimberKit;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        void Machinery(TimberKit k,GameObject body,Vector3 origin)
        {
            // Longitudinal carriage runs beside the blade. Maintain a clear central aisle.
            var steel=0x78817b;
            for(int i=0;i<25;i++)k.Box(P(-4,.09f,2+i*.78f),4,.18f,.32f,Dark);
            foreach(float x in new[]{-5f,-3f})
            {
                k.Box(P(x,.19f,11.5f),.18f,.08f,20,Iron);
                k.Box(P(x,.28f,11.5f),.086f,.15f,20,Rust);
                k.Box(P(x,.36f,11.5f),.14f,.045f,20,steel);
                for(int i=0;i<3;i++)
                {
                    var q=P(x,.63f,4+i*2.2f);
                    k.Wheel(q,.29f,6);
                    k.Rod(q-left*.35f,q+left*.35f,.08f,Black);
                    k.Box(q+up*.31f,.25f,.25f,.63f,Rust);
                    var jaw=q+up*.63f;
                    k.Box(jaw,.21f,1.35f,.23f,Iron);
                    k.Bar(jaw+up*.52f,jaw+P(.42f*(-4-x),.45f,0),.13f,.11f,Rust);
                    k.Rod(jaw+up*.32f,jaw+P(-.2f,.86f,.22f),.032f,Brass);
                }
            }
            k.Box(P(-4,.95f,6.2f),2.88f,.25f,6.4f,Oak);
            k.Rod(P(-4,1.58f,2.35f),P(-4,1.58f,10.1f),.54f,Dark,16);
            k.Rod(P(-4,1.58f,2.33f),P(-4,1.58f,2.3f),.48f,Pine,16);
            Solid(body,P(-4,.96f,6.43f),3.25f,1.94f,8.6f);
            var saw=P(-2,1.59f,11);
            k.Wheel(saw,1.47f,8,true);
            k.Rod(saw-left*.84f,saw+left*2.4f,.109f,Iron,14);
            foreach(float x in new[]{-3.94f,-1.46f})
            {
                k.Box(P(x,.66f,11),.5f,1.32f,1.4f,Dark);
                k.Box(P(x,1.42f,11),.64f,.29f,.81f,Rust);
                k.Rod(P(x-.24f,1.59f,11),P(x+.24f,1.59f,11),.24f,Brass);
                for(int s=-1;s<=1;s+=2)
                    k.Bar(P(x,.14f,11+s*1.05f),P(x,1.29f,11+s*.26f),.18f,.19f,Iron);
            }
            Solid(body,P(-2.7f,1.25f,11),3.6f,2.5f,2.51f);
            k.Box(P(-1.17f,1,9.32f),.43f,.22f,.74f,Rust);
            k.Box(P(-1.17f,.5f,9.32f),.25f,1,.35f,Dark);
            for(int i=0;i<3;i++)
            {
                var q=P(-1.17f,1,9.11f+i*.2f);
                k.Rod(q,q+P(.24f,.65f,.16f*i),.028f,Iron);
                k.Rod(q+P(.22f,.6f,.16f*i),q+P(.28f,.76f,.16f*i),.052f,Red);
            }
            exhibits.Add((origin+P(-.87f,1.64f,9.3f),"Inspect carriage levers","Three worn detents. The middle lever is polished along one edge."));
            for(int i=0;i<17;i++)
            {
                var a=P(-5.6f,1,13+i*.55f);
                k.Rod(a,a+right*3.6f,.17f,i%3==0?Rust:steel);
                if(i%4==0)for(int j=0;j<=1;j++)k.Box(a+right*j*3.6f+down*.5f,.16f,1,.18f,Iron);
            }
            for(int i=0;i<4;i++)k.Box(P(-3+i*.48f*-1,1.21f,18),.45f,.1f,5.6f,Pine);
            Solid(body,P(-3.8f,.6f,17.6f),3.8f,1.2f,9.4f);
            // Steam plant, firebox, flue, level glass and dial.
            k.Box(P(7,.53f,16),4.55f,1.06f,6.62f,Red);
            k.Rod(P(7,2.38f,13),P(7,2.38f,19),1.54f,Slate,28);
            for(int j=0;j<5;j++)
            {
                var p=P(7,2.38f,12.96f+j*1.5f);
                k.Rod(p,p+forward*.12f,1.59f,Rust,28);
                for(int i=0;i<22;i++)
                {
                    var a=ForestForms.Radial(i*6.283f/22);
                    k.Bolt(p+P(a.x,a.z,0)*1.46f,back,.06f);
                }
            }
            k.Rod(P(7,2.38f,12.93f),P(7,2.38f,12.85f),1.3f,Iron,24);
            k.Box(P(7,1.49f,12.7f),1.45f,1.26f,.32f,Black);
            for(int j=0;j<6;j++)k.Box(P(7,1.1f+j*.14f,12.52f),1.14f,.044f,.09f,Rust);
            k.Rod(P(7,3,18),P(7,12,18),.54f,Iron,16);
            for(int j=0;j<5;j++)k.Rod(P(7,4+j*1.88f,18),P(7,4.14f+j*1.88f,18),.59f,Rust,16);
            var gauge=P(6.84f,3,12.69f);
            k.Rod(gauge,gauge+back*.14f,.37f,Brass,22);
            k.Rod(gauge+back*.15f,gauge+back*.18f,.31f,Paper,22);
            for(int i=0;i<13;i++)
            {
                var unit=ForestForms.Radial(i*.37f-.64f);
                var v=P(unit.x,unit.z,0);
                k.Bar(gauge+back*.19f+v*.23f,gauge+back*.19f+v*.29f,.014f,.017f,Black);
            }
            k.Bar(gauge+back*.2f,gauge+P(-.21f,-.08f,-.2f),.035f,.04f,Red);
            Solid(body,P(7,2,16),4.7f,4,7.1f);
            // Overhead line shaft and two flat leather belts on crowned pulleys.
            k.Rod(P(-8,5.08f,11),P(9,5.08f,11),.104f,steel,14);
            foreach(float x in new[]{-7f,-3f,2f,8f})
            {
                k.Box(P(x,5.53f,11),.18f,1,.26f,Dark);
                k.Rod(P(x-.16f,5.08f,11),P(x+.16f,5.08f,11),.215f,Rust);
            }
            foreach(float x in new[]{-3.42f,4.55f})
            {
                var top=P(x,5.08f,11);var bottom=P(x,1.59f,x<0?11:7.2f);
                foreach(var p in new[]{top,bottom})k.Rod(p-left*.19f,p+left*.19f,.46f,Dark,16);
                var side=Cross((top-bottom).normalized,right)*.46f;
                for(int s=-1;s<=1;s+=2)k.Bar(top+side*s,bottom+side*s,.29f,.044f,0x412c24);
            }
            k.Box(P(6.6f,.33f,7),4.23f,.66f,6.7f,0x655e56);
            k.Box(P(4.1f,.19f,7),.18f,.38f,3.4f,Iron);
            k.Wheel(P(3.84f,1.59f,7.2f),1.58f,10);
            k.Wheel(P(6.64f,1.59f,7.2f),1.16f,8);
            k.Rod(P(3.48f,1.59f,7.2f),P(7.3f,1.59f,7.2f),.14f,Iron);
            for(int i=0;i<2;i++)
            {
                float x=4.92f+i*1.27f;
                k.Rod(P(x,1.47f,3.9f),P(x,1.47f,5.32f),.51f,Slate,16);
                k.Rod(P(x,1.47f,5.3f),P(x,1.47f,6.08f),.115f,steel);
                k.Bar(P(x,1.47f,6.06f),P(x,2.04f,7.2f),.14f,.18f,Rust);
                k.Bar(P(x,2.04f,7.2f),P(x,1.59f,7.2f),.21f,.18f,Iron);
                k.Rod(P(x,1.8f,4.32f),P(x,4.1f,4.32f),.094f,Brass);
                k.Rod(P(x,4.1f,4.32f),P(x,4.1f,15),.102f,Rust);
                k.Rod(P(x,4.1f,15),P(7,4.1f,15),.095f,Rust);
                k.Wheel(P(x-.29f,2.6f,4.32f),.28f,6);
                k.Rod(P(x-.33f,2.6f,4.32f),P(x,2.6f,4.32f),.055f,Brass);
            }
            k.Rod(P(7,3.3f,15),P(7,4.2f,15),.17f,Rust);
            Solid(body,P(6,1.05f,7),5.6f,2.1f,6.8f);
            for(int i=0;i<9;i++)k.Box(P(-8,.13f+i*.24f,18),2.6f,.21f,7.8f,i%3==0?Oak:Pine);
            Solid(body,P(-8,1,18),2.6f,2,7.8f);
            var r=new ForestForms(811);
            for(int i=0;i<110;i++)
            {
                var p=P(r.R(-6,-.3f),.013f,r.R(8,14));
                k.Tri(p,p+P(.06f,.003f,.02f),p+P(.015f,.017f,.16f),Pine);
            }
            // Service ladder and belt inspection gallery along the far wall.
            k.Box(P(0,3.32f,22.9f),18,.24f,1.96f,Oak);
            for(int i=-9;i<=9;i+=3)k.Box(P(i,2.26f,22),.17f,4.52f,.17f,Dark);
            k.Box(P(0,4.46f,22),18,.12f,.13f,Oak);
            for(int s=-1;s<=1;s+=2)k.Bar(P(7+s*.35f,0,21),P(7+s*.35f,4.4f,22),.09f,.1f,Oak);
            for(int j=1;j<=12;j++)k.Box(P(7,j*.31f,21+j*.07f),.76f,.064f,.12f,Pine);
        }
    }
}
