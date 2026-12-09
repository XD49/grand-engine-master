// RAID-5: a first steel skin for the four-legged raider (URP). The model has flat colours and mostly no UVs, so the 128 px texture is
// laid on from three sides in each part's OWN space (it does not stretch and does not swim when a leg moves). Faces that look up get
// frost. _Raider4Skin (set by Raider4Skin.cs from the raider4_skin_* knobs) = (frost amount, repeats per metre, brightness, frost normal y).
Shader "GrandEngine/Raider4Skin"
{
    // FEEL-1 tweak: _Joint 1 = a hinge: its texture is pulled toward dark grey steel (_Raider4Joint = grey share, darkness), a little rust stays.
    // _Raider4Spec = (strength, tightness) of a faint cold highlight from the sun, so plates do not read as painted card.
    Properties { _MainTex ("Steel 128", 2D) = "grey" {} _Frost ("Frost 128", 2D) = "white" {} _Joint ("Hinge", Float) = 0 }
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_Frost); SAMPLER(sampler_Frost);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; float4 _Frost_ST; float _Joint; CBUFFER_END
            float4 _Raider4Skin; float4 _Raider4Joint; float4 _Raider4Spec; float4 _Raider4Rim; // FUN-1e: (min lit share, cold rim strength, rim tightness)
            struct a2v { float4 pos : POSITION; float3 n : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD2; float3 on : TEXCOORD3; float fog : TEXCOORD4; };
            v2f v (a2v i)
            {
                v2f o; o.w = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n);
                o.o = i.pos.xyz * _Raider4Skin.y; o.on = i.n; o.fog = ComputeFogFactor(o.pos.z); return o;
            }
            half3 Tri (TEXTURE2D_PARAM(t, s), float3 p, float3 k) { return SAMPLE_TEXTURE2D(t, s, p.zy).rgb * k.x + SAMPLE_TEXTURE2D(t, s, p.xz).rgb * k.y + SAMPLE_TEXTURE2D(t, s, p.xy).rgb * k.z; }
            half4 f (v2f i) : SV_Target
            {
                float3 n = normalize(i.n), k = pow(abs(normalize(i.on)), 4); k /= k.x + k.y + k.z;
                half3 base = Tri(TEXTURE2D_ARGS(_MainTex, sampler_MainTex), i.o, k) * _Raider4Skin.z;
                base = lerp(base, dot(base, half3(0.3, 0.59, 0.11)) * half3(0.92, 0.96, 1.06) * _Raider4Joint.y, _Joint * _Raider4Joint.x);
                half3 frost = Tri(TEXTURE2D_ARGS(_Frost, sampler_Frost), i.o, k);
                base = lerp(base, frost, _Raider4Skin.x * smoothstep(_Raider4Skin.w, _Raider4Skin.w + 0.2, n.y) * saturate(frost.g * 2));
                Light ml = GetMainLight(TransformWorldToShadowCoord(i.w));
                half3 c = base * (SampleSH(n) + ml.color * ml.shadowAttenuation * saturate(dot(n, ml.direction)));
                c += ml.color * ml.shadowAttenuation * half3(0.75, 0.87, 1) * _Raider4Spec.x * pow(saturate(dot(n, normalize(ml.direction + normalize(_WorldSpaceCameraPos - i.w)))), _Raider4Spec.y);
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pos);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light l = GetAdditionalLight(lightIndex, i.w); c += base * l.color * l.distanceAttenuation * saturate(dot(n, l.direction));
                LIGHT_LOOP_END
                // FUN-1e: readable in the dark: never darker than a share of its own steel, plus a faint cold rim on the edges facing away
                c = max(c, base * _Raider4Rim.x);
                c += half3(0.6, 0.72, 0.9) * _Raider4Rim.y * pow(1 - saturate(dot(n, normalize(_WorldSpaceCameraPos - i.w))), max(1, _Raider4Rim.z));
                return half4(MixFog(c, i.fog), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
