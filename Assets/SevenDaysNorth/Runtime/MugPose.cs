using UnityEngine;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

namespace SevenDaysNorth
{
    public sealed partial class HeldGear
    {
        Transform spoon,wisp,pourCup,coffee;
        void Tableware(GameObject go,Gear gear)
        {
            bool mug=gear==Gear.Mug;
            ShowMesh(go,(mug?CookArt.Cup(false):CookArt.Dish()).f.Finish(gear.ToString()),plain);
            if(mug)
            {
                var surface=new Craft();
                surface.Drum(.1015f,.05f,.001f,0x502716);
                coffee=Part("Coffee surface",go.transform).transform;
                ShowMesh(coffee.gameObject,surface.f.Finish("Coffee"),plain);
                wisp=Part("Warm coffee",go.transform).transform;
                ShowMesh(wisp.gameObject,CookArt.Steam().f.Finish("Vapour"),plain);
            }
            else
            {
                var s=new Craft();
                s.Rod(zero,right*.159f,.006f,0xb8bbb3);
                s.Oval(zero,new Vector3(.032f,.008f,.022f),0xa7aba3);
                s.Oval(right*.14f,new Vector3(.034f,.006f,.012f),0xb8bbb3);
                s.Drum(.007f,.019f,.016f,0xd6994b);
                spoon=Part("Spoon",go.transform).transform;
                ShowMesh(spoon.gameObject,s.f.Finish("Spoon"),plain);
            }
        }

        void TablePose(int ml)
        {
            var t=models[visible].transform;
            float drop=.46f*(1-SmoothStep(0,1,lift));
            float sip=Action.Window(.07f,.56f)*(1-Action.Window(.73f,.99f));
            if(visible==Gear.Mug)
            {
                Vector3 p=Vector3.Lerp(new Vector3(.084f,-.167f,.32f),new Vector3(0,-.115f,.115f),sip);
                p.y+=.003f*Sin(Time.time*2)-drop;
                t.SetLocalPositionAndRotation(p,Quaternion.Euler(11-45*sip,-12,0));
                arms.Attach(t,false,TrailArms.Grip.Torch,new Vector3(.092f,.054f,0),Quaternion.identity);
                wisp.localPosition=up*(.109f+Repeat(Time.time*.046f,.043f));
                wisp.localScale=one*(.77f+.16f*Sin(Time.time*4));
                wisp.gameObject.SetActive(ml>0 && sip<.55f);
                coffee.gameObject.SetActive(ml>0);
            }
            else
            {
                t.SetLocalPositionAndRotation(new Vector3(-.063f,-.174f-drop,.32f),Quaternion.Euler(14,0,0));
                arms.Attach(t,true,TrailArms.Grip.Page,new Vector3(-.093f,.057f,0),Quaternion.identity);
                spoon.localPosition=Vector3.Lerp(new Vector3(.02f,.093f,0),new Vector3(.063f,.028f,-.201f),sip);
                arms.Pose(false,TrailArms.Grip.Torch,t.localPosition+t.localRotation*(spoon.localPosition+right*.124f),
                    Quaternion.Euler(0,0,78));
            }
        }
    }
}
