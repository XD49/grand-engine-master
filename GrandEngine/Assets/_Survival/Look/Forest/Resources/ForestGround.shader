// FOREST-LOOK-1 (bench, Coder 7, 1 Jan 2027): the game's ground (Core/Shaders/GroundVertexLit.shader as of trunk 67923c3d4, copied whole) with the snow levers
// of the look bench added. It stands in for the game's ground shader only while a snow or air lever is on; with every lever at 0 it draws what the game's draws.
// To go into the game these lines belong INSIDE GroundVertexLit (Core, Coder 4): this copy will fall behind the first time that file changes.
// Added (each marked FOREST-LOOK): _GEF_Snow x = sparkle, y = blue-grey shade, z = wind ridges, w = the fire's shadows on the snow; the air of ForestAir.hlsl.
Shader "GE/Survival/Look/ForestGround"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _SnowColor ("Snow colour (the chunks set it from the look)", Color) = (0.9, 0.91, 0.94, 1)
        _EdgeNoise ("Snow edge: noise in cover units", Float) = 0.7
        _EdgeScale ("Snow edge: noise cycles per metre", Float) = 1.3
        _EdgeSoft ("Snow edge: softness in cover units", Float) = 0.1
        _PackedTint ("LEVEL-PACK: packed snow on top = the snow colour times this (a value step, almost no hue)", Color) = (0.885, 0.885, 0.895, 1)
        _PackedGloss ("LEVEL-PACK2: packed snow sheen (sun highlight strength)", Float) = 0.22
        _PackedNear ("LEVEL-PACK2: packed look full out to this distance, m", Float) = 14
        _PackedFar ("LEVEL-PACK2: packed look gone at this distance (far scoured crust stays plain snow), m", Float) = 40
        _NoShadows ("1 = take no sun shadows (TERRAIN-1 far land: the near ground's edge cast thin lines up it)", Float) = 0
        _BareShadeFloor ("Bare ground in shade: at least this share of the light on flat open ground", Float) = 0.6
        _LipLight ("SNOW-EDGE: a convex lip this much brighter at full bend (snow on an edge catches light)", Float) = 0.15
        _FootDark ("SNOW-EDGE: a concave foot this much darker at full bend (a soft hollow, not a black line)", Float) = 0.22
        _BendFull ("SNOW-EDGE: bend (m per m) that counts as full", Float) = 0.8
        _WallWrap ("SNOW-EDGE: snow walls wrap the light this much (snow scatters: no flat grey wall)", Float) = 0.35
        _BareDayMul ("PIT-LIGHT: this material's share of the day lift on bare ground (the far land sets 0)", Float) = 1
        _FogMax ("BIOME-1: at most this share of fog (the far land sets it under 1: its walls stay as shapes through the haze)", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_fragment _ _GES_LIGHT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define GES_COVER
            #include "ForestAir.hlsl"
            half4 _GEF_Snow; half4 _GEF_ShadeCol; // FOREST-LOOK: x = sparkle, y = shade tint, z = wind ridges, w = fire shadows on the snow; the shade's tint (linear)
            // SNOW-LOOK-2 (SnowLook sets them; all 0 = these lines do nothing). A: x form, y blue, z kinds, w contact. B: x tracks, y sparkle, z blown snow (by the wind), w fire.
            // C: x wells, w = a lever that reads the window is on. MapWin: uv = (xz - xy) * z, w = the window is ready. Map: R surface m, G loose snow m, B pressed by feet m, A born crust m.
            half4 _GES_A; half4 _GES_B; half4 _GES_C; half4 _GES_D; float4 _GES_Carve; float4 _GES_MapWin; float4 _GES_Fire0; float4 _GES_Fire1; half4 _GES_FireCol0; half4 _GES_FireCol1;
            TEXTURE2D(_GES_Map); SAMPLER(sampler_GES_Map); TEXTURE2D(_GES_Feet); SAMPLER(sampler_GES_Feet);
        #if defined(_GES_LIGHT)
            // THE LIGHT SNOW (look.snow_light, for the laptop): the same smooth noise, read from a small picture of random numbers instead of worked out for every pixel.
            // One reading fetches the four corner values the sum needs (worked out, each corner costs about ten sums). Same sizes, same strengths, same fade distances:
            // only WHERE each bump lies differs. The numbers come round every 256 cells (the worked-out ones every 1024): 54 m for the finest bumps, kilometres for the big ones.
            TEXTURE2D(_GES_Noise); // read through URP's own sampler_PointRepeat
            float GesNoiseTex(float2 p)
            {
                float2 c = floor(p), f = p - c, u = f * f * (3.0 - 2.0 * f);
                float4 g = GATHER_TEXTURE2D(_GES_Noise, sampler_PointRepeat, (c + 1.0) / 256.0); // x = (0,1), y = (1,1), z = (1,0), w = (0,0)
                return lerp(lerp(g.w, g.z, u.x), lerp(g.x, g.y, u.x), u.y);
            }
            #define GefNoise GesNoiseTex
        #endif
            float GesH(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0).r; }
            float GesF(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_GES_Feet, sampler_GES_Feet, uv, 0).r; }
            half GesFoot(float m, float mu) { return saturate((m - mu) * 4.0) * smoothstep(0.2, 0.5, m); } // the steep upwind face of a lump, where it sees least sky. One side only: a band all round at one height draws closed loops
            // pass 3c: the snow surface's height in metres at p (x across the carving wind, y along it, metres). Four sizes whose strengths w change from place to place, each
            // on its own turned lattice, so no size, row or direction comes back. Smooth all through: no step, no threshold, so nothing can draw an edge
            float GesRelief(float2 p, half4 w)
            {
                float2 a = float2(p.x / 2.6, p.y / 4.4); a = float2(a.x * 0.80 - a.y * 0.60, a.x * 0.60 + a.y * 0.80) + 8.8;
                float2 b = float2(p.x / 1.15, p.y / 2.1); b = float2(b.x * 0.92 + b.y * 0.39, b.y * 0.92 - b.x * 0.39) + 3.1;
                float2 c = float2(p.x / 0.52, p.y / 0.9); c = float2(c.x * 0.53 - c.y * 0.85, c.x * 0.85 + c.y * 0.53) + 5.7;
                float2 d = float2(p.x / 0.21, p.y / 0.33); d = float2(d.x * 0.97 + d.y * 0.26, d.y * 0.97 - d.x * 0.26) + 1.9;
                return GefNoise(a) * w.x + GefNoise(b) * w.y + GefNoise(c) * w.z + GefNoise(d) * w.w;
            }
            half4 _GEF_Soft, _GEF_Warm; // look.day_haze: x = a shadow edge's width per metre from its caster, y = the widest, m. look.day_colour: rgb = the sun's tint on snow it strikes, a = how much
        #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
            // THE SUN IN FOG IS A WIDE LAMP (the director: "because it diffuses in the fog, the shadow needs to be softer at the edge"). A shadow is sharp at the foot of the
            // trunk and widens with the distance from it. Eight readings of the shadow picture find how far off the thing that casts is; twelve more blur by that width.
            half GesSoftSun(float3 p, float3 n, float3 L, float2 pix, half hard)
            {
                float4 sc = TransformWorldToShadowCoord(p); if (sc.z <= 0.0 || sc.z >= 1.0) return hard;
                float dz = TransformWorldToShadowCoord(p + L).z - sc.z; if (abs(dz) < 1e-6) return hard;               // the shadow picture's depth per metre toward the sun
                float3 t = normalize(cross(n, L) + 1e-4), g = normalize(cross(t, n)) * min(3.0, 1.0 / max(0.2, dot(n, L))); // across the shadow and along it, both ON the ground
                float a = InterleavedGradientNoise(pix, 0) * 6.2832; float2 rx = float2(cos(a), sin(a));
                static const float2 ring[12] = { float2(0.0, 0.25), float2(-0.45, -0.1), float2(0.4, -0.35), float2(0.75, 0.2), float2(-0.2, 0.7), float2(-0.8, 0.35), float2(-0.55, -0.65), float2(0.1, -0.9), float2(0.8, -0.55), float2(0.45, 0.8), float2(-0.95, -0.15), float2(0.98, 0.1) };
                float sum = 0.0, cnt = 0.0;
                for (int k = 0; k < 8; k++)
                {
                    float2 o = float2(ring[k].x * rx.x - ring[k].y * rx.y, ring[k].x * rx.y + ring[k].y * rx.x) * _GEF_Soft.y;
                    float4 c = TransformWorldToShadowCoord(p + t * o.x + g * o.y);
                    float m = (SAMPLE_TEXTURE2D_LOD(_MainLightShadowmapTexture, sampler_PointClamp, c.xy, 0).r - c.z) / dz;   // metres toward the sun to what stands there
                    if (m > 0.2 && c.z > 0.0 && c.z < 1.0) { sum += m; cnt += 1.0; }
                }
                if (cnt < 0.5) return 1.0;
                float w = clamp(sum / cnt * _GEF_Soft.x, 0.03, _GEF_Soft.y); float lit = 0.0;
                for (int j = 0; j < 12; j++)
                {
                    float2 o = float2(ring[j].x * rx.x - ring[j].y * rx.y, ring[j].x * rx.y + ring[j].y * rx.x) * w;
                    float4 c = TransformWorldToShadowCoord(p + t * o.x + g * o.y);
                    lit += (c.z <= 0.0 || c.z >= 1.0) ? 1.0 : SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, c.xyz);
                }
                return lerp(lerp(1.0, lit / 12.0, GetMainLightShadowParams().x), 1.0, GetMainLightShadowFade(p));
            }
        #endif
            // pass 3d: the two big sizes of GesRelief alone, at full strength everywhere (0..1): the field the drift lines are cut from, so a line lies on a bump's flank
            float GesLump(float2 p)
            {
                float2 a = float2(p.x / 2.6, p.y / 4.4); a = float2(a.x * 0.80 + a.y * 0.60, a.y * 0.80 - a.x * 0.60) + 8.8;
                float2 b = float2(p.x / 1.15, p.y / 2.1); b = float2(b.x * 0.92 - b.y * 0.39, b.y * 0.92 + b.x * 0.39) + 3.1;
                return GefNoise(a) * 0.6 + GefNoise(b) * 0.4;
            }
            float GefRidge(float2 q) { return GefNoise(q) * 0.65 + GefNoise(q * 2.3 + 7.7) * 0.35; }

            CBUFFER_START(UnityPerMaterial)
            float _NoShadows; float _BareDayMul;
                half4 _Tint; half4 _SnowColor; half4 _PackedTint; float _PackedGloss; float _PackedNear; float _PackedFar; float _EdgeNoise; float _EdgeScale; float _EdgeSoft; float _BareShadeFloor; float _LipLight; float _FootDark; float _BendFull; float _WallWrap; float _FogMax;
            CBUFFER_END
            half4 _GE_WxPk; // the BAND fix: x = share of the packed tint kept by day (0 = none, 1 = all), y = day feather of the packed edge 0..1
            half _GE_BareDay; // PIT-LIGHT (director 12-17): by day bare ground takes this share of the air-colour lift (0 = off, night 0)
            half4 _GE_Rock; half4 _GE_RockCol; // ROCK-1 (PULL-1, Lead 12-17): x/y = cos of the slope where bare rock starts / is full, z = on (0 = off: as before), w = how much of the day air lift the rock keeps off
            half _GE_SootBare; // SOOT-2: how strong soot is on bare ground, a share of its strength on snow (0 = none there)
            float4 _GE_Soot; float4 _GE_SootWin; float4 _GE_SootFarWin; half4 _GE_SootCol; // SOOT-1 (Core/SnowSoot sets them): x = on (0 = off: as before), y = soot in a full byte, z/w = where the fine cells give way to the coarse, m
            TEXTURE2D(_GE_SootNear); SAMPLER(sampler_GE_SootNear); TEXTURE2D(_GE_SootFar); SAMPLER(sampler_GE_SootFar);
            half4 _GE_Wx; // WX-DAY (the WX-0 port): rgb = the day air, a = how far flat open snow goes to it (0 = off: the look as before)

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; float2 uv : TEXCOORD0; float2 uv1 : TEXCOORD1; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                half4  color      : COLOR;
                float  fog        : TEXCOORD2;
                float2 cover      : TEXCOORD3;
                float  bend       : TEXCOORD4;
            };

            Varyings vert (Attributes a)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(a.positionOS.xyz);
                o.positionCS = p.positionCS; o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(a.normalOS);
                o.color = a.color * _Tint;
                o.fog = ComputeFogFactor(p.positionCS.z);
                o.cover = a.uv; o.bend = a.uv1.x;
                return o;
            }

            float Hash21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float ValueNoise(float2 p)
            {
                float2 c = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash21(c), Hash21(c + float2(1, 0)), u.x), lerp(Hash21(c + float2(0, 1)), Hash21(c + 1), u.x), u.y);
            }

            // SOOT-1: how black the snow is here, 0..1. Fine 0.25 m cells near him, 4 m averages past them; the edge is broken by noise of the world's own, so it never follows the cells
            half Soot(float3 p)
            {
                float d = distance(p, _WorldSpaceCameraPos), nr = 1 - smoothstep(_GE_Soot.z, _GE_Soot.w, d); float2 off = abs(p.xz - _GE_SootWin.xy); nr *= max(off.x, off.y) < _GE_SootWin.z ? 1 : 0;
                float k = 0;
                if (nr > 0)
                {
                    float2 w = float2(ValueNoise(p.xz * 2.3 + 5.1), ValueNoise(p.xz * 2.3 + 41.7)) - 0.5;                        // the place read wanders by up to 0.12 m
                    float s = SAMPLE_TEXTURE2D_LOD(_GE_SootNear, sampler_GE_SootNear, (p.xz + w * 0.24 + 0.125) * _GE_SootWin.w, 0).r * _GE_Soot.y;
                    float nz = ValueNoise(p.xz * 1.7 + 9.3) * 0.5 + ValueNoise(p.xz * 6.1 + 23.9) * 0.32 + ValueNoise(p.xz * 17.0 + 3.7) * 0.18;
                    k = saturate(s + (nz - 0.5) * 1.1 * saturate(s * 4) * saturate(1.7 - s)) * (1 - _GE_SootFarWin.w * (1 - smoothstep(0.25, 0.75, ValueNoise(p.xz * 0.9 + 61.3) * 0.45 + ValueNoise(p.xz * 3.7 + 12.9) * 0.35 + ValueNoise(p.xz * 11.0 + 31.1) * 0.2))); // the middle too is flecked, never one flat black
                }
                if (nr < 1)
                {
                    float2 uv = (p.xz - _GE_SootFarWin.xy) * _GE_SootFarWin.z; float f = 0;
                    if (all(uv > 0) && all(uv < 1)) f = SAMPLE_TEXTURE2D_LOD(_GE_SootFar, sampler_GE_SootFar, uv, 0).r;
                    k = lerp(saturate(f + (ValueNoise(p.xz * 0.31 + 2.2) - 0.5) * 0.5 * saturate(f * 3) * saturate(1.4 - f)) * (1 - _GE_SootFarWin.w * 0.5), k, nr);
                }
                return k;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half3 baseCol = i.color.rgb; half bare = 0; half pkShow = 0; half soot = 0;
                if (i.cover.y > 0.5)
                {
                    float2 q = i.positionWS.xz * _EdgeScale;
                    float nz = ValueNoise(q) * 0.65 + ValueNoise(q * 3.1 + 17.3) * 0.35;           // 0..1, two octaves
                    float c = i.cover.x + (nz - 0.5) * _EdgeNoise;
                    half t = smoothstep(0.5 - _EdgeSoft, 0.5 + _EdgeSoft, c);
                    // LEVEL-PACK: uv0.y - 1 = how much the top is packed snow (levelled, trodden, scoured crust): a duller, cooler white,
                    // its edge on the same noise so it is not cut on the cells
                    half fe = _GE_Wx.a > 0 ? _GE_WxPk.y : 0;                                          // by day a wider, softer packed edge
                    half pk = smoothstep(lerp(0.3, 0.0, fe), lerp(0.7, 1.0, fe), saturate(i.cover.y - 1.0) + (nz - 0.5) * lerp(0.35, 0.6, fe));
                    // LEVEL-PACK2: near the player only (a levelled patch reads at 5 m; scoured crust far off stays plain snow, no 'lakes')
                    pk *= 1.0 - smoothstep(_PackedNear, _PackedFar, distance(i.positionWS, _WorldSpaceCameraPos));
                    pkShow = pk * t;
                    baseCol = lerp(baseCol, _SnowColor.rgb * _Tint.rgb * lerp(half3(1, 1, 1), _PackedTint.rgb, pk), t); bare = 1 - t;
                    if (_GE_Soot.x > 0) { soot = Soot(i.positionWS); half so = soot * t; baseCol = lerp(baseCol, _GE_SootCol.rgb * _Tint.rgb, so * _GE_SootCol.a); pkShow *= 1 - so; } // SOOT-1: on the snow; bare ground below
                }
                // ROCK-1 (Lead 12-17 ruling 1): steep ground draws as dark bare rock (the snow does not hold there), so a wall reads as a
                // wall: by the slope, its line broken by noise, faint strata along the height
                half rockK = 0;
                if (_GE_Rock.z > 0)
                {
                    float ny = normalize(i.normalWS).y;
                    half rk = saturate((_GE_Rock.x - ny) / max(1e-3, _GE_Rock.x - _GE_Rock.y));
                    // FAST-1 (director 12-17: black footprints): a footprint's or a dug hole's wall is steep but tight (high bend) and close:
                    // no rock there, only on broad faces
                    rk *= 1 - saturate(abs(i.bend) / max(1e-3, _BendFull * 0.3));
                    rk *= smoothstep(8.0, 22.0, distance(i.positionWS, _WorldSpaceCameraPos));
                    // big patches (6-15 m) with a finer break, not streaks; snow stays where the face eases (a ledge: the slope drops back under the start)
                    float3 pw = i.positionWS;
                    float nzR = ValueNoise(pw.xz * 0.07 + pw.y * 0.05) * 0.65 + ValueNoise(pw.xz * 0.31 + pw.y * 0.2 + 7.7) * 0.35;
                    rk = smoothstep(0.3, 0.7, saturate(rk + (nzR - 0.5) * 0.55));
                    half strata = 0.88 + 0.2 * ValueNoise(pw.xz * 0.12 + float2(pw.y * 0.09, 3.3));
                    baseCol = lerp(baseCol, _GE_RockCol.rgb * strata, rk); bare = max(bare, rk); rockK = rk;
                }
                // SOOT-2 (Lead 12-30): bare ground under soot is charred earth. Not on steep rock, and not on a ground colour with alpha 0 (the crash's torn earth keeps its own dark)
                half burnt = soot * bare * (1 - rockK) * saturate(i.color.a) * saturate(_GE_SootBare * 5);
                // FAST-1: trodden snow down to the ground keeps a pressed film: a soft grey-blue, not the dark soil
                if (_GE_Rock.z > 0) { half trod = bare * (1 - rockK) * 0.85 * (1 - smoothstep(30.0, 60.0, distance(i.positionWS, _WorldSpaceCameraPos))); trod *= saturate(i.color.a); /* TORN EARTH (crash rebuild 5b): a ground colour with alpha 0 takes no pressed film (torn earth stays dark); every other ground colour has alpha 1 */ baseCol = lerp(baseCol, _SnowColor.rgb * half3(0.74, 0.79, 0.88), trod); bare *= 1 - trod; }
                float3 n = normalize(i.normalWS); float3 n0 = n; half feetF = 0; // SNOW-LOOK-2: n0 = the mesh's own slope, before any drawn form tilts it
                // FOREST-LOOK
                float camD = distance(i.positionWS, _WorldSpaceCameraPos); half snowOpen = (1 - bare) * (1 - pkShow);
                // SNOW-LOOK-2: what the game's own snow says about this point
                half sShade = 0, sLift = 0, sGrain = 0, crustK = 0, trailK = 0, sSheen = 0; float3 eye0 = normalize(_WorldSpaceCameraPos - i.positionWS);
                if (_GES_C.w > 0 && _GES_MapWin.w > 0)
                {
                    float2 uv = (i.positionWS.xz - _GES_MapWin.xy) * _GES_MapWin.z;
                    half sIn = (all(uv > 0.03) && all(uv < 0.97)) ? (1 - smoothstep(44.0, 58.0, camD)) * (1 - bare) : 0;
                    if (sIn > 0)
                    {
                        float4 sm = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0);
                        float r1 = 1.5 * _GES_MapWin.z, r2 = 5.0 * _GES_MapWin.z;
                        float hx1 = GesH(uv + float2(r1, 0)), hx0 = GesH(uv - float2(r1, 0)), hz1 = GesH(uv + float2(0, r1)), hz0 = GesH(uv - float2(0, r1));
                        float near = (hx1 + hx0 + hz1 + hz0) * 0.25 - sm.r;                                                       // + = this point lies under its surroundings 1.5 m off
                        float wide = (GesH(uv + float2(r2, r2 * 0.4)) + GesH(uv - float2(r2, r2 * 0.4)) + GesH(uv + float2(-r2 * 0.4, r2)) + GesH(uv - float2(-r2 * 0.4, r2))) * 0.25 - sm.r; // the same 5 m off
                        float2 grad = float2(hx1 - hx0, hz1 - hz0) / 3.0;                                                          // rise per metre
                        half hollow = saturate(near / 0.07) * 0.55 + saturate(wide / 0.35) * 0.45, crest = saturate(-near / 0.07) * 0.55 + saturate(-wide / 0.35) * 0.45;
                        half windward = saturate(dot(grad, _GEF_Wind.xy) * 5.0);                                                   // the face the wind climbs
                        if (_GES_C.x > 0 && camD < 34.0)
                        {   // WELLS AND TAILS: the wind scours a hollow in front of a pole and round its foot and lays a tail of snow behind. Drawn only: shade and the light's slope
                            float e = 0.125 * _GES_MapWin.z; float f = GesF(uv);
                            float2 fg = float2(GesF(uv + float2(e, 0)) - GesF(uv - float2(e, 0)), GesF(uv + float2(0, e)) - GesF(uv - float2(0, e))) / 0.25;
                            half wk = _GES_C.x * sIn * (1 - smoothstep(22.0, 34.0, camD));
                            n = normalize(n - float3(fg.x, 0, fg.y) * (wk * 0.7));
                            hollow = saturate(hollow + smoothstep(0.0, 0.11, -f) * 0.4 * wk); crest = saturate(crest + smoothstep(0.0, 0.10, f) * 0.5 * wk); feetF = f;
                        }
                        if (_GES_C.y > 0)
                        {   // DRIFT RELIEF (drawn only): wind never leaves snow flat. It lays it in long low swells across its path, a few metres apart and a few centimetres
                            // high. The game's snow grid (0.5 m) is too coarse to carry them, so here they are light and shade only: the trough a tone darker, the crest lighter
                            float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x); float2 q = float2(dot(i.positionWS.xz, wd) / 2.6, dot(i.positionWS.xz, ac) / 8.0); const float e = 0.12;
                            if (_GES_C.z > 0) q.x += (GefNoise(i.positionWS.xz / 7.0 + 2.2) - 0.5) * 1.6; // pass 3c: the swells bend, so they do not lie in even rows
                            float h0 = GefNoise(q) * 0.62 + GefNoise(q * 2.3 + 4.4) * 0.38, hx = GefNoise(q + float2(e, 0)) * 0.62 + GefNoise((q + float2(e, 0)) * 2.3 + 4.4) * 0.38, hy = GefNoise(q + float2(0, e)) * 0.62 + GefNoise((q + float2(0, e)) * 2.3 + 4.4) * 0.38;
                            half dk = _GES_C.y * sIn * (1 - trailK) * (_GES_C.z > 0 ? 0.6 : 1.0); float2 g2 = (wd * ((hx - h0) / (e * 2.6)) + ac * ((hy - h0) / (e * 8.0))) * 0.12;   // swells 12 cm high
                            n = normalize(n - float3(g2.x, 0, g2.y) * dk);
                            sShade += dk * 0.18 * smoothstep(0.55, 0.2, h0); sLift += dk * 0.04 * smoothstep(0.5, 0.8, h0);
                            windward = saturate(windward + dk * saturate((hx - h0) * 6.0)); crest = saturate(crest + dk * smoothstep(0.55, 0.8, h0) * 0.7);
                        }
                        // FORM IN FLAT LIGHT: under closed cloud the light comes from the whole sky. A hollow sees less sky and is a tone darker, a crest sees it all; a face
                        // tilted away sees less too. No sun is needed for snow to show its shape.
                        sShade += _GES_A.x * sIn * (0.16 * hollow + min(0.06, 0.5 * saturate(1.0 - n.y - 0.03)));
                        sLift += _GES_A.x * sIn * 0.035 * crest;
                        if (_GES_A.z > 0)
                        {   // SURFACE KINDS. POWDER: fresh, soft, matt, a fine even grain. WIND CRUST: where the wind has taken the loose snow (thin loose snow over the born crust,
                            // crests, the face the wind climbs) the surface is hard, a touch glossy, cut into fine ridges along the wind. PACKED TRAIL: where feet pressed it is
                            // denser, a tone darker (and bluer with the blue lever), smooth.
                            float nk = GefNoise(i.positionWS.xz * 0.33) * 0.6 + GefNoise(i.positionWS.xz * 1.4 + 9.1) * 0.4;
                            half thin = (1 - smoothstep(0.03, 0.14, sm.g)) * saturate(sm.a * 25.0);
                            trailK = _GES_A.z * sIn * smoothstep(0.008, 0.05, sm.b + (nk - 0.5) * 0.02);
                            crustK = _GES_A.z * sIn * smoothstep(0.35, 0.65, max(thin, windward * 0.8 + crest * 0.6) + (nk - 0.5) * 0.5) * (1 - trailK);
                            half powder = _GES_A.z * sIn * (1 - crustK) * (1 - trailK);
                            // the grain is drawn at the texel size of the world's textures (64 to the metre), near him only
                            // GRAIN (pass 2, the director: "so we can see that it is a bit grainy"): snow is a bed of crystals, not paint. Seen close each texel (64 to the metre,
                            // the world's texture size) is its own crystal face: most a hair lighter or darker, a few bright (a face turned to the sky), a few dark (a pit
                            // between grains). Fine on powder, coarser and flatter on crust, smeared on the trail. Past some metres the grains are smaller than a pixel and fade.
                            float gh = GefHash(floor(i.positionWS.xz * 64.0)), gh2 = GefHash(floor(i.positionWS.xz * 32.0) + 13.0);
                            half gNear = 1 - smoothstep(2.5, 13.0, camD), gK = _GES_A.z * sIn * (powder + crustK * 0.7 + trailK * 0.35);
                            half grain = ((gh - 0.5) * 0.14 + step(0.93, gh) * 0.13 - step(gh, 0.09) * 0.11 + (gh2 - 0.5) * 0.07) * gNear
                                       + (GefNoise(i.positionWS.xz * 6.0 + 3.3) - 0.5) * 0.035 * (1 - smoothstep(12.0, 34.0, camD)) + (GefNoise(i.positionWS.xz * 1.1 + 8.8) - 0.5) * 0.03;
                            sGrain += grain * gK;
                            // (pass 2's wind ripples are REMOVED, pass 3: they drew curved lines at his feet that read as ski tracks, not as snow)
                            sShade += crustK * 0.03 + trailK * 0.075;
                            sSheen = (crustK * 0.10 + trailK * 0.04 + powder * 0.025) * pow(1.0 - saturate(dot(n, eye0)), 3.0); // crust glossier than powder; all snow a touch brighter seen at a grazing angle
                        }
                        if (_GES_B.x > 0)
                        {   // TRACKS: a dent is lit only by light that went through the snow, so it is blue inside, the deeper the bluer; crumbs lie kicked out at its lip
                            half dent = saturate((sm.r - i.positionWS.y - 0.012) / 0.10) * _GES_B.x * sIn;
                            half lip = i.bend < 0 ? saturate(abs(i.bend) / max(1e-3, _BendFull)) : 0;
                            half crumb = step(0.78, GefHash(floor(i.positionWS.xz * 40.0) + 7.0)) * (1 - smoothstep(2.0, 9.0, camD));
                            sShade += dent * 0.2 + crumb * 0.07 * saturate(dent * 3.0);
                            if (_GES_C.z > 0)
                            {   // CHURNED SNOW (pass 3): where he has trodden, the edge is loose clods 5 to 8 cm across, each with its own small blue shade, beside the packed smooth middle
                                half lipBand = smoothstep(0.02, 0.2, dent) * (1 - smoothstep(0.45, 0.9, dent)) * (1 - smoothstep(10.0, 26.0, camD));
                                half clod = step(0.55, GefHash(floor(i.positionWS.xz * 14.0) + 3.0));
                                sLift += clod * lipBand * 0.09; sShade += (1 - clod) * lipBand * 0.12;
                            }
                            sLift += crumb * 0.06 * lip * _GES_B.x * sIn;
                        }
                    }
                }
                half reliefH = 0.5, scourK = 0;
                if (_GES_C.z > 0)
                {   // SURFACE RELIEF (pass 3, the director: "can snow also have surface noise bump a bit? Realistic snow texture"). A snowfield is never smooth: the wind
                    // carves it into lumps and ridges 0.3 to 2 m long (sastrugi: the steep, sharp end faces INTO the wind, the long tail runs downwind), with finer
                    // ripples and crust lumps on top, in patches: scoured hard ground beside soft. Three sizes at once. Made by rule from the world position and the one
                    // wind, so it is nailed to the ground (no crawl as he walks); each size fades out before it gets smaller than a few pixels (no shimmer).
                    float2 wd = _GES_Carve.xy, ac = float2(-wd.y, wd.x); float along = dot(i.positionWS.xz, wd), across = dot(i.positionWS.xz, ac);
                    half rk = _GES_C.z * (1 - bare) * (1 - trailK);
                    half f1 = 1 - smoothstep(70.0, 120.0, camD), f2 = 1 - smoothstep(32.0, 75.0, camD), f3 = 1 - smoothstep(9.0, 26.0, camD);
                    // pass 3c (the director: "more organic and natural ... it shouldn't repeat"; no lines). Real wind-worked snow is soft swellings of every size from a hand
                    // to a few metres, never two alike, with calm stretches between. So: ONE smooth height. How strong each size is changes from place to place (a continuous
                    // spread of sizes, not three fixed ones), the whole field is bent by a slow second noise, and each size lies on its own turned lattice.
                    float2 xz = i.positionWS.xz;
                    float2 bend = float2(GefNoise(xz / 6.3 + 11.1), GefNoise(xz / 6.3 + 47.7)) - 0.5 + (float2(GefNoise(xz / 19.0 + 2.9), GefNoise(xz / 19.0 + 71.3)) - 0.5) * 2.0;
                    float2 rp = float2(across, along) + bend * 2.2;
                    half nA = GefNoise(xz / 23.0 + 1.3), nB = GefNoise(float2(xz.x * 0.8 + xz.y * 0.6, xz.y * 0.8 - xz.x * 0.6) / 11.0 + 3.7), nC = GefNoise(float2(xz.x * 0.6 - xz.y * 0.8, xz.x * 0.8 + xz.y * 0.6) / 5.3 + 4.4);
                    half patch = smoothstep(0.25, 0.7, nB);
                    half rk1 = rk; rk *= _GES_D.y; // the bumps' strength (row; 1 = pass 3c). The grain and the whiter step keep rk1
                    half4 rw = half4(0.20 * smoothstep(0.3, 0.75, nA) * f1, 0.11 * patch * f1, 0.05 * smoothstep(0.3, 0.7, nC) * f2, 0.018 * (1.0 - 0.5 * patch) * f3) * rk;
                    const float rd = 0.3;
                    float H = GesRelief(rp, rw), Hu = GesRelief(rp - float2(0, rd), rw), Hc = GesRelief(rp + float2(rd, 0), rw);
                    float sAl = (H - Hu) / rd, sAc = (Hc - H) / rd;                       // rise per metre going downwind, and across
                    n = normalize(n - float3(wd.x * sAl + ac.x * sAc, 0, wd.y * sAl + ac.y * sAc));
                    // THE WHITE DAY: no sun shows the shape, the sky does. A bump is shaded by a WIDE gradient across the whole bump: the side the wind climbs a tone darker and
                    // bluer, the lee side a tone lighter, the low ground between a hair darker. Never a stroke along an edge (pass 3b drew pencil lines there).
                    reliefH = saturate(H / max(1e-3, 0.2 * rk));
                    sShade += min(0.17 * _GES_D.y, 0.85 * max(sAl, 0)) + rk * 0.035 * (1 - reliefH) * f1;
                    sLift += min(0.08 * _GES_D.y, 0.4 * max(-sAl, 0)) + rk1 * (0.035 + _GES_D.x); // an even lift, so the snow is as white on average as with relief off; and the row for a whiter lit snow
                    if (_GES_D.z > 0)
                    {   // pass 3d, THE DRIFT LINES back (the director: "squeaky line is not that bad, it's just that it repeat ... combine that layer"). Where the wind has cut a
                        // drift, its upwind side ends in a small sharp lipK a few cm high (the hard slab breaks off there); under the lipK lies a thin shadow. So: a fine dark cutK
                        // with a pale lipK above it, along the upwind flank of the bumps only, fading out where the flank turns away from the wind (soft ends, never a closed loop).
                        // Cut from the SAME bent, turned field as the bumps, at a height that drifts from place to place: no two alike, no steps.
                        float L = GesLump(rp), Lu = GesLump(rp - float2(0, rd)), Lc = GesLump(rp + float2(rd, 0));
                        float gA = (L - Lu) / rd, gC = (Lc - L) / rd, gl = max(1e-3, sqrt(gA * gA + gC * gC));
                        half face = smoothstep(0.0, 0.6, gA / gl);                                  // this flank looks into the wind
                        half there = saturate((rw.x + rw.y) / max(1e-3, 0.05 * rk)) * f2;             // only where the bumps are, and not so far off that the line is thinner than a pixel
                        float t0 = 0.33 + (nC - 0.5) * 0.14, cutK = 0, lipK = 0;
                        for (int q = 0; q < 3; q++)
                        {
                            float dm = (L - (t0 + q * 0.13)) / gl;                                    // metres to the cut: under it negative, over it positive
                            cutK += (0.35 * smoothstep(-0.30, -0.02, dm) + 0.65 * smoothstep(-0.07, -0.01, dm)) * (1 - smoothstep(-0.01, 0.03, dm)); lipK += smoothstep(-0.01, 0.03, dm) * (1 - smoothstep(0.03, 0.32, dm));
                        }
                        half lk = _GES_D.z * rk1 * face * there * smoothstep(0.02, 0.09, gl);          // and not on flat places, where a cut would wander
                        sShade += 0.19 * lk * saturate(cutK); sLift += 0.05 * lk * saturate(lipK);
                    }
                    // COARSE GRAIN (the director: "the snow should have grainy noise"): old snow is a bed of coarse grains and small clods 1 to 4 cm across. Each is a point a
                    // little lighter (a face turned to the sky) or a little darker and cooler (the pit beside it). It is in the COLOUR as well as the slope, so flat light
                    // cannot wash it out. Two sizes; each fades out just before its grains get smaller than a pixel (so it cannot shimmer), the big one holds past 20 m.
                    float2 gp = i.positionWS.xz * 64.0, gp2 = i.positionWS.xz * 28.0;
                    half gf = 1 - smoothstep(0.55, 1.3, length(fwidth(gp))), gf2 = 1 - smoothstep(0.55, 1.3, length(fwidth(gp2)));
                    float2 gt = floor(gp / 1024.0) * float2(37.0, 91.0), gt2 = floor(gp2 / 1024.0) * float2(53.0, 17.0); // the hash comes round every 1024 cells (16 m of grain): each such square gets its own deal, so the grain never repeats
                    float c1 = GefHash(floor(gp) + gt), c2 = GefHash(floor(gp2) + 19.0 + gt2);
                    half speck = (step(0.8, c1) * 0.09 - step(c1, 0.22) * 0.10) * gf + (step(0.78, c2) * 0.07 - step(c2, 0.26) * 0.08) * gf2;
                    half gk3 = rk1;
                    sGrain += speck * gk3; // pass 3c: the grain is laid on at the end, by how shaded the point is
                    n = normalize(n + float3(c1 - 0.5, 0, GefHash(floor(gp) + 7.3) - 0.5) * (0.12 * gf * gk3 * _GES_Carve.z) + float3(c2 - 0.5, 0, GefHash(floor(gp2) + 3.1) - 0.5) * (0.10 * gf2 * gk3 * _GES_Carve.z));
                    // SCOURED AND SOFT: inside the worked patches the tops of the lumps are old hard wind slab: a touch greyer, slightly glossy. The rest is soft matt powder
                    scourK = rk * patch * smoothstep(0.35, 0.7, reliefH) * f2;
                    sShade += scourK * 0.035; sSheen += scourK * 0.11 * pow(1.0 - saturate(dot(n, eye0)), 3.0);
                }
                if (_GEF_Snow.z > 0 || crustK > 0)
                {   // WIND RIDGES (sastrugi): the wind carves hard snow into long low ridges that run ALONG the wind. Only the light changes (the normal), no height
                    float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x); float2 q = float2(dot(i.positionWS.xz, ac) * 3.4, dot(i.positionWS.xz, wd) * 0.45); const float e = 0.08;
                    float h0 = GefRidge(q); float2 g = float2(GefRidge(q + float2(e, 0)) - h0, GefRidge(q + float2(0, e)) - h0) / e;
                    float2 gw = ac * (g.x * 3.4) + wd * (g.y * 0.45);
                    n = normalize(n - float3(gw.x, 0, gw.y) * (0.03 * max(_GEF_Snow.z * snowOpen, crustK * 1.5) * (1 - smoothstep(14.0, 38.0, camD))));
                }
                half3 glint = 0; float3 facet = n; half spk = 0; float3 toEye = normalize(_WorldSpaceCameraPos - i.positionWS);
                half spkAmt = max(_GEF_Snow.x, _GES_B.y), spkSun = _GEF_Snow.x > 0 ? 1 : 0.12; // SNOW-LOOK-2: a glint needs a small bright light: a fire, a lamp. Under an overcast sky almost none
                if (spkAmt > 0)
                {   // SPARKLE: flat crystal faces on the surface are tiny mirrors: one flashes only where a light, the crystal and the eye line up, so they twinkle as he moves
                    float2 cell = floor(i.positionWS.xz * 70.0); float r1 = GefHash(cell), r2 = GefHash(cell + 19.7), r3 = GefHash(cell + 47.1);
                    spk = step(0.94, r3) * spkAmt * snowOpen * (1 - smoothstep(6.0, 16.0, camD));
                    facet = normalize(n + float3(r1 - 0.5, 0, r2 - 0.5) * 1.1);
                }
                if (burnt > 0) { baseCol = lerp(baseCol, lerp(i.color.rgb, _GE_SootCol.rgb * _Tint.rgb, _GE_SootCol.a * _GE_SootBare), burnt); bare = max(bare, burnt); } // the earth's own colour darkened and flattened, with no pressed snow film over it; no sheen
                // with the world position URP fades the sun's shadow out at the shadow distance (as Lit does); without it, ground past
                // the distance sampled a junk cascade: thin dark lines up far walls (TERRAIN-1)
                Light l = GetMainLight(TransformWorldToShadowCoord(i.positionWS), i.positionWS, half4(1, 1, 1, 1));
            #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                if (_GEF_Soft.x > 0) l.shadowAttenuation = GesSoftSun(i.positionWS, n0, l.direction, i.positionCS.xy, l.shadowAttenuation);
            #endif
                // SNOW-EDGE: snow (not bare ground) wraps the sun a little, so a dug wall turned from it shades as a gradient, not flat grey
                half snowK = 1 - bare; half wrap = _WallWrap * snowK;
                half ndl = saturate((dot(n, l.direction) + wrap) / (1 + wrap));
                half3 lit = l.color * ndl * lerp(l.shadowAttenuation, 1, _NoShadows) + SampleSH(n);
                half3 litOpen = l.color * ndl + SampleSH(n); // FOREST-LOOK: the same light with nothing in its way
                if (spk > 0) glint += spkSun * l.color * lerp(l.shadowAttenuation, 1, _NoShadows) * pow(saturate(dot(facet, normalize(l.direction + toEye))), 260.0);
            #if defined(_ADDITIONAL_LIGHTS) || defined(_CLUSTER_LIGHT_LOOP)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light a = GetAdditionalLight(lightIndex, i.positionWS);
                    // FOREST-LOOK: the fire's light is stopped by the trunks: their long shadows lie across the snow (the lamps that cast are FireLampShadows' nearest two)
                    half sh = 1; if (_GEF_Snow.w > 0.5) { Light b = GetAdditionalLight(lightIndex, i.positionWS, half4(1, 1, 1, 1)); sh = b.shadowAttenuation; }
                    half3 ac = a.color * a.distanceAttenuation; half fw = 0.12 * _GES_B.w * (1 - bare); float3 nA = normalize(lerp(n0, n, 0.3)); half nd = saturate((dot(nA, a.direction) + fw) / (1 + fw)); // nA: a low fire rakes the ground, so the drawn wells and swells (a slope of light only) threw hard black lobes; a lamp sees them at a third // SNOW-LOOK-2, FIRE: snow scatters the fire's light inside itself, so it wraps round a drift instead of stopping at its edge
                    lit += ac * (sh * nd); litOpen += ac * nd;
                    if (spk > 0) glint += lerp(dot(ac, half3(0.3, 0.5, 0.2)) * half3(0.92, 0.97, 1.0), ac, 0.15) * sh * pow(saturate(dot(facet, normalize(a.direction + toEye))), 260.0);
                LIGHT_LOOP_END
            #endif
                // SMOOTH-1: bare ground facing away from the sun and sky went near-black; it keeps a share of what flat open ground
                // gets now (so it follows day and night). Snow is shaded as before.
                half bd = saturate(_GE_BareDay * _BareDayMul);
                // PIT-LIGHT: by day the bare floor's least light ignores the sun's shadow (a pit wall shaded it to ambient only)
                half3 litUp = l.color * saturate(l.direction.y) * lerp(l.shadowAttenuation, 1, bd) + SampleSH(half3(0, 1, 0));
                lit = lerp(lit, max(lit, litUp * _BareShadeFloor), bare);
                // FOREST-LOOK, BLUE-GREY SHADE: snow in shade is lit only by the sky and by other snow, so a shadow on snow is never neutral grey but a cool blue-grey
                half shadeAmt = max(_GEF_Snow.y, _GES_A.y * 0.5); // pass 2: half the blue (the Lead: the wells read as blue puddles)
                half shade = shadeAmt > 0 ? saturate(1 - dot(lit, half3(0.2126, 0.7152, 0.0722)) / max(1e-4, dot(litOpen, half3(0.2126, 0.7152, 0.0722)))) : 0;
                half3 col = baseCol * lit;
                // SNOW-EDGE: the lip a touch brighter, the foot of a wall a touch darker, blended across the wall by the vertices
                half bk = saturate(abs(i.bend) / max(1e-3, _BendFull));
                col *= i.bend < 0 ? 1 + _LipLight * bk * snowK : 1 - _FootDark * bk;
                // LEVEL-PACK2: packed snow is a little glossier: a soft sun sheen (shadowed like the sun)
                half3 h = normalize(l.direction + normalize(_WorldSpaceCameraPos - i.positionWS));
                col += l.color * l.shadowAttenuation * pow(saturate(dot(n, h)), 24.0) * _PackedGloss * pkShow;
                // WX-DAY (the WX-0 port, the Lead 12-13): by day flat open snow takes the air colour, so it meets the fog with no band.
                // The relief stays: each point keeps its light relative to flat open snow (a track wall, a pit edge, a lip, a slope
                // turned from the sun, packed snow read darker or brighter against the white by that same ratio)
                if (_GE_Wx.a > 0)
                {
                    // the BAND fix (the Lead 12-13): packed snow (the camp's trodden clearing) is measured against packed snow, so by day
                    // its duller tint does not draw the clearing's edge across the view as a hard line; _GE_WxPk.x keeps a slight share of
                    // the tint (a trodden path stays readable); slopes, walls and lips still shade
                    half3 flatLit = _SnowColor.rgb * _Tint.rgb * lerp(half3(1, 1, 1), _PackedTint.rgb, pkShow * (1 - _GE_WxPk.x)) * (l.color * saturate(l.direction.y) + SampleSH(half3(0, 1, 0)));
                    half rel = clamp(dot(col, half3(0.2126, 0.7152, 0.0722)) / max(1e-3, dot(flatLit, half3(0.2126, 0.7152, 0.0722))), 0, 1.25);
                    // PIT-LIGHT: bare ground goes too, by bd: it keeps its own ratio against flat snow (soil stays darker) but rises
                    // with the day like the snow round it, so a bare pit floor no longer reads black against the air-white snow
                    col = lerp(col, _GE_Wx.rgb * rel, _GE_Wx.a * saturate(snowK + bare * bd) * (1 - rockK * _GE_Rock.w));
                    if (shadeAmt > 0) shade = max(shade, saturate((1 - rel) * 2.5) * _GE_Wx.a); // FOREST-LOOK: by day there is no cast shadow; the hollows and the slopes turned from the light take the tint
                }
                // FOREST-LOOK
                if (shadeAmt > 0) col *= lerp(half3(1, 1, 1), _GEF_ShadeCol.rgb, shade * shadeAmt * snowK);
                // SNOW-LOOK-2: flat open snow under this light (what the white day is made of): the measure for sheen and blown snow
                half3 openCol = lerp(_SnowColor.rgb * _Tint.rgb * litUp, _GE_Wx.rgb, _GE_Wx.a);
            #if defined(_SCREEN_SPACE_OCCLUSION)
                // CONTACT: where a trunk, a rock, a wreck or a log meets the snow the sky is hidden from the snow beside it: a soft dark line, the thing sits IN the snow
                if (_GES_C.z > 0) sShade += _GES_C.z * snowK * min(0.07, 1.2 * saturate(1.0 - n.y - 0.004)); // RELIEF under the sky: overhead the overcast is brightest, so a face tilted off level is a tone darker
                if (_GES_A.w > 0) sShade += _GES_A.w * (1.0 - SampleAmbientOcclusion(GetNormalizedScreenSpaceUV(i.positionCS))) * 0.9;
            #endif
                half3 fireSpec = 0;
                if (_GES_B.w > 0)
                {   // FIRE ON SNOW, THE GLAZED RING: beside a fire the snow melts and freezes again as a crust of ice: darker, and it mirrors the flame
                    half g0 = _GES_Fire0.w * (1 - smoothstep(1.2, 2.7, distance(i.positionWS, _GES_Fire0.xyz))), g1 = _GES_Fire1.w * (1 - smoothstep(1.2, 2.7, distance(i.positionWS, _GES_Fire1.xyz)));
                    float3 bump = normalize(n + float3(GefNoise(i.positionWS.xz * 9.0) - 0.5, 0, GefNoise(i.positionWS.xz * 9.0 + 31.7) - 0.5) * 0.5);
                    fireSpec = _GES_FireCol0.rgb * g0 * pow(saturate(dot(bump, normalize(normalize(_GES_Fire0.xyz - i.positionWS) + eye0))), 40.0)
                             + _GES_FireCol1.rgb * g1 * pow(saturate(dot(bump, normalize(normalize(_GES_Fire1.xyz - i.positionWS) + eye0))), 40.0);
                    sShade += max(g0, g1) * 0.12 * _GES_B.w; fireSpec *= _GES_B.w * 0.9 * snowK;
                }
                half blown = 0;
                if (_GES_B.z > 0)
                {   // BLOWN SNOW: in wind the loose top layer streams over the surface in long thin veils, ankle high. It hides what lies under it: tracks and shade go soft and pale
                    float2 wf = GesWindFrame(i.positionWS.xz); if (_GES_CoverOn.x > 0 && _GES_MapWin.w > 0) wf.x += GesShift((i.positionWS.xz - _GES_MapWin.xy) * _GES_MapWin.z); /* DEFLECTION: the veils run round a wall */
                    float2 q = float2(wf.x * 0.9, (wf.y - _GES_Run.x * 0.8) * 0.11);
                    float st = GefNoise(q) * 0.6 + GefNoise(q * float2(2.7, 1.9) + 5.5) * 0.4;
                    float gust = max(GesGustK(i.positionWS.xz, _GES_B.z), 0.12 * smoothstep(0.7, 1.0, _GES_B.z) * _GES_CoverOn.y); // the same gusts as the sheets over it (SnowWindSheet), and the same steady floor in a gale
                    blown = smoothstep(0.42, 0.78, st) * _GES_B.z * gust * snowK * (1 - smoothstep(30.0, 55.0, camD)) * (1 - 0.75 * saturate(feetF / 0.04));
                    if (_GES_CoverOn.x > 0 && _GES_MapWin.w > 0) blown *= GesCover((i.positionWS.xz - _GES_MapWin.xy) * _GES_MapWin.z).r * 1.5; // BUILDINGS: none behind a wall or in a room
                }
                for (int lw = 0; lw < 4; lw++)
                {   // a LOCAL wind (a downwash): the ground under its ring is swept pale too
                    float4 LW = _GES_LW[lw]; float2 ld = i.positionWS.xz - LW.xy; float lr = length(ld), lp = LW.w > 0 ? GesLocalProf(lr / LW.z) : 0.0;
                    if (lp > 0.001) blown = max(blown, saturate(LW.w) * lp * smoothstep(0.35, 0.75, GesRadial(ld, lr, 14.0, 0.3, _GES_Run.w, lw * 13.0)) * snowK);
                }
                half tot = min(0.36, sShade) * snowK * (1 - blown * 0.5); // wind second pass: the blown layer hides half the ground's shading, not most of it (the Lead: "keep the ground readable in a gale")
                // BLUE: light goes into snow and comes out again having lost its red, so every shade on snow is blue-grey, never neutral grey and never black
                col *= 1.0 - tot * lerp(half3(1, 1, 1), _GES_C.z > 0 ? half3(1.2, 1.0, 0.6) : half3(1.1, 1.0, 0.86), saturate(max(_GES_A.y, _GES_C.z)));
                col *= 1.0 + sLift * snowK;
                if (_GEF_Warm.a > 0) col *= lerp(half3(1, 1, 1), _GEF_Warm.rgb, _GEF_Warm.a * snowK * lerp(l.shadowAttenuation, 1, _NoShadows) * saturate(dot(n, l.direction) * 5.0) * (1 - saturate(tot * 1.5))); // MORE COLOUR: where the low sun strikes, snow is a faint cream against the blue shade
                {   // GRAIN BY LIGHT (pass 3c, the director: "faint grain in the white snow, but in the shadow we see a bit more"). In full flat light every grain is lit from
                    // all sides and the grains nearly vanish in the glare; in shade the light comes from one side of the sky only, so each grain shows its own dark side
                    half shK = saturate(tot * 5.0 + (1 - lerp(l.shadowAttenuation, 1, _NoShadows)) * 2.0 + shade * shadeAmt);
                    col *= 1.0 + sGrain * snowK * lerp(_GES_Carve.z, _GES_Carve.w, shK);
                }
                col += openCol * sSheen * snowK + fireSpec;
                col = lerp(col, openCol, blown * 0.55);
                col += glint * (spk * 7.0);
                return half4(lerp(col, GefFog(col, i.fog, i.positionWS, 0.0, 0.0), _FogMax), 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
}
