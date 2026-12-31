// WORLD-CW-1: the Watcher's body and my coarse far land. Drawn AFTER the day fog veil (Queue Transparent-300, depth written),
// so it fades into the air colour itself: by the world's own fog curve (_FogLut, share by distance), unless _Show lifts it.
// Unlit, a half-lambert from _SunDir. Vertex colour: rgb = tint, a = show share (the far land's rim fades out).
Shader "GE/WatcherBody"
{
    Properties { _Color ("Color", Color) = (0.34, 0.35, 0.37, 1) _Air ("Air", Color) = (0.8, 0.82, 0.84, 1) _Show ("Show", Range(0, 1)) = 1 _Lit ("Lit", Float) = 1 _Dark ("Shade", Range(0, 1)) = 0.45 _LutMax ("Fog table reach m", Float) = 8000 _Hole ("Hole: x, z, nothing within m, all from m (0 = none)", Vector) = (0, 0, 0, 0) [NoScaleOffset] _FogLut ("Fog by distance", 2D) = "black" {} _SunDir ("Sun dir", Vector) = (0.3, 0.8, 0.3, 0) }
    SubShader
    {
        Tags { "Queue" = "Transparent-300" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha // fully fogged = not drawn at all (CW-2: a flat air-colour body still read as a silhouette)
            ZWrite On ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float4 _Air; float4 _SunDir; float _Show; float _Lit; float _Dark; float _LutMax; float4 _Hole;
            CBUFFER_END
            TEXTURE2D(_FogLut); SAMPLER(sampler_FogLut);
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; float4 c : COLOR; };
            V vert (A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; return o; }
            half4 frag (V i, bool face : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(i.n); if (!face) n = -n;
                float l = dot(n, normalize(_SunDir.xyz)) * 0.5 + 0.5;
                float3 col = _Color.rgb * i.c.rgb * lerp(_Dark, 1.0, l) * _Lit;
                float d = distance(i.w, _WorldSpaceCameraPos);
                float fog = SAMPLE_TEXTURE2D(_FogLut, sampler_FogLut, float2(saturate(d / max(1.0, _LutMax)), 0.5)).r;
                float show = i.c.a * max(1.0 - fog, _Show); // the world's own fog by distance, or the script's extra share through it
                if (_Hole.w > 0.0) show *= saturate((distance(i.w.xz, _Hole.xy) - _Hole.z) / max(0.01, _Hole.w - _Hole.z)); // FAR-SHEET-1: the near ground stands there
                clip(show - 0.004);
                return half4(col, show);
            }
            ENDHLSL
        }
    }
}
