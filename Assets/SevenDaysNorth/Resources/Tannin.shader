Shader "SevenDaysNorth/Tannin"
{
    Properties { _Grain("Current",2D)="gray"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-50" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            sampler2D _Grain;
            half noiseAt(float2 p){ return tex2D(_Grain,p/256).r; }

            struct V {float4 pos:SV_POSITION; float3 world:TEXCOORD0; float2 flow:TEXCOORD1; half4 data:COLOR;};
            V vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR)
            {
                V o;o.world=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.world);
                o.flow=uv;o.data=c;return o;
            }
            half4 frag(V i):SV_Target
            {
                float t=_Time.y;
                float2 p=i.world.xz;
                float2 current=p-float2(.32*t,1.4*t);
                half wave=noiseAt(current*float2(.42,2.1));
                half swell=noiseAt(p*.19-float2(.03,t*.19));
                half fine=noiseAt(current*float2(1.6,5.3)+wave*.23);
                half depth=i.data.b;
                float3 eye=normalize(_WorldSpaceCameraPos-i.world);
                half grazing=pow(saturate(1-abs(eye.y)),3);
                // Broken sky and bank colours follow the view tangent, distorted by cross-current ripples.
                float2 crossFlow=float2(p.x+.48*p.y,p.y-.48*p.x);
                half chop=noiseAt(crossFlow*float2(.64,3.2)+float2(t*.45,-t*.94));
                half reflected=noiseAt(p*.24+float2(wave,chop)*1.16+fine*.53);
                half3 river=lerp(half3(.38,.162,.025),half3(.039,.047,.036),smoothstep(0,.89,depth));
                half3 sky=lerp(half3(.052,.086,.066),half3(.41,.52,.55),smoothstep(.29,.93,reflected*.64+chop*.28+wave*.29));
                river=lerp(river,sky,grazing*.49);
                river+=smoothstep(.64,.85,chop*.62+.38*fine)*.137;
                half boil=1-smoothstep(.12,.98,i.data.a+swell*.39+fine*.27-.32);
                half edge=1-smoothstep(.02,.18,depth);
                half3 cream=half3(1.14,1.02,.83);
                river=lerp(river,cream,saturate(boil*(.49+wave*.69)+edge*fine*.47));
                UNITY_BRANCH if(i.data.r<.001)
                    return half4(BlendDistanceFog(river,i.pos),lerp(.29,.995,saturate(depth*1.7+boil)));
                float x=i.flow.x;
                float y=i.flow.y-10*t;
                half ribbon=noiseAt(float2(x*.27,42.2));
                half band=noiseAt(float2(x*1.12+.25*swell,y*.083));
                half silk=noiseAt(float2(x*3.25+band*.62,y*.24));
                half fall=i.data.g;
                half light=saturate(ribbon*.52+band*.48+silk*.34-.18);
                half3 amber=lerp(half3(.185,.047,.007),half3(.95,.47,.089),light);
                half foam=smoothstep(.63,.91,light+.18*fall+.07*silk);
                foam=max(foam,smoothstep(.59,.99,fall+.29*(fine-.42)));
                half froth=noiseAt(float2(x*2.86+silk*.6,y*1.04));
                half3 sheet=lerp(amber,cream*(.77+.32*band),saturate(foam+(froth-.48)*fall*.58));
                half curtain=i.data.r;
                half3 rgb=lerp(river,sheet,curtain);
                return half4(BlendDistanceFog(rgb,i.pos),lerp(.29,.995,saturate(depth*1.7+curtain+boil)));
            }
            ENDHLSL
        }
    }
}
