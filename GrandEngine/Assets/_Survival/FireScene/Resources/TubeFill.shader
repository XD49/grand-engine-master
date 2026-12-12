// COLD-1 (5) v2: the warmth tube's amber fill, drawn again after the post (ColdBodyFrost.FillAfterPost), so the cold grade's
// saturation drain never turns it pale. Matrices come in from the camera (_VP) and the fill (_M). Lit by the day's light (_Lit)
// and the sun's angle, plus a faint glow of its own (_Glow); depth-tested against the scene, so whatever is in front still hides it.
Shader "Hidden/GE/Survival/TubeFill"
{
    Properties
    {
        _Amber ("Amber, as shown in full light", Color) = (0.95, 0.5, 0.08, 1)
        _Lit ("Light on it (0..1)", Float) = 1
        _Glow ("Own glow (share of the amber)", Float) = 0.12
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Overlay" }
        Cull Back ZWrite Off ZTest LEqual
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4x4 _VP, _M; half4 _Amber; float _Lit, _Glow; float4 _MainLightPosition;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = mul(_VP, mul(_M, float4(v.vertex.xyz, 1)));
                o.n = normalize(mul((float3x3)_M, v.normal)); return o;
            }
            half4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.n); float sun = saturate(dot(n, normalize(_MainLightPosition.xyz)));
                float light = _Lit * (0.55 + 0.45 * sun);
                return half4(_Amber.rgb * (light + _Glow), 1);
            }
            ENDCG
        }
    }
}
