Shader "Lumen/RiverPaths"
{
    Properties { _Wear("Observed foot traffic", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_Wear);
            SAMPLER(sampler_Wear);
            struct Input { float4 position:POSITION; float3 normal:NORMAL; float4 color:COLOR; };
            struct Output { float4 position:SV_POSITION; float3 world:TEXCOORD0; half3 color:COLOR; float tag:TEXCOORD1; };
            float2 WearUV(float3 world) { return (world.xz+float2(37.5,22.5))/float2(75,99); }
            Output Vert(Input v)
            {
                Output o;
                o.world=TransformObjectToWorld(v.position.xyz);
                o.tag=round(v.color.a*255);
                if(o.tag==1)
                {
                    float traffic=SAMPLE_TEXTURE2D_LOD(_Wear,sampler_Wear,WearUV(o.world),0).r;
                    o.world.y=lerp(o.world.y,-.028,saturate(traffic*1.65));
                }
                o.position=TransformWorldToHClip(o.world);
                float3 n=TransformObjectToWorldNormal(v.normal);
                half light=saturate(dot(n,normalize(float3(-.72,.88,-.48))));
                o.color=v.color.rgb*(half3(.56,.65,.78)+light*half3(.59,.47,.29)+max(0,n.y)*.07);
                return o;
            }
            half4 Frag(Output i):SV_Target
            {
                float3 ray=i.world-_WorldSpaceCameraPos;
                float dist=length(ray);
                float3 eye=ray/max(dist,.001);
                half3 rgb=i.color;
                if(i.tag>1.5)
                {
                    float2 uv=WearUV(i.world);
                    float grain=frac(52.982*frac(dot(floor(i.world.xz*15),float2(.06711,.00583))));
                    float wear=SAMPLE_TEXTURE2D(_Wear,sampler_Wear,uv).r;
                    wear=saturate(wear*(1.12+.32*grain));
                    half3 earth=lerp(half3(.78,.68,.39),half3(.65,.43,.24),wear);
                    rgb=lerp(rgb,earth,saturate(wear*1.75))*(.96+.08*grain);
                }
                half3 mist=half3(.98,.89,.71);
                rgb=lerp(rgb,mist,smoothstep(8,78,dist)*.92);
                if(dist>100)
                {
                    rgb=lerp(mist,half3(.29,.69,.83),smoothstep(-.05,.55,eye.y));
                    float sun=saturate(dot(eye,normalize(float3(-.3,.32,1))));
                    rgb+=half3(.27,.19,.075)*pow(sun,30)+half3(.4,.42,.3)*smoothstep(.998,.9983,sun);
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                rgb=SRGBToLinear(saturate(rgb));
                #endif
                return half4(rgb,1);
            }
            ENDHLSL
        }
    }
}
