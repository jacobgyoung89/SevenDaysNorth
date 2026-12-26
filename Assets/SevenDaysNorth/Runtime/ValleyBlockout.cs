using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    [Serializable] public class ValleySurvey
    {
        [Serializable] public class Point
        {
            public float x,z;
            public Vector3 Flat=>new Vector3(x,0,z);
        }
        [Serializable] public class Bend:Point { public float r; }
        [Serializable] public class Path { public string name; public Point[] points; }
        [Serializable] public class Site:Point { public string id,label; public int region; }
        [Serializable] public class Island:Point { public float r,length; }
        public Island[] islands;
        public Bend[] river;
        public Path[] paths;
        public Site[] sites;
        public Site Find(string id)=>Array.Find(sites,s=>s.id==id);
        public Site Region(int n)=>Array.Find(sites,s=>s.region==n);
        public Vector2 Channel(float z)
        {
            int i=1;
            while(i<river.Length-1 && z>river[i].z)i++;
            var a=river[i-1];var b=river[i];
            float t=SmoothStep(0,1,InverseLerp(a.z,b.z,z));
            return new Vector2(Lerp(a.x,b.x,t),Lerp(a.r,b.r,t));
        }
    }

    // A separate survey scene keeps kilometre coordinates out of the compact walk's save and camp rules.
    public sealed partial class ValleyBlockout:MonoBehaviour
    {
        public const string ScenePath="Assets/Scenes/Day01_Valley_B1.unity";
        public const int Edge=1000, Step=4, Cells=Edge*2/Step;
        public ValleySurvey Survey {get;private set;}
        public CharacterController Walker {get;private set;}
        public int Triangles {get;private set;}
        public double BuildMilliseconds {get;private set;}
        public float RiverLength {get;private set;}
        readonly float[,] heights=new float[Cells+1,Cells+1];
        readonly List<UnityEngine.Object> owned=new();
        Material land;
        GameObject generated,posts;
        readonly List<Transform> stakes=new();
        Camera lens;
        Hiker hiker;
        Vector3 lastSafe;
        public int Recoveries {get;private set;}

        void Awake()
        {
            Survey=JsonUtility.FromJson<ValleySurvey>(Resources.Load<TextAsset>("ValleySurvey").text);
            lens=Camera.main;
            var go=new GameObject("Survey hiker");
            go.transform.SetParent(transform,false);
            Walker=go.AddComponent<CharacterController>();
            Walker.radius=.32f; Walker.height=1.8f; Walker.center=up*.9f;
            Walker.stepOffset=.32f;Walker.slopeLimit=45;
            hiker=go.AddComponent<Hiker>();
            lens.transform.SetParent(go.transform,false);
            lens.transform.SetLocalPositionAndRotation(up*1.65f,Quaternion.identity);
            hiker.eyes=lens;
            Rebuild();
        }

        public void Rebuild()
        {
            var timer=System.Diagnostics.Stopwatch.StartNew();
            DisposeTerrain();
            generated=new GameObject("Valley survey (temporary)"){hideFlags=HideFlags.DontSave};
            generated.transform.SetParent(transform,false);
            Triangles=0;RiverLength=0;
            land=Surface("NorthFacets");
            PrepareWorld();
            for(int j=0;j<=Cells;j++)
            {
                float z=j*Step-Edge;
                var channel=Survey.Channel(z);
                if(j>0)RiverLength+=new Vector2(channel.x-Survey.Channel(z-Step).x,Step).magnitude;
                for(int i=0;i<=Cells;i++)
                    heights[i,j]=TerrainY(i*Step-Edge,z,channel);
            }
            BuildBasin();
            for(int j=0;j<Cells;j+=50)
                for(int i=0;i<Cells;i+=50) Tile(i,j);
            Streams();
            BuildLandmarks();
            BuildPosts();
            BuildMap();
            Physics.SyncTransforms();
            Visit(2);
            BuildMilliseconds=timer.Elapsed.TotalMilliseconds;
        }

        void OnDestroy()=>DisposeTerrain();
        void DisposeTerrain()
        {
            RestoreStudy();
            if(generated){generated.SetActive(false);Destroy(generated);}
            foreach(var asset in owned)if(asset)Destroy(asset);
            owned.Clear();
        }
        Material Surface(string shader)
        {
            var material=new Material(Resources.Load<Shader>(shader)){hideFlags=HideFlags.DontSave};
            owned.Add(material);
            return material;
        }
        GameObject Draw(string label,Mesh mesh,Material material,bool solid=false,Transform parent=null)
        {
            var go=new GameObject(label);
            go.transform.SetParent(parent?parent:generated.transform,false);
            owned.Add(mesh);
            Triangles+=(int)mesh.GetIndexCount(0)/3;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            if(solid)go.AddComponent<MeshCollider>().sharedMesh=mesh;
            return go;
        }

        // Each weir spans one grid row. Away from the channel the same drop spreads into a walkable ridge.
        static float Level(float z,float spread=2)=>34-16*SmoothStep(0,1,InverseLerp(-698-spread,-698+spread,z))
            -4*SmoothStep(0,1,InverseLerp(650-spread,650+spread,z))
            -4*SmoothStep(0,1,InverseLerp(690-spread,690+spread,z));
        static float CreekLevel(float x,float spread=2)=>27-9*SmoothStep(0,1,InverseLerp(-70-spread,-70+spread,x));
        float TerrainY(float x,float z,Vector2 channel,bool refine=true)
        {
            float bank=Abs(x-channel.x)-channel.y;
            float d=Max(0,bank);
            float hills=14*PerlinNoise(50+x*.005f,50+z*.005f)+5*Sin(.018f*x+.013f*z)
                +3*Cos(.025f*z)+1.4f*PerlinNoise(30+x*.031f,30+z*.034f);
            float rise=Min(5,d*.13f)+SmoothStep(0,1,d/195)*Max(0,hills)+Max(0,d-375)*.042f;
            float edge=Max(Abs(x),Abs(z));
            rise+=SmoothStep(0,1,d/62)*SmoothStep(0,1,(edge-963)/37)*13;
            float ground=Level(z,2+Min(64,d*1.7f))+rise+Clamp(bank*.24f,-3,0);
            if(bank>0)ground=Max(ground,Level(z)+Min(1,rise)-Max(0,d-8)*.32f);
            // A dry rim and short tributary join the west bank, with a pool below the rock step.
            if(x<channel.x && x>-180 && Abs(z-240)<98)
            {
                float radius=8+6*Exp(-Pow((x+34)/25,2));
                float margin=Max(Abs(z-240)-radius,-104-x);
                // The creek drops over a shelf, but its banks taper into the footpath.
                float dry=Max(0,margin);
                float bed=CreekLevel(x,2+Min(42,dry*1.45f))-Clamp(-margin*.19f,0,1.7f)+dry*.15f;
                if(margin>0)bed=Max(bed,CreekLevel(x)+.44f-Max(0,dry-4)*.4f);
                float blend=SmoothStep(0,1,margin/65);
                ground=Lerp(Min(ground,bed),ground,blend);
            }
            float weight=SmoothStep(0,1,bank/12);
            if(weight>0)ground+=weight*(1.45f*Sin(x*.117f)*Cos(z*.092f)+1.3f*(PerlinNoise(x*.14f+55,z*.14f+130)-.5f));
            return refine?ShapeWorld(x,z,ground,bank):ground;
        }

        // Match the mesh diagonal exactly for route paint, posts and spawn points.
        public Vector3 Ground(Vector3 p)
        {
            float x=Clamp((p.x+Edge)/Step,0,Cells),z=Clamp((p.z+Edge)/Step,0,Cells);
            int i=Min((int)x,Cells-1),j=Min((int)z,Cells-1);
            float a=x-i,b=z-j;
            float y=heights[i,j],n=heights[i,j+1],e=heights[i+1,j],f=heights[i+1,j+1];
            p.y=a+b<=1 ? y+a*(e-y)+b*(n-y) : f+(1-a)*(n-f)+(1-b)*(e-f);
            return p;
        }

        void Tile(int x0,int z0)
        {
            const int n=51;
            var vertices=new Vector3[n*n];
            var colors=new Color32[n*n];
            var indices=new int[50*50*6];
            int at=0;
            for(int j=0;j<n;j++)
            {
                int z=(z0+j)*Step-Edge;
                var channel=Survey.Channel(z);
                for(int i=0;i<n;i++)
                {
                    int k=j*n+i,x=(x0+i)*Step-Edge;
                    float y=heights[x0+i,z0+j];
                    vertices[k]=new Vector3(x,y,z);
                    float bank=Abs(x-channel.x)-channel.y;
                    float canopy=PerlinNoise(50+x*.018f,50+z*.014f);
                    Color color=Color.Lerp(Paint(0x566335),Paint(0xa49651),canopy);
                    if(bank<14)color=Color.Lerp(Paint(0xc29e68),color,InverseLerp(4,14,bank));
                    if(Abs(z+698)<20 || Abs(z-670)<39)
                        color=Color.Lerp(Paint(0x817665),color,InverseLerp(5,48,bank));
                    color*=.86f+.2f*PerlinNoise(x*.08f+100,z*.08f+100);
                    colors[k]=QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color;
                    if(i==n-1 || j==n-1)continue;
                    indices[at++]=k;indices[at++]=k+n;indices[at++]=k+1;
                    indices[at++]=k+1;indices[at++]=k+n;indices[at++]=k+n+1;
                }
            }
            var mesh=new Mesh{name="Survey bed",vertices=vertices,colors32=colors,triangles=indices};
            mesh.RecalculateNormals();
            Draw($"Bed {x0/50}, {z0/50}",mesh,soil,true);
        }

        void Streams()
        {
            UpperReach();
            RiverReaches();
        }

        void BuildPosts()
        {
            stakes.Clear();
            posts=new GameObject("Survey stakes");
            posts.transform.SetParent(generated.transform,false);
            foreach(var s in Survey.sites)
            {
                var f=new Facets();
                bool major=s.region!=0;
                float h=major?6:3;
                f.Round(zero,.12f,h,Paint(0x62412d),.095f);
                var color=Paint(major?0xff982f:0x7bdbcc);
                f.Round(up*(h-.88f),.34f,.76f,color,.34f);
                f.Round(up*h,.45f,.55f,Paint(0xffefbf));
                var go=Draw(s.id,f.Finish(s.label),land,false,posts.transform);
                go.transform.position=Footing(s.Flat+right*1.9f);
                stakes.Add(go.transform);
            }
            posts.SetActive(showPosts);
        }

        public void Visit(int region)
        {
            var site=Survey.Region(region);
            if(site==null)return;
            var p=Survey.paths[0].points;
            int i=Array.FindIndex(p,t=>t.x==site.x && t.z==site.z);
            var look=i>=0 && i<p.Length-1?p[i+1].Flat-site.Flat:forward;
            if(region==3)look=new Vector3(-20,0,9);
            if(region==5)look=new Vector3(1,0,-.16f);
            if(region==2)look=new Vector3(44,0,-698)-site.Flat;
            if(region==6)look=new Vector3(-70,0,240)-site.Flat;
            if(region==7)look=new Vector3(243,0,650)-site.Flat;
            if(region==8)look=new Vector3(1,0,-.08f);
            Walker.enabled=false;
            lastSafe=Ground(site.Flat)+up*.09f;
            Walker.transform.SetPositionAndRotation(lastSafe,Quaternion.LookRotation(look));
            Walker.enabled=true;
            lens.transform.localRotation=Quaternion.identity;
            if(started)hiker.RestoreLook(region==2?0:6);
            showMap=false;
        }

        bool started;
        void Start(){started=true;}
        void Update()
        {
            SettlementUpdate();
            var kb=Keyboard.current;
            if(kb==null)return;
            if(kb.f3Key.wasPressedThisFrame)lightStudy=(Study)(((int)lightStudy+1)%Keys.Length);
            if(kb.mKey.wasPressedThisFrame)showMap=!showMap;
            if(kb.f2Key.wasPressedThisFrame){showPosts=!showPosts;posts.SetActive(showPosts);}
            for(int i=0;i<8;i++)
                if(kb[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Visit(i+1);
        }
        public bool Walkable(Vector3 p)
        {
            var c=Survey.Channel(p.z);
            if(p.y>=19 && p.x>=241 && p.x<=258 && Abs(p.z+400)<2.68f)return true;
            if(MillDeck(p) && p.y>21.4f)return true;
            if(OnDeck(p) && p.y>=Level(p.z)+.46f)return true;
            bool deep=Abs(p.x-c.x)<c.y-2 || p.x>=-104 && p.x<=268 && Abs(p.z-240)<7;
            if(deep && IslandMargin(p.x,p.z)>0 && p.y>Level(p.z))deep=false;
            return Abs(p.x)<=998 && Abs(p.z)<=998 && !deep && p.y>=Ground(p).y-1 &&
                (Abs(p.x-c.x)>c.y+3 || p.y>=Level(p.z)-.65f);
        }
        void LateUpdate()
        {
            // Survey-only boundary. No changes to the gameplay water patches or saves.
            var p=Walker.transform.position;
            BasinLight(p);
            if(showPosts)
                foreach(var stake in stakes)
                {
                    var d=stake.position-p;
                    bool visible=d.x*d.x+d.z*d.z>25;
                    if(stake.gameObject.activeSelf!=visible)stake.gameObject.SetActive(visible);
                }
            if(!Walkable(p))
            {
                Walker.enabled=false;
                Walker.transform.position=lastSafe;
                Walker.enabled=true;
                Recoveries++;
            }
            else if(Walker.isGrounded)lastSafe=p;
        }
    }
}
