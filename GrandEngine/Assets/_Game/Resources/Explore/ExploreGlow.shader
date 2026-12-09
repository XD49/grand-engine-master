// EXP-4: a light that shows through the fog further than its shape. A quad turned to the camera at the object's origin, drawn additive.
// It is never smaller on screen than _Size.y (share of the screen's height), so a far light stays a point you can see; its own fog end is the
// bench's fog end x _Size.z (x (1 + _Size.w x _ExpThin) when the far fog thins). _Blink = (period s, phase 0..1, floor 0..1, sharpness); period 0 = steady.
// _ExpFog = (start, end, ..), _ExpFogCurve, _ExpT (the bench's clock), _ExpThin, set by ExploreBench.
Shader "GrandEngine/ExploreGlow"
{
    Properties { _BaseColor ("Color", Color) = (1, 0.6, 0.3, 1) _Size ("Size m, min screen share, fog reach, thin", Vector) = (2, 0.004, 4, 0) _Blink ("Blink", Vector) = (0, 0, 1, 1) }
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
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; float4 _Size; float4 _Blink; CBUFFER_END
            float4 _ExpFog; float _ExpFogCurve; float _ExpT; float _ExpThin;
            struct a2v { float4 pos : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float d : TEXCOORD1; float y : TEXCOORD2; };
            v2f v (a2v i)
            {
                v2f o; float3 w = TransformObjectToWorld(float3(0, 0, 0)), c = TransformWorldToView(w); o.d = length(c); o.y = w.y;
                float size = max(_Size.x, o.d * _Size.y * 2 / max(0.01, abs(UNITY_MATRIX_P._m11)));
                c.xy += i.pos.xy * size; o.pos = TransformWViewToHClip(c); o.uv = i.pos.xy * 2; return o;
            }
            half4 f (v2f i) : SV_Target
            {
                float r = length(i.uv); float a = (exp(-r * r * 9) + 0.34 * exp(-r * r * 1.6)) * saturate(1.15 - 1.15 * r); // EXP-5: a wider, softer halo round the core
                float end = _ExpFog.y * _Size.z * (1 + _Size.w * _ExpThin); // EXP-5: the same reach for a low light as for a high one (ExploreWorld.LightSeen is this rule)
                float k = pow(saturate((i.d - _ExpFog.x) / max(1, end - _ExpFog.x)), max(0.1, _ExpFogCurve));
                float b = _Blink.x > 0 ? lerp(_Blink.z, 1, pow(0.5 + 0.5 * sin(6.2832 * (_ExpT / _Blink.x + _Blink.y)), max(0.1, _Blink.w))) : 1;
                return half4(_BaseColor.rgb * a * b * (1 - k), 1);
            }
            ENDHLSL
        }
    }
}
