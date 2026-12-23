// WATCH-BEAM-1: the gaze's light, drawn on what the depth picture shows (after the fog veil). A box round the pool, its back faces,
// so it costs only the pixels it covers. Pass 1 MULTIPLIES what is drawn (relief and tracks stay; the view's dimming is in it, so the pool is left out of that): by day the snow takes the light's colour and
// a ring round it darkens. Pass 2 ADDS: the light at night (night ground is near black) and on dark things by day, and the lit air. No shadows.
Shader "GE/WatchBeamLight"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-290" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
        TEXTURE2D(_WbFog); SAMPLER(sampler_WbFog);
        CBUFFER_START(UnityPerMaterial)
        float4 _WbEye, _WbLand, _WbDir, _WbCol; // colour, w strength
        float4 _WbP;   // half width, soft edge, dark ring reach (half widths), share on faces turned away
        float4 _WbQ;   // day tint, day ring, night gain, the share that cuts through fog
        float4 _WbA;   // air strength, up the beam m, air brightness, fog table's end m
        float4 _WbB;   // light put on dark things by day, the pool's gain, the view's dimming outside it, the shaft's strength (the air seen from outside)
        float4 _WbFlat; // the beam is flattened this way (xyz) by this much (w), so the pool is round on the ground
        float4 _WbR;   // the bright middle's size, light left at the rim, relief, the shaft's extra brightness from afar
        float4 _WbHim; // w: how high above the landing point the ground between hides the shaft's foot (at night, when that ground is not seen)
        float4 _WbLit; // the added light inside the pool (0 = the first look), snow's own brightness in the view, the ground's slope x and z
        float _WbHim2; // relief on the snow
        float _WbThin; // the shaft's least radius, share of the distance to where it lands
        float _WbFull; // 1: the mesh is the whole view (while the view is dimmed)
        CBUFFER_END
        struct A { float4 p : POSITION; };
        struct V { float4 p : SV_POSITION; };
        V vert(A i) { V o; if (_WbFull > 0.5) { o.p = float4(i.p.xy * 2, UNITY_NEAR_CLIP_VALUE, 1); return o; } o.p = TransformObjectToHClip(i.p.xyz);
        #if UNITY_REVERSED_Z
            o.p.z = max(o.p.z, 1e-7 * o.p.w); // never cut by the far plane
        #else
            o.p.z = min(o.p.z, o.p.w * 0.999999);
        #endif
            return o; }
        float Fog(float d) { return SAMPLE_TEXTURE2D_LOD(_WbFog, sampler_WbFog, float2(sqrt(saturate(d / _WbA.w)), 0.5), 0).r; }
        float3 Across(float3 q) { q -= _WbDir.xyz * dot(q, _WbDir.xyz); return q + _WbFlat.xyz * dot(q, _WbFlat.xyz) * _WbFlat.w; }
        float Axis(float3 w) { return length(Across(w - _WbLand.xyz)); }
        bool Sky(float raw)
        {
        #if UNITY_REVERSED_Z
            return raw <= 1e-7;
        #else
            return raw >= 1 - 1e-7;
        #endif
        }
        float3 Tint() { return _WbCol.rgb / max(1e-3, max(_WbCol.r, max(_WbCol.g, _WbCol.b))); }
        float3 At(float2 uv) { return ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP); }
        // the surface at a pixel: how much of the pool and of the ring it has (fog in), and how far it faces the eye
        bool Lit(float2 uv, float raw, float3 cam, out float pool, out float ring, out float face)
        {
            float3 w; face = 1; pool = ring = 0;
            if (Sky(raw))
            {   // the far land is not in the depth picture: take the level plane through the landing point
                float3 v = normalize(ComputeWorldSpacePosition(uv, 0.5, UNITY_MATRIX_I_VP) - cam); float t = (_WbLand.y - cam.y) / (abs(v.y) < 1e-4 ? -1e-4 : v.y);
                if (t <= 0) return false; w = cam + v * t;
            }
            else w = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
            float d = distance(w, cam), x = Axis(w) / _WbP.x; if (x > _WbP.z) return false;
            if (!Sky(raw) && d < 280 && x < 1) // the ring needs no facing
            {
                float2 hh = w.xz - _WbLand.xz; float thing = smoothstep(0.3, 0.5, w.y - _WbLand.y - dot(_WbLit.zw, hh)); // what stands up out of the ground: him, trees, crates, machines
                thing = max(thing, saturate(_WbQ.x * 4) * (1 - smoothstep(0.2, 0.45, dot(SampleSceneColor(uv), float3(0.2126, 0.7152, 0.0722)) / _WbLit.y))); // by day also what is much darker than snow: his legs, a crate's foot
                float rel = lerp(_WbHim2, _WbR.z, thing);
                [branch] if (rel > 0.001) // flat snow needs no facing: its triangles and prints would light up as blocks
                {   // the normal from the nearer neighbour each way (no wrong edges on an outline)
                    float2 px = 1.0 / _ScaledScreenParams.xy; float3 r = At(uv + float2(px.x, 0)) - w, l = w - At(uv - float2(px.x, 0)), u = At(uv + float2(0, px.y)) - w, o = w - At(uv - float2(0, px.y));
                    float3 n = cross(dot(r, r) < dot(l, l) ? r : l, dot(u, u) < dot(o, o) ? u : o); float len = length(n); n = len > 1e-9 ? n / len : float3(0, 1, 0); if (dot(n, cam - w) < 0) n = -n;
                    float g = dot(n, -_WbDir.xyz) / max(0.15, -_WbDir.y); // 1 on level snow: slopes toward the eye catch more, far sides less
                    face = lerp(lerp(1, clamp(g, _WbP.w, 1.3), rel), 1, saturate((d - 80) / 200)); // far off the slopes are smaller than a pixel
                }
            }
            float seen = lerp(1, _WbQ.w, Fog(d)) * _WbCol.w;
            pool = (1 - smoothstep(1 - _WbP.y, 1 + 1e-3, x)) * lerp(_WbR.y, 1, exp(-x * x / (_WbR.x * _WbR.x))) * seen; // bright middle, falling off
            ring = smoothstep(1 - _WbP.y, 1.05, x) * (1 - smoothstep(1.05, _WbP.z, x)) * seen; return true;
        }
        ENDHLSL
        Pass
        {
            Name "Pool" Tags { "LightMode" = "UniversalForward" }
            Blend DstColor SrcColor, Zero One ZWrite Off ZTest Always Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(V i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.p); float3 cam = _WorldSpaceCameraPos; float pool, ring, face; if (!Lit(uv, SampleSceneDepth(uv), cam, pool, ring, face)) return float4(_WbB.zzz * 0.5, 1); // the blend doubles: up to x2 also on a target that cannot hold more than 1
                return float4(saturate(0.5 * lerp(1, Tint(), saturate(_WbQ.x * pool * min(face, 1))) * lerp(_WbB.z, _WbB.y, pool * face) * (1 - _WbQ.y * ring)), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Air" Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha, Zero One ZWrite Off ZTest Always Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(V i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.p); float raw = SampleSceneDepth(uv); float3 cam = _WorldSpaceCameraPos;
                float3 end = ComputeWorldSpacePosition(uv, Sky(raw) ? 0.5 : raw, UNITY_MATRIX_I_VP); float3 v = end - cam; float L = length(v); v /= L; if (Sky(raw)) L = 1e5;
                // the eye's line through the round beam
                float3 D = _WbDir.xyz, q = cam - _WbLand.xyz; float3 a = Across(v), b = Across(q); float R = max(_WbP.x, distance(cam, _WbLand.xyz) * _WbThin); // the shaft only, never the pool
                float A2 = dot(a, a), B = dot(a, b), C = dot(b, b) - R * R, disc = B * B - A2 * C; if (disc <= 0 || A2 < 1e-8) return 0;
                // the light on the surface itself, added: at night on all, by day on what is darker than snow
                float pool, ring, face; float3 add = 0; float lum = dot(SampleSceneColor(uv), float3(0.2126, 0.7152, 0.0722)), put = _WbQ.z / (1 + 4 * lum) + _WbB.x * saturate(1 - lum / 0.25);
                [branch] if ((put > 0.004 || _WbLit.x > 0.001) && Lit(uv, raw, cam, pool, ring, face))
                {
                    float3 c = SampleSceneColor(uv); // a strong lamp on all of it: dark things keep a good half of what white snow gets, and their own colour
                    add = Tint() * pool * face * (put + _WbLit.x * lerp(1, min(2, c / max(lum, 1e-3)), 0.6) * lerp(0.6, 1, saturate(lum / _WbLit.y)));
                }
                float away = smoothstep(150, 900, distance(cam, _WbLand.xyz)); float s = sqrt(disc), t0 = max(0, (-B - s) / A2), t1 = min(L, (-B + s) / A2); if (t1 <= t0) return float4(add, 0);
                t1 = min(t1, t0 + 8 * R); float dt = (t1 - t0) / 4, j = InterleavedGradientNoise(i.p.xy, 0), sum = 0;
                for (int n = 0; n < 4; n++)
                {
                    float t = t0 + (n + j) * dt; float3 w = cam + v * t; float x = length(Across(w - _WbLand.xyz)) / R, up = -dot(w - _WbLand.xyz, D);
                    float g = saturate(1 - x * x) * smoothstep(_WbA.y, _WbA.y * 0.3, up) * lerp(1, smoothstep(-0.5, 1.5 * R, w.y - _WbLand.y - _WbHim.w), smoothstep(10, 35, t0)); // from afar the foot melts into the ground: by height, the beam is slanted
                    sum += g * lerp(1, max(_WbQ.w, lerp(0.25, 0.6, away)), Fog(t));
                }
                float k = (1 - exp(-1.5 * sum * dt / R)) / 0.78 * lerp(_WbA.x, _WbB.w, smoothstep(15, 60, t0)) * _WbCol.w; k = min(0.9, k); // 1.5: whole width through the middle = about the set strength
                return float4(_WbCol.rgb * _WbA.z * lerp(1, _WbR.w, away) * k + add, k * lerp(0.3, 1, saturate(_WbQ.x)));
            }
            ENDHLSL
        }
    }
}
