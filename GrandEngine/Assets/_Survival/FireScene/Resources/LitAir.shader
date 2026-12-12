// LOOK-TEST pass 2: air things (snowflakes, smoke) lit ONLY by the scene's local lights (fire, torch, flashlight, lighthouse).
// No ambient, no moon: at night a flake is invisible until a lamp reaches it, and fades with that lamp's fall-off. Looking toward a
// light, the flakes in front of it flash brighter (forward scattering: snow throws light on mostly forward). Particles only.
//   _Mode 0: additive (flakes): colour = tint x the lights x gain x the dot's shape.
//   _Mode 1: alpha (smoke): the puff's own alpha, its colour = albedo x (the lights x gain + a faint lift so the column has an edge).
// Fog: exp2 transmittance (the look test's fog) fades far flakes into the air.
Shader "GE/Survival/LitAir"
{
    Properties
    {
        _MainTex ("Shape (alpha)", 2D) = "white" {}
        _Tint ("Tint", Color) = (0.92, 0.95, 1, 1)
        _Gain ("Gain", Float) = 1
        _Forward ("Forward scatter boost", Float) = 4
        _ForwardPow ("Forward scatter tightness", Float) = 6
        _Lift ("Faint lift (smoke only)", Float) = 0
        _Colour ("Share of the light's colour kept (flakes; 0 white .. 1 the light's colour)", Float) = 1
        _Mode ("Mode 0 flakes (additive, round dot) / 1 smoke (alpha, texture)", Float) = 0
        _SrcBlend ("Src", Float) = 1
        _DstBlend ("Dst", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "LitAir"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _LIGHT_LAYERS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; half4 _Tint; float _Gain, _Forward, _ForwardPow, _Lift, _Mode, _SrcBlend, _DstBlend, _Colour;
            CBUFFER_END

            struct A { float4 pos : POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; half4 col : COLOR; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; };

            V vert(A a)
            {
                V o; o.ws = TransformObjectToWorld(a.pos.xyz); o.cs = TransformWorldToHClip(o.ws); o.col = a.col; o.uv = a.uv; return o;
            }

            half3 Lights(float3 pos, float4 cs)
            {
                InputData inputData = (InputData)0; inputData.positionWS = pos; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(cs);
                float3 toEye = normalize(GetCameraPositionWS() - pos); half3 sum = 0;
            #if defined(_ADDITIONAL_LIGHTS)
                uint meshLayer = GetMeshRenderingLayer();
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, pos);
                #if defined(_LIGHT_LAYERS)
                    if (IsMatchingLightLayer(l.layerMask, meshLayer))
                #endif
                    {
                        half fwd = pow(saturate(dot(l.direction, -toEye)), _ForwardPow);
                        sum += l.color * l.distanceAttenuation * (1 + _Forward * fwd);
                    }
                LIGHT_LOOP_END
            #endif
                return sum;
            }

            half4 frag(V i) : SV_Target
            {
                float d = distance(GetCameraPositionWS(), i.ws); float fx = unity_FogParams.x * d; float fogT = exp2(-fx * fx);
                half3 lit = Lights(i.ws, i.cs) * _Gain;
                if (_Mode < 0.5)
                {
                    float2 c = i.uv * 2 - 1; half shape = saturate(1 - dot(c, c)); shape *= shape;
                    // snow is white: it takes the light's brightness, and only a share of its colour (pale warm white by a fire)
                    half y = dot(lit, half3(0.2126, 0.7152, 0.0722)); lit = lerp(y.xxx, lit, _Colour);
                    return half4(_Tint.rgb * lit * shape * i.col.a * fogT, 0);
                }
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a * i.col.a;
                return half4(_Tint.rgb * (lit + _Lift), a * lerp(0.35, 1, fogT));
            }
            ENDHLSL
        }
    }
}
