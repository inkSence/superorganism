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

            // Cross cell boundaries so blades can overlap and lean into gaps.
            half3 Blades(half3 field, float2 p, float scale, float seed, float blur)
            {
                float x = p.x * scale + seed;
                float y = max(0, p.y) * scale;
                if (y > 5.2) return field;
                float softness = max(blur, fwidth(x) * .65);
                [unroll] for (int j = -2; j <= 2; j++)
                {
                    float id = floor(x) + j;
                    float a = Hash(id), b = Hash(id + 26), c = Hash(id + 73);
                    float cluster = .65 + .35 * sin(id * .82 + seed);
                    float height = .6 + (1.3 + 3.2 * a) * cluster;
                    float t = saturate(y / height);
                    float curve = (b - .5) * (1.8 + 1.6*t) * t;
                    float d = x - id - .5 - (c - .5) * .65 - curve;
                    float width = (.16 + .22 * c) * (1 - t*t);
                    float mask = 1 - smoothstep(width - softness, width + softness, abs(d));
                    float light = saturate(.15 + .35*a + .33*t + .17*d / (width + softness));
                    half3 blade = lerp(half3(.048,.097,.063), half3(.61,.67,.23), light * light);
                    field = lerp(field, blade, mask * saturate(width / softness) * (.42 + .54*cluster));
                }
                return field;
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
                field = Blades(field, p, 6.2, 19, .40);
                field = Blades(field, p, 12, 73, .21);
                field = Blades(field, p, 23, 33, .13);
                return half4(field, 1);
            }
            ENDHLSL
        }
    }
}
