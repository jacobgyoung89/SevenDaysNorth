using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    internal sealed class Woodland
    {
        readonly System.Random random = new System.Random(709);
        float Range(float a, float b) => Lerp(a,b,(float)random.NextDouble());
        static float Trail(float z) => 5 * Sin(z * .12f) + 2 * Sin(z * .23f);
        static float Shore(float x, float z) => Sqrt(Pow((x-20)/12,2) + Pow((z-6)/17,2));
        static Vector3 Point(float x, float z)
        {
            float hills = 1.7f + 1.1f * Sin(x*.13f + z*.06f) + .8f * Cos(z*.15f);
            float r = Shore(x,z);
            float h = Lerp(Min((r-1)*4,2), hills, SmoothStep(0,1,(r-1)/.6f));
            return new Vector3(x,h,z);
        }
        static Vector3 Path(float z) => Point(Trail(z), z);
        public static Vector3 Spawn => Path(-36) + Vector3.up * .12f;
        public static Quaternion Heading => Quaternion.Euler(0, Atan2(Trail(-32)-Trail(-36),4)*Rad2Deg,0);

        // Warp a regular grid so the two central columns form a continuous dirt path.
        static Vector3 Grid(int i,int z)
        {
            return Point(i + Trail(z) * Clamp01((44-Abs(i))/40f),z);
        }

        public void Build(Trailhead world)
        {
            var land = new Facets();
            for (int z=-48; z<48; z++)
            for (int i=-44; i<44; i++)
            {
                Vector3 a=Grid(i,z), b=Grid(i,z+1), c=Grid(i+1,z), d=Grid(i+1,z+1);
                Color tint = i == -1 || i == 0 ? new Color(.73f,.52f,.32f) :
                    Shore(a.x,z)<1.1f ? new Color(.65f,.59f,.42f) :
                    Color.Lerp(new Color(.32f,.41f,.23f),new Color(.64f,.56f,.27f),
                        PerlinNoise(a.x*.09f+9,z*.09f+9));
                land.Triangle(a,b,c,tint * Range(.93f,1.04f));
                land.Triangle(c,b,d,tint * Range(.93f,1.04f));
            }
            var bed = world.Draw("North trail",land,true).GetComponent<MeshCollider>();
            var lake = new Facets();
            for(int z=-13;z<25;z++)
            for(int x=7;x<33;x++)
            {
                Vector3 a=new Vector3(x,0,z), b=a+Vector3.forward, c=a+Vector3.right;
                Color blue = Color.Lerp(new Color(.16f,.43f,.49f),new Color(.47f,.69f,.66f),
                    Clamp01(Shore(x,z)*1.6f-.65f));
                lake.Triangle(a,b,c,blue*Range(.97f,1.04f));
                lake.Triangle(c,b,b+Vector3.right,blue*Range(.97f,1.04f));
            }
            world.Draw("Shallows", lake, false).AddComponent<WaterBody>().bed = bed;
            for(int x=-44;x<44;x+=22)
            for(int z=-48;z<48;z+=24)
                Grove(world,x,z);

            for(int side=-1;side<=1;side+=2)
            {
                world.Box("Limit",new Vector3(side*43,3,0),new Vector3(1,18,96));
                world.Box("Limit",new Vector3(0,3,side*47),new Vector3(88,18,1));
            }
            Vector3 post = Point(Trail(-34)+1.25f,-34);
            var marker = new Facets();
            marker.Round(post-Vector3.up*.2f,.13f,1.9f,new Color(.37f,.22f,.12f),.13f,6);
            marker.Round(post+Vector3.up*1.32f,.14f,.22f,new Color(.99f,.82f,.36f),.14f,6);
            world.Draw("Blaze",marker,false);
            world.Box("Read marker",post+Vector3.up*.8f,new Vector3(.38f,1.8f,.38f)).AddComponent<TrailSign>();
        }

        void Grove(Trailhead world,int x,int z)
        {
            var plants = new Facets();
            for(int i=0;i<210;i++)
            {
                Vector3 p=Point(Range(x,x+22),Range(z,z+24));
                float distance=Abs(p.x-Trail(p.z));
                if (Shore(p.x,p.z)<1.05f || distance<1.4f) continue;
                if(i<31 && distance>2.6f)
                {
                    float h=Range(5,11);
                    Tree(plants,p,h,random.Next(3));
                    world.Box("Trunk",p+Vector3.up*2,new Vector3(.34f,5,.34f));
                }
                else if(i<43 && distance>2)
                {
                    float r=Range(.3f,1);
                    plants.Round(p-Vector3.up*.25f,r,r,new Color(.45f,.42f,.39f),r*.56f,6);
                    world.Box("Stone",p+Vector3.up*(r*.5f-.25f),new Vector3(r*1.3f,r,r*1.3f));
                }
                else
                {
                    for(int j=0;j<3;j++)
                        plants.Round(p+new Vector3(Range(-.18f,.18f),-.08f,Range(-.12f,.12f)),
                            .09f,Range(.2f,.55f),new Color(.56f,.58f,.21f)*Range(.7f,1.3f),0,3);
                }
            }
            world.Draw("Grove",plants,false);
        }

        void Tree(Facets mesh,Vector3 p,float h,int kind)
        {
            Color bark=kind==1 ? new Color(.92f,.88f,.76f) : new Color(.31f,.2f,.15f);
            mesh.Round(p-Vector3.up*.35f,.19f,h*.74f,bark,.09f,6);
            if(kind==0)
            {
                for(int j=0;j<3;j++)
                    mesh.Round(p+Vector3.up*h*(.21f+j*.18f),h*(.21f-j*.035f),h*.45f,
                        new Color(.13f,.34f,.26f)*(.85f+j*.14f));
                return;
            }
            Color leaf = kind==1 ? new Color(.96f,.74f,.19f) :
                Color.Lerp(new Color(.72f,.19f,.08f),new Color(1,.54f,.12f),Range(0,1));
            for(int j=0;j<4;j++)
            {
                float radius=h*(kind==1?.115f:.16f);
                Vector3 basePoint=p+new Vector3(Cos(j*2.1f),0,Sin(j*2.1f))*(j==3?0:radius*.78f)
                    +Vector3.up*h*(j==3?.6f:Range(.35f,.51f));
                mesh.Round(basePoint,radius*.48f,h*.18f,leaf*.86f,radius);
                mesh.Round(basePoint+Vector3.up*h*.18f,radius,h*.23f,leaf*Range(.92f,1.12f),radius*.32f);
            }
        }
    }
}
