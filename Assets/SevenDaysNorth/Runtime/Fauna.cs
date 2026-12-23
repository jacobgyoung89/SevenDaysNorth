using UnityEngine;
using static UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace SevenDaysNorth
{
    public enum WildKind { Whitetail, Squirrel, Loon, Moose, Bear }
    public enum BehaviourMode { Idle, Resting, Foraging, Traveling, Drinking, Alert, Investigating, Retreating, Fleeing, Recovery, Cautious, Diving }
    [System.Flags] public enum Habitat { Woods=1, Clearing=2, Shore=4, Shallows=8, Marsh=16, Sky=32, Rock=64, Lake=128, River=256 }
    [System.Serializable] public class AnimalProfile
    {
        public WildKind kind;
        public Habitat habitat;
        public float speed,range,chance,start=5,end=21,hearing=1,sight=1,caution=1,feed=.45f,rest=.15f,callSeconds=35,stride=1;
        [Min(1)] public int group,populationLimit=1;
        [Min(0)] public float minimumSeparation=3,minimumPlayerDistance=15;
        [Range(0,.55f)] public float wadeDepth;
        public WildlifeSounds sounds=new WildlifeSounds();
        public GameObject evidencePrefab;
        public bool aquatic;
        [Min(.1f)] public float radius=.67f, stoppingDistance=.14f, acceleration=3, turnRate=115;
        [Min(0)] public float personalSpace=.22f;
        [Min(.1f)] public float shoreBuffer=1.35f;
        [Min(.08f)] public float turnRadius=.66f;
        [Range(0,12)] public float headingDeadZone=4;
        [Min(.5f)] public float playerSpace=5,hearingRange=17;
        [Range(30,330)] public float fieldOfView=210;
        [Range(1,100)] public float cautiousAt=18,alertAt=40,avoidAt=68;
        [Min(.1f)] public float decay=9;
        public AnimalProfile(WildKind k,Habitat h,float pace,float distance,float odds,int count=1)
        { kind=k; habitat=h; speed=pace; range=distance; chance=odds; group=populationLimit=count;
            switch(k)
            {
                case WildKind.Loon: turnRadius=.39f;playerSpace=4;hearingRange=12;aquatic=true; radius=.49f; turnRate=82; acceleration=1.2f; break;
                case WildKind.Squirrel: turnRadius=.18f;playerSpace=2;hearingRange=8;radius=.19f; turnRate=255; acceleration=6; personalSpace=.09f; break;
                case WildKind.Bear: turnRadius=.88f;playerSpace=7;hearingRange=24;fieldOfView=155;radius=.88f; turnRate=83; personalSpace=.38f; break;
                case WildKind.Moose: wadeDepth=.33f; turnRadius=1.12f;playerSpace=8;hearingRange=21;radius=1.13f; turnRate=65; acceleration=2; personalSpace=.58f; stoppingDistance=.26f; break;
            }
        }
    }

    internal sealed class Animal
    {
        public readonly AnimalProfile spec;
        public BehaviourMode mode=BehaviourMode.Idle;
        public Transform root,body,neck;
        readonly Transform[] legs=new Transform[4],shins=new Transform[4];
        readonly Trailhead land;
        Transform[] ears;
        float gait,bow,sink,headYaw;
        internal float look;
        internal Rigidbody blocker;
        internal void SetPose(Vector3 p,Quaternion q)
        {
            root.SetPositionAndRotation(p,q);
        }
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
            // Layer 2 still blocks the controller but excludes aiming and camera rays.
            root.gameObject.layer=LayerMask.NameToLayer("Ignore Raycast");
            float size=root.localScale.x;
            float radius=profile.radius*.59f/size;
            float height=profile.aquatic?.44f:profile.kind==WildKind.Bear?1.02f:1.23f;
            foreach(int sign in new[]{-1,1})
            {
                var c=root.gameObject.AddComponent<CapsuleCollider>();
                c.radius=radius;c.height=Max(height,2*radius);
                c.center=V(0,height*.48f,sign*radius*.66f);
            }
            blocker=root.gameObject.AddComponent<Rigidbody>();
            blocker.useGravity=false;blocker.isKinematic=true;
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
                else if(moose) ForestForms.Limb(a.f,ear,ear+V(s*.116f,.17f,-.07f),.053f,.008f,ForestForms.Paint(coat),7);
                a.Oval(head+V(s*(bear || small?.163f:.097f),.009f,.059f),one*(small?.043f:.023f),dark,7);
                a.Oval(head+V(s*(bear || small?.18f:.112f),.016f,.068f),one*.006f,cream,5);
            }
            neck=Part(body,V(0,.03f,.38f),a);
            if(spec.kind==WildKind.Whitetail)
            {
                ears=new Transform[2];
                for(int i=0;i<2;i++)
                {
                    int side=i==0?-1:1;
                    var ear=new Craft();
                    ForestForms.Limb(ear.f,zero,V(side*.116f,.17f,-.07f),.053f,.008f,ForestForms.Paint(coat),7);
                    ears[i]=Part(neck,head+V(side*.06f,.074f,-.03f),ear);
                }
            }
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
        readonly float rhythm=Random.Range(0f,32f);
        float paceBlend,tilt,bank,dip,lean;
        internal float dive;
        public void Pose(float dt,float speed,bool backing=false)
        {
            bool squirrel=spec.kind==WildKind.Squirrel,bear=spec.kind==WildKind.Bear,moose=spec.kind==WildKind.Moose;
            float t=Time.time+rhythm;
            bool drink=mode==BehaviourMode.Drinking;
            bool feeding=(mode==BehaviourMode.Foraging || drink) && speed<.15f;
            bool watch=mode==BehaviourMode.Cautious || mode==BehaviourMode.Alert || mode==BehaviourMode.Investigating;
            bool scanning=feeding && !drink && Repeat(t,6.7f)<1.4f;
            float nod=Sin(t*(bear?5.2f:3.4f));
            float target=feeding && !scanning?(drink?135:moose?67+nod*14:bear?97+nod*13:122+nod*5):
                watch?-13:8+Sin(t*.78f)*6;
            bow=MoveTowards(bow,target,dt*(watch?185:moose?54:93));
            headYaw=MoveTowards(headYaw,watch?look:Sin(t*1.17f)*(scanning?39:14),dt*(moose?53:85));
            if(spec.aquatic)
            {
                dip=MoveTowards(dip,dive,dt*1.25f);
                neck.localRotation=Quaternion.Euler(8+Sin(t*2.4f)*4+dip*48,headYaw,0);
                body.localPosition=up*(.042f+.012f*Sin(t*3)-SmoothStep(0,.85f,dip));
                body.localRotation=Quaternion.Euler(2*Sin(t*2)+Sin(dip*PI)*36,0,3*Sin(t*3));
                return;
            }
            float leg=squirrel?.42f:bear?.76f:1;
            float scale=root.localScale.x;
            float run=InverseLerp(spec.speed*.86f,spec.speed*2.85f,speed);
            float cycle=(squirrel?1.48f:leg)*Max(.2f,spec.stride)*Lerp(.78f,1.22f,run);
            gait=Repeat(gait+speed*dt/(cycle*scale),1);
            paceBlend=MoveTowards(paceBlend,speed>.02f?1:0,dt*6);
            float bob=Cos(4*PI*gait)*paceBlend;
            float pitch=bear || squirrel?(squirrel?45:54)+bow*(squirrel?.47f:.66f):bow;
            neck.localRotation=Quaternion.Euler(pitch+2*Sin(t*2)+3*bob,headYaw,Sin(t*.86f)*2);
            if(ears!=null)
            {
                for(int i=0;i<2;i++)
                {
                    float flick=Max(0,1-Abs(Repeat(t+i*1.7f,3.85f)-.28f)*7);
                    ears[i].localRotation=Quaternion.Euler(watch?17:3,0,(i==0?1:-1)*(flick*34+Sin(t*2)*4));
                }
            }
            float Slope(Vector3 along)
            {
                Vector3 a=root.position+along*(scale*.36f),b=root.position-along*(scale*.36f);
                return Clamp(Atan2(Northwoods.Ground(a.x,a.z).y-Northwoods.Ground(b.x,b.z).y,scale*.72f)*Rad2Deg,-20,20);
            }
            tilt=MoveTowards(tilt,-Slope(root.forward),dt*54);
            bank=MoveTowards(bank,Slope(root.right),dt*54);
            body.localRotation=Quaternion.Euler(tilt+lean*70+bob*run*3,0,bank+Sin(gait*2*PI)*paceBlend*2);
            sink=MoveTowards(sink,mode==BehaviourMode.Resting?.41f:0,dt*.34f);
            lean=MoveTowards(lean,feeding && !scanning && !squirrel && !bear && (!moose || drink)?.105f:0,dt*.25f);
            float hop=squirrel?.078f*Max(0,Sin(gait*PI*2))*paceBlend:0;
            float breath=Sin(t*(moose?1.74f:2.34f));
            body.localScale=V(1+breath*.012f,1+breath*.005f,1);
            body.localPosition=up*(leg*.82f-lean-sink*(squirrel?.25f:bear?.35f:1)+hop+.006f*breath+(.012f+.023f*run)*bob);
            for(int i=0;i<4;i++)
            {
                // During stance move the foot backwards by the distance covered.
                // The swing returns it to the leading edge on an elevated arc.
                float trot=Min(1,run*3);
                float offset=i%2*.5f+(i>=2?Lerp(.74f,.5f,trot):0);
                if(squirrel) offset=i<2?0:.41f;
                else if(run>.5f) offset=Lerp(offset,(i<2?.12f:.61f)+i%2*.13f,run*2-1);
                float phase=Repeat(gait+offset,1);
                float stance=Lerp(.6f,.37f,run);
                float swing=Clamp01((phase-stance)/(1-stance));
                float z=(phase<stance?stance*.5f-phase:stance*(SmoothStep(0,1,swing)-.5f))*
                    cycle/leg*paceBlend*(backing?-1:1);
                legs[i].localScale=one*leg;
                var hip=legs[i].position;
                float size=scale*leg;
                var foot=hip+root.forward*(z*size);
                float ground=Northwoods.Ground(foot.x,foot.z).y;
                foot.y=ground+hop*scale+size*(.035f+(.105f+.11f*run)*Sin(PI*swing)*paceBlend);
                var offsetLocal=body.InverseTransformDirection(foot-hip)/size;
                z=offsetLocal.z;
                float y=Max(.04f,-offsetLocal.y);
                float reach=Sqrt(y*y+z*z);
                shins[i].localScale=V(squirrel?1.65f:1,Clamp(reach-.39f,.4f,.56f)/.4f,squirrel?1.65f:1);
                float bend=Acos(Clamp01(reach/.79f))*Rad2Deg*(i<2?1:-1);
                legs[i].localRotation=Quaternion.Euler(-Atan2(z,y)*Rad2Deg-bend,0,0);
                shins[i].localRotation=Quaternion.Euler(2*bend,0,0);
            }
        }
    }
}
