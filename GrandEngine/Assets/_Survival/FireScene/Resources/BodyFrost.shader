// COLD-1 (5): frost on the player's body, rising from the feet. v2 (Lead 12-13): rime in patches on the suit, not a white fill. Drawn as an extra pass over the body's own material: a pale
// rime laid over it (the body is near black, so brightening it showed nothing), lit by _Lit (ColdBodyFrost: the day's light,
// a floor at night). _FeetY = the ground under the body, _H = how high the frost reaches, m.
Shader "GE/Survival/BodyFrost"
{
    Properties
    {
        _Tint ("Frost tint x strength", Color) = (0.75, 0.88, 1.1, 1)
        _FeetY ("Feet height (world), m", Float) = 0
        _H ("Frost reach above the feet, m", Float) = 0
        _Lit ("Light on it (0..1)", Float) = 1
        _MaxCover ("Most of the suit covered (0..1)", Float) = 0.6
    }
    SubShader
    {
        Tags { "Queue" = "Transparent-50" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Back ZWrite Off ZTest LEqual Offset -1, -1 Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Tint; float _FeetY, _H, _Lit, _MaxCover;
            float4 _MainLightPosition; half4 _MainLightColor;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 wp : TEXCOORD0; float3 n : TEXCOORD1; };
            v2f vert(appdata v) { v2f o; v.vertex.xyz += v.normal * 0.002; o.pos = UnityObjectToClipPos(v.vertex); o.wp = mul(unity_ObjectToWorld, v.vertex).xyz; o.n = UnityObjectToWorldNormal(v.normal); return o; }
            float hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float vnoise(float3 x)
            {
                float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x), lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x), lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }
            // rime ON the dark suit: patches (not a fill), heaviest on upward-facing surfaces and on edges and folds (where the normal
            // turns fast on screen), thicker lower down; the top edge broken by big and small noise, with stray patches above it.
            // Cover never above _MaxCover, so the suit shows through even at the end; edges of patches crisp, not airbrushed.
            half4 frag(v2f i) : SV_Target
            {
                if (_H <= 0.001) return 0;
                float3 n = normalize(i.n); float y = i.wp.y - _FeetY;
                float big = vnoise(i.wp * 3.0 + 11.0), mid = vnoise(i.wp * 19.0), fine = vnoise(i.wp * 61.0 + 3.0), grain = vnoise(i.wp * 160.0 + 7.0);
                // the broken top edge: +-15 cm big swings, +-5 cm small ones; islands of rime up to 12 cm above it
                float edge = _H + (big - 0.5) * 0.30 + (mid - 0.5) * 0.10;
                float below = saturate((edge - y) / 0.35) + step(0.8, mid * big * 1.6) * saturate((edge + 0.12 - y) / 0.12) * 0.6;
                float up = saturate(n.y * 0.8 + 0.35), fold = saturate(length(fwidth(n)) * 4.0);
                // how much wants to freeze here, then cut into patches by the noise (hard-ish threshold = crisp patch edges)
                float want = saturate(below) * (0.35 + 0.65 * up) * (0.75 + 0.5 * fold);
                float pattern = mid * 0.55 + fine * 0.45;
                // the pattern sits around 0.5 (0.15..0.85): a threshold of 0.42 covers about 60%, 0.95 nothing
                float t = lerp(0.95, lerp(0.95, 0.42, saturate(_MaxCover / 0.6)), saturate(want));
                float cover = smoothstep(t, t + 0.05, pattern);
                // inside a patch: crystalline, thin where the grain is low (the suit shows); between patches a faint dusting
                float a = (cover * lerp(0.3, 0.75, grain * fine * 1.6) + saturate(below) * want * 0.12 * grain) * _Tint.a;
                float light = _Lit * (0.6 + 0.4 * saturate(dot(n, _MainLightPosition.xyz)));
                float glint = cover * step(0.985, hash(floor(i.wp * 220.0))) * saturate(n.y);
                return half4(_Tint.rgb * light * (0.8 + 0.35 * grain) + glint * 0.4 * _Lit, saturate(a + glint * 0.3));
            }
            ENDCG
        }
    }
}
