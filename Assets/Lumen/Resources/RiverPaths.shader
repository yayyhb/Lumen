Shader "Lumen/RiverPaths"
{
    Properties
    {
        _Wear("Observed foot traffic", 2D) = "black" {}
        _Shade("Canopy shade", 2D) = "black" {}
    }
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
            TEXTURE2D(_Shade);
            SAMPLER(sampler_Shade);
            float4 _Plan;
            float _Preview;
            struct Input { float4 position:POSITION; float3 normal:NORMAL; float4 color:COLOR; };
            struct Output { float4 position:SV_POSITION; float3 world:TEXCOORD0; half3 color:COLOR; nointerpolation float tag:TEXCOORD1; };
            float4 _Valley;
            float2 WearUV(float3 world) { return (world.xz+float2(37.5,_Valley.x))/float2(75,_Valley.y); }
            // Vertex tags: 1 meadow, 2 soil, 3 foliage, 4 water, 5 sky, 6 ridge, 7 gravel.
            Output Vert(Input v)
            {
                Output o;
                o.world=TransformObjectToWorld(v.position.xyz);
                o.tag=round(v.color.a*255);
                if(o.tag==5) o.world+=_WorldSpaceCameraPos;
                float breeze=sin(dot(o.world.xz,float2(.78,.32))+_Time.y*1.61)+
                    .43*sin(dot(o.world.xz,float2(1.38,-1.7))+_Time.y*2.39);
                if(o.tag==1)
                {
                    float traffic=SAMPLE_TEXTURE2D_LOD(_Wear,sampler_Wear,WearUV(o.world),0).r;
                    float farFade=smoothstep(19,28,distance(o.world,_WorldSpaceCameraPos));
                    o.world.y-=.53*saturate(traffic*1.6+farFade);
                    o.world.x+=.021*breeze;
                }
                if(o.tag==3) o.world.xz+=float2(.035,.012)*breeze;
                o.position=TransformWorldToHClip(o.world);
                float3 n=TransformObjectToWorldNormal(v.normal);
                half sunlit=saturate(dot(n,normalize(float3(-.72,.88,-.48))));
                half3 light=half3(.60,.71,.83)+sunlit*half3(.58,.46,.24)+max(0,n.y)*.055;
                if(o.tag==1) light=half3(.89,.94,.84)+sunlit*half3(.26,.21,.17);
                o.color=v.color.rgb*light;
                return o;
            }
            float Hash21(float2 p)
            {
                float3 v=frac(p.xyx*float3(.1031,.1030,.0973));
                v+=dot(v,v.yzx+33.33);
                return frac((v.x+v.y)*v.z);
            }
            float Field(float2 p)
            {
                float2 f=frac(p), i=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(Hash21(i),Hash21(i+float2(1,0)),f.x),
                    lerp(Hash21(i+float2(0,1)),Hash21(i+1),f.x),f.y);
            }
            half3 SummerSky(float3 eye)
            {
                float t=saturate(eye.y);
                half3 sky=lerp(half3(.98,.92,.75),half3(.43,.78,.88),smoothstep(-.05,.34,t));
                sky=lerp(sky,half3(.19,.51,.78),smoothstep(.24,.95,t));
                float2 p=eye.xz/(t+.12)*1.76+float2(_Time.y*.003,0);
                float mist=Field(p)*.62+Field(p*2.13)*.26+Field(p*4.7)*.12;
                float puff=smoothstep(.48,.62,mist)*smoothstep(.03,.25,t);
                sky=lerp(sky,lerp(half3(.83,.88,.87),half3(1,.99,.91),smoothstep(.47,.68,mist)),puff);
                float glow=saturate(dot(eye,normalize(float3(-.52,.46,-.53))));
                return sky+half3(.35,.25,.085)*pow(glow,16)+half3(.72,.59,.37)*smoothstep(.9978,.9987,glow);
            }
            half3 Current(float2 p,float3 eye)
            {
                float bank=abs(p.y-27);
                float2 drift=float2(p.x*.9-_Time.y*.55,p.y*5.7);
                float ripple=Field(drift)+.42*Field(drift*2.73+_Time.y*.31);
                half3 rgb=lerp(half3(.09,.49,.58),half3(.28,.74,.66),smoothstep(1.8,4,bank));
                rgb+=half3(.11,.17,.16)*(ripple-.57);
                rgb=lerp(rgb,half3(.59,.82,.86),.52*pow(saturate(1+eye.y),3));
                rgb+=half3(.48,.39,.29)*smoothstep(1.01,1.15,ripple);
                float shore=bank+ripple*.43;
                return lerp(rgb,half3(.86,.95,.84),.77*smoothstep(3.96,4.12,shore));
            }
            half4 Frag(Output i):SV_Target
            {
                float3 ray=i.world-_WorldSpaceCameraPos;
                float dist=length(ray);
                float3 eye=ray/max(dist,.001);
                half3 rgb=i.color;
                float2 p=i.world.xz;
                float2 uv=WearUV(i.world);
                if(i.tag==5) rgb=SummerSky(eye);
                else
                {
                    if(i.tag==4) rgb=Current(p,eye);
                    if(i.tag==7) rgb*=.86+.25*Hash21(floor(p*16));
                    if(i.tag==2)
                    {
                        float grain=Hash21(floor(p*31));
                        float patchiness=.58*Field(p*.24)+.3*Field(p*1.55)+.12*Field(p*7.4);
                        half3 meadow=lerp(half3(.28,.51,.29),half3(.76,.80,.33),smoothstep(.19,.86,patchiness));
                        rgb=meadow*(.94+.10*grain);
                        float sand=abs(p.y-27)-4.5;
                        float damp=1-smoothstep(.35,2.2,sand+.54*Field(p*1.8));
                        rgb=lerp(rgb,half3(.39,.40,.22)*(.86+.26*grain),damp*.67);
                        float sun=Field(p*1.25+float2(.03*_Time.y,0));
                        rgb*=.96+.1*smoothstep(.35,.68,sun);
                        rgb=lerp(half3(.81,.69,.455)*(.92+.13*grain),rgb,smoothstep(.01,.83,sand-.42*patchiness));
                        float traffic=SAMPLE_TEXTURE2D(_Wear,sampler_Wear,uv).r;
                        float road=smoothstep(.997,1,traffic);
                        float wear=saturate(traffic*(1.04+.34*grain+.19*patchiness));
                        half3 earth=lerp(half3(.76,.66,.36),half3(.63,.416,.226),wear);
                        rgb=lerp(rgb,earth*(.89+.10*grain+.12*patchiness),saturate(wear*1.76));
                        rgb=lerp(rgb,half3(.81,.635,.407)*(.9+.12*grain+.11*patchiness)+step(.978,grain)*.095,road);
                        if(_Preview!=0)
                        {
                            float2 relative=p-_Plan.xy;
                            float along=dot(relative,_Plan.zw)/9;
                            float across=length(relative-_Plan.zw*saturate(along));
                            float rim=1-smoothstep(.025,.069,abs(across-.8));
                            rgb=lerp(rgb,_Preview>0?half3(.5,1,.75):half3(1,.41,.21),rim*.93);
                        }
                    }
                    if(i.tag==1 || i.tag==2 || i.tag==4 || i.tag==7)
                    {
                        float shade=SAMPLE_TEXTURE2D(_Shade,sampler_Shade,uv).r;
                        shade*=.64+.53*smoothstep(.22,.7,Field(p*2.7+_Time.y*.044));
                        rgb*=1-shade*half3(.42,.31,.16);
                    }
                    half3 haze=lerp(half3(.67,.81,.84),half3(.96,.91,.76),saturate(.67-2*eye.y));
                    float fog=1-exp2(-.011*max(0,dist-6));
                    rgb=lerp(rgb,haze,fog);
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
