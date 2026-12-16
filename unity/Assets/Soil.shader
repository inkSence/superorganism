Shader "Superorganism/Soil"
{
    Properties
    {
        _BaseColor("Earth", Color) = (1,1,1,1)
        _BaseMap("Grain", 2D) = "white" {}
        _SurfaceY("Surface height", Float) = 0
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

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.world.xy + i.world.z * float2(0.61, 0.37);
                half lumps = Grain(uv * float2(0.26, 0.39));
                half grit = Grain(uv * 1.31);
                half dust = Grain(uv * 3.9);
                half seams = smoothstep(0.24, 0.54, lumps + 0.16 * (grit - 0.5));
                half minerals = smoothstep(0.70, 0.83, grit) * dust;
                half depth = _SurfaceY - i.world.y + 0.17 * (lumps - 0.5);
                half3 tint = lerp(half3(0.44,0.5,0.41), half3(1.0,0.97,0.91), smoothstep(0,0.42,depth));
                half3 earth = _BaseColor.rgb * tint * (0.49 + 0.29 * seams + 0.31 * grit + 0.25 * dust);
                earth += _BaseColor.rgb * minerals * 0.63;
                // The recorder supplies gallery, wall contact and excavation recess.
                half contact = lerp(1, 0.31, smoothstep(0.08, 0.98, i.relief.y));
                half facing = saturate(dot(normalize(i.normal), half3(0.32,0.62,-0.71)));
                half light = lerp(0.51 + facing * 0.64, contact, i.relief.x);
                return half4(earth * light * (1 - 0.48 * i.relief.z), 1);
            }
            ENDHLSL
        }
    }
}
