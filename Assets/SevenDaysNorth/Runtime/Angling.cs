using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    [System.Serializable] public class Stock
    {
        public string name;
        public int minCm,maxCm;
        public float odds,resistance;
        public Stock(string fish,int lo,int hi,float weight,float strain)
        {name=fish;minCm=lo;maxCm=hi;odds=weight;resistance=strain;}
    }
    [System.Serializable] public class Fishery
    {
        public float minDepth=.45f,bankRange=4,castMin=5,castMax=17,chargeSeconds=1.3f;
        public float biteMin=4,biteMax=12,hookWindow=3.3f,reelSeconds=5,nightActivity=.55f;
        public string tackle="Copper spinner";
        public Stock[] stock={new Stock("Yellow perch",17,32,.64f,.72f),new Stock("Smallmouth bass",26,44,.36f,1.1f)};
        public bool Water(WaterBody lake,Vector3 p)
        {
            float depth=lake.DepthAt(p);
            return depth>=minDepth && !float.IsInfinity(depth);
        }
    }
    public sealed partial class Backpack
    {
        internal Vector3 splash,launch,bank;
        static Vector3 Flight(Vector3 a,Vector3 b,float t)=>Vector3.Lerp(a,b,t)+up*(5*t*(1-t));
        public bool CastTarget(float strength,out Vector3 target)
        {
            var eye=hiker.eyes.transform;
            var zone=Settings.fishery;
            var dir=ProjectOnPlane(eye.forward,up).normalized;
            target=eye.position+dir*Lerp(zone.castMin,zone.castMax,strength);
            target.y=lake.SurfaceHeight+.033f;
            if(Camp.inside || eye.forward.y>.55f || eye.forward.y<-.85f || !zone.Water(lake,target)
                || lake.DepthAt(transform.position+dir*zone.bankRange)<=0) return false;
            var prev=eye.position;
            for(int i=1;i<=16;i++)
            {
                var next=Flight(eye.position,target,i/16f);
                if(Physics.Linecast(prev,next,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return false;
                prev=next;
            }
            return focus.ClearTo(target);
        }
    }
    public sealed partial class HeldGear
    {
        internal float windup,snap,strain;
        internal bool lineOut;
        internal Vector3 bob;
        Transform tip,lure,ring;
        LineRenderer thread;
        void RodModel(GameObject go)
        {
            var a=new Craft();
            a.Rod(back*.21f,forward*.18f,.021f,0xbc8851);
            a.Rod(back*.21f,back*.17f,.022f,0x252830);
            a.Rod(forward*.15f,forward*.88f,.009f,0x26413f);
            for(int j=0;j<5;j++) a.Rod(forward*(.17f+j*.16f),forward*(.19f+j*.16f),.011f,0xd7a451);
            var hub=down*.085f+forward*.085f;
            a.Rod(forward*.065f,hub,.012f,0x292828);
            a.Rod(hub+back*.04f,hub+forward*.045f,.045f,0x383735);
            a.Rod(hub,hub+forward*.038f,.047f,0xc69049);
            a.Rod(hub,hub+left*.092f,.009f,0xd4c7a1);
            a.Rod(hub+left*.092f,hub+left*.092f+back*.055f,.013f,0x252830);
            ShowMesh(go,a.f.Finish("Travel rod"),plain);
            tip=Part("Flexible tip",go.transform).transform;
            tip.localPosition=forward*.873f;
            a=new Craft();
            ForestForms.Limb(a.f,zero,forward*.93f,.008f,.0035f,ForestForms.Paint(0x223639),8);
            a.Rod(forward*.88f,forward*.93f,.005f,0xe37729);
            ShowMesh(tip.gameObject,a.f.Finish("Tip"),plain);
            thread=go.AddComponent<LineRenderer>();thread.sharedMaterial=plain;
            thread.positionCount=13;thread.startWidth=.0025f;thread.endWidth=.009f;
            thread.startColor=thread.endColor=new Color(.76f,.8f,.67f);
            lure=Part("Spinner",go.transform).transform;
            a=new Craft();a.Oval(zero,new Vector3(.023f,.057f,.023f),0xff6626,8);
            a.Rod(down*.012f,up*.014f,.024f,0xffefc0);
            a.Rod(down*.047f,down*.084f,.003f,0x333431);
            ShowMesh(lure.gameObject,a.f.Finish("Spinner"),plain);
            ring=Part("Ripples",go.transform).transform;
            a=new Craft();a.Hoop(0,.43f,.008f,0xd2e8df);
            ShowMesh(ring.gameObject,a.f.Finish("Rise"),plain);
        }
        void RodPose()
        {
            var rod=models[Gear.Rod].transform;
            rod.SetLocalPositionAndRotation(new Vector3(.132f,-.164f-(1-lift)*.55f,.356f),
                Quaternion.Euler(-18-49*windup+18*snap-8*strain,-6,0));
            tip.localRotation=Quaternion.Euler(4+strain*28+snap*16,0,0);
            if(LandPose(rod)) return;
            arms.Attach(rod,false,TrailArms.Grip.Torch,zero,Quaternion.Euler(0,0,81));
            arms.Attach(rod,true,TrailArms.Grip.Torch,new Vector3(-.094f,-.085f,.051f),Quaternion.Euler(0,0,-71));
            var end=tip.TransformPoint(forward*.93f);
            lure.position=lineOut?bob:end+down*.46f;
            ring.gameObject.SetActive(lineOut && (strain>.05f || snap>.01f));
            ring.position=bob;ring.rotation=Quaternion.identity;ring.localScale=one*(.15f+Repeat(Time.time*1.65f,1));
            for(int i=0;i<=12;i++)
            {
                float u=i/12f;
                thread.SetPosition(i,Vector3.Lerp(end,lure.position,u)+down*(.34f*u*(1-u)*(1-strain)));
            }
        }
    }
}
