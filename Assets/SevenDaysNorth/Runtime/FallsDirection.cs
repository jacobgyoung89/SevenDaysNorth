using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
using static SevenDaysNorth.ForestForms;

namespace SevenDaysNorth
{
    public sealed partial class ValleyBlockout
    {
        public enum Study { Midday, Morning, GoldenHour, Sunset, Overcast, Night }
        [System.Serializable]
        public class AutumnPalette
        {
            public Color moss=Paint(0x788447), tread=Paint(0xbb8053), sandstone=Paint(0x985d43);
            public Color cedar=Paint(0x245447), birch=Paint(0xe4b544), maple=Paint(0xbd4b29);
            public Color deep=Paint(0x214d59), amber=Paint(0xf4a438), timber=Paint(0x856452);
            [Range(0,2)] public float wind=.75f;
            [Range(0,1)] public float haze=.38f;
        }
        [Header("Upper Falls study")]
        public Study lightStudy;
        public AutumnPalette autumn=new();
        readonly struct LightKey
        {
            public readonly Color sun,sky,horizon,fill;
            public readonly float height,bearing,power,mist,cloud;
            public LightKey(int key,int zenith,int fog,int ambient,float angle,float yaw,float intensity,float depth,float clouds)
            {
                sun=Paint(key);sky=Paint(zenith);horizon=Paint(fog);fill=Paint(ambient);
                height=angle;bearing=yaw;power=intensity;mist=depth;cloud=clouds;
            }
        }
        static readonly LightKey[] Keys={
            new(0xffe2b6,0x407fa3,0xb5c9cc,0xaabed6,44,-37,1.51f,.18f,.4f),
            new(0xffc187,0x608bad,0xf2d6b7,0x9cb1ce,13,-64,1.36f,.84f,.47f),
            new(0xffae63,0x477c9b,0xf3c28e,0xa1adc9,18,51,1.74f,.36f,.28f),
            new(0xff8754,0x454579,0xef9277,0x827fa9,5,76,1.12f,.49f,.51f),
            new(0xe1efff,0x8299a6,0xc1cdd0,0xc3d0d7,34,-32,.46f,.58f,.96f),
            new(0x99bcff,0x08132d,0x293e62,0x384c71,28,32,.19f,.23f,.32f)
        };
        Material studySky,originalSky,fallsWater,drift,wood;
        Light keyLight;
        Color initialSun;
        Quaternion initialAngle;
        float initialPower;
        ColorAdjustments grading;
        Bloom glowStudy;
        Tonemapping mapping;
        float lastBlend=-1;
        Study previousStudy;
        Foliage previousTier;
        void PrepareStudy()
        {
            foamRocks.Clear();
            originalSky=RenderSettings.skybox;
            keyLight=RenderSettings.sun;
            if(keyLight)
            {
                initialSun=keyLight.color;initialAngle=keyLight.transform.rotation;
                initialPower=keyLight.intensity;
            }
            studySky=Surface("BasinSky");
            studySky.SetTexture("_Grain",grain);
            mapping=tone.sharedProfile.Add<Tonemapping>();
            mapping.mode.Override(TonemappingMode.Neutral);
            soil.SetColor("_Moss",autumn.moss.linear);
            soil.SetColor("_Clay",autumn.tread.linear);
            soil.SetColor("_Stone",autumn.sandstone.linear);
            grove.SetFloat("_Wind",autumn.wind);
            lastBlend=-1;
        }
        void RestoreStudy()
        {
            if(!studySky)return;
            if(RenderSettings.skybox==studySky)RenderSettings.skybox=originalSky;
            if(keyLight)
            {
                keyLight.color=initialSun;keyLight.intensity=initialPower;
                keyLight.transform.rotation=initialAngle;
            }
            studySky=null;
        }
        void ApplyStudy(float w)
        {
            var k=Keys[(int)lightStudy];
            RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,k.horizon,w);
            RenderSettings.fogStartDistance=Lerp(RenderSettings.fogStartDistance,23-10*k.mist,w);
            RenderSettings.fogEndDistance*=1-w*k.mist*.21f;
            if(lastBlend==w && previousStudy==lightStudy && previousTier==environment)return;
            lastBlend=w;previousStudy=lightStudy;previousTier=environment;
            var angle=Quaternion.Euler(k.height,k.bearing,0);
            if(keyLight)
            {
                keyLight.transform.rotation=Quaternion.Slerp(initialAngle,angle,w);
                keyLight.color=Color.Lerp(initialSun,k.sun,w);
                keyLight.intensity=Lerp(initialPower,k.power,w);
            }
            RenderSettings.skybox=w>0?studySky:originalSky;
            studySky.SetVector("_LightDir",angle*Vector3.back);
            studySky.SetColor("_Zenith",k.sky.linear);
            studySky.SetColor("_Air",k.horizon.linear);
            studySky.SetColor("_Disc",k.sun.linear*k.power);
            studySky.SetFloat("_Cloud",k.cloud);
            bool low=environment==Foliage.Low,high=environment==Foliage.High;
            studySky.SetFloat("_Detail",high?1:0);
            grading.contrast.value=Lerp(6,3,w);
            grading.saturation.value=Lerp(6,-3,w);
            grading.postExposure.Override(w*(lightStudy==Study.Night?.18f:.09f));
            mapping.active=w>.5f && !low;
            if(glowStudy)glowStudy.intensity.value=Lerp(.12f,low?0:high?.16f:.085f,w);
            var fill=k.fill.linear;
            Apply(soil);Apply(grove);Apply(fallsWater);Apply(wood);Apply(drift);
            void Apply(Material m)
            {
                if(!m)return;
                m.SetVector("_Study",new Vector4(w,autumn.haze*k.mist,low?0:high?2:1,k.power));
                m.SetColor("_Fill",fill);
                m.SetColor("_Air",k.horizon.linear);
            }
        }
    }
}
