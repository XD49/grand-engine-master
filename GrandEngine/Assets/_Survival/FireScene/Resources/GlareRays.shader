// COLD-1 (3): rays on the lighthouse glare. A camera-facing quad at the lamp, drawn added on top of the halo: uneven soft streaks
// round the lamp (two layers of angular noise, a few strong and many faint), each its own length, a slight shimmer over time,
// grey-white. Hidden like the halo by anything nearer than the lamp, and faded by the fog a little less than solids (_Pierce).
// The colour carries the strength (LookTest: houseGlareRays x the glare's peak), so 0 draws nothing.
Shader "GE/Survival/GlareRays"
{
    Properties
    {
        _Color ("Colour x strength", Color) = (1, 1, 1, 1)
        _Radius ("Depth reach, m", Float) = 1
        _Pierce ("Fog let through (0..1)", Range(0, 1)) = 0.55
        _Count ("Strong rays round the lamp", Float) = 23
        _Shimmer ("Shimmer (0..1)", Range(0, 1)) = 0.12
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+11" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            half4 _Color; float _Radius, _Pierce, _Count, _Shimmer;
            float _GE_AirFar, _GE_AirFade, _GE_AirOld;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 sp : TEXCOORD1; float dist : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv;
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.sp = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.sp.z); o.dist = length(_WorldSpaceCameraPos - wp);
                // COLD-1 beam pop: kept inside the far plane (~45 m) so it is never clipped there, as in AirGlow
                if (_GE_AirOld < 0.5)
                {
                #if defined(UNITY_REVERSED_Z)
                    o.pos.z = max(o.pos.z, o.pos.w * 1e-6);
                #else
                    o.pos.z = min(o.pos.z, o.pos.w * 0.999999);
                #endif
                }
                return o;
            }
            float hash2(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            // value noise round the circle (x wraps at n) and over time (y)
            float ring(float x, float y, float n)
            {
                float i = floor(x), f = frac(x); float j = floor(y), g = frac(y);
                f = f * f * (3 - 2 * f); g = g * g * (3 - 2 * g);
                float i0 = fmod(i, n), i1 = fmod(i + 1, n);
                float a = lerp(hash2(float2(i0, j)), hash2(float2(i1, j)), f), b = lerp(hash2(float2(i0, j + 1)), hash2(float2(i1, j + 1)), f);
                return lerp(a, b, g);
            }
            half4 frag(v2f i) : SV_Target
            {
                float2 d = i.uv * 2 - 1; float r = length(d);
                float t = (atan2(d.y, d.x) / 6.2831853 + 0.5);
                float n1 = max(3, floor(_Count)), n2 = n1 * 4 + 1;
                // strong rays: few and uneven (cubed noise), each a length of its own; fine streaks: many and faint
                float sh = _Time.y * 0.8;
                float s1 = ring(t * n1, 7.0, n1); s1 = s1 * s1 * s1;
                float s2 = ring(t * n2, 19.0, n2); s2 = s2 * s2;
                float m1 = lerp(1, 0.6 + 0.8 * ring(t * n1, sh, n1), _Shimmer), m2 = lerp(1, 0.5 + ring(t * n2, sh * 1.7 + 40, n2), _Shimmer);
                float len1 = 0.25 + 0.75 * s1, len2 = 0.2 + 0.4 * s2;
                float a = s1 * m1 * exp(-r / max(0.05, len1 * 0.38)) * 1.6 + s2 * m2 * exp(-r / max(0.05, len2 * 0.3)) * 0.6;
                // soft where they meet (the halo is there) and gone before the quad's edge
                a *= saturate(r * 6) * saturate((1 - r) * 3);
                float rawD = SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.sp));
                float scene = _GE_AirOld < 0.5 && Linear01Depth(rawD) > 0.9995 ? 1e6 : LinearEyeDepth(rawD); // nothing drawn there: nothing in front
                if (_GE_AirOld < 0.5 && _GE_AirFar > 0) a *= saturate((_GE_AirFar - i.dist) / max(1.0, _GE_AirFade));
                a *= saturate((scene - (i.sp.z - _Radius)) / max(0.01, _Radius));
                float f = 1;
                #if defined(FOG_EXP2)
                    float fd = i.dist * unity_FogParams.x; f = saturate(exp2(-fd * fd));
                #elif defined(FOG_EXP)
                    f = saturate(exp2(-i.dist * unity_FogParams.y));
                #elif defined(FOG_LINEAR)
                    f = saturate(i.dist * unity_FogParams.z + unity_FogParams.w);
                #endif
                f = lerp(f, 1, _Pierce);
                return half4(_Color.rgb * a * f, 0);
            }
            ENDCG
        }
    }
}
