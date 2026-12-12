// COLD-1: the frost on the screen from Art's ice overlay. Ice shows where growth >= 1 - amount (Art's rule), the edge softened
// over _Soft so it grows without popping. Growth: white = the first to frost (the edges), the centre 0 = never covered.
// Drawn in OnGUI with Graphics.DrawTexture (screen space, no depth).
Shader "Hidden/GE/Survival/ColdFrost"
{
    Properties
    {
        _MainTex ("Ice colour (RGBA)", 2D) = "white" {}
        _Growth ("Growth mask (grey)", 2D) = "black" {}
        _Amount ("Amount 0..1", Range(0, 1)) = 0
        _Soft ("Edge softness", Range(0.001, 0.3)) = 0.06
        _Alpha ("Fade", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Growth; float _Amount, _Soft, _Alpha;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            half4 frag(v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv); float g = tex2D(_Growth, i.uv).r;
                float lo = 1.0 - _Amount;
                // g == 0 (the centre) never shows, whatever the amount
                float a = smoothstep(lo - _Soft * 0.5, lo + _Soft * 0.5, g) * step(0.001, g) * step(0.001, _Amount);
                return half4(c.rgb, c.a * a * _Alpha);
            }
            ENDCG
        }
    }
}
