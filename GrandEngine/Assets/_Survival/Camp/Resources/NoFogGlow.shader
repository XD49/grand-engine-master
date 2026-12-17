// PULL-1 (Lead 12-17): a soft round glow that the fog does not swallow (the far light seen through Night1's 4-38 m fog). Additive,
// depth-tested (the land still hides it), no fog. The caller faces the quad to the camera and sets _Color (alpha = strength).
Shader "GE/NoFogGlow"
{
    Properties { _Color ("Color", Color) = (1, 0.9, 0.7, 1) }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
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
                float r = length(i.uv - 0.5) * 2.0; float a = saturate(1.0 - r); a = a * a * (0.35 + 0.65 * a); // a hot core, a soft halo
                return half4(_Color.rgb, _Color.a * a);
            }
            ENDHLSL
        }
    }
}
