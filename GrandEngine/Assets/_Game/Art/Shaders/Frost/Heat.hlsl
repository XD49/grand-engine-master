// Heat / frost mask: ONE heat source shared by every frost material. Art, 2026-12-02.
// Plan: reports/Art - Frost mask shader plan v01.md. Mechanic: reports/engine-brief/Systems - Radial heat (frost) mechanic.md.
// The globals are set each frame by the game's radial Power field (Coder), the same numbers Power.Covers uses:
//   _HeatR      (N, E, S, W) = each face's heat radius in metres from the engine centre (stage, burn swell, 2 m/s roll-out and
//               blackout creep already in it); a sealed face = 0. Index = Power.FaceOf: 0 = +z, 1 = +x, 2 = -z, 3 = -x.
//   _HeatCentre (x, z, -, -) = the engine centre in world space.
//   _HeatWarmth 0..1 = inside tint only (burn); never moves the line.
//   _HeatBuild  0/1 = build mode (the 1 m grid on warm ground + the orange edge line).
// The rule (must equal the C# check): q = the pixel's quarter (|z| >= |x| ? (z >= 0 ? 0 : 2) : (x >= 0 ? 1 : 3)),
//   s = R[q] - distance; if the next face round (q + 1) is sealed, s = min(s, distance inside the diagonal on that side);
//   same for the previous face (q + 3). Warm (power, build) = s >= 0. The LOOK (v04, director 12-02: "more intuitive") centres
//   the frost fade on the build line: mid tone at s = 0, half the fade inside the build area, half outside. Logic unchanged.
#ifndef GE_HEAT_INCLUDED
#define GE_HEAT_INCLUDED

float4 _HeatR;
float4 _HeatCentre;
float _HeatWarmth;
float _HeatBuild;

static const float2 GE_FaceDir[4] = { float2(0, 1), float2(1, 0), float2(0, -1), float2(-1, 0) };   // (x, z)

int HeatQuarter(float2 p) { return abs(p.y) >= abs(p.x) ? (p.y >= 0 ? 0 : 2) : (p.x >= 0 ? 1 : 3); }

float HeatRAt(int k) { return k == 0 ? _HeatR.x : k == 1 ? _HeatR.y : k == 2 ? _HeatR.z : _HeatR.w; }

// signed metres inside the heat edge (> 0 warm, < 0 frozen); p = world xz
float HeatS(float2 worldXZ)
{
    float2 p = worldXZ - _HeatCentre.xy;
    int q = HeatQuarter(p);
    float R = HeatRAt(q);
    if (R <= 0) return -1000;                                    // a sealed quarter: frozen
    float s = R - length(p);
    float2 d = GE_FaceDir[q], n = GE_FaceDir[(q + 1) & 3];        // n = across, toward the next face
    float u = dot(p, d), w = dot(p, n);
    if (HeatRAt((q + 1) & 3) <= 0) s = min(s, (u - w) * 0.70710678);
    if (HeatRAt((q + 3) & 3) <= 0) s = min(s, (u + w) * 0.70710678);
    return s;
}

// 0..1 frost cover from s (v04, 2026-12-02: the director wants the mid tone on the build line). The fade is centred on s = 0:
// t = 0.5 on the line, 0 at blend/2 m inside, 1 at blend/2 m outside; the big blob noise shifts it by +-wobble/2 m (mean 0).
// A finer noise dissolves the crust in patches (edgeNoise 0 = plain gradient, 0.45 = melting snow with bare patches); with a
// mean n of 0.5 the result is still about 0.5 at t = 0.5, so the mid tone lands on the line. Linear on purpose (a smoothstep made
// the patch edges hard). Light frost inside the line is look only: building and power still follow s >= 0.
float FrostFromS(float s, float blob01, float fine01, float blend, float wobble, float edgeNoise)
{
    float t = saturate((-s - (blob01 - 0.5) * wobble + 0.5 * blend) / max(blend, 0.01));
    float n = saturate(0.35 * blob01 + 0.65 * fine01);
    float a = clamp(edgeNoise, 0, 0.9);
    return saturate((t - a * n) / (1 - a));
}

// 0..1 warmth weight inside: 1 at the engine centre, 0 at the line (for the tint)
float HeatInside(float2 worldXZ, float s)
{
    float R = HeatRAt(HeatQuarter(worldXZ - _HeatCentre.xy));
    return R > 0 ? saturate(s / R) : 0;
}

#endif
