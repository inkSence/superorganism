Shader "Superorganism/RootSection"
{
    SubShader
    {
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
                half3 tissue : TEXCOORD1;
            };

            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
            {
                Varyings o;
                p = TransformObjectToWorld(p);
                float z = .5 + p.z;
                #if UNITY_REVERSED_Z
                    z = 1 - z;
                #endif
                o.position = float4(p.x * 2, -p.y * 2 - 1, z, 1);
                #if UNITY_UV_STARTS_AT_TOP
                    o.position.y *= -1;
                #endif
                o.normal = n;
                o.tissue = half3(uv, abs(p.z));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half light = .5 + .52 * saturate(dot(n,half3(-.43,.47,-.77)));
                half fresh = saturate(.18 + .19 * i.tissue.y + i.tissue.x);
                half3 pigment = lerp(half3(.70,.483,.275), half3(1,.928,.715), fresh);
                half coverage = .94 - .52 * smoothstep(.015,.14,i.tissue.z);
                return half4(pigment * light * coverage, coverage);
            }
            ENDHLSL
        }
    }
}
