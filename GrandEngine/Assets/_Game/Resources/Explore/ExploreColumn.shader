// EXP-6/7: the smoke over a fed brazier. A quad standing on the object's origin, turned to the camera about the up axis, drawn
// additive: slow rising lit smoke that leans away with the wind and widens as it climbs, bright and warm at the foot, grey and thin
// at the top. _Size = (height m, width m at the foot, fog reach (the bench's fog end x this), rise speed). _Wind = (x, z, lean m at
// the top, widen x). Never thinner on screen than _Min (share of the screen's height), so a far column can still be found.
// _ExpFog, _ExpFogCurve, _ExpT are set by ExploreBench.
Shader "GrandEngine/ExploreColumn"
{
    Properties { _BaseColor ("Color", Color) = (1, 0.6, 0.3, 1) _Size ("Height m, width m, fog reach, rise", Vector) = (40, 2, 6, 1) _Wind ("Wind x, z, lean m, widen", Vector) = (1, 0.3, 14, 3) _Min ("Min screen share", Float) = 0.004 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+9" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float4 _Size; float4 _Wind; float _Min; CBUFFER_END
            float4 _ExpFog; float _ExpFogCurve; float _ExpT;
            struct a2v { float4 pos : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float d : TEXCOORD1; float3 w : TEXCOORD2; };
            float hash (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float noise (float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }
            v2f v (a2v i)
            {
                v2f o; float3 w = TransformObjectToWorld(float3(0, 0, 0)); float3 to = _WorldSpaceCameraPos - w; o.d = length(to.xz);
                float3 side = normalize(cross(float3(0, 1, 0), float3(to.x, 0, to.z) + 1e-4));
                float wd = max(_Size.y, o.d * _Min * 2 / max(0.01, abs(UNITY_MATRIX_P._m11)));
                float y = i.pos.y + 0.5; // 0 at the foot, 1 at the top
                float2 wind = normalize(_Wind.xy + 1e-4);
                float3 p = w + side * i.pos.x * wd * (1 + _Wind.w * y) + float3(0, y * _Size.x, 0) + float3(wind.x, 0, wind.y) * y * y * _Wind.z; // it leans downwind and widens as it rises
                o.pos = TransformWorldToHClip(p); o.uv = float2(i.pos.x * 2, y); o.w = p; return o;
            }
            half4 f (v2f i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, t = _ExpT * _Size.w;
                float2 q = float2(x * 1.6 + i.w.x * 0.02, y * 7 - t * 0.22); // puffs that climb slowly
                float n = noise(q) * 0.6 + noise(q * 2.3 + 7.1) * 0.4;
                float wob = (noise(float2(y * 4 - t * 0.15, 3.7)) - 0.5) * 0.7 * y; // the trunk wanders
                float body = saturate(1 - abs(x + wob) * 1.15); body = body * body * (3 - 2 * body);
                float a = body * (0.35 + 0.9 * n) * saturate(y * 10) * pow(saturate(1 - y), 1.1);
                half3 warm = _BaseColor.rgb, grey = dot(_BaseColor.rgb, half3(0.33, 0.33, 0.33)) * half3(0.55, 0.6, 0.7);
                half3 c = lerp(warm, grey, saturate(y * 2.2)); // lit by the fire below, cold smoke above
                float end = _ExpFog.y * _Size.z;
                float k = pow(saturate((i.d - _ExpFog.x) / max(1, end - _ExpFog.x)), max(0.1, _ExpFogCurve));
                return half4(c * a * (1 - k), 1);
            }
            ENDHLSL
        }
    }
}
