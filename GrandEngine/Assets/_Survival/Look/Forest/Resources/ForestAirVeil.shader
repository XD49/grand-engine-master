// FOREST-LOOK-1 (bench, Coder 7): THE AIR. One full-screen layer drawn after the solid world and before the game's own particles. It reads the depth picture, so it
// lies over EVERYTHING solid (wreck, rocks, far land), not only over the forest's two materials, and needs no line in anyone's shader. All of it is graphics-card work:
// one draw call, no script work per pixel. Levers (globals written by ForestLook, all 0 = this object is not even made):
//   _GEF_Air.x  MIST     ground mist with height and depth: thick at the knees, gone above the head, in slow drifting patches
//   _GEF_Air.y  GLOW     a fire lights the air around it: the fog itself glows warm (in-scatter), strongest near the flame
//   _GEF_Air.z  SHAFTS   trunks standing in that glow cut dark rays out of it (needs GLOW)
//   _GEF_Air.w  SNOW     falling snow at three depths that takes the light it falls through (warm near a fire), hidden behind what is nearer
//   _GEF_Air2.x SKY      the overcast sky and the far haze: lightest low at the horizon, a tone greyer overhead
// It needs the camera's depth picture (the PC pipeline asset has it on).
Shader "GE/Survival/Look/ForestAirVeil"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Air"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZTest Always ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "ForestAir.hlsl"

            half4 _GEF_Air, _GEF_Air2;       // see above; Air2.y = the glow's strength per metre of air, z = the shafts' depth, w = night share 0..1
            float4 _GEF_AirSlope;            // xy = the ground's slope under this camera (rise per metre along x and z)
            float4 _GEF_AirMist;             // x = the ground's height under this camera, y = mist height m (falls to 1/e), z = thickness per m at the ground, w = patch size m
            float4 _GEF_AirL0, _GEF_AirL1, _GEF_AirL2, _GEF_AirL3;     // fire lights: xyz place, w = reach m (0 = none)
            float4 _GEF_AirSoft;             // how soft each one's glow is, m (0 = as before)
            half4 _GEF_AirC0, _GEF_AirC1, _GEF_AirC2, _GEF_AirC3;      // their colour times strength (linear)
            float4 _GEF_SunGlow, _GEF_SunGlow2; half4 _GEF_SunGlowCol, _GEF_SunBandCol; // DAY-LOOK-1 (SunPath writes them; all 0 = nothing)
            float4 _GEF_Haze, _GEF_Haze2, _GEF_Haze3; half4 _GEF_HazeCol, _GEF_HazeCool; TEXTURE2D(_GEF_ShaftTex); // Haze3: x = the sun is seen from here (the land does not hide it), y = the smeared rays' strength // look.day_haze (SunPath writes them; all 0 = nothing)
            half4 _GEF_AirSnowCol;           // what a flake sends back under the sky's light alone

            struct V { float4 pos : SV_POSITION; };
            V vert(float4 v : POSITION) { V o; o.pos = float4(v.xy, UNITY_NEAR_CLIP_VALUE, 1.0); return o; }

            // The light a point source leaves in thin even air along a ray: the sum of 1/d2 from the eye to T (closed form)
            float GlowAlong(float3 o, float3 dir, float T, float3 L, float soft)
            {
                float3 q = o - L; float b = dot(q, dir); float c = sqrt(max(dot(q, q) - b * b, 0.02) + soft * soft); // soft 0 = a hot point at the lamp; more = the same haze without it (FIRE-LIGHT-FIX-1)
                return (atan((b + T) / c) - atan(b / c)) / c * exp(-c * _GEF_Air2.w); // and the fog swallows the light again some metres out: sooner in thick air (a blizzard), so the glow stays a ball round the fire and does not tint the whole picture
            }
            half3 LightAt(float3 p, float4 L, half4 C) { float3 d = p - L.xyz; float d2 = dot(d, d); float k = saturate(1.0 - d2 / max(L.w * L.w, 1e-3)); return C.rgb * (k * k / (d2 + 0.25)) * step(0.001, L.w); }

            // How much of the strongest fire's glow reaches this pixel past the trunks: steps on the screen from the pixel toward the fire; a thing that stands about as
            // far as the fire and higher than its foot is a trunk in the light. Screen-space, so only what is on screen can cast.
            half Shaft(float2 uv, float3 L, float jitter)
            {
                float3 ndc = ComputeNormalizedDeviceCoordinatesWithZ(L, UNITY_MATRIX_VP);
                float lz = -mul(UNITY_MATRIX_V, float4(L, 1.0)).z; if (lz < 0.3) return 1.0;
                float2 to = ndc.xy - uv; float len = length(to * float2(_ScaledScreenParams.x / _ScaledScreenParams.y, 1.0));
                const int N = 32; float dark = 0.0; float reach = _GEF_Air2.z; float2 perp = normalize(float2(-to.y, to.x) + 1e-5) * float2(_ScaledScreenParams.y / _ScaledScreenParams.x, 1.0); float side = (frac(jitter * 7.31 + 0.37) - 0.5) * 0.03;
                for (int k = 0; k < N; k++)
                {
                    float f = (k + jitter) / N; float2 s = uv + to * f + perp * ((1.0 - f) * side); // f = 0 at the pixel, 1 at the fire. A fire is not a point: the shadow's edge widens away from the trunk, so the ray is spread sideways, more the farther from the fire
                    if (any(s < 0.0) || any(s > 1.0)) continue;
                    float raw = SampleSceneDepth(s); float ez = LinearEyeDepth(raw, _ZBufferParams);
                    #if !UNITY_REVERSED_Z
                    raw = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
                    #endif
                    float3 ws = ComputeWorldSpacePosition(s, raw, UNITY_MATRIX_I_VP);
                    float away = length(ws.xz - L.xz);
                    float trunk = smoothstep(reach, reach * 0.5, abs(ez - lz)) * smoothstep(0.0, 0.35, ws.y - (L.y + 0.15 + 0.12 * away)) * step(0.35, away) * step(f, 0.97); // soft at the trunk's foot and at the depth limit, no hard cut
                    dark = max(dark, trunk * (0.55 + 0.45 * f)); // one trunk on the way is enough: the ray behind it is dark, darkest behind a trunk close to the fire
                }
                return lerp(1.0 - dark, 1.0, saturate(len * 0.3)); // far out on the screen the ray has widened into nothing
            }

            // THE SUN'S SHAFTS (look.day_haze): how much of the sun's light in the air reaches this pixel's line of sight past the trunks. Steps on the screen from the
            // pixel toward the sun's place; a thing standing NEAR (little fog in front of it) is a trunk in the light, and the air behind it, seen from here, is in its shadow.
            // Screen-space: only what is on the screen casts, and it fades by itself as he turns away (the steps leave the screen). 20 depth readings a pixel.
            half SunShaft(float2 uv, float3 sunDir, float jitter, float invFog)
            {
                float3 far = _WorldSpaceCameraPos + sunDir * 2000.0;
                float vz = -mul(UNITY_MATRIX_V, float4(far, 1.0)).z; if (vz < 1.0) return 1.0;      // the sun is behind him
                float3 ndc = ComputeNormalizedDeviceCoordinatesWithZ(far, UNITY_MATRIX_VP);
                float2 to = ndc.xy - uv; float2 asp = float2(_ScaledScreenParams.x / _ScaledScreenParams.y, 1.0); float len = length(to * asp);
                float2 stepTo = to * min(1.0, 0.55 / max(len, 1e-4));                                  // never more than about half the picture's height: a shaft fades out
                const int N = 20; float dark = 0.0, wsum = 0.0;
                for (int k = 0; k < N; k++)
                {
                    float f = (k + jitter) / N; float2 s = uv + stepTo * f; float w = 1.0 - f * 0.75; wsum += w;
                    if (any(s < 0.0) || any(s > 1.0)) continue;
                    float ez = LinearEyeDepth(SampleSceneDepth(s), _ZBufferParams);
                    dark += w * (1.0 - smoothstep(0.25, 0.7, ez * invFog));
                }
                return 1.0 - saturate(dark / wsum * 2.2);
            }

            // One depth of falling snow: a shell r metres from the eye, flakes in cells that fall and drift with the wind
            half4 Flakes(float3 o, float3 dir, float depth, float r, float seed)
            {
                if (depth < r || abs(dir.y) > 0.93) return 0;
                float3 p = o + dir * r; float t = _GEF_Wind.w; float cell = 0.22 + r * 0.035;
                float ang = atan2(dir.x, dir.z); float fallMs = 0.9 + 0.25 * seed; float across = dot(_GEF_Wind.xy, float2(cos(ang), -sin(ang))) * min(_GEF_Wind.z, 9.0) * 0.6;
                float2 g = float2(ang * r + across * t, p.y + fallMs * t + across * t * 0.15) / cell + seed * 17.3;
                float2 id = floor(g), f = g - id; float h = GefHash(id + seed * 7.1);
                if (h > 0.8 + 0.2 * saturate(_GEF_Wind.z / 14.0)) return 0; // more flakes in the air in a strong wind
                float2 c = 0.2 + 0.6 * float2(GefHash(id + 3.7), GefHash(id + 9.1)); c.x += 0.12 * sin(t * (1.0 + h * 2.0) + h * 40.0); // a flake wavers as it falls
                float2 dd = (f - c) * cell; dd.y *= 1.0 / (1.0 + 0.5 * saturate(_GEF_Wind.z / 10.0)); // a streak in the wind
                float rad = max(0.009, r * 0.0021) * (0.7 + 0.8 * h);
                half a = (1.0 - smoothstep(rad * 0.35, rad, length(dd))) * (1.0 - smoothstep(0.82, 0.93, abs(dir.y)));
                if (a <= 0) return 0;
                half3 lit = _GEF_AirSnowCol.rgb + (LightAt(p, _GEF_AirL0, _GEF_AirC0) + LightAt(p, _GEF_AirL1, _GEF_AirC1) + LightAt(p, _GEF_AirL2, _GEF_AirC2) + LightAt(p, _GEF_AirL3, _GEF_AirC3)) * 0.8;
                a *= 0.85 * _GEF_Air.w; return half4(lit * a, a);
            }

            half4 frag(V i) : SV_Target
            {
                float2 uv = i.pos.xy / _ScaledScreenParams.xy;
                float raw = SampleSceneDepth(uv); bool sky;
                #if UNITY_REVERSED_Z
                sky = raw < 1e-6;
                #else
                sky = raw > 0.999999; raw = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
                #endif
                float3 ws = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float3 o = _WorldSpaceCameraPos; float3 ray = ws - o; float depth = length(ray); float3 dir = ray / max(depth, 1e-4);
                half3 add = 0; half alpha = 0;

                // SKY AND FAR HAZE: under a closed overcast over snow the low air is the lightest thing in the picture and the sky overhead a tone greyer
                if (_GEF_Air2.x > 0 && (sky || depth > 250.0))
                {
                    half up = saturate(dir.y); half low = exp(-max(up - 0.2, 0.0) * 4.0);
                    half3 skyCol = unity_FogColor.rgb * lerp(0.92, 1.05, low); half a = (sky ? 0.85 : 0.85 * saturate((depth - 250.0) / 400.0) * low) * _GEF_Air2.x;
                    add = skyCol * a; alpha = a;
                }

                // DAY-LOOK-1, THE SUN BEHIND THE AIR: a thin overcast shows where the sun stands as a pale bright patch; in the blue hour a warm band lies on the horizon
                // where the sun went. It is light IN the air, so a near trunk is not veiled by it: it grows with the depth of air looked through.
                if (_GEF_SunGlow.w > 0 || _GEF_SunGlow2.z > 0)
                {
                    half air = sky ? 1.0 : saturate(depth * _GEF_SunGlow2.y * 1.2); air *= air;
                    half toSun = saturate(dot(dir, normalize(_GEF_SunGlow.xyz)));
                    half patch = (pow(toSun, _GEF_SunGlow2.x) * 0.55 + pow(toSun, _GEF_SunGlow2.x * 9.0) * 0.45) * _GEF_SunGlow.w;
                    half2 flat = normalize(dir.xz + 1e-5), sunFlat = normalize(_GEF_SunGlow.xz + 1e-5);
                    half band = exp(-abs(dir.y - 0.015) * 26.0) * pow(saturate(dot(flat, sunFlat) * 0.5 + 0.5), 6.0) * _GEF_SunGlow2.z;
                    add += (_GEF_SunGlowCol.rgb * patch + _GEF_SunBandCol.rgb * band) * air * (1.0 - alpha);
                }

                // look.day_haze, THE SUN IN THE FOG: fog lit by a low sun is brightest toward the sun (water drops and ice crystals throw light mostly onward, a little
                // to the sides, least back) and a tone cooler on the far side. The sun itself shows as a pale disc with no edge. All of it is light IN the air: it grows
                // with the depth of fog looked through, so a near trunk stays dark against it, and the trunks cut shafts out of it.
                if (_GEF_Haze.w > 0)
                {
                    float3 sd = normalize(_GEF_Haze.xyz); float c = dot(dir, sd); half toSun = saturate(c);
                    half air = sky ? 1.0 : saturate(depth * _GEF_Haze2.z);
                    half seen = _GEF_Haze3.x;   // behind a ridge: the sky over it still glows, but the air on this side is in the ridge's shadow: no disc, no rays, a weaker glow
                    half wide = pow(toSun, 2.5) * 0.22 * lerp(0.6, 1.0, seen) + (pow(toSun, 7.0) * 0.55 + pow(toSun, 70.0) * 1.1) * lerp(sky ? 0.5 : 0.1, 1.0, seen);
                    half sh = 1.0;
                    if (_GEF_Haze2.y > 0 && toSun > 0.2) sh = lerp(1.0, SunShaft(uv, sd, InterleavedGradientNoise(i.pos.xy, 0), _GEF_Haze2.z), _GEF_Haze2.y * smoothstep(0.2, 0.6, toSun));
                    half far = sky ? 1.0 : saturate((depth * _GEF_Haze2.z - 0.75) * 4.0);
                    half disc = smoothstep(0.99950, 0.99985, c) * 2.5 * _GEF_Haze2.x * far * seen;
                    if (_GEF_Haze3.y > 0)
                    {   // the smeared picture says how open the way from this pixel toward the sun is. A way even a fifth blocked is a dark streak; an open one is a ray
                        half k = SAMPLE_TEXTURE2D_LOD(_GEF_ShaftTex, sampler_LinearClamp, uv, 0).r;
                        half amt = saturate(_GEF_Haze3.y) * smoothstep(0.15, 0.6, toSun);
                        wide = wide * lerp(1.0, 0.6, amt) + k * 1.8 * _GEF_Haze3.y;
                    } // THE RAYS: light in the air, so (times `air` below) a near trunk stays dark in front of them                    // about 1.3 deg across: the real disc (0.5 deg) swollen by the fog
                    add += _GEF_HazeCol.rgb * ((wide * air * lerp(1.0, 0.45 + 0.85 * sh, _GEF_Haze2.y) * sh + disc * lerp(0.35, 1.0, sh)) * _GEF_Haze.w) * (1.0 - alpha);
                    half away = saturate(0.62 - c * 0.62); half a = _GEF_Haze2.w * away * air * _GEF_Haze.w;
                    add = add * (1.0 - a) + _GEF_HazeCool.rgb * a; alpha = alpha * (1.0 - a) + a;
                }

                // GROUND MIST: thickness falls off with height over the ground; the sum along the ray is closed form. Patches drift with the wind.
                if (_GEF_Air.x > 0)
                {
                    float H = _GEF_AirMist.y; float T = min(depth, 90.0);
                    // the mist lies on the slope the camera stands on, not on a level sheet (a level sheet drowns everything downhill)
                    float h0 = (o.y - _GEF_AirMist.x) / H; float k = clamp((dir.y - dot(_GEF_AirSlope.xy, dir.xz)) * T / H, -2.5, 60.0);
                    float along = abs(k) < 1e-3 ? T : T * (1.0 - exp(-k)) / k;
                    float tau = _GEF_AirMist.z * exp(-max(h0, -0.5)) * along;
                    float3 mid = o + dir * min(T, 30.0) * 0.6; float2 pp = (mid.xz - _GEF_MistAt.xy) / _GEF_AirMist.w;
                    float patch = GefNoise(pp) * 0.6 + GefNoise(pp * 2.7 + 3.1) * 0.4;
                    tau *= lerp(0.35, 1.65, smoothstep(0.25, 0.75, patch)) * _GEF_Air.x * (1.0 - smoothstep(60.0, 90.0, T) * 0.5);
                    half m = 1.0 - exp(-tau);
                    add = add * (1.0 - m) + unity_FogColor.rgb * (1.1 * m); alpha = alpha * (1.0 - m) + m; // lit mist over snow is a touch lighter than the far air
                }

                // FIRE GLOW IN THE AIR, and the SHAFTS the trunks cut out of it
                if (_GEF_Air.y > 0 && _GEF_AirL0.w > 0)
                {
                    float T = min(depth, 80.0); float n = InterleavedGradientNoise(i.pos.xy, 0);
                    half sh = _GEF_Air.z > 0 ? lerp(1.0, Shaft(uv, _GEF_AirL0.xyz, n), _GEF_Air.z) : 1.0;
                    half3 g = _GEF_AirC0.rgb * GlowAlong(o, dir, T, _GEF_AirL0.xyz, _GEF_AirSoft.x) * sh;
                    if (_GEF_AirL1.w > 0) g += _GEF_AirC1.rgb * GlowAlong(o, dir, T, _GEF_AirL1.xyz, _GEF_AirSoft.y);
                    if (_GEF_AirL2.w > 0) g += _GEF_AirC2.rgb * GlowAlong(o, dir, T, _GEF_AirL2.xyz, _GEF_AirSoft.z);
                    if (_GEF_AirL3.w > 0) g += _GEF_AirC3.rgb * GlowAlong(o, dir, T, _GEF_AirL3.xyz, _GEF_AirSoft.w);
                    add += g * (_GEF_Air2.y * _GEF_Air.y);
                }

                // FALLING SNOW at three depths, the far one first
                if (_GEF_Air.w > 0)
                {
                    half4 f3 = Flakes(o, dir, depth, 11.0, 3.0), f2 = Flakes(o, dir, depth, 5.5, 2.0), f1 = Flakes(o, dir, depth, 2.4, 1.0);
                    add = add * (1.0 - f3.a) + f3.rgb; alpha = alpha * (1.0 - f3.a) + f3.a;
                    add = add * (1.0 - f2.a) + f2.rgb; alpha = alpha * (1.0 - f2.a) + f2.a;
                    add = add * (1.0 - f1.a) + f1.rgb; alpha = alpha * (1.0 - f1.a) + f1.a;
                }
                return half4(add, alpha);
            }
            ENDHLSL
        }
    }
}
