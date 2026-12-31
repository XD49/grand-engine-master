// LOOK-AT-1: pass 0 writes how far the aimed thing is, where the world does not hide it; pass 1 draws a line round that shape
Shader "Hidden/GE/Survival/AimOutline"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D_FLOAT(_World);
        float FarAt(int2 p) { return LinearEyeDepth(LOAD_TEXTURE2D(_World, p).r, _ZBufferParams); }
        ENDHLSL

        Pass
        {
            Name "Shape"
            BlendOp Min
            Blend One One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            float4x4 _VP;
            struct V { float4 pos : SV_POSITION; float far : TEXCOORD0; };
            V Vert(float3 p : POSITION)
            {
                V o;
                o.pos = mul(_VP, mul(UNITY_MATRIX_M, float4(p, 1.0)));
                o.far = o.pos.w;
                return o;
            }
            float Frag(V i) : SV_Target
            {
                clip(FarAt(int2(i.pos.xy)) + 0.03 - i.far); // something of the world is in front here
                return i.far;
            }
            ENDHLSL
        }

        Pass
        {
            Name "Line"
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            TEXTURE2D_FLOAT(_Shape);
            float4 _Line;
            float _Wide;
            float4 Vert(uint id : SV_VertexID) : SV_POSITION { return float4(id == 1 ? 3.0 : -1.0, id == 2 ? 3.0 : -1.0, 0.5, 1.0); }
            float4 Frag(float4 pos : SV_POSITION) : SV_Target
            {
                int2 p = int2(pos.xy);
                if (LOAD_TEXTURE2D(_Shape, p).r < 1e5) discard; // the thing itself stays as it is
                int w = (int)ceil(_Wide);
                float near = 1e6, dist = 1e6;
                for (int y = -w; y <= w; y++)
                for (int x = -w; x <= w; x++)
                {
                    float d = LOAD_TEXTURE2D(_Shape, clamp(p + int2(x, y), 0, int2(_ScreenParams.xy) - 1)).r;
                    if (d > 1e5) continue;
                    near = min(near, d);
                    dist = min(dist, length(float2(x, y)));
                }
                float a = saturate(_Wide + 1.0 - dist);
                if (a <= 0.0 || FarAt(p) < near - 0.3) discard; // no line over a wall or a log in front of it
                return float4(_Line.rgb, _Line.a * a);
            }
            ENDHLSL
        }
    }
}
