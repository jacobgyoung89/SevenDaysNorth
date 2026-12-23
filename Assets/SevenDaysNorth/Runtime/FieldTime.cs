using UnityEngine;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class Backpack
    {
        ForestSound soundscape;
        float lastSky=-100,nextSky;
        void SkyTime()
        {
            float diff=Abs(lastSky-State.minutes);
            if(diff<.018f || (diff<3 && Time.unscaledTime<nextSky)) return;
            nextSky=Time.unscaledTime+.085f;
            lastSky=State.minutes;
            float a=(State.minutes+120)*PI/720;
            var path=new Vector3(Cos(a),Sin(a),-.52f).normalized;
            float daylight=SmoothStep(0,1,InverseLerp(-.18f,.23f,path.y));
            float gold=1-Clamp01(Abs(path.y)*3);
            var sun=RenderSettings.sun;
            if(!sun) return;
            sun.transform.rotation=Quaternion.LookRotation(-path);
            sun.color=Color.Lerp(new Color(1,.89f,.74f),new Color(1,.49f,.21f),gold);
            sun.intensity=1.56f*daylight;
            RenderSettings.fogColor=Color.Lerp(new Color(.105f,.15f,.245f),
                Color.Lerp(new Color(.79f,.81f,.78f),new Color(.96f,.58f,.36f),gold),daylight);
            RenderSettings.ambientLight=RenderSettings.fogColor*.65f;
            Shader.SetGlobalVector("_SunPath",new Vector4(path.x,path.y,path.z,1));
            Shader.SetGlobalFloat("_NorthNight",1-daylight);
            soundscape.night=1-daylight;
        }
    }

    public sealed partial class HeldGear
    {
        Material lcd;
        Texture2D digits;
        FieldPaper face;
        int shown=-1;
        void WatchModel(GameObject go)
        {
            var f=new Facets();
            Limb(f,Vector3.left*.052f,Vector3.right*.049f,.044f,.039f,Paint(0x393f31),16);
            Limb(f,Vector3.left*.021f,Vector3.right*.021f,.047f,.045f,Paint(0x282c28),16);
            ShowMesh(go,f.Finish("Woven strap"),plain);
            void Plate(string name,float w,float h,float z,Material mat)
            {
                var part=Part(name,go.transform);
                ShowMesh(part,Sheet(w,h,false),mat);
                part.transform.localPosition=Vector3.back*z;
            }
            face=FieldPaper.WatchFace();
            digits=new Texture2D(160,88,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            lcd=Print(digits);
            var rim=Print(Texture2D.whiteTexture);
            rim.mainTexture=Own(Texture2DForRim());
            Plate("Brass case",.073f,.049f,.047f,rim);
            Plate("LCD",.064f,.036f,.048f,lcd);
        }

        Texture2D Texture2DForRim()
        {
            var t=new Texture2D(1,1);
            t.SetPixel(0,0,Paint(0x967244)); t.Apply(); return t;
        }

        void ReadWatch(TrekState state)
        {
            var t=models[Gear.Watch].transform;
            float up=SmoothStep(0,1,lift);
            t.SetLocalPositionAndRotation(new Vector3(-.19f+.17f*up,-.36f+.345f*up,.31f-.12f*up),
                Quaternion.Euler(15*(1-up),0,32-36*up));
            arms.Attach(t,true,TrailArms.Grip.Torch,new Vector3(.108f,.007f,.025f),Quaternion.identity);
            if(shown==(int)state.minutes) return;
            shown=(int)state.minutes;
            face.UpdateWatch(digits,state.Clock,state.WorldDay);
        }
    }
}
