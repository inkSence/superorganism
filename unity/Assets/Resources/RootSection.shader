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

            float _HalfDepth;
            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
                float4 tissue : TEXCOORD1;
                float3 section : TEXCOORD2;
            };

            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float4 uv : TEXCOORD0, float3 axis : TEXCOORD1)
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
                o.normal = TransformObjectToWorldNormal(n);
                o.tissue = uv;
                o.section = float3(p.z, TransformObjectToWorld(float3(axis.x, 0, axis.y)).z,
                                   axis.z * length(TransformObjectToWorldDir(float3(1,0,0), false)));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                // Test the whole root cross section, including thick axes straddling both planes.
                float depth = _HalfDepth > 0 ? abs(i.section.y) - i.section.z : abs(i.section.x);
                if (_HalfDepth > 0) clip(_HalfDepth - depth);
                half coverage = _HalfDepth > 0 ?
                    .98 - .84 * smoothstep(.70 * _HalfDepth, _HalfDepth, depth) :
                    .98 - .65 * smoothstep(.015,.14,depth);
                half3 pigment = RootColour(i.normal, i.tissue);
                return half4(pigment * coverage, coverage);
            }
            ENDHLSL
        }
    }
}
