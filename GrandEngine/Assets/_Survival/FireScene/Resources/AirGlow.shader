// LOOK-TEST (12-12): light seen in the air. Additive, unlit.
//   _Mode 0 = HALO: a camera-facing quad at a fire, a soft round glow (the light scattered by the blowing snow around it).
//     It sits in front of the depth it belongs to: anything nearer than (halo - _Radius) hides it (a body in front of the fire).
//   _Mode 1 = BEAM: an open cone along a spotlight (_Axis), brightest at the apex and down its middle, soft where it meets the snow.
// Both are broken up by streaky noise that moves with the wind (_Wind.xyz m/s, _Wind.w = how much), so the snow is seen
// blowing through the light. Fog: the far part fades with the scene's exp2 fog, but less than solid things (_Pierce).
// In a Resources folder so Shader.Find finds it in a build too.
Shader "GE/Survival/AirGlow"
{
    Properties
    {
        _Color ("Colour x brightness", Color) = (1, 0.6, 0.3, 1)
        _Mode ("0 halo, 1 beam", Float) = 0
        _Radius ("Halo: depth reach / Beam: soft edge at the snow, m", Float) = 1
        _Pierce ("Fog let through (0..1)", Range(0, 1)) = 0.55
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            half4 _Color; float _Mode, _Radius, _Pierce; float4 _Wind, _Axis;
            float _Near, _Len; // beam: fade in over _Near m from the apex (_Len = the cone's length, m); 0 = no fade
            float _GE_BeamFadeBoth; // global, gate only: 1 = the old two-sided fade (before/after stills)
            float _GE_AirFar, _GE_AirFade, _GE_AirOld; // global (the look test): air light ends softly, fully gone at _GE_AirFar m over the last _GE_AirFade m
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 wp : TEXCOORD1; float3 n : TEXCOORD2; float4 sp : TEXCOORD3; float dist : TEXCOORD4; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv;
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz; o.n = UnityObjectToWorldNormal(v.normal);
                o.sp = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.sp.z); o.dist = length(_WorldSpaceCameraPos - o.wp);
                // COLD-1 beam pop (Lead 12-13): the view's far plane is only ~45 m (fog end + 5, square to the view), so a lamp's cone or
                // glare past it was cut, and the cut moved as the camera turned. Air light ignores depth (ZTest Always): keep it inside the
                // far plane so it is never clipped there; the distance fade below ends it softly instead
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
            float hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float vnoise(float3 x)
            {
                float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x), lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x), lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }
            half4 frag(v2f i) : SV_Target
            {
                float rawD = SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.sp));
                // nothing drawn there (the far plane, ~45 m): nothing in front of the light, not a wall at the far plane
                float scene = _GE_AirOld < 0.5 && Linear01Depth(rawD) > 0.9995 ? 1e6 : LinearEyeDepth(rawD);
                float a;
                if (_Mode < 0.5)
                {
                    float2 d = i.uv * 2 - 1; float r2 = dot(d, d);
                    a = saturate((exp(-r2 * 3.5) - exp(-3.5)) / (1 - exp(-3.5)));
                    a *= saturate((scene - (i.sp.z - _Radius)) / max(0.01, _Radius));
                }
                else
                {
                    float3 v = normalize(_WorldSpaceCameraPos - i.wp); float ndv = abs(dot(normalize(i.n), v));
                    // seen from the side the middle is thickest (ndv). Seen down its axis (a flashlight from behind) the cone stays faint:
                    // a brighter 'along' term drew a hard disc with rings (tried 12-12); the lit snow streaks show that beam instead
                    // and it fades out when the eye looks down its axis: from behind, the cone's lit apex was a pale blob by the hand
                    float along = _GE_BeamFadeBoth > 0.5 ? abs(dot(v, normalize(_Axis.xyz + 1e-5))) : -dot(v, normalize(_Axis.xyz + 1e-5)); // COLD-1: signed: + only behind the lamp (in the beam, facing it, it stays)
                    a = ndv * ndv * pow(saturate(1 - i.uv.y), 1.2) * saturate(i.uv.y * 12) * saturate((0.88 - along) * 5);
                    a *= saturate((scene - i.sp.z) / max(0.01, _Radius));
                    a *= saturate(i.uv.y * max(_Len, 0.01) / max(_Near, 0.001));
                }
                // a soft end by distance in place of the far plane's hard cut (globals from the look test; 0 = none)
                if (_GE_AirOld < 0.5 && _GE_AirFar > 0) a *= saturate((_GE_AirFar - length(_WorldSpaceCameraPos - i.wp)) / max(1.0, _GE_AirFade));
                // blowing snow: noise squeezed along the wind (streaks), carried by it
                float ws = length(_Wind.xyz); float3 wd = ws > 0.01 ? _Wind.xyz / ws : float3(1, 0, 0);
                float3 p = i.wp - wd * dot(i.wp, wd) * 0.8 - _Wind.xyz * _Time.y * 0.2;
                float nz = vnoise(p * 3.0) * 0.65 + vnoise(p * 7.0 + 11.0) * 0.35;
                a *= lerp(1, 0.25 + 1.5 * nz, _Wind.w * saturate(ws / 6));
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
