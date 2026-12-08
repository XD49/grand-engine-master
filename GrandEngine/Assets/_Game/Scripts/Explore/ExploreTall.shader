// EXP-1: the giant trees (URP). Same linear fog as the ground (start/end from the ring 1 fog knobs), but the fog end grows with
// height above the walker's ground: end * (1 + height / explore_fog_tall_m). So a trunk fades in the fog near you while the crown
// stays a dark shape above the fog much further away. _ExpFog = (start, end, explore_fog_tall_m, the walker's ground y), set by ExploreBench.
Shader "GrandEngine/ExploreTall"
{
    // EXP-1b: also the ground and the rocks. Lit by the ambient colour, the dim sun and the warm lamps (point lights); _Rock shows
    // where the face is steeper than the walk limit (normal y under _RockNy); _Noise breaks the flat snow colour (world-space, _NoiseM m).
    Properties { _BaseColor ("Color", Color) = (0.1, 0.12, 0.11, 1) _Rock ("Rock", Color) = (0, 0, 0, 1) _RockNy ("Rock under normal y", Float) = -2 _Noise ("Noise", Float) = 0 _NoiseM ("Noise size m", Float) = 3 }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; half4 _Rock; float _RockNy; float _Noise; float _NoiseM; CBUFFER_END
            float h2 (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vn (float2 p) { float2 i = floor(p), u = frac(p); u = u * u * (3 - 2 * u); return lerp(lerp(h2(i), h2(i + float2(1, 0)), u.x), lerp(h2(i + float2(0, 1)), h2(i + 1), u.x), u.y); }
            float4 _ExpFog;
            struct a2v { float4 pos : POSITION; float3 n : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            v2f v (a2v i) { v2f o; o.w = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 f (v2f i) : SV_Target
            {
                float3 n = normalize(i.n); Light ml = GetMainLight();
                half3 base = lerp(_BaseColor.rgb, _Rock.rgb, smoothstep(_RockNy + 0.04, _RockNy - 0.04, n.y));
                base *= 1 + _Noise * (vn(i.w.xz / _NoiseM) + 0.5 * vn(i.w.xz / _NoiseM * 4.3) - 0.75);
                half3 c = base * (unity_AmbientSky.rgb + ml.color * saturate(dot(n, ml.direction)));
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pos);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light l = GetAdditionalLight(lightIndex, i.w); c += base * l.color * l.distanceAttenuation * saturate(dot(n, l.direction));
                LIGHT_LOOP_END
                float end = _ExpFog.y * (1 + max(0, i.w.y - _ExpFog.w) / max(0.01, _ExpFog.z));
                float k = saturate((distance(i.w, _WorldSpaceCameraPos) - _ExpFog.x) / max(1, end - _ExpFog.x));
                return half4(lerp(c, unity_FogColor.rgb, k), 1);
            }
            ENDHLSL
        }
    }
}
