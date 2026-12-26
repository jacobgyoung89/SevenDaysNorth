Shader "SevenDaysNorth/RiverMist"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half4 _Study;
            half3 _Fill,_Air;
            struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
            V vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR)
            {V o;o.p=TransformObjectToHClip(p);o.uv=uv*2-1;o.c=c;return o;}
            half4 frag(V i):SV_Target
            {return half4(lerp(i.c.rgb,_Air*.84+_Fill*.42,_Study.x),i.c.a*(1+_Study.x*_Study.y)*saturate(1-dot(i.uv,i.uv)));}
            ENDHLSL
        }
    }
}
