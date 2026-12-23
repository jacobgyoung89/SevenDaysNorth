using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public enum WildKind { Whitetail, Squirrel, Loon, Moose, Bear }
    public enum BehaviourMode { Idle, Resting, Foraging, Traveling, Drinking, Alert, Investigating, Retreating, Fleeing }
    [System.Flags] public enum Habitat { Woods=1, Clearing=2, Shore=4, Shallows=8, Marsh=16, Sky=32, Rock=64 }
    [System.Serializable] public class AnimalProfile
    {
        public WildKind kind;
        public Habitat habitat;
        public float speed,range,chance,start=5,end=21,hearing=1,sight=1,caution=1,feed=.45f,rest=.15f,callSeconds=35,stride=1;
        public int group;
        public AnimalProfile(WildKind k,Habitat h,float pace,float distance,float odds,int count=1)
        { kind=k; habitat=h; speed=pace; range=distance; chance=odds; group=count; }
    }

    internal sealed class Animal
    {
        public readonly AnimalProfile spec;
        public BehaviourMode mode=BehaviourMode.Idle;
        public Transform root,body,neck;
        readonly Transform[] legs=new Transform[4],shins=new Transform[4];
        readonly Trailhead land;
        float gait,bow,sink;
        internal Transform Part(Transform parent,Vector3 pivot,Craft art)
        {
            var t=land.Draw(spec.kind.ToString(),art.f,false).transform;
            t.SetParent(parent,false); t.localPosition=pivot;
            return t;
        }
        public Animal(Trailhead world,AnimalProfile profile)
        {
            spec=profile; land=world;
            root=world.Child(profile.kind+" range").transform;
            Build();
        }
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        void Build()
        {
            if(spec.kind==WildKind.Loon){Waterbird();return;}
            bool moose=spec.kind==WildKind.Moose;
            bool bear=spec.kind==WildKind.Bear;
            bool small=spec.kind==WildKind.Squirrel;
            root.localScale=one*(moose?1.57f:small?.19f:1);
            int coat=bear?0x302926:moose?0x594237:small?0xbf5426:0xa26840,cream=0xffe5bd,dark=0x291f1d;
            var a=new Craft();
            if(bear || moose) cream=coat;
            if(bear) a.Oval(V(0,-.126f,0),V(.327f,.353f,.697f),coat,10);
            if(moose) a.Oval(V(0,.118f,.2f),V(.217f,.272f,.34f),coat,9);
            if(small)
            {
                a.Oval(V(0,.27f,-.68f),V(.211f,.48f,.245f),coat,8);
                a.Oval(V(0,.66f,-.49f),V(.211f,.24f,.391f),0xe07836,8);
            }
            a.Oval(zero,V(.202f,.252f,.59f),coat,10);
            a.Oval(V(0,-.11f,0),V(.164f,.163f,.48f),cream,9);
            a.Oval(V(0,.012f,-.418f),V(.212f,.235f,.244f),coat,9);
            if(!bear && !small && !moose) a.Oval(V(0,-.04f,-.642f),V(.08f,.15f,.052f),cream,7);
            if(small) a.Oval(V(0,.038f,-.3f),V(.246f,.284f,.382f),coat,9);
            if(bear) a.Oval(V(0,.006f,.33f),V(.31f,.355f,.37f),coat,10);
            body=Part(root,up*.82f,a);
            a=new Craft();
            ForestForms.Limb(a.f,zero,V(0,.39f,.19f),.184f,.09f,ForestForms.Paint(coat),9);
            var head=V(0,.42f,.23f);
            if(bear || small) a.Oval(V(0,.204f,.09f),V(.18f,.31f,.192f),coat,9);
            if(moose)
            {
                a.Oval(head+V(0,-.083f,.19f),V(.109f,.112f,.15f),0x785c47,9);
                a.Oval(V(0,.115f,.24f),V(.046f,.16f,.049f),dark,6);
            }
            if(bear) a.Oval(head,V(.188f,.177f,.147f),coat,9);
            if(small) a.Oval(head,V(.18f,.188f,.202f),coat,9);
            a.Oval(head,V(.112f,.132f,.158f),coat,9);
            a.Oval(head+V(0,-.087f,.115f),V(.078f,.049f,.122f),cream,8);
            a.Oval(head+V(0,-.045f,.136f),V(.079f,.073f,.133f),coat,8);
            a.Oval(head+V(0,-.059f,.254f),V(.054f,.04f,.045f),dark,7);
            for(int s=-1;s<=1;s+=2)
            {
                var ear=head+V(s*.06f,.074f,-.03f);
                if(moose)
                {
                    var tip=ear+V(s*.328f,.158f,0);
                    a.Rod(ear,tip,.028f,0xaf9167);
                    a.Oval(tip,V(.156f,.077f,.046f),0xba9e77,8);
                    for(int j=0;j<4;j++) a.Rod(tip+right*s*(.058f*j-.08f),tip+V(s*(.09f*j-.081f),.13f+.032f*j,0),.016f,0xcab18e);
                }
                if(bear || small) a.Oval(ear+V(.065f*s,.066f,0),one*(small?.076f:.062f),coat,7);
                else ForestForms.Limb(a.f,ear,ear+V(s*.116f,.17f,-.07f),.053f,.008f,ForestForms.Paint(coat),7);
                a.Oval(head+V(s*(bear || small?.163f:.097f),.009f,.059f),one*(small?.043f:.023f),dark,7);
                a.Oval(head+V(s*(bear || small?.18f:.112f),.016f,.068f),one*.006f,cream,5);
            }
            neck=Part(body,V(0,.03f,.38f),a);
            for(int i=0;i<4;i++)
            {
                a=new Craft();
                ForestForms.Limb(a.f,zero,down*.39f,bear?.156f:small?.115f:.091f,bear?.112f:small?.057f:.036f,ForestForms.Paint(coat),7);
                a.Oval(down*.082f,V(.091f,.18f,.123f),coat,7);
                legs[i]=Part(body,V((i%2==0?1:-1)*(bear?.187f:.117f),0,i<2?.358f:-.4f),a);
                a=new Craft();
                a.Rod(zero,down*.38f,bear?.118f:small?.054f:.029f,bear || small?coat:0x865130);
                a.Oval(V(0,-.399f,.019f),bear || small?V(.093f,.057f,.142f):V(.041f,.034f,.066f),dark,7);
                shins[i]=Part(legs[i],down*.39f,a);
            }
        }
        void Waterbird()
        {
            var a=new Craft();
            a.Oval(zero,V(.137f,.099f,.366f),0x212833,10);
            a.Oval(V(0,-.033f,.15f),V(.13f,.089f,.218f),0xe9e8d4,9);
            for(int s=-1;s<=1;s+=2) for(int i=-3;i<=3;i++)
                a.Oval(V(.091f*s,.066f,i*.045f),V(.014f,.012f,.015f),0xe5e4ce,5);
            body=Part(root,up*.044f,a);
            a=new Craft();
            a.Rod(zero,up*.202f,.062f,0x142427);
            a.Rod(up*.108f,up*.136f,.065f,0xf1ecd6);
            a.Oval(up*.209f,V(.076f,.08f,.106f),0x132128,9);
            ForestForms.Limb(a.f,V(0,.204f,.071f),V(0,.214f,.228f),.028f,0,ForestForms.Paint(0x201d23),6);
            for(int s=-1;s<=1;s+=2) a.Oval(V(.07f*s,.224f,.022f),one*.009f,0xc53e21,6);
            neck=Part(body,forward*.222f,a);
        }
        public void Pose(float dt,float speed)
        {
            bool squirrel=spec.kind==WildKind.Squirrel,bear=spec.kind==WildKind.Bear;
            float leg=squirrel?.42f:bear?.76f:1;
            gait+=speed*dt*6/Max(.1f,spec.stride)/root.localScale.x/(squirrel?1.5f:leg);
            float t=Time.time;
            bool feeding=mode==BehaviourMode.Foraging || mode==BehaviourMode.Drinking;
            bow=MoveTowards(bow,feeding?117:mode==BehaviourMode.Alert?-14:9,dt*115);
            neck.localRotation=Quaternion.Euler(bow+4*Sin(t*2),13*Sin(t*1.4f),0);
            if(spec.kind==WildKind.Loon){body.localPosition=up*(.04f+.012f*Sin(t*3));return;}
            if(spec.kind==WildKind.Bear || spec.kind==WildKind.Squirrel)
                neck.localRotation=Quaternion.Euler((squirrel?46:57)+bow*(squirrel?.48f:.64f),12*Sin(t*2),0);
            sink=MoveTowards(sink,mode==BehaviourMode.Resting?.41f:0,dt*.34f);
            float hop=squirrel?.083f*Max(0,Sin(gait))*Min(speed,1):0;
            body.localPosition=up*(leg*.82f-sink*(squirrel?.25f:bear?.35f:1)+hop+.008f*Sin(2*t)+.014f*Min(speed,1)*Cos(gait*2));
            for(int i=0;i<4;i++)
            {
                float p=gait+(squirrel?(i<2?0:PI):i==0||i==3?0:PI)+(i>=2?.38f:0);
                legs[i].localScale=one*leg;
                var hip=legs[i].position;
                float size=root.localScale.x*leg;
                float swing=Min(1,speed*3);
                float z=.165f*Sin(p)*swing;
                var foot=hip+root.forward*(z*size);
                float ground=Northwoods.Ground(foot.x,foot.z).y;
                float y=(hip.y-ground-hop*root.localScale.x)/size-.035f-.092f*Max(0,Cos(p))*swing;
                // Extend the lower leg slightly when the downhill foot needs extra reach.
                float reach=Clamp(Sqrt(y*y+z*z)-.39f,.4f,.56f);
                shins[i].localScale=V(squirrel?1.65f:1,reach/.4f,squirrel?1.65f:1);
                float bend=Acos(Clamp(Sqrt(y*y+z*z)/.79f,0,1))*Rad2Deg*(i<2?1:-1);
                legs[i].localRotation=Quaternion.Euler(-Atan2(z,y)*Rad2Deg-bend,0,0);
                shins[i].localRotation=Quaternion.Euler(2*bend,0,0);
            }
        }
    }
}
