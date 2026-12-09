// EXP-6: a tall thin column of lit smoke and snow over a fed brazier. A quad standing on the object's origin, turned to the camera about
// the up axis, drawn additive. _Size = (height m, width m, fog reach (the bench's fog end x this), drift speed). Never thinner on screen
// than _Min (share of the screen's height), so a far column stays a line you can see. _ExpFog, _ExpFogCurve, _ExpT are set by ExploreBench.
Shader "GrandEngine/ExploreColumn"
{
    Properties { _BaseColor ("Color", Color) = (1, 0.6, 0.3, 1) _Size ("Height m, width m, fog reach, drift", Vector) = (40, 2, 6, 1) _Min ("Min screen share", Float) = 0.004 }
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
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float4 _Size; float _Min; CBUFFER_END
            float4 _ExpFog; float _ExpFogCurve; float _ExpT;
            struct a2v { float4 pos : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float d : TEXCOORD1; float3 w : TEXCOORD2; };
            v2f v (a2v i)
            {
                v2f o; float3 w = TransformObjectToWorld(float3(0, 0, 0)); float3 to = _WorldSpaceCameraPos - w; o.d = length(to.xz);
                float3 side = normalize(cross(float3(0, 1, 0), float3(to.x, 0, to.z) + 1e-4));
                float wd = max(_Size.y, o.d * _Min * 2 / max(0.01, abs(UNITY_MATRIX_P._m11)));
                float y = i.pos.y + 0.5; // 0 at the foot, 1 at the top
                float3 p = w + side * i.pos.x * wd * (1 + 1.6 * y) + float3(0, y * _Size.x, 0); // it widens as it rises
                o.pos = TransformWorldToHClip(p); o.uv = float2(i.pos.x * 2, y); o.w = p; return o;
            }
            half4 f (v2f i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y;
                float drift = sin(i.w.y * 0.35 - _ExpT * _Size.w * 1.7) * 0.25 + sin(i.w.y * 0.9 - _ExpT * _Size.w * 2.9) * 0.12; // it wavers as it climbs
                float a = exp(-(x + drift * y) * (x + drift * y) * 5) * saturate(1 - abs(x)) * saturate(y * 12) * pow(saturate(1 - y), 1.3);
                float end = _ExpFog.y * _Size.z;
                float k = pow(saturate((i.d - _ExpFog.x) / max(1, end - _ExpFog.x)), max(0.1, _ExpFogCurve));
                return half4(_BaseColor.rgb * a * (1 - k), 1);
            }
            ENDHLSL
        }
    }
}
