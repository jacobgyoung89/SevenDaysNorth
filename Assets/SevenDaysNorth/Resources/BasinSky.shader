Shader "SevenDaysNorth/BasinSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Pass
        {
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            sampler2D _Grain;
            float3 _LightDir;
            half3 _Zenith,_Air,_Disc;
            half _Cloud,_Detail;
            struct V {float4 pos:SV_POSITION; float3 ray:TEXCOORD0;};
            V vert(float3 p:POSITION)
            {
                V o;o.pos=TransformObjectToHClip(p);o.ray=p;return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 d=normalize(i.ray);
                float2 uv=d.xz/(max(0,d.y)+.21)*float2(.011,.018)+_Time.y*.00023;
                half cloud=tex2D(_Grain,uv).r*.58+tex2D(_Grain,uv*2.83).r*.29+tex2D(_Grain,uv*7).r*.13;
                if(_Detail>.5)cloud+=(tex2D(_Grain,uv*15).r-.5)*.09;
                half mask=smoothstep(.56,.82,cloud+(_Cloud-.4)*.63)*smoothstep(0,.21,d.y);
                half sun=saturate(dot(d,_LightDir));
                half3 sky=lerp(_Air,_Zenith,smoothstep(-.04,.68,d.y));
                sky=lerp(sky,_Air*(.91+.23*cloud)+.13*_Disc,mask);
                sky+=_Disc*(pow(sun,12)*.16+pow(sun,180)*.27+smoothstep(.99969,.99992,sun))*(1-mask)*(1-_Cloud);
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
