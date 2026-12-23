using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear
    {
        internal Vector3 landing;
        internal Quaternion alignment;
        internal bool handoff;

        void PortableModel(GameObject go,Gear g)
        {
            var a=new Craft();
            switch(g)
            {
                case Gear.Stove: a=CookArt.Burner(); break;
                case Gear.Kettle: a=CookArt.Make(Vessel.Kettle); break;
                case Gear.Pan: a=CookArt.Make(Vessel.Pan); break;
                case Gear.Pot: a=CookArt.Make(Vessel.Pot); break;
                case Gear.Bag: a.Roll(); break;
                case Gear.Pack: a.Rucksack(); break;
                case Gear.Tent:
                    a.Rod(left*.18f,right*.18f,.069f,0xcb6026);
                    foreach(int sign in new[]{-1,1})
                    {
                        a.Oval(right*(sign*.18f),new Vector3(.015f,.069f,.069f),0x963916,8);
                        a.Rod(right*(sign*.079f),right*(sign*.102f),.073f,0x4c3e2e);
                    }
                    break;
                case Gear.Fire:
                    a.Rod(left*.1f,zero,.018f,0xb4481a);
                    a.Rod(zero,right*.102f,.008f,0x867d68);
                    a.Rod(right*.102f,right*.14f,.016f,0x52332a);
                    break;
                case Gear.Wood:
                    for(int j=0;j<3;j++)
                    {
                        var d=new Vector3(0,.034f*Sin(j*2),.029f*Cos(j*2));
                        a.Rod(left*(.186f+.016f*j)+d,right*(.186f+j*.025f)+d,.023f,0x785238+j*0x090303);
                    }
                    break;
            }
            ShowMesh(go,a.f.Finish(g.ToString()),plain);
        }

        void CarryPose(bool inspect,float dt)
        {
            var item=models[visible].transform;
            bool kettle=visible==Gear.Kettle;
            bool pan=visible==Gear.Pan || visible==Gear.Pot;
            bool stove=visible==Gear.Stove;
            bool bag=visible==Gear.Pack;
            float size=bag?.59f:1;
            float y=bag?-.39f:kettle?-.27f:stove?-.242f:pan?-.214f:-.13f;
            Vector3 p=new Vector3(pan?-.114f:kettle?.181f:0,y,.47f);
            zoom=MoveTowards(zoom,inspect?1:0,dt*4);
            p+=up*(zoom*.085f-(1-SmoothStep(0,1,lift))*.61f)+back*(zoom*.087f);
            var rotation=Quaternion.Euler(pan?-7-zoom*11:kettle?10:6,-12+zoom*24,0);
            if(handoff && Action.Busy && Action.Prop==visible)
            {
                float t=Action.Window(.12f,.72f);
                p=Vector3.Lerp(p,transform.InverseTransformPoint(landing),t);
                rotation=Quaternion.Slerp(rotation,Quaternion.Inverse(transform.rotation)*alignment,t);
                if(Action.Committed) { item.localScale=zero; return; }
            }
            item.localScale=one*size;
            item.SetLocalPositionAndRotation(p,rotation);
            for(int i=-1;i<=1;i+=2)
            {
                Vector3 grip=right*(visible==Gear.Bag?.153f:.11f)*i+back*.034f;
                if(kettle) grip=i<0?new Vector3(-.106f,.048f,0):new Vector3(.026f,.252f,0);
                if(stove) grip=new Vector3(i*.084f,.075f,0);
                if(pan) grip=i<0?new Vector3(visible==Gear.Pan?-.152f:-.106f,.025f,0):
                    new Vector3(visible==Gear.Pan?.29f:.247f,visible==Gear.Pan?.075f:.17f,0);
                if(bag) grip=new Vector3(.124f*i,.21f,0);
                if(visible==Gear.Fire) grip.x*=.72f;
                bool handle=(kettle||pan)&&i>0 || visible==Gear.Fire || visible==Gear.Wood;
                arms.Attach(item,i<0,handle?TrailArms.Grip.Torch:TrailArms.Grip.Page,
                    grip,Quaternion.Euler(12,-i*15,handle?79*i:0));
            }
        }
    }
}
