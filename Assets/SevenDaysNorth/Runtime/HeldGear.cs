using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed class HeldGear : MonoBehaviour
    {
        readonly Dictionary<Gear,GameObject> models=new Dictionary<Gear,GameObject>();
        readonly List<Object> owned=new List<Object>();
        Transform dial;
        Material map,book,plain;
        Light lamp;
        Camera eyes;
        Texture2D pages;
        int lastPage=-1;
        float lift,zoom,action,swing;
        Gear visible=Gear.None;
        public Gear Visible => visible;
        public bool Raised => lift>=1;
        public bool Illuminating => lamp && lamp.enabled;

        T Own<T>(T o) where T:Object { owned.Add(o); return o; }
        GameObject Part(string label,Transform parent)
        {
            var go=new GameObject(label){hideFlags=HideFlags.DontSave};
            go.transform.SetParent(parent,false);
            return go;
        }
        Material Print(Texture2D image) => Own(new Material(plain){mainTexture=image});
        void ShowMesh(GameObject go,Mesh mesh,Material mat)
        {
            go.AddComponent<MeshFilter>().sharedMesh=Own(mesh);
            var r=go.AddComponent<MeshRenderer>();
            r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
        }

        static Mesh Circle()
        {
            var mesh=new Mesh{name="Compass rose"};
            var vertices=new List<Vector3>{Vector3.zero};
            var uv=new List<Vector2>{Vector2.one*.5f};
            var colors=new List<Color32>{Color.white};
            var triangles=new List<int>();
            for(int i=0;i<=64;i++)
            {
                float angle=i*PI/32;
                var p=new Vector2(Cos(angle),Sin(angle));
                vertices.Add(p*.101f);
                uv.Add(Vector2.one*.5f+p*.5f);
                colors.Add(Color.white);
                if(i>0) triangles.AddRange(new[]{0,i,i+1});
            }
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(triangles,0);
            return mesh;
        }

        static Mesh Metal(Facets shape,string title)
        {
            var mesh=shape.Finish(title);
            var colors=mesh.colors;
            var normals=mesh.normals;
            Vector3 sun=new Vector3(-.56f,.3f,-.77f);
            for(int i=0;i<colors.Length;i++)
            {
                float light=Max(0,Vector3.Dot(sun,normals[i]));
                colors[i]=colors[i]*(.54f+.67f*light)+Color.white*(.12f*Pow(light,24));
            }
            mesh.colors=colors;
            return mesh;
        }

        public void Setup(Camera camera,bool shadows)
        {
            eyes=camera;
            plain=Own(new Material(Resources.Load<Shader>("NorthGear")));
            lamp=Part("Trail beam",transform).AddComponent<Light>();
            lamp.type=LightType.Spot;
            lamp.range=14;
            lamp.spotAngle=41;
            lamp.innerSpotAngle=22;
            lamp.color=new Color(1,.88f,.68f);
            lamp.intensity=6;
            lamp.shadows=shadows?LightShadows.Hard:LightShadows.None;
            lamp.enabled=false;
        }

        Mesh Sheet(float w,float h,bool fold)
        {
            var mesh=new Mesh{name="Printed sheet"};
            var v=new List<Vector3>();
            var uv=new List<Vector2>();
            var ix=new List<int>();
            var colors=new List<Color32>();
            for(int j=0;j<=4;j++)
            {
                for(int row=0;row<=1;row++)
                {
                    v.Add(new Vector3(w*(j/4f-.5f),h*(row-.5f),fold && j%2==1?-.011f:0));
                    uv.Add(new Vector2(j/4f,row));
                    colors.Add(j%2==1?new Color32(242,239,231,255):new Color32(255,255,255,255));
                }
                int i=2*j;
                if(j>0) ix.AddRange(new[]{i-2,i-1,i,i,i-1,i+1});
            }
            mesh.SetVertices(v); mesh.SetUVs(0,uv); mesh.SetColors(colors); mesh.SetTriangles(ix,0);
            return mesh;
        }

        GameObject Model(Gear g,TrekSettings cfg)
        {
            if(models.TryGetValue(g,out var existing)) return existing;
            var go=Part(g.ToString(),transform);
            models.Add(g,go);
            var f=new Facets();
            void Ring(float y,float r,float height,float top,int color)
                => f.Round(Vector3.up*y,r,height,Paint(color),top,24);
            switch(g)
            {
                case Gear.Map:
                    map=Print(Own(FieldPaper.Survey(cfg)));
                    ShowMesh(go,Sheet(.69f,.557f,true),map);
                    break;
                case Gear.Journal:
                    book=Print(null);
                    ShowMesh(go,Sheet(.78f,.46f,true),book);
                    break;
                case Gear.Compass:
                    Ring(-.018f,.115f,.021f,.115f,0x4b4331);
                    Ring(.003f,.115f,.007f,.109f,0xcda054);
                    var rim=Part("Brass",go.transform);
                    ShowMesh(rim,Metal(f,"Bezel"),plain);
                    rim.transform.localRotation=Quaternion.Euler(-90,0,0);
                    dial=Part("Magnetic card",go.transform).transform;
                    var card=Part("Card",dial);
                    card.transform.localPosition=Vector3.back*.011f;
                    var compassPrint=Print(Own(FieldPaper.Dial()));
                    ShowMesh(card,Circle(),compassPrint);
                    var needle=new Facets();
                    Vector3 a=Vector3.left*.012f,b=-a;
                    needle.Triangle(a,b,Vector3.up*.054f,Paint(0xc23220));
                    needle.Triangle(a,b,Vector3.down*.054f,Paint(0x193e3b));
                    var tick=new Facets();
                    tick.Triangle(new Vector3(-.009f,.111f,-.014f),new Vector3(.009f,.111f,-.014f),
                        new Vector3(0,.096f,-.014f),Paint(0x7b2315));
                    ShowMesh(Part("Index",go.transform),tick.Finish("Index"),plain);
                    var hub=Part("Pivot",dial);
                    var disc=new Facets();
                    disc.Round(Vector3.zero,.008f,.005f,Paint(0xc48b37),.006f,16);
                    ShowMesh(hub,disc.Finish("Pivot"),plain);
                    hub.transform.localPosition=Vector3.back*.014f;
                    hub.transform.localRotation=Quaternion.Euler(-90,0,0);
                    var pin=Part("Needle",dial);
                    ShowMesh(pin,needle.Finish("Needle"),plain);
                    pin.transform.localPosition=Vector3.back*.013f;
                    break;
                case Gear.Bottle:
                    Ring(-.17f,.066f,.014f,.075f,0x27433f);
                    Ring(-.156f,.075f,.24f,.075f,0x42786c);
                    Ring(.084f,.075f,.044f,.043f,0x315c55);
                    Ring(.128f,.045f,.043f,.045f,0xc17a37);
                    Ring(-.061f,.076f,.08f,.076f,0xe3d8ab);
                    for(int j=0;j<6;j++) Ring(.129f+j*.006f,.046f,.002f,.046f,0x814d25);
                    for(int j=0;j<10;j++)
                        ForestForms.Limb(f,new Vector3(-.017f,-.14f+j*.021f,-.076f),
                            new Vector3(j%2==0?.017f:0,-.14f+j*.021f,-.076f),.0016f,.0016f,Paint(0x183c36));
                    ShowMesh(go,Metal(f,"Enamel flask"),plain);
                    break;
                case Gear.Light:
                    Ring(-.16f,.043f,.22f,.043f,0x354139);
                    Ring(.06f,.042f,.052f,.068f,0x171e1e);
                    Ring(.112f,.068f,.053f,.068f,0x495249);
                    Ring(.145f,.069f,.009f,.069f,0xe3a748);
                    for(int j=0;j<9;j++) Ring(-.14f+j*.02f,.045f,.005f,.045f,0x222c29);
                    ShowMesh(go,Metal(f,"Torch"),plain);
                    break;
            }
            return go;
        }

        public void Use() => action=.65f;

        public void Present(TrekState state,TrekSettings cfg,float dt,float motion,bool inspect,bool hidden)
        {
            Gear target=hidden?Gear.None:state.held;
            bool on=state.beam && state.held==Gear.Light;
            if(lamp.enabled!=on && lamp.shadows!=LightShadows.None)
                GetComponentInParent<Trailhead>().BeamShadows(on);
            lamp.enabled=on;
            var forward=transform.forward;
            Shader.SetGlobalVector("_NorthTorch",new Vector4(forward.x,forward.y,forward.z,lamp.enabled?1:0));
            Shader.SetGlobalVector("_NorthOrigin",transform.position);
            if(visible!=target)
            {
                lift=MoveTowards(lift,0,dt*6);
                if(lift<=0)
                {
                    if(visible!=Gear.None) models[visible].SetActive(false);
                    visible=target;
                    if(visible!=Gear.None) Model(visible,cfg).SetActive(true);
                }
            }
            else lift=MoveTowards(lift,1,dt*5);
            action=Max(0,action-dt);
            if(visible==Gear.None) return;
            zoom=MoveTowards(zoom,inspect?1:0,dt*5);
            swing+=dt*motion*2.6f;
            var go=models[visible].transform;
            float use=Sin(PI*action/.65f);
            bool sheet=visible==Gear.Map || visible==Gear.Journal;
            bool compass=visible==Gear.Compass;
            bool drink=visible==Gear.Bottle;
            float side=sheet?0:compass?.19f:.265f;
            float y=sheet?-.056f:-.19f;
            float depth=sheet?.61f:.5f;
            float sway=Clamp01(motion*.32f)*.006f*(1-zoom);
            Vector3 position=new Vector3(side,y,depth);
            position=Vector3.Lerp(position,new Vector3(0,0,sheet?.45f:compass?.23f:.365f),zoom);
            if(drink) position+=new Vector3(-.15f,.18f,-.06f)*use;
            if(sheet) position.z=Max(position.z,.43f/eyes.aspect/.726f);
            position.y-=.85f*(1-SmoothStep(0,1,lift));
            position+=new Vector3(Sin(swing)*sway,Cos(swing*2)*sway,0);
            go.localPosition=position;
            float tilt=visible==Gear.Light?73:drink?-55*use:sheet?-7*(1-zoom):-14*(1-zoom);
            go.localRotation=Quaternion.Euler(tilt,visible==Gear.Light?-19:0,drink?12+40*use:sheet?1.5f*use:0);
            if(compass)
                dial.localRotation=Quaternion.Euler(0,0,FieldPaper.Bearing(eyes.transform.parent.eulerAngles.y,cfg.northYaw));
            if(visible==Gear.Map)
            {
                var p=FieldPaper.MapPixel(eyes.transform.position);
                map.SetVector("_Marker",new Vector4(p.x/832,p.y/672,cfg.showPosition?1:0,0));
            }
            if(visible==Gear.Journal && lastPage!=state.page*8+state.discoveries)
            {
                lastPage=state.page*8+state.discoveries;
                if(pages) Destroy(pages);
                book.mainTexture=pages=FieldPaper.Notes(state,cfg);
            }
        }

        void OnDestroy()
        {
            Shader.SetGlobalVector("_NorthTorch",Vector4.zero);
            if(pages) Destroy(pages);
            foreach(var o in owned) if(o) Destroy(o);
        }
    }
}
