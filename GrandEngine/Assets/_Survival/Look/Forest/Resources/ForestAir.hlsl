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

// ---- THE GROUND WIND's frame (SnowLook sets these; the blown layer, its sheets and its plumes read them) ----
// The blown snow follows the ONE world wind, direction and strength, live. Its run is SUMMED frame by frame, so a rising wind speeds it up without a jump; and it
// is laid out from the camera's own place, so a turning wind turns the streamers round the eye instead of sweeping them sideways from the world's far zero.
float4 _GES_Run;   // x = how far the blown snow has run so far, m; yz = how far the gusts have travelled (world xz), m; w = how far a local wind's snow has run, m
float4 _GES_Piv;   // xy = this camera's place (world xz); zw = the wind frame's (across, along) at that place
float _GES_LWWall[4]; /* how high each local wind's rim wall stands, 0.4 (source high up) to 1.5 (source low): from LocalWind.HeightM */ float4 _GES_LW[4]; // LOCAL WINDS near this camera (a downwash): xy = the ground under the source (world xz), z = its radius m, w = its strength 0..1 (0 = none)
float2 GesWindFrame(float2 xz) { float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x), r = xz - _GES_Piv.xy; return float2(dot(r, ac), dot(r, wd)) + _GES_Piv.zw; } // x across the wind, y along it
// k = how strong the wind is, 0..1. A fresh wind comes in separate gusts with clear ground between (about a third of the ground at a time); a gale hardly lets up
// (about two thirds). First field run: at 14 m/s the layer showed for 1 s and was gone for 4: a gale does not pause like that.
float GesGustK(float2 xz, float k) { float k2 = k * k; return smoothstep(lerp(0.40, 0.20, k2), lerp(0.68, 0.52, k2), GefNoise((xz - _GES_Run.yz) / 19.0 + 7.7)); }
float GesGust(float2 xz) { return GesGustK(xz, 0.0); } // gusts: patches some 20 m across that travel with the wind; between them the ground is clear
// A DOWNWASH (a rotor's wind hits the ground and spreads): almost still right under the source, strongest at the rim of the disc, fading to nothing at three radii
float GesLocalProf(float rn) { return smoothstep(0.45, 1.0, rn) * (1.0 - smoothstep(1.0, 3.0, rn)); } // the middle is hollow: under the hub the air only presses down
// noise laid round a point and running outward. n = cells round the circle, k = cells per metre outward. Two charts whose seams lie opposite each other, blended: no seam
float GesRadial(float2 d, float r, float n, float k, float run, float seed)
{
    float th = atan2(d.y, d.x) * 0.15915, th2 = atan2(-d.y, -d.x) * 0.15915;
    float a = GefNoise(float2(th * n + seed, (r - run) * k)), b = GefNoise(float2(th2 * n + seed + 57.0, (r - run) * k));
    return lerp(a, b, smoothstep(0.25, 0.45, abs(th)));
}
#ifdef GES_COVER
// BUILDINGS BLOCK THE WIND: SnowLook's map of the blockers over the snow window (same uv as _GES_Map). r = the share of the wind left / 1.25, g = lift at a
// windward face, b = under a roof, a = inside a wall. _GES_CoverOn.x = 0: no blocker near, nobody reads the map, the picture is as before in every pixel.
TEXTURE2D(_GES_Cover); SAMPLER(sampler_GES_Cover); float4 _GES_CoverOn;
float4 GesCover(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_GES_Cover, sampler_GES_Cover, uv, 0); }
/* DEFLECTION: the turn map beside it. rg = the way the air goes there (x, z, packed), b = the height / 8 m of a wall whose top spills snow here, a = the sideways shift of the air's lines (128 = none, 8 steps a metre) */
TEXTURE2D(_GES_Turn);
float4 GesTurn(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_GES_Turn, sampler_GES_Cover, uv, 0); }
float GesShift(float2 uv) { return (SAMPLE_TEXTURE2D_LOD(_GES_Turn, sampler_GES_Cover, uv, 0).a * 255.0 - 128.0) / 8.0; } /* metres to add to "across the wind": the drawn lines then run round a wall instead of being cut off at it */
#endif
#if defined(_GES_LIGHT) && defined(GES_WIND_TEX)
// (Placed after the gusts and the ring's noise on purpose: those stay worked out, so the ground under the sheets keeps the very same gusts.)
// THE CHEAPER WIND (the snow's "light" row): the blown snow's noise is READ from SnowLook's small stored texture instead of worked out. One reading gives the four
// corners (worked out, each corner costs about ten sums). Only the pixel stage of the wind shaders asks for it (they set GES_WIND_TEX).
TEXTURE2D(_GES_Noise);
float GesWindNoiseTex(float2 p)
{
    float2 c = floor(p), f = p - c, u = f * f * (3.0 - 2.0 * f);
    float4 g = GATHER_TEXTURE2D(_GES_Noise, sampler_PointRepeat, (c + 1.0) / 256.0); // x = (0,1), y = (1,1), z = (1,0), w = (0,0)
    return lerp(lerp(g.w, g.z, u.x), lerp(g.x, g.y, u.x), u.y);
}
#define GefNoise GesWindNoiseTex
#endif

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
