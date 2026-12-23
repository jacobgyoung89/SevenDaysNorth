using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    internal sealed class RiverScene
    {
        readonly Trailhead root;
        readonly RiverProfile r;
        readonly ForestForms forms=new(921);
        public Cascade falls;
        public Collider bed;
        public AudioSource stream,rough,impact;
        readonly Vector2[] rocks={new(-3,-19),new(2.85f,-15),new(-3,-11),new(2.75f,-7),new(-3,-3),new(3,27)};

        public RiverScene(Trailhead owner,ForestSound forest)
        {
            root=owner;r=root.river;
            var ground=new Facets();
            var surface=new Facets();
            var uv=new System.Collections.Generic.List<Vector2>();
            var fields=new System.Collections.Generic.List<Color>();
            Vector3 Floor(float x,float z)=>new(x,r.Height(x,z),z);
            void Vertex(Vector3 middle)
            {
                float z=middle.z;
                var s=r.At(z);
                float foam=s.foam;
                foreach(var rock in rocks)
                {
                    var d=middle-r.Point(rock.y,rock.x);
                    float wake=Clamp01(1-Abs(d.x)*.68f-Abs(d.z-.45f)*.34f);
                    foam=Max(foam,wake*1.65f);
                }
                if(z>=r.lip && z<r.lip+3)foam=1;
                fields.Add(new Color(Clamp01(foam)*r.effects,s.wave,(s.speed+3)/8,s.turbulence));
                uv.Add(new Vector2(middle.x-s.offset,z));
            }
            void Water(Vector3 a,Vector3 b,Vector3 c)
            {
                surface.Triangle(a,b,c,Color.white);
                Vertex(a);Vertex(b);Vertex(c);
            }
            float first=r.path[0].z,last=r.path[^1].z;
            int count=CeilToInt((last-first)*2);
            for(int j=0;j<count;j++)
            {
                float z=Lerp(first,last,j/(float)count),next=Lerp(first,last,(j+1f)/count);
                for(int i=-32;i<32;i++)
                {
                    float x=r.originX+i*.5f;
                    var a=Floor(x,z);var b=Floor(x,next);var c=Floor(x+.5f,z);var d=Floor(x+.5f,next);
                    var tint=Paint(Abs(x-r.At(z).offset)<r.At(z).width*.5f+1?0x947454:
                        Abs(x-r.originX+8)<.85f?0xba905f:0x706337)*forms.R(.84f,1.1f);
                    ground.Triangle(a,b,c,tint);ground.Triangle(c,b,d,tint);
                }
                void Strip(float begin,float end)
                {
                    var from=r.At(begin);var to=r.At(end);
                    if(end==r.lip)to.elevation+=r.drop;
                    int across=root.quality==Trailhead.Detail.Low?20:32;
                    for(int i=0;i<across;i++)
                    {
                        Vector3 V(RiverStation s,int k)=>new(s.offset+(s.width+.15f)*(k/(float)across-.5f),s.elevation,s.z);
                        var a=V(from,i);var b=V(to,i);var c=V(from,i+1);var d=V(to,i+1);
                        Water(a,b,c);Water(c,b,d);
                    }
                }
                if(z<r.lip && next>r.lip){Strip(z,r.lip);Strip(r.lip,next);}
                else Strip(z,next);
            }
            bed=root.Draw("Gorge bed and portage",ground,true).GetComponent<Collider>();
            var channel=root.Draw("Swift water",surface,false);
            var skin=channel.GetComponent<MeshFilter>().sharedMesh;
            skin.SetUVs(0,uv);
            skin.SetColors(fields);
            channel.GetComponent<MeshRenderer>().sharedMaterial=root.Surface("NorthRiver");
            foreach(var rock in rocks)
            {
                var p=r.Point(rock.y,rock.x);
                var f=new Facets();
                forms.Tuft(f,p,new Vector3(.93f,.85f,.96f),Paint(0x695e51),9);
                var c=root.Draw("Granite",f,false).AddComponent<SphereCollider>();
                c.center=p;c.radius=.95f;
            }
            var log=new Craft();
            var tip=r.Point(-5,2.45f);
            log.Rod(tip,tip+right*3.7f+up*.35f,.18f,0x533925);
            log.Rod(tip+right,tip+right*.6f+up*.66f,.068f,0x533925);
            var trunk=root.Draw("Snag",log.f,false).AddComponent<CapsuleCollider>();
            trunk.direction=0;trunk.center=tip+right*1.85f+up*.16f;trunk.radius=.32f;trunk.height=4.2f;
            var banks=new Facets();
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<86;i++)
                {
                    float z=forms.R(first,last),x=r.originX+side*forms.R(10.7f,15);
                    var p=Floor(x,z);
                    float h=forms.R(4,11);
                    banks.Round(p-up*.4f,.15f,h,Paint(0x543e2b),.07f);
                    if(i%3==0)
                        forms.Tuft(banks,p+up*h*.85f,new Vector3(2,2.9f,2),Paint(i%2==0?0xd68d2c:0xb44920),8);
                    else for(int l=0;l<3;l++)
                        banks.Round(p+up*h*(.35f+.16f*l),1.65f-l*.26f,h*.53f,Paint(l==0?0x1f4035:0x345240));
                }
                for(int i=0;i<38;i++)
                {
                    float z=forms.R(first,last),x=r.originX+side*forms.R(10,13);
                    forms.Tuft(banks,Floor(x,z),new Vector3(1.5f,1,1.4f),Paint(0x63594b),7);
                }
                root.Box("Gorge edge",new Vector3(r.originX+side*10,0,0),new Vector3(.32f,22,100));
                root.Box("End bank",new Vector3(r.originX,0,side<0?first+.3f:last-.3f),new Vector3(32,22,.4f));
            }
            foreach(float z in new[]{r.launch,r.takeOut,r.putIn,r.finish})
            {
                var p=r.Bank(z)-right*.9f;p.y=r.Height(p.x,z);
                banks.Round(p,.093f,1.9f,Paint(0x58432c),.082f);
                banks.Round(p+up*1.43f,.105f,.31f,Paint(0xffac21),.105f);
                Limb(banks,p+up*1.5f,p+up*1.5f+right*.46f,.105f,.105f,Paint(0xfbd782),4);
            }
            root.Draw("Maples, cedar and blazes",banks,false);
            var lip=root.Child("Copper falls");
            lip.transform.position=r.Point(r.lip)+up*r.drop;
            falls=lip.AddComponent<Cascade>();
            falls.width=r.At(r.lip).width;falls.height=r.drop;falls.spray=r.effects;
            falls.roar=r.waterfall?r.waterfall:forest.Lapping;
            falls.volume=root.ambience*.52f;
            falls.Build();
            AudioSource Voice(float z,AudioClip clip,float pitch)
            {
                var go=root.Child("River sound");
                go.transform.position=r.Point(z);
                var a=go.AddComponent<AudioSource>();
                a.spatialBlend=1;a.minDistance=4;a.maxDistance=38;a.rolloffMode=AudioRolloffMode.Linear;
                a.pitch=pitch;a.volume=0;a.loop=true;a.clip=clip?clip:forest.Lapping;
                if(a.clip)a.Play();
                return a;
            }
            stream=Voice(-22,r.current,1.22f);rough=Voice(-10,r.rapids,.73f);
            impact=Voice(0,null,1);impact.Stop();impact.loop=false;impact.volume=.35f*root.ambience;
            Physics.SyncTransforms();
        }
    }
}
