Shader "Superorganism/Meadow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 coordinates : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.coordinates = TransformObjectToWorld(position).xy - TransformObjectToWorld(float3(0,0,0)).xy;
                return o;
            }

            float Hash(float x)
            {
                return frac(sin(x * 13.41 + 2.71) * 4375.32);
            }

            half Grass(float2 coordinates, float scale, float offset)
            {
                float x = coordinates.x * scale + offset;
                float y = max(coordinates.y, 0) * scale;
                float blade = floor(x);
                float height = 0.6 + 4.5 * Hash(blade);
                float t = saturate(y / height);
                float curve = 0.5 + (Hash(blade + 24) - 0.5) * t * t;
                float width = 0.31 * (1 - t);
                return (1 - smoothstep(width, width + 0.12, abs(frac(x) - curve))) * (1 - t * t);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.coordinates;
                if (p.y < -0.07) return half4(0.19, 0.105, 0.063, 1);
                half3 sky = lerp(half3(0.63,0.69,0.51), half3(0.51,0.68,0.72), saturate(p.y * 1.65));
                // Defocused blades and sunlit gaps far beyond the host stems.
                float haze = .47 + .18*sin(p.x*1.1 + p.y*.53) + .11*cos(p.x*2.7-p.y*.48)
                    + .08*sin(p.y*2.6 + sin(p.x*2.5)) + .07*cos(p.x*4.8 + p.y);
                half3 canopy = lerp(half3(.24,.38,.18),half3(.81,.83,.49),haze);
                sky = lerp(canopy,sky,smoothstep(1.0,11.0,p.y + 2.4*haze));
                float ridge = 0.21 + 0.08 * sin(p.x * 2.9) + 0.045 * sin(p.x * 7.6);
                half3 field = lerp(half3(0.33,0.43,0.28), sky, smoothstep(ridge - 0.12, ridge + 0.12, p.y));
                field = lerp(field, half3(0.21,0.31,0.16), Grass(p, 18, 19));
                field = lerp(field, half3(0.12,0.21,0.075), Grass(p, 27, 73));
                return half4(field, 1);
            }
            ENDHLSL
        }
    }
}
