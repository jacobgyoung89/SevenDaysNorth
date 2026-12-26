Shader "SevenDaysNorth/MillLetter"
{
    Properties { _MainTex("Lettering",2D)="white"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            sampler2D _MainTex;
            struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
            V vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR)
            {V o;o.p=TransformObjectToHClip(p);o.uv=uv;o.c=c;return o;}
            half4 frag(V i):SV_Target
            {return half4(i.c.rgb,i.c.a*tex2D(_MainTex,i.uv).a);}
            ENDHLSL
        }
    }
}
