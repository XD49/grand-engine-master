// EXP-2: a snow flake as a small soft round point (the particle system's billboards). It fades out right at the lens (no white slabs),
// and into the bench's fog with distance, so far flakes thin out instead of standing as white dots on the dark.
// _ExpFog = (start, end, ..), _ExpFogCurve, _ExpFlake = (fade-in from the lens over this many m, brightness, softness, gone past this many m), set by ExploreBench.
Shader "GrandEngine/ExploreFlake"
{
    Properties { _BaseColor ("Color", Color) = (1, 1, 1, 1) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; CBUFFER_END
            float4 _ExpFog; float _ExpFogCurve; float4 _ExpFlake; float4 _ExpFlake2;
            struct a2v { float4 pos : POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; float d : TEXCOORD1; };
            v2f v (a2v i) { v2f o; float3 w = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(w); o.col = i.col; o.uv = i.uv; o.d = distance(w, _WorldSpaceCameraPos); return o; }
            half4 f (v2f i) : SV_Target
            {
                float r = length(i.uv * 2 - 1);
                float a = smoothstep(1, 1 - saturate(_ExpFlake.z), r); // round, soft edge
                float k = pow(saturate((i.d - _ExpFog.x) / max(1, _ExpFog.y - _ExpFog.x)), max(0.1, _ExpFogCurve));
                a *= saturate(i.d / max(0.01, _ExpFlake.x)) * (1 - k) * (1 - smoothstep(_ExpFlake.w * _ExpFlake2.x, _ExpFlake.w, i.d)) * lerp(1, 1 - _ExpFlake2.y, saturate(i.d / _ExpFlake.w)); // EXP-5: far flakes fade from _ExpFlake2.x of the way and are dimmer (_ExpFlake2.y), so the near ones carry the picture // EXP-3: none past _ExpFlake.w m (no stars on the sky)
                return half4(lerp(_BaseColor.rgb * i.col.rgb * _ExpFlake.y, unity_FogColor.rgb, k * 0.5), a * _BaseColor.a * i.col.a);
            }
            ENDHLSL
        }
    }
}
