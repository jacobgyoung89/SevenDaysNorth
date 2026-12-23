Shader "SevenDaysNorth/Facets"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "FacetsForward"
            Tags { "LightMode"="UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            // Core defines VertexPositionInputs before the lighting and fog helpers use it.
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            float _NorthNight;
            float4 _CampGlow;
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half3 tint : TEXCOORD0;
            };

            Varyings vert(float3 positionOS : POSITION, float3 normalOS : NORMAL, half4 tint : COLOR)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                Light sun = GetMainLight();
                half diffuse = saturate(dot(TransformObjectToWorldNormal(normalOS), sun.direction));
                output.tint = tint.rgb * (half3(.42, .47, .55)*lerp(1,half3(.105,.16,.29),_NorthNight) + diffuse * sun.color * .65);
                if(_CampGlow.w>0) {
                    float3 v=TransformObjectToWorld(positionOS)-_CampGlow.xyz;
                    output.tint+=tint.rgb*half3(1,.32,.043)*_CampGlow.w*3/(.45+dot(v,v)*2);
                }
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(BlendDistanceFog(input.tint, input.positionCS), 1);
            }
            ENDHLSL
        }
    }
}
