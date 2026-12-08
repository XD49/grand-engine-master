// EXP-1: the giant trees (URP). Same linear fog as the ground (start/end from the ring 1 fog knobs), but the fog end grows with
// height above the walker's ground: end * (1 + height / explore_fog_tall_m). So a trunk fades in the fog near you while the crown
// stays a dark shape above the fog much further away. _ExpFog = (start, end, explore_fog_tall_m, the walker's ground y), set by ExploreBench.
Shader "GrandEngine/ExploreTall"
{
    Properties { _BaseColor ("Color", Color) = (0.1, 0.12, 0.11, 1) }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; CBUFFER_END
            float4 _ExpFog;
            struct a2v { float4 pos : POSITION; float3 n : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            v2f v (a2v i) { v2f o; o.w = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 f (v2f i) : SV_Target
            {
                float lit = 0.6 + 0.4 * saturate(dot(normalize(i.n), GetMainLight().direction));
                float end = _ExpFog.y * (1 + max(0, i.w.y - _ExpFog.w) / max(0.01, _ExpFog.z));
                float k = saturate((distance(i.w, _WorldSpaceCameraPos) - _ExpFog.x) / max(1, end - _ExpFog.x));
                return half4(lerp(_BaseColor.rgb * lit, unity_FogColor.rgb, k), 1);
            }
            ENDHLSL
        }
    }
}
