// 12-09 (Lead): the ring 1 dusk sky. The flat clear colour read near-black above the horizon, darker than the fogged far ground.
// This sky is the render fog colour (unity_FogColor, the same value the fogged ground melts into) at the horizon, and only a
// little darker overhead: x _Top, reached at _Band of the way up. Set by IsoCamera.Fog under the dusk (ring1_dusk_sky_top/band).
Shader "GrandEngine/DuskSky"
{
    Properties
    {
        _Top ("Overhead x", Range(0, 1)) = 0.8
        _Band ("Band", Range(0.05, 1)) = 0.6
        _Hold ("LOOK-1: fog colour held this far up (0 = as before)", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Top, _Band, _Hold;
            struct A { float4 positionOS : POSITION; };
            struct V { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };
            V vert(A a) { V o; o.positionCS = TransformObjectToHClip(a.positionOS.xyz); o.dir = a.positionOS.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float up = saturate((normalize(i.dir).y - _Hold) / _Band); // LOOK-1: _Hold > 0 keeps the horizon band the fog colour
                return half4(unity_FogColor.rgb * lerp(1.0, _Top, smoothstep(0, 1, up)), 1);
            }
            ENDHLSL
        }
    }
}
