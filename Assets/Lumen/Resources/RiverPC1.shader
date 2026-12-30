Shader "Lumen/RiverValley"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct Input { float4 position:POSITION; float3 normal:NORMAL; half4 color:COLOR; };
            struct Output { float4 position:SV_POSITION; float3 world:TEXCOORD0; half3 color:COLOR; };
            Output Vert(Input v)
            {
                Output o;
                o.world=TransformObjectToWorld(v.position.xyz);
                o.position=TransformWorldToHClip(o.world);
                float3 n=TransformObjectToWorldNormal(v.normal);
                half sun=saturate(dot(n,normalize(float3(-.72,.88,-.48))));
                half3 light=half3(.56,.65,.78)+sun*half3(.59,.47,.29)+max(0,n.y)*.07;
                o.color=v.color.rgb*lerp(light,half3(1,1,1),v.color.a);
                return o;
            }
            half4 Frag(Output i):SV_Target
            {
                float3 ray=i.world-_WorldSpaceCameraPos;
                float dist=length(ray);
                float3 eye=ray/max(dist,.001);
                half3 mist=half3(.98,.89,.71);
                half3 rgb=lerp(i.color,mist,smoothstep(8,78,dist)*.92);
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
