using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear
    {
        public Job Task;
        public Site Subject;
        Transform bundle,ruck,liquid,stoveBody,stone;
        readonly System.Collections.Generic.Dictionary<Job,Transform> tools=new System.Collections.Generic.Dictionary<Job,Transform>();
        Transform activeTool;
        void Tool(GameObject root,Job job,Craft art)
        {
            var part=Part(job.ToString(),root.transform);
            ShowMesh(part,art.f.Finish(job.ToString()),plain);
            part.SetActive(false);
            tools.Add(job,part.transform);
        }
        void WorkModel(GameObject root)
        {
            stoveBody=Part("Packed burner",root.transform).transform;
            ShowMesh(stoveBody.gameObject,CookArt.Burner().f.Finish("Burner"),plain);
            stoveBody.localPosition=down*.112f;
            var rock=new Craft();
            rock.Drum(-.033f,.089f,.083f,0x72675e,.061f);
            stone=Part("Ring stone",root.transform).transform;
            ShowMesh(stone.gameObject,rock.f.Finish("Ring stone"),plain);
            pourCup=Part("Filter mug",root.transform).transform;
            var cup=CookArt.Cup(false);
            cup.Drum(.1f,.03f,.063f,0xd6c59e,.061f);
            cup.Drum(.163f,.06f,.004f,0x532e1a);
            ShowMesh(pourCup.gameObject,cup.f.Finish("Pour over"),plain);
            var stream=new Craft();
            stream.Rod(zero,down*.14f,.005f,0x9ed4da);
            liquid=Part("Pour",root.transform).transform;
            ShowMesh(liquid.gameObject,stream.f.Finish("Water"),plain);
            var flask=new Craft();
            flask.Drum(-.10f,.042f,.16f,0x42786c);
            flask.Drum(.06f,.042f,.038f,0x315c55,.023f);
            flask.Drum(.098f,.023f,.012f,0x27433f);
            flask.Drum(-.05f,.043f,.055f,0xe3d8ab);
            Tool(root,Job.Fill,flask);
            Tool(root,Job.Kettle,CookArt.Make(Vessel.Kettle));
            var grounds=new Craft();
            grounds.Drum(-.042f,.034f,.101f,0x813619);
            grounds.Drum(.059f,.035f,.008f,0xc1a76a);
            grounds.Drum(-.02f,.035f,.043f,0xf4dfb0);
            grounds.Hoop(.061f,.034f,.004f,0x563825);
            for(int j=0;j<3;j++)
                grounds.Oval(new Vector3(.012f*(j-1),.002f,-.034f),new Vector3(.005f,.009f,.003f),0x67351a,7);
            Tool(root,Job.Brew,grounds);
            var pouch=new Craft();
            pouch.Block(zero,new Vector3(.094f,.14f,.04f),0xd8923d);
            pouch.Block(zero,new Vector3(.095f,.063f,.041f),0xf3dfaa);
            Tool(root,Job.Add,pouch);
            tools[Job.Pour]=tools[Job.Kettle];
            tools[Job.Decant]=tools[Job.Kettle];
            Tool(root,Job.Pot,CookArt.Make(Vessel.Pot));
            Tool(root,Job.Pan,CookArt.Make(Vessel.Pan));
            var quilt=new Craft(); quilt.Roll();
            Tool(root,Job.Bed,quilt);
            tools[Job.Roll]=tools[Job.Bed];
            var stick=new Craft();
            stick.Rod(left*.21f,right*.21f,.022f,0x8b5c3c);
            stick.Rod(up*.013f,right*.11f+up*.06f,.014f,0x674332);
            Tool(root,Job.Gather,stick);
            tools[Job.Feed]=tools[Job.Gather];
            var striker=new Craft();
            striker.Rod(left*.14f,left*.038f,.018f,0x983e18);
            striker.Rod(left*.04f,right*.039f,.008f,0x807f76);
            striker.Rod(right*.03f,right*.136f,.017f,0x473127);
            for(int i=0;i<6;i++) striker.Rod(left*(.058f+i*.012f),left*(.062f+i*.012f),.019f,0x522816);
            striker.Rod(right*.039f,up*.037f+right*.014f,.006f,0xb8b6a4);
            Tool(root,Job.Light,striker);
            var r=new Craft(); r.Rucksack();
            ruck=Part("Shoulder straps",root.transform).transform;
            ShowMesh(ruck.gameObject,r.f.Finish("Trail pack"),plain);
            ruck.localScale=one*.54f;
            ruck.localPosition=down*.19f+forward*.11f;
            var art=new Craft();
            art.Rod(left*.143f,right*.143f,.052f,0xcb622c);
            foreach(int side in new[]{-1,1})
            {
                art.Rod(right*(side*.077f),right*(side*.098f),.055f,0x403b2a);
                art.Rod(right*(side*.143f),right*(side*.145f),.051f,0x893e26);
            }
            bundle=Part("Tent roll",root.transform).transform;
            ShowMesh(bundle.gameObject,art.f.Finish("Tent roll"),plain);
        }
        void WorkPose()
        {
            var t=models[Gear.Work].transform;
            float u=Action.Busy?Action.Phase:1, high=SmoothStep(0,1,lift);
            float reach=Sin(PI*u);
            bool tent=Subject==Site.Tent && (Task==Job.Place || Task==Job.Pack);
            bool roll=tent && (Task==Job.Place?u<.24f:u>.72f);
            bool carry=Subject==Site.Pack && (Task==Job.Wear?u>.55f:u<.56f);
            bool moveKit=Task==Job.Place?u<.7f:Task==Job.Pack && u>.7f;
            stoveBody.gameObject.SetActive(Subject==Site.Stove && moveKit);
            stone.gameObject.SetActive(Subject==Site.Fire && moveKit);
            ruck.gameObject.SetActive(carry);
            bundle.gameObject.SetActive(roll);
            var p=new Vector3(0,-.15f-.36f*(1-high)-.12f*reach,.34f+.18f*reach);
            if(stoveBody.gameObject.activeSelf || stone.gameObject.activeSelf) p.y+=.079f;
            if(carry)
            {
                float remove=Task==Job.Wear?1-u:u;
                p+=right*(.28f*(1-SmoothStep(0,1,remove*3)))+up*(.14f-.22f*remove);
            }
            tools.TryGetValue(Task,out var tool);
            if(tool!=activeTool)
            {
                if(activeTool) activeTool.gameObject.SetActive(false);
                activeTool=tool;
            }
            bool pouring=Task==Job.Fill || Task==Job.Decant || Task==Job.Pour;
            float tilt=Action.Window(.18f,.5f)*(1-Action.Window(.74f,.96f));
            liquid.gameObject.SetActive(pouring && tilt>.78f);
            pourCup.gameObject.SetActive(Task==Job.Pour || Task==Job.Brew);
            pourCup.localPosition=new Vector3(-.1f,-.209f,0);
            if(pouring || Task==Job.Brew) p.y+=.31f;
            if(tool)
            {
                tool.gameObject.SetActive(Task==Job.Gather?u>=.7f:Task!=Job.Feed || u<.72f);
                tool.localPosition=zero;
                tool.localRotation=Quaternion.identity;
                if(Task==Job.Roll) tool.gameObject.SetActive(u>=.72f);
                if(Task==Job.Bed || Task==Job.Kettle || Task==Job.Pot || Task==Job.Pan) tool.gameObject.SetActive(u<.72f);
                if(Task==Job.Brew || Task==Job.Add)
                {
                    tool.localPosition=right*.085f+up*.063f;
                    tool.localRotation=Quaternion.Euler(0,0,tilt*125);
                }
                if(pouring)
                {
                    bool bottle=Task==Job.Fill;
                    tool.localPosition=bottle?right*.08f:right*.107f+down*.063f;
                    tool.localRotation=Quaternion.Euler(0,0,tilt*(bottle?114:39));
                    liquid.localPosition=tool.localPosition+tool.localRotation*(bottle?up*.107f:left*.194f+up*.17f);
                    if(Task==Job.Pour) pourCup.localPosition=liquid.localPosition+down*.287f;
                }
            }
            t.SetLocalPositionAndRotation(p,Quaternion.identity);
            for(int side=-1;side<=1;side+=2)
            {
                float pull=tent&&!roll?Sin(u*PI*4+side):0;
                Vector3 offset=new Vector3(side*(roll?.11f:.098f+.045f*reach),.078f*pull,.048f*pull);
                if(pouring && side>0) offset=tool.localPosition+tool.localRotation*(Task==Job.Fill?zero:up*.235f+right*.074f);
                if(pouring && side<0) offset=liquid.localPosition+down*.165f+left*.06f;
                if(pourCup.gameObject.activeSelf && side<0) offset=pourCup.localPosition+up*.05f+left*.055f;
                if((Task==Job.Add || Task==Job.Brew) && side>0) offset=tool.localPosition;
                if(Task==Job.Kettle && side>0) offset=up*.248f;
                if(Task==Job.Light && side>0) offset.x-=.044f*Abs(Sin(PI*u*3));
                if(stoveBody.gameObject.activeSelf || stone.gameObject.activeSelf) offset.x=.076f*side;
                arms.Pose(side<0,roll || (tool && tool.gameObject.activeSelf)?TrailArms.Grip.Torch:TrailArms.Grip.Page,p+offset,
                    pouring && side>0?Quaternion.Euler(5,-15,76):Quaternion.Euler(30*reach,-side*22,side*(roll?80:20)));
            }
        }
    }
}
