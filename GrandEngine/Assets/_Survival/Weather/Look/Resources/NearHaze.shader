Shader "GE/Survival/NearHaze"
{
    // BODY FOG at night (the director 12-13): a flat veil of the fog colour over everything solid (queue after the opaques and the sky,
    // before the particles), so the near air holds a little fog on top of the exp2 far look. Alpha is set by SnowIntensity.
    Properties { _Color ("Colour (a = veil)", Color) = (0, 0, 0, 0) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-100" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "NearHaze"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZTest Always ZWrite Off Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Color; CBUFFER_END
            struct A { float4 v : POSITION; };
            struct V { float4 p : SV_POSITION; };
            V vert(A a) { V o; o.p = float4(a.v.xy * 2, UNITY_NEAR_CLIP_VALUE, 1); return o; }
            half4 frag(V i) : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}
