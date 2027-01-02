using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // WHERE A ROLLER WILL COME DOWN, seen from the start of its spin until it lands; it goes with the player while it spins and stands still once the roller is in the air: the same red ring on the snow as the Shepherd's strikes, as wide as its landing hurts, and one that grows out and meets it on the moment. A STAND-IN for Art.
    // One for a whole scene: make it once, call Step(SwarmMoves.Marks) each frame after the rollers' own step.
    public sealed class RollerMarks
    {
        const int Around = 40; const float Over = 0.06f; sealed class One { public LineRenderer Edge, Grows; public readonly float[] Rim = new float[Around]; public float Mid, RadiusM; public Vector3 At = Vector3.one * 1e6f, Felt = Vector3.one * 1e6f; }
        readonly Transform on; readonly Func<Vector3, float, float> ground; readonly List<One> all = new List<One>(); readonly Vector3[] pts = new Vector3[Around];
        public RollerMarks(Transform parent, Func<Vector3, float, float> groundAt) { on = parent; ground = groundAt; } public int Shown { get; private set; }
        public void Step(IReadOnlyList<SwarmMoves.LockMark> marks)
        {
            Shown = marks.Count; while (all.Count < marks.Count) all.Add(new One { Edge = StrikeRing.Line(on, "roller's mark", Around), Grows = StrikeRing.Line(on, "roller's mark grows", Around) });
            for (int i = 0; i < all.Count; i++)
            {
                var o = all[i]; o.Edge.enabled = o.Grows.enabled = i < marks.Count; if (i >= marks.Count) continue; var m = marks[i]; float k = 1f - Mathf.Clamp01(m.LeftS / Mathf.Max(0.05f, m.WholeS));
                // the land under it is felt again each 25 cm it has gone, and once more where it stops: 41 casts
                bool moves = (o.At - m.At).sqrMagnitude > 1e-5f; float off = (o.Felt - m.At).sqrMagnitude; o.At = m.At;
                if (off > 0.0625f || !moves && off > 1e-5f || Mathf.Abs(o.RadiusM - m.RadiusM) > 0.01f) { o.Felt = m.At; o.RadiusM = m.RadiusM; o.Mid = ground(m.At, 1f); for (int j = 0; j < Around; j++) o.Rim[j] = ground(m.At + Way(j) * m.RadiusM, 1f); }
                Draw(o, o.Edge, 1f, 0.1f, new Color(1f, 0.25f, 0.08f, 0.35f + 0.45f * k)); Draw(o, o.Grows, Mathf.Max(0.05f, k), 0.05f + 0.09f * k, new Color(1f, 0.45f, 0.15f, 0.3f + 0.4f * k));
            }
        }
        static Vector3 Way(int i) { float a = i * Mathf.PI * 2f / Around; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        void Draw(One o, LineRenderer l, float share, float wide, Color c) { for (int j = 0; j < Around; j++) { var p = o.At + Way(j) * (o.RadiusM * share); p.y = Mathf.Lerp(o.Mid, o.Rim[j], share) + Over; pts[j] = p; } l.SetPositions(pts); l.widthMultiplier = wide; l.startColor = l.endColor = c; }
    }
}
