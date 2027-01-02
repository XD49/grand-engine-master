using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // WHERE THE NEXT STRIKE LANDS, SEEN BEFORE IT LANDS. A STAND-IN for Art: a ring on the snow as wide as the strike, and a second one that grows out from the hammer and meets it on the moment. The snow on the ring trembles.
    public sealed class StrikeRing
    {
        const int Around = 64, Out = 7; const float Over = 0.07f, PulseShownS = 1.1f;
        readonly LineRenderer edge, grows; readonly Func<Vector3, float, float> ground; readonly float[] heights = new float[Around * Out]; readonly Vector3[] pts = new Vector3[Around]; Vector3 at; float radius = -1f, puffT; static Material mat;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => mat = null;
        public bool On { get; private set; } public StrikeKind Kind { get; private set; } public float RadiusM => radius;
        public StrikeRing(Transform on, Func<Vector3, float, float> groundAt) { ground = groundAt; edge = Line(on, "strike ring"); grows = Line(on, "strike ring grows"); }
        internal static LineRenderer Line(Transform on, string name, int points = Around)
        {
            if (!mat)
            {
                var t = new Texture2D(1, 32, TextureFormat.RGBA32, false) { name = "soft band", wrapMode = TextureWrapMode.Clamp }; var px = new Color32[32]; for (int i = 0; i < 32; i++) { float u = Mathf.Abs((i + 0.5f) / 16f - 1f); px[i] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(1.3f * (1f - u * u)))); } t.SetPixels32(px); t.Apply(false, true);
                mat = new Material(CraneVitals.Soft) { name = "strike ring" }; mat.SetTexture("_BaseMap", t);
            }
            var g = new GameObject(name); g.transform.SetParent(on, false); g.transform.rotation = Quaternion.Euler(90f, 0f, 0f); var l = g.AddComponent<LineRenderer>(); l.alignment = LineAlignment.TransformZ; l.useWorldSpace = true; l.loop = true; l.positionCount = points; l.sharedMaterial = mat; l.textureMode = LineTextureMode.Stretch; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.receiveShadows = false; l.enabled = false; return l;
        }
        /// <summary>Once a frame. mark: the strike that is coming, null = none</summary>
        public void Step(float dt, StrikeMark? mark)
        {
            On = mark.HasValue && (mark.Value.Kind != StrikeKind.Pulse || mark.Value.LeftS <= PulseShownS); edge.enabled = grows.enabled = On; if (!On) return; var m = mark.Value; Kind = m.Kind;
            if (Mathf.Abs(radius - m.RadiusM) > 0.01f || (at - m.At).sqrMagnitude > 1e-4f) Feel(m.At, m.RadiusM); // the land under it, once: the hammer stands still
            float shown = m.Kind == StrikeKind.Pulse ? Mathf.Min(PulseShownS, m.WholeS) : m.WholeS, k = 1f - Mathf.Clamp01(m.LeftS / Mathf.Max(0.05f, shown)); bool big = m.Kind == StrikeKind.Charged; float a = (big ? 0.55f : 0.3f) + 0.4f * k;
            Draw(edge, 1f, big ? 0.3f : 0.16f, new Color(1f, 0.25f, 0.08f, a)); Draw(grows, Mathf.Max(0.05f, k), 0.1f + 0.2f * k, new Color(1f, 0.45f, 0.15f, a * 0.8f));
            for (puffT += dt * (big ? 14f + 46f * k : 10f); puffT >= 1f; puffT -= 1f) FightBits.Burst(FightBits.Puff.Snow, Place(UnityEngine.Random.Range(0, Around), big ? UnityEngine.Random.Range(0.3f, 1f) : 1f), Vector3.up, 1, 0.8f + 1.4f * k, 0.05f, 0.3f, 0.5f);
        }
        void Feel(Vector3 centre, float r) { at = centre; radius = r; for (int i = 0; i < Around; i++) for (int j = 0; j < Out; j++) { var p = at + Way(i) * (r * j / (Out - 1)); heights[i * Out + j] = ground(p, 1.5f); } }
        static Vector3 Way(int i) { float a = i * Mathf.PI * 2f / Around; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        Vector3 Place(int i, float share) { float x = Mathf.Clamp01(share) * (Out - 1); int j = Mathf.Min((int)x, Out - 2); var p = at + Way(i) * (radius * share); p.y = Mathf.Lerp(heights[i * Out + j], heights[i * Out + j + 1], x - j) + Over; return p; }
        void Draw(LineRenderer l, float share, float wide, Color c) { for (int i = 0; i < Around; i++) pts[i] = Place(i, share); l.SetPositions(pts); l.widthMultiplier = wide; l.startColor = l.endColor = c; }
    }

    /// <summary>A push that leaves him on his feet: he slides that far over a third of a second. He goes as his walk does, so a wall stops him and he follows the ground</summary>
    public sealed class Shove : MonoBehaviour
    {
        const float S = 0.3f; CharacterController cc; Vector3 way; float m, t = S; public float Moved { get; private set; } public int Times { get; private set; }
        public void Begin(Vector3 dir, float metres) { if (!cc) cc = GetComponent<CharacterController>(); dir.y = 0f; way = dir.normalized; m = metres; t = 0f; Moved = 0f; Times++; }
        void Update()
        {
            if (t >= S || !cc || !cc.enabled) return; float Gone(float x) { x = Mathf.Clamp01(x / S); return m * x * (2f - x); } float was = Gone(t); t += Time.deltaTime; var p = transform.position; cc.Move(way * (Gone(t) - was) + (cc.isGrounded ? Vector3.down * 2f * Time.deltaTime : Vector3.zero)); p = transform.position - p; p.y = 0f; Moved += p.magnitude;
        }
    }
}
