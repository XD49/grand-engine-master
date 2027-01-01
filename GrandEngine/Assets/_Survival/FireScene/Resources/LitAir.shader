// LOOK-TEST pass 2: air things (snowflakes, smoke) lit ONLY by the scene's local lights (fire, torch, flashlight, lighthouse).
// No ambient, no moon: at night a flake is invisible until a lamp reaches it, and fades with that lamp's fall-off. Looking toward a
// light, the flakes in front of it flash brighter (forward scattering: snow throws light on mostly forward). Particles only.
//   _Mode 0: additive (flakes): colour = tint x the lights x gain x the dot's shape.
//   _Mode 1: alpha (smoke): the puff's own alpha, its colour = albedo x (the lights x gain + a faint lift so the column has an edge).
// Fog: exp2 transmittance (the look test's fog) fades far flakes into the air; linear fog (the survival scenes) by its own ramp.
// SNOW-STREAKS (the Lead 12-13): _Day 0..1 adds a day term to the flakes: an alpha share in the air colour x _DayShade, so the
// streaks read on the grey-white day. Drawn premultiplied (One, OneMinusSrcAlpha): at _Day 0 the alpha is 0 and it is exactly the
// additive night look.
// LOOK-D streak fix (the Lead 12-13: snow always falls, seen at every step): every new knob defaults to the old look (LookTest).
//   _SkyColor (a 1): the sky term in this colour (the director 12-13: a flake is as bright as the lit snow on the ground).
//   _Sky/_SkyShade: the sky term = the air colour x _SkyShade at opacity _Sky (the driver picks darker than a bright air, lighter
//   than a dusk air, 0 at full night). _Hard: a solid core instead of the soft dot (a 2-3 px streak needs it to read).
//   _LitK/_LitMax: dim lights compress up (a small fire or the head light shows its streaks; a bright one tops out at _LitMax).
//   _NearFade: no streak within x m, full at y m (no warp lines at the lens).
Shader "GE/Survival/LitAir"
{
    Properties
    {
        _MainTex ("Shape (alpha)", 2D) = "white" {}
        _Tint ("Tint", Color) = (0.92, 0.95, 1, 1)
        _Gain ("Gain", Float) = 1
        _Forward ("Forward scatter boost", Float) = 4
        _ForwardPow ("Forward scatter tightness", Float) = 6
        _Lift ("Faint lift (smoke only)", Float) = 0
        _Colour ("Share of the light's colour kept (flakes; 0 white .. 1 the light's colour)", Float) = 1
        _Mode ("Mode 0 flakes (additive, round dot) / 1 smoke (alpha, texture)", Float) = 0
        _Day ("Day share (flakes)", Float) = 0
        _DayShade ("Day: a flake is the air colour x this", Float) = 0.8
        _DayAlpha ("Day: opacity", Float) = 1
        _Sky ("Sky term opacity (flakes)", Float) = 0
        _SkyShade ("Sky term: the air colour x this", Float) = 1
        _SkyColor ("Sky term colour (a 1 = use it: the lit ground snow colour)", Color) = (0, 0, 0, 0)
        _Hard ("Solid core share (flakes)", Float) = 0
        _LitK ("Light compression (0 off)", Float) = 0
        _LitMax ("Light compression top", Float) = 1.5
        _NearFade ("Near fade from x to y m (flakes; 0 0 off)", Vector) = (0, 0, 0, 0)
        _SrcBlend ("Src", Float) = 1
        _DstBlend ("Dst", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "LitAir"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragVeil
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; half4 _Tint; half4 _SkyColor; float _Day, _DayShade, _DayAlpha, _Sky, _SkyShade, _Hard, _LitK, _LitMax; float4 _NearFade; float _Gain, _Forward, _ForwardPow, _Lift, _Mode, _SrcBlend, _DstBlend, _Colour;
            CBUFFER_END

            struct A { float4 pos : POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; };

            // ROOF-FLAKES-1 (the Lead's OK 1 Jan 2027): a flake lower than the top of what stands at its place is not drawn (RoofMap: xy = the map's corner in cells, z = cells to a metre, w = its side; w 0 = off, as before)
            TEXTURE2D(_GE_RoofTex); float4 _GE_RoofM;
            float RoofOpen(float3 p)
            {
                float2 g = p.xz * _GE_RoofM.z - 0.5, b = floor(g), f = g - b; float hid = 0, n = _GE_RoofM.w;
                for (int k = 0; k < 4; k++)
                {
                    float2 o = float2(k & 1, k >> 1), c = b + o, r = c - _GE_RoofM.xy; if (any(r < 0) || any(r >= n)) continue;
                    float2 w = lerp(1 - f, f, o); hid += w.x * w.y * (p.y < LOAD_TEXTURE2D_LOD(_GE_RoofTex, int2(c - floor(c / n) * n), 0).r ? 1 : 0);
                }
                return saturate(1 - hid);
            }

            V vert(A a)
            {
                V o; o.ws = TransformObjectToWorld(a.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.col = a.col; o.uv = a.uv;
                if (_GE_RoofM.w > 0.5 && _Mode < 0.5) o.col.a *= RoofOpen(o.ws);
                return o;
            }

            half3 Lights(float3 pos, float4 cs)
            {
                InputData inputData = (InputData)0; inputData.positionWS = pos; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(cs);
                float3 toEye = normalize(GetCameraPositionWS() - pos); half3 sum = 0;
            #if defined(_ADDITIONAL_LIGHTS)
                uint meshLayer = GetMeshRenderingLayer();
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, pos);
                #if defined(_LIGHT_LAYERS)
                    if (IsMatchingLightLayer(l.layerMask, meshLayer))
                #endif
                    {
                        half fwd = pow(saturate(dot(l.direction, -toEye)), _ForwardPow);
                        sum += l.color * l.distanceAttenuation * (1 + _Forward * fwd);
                    }
                LIGHT_LOOP_END
            #endif
                return sum;
            }

            half4 frag(V i) : SV_Target
            {
                float d = distance(GetCameraPositionWS(), i.ws);
            #if defined(FOG_LINEAR)
                float fogT = saturate(d * unity_FogParams.z + unity_FogParams.w);
            #else
                float fx = unity_FogParams.x * d; float fogT = exp2(-fx * fx);
            #endif
                half3 lit = Lights(i.ws, i.cs) * _Gain;
                if (_Mode < 0.5)
                {
                    float2 c = i.uv * 2 - 1; half r2 = dot(c, c); half shape = saturate(1 - r2); shape *= shape;
                    shape = lerp(shape, 1 - smoothstep(0.45, 1.0, r2), saturate(_Hard));
                    // snow is white: it takes the light's brightness, and only a share of its colour (pale warm white by a fire)
                    half y = dot(lit, half3(0.2126, 0.7152, 0.0722)); lit = lerp(y.xxx, lit, _Colour);
                    if (_LitK > 0) { half yc = dot(lit, half3(0.2126, 0.7152, 0.0722)); lit *= _LitMax * (1 - exp(-_LitK * yc)) / max(yc, 1e-4); }
                    half nf = _NearFade.y > _NearFade.x ? saturate((d - _NearFade.x) / (_NearFade.y - _NearFade.x)) : 1;
                    half a0 = shape * i.col.a * fogT * nf, da = a0 * saturate(_Day) * _DayAlpha, sa = a0 * saturate(_Sky);
                    return half4(_Tint.rgb * lit * a0 + unity_FogColor.rgb * _DayShade * da + lerp(unity_FogColor.rgb * _SkyShade, _SkyColor.rgb, _SkyColor.a) * sa, da + sa);
                }
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a * i.col.a;
                return half4(_Tint.rgb * (lit + _Lift), a * lerp(0.35, 1, fogT));
            }

            // DAY-VEIL (Lead 12-17): by day the flakes take the day fog's near fade at their own eye depth (DayFog's _GE_Veil*), like the
            // ground under the veil; the output is premultiplied, so the fog colour goes in times the alpha. Weight 0 (night, F8, day fog
            // off): the result above untouched
            float4 _GE_VeilD, _GE_VeilV, _GE_VeilM, _GE_VeilC;
            float VeilH(float d, float xa, float xb, float va, float vb, float ma, float mb)
            {
                float h = max(0.01, xb - xa), t = saturate((d - xa) / h), t2 = t * t, t3 = t2 * t;
                return (2 * t3 - 3 * t2 + 1) * va + (t3 - 2 * t2 + t) * h * ma + (-2 * t3 + 3 * t2) * vb + (t3 - t2) * h * mb;
            }
            float VeilShare(float d)
            {
                float4 D = _GE_VeilD, V = _GE_VeilV, M = _GE_VeilM;
                if (d <= V.z) return 0.0;
                if (d <= D.x) return V.x * (d - V.z) / max(0.01, D.x - V.z);
                if (d <= D.y) return VeilH(d, D.x, D.y, V.x, 0.5, M.x, M.y);
                if (d <= D.z) return VeilH(d, D.y, D.z, 0.5, 0.9, M.y, M.z);
                if (d <= D.w) return VeilH(d, D.z, D.w, 0.9, V.y, M.z, 0.0);
                return V.y;
            }
            half4 fragVeil(V i) : SV_Target
            {
                half4 c = frag(i);
                if (_GE_VeilC.a <= 0.0) return c;
                float d = -mul(UNITY_MATRIX_V, float4(i.ws, 1.0)).z;
                c.rgb = lerp(c.rgb, _GE_VeilC.rgb * c.a, saturate(min(VeilShare(d), _GE_VeilV.y) * _GE_VeilC.a));
                return c;
            }
            ENDHLSL
        }
    }
}
