// CAM-CLIP (Coder 2, director 12-17): what thin wood and trunks are drawn with while they stand between the camera and the
// player (FollowCamera swaps it in, then back). A plain lit surface like URP Lit's simple look (base colour and map, the sun with
// its shadow, the sky, the other lights: the flashlight; fog), faded by _Fade (0 = whole, 1 = gone). Two ways (set per material
// by FollowCamera): _Soft 1 (the default since the Lead's 12-17 note: a 4x4 dither read as a checker) = a smooth see-through
// fade in the transparent queue (no depth written); _Soft 0 = the old 4x4 screen dither, opaque. Shadows are cast whole.
Shader "GE/Survival/CamDither"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _BaseMap ("Map", 2D) = "white" {}
        _Smoothness ("Smoothness", Range(0, 1)) = 0.1
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 0)
        _Fade ("Share dithered away (set per renderer)", Range(0, 1)) = 0
        _Cutoff ("(URP Lit's shadow pass)", Float) = 0.5
        [Toggle] _Soft ("Smooth fade (else the dither)", Float) = 1
        [HideInInspector] _SrcBlend ("", Float) = 5
        [HideInInspector] _DstBlend ("", Float) = 10
        [HideInInspector] _ZWrite ("", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half _Smoothness; half4 _EmissionColor; half _Fade; half _Cutoff; half _Soft;
        CBUFFER_END
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        // a 4x4 ordered dither on the screen pixel: a share _Fade of the pixels go
        static const float DitherM[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        void DitherClip(float4 positionCS)
        {
            if (_Fade <= 0.001 || _Soft > 0.5) return;
            uint2 p = (uint2)positionCS.xy & 3;
            float t = (DitherM[p.y * 4 + p.x] + 0.5) / 16.0;
            clip(t - _Fade);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend] ZWrite [_ZWrite]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct A { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float2 uv : TEXCOORD2; float fog : TEXCOORD3; };
            V vert(A a)
            {
                V o; VertexPositionInputs p = GetVertexPositionInputs(a.positionOS.xyz);
                o.positionCS = p.positionCS; o.positionWS = p.positionWS; o.normalWS = TransformObjectToWorldNormal(a.normalOS);
                o.uv = TRANSFORM_TEX(a.uv, _BaseMap); o.fog = ComputeFogFactor(p.positionCS.z); return o;
            }
            half4 frag(V i) : SV_Target
            {
                DitherClip(i.positionCS);
                half3 baseCol = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                float3 n = normalize(i.normalWS); float3 v = normalize(_WorldSpaceCameraPos - i.positionWS);
                Light l = GetMainLight(TransformWorldToShadowCoord(i.positionWS), i.positionWS, half4(1, 1, 1, 1));
                half3 lit = l.color * saturate(dot(n, l.direction)) * l.shadowAttenuation + SampleSH(n);
                half3 spec = l.color * l.shadowAttenuation * pow(saturate(dot(n, normalize(l.direction + v))), lerp(8.0, 128.0, _Smoothness)) * _Smoothness * 0.25;
            #if defined(_ADDITIONAL_LIGHTS) || defined(_CLUSTER_LIGHT_LOOP)
                InputData inputData = (InputData)0; inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light a = GetAdditionalLight(lightIndex, i.positionWS, half4(1, 1, 1, 1));
                    lit += a.color * a.distanceAttenuation * a.shadowAttenuation * saturate(dot(n, a.direction));
                LIGHT_LOOP_END
            #endif
                half3 col = baseCol * lit + spec + _EmissionColor.rgb;
                return half4(MixFog(col, i.fog), _Soft > 0.5 ? saturate(1.0 - _Fade) : 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; };
            V vert(A a) { V o; o.positionCS = TransformObjectToHClip(a.positionOS.xyz); return o; }
            half frag(V i) : SV_Target { DitherClip(i.positionCS); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct A { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct V { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            V vert(A a) { V o; o.positionCS = TransformObjectToHClip(a.positionOS.xyz); o.normalWS = TransformObjectToWorldNormal(a.normalOS); return o; }
            half4 frag(V i) : SV_Target { DitherClip(i.positionCS); return half4(NormalizeNormalPerPixel(i.normalWS), 0.0); }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
    }
}
