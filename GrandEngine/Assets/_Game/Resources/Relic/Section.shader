// X-ray section cut for the relic arms (URP). Everything on the positive side of _Plane is cut away;
// the inside faces that the cut exposes are drawn in _CapColor, so the part reads as solid steel sliced open.
// _Plane = (world normal xyz, w): a point p is removed when dot(p, normal) + w > 0.
Shader "GrandEngine/Section"
{
    Properties
    {
        _BaseColor ("Steel", Color) = (0.42, 0.43, 0.47, 1)
        _CapColor ("Cut face", Color) = (0.78, 0.36, 0.16, 1)
        _Plane ("Cut plane", Vector) = (1, 0, 0, 0)
        _Gloss ("Gloss", Range(0, 1)) = 0.35
        _Axis ("Box axis (along the arm)", Vector) = (0, 0, -1, 0)
        _Range ("Box: axis min/max, height min/max", Vector) = (-100000, 100000, -100000, 100000)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _CapColor;
                float4 _Plane;
                float _Gloss;
                float4 _Axis;
                float4 _Range;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                return o;
            }

            half4 frag(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                // cut away the plane's positive side, only inside the box (F camera v2: the active face's corridor; the default box is endless)
                float along = dot(i.positionWS, _Axis.xyz);
                bool inBox = along > _Range.x && along < _Range.y && i.positionWS.y > _Range.z && i.positionWS.y < _Range.w;
                clip(inBox ? -(dot(i.positionWS, _Plane.xyz) + _Plane.w) : 1.0);
                bool front = IS_FRONT_VFACE(face, true, false);
                float3 n = normalize(i.normalWS) * (front ? 1.0 : -1.0);
                float3 albedo = front ? _BaseColor.rgb : _CapColor.rgb;
                Light L = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float atten = L.shadowAttenuation * L.distanceAttenuation;
                float nl = saturate(dot(n, L.direction));
                float3 v = normalize(GetWorldSpaceViewDir(i.positionWS));
                float3 h = normalize(L.direction + v);
                float spec = pow(saturate(dot(n, h)), 8.0 + _Gloss * 64.0) * _Gloss * (front ? 1.0 : 0.3);
                float3 c = albedo * (SampleSH(n) + L.color * nl * atten) + L.color * spec * atten;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
