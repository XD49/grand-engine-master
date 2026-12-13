// COLD-1 (5): frost on the player's body. v05 (Art, director 13 Dec: "first pass", capped at the 60 % look, readable from 10 %).
// Drawn as an extra pass over the body's own material: Art's rime (albedo, normal, roughness) laid on where it has grown, lit by the
// scene like the suit (sun, sky, shadows, the flashlight and the fire), alpha = how much rime is there (crisp 0.04 edge).
//   _S: the shader number after Art's 5-point curve (ColdBodyFrost; 0 = none, 0.60 = the cap, never above).
//   Growth: each area of the suit starts on its own (Body A's priority map in UV0: R area, G breath zone), facing up helps;
//   the rime's growth texture cuts it into patches. Rime textures are triplanar in the body's BIND-POSE space (UV5 = position,
//   UV6 = normal, filled by ColdBodyFrost), tile ~0.17 m, so the patches stick to the suit as it moves. Never the body's own UVs
//   (the Tripo atlas is cut into tiny islands).
Shader "GE/Survival/BodyFrost"
{
    Properties
    {
        _S ("Frost (shader number, 0..0.6)", Float) = 0
        _RimeAlbedo ("Rime colour (sRGB)", 2D) = "white" {}
        _RimeNormal ("Rime normal (OpenGL)", 2D) = "bump" {}
        _RimeRough ("Rime roughness", 2D) = "white" {}
        _RimeGrow ("Rime growth threshold", 2D) = "gray" {}
        _FrostPrio ("Body priority (UV0: R area, G breath)", 2D) = "black" {}
        _Tile ("Tiles per metre (6 = ~0.17 m)", Float) = 6
        _ObjScale ("Metres per mesh unit", Float) = 1
        _NormalStrength ("Rime normal strength", Float) = 1.2
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-50" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "BodyFrost"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back ZWrite Off ZTest LEqual Offset -1, -1
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_RimeAlbedo); SAMPLER(sampler_RimeAlbedo);
            TEXTURE2D(_RimeNormal); SAMPLER(sampler_RimeNormal);
            TEXTURE2D(_RimeRough); SAMPLER(sampler_RimeRough);
            TEXTURE2D(_RimeGrow); SAMPLER(sampler_RimeGrow);
            TEXTURE2D(_FrostPrio); SAMPLER(sampler_FrostPrio);
            CBUFFER_START(UnityPerMaterial)
                float4 _RimeAlbedo_ST, _RimeNormal_ST, _RimeRough_ST, _RimeGrow_ST, _FrostPrio_ST;
                float _S, _Tile, _ObjScale, _NormalStrength;
            CBUFFER_END

            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float3 bindPos : TEXCOORD5; float3 bindN : TEXCOORD6; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 nW : TEXCOORD1; float2 uv : TEXCOORD2; float3 bp : TEXCOORD3; float3 bn : TEXCOORD4; float fog : TEXCOORD5; };

            V vert(A a)
            {
                V o; float3 p = a.pos.xyz + a.n * (0.002 / max(_ObjScale, 1e-4));
                o.ws = TransformObjectToWorld(p); o.cs = TransformWorldToHClip(o.ws); o.nW = TransformObjectToWorldNormal(a.n); o.uv = a.uv;
                // no bind channels (another mesh): the skinned position (the patches then slide a little as it moves)
                bool bind = dot(a.bindN, a.bindN) > 0.01;
                o.bp = (bind ? a.bindPos : a.pos.xyz) * _ObjScale; o.bn = bind ? a.bindN : a.n;
                o.fog = ComputeFogFactor(o.cs.z); return o;
            }

            float3 TriW(float3 n) { float3 w = pow(abs(n), 4); return w / max(w.x + w.y + w.z, 1e-4); }
            #define TRI(T, S, p, w) (SAMPLE_TEXTURE2D(T, S, (p).zy) * (w).x + SAMPLE_TEXTURE2D(T, S, (p).xz) * (w).y + SAMPLE_TEXTURE2D(T, S, (p).xy) * (w).z)

            // the rime's normal in bind space (whiteout blend per axis), then turned onto the skinned world normal by the shortest arc
            float3 RimeNormal(float3 p, float3 w, float3 bn, float3 nW)
            {
                float3 tx = UnpackNormalScale(SAMPLE_TEXTURE2D(_RimeNormal, sampler_RimeNormal, p.zy), _NormalStrength);
                float3 ty = UnpackNormalScale(SAMPLE_TEXTURE2D(_RimeNormal, sampler_RimeNormal, p.xz), _NormalStrength);
                float3 tz = UnpackNormalScale(SAMPLE_TEXTURE2D(_RimeNormal, sampler_RimeNormal, p.xy), _NormalStrength);
                float3 nx = float3(tx.xy + bn.zy, abs(tx.z) * bn.x), ny = float3(ty.xy + bn.xz, abs(ty.z) * bn.y), nz = float3(tz.xy + bn.xy, abs(tz.z) * bn.z);
                float3 nb = normalize(nx.zyx * w.x + ny.xzy * w.y + nz.xyz * w.z);
                float3 v = cross(bn, nW); float c = dot(bn, nW);
                if (c < -0.999) return nW;
                return normalize(nb + cross(v, nb) + cross(v, cross(v, nb)) / (1 + c));
            }

            half4 frag(V i) : SV_Target
            {
                clip(_S - 1e-4);
                float3 nW = normalize(i.nW), bn = normalize(i.bn);
                float4 pr = SAMPLE_TEXTURE2D(_FrostPrio, sampler_FrostPrio, i.uv);
                float P = saturate(pr.r + 0.25 * max(nW.y, 0));
                float g = saturate((_S - 0.75 * (1 - P)) / 0.35);
                g = max(g, saturate(4 * _S) * pr.g);
                float3 p = i.bp * _Tile, w = TriW(bn);
                float th = TRI(_RimeGrow, sampler_RimeGrow, p, w).r;
                float cov = saturate((g - th + 0.02) * 25);
                clip(cov - 0.002);

                SurfaceData s = (SurfaceData)0;
                s.albedo = TRI(_RimeAlbedo, sampler_RimeAlbedo, p, w).rgb; s.smoothness = 1 - TRI(_RimeRough, sampler_RimeRough, p, w).r;
                s.metallic = 0; s.occlusion = 1; s.alpha = cov; s.normalTS = float3(0, 0, 1);
                InputData d = (InputData)0;
                d.positionWS = i.ws; d.normalWS = RimeNormal(p, w, bn, nW); d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                d.shadowCoord = TransformWorldToShadowCoord(i.ws); d.fogCoord = i.fog; d.bakedGI = SampleSH(d.normalWS);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs); d.shadowMask = half4(1, 1, 1, 1);
                half4 c = UniversalFragmentPBR(d, s);
                c.rgb = MixFog(c.rgb, i.fog); c.a = cov; return c;
            }
            ENDHLSL
        }
    }
}
