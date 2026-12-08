// BASE-0b: the home fire's glow, seen from far off in the dusk. A soft round additive spot on a quad that faces the camera.
// No scene fog on purpose: the game fades it by distance itself (ring1_fire_light_glow_far_m), so the fire reads at 40 m.
Shader "GrandEngine/FireGlow"
{
    Properties { _Color ("Colour (a = strength)", Color) = (1, 0.5, 0.15, 1) }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend One One ZWrite Off Cull Off ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Color;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy * 2 - 1; return o; }
            half4 frag(v2f i) : SV_Target
            {
                half r = saturate(1 - length(i.uv));
                half a = r * r * (0.3 + 0.7 * r * r * r); // a wide soft halo and a hot middle
                return half4(_Color.rgb * _Color.a * a, 1);
            }
            ENDCG
        }
    }
}
