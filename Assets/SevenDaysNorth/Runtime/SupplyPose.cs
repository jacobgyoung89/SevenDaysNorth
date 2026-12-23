using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear
    {
        Transform cap,wafer,foil,tear;
        float openCap,raiseSupply,pull;
        Vector3 lastSupplyPosition;
        public Vector3 ReachPoint {get;set;}

        public void AbortReach()
        {
            if(visible!=Gear.Food) return;
            models[visible].SetActive(false);
            visible=Gear.None;
            lift=0;
            arms.Hide();
        }

        void MakeCap(Transform root)
        {
            var lid=new Facets();
            lid.Round(Vector3.down*.014f,.021f,.028f,Paint(0xc17a37),.021f,24);
            for(int i=0;i<5;i++)
                lid.Round(Vector3.up*(i*.005f-.012f),.0215f,.0013f,Paint(0x814d25),.0215f,24);
            cap=Part("Threaded lid",root).transform;
            ShowMesh(cap.gameObject,Metal(lid,"Twist cap"),plain);
        }

        static void Packet(Facets mesh,float y0,float y1,float width,float depth,int tint)
        {
            Vector3 Corner(int i,float y) => new Vector3((i==0||i==3)?-width:width,y,i<2?-depth:depth);
            Color color=Paint(tint);
            for(int i=0;i<4;i++)
            {
                int n=(i+1)%4;
                Vector3 a=Corner(i,y0), b=Corner(i,y1), c=Corner(n,y0), d=Corner(n,y1);
                mesh.Triangle(a,b,c,color);
                mesh.Triangle(c,b,d,color);
                mesh.Triangle(a,c,Vector3.up*y0,color*.82f);
                mesh.Triangle(b,Vector3.up*y1,d,color);
            }
        }

        void MakeBar(Transform root)
        {
            var oat=new Facets();
            Packet(oat,-.008f,.066f,.019f,.012f,0xb07532);
            var scatter=new ForestForms(815);
            for(int i=0;i<108;i++)
            {
                float x=scatter.R(-.018f,.018f),y=scatter.R(.002f,.066f);
                var p=new Vector3(x,y,-.012f);
                scatter.Tuft(oat,p,new Vector3(.0034f,.0023f,.0018f),Paint(i%6==0?0x76352a:0xe5b768),5);
            }
            wafer=Part("Cherry oat bar",root).transform;
            ShowMesh(wafer.gameObject,Metal(oat,"Oats"),plain);
            var wrapper=new Facets();
            Packet(wrapper,-.063f,.004f,.022f,.015f,0xc95821);
            Packet(wrapper,-.049f,-.014f,.0226f,.0154f,0xffe5a4);
            Packet(wrapper,.002f,.006f,.023f,.016f,0xc8bda4);
            for(int i=0;i<7;i++) Packet(wrapper,-.069f+i*.001f,-.0684f+i*.001f,.023f,.011f,0xf4a644);
            foil=Part("Pocket wrapper",root).transform;
            ShowMesh(foil.gameObject,Metal(wrapper,"Folded wrapper"),plain);
            var top=new Facets();
            Packet(top,0,.063f,.022f,.0155f,0xeb7829);
            Packet(top,.06f,.07f,.025f,.007f,0xd46021);
            for(int j=0;j<4;j++) Packet(top,.062f+j*.002f,.0628f+j*.002f,.025f,.008f,0xffbe67);
            tear=Part("Peel flap",root).transform;
            ShowMesh(tear.gameObject,Metal(top,"Sealed edge"),plain);
        }

        void SupplyPose(Transform go,bool drink)
        {
            float drop=.55f*(1-SmoothStep(0,1,lift));
            if(!drink && !Action.Busy)
            {
                // Continue from the final hand position while pocketing a wrapper.
                go.localPosition=lastSupplyPosition-Vector3.up*drop;
                return;
            }
            Vector3 p=Vector3.Lerp(new Vector3(.108f,-.084f,.337f),new Vector3(.03f,-.006f,.245f),zoom);
            float turn=0;
            if(drink)
            {
                go.localScale=new Vector3(.43f,.63f,.43f);
                bool sip=Action.Verb==FieldVerb.Drink;
                openCap=sip?Action.Window(.12f,.31f)-Action.Window(.76f,.93f):0;
                raiseSupply=sip?Action.Window(.31f,.53f)-Action.Window(.65f,.82f):0;
                p=Vector3.Lerp(p,new Vector3(.015f,-.124f,.193f),raiseSupply);
                turn=-98*raiseSupply;
                if(Action.Verb==FieldVerb.Collect)
                    p+=new Vector3(-.085f,-.091f,.09f)*Sin(PI*Action.Phase);
            }
            else
            {
                if(Action.Verb==FieldVerb.PickUp)
                {
                    bool grabbed=Action.Committed;
                    var view=transform.InverseTransformPoint(ReachPoint);
                    Vector3 aim=view*(.48f/Max(.2f,view.z));
                    float reach=Action.Window(0,.51f)-Action.Window(.52f,.97f);
                    p=Vector3.Lerp(new Vector3(.11f,-.19f,.295f),aim,reach);
                    turn=18*reach;
                    go.gameObject.SetActive(grabbed);
                    foil.localScale=tear.localScale=Vector3.one;
                    tear.localRotation=Quaternion.identity;
                    wafer.gameObject.SetActive(true);
                }
                if(Action.Verb==FieldVerb.Consume)
                {
                    go.gameObject.SetActive(true);
                    bool bitten=Action.Committed;
                    pull=Action.Window(.12f,.35f);
                    float bite=Action.Window(.36f,.56f)-Action.Window(.62f,.79f);
                    float tidy=Action.Window(.81f,.99f);
                    p=Vector3.Lerp(new Vector3(.034f,-.048f,.302f),new Vector3(.005f,-.144f,.152f),bite);
                    p+=new Vector3(.09f,-.16f,.012f)*tidy;
                    turn=-46*bite;
                    foil.localScale=new Vector3(1,1-.6f*tidy,1);
                    tear.localScale=new Vector3(1,1-.82f*pull,1);
                    tear.localRotation=Quaternion.Euler(0,0,109*pull);
                    wafer.gameObject.SetActive(!bitten);
                }
            }
            if(!drink) lastSupplyPosition=p;
            p.y-=drop;
            go.SetLocalPositionAndRotation(p,Quaternion.Euler(turn,-7,drink?-7:-12));
        }

        void GripSupply(Transform go,bool drink)
        {
            if(drink)
            {
                arms.Attach(go,false,TrailArms.Grip.Flask,Vector3.down*.019f,Quaternion.Euler(0,-12,0));
                bool sip=Action.Verb==FieldVerb.Drink;
                float reach=sip?Action.Window(0,.13f)-Action.Window(.87f,1):0;
                var neck=go.localPosition+go.localRotation*Vector3.up*.095f;
                var lid=Vector3.Lerp(neck,new Vector3(-.123f,-.044f,.326f),openCap);
                lid.y+=Sin(PI*openCap)*.076f;
                cap.position=transform.TransformPoint(lid);
                cap.rotation=transform.rotation*Quaternion.Slerp(go.localRotation,Quaternion.identity,openCap)*Quaternion.Euler(0,openCap*148,0);
                if(reach>0)
                    arms.Pose(true,TrailArms.Grip.Torch,lid+new Vector3(-.26f,-.25f,0)*(1-reach)+Vector3.up*.021f,
                        Quaternion.Euler(0,12+openCap*22,-20));
            }
            else
            {
                if(Action.Verb==FieldVerb.PickUp && !Action.Committed)
                    arms.Attach(go,false,TrailArms.Grip.Page,new Vector3(.022f,-.017f,0),Quaternion.Euler(0,-15,0));
                else
                    arms.Attach(go,false,TrailArms.Grip.Torch,Vector3.down*.031f,Quaternion.Euler(0,-16,0));
                if(Action.Verb==FieldVerb.Consume)
                {
                    float reach=Action.Window(0,.13f)-Action.Window(.32f,.45f);
                    if(reach>0)
                    {
                        Vector3 pinch=new Vector3(-.014f-.02f*pull,.038f-.066f*pull,-.012f);
                        arms.Attach(go,true,TrailArms.Grip.Page,
                            pinch+new Vector3(-.22f,-.30f,0)*(1-reach),Quaternion.identity);
                    }
                }
            }
        }
    }
}
