Shader "SevenDaysNorth/Gear"
{
    Properties
    {
        _MainTex ("Print", 2D)="white" {}
        _Marker ("Position", Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+90" }
        Pass
        {
            Name "Equipment"
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _Marker;
            CBUFFER_END
            struct Output { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half3 tint : TEXCOORD1; };
            Output vert(float3 p:POSITION,half4 tint:COLOR,float2 uv:TEXCOORD0)
            {
                Output o;
                o.pos=TransformObjectToHClip(p);
                // Compress depth into the near slice, keeping the gear's own depth ordering.
                o.pos.z=lerp(UNITY_NEAR_CLIP_VALUE*o.pos.w,o.pos.z,.025);
                o.uv=uv;
                o.tint=tint.rgb;
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                half3 rgb=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb*i.tint;

                if(_Marker.z>0)
                {
                    float d=length((i.uv-_Marker.xy)*float2(832,672));
                    if(d<10) rgb=d<7?half3(.82,.04,.01):half3(1,1,1);
                }
                return half4(rgb,1);
            }
            ENDHLSL
        }
    }
}
