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
                float weave = sin(380*p.x + 98*p.y + sin(51*p.z)*5) + cos(303*p.x - 217*p.y);
                half silk = (1 - i.color.a) * saturate(1 - 52*length(fwidth(p)));
                half rim = 1 - saturate(dot(n,v));
                half glint = pow(saturate(dot(n,normalize(l+v))), 28);
                half3 base = i.color.rgb * (.62 + .38 * saturate(dot(n,l)) + .19 * n.y);
                return half4(base * (1 + .051*weave*silk) + .11 * rim*rim + .36 * glint * i.color.a, 1);
            }
            ENDHLSL
        }
    }
}
