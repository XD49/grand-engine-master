// FOREST-LOOK-1 (bench): the air between the eye and a point of the forest, shared by the bark and the ground of the look bench.
// Every lever is a global that ForestLook sets each frame; a lever that is off is 0 and its lines do nothing.
// Nothing here knows of one camera or one player: it reads the camera that draws (_WorldSpaceCameraPos).
#ifndef GE_FOREST_AIR_INCLUDED
#define GE_FOREST_AIR_INCLUDED

half4 _GEF_Fog;    // x = 1: the fog thins with height. y = the height over which it thins to 1/e, m. z = the most it may thicken looking down, times. w = TONE STEPS 0..1 (bark only)
half4 _GEF_Mist;   // x = the low moving veil's strength 0..1, y = its height over the snow, m, z = its patches' size, m
float4 _GEF_MistAt; // xy = how far the veil has drifted with the wind so far, m (summed by ForestLook, so a change of wind never makes it jump)
float4 _GEF_Wind;  // xy = where the wind blows TOWARD (unit, world xz), z = its speed m/s, w = the time, s

// The cell is wrapped to 1024 first: the forest lies a kilometre from the world's zero, and a hash of numbers that large loses its low bits and draws stripes.
float GefHash(float2 p) { p -= 1024.0 * floor(p / 1024.0); float3 q = frac(p.xyx * 0.1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
float GefNoise(float2 p)
{
    float2 c = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(GefHash(c), GefHash(c + float2(1, 0)), u.x), lerp(GefHash(c + float2(0, 1)), GefHash(c + 1), u.x), u.y);
}

// how much of the fog's colour lies over this point, 0..1. fogFactor: Unity's own (ComputeFogFactor). overSnowM: the point's height over the snow under it
// (the ground itself: 0). steps: 1 on the bark (the poles step back in tones), 0 on the ground (steps would draw bands across the snow).
half GefFogShare(float fogFactor, float3 posWS, float overSnowM, half steps)
{
    half a = 1.0 - saturate(ComputeFogIntensity(fogFactor));
    float3 ray = posWS - _WorldSpaceCameraPos; float dist = length(ray);
    if (_GEF_Fog.x > 0.5)
    {
        // LOW FOG: the fog is a layer on the ground that thins upward. The share of it a sight line crosses, against a level line at the eye's height (which is 1):
        // a line going up leaves the layer (tree tops and far ridges come clear), a line going down into a hollow crosses more of it.
        float t = ray.y / max(1.0, _GEF_Fog.y);
        float k = abs(t) < 1e-3 ? 1.0 : (1.0 - exp(-t)) / t;
        a = saturate(a * min(k, _GEF_Fog.z));
    }
    if (_GEF_Mist.x > 0.001)
    {
        // THE LOW VEIL: loose snow lifted by the wind, a knee-high moving sheet. Patches drift with the wind; it lies on the snow and is gone a little above it.
        float2 q = (posWS.xz - _GEF_MistAt.xy) / max(0.5, _GEF_Mist.z);
        float n = GefNoise(q) * 0.6 + GefNoise(q * 2.7 + 13.1) * 0.4;
        half veil = smoothstep(0.3, 0.7, n) * exp(-max(0.0, overSnowM) / max(0.05, _GEF_Mist.y)) * saturate((dist - 3.0) / 14.0) * (1.0 - smoothstep(60.0, 140.0, dist)); // not on the far land
        a = saturate(a + (1.0 - a) * veil * _GEF_Mist.x);
    }
    if (steps > 0.5 && _GEF_Fog.w > 0.001)
    {
        // TONE STEPS (a proposal, not nature): the poles gather into four grey planes instead of one even fade
        half s = a * 4.0, fl = floor(s);
        a = lerp(a, (fl + smoothstep(0.3, 0.7, s - fl)) * 0.25, _GEF_Fog.w);
    }
    return a;
}
half3 GefFog(half3 col, float fogFactor, float3 posWS, float overSnowM, half steps)
{
    if (_GEF_Fog.x < 0.5 && _GEF_Mist.x < 0.001 && _GEF_Fog.w < 0.001) return MixFog(col, fogFactor); // every air lever off: Unity's fog, as today
    return lerp(col, unity_FogColor.rgb, GefFogShare(fogFactor, posWS, overSnowM, steps));
}
#endif
