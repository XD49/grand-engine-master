// Wall v3: lit wall that dithers out where it stands between the camera and the Driver (4 m walls would hide you).
// Globals set each frame by WallFade.Set: _FadeFrom (camera), _FadeTo (Driver's chest), _FadeR (radius, 0 = off).
Shader "GrandEngine/WallFade"
{
    Properties
    {
        _BaseColor ("Color", Color) = (0.42, 0.43, 0.46, 1)
        _Gloss ("Gloss", Range(0, 1)) = 0.2
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        float4 _FadeFrom, _FadeTo; float _FadeR;
        // fraction of this pixel to remove: 1 on the camera-Driver line, 0 past _FadeR from it
        float FadeAmount(float3 p)
        {
            if (_FadeR <= 0) return 0;
            float3 ab = _FadeTo.xyz - _FadeFrom.xyz;
            float t = saturate(dot(p - _FadeFrom.xyz, ab) / max(dot(ab, ab), 1e-4));
            if (t > 0.97) return 0; // not past the Driver
            float d = distance(p, _FadeFrom.xyz + ab * t);
            return 1 - smoothstep(_FadeR * 0.55, _FadeR, d);
        }
        float Bayer4(float2 px)
        {
            uint2 q = uint2(px) % 4;
            const float m[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
            return (m[q.y * 4 + q.x] + 0.5) / 16.0;
        }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Gloss;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                clip(Bayer4(i.positionCS.xy) - FadeAmount(i.positionWS) * 0.85);
                float3 n = normalize(i.normalWS);
                Light L = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float atten = L.shadowAttenuation * L.distanceAttenuation;
                float nl = saturate(dot(n, L.direction));
                float3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                float3 h = normalize(L.direction + v);
                float spec = pow(saturate(dot(n, h)), 8.0 + _Gloss * 64.0) * _Gloss;
                float3 c = _BaseColor.rgb * (SampleSH(n) + L.color * nl * atten) + L.color * spec * atten;
                return half4(c, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ColorMask 0
            HLSLPROGRAM
            #pragma vertex sv
            #pragma fragment sf
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            float4 sv(A i) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(i.positionOS.xyz);
                float3 n = TransformObjectToWorldNormal(i.normalOS);
                float4 c = TransformWorldToHClip(ApplyShadowBias(p, n, _LightDirection));
            #if UNITY_REVERSED_Z
                c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
            #else
                c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
            #endif
                return c;
            }
            half4 sf() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex dv
            #pragma fragment df
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            V dv(A i) { V o; o.positionWS = TransformObjectToWorld(i.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS); return o; }
            half4 df(V i) : SV_Target { clip(Bayer4(i.positionCS.xy) - FadeAmount(i.positionWS) * 0.85); return 0; }
            ENDHLSL
        }
    }
}
