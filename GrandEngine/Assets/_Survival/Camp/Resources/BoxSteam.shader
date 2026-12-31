// BOX-LOOT-1: the steam over a buried box (Camp/BoxParts). White-grey air lit by the scene: _Air = the lit snow's colour (BoxParts gives it each
// frame, from the same rule as a falling flake), plus every lamp or fire near it. It pales like the land beside it: the day veil by its own depth
// and height (DayFog's globals), then Unity's fog. _Leave: the share of it the fog leaves at the eye, none from _LeaveM on (the night fog would
// swallow it whole inside 40 m; 0 by day). Alpha-blended, not written to depth.
Shader "GE/BoxSteam"
{
    Properties
    {
        _MainTex ("Puff (alpha)", 2D) = "white" {}
        _Air ("The lit snow's colour", Color) = (0.8, 0.82, 0.85, 1)
        _Gain ("Lamps and fires: gain", Float) = 0.6
        _Leave ("Share the fog leaves", Float) = 0
        _LeaveM ("... none from this far, m", Float) = 110
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "BoxSteam"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; half4 _Air; float _Gain, _Leave, _LeaveM;
            CBUFFER_END
            float4 _GE_VeilD, _GE_VeilV, _GE_VeilM, _GE_VeilC, _GE_VeilLow; // _GE_VeilLow: x the low fog's floor, y m to thin out, z 1 = on, w the share kept high up

            struct A { float4 pos : POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; };
            V vert(A a) { V o; o.ws = TransformObjectToWorld(a.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.col = a.col; o.uv = a.uv; return o; }

            half3 Lamps(float3 pos, float4 cs)
            {
                InputData inputData = (InputData)0; inputData.positionWS = pos; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(cs); half3 sum = 0;
            #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, pos); sum += l.color * l.distanceAttenuation;
                LIGHT_LOOP_END
            #endif
                return sum;
            }
            float VeilH(float d, float xa, float xb, float va, float vb, float ma, float mb)
            {
                float h = max(0.01, xb - xa), t = saturate((d - xa) / h), t2 = t * t, t3 = t2 * t;
                return (2 * t3 - 3 * t2 + 1) * va + (t3 - 2 * t2 + t) * h * ma + (-2 * t3 + 3 * t2) * vb + (t3 - t2) * h * mb;
            }
            float VeilShare(float d)
            {
                float4 D = _GE_VeilD, V = _GE_VeilV, M = _GE_VeilM;
                if (d <= V.z) return 0.0;
                if (d <= D.x) return V.x * (d - V.z) / max(0.01, D.x - V.z);
                if (d <= D.y) return VeilH(d, D.x, D.y, V.x, 0.5, M.x, M.y);
                if (d <= D.z) return VeilH(d, D.y, D.z, 0.5, 0.9, M.y, M.z);
                if (d <= D.w) return VeilH(d, D.z, D.w, 0.9, V.y, M.z, 0.0);
                return V.y;
            }
            half4 frag(V i) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a * i.col.a;
                half3 c = i.col.rgb * (_Air.rgb + Lamps(i.ws, i.cs) * _Gain);
                float d = -mul(UNITY_MATRIX_V, float4(i.ws, 1.0)).z;
                if (_GE_VeilC.a > 0.0)
                {
                    float v = min(VeilShare(d), _GE_VeilV.y);
                    if (_GE_VeilLow.z > 0.0) { float k = saturate(1 - (i.ws.y - _GE_VeilLow.x) / max(1, _GE_VeilLow.y)); v *= lerp(_GE_VeilLow.w, 1, k * k * (3 - 2 * k)); }
                    c = lerp(c, _GE_VeilC.rgb, saturate(v * _GE_VeilC.a));
                }
                float left = 1;
            #if defined(FOG_LINEAR)
                left = saturate(d * unity_FogParams.z + unity_FogParams.w);
            #elif defined(FOG_EXP2)
                float fx = unity_FogParams.x * d; left = exp2(-fx * fx);
            #elif defined(FOG_EXP)
                left = exp2(-unity_FogParams.y * d);
            #endif
                left = max(left, _Leave * saturate(1 - d / max(1, _LeaveM)));
                return half4(lerp(unity_FogColor.rgb, c, left), a);
            }
            ENDHLSL
        }
    }
}
