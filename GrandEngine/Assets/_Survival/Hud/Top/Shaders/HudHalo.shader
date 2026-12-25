// UI-TOP-BUILD-1, section 3 (24 Dec, his pick: 8 px, no shade): the wanted line and the rays. One layer of light, it never darkens
Shader "GE/HUD/Halo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Not used", 2D) = "white" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "grey" {}
        [NoScaleOffset] _Rays ("Rays by angle", 2D) = "black" {}
        _Behind ("The world behind", Float) = 0.65
        _Level ("Level", Range(0, 1)) = 0.35
        _Lock ("Locked on", Range(0, 1)) = 0
        _Bright ("A white sky 1, night 0", Range(0, 1)) = 1
        _Line ("Line: from the middle, half its width, least and most degrees", Vector) = (83, 4, 12, 130)
        _Box ("This picture: left and top from the ring's middle, width, height", Vector) = (-450, -60, 900, 560)
        _NoiseBox ("The noise, the same way", Vector) = (-120, -60, 240, 180)
        _K ("Pixels of the screen for one of 1080", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "HudMix.hlsl"
            sampler2D _Noise, _Rays;
            float _Behind, _Level, _Lock, _Bright, _K;
            float4 _Line, _Box, _NoiseBox;
            struct V { float4 at : SV_POSITION; float2 p : TEXCOORD0; float all : TEXCOORD1; };
            V vert(appdata_full i)
            {
                V o;
                o.at = UnityObjectToClipPos(i.vertex);
                o.p = float2(_Box.x + i.texcoord.x * _Box.z, _Box.y + (1 - i.texcoord.y) * _Box.w);
                o.all = i.color.a;
                return o;
            }
            float4 frag(V i) : SV_Target
            {
                float2 p = i.p;
                float r = length(p), edge = _Line.x + _Line.y;
                // 0 straight down, 180 straight up
                float an = abs(degrees(atan2(p.x, p.y)));
                float end = lerp(_Line.z, _Line.w, _Level);
                float on = saturate((end - an) * _K / 2.5);
                float d = max(abs(r - _Line.x) - _Line.y, 0);
                float2 q = (p - _NoiseBox.xy) / _NoiseBox.zw;
                float n = all(q > 0) && all(q < 1) ? tex2Dlod(_Noise, float4(q.x, 1 - q.y, 0, 0)).r : 0.5;
                float l = saturate((_Line.y - abs(r - _Line.x)) * _K + 0.5) * on * (0.90 + 0.16 * n);

                float ray = tex2Dlod(_Rays, float4((atan2(p.y, p.x) + UNITY_PI) / UNITY_TWO_PI, 0.5, 0, 0)).r;
                float locked = max(l, 0.42 * exp(-d / 5) * on)
                    + 0.40 * exp(-max(r - 60, 0) / (4 + 5 * _Level))
                    + saturate((r - edge) / 3) * exp(-max(r - _Line.x, 0) / (6 + 125 * _Level * ray * ray)) * 0.50 * sqrt(_Level);
                if (r > edge) locked *= saturate((450 - abs(p.x)) / 260) * saturate((500 - p.y) / 200);
                float hiding = l * lerp(0.68, 1, _Bright) + 0.16 * (1 - _Bright) * exp(-d / 4) * on;

                float a = saturate(lerp(hiding, locked, _Lock)) * i.all;
                return HudMix(float3(246, 250, 255) / 255 * a, a, _Behind);
            }
            ENDHLSL
        }
    }
}
