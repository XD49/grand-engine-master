// WX-2 (Coder 3): a fire's glow that ignores the fog, so you find home in a blizzard. A quad turned to the camera, drawn premultiplied:
// rgb = colour x halo x _Alpha is added, and _Cover x halo x _Alpha of what is behind is taken away first. _Cover 0 = pure additive
// (right at night: dark air), _Cover > 0 tints white air warm (additive orange on white air is nearly invisible). No fog is applied.
// _Size = (size m, min screen share, pull toward the camera m, -): a far glow never shrinks below that share of the screen's height. FireGlow.cs sets them.
Shader "GrandEngine/FireGlow"
{
    Properties { _BaseColor ("Color", Color) = (1, 0.5, 0.15, 1) _Size ("Size m, min screen share, pull m", Vector) = (2, 0.01, 1, 0) _Alpha ("Alpha", Float) = 1 _Cover ("Cover", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float4 _Size; float _Alpha; float _Cover; CBUFFER_END
            struct a2v { float4 pos : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f v (a2v i)
            {
                v2f o; float3 c = TransformWorldToView(TransformObjectToWorld(float3(0, 0, 0)));
                float d = length(c), size = max(_Size.x, d * _Size.y * 2 / max(0.01, abs(UNITY_MATRIX_P._m11)));
                c -= c / max(0.001, d) * min(_Size.z, d * 0.5); // pulled toward the camera so the stove's own front does not cut it
                c.xy += i.pos.xy * size; o.pos = TransformWViewToHClip(c); o.uv = i.pos.xy * 2; return o;
            }
            half4 f (v2f i) : SV_Target
            {
                float r = length(i.uv); float a = (exp(-r * r * 7) + 0.3 * exp(-r * r * 1.5)) * saturate(1.15 - 1.15 * r) * _Alpha;
                return half4(_BaseColor.rgb * a, saturate(a * _Cover));
            }
            ENDHLSL
        }
    }
}
