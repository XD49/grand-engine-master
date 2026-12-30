// MAT-WALL-2 (director 12-23): the built wall's steel. The plate is laid by WORLD position in metres, so a stretched cube does not
// stretch it, and it runs on across the pieces. One projection a face: u runs level along the face, v runs up (on tops and undersides u
// runs along the part's own x). For flat-faced parts only: a round or bevelled part would swim and wants triplanar.
// _Snow 0..1 (weather or a roof may set it): snow on faces that point up, its rim broken by a noise; and on the plate's own ledges,
// which ledge by Art's wall rule (reports/art/art-mm-2/ART-MM-2.md: the macro picture, 7.3 m, also shifts value and roughness).
// _Post 1: a post. Art's post picture holds three 0.5 m faces side by side; each side of each post takes one of them, centred on the part.
// _DayAir: by day the snow is lifted to the air colour (GroundVertexLit, WX-DAY) and an ordinary Lit part is not, so it reads black against
// _UseUV 1 (CRASH-REBUILD-1 layer 5, Art's page ART-HAULER-TEX-1): a model with its own skin. All three maps are read by the mesh's UV0, the normal
// map stands on the mesh's own tangents (green up), and the macro picture is off whatever _MacroK says. The mask's channels, the snow, the lighting and the day air are as for a plate.
// it; this is the share of that same lift the part takes. Bare ground has the rule too (PIT-LIGHT), but by a global the fog step turns off.
Shader "GE/Survival/WallPlate"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        [NoScaleOffset] _Colour ("Colour", 2D) = "white" {}
        [NoScaleOffset] [Normal] _Bump ("Normal (+Y up)", 2D) = "bump" {}
        [NoScaleOffset] _Mask ("Mask: R metal, G ledge, B snow rim noise, A smoothness", 2D) = "black" {}
        [NoScaleOffset] _Macro ("Macro: R value, G roughness, B which ledges hold snow", 2D) = "gray" {}
        _TileM ("The plate repeats every, m", Float) = 1.6
        [ToggleUI] _UseUV ("A model's own skin: the maps by UV0, the mesh's tangents, no macro", Float) = 0
        [ToggleUI] _Post ("A post: three 0.5 m faces side by side in the picture", Float) = 0
        _MacroM ("The macro repeats every, m", Float) = 7.3
        _Origin ("The plate's corner in the world, m", Vector) = (0,0,0,0)
        _BumpK ("Normal strength", Range(0,3)) = 1
        _MacroK ("Macro strength (0 = off, 1 = Art's rule)", Range(0,1)) = 1
        _Snow ("Snow 0..1", Range(0,1)) = 0
        _SnowCol ("Snow colour", Color) = (0.773, 0.798, 0.832, 1)
        _SnowUp ("A face counts as up from this normal y", Range(0,1)) = 0.6
        _DayAir ("Share of the day's air lift (0 = none)", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint; half4 _SnowCol; float4 _Origin; float _TileM; float _MacroM; float _Post; float _UseUV; half _BumpK; half _MacroK; half _Snow; half _SnowUp; half _DayAir;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float4 t : TANGENT; float2 uv : TEXCOORD0; };
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Colour); SAMPLER(sampler_Colour); TEXTURE2D(_Bump); SAMPLER(sampler_Bump); TEXTURE2D(_Mask); SAMPLER(sampler_Mask); TEXTURE2D(_Macro); SAMPLER(sampler_Macro);
            half4 _GE_Wx; // the day air (rgb; a = how far the snow goes to it, 0 at night): DayLook

            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float3 u : TEXCOORD2; float3 v : TEXCOORD3; float4 m : TEXCOORD4; float fog : TEXCOORD5; };
            V vert (A a)
            {
                V o; o.ws = TransformObjectToWorld(a.p.xyz); o.cs = TransformWorldToHClip(o.ws); o.n = TransformObjectToWorldNormal(a.n); o.fog = ComputeFogFactor(o.cs.z);
                bool level = abs(o.n.y) > 0.7;
                o.u = level ? normalize(TransformObjectToWorldDir(float3(1, 0, 0))) : normalize(cross(o.n, float3(0, 1, 0))); // seen from outside, u runs to the right
                o.v = normalize(cross(o.u, o.n)); if (!level && o.v.y < 0) o.v = -o.v;
                float3 r = o.ws - _Origin.xyz; o.m = float2(dot(r, o.u), dot(r, o.v)).xyxy; // metres on the face
                if (_Post > 0.5)
                {   // which of the three: by the post's place and the side (stacked posts agree, so the bolts run on up)
                    float3 c = float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23); float side = dot(round(normalize(o.n)), float3(1, 0, 2)) + 3;
                    float f = floor(frac(sin(dot(round(c.xz * 2), float2(12.99, 78.23))) * 437.58) * 3) + side; f -= 3 * floor(f / 3);
                    o.m.x = 0.2667 + 0.5333 * f + dot(o.ws - c, o.u);
                }
                if (_UseUV > 0.5)
                {   // the model's own skin: its UV0 (the fragment divides by _TileM, so times it here), its own tangent and the bitangent that goes with it
                    o.u = normalize(TransformObjectToWorldDir(a.t.xyz)); o.v = normalize(cross(o.n, o.u) * a.t.w * GetOddNegativeScale()); o.m = a.uv.xyxy * _TileM;
                }
                return o;
            }
            half4 frag (V i) : SV_Target
            {
                float2 uv = i.m.xy / _TileM; float3 n = normalize(i.n);
                half3 col = SAMPLE_TEXTURE2D(_Colour, sampler_Colour, uv).rgb * _Tint.rgb; half4 k = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, uv); half3 mc = SAMPLE_TEXTURE2D(_Macro, sampler_Macro, i.m.zw / _MacroM).rgb;
                half3 nt = UnpackNormalScale(SAMPLE_TEXTURE2D(_Bump, sampler_Bump, uv), _BumpK);
                half macroK = _UseUV > 0.5 ? 0 : _MacroK; if (_UseUV > 0.5) mc = half3(0.5, 0.5, 0.5);
                col *= lerp(1, 0.78 + 0.44 * mc.r, macroK); half gloss = saturate(k.a - (0.30 * mc.g - 0.15) * macroK);
                // snow: on the plate's ledges (Art's rule), and where the face points up
                half ledge = saturate((mc.b + 0.35 * k.g - 0.82) * 9) * k.g * saturate(_Snow * 2);
                half up = saturate((0.55 * smoothstep(_SnowUp, _SnowUp + 0.2, n.y) + k.b - 0.93 - 0.55 * (1 - _Snow)) * 12) * step(0.001, _Snow); // at 1 Art's rule; less snow draws back to patches
                half snow = max(ledge, up);
                col = lerp(col, _SnowCol.rgb, snow); nt = normalize(lerp(nt, half3(0, 0, 1), snow * 0.8));

                InputData d = (InputData)0; d.positionWS = i.ws; d.positionCS = i.cs; d.normalWS = normalize(i.u * nt.x + i.v * nt.y + n * nt.z); d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                d.shadowCoord = TransformWorldToShadowCoord(i.ws); d.fogCoord = InitializeInputDataFog(float4(i.ws, 1), i.fog); d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs); d.bakedGI = SampleSH(d.normalWS); d.shadowMask = half4(1, 1, 1, 1);
                SurfaceData s = (SurfaceData)0; s.albedo = col; s.metallic = k.r * (1 - snow); s.smoothness = lerp(gloss, 0.05, snow); s.normalTS = nt; s.occlusion = 1; s.alpha = 1;
                half4 c = UniversalFragmentPBR(d, s);
                // the day air, as bare ground takes it: the surface keeps its own ratio against flat snow, but rises with the day
                half share = _GE_Wx.a * _DayAir;
                if (share > 0)
                {
                    const half3 lum = half3(0.2126, 0.7152, 0.0722); Light l = GetMainLight();
                    half flat_ = dot(_SnowCol.rgb * (l.color * saturate(l.direction.y) + SampleSH(half3(0, 1, 0))), lum);
                    half have = dot(c.rgb, lum); half rel = clamp(have / max(1e-3, flat_), 0, 1.25);
                    half3 hue = c.rgb / max(1e-3, have) * dot(_GE_Wx.rgb, lum);            // its own colour kept, half way to the air's
                    c.rgb = lerp(c.rgb, lerp(hue, _GE_Wx.rgb, 0.5) * rel, share);
                }
                c.rgb = MixFog(c.rgb, d.fogCoord); return half4(c.rgb, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            float4 vert (A a) : SV_POSITION
            {
                float3 ws = TransformObjectToWorld(a.p.xyz), n = TransformObjectToWorldNormal(a.n);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 ld = normalize(_LightPosition - ws);
            #else
                float3 ld = _LightDirection;
            #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(ws, n, ld)));
            }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert (A a) : SV_POSITION { return TransformObjectToHClip(a.p.xyz); }
            half4 frag (float4 cs : SV_POSITION) : SV_Target { return cs.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert (A a) { V o; o.cs = TransformObjectToHClip(a.p.xyz); o.n = TransformObjectToWorldNormal(a.n); return o; }
            half4 frag (V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
