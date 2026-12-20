// WORLD-CW-3: a round glow on a camera-facing quad (the gaze's source at the eye, and its pool where it lands). Additive, no fog,
// no light; drawn over everything and hidden only by the solid land (the camera's depth picture), never by the fogged-out body.
Shader "GE/WatcherGlow"
{
    Properties { _Color ("Color", Color) = (0.86, 0.93, 1, 1) _Open ("unused", Float) = 0 }
    SubShader
    {
        Tags { "Queue" = "Transparent+13" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _Open;
            CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float eye : TEXCOORD1; };
            V vert (A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.eye = -TransformWorldToView(w).z; o.uv = i.uv; return o; }
            // the solid land hides it (softly where they meet); the Watcher's own body is not in the depth picture and never does
            float Land (V i)
            {
                float2 suv = i.p.xy / _ScaledScreenParams.xy;
                float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
                return saturate((scene - i.eye) / max(3.0, 0.015 * i.eye));
            }
            half4 frag (V i) : SV_Target
            {
                float r = saturate(1.0 - length(i.uv * 2.0 - 1.0));
                float a = r * r * 0.55 + pow(r, 6.0) * 1.2; // a wide halo and a hot core
                return half4(_Color.rgb, saturate(_Color.a * a) * Land(i));
            }
            ENDHLSL
        }
    }
}
