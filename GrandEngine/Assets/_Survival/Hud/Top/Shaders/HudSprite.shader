Shader "GE/HUD/Sprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Picture", 2D) = "white" {}
        _Behind ("The world behind", Float) = 0.65
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "HudMix.hlsl"
            sampler2D _MainTex;
            float _Behind;
            struct V { float4 at : SV_POSITION; float4 tint : COLOR; float2 uv : TEXCOORD0; };
            V vert(appdata_full i)
            {
                V o;
                o.at = UnityObjectToClipPos(i.vertex);
                o.tint = float4(HudScreen(i.color.rgb), i.color.a);
                o.uv = i.texcoord.xy;
                return o;
            }
            float4 frag(V i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv);
                float a = c.a * i.tint.a;
                return HudMix(HudScreen(c.rgb) * i.tint.rgb * a, a, _Behind);
            }
            ENDHLSL
        }
    }
}
