Shader "Superorganism/Bean"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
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
                float2 uv : TEXCOORD2;
                half4 pigment : COLOR;
            };

            Varyings Vert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(p);
                o.local = p;
                o.normal = TransformObjectToWorldNormal(n);
                o.uv = uv;
                o.pigment = color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 v = normalize(-GetViewForwardDir());
                // Blade rows wind across the leaf and then back towards its root.
                bool abaxial = dot(v,n) > 0;
                n *= dot(v,n) < 0 ? -1 : 1;
                half3 l = GetMainLight().direction;
                half3 base = i.pigment.rgb;
                half rim = 1 - saturate(dot(n,v));
                half glint = saturate(dot(n,normalize(l+v)));
                bool stipule = i.uv.y < -2.5;
                if (stipule) i.uv.y += 4;
                if (i.uv.y >= 0)
                {
                    float d = abs(i.uv.x);
                    float rib = (i.uv.y - .145*d - .055*d*d)*7 + .25*i.uv.x + .086*sin(i.uv.y*13);
                    float fine = abs(frac(rib + .5)-.5);
                    float veins = (1-smoothstep(.003,.029+fwidth(rib),fine))*(1-smoothstep(.55,1,d));
                    float main = 1 - smoothstep(.01,.038+fwidth(d),d);
                    float tertiary = abs(frac(3*abs(frac(rib)-.5) + d*7 + .27*sin(rib*11))-.5);
                    float net = (1-smoothstep(.01,.08,tertiary))*saturate(1-fwidth(rib)*6);
                    base *= 1 + .21*veins + .62*main + .044*sin(rib*6.28) + .23*d + .092*net;
                    base += half3(.012,.029,.026) * (1-d);
                    base *= .83 + .22*i.uv.y + .023*cos(i.local.x*17 + i.local.z*7);
                    base += half3(.12,.18,.065)*saturate(-dot(l,n))*(1-.38*veins);
                    if (abaxial && !stipule)
                    {
                        base = lerp(base, half3(.43,.58,.41), .22);
                        base += half3(.10,.12,.064) * (veins + main);
                    }
                    if (stipule)
                    {
                        float2 q = float2(i.uv.x * 2.45, (i.uv.y - .4) * 6.7);
                        float edge = length(q) + .043*sin(q.x*9 + q.y*6) + .022*cos(q.y*22);
                        float2 cell = q * 11;
                        float2 jitter = frac(52.982 * frac(dot(floor(cell),float2(.06711,.00583))) * float2(1,3.7));
                        float hairs = 1 - smoothstep(.08,.44,length(frac(cell)-.32-.36*jitter));
                        hairs *= saturate(1-length(fwidth(cell)));
                        float pigment = 1 - smoothstep(.79,1.17,edge + .078*(jitter.x-.5));
                        half3 gland = lerp(half3(.093,.029,.084), half3(.34,.083,.162),saturate(edge*edge));
                        base = lerp(base,gland + half3(.22,.15,.13)*hairs, pigment);
                    }
                }
                else if (i.uv.y < -1.5)
                {
                    float phase = atan2(i.local.x,i.local.z);
                    base = lerp(half3(.66,.594,.353),base,smoothstep(-.10,.45,i.local.y));
                    base *= .95 + .05*cos(phase*27 + .42*i.local.y) + .023*sin(phase*103);
                    base *= .89 + .08*cos(4*phase) + .09*sin(2.4*i.local.y + phase);
                }
                float grain = frac(52.982 * frac(dot(floor(i.local.xy * 371),float2(.06711,.00583))));
                base *= 1 + .085*(grain-.5)*saturate(1-length(fwidth(i.local))*74);
                half light = .61 + .55*saturate(dot(l,n)) + .14*n.y;
                return half4(base * light + (.086*rim*rim + .13*pow(glint,25))*i.pigment.a, 1);
            }
            ENDHLSL
        }
    }
}
