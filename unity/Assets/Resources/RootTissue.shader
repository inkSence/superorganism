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

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half2 tissue : TEXCOORD2;
            };
            float _SectionFront;
            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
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
                clip(i.world.z - _SectionFront);
                half3 n = normalize(i.normal);
                half light = .37 + .68 * saturate(dot(n,half3(-.43,.47,-.77)));
                half fresh = saturate(.13 + .22 * i.tissue.y + i.tissue.x);
                half3 colour = lerp(half3(.59,.336,.147), half3(.98,.89,.642), fresh);
                return half4(colour * light, 1);
            }
            ENDHLSL
        }
    }
}
