using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        [System.Serializable] public struct Habitat
        {
            public string name;
            public Vector2 center;
            public float radius, density, stature;
            public Habitat(string label,float x,float z,float width,float cover,float scale)
            {
                name=label;center=new Vector2(x,z);radius=width;density=cover;stature=scale;
            }
            public float Influence(float x,float z)
            {
                float u=x-center.x,v=z-center.y;
                return SmoothStep(0,1,1-(u*u+v*v)/(radius*radius));
            }
        }
        public Habitat oldGrowth=new("Hemlock hollow",-370,-277,256,1.19f,1.33f);
        public Habitat meadow=new("Evening birches",-68,859,225,.73f,.92f);
        public Habitat marsh=new("Tamarack marsh",570,418,106,.64f,.72f);
        float lotHeight;
        const float DeckHeight=.87f;
        void PrepareWorld()
        {
            lotHeight=BaseHeight(-636,-910);

        }
        float BaseHeight(float x,float z)=>TerrainY(x,z,Survey.Channel(z),false);
        static float Radius(float x,float z,float cx,float cz,float w,float h)
        {
            float u=(x-cx)/w,v=(z-cz)/h;
            return Sqrt(u*u+v*v);
        }
        float IslandMargin(float x,float z)
        {
            float margin=-100;
            foreach(var i in Survey.islands)
            {
                if(Abs(z-i.z)>i.length+4)continue;
                float d=Radius(x,z,i.x,i.z,i.r,i.length);
                margin=Max(margin,(1-d)*i.r+.72f*Sin(.65f*x+.41f*z));
            }
            return margin;
        }
        float ShapeWorld(float x,float z,float y,float bank)
        {
            if(BasinWeight(x,z)>0)return y;
            float island=IslandMargin(x,z);
            if(island>-6)y=Max(y,Level(z)+Clamp(.31f*island,-3,.73f));
            if(bank>12)
            {
                float scale=SmoothStep(0,1,(bank-12)/40);
                float bluff=Radius(x,z,630,52,100,84);
                y+=scale*(17*SmoothStep(1,0,bluff)-3.4f*marsh.Influence(x,z));
                float pocket=Radius(x,z,-380,-136,70,48);
                y-=4*SmoothStep(1,0,pocket);
            }
            float lot=Radius(x,z,-636,-910,48,28);
            y=Lerp(lotHeight,y,SmoothStep(0,1,(lot-.76f)/.95f));
            if(x>0 && z>=-550 && z< -245)y=GradeMill(x,z,y,bank);
            // Low landing aprons meet each flat timber deck, including the lower terrace.
            foreach(var i in Survey.islands)
            {
                if(Abs(z-i.z)>9)continue;
                var c=Survey.Channel(i.z);
                float dx=Abs(x-c.x)-c.y;
                float d=Max(Abs(z-i.z)-3,Abs(dx-7)-3);
                y=Lerp(Level(i.z)+DeckHeight-.14f,y,SmoothStep(0,1,d/6));
            }
            return y;
        }
        bool OnDeck(Vector3 p)
        {
            foreach(var i in Survey.islands)
            {
                if(Abs(p.z-i.z)>1.48f)continue;
                var c=Survey.Channel(i.z);
                if(Abs(p.x-c.x)<=c.y+7)return true;
            }
            return false;
        }
        public Vector3 Footing(Vector3 p)
        {
            p=Ground(p);
            if(MillDeck(p))p.y=Max(p.y,22);
            if(OnDeck(p))p.y=Max(p.y,Level(p.z)+DeckHeight);
            return p;
        }
        float Shore(Vector3 p)
        {
            var c=Survey.Channel(p.z);
            float bank=Max(Abs(p.x-c.x)-c.y,IslandMargin(p.x,p.z));
            if(p.x>=-104 && p.x<=268)
                bank=Min(bank,Abs(p.z-240)-8-6*Exp(-Pow((p.x+34)/25,2)));
            return Min(bank,SpringMargin(p.x,p.z));
        }
        static float SpringMargin(float x,float z)
        {
            if(x< -393 || x> -331)return 100;
            return Abs(z+132+(x+393)*.32f-Sin(x*.21f)*2)-1.35f;
        }
    }
}
