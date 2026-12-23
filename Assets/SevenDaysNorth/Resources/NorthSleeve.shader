Shader "SevenDaysNorth/Sleeve"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+90" }
        Pass
        {
            Name "Viewmodel"
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output { float4 pos:SV_POSITION; half3 col:TEXCOORD0; };
            Output vert(float3 p:POSITION, float3 n:NORMAL, half4 c:COLOR)
            {
                Output o;
                o.pos=TransformObjectToHClip(p);
                o.pos.z=lerp(UNITY_NEAR_CLIP_VALUE*o.pos.w,o.pos.z,.025);
                float3 viewN=mul((float3x3)UNITY_MATRIX_V,TransformObjectToWorldNormal(n));
                half key=saturate(.27+.73*dot(viewN,half3(-.46,.79,.40)));
                half rim=pow(1-saturate(viewN.z),3);
                o.col=c.rgb*(half3(.44,.43,.47)+key*half3(.77,.71,.60)+.12*rim);
                return o;
            }
            half4 frag(Output i):SV_Target {return half4(i.col,1);}
            ENDHLSL
        }
    }
}
