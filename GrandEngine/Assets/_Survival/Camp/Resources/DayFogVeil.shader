// FOG-DAY 2 (director 12-17): the day's fast near fade, drawn over the opaque scene from the depth texture (Unity's own fog is one
// curve; it keeps the faint far tail). alpha = the fog share at the pixel's eye depth: a straight low start from fogClearM to
// fogLowShare at fogLowM (the body's light fog), then one smooth curve (Hermite, the slopes matched) through 50 % at fogHalfM and
// 90 % at fogNinetyM to the tail's level at fogKneeM
Shader "GE/DayFogVeil"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-400" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            float4 _VeilCol;   // rgb fog colour, a = weight (0 = off)
            float4 _VeilD;     // the distances: low, half, ninety, knee (m, eye depth)
            float4 _VeilV;     // x the low share, y the cap (the tail's level), z the clear distance
            float4 _VeilM;     // the curve's slopes at low, half, ninety (per m); 0 at the knee
            float _VeilCap;
            float _VeilRidge;  // FAST-1: the least share the fog keeps high up (ridges paler, still silhouettes)
            float4 _VeilH;     // PULL-1 low fog (director 12-17): x = the layer's floor height (full), y = metres over it to thin out, z = 1 on (0 = off: as before)
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float4 s : TEXCOORD0; };
            V vert(A i)
            {
                V o; o.p = float4(i.p.xy, UNITY_NEAR_CLIP_VALUE, 1.0); o.s = 0; return o;
            }
            float H(float d, float xa, float xb, float va, float vb, float ma, float mb)
            {
                float h = max(0.01, xb - xa), t = saturate((d - xa) / h), t2 = t * t, t3 = t2 * t;
                return (2 * t3 - 3 * t2 + 1) * va + (t3 - 2 * t2 + t) * h * ma + (-2 * t3 + 3 * t2) * vb + (t3 - t2) * h * mb;
            }
            float Share(float d)
            {
                float4 D = _VeilD, V = _VeilV, M = _VeilM;
                if (d <= V.z) return 0.0;
                if (d <= D.x) return V.x * (d - V.z) / max(0.01, D.x - V.z);
                if (d <= D.y) return H(d, D.x, D.y, V.x, 0.5, M.x, M.y);
                if (d <= D.z) return H(d, D.y, D.z, 0.5, 0.9, M.y, M.z);
                if (d <= D.w) return H(d, D.z, D.w, 0.9, V.y, M.z, 0.0);
                return V.y;
            }
            half4 frag(V i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.p);
                float raw = SampleSceneDepth(uv);
                float d = LinearEyeDepth(raw, _ZBufferParams);
                float share = min(Share(d), _VeilCap);
                if (_VeilH.z > 0)
                {
                    // the fog lies LOW: full at the floor, thinning with height, so far ridges and peaks stand out above it; the open sky is not veiled
                #if UNITY_REVERSED_Z
                    bool sky = raw <= 1e-6;
                #else
                    bool sky = raw >= 1 - 1e-6;
                #endif
                    if (sky) return half4(_VeilCol.rgb, _VeilH.w * _VeilCol.a); // FAST-1: the sky gets its own veil (w)
                    float3 wp = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                    float k = saturate(1 - (wp.y - _VeilH.x) / max(1, _VeilH.y)); share *= lerp(_VeilRidge, 1, k * k * (3 - 2 * k));
                }
                return half4(_VeilCol.rgb, share * _VeilCol.a);
            }
            ENDHLSL
        }
    }
}
