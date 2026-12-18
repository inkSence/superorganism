Shader "Superorganism/Brood"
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 local : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half4 color : COLOR;
            };
            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, half4 color : COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(p);
                o.local = p;
                o.normal = TransformObjectToWorldNormal(n);
                o.color = color;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 l = GetMainLight().direction;
                half3 v = normalize(-GetViewForwardDir());
                float3 p = i.local;
                float2 thread = float2(216*p.x + 81*p.y + 4*sin(23*p.z + 11*p.y),
                                       173*p.x - 127*p.y + 3*cos(18*p.z - 23*p.y));
                float2 fibre = sin(thread) * saturate(1 - fwidth(thread) / 3.14);
                half silk = saturate(1 - 2*i.color.a);
                half rim = 1 - saturate(dot(n,v));
                half glint = pow(saturate(dot(n,normalize(l+v))), 28);
                half3 base = i.color.rgb * (.62 + .38 * saturate(dot(n,l)) + .19 * n.y);
                half shade = smoothstep(.01, .16, p.y);
                return half4(base * (1 + .082*(fibre.x + fibre.y)*silk) * (.76 + .24*shade)
                    + .08 * rim*rim + .17 * glint * i.color.a, 1);
            }
            ENDHLSL
        }
    }
}
