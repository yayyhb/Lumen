Shader "Lumen/Orbit"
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
            struct Input { float4 position : POSITION; float3 normal : NORMAL; half4 color : COLOR; };
            struct Output { float4 position : SV_POSITION; half3 color : COLOR; };
            Output Vert(Input v)
            {
                Output o;
                o.position=TransformObjectToHClip(v.position.xyz);
                float3 n=TransformObjectToWorldNormal(v.normal);
                half3 tint=v.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                tint=SRGBToLinear(tint);
                #endif
                half sun=saturate(dot(n,normalize(float3(-0.4,0.82,-0.45))));
                half rim=saturate(dot(n,normalize(float3(0.7,0.3,0.9))));
                half3 light=half3(.39,.46,.64)+sun*half3(.82,.74,.57)+rim*half3(.1,.22,.33);
                o.color=tint*lerp(light,half3(1.5,1.5,1.5),v.color.a);
                return o;
            }
            half4 Frag(Output i) : SV_Target { return half4(i.color,1); }
            ENDHLSL
        }
    }
}
