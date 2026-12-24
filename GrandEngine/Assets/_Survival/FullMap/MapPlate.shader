Shader "GE/FullMap/Plate"
{
    // Art's frosted plate, very dark, over the whole screen: it hides the world
    Properties { [PerRendererData] _MainTex ("Plate", 2D) = "black" {} _Normal ("Normal", 2D) = "bump" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Normal;
            float2 _Px;   // the plate's size, px at 1080 high
            float _Night;
            struct V2F { float4 at : SV_POSITION; float2 p : TEXCOORD0; };
            V2F vert(appdata_full i)
            {
                V2F o;
                o.at = UnityObjectToClipPos(i.vertex);
                o.p = (i.texcoord.xy - .5) * _Px;
                return o;
            }
            float3 Lin(float3 c) { return c <= .04045 ? c / 12.92 : pow((c + .055) / 1.055, 2.4); }
            float3 Scr(float3 c) { return c <= .0031308 ? c * 12.92 : 1.055 * pow(c, 1 / 2.4) - .055; }
            float4 frag(V2F i) : SV_Target
            {
                float2 uv = i.p / 640;
                float3 col = pow(Scr(tex2D(_MainTex, uv).rgb), .9), n = UnpackNormal(tex2D(_Normal, uv));
                float light = clamp(.30 + dot(n, float3(-.25, .72, .65)), .12, 1.5), r = length(i.p);
                float rad = r < 600 ? lerp(.35, .62, saturate((r - 500) / 100)) : r < 760 ? lerp(.62, 1, (r - 600) / 160) : lerp(1, .6, saturate((r - 760) / 340));
                float3 c = col * light * rad * (1.12 - .34 * (.5 - i.p.y / 1080)) * lerp(.17, .09, _Night) + 4.0 / 255 * _Night;
                return float4(Lin(saturate(c)), 1);
            }
            ENDHLSL
        }
    }
}
