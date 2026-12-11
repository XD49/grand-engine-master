// FLAKE LOOK (Coder 4, 2026-12-11, NIGHT-FLAKES): the falling snow. Unlit, alpha-blended, fogged. _BaseColor is the air's light
// (set by SnowRig each frame). Firelight: one fire (the nearest to the eye, set by FireView as shader globals) adds orange to the
// flakes near it, falling to nothing at a radius that follows its kW, so a night storm is seen where the fire catches it.
// A flake nearer the eye than _FadeFar fades out (gone at _FadeNear): no screen-size blobs. In a Resources folder for builds.
Shader "GE/Survival/Flake"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
        _BaseColor ("Air light", Color) = (1, 1, 1, 1)
        _FadeNear ("Gone nearer than (m)", Float) = 0.4
        _FadeFar ("Fading from (m)", Float) = 1.5
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _BaseMap; half4 _BaseColor; float _FadeNear, _FadeFar;
            float4 _GE_FlakeFire;      // xyz the fire, w its reach (m); w 0 = no fire
            half4 _GE_FlakeFireColor;  // rgb its light on a flake at the fire (already scaled by night and kW)
            struct appdata { float4 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float dist : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.color = v.color;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz; o.dist = length(UnityObjectToViewPos(v.vertex.xyz)); return o;
            }
            half4 frag(v2f i) : SV_Target
            {
                half4 c = tex2D(_BaseMap, i.uv) * i.color * _BaseColor;
                float k = _GE_FlakeFire.w > 0 ? saturate(1 - distance(i.world, _GE_FlakeFire.xyz) / _GE_FlakeFire.w) : 0;
                c.rgb += _GE_FlakeFireColor.rgb * k * k;
                c.a *= saturate((i.dist - _FadeNear) / max(0.01, _FadeFar - _FadeNear));
                float f = 1;
                #if defined(FOG_LINEAR)
                    f = saturate(i.dist * unity_FogParams.z + unity_FogParams.w);
                #elif defined(FOG_EXP) || defined(FOG_EXP2)
                    f = saturate(exp2(-i.dist * unity_FogParams.y));
                #endif
                c.rgb = lerp(unity_FogColor.rgb, c.rgb, f);
                return c;
            }
            ENDCG
        }
    }
}
