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
            #include "BeanRootLight.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
                float4 tissue : TEXCOORD1;
                half depth : TEXCOORD2;
            };

            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float4 uv : TEXCOORD0)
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
                o.tissue = uv;
                o.depth = abs(p.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half coverage = .98 - .65 * smoothstep(.015,.14,i.depth);
                return half4(RootColour(i.normal, i.tissue) * coverage, coverage);
            }
            ENDHLSL
        }
    }
}
