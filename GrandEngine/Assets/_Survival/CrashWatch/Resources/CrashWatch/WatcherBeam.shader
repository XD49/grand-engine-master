// WORLD-CW-3: the Watcher's gaze, one ribbon from the eye to the ground. Additive, no fog, no light: it adds to what is behind
// it and lights nothing. It is drawn over everything (ZTest Always) and hidden only by the solid land, read from the camera's
// depth picture, so the fogged-out body (which is not in that picture) can never cut it. uv.x across, uv.y along (0 at the eye).
Shader "GE/WatcherBeam"
{
    Properties { _Color ("Color", Color) = (0.86, 0.93, 1, 0.5) _Open ("1 = it meets no ground: fade the end", Float) = 0 }
    SubShader
    {
        Tags { "Queue" = "Transparent+12" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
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
                float x = saturate(1.0 - abs(i.uv.x * 2.0 - 1.0)); x = x * x * (0.4 + 0.6 * x);   // a bright core, soft sides
                float y = smoothstep(0.0, 0.01, i.uv.y) * (1.0 - _Open * smoothstep(0.7, 1.0, i.uv.y)); // whole from the eye to the ground
                return half4(_Color.rgb, _Color.a * x * y * Land(i));
            }
            ENDHLSL
        }
    }
}
