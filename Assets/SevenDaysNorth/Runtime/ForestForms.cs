using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    internal enum Species { WhitePine, Cedar, Spruce, Birch, Maple, Aspen, Snag, RedPine, Hemlock }

    // Local-space prototypes. Each crown has its own seed, independent of placement.
    internal sealed class ForestForms
    {
        readonly System.Random rng;
        public ForestForms(int seed) => rng = new System.Random(seed);
        public float R(float a=0,float b=1) => Mathf.Lerp(a,b,(float)rng.NextDouble());
        public static Vector3 Radial(float angle) => new Vector3(Cos(angle),0,Sin(angle));
        public static Color Paint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        public static void Limb(Facets f, Vector3 a, Vector3 b, float r, float tip, Color color, int sides=5)
        {
            Vector3 axis=(b-a).normalized;
            Vector3 x=Cross(axis,Abs(axis.y)>.9f ? right : up).normalized;
            Vector3 z=Cross(x,axis);
            Vector3 prev=x;
            for(int i=1;i<=sides;i++)
            {
                float t=i*PI*2/sides;
                Vector3 next=x*Cos(t)+z*Sin(t);
                f.Triangle(a+prev*r,b+prev*tip,a+next*r,color);
                if(tip>0) f.Triangle(a+next*r,b+prev*tip,b+next*tip,color);
                prev=next;
            }
        }

        // Offset rings make broken edges and asymmetric ridgelines.
        public void Tuft(Facets f,Vector3 center,Vector3 size,Color c,int n=7)
        {
            Vector3 top=center+Scale(new Vector3(R(-.35f,.35f),1,R(-.3f,.3f)),size);
            Vector3 bottom=center-up*size.y*.72f;
            float start=R(0,6);
            Vector3 Edge(int i) => center+Scale(Radial(start+i*2*PI/n)*R(.72f,1.23f)+up*R(-.35f,.28f),size);
            Vector3 first=Edge(0), prev=first;
            for(int i=1;i<=n;i++)
            {
                var next=i==n?first:Edge(i);
                f.Triangle(prev,top,next,c*R(.88f,1.09f));
                f.Triangle(prev,next,bottom,c*.79f);
                prev=next;
            }
        }

        // Two staggered rings break up the top and underside of broadleaf clusters.
        public void Crown(Facets f,Vector3 center,Vector3 size,Color c,int sides=7)
        {
            float angle=R(0,6);
            Vector3 a=center+up*size.y*.88f,b=center-up*size.y*.77f;
            Vector3 Ring(int j,float layer) => center+Scale(size,
                Radial(angle+(j+layer*.53f)*PI*2/sides)*R(.68f,1.16f)+up*(layer+R(-.26f,.22f)));
            Vector3 u=Ring(0,.38f),v=Ring(0,-.31f),firstU=u,firstV=v;
            for(int j=1;j<=sides;j++)
            {
                var nextU=j==sides?firstU:Ring(j,.38f);
                var nextV=j==sides?firstV:Ring(j,-.31f);
                f.Triangle(u,a,nextU,c*R(.95f,1.15f));
                f.Triangle(v,u,nextU,c);
                f.Triangle(v,nextU,nextV,c*R(.81f,1.06f));
                f.Triangle(v,nextV,b,c*.72f);
                u=nextU;
                v=nextV;
            }
        }

        static readonly int[] Bark={0x604739,0x735543,0x514135,0xe2dbc8,0x534439,0xbab9a1,0x756456};
        static readonly int[] Greens={0x385946,0x4c6441,0x294e43,0x83954c,0x748338,0x899548,0};
        static readonly int[] Autumn={0x597854,0x657944,0x42645a,0xd1ac52,0xc65e32,0xd4b550,0};

        public Mesh Tree(Species species,int variant,bool far,bool compact=false,ValleyBlockout.AutumnPalette palette=null)
        {
            var f=new Facets();
            bool red=species==Species.RedPine, hemlock=species==Species.Hemlock;
            int k=red?0:hemlock?2:(int)species;
            bool evergreen=k<3, dead=k==6;
            float h=new float[]{14,8,11,10,10,12,7}[k]*R(.93f,1.07f);
            float radius=k==4?.26f:k==3||k==5?.13f:.19f;
            Color bark=Paint(red?0x975739:hemlock?0x45392e:Bark[k]);
            Color leaf=Color.Lerp(Paint(Greens[k]),Paint(Autumn[k]),variant==0?.12f:variant==1?.61f:.94f);
            if(hemlock)leaf=Paint(0x395e45);
            if(red)leaf=Paint(0x547039);
            bool study=palette!=null;
            if(study && !dead)
            {
                Color target=evergreen?palette.cedar:k==4?palette.maple:palette.birch;
                leaf=Color.Lerp(leaf,target,evergreen?(k==2?.64f:.45f):variant==2?.82f:k==4?.23f:.53f);
            }
            Vector3 lean=Radial(R(0,6))*R(.12f,.94f);
            Vector3 Stem(float t) => up*h*t+lean*t*t+right*(.09f*Sin(t*8));
            if(study)lean*=1.37f;
            int segments=far?2:7;
            for(int i=0;i<segments;i++)
            {
                float a=(float)i/segments,b=(float)(i+1)/segments;
                Limb(f,Stem(a)-(i==0?up*.32f:zero),Stem(b),radius*(1.04f-a),radius*(1.04f-b),
                    i==0 && k==3?Paint(0x89796a):bark,far?4:7);
            }
            if (!far)
            {
                for(int j=0;j<5;j++)
                    Limb(f,Stem(.045f),Radial(j*2.4f)*R(.5f,1.18f)-up*.14f,radius*.65f,.019f,Paint(0x564530));
                if(k==3 || k==5)
                for(int j=0;j<(k==3?39:12);j++)
                {
                    float t=R(.13f,.67f);
                    Vector3 dir=Radial(R(0,6.28f)),p=Stem(t)+dir*radius*(1.09f-t);
                    Vector3 v=Cross(dir,up)*R(.025f,.092f);
                    Limb(f,p-v,p+v,R(.009f,.034f),.005f,Paint(0x554a41),3);
                }
            }
            float baseT=new float[]{.43f,.11f,.14f,.39f,.31f,.48f,.22f}[k];
            float spread=new float[]{2.6f,1.48f,1.92f,1.85f,2.85f,1.55f,1.3f}[k];
            if(red){baseT=.61f;spread=2.11f;}
            if(hemlock){baseT=.22f;spread=2.78f;}
            int count=dead?8:evergreen?(far?34:47):(far?14:16);
            if(compact && far && !dead)count=evergreen?24:10;
            if(study && !dead && evergreen)count=far?20:36;
            for(int j=0;j<count;j++)
            {
                float a=(j+R(0,.45f))/count,t=Mathf.Lerp(baseT,.98f,a);
                Vector3 d=Radial(j*2.39996f+R(-.35f,.35f)),start=Stem(t);
                float width=spread*R(.76f,1.16f)*(evergreen?Pow(1-a,k==0?.42f:.72f):Sqrt(1-a*a));
                Vector3 elbow=start+d*width*.45f+up*(evergreen?-.17f:.56f);
                Vector3 end=start+d*width+up*(dead?.45f:hemlock?-.73f:k==2?-.44f:k==1?.88f:evergreen?.21f:1.35f);
                if(study)
                {
                    end+=Cross(d,up)*R(-.38f,.38f)+up*R(-.47f,.49f);
                    if(dead && j%2==0)Limb(f,elbow,elbow+up*R(.28f,.94f)-Cross(d,up)*.42f,.048f,.012f,bark,4);
                }
                if(!far || dead)
                {
                    Limb(f,start,elbow,.079f*(1-.6f*a),.04f,bark,4);
                    Limb(f,elbow,end,.041f,.008f,bark,4);
                }
                if(dead) continue;
                Color c=leaf*R(.83f,1.12f)*(.89f+.19f*a);
                if(evergreen)
                {
                    // A raised spine and torn edges give the bough a feathery silhouette.
                    Vector3 side=Cross(d,up);
                    float lift=hemlock?.35f:k==1?1.23f:k==2?.76f:.47f;
                    float fan=width*.39f+.16f;
                    Vector3 spine=start+up*lift;
                    Vector3 tip=end+d*.18f;
                    if(study)
                    {
                        // Fold a continuous drooping fan around a crooked rib, with rising tips.
                        int steps=far?2:5;
                        Vector3 mid=spine, left=start-up*.16f,rightEdge=left;
                        for(int l=1;l<=steps;l++)
                        {
                            float u=(float)l/steps;
                            var rib=Vector3.Lerp(spine,tip,u)-up*(Sin(u*PI)*lift*.68f);
                            float span=fan*(1.36f-.98f*u);
                            var fringe=rib-up*R(.25f,.64f)+d*R(.12f,.45f);
                            var a1=fringe-side*span*R(.65f,1.3f);
                            var b1=fringe+side*span*R(.72f,1.42f);
                            f.Triangle(mid,left,a1,c*.8f);f.Triangle(mid,a1,rib,c);
                            f.Triangle(mid,rib,b1,c*1.09f);f.Triangle(mid,b1,rightEdge,c*.77f);
                            if(!far)
                            {
                                f.Triangle(left,a1,a1+d*.43f-side*.16f,c*1.14f);
                                f.Triangle(rightEdge,b1,b1+d*.34f+side*.18f,c*.94f);
                            }
                            left=a1;rightEdge=b1;mid=rib;
                        }
                        continue;
                    }
                    int pairs=far?(compact?1:2):5;
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        Vector3 previous=start-up*.2f;
                        for(int l=0;l<pairs;l++)
                        {
                            float v=(l+.5f)/pairs;
                            Vector3 outer=Vector3.Lerp(start,tip,v)+side*sign*fan*R(.68f,1.17f)*(1-v*.6f)
                                -up*R(.12f,.48f);
                            Vector3 inner=Vector3.Lerp(spine,tip,v);
                            f.Triangle(spine,previous,outer,c*R(.84f,1.04f));
                            f.Triangle(inner,outer,tip,c);
                            if(!far)
                            {
                                var tuft=outer+d*R(.15f,.42f)+side*sign*.18f;
                                f.Triangle(inner,outer,tuft-up*.14f,c*1.12f);
                                f.Triangle(outer,tuft,tuft+up*R(.13f,.36f),c*.94f);
                            }
                            previous=outer;
                        }
                        f.Triangle(spine,previous,tip,c*.92f);
                    }
                }
                else if(far)
                {
                    var middle=Vector3.Lerp(start,end,.67f);
                    if(study)
                    {
                        float w=k==4?1.54f:1.25f;
                        Crown(f,middle,new Vector3(w,1.46f,w),c,5);
                        Tuft(f,end,new Vector3(w*.76f,1.12f,w*.71f),c*1.1f,6);
                        Tuft(f,end+d*.47f+up*.64f,new Vector3(.68f,.75f,.72f),c*1.13f,4);
                        continue;
                    }
                    Crown(f,middle,new Vector3(1.38f,1.72f,1.38f),c,compact?5:6);
                    if(compact)
                    {
                        Tuft(f,end,new Vector3(1.2f,1.38f,1.2f),c*1.06f,5);
                        continue;
                    }
                    Crown(f,end,new Vector3(.94f,1.02f,.94f),c*1.05f,5);
                    var fringe=Cross(d,up)*.73f;
                    for(int l=0;l<4;l++)
                    {
                        var v=end+Radial(l*1.57f)*.88f;
                        f.Triangle(v-fringe*.45f,v+up*.61f,v+fringe*.5f,c*1.19f);
                    }
                }
                else
                {
                    var fork=elbow+Cross(d,up)*.66f+up*1.23f;
                    Limb(f,elbow,fork,.041f,.01f,bark,4);
                    float w=k==4?1.23f:.87f;
                    if(study)w*=R(.76f,1.27f);
                    Crown(f,fork,new Vector3(w,1.42f,w),c);
                    Crown(f,end,new Vector3(w,1.15f,w),c);
                    for(int l=0;l<(study?14:24);l++)
                    {
                        Vector3 edge=end+Radial(l*2.4f)*w*R(.76f,1.21f)+up*R(-.77f,.74f);
                        Vector3 twig=Radial(l)*R(.14f,.31f);
                        f.Triangle(edge-twig,edge+up*.28f,edge+twig,c*R(.88f,1.25f));
                        f.Triangle(edge-twig,edge+twig,edge-up*.21f,c*.82f);
                    }
                    for(int l=0;l<5;l++)
                        Tuft(f,end+Radial(l*2.4f)*w*.87f+up*R(-.55f,.52f),new Vector3(.49f,.53f,.49f),c*R(.87f,1.14f),5);
                }
            }
            var mesh=f.Finish(species+(far?" distant":" crown"));
            if(study && !evergreen && !dead)
            {
                // Bias broadleaf lighting toward the crown envelope, retaining small planar accents.
                var vertices=mesh.vertices;
                var normals=mesh.normals;
                var colors=mesh.colors32;
                for(int i=0;i<vertices.Length;i++)
                {
                    var p=vertices[i];
                    if(p.y<h*baseT || colors[i].b>colors[i].g*.71f)continue;
                    var envelope=p-Stem(Clamp01(p.y/h));
                    envelope.y=(p.y/h-.67f)*spread*2.7f;
                    normals[i]=(normals[i]*.46f+envelope.normalized*.54f).normalized;
                }
                mesh.normals=normals;
            }
            return mesh;
        }
    }
}
