Shader "SevenDaysNorth/Lake"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "LakeForward"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            float _NorthNight;
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };
            Varyings vert(float3 vertex:POSITION)
            {
                Varyings o;
                o.world=TransformObjectToWorld(vertex);
                o.pos=TransformWorldToHClip(o.world);
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 p=i.world.xz;
                float t=_Time.y;
                float swell=sin(p.x*1.6+p.y*.8+t*.62);
                float eddy=sin(p.y*2.5-p.x*.77+t*.37)+sin(p.x*3.1+p.y*1.4-t*.28);
                p+=float2(eddy,swell)*.123;
                float r=sin(p.x*12+p.y*1.3+t*1.25+swell*2)+sin(p.x*17-p.y*2.1-t*.94+eddy*2);
                r+=.53*sin(p.x*7+p.y*4.4+t*.74+eddy);
                float bank=smoothstep(.48,1.07,length((p-float2(20,6))/float2(12,17))+.028*swell);
                half3 water=lerp(half3(.025,.106,.132),half3(.136,.285,.239),bank);
                half grazing=1-saturate(normalize(_WorldSpaceCameraPos-i.world).y);
                water=lerp(water,half3(.47,.62,.68),.63*grazing*grazing*grazing);
                water+=r*.008+.115*smoothstep(1.96,2.48,r);
                return half4(BlendDistanceFog(water*lerp(1,half3(.08,.13,.26),_NorthNight),i.pos),1);
            }
            ENDHLSL
        }
    }
}
