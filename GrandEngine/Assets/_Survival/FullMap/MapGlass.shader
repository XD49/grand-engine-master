Shader "GE/FullMap/Glass"
{
    // The round glass: everything made of dots. Worked out on the screen's own values (sRGB), as the UI Designer's pictures were, and turned to light at the end.
    Properties { [PerRendererData] _MainTex ("Dots: ground, warmth, rim, dead side", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Arm;        // where the arm points, compass degrees
            float _StepPx;     // between two rings
            float _Night, _Tick;
            float4 _Slips[5];  // y from the middle, half height, how far sideways, px
            struct V2F { float4 at : SV_POSITION; float2 p : TEXCOORD0; };
            static const float R = 504, DOT = 7, N = 144;
            static const float3 GLASS = float3(14, 21, 26) / 255, ICE = float3(176, 212, 230) / 255, DIM = float3(104, 134, 150) / 255, FAINT = float3(52, 72, 84) / 255;

            V2F vert(appdata_full i)
            {
                V2F o;
                o.at = UnityObjectToClipPos(i.vertex);
                o.p = (i.texcoord.xy - .5) * 2 * (R + 2);
                return o;
            }
            float Rand(float2 c) { float3 q = frac(float3(c.xyx) * .1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
            float Soft(float2 p)
            {
                float2 c = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Rand(c), Rand(c + float2(1, 0)), f.x), lerp(Rand(c + float2(0, 1)), Rand(c + 1), f.x), f.y);
            }
            float Band(float d, float halfWide) { return saturate((halfWide + 1.2 - abs(d)) / 2.4); }
            float3 Lin(float3 c) { return c <= .04045 ? c / 12.92 : pow((c + .055) / 1.055, 2.4); }
            float3 Warm(float t)
            {
                float3 a = float3(150, 92, 30) / 255, b = float3(206, 126, 34) / 255, c = float3(244, 176, 52) / 255, d = float3(255, 226, 130) / 255;
                return t < .25 ? lerp(a, b, t / .25) : t < .6 ? lerp(b, c, (t - .25) / .35) : lerp(c, d, (t - .6) / .4);
            }
            // the light of one dot
            float3 Dot(float2 c)
            {
                float2 s = c;
                for (int i = 0; i < 5; i++) if (abs(c.y - _Slips[i].x) < _Slips[i].y) s.x += _Slips[i].z;
                float r = length(s), deg = degrees(atan2(s.x, s.y));
                deg = deg < 0 ? deg + 360 : deg;
                float4 tex = tex2Dlod(_MainTex, float4((floor((s + R) / DOT) + .5) / N, 0, 0));
                float3 a = 0;
                // rings, half rings, spokes, the marks at the rim
                [unroll] for (int k = 1; k <= 3; k++) a = max(a, DIM * .72 * Band(r - k * _StepPx, 2.6));
                [unroll] for (int j = 1; j <= 7; j += 2) a = max(a, FAINT * .55 * Band(r - j * _StepPx * .5, 2.2) * step(.35, Soft(float2(deg / 11, j * 7.3))));
                float spoke = abs(frac(deg / 30 + .5) - .5) * 30, off = radians(spoke) * r;
                if (r > _StepPx && r < _StepPx * 3.8) a = max(a, FAINT * .6 * Band(off, 2.2));
                float tick = abs(frac(deg / 5 + .5) - .5) * 5, toff = radians(tick) * r;
                bool big = spoke < 2.5;
                if (r > R - (big ? 30 : 16)) a = max(a, (big ? DIM : FAINT) * .6 * Band(toff, 2.0));
                a = max(a, DIM * .66 * tex.r);
                float past = _Arm - deg;
                past = past < 0 ? past + 360 : past;
                a = a * (1 + 1.1 * exp(-past / 45)) + ICE * .17 * exp(-past / 26);
                float heat = tex.g > 0 ? (tex.g * 255 - 1) / 254 : -1;
                if (heat >= 0) a = max(a * .5, Warm(heat) * .92);
                a = max(a, Warm(.3) * tex.b * .8);
                a *= 1 - tex.a;
                // the noisy band, three dots high
                float row = c.y - 226;
                if (abs(row) < 10.5) { float n = Rand(floor(c / DOT) + _Tick * 17); a = max(a, ICE * .85 * n * n * n); }
                return a;
            }
            float4 frag(V2F i) : SV_Target
            {
                float2 p = i.p;
                float r = length(p), edge = saturate(R + .5 - r);
                float2 px = floor(p + 2000), cell = floor((p + R) / DOT), in7 = (p + R) - cell * DOT;
                float gap = step(1, in7.x) * step(1, in7.y);
                float3 a = Dot((cell + .5) * DOT - R);
                float3 c = GLASS + (Soft(p / 90) - .5) * float3(5, 7, 8) / 255 + a * (gap * .94 + .1);
                c *= fmod(px.y, 3) < 1 ? .84 : 1;
                float grain = Rand(px + _Tick * 3.7);
                c += pow(grain, 14) * 60 / 255;
                // frost worn in from the rim
                float2 dir = p / max(r, 1);
                float deep = 6 + 100 * pow(Soft(dir * 1.7 + 9.3), 2.2) + 30 * Soft(dir * 6 + 31.7);
                float f = saturate((r - (R - deep)) / deep);
                float speck = step(Rand(px * 1.7 + 5) * .75 + Soft(p / 5) * .5, f * 1.35);
                c = lerp(c, float3(96, 102, 103) / 255 * (.62 + .5 * Soft(p / 9)), speck * .8 * smoothstep(0, .3, f));
                c *= lerp(1, .88, _Night) * lerp(1, .55, smoothstep(R - 8, R, r));
                return float4(Lin(saturate(c)), edge);
            }
            ENDHLSL
        }
    }
}
