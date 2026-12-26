using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        Texture2D chart;
        bool showPosts=false,showMap;
        GUIStyle lettering;
        readonly Rect[] labels=new Rect[12];

        void BuildMap()
        {
            // One texel per survey sample. Bake the contours and route lines only on rebuild.
            chart=new Texture2D(Cells+1,Cells+1,TextureFormat.RGBA32,false){name="Trail survey"};
            owned.Add(chart);
            var pixels=new Color32[(Cells+1)*(Cells+1)];
            for(int z=0;z<=Cells;z++)
            {
                var channel=Survey.Channel(z*Step-Edge);
                for(int x=0;x<=Cells;x++)
                {
                    float h=heights[x,z];
                    Color tint=Color.Lerp(Paint(0x597663),Paint(0x233e37),InverseLerp(10,68,h));
                    if(h%5<.28f)tint*=1.14f;
                    if(Abs(x*Step-Edge-channel.x)<channel.y && IslandMargin(x*Step-Edge,z*Step-Edge)<=0)tint=Paint(0x70cdd6);
                    pixels[z*(Cells+1)+x]=tint;
                }
            }
            chart.SetPixels32(pixels);
            void Line(Vector3 a,Vector3 b,Color color)
            {
                int count=CeilToInt(Vector3.Distance(a,b)/2);
                for(int i=0;i<=count;i++)
                {
                    var p=Vector3.Lerp(a,b,i/(float)count);
                    int x=RoundToInt((p.x+Edge)/Step),z=RoundToInt((p.z+Edge)/Step);
                    chart.SetPixel(x,z,color);
                    chart.SetPixel(x+1,z,color);
                    chart.SetPixel(x,z+1,color);
                }
            }
            Line(new Vector3(-104,0,240),new Vector3(268,0,240),Paint(0x70cdd6));
            foreach(var path in Survey.paths)
                for(int i=1;i<path.points.Length;i++)
                    Line(path.points[i-1].Flat,path.points[i].Flat,Paint(path==Survey.paths[0] || path.name=="West river trail"?0xffb046:path.name=="Mill passage"?0xf69a66:0xf4eed2));
            Line(new Vector3(-393,0,-132),new Vector3(-331,0,-152),Paint(0x70cdd6));
            foreach(var site in Survey.sites)
                if(site.id.StartsWith("bridge."))
                    for(int side=-1;side<=1;side+=2)
                        Line(site.Flat+Vector3.left*37+Vector3.forward*side*8,site.Flat+Vector3.right*37+Vector3.forward*side*8,Paint(0xf4eed2));
            chart.Apply(false,true);
        }

        static void Box(Rect rect,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Text(Rect r,string text,int size,Color ink,TextAnchor anchor=TextAnchor.MiddleLeft)
        {
            lettering.fontSize=size;
            lettering.alignment=anchor;
            lettering.normal.textColor=ink;
            GUI.Label(r,text,lettering);
        }

        void OnGUI()
        {
            if(!Walker || !chart || Event.current.type!=EventType.Repaint)return;
            lettering??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,padding=new RectOffset()};
            var ink=Paint(0x19332e);
            var cream=Paint(0xfff4d6);
            var gold=Paint(0xffba55);
            var player=Walker.transform.position;
            if(!showMap)
            {
                MillPrompt();
                if(showPosts)
                {
                    Box(new Rect(14,14,299,32),ink);
                    Text(new Rect(26,15,283,30),"B1    M  Map     1–8  Visit     F2  Stakes",13,cream);
                    int count=0;
                    foreach(var site in Survey.sites)
                    {
                        float distance=Vector2.Distance(new Vector2(player.x,player.z),new Vector2(site.x,site.z));
                        if(distance<5 || distance>(site.region==0?85:235))continue;
                        var world=Footing(site.Flat+Vector3.right*1.9f);
                        var v=lens.WorldToScreenPoint(world+Vector3.up*(site.region==0?4:7));
                        if(v.z<1 || v.x<8 || v.x>Screen.width-8 || v.y<0 || v.y>Screen.height-56)continue;
                        var r=new Rect(Clamp(v.x-93,5,Screen.width-191),Screen.height-v.y,186,24);
                        for(int i=0;i<count;i++)if(labels[i].Overlaps(r))r.y=labels[i].yMax+2;
                        if(r.Overlaps(new Rect(Screen.width*.5f-12,Screen.height*.5f-12,24,24)))
                            r.y=Screen.height*.5f+19;
                        if(r.yMax>Screen.height || count==labels.Length)continue;
                        labels[count++]=r;
                        Box(r,ink);
                        Text(r,site.label+"  ·  "+RoundToInt(distance)+" m",13,site.region==0?cream:gold,TextAnchor.MiddleCenter);
                    }
                }
                Box(new Rect(Screen.width*.5f-3,Screen.height*.5f-3,6,6),ink);
                Box(new Rect(Screen.width*.5f-2,Screen.height*.5f-2,4,4),Color.white);
                return;
            }

            var before=GUI.matrix;
            float scale=Min(Screen.width/944f,Screen.height/632f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-904*scale)/2,(Screen.height-592*scale)/2,0),
                Quaternion.identity,Vector3.one*scale);
            Box(new Rect(0,0,904,592),ink);
            GUI.DrawTexture(new Rect(16,16,560,560),chart);
            Vector2 Pin(Vector3 p)=>new Vector2(296+p.x*.28f,296-p.z*.28f);
            foreach(var s in Survey.sites)
            {
                var v=Pin(s.Flat);
                if(s.region==0)
                {
                    int key=s.id.StartsWith("dock.")?0x4feafa:s.id.StartsWith("tent.")?0xa2dd76:
                        s.id.StartsWith("east.")?0xf59375:s.id.StartsWith("isle.")?0x266c39:0;
                    float w=key==0?3:8;
                    Box(new Rect(v.x-w*.5f,v.y-w*.5f,w,w),key==0?cream:Paint(key));
                    continue;
                }
                var r=new Rect(v.x-11,v.y-11,22,22);
                Box(r,gold);
                Text(r,s.region.ToString(),16,ink,TextAnchor.MiddleCenter);
            }
            string[] legend={"Access","Camp","East","Island"};
            int[] colors={0x4feafa,0xa2dd76,0xf59375,0x266c39};
            for(int j=0;j<4;j++)
            {
                Box(new Rect(605+j*72,145,9,9),Paint(colors[j]));
                Text(new Rect(618+j*72,138,60,22),legend[j],13,cream);
            }
            var here=Pin(player);
            // A bearing line rather than an objective pointer.
            for(int i=11;i<28;i++)
                Box(new Rect(here.x+Walker.transform.forward.x*i,here.y-Walker.transform.forward.z*i,2,2),Color.white);
            for(int i=0;i<36;i++)
                Box(new Rect(here.x+14*Cos(i*PI/18)-2,here.y+14*Sin(i*PI/18)-2,4,4),Paint(0xff664b));
            Text(new Rect(605,27,280,27),"DAY ONE    /    SURVEY C.2",15,gold);
            Text(new Rect(605,59,289,40),"Tahquamenon Falls",26,cream);
            Text(new Rect(605,105,285,27),"North up    ·    2 km × 2 km",16,cream);
            for(int i=1;i<=8;i++)
                Text(new Rect(605,137+34*i,285,28),i+"    "+Survey.Region(i).label,18,cream);
            Text(new Rect(605,454,285,24),"Amber trail  /  Copper mill route",15,gold);
            Text(new Rect(605,488,285,24),$"X {player.x:F0}    Z {player.z:F0}    Elev. {player.y:F0} m",15,cream);
            Text(new Rect(605,536,283,25),"1–8    Visit region      M    Close",16,cream);
            Box(new Rect(38,551,70,3),cream);
            Text(new Rect(38,526,98,23),"250 m",14,cream);
            GUI.matrix=before;
        }
    }
}
