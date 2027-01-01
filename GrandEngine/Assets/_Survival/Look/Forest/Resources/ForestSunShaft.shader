// look.day_haze, THE SUN'S RAYS (Coder 7): the classic cheap way. Pass 0 marks, on a half-size picture, where bright far fog or sky shows with nothing near in front of
// it, brightest round the sun's place. Pass 1 smears that picture along the line from each pixel to the sun's place; run three times, each eight times finer, it is
// one smooth smear of 512 steps. Where a trunk stands in the way the smear stays dark behind it: many thin rays fanning out from the sun between the trunks.
// Screen-space: only what is on the screen casts. Read by ForestAirVeil as _GEF_ShaftTex.
Shader "GE/Survival/Look/ForestSunShaft"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        float4 _GEF_RaySun;   // xy = the sun's place on the screen (0..1, may lie outside), z = 1 / fog end, w = width over height
        float4 _GEF_RayPrm;   // x = how far round the sun's place the fog is bright (screen heights), y = this pass's span (share of the way to the sun)
        ENDHLSL
        Pass
        {
            Name "Mask"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target
            {
                float raw = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_PointClamp, i.texcoord, 0).r;
                float ez = LinearEyeDepth(raw, _ZBufferParams);
                half open = smoothstep(0.3, 0.8, ez * _GEF_RaySun.z);                         // far fog or sky: lit air shows here. A near thing: dark
                float2 dv = (i.texcoord - _GEF_RaySun.xy) * float2(_GEF_RaySun.w, 1.0);        // THE SOURCE is the bright fog round the sun's place, not all the fog: so streaks run out from that one point and fade with distance from it
                open *= exp(-dot(dv, dv) / max(1e-4, _GEF_RayPrm.z * _GEF_RayPrm.z));
                return half4(open, 0, 0, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Smear"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target
            {
                float2 to = _GEF_RaySun.xy - i.texcoord; to *= min(1.0, _GEF_RayPrm.x / max(1e-4, length(to * float2(_GEF_RaySun.w, 1.0)))) * (_GEF_RayPrm.y / 8.0); half s = 0; // never farther than so many screen heights: a trunk's streak stays strong
                for (int k = 0; k < 8; k++) s += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, i.texcoord + to * k, 0).r;
                return half4(s * 0.125, 0, 0, 1);
            }
            ENDHLSL
        }
    }
}
