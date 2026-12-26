using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        public AudioClip forgottenFallsLoop;

        void RiverReaches()
        {
            Material calm=Surface("Tannin");
            calm.SetTexture("_Grain",grain);
            calm.SetFloat("_Calm",.58f);
            Material plunge=Surface("Tannin");
            plunge.SetTexture("_Grain",grain);
            plunge.SetFloat("_Calm",.22f);
            for(int z=-1000;z< -788;z+=112)Reach(z,Min(z+112,-788),0,calm);
            for(int z=-556;z<620;z+=112)Reach(z,Min(z+112,620),0,calm);
            Reach(620,720,0,plunge);
            for(int z=720;z<1000;z+=112)Reach(z,Min(z+112,1000),0,calm);
            Reach(-104,18,1,plunge);
            Reach(18,144,1,calm);
            Reach(144,268,1,calm);
            Reach(-393,-331,2,calm);
            Spray(new Vector3(-62,18.32f,240),14,90);
            Spray(new Vector3(241,14.32f,656),66,0);
            Spray(new Vector3(235,10.32f,696),71,0);
            if(forgottenFallsLoop)
            {
                var go=new GameObject("Ravine water");
                go.transform.SetParent(generated.transform,false);
                go.transform.position=new Vector3(-64,21,240);
                var source=go.AddComponent<AudioSource>();
                source.clip=forgottenFallsLoop;source.loop=true;source.spatialBlend=1;
                source.minDistance=9;source.maxDistance=106;
                source.rolloffMode=AudioRolloffMode.Linear;source.volume=.46f;source.Play();
            }
        }

        // mode 0 follows the north-flowing river, 1 the eastward tributary, 2 the spring.
        void Reach(int start,int end,int mode,Material mat)
        {
            bool creek=mode==1,spring=mode==2;
            bool falls=creek?start==-104:start==620;
            int n=spring?6:falls?64:32;
            int rows=(end-start)*(falls?3:1);
            var verts=new List<Vector3>();
            var field=new List<Color>();
            var uv=new List<Vector2>();
            var faces=new List<int>();
            for(int row=0;row<=rows;row++)
            {
                float station=Lerp(start,end,(float)row/rows);
                var c=Survey.Channel(station);
                float mid=spring?-132-(station+393)*.32f+Sin(station*.21f)*2:creek?240:c.x;
                float width=spring?1.35f:creek?9.2f+6*Exp(-Pow((station+34)/25,2)):c.y+2;
                float crest=creek?-72:station<670?648:688;
                float head=creek?27:station<670?18:14;
                float drop=creek?9:4;
                for(int j=0;j<=n;j++)
                {
                    int k=verts.Count;
                    float lateral=mid+width*(2f*j/n-1);
                    float delta=station-crest;
                    float a=falls?Clamp01(delta/(creek?8:7)):0;
                    float wave=(.53f*Sin(lateral*1.54f)+.75f*Cos(lateral*.43f))*SmoothStep(1,0,Abs(delta)/14);
                    float u=station+(falls?wave:0);
                    float y=falls?head-drop*a*a:creek?CreekLevel(u):Level(u);
                    var p=mode==0?new Vector3(lateral,y+.03f,u):new Vector3(u,y+.03f,lateral);
                    float bed=Ground(p).y;
                    if(spring)p.y=bed+.046f;
                    float curtain=falls?SmoothStep(0,1,(delta+1)/2)*SmoothStep(1,0,(delta-6)/3):0;
                    float boil=falls?Clamp01(Abs(delta-8)/10):1;
                    verts.Add(p);
                    field.Add(new Color(curtain,a*a,spring?.32f:Clamp01((p.y-bed)/3),boil));
                    uv.Add(new Vector2(lateral,station+a*drop));
                    if(row==0 || j==0)continue;
                    faces.Add(k-n-2);faces.Add(k-1);faces.Add(k);
                    faces.Add(k-n-2);faces.Add(k);faces.Add(k-n-1);
                }
            }
            var mesh=new Mesh{name="Channel "+start};
            mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetColors(field);mesh.SetTriangles(faces,0);
            Draw(mesh.name,mesh,mat);
        }
    }
}
