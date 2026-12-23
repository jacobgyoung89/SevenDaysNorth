using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear : MonoBehaviour
    {
        readonly Dictionary<Gear,GameObject> models=new Dictionary<Gear,GameObject>();
        readonly List<Object> owned=new List<Object>();
        TrailArms arms;
        public FieldAction Action {get;set;}
        public bool Running, Crouched;
        float stride,breathing,lower;
        Transform button;
        Transform dial,leaf;
        Mesh survey,journal,cover;
        readonly Vector3[] binding=new Vector3[10];
        readonly Vector3[] folds=new Vector3[10];
        float lastFold=-1;
        Gear folded;
        internal bool portageGrip;
        Texture2D chart;
        internal Texture2D TrailChart(TrekSettings cfg)=>chart?chart:chart=Own(FieldPaper.Survey(cfg));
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
        public FieldVerb Pose {get;private set;}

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
            arms=new TrailArms(transform,owned);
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
            if(TrekState.Portable(g)) { PortableModel(go,g); return go; }
            switch(g)
            {
                case Gear.Camera: Digital(go);break;
                case Gear.Rod: RodModel(go); break;
                case Gear.Meal:
                case Gear.Mug:
                    Tableware(go,g);
                    break;
                case Gear.Work:
                    WorkModel(go);
                    break;
                case Gear.Watch:
                    WatchModel(go);
                    break;
                case Gear.Map:
                    map=Print(TrailChart(cfg));
                    survey=Sheet(.36f,.291f,true);
                    ShowMesh(go,survey,map);
                    break;
                case Gear.Journal:
                    book=Print(null);
                    journal=Sheet(.29f,.171f,true);
                    ShowMesh(go,journal,book);
                    cover=Sheet(.302f,.184f,true);
                    var leather=cover.colors;
                    for(int j=0;j<leather.Length;j++) leather[j]=Paint(0x764326).linear;
                    cover.colors=leather;
                    ShowMesh(Part("Leather cover",go.transform),cover,plain);
                    leaf=Part("Turning leaf",go.transform).transform;
                    var page=Sheet(.144f,.168f,false);
                    var vertices=page.vertices;
                    var colors=page.colors;
                    for(int i=0;i<vertices.Length;i++)
                    {
                        vertices[i].x+=.072f;
                        colors[i]=Paint(0xeadcbc).linear;
                    }
                    page.vertices=vertices;
                    page.colors=colors;
                    ShowMesh(leaf.gameObject,page,plain);
                    leaf.localPosition=Vector3.back*.004f;
                    leaf.gameObject.SetActive(false);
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
                    Ring(.128f,.038f,.024f,.038f,0x20453e);
                    Ring(.15f,.042f,.005f,.042f,0x99aaa0);
                    Ring(.155f,.034f,.001f,.034f,0x102926);
                    Ring(-.061f,.076f,.08f,.076f,0xe3d8ab);
                    MakeCap(go.transform);
                    for(int j=0;j<10;j++)
                        ForestForms.Limb(f,new Vector3(-.017f,-.14f+j*.021f,-.076f),
                            new Vector3(j%2==0?.017f:0,-.14f+j*.021f,-.076f),.0016f,.0016f,Paint(0x183c36));
                    ShowMesh(go,Metal(f,"Enamel flask"),plain);
                    break;
                case Gear.Food:
                    MakeBar(go.transform);
                    break;
                case Gear.Light:
                    Ring(-.16f,.043f,.22f,.043f,0x354139);
                    Ring(.06f,.042f,.052f,.068f,0x171e1e);
                    Ring(.112f,.068f,.053f,.068f,0x495249);
                    Ring(.145f,.069f,.009f,.069f,0xe3a748);
                    for(int j=0;j<9;j++) Ring(-.14f+j*.02f,.045f,.005f,.045f,0x222c29);
                    ShowMesh(go,Metal(f,"Torch"),plain);
                    var key=new Facets();
                    key.Round(Vector3.zero,.015f,.009f,Paint(0xba7532),.013f,12);
                    button=Part("Beam switch",go.transform).transform;
                    ShowMesh(button.gameObject,Metal(key,"Switch"),plain);
                    button.localRotation=Quaternion.Euler(-90,0,0);
                    break;
            }
            return go;
        }

        public void Use() => action=.65f;

        public void Present(TrekState state,TrekSettings cfg,float dt,float motion,bool inspect,bool hidden)
        {
            Gear target=hidden?Gear.None:Action.Busy?Action.Prop:state.held;
            bool on=state.beam && state.held==Gear.Light && target==Gear.Light;
            if(lamp.enabled!=on && lamp.shadows!=LightShadows.None)
                GetComponentInParent<Trailhead>().BeamShadows(on);
            lamp.enabled=on;
            var forward=transform.forward;
            Shader.SetGlobalVector("_NorthTorch",new Vector4(forward.x,forward.y,forward.z,lamp.enabled?1:0));
            Shader.SetGlobalVector("_NorthOrigin",transform.position);
            bool paper=visible==Gear.Map || visible==Gear.Journal;
            Pose=visible!=target && visible!=Gear.None?
                (paper?FieldVerb.Close:target==Gear.None?FieldVerb.Stow:FieldVerb.Unequip):
                target==Gear.None?FieldVerb.Idle:lift<1 || visible!=target?
                (paper?FieldVerb.Open:FieldVerb.Equip):Action.Busy?Action.Verb:
                inspect?FieldVerb.Inspect:FieldVerb.Idle;
            float rate=paper?2.7f:5.6f;
            if(visible!=target)
            {
                lift=MoveTowards(lift,0,dt*rate);
                if(lift<=0)
                {
                    if(visible!=Gear.None) models[visible].SetActive(false);
                    visible=target;
                    if(visible!=Gear.None) Model(visible,cfg).SetActive(true);
                }
            }
            else lift=MoveTowards(lift,1,dt*rate);
            action=Max(0,action-dt);
            arms.BeginFrame();
            if(visible==Gear.Camera){FrameShot();arms.EndFrame();return;}
            if(visible==Gear.Rod){ RodPose(); arms.EndFrame(); return; }
            if(TrekState.Portable(visible)) { CarryPose(inspect,dt); arms.EndFrame(); return; }
            if(visible==Gear.Mug || visible==Gear.Meal) { TablePose(state.camp.kitchen.mug); arms.EndFrame(); return; }
            if(visible==Gear.Work) { WorkPose(); arms.EndFrame(); return; }
            if(visible==Gear.Watch) { ReadWatch(state); arms.EndFrame(); return; }
            if(visible==Gear.None) { if(shaft) PaddleHands(); else if(portageGrip) arms.Pose(false,TrailArms.Grip.Torch,new Vector3(.445f,-.368f,.38f),Quaternion.Euler(0,-32,-8)); arms.EndFrame(); return; }
            zoom=MoveTowards(zoom,inspect?1:0,dt*5);
            swing+=dt*motion*2.6f;
            var go=models[visible].transform;
            float use=Sin(PI*action/.65f);
            bool sheet=visible==Gear.Map || visible==Gear.Journal;
            bool compass=visible==Gear.Compass;
            bool drink=visible==Gear.Bottle;
            float side=sheet?0:.265f;
            float y=sheet?-.056f:-.19f;
            float depth=.5f;

            Vector3 position=new Vector3(side,y,depth);
            position=Vector3.Lerp(position,new Vector3(0,0,.365f),zoom);

            if(sheet)
            {
                position=Vector3.Lerp(new Vector3(0,-.096f,.388f),new Vector3(0,-.004f,visible==Gear.Map?.236f:.191f),zoom);
                position.z=Max(position.z,(visible==Gear.Map?.21f:.172f)/eyes.aspect/.726f);
            }
            if(compass)
            {
                go.localScale=Vector3.one*.33f;
                position=Vector3.Lerp(new Vector3(.112f,-.112f,.32f),new Vector3(.025f,-.024f,.16f),zoom);
            }
            position.y-=(sheet?.47f:.56f)*(1-SmoothStep(0,1,sheet?lift*1.52f:lift));

            go.localPosition=position;
            float tilt=sheet?12*(1-zoom):22*(1-zoom);
            go.localRotation=Quaternion.Euler(tilt,0,sheet?1.5f*use:0);
            if(visible==Gear.Light)
            {
                go.localScale=Vector3.one*.49f;
                position=Vector3.Lerp(new Vector3(.127f,-.10f,.33f),new Vector3(.038f,-.022f,.23f),zoom);
                position.y-=.53f*(1-SmoothStep(0,1,lift));
                go.SetLocalPositionAndRotation(position,Quaternion.Euler(75,-31-zoom*21,0));
                float push=Action.Verb==FieldVerb.Use?Sin(PI*Action.Phase):0;
                button.localPosition=new Vector3(-.017f,.043f,-.044f+.009f*push);
            }
            if(drink || visible==Gear.Food) SupplyPose(go,drink);
            breathing+=dt*1.72f;
            stride=MoveTowards(stride,Clamp01(motion*.29f),dt*6);
            lower=MoveTowards(lower,Running && motion>3?1:Crouched?.23f:0,dt*4);
            float amount=cfg.handlingMotion*(1-.82f*zoom);
            go.localPosition+=new Vector3(.006f*Sin(swing*.5f)*stride*amount,
                (.0025f*Sin(breathing)+.004f*Cos(swing)*stride)*amount-.047f*lower,0);
            go.localRotation*=Quaternion.Euler(8*lower,0,1.05f*Sin(swing*.5f)*stride*amount);
            if(visible==Gear.Light)
            {
                float press=Action.Verb==FieldVerb.Use?Sin(PI*Action.Phase):0;
                arms.Attach(go,false,TrailArms.Grip.Torch,Vector3.down*.014f,Quaternion.Euler(0,-14+6*press,0));
            }
            if(compass)
                arms.Attach(go,false,TrailArms.Grip.Compass,new Vector3(.033f,-.019f,0),Quaternion.identity);
            if(drink || visible==Gear.Food) GripSupply(go,drink);
            if(sheet) HoldPages(go);
            arms.EndFrame();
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

        void HoldPages(Transform go)
        {
            bool isMap=visible==Gear.Map;
            float angle=(isMap?1.24f:1.31f)*(1-SmoothStep(0,1,InverseLerp(.22f,1,lift)));
            float width=isMap?.36f:.29f, height=isMap?.291f:.171f;
            float edge=width*.5f*Cos(angle), z=isMap?0:-width*.5f*Sin(angle);
            if(lastFold!=angle || folded!=visible)
            {
                for(int j=0;j<=4;j++)
                {
                    float x=(j-2)*edge*.5f;
                    float depth=isMap?(j%2==0?0:-.003f-.09f*Sin(angle)):
                        z*Abs(j-2)*.5f+.005f*(1-Abs(j-2)*.5f);
                    folds[j*2]=new Vector3(x,-height*.5f,depth);
                    folds[j*2+1]=new Vector3(x,height*.5f,depth);
                }
                var mesh=isMap?survey:journal;
                mesh.vertices=folds;
                mesh.RecalculateBounds();
                if(!isMap)
                {
                    for(int k=0;k<folds.Length;k++)
                    {
                        var v=folds[k];
                        binding[k]=new Vector3(v.x*1.044f,v.y*1.075f,v.z+.005f);
                    }
                    cover.vertices=binding;
                    cover.RecalculateBounds();
                }
                lastFold=angle;
                folded=visible;
            }
            if(!isMap)
            {
                bool turn=Action.Verb==FieldVerb.Read && Action.Phase>0 && Action.Phase<1;
                if(leaf.gameObject.activeSelf!=turn) leaf.gameObject.SetActive(turn);
                if(turn)
                {
                    float t=SmoothStep(0,1,Action.Phase);
                    leaf.localRotation=Quaternion.Euler(0,180*t,0);
                    leaf.localScale=new Vector3(1-.55f*Sin(PI*t),1,1);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                var where=new Vector3(side*edge,-height*.33f,z);
                arms.Attach(go,side<0,TrailArms.Grip.Page,where,Quaternion.Euler(0,side*angle*Rad2Deg,0));
            }
        }

        void OnDestroy()
        {
            if(digits) Destroy(digits);
            Shader.SetGlobalVector("_NorthTorch",Vector4.zero);
            if(pages) Destroy(pages);
            foreach(var o in owned) if(o) Destroy(o);
        }
    }
}
