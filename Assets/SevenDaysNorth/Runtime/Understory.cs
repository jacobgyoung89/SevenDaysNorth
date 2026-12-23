using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    internal sealed partial class Northwoods
    {
        static Vector3 At(Vector3 v) => Ground(v.x,v.z);

        void Understory()
        {
            var debris=new Facets();
            for(int i=0;i<78;i++)
            {
                float x=R(-41,41),z=R(-45,45);
                if(Abs(x-Trail(z))<5 || Shore(x,z)<2) continue;
                Vector3 p=Ground(x,z);
                bool stump=i%3==0;
                var end=stump?p+Y*R(.32f,.74f):At(p+Radial(R(0,6.28f))*R(1.3f,3.15f))+Y*.13f;
                var start=p+Y*(stump?-.14f:.12f);
                for(int k=0;k<=5;k++) owner.brush.Add(Vector3.Lerp(start,end,k*.2f));
                if(!stump) owner.restSpots.Add(Vector3.Lerp(start,end,.5f)+Y*.086f);
                float radius=stump?.27f:R(.09f,.2f);
                owner.wildlifeMap.Add(start,end,radius);
                Limb(debris,start,end,radius,radius*.89f,Paint(0x544032),8);
                Limb(debris,end,end+(end-start).normalized*.006f,radius*.87f,0,Paint(0xb29060),9);
                for(int j=0;j<4;j++)
                {
                    Vector3 knot=Vector3.Lerp(start,end,R(.13f,.83f));
                    if(!stump) Limb(debris,knot,knot+Radial(j)*.37f+Y*.32f,.04f,.012f,Paint(0x45342a));
                    forms.Tuft(debris,knot+Y*radius,new Vector3(.24f,.082f,.21f),Paint(0x626b32));
                }
            }
            owner.Draw("Windfall",debris,false);
            for(int ix=-44;ix<44;ix+=11)
            for(int iz=-48;iz<48;iz+=12)
            {
                var f=new Facets();
                for(int n=0;n<(24+level*10)*owner.density;n++)
                {
                    float x=ix+R(0,11),z=iz+R(0,12);
                    if(Shore(x,z)<-.35f) continue;
                    float patch=Noise(x,z,.19f);
                    for(int j=0;j<7;j++)
                    {
                        Vector3 p=Ground(x+R(-1,1),z+R(-1,1));
                        float edge=Abs(p.x-Trail(p.z))-Width(p.z);
                        float bank=Shore(p.x,p.z);
                        if(bank<-.44f || edge<.04f) continue;
                        if(bank<.72f)
                        {
                            if(j%3==0) Rock(f,p,R(.16f,.53f));
                            else Grass(f,p,R(.46f,1.12f),true);
                        }
                        else if(j==0 && patch>.58f && edge>1) { owner.brush.Add(p); Shrub(f,p); }
                        else if(j<2 && patch<.38f) Rock(f,p,R(.1f,.46f));
                        else if(j==2 && patch>.43f) Fern(f,p);
                        else if(patch>.36f) Grass(f,p,R(.13f,.46f),false);
                        else forms.Tuft(f,p,new Vector3(.32f,.084f,.3f),Paint(0x606734));
                        if(j%2==0) Litter(f,p,5);
                    }
                }
                if(ix>=-11 && ix<11)
                for(int i=0;i<52;i++)
                {
                    float z=iz+R(0,12);
                    float x=Trail(z)+R(-1.15f,1.15f);
                    if(x<ix||x>=ix+11) continue;
                    Vector3 p=Ground(x,z);
                    Litter(f,p,4);
                    if(i%7==0) Rock(f,p,R(.04f,.102f));
                    if(i%19==0)
                    {
                        Vector3 a=Ground(Trail(z)+(i%2==0?.86f:-.86f),z)+Y*.03f;
                        Vector3 b=Vector3.Lerp(a,p+Y*.04f,.56f);
                        Limb(f,a,b,.054f,.038f,Paint(0x5a3b29));
                        Limb(f,b,p+Y*.035f,.04f,.009f,Paint(0x5a3b29));
                    }
                }
                for(int i=0;i<11;i++)
                {
                    var p=Ground(ix+R(0,11),iz+R(0,12));
                    if(Shore(p.x,p.z)<.4f) continue;
                    var q=At(p+Radial(R(0,6))*R(.2f,.92f));
                    Limb(f,p+Y*.036f,q+Y*.04f,.024f,.008f,Paint(0x594433),3);
                }
                if(f.Empty) continue;
                var go=owner.Child("Understory");
                var renderer=Render(go,owner.Own(f.Finish("Fronds and litter")),woods);
                var lod=go.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.39f-level*.082f,new[]{renderer})});
                lod.RecalculateBounds();
            }
        }

        void Grass(Facets f,Vector3 p,float h,bool rush)
        {
            Color blade=Paint(rush?0x868548:0x88934e)*R(.7f,1.15f);
            for(int j=0;j<7;j++)
            {
                Vector3 d=Radial(j*2.4f),a=p+d*.077f-Y*.045f;
                Vector3 b=a+Y*h*R(.61f,1.23f)+d*h*(rush?.14f:.51f);
                f.Triangle(a,a+Vector3.Cross(d,Y)*.042f,b,blade);
                if(rush && j==1) Limb(f,b,b+Y*.13f,.023f,.018f,Paint(0x63422e),4);
            }
        }

        void Rock(Facets f,Vector3 p,float r)
        {
            if(r>.21f) { owner.brush.Add(p); owner.wildlifeMap.Add(p,p,r); }
            if(r>.36f) owner.restSpots.Add(p+Y*r*.5f);
            forms.Tuft(f,p,new Vector3(r,r*.66f,r*.78f),Paint(0x777269)*R(.72f,1.12f),8);
            if(r>.33f && p.y>.3f)
                forms.Tuft(f,p+Y*r*.42f,new Vector3(r*.73f,r*.29f,r*.64f),Paint(0x6d753d));
        }

        void Shrub(Facets f,Vector3 p)
        {
            for(int j=0;j<6;j++)
            {
                Vector3 b=p+Radial(j*2.4f)*R(.17f,.54f)+Y*R(.32f,.83f);
                Limb(f,p-Y*.06f,b,.022f,.004f,Paint(0x594733),3);
                forms.Crown(f,b,new Vector3(.31f,.24f,.31f),Paint(j%4==0?0x947539:0x657539),5);
                for(int l=0;l<9;l++)
                {
                    var dir=Radial(l*2.4f);
                    var baseLeaf=b+dir*.19f+Y*R(-.15f,.13f);
                    var side=Vector3.Cross(Y,dir)*.09f;
                    f.Triangle(baseLeaf-side,baseLeaf+Y*.14f+dir*.23f,baseLeaf+side,Paint(0x899041));
                }
            }
        }

        void Fern(Facets f,Vector3 p)
        {
            for(int j=0;j<6;j++)
            {
                var d=Radial(j*2.4f);
                float h=R(.31f,.66f);
                Vector3 Frond(float t) => p+d*t*h+Y*(h*Sin(t*2.65f)*.65f+.025f);
                for(int i=1;i<=6;i++)
                {
                    float t=i/7f;
                    Vector3 a=Frond(t),b=Frond(t+.134f);
                    Vector3 side=Vector3.Cross(d,Y)*(.116f*(1-t)+.023f);
                    f.Triangle(a,b,b+side,Paint(0x637f3b));
                    f.Triangle(a,b,b-side,Paint(0x7e9441));
                }
            }
        }

        void Litter(Facets f,Vector3 center,int count)
        {
            for(int j=0;j<count;j++)
            {
                var p=At(center+Radial(j*2.4f)*R(0,.39f))+Y*.029f;
                if(p.y<0) continue;
                Vector3 d=Radial(R(0,6.28f))*R(.039f,.089f),side=Vector3.Cross(d,Y)*.63f;
                Color c=Color.Lerp(Paint(0x963e21),Paint(0xe0ab42),R());
                f.Triangle(p-d,p+side,p+d,c);
                f.Triangle(p-d,p-side+Y*.018f,p+d,c*.84f);
            }
        }
    }
}
