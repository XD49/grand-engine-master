// WORLD-CW-1: the Watcher's body and my coarse far land. Drawn AFTER the day fog veil (Queue Transparent-300, depth written),
// so the fog does not swallow it; it fades into the air colour itself by _Show (the script's share) and by distance.
// Unlit, a half-lambert from _SunDir. Vertex colour: rgb = tint, a = show share (the far land's rim fades out).
Shader "GE/WatcherBody"
{
    Properties { _Color ("Color", Color) = (0.34, 0.35, 0.37, 1) _Air ("Air", Color) = (0.8, 0.82, 0.84, 1) _Show ("Show", Range(0, 1)) = 1 _Lit ("Lit", Float) = 1 _Dark ("Shade", Range(0, 1)) = 0.45 _Aerial ("Aerial m", Float) = 9000 _SunDir ("Sun dir", Vector) = (0.3, 0.8, 0.3, 0) }
    SubShader
    {
        Tags { "Queue" = "Transparent-300" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            ZWrite On ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float4 _Air; float4 _SunDir; float _Show; float _Lit; float _Dark; float _Aerial;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; float4 c : COLOR; };
            V vert (A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; return o; }
            half4 frag (V i, bool face : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(i.n); if (!face) n = -n;
                float l = dot(n, normalize(_SunDir.xyz)) * 0.5 + 0.5;
                float3 col = _Color.rgb * i.c.rgb * lerp(_Dark, 1.0, l) * _Lit;
                float d = distance(i.w, _WorldSpaceCameraPos);
                float show = saturate(_Show * i.c.a * exp(-d / max(1.0, _Aerial)));
                return half4(lerp(_Air.rgb, col, show), 1);
            }
            ENDHLSL
        }
    }
}
