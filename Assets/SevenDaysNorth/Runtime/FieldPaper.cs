using UnityEngine;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    // Pixel lettering keeps printed labels independent of dynamic fonts and font atlases.
    public sealed class FieldPaper
    {
        const string Alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.-' /,";
        static readonly string[] Glyphs={
            "7E0909097E","7F49494936","3E41414122","7F4141221C","7F49494941","7F09090901",
            "3E41495172","7F0808087F","00417F4100","2040413F01","7F08142241","7F40404040",
            "7F020C027F","7F0408107F","3E4141413E","7F09090906","3E4151215E","7F09192946",
            "4649494931","01017F0101","3F4040403F","1F2040201F","3F4038403F","6314081463",
            "0708700807","6151494543","3E5149453E","00427F4000","4261514946","2141454B31",
            "1814127F10","2745454539","3C4A494930","0171090503","3649494936","064949291E",
            "0060600000","0808080808","0000030000","0000000000","2010080402","0040200000"};
        const int Ink=0x243c35, Rust=0x9c4426, Paper=0xf1e6c8, Blue=0x619698;
        readonly Color32[] pixels;
        readonly int w,h;
        FieldPaper(int width,int height,int tint=Paper)
        {
            w=width; h=height;
            pixels=new Color32[w*h];
            var rng=new System.Random(581);
            for(int i=0;i<pixels.Length;i++) pixels[i]=ColorOf(tint-rng.Next(6)*0x010101);
        }

        static Color32 ColorOf(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        void Dot(int x,int y,int color)
        {
            if(x>=0 && x<w && y>=0 && y<h) pixels[y*w+x]=ColorOf(color);
        }
        void Box(int x,int y,int width,int height,int c)
        {
            for(int i=0;i<width;i++) for(int j=0;j<height;j++) Dot(x+i,y+j,c);
        }
        void Line(int x,int y,int a,int b,int c,int size=2)
        {
            int n=Max(1,Max(Abs(a-x),Abs(b-y)));
            for(int i=0;i<=n;i++) Box(x+(a-x)*i/n,y+(b-y)*i/n,size,size,c);
        }
        void Print(int x,int y,string text,int size=3,int color=Ink)
        {
            foreach(char letter in text.ToUpperInvariant())
            {
                int index=Alphabet.IndexOf(letter);
                if(index>=0)
                for(int col=0;col<5;col++)
                {
                    int bits=System.Convert.ToInt32(Glyphs[index].Substring(col*2,2),16);
                    for(int row=0;row<7;row++)
                        if((bits&(1<<row))!=0) Box(x+col*size,y+(6-row)*size,size,size,color);
                }
                x+=6*size;
            }
        }

        Texture2D Finish()
        {
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(pixels);
            tex.Apply(true,true);
            return tex;
        }

        // +Z is the top of the survey. A bearing increases clockwise from chosen north.
        public static FieldPaper WatchFace()=>new FieldPaper(160,88,0xc8d8b4);

        public void UpdateWatch(Texture2D texture,int minute,int day)
        {
            // Reuse the LCD buffer. At fast rest as many as 17 minutes pass per second.
            Box(8,12,144,67,0xc8d8b4);
            Print(18,61,"NORTH / D"+day,2);
            Print(8,12,$"{minute/60:00} {minute%60:00}",5);
            Box(77,21,5,5,Ink);
            Box(77,35,5,5,Ink);
            texture.SetPixels32(pixels);
            texture.Apply(false,false);
        }
        public static float Bearing(float yaw,float north) => Repeat(yaw-north,360);
        public static Vector2 MapPixel(Vector3 p) => new Vector2(300+6*p.x,336+6*p.z);
        public static readonly Vector3 Bend=Northwoods.Ground(Northwoods.Trail(-13)+1.18f,-13);
        public static readonly Vector3 Post=Northwoods.Ground(Northwoods.Trail(-34)+1.25f,-34);
        public static readonly Vector3 Lake=new Vector3(20,0,6);

        public static Texture2D Survey(TrekSettings cfg)
        {
            var sheet=new FieldPaper(832,672);
            sheet.Chart(cfg);
            return sheet.Finish();
        }

        void Chart(TrekSettings cfg)
        {
            // Three print pixels per half-metre cell. Interpolate the same triangle diagonal.
            var grid=new float[177,193];
            for(int x=0;x<=176;x++) for(int y=0;y<=192;y++)
                grid[x,y]=Northwoods.Ground(x*.5f-44,y*.5f-48).y;
            var previous=new int[528];
            for(int j=0;j<576;j++)
            {
                int left=0;
                float z=j/6f-48,trail=Northwoods.Trail(z),width=Northwoods.Width(z);
                for(int i=0;i<528;i++)
                {
                    int x=i/3,y=j/3;
                    float u=i%3/3f,v=j%3/3f,wx=i/6f-44;
                    float a=grid[x,y],b=grid[x+1,y+1];
                    float height=a+(b-a)*Min(u,v)+(u>v?grid[x+1,y]-a:grid[x,y+1]-a)*Abs(u-v);
                    int band=FloorToInt(height*2);
                    bool edge=(i>0 && band!=left)||(j>0 && band!=previous[i]);
                    int color=height<0?(edge?0x508688:Blue):edge?0x9f9165:0xe3dfba-band*0x020103;
                    if(Abs(wx-trail)<width*.85f) color=Rust;
                    else if(i%60==24 || j%60==48) color=height<0?0x659b9b:0xc4c59f;
                    Dot(i+36,j+48,color);
                    previous[i]=left=band;
                }
            }
            void Label(Vector3 pos,string title)
            {
                var p=MapPixel(pos);
                int x=(int)p.x,y=(int)p.y;
                Box(x-6,y-6,13,13,Ink);
                Box(x-3,y-3,7,7,Paper);
                string name=title??"";
                if(name.Length>15) name=name.Substring(0,15);
                int start=Min(551-name.Length*12,x+10);
                Box(start-3,y+6,6+name.Length*12,21,Paper);
                Print(start,y+10,name,2);
            }
            Label(Post,cfg.trailLabel);
            Label(Bend,cfg.bendLabel);
            Label(Lake,cfg.lakeLabel);
            Print(36,637,"NORTH TRAIL   /   UPPER PENINSULA",3);
            Print(36,18,"DAY 01     FIELD SURVEY",2,Rust);
            Box(581,48,2,576,0xbca781);
            Print(610,585,"SHEET 01",3,Rust);
            float t=cfg.northYaw*Deg2Rad;
            Vector2 n=new Vector2(Sin(t),Cos(t));
            for(int i=-44;i<=44;i++)
            {
                int half=(44-Abs(i))/4;
                for(int j=-half;j<=half;j++)
                    Box(700+RoundToInt(n.x*i+n.y*j),490+RoundToInt(n.y*i-n.x*j),2,2,i>0?Rust:Ink);
            }
            Print(693+(int)(n.x*62),480+(int)(n.y*62),"N",3,Rust);
            Box(608,371,30,6,Rust); Print(649,367,"TRAIL",2);
            Box(608,326,30,14,Blue); Print(649,326,"WATER",2);
            Box(608,288,30,3,0x9f9165); Print(649,283,"0.5 M LINE",2);
            Print(608,232,"10 M GRID",2);
            Box(611,125,120,6,Ink); Box(671,125,60,6,Rust);
            Print(608,100,"0    10   20 M",2);
            for(int i=0;i<3;i++) Box(204+i*208,0,2,h,0xd7c9a4);
        }

        public static Texture2D Dial()
        {
            var p=new FieldPaper(384,384,0xeae3c7);
            for(int i=0;i<72;i++)
            {
                float a=i*PI/36;
                int r=i%3==0?150:164;
                p.Line(192+(int)(Sin(a)*r),192+(int)(Cos(a)*r),
                    192+(int)(Sin(a)*173),192+(int)(Cos(a)*173),Ink,i%3==0?4:2);
            }
            p.Print(177,292,"N",6,Rust); p.Print(177,55,"S",6);
            p.Print(54,171,"W",6); p.Print(301,171,"E",6);
            return p.Finish();
        }

        public static Texture2D Notes(TrekState state,TrekSettings cfg)
        {
            var p=new FieldPaper(896,528);
            p.Box(443,0,9,528,0xd5c6a4);
            for(int i=0;i<11;i++) p.Box(26,54+i*34,387,1,0xbabfa7);
            p.Print(30,455,"DAY 0"+state.day+"   /   "+(state.page+1)+" OF 3",3,Rust);
            string[][] entries={
                new[]{"SHE LEFT A NOTE","IN MY COFFEE TIN.","","I FOUND IT AT THE","TRAILHEAD AFTER","SHE DROVE OFF.","","JUST TWO WORDS.","TAKE PICTURES."},
                new[]{"FIRST SOLO TRIP","IN A LONG TIME.","","I KEEP TURNING","TO POINT THINGS","OUT TO HER.","","A BIRCH WITH TWO","TRUNKS. A LOON."},
                new[]{"WE AGREED TO MEET","ON THE OTHER SIDE","OF THIS STRETCH.","","SHE HAS THE CAR.","I HAVE BOTH SETS","OF CAMP SPOONS.","","GOOD START."}
            };
            int y=403;
            foreach(var line in entries[state.page]) { p.Print(99,y,line); y-=34; }
            p.Print(486,455,"PLACES FOUND",3,Rust);
            string[] labels={cfg.trailLabel,cfg.bendLabel,cfg.lakeLabel};
            for(int i=0;i<3;i++)
            {
                bool known=(state.discoveries&(1<<i))!=0;
                string label=known?labels[i]??"":"- - -";
                p.Print(486,392-44*i,label.Length>20?label.Substring(0,20):label);
            }
            p.Print(486,203,"TODAY",3,Rust);
            p.Print(486,148,(state.discoveries&4)==0?"FIND THE LAKE.":"LAKE REACHED.");
            p.Print(486,106,"FOLLOW THE TRAIL.");
            p.Print(486,45,"TURN PAGE WITH USE",2,Rust);
            return p.Finish();
        }
    }
}
