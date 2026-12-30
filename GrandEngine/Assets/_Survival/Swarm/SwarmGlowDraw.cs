using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // ICE-BLUE ring: draws every blue ring and glow asked for this frame (SwarmGlow.Ring), all in one instanced draw, no light. Made by the first
    // one asked for; with the switch off nobody asks, so it is never made.
    [DefaultExecutionOrder(32000)]
    public sealed class SwarmGlowDraw : MonoBehaviour
    {
        const int Most = 500; static SwarmGlowDraw one; static readonly List<Matrix4x4> at = new List<Matrix4x4>(); static readonly List<Vector4> how = new List<Vector4>(), tint = new List<Vector4>(); static readonly List<Transform> on = new List<Transform>();
        static readonly int tintId = Shader.PropertyToID("_Tint"), nearId = Shader.PropertyToID("_Near"), howId = Shader.PropertyToID("_How");
        Mesh card; Material mat; RenderParams rp; readonly Vector4[] part = new Vector4[Most];
        public static bool Made => one; public static int Drawn { get; private set; } public static float Ms { get; private set; } // read-outs: how many last frame, and the time it took, ms
        public static readonly List<Matrix4x4> Last = new List<Matrix4x4>(); // read-out: the balls of the last frame
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { one = null; Empty(); Last.Clear(); Drawn = 0; Ms = 0f; }
        static void Empty() { at.Clear(); how.Clear(); tint.Clear(); on.Clear(); }
        /// <summary>follow: the ball is read from this at the end of the frame (it moves with his body), else ball</summary>
        internal static void Add(in Matrix4x4 ball, Transform follow, Vector4 h, Vector4 c)
        {
            if (!one) { Empty(); one = new GameObject("blue rings (ICE-BLUE)").AddComponent<SwarmGlowDraw>(); }
            at.Add(ball); on.Add(follow); how.Add(h); tint.Add(c);
        }
        void Awake()
        {
            card = new Mesh { name = "glow card", vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) }, triangles = new[] { 0, 2, 1, 0, 3, 2 } };
            mat = new Material(Resources.Load<Shader>("SwarmGlowRing")) { enableInstancing = true };
            rp = new RenderParams(mat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, matProps = new MaterialPropertyBlock() };
        }
        void LateUpdate()
        {
            var sw = Stopwatch.StartNew(); int n = at.Count; float far = 0f; for (int i = 0; i < n; i++) { if (on[i]) at[i] = on[i].localToWorldMatrix; far = Mathf.Max(far, how[i].z); } Drawn = n; Last.Clear(); Last.AddRange(at);
            if (n > 0)
            {
                var b = new Bounds(at[0].GetPosition(), Vector3.zero); foreach (var m in at) b.Encapsulate(m.GetPosition()); b.Expand(2f * far); rp.worldBounds = b; rp.matProps.SetVector(nearId, new Vector4(SwarmGlow.NearM, SwarmGlow.NearSize, SwarmGlow.NearBright, 0f));
                for (int i = 0; i < n; i += Most) { int k = Mathf.Min(Most, n - i); how.CopyTo(i, part, 0, k); rp.matProps.SetVectorArray(howId, part); tint.CopyTo(i, part, 0, k); rp.matProps.SetVectorArray(tintId, part); Graphics.RenderMeshInstanced(rp, card, 0, at, k, i); }
                Empty();
            }
            Ms = (float)sw.Elapsed.TotalMilliseconds;
        }
        void OnDestroy() { if (mat) Destroy(mat); if (card) Destroy(card); }
    }
}
