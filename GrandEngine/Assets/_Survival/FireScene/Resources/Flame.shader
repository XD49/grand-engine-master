// FLAME LOOK (Coder 4, 2026-12-11): the fire's tongues and its glow. Unlit, textured, tinted per renderer (_Color by property
// block), alpha-blended (tongues) or additive (glow) by the material's blend factors. It lets part of the scene's linear fog
// through (_Pierce): a fire is the brightest thing in a blizzard and the eye finds it before the snow around it, so at 10 m in a
// 1-14 m fog the flame still reads while the drifts beside it are gone. _Pierce 0 = fogged like everything else.
// In a Resources folder so Shader.Find finds it in a build too.
Shader "GE/Survival/Flame"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Pierce ("Fog let through (0..1)", Range(0, 1)) = 0.5
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst", Float) = 10
        _Add ("Additive (fog fades to black)", Float) = 0
        _Scatter ("Air that eats light (0 clear .. 1 snowfall): no fog let through past 12-37 m", Range(0, 1)) = 0
        _Soft ("Depth fade where the card meets the wood and snow, m (0 = off)", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off Blend [_SrcBlend] [_DstBlend]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_ST; half4 _Color; float _Pierce, _Add, _Scatter, _Soft;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float dist : TEXCOORD1; float4 sp : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.dist = length(UnityObjectToViewPos(v.vertex.xyz)); o.sp = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.sp.z); return o;
            }
            half4 frag(v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv) * _Color;
                // FIRE-VIEW-W 2: soft where the card cuts into the wood or the snow (no hard line), as in FlameBody
                if (_Soft > 0) { float scene = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.sp))); c.a *= saturate((scene - i.sp.z) / _Soft); }
                float f = 1;
                #if defined(FOG_LINEAR)
                    f = saturate(i.dist * unity_FogParams.z + unity_FogParams.w);
                #elif defined(FOG_EXP) || defined(FOG_EXP2)
                    f = saturate(exp2(-i.dist * unity_FogParams.y));
                #endif
                // NIGHT-GLOW: in snowfall or fog the let-through fades from 12 m to 37 m, so the air hides a far fire (near: as before)
                f = lerp(f, 1, _Pierce * lerp(1, saturate(1 - (i.dist - 12) / 25), _Scatter));
                c.rgb = _Add > 0.5 ? c.rgb * c.a * f : lerp(unity_FogColor.rgb, c.rgb, f);
                return c;
            }
            ENDCG
        }
    }
}
