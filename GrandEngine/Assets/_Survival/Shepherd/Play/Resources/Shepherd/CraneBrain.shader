// The brain in the glass canister on the Shepherd's head (Art 2's recipe, PH_ShepherdCrane_s0_v15_play_NOTE.md). One shader, three kinds of material:
//   _Kind 0 the brain: unlit, its picture times the light painted in the vertex colour; dead it is an ordinary lit thing with its normal map
//   _Kind 1 the far wall and the puck: unlit, the cold light itself
//   _Kind 2 the glass: see-through, frost and dirt where the picture says so, a rim, and a shine of the sun and of every lamp near it
// The glass is drawn with the solid things, last of them (queue 2460), writes no depth and lies right before the brain: so the day's fog, which works by depth, covers it as it covers the brain.
// _Alive 1 alive, 0 dead. _Hit 1 as a round goes in, falling to 0: half as bright again and deep blue, never near white.
Shader "GE/Survival/CraneBrain"
{
    Properties
    {
        [NoScaleOffset] _BaseMap ("Picture", 2D) = "white" {} [NoScaleOffset] _BumpMap ("Normals, seen when dead", 2D) = "bump" {}
        _Kind ("0 brain, 1 light, 2 glass", Float) = 0 _Strength ("Light: how strong", Float) = 1 _Alive ("Alive", Range(0,1)) = 1 _Hit ("A round went in", Range(0,1)) = 0 _Power ("How bright it shines, 1 = Art's", Float) = 1
        [HideInInspector] _Src ("", Float) = 1 [HideInInspector] _Dst ("", Float) = 0 [HideInInspector] _ZW ("", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Kind, _Strength, _Alive, _Hit, _Power, _Src, _Dst, _ZW;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 c : COLOR; };
        struct D { float4 pc : SV_POSITION; float3 n : TEXCOORD0; };
        D depthVert (A a) { D o; o.pc = TransformObjectToHClip(a.p.xyz); o.n = TransformObjectToWorldNormal(a.n); return o; }
        ENDHLSL
        Pass
        {
            Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
            Blend [_Src] [_Dst] ZWrite [_ZW] Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            struct V { float4 pc : SV_POSITION; float3 pw : TEXCOORD0; float3 n : TEXCOORD1; float2 uv : TEXCOORD2; half3 c : TEXCOORD3; };
            V vert (A a) { V o; o.pw = TransformObjectToWorld(a.p.xyz); o.pc = TransformWorldToHClip(o.pw); o.n = TransformObjectToWorldNormal(a.n); o.uv = a.uv; o.c = a.c.rgb; return o; }
            // what shines on it: soft light, and the glint a smooth skin throws back
            void Lit (V i, float3 n, float3 view, out half3 soft, out half3 glint)
            {
                soft = SampleSH(n); glint = 0; half4 sc = half4(1, 1, 1, 1); Light l = GetMainLight();
                half3 c = l.color * l.distanceAttenuation; soft += c * saturate(dot(n, l.direction)); glint += c * pow(saturate(dot(n, normalize(l.direction + view))), 120.0);
            #if defined(_ADDITIONAL_LIGHTS) || defined(_CLUSTER_LIGHT_LOOP)
                InputData inputData = (InputData)0; inputData.positionWS = i.pw; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pc); uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light a = GetAdditionalLight(lightIndex, i.pw, sc); half3 ac = a.color * a.distanceAttenuation; soft += ac * saturate(dot(n, a.direction)); glint += ac * pow(saturate(dot(n, normalize(a.direction + view))), 120.0);
                LIGHT_LOOP_END
            #endif
            }
            half4 frag (V i) : SV_Target
            {
                float3 n = normalize(i.n), view = normalize(_WorldSpaceCameraPos - i.pw); half power = _Alive * (1.0 + 0.5 * _Hit); half3 cold = lerp(half3(0.10, 0.55, 0.95), half3(0.03, 0.22, 1.0), _Hit), soft, glint;
                if (_Kind > 1.5)
                {
                    half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); half rim = pow(1.0 - saturate(dot(n, view)), 3.0), dead = 1.0 - _Alive; Lit(i, n, view, soft, glint);
                    half a = saturate(max(t.a, 0.38 * rim) + lerp(0.04, 0.16, dead)); half3 clean = lerp(half3(0.10, 0.22, 0.30), half3(0.03, 0.045, 0.055), dead), col = lerp(clean, t.rgb, saturate(t.a * 2.0)) * soft + glint * 2.0;
                    col += cold * (0.6 * t.a * power); return half4(col, saturate(a + dot(glint, half3(0.4, 0.4, 0.4)))); // the frost carries a little of the light behind it
                }
                if (_Kind > 0.5) return half4(lerp(half3(0.02, 0.03, 0.04) * 0.5, i.c * cold * _Strength * _Power * (1.0 + 0.5 * _Hit), _Alive), 1);
                half3 pic = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb, own = pic * i.c * power * _Power; own = lerp(own, own * half3(0.25, 0.6, 1.5), _Hit);
                if (_Alive > 0.99) return half4(own, 1);
                float3 x = ddx(i.pw), y = ddy(i.pw); float2 u = ddx(i.uv), w = ddy(i.uv); float3 p = cross(y, n), q = cross(n, x), tt = p * u.x + q * w.x, bb = p * u.y + q * w.y; float k = rsqrt(max(1e-12, max(dot(tt, tt), dot(bb, bb))));
                half3 b = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv).rgb * 2.0 - 1.0; Lit(i, normalize(tt * k * b.x + bb * k * b.y + n * b.z), view, soft, glint); return half4(lerp(pic * soft, own, _Alive), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex depthVert
            #pragma fragment frag
            half4 frag (D i) : SV_Target { return i.pc.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } ZWrite On
            HLSLPROGRAM
            #pragma vertex depthVert
            #pragma fragment frag
            half4 frag (D i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
