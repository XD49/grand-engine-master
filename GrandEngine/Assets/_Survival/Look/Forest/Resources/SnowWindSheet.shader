// SNOW-LOOK-2 pass 2 (bench, Coder 7), GROUND WIND: loose snow the wind lifts off the ground and drives over it in thin sheets and streamers, knee-low, in gusts.
// In nature: loose dry snow starts to creep along the surface at about 4-5 m/s of wind and is lifted into a running layer above about 8-10 m/s (thresholds from
// the Lead's brief; no source checked by me: UNVERIFIED). It runs along the world's one wind, thickens in gusts, and is thin in the lee of a trunk.
// HOW IT IS DRAWN: scrolling sheets, no particles. Two flat grids (48 m square, 1 m cells) lie 12 cm and 40 cm over the snow round each camera; their height comes
// from the game's own snow (the _GES_Map window SnowLook copies), so they follow every drift. Graphics card only: 2 draws, about 9,000 triangles, no script work per frame.
Shader "GE/Survival/Look/SnowWind"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-5" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "SnowWind"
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
            half4 _GES_B; half4 _GE_Wx; float4 _GES_MapWin; float4 _GES_Fire0; float4 _GES_Fire1; half4 _GES_FireCol0; half4 _GES_FireCol1; half4 _GEF_AirSnowCol;
            float4 _GEF_Haze; // look.day_haze: xyz toward the sun, w its strength (0 = off: nothing below changes)
            float4 _GES_Sheet; // x = this sheet's height over the snow m, y = its strength 0..1 (the upper sheet only in strong wind), z = half the grid's side m, w = its seed
            TEXTURE2D(_GES_Map); SAMPLER(sampler_GES_Map); TEXTURE2D(_GES_Feet); SAMPLER(sampler_GES_Feet);
            TEXTURE2D(_GES_Field); float4 _GES_High; // WIND SYSTEM: the world wind field round this camera (r speed factor, g the streamers' sideways shift m, b lift, a spill); x = how far a gust lifts the layer
            struct A { float4 v : POSITION; };
            struct V { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; float4 sp : TEXCOORD1; float edge : TEXCOORD2; float4 fld : TEXCOORD3; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.v.xyz);
                float2 uv = (ws.xz - _GES_MapWin.xy) * _GES_MapWin.z;
                float4 mp = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0); float h = mp.r;
                float4 fd = _GES_High.y > 0 ? SAMPLE_TEXTURE2D_LOD(_GES_Field, sampler_LinearClamp, uv, 0) : float4(1, 0, 0, 0);
                // LOOSE SNOW FEEDS IT: deep loose snow gives much, a packed trail or a scoured crust little (g = loose m, b = what feet pressed m)
                float feed = lerp(0.35, 1.0, smoothstep(0.0, 0.08, mp.g)) * (1.0 - 0.7 * saturate(mp.b / 0.05));
                // HEIGHT, first cut: in a gust the layer LIFTS (creep to knee, the upper one to waist), more where the air climbs a face or leaves a lip
                float up = 1.0 + _GES_High.x * (GesGustK(ws.xz, _GES_B.z) * _GES_B.z * saturate(fd.r) + 1.1 * fd.b + 0.8 * fd.a * saturate(fd.r)); // _GES_High.x is 0 now: a raised sheet read as a plastic film from the side (g11). The sheet is the lowest centimetres only; height = the streamers (SnowWindPlume)
                o.fld = float4(fd.r, fd.g, feed, up);
                float t = _GEF_Wind.w; // the sheet heaves a little as it runs
                ws.y = h + _GES_Sheet.x * up * (0.75 + 0.5 * GefNoise((ws.xz - _GES_Run.yz * 1.5) * 0.21 + _GES_Sheet.w));
                if (_GES_CoverOn.x > 0) { float4 cvv = GesCover(uv); float lfv = cvv.g * (1.0 - cvv.a); ws.y += 0.0 * lfv * lfv * smoothstep(0.3, 1.0, _GES_B.z); /* g22: raised, the layer read as a FILM with hard folds (its mesh is coarse). Height 0 again; the lift is the streamers' work */ } /* batch 5, LIFT: in the last 3 m before a windward face the layer leaves the ground, up to 0.8 m at the face's middle in a gale; nothing in calm air */
                o.edge = (all(uv > 0.02) && all(uv < 0.98)) ? saturate((1.0 - max(abs(i.v.x), abs(i.v.z)) / _GES_Sheet.z) * 4.0) : 0.0;
                o.ws = ws; o.pos = TransformWorldToHClip(ws); o.sp = ComputeScreenPos(o.pos); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x); float t = _GEF_Wind.w, ms = _GEF_Wind.z;
                float gust = GesGustK(i.ws.xz, _GES_B.z); // gusts: patches some 20 m across that travel with the wind; between them the layer all but dies
                /* DEFLECTION, batch 3. (a) IN A GALE THE LAYER NEVER DROPS TO NOTHING: a steady floor with the gusts on top (real: above about 12 m/s the ground drift is unbroken, gusts only thicken it). */
                gust = max(gust, 0.12 * smoothstep(0.7, 1.0, _GES_B.z) * _GES_CoverOn.y); /* look.snow_gale_floor */
                /* (b) MORE SNOW IN FASTER AIR: beside a wall's end the air speeds up and its lines crowd together; the same snow passes through a narrower band, so the band is denser and steady. Density only, no light of its own. */
                float2 uv0 = (i.ws.xz - _GES_MapWin.xy) * _GES_MapWin.z; float csh = 1.0, clf = 0.0, shf = 0.0;
                float nearW = 0.0;
                if (_GES_CoverOn.x > 0)
                {   /* batch 4: the shift is read smoothed over about 1 m (a rounder turn), and the same four points tell whether a wall stands within half a metre */
                    float4 c0 = GesCover(uv0); csh = c0.r * 1.5; clf = c0.g * (1.0 - c0.a); float e5 = 0.5 * _GES_MapWin.z; shf = GesShift(uv0) * 0.34; nearW = c0.a;
                    float2 o4[4] = { float2(e5, 0), float2(-e5, 0), float2(0, e5), float2(0, -e5) };
                    for (int w4 = 0; w4 < 4; w4++) { shf += GesShift(uv0 + o4[w4]) * 0.165; nearW = max(nearW, GesCover(uv0 + o4[w4]).a); }
                    nearW = saturate(nearW * 2.0); clf *= 1.0 - nearW;
                }
                if (gust <= 0.001 && _GES_LW[0].w <= 0) discard; // between gusts there is nothing to draw: the pixel stops here (same picture, less work)
                float2 wf = GesWindFrame(i.ws.xz); float along = wf.y, across = wf.x + i.fld.y; float run = _GES_Run.x;
                float crowd = fwidth(across + shf) / max(fwidth(across), 1e-4); float fast = max(saturate((csh - 1.0) / 0.35), saturate((crowd - 1.25) / 1.25) * (1.0 - nearW)) * step(0.5, _GES_CoverOn.x); /* no crowding boost within half a metre of a wall (g19: a hard line along its foot) */ gust = max(gust, fast);
                across += shf; /* DEFLECTION, batch 2: the snakes run round a wall (this layer carries most of what is seen) */ // the streamers follow the bent wind round what bends it; // the snow runs a little slower than the wind that carries it; summed, so a change of wind never jumps
                // streamers: long along the wind, thin across it, two sizes, the finer one running faster
                float s1 = GefNoise(float2(across * 0.55 + _GES_Sheet.w, (along - run) * 0.07));
                float s2 = GefNoise(float2(across * 1.9 + 3.1 + _GES_Sheet.w * 2.0, (along - run * 1.35) * 0.16));
                float st = s1 * 0.6 + s2 * 0.4;
                // SECOND PASS (the first did not move: a long streak sliding along itself shows no change to a standing eye). Real blown snow runs in SNAKES: thin bright
                // lines a hand to a metre wide that wriggle sideways as they run, and along each the snow comes in short puffs that race past with the wind.
                float ax = across + (GefNoise(float2((along - run * 1.1) * 0.22, across * 0.15 + _GES_Sheet.w)) - 0.5) * 1.8 + (GefNoise(float2((along - run * 1.6) * 0.7 + 9.1, across * 0.4)) - 0.5) * 0.5;
                float r1 = 1.0 - abs(2.0 * GefNoise(float2(ax * 0.42 + _GES_Sheet.w, (along - run) * 0.05)) - 1.0);
                float r2 = 1.0 - abs(2.0 * GefNoise(float2(ax * 1.25 + 3.1 + _GES_Sheet.w * 2.0, (along - run * 1.3) * 0.11)) - 1.0);
                float puff = lerp(0.0, 0.1, _GES_B.z * _GES_B.z) + smoothstep(lerp(0.42, 0.3, _GES_B.z), 0.7, GefNoise(float2((along - run * 1.15) * 0.8 + _GES_Sheet.w, ax * 0.8)));
                float k = _GES_B.z * _GES_Sheet.y; // 0..1 by the weather's wind
                // THIRD PASS: in a fresh wind the snakes are FEW, THIN and SHARP (a hand to a forearm wide, tens of metres long); they widen and join as the wind rises
                // run g13: those were thin white WIRES that looked drawn. Now a fresh wind's snakes are wider (a hand and more), soft at the edge, and broken into short
                // puffs that pass in a moment (no unbroken line)
                float k2 = saturate(k * k + 0.7 * fast), lo1 = lerp(0.68, 0.52, k2), hi1 = lerp(0.97, 0.93, k2);
                float snake = max(smoothstep(lo1, hi1, r1), 0.8 * smoothstep(lerp(0.78, 0.60, k2), lerp(0.98, 0.95, k2), r2)) * puff;
                // white on white shows little: under the low sun each snake throws a thin shadow on the snow beside it, on the side away from the sun
                float shd = 0.0;
                if (_GEF_Haze.w > 0 && _GES_Sheet.x < 0.2)
                { float sa = dot(normalize(_GEF_Haze.xz + 1e-5), ac); float r1s = 1.0 - abs(2.0 * GefNoise(float2((ax + sa * 0.22) * 0.42 + _GES_Sheet.w, (along - run) * 0.05)) - 1.0); shd = saturate(smoothstep(lo1, hi1, r1s) * puff - snake) * gust * smoothstep(0.0, 0.25, k); }
                float a = (snake * (1.3 + 0.4 * (1.0 - k)) + smoothstep(0.5, 0.85, st) * k * k * 0.3) * gust * smoothstep(0.0, 0.25, k) * (0.8 + 0.4 * k); // snakes already in a fresh wind;
                a *= smoothstep(0.2, 0.85, i.fld.x) * (1.0 + 1.2 * saturate(i.fld.x - 1.0)); shd *= smoothstep(0.2, 0.85, i.fld.x);
                a *= (1.0 + 0.8 * fast) * (1.0 + 1.5 * clf); /* the corner streams; and before a face the slowed air is thick with the snow it can no longer carry */
                // slack in a lee: the world wind's layer dies there; thicker on a crest
                for (int q = 0; q < 4; q++)
                {   // LOCAL WINDS (a downwash, the searcher's): snakes thrown OUTWARD from under the source in a ring, on top of the world wind's
                    float4 L = _GES_LW[q]; float2 d = i.ws.xz - L.xy; float r = length(d), pr = L.w > 0 ? GesLocalProf(r / L.z) : 0.0;
                    if (pr > 0.001)
                    {
                        float rn = 1.0 - abs(2.0 * GesRadial(d, r, 34.0, 0.045, _GES_Run.w, q * 7.0 + _GES_Sheet.w) - 1.0); // SPOKES: many thin lines that point away from the middle and fan out
                        float pf = 0.15 + 0.85 * smoothstep(0.3, 0.65, GesRadial(d, r, 11.0, 0.55, _GES_Run.w * 1.3, q * 3.0 + 21.0 + _GES_Sheet.w)); // and puffs that race outward along them
                        a += saturate(L.w) * pr * (smoothstep(0.74, 0.94, rn) * pf * 3.2 + 0.18 * pf) * (_GES_Sheet.x > 0.2 ? 0.7 : 1.0);
                    }
                }
                // (the line above this loop:) a thin haze between them only in a gale; between gusts the ground is CLEAR, in a gale too
                // thin in the lee of a trunk (the tail of the trees' feet, where SnowLook has drawn them) and thicker off a crest
                float2 uv = (i.ws.xz - _GES_MapWin.xy) * _GES_MapWin.z;
                float feet = SAMPLE_TEXTURE2D_LOD(_GES_Feet, sampler_GES_Feet, uv, 0).r; float F = 1.0 - 0.75 * saturate(feet / 0.04);
                // soft where it meets a trunk, a rock, the ground itself; gone right at the lens
                float2 suv = i.sp.xy / i.sp.w; float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams); float me = i.sp.w;
                if (_GES_CoverOn.x > 0) F *= GesCover(uv).r * 1.5; // no running snow in a wall's lee or in a room; a jet through a gap
                F *= i.fld.z; F *= saturate((scene - me) / 0.35) * saturate((me - 0.6) / 1.5) * i.edge;
                // seen edge-on a flat sheet stacks into hard bands: it thins as the eye's line flattens, and with distance
                float3 ev = normalize(_WorldSpaceCameraPos - i.ws);
                F *= lerp(0.25, 1.0, smoothstep(0.03, 0.30, abs(ev.y))) * (1.0 - smoothstep(12.0, 23.0, me)); a *= F; shd *= F;
                half3 sunK = 1; // UNDER THE LOW HAZY SUN (look.day_haze): blown snow is a thin cloud of ice grains. Grains throw light mostly onward, so the cloud lights up
                if (_GEF_Haze.w > 0)   // when you look toward the sun through it, warm like the sun; where a trunk's shadow crosses it the cloud is dark and blue. So the wind draws the light's lanes low over the ground
                {
                    half hz = saturate(_GEF_Haze.w); float3 o1 = float3(ac.x, 0, ac.y) * 0.12, o2 = float3(wd.x, 0, wd.y) * 0.12; // four readings 24 cm apart: a one-pixel gap between two shadows no longer draws a bright wire
                    #ifdef _GES_LIGHT
                    half lit = 0.5 * (MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws + o1)) + MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws - o2))); // the cheaper wind: two readings
                #else
                    half lit = 0.25 * (MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws + o1)) + MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws - o1)) + MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws + o2)) + MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws - o2)));
                #endif
                    shd *= hz * lit;
                    half fwd = saturate(dot(-ev, normalize(_GEF_Haze.xyz))); fwd *= fwd; fwd *= fwd;
                    sunK = lerp(half3(1, 1, 1), lerp(half3(0.62, 0.72, 0.90), half3(1.10, 1.02, 0.86) * (1.0 + 2.5 * fwd), lit), hz);
                    a *= lerp(1.0, lerp(0.7, 1.0 + 0.9 * fwd, lit), hz);
                }
                a *= 0.8; shd *= step(0.0001, _GEF_Haze.w); if (a < 0.003 && shd < 0.01) discard;
                // blown snow is lit like falling snow: by the sky, and warm by a fire near it
                // never darker than the snow it runs over (by day the snow has the air's colour, _GE_Wx)
                half3 c = max(_GEF_AirSnowCol.rgb, _GE_Wx.rgb * _GE_Wx.a) * 1.06;
                float3 d0 = i.ws - _GES_Fire0.xyz, d1 = i.ws - _GES_Fire1.xyz;
                c += _GES_FireCol0.rgb * (_GES_Fire0.w * 2.2 / (dot(d0, d0) + 1.5)) + _GES_FireCol1.rgb * (_GES_Fire1.w * 2.2 / (dot(d1, d1) + 1.5));
                c *= sunK; c = MixFog(c, ComputeFogFactor(i.pos.z));
                return half4(c * a, a * 0.55 + shd * 0.3); // the snake's shadow only darkens what lies under it // it adds its own light and hides only half of what lies behind: a veil, not a lid
            }
            ENDHLSL
        }
    }
}
