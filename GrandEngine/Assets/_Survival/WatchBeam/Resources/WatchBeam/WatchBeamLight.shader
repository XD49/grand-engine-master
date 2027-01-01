// WATCH-BEAM-1: the gaze's light, drawn on what the depth picture shows (after the fog veil). A box round the pool, its back faces,
// so it costs only the pixels it covers. Pass 1 MULTIPLIES what is drawn (relief and tracks stay; the view's dimming is in it, so the pool is left out of that): by day the snow takes the light's colour and
// a ring round it darkens. Pass 2 ADDS: the light at night (night ground is near black) and on dark things by day, and the lit air.
// Pass 3 draws the light's OWN shadow picture (WatchBeamRig, only while locked): what the eye sees of the pool, pass 4 the smooth
// direction of each surface in the pool, from the camera. So all is lit on the side toward the eye, dark on the other, and throws its shadow away from the eye.
Shader "GE/WatchBeamLight"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-290" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        HLSLINCLUDE
        #pragma multi_compile_local _ WB_AS_APPROVED WB_PRINTS_ONLY // the look before the smoothing, whole (WatchBeamSettings.smooth off); the same with only trodden snow smoothed (smoothBody off)
        #if defined(WB_AS_APPROVED) || defined(WB_PRINTS_ONLY)
            #define WB_ROUGH 1
        #endif
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
        TEXTURE2D(_WbFog); SAMPLER(sampler_WbFog);
        TEXTURE2D_SHADOW(_WbSh); SAMPLER_CMP(sampler_WbSh); TEXTURE2D(_WbShN); SAMPLER(sampler_WbShN); TEXTURE2D(_WbPrN); float4x4 _WbVP;
        CBUFFER_START(UnityPerMaterial)
        float4 _WbEye, _WbLand, _WbDir, _WbCol; // colour, w strength
        float4 _WbP;   // half width, soft edge, dark ring reach (half widths), how much darker than the dimmed world a shadow is by day
        float4 _WbQ;   // day tint, day ring, night gain, the share that cuts through fog
        float4 _WbA;   // air strength, up the beam m, air brightness, fog table's end m
        float4 _WbB;   // light put on dark things by day, the pool's gain, the view's dimming outside it, the shaft's strength (the air seen from outside)
        float4 _WbFlat; // the beam is flattened this way (xyz) by this much (w), so the pool is round on the ground
        float4 _WbR;   // the bright middle's size, light left at the rim, relief, the shaft's extra brightness from afar
        float4 _WbHim; // w: how high above the landing point the ground between hides the shaft's foot (at night, when that ground is not seen)
        float4 _WbLit; // the added light inside the pool (0 = the first look), snow's own brightness in the view
        float4 _WbShX, _WbShY, _WbShZ; // world to the shadow picture: across, up it (0..1) and metres along the light
        float4 _WbShP; // its depth m, one texel m, how much of it counts, soft edge in texels
        float _WbThin; // the shaft's least radius, share of the distance to where it lands
        float _WbNear; // WB_NEAR (SEARCHER-1): how high the near lamp hangs over where its light lands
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
    #if defined(WB_NEAR)
        // a lamp close by: its light is a cone that begins at the lamp; every level cut through it is round, and where it lands it is as wide as the far eye's. 0: over the lamp
        float Cone(float3 w) { float h = (w.y - _WbLand.y) / _WbNear; return h >= 1 ? 0 : clamp(1 - h, 0.06, 1.3); }
    #endif
        float Axis(float3 w)
        {
        #if defined(WB_NEAR)
            float c = Cone(w); return c > 0 ? length(Across(w - _WbLand.xyz)) / c : 1e5;
        #else
            return length(Across(w - _WbLand.xyz));
        #endif
        }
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
        // the light's shadow picture at w: 0 in shadow or turned away, 1 = what level snow gets, more on what faces the eye
        // N: the surface's own smooth direction, drawn from the camera's place (pass 4). It tilts the comparison with the surface: no stripes, no flat triangles
        // sm: this pixel is lit smoothly (all, none, or trodden snow only)
        float Cast(float3 w, float d, float3 N, bool sm)
        {
            float3 q = float3(dot(_WbShX, float4(w, 1)), dot(_WbShY, float4(w, 1)), dot(_WbShZ, float4(w, 1))); if (any(q.xy < 0.002) || any(q.xy > 0.998)) return 1;
            float lev = max(0.04, -_WbDir.y), k = length(_WbShX.xyz), n = -dot(N, _WbDir.xyz), geo = n, gn = max(n, 0.06);
            float2 lean = clamp(float2(dot(N, _WbShX.xyz), dot(N, _WbShY.xyz)) / (k * k * gn), -16 / k, 16 / k); // metres deeper for a whole picture's width across
            float bias = min(0.12, 0.012 + _WbShP.y * 1.5 * sqrt(saturate(1 - gn * gn)) / gn);
        #if defined(WB_ROUGH)
            if (!sm)
            {
            // how squarely it faces the eye: only from picture points that are this same surface, not from what lies behind its edge
            float2 t = q.xy * round(1 / (k * _WbShP.y)) - 0.5, f = frac(t); int2 t0 = int2(t); float nw = 1e-4; n = 0;
            [unroll] for (int c = 0; c < 4; c++)
            {
                int2 o = int2(c & 1, c >> 1); float2 m = LOAD_TEXTURE2D(_WbShN, t0 + o).rg; float2 wo = lerp(1 - f, f, o);
                float a = wo.x * wo.y * saturate(2 - abs(m.g - q.z) / (bias + 0.03)); n += m.r * a; nw += a;
            }
            n = nw > 0.01 ? n / nw : saturate(geo);
            }
        #endif
            float r = _WbShP.w * _WbShP.y * k, v = 0;
            [unroll] for (int i = 0; i < 8; i++)
            {
                float a = 2.399963 * i; float2 o = r * sqrt((i + 0.5) / 8) * float2(cos(a), sin(a)); float z = (q.z + dot(o, lean) - bias) / _WbShP.x;
            #if UNITY_REVERSED_Z
                z = 1 - z;
            #endif
                v += SAMPLE_TEXTURE2D_SHADOW(_WbSh, sampler_WbSh, float3(q.xy + o, z)).r;
            }
            if (!sm) v *= smoothstep(-0.2, 0, geo);
            else {
            float cut = min(0.12, 0.5 * lev); n = saturate((n - cut) / (1 - cut)); lev = (lev - cut) / (1 - cut); // dark a little before it turns away: there the flat faces of a round thing shade each other
            }
            float g = lerp(n / lev, (n + 0.15) / (lev + 0.15), saturate(n / lev)); // level snow 1; toward the eye up to about twice that
            g = lerp(lerp(1, min(g, 1.8), _WbR.z), 1, saturate((d - 80) / 200)); // far off the slopes are smaller than a pixel
            return lerp(1, g * v / 8, _WbShP.z);
        }
    #if defined(WB_ROUGH)
        float3 Slope(float2 uv, float3 w, float3 cam, float d, out bool sm) // from the depth: the nearer neighbour each way, so edges do not smear
        {
            sm = false; if (d > 150) return float3(0, 1, 0);
        #if defined(WB_PRINTS_ONLY)
            float4 pr = LOAD_TEXTURE2D(_WbPrN, int2(uv * _ScreenParams.xy)); float z = -mul(UNITY_MATRIX_V, float4(w, 1)).z; // trodden snow is what is seen here only where it is as far off as the picture is
            if (pr.a > 0 && abs(pr.a - z) < 0.004 + 0.0015 * z) { sm = true; return normalize(pr.rgb); }
        #endif
            float2 px = 1 / _ScreenParams.xy; float3 r = At(uv + float2(px.x, 0)) - w, l = w - At(uv - float2(px.x, 0)), u = At(uv + float2(0, px.y)) - w, o = w - At(uv - float2(0, px.y));
            float3 n = cross(dot(r, r) < dot(l, l) ? r : l, dot(u, u) < dot(o, o) ? u : o); n = dot(n, n) > 1e-14 ? normalize(n) : float3(0, 1, 0);
            return dot(n, cam - w) < 0 ? -n : n;
        }
    #else
        float3 Slope(float2 uv, float3 w, float3 cam, float d, out bool sm) { sm = true; float4 n = SAMPLE_TEXTURE2D_LOD(_WbShN, sampler_WbShN, uv, 0); return n.a > 0.5 ? normalize(n.rgb * 2 - 1) : float3(0, 1, 0); }
    #endif
        // the surface at a pixel: how much of the pool and of the ring it has (fog in), and how much of the light gets to it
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
            if (!Sky(raw) && x < 1 && _WbShP.z > 0) { bool sm; float3 N = Slope(uv, w, cam, d, sm); face = Cast(w, d, N, sm); }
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
            #pragma multi_compile_local _ WB_NEAR
            float4 frag(V i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.p); float3 cam = _WorldSpaceCameraPos; float pool, ring, face; if (!Lit(uv, SampleSceneDepth(uv), cam, pool, ring, face)) return float4(_WbB.zzz * 0.5, 1); // the blend doubles: up to x2 also on a target that cannot hold more than 1
                return float4(saturate(0.5 * lerp(1, Tint(), saturate(_WbQ.x * pool * min(face, 1))) * lerp(_WbB.z, _WbB.y, pool * face) * (1 - _WbQ.y * ring) * (1 - _WbP.w * saturate(pool * 1.5) * saturate(1 - face))), 1);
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
            #pragma multi_compile_local _ WB_NEAR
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
            #if defined(WB_NEAR)
                t1 = min(t1, t0 + 12 * R); float dtn = (t1 - t0) / 20, jn = InterleavedGradientNoise(i.p.xy, 0), sumn = 0;
                for (int m = 0; m < 20; m++)
                {
                    float t = t0 + (m + jn) * dtn; float3 w = cam + v * t; float c = Cone(w); if (c <= 0) continue; float x = length(Across(w - _WbLand.xyz)) / (R * c);
                    sumn += saturate(1 - x * x) * min(1 / c, 4) * lerp(1, max(_WbQ.w, 0.25), Fog(t)); // the same light in a narrower place is brighter
                }
                float kn = min(0.9, (1 - exp(-1.5 * sumn * dtn / R)) / 0.78 * lerp(_WbA.x, _WbB.w, smoothstep(15, 60, t0)) * _WbCol.w);
                return float4(_WbCol.rgb * _WbA.z * kn + add, kn * lerp(0.3, 1, saturate(_WbQ.x)));
            #endif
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
        Pass
        {
            Name "Shadow picture" Tags { "LightMode" = "WbShadowPicture" }
            Blend Off ZWrite On ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex sv
            #pragma fragment sf
            #pragma multi_compile_instancing
            struct SA { float4 p : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct SV { float4 p : SV_POSITION; float4 n : TEXCOORD0; };
            SV sv(SA i)
            {
                SV o; UNITY_SETUP_INSTANCE_ID(i); float4 w = float4(TransformObjectToWorld(i.p.xyz), 1); o.n = float4(TransformObjectToWorldNormal(i.n), dot(_WbShZ, w));
                float x = dot(_WbShX, w) * 2 - 1, y = dot(_WbShY, w) * 2 - 1, z = dot(_WbShZ, w) / _WbShP.x;
            #if UNITY_UV_STARTS_AT_TOP
                y = -y;
            #endif
            #if UNITY_REVERSED_Z
                z = 1 - z;
            #else
                z = z * 2 - 1;
            #endif
                o.p = float4(x, y, z, 1); return o;
            }
        #if defined(WB_ROUGH)
            float4 sf(SV i) : SV_Target { return float4(saturate(-dot(normalize(i.n.xyz), _WbDir.xyz)), i.n.w, 0, 1); }
        #else
            void sf(SV i) {}
        #endif
            ENDHLSL
        }
        Pass
        {
            Name "Surface directions" Tags { "LightMode" = "WbSurfaceDirections" }
            Blend Off ZWrite On ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma vertex nv
            #pragma fragment nf
            #pragma multi_compile_instancing
            struct NA { float4 p : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct NV { float4 p : SV_POSITION; float4 n : TEXCOORD0; };
            NV nv(NA i) { NV o; UNITY_SETUP_INSTANCE_ID(i); o.p = mul(_WbVP, float4(TransformObjectToWorld(i.p.xyz), 1)); o.n = float4(TransformObjectToWorldNormal(i.n), o.p.w); return o; }
        #if defined(WB_PRINTS_ONLY)
            float4 nf(NV i) : SV_Target { return float4(normalize(i.n.xyz), i.n.w); }
        #else
            float4 nf(NV i) : SV_Target { return float4(normalize(i.n.xyz) * 0.5 + 0.5, 1); }
        #endif
            ENDHLSL
        }
    }
}
