// WORLD-CW-2: the Watcher's gaze, one ribbon from the eye. Additive, depth-tested (the land hides it), no fog, no light:
// it adds to what is behind it and lights nothing. uv.x across (soft edges), uv.y along (0 at the eye).
Shader "GE/WatcherBeam"
{
    Properties { _Color ("Color", Color) = (0.86, 0.93, 1, 0.5) }
    SubShader
    {
        Tags { "Queue" = "Transparent+12" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert (A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; return o; }
            half4 frag (V i) : SV_Target
            {
                float x = saturate(1.0 - abs(i.uv.x * 2.0 - 1.0)); x = x * x * (0.4 + 0.6 * x);   // a bright core, soft sides
                float y = smoothstep(0.0, 0.02, i.uv.y) * (1.0 - smoothstep(0.55, 1.0, i.uv.y)); // from the eye, dying toward the end
                return half4(_Color.rgb, _Color.a * x * y);
            }
            ENDHLSL
        }
    }
}
