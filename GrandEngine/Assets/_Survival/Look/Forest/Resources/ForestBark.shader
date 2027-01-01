// FOREST-LOOK-1 (bench, Coder 7, 1 Jan 2027): the dead forest's bark with the look levers. It stands in for URP Lit on DeadForestView's bark
// material (same _BaseMap, _BaseMap_ST, _BaseColor) only while a bark lever of the look bench is on; with every lever off nobody loads it.
// It needs no new mesh. What it reads of the forest's mesh: uv0.y * 2 = the height over the snow, m (DeadForestView.ToneUv), the normal, the world place.
// The levers (globals, ForestLook sets them; 0 = off):
//   _GEF_Cap   snow on faces that look up, snow driven onto the windward side, snow creeping up the foot; hoar frost
//   _GEF_Wood  the wood's value range: wet near-black to dry silver grey, a damp band over the snow, never pure black
//   _GEF_Sway  the poles lean and swing a little in the wind, thin parts tremble
//   _GEF_Fog, _GEF_Mist (ForestAir.hlsl)  low fog thinning with height, tone steps, the low moving veil
// Lit as the ground is: main light with its shadows, flat/SH ambient, the fire's point lights with their shadows, SSAO. No specular: dead wood has none worth its cost.
Shader "GE/Survival/Look/ForestBark"
{
    Properties
    {
        _BaseMap ("Bark (the forest's tone strip)", 2D) = "white" {}
        _BaseColor ("Colour", Color) = (1,1,1,1)
        _Smoothness ("Not used (kept so the material's value survives the swap)", Range(0,1)) = 0.08
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half _Smoothness;
        CBUFFER_END
        #include "ForestAir.hlsl"
        half4 _GEF_Sway;   // x = how far a 6 m pole's top moves in a strong wind, m, y = the thin parts' tremble, m, z = speed, times
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };

        // the pole's own height over the snow at this point, m (under the snow: 0)
        float GefUp(float2 uv) { return max(0.0, uv.y * 2.0); }
        // SWAY: a dead pole is stiff: its top moves a few centimetres, more in a gale. One smooth field over the world, so a trunk never tears;
        // the fast small term differs along a thin stub, which reads as trembling
        float3 GefSway(float3 pw, float up)
        {
            if (_GEF_Sway.x <= 0.0 && _GEF_Sway.y <= 0.0) return pw;
            float t = _GEF_Wind.w * _GEF_Sway.z, ph = dot(pw.xz, float2(0.37, 0.23));
            float bend = saturate(up / 6.0); bend *= bend;
            float wind = 0.15 + 0.85 * saturate(_GEF_Wind.z / 9.0);
            float gust = 0.6 + 0.4 * sin(t * 0.31 + ph * 0.15);
            float swing = sin(t * 1.7 + ph) * 0.6 + sin(t * 2.9 + ph * 1.9) * 0.4;
            pw.xz += _GEF_Wind.xy * (_GEF_Sway.x * bend * wind * gust * (0.45 + 0.55 * swing));
            pw.xz += float2(sin(t * 9.1 + dot(pw, float3(7.3, 5.1, 6.7))), cos(t * 8.3 + dot(pw, float3(6.1, 4.3, 7.9)))) * (_GEF_Sway.y * saturate(up * 0.5) * wind);
            return pw;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            half4 _GEF_Cap;      // x = snow 0..1, y = hoar frost 0..1, z = a face counts as up from this normal y, w = the windward side's share 0..1
            half4 _GEF_Wood;     // x = the value range 0..1, y = the darkest the wood may be (linear), z = the dry wood's grey (linear), w = wet wood is the bark times this
            half4 _GEF_SnowCol;  // the snow's colour (linear), the ground's own
            half4 _GE_Wx;        // WX-DAY (DayLook): rgb = the day air, a = how far open snow goes to it

            struct V { float4 pc : SV_POSITION; float3 pw : TEXCOORD0; float3 n : TEXCOORD1; float2 uv : TEXCOORD2; float up : TEXCOORD3; float fog : TEXCOORD4; };

            V vert (A a)
            {
                V o; o.up = GefUp(a.uv);
                o.pw = GefSway(TransformObjectToWorld(a.p.xyz), o.up);
                o.pc = TransformWorldToHClip(o.pw);
                o.n = TransformObjectToWorldNormal(a.n);
                o.uv = a.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
                o.fog = ComputeFogFactor(o.pc.z);
                return o;
            }

            half4 frag (V i) : SV_Target
            {
                const half3 Lum = half3(0.2126, 0.7152, 0.0722);
                float3 n = normalize(i.n), view = normalize(_WorldSpaceCameraPos - i.pw);
                half3 wood = (SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor).rgb;
                float fine = GefNoise(i.pw.xz * 9.0 + i.pw.y * 5.0) * 0.6 + GefNoise(i.pw.xz * 31.0 + i.pw.y * 17.0) * 0.4;

                // WOOD: standing dead wood that has lost its bark weathers to silver grey; wood that still holds bark and takes meltwater stays near black.
                // Which a tree is changes from tree to tree (a slow noise over the ground), higher up is drier, and it runs in streaks down the trunk.
                if (_GEF_Wood.x > 0.0)
                {
                    float tree = GefNoise(i.pw.xz * 0.33 + 71.3);
                    float streak = GefNoise(float2(dot(i.pw.xz, float2(7.1, 5.3)), i.pw.y * 0.55));
                    half dry = smoothstep(0.5, 0.85, tree + (i.up - 2.5) * 0.04 + (streak - 0.5) * 0.45);
                    half3 wet = wood * _GEF_Wood.w;
                    half3 grey = lerp(dot(wood, Lum).xxx, _GEF_Wood.zzz, 0.6) * (0.82 + 0.36 * streak);
                    half3 w = lerp(wet, grey, dry);
                    // the damp band: just over the snow the wood is wet from the melt and freeze at its foot
                    w *= lerp(0.62, 1.0, smoothstep(0.0, 0.4, i.up + (fine - 0.5) * 0.2));
                    wood = lerp(wood, max(w, _GEF_Wood.yyy), _GEF_Wood.x);
                }

                half4 sc = half4(1, 1, 1, 1);
                Light l = GetMainLight(TransformWorldToShadowCoord(i.pw), i.pw, sc);
                half3 amb = SampleSH(n), ambUp = SampleSH(half3(0, 1, 0));
            #if defined(_SCREEN_SPACE_OCCLUSION)
                AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.pc));
                amb *= ao.indirectAmbientOcclusion; l.color *= ao.directAmbientOcclusion;
            #endif
                half3 sun = l.color * (l.distanceAttenuation * l.shadowAttenuation);
                half3 lit = sun * saturate(dot(n, l.direction)) + amb;
                half3 litSnow = sun * saturate((dot(n, l.direction) + 0.35) / 1.35) + amb; // snow scatters: it wraps the light a little, as the ground's does
            #if defined(_ADDITIONAL_LIGHTS) || defined(_CLUSTER_LIGHT_LOOP)
                InputData inputData = (InputData)0; inputData.positionWS = i.pw;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pc);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light a = GetAdditionalLight(lightIndex, i.pw, sc);
                    half3 ac = a.color * (a.distanceAttenuation * a.shadowAttenuation); half nd = dot(n, a.direction);
                    lit += ac * saturate(nd); litSnow += ac * saturate((nd + 0.35) / 1.35);
                LIGHT_LOOP_END
            #endif
                half3 col = wood * lit;

                // SNOW ON THE WOOD
                if (_GEF_Cap.x > 0.0 || _GEF_Cap.y > 0.0)
                {
                    // a cap: falling snow settles on every face that looks up: branch tops, the upper side of a leaning or lying trunk, a broken top
                    half top = smoothstep(_GEF_Cap.z - 0.18, _GEF_Cap.z + 0.12, n.y + (fine - 0.5) * 0.5);
                    // the windward side: wind-driven snow sticks to the side of a trunk the wind hits, in a broken upright stripe
                    float pat = GefNoise(float2(dot(i.pw.xz, float2(13.0, 17.0)), i.pw.y * 1.3));
                    half side = smoothstep(0.35, 0.7, saturate(dot(normalize(n.xz + 1e-4), -_GEF_Wind.xy)) * (0.55 + 0.75 * pat)) * _GEF_Cap.w;
                    // the foot: snow lies deeper against the trunk and creeps a hand or two up it
                    half foot = (1.0 - smoothstep(0.0, 0.3, i.up + (fine - 0.5) * 0.25)) * 0.85;
                    half snow = saturate(max(top, max(side, foot))) * _GEF_Cap.x;
                    // HOAR FROST: in still freezing fog, ice crystals grow straight out of the air onto every thin cold thing, so twigs and edges turn white.
                    // A fine dusting everywhere, and more where the surface turns away from the eye (the crystals stand out from the wood and show at its outline)
                    half rim = 1.0 - saturate(dot(n, view));
                    half nearK = 1.0 - smoothstep(6.0, 16.0, distance(_WorldSpaceCameraPos, i.pw)); // far off the grain would only flicker: it settles to its mean
                    float grain = lerp(0.5, GefNoise(i.pw.xz * 140.0 + i.pw.y * 90.0) * 0.6 + GefNoise(i.pw.xz * 320.0 + i.pw.y * 210.0) * 0.4, nearK);
                    half hoar = saturate(saturate(rim * rim * 1.3 + (grain - 0.5) * 0.7 - 0.18) * 0.8 + 0.12 * grain) * _GEF_Cap.y;
                    snow = max(snow, hoar);
                    half3 sn = _GEF_SnowCol.rgb * litSnow;
                    if (_GE_Wx.a > 0.0)
                    {   // by day the ground's snow is lifted to the air colour (WX-DAY); the snow on the wood goes with it, or it would read grey against it
                        half3 flatLit = _GEF_SnowCol.rgb * (l.color * saturate(l.direction.y) + ambUp);
                        half rel = clamp(dot(sn, Lum) / max(1e-3, dot(flatLit, Lum)), 0.0, 1.25);
                        sn = lerp(sn, _GE_Wx.rgb * rel, _GE_Wx.a);
                    }
                    col = lerp(col, sn, snow);
                }
                return half4(GefFog(col, i.fog, i.pw, i.up, 1.0), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            float4 vert (A a) : SV_POSITION
            {
                float3 pw = GefSway(TransformObjectToWorld(a.p.xyz), GefUp(a.uv)); float3 n = TransformObjectToWorldNormal(a.n);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 ld = normalize(_LightPosition - pw);
            #else
                float3 ld = _LightDirection;
            #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(pw, n, ld)));
            }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float4 vert (A a) : SV_POSITION { return TransformWorldToHClip(GefSway(TransformObjectToWorld(a.p.xyz), GefUp(a.uv))); }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 pc : SV_POSITION; float3 n : TEXCOORD0; };
            V vert (A a) { V o; o.pc = TransformWorldToHClip(GefSway(TransformObjectToWorld(a.p.xyz), GefUp(a.uv))); o.n = TransformObjectToWorldNormal(a.n); return o; }
            half4 frag (V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
