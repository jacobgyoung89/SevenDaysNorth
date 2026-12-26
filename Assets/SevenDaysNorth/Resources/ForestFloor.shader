Shader "SevenDaysNorth/Forest Floor"
{
    Properties { _ShadeRange("Dapple range",Float)=42  _Grain("Grain",2D)="gray"{} _Habitat("Habitat",2D)="black"{} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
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

            sampler2D _Habitat;
            float _ShadeRange;
            half4 _Study;
            half3 _Fill,_Air,_Clay,_Moss,_Stone;
            struct V { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 tint:COLOR; half3 n:TEXCOORD1; };
            V vert(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR)
            {
                V o;
                o.world=TransformObjectToWorld(p);
                o.pos=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(n);
                o.tint=c.rgb;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float2 p=i.world.xz;
                half4 m=tex2D(_Habitat,(p+float2(1000,1000))/2000);
                half3 painted=0;
                UNITY_BRANCH if(_Study.x>0)
                {
                    // Broad washes with a second, rotated stroke. Preserve the authored tread centre.
                    float2 q=float2(p.x*.84+p.y*.53,p.y*.84-p.x*.53);
                    half wash=noiseAt(q*.21);
                    half stroke=noiseAt(q*float2(.52,1.64)+wash*.81);
                    half chips=noiseAt(p*float2(3.1,5.8)+stroke);
                    // Break up broad pools with short, tapered strokes along the grain.
                    half fleck=noiseAt(q*float2(6,17)+float2(stroke,wash));
                    half brush=smoothstep(.37,.67,fleck*.54+chips*.46);
                    half patch=smoothstep(.31,.69,wash*.55+stroke*.45+(brush-.5)*.12);
                    half cut=smoothstep(.19,.71,m.r+(stroke-.5)*.29+(chips-.5)*.16);
                    half bank=smoothstep(.41,.91,m.b+(stroke-.5)*.19);
                    half litter=smoothstep(.55,.81,chips*.41+stroke*.59);
                    half slope=smoothstep(.048,.34,1-normalize(i.n).y+(wash-.5)*.08);
                    half high=smoothstep(20,34,i.world.y);
                    half3 humus=lerp(half3(.094,.053,.028),half3(.22,.107,.039),litter);
                    half3 grass=lerp(_Moss,half3(.31,.295,.084),patch*(1-m.g));
                    half3 floorColor=lerp(humus,grass,smoothstep(.12,.85,patch+.24-m.g*.39-high*.12));
                    half3 track=lerp(_Clay*.72,_Clay*1.04,patch)+litter*.028;
                    track+=half3(.076,.053,.031)*smoothstep(.68,.82,fleck*.62+chips*.38);
                    floorColor=lerp(floorColor,track,cut);
                    floorColor=lerp(floorColor,half3(.265,.219,.166)*(.84+chips*.34),smoothstep(.1,.78,m.a));
                    half3 sand=lerp(half3(.43,.301,.168),half3(.099,.061,.045),smoothstep(.76,.99,m.b));
                    floorColor=lerp(floorColor,sand,bank);
                    half layer=noiseAt(float2(q.x*.19,i.world.y*2.6+wash));
                    floorColor=lerp(floorColor,_Stone*(.68+.52*layer),slope);
                    Light key=GetMainLight();
                    half range=1-smoothstep(_ShadeRange*.56,_ShadeRange,distance(i.world,_WorldSpaceCameraPos));
                    half canopy=smoothstep(.12,.86,m.g+(stroke*.53+chips*.22-.375)*range);
                    half direct=saturate(dot(normalize(i.n),key.direction)*.81+.17);
                    half3 bounce=_Fill*(.83-.24*canopy);
                    half3 rgb=floorColor*(bounce+key.color*direct*(1-.89*canopy)*.79);
                    painted=rgb*(.81+.16*stroke+.22*brush);
                    if(_Study.x>=.999)return half4(BlendDistanceFog(painted,i.pos),1);
                }
                half a=noiseAt(p*.26),b=noiseAt(p*1.25),c=noiseAt(p*5),d=noiseAt(p*24);
                half f=(a+b*.65+c*.42+d*.31)-1.19;
                half trail=smoothstep(.28,.68,m.r+f*.36+(c-.5)*.48);
                half wet=smoothstep(.48,.98,m.b+f*.17);
                half3 moss=lerp(half3(.059,.074,.024),half3(.215,.237,.062),smoothstep(-.4,.48,f));
                half3 earth=lerp(half3(.102,.055,.027),moss,smoothstep(-.46,.13,f+.12-m.g*.34));
                half needles=noiseAt(float2(p.x+p.y,p.y-p.x)*float2(6,42));
                earth+=half3(.13,.057,.013)*smoothstep(.73,.94,needles)*m.g;
                half gravel=smoothstep(.67,.93,d);
                half3 dirt=half3(.30,.166,.073)*(.86+f*.45)+gravel*.054;
                earth=lerp(earth,dirt,trail);
                earth=lerp(earth,half3(.28,.24,.19)*(.77+.48*d+.23*f)+gravel*.13,smoothstep(.1,.74,m.a+f*.15));
                earth=lerp(earth,lerp(half3(.42,.29,.155),half3(.095,.059,.041),smoothstep(.85,1,m.b+f*.1)),wet);
                half cliff=smoothstep(.045,.29,1-i.n.y+f*.052);
                earth=lerp(earth,half3(.18,.113,.075)*(.78+.32*noiseAt(float2(p.x*.54,i.world.y*2))),cliff);
                half proximity=1-smoothstep(_ShadeRange*.6,_ShadeRange,distance(i.world,_WorldSpaceCameraPos));
                half shade=smoothstep(.25,.85,m.g+(b*.36+c*.25-.28)*proximity);
                half3 lit=lerp(half3(1.2,1.05,.81),half3(.31,.42,.53),shade);
                Light sun=GetMainLight();
                half3 base=i.tint*(half3(.42,.47,.55)+saturate(dot(i.n,sun.direction))*sun.color*.65);
                half3 col=earth*lit*(.72+.34*c+.23*d);
                return half4(BlendDistanceFog(lerp(col,painted,_Study.x),i.pos),1);
            }
            ENDHLSL
        }
    }
}
