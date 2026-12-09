// PLAY3-1 (Coder 3): the build view sees no farther than third person. A flat sheet on the ground round the player, drawn over
// everything (ZTest Always, after the transparents): clear inside _SightR0, the fog's colour by _SightR1 and beyond. Globals set
// each frame by BuildSight: _SightC (the player, xz), _SightR0 / _SightR1 (m, along the ground), _SightCol (the air's colour).
Shader "GrandEngine/SightCover"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+400" "IgnoreProjector" = "True" }
        Pass
        {
            Name "SightCover"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZTest Always ZWrite Off Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _SightC, _SightCol; float _SightR0, _SightR1;
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float d = distance(i.positionWS.xz, _SightC.xz);
                float a = smoothstep(_SightR0, max(_SightR0 + 0.01, _SightR1), d);
                return half4(_SightCol.rgb, a);
            }
            ENDHLSL
        }
    }
}
