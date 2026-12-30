// S0-CORE: the ground. Vertex colour (linear) lit by the main light with its shadows, flat/SH ambient and the scene fog.
// S0-FIRE: plus the point lights (firelight), diffuse only, Forward+ cluster loop or the per-object list.
// SMOOTH-1: where a mesh carries snow cover in uv0 (y >= 1; LEVEL-PACK: y - 1 = packed share of the top), the snow is drawn here per pixel: the ground colour (vertex) under
// the snow colour, cut on a soft line that wanders with a world-space noise, so the edge sits inside the cell, not on its border.
// Meshes without uv0 (y = 0) keep their vertex colour as before.
// One material for all chunks; the colour (kind blend, snow cover) is baked into the vertices by GroundChunks.
Shader "GE/Survival/GroundVertexLit"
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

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
                if (_GE_Rock.z > 0) { half trod = bare * (1 - rockK) * 0.85 * (1 - smoothstep(30.0, 60.0, distance(i.positionWS, _WorldSpaceCameraPos))); baseCol = lerp(baseCol, _SnowColor.rgb * half3(0.74, 0.79, 0.88), trod); bare *= 1 - trod; }
                float3 n = normalize(i.normalWS);
                if (burnt > 0) { baseCol = lerp(baseCol, lerp(i.color.rgb, _GE_SootCol.rgb * _Tint.rgb, _GE_SootCol.a * _GE_SootBare), burnt); bare = max(bare, burnt); } // the earth's own colour darkened and flattened, with no pressed snow film over it; no sheen
                // with the world position URP fades the sun's shadow out at the shadow distance (as Lit does); without it, ground past
                // the distance sampled a junk cascade: thin dark lines up far walls (TERRAIN-1)
                Light l = GetMainLight(TransformWorldToShadowCoord(i.positionWS), i.positionWS, half4(1, 1, 1, 1));
                // SNOW-EDGE: snow (not bare ground) wraps the sun a little, so a dug wall turned from it shades as a gradient, not flat grey
                half snowK = 1 - bare; half wrap = _WallWrap * snowK;
                half ndl = saturate((dot(n, l.direction) + wrap) / (1 + wrap));
                half3 lit = l.color * ndl * lerp(l.shadowAttenuation, 1, _NoShadows) + SampleSH(n);
            #if defined(_ADDITIONAL_LIGHTS) || defined(_CLUSTER_LIGHT_LOOP)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light a = GetAdditionalLight(lightIndex, i.positionWS);
                    lit += a.color * a.distanceAttenuation * saturate(dot(n, a.direction));
                LIGHT_LOOP_END
            #endif
                // SMOOTH-1: bare ground facing away from the sun and sky went near-black; it keeps a share of what flat open ground
                // gets now (so it follows day and night). Snow is shaded as before.
                half bd = saturate(_GE_BareDay * _BareDayMul);
                // PIT-LIGHT: by day the bare floor's least light ignores the sun's shadow (a pit wall shaded it to ambient only)
                half3 litUp = l.color * saturate(l.direction.y) * lerp(l.shadowAttenuation, 1, bd) + SampleSH(half3(0, 1, 0));
                lit = lerp(lit, max(lit, litUp * _BareShadeFloor), bare);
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
                }
                return half4(lerp(col, MixFog(col, i.fog), _FogMax), 1);
            }
            ENDHLSL
        }

        // SNOW-SQUARE: Lit's shadow pass, but a point sunk under the fine snow (uv1.y = 1: GroundChunks.Rebuild) throws no shadow, nor any triangle it is part of: the slanted border
        // of the sunk part drew a thin line in the shape of the 0.5 m squares round every footprint by day. The fine snow over it throws its own
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            float4 vert (float4 p : POSITION, float3 n : NORMAL, float2 u : TEXCOORD1) : SV_POSITION
            {
                float3 w = TransformObjectToWorld(p.xyz), nw = TransformObjectToWorldNormal(n);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - w);
                #else
                float3 l = _LightDirection;
                #endif
                float4 c = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, nw, l)));
                return u.y > 0.5 ? asfloat(0x7fc00000).xxxx : c;
            }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
}
