Shader "SevenDaysNorth/River"
{
    Properties
    {
        _Tint ("Water",Color)=(.055,.23,.23,1)
        _Fall ("Curtain",Float)=0
        _Speed ("Speed",Float)=1
        _Effects ("Foam",Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            float _NorthNight;
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            float _Fall,_Speed,_Effects;
            CBUFFER_END
            struct V { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float2 uv:TEXCOORD1; half4 flow:COLOR; };
            V vert(float3 v:POSITION,float2 uv:TEXCOORD0,half4 flow:COLOR)
            {
                V o;
                float3 p=TransformObjectToWorld(v);
                float t=_Time.y;
                if(_Fall<.5) p.y+=flow.g*(.068*sin(p.z*3.4-t*4.6+p.x*1.3)+.026*sin(p.x*5-t*3));
                o.pos=TransformWorldToHClip(p);
                o.world=p;o.flow=flow;o.uv=uv;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float x=i.uv.x, z=i.uv.y;
                float t=_Time.y*_Speed;
                float speed=i.flow.b*8-3;
                float a=x*10+1.5*sin(x*4+z*.8)+sin(z*3+t)*i.flow.a;
                float streak=sin(a+sin(x*18+z*2))+.55*sin(a*1.76);
                float pulse=sin(z*5-t*6+streak*2)+.55*sin(z*9-t*10+x*6);
                float reverse=sin(z*5+t*2+streak*2);
                float curl=lerp(reverse,pulse,smoothstep(-.15,.2,speed));
                float froth=saturate(i.flow.r*_Effects);
                float foam=smoothstep(1.12,1.91,.64*curl+.44*streak+froth*1.19)*froth;
                half3 c=_Tint.rgb;
                if(_Fall>.5)
                {
                    float lace=sin(x*31+sin(z*2-t*5))*.11;
                    foam=saturate(.28+streak*.26+pulse*.14+lace+froth*.55);
                    c*=1+.22*streak;
                }
                else
                {
                    c+=half3(.04,.1,.12)*(.45+(.14+.23*froth)*curl+.075*streak);
                    c+=.16*pow(1-saturate(normalize(_WorldSpaceCameraPos-i.world).y),3);
                }
                c=lerp(c,half3(.84,.94,.89),foam);
                return half4(BlendDistanceFog(c*lerp(1,.24,_NorthNight),i.pos),1);
            }
            ENDHLSL
        }
    }
}
