// DAY-LOOK-1, GROUND WIND second pass (bench, Coder 7), PLUMES: snow the wind tears UP off the ground (the director: "wind blow loose snow up from the ground").
// In nature: where the running layer meets a lip (a drift's crest, the drift at a tree's foot, a drop in the ground) the air leaves the surface and carries the
// snow with it: a plume that rises knee to chest high, leans downwind and thins out over a few metres. It comes in pulses, with the gusts. (From mountain and
// polar pictures as I know them; no source checked: UNVERIFIED.)
// HOW IT IS DRAWN: one draw, 256 ribbons (2,048 triangles), no particles, no script work per frame. The ground round the camera is cut in 3 m squares nailed to
// the world; each square owns one ribbon. The vertex stage picks the square's best lip from the game's own snow (the _GES_Map window and the trees' feet that
// SnowLook copies), stands the ribbon there, leans it downwind and turns its face to the eye. A square with no lip, or between gusts, draws nothing.
Shader "GE/Survival/Look/SnowPlume"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-4" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "SnowPlume"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZTest LEqual ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile_fragment _ _GES_LIGHT
            #define GES_WIND_TEX
            #define GES_COVER
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #include "ForestAir.hlsl"
            float4 _GES_Count; float4 _GES_PlumeC; /* xy = the squares shifted by this share of a square (the far plumes' second set) */ half4 _GE_Wx; float4 _GES_MapWin; float4 _GES_Fire0; float4 _GES_Fire1; half4 _GES_FireCol0; half4 _GES_FireCol1; half4 _GEF_AirSnowCol;
            float4 _GEF_Haze;  // look.day_haze: xyz toward the sun, w its strength (0 = off)
            float4 _GES_Plume; // x = strength 0..1 by the world wind, y = a FULL plume's length m, z = its height m, w = the side of a square m
            TEXTURE2D(_GES_Map); SAMPLER(sampler_GES_Map); TEXTURE2D(_GES_Feet); SAMPLER(sampler_GES_Feet);
            TEXTURE2D(_GES_Field); float4 _GES_High;
            float4 _GES_PlumeB; // x = 1: the FAR plumes (only at a lip, the whole window), 2: the STREAMERS (see below); y, z = gone between these distances m; w = not nearer than this m
            // STREAMERS (wind system step 2, 1 Jan): the height of the blowing layer. The director saw the raised sheet from the side: a plastic film with folds.
            // So nothing above the ankle is a surface any more. Height is many separate thin ribbons, a 2 m square each, each at its own height over the ground
            // (most low, few high: squared chance), each following the ground under it, soft at every edge, alive a second or two, born where the one wind
            // (the field) is strong and loose snow lies. Between them you see the ground behind.
            // // WIND SYSTEM: the world wind field (r speed factor, b lift, a spill)
            struct A { float4 v : POSITION; float2 id : TEXCOORD0; }; // v.x = along the ribbon 0..1, v.y = its side -1..1; id = the square, counted from the camera's
            struct V { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; float4 sp : TEXCOORD1; float4 k : TEXCOORD2; float3 uv : TEXCOORD3; float spill : TEXCOORD4; }; // k: x strength, y seed, z length m, w unused
            /* batch 5, LIFT AND CURL UP. The path of snow that meets a wall, in the plane of the wind: x = metres along the wind from where it starts, y = metres over the ground.
               It leaves the ground over the last 2.5 m (to yL), turns up in an arc 0.35 m before the face, climbs it; then either ROLLS BACK (the standing curl: up to yr, over and down, away from the wall)
               or goes OVER THE TOP EDGE and is thrown on downwind, a short plume. d = metres to the face, H = the wall's height. */
            float2 GesClimbPath(float s, float d, float H, float yL, float roll, float yr, float Rr, out float len)
            {
                float th0 = 0.5, R = 0.8, R2 = 0.6; /* batch 6: wider turns (a ribbon has four pieces; g22: sharp bends) */ float xa = max(d - 0.45 - R * (1.0 - sin(th0)), 0.0), la = R * (1.5708 - th0);
                float x0 = xa + R * (1.0 - sin(th0)), y0 = yL + R * cos(th0); float yv = max(H - 0.5, y0), lvr = max(yr - y0, 0.0);
                len = xa + la + (roll > 0.5 ? lvr + Rr * 4.2 : (yv - y0) + R2 * 1.5708 + 2.5);
                if (s < xa) { float q = saturate((s - (xa - 2.5)) / 2.5); return float2(s, yL * q * q); }
                s -= xa; if (s < la) { float th = th0 + s / R; return float2(xa + R * (sin(th) - sin(th0)), yL + R * (cos(th0) - cos(th))); }
                s -= la;
                if (roll > 0.5) { if (s < lvr) return float2(x0, y0 + s); s -= lvr; float th = min(s / Rr, 4.2); return float2(x0 - Rr * (1.0 - cos(th)), y0 + lvr + Rr * sin(th)); }
                if (s < yv - y0) return float2(x0, y0 + s);
                s -= yv - y0; if (s < R2 * 1.5708) { float th = s / R2; return float2(x0 + R2 * (1.0 - cos(th)), yv + R2 * sin(th)); }
                s -= R2 * 1.5708; return float2(x0 + R2 + s, yv + R2 + 0.15 * s - 0.06 * s * s);
            }
            float4 _GES_AloftMs, _GES_AloftTop, _GES_AloftK; /* look.snow_aloft: the curve wind speed -> height of blown snow, four points (m/s, m); K.x = m/s for a local wind of strength 1 */
            float GesAloftTop(float v)
            {
                float4 a = _GES_AloftMs, b = _GES_AloftTop;
                if (v <= a.x) return b.x * saturate(v / max(a.x, 0.1));
                if (v < a.y) return lerp(b.x, b.y, (v - a.x) / max(a.y - a.x, 0.01));
                if (v < a.z) return lerp(b.y, b.z, (v - a.y) / max(a.z - a.y, 0.01));
                return lerp(b.z, b.w, saturate((v - a.z) / max(a.w - a.z, 0.01)));
            }
            /* THE RAMP (look.snow_wall_ramp). REAL: air that meets a wall cannot go through it. It slows, rises before the face (the rise starts about one wall height out), goes over the top edge as a sheet
               and drops into the still air behind, where its snow falls out (that is why a drift grows in a wall's lee). Metres to add to a streamer's height at a place:
               nothing in the open, more and more over the 3 m before a windward face (slow first, steep at the face: the curl up), the wall's height plus a hand over its top and for 2 m behind, then down. */
            float GesRamp(float2 p, float2 w0)
            {
                float2 uv = (p - _GES_MapWin.xy) * _GES_MapWin.z, du = w0 * _GES_MapWin.z; if (any(uv < 0.01) || any(uv > 0.99)) return 0.0;
                float4 cv = GesCover(uv); float hb = max(GesTurn(uv).b, max(GesTurn(uv + du * 0.6).b, GesTurn(uv - du * 0.6).b)) * 8.0;
                float beh = cv.a; for (int j = 1; j <= 4; j++) beh = max(beh, GesCover(uv - du * (j * 0.7)).a);
                float k = smoothstep(0.0, 0.85, cv.g); k = k * (0.4 + 0.6 * k); /* g32: the rise sat in the last metre and the streamers crossed the face as straight steep bars; it is spread over the whole 3 m now */
                return (hb + 0.25 * saturate(hb * 2.0)) * max(k, saturate(beh * 2.0));
            }
            V vert(A i)
            {
                V o; float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x); float t = _GEF_Wind.w, ms = _GEF_Wind.z; float cell = _GES_Plume.w;
                float2 ci = floor(_WorldSpaceCameraPos.xz / cell - _GES_PlumeC.xy) + i.id + _GES_PlumeC.xy;
                float best = 0.0, h = 0.0; float2 src = 0.0; float4 fb = float4(1, 0, 0, 0); float4 bt = float4(0.5, 0.5, 0, 0); float lfB = 0.0; float2 wd0 = wd, td0 = wd; float e = 1.5 * _GES_MapWin.z;
                float mode = _GES_PlumeB.x; int tries = mode > 2.5 ? 3 : mode > 1.5 ? 2 : mode > 0.5 ? 8 : 3;
                for (int q = 0; q < tries; q++)
                {   // three places in the square (six for the far ones: a lip is a thin line); the best lip wins
                    float2 p = (ci + float2(GefHash(ci + q * 17.1 + 0.7), GefHash(ci + q * 9.7 + 5.3))) * cell;
                    float2 uv = (p - _GES_MapWin.xy) * _GES_MapWin.z;
                    float4 m0 = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0); float h0 = m0.r, hD = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv + wd * e, 0).r, hU = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv - wd * e, 0).r;
                    float feet = SAMPLE_TEXTURE2D_LOD(_GES_Feet, sampler_GES_Feet, uv, 0).r;
                    float4 fd = _GES_High.y > 0 ? SAMPLE_TEXTURE2D_LOD(_GES_Field, sampler_LinearClamp, uv, 0) : float4(1, 0, 0, 0);
                    float crest = saturate((h0 - 0.5 * (hU + hD)) / 0.04) + saturate((h0 - hD - 0.04) / 0.2);   // a bump's top, or a drop on the downwind side
                    float sc = (0.5 * GefHash(ci + q * 3.3 + 1.7) + 0.8 * saturate(crest) + 0.6 * saturate(feet / 0.04)) * smoothstep(0.2, 0.8, fd.r) + 1.5 * fd.a; // none in a lee; a lip where the ground falls away downwind (a crest, a cliff top) always wins: SPINDRIFT
                    if (mode > 1.5) sc = smoothstep(0.3, 0.9, fd.r) * lerp(0.35, 1.0, smoothstep(0.0, 0.08, m0.g)) * (1.0 - 0.7 * saturate(m0.b / 0.05)) * (0.55 + 0.45 * GefHash(ci + q * 3.3 + 1.7)) + 0.5 * fd.a + 0.5 * fd.b + 0.0001; // strong wind x loose snow; packed snow (a trail) gives little
                    else if (mode > 0.5) sc = fd.a * saturate(fd.r) + 0.0001; // far: only where the ground falls away downwind (a crest, a cliff top) // the small bumps are drawn, not in the snow's data: so some plumes stand by chance
                    if (_GES_CoverOn.x > 0)
                    {   // BUILDINGS: nothing is born in a lee, in a room or under a roof (no loose snow there); at a windward face the snow piles and climbs
                        float4 cv = GesCover(uv); sc = sc * cv.r * 1.5 * (1.0 - cv.b) + (mode > 1.5 ? 0.6 * cv.g * (1.0 - cv.a) : 0.0); fd.b = max(fd.b, cv.g);
                        if (mode > 1.5) { float4 tv = GesTurn(uv); tv.b *= (1.0 - cv.b) * (1.0 - cv.a); float lfc = cv.g * (1.0 - cv.a); if (mode > 2.5) sc = lfc > 0.02 ? 0.5 + lfc : 0.0; /* batch 6: the wall pass (mode 3) draws only what is born before a windward face */ if (sc > best) { bt = tv; lfB = lfc; } } /* batch 5: born before a windward face (they climb it), no longer behind its top edge */ /* DEFLECTION: snow comes over a wall's top edge, so streamers are born just behind it, at its height */
                    }
                    if (any(uv < 0.03) || any(uv > 0.97) || _GES_MapWin.w <= 0) sc = 0.0;
                    if (sc > best) { best = sc; src = p; h = h0; fb = fd; }
                }
                bool rmp = mode > 1.5 && mode < 2.5 && _GES_PlumeC.z < 2.5 && _GES_CoverOn.x > 0 && _GES_CoverOn.w > 0.5; /* the ramp: the ordinary streamers themselves rise before a face and go over it */ float faceK = 0.0; if (mode < 2.5 && lfB > 0.02) { bt.b = 0.0; if (_GES_CoverOn.z > 0.5 || rmp) { faceK = saturate(lfB * 3.0); fb.b *= rmp ? 0.0 : 0.25; } } /* g25: with the wall ribbons off, rags with hard corners were still on the wall: the open pass's streamers, raised three times higher before a face and bent along it. The Lead: their rising IS his lift before the wall; the fault is the corners. While the puffs are on they rise gentler there (1.5 times, not 3), run short and straight (no bend to crease); the smears do the roll at the face and the throw over the top */ /* batch 6: in the open pass a streamer before a face is an ordinary one again; the climbers have their own pass */
                bool clm = mode > 2.5 && _GES_CoverOn.x > 0 && bt.b > 0.03 && lfB > 0.02, spl = mode > 1.5 && bt.b > 0.03 && !clm; /* clm: it climbs a windward face. spl: the old ribbon behind a top edge, no longer drawn */
                float seed = GefHash(ci + 41.3), r2 = GefHash(ci + 77.7), r3 = GefHash(ci + 13.9); bool puff = mode > 3.5; float pr = 0.0; float az = _GES_PlumeC.z; bool alo = mode > 1.5 && mode < 2.5 && az > 0.5, upr = alo && az > 1.5 && az < 2.5, hzy = alo && az > 2.5; float aTop = 0.0; /* ALOFT (the director: "wind this strong should see the gale like 2 m + high"): az 1 = the streamers on the height curve, 2 = a second set living in the upper half, 3 = the grainy haze */ /* mode 4, PUFFS (g24: a ribbon creases at a turn and separate strips never merge): the wall pass as soft round patches facing the eye, travelling the same path */
                float steepK = 1.0;
                if (mode > 1.5)
                {   // run g14: on a steep face the streamers (which follow the ground) were stretched into long straight rays. They stop above about 45 degrees
                    float2 su = (src - _GES_MapWin.xy) * _GES_MapWin.z; float e2 = 2.0 * _GES_MapWin.z; // 1 m each way
                    float gx = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, su + float2(e2, 0), 0).r - SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, su - float2(e2, 0), 0).r;
                    float gz = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, su + float2(0, e2), 0).r - SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, su - float2(0, e2), 0).r;
                    steepK = 1.0 - smoothstep(0.8, 1.0, length(float2(gx, gz)) * 0.5);
                }
                float gust = GesGustK(src, _GES_Plume.x);                                                                       // the same gusts as the running layer
                float pulse = smoothstep(0.25, 0.7, GefNoise(float2(t * 0.45 + seed * 31.0, seed * 7.0)));       // and its own breath: a plume lives a second or two
                float wS = _GES_Plume.x * gust * (0.25 + 0.75 * pulse), lS = 0.0, lH = 0.0; float2 Wv = wd * wS;
                for (int lw = 0; lw < 4; lw++)
                {   // LOCAL WINDS (a downwash): the plume is thrown outward from under the source, added to the world wind
                    float4 LW = _GES_LW[lw]; float2 d = src - LW.xy; float r = length(d); float pf = LW.w > 0 ? GesLocalProf(r / LW.z) : 0.0; float s1 = saturate(LW.w) * pf * (mode > 1.5 ? 0.8 + 0.2 * pulse : 0.5 + 0.5 * pulse);
                    Wv += d / max(r, 0.01) * s1; lS += s1; lH += s1 * pf * _GES_LWWall[lw]; // the wall stands where the outflow is strongest (the rim), and higher the lower the source hangs
                }
                if (mode > 1.5 && _GES_CoverOn.x > 0)
                {   /* DEFLECTION: the streamer runs the way the air goes where it is born: along a windward face to its end, inward behind a wall's end, back toward the wall in the curl */
                    float2 td = bt.rg * 2.0 - 1.0; float tl = length(td);
                    if (tl > 0.3 && bt.b <= 0.03) { /* batch 3: a SPILL streamer keeps the open wind's way (g18: born in the return curl it ran BACK onto the wall and read as smears on its face) */ td /= tl; if (rmp) td = normalize(lerp(td, wd0, smoothstep(0.15, 0.5, lfB)) + wd0 * 1e-3); /* where the lift is strong (a face's middle) the snow keeps the wind's way and goes OVER; near the ends it turns and goes ROUND */ td0 = td; float cs0 = dot(wd0, td), sn0 = wd0.x * td.y - wd0.y * td.x; Wv = float2(Wv.x * cs0 - Wv.y * sn0, Wv.x * sn0 + Wv.y * cs0); }
                }
                if (mode > 1.5) { float an = (GefHash(ci + 55.1) - 0.5) * 0.5; float sn, cs; sincos(an, sn, cs); Wv = float2(Wv.x * cs - Wv.y * sn, Wv.x * sn + Wv.y * cs); } // the Lead on g13: the bands ran parallel like combed hair. Each streamer now runs up to 14 degrees off the wind, so no two neighbours stay side by side for long
                if (dot(Wv, Wv) > 1e-6) { wd = normalize(Wv); ac = float2(-wd.y, wd.x); }
                float S = lerp(mode > 1.5 ? smoothstep(0.25, 0.6, best) : mode > 0.5 ? smoothstep(0.15, 0.5, best) : smoothstep(0.42, 0.9, best), 1.0, mode > 0.5 && mode < 1.5 ? 0.0 : saturate(lS * 2.0)) * saturate(wS + lS) * (best > 0.0 ? 1.0 : 0.0) * steepK; // under a downwash the snow lifts everywhere, not only at a lip
                float big = saturate(max(_GES_Plume.x, lS));
                float L = _GES_Plume.y * (0.45 + 0.55 * big) * (0.6 + 0.8 * r2), Hh = _GES_Plume.z * (0.35 + 0.65 * big) * (0.55 + 0.9 * r3);
                { float sp = fb.a * saturate(fb.r); L *= 1.0 + (mode > 0.5 && mode < 1.5 ? 0.7 : 1.5) * sp; Hh *= 1.0 + 3.0 * sp; } /* g15: a far plume was one sheet 30 m long and 16 m wide; now shorter and a third as wide */ // off a lip the air leaves the ground: the plume is thrown several metres up and far out
                if (rmp) { float eK = saturate((GesCover((src - _GES_MapWin.xy) * _GES_MapWin.z).r * 1.5 - 1.05) / 0.3); S *= 1.0 + 0.8 * eK; L *= 1.0 + 0.5 * eK; } /* REAL: the air squeezed round a wall's end runs faster than the open wind, so it carries more snow there: a stronger, longer stream off each end */
                float base = 0.0;
                if (mode > 1.5)
                {   // a streamer: its own height (most low, few high), nearly level, fainter the higher it runs; a face or a lip throws it higher
                    // run g12: they hardly showed (a hand-high pale band in a gale). Now wider, brighter, more of them up high, each climbing as it runs;
                    // and under a local wind (a downwash) they stand up to four times higher: THE RIM WALL is made of them, not of a surface
                    float top = _GES_Plume.z * (0.3 + 0.7 * big) * (1.0 + 2.0 * fb.b + 1.0 * fb.a * saturate(fb.r) + 2.2 * saturate(lH)); base = top * pow(r3, 1.3); // at a lip only a little higher (g13: four times higher there drew thin straight rays); the lip's height is the plumes' work
                    L *= 0.35 + 1.3 * GefHash(ci + 91.7); // and of very unequal length
                    Hh = 0.10 + 0.30 * top; S *= lerp(lerp(1.0, 0.55, r3 * r3), 1.0, saturate(lH * 2.0));
                    if (alo) { top = max(_GES_Plume.z, GesAloftTop(lS * _GES_AloftK.x)) * (1.0 + 0.5 * fb.b); aTop = top; base = top * (upr ? lerp(0.45, 1.0, r3 * r3) : r3 * r3); Hh = 0.10 + 0.30 * min(top, 1.5); if (upr) S *= 0.6 * (1.0 - 0.5 * r3); S *= lerp(1.0, 0.55, saturate(base / 2.5)); } /* g26 mend (c): the higher, the thinner */ /* most start low, few high, none at one level: dense at the ground, thinning upward, no flat top. A local wind lifts by its own speed on the same curve */
                    if (clm) { base = 0.0; Hh = 0.0; S = saturate(_GES_Plume.x * 1.2) * (0.55 + 0.45 * gust) * saturate(lfB * 3.0) * 0.8 * steepK; } /* by the wind and by the lift there: none in calm air, fewer near a face's ends and where the wind meets it aslant */
                    else if (bt.b > 0.03) { base = bt.b * 8.0 + 0.15 * r3; Hh = 0.15; L = 3.0 + 2.0 * r2; S = max(S, saturate(wS) * 0.9); } /* a spill streamer starts at the wall's top edge; batch 2: longer and always there in wind, so together they read as one sheet */ // the rim's streamers do not thin with height: together they are ONE ring (g13: scattered puffs like small clouds)
                }
                if (spl || (mode > 2.5 && !clm)) S = 0.0; /* batch 5 (the Lead): ribbons hanging in the lee are dropped; what goes over a top edge is the climbers' short plume */
                if (mode > 1.5 && _GES_CoverOn.x > 0 && bt.b > 0.03 && !clm)
                {   /* batch 3: a spill streamer STARTS AT THE TOP EDGE: it steps back upwind to the wall and begins just behind it */
                    float back = -1.0; for (int j = 1; j <= 10; j++) { float inw = GesCover((src - wd0 * (j * 0.3) - _GES_MapWin.xy) * _GES_MapWin.z).a; if (inw > 0.25 && back < 0.0) back = j * 0.3 - 0.45; }
                    src -= wd0 * max(back, 0.0);
                }
                float2 bend = 0.0;
                if (mode > 1.5 && _GES_CoverOn.x > 0 && bt.b <= 0.03)
                {   /* batch 2: a streamer at a face is short and BENDS: it is aimed by the air where it is born and by the air a little farther on */
                    L *= lerp(1.0, 0.55, saturate(fb.b)); float4 t1 = GesTurn((src + wd * (L * 0.6) - _GES_MapWin.xy) * _GES_MapWin.z); float2 d1 = t1.rg * 2.0 - 1.0; float l1 = length(d1); if (l1 > 0.3) bend = d1 / l1 - td0;
                }
                if (rmp) { float2 um = (src + wd * (L * 0.5) - _GES_MapWin.xy) * _GES_MapWin.z, ue = (src + wd * L - _GES_MapWin.xy) * _GES_MapWin.z; float nearW = max(bt.b, max(GesTurn(um).b, GesTurn(ue).b)); if (nearW > 0.03 || lfB > 0.02) L = min(L, 1.3 + 0.5 * r2); } /* g32: a streamer has four pieces; a long one crossed the ramp as one straight bar. Any that reaches a wall is a short piece (1.3 to 1.8 m), so many short ones follow the curve */
                if (faceK > 0.0) { bend = 0.0; L *= lerp(1.0, 0.5, faceK); } /* short and straight before a face */
                float u = i.v.x; float rise = pow(max(u, 1e-3), 0.6);
                float3 wdir = float3(wd.x, 0, wd.y), side = float3(ac.x, 0, ac.y);
                float3 c = float3(src.x, h + 0.04 + base + Hh * rise, src.y) + wdir * (L * u) + float3(bend.x, 0, bend.y) * (L * u * u * 0.8) + side * (sin(u * 5.0 - t * 3.1 + seed * 6.28) * 0.22 * u); // it leans downwind and whips a little
                if (mode > 1.5 && bt.b > 0.03 && !clm) { float us = saturate((u - 0.25) / 0.75); c.y -= bt.b * 8.0 * 0.6 * us * us; } /* level for its first quarter (about a metre), then it sinks */ /* and sinks into the calm behind the wall as it runs out */
                float3 ctan = float3(0, 1, 0);
                if (clm)
                {   /* the nearest wall ahead along the wind (up to 3.5 m), then the path up it */
                    float dF = 3.5; for (int j2 = 10; j2 >= 1; j2--) { if (GesCover((src + wd0 * (j2 * 0.35) - _GES_MapWin.xy) * _GES_MapWin.z).a > 0.25) dF = j2 * 0.35; }
                    float Hw = bt.b * 8.0, yL = (0.4 + 0.5 * r3) * lerp(0.5, 1.0, saturate(lfB * 3.0)), rollK = r2 < 0.45 ? 1.0 : 0.0, yr = Hw * (0.35 + 0.4 * r3), Rr = 0.5 + 0.4 * GefHash(ci + 3.1), Lc, Lc2; if (puff) yL *= saturate((dF - 0.87) / 2.5); /* a puff always starts ON the ground, in the drift, however near the face it is born */
                    /* batch 6: MANY SMALL ONES THAT TRAVEL. Each ribbon is a short piece (1.1 to 1.7 m) that runs along the path at 2.5 to 4.5 m/s: it leaves the ground, turns up, climbs, then rolls back or goes over the top, and starts again.
                       Together they overlap into one moving band. Soft at both ends of its run; and NOT DRAWN where the path must turn tighter than a ribbon can (a source nearer than 1.3 m to the face, a wall lower than 0.8 m). */
                    float2 p0 = GesClimbPath(0.0, dF, Hw, yL, rollK, yr, Rr, Lc); float Lw = 1.1 + 0.6 * GefHash(ci + 8.3), ph = frac(seed * 7.3 + t * (2.5 + 2.0 * GefHash(ci + 6.1)) / max(Lc, 1.0)), sA = puff ? ph * Lc : ph * max(Lc - Lw, 0.1) + u * Lw;
                    p0 = GesClimbPath(sA, dF, Hw, yL, rollK, yr, Rr, Lc2); float2 p1 = GesClimbPath(sA + 0.08, dF, Hw, yL, rollK, yr, Rr, Lc2);
                    S *= smoothstep(0.0, 0.12, ph) * (1.0 - smoothstep(0.85, 1.0, ph)); if (puff ? Hw < 0.4 : (dF < 1.3 || Hw < 0.8)) S = 0.0; Lc = Lw; if (puff) { pr = lerp(0.22, 0.45 + 0.25 * r3, smoothstep(0.0, 0.5, ph)); S *= 1.0 - 0.6 * smoothstep(0.5, 1.0, ph); } /* small and low where it leaves the drift, swelling as it climbs, thinning as it rolls back or is thrown over */
                    float3 w0 = float3(wd0.x, 0, wd0.y), s0 = float3(-wd0.y, 0, wd0.x);
                    c = float3(src.x, h + 0.04, src.y) + w0 * p0.x + float3(0, p0.y, 0) + s0 * ((GefHash(ci + 2.9) - 0.5) * 0.3); /* each a little to one side of its square, so they do not stand in rows */
                    ctan = normalize(w0 * (p1.x - p0.x) + float3(0, p1.y - p0.y, 0) + float3(0, 1e-4, 0)); L = Lc;
                }
                if (mode > 1.5) { float2 uvc = (c.xz - _GES_MapWin.xy) * _GES_MapWin.z; if (all(uvc > 0.01) && all(uvc < 0.99)) c.y += SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uvc, 0).r - h; } // it follows the ground under it, it does not cut into a rise
                float3 tan = normalize(wdir * L + float3(0, Hh * 0.6 * pow(max(u, 0.08), -0.4), 0));
                if (alo && !hzy) c.y += (sin(u * 5.0 + seed * 31.0 - t * 2.3) * 0.10 + sin(u * 11.0 + seed * 17.0 + t * 3.7) * 0.05) * (0.5 + 0.5 * min(aTop, 4.0)) * u; /* g26 mend (b): the wisps across the trunks were flat bars; each now rides up and down along its length */
                if (rmp) { float r0 = GesRamp(c.xz, wd0), r1 = GesRamp(c.xz + wd * 0.3, wd0); c.y += r0; tan = normalize(tan + float3(0, (r1 - r0) / 0.3, 0)); } /* every point of a streamer takes the ramp's height where IT is, so one streamer bends up before the face, over the edge and down behind; its face follows the slope, so it does not shear into a rag */
                if (clm) tan = ctan;
                float3 ev = normalize(_WorldSpaceCameraPos - c); float3 sv = cross(tan, ev); sv = sv / max(1e-3, length(sv));
                float3 ws = c + sv * (i.v.y * (mode > 0.5 && mode < 1.5 ? 0.25 + (0.45 + 0.22 * Hh) * u : mode > 1.5 ? (clm ? 0.14 + 0.10 * sin(u * 3.14159) /* batch 6: 0.3 to 0.5 m wide and soft (g22: thin lines) */ : bt.b > 0.03 ? 0.08 + 0.75 * u : 0.08 + (0.18 + 0.35 * (alo ? min(base, 0.8) : base)) * u + 0.10 * Hh) : 0.10 + (0.25 + 0.45 * Hh) * u));
                if (puff) { float3 prt = normalize(cross(float3(0, 1, 0), ev) + float3(1e-4, 0, 0)); float3 pup = cross(ev, prt); prt = cross(ctan, ev); prt = prt / max(1e-3, length(prt)); ws = c + float3(0, 0.1, 0) + ctan * ((u * 2.0 - 1.0) * pr * 2.2) + prt * (i.v.y * pr * 0.8); } /* g25: round discs read as cotton balls. A smear 2.7 times longer along its travel than across, still one flat patch */ /* one flat patch facing the eye: nothing to crease */
                if (hzy)
                {   /* STEP B, THE GRAINY HAZE between the streamers: a wide, very faint patch facing the eye that drifts 14 m with the wind and carries moving grain. Not a sheet (it has no surface: each patch faces the eye and fades to nothing at its rim) */
                    float hr = 1.8 + 1.4 * r2, tv = frac(seed * 3.7 + t * 0.5 * max(ms, 4.0) / 14.0);
                    float3 hc = float3(src.x, h + base + hr * 0.35, src.y) + float3(wd0.x, 0, wd0.y) * ((tv - 0.5) * 14.0);
                    float2 uvh = (hc.xz - _GES_MapWin.xy) * _GES_MapWin.z; if (all(uvh > 0.01) && all(uvh < 0.99)) hc.y += SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uvh, 0).r - h;
                    float3 hev = normalize(_WorldSpaceCameraPos - hc); float3 hrt = normalize(cross(float3(0, 1, 0), hev) + float3(1e-4, 0, 0)); float3 hup = cross(hev, hrt);
                    ws = hc + hrt * ((u * 2.0 - 1.0) * hr) + hup * (i.v.y * hr); S *= smoothstep(0.0, 0.15, tv) * (1.0 - smoothstep(0.85, 1.0, tv));
                }
                o.ws = ws; o.pos = S < 0.02 ? float4(0, 0, 0, 0) : TransformWorldToHClip(ws); o.sp = ComputeScreenPos(o.pos);
                o.k = float4(S, seed, L, mode > 1.5 ? 1.7 * lerp(1.0, 0.6, saturate(lH * 2.0)) : mode > 0.5 ? 3.0 : 1.0); /* run g14: the rim wall was white smoke; its streamers are dimmer and lower now */ o.uv = float3(u, i.v.y, sv.y); o.spill = spl ? saturate(bt.b * 16.0) : 0.0; o.k.w *= lerp(1.0, 0.5, o.spill); /* batch 4: spill ribbons half as opaque */ if (o.spill > 0.01) o.k.x *= 1.0 - smoothstep(0.75, 0.95, abs(dot(tan, ev))); /* a spill strand seen nearly end-on is hidden (g20: thin white lines hanging in the air by the wall's far end) */ if (puff) { o.uv.z = 2.0; o.k.w = 0.5; } if (alo) o.uv.z = hzy ? 4.0 : 3.0 + 0.9 * saturate(base / 2.5); /* 3 to 3.9: snow aloft, the part after the 3 = how high it starts (0 = the ground, 0.9 = 2.5 m and over) */ if (hzy) o.k.w = 0.5; /* uv.z = 2 tells the pixel stage it is a puff; each one thin, many overlapping */ return o;
            }
            half4 frag(V i) : SV_Target
            {
                float t = _GEF_Wind.w, ms = _GEF_Wind.z; float run = _GES_Run.x; float u = i.uv.x, s = i.uv.y, seed = i.k.y, L = i.k.z;
                // torn wisps that run out along the plume with the wind
                float n1 = GefNoise(float2(u * L * 0.8 - run * 0.8 + seed * 40.0, s * 1.2 + seed * 9.0));
                float n2 = GefNoise(float2(u * L * 2.4 - run * 1.9 + seed * 11.0, s * 2.8 + seed * 23.0));
                bool farP = _GES_PlumeB.x > 0.5 && _GES_PlumeB.x < 1.5;
                float a = i.k.x * smoothstep(farP ? 0.15 : 0.28, farP ? 0.6 : 0.78, n1 * 0.6 + n2 * 0.4) * smoothstep(0.0, 0.12, u) * pow(1.0 - u, 1.3) * saturate(1.0 - s * s);
                bool puffP = i.uv.z > 1.5 && i.uv.z < 2.5, aloP = i.uv.z > 2.5, hzP = i.uv.z > 3.95; float hkP = saturate((i.uv.z - 3.0) / 0.9); if (hzP) { float r2h = saturate((u * 2.0 - 1.0) * (u * 2.0 - 1.0) + s * s); float g1 = GefNoise(i.ws.xy * 9.0 + float2(seed * 13.0 - run * 2.0, seed * 7.0)), g2 = GefNoise(i.ws.zy * 23.0 + float2(run * 3.1, seed * 3.0)); a = i.k.x * (1.0 - r2h) * (1.0 - r2h) * smoothstep(0.35, 0.8, g1 * 0.5 + g2 * 0.5) * 0.5; } /* grain, not a wash: only where the two noises agree is there snow */
                if (puffP) { float rr = saturate((u * 2.0 - 1.0) * (u * 2.0 - 1.0) + s * s); float nn = GefNoise(i.ws.xy * 2.3 + float2(seed * 17.0, -run * 0.6)) * 0.6 + GefNoise(i.ws.zy * 4.1 + seed * 5.0) * 0.4; a = i.k.x * (1.0 - rr) * (1.0 - rr) * smoothstep(0.25, 0.75, nn); } /* torn harder inside (g25: each was one even disc) */ /* round, soft to nothing at its rim, a little torn inside */
                if (i.spill > 0.01) { float st3 = abs(cos((s + 0.12 * sin(u * 9.0 + seed * 20.0)) * 4.712)); st3 *= st3; a *= lerp(1.0, st3 * st3, i.spill); } /* batch 4: each spill ribbon is THREE thin strands, not one wide rag (g19) */
                float2 suv = i.sp.xy / i.sp.w; float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams); float me = i.sp.w;
                if (hzP) a *= saturate((scene - me) / 1.5) * smoothstep(4.0, 20.0, me); /* the haze: clear at his boots, thickening to 20 m (in life one sees the ground at one's feet and loses it 20 m out); a wide soft meeting with the ground */
                if (aloP && !hzP)
                {   /* THE FOUR MENDS after g26 (the Lead's list): */
                    float tr = GefNoise(float2(u * L * 1.1 - run * 1.3 + seed * 17.0, s * 2.2 + seed * 5.0)) * 0.6 + GefNoise(float2(u * L * 3.7 - run * 2.6 + seed * 29.0, s * 5.0 + seed * 3.0)) * 0.4;
                    a *= smoothstep(0.36, 0.62, tr) * 1.25;                                   /* (b) torn into uneven shreds, holes right through, not one even bar */
                    a *= lerp(lerp(0.35, 1.0, smoothstep(2.0, 12.0, me)), 1.0, hkP);          /* (a) the LOW layer is see-through near the eye, so the blue shadow and the snow's grain survive at his feet (in life one sees the ground at one's boots through drifting snow and loses it some metres out) */
                    a *= smoothstep(1.5, 6.0, me);                                            /* (4) the lens blot: nothing of it is drawn within 1.5 m of the eye, full only from 6 m */
                }
                a *= saturate((scene - me) / 0.35) * saturate((me - _GES_PlumeB.w) / 3.0) * (1.0 - smoothstep(_GES_PlumeB.y, _GES_PlumeB.z, me)); // gone within 2.5 m of the lens: a ribbon that close smeared half the sky
                float3 ev = normalize(_WorldSpaceCameraPos - i.ws); half3 sunK = 1;
                if (_GEF_Haze.w > 0)
                {   // lit like the running layer (SnowWindSheet): bright and warm toward the sun, dark and blue in a trunk's shadow
                    half hz = saturate(_GEF_Haze.w); half lit = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws));
                    half fwd = saturate(dot(-ev, normalize(_GEF_Haze.xyz))); fwd *= fwd; fwd *= fwd;
                    sunK = lerp(half3(1, 1, 1), lerp(half3(0.62, 0.72, 0.90), half3(1.10, 1.02, 0.86) * (1.0 + 1.5 * fwd), lit), hz);
                    a *= lerp(1.0, lerp(0.7, 1.0 + 0.9 * fwd, lit), hz);
                }
                bool rmpP = _GES_CoverOn.w > 0.5 && _GES_PlumeB.x > 1.5 && _GES_PlumeB.x < 2.5 && !hzP; float overK = 0.0; if ((aloP || rmpP) && _GES_CoverOn.x > 0) { float2 uvo = (i.ws.xz - _GES_MapWin.xy) * _GES_MapWin.z; float hwl = GesTurn(uvo).b * 8.0; if (rmpP) { float2 duo = _GEF_Wind.xy * _GES_MapWin.z * 0.6; hwl = max(hwl, max(GesTurn(uvo + duo).b, GesTurn(uvo - duo).b) * 8.0); } /* the ramp: no gap over the wall's own thickness */ float hag = i.ws.y - SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uvo, 0).r; overK = hwl > 0.25 ? smoothstep(hwl, hwl + 0.4, hag) : 0.0; } /* snow aloft passes OVER a wall: it is cut only below the wall's height. The map knows that height only within about 3 m behind the wall; farther into the lee it is still cut at every height */
                if (_GES_CoverOn.x > 0) { float4 cv2 = GesCover((i.ws.xz - _GES_MapWin.xy) * _GES_MapWin.z); a *= lerp(smoothstep(0.05, 0.4, cv2.r * 1.5), (1.0 - cv2.b) * (1.0 - cv2.a * (puffP || overK > 0.5 ? 0.0 : 1.0)), max(i.spill, max(puffP ? 1.0 : 0.0, overK))); } /* a puff is not cut by the lee or the wall's footprint (it must pass over the top edge; the wall itself hides what is behind it), only by a roof */ /* the spill over a wall is the one thing seen in its lee */ // BUILDINGS: a streamer is cut where it meets a wall; none over a room or a lee
                if (_GES_Count.x > 0.5) { if (_GES_PlumeB.x > 0.5 && _GES_PlumeB.x < 1.5) return half4(1, 0, 1, 1); discard; } // the bench's COUNT: every far plume that stands is painted flat pink, everything else of the wind hidden
                a *= 0.7 * i.k.w; if (a < 0.003) discard;
                half3 c = max(_GEF_AirSnowCol.rgb, _GE_Wx.rgb * _GE_Wx.a) * 1.06;
                float3 d0 = i.ws - _GES_Fire0.xyz, d1 = i.ws - _GES_Fire1.xyz;
                c += _GES_FireCol0.rgb * (_GES_Fire0.w * 2.2 / (dot(d0, d0) + 1.5)) + _GES_FireCol1.rgb * (_GES_Fire1.w * 2.2 / (dot(d1, d1) + 1.5));
                c *= sunK; if (aloP) c *= lerp(1.0, 0.7, hkP); /* (c) above head height it is a veil that DIMS what is behind it: greyer, and it takes more of the far trees away than it adds white */
                if (farP) c *= lerp(half3(0.50, 0.58, 0.74), half3(1, 1, 1), smoothstep(-0.5, 0.35, s * i.uv.z)); /* a plume has an under side the sky does not light: grey-blue below, lit on top. White on white fog it could not be seen (g15) */ { half3 cf = MixFog(c, ComputeFogFactor(i.pos.z)); c = lerp(cf, c, _GES_PlumeB.x > 0.5 && _GES_PlumeB.x < 1.5 ? 0.5 : 0.0); } // a far plume keeps half its own light through the fog: spindrift off a crest is lit snow, brighter than the air before it (g13: at 70 m it had the fog's own colour and could not be seen)
                return half4(c * a, a * (farP ? 0.85 : aloP ? lerp(0.55, 0.85, hkP) : 0.55));
            }
            ENDHLSL
        }
    }
}
