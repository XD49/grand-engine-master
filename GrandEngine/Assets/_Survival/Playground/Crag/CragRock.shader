// CLIMB-ROCK-1: Art's crag has no texture layout: one rock picture is laid on from three sides, 4 m a repeat, tilted 9 degrees like its layers.
// The same numbers as Art's picture script (render_crag.py rock_mat): contrast, layer bands, snow dust where the face leans back.
Shader "GE/Survival/CragRock"
{
    Properties
    {
        [NoScaleOffset] _Rock ("Rock picture", 2D) = "gray" {}
        _TileM ("It repeats every, m", Float) = 4
        _Dark ("Dark end", Color) = (0.36, 0.363, 0.37, 1)
        _Light ("Light end", Color) = (0.905, 0.905, 0.91, 1)
        _Dust ("Snow dust", Color) = (0.81, 0.826, 0.848, 1)
        _DustK ("How much of it", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Dark; half4 _Light; half4 _Dust; float _TileM; half _DustK;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; };
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Rock); SAMPLER(sampler_Rock);
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float fog : TEXCOORD2; };
            V vert (A a)
            {
                V o;
                o.ws = TransformObjectToWorld(a.p.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(a.n);
                o.fog = ComputeFogFactor(o.cs.z);
                return o;
            }
            float hash (float3 p) { p = frac(p * 0.3183 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float noise (float3 x)
            {
                float3 i = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1,0,0)), f.x), lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x), lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y), f.z);
            }
            float fbm (float3 x) { return (noise(x) + 0.5 * noise(x * 2.03) + 0.25 * noise(x * 4.1)) / 1.75; }
            half4 frag (V i) : SV_Target
            {
                float3 n = normalize(i.n);
                // the layers climb to the right by 9 degrees
                float3 q = float3(0.9877 * i.ws.x + 0.1564 * i.ws.y, -0.1564 * i.ws.x + 0.9877 * i.ws.y, i.ws.z);
                float3 w = pow(abs(n), 6);
                w /= w.x + w.y + w.z;
                float3 uvw = q / _TileM;
                half v = dot(SAMPLE_TEXTURE2D(_Rock, sampler_Rock, uvw.zy).rgb, half3(0.2126, 0.7152, 0.0722)) * w.x
                       + dot(SAMPLE_TEXTURE2D(_Rock, sampler_Rock, uvw.xz).rgb, half3(0.2126, 0.7152, 0.0722)) * w.y
                       + dot(SAMPLE_TEXTURE2D(_Rock, sampler_Rock, uvw.xy).rgb, half3(0.2126, 0.7152, 0.0722)) * w.z;
                half3 dark = _Dark.rgb, light = _Light.rgb;
                half3 col = lerp(dark, light, saturate((v - 0.16) / 0.36));
                float band = fbm(float3(q.x * 0.1, q.y * 1.1, q.z * 0.1) * 2);
                col *= lerp(0.55, 1.33, saturate((band - 0.32) / 0.34));
                half dust = saturate((fbm(i.ws * 4) * 1.1 + n.y - 1.02) / 0.14) * _DustK;
                col = lerp(col, _Dust.rgb, dust);
                InputData d = (InputData)0;
                d.positionWS = i.ws;
                d.positionCS = i.cs;
                d.normalWS = n;
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                d.shadowCoord = TransformWorldToShadowCoord(i.ws);
                d.fogCoord = InitializeInputDataFog(float4(i.ws, 1), i.fog);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                d.bakedGI = SampleSH(n);
                d.shadowMask = half4(1, 1, 1, 1);
                SurfaceData s = (SurfaceData)0;
                s.albedo = col;
                s.smoothness = 0.08;
                s.normalTS = half3(0, 0, 1);
                s.occlusion = 1;
                s.alpha = 1;
                half4 c = UniversalFragmentPBR(d, s);
                return half4(MixFog(c.rgb, d.fogCoord), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
