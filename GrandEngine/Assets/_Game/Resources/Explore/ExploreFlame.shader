// EXP-7: a brazier's flame as crossed standing planes (the mesh: two or three unit quads, x -0.5..0.5, y 0..1, about the up axis).
// Additive, a teardrop that licks and flickers: its edge moves with _ExpT (set by ExploreBench). _Size = (height m, width m, flicker speed, phase).
Shader "GrandEngine/ExploreFlame"
{
    Properties { _BaseColor ("Color", Color) = (1, 0.55, 0.2, 1) _Size ("Height m, width m, speed, phase", Vector) = (1.6, 1, 1, 0) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float4 _Size; CBUFFER_END
            float _ExpT;
            struct a2v { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; };
            v2f v (a2v i)
            {
                v2f o; float t = _ExpT * _Size.z + _Size.w + i.uv.y * 3.1;
                float y = i.pos.y, sway = (sin(t * 7.3 + y * 5) * 0.06 + sin(t * 12.7 + y * 9) * 0.035) * y; // the tip sways more than the foot
                float h = _Size.x * (1 + 0.12 * sin(t * 9.1) + 0.07 * sin(t * 15.3));
                float3 p = float3((i.pos.x + sway) * _Size.y, y * h, (i.pos.z + sway * 0.7) * _Size.y);
                o.pos = TransformObjectToHClip(p); o.uv = float3(i.uv.x * 2 - 1, y, i.uv.y); return o;
            }
            half4 f (v2f i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, t = _ExpT * _Size.z + _Size.w + i.uv.z * 3.1;
                float lick = sin(y * 14 - t * 11) * 0.08 + sin(y * 23 - t * 17 + x * 3) * 0.05; // the edge licks upward
                float hw = (0.55 + lick) * pow(saturate(1 - y), 0.6) * saturate(y * 6 + 0.35); // a teardrop: wide low, a point at the top
                float a = saturate(1 - abs(x) / max(0.02, hw)); a = a * a * (3 - 2 * a);
                float core = saturate(1 - abs(x) / max(0.02, hw * 0.45)) * saturate(1 - y * 1.6);
                half3 c = _BaseColor.rgb * a * (0.55 + 0.45 * saturate(1 - y)) + half3(1, 0.85, 0.5) * core * 0.6 * _BaseColor.a;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
