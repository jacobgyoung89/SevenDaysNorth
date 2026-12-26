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
                half4 _Study;
                half3 _Fill,_Air;
                sampler2D _Brush;
                float _Wind,_Rigid;
                float4 _Hall;
            #endif
            struct Varyings
            {
                float4 pos : SV_POSITION;
                half3 rgb : TEXCOORD0;
                #if defined(NORTH_CANOPY)
                    float3 stroke : TEXCOORD3;
                    half2 surface : TEXCOORD4;
                #endif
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
                    float shade=tex2Dlod(_Habitat,float4((p.xz+float2(1000,1000))/2000,0,1)).g;
                    float leaves=step(v.color.r*1.03,v.color.g);
                    float sway=sin(_Time.y*1.24+p.z*.41+p.x*.27);
                    float flex=saturate(v.vertex.y*.36)*max(leaves,step(1.6,v.vertex.y)*step(v.color.b*2.4,v.color.r));
                    float gust=sin(p.x*.17+p.z*.12+_Time.y*.73);
                    p.x+=lerp(leaves*sway*clamp(v.vertex.y*.02,0,.085),flex*(gust*.11+sway*.038)*_Wind,_Study.x);
                #endif
                o.pos=TransformWorldToHClip(p);
                half3 n=TransformObjectToWorldNormal(v.normal);
                Light sun=GetMainLight();
                half diffuse=saturate(.23h+.77h*dot(n,sun.direction));
                half3 fill=lerp(half3(.32,.31,.27),half3(.5,.61,.72),n.y*.5+.5);
                o.rgb=v.color.rgb*(fill*lerp(1,half3(.105,.16,.29),_NorthNight)+sun.color*diffuse*.78);
                #if defined(NORTH_CANOPY)
                    o.rgb*=lerp(half3(1.13,1.06,.92),half3(.51,.62,.74),shade*saturate(1-v.vertex.y*.13));
                    o.stroke=v.vertex;
                    o.surface=half2(saturate(1-distance(p,_WorldSpaceCameraPos)/44),saturate((v.vertex.y-1.7)*.66));
                    if(_Study.x>0)
                    {
                        half h=saturate(v.vertex.y*.14);
                        half occlusion=shade*(1-h*.86);
                        half crown=saturate((v.vertex.y-1.7)*.58)*(1-_Rigid);
                        half wrap=saturate(.39+.61*dot(n,sun.direction));
                        wrap=lerp(wrap,.5+.32*n.y+.12*dot(n,sun.direction),crown*.68);
                        half3 ambient=_Fill*(.65+.26*n.y+.16*h);
                        half3 lit=v.color.rgb*(ambient+sun.color*(wrap*.66+.11*h));
                        lit*=1-.46*occlusion;
                        lit+=v.color.rgb*sun.color*crown*.12*saturate(dot(normalize(p-_WorldSpaceCameraPos),sun.direction));
                        half wet=1-smoothstep(.08,1.06,min(abs(p.y-18),abs(p.y-34)));
                        lit*=1-.34*wet*(1-h)*step(-10,p.x);
                        float dist=distance(p,_WorldSpaceCameraPos);
                        half haze=smoothstep(18,146,dist)*saturate((45-p.y)*.041)*_Study.y;
                        o.rgb=lerp(o.rgb,lerp(lit,_Air,haze),_Study.x);
                    }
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
                #if defined(NORTH_CANOPY)
                    // Local coordinates keep paint fixed to moving branches. Use a finer horizontal
                    // grain on sandstone and timber, with dark gaps between sediment beds.
                    UNITY_BRANCH if(_Study.x>0 && i.surface.x>0)
                    {
                        float3 p=i.stroke;
                        float2 uv=float2(p.x+.57*p.z,p.y-.31*p.z+.17*p.x);
                        float2 strata=float2(p.x+p.z,p.y+.065*p.x);
                        if(_Hall.x>0)
                        {
                            // Dry light pools under openings. Project the window bars across
                            // horizontal surfaces, using local coordinates shared by all room parts.
                            float a=abs(p.x), side=_Hall.x-a;
                            half inside=saturate(min(min(p.z,_Hall.y-p.z),side)*2);
                            half slot=abs(frac((p.z+p.x*.36+p.y*.4)/3)-.5);
                            half shaft=(1-smoothstep(.29,.39,slot))*smoothstep(.035,.07,slot);
                            half window=shaft*saturate(1-side*.126)*saturate(1.2-p.y*.29);
                            half door=saturate(1-p.z*.18)*(1-smoothstep(1,1.45+_Hall.w,abs(p.x-p.z*.31)));
                            half gap=_Hall.w*(1-smoothstep(1,1.64,abs(p.z-p.x*.29-10)));
                            half light=saturate(window+door+gap)*saturate(_Study.w*.8);
                            i.rgb*=lerp(1,half3(.51,.57,.67)+light*half3(.84,.69,.43),inside);
                            strata.y+=p.z*.12;
                        }
                        float2 q=lerp(uv*float2(4.6,7.4),strata*float2(3.7,23),_Rigid);
                        half dab=tex2D(_Brush,q/256).r;
                        half tip=tex2D(_Brush,(q*2.24+dab*.91)/256).r;
                        half flake=smoothstep(.52,.74,dab*.61+tip*.39);
                        half weight=i.surface.x*_Study.x;
                        half shade=.81+.22*dab+.25*flake;
                        half seam=1-smoothstep(.18,.36,dab*.82+tip*.18);
                        shade-=_Rigid*seam*.31;
                        i.rgb*=lerp(1,shade,weight);
                        i.rgb+=i.rgb*half3(.18,.13,.045)*weight*flake*i.surface.y*(1-_Rigid);
                    }
                #endif
                return half4(BlendDistanceFog(i.rgb,i.pos),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
