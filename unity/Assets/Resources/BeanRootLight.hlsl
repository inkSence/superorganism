// Both the soil imprint and exposed mesh use the same material coordinates.
half3 RootColour(half3 normal, float4 tissue)
{
    half3 n = normalize(normal);
    half light = .39 + .58 * saturate(dot(n, half3(-.43, .47, -.77)));
    half fresh = saturate(.18 * tissue.y + tissue.x);
    half3 cortex = lerp(half3(.66,.448,.254), half3(.99,.93,.752), fresh);
    float d = tissue.z;
    float angle = tissue.w * 6.2831853;
    float warp = .56 * sin(d * .84 + 2 * angle) + .27 * sin(d * 2.8 - angle);
    float grooves = angle * (17 - 6 * tissue.y) + warp;
    half resolution = 1 - smoothstep(.8, 3.1, fwidth(grooves));
    half grain = .047 * sin(grooves) + .024 * sin(2 * grooves + sin(d));
    half fibres = .034 * sin(5 * angle + .45 * warp + d * .24);
    half sheen = pow(saturate(dot(n, half3(-.29,.21,-.933))), 16);
    return cortex * (light + (1 - tissue.x) * (grain * resolution + fibres))
        + sheen * half3(.081,.069,.048);
}
