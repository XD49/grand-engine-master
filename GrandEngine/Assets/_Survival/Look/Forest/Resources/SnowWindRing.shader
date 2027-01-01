// DAY-LOOK-1, GROUND WIND third pass (bench, Coder 7), THE RIM WALL of a downwash (the Lead, 1 Jan: "a rising wall of snow at the rim that can hide what is above it").
// In nature: a rotor's air hits the ground, spreads outward along it, and where that fast sheet meets the still air it rolls UP: a ring of torn-up snow that
// stands as a wall round the aircraft and curls outward at its top. Pilots call the worst of it a white-out. (As I know it; no source checked: UNVERIFIED.)
// HOW IT IS DRAWN: one draw for each local wind near the camera (four at most), a band of 64 x 6 squares (768 triangles) bent into a ring on the graphics card.
// It stands on the game's own snow (the _GES_Map window), billows upward and is lit like the running layer. No particles, no script work per frame.
Shader "GE/Survival/Look/SnowRing"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-3" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "SnowRing"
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
            half4 _GE_Wx; float4 _GES_MapWin; float4 _GES_Fire0; float4 _GES_Fire1; half4 _GES_FireCol0; half4 _GES_FireCol1; half4 _GEF_AirSnowCol;
            float4 _GEF_Haze; // look.day_haze: xyz toward the sun, w its strength (0 = off)
            float4 _GES_Ring; // xy = the ground under the source (world xz), z = its radius m, w = its strength 0..1
            TEXTURE2D(_GES_Map); SAMPLER(sampler_GES_Map);
            struct A { float4 v : POSITION; }; // v.x = round the ring 0..1, v.y = up the wall 0..1
            struct V { float4 pos : SV_POSITION; float3 ws : TEXCOORD0; float4 sp : TEXCOORD1; float4 k : TEXCOORD2; }; // k: x round 0..1, y up 0..1, z strength, w the wall's height m
            V vert(A i)
            {
                V o; float th = i.v.x * 6.2832, u = i.v.y, t = _GEF_Wind.w, R = _GES_Ring.z, k = saturate(_GES_Ring.w);
                float2 dir = float2(cos(th), sin(th));
                float wob = 0.5 + 0.25 * sin(th * 3.0 + t * 0.9 + 1.3) + 0.25 * sin(th * 7.0 - t * 1.7); // the wall is higher here, lower there, and it wanders (whole turns only: no seam)
                float Hw = R * 0.6 * k * (0.55 + 0.9 * wob);          // a 6 m disc at full strength: a wall some 2 to 5 m high
                float rb = R * (1.0 + 0.12 * sin(th * 5.0 + t * 0.6)); // it stands at the rim of the disc
                float rad = rb + R * 0.8 * pow(u, 1.7) * (0.6 + 0.8 * wob); // and curls outward as it rises
                float2 uv = (_GES_Ring.xy + dir * rb - _GES_MapWin.xy) * _GES_MapWin.z;
                float h = SAMPLE_TEXTURE2D_LOD(_GES_Map, sampler_GES_Map, uv, 0).r;
                if (any(uv < 0.02) || any(uv > 0.98) || _GES_MapWin.w <= 0) k = 0.0;
                float3 ws = float3(_GES_Ring.x + dir.x * rad, h + 0.05 + Hw * u, _GES_Ring.y + dir.y * rad);
                o.ws = ws; o.pos = k < 0.02 ? float4(0, 0, 0, 0) : TransformWorldToHClip(ws); o.sp = ComputeScreenPos(o.pos); o.k = float4(i.v.x, u, k, Hw); return o;
            }
            // noise round the ring with no seam: two charts whose seams lie opposite each other, blended
            float Round(float x, float n, float y, float seed)
            {
                float a = GefNoise(float2(x * n + seed, y)), b = GefNoise(float2(frac(x + 0.5) * n + seed + 57.0, y));
                return lerp(a, b, smoothstep(0.25, 0.45, abs(x - 0.5)));
            }
            half4 frag(V i) : SV_Target
            {
                float x = i.k.x, u = i.k.y, k = i.k.z, Hw = i.k.w, R = _GES_Ring.z; float up = u * Hw - _GES_Run.w * 0.45; // the billows climb the wall
                float n = Round(x, max(6.0, R * 1.6), up * 0.45, 3.0) * 0.6 + Round(x, max(14.0, R * 4.5), up * 1.2, 31.0) * 0.4;
                float a = k * smoothstep(0.22, 0.66, n + 0.3 * (1.0 - u)) * smoothstep(0.0, 0.08, u) * pow(1.0 - u, 1.1); // thick at its foot, torn at its top
                float2 suv = i.sp.xy / i.sp.w; float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams); float me = i.sp.w;
                a *= saturate((scene - me) / 0.5) * saturate((me - 1.5) / 2.5) * (1.0 - smoothstep(45.0, 70.0, me));
                float3 ev = normalize(_WorldSpaceCameraPos - i.ws); half3 sunK = 1;
                if (_GEF_Haze.w > 0)
                {   // lit like the running layer (SnowWindSheet): bright and warm toward the sun, dark and blue in a trunk's shadow
                    half hz = saturate(_GEF_Haze.w); half lit = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws));
                    half fwd = saturate(dot(-ev, normalize(_GEF_Haze.xyz))); fwd *= fwd; fwd *= fwd;
                    sunK = lerp(half3(1, 1, 1), lerp(half3(0.62, 0.72, 0.90), half3(1.10, 1.02, 0.86) * (1.0 + 1.5 * fwd), lit), hz);
                }
                a *= 0.95; if (a < 0.003) discard;
                half3 c = max(_GEF_AirSnowCol.rgb, _GE_Wx.rgb * _GE_Wx.a) * 1.06;
                float3 d0 = i.ws - _GES_Fire0.xyz, d1 = i.ws - _GES_Fire1.xyz;
                c += _GES_FireCol0.rgb * (_GES_Fire0.w * 2.2 / (dot(d0, d0) + 1.5)) + _GES_FireCol1.rgb * (_GES_Fire1.w * 2.2 / (dot(d1, d1) + 1.5));
                c *= sunK; c = MixFog(c, ComputeFogFactor(i.pos.z));
                return half4(c * a, a * 0.85); // a wall, not a veil: it hides most of what stands behind it
            }
            ENDHLSL
        }
    }
}
