// Lever box v02: the red zone on the rev dial (Art, 2026-12-02). For the Dial_Red node of PH_LeverBox_s0_v02 (a FULL arc, UV u 0..1 left to
// right, the same u as Dial_Ring). It draws only u in [_RedStart, _RedEnd] and cuts the rest (alpha clip), so the zone moves with the engine,
// not with the mesh. NOT in Assets: the Coder places it (e.g. Assets/_Game/Art/Props/LeverBox/) and sets the two floats each frame.
// The two floats are in DIAL units (0 = left end, 1 = right end of the arc). HudBurn draws the dial as Heat / e.RedEnd, so today:
//   _RedStart = e.RedStart / e.RedEnd,  _RedEnd = 1.
// Optional: _Pulse 0..1 (e.g. e.Closeness while InRed) makes the band glow and throb; leave it 0 and the band is plain painted red.
Shader "GrandEngine/LB_DialBand"
{
    Properties
    {
        _Color ("Red", Color) = (0.816, 0.251, 0.188, 1)
        _RedStart ("Red start (dial u)", Range(0, 1)) = 0.78
        _RedEnd ("Red end (dial u)", Range(0, 1)) = 1
        _Edge ("Soft edge (dial u)", Range(0, 0.05)) = 0.004
        _Pulse ("Over-rev glow 0..1", Range(0, 1)) = 0
        _PulseColor ("Glow colour (HDR)", Color) = (2.4, 0.55, 0.3, 1)
        _PulseHz ("Throb speed (Hz)", Float) = 3
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _RedStart, _RedEnd, _Edge, _Pulse; float4 _PulseColor; float _PulseHz;
        CBUFFER_END
        // 1 inside [start, end], 0 outside; the start edge is soft by _Edge so it does not shimmer when it moves
        float Band(float u) { return saturate((u - _RedStart) / max(_Edge, 1e-4) + 1) * step(u, _RedEnd + 1e-4); }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct A { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; };
            V vert(A i) { V o; o.positionCS = TransformObjectToHClip(i.positionOS.xyz); o.uv = i.uv; o.normalWS = TransformObjectToWorldNormal(i.normalOS); return o; }
            half4 frag(V i) : SV_Target
            {
                float b = Band(i.uv.x);
                clip(b - 0.5);
                float3 n = normalize(i.normalWS);
                Light L = GetMainLight();
                float3 c = _Color.rgb * (SampleSH(n) + L.color * saturate(dot(n, L.direction)));
                float throb = 0.6 + 0.4 * sin(_Time.y * 6.2831853 * _PulseHz);
                c += _PulseColor.rgb * _Pulse * throb;                       // emissive, never dims the paint
                return half4(c, 1);
            }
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
            struct A { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            V dv(A i) { V o; o.positionCS = TransformObjectToHClip(i.positionOS.xyz); o.uv = i.uv; return o; }
            half4 df(V i) : SV_Target { clip(Band(i.uv.x) - 0.5); return 0; }
            ENDHLSL
        }
    }
}
