Shader "Superorganism/Soil"
{
    Properties
    {
        _BaseColor("Earth", Color) = (1,1,1,1)
        _BaseMap("Grain", 2D) = "white" {}
        [NoScaleOffset] _Loam("Loam", 2D) = "white" {}
        [Normal][NoScaleOffset] _LoamNormal("Loam relief", 2D) = "bump" {}
        [PerRendererData] _Openings("Section openings", 2D) = "black" {}
        [PerRendererData] _SectionScale("Section scale", Vector) = (0,0,0,0)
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
            TEXTURE2D(_Openings);
            SAMPLER(sampler_Openings);
            CBUFFER_START(UnityPerMaterial)
                float4 _SectionScale;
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

            // Elongated roots fork below the actual plants. The mesh clips them at voids.
            half Roots(float x, float depth, half grit)
            {
                float3 d = depth * float3(1.09, 0.91, 1.37);
                float3 phase = float3(0, 3.6, 1.2);
                float3 stem = x - _WetCentres.xyz + d * (0.086 * sin(6 * d + phase)
                    + 0.033 * sin(19 * d + phase) + 0.012 * sin(41 * d));
                float3 split = max(d - 0.11, 0);
                float3 fork = stem + split * float3(0.52, -0.55, 0.65) + 0.014 * sin(32 * split);
                float3 side = stem - max(d - 0.24, 0) * float3(0.68, -0.76, 0.37);
                float aa = max(fwidth(x) * 0.65, 0.0007);
                float3 width = max((0.012 - d * 0.014) * (0.75 + 0.5 * grit), 0);
                float3 dist = min(abs(stem) - width, min(abs(fork) - 0.48 * width,
                    abs(side) - 0.32 * width));
                half3 mask = (1 - smoothstep(-aa, aa, dist)) * (1 - smoothstep(0.44, 0.84, d));
                return max(mask.x, max(mask.y, mask.z)) * step(1, _WetCentres.w);
            }

            half Air(float2 uv, float level)
            {
                return SAMPLE_TEXTURE2D_LOD(_Openings, sampler_Openings, uv, level).r;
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
                float border = max(abs(uv.x - 0.5) * 2, uv.y);
                return lerp(edge, inside, gallery) * lerp(1, 0.41, smoothstep(0.95, 1.15, border));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float depth = _SurfaceY - i.world.y;
                float2 p = i.world.xy + i.world.z * float2(0.61, 0.37);
                // Bend the bedding and blend two scales so no repeat lines follow the grid.
                float2 warp = float2(Grain(p * 0.051), Grain(p * 0.073 + 0.45)) - 0.5;
                float2 uv = p + 0.064 * warp + 0.08 * sin(p.yx * 2.6);
                float2 coarse = uv * float2(0.37, 0.47);
                float2 fine = uv * 0.91 + 0.27;
                half blend = smoothstep(0.27, 0.78, Grain(p * 0.096));
                half3 a = SAMPLE_TEXTURE2D(_Loam, sampler_Loam, coarse).rgb;
                half3 b = SAMPLE_TEXTURE2D(_Loam, sampler_Loam, fine).rgb;
                half3 color = lerp(a, b, 0.18 + 0.59 * blend);
                half3 n1 = UnpackNormal(SAMPLE_TEXTURE2D(_LoamNormal, sampler_LoamNormal, coarse));
                half3 n2 = UnpackNormal(SAMPLE_TEXTURE2D(_LoamNormal, sampler_LoamNormal, fine));
                half3 normal = normalize(lerp(n1, n2, 0.24 + 0.5 * blend));
                half light = 0.49 + 0.81 * saturate(dot(normal, half3(-0.49, 0.66, 0.57)));

                half grit = Grain(uv * 0.87);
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
                earth *= lerp(half3(1,1,1), half3(0.57,0.65,0.74), wet);
                if (depth < 1)
                {
                    half roots = Roots(i.world.x + 0.012 * (grit - 0.5), depth, grit);
                    earth = lerp(earth, half3(0.58,0.41,0.24) * (grit * 0.45 + 0.67),
                        roots * (1 - i.relief.x) * 0.88);
                    earth *= 1 + 0.32 * (1 - smoothstep(0, 0.027, depth));
                }

                if (_SectionScale.w > 0)
                {
                    light *= SectionLight(float2(i.world.x, depth), i.relief.x, grit);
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
                return half4(earth * light, 1);
            }
            ENDHLSL
        }
    }
}
