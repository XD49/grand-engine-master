// PILE-2 FLAME BODY (Coder 4, 2026-12-12; the director's pick, P2Design "Fire VFX in Unity - main Flame"): one soft flame body
// on a camera-facing card. A vertical gradient (bright at the base) whose UVs are pushed about by two noise maps panning upward at
// different speeds, the push strongest in the middle (a bell over the height); a teardrop mask shapes it; the colour is the
// tint (property block) times an HDR glow so the scene's bloom (SurvivalLook, threshold 0.95) catches only the fire. The fog
// let-through (_Pierce, _Scatter) is the same as GE/Survival/Flame. In Resources so Shader.Find finds it in a build.
// FLAME-5 (director 12-12: "more gradient in alpha, blocky, not transparent"): no silhouette anywhere. Opacity falls continuously
// from the axis to zero at the edge and the tip (a long falloff, not a cut); noise erodes the outer half into wisps and holes that
// open and close; three thin layers (own seed, speed and width) instead of one dense one; premultiplied blending, the outer body
// mostly additive (_AddShare, lower by day so it does not blow out on bright snow) and only the low core near-solid; a depth fade where
// the card meets the wood and the snow (soft particles, the camera depth texture).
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
        _AddShare ("Outer body additive share (0 alpha-blended .. 1 additive)", Range(0, 1)) = 0.7
        _Soft ("Depth fade distance, m", Float) = 0.2
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _Noise; half4 _Color; float _Glow, _Distort, _Seed, _Pierce, _Scatter, _AddShare, _Soft; float4 _Speed, _Wind;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float dist : TEXCOORD1; float4 sp : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv;
                o.dist = length(UnityObjectToViewPos(v.vertex.xyz));
                o.sp = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.sp.z); return o;
            }
            // one thin layer: a soft radial gradient inside the width profile r, eroded by its own panning noise
            float Layer(float2 uv, float2 q, float r, float y, float t, float s, float sp, float wide)
            {
                float dx = abs(q.x - 0.5) * 2.0;
                float x = dx / max(0.02, r * wide);
                // full near the axis, a long soft falloff to 0 at the edge, no cut
                float g = saturate(1.0 - x * x);
                g = g * g * (3.0 - 2.0 * g);
                float vert = smoothstep(0.98, 0.3, y);                      // the tips thin out to nothing over the top two thirds
                float dens = g * vert;
                float e1 = tex2D(_Noise, uv * float2(2.4, 1.6) + float2(s - t * _Wind.z * 0.4, -t * _Speed.x * sp)).r;
                float e2 = tex2D(_Noise, uv * float2(5.3, 3.4) + float2(s * 1.9 + 0.37, -t * _Speed.y * sp * 2.3)).g;
                float n = saturate((e1 * 0.65 + e2 * 0.35 - 0.2) * 1.67);   // about 0..1
                // erosion: the thinner the flame, the more of it the noise eats (wisps and holes in the outer half, the core whole)
                float a = saturate((dens - (1.0 - n) * 0.45) / 0.5);
                return a * a * (3.0 - 2.0 * a);
            }
            half4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv; float t = _Time.y * _Wind.y;
                uv.x -= _Wind.x * uv.y * uv.y;   // WIND: the top sheared downwind (more the higher)
                float2 a = tex2D(_Noise, uv * float2(1.0, 0.8) + float2(_Seed - t * _Wind.z * _Speed.x, -t * _Speed.x)).rg;
                float2 b = tex2D(_Noise, uv * float2(1.7, 1.3) + float2(_Seed * 1.7 - t * _Wind.z * _Speed.y, -t * _Speed.y)).rg;
                float bell = sin(saturate(uv.y) * 3.14159);
                float2 d = (a + b - 1.0) * _Distort * bell;
                float2 q = uv + float2(d.x, d.y * 0.6);
                float y = q.y;
                // the width profile: full in the lower third (a wall of flame at the foot), then the taper; the top breaks into fingers
                float r = 0.97 * pow(saturate(1.0 - smoothstep(0.2, 1.0, y)), 0.8);
                float2 tn = tex2D(_Noise, float2(uv.x * lerp(2.3, 3.6, _Wind.w) + _Seed * 0.31 - t * _Wind.z * 0.3, uv.y * lerp(0.45, 0.22, _Wind.w) - t * _Speed.x * (1.7 + 1.5 * _Wind.w))).rg;
                float upper = smoothstep(0.3 - 0.2 * _Wind.w, 0.85 - 0.3 * _Wind.w, y);
                r *= lerp(1.0, 0.3 + 1.15 * tn.x, upper);
                float tear = lerp(1.0, smoothstep(0.1, 0.55, tn.y + 1.15 * (1.0 - y)), upper);   // WIND: the torn streaks, soft
                // three thin layers, each its own seed, speed and width; added like see-through veils
                float l1 = Layer(uv, q, r, y, t, _Seed, 1.0, 0.85);
                float l2 = Layer(uv, q + float2(d.y * 0.15, 0.0), r, y * 1.06, t, _Seed + 3.7, 1.45, 1.05);
                float l3 = Layer(uv, q - float2(d.x * 0.2, 0.0), r, y * 1.12, t, _Seed + 7.9, 1.9, 1.25);
                float cover = 1.0 - (1.0 - 0.8 * l1) * (1.0 - 0.6 * l2) * (1.0 - 0.45 * l3);
                // the core: low and inside, near-solid
                float dx = abs(q.x - 0.5) * 2.0;
                float axis = saturate(1.0 - dx / max(0.02, r * 0.7));
                float coreD = axis * sqrt(axis) * smoothstep(0.8, 0.1, y);
                float foot = smoothstep(0.0, 0.2, y);
                // the card's own border is never seen (distortion can push the flame to it)
                float win = smoothstep(0.0, 0.1, uv.x) * smoothstep(1.0, 0.9, uv.x) * smoothstep(1.0, 0.88, uv.y) * smoothstep(0.0, 0.03, uv.y);
                // FLAME-5 soft particles: fade where the card meets the wood and the snow
                float scene = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.sp)));
                float soft = saturate((scene - i.sp.z) / max(0.01, _Soft));
                float alpha = saturate(cover + 0.5 * coreD) * tear * foot * win * soft * _Color.a;
                // colour (the photo): deep orange-red at the edges and the tips, orange body, a SMALL white-yellow core low and inside
                float heat = saturate(cover * (1.0 - 0.45 * y) + 0.55 * coreD);
                half3 col = lerp(half3(0.8, 0.13, 0.02), half3(1.0, 0.42, 0.06), smoothstep(0.05, 0.5, heat));
                float core = smoothstep(0.6, 0.95, heat) * coreD;
                col = lerp(col, half3(1.0, 0.88, 0.55), core);
                col *= _Color.rgb * lerp(1.0, _Glow, core);
                float f = 1;
                #if defined(FOG_LINEAR)
                    f = saturate(i.dist * unity_FogParams.z + unity_FogParams.w);
                #elif defined(FOG_EXP) || defined(FOG_EXP2)
                    f = saturate(exp2(-i.dist * unity_FogParams.y));
                #endif
                f = lerp(f, 1, _Pierce * lerp(1, saturate(1 - (i.dist - 12) / 25), _Scatter));
                col = lerp(unity_FogColor.rgb, col, f);
                // premultiplied: the colour is laid on at alpha; the background is covered only by the solid share (the core),
                // the outer body mostly adds light (_AddShare), so the wood and the scene show through it
                float solid = lerp(1.0, saturate(0.15 + 0.85 * smoothstep(0.25, 0.8, coreD)), _AddShare);
                return half4(col * alpha, alpha * solid);
            }
            ENDCG
        }
    }
}
