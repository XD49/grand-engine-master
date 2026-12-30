// ICE-BLUE ring (the director, 29 Dec): the hot middle of a machine's glow stays white; this lays a blue ring on its edge and a blue glow round it.
// One flat card per glow, turned to the camera here, all glows in one instanced draw. The instance's matrix is the glowing ball's own (a unit
// sphere): its outline as the camera sees it gives the ring's size, also for a flattened ball. SwarmGlow.OverAt is the same sum in C#: change both.
Shader "GE/SwarmGlowRing"
{
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Near; // up close (home, 30 Dec): x up to this far, m (0 = never), y the glow's reach there, z how bright ring and glow are there; from three times as far it is the plain ring again
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _How) // x how strong it glows 0..1, y 1 = it has a front (its z axis) and fades out seen from behind, z how far the glow reaches in ball radii, w the glow's strength
                UNITY_DEFINE_INSTANCED_PROP(float4, _Tint) // the ring's and glow's colour, linear; w the ring's share of the radius (0 = no ring)
            UNITY_INSTANCING_BUFFER_END(Props)
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 k : TEXCOORD1; nointerpolation float2 g : TEXCOORD2; nointerpolation float4 c : TEXCOORD3; };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i);
                float4x4 m = UNITY_MATRIX_M; float3 c = float3(m._m03, m._m13, m._m23), x = float3(m._m00, m._m10, m._m20) * 0.5, y = float3(m._m01, m._m11, m._m21) * 0.5, z = float3(m._m02, m._m12, m._m22) * 0.5;
                float3 to = GetCameraPositionWS() - c; float d = max(length(to), 1e-3); to /= d;
                float3 r = normalize(cross(UNITY_MATRIX_V[1].xyz, to)), u = cross(to, r);
                float rx = length(float3(dot(x, r), dot(y, r), dot(z, r))), ry = length(float3(dot(x, u), dot(y, u), dot(z, u))), rz = length(float3(dot(x, to), dot(y, to), dot(z, to))) * 1.05;
                float4 how = UNITY_ACCESS_INSTANCED_PROP(Props, _How); float nr = _Near.x > 0.0 && UNITY_ACCESS_INSTANCED_PROP(Props, _Tint).w > 0.001 ? 1.0 - smoothstep(_Near.x, _Near.x * 3.0, d) : 0.0; how.z = lerp(how.z, _Near.y, nr); float2 q = i.p.xy * 2.0 * how.z; float k = max(d - rz, 0.05) / d; // the card stands just before the ball, made smaller by as much as it is nearer
                float3 w = c + to * rz + (r * q.x * rx + u * q.y * ry) * k;
                o.g = how.zw; o.c = UNITY_ACCESS_INSTANCED_PROP(Props, _Tint); float front = saturate(dot(normalize(z), to) * 2.5 + 0.5);
                o.p = TransformWorldToHClip(w); o.uv = q; o.k = float3(how.x * lerp(1.0, front, how.y), ComputeFogFactor(o.p.z), nr); return o;
            }
            half4 frag (V i) : SV_Target
            {
                float r = length(i.uv), aa = max(fwidth(r), 1e-4); float t = (FOG_LINEAR || FOG_EXP || FOG_EXP2) ? ComputeFogIntensity(i.k.y) : 1.0; // no fog: all of it; t: the share of light that comes through the air
                float ring = smoothstep(1.0 - i.c.w - aa, 1.0 - i.c.w + aa, r) * (1.0 - smoothstep(1.0 - aa, 1.0 + aa, r)) * i.k.x * saturate(t * 12.0) * saturate(i.c.w * 1000.0); // very far off in fog the ball itself is blue: the ring gives way to it
                float g = saturate((i.g.x - r) / (i.g.x - 1.0)); g = r > 1.0 - aa ? g * g * i.g.y * i.k.x * sqrt(t) * (1.0 - ring) : 0.0; // the air round it glows, so fog takes less of it
                float4 far = float4((i.c.rgb * saturate(2.0 * sqrt(t)) + unity_FogColor.rgb * (1.0 - t)) * ring + i.c.rgb * g, ring);
                // up close: no hard edge. The blue comes up softly over the white middle and is full before the ball's edge (or a very bright ball shines through it, white), then falls
                float over = (r < 1.0 ? smoothstep(1.0 - i.c.w * 1.4, 1.0 - i.c.w * 0.6, r) : 1.0 - smoothstep(1.0, 1.25, r)) * i.k.x, h = saturate((i.g.x - r) / (i.g.x - 1.0)); h = (r < 1.0 ? over : h * h * i.k.x) * _Near.z * sqrt(t);
                return lerp(far, float4(i.c.rgb * h + unity_FogColor.rgb * (1.0 - t) * over, over), i.k.z);
            }
            ENDHLSL
        }
    }
}
