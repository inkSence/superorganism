Shader "Superorganism/Soil"
{
    Properties
    {
        _BaseColor("Earth", Color) = (1,1,1,1)
        _BaseMap("Grain", 2D) = "white" {}
        [NoScaleOffset] _Loam("Loam", 2D) = "white" {}
        [Normal][NoScaleOffset] _LoamNormal("Loam relief", 2D) = "bump" {}
        [PerRendererData] _Openings("Section openings", 2D) = "black" {}
        [PerRendererData] _PoreWater("Soil moisture", 2D) = "black" {}
        [PerRendererData] _SectionScale("Section scale", Vector) = (0,0,0,0)
        [NoScaleOffset] _RootMap("Bean roots", 2D) = "black" {}
        _RootOrigin("Root section", Vector) = (0,0,0,0)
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
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_Loam);
            SAMPLER(sampler_Loam);
            TEXTURE2D(_LoamNormal);
            SAMPLER(sampler_LoamNormal);
            TEXTURE2D(_RootMap);
            SAMPLER(sampler_RootMap);
            TEXTURE2D(_Openings);
            SAMPLER(sampler_Openings);
            TEXTURE2D(_PoreWater);
            SAMPLER(sampler_PoreWater);
            CBUFFER_START(UnityPerMaterial)
                float4 _SectionScale;
                float4 _RootOrigin;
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
                float localX : TEXCOORD3;
            };

            Varyings Vert(float3 position : POSITION, float3 normal : NORMAL, float3 relief : TEXCOORD0)
            {
                Varyings o;
                o.world = TransformObjectToWorld(position);
                o.localX = position.x;
                // Break the turf line within one sample, leaving the gallery contours intact.
                if (_SectionScale.w > 0 && position.y == 0)
                {
                    float x = position.x;
                    o.world.y += 0.003 + 0.003 * sin(45 * x) + 0.0035 * sin(174 * x + sin(x * 23));
                }
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(normal);
                o.relief = relief;
                return o;
            }

            half Grain(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a;
            }

            half Air(float2 uv, float level)
            {
                return SAMPLE_TEXTURE2D_LOD(_Openings, sampler_Openings, uv, level).r;
            }

            // Decode the rear wall in millimetres. Filter on screen footprint
            // so that a close view retains tool marks and an overview stays stable.
            float BackWall(float4 cavity)
            {
                float value = (cavity.g * 255 / max(.05, cavity.r) - 128) / 128;
                return 4 * value / max(.12, 1 - abs(value));
            }

            half SectionLight(float2 coords, half gallery, half grain)
            {
                // Sample both sides of the actual cut towards and away from the light.
                float2 uv = float2(0.5, 0) + coords * _SectionScale.xy;
                float2 offset = float2(-1.3, -1.9) * _SectionScale.z * _SectionScale.xy;
                half above = Air(uv + offset, 1.85);
                half below = Air(uv - offset, 1.85);
                half opening = Air(uv, 2.8);
                half lip = saturate(above + below);
                half edge = 1 + (above - below) * 0.47 + lip * (grain - 0.5) * 0.36;
                half inside = (0.17 + 0.42 * opening) * (0.53 + 0.47 * above);
                float footprint = max(fwidth(coords.x), fwidth(coords.y)) / _SectionScale.z;
                float level = clamp(log2(max(1, footprint)), 0, 3);
                float4 cavity = SAMPLE_TEXTURE2D_LOD(_Openings, sampler_Openings, uv, level);
                if (gallery > 0 && cavity.r > .35)
                {
                    float reach = exp2(level) * 1.4;
                    float2 texel = reach * _SectionScale.z * _SectionScale.xy;
                    float4 x = SAMPLE_TEXTURE2D_LOD(_Openings, sampler_Openings, uv + float2(texel.x, 0), level);
                    float4 y = SAMPLE_TEXTURE2D_LOD(_Openings, sampler_Openings, uv + float2(0, texel.y), level);
                    float back = BackWall(cavity);
                    float2 slope = float2(BackWall(x) - back, back - BackWall(y));
                    slope *= smoothstep(.3, .9, float2(x.r, y.r)) * .075 / (reach * _SectionScale.z);
                    float3 wall = normalize(float3(clamp(slope, -2, 2), 1));
                    half lit = saturate(dot(wall, float3(-.48, .64, .60)));
                    half shade = 1 - .34 * smoothstep(.04, .85, cavity.b);
                    inside *= (.68 + .84 * lit) * shade + .14;
                }
                inside += .14 * cavity.a;
                edge *= 1 - .24 * cavity.a;
                float border = uv.y;
                return lerp(edge, inside, gallery) * lerp(1, 0.41, smoothstep(0.95, 1.15, border));
            }

            void SampleSoil(float2 p, out half3 color, out half3 normal, out half grit, out float2 warp)
            {
                // Bend the bedding and blend two scales so no repeat lines follow the grid.
                warp = float2(Grain(p * 0.051), Grain(p * 0.073 + 0.45)) - 0.5;
                float2 uv = p + 0.064 * warp + 0.08 * sin(p.yx * 2.6);
                float2 coarse = uv * float2(0.37, 0.47);
                float2 fine = uv * 0.91 + 0.27;
                half blend = smoothstep(0.27, 0.78, Grain(p * 0.096));
                half3 a = SAMPLE_TEXTURE2D(_Loam, sampler_Loam, coarse).rgb;
                half3 b = SAMPLE_TEXTURE2D(_Loam, sampler_Loam, fine).rgb;
                color = lerp(a, b, 0.18 + 0.59 * blend);
                half3 n1 = UnpackNormal(SAMPLE_TEXTURE2D(_LoamNormal, sampler_LoamNormal, coarse));
                half3 n2 = UnpackNormal(SAMPLE_TEXTURE2D(_LoamNormal, sampler_LoamNormal, fine));
                normal = normalize(lerp(n1, n2, 0.24 + 0.5 * blend));
                grit = Grain(uv * 0.87);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float depth = _SurfaceY - i.world.y;
                float2 p = i.world.xy + i.world.z * float2(0.61, 0.37);
                // Blend orthogonal projections before either becomes edge-on.
                // A single oblique projection collapses into stripes around 59 degrees.
                float across = 0;
                if (_SectionScale.w > 0)
                {
                    p = i.world.xy;
                    across = smoothstep(.49, .85, abs(TransformObjectToWorldDir(float3(0,0,1)).x));
                }
                half3 color, normal;
                half grit;
                float2 warp;
                SampleSoil(p, color, normal, grit, warp);
                if (across > 0)
                {
                    half3 sideColor, sideNormal;
                    half sideGrit;
                    float2 sideWarp;
                    SampleSoil(i.world.zy, sideColor, sideNormal, sideGrit, sideWarp);
                    color = lerp(color, sideColor, across);
                    normal = normalize(lerp(normal, sideNormal, across));
                    grit = lerp(grit, sideGrit, across);
                    warp = lerp(warp, sideWarp, across);
                }
                half light = 0.49 + 0.81 * saturate(dot(normal, half3(-0.49, 0.66, 0.57)));

                float horizon = depth + 0.15 * sin(p.x * 2.7) + 0.22 * warp.x + 0.054 * (grit - 0.5);
                half organic = 1 - smoothstep(0.11, 0.68, horizon);
                half clay = smoothstep(0.72, 1.93, horizon + 0.42 * warp.y);
                half sand = 1 - smoothstep(0.04, 0.29, abs(horizon - 1.43 + 0.27 * warp.y));
                half3 tint = lerp(half3(1.39, 1.08, 0.84), half3(1.14, 0.94, 0.79), clay);
                tint = lerp(tint, half3(0.83, 0.75, 0.63), organic);
                tint += sand * half3(0.22, 0.23, 0.23);
                half3 earth = color * tint * (0.97 + 0.39 * warp.y + 0.18 * (grit - 0.5));
                earth *= _BaseColor.rgb / half3(0.59, 0.405, 0.26);

                half3 patches = 1 - smoothstep(0.09, 0.59, abs(i.world.x - _WetCentres.xyz));
                patches *= _Moisture.xyz;
                half wet = max(patches.x, max(patches.y, patches.z)) * step(1, _WetCentres.w)
                    * (1 - smoothstep(0.04, 0.79, depth + 0.12 * warp.x));
                if (_SectionScale.w > 0)
                {
                    float2 at = float2(.5,0) + float2(i.localX,depth) * _SectionScale.xw;
                    half3 substrate = SAMPLE_TEXTURE2D(_PoreWater, sampler_PoreWater, at).rgb;
                    wet = .66 * substrate.r;
                    earth *= 1 + .26 * (.5 - substrate.g) + .36 * (substrate.b - .5) * (grit - .5);
                }
                earth *= lerp(half3(1,1,1), half3(0.57,0.65,0.74), wet);
                float2 rootUV = (i.world.xy - _RootOrigin.xy) * float2(1,-1) * _RootOrigin.z + float2(.5,0);
                if (_SectionScale.w > 0) rootUV.x = .5 + i.localX * _RootOrigin.z;
                half3 tissue = 0;
                if (all(rootUV >= 0) && all(rootUV <= 1) && i.relief.x < .5 && _RootOrigin.z > 0)
                {
                    float2 at = rootUV + .00022 * (grit - .5);
                    half4 root = SAMPLE_TEXTURE2D(_RootMap,sampler_RootMap,at);
                    half shadow = SAMPLE_TEXTURE2D_LOD(_RootMap,sampler_RootMap,at - .0014,2.4).a;
                    half crust = saturate(.88 + .12 * grit - .04 * normal.x);
                    earth *= (1 - .49 * shadow) * (1 - root.a * crust);
                    tissue = root.rgb * crust * (.93 + .14 * grit);
                }
                earth *= 1 + 0.32 * (1 - smoothstep(0, 0.027, depth));

                if (_SectionScale.w > 0)
                {
                    light *= SectionLight(float2(i.localX, depth), i.relief.x, grit);
                    // Grazing light on the exposed shoulder falls off into the chamber floor.
                    half rim = smoothstep(.05, 1, i.relief.z);
                    light += rim * (.37 + .46 * grit + .27 * rim);
                    earth = lerp(earth, dot(earth, half3(0.3,0.6,0.1)) * half3(1.12,0.96,0.83),
                        0.52 * i.relief.x);
                }
                else
                {
                    // In replay mode, use recorded contact and recess information.
                    half contact = lerp(1, 0.38, smoothstep(0.05, 0.98, i.relief.y));
                    half facing = saturate(dot(normalize(i.normal), half3(0.32,0.62,-0.71)));
                    light *= lerp(0.51 + facing * 0.64, contact, i.relief.x);
                    earth *= lerp(half3(1,1,1), half3(1.19,1.01,0.81) * 0.58, i.relief.z);
                }
                return half4(earth * light + tissue * (.80 + .24 * light), 1);
            }
            ENDHLSL
        }
    }
}
