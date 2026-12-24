Shader "SevenDaysNorth/Grove"
{
    Properties { [HideInInspector] _Habitat("Upper Falls shade",2D)="black"{} }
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
            #pragma multi_compile_local _ NORTH_CANOPY
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_local _ NORTH_BEAM_SHADOW
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RealtimeLights.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            float4 _NorthTorch, _CampGlow;
            float3 _NorthOrigin;
            struct Attributes
            {
                float3 vertex : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            float _NorthNight;
            #if defined(NORTH_CANOPY)
                sampler2D _Habitat;
            #endif
            struct Varyings
            {
                float4 pos : SV_POSITION;
                half3 rgb : TEXCOORD0;
                #if defined(NORTH_BEAM_SHADOW)
                    float3 world : TEXCOORD1;
                    half3 beam : TEXCOORD2;
                #endif
            };
            Varyings vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                float3 p=TransformObjectToWorld(v.vertex);
                #if defined(NORTH_CANOPY)
                    float shade=tex2Dlod(_Habitat,float4((p.xz+float2(170,834))/320,0,1)).g;
                    float leaves=step(v.color.r*1.03,v.color.g);
                    float sway=sin(_Time.y*1.24+p.z*.41+p.x*.27);
                    p.x+=leaves*sway*clamp(v.vertex.y*.02,0,.085);
                #endif
                o.pos=TransformWorldToHClip(p);
                half3 n=TransformObjectToWorldNormal(v.normal);
                Light sun=GetMainLight();
                half diffuse=saturate(.23h+.77h*dot(n,sun.direction));
                half3 fill=lerp(half3(.32,.31,.27),half3(.5,.61,.72),n.y*.5+.5);
                o.rgb=v.color.rgb*(fill*lerp(1,half3(.105,.16,.29),_NorthNight)+sun.color*diffuse*.78);
                #if defined(NORTH_CANOPY)
                    o.rgb*=lerp(half3(1.13,1.06,.92),half3(.51,.62,.74),shade*saturate(1-v.vertex.y*.13));
                #endif
                #if defined(NORTH_BEAM_SHADOW)
                    o.world=p;
                    o.beam=0;
                #endif
                if(_CampGlow.w>0) {
                    float3 glow=p-_CampGlow.xyz;
                    o.rgb+=v.color.rgb*half3(1,.32,.043)*_CampGlow.w*3/(.45+dot(glow,glow)*2);
                }
                // Instanced vegetation does not evaluate URP additional lights.
                if (_NorthTorch.w>0)
                {
                    float3 offset=p-_NorthOrigin;
                    float d2=max(dot(offset,offset),.0001);
                    half cone=smoothstep(.932,.982,dot(offset*rsqrt(d2),_NorthTorch.xyz));
                    half3 beam=v.color.rgb*half3(1,.84,.57)*cone*saturate(1-d2/196)*3.2;
                    #if defined(NORTH_BEAM_SHADOW)
                        o.beam=beam;
                    #else
                        o.rgb+=beam;
                    #endif
                }
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                #if defined(NORTH_BEAM_SHADOW)
                    // Day 01 has one punctual light, the torch, at additional index zero.
                    if (_NorthTorch.w>0)
                        i.rgb+=i.beam*SampleAdditionalLightRealtimeShadow(0,i.world,-_NorthTorch.xyz);
                #endif
                return half4(BlendDistanceFog(i.rgb,i.pos),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
