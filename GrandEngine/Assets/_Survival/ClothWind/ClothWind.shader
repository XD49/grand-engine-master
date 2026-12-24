// CLOTH-WIND-1 (Lead 12-24): a torn cloth tied along its whole top edge, moved by the game's own wind in the vertex shader. No physics.
// Vertex colour (Art's ART-CLOTH-WIND-1): R = how free the point is (0 at the tie, 1 at the hem: its depth / _DropM), G = its strip's
// phase number (0.5 above the tears). The cloth keeps its length: each point hangs at the end of a chain of _LINKS short links from the
// tie, and every link leans downwind by the wind's angle plus a wave that runs down the cloth. All numbers come from ClothWind.cs.
Shader "GE/Survival/ClothWind"
{
    Properties
    {
        [MainColor] _Tint ("Tint", Color) = (1,1,1,1)
        [MainTexture] [NoScaleOffset] _Colour ("Colour (alpha: the holes)", 2D) = "white" {}
        _Cut ("Alpha clip", Range(0,1)) = 0.5
        _Through ("Light through the cloth", Range(0,1)) = 0.35
        _DropM ("Depth at red 1, m", Float) = 6.394
        [HideInInspector] _Down ("downwind xz, lean rad, -", Vector) = (1,0,0,0)
        [HideInInspector] _Wave ("wave rad, waves per m, phase rad, across rad per m", Vector) = (0,1,0,0)
        [HideInInspector] _Snap ("snap rad, waves per m, phase rad, strips apart rad", Vector) = (0,2,0,0)
        [HideInInspector] _Twist ("sideways sway rad, phase rad", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" }
        Cull Back
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint; float4 _Down, _Wave, _Snap, _Twist; float _Cut, _Through, _DropM;
        CBUFFER_END
        TEXTURE2D(_Colour); SAMPLER(sampler_Colour);
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 c : COLOR; };
        #define _LINKS 8
        // from the tie to a point s metres down the cloth; across = metres along the tie, strip = its phase number; t = the cloth's run there
        float3 Hang (float s, float across, float strip, out float3 t)
        {
            float3 down = float3(_Down.x, 0, _Down.y), side = float3(-down.z, 0, down.x), p = 0; float ds = s / _LINKS; t = float3(0, -1, 0);
            for (int i = 0; i < _LINKS; i++)
            {
                float m = (i + 0.5) * ds, k = saturate(m / _DropM), grow = k * (2 - k); // still at the tie, free at the hem
                float a = _Down.z * saturate(m * 1.5) + grow * (_Wave.x * sin(_Wave.y * m - _Wave.z + _Wave.w * across + strip * 1.7) + _Snap.x * sin(_Snap.y * m - _Snap.z + strip * _Snap.w + across * 0.9));
                float b = grow * _Twist.x * sin(_Wave.y * 0.6 * m - _Twist.y + strip * _Snap.w);
                t = (down * sin(a) - float3(0, 1, 0) * cos(a)) * cos(b) + side * sin(b); p += t * ds;
            }
            return p;
        }
        void Move (A v, out float3 ws, out float3 n)
        {
            float3 o = TransformObjectToWorld(float3(0, 0, 0)), rest = TransformObjectToWorld(v.p.xyz), n0 = TransformObjectToWorldNormal(v.n);
            float3 e = normalize(TransformObjectToWorldDir(float3(1, 0, 0))); // along the tie, the same way for both layers
            float s = v.c.r * _DropM, across = dot(rest - o, e), strip = (v.c.g - 0.5) * 6.2832; float3 t, t2;
            float3 h = Hang(s, across, strip, t), h2 = Hang(s, across + 0.15, strip, t2), ex = normalize(e + (h2 - h) / 0.15);
            n = normalize(cross(t, ex)); if (dot(cross(float3(0, -1, 0), e), n0) < 0) n = -n; // each layer keeps its own side
            ws = float3(rest.x, rest.y + s, rest.z) + h + n * 0.003;
        }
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
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float2 uv : TEXCOORD2; float fog : TEXCOORD3; };
            V vert (A a) { V o; Move(a, o.ws, o.n); o.cs = TransformWorldToHClip(o.ws); o.uv = a.uv; o.fog = ComputeFogFactor(o.cs.z); return o; }
            half4 frag (V i) : SV_Target
            {
                half4 k = SAMPLE_TEXTURE2D(_Colour, sampler_Colour, i.uv) * _Tint; clip(k.a - _Cut);
                InputData d = (InputData)0; d.positionWS = i.ws; d.positionCS = i.cs; d.normalWS = normalize(i.n); d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                d.shadowCoord = TransformWorldToShadowCoord(i.ws); d.fogCoord = InitializeInputDataFog(float4(i.ws, 1), i.fog); d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs); d.bakedGI = SampleSH(d.normalWS); d.shadowMask = half4(1, 1, 1, 1);
                SurfaceData s = (SurfaceData)0; s.albedo = k.rgb; s.smoothness = 0.05; s.normalTS = half3(0, 0, 1); s.occlusion = 1; s.alpha = 1;
                half4 c = UniversalFragmentPBR(d, s); Light l = GetMainLight(d.shadowCoord);
                c.rgb += k.rgb * l.color * l.shadowAttenuation * saturate(-dot(d.normalWS, l.direction)) * _Through;
                c.rgb = MixFog(c.rgb, d.fogCoord); return half4(c.rgb, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert (A a)
            {
                V o; float3 ws, n; Move(a, ws, n); o.uv = a.uv;
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 ld = normalize(_LightPosition - ws);
            #else
                float3 ld = _LightDirection;
            #endif
                o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(ws, n, ld))); return o;
            }
            half4 frag (V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Colour, sampler_Colour, i.uv).a - _Cut); return 0; }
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
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert (A a) { V o; float3 ws, n; Move(a, ws, n); o.cs = TransformWorldToHClip(ws); o.uv = a.uv; return o; }
            half4 frag (V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Colour, sampler_Colour, i.uv).a - _Cut); return i.cs.z; }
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
            struct V { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert (A a) { V o; float3 ws; Move(a, ws, o.n); o.cs = TransformWorldToHClip(ws); o.uv = a.uv; return o; }
            half4 frag (V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_Colour, sampler_Colour, i.uv).a - _Cut); return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
