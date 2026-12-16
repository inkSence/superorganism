Shader "Superorganism/Soil"
{
    Properties
    {
        _BaseColor("Earth", Color) = (1,1,1,1)
        _BaseMap("Grain", 2D) = "white" {}
        _SurfaceY("Surface height", Float) = 0
        _WetCentres("Surface patch centres", Vector) = (0,0,0,0)
        _Moisture("Surface patch moisture", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _SurfaceY;
                float4 _WetCentres;
                half4 _Moisture;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 relief : TEXCOORD1;
                half3 normal : TEXCOORD2;
            };

            Varyings Vert(float3 position : POSITION, float3 normal : NORMAL, float3 relief : TEXCOORD0)
            {
                Varyings o;
                o.world = TransformObjectToWorld(position);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(normal);
                o.relief = relief;
                return o;
            }

            half Grain(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a;
            }

            float2 Scatter(float2 cell)
            {
                return frac(sin(float2(dot(cell, float2(127.1, 311.7)),
                    dot(cell, float2(269.5, 183.3)))) * 43758.5453);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.world.xy + i.world.z * float2(0.61, 0.37);
                half lumps = Grain(uv * float2(0.26, 0.39));
                half grit = Grain(uv * 1.31);
                half dust = Grain(uv * 3.9);
                half seams = smoothstep(0.24, 0.54, lumps + 0.16 * (grit - 0.5));
                half minerals = smoothstep(0.70, 0.83, grit) * dust;
                float depth = _SurfaceY - i.world.y;
                float horizon = depth + 0.09 * sin(uv.x * 6.1) +
                    0.039 * sin(uv.x * 17.7) + 0.16 * (lumps - 0.5);
                half3 earth = lerp(half3(0.42,0.39,0.30), half3(1.16,0.99,0.78),
                    smoothstep(0.035,0.21,horizon));
                earth = lerp(earth, half3(0.88,0.82,0.75), smoothstep(0.43,0.82,horizon));
                earth *= _BaseColor.rgb * (0.56 + 0.26 * seams + 0.29 * grit + 0.21 * dust);
                earth += _BaseColor.rgb * minerals * 0.47;

                // Broken mineral fragments sit at stable world positions across mesh updates.
                float2 pebbleCell = uv * float2(9.4,11.1);
                float2 scatter = Scatter(floor(pebbleCell));
                float2 centre = 0.5 + 0.31 * (scatter - 0.5);
                float2 local = (frac(pebbleCell) - centre) * float2(1.1,1.66);
                local.x += local.y * (scatter.y - 0.5);
                float edge = length(local) + 0.03 * (dust - 0.5);
                float radius = 0.081 + 0.16 * scatter.y;
                float aa = max(fwidth(edge), 0.012);
                half stone = (1 - smoothstep(radius - aa, radius + aa, edge)) *
                    step(0.55,scatter.x) * (1 - smoothstep(0.13,0.27,aa));
                earth = lerp(earth, half3(0.37,0.33,0.25) *
                    (0.72 + 0.32 * grit + 0.9 * local.y), stone * 0.85);

                // Root cross-sections are a surface detail and must stay within solid earth.
                float rootBand = uv.x * 3.2;
                float2 rootSeed = Scatter(float2(floor(rootBand), 53.0));
                float rootDepth = max(depth, 0) * (1.36 + rootSeed.y);
                float drift = 0.49 + 0.18 * sin(rootDepth * 6.3 + rootSeed.y * 8.0) * rootDepth;
                float x = frac(rootBand) - drift;
                float branch = abs(x - (rootDepth - 0.17) * (rootSeed.y > 0.5 ? 0.42 : -0.42));
                float rootAA = max(fwidth(rootBand), 0.008);
                half root = 1 - smoothstep(0.027 * saturate(1-rootDepth), rootAA + 0.027, abs(x));
                half rootlet = (1 - smoothstep(0.009, rootAA + 0.013, branch)) *
                    smoothstep(0.17,0.23,rootDepth) * (1 - smoothstep(0.38,0.69,rootDepth));
                half rootMask = step(0.49,rootSeed.x) * smoothstep(0,0.02,depth) *
                    (1 - smoothstep(0.6,0.9,rootDepth)) * (1 - smoothstep(0.05,0.15,rootAA));
                earth = lerp(earth, half3(0.35,0.24,0.13) * (0.77 + grit * 0.43),
                    rootMask * max(root, rootlet * 0.72) * lerp(1,0.44,i.relief.x));

                // The recorder supplies gallery, wall contact and excavation recess.
                half contact = lerp(1, 0.38, smoothstep(0.05, 0.98, i.relief.y));
                half facing = saturate(dot(normalize(i.normal), half3(0.32,0.62,-0.71)));
                half light = lerp(0.51 + facing * 0.64, contact, i.relief.x);
                half3 freshlyCut = lerp(earth, earth * half3(1.19,1.01,0.81), i.relief.z);
                half3 wetPatches = (1 - smoothstep(0.13,0.57,
                    abs(i.world.x - _WetCentres.xyz))) * _Moisture.xyz;
                half wet = max(wetPatches.x,max(wetPatches.y,wetPatches.z)) *
                    (1 - smoothstep(0.06,0.63,depth)) * step(1,_WetCentres.w);
                freshlyCut *= lerp(half3(1,1,1),half3(0.60,0.70,0.76),wet);
                return half4(freshlyCut * light * (1 - 0.42 * i.relief.z), 1);
            }
            ENDHLSL
        }
    }
}
