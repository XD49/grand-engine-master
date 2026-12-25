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
                // as bright as the approved picture: also a small fire's few degrees must be read at once
                float3 a = float3(232, 150, 44) / 255, b = float3(250, 194, 70) / 255, c = float3(255, 228, 118) / 255;
                return t < .45 ? lerp(a, b, t / .45) : lerp(b, c, (t - .45) / .55);
            }
            static const float3 OPEN = float3(186, 118, 16) / 255;   // a fire that warms nobody, if it is shown at all
            // 0 no amber, 1 an open fire, 2 warm
            float Kind(float2 cell) { if (any(cell < 0) || any(cell >= N)) return 0; float g = tex2Dlod(_MainTex, float4((cell + .5) / N, 0, 0)).g * 255; return g < .5 ? 0 : g < 1.5 ? 1 : 2; }
            float2 Slip(float2 c)
            {
                for (int i = 0; i < 5; i++) if (abs(c.y - _Slips[i].x) < _Slips[i].y) c.x += _Slips[i].z;
                return c;
            }
            // the light a warm spot throws just past its dots: its soft edge. No dot is amber that is not warm
            float3 Glow(float2 p, float2 slip)
            {
                float2 q = (p + slip + R) / DOT, cell = floor(q);
                float warm = 0, open = 0;
                [unroll] for (int y = -2; y <= 2; y++)
                    [unroll] for (int x = -2; x <= 2; x++)
                    {
                        float2 k = cell + float2(x, y);
                        float w = saturate(1 - length(k + .5 - q) / 2.3), kind = Kind(k);
                        w *= w;
                        warm += kind > 1.5 ? w : 0;
                        open += kind > .5 && kind < 1.5 ? w : 0;
                    }
                return float3(236, 160, 44) / 255 * .32 * saturate(warm / 1.6) + OPEN * .14 * saturate(open / 1.6);
            }
            // the light of one dot
            float3 Dot(float2 c)
            {
                float2 s = Slip(c);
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
                float2 at = floor((s + R) / DOT);
                float kind = Kind(at);
                if (kind > .5)
                {
                    float least = min(min(Kind(at + float2(1, 0)), Kind(at - float2(1, 0))), min(Kind(at + float2(0, 1)), Kind(at - float2(0, 1))));
                    float3 amber = kind < 1.5 ? OPEN : Warm(saturate((tex.g * 255 - 2) / 253));
                    // the last dot before the cold is a little darker
                    a = max(a * .4, amber * (least < kind - .5 ? .84 : 1));
                }
                a = max(a, Warm(.1) * min(1, tex.b * 1.25));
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
                float2 mid = (cell + .5) * DOT - R;
                float3 a = Dot(mid), glow = Glow(p, Slip(mid) - mid);
                float3 c = GLASS + (Soft(p / 90) - .5) * float3(5, 7, 8) / 255 + a * (gap * .94 + .1);
                c = max(c, c * .6 + glow);
                c *= fmod(px.y, 3) < 1 ? .84 : 1;
                float grain = Rand(px + _Tick * 3.7);
                c += pow(grain, 14) * 60 / 255;
                // frost worn in from the rim
                float2 dir = p / max(r, 1);
                float deep = 6 + 100 * pow(Soft(dir * 1.7 + 9.3), 2.2) + 30 * Soft(dir * 6 + 31.7);
                float f = saturate((r - (R - deep)) / deep);
                float speck = step(Rand(px * 1.7 + 5) * .75 + Soft(p / 5) * .5, f * 1.35);
                c = lerp(c, float3(96, 102, 103) / 255 * (.62 + .5 * Soft(p / 9)), speck * .8 * smoothstep(0, .3, f));
                c *= lerp(1, lerp(.88, 1, saturate(glow.r * 5)), _Night) * lerp(1, .55, smoothstep(R - 8, R, r));
                return float4(Lin(saturate(c)), edge);
            }
            ENDHLSL
        }
    }
}
