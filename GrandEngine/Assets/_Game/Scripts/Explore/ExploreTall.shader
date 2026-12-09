// EXP-1: the giant trees (URP). Same linear fog as the ground (start/end from the ring 1 fog knobs), but the fog end grows with
// height above the walker's ground: end * (1 + height / explore_fog_tall_m). So a trunk fades in the fog near you while the crown
// stays a dark shape above the fog much further away. _ExpFog = (start, end, explore_fog_tall_m, the walker's ground y), set by ExploreBench.
Shader "GrandEngine/ExploreTall"
{
    // EXP-1b: also the ground and the rocks. Lit by the ambient colour, the dim sun and the warm lamps (point lights); _Rock shows
    // where the face is steeper than the walk limit (normal y under _RockNy); _Noise breaks the flat snow colour (world-space, _NoiseM m).
    Properties { _BaseColor ("Color", Color) = (0.1, 0.12, 0.11, 1) _Rock ("Rock", Color) = (0, 0, 0, 1) _RockNy ("Rock under normal y", Float) = -2 _Noise ("Noise", Float) = 0 _NoiseM ("Noise size m", Float) = 3
        // EXP-2 (the ground): rock breaks through the snow as the slope grows from _RockFrom to _RockFull (1 - normal y), in patches (_RockBreak, by the noise);
        // _Form darkens faces turned from the light so the ground's shape reads in the fog. Defaults = off (trees, rocks).
        _RockFrom ("Rock from slope", Float) = 2 _RockFull ("Rock full at slope", Float) = 3 _RockBreak ("Rock patchiness", Float) = 0 _Form ("Form shading", Float) = 0 _FormPow ("Form contrast", Float) = 2
        // EXP-3 (the ground): a second rock grey in patches, a fine noise at the snow/rock line (_RockFine) and a hard line (_RockEdge: 0.5 = the old soft
        // blend, small = crisp); the frozen lake is drawn here too: ice inside _Lake (x, z, radius, soft edge m), its edge broken by noise into the snow.
        _Rock2 ("Rock 2", Color) = (0, 0, 0, 1) _RockFine ("Rock fine noise", Float) = 0 _RockEdge ("Rock edge", Float) = 0.5 _Lake ("Lake", Vector) = (0, 0, 0, 1) _Ice ("Ice", Color) = (0.5, 0.6, 0.7, 1)
        // EXP-4: _FogK: this thing's fog end x this; _Thin: and it grows by _Thin x _ExpThin (the colossus shows when the far fog thins). The ground's rock lies in beds:
        // _Strata = (bed thickness m, dip, warp m, dark line under each bed 0..1), _Ledge = snow sits on the beds' tops; _Crease = a map of the
        // ground's hollows (world xz / _CreaseK.y), darkened by _CreaseK.x.
        _Thin ("Thin", Float) = 0 _FogK ("Fog end x", Float) = 1 _Strata ("Strata", Vector) = (0, 0, 0, 0) _Ledge ("Ledge", Float) = 0 _Crease ("Crease", 2D) = "black" {} _CreaseK ("Crease k, world size", Vector) = (0, 1, 0, 0) }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _BaseColor; half4 _Rock; float _RockNy; float _Noise; float _NoiseM; float _RockFrom; float _RockFull; float _RockBreak; float _Form; float _FormPow; half4 _Rock2; float _RockFine; float _RockEdge; float4 _Lake; half4 _Ice; float _Thin; float _FogK; float4 _Strata; float _Ledge; float4 _CreaseK; CBUFFER_END
            TEXTURE2D(_Crease); SAMPLER(sampler_Crease);
            float h2 (float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float vn (float2 p) { float2 i = floor(p), u = frac(p); u = u * u * (3 - 2 * u); return lerp(lerp(h2(i), h2(i + float2(1, 0)), u.x), lerp(h2(i + float2(0, 1)), h2(i + 1), u.x), u.y); }
            float4 _ExpFog; float _ExpFogCurve; float _ExpThin; float _ExpFogEase; float4 _GE_Wx;
            struct a2v { float4 pos : POSITION; float3 n : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            v2f v (a2v i) { v2f o; o.w = TransformObjectToWorld(i.pos.xyz); o.pos = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 f (v2f i) : SV_Target
            {
                float3 n = normalize(i.n); Light ml = GetMainLight();
                half3 base = lerp(_BaseColor.rgb, _Rock.rgb, smoothstep(_RockNy + 0.04, _RockNy - 0.04, n.y));
                float nz = vn(i.w.xz / _NoiseM) + 0.5 * vn(i.w.xz / _NoiseM * 4.3) - 0.75, patch = vn(i.w.xz * 0.9) * 0.6 + vn(i.w.xz * 0.23) * 0.4 - 0.5;
                float fine = vn(i.w.xz * 2.7) * 0.55 + vn(i.w.xz * 6.9) * 0.45 - 0.5;
                // EXP-4: the rock lies in beds: s counts beds up the height (tilted by the dip, bent a little by a slow noise); each bed has its own grey,
                // a thin dark line under it, and snow on its top edge, so the rock reads as layers along the slope instead of blobs
                float sb = _Strata.x > 0 ? (i.w.y + (i.w.x * 0.8 + i.w.z * 0.6) * _Strata.y + (vn(i.w.xz * 0.04) + 0.5 * vn(i.w.xz * 0.13) - 0.75) * _Strata.z) / _Strata.x : 0;
                float bed = floor(sb), bf = frac(sb), thin = frac(sb * 3.3);
                float sl = 1 - n.y, gate = saturate(sl / max(0.001, _RockFrom)); // EXP-4: the noise only moves the snow line where there is a slope: flat snow stays snow (no dark blobs)
                float rock = smoothstep(_RockFrom, _RockFull, sl + (patch * _RockBreak + fine * _RockFine + (0.5 - bf) * _Ledge) * gate); // EXP-2: rock through the snow on slopes
                rock = smoothstep(0.5 - _RockEdge, 0.5 + _RockEdge, rock); // EXP-3: a crisp line
                half3 rc = lerp(_Rock.rgb, _Rock2.rgb, smoothstep(0.42, 0.58, vn(i.w.xz * 0.31 + 17) * 0.6 + vn(i.w.xz * 1.9 + 5) * 0.4)); // two greys, in beds
                if (_Strata.x > 0)
                {
                    float g = h2(float2(bed, 3.7)) * 0.7 + h2(float2(floor(sb * 3.3), 9.1)) * 0.3; // a thick bed's grey, split by thinner ones
                    rc = lerp(_Rock.rgb, _Rock2.rgb, g) * (1 - _Strata.w * max(smoothstep(0.14, 0, bf), 0.5 * smoothstep(0.2, 0, thin)));
                }
                float crease = _CreaseK.x > 0 ? SAMPLE_TEXTURE2D(_Crease, sampler_Crease, i.w.xz / _CreaseK.y).r * _CreaseK.x : 0;
                base = lerp(base, rc, rock) * (1 + _Noise * nz * (1 - rock * 0.5)) * (1 - crease * (0.4 + 0.6 * rock));
                if (_Lake.z > 0)
                {
                    float ld = distance(i.w.xz, _Lake.xy) - _Lake.z + (vn(i.w.xz * 0.45) * 0.6 + vn(i.w.xz * 1.7) * 0.4) * _Lake.w * 1.6; // the snow creeps in over the ice edge
                    base = lerp(base, _Ice.rgb * (0.9 + 0.2 * vn(i.w.xz * 0.12)), smoothstep(0, -_Lake.w, ld));
                }
                float3 fd = normalize(ml.direction + float3(0, 0.6, 0)); float ft = saturate(dot(n, fd) * 0.5 + 0.5);
                half3 c = base * (unity_AmbientSky.rgb * lerp(1, max(0.3, pow(ft, _FormPow) * 1.25), _Form) + ml.color * saturate(dot(n, ml.direction)));
                InputData inputData = (InputData)0; inputData.positionWS = i.w; inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pos);
                uint cnt = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cnt)
                    Light l = GetAdditionalLight(lightIndex, i.w); c += base * l.color * l.distanceAttenuation * saturate(dot(n, l.direction));
                LIGHT_LOOP_END
                if (_GE_Wx.a > 0) c = lerp(c, _GE_Wx.rgb * (0.9 + 0.1 * ft), _GE_Wx.a * smoothstep(0.2, 0.55, dot(base, 0.3333))); // WX-0: white day, snow = the air (dark things stay dark)
                float end = _ExpFog.y * (1 + max(0, i.w.y - _ExpFog.w) / max(0.01, _ExpFog.z)) * (_FogK + _Thin * _ExpThin);
                float k = pow(saturate((distance(i.w, _WorldSpaceCameraPos) - _ExpFog.x) / max(1, end - _ExpFog.x)), max(0.1, _ExpFogCurve)); // EXP-2: curve over 1 keeps near shapes clear
                k = lerp(k, k + k * k * (1 - k), _ExpFogEase); // EXP-4: the last of the fog closes softly, so the far ground melts into the sky with no line
                return half4(lerp(c, unity_FogColor.rgb, k), 1);
            }
            ENDHLSL
        }
    }
}
