// UI-TOP-BUILD-1, section 3: the wanted line, what lies behind it, and the rays
Shader "GE/HUD/Halo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Not used", 2D) = "white" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "grey" {}
        [NoScaleOffset] _Rays ("Rays by angle", 2D) = "black" {}
        [NoScaleOffset] _Steel ("Steel of the gutter", 2D) = "grey" {}
        _Behind ("The world behind", Float) = 0.65
        _Level ("Level", Range(0, 1)) = 0.35
        _Lock ("Locked on", Range(0, 1)) = 0
        _Gutter ("Gutter instead of shade", Float) = 0
        _Shade ("Shade", Range(0, 1)) = 0.72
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
            sampler2D _Noise, _Rays, _Steel;
            float _Behind, _Level, _Lock, _Gutter, _Shade, _K;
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
            // one layer over what is there: the colour times its alpha, and how much of the world comes through
            void Over(inout float3 c, inout float through, float3 colour, float a)
            {
                a = saturate(a);
                c = c * (1 - a) + colour * a;
                through *= 1 - a;
            }
            float4 frag(V i) : SV_Target
            {
                float2 p = i.p;
                float r = length(p);
                // 0 straight down, 180 straight up
                float an = abs(degrees(atan2(p.x, p.y)));
                float end = lerp(_Line.z, _Line.w, _Level);
                float on = saturate((end - an) * _K / 2.5);
                float d = max(abs(r - _Line.x) - _Line.y, 0);
                float past = max(an - end, 0) * 0.0174533 * _Line.x;
                float2 q = (p - _NoiseBox.xy) / _NoiseBox.zw;
                float2 n = all(q > 0) && all(q < 1) ? tex2Dlod(_Noise, float4(q.x, 1 - q.y, 0, 0)).rg : 0.5;
                float3 light = float3(246, 250, 255) / 255;
                float edge = _Line.x + _Line.y;
                float3 c = 0;
                float through = 1;

                float near = 0.40 * exp(-max(r - 60, 0) / (4 + 5 * _Level));
                float ray = tex2Dlod(_Rays, float4((atan2(p.y, p.x) + UNITY_PI) / UNITY_TWO_PI, 0.5, 0, 0)).r;
                float far = near + saturate((r - edge) / 3) * exp(-max(r - _Line.x, 0) / (6 + 125 * _Level * ray * ray)) * 0.50 * sqrt(_Level);
                Over(c, through, light, _Lock * (r > edge ? far * saturate((450 - abs(p.x)) / 260) * saturate((440 - p.y) / 200) : near));

                if (_Gutter > 0.5)
                {
                    float dd = abs(r - _Line.x);
                    float rim = saturate(1 - abs(dd - _Line.y - 4.2) / 1.3);
                    float3 steel = HudScreen(tex2Dlod(_Steel, float4(p / float2(300, -160), 0, 0)).rgb) * (0.55 + 0.5 * rim * (0.6 + 0.8 * n.y));
                    Over(c, through, steel * (dd < _Line.y + 2.6 ? 0.42 : 1), saturate((_Line.y + 5.5 - dd) * _K + 0.5) * saturate((_Line.w + 3 - an) * _K));
                }
                else
                {
                    float e = length(float2(d, past)) + (n.y - 0.5) * 5;
                    Over(c, through, float3(38, 41, 46) / 255, _Shade * (0.86 + 0.14 * n.x) * saturate(pow(saturate(1.15 - max(e - 2.5, 0) / 6.5), 1.5) * saturate(1.4 - past / 9)));
                }
                Over(c, through, lerp(float3(232, 237, 242) / 255, light, _Lock), saturate((_Line.y - abs(r - _Line.x)) * _K + 0.5) * on * (0.92 + 0.12 * n.x));
                Over(c, through, light, _Lock * 0.16 * exp(-d / 2.2) * on);
                return HudMix(c * i.all, (1 - through) * i.all, _Behind);
            }
            ENDHLSL
        }
    }
}
