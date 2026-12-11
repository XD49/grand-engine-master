// PILE-2 FLAME BODY (Coder 4, 2026-12-12; the director's pick, P2Design "Fire VFX in Unity - main Flame"): one soft flame body
// on a camera-facing card. A vertical gradient (bright at the base) whose UVs are pushed about by two noise maps panning upward at
// different speeds, the push strongest in the middle (a bell over the height); a teardrop mask shapes it; the colour is the
// tint (property block) times an HDR glow so the scene's bloom (SurvivalLook, threshold 0.95) catches only the fire. The fog
// let-through (_Pierce, _Scatter) is the same as GE/Survival/Flame. In Resources so Shader.Find finds it in a build.
Shader "GE/Survival/FlameBody"
{
    Properties
    {
        _Noise ("Noise (tiling, RG)", 2D) = "gray" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Glow ("HDR glow (bloom)", Float) = 2
        _Distort ("Distortion", Float) = 0.2
        _Speed ("Pan speeds (up)", Vector) = (0.52, 0.24, 0, 0)
        _Seed ("Per-card phase", Float) = 0
        _Wind ("Wind: x shear at the tip, y flicker speed x, z sideways pan", Vector) = (0, 1, 0, 0)
        _Pierce ("Fog let through (0..1)", Range(0, 1)) = 0.5
        _Scatter ("Air that eats light", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _Noise; half4 _Color; float _Glow, _Distort, _Seed, _Pierce, _Scatter; float4 _Speed, _Wind;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float dist : TEXCOORD1; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv;
                o.dist = length(UnityObjectToViewPos(v.vertex.xyz)); return o;
            }
            half4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv; float t = _Time.y * _Wind.y;
                uv.x -= _Wind.x * uv.y * uv.y;   // WIND: the top sheared downwind (more the higher)
                // two noises panning up at different speeds and tilings, added; the push is a bell over the height (none at the
                // root, most in the middle, less at the very tip)
                float2 a = tex2D(_Noise, uv * float2(1.0, 0.8) + float2(_Seed - t * _Wind.z * _Speed.x, -t * _Speed.x)).rg;
                float2 b = tex2D(_Noise, uv * float2(1.7, 1.3) + float2(_Seed * 1.7 - t * _Wind.z * _Speed.y, -t * _Speed.y)).rg;
                float bell = sin(saturate(uv.y) * 3.14159);
                float2 d = (a + b - 1.0) * _Distort * bell;
                float2 q = uv + float2(d.x, d.y * 0.6);
                // FLAME-3: wide at the foot (it starts inside the pile), narrowing to a thin top; the top half breaks into licking
                // fingers (a tall noise), and a faster noise cuts pieces off them that ride up (break-away tongues)
                float y = q.y, dx = abs(q.x - 0.5) * 2.0;
                float r = 0.97 * pow(saturate(1.0 - smoothstep(0.2, 1.0, y)), 0.8);   // FLAME-4: full in the lower third (a wall of flame at the foot), then the taper
                float2 tn = tex2D(_Noise, float2(uv.x * lerp(2.3, 3.6, _Wind.w) + _Seed * 0.31 - t * _Wind.z * 0.3, uv.y * lerp(0.45, 0.22, _Wind.w) - t * _Speed.x * (1.7 + 1.5 * _Wind.w))).rg;   // WIND: long streaks
                float upper = smoothstep(0.3 - 0.2 * _Wind.w, 0.85 - 0.3 * _Wind.w, y);   // WIND: torn lower down
                r *= lerp(1.0, 0.3 + 1.15 * tn.x, upper);
                float shape = saturate((r - dx) / max(0.05, 0.3 * r + 0.04));
                shape *= lerp(1.0, smoothstep(0.2, 0.45, tn.y + 1.15 * (1.0 - y)), upper);
                float foot = smoothstep(0.0, 0.12, y);                                  // soft: the foot sits inside the wood
                float k = shape * saturate(1.1 - y);
                float alpha = smoothstep(0.03, 0.35, k) * foot * _Color.a;
                // colour (the photo): deep orange-red at the edges and the tips, orange body, a SMALL white-yellow core low and inside
                float heat = k * (1.0 - 0.55 * y);
                half3 col = lerp(half3(0.8, 0.13, 0.02), half3(1.0, 0.42, 0.06), smoothstep(0.05, 0.45, heat));
                float core = smoothstep(0.62, 0.95, heat);
                col = lerp(col, half3(1.0, 0.88, 0.55), core);
                col *= _Color.rgb * lerp(1.0, _Glow, core);
                float f = 1;
                #if defined(FOG_LINEAR)
                    f = saturate(i.dist * unity_FogParams.z + unity_FogParams.w);
                #elif defined(FOG_EXP) || defined(FOG_EXP2)
                    f = saturate(exp2(-i.dist * unity_FogParams.y));
                #endif
                f = lerp(f, 1, _Pierce * lerp(1, saturate(1 - (i.dist - 12) / 25), _Scatter));
                return half4(lerp(unity_FogColor.rgb, col, f), alpha);
            }
            ENDCG
        }
    }
}
