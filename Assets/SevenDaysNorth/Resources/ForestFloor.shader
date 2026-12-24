Shader "SevenDaysNorth/Forest Floor"
{
    Properties { _Grain("Grain",2D)="gray"{} _Habitat("Habitat",2D)="black"{} }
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
                half4 m=tex2D(_Habitat,(p+float2(170,834))/320);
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
                earth=lerp(earth,lerp(half3(.42,.29,.155),half3(.095,.059,.041),smoothstep(.85,1,m.b+f*.1)),wet);
                half cliff=smoothstep(.045,.29,1-i.n.y+f*.052);
                earth=lerp(earth,half3(.18,.113,.075)*(.78+.32*noiseAt(float2(p.x*.54,i.world.y*2))),cliff);
                half shade=smoothstep(.25,.85,m.g+b*.36+c*.25-.28);
                half3 lit=lerp(half3(1.2,1.05,.81),half3(.31,.42,.53),shade);
                Light sun=GetMainLight();
                half3 base=i.tint*(half3(.42,.47,.55)+saturate(dot(i.n,sun.direction))*sun.color*.65);
                half3 col=lerp(base,earth*lit*(.72+.34*c+.23*d),m.a);
                return half4(BlendDistanceFog(col,i.pos),1);
            }
            ENDHLSL
        }
    }
}
