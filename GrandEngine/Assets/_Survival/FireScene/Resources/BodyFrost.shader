// COLD-1 (5): frost on the player's body, rising from the feet. Drawn as an extra pass over the body's own material: a pale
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
            half4 _Tint; float _FeetY, _H, _Lit;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 wp : TEXCOORD0; };
            v2f vert(appdata v) { v2f o; v.vertex.xyz += v.normal * 0.002; o.pos = UnityObjectToClipPos(v.vertex); o.wp = mul(unity_ObjectToWorld, v.vertex).xyz; return o; }
            float hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float vnoise(float3 x)
            {
                float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x), lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x), lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }
            half4 frag(v2f i) : SV_Target
            {
                if (_H <= 0.001) return 0;
                float y = i.wp.y - _FeetY;
                float n = vnoise(i.wp * 9.0) * 0.7 + vnoise(i.wp * 23.0 + 5.0) * 0.3;
                // a ragged top edge; thicker lower down; fine crystals catch the light
                float f = smoothstep(_H + 0.05, _H - 0.05, y + (n - 0.5) * 0.16);
                float a = f * lerp(0.25, 0.6, saturate((_H - y) / 0.5)) * saturate(0.35 + 0.9 * n);
                float glint = f * step(0.975, hash(floor(i.wp * 180.0)));
                return half4(_Tint.rgb * _Lit * (1 + glint * 0.6), saturate(a * _Tint.a + glint * 0.25));
            }
            ENDCG
        }
    }
}
