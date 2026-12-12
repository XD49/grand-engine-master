// COLD-1: the frost on the screen from Art's ice overlay. Ice shows where growth >= 1 - amount (Art's rule), the edge softened
// over _Soft so it grows without popping. Growth: white = the first to frost (the edges), the centre 0 = never covered.
// Drawn in OnGUI with Graphics.DrawTexture (screen space, no depth).
// COLD-1 (4): _Soften widens the edge, blurs the ice a little and thins it; _Specks scatters small ice specks in a band just
// ahead of the frost edge (where it is about to freeze), never in the clear centre. Both 0 = the look before.
Shader "Hidden/GE/Survival/ColdFrost"
{
    Properties
    {
        _MainTex ("Ice colour (RGBA)", 2D) = "white" {}
        _Growth ("Growth mask (grey)", 2D) = "black" {}
        _Amount ("Amount 0..1", Range(0, 1)) = 0
        _Soft ("Edge softness", Range(0.001, 0.3)) = 0.06
        _Alpha ("Fade", Range(0, 1)) = 1
        _Soften ("Softer (0..1)", Range(0, 1)) = 0
        _Specks ("Ice speck density (0..1)", Range(0, 1)) = 0
        _Aspect ("Screen width / height", Float) = 1.78
    }
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Growth; float _Amount, _Soft, _Alpha, _Soften, _Specks, _Aspect;
            float hash2(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            half4 frag(v2f i) : SV_Target
            {
                // softer: the fronds melt into a blurred rime (two rings of 8 taps, radius up to 2.2% of the screen at 1), the edge
                // wider, the whole thinner; only the very outer edge (growth near 1) keeps the sharp crystals
                half4 sharp = tex2D(_MainTex, i.uv), c = sharp; float g = tex2D(_Growth, i.uv).r;
                float b = _Soften * _Soften * 0.022;
                if (b > 0)
                {
                    half4 acc = sharp * 2; float wsum = 2;
                    [unroll] for (int k = 0; k < 8; k++)
                    {
                        float an = k * 0.785398 + 0.3; float2 d = float2(cos(an), sin(an) * _Aspect);
                        acc += tex2D(_MainTex, i.uv + d * b * 0.5) * 1.5 + tex2D(_MainTex, i.uv + d * b); wsum += 2.5;
                    }
                    half4 blur = acc / wsum; blur.rgb = lerp(blur.rgb, half3(0.86, 0.9, 0.95), 0.25 * _Soften);
                    c = lerp(blur, sharp, smoothstep(0.86, 0.98, g));
                }
                float lo = 1.0 - _Amount, soft = _Soft + _Soften * 0.25;
                // g == 0 (the centre) never shows, whatever the amount
                float live = step(0.001, g) * step(0.001, _Amount);
                float a = smoothstep(lo - soft * 0.5, lo + soft * 0.5, g) * live * (1 - 0.3 * _Soften);
                // ice specks: one chance per small screen cell, round, in a band 0.22 deep ahead of the edge, densest at the edge
                float2 q = i.uv * float2(_Aspect, 1) * 60; float2 cell = floor(q);
                float h = hash2(cell), band = saturate(1 - (lo - g) / 0.22) * step(g, lo + soft * 0.5);
                float2 ctr = cell + 0.25 + 0.5 * float2(hash2(cell + 17.1), hash2(cell + 41.7));
                float rad = 0.14 + 0.24 * hash2(cell + 5.3);
                float sp = step(h, _Specks * 0.3) * smoothstep(rad, rad * 0.4, length(q - ctr)) * band * live * 0.85;
                half3 rgb = lerp(c.rgb, half3(0.92, 0.96, 1.0), saturate(sp - a * c.a));
                return half4(rgb, max(c.a * a, sp) * _Alpha);
            }
            ENDCG
        }
    }
}
