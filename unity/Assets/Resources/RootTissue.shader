Shader "Superorganism/RootTissue"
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
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float4 tissue : TEXCOORD2;
            };
            float4 _SectionFront;
            float _SectionWidth;
            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float4 uv : TEXCOORD0)
            {
                Varyings o;
                o.world = TransformObjectToWorld(p);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(n);
                o.tissue = uv;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float depth = dot(float4(i.world, 1), _SectionFront);
                clip(depth);
                if (_SectionWidth > 0) clip(_SectionWidth - depth);
                if (i.tissue.y < 0)
                    return half4(half3(.98,.89,.67) * (.58 + .25 * i.tissue.x - .14 * i.normal.z), 1);
                return half4(RootColour(i.normal, i.tissue), 1);
            }
            ENDHLSL
        }
    }
}
