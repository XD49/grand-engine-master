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
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #include "ForestAir.hlsl"
            half4 _GES_B; half4 _GE_Wx; float4 _GES_MapWin; float4 _GES_Fire0; float4 _GES_Fire1; half4 _GES_FireCol0; half4 _GES_FireCol1; half4 _GEF_AirSnowCol;
            float4 _GEF_Haze; // look.day_haze: xyz toward the sun, w its strength (0 = off: nothing below changes)
            float4 _GES_Sheet; // x = this sheet's height over the snow m, y = its strength 0..1 (the upper sheet only in strong wind), z = half the grid's side m, w = its seed
            TEXTURE2D(_GES_Map); SAMPLER(sampler_GES_Map); TEXTURE2D(_GES_Feet); SAMPLER(sampler_GES_Feet);
            struct A { float4 v : POSITION; };
            struct V { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; float4 sp : TEXCOORD1; float edge : TEXCOORD2; };
            V vert(A i)
            {
                V o; float3 ws = TransformObjectToWorld(i.v.xyz);
                float2 uv = (ws.xz - _GES_MapWin.xy) * _GES_MapWin.z;
                float h = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0).r;
                float t = _GEF_Wind.w; // the sheet heaves a little as it runs
                ws.y = h + _GES_Sheet.x * (0.75 + 0.5 * GefNoise(ws.xz * 0.21 - _GEF_Wind.xy * t * 1.3 + _GES_Sheet.w));
                o.edge = (all(uv > 0.02) && all(uv < 0.98)) ? saturate((1.0 - max(abs(i.v.x), abs(i.v.z)) / _GES_Sheet.z) * 4.0) : 0.0;
                o.ws = ws; o.pos = TransformWorldToHClip(ws); o.sp = ComputeScreenPos(o.pos); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 wd = _GEF_Wind.xy, ac = float2(-wd.y, wd.x); float t = _GEF_Wind.w, ms = _GEF_Wind.z;
                float along = dot(i.ws.xz, wd), across = dot(i.ws.xz, ac); float run = t * max(3.0, ms * 0.75); // the snow runs a little slower than the wind that carries it
                // streamers: long along the wind, thin across it, two sizes, the finer one running faster
                float s1 = GefNoise(float2(across * 0.55 + _GES_Sheet.w, (along - run) * 0.07));
                float s2 = GefNoise(float2(across * 1.9 + 3.1 + _GES_Sheet.w * 2.0, (along - run * 1.35) * 0.16));
                float st = s1 * 0.6 + s2 * 0.4;
                // gusts: patches some 20 m across that travel with the wind; between them the layer all but dies
                float gust = smoothstep(0.32, 0.72, GefNoise((i.ws.xz - wd * (t * ms * 0.8)) / 19.0 + 7.7));
                float k = _GES_B.z * _GES_Sheet.y; // 0..1 by the weather's wind
                float a = smoothstep(0.56 - 0.26 * k, 0.86 - 0.18 * k, st) * lerp(gust, 0.45 + 0.55 * gust, k) * sqrt(k); // wisps already show in a breeze: the share seen grows faster than the wind
                // thin in the lee of a trunk (the tail of the trees' feet, where SnowLook has drawn them) and thicker off a crest
                float2 uv = (i.ws.xz - _GES_MapWin.xy) * _GES_MapWin.z;
                float feet = SAMPLE_TEXTURE2D_LOD(_GES_Feet, sampler_GES_Feet, uv, 0).r; a *= 1.0 - 0.75 * saturate(feet / 0.04);
                // soft where it meets a trunk, a rock, the ground itself; gone right at the lens
                float2 suv = i.sp.xy / i.sp.w; float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams); float me = i.sp.w;
                a *= saturate((scene - me) / 0.35) * saturate((me - 0.6) / 1.5) * i.edge;
                // seen edge-on a flat sheet stacks into hard bands: it thins as the eye's line flattens, and with distance
                float3 ev = normalize(_WorldSpaceCameraPos - i.ws);
                a *= lerp(0.25, 1.0, smoothstep(0.03, 0.30, abs(ev.y))) * (1.0 - smoothstep(12.0, 23.0, me));
                half3 sunK = 1; // UNDER THE LOW HAZY SUN (look.day_haze): blown snow is a thin cloud of ice grains. Grains throw light mostly onward, so the cloud lights up
                if (_GEF_Haze.w > 0)   // when you look toward the sun through it, warm like the sun; where a trunk's shadow crosses it the cloud is dark and blue. So the wind draws the light's lanes low over the ground
                {
                    half hz = saturate(_GEF_Haze.w); half lit = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws));
                    half fwd = saturate(dot(-ev, normalize(_GEF_Haze.xyz))); fwd *= fwd; fwd *= fwd;
                    sunK = lerp(half3(1, 1, 1), lerp(half3(0.62, 0.72, 0.90), half3(1.10, 1.02, 0.86) * (1.0 + 1.5 * fwd), lit), hz);
                    a *= lerp(1.0, lerp(0.7, 1.0 + 0.9 * fwd, lit), hz);
                }
                a *= 0.6; if (a < 0.003) discard;
                // blown snow is lit like falling snow: by the sky, and warm by a fire near it
                // never darker than the snow it runs over (by day the snow has the air's colour, _GE_Wx)
                half3 c = max(_GEF_AirSnowCol.rgb, _GE_Wx.rgb * _GE_Wx.a) * 1.06;
                float3 d0 = i.ws - _GES_Fire0.xyz, d1 = i.ws - _GES_Fire1.xyz;
                c += _GES_FireCol0.rgb * (_GES_Fire0.w * 2.2 / (dot(d0, d0) + 1.5)) + _GES_FireCol1.rgb * (_GES_Fire1.w * 2.2 / (dot(d1, d1) + 1.5));
                c *= sunK; c = MixFog(c, ComputeFogFactor(i.pos.z));
                return half4(c * a, a * 0.55); // it adds its own light and hides only half of what lies behind: a veil, not a lid
            }
            ENDHLSL
        }
    }
}
