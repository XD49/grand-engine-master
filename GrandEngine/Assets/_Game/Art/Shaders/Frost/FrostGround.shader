// Frost ground v04: warm court ground inside the heat, frozen crust outside, the frost fade centred on the build line. Art, 2026-12-02.
// v02 (heat = build area, director lock): no frost at all inside the line; the crust fades in OUTSIDE it (see Heat.hlsl FrostFromS).
// v03 (director: edge too sharp): a wide soft fringe outside the line, broken up by a second, finer noise (_EdgeNoise, _EdgeNoiseTile);
//   bare ground in the fringe is wet (damp), like snow melting back.
// Mask maths + globals: Heat.hlsl (one heat source, set by the game's radial Power field). Look: reports/board/img/
//   Art - Heat build reference v05.png. v04 (director: "more intuitive"): the fade is centred on the line, mid tone at s = 0,
//   _FrostBlend / 2 m each side, shifted +-_FrostWobble / 2 m by the blob noise and dissolved in patches by _EdgeNoise. Look only:
//   build and power still follow s >= 0. The damp ring is R - _DampWidth .. R; warmth tints the inside only.
// Build mode (_HeatBuild 1): the 1 m grid over the buildable ground, drawn after the frost mix so it shows over the light frost
//   inside the line (tile edges at n + 0.5, as Bootstrap's checker) + the orange edge line.
Shader "GrandEngine/FrostGround"
{
    Properties
    {
        _WarmTex ("Warm ground", 2D) = "grey" {}
        _FrostTex ("Frost crust", 2D) = "white" {}
        _NoiseTex ("Noise (R blob, G grain, B cracks)", 2D) = "grey" {}
        _WarmTile ("Warm tile (m)", Float) = 4
        _FrostTile ("Frost tile (m)", Float) = 4
        _NoiseTile ("Noise tile (m)", Float) = 16
        _FrostBlend ("Frost fade-in outside the line (m)", Float) = 8
        _FrostWobble ("Outward wobble (m)", Float) = 1.5
        _EdgeNoise ("Edge patchiness 0..0.9", Range(0, 0.9)) = 0.45
        _EdgeNoiseTile ("Edge noise tile (m)", Float) = 3
        _DampWidth ("Damp ring (m)", Float) = 3
        _DampDark ("Damp darkening", Range(0, 1)) = 0.28
        _WarmTintAmt ("Warmth tint at full burn", Range(0, 1)) = 0.25
        _WarmTintColor ("Warmth tint colour", Color) = (1.35, 1.0, 0.7, 1)
        _GridDark ("Build grid darkening", Range(0, 1)) = 0.18
        _LineColor ("Edge line colour", Color) = (1, 0.69, 0.29, 1)
        _LineWidth ("Edge line width (m)", Float) = 0.25
        _Gloss ("Gloss warm", Range(0, 1)) = 0.08
        _FrostGloss ("Gloss frost", Range(0, 1)) = 0.35
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Heat.hlsl"
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog // M1 v2 (PC1 shot): the ground takes the render fog, so it melts into the sky before the cull
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_WarmTex); SAMPLER(sampler_WarmTex);
            TEXTURE2D(_FrostTex); SAMPLER(sampler_FrostTex);
            TEXTURE2D(_NoiseTex); SAMPLER(sampler_NoiseTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _WarmTex_ST, _FrostTex_ST, _NoiseTex_ST;
                float _WarmTile, _FrostTile, _NoiseTile, _FrostBlend, _FrostWobble, _DampWidth, _DampDark, _EdgeNoise, _EdgeNoiseTile;
                float _WarmTintAmt; float4 _WarmTintColor; float _GridDark; float4 _LineColor; float _LineWidth;
                float _Gloss, _FrostGloss;
            CBUFFER_END

            // LOOK-1 (Coder 3, knob ring1_look_v2): the nearby point lights as pools on the ground (set by LookV2.cs; all 0 = as before)
            float4 _GE_Wx; // WX-0: the air colour and how far the snow goes to it (0 = off)
            float _GE_LookV2; float4 _GE_LookGround; int _GE_LookN; float4 _GE_LookPos[8]; float4 _GE_LookCol[8];
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 xz = i.positionWS.xz;
                float3 warm = SAMPLE_TEXTURE2D(_WarmTex, sampler_WarmTex, xz / _WarmTile).rgb;
                float3 ice = SAMPLE_TEXTURE2D(_FrostTex, sampler_FrostTex, xz / _FrostTile).rgb;
                float3 nz = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, xz / _NoiseTile).rgb;

                float2 xr = float2(xz.x * 0.866 - xz.y * 0.5, xz.x * 0.5 + xz.y * 0.866);   // turned 30 deg so the two noises never line up
                float fine = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, xr / max(_EdgeNoiseTile, 0.1) + 0.37).r;

                float s = HeatS(xz);
                float frost = FrostFromS(s, nz.r, fine, _FrostBlend, _FrostWobble, _EdgeNoise);
                float damp = s > 0 ? 1 - saturate(s / max(_DampWidth, 0.01)) : 1;     // R - damp .. R, and all bare ground in the fringe outside

                // warm side: damp ring, warmth tint (inside only), build grid
                float3 g = warm * (1 - _DampDark * damp * (0.7 + 0.3 * nz.g));
                g = lerp(g, g * _WarmTintColor.rgb, _HeatWarmth * _WarmTintAmt * HeatInside(xz, s));
                float3 albedo = lerp(g, ice, frost);
                if (_HeatBuild > 0.5 && s >= 0)                                     // v04: after the frost mix, so it shows over the light frost inside the line
                {
                    float2 f = abs(frac(xz + 0.5) - 0.5);                         // 0 on the tile edges (n + 0.5)
                    float2 w = fwidth(xz) * 1.2;
                    float line1 = 1 - saturate(min(f.x / w.x, f.y / w.y));
                    albedo *= 1 - _GridDark * line1;
                }
                float gloss = lerp(lerp(_Gloss, _Gloss + 0.25, damp), _FrostGloss, frost);

                float3 n = normalize(i.normalWS);
                Light L = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float atten = L.shadowAttenuation * L.distanceAttenuation;
                float nl = saturate(dot(n, L.direction));
                float3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                float3 h = normalize(L.direction + v);
                float spec = pow(saturate(dot(n, h)), 8.0 + gloss * 64.0) * gloss;
                float3 pools = 0;
                if (_GE_LookV2 > 0.5)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        if (k >= _GE_LookN) break;
                        float3 d = _GE_LookPos[k].xyz - i.positionWS; float d2 = dot(d, d);
                        float f = saturate(1 - d2 * _GE_LookPos[k].w); f *= f;                // a soft pool that ends at the light's range
                        pools += _GE_LookCol[k].rgb * f * saturate(dot(n, d * rsqrt(d2 + 1e-4)));
                    }
                }
                float3 c = albedo * (SampleSH(n) + L.color * nl * atten + pools) + L.color * spec * atten;
                if (_GE_Wx.a > 0) c = lerp(c, _GE_Wx.rgb * (0.94 + 0.06 * nl) + albedo * pools, _GE_Wx.a * lerp(_GE_Wx.a * 0.7, 1, smoothstep(0.3, 0.7, dot(albedo, 0.3333)))); // WX-0: white day, snow = the air

                if (_HeatBuild > 0.5)                                             // the orange edge line, just inside s = 0
                {
                    float aw = max(fwidth(s), 1e-4);
                    float edge = saturate((s + aw) / aw) * saturate((_LineWidth - s) / aw);
                    c = lerp(c, _LineColor.rgb, edge);
                }
                float viewZ = -TransformWorldToView(i.positionWS).z;                   // fog per pixel from the view depth (as URP Lit does)
                if (_GE_LookV2 > 0.5) // LOOK-1: at eye height the linear fog squeezes the ground's whole fade into a few pixels under the horizon (a ruler line).
                {                     // So the ground fogs sooner and on a curve: all fog at _GE_LookGround.x of the fog distance, eased by the power .y
                    float t = saturate((1 - saturate(viewZ * unity_FogParams.z + unity_FogParams.w)) / max(_GE_LookGround.x, 0.05));
                    c = lerp(c, unity_FogColor.rgb, 1 - pow(1 - t, max(_GE_LookGround.y, 1)));
                }
                else c = MixFog(c, ComputeFogFactorZ0ToFar(max(viewZ - _ProjectionParams.y, 0)));
                return half4(c, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex dv
            #pragma fragment df
            struct A { float4 positionOS : POSITION; };
            float4 dv(A i) : SV_POSITION { return TransformObjectToHClip(i.positionOS.xyz); }
            half4 df() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
