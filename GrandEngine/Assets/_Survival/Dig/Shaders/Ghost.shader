// S0-DIG: the see-through ghost of what a tool or a piece will change. Unlit vertex colour x tint, alpha blended, no depth write.
// Drawn with a little depth offset so a patch laid on the ground shows on top of it; a second pass draws what is hidden
// behind the ground faintly (so a pit's ghost still reads when the brush is past a ridge).
Shader "GE/Survival/Ghost"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Hidden ("Hidden share", Range(0,1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint; half _Hidden;
        CBUFFER_END
        struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
        struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; };
        Varyings vert (Attributes a)
        {
            Varyings o; o.positionCS = TransformObjectToHClip(a.positionOS.xyz); o.color = a.color * _Tint; return o;
        }
        ENDHLSL

        Pass
        {
            Name "Hidden"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest Greater Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (Varyings i) : SV_Target { return half4(i.color.rgb, i.color.a * _Hidden); }
            ENDHLSL
        }
        Pass
        {
            Name "Visible"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest LEqual Cull Off Offset -1, -4
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag (Varyings i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
