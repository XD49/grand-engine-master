// S0-SNOW-MERGE, the CLEAR weather (2026-12-11): Survival_One's clear sky. A zenith -> horizon gradient, the sun's disc and glow,
// and stars made from a hash of the view direction (no texture). OneRig drives every property each frame; the other weathers do
// not use it (they keep the solid washed-out air colour).
Shader "GE/Survival/ClearSky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.05, 0.22, 0.58, 1)
        _Horizon ("Horizon", Color) = (0.5, 0.66, 0.86, 1)
        _Below ("Below the horizon", Color) = (0.5, 0.66, 0.86, 1)
        _SunDir ("Toward the sun (world)", Vector) = (0, 0.3, 1, 0)
        _SunColor ("Sun disc and glow", Color) = (1, 0.97, 0.92, 1)
        _SunDisc ("Sun disc, cos of its radius", Float) = 0.99985
        _Glow ("Glow around the sun", Range(0, 2)) = 0.5
        _Stars ("Stars", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Zenith, _Horizon, _Below, _SunColor; float4 _SunDir; float _SunDisc, _Glow, _Stars;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.dir = v.vertex.xyz; return o; }
            float Hash(float3 c) { return frac(sin(dot(c, float3(12.9898, 78.233, 37.719))) * 43758.5453); }
            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir); float h = d.y;
                float3 col = lerp(_Horizon.rgb, _Zenith.rgb, pow(saturate(h), 0.45));
                if (h < 0) col = lerp(_Horizon.rgb, _Below.rgb, saturate(-h * 8));
                float3 sd = normalize(_SunDir.xyz); float s = dot(d, sd);
                col += _SunColor.rgb * (_Glow * (pow(saturate(s), 60) * 0.35 + pow(saturate(s), 900)) + 6 * smoothstep(_SunDisc, _SunDisc + 0.00004, s));
                if (_Stars > 0.001 && h > 0.02)
                {
                    float3 p = d * 170; float3 c = floor(p); float r = Hash(c);
                    if (r > 0.982)
                    {
                        float3 at = float3(Hash(c + 1.7), Hash(c + 3.1), Hash(c + 5.3)) * 0.6 + 0.2;
                        float k = saturate(1 - length(frac(p) - at) * 7);
                        col += k * k * _Stars * (0.35 + 2.5 * (r - 0.982) / 0.018) * saturate(h * 6);
                    }
                }
                return half4(col, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
