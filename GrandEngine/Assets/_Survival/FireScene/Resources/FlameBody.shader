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
                // teardrop: widest a third up, a rounded root, a point at the top
                float y = saturate(q.y), dx = abs(q.x - 0.5) * 2.0;
                float r = 2.2 * pow(y, 0.3) * pow(1.0 - y, 1.3);   // wide at the foot, a sharp tip
                float shape = saturate((r - dx) / max(0.08, 0.35 * r + 0.05));
                float grad = saturate(1.05 - y * 0.9);                        // bright at the base
                float k = shape * grad;
                float alpha = smoothstep(0.05, 0.45, k) * _Color.a;
                // the core: white-yellow low in the middle, orange to red at the edges and the tip
                float core = smoothstep(0.4, 0.9, k);
                half3 col = lerp(half3(1.0, 0.28, 0.05), half3(1.0, 0.62, 0.22), smoothstep(0.1, 0.5, k));
                col = lerp(col, half3(1.0, 0.85, 0.55), core);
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
