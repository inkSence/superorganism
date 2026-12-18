Shader "Superorganism/Cuticle"
{
    Properties
    {
        _Crop("Crop fullness", Range(0,1)) = 0
        _BaseColor("Cuticle", Color) = (0.17,0.15,0.14,1)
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Crop;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 local : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half4 plate : TEXCOORD2;
            };

            Varyings Vert(float3 position : POSITION, float3 normal : NORMAL, half4 plate : COLOR)
            {
                Varyings o;
                float filled = _Crop * smoothstep(.102, .175, -position.z);
                position.xy *= 1 + .15 * filled;
                position.z -= .023 * filled;
                plate.g += .24 * filled * smoothstep(.05,.35,plate.g);
                o.position = TransformObjectToHClip(position);
                o.local = position;
                o.normal = TransformObjectToWorldNormal(normal);
                o.plate = plate;
                return o;
            }

            // Fine, longitudinal surface variation stays attached to each plate.
            float Grain(float3 cell)
            {
                float3 q = frac(floor(cell) * float3(.1031,.11369,.13787));
                q += dot(q, q.yzx + 19.19);
                return frac((q.x + q.y) * q.z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 v = normalize(-GetViewForwardDir());
                Light sun = GetMainLight();
                half3 l = sun.direction;
                half3 h = normalize(v + l);
                half facing = saturate(dot(n,v));
                half exposure = saturate(.35 + .65 * dot(n,l));
                half eye = i.plate.b;
                half3 base = lerp(_BaseColor.rgb, half3(.52,.315,.16), i.plate.g) * i.plate.r;
                base = lerp(base, half3(.072,.062,.060), eye);
                float3 grain = i.local * float3(1450,1450,470);
                grain.xy += grain.z * float2(.56,-.63);
                grain.z += .29 * grain.x - .36 * grain.y;
                float detail = saturate(1.35 - length(fwidth(grain)) * .45);
                float fibre = detail * (Grain(grain) + Grain(grain.yzx * .79) - 1) * .63;
                half gloss = saturate(dot(n,h) + .007 * fibre);
                half sheen = pow(1 - facing, 2.8);
                half3 diffuse = base * (.47 + .71 * exposure) * (1 + .21 * fibre);
                // Diffuse silver pile, narrow reflections on the eyes and a broad
                // cool skylight reflection on the convex dorsal plates.
                half3 reflected = half3(.79,.88,1) * (sheen * (.15 + .09 * exposure)
                    + pow(saturate(dot(n,normalize(half3(-.25,.84,-.47)))), 12) * .17);
                reflected += sun.color * (.065 * pow(gloss, 16) + (.10 + eye * .34) * pow(gloss, 128));
                half3 hair = half3(.43,.39,.33) * (.58 + .53 * exposure);
                return half4(lerp(hair, diffuse + reflected, i.plate.a),1);
            }
            ENDHLSL
        }
    }
}
