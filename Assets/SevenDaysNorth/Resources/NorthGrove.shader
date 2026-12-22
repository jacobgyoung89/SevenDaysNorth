Shader "SevenDaysNorth/Grove"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "GroveForward"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            struct Attributes
            {
                float3 vertex : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings { float4 pos : SV_POSITION; half3 rgb : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                float3 p=TransformObjectToWorld(v.vertex);
                o.pos=TransformWorldToHClip(p);
                half3 n=TransformObjectToWorldNormal(v.normal);
                Light sun=GetMainLight();
                half diffuse=saturate(.23h+.77h*dot(n,sun.direction));
                half3 fill=lerp(half3(.32,.31,.27),half3(.5,.61,.72),n.y*.5+.5);
                o.rgb=v.color.rgb*(fill+sun.color*diffuse*.78);
                return o;
            }
            half4 frag(Varyings i):SV_Target { return half4(BlendDistanceFog(i.rgb,i.pos),1); }
            ENDHLSL
        }
    }
}
