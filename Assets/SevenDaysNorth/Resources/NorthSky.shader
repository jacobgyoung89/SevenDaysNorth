Shader "SevenDaysNorth/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            Name "OctoberSky"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float3 vertex:POSITION)
            {
                Varyings o;
                o.pos=TransformObjectToHClip(vertex);
                o.ray=vertex;
                return o;
            }
            float4 _SunPath;
            float _NorthNight;
            float hash(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.103,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float cloud(float2 p)
            {
                float2 a=floor(p), f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                            lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 d=normalize(i.ray);
                float h=saturate(d.y);
                half3 sky=lerp(half3(.59,.625,.57),half3(.104,.301,.516),sqrt(h));
                float2 uv=d.xz/(h+.14)*float2(1.8,3.4)+float2(.007*_Time.y,0);
                float haze=smoothstep(.52,.78,cloud(uv)*.56+cloud(uv*2.75)*.26+cloud(uv*8.3)*.18);
                sky=lerp(sky,half3(.92,.85,.72),haze*.72*smoothstep(.04,.3,h));
                float3 path=_SunPath.w>0?_SunPath.xyz:normalize(float3(.567,.53,-.63));
                float sun=saturate(dot(d,path));
                float gold=saturate(1-abs(path.y)*3);
                sky=lerp(sky,half3(.93,.29,.1),gold*(1-h)*.69);
                sky=lerp(sky,half3(.008,.018,.053)+.07*(1-h),_NorthNight);
                if (_NorthNight>.01) {
                    float2 s=d.xz/(h+.55)*120;
                    float star=step(.992,hash(floor(s)))*(1-smoothstep(.02,.17,length(frac(s)-.5)));
                    sky+=_NorthNight*(star*saturate(h*3)*.75+smoothstep(.999,.9996,dot(d,-path))*.9);
                }
                sky+=half3(1,.68,.32)*(.42*pow(sun,13)+1.4*smoothstep(.9994,.9999,sun));
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
