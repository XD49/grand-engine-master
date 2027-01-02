using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ITS LAMP ON THE MODEL: on the walk it hangs from the end of its neck, before its left shoulder (CraneBody.Hook), and keeps the swing Art's clip has (v13c: a simulation baked to keys; made for the old hook on the right arm). The kicks of the rounds that met it (LampSwing) come on top, and the SUM is kept inside Art's stops: two hinges where it hangs
    // (fore and aft, then to a side) and the yoke that keeps its head level. What is left must also clear the iron. Parts by name, so a later model brings its own place, arm and clips.
    public sealed class CraneLamp
    {
        readonly Transform hinge, head, root, arm; readonly Vector3 pin; readonly float big; readonly (bool boom, Vector3 at, float r)[] balls; readonly float[] own; readonly List<(Transform on, Renderer seen, Vector3[] v, Vector4[] ball, Vector3 middle, float r)> iron = new List<(Transform, Renderer, Vector3[], Vector4[], Vector3, float)>(); readonly Tris near = new Tris(), close = new Tris(), rod = new Tris(); readonly Vector3 middle;
        readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
        /// <summary>A check's numbers. Deg: how far the kicks have it from where the clip has it, now; Most: so far. Stopped: frames the iron held it. Deeper: m it is further in the iron than the clip has it. Over: most degrees past a stop, where the clip itself is inside</summary>
        public float Deg { get; private set; } public float Most, Over; public int Stopped; public float Deeper { get; private set; } public double Ms { get; private set; }  public float Droop { get; private set; }
        /// <summary>In its hinges, degrees, clip and kicks together: ahead (Art's minus), to a side (Art's plus), the yoke (Art's plus)</summary>
        public float Ahead { get; private set; } public float Side { get; private set; } public float Yoke { get; private set; } public float ClipAhead { get; private set; } public float ClipSide { get; private set; }
        public Vector3 Place => head.TransformPoint(middle); /// <summary>A check's: the way its head looks, and its arm from the hinge to the head, in the model's own axes</summary>
        public Vector3 Looks => head.forward; public Vector3 ArmWay => root.InverseTransformDirection((head.position - hinge.position).normalized); public Vector3 Seat => root.InverseTransformPoint(head.position);

        /// <summary>parts: what it may not go through (not the lamp, nor what it hangs on)</summary>
        public CraneLamp(Transform root, Transform hinge, Transform head, Mesh lamp, IEnumerable<(Transform on, Renderer seen, Mesh mesh)> parts)
        {
            this.root = root; this.hinge = hinge; this.head = head; arm = hinge.parent; pin = head.localPosition; var b = lamp.bounds; middle = b.center; var e = b.extents; big = e.magnitude; var l = new List<(bool, Vector3, float)> { (false, middle, 0.2f), (true, pin * 0.6f, 0.05f) }; // its middle, its boom, and 10 places on its own skin, each as far from the others as can be
            var v = lamp.vertices; var far = new float[v.Length]; for (int i = 0; i < v.Length; i++) far[i] = (v[i] - middle).sqrMagnitude; for (int k = 0; k < 10 && v.Length > 0; k++) { int f = 0; for (int i = 1; i < v.Length; i++) if (far[i] > far[f]) f = i; l.Add((false, v[f], Skin)); for (int i = 0; i < v.Length; i++) { float d = (v[i] - v[f]).sqrMagnitude; if (k == 0 || d < far[i]) far[i] = d; } }
            balls = l.ToArray(); own = new float[balls.Length];
            foreach (var p in parts) { var t = p.mesh.vertices; var s = new Vector4[t.Length / 3]; for (int i = 0; i < s.Length; i++) { Vector3 a = t[3 * i], b2 = t[3 * i + 1], c = t[3 * i + 2], m = (a + b2 + c) / 3f; s[i] = new Vector4(m.x, m.y, m.z, Mathf.Sqrt(Mathf.Max((a - m).sqrMagnitude, Mathf.Max((b2 - m).sqrMagnitude, (c - m).sqrMagnitude)))); } iron.Add((p.on, p.seen, t, s, p.mesh.bounds.center, p.mesh.bounds.extents.magnitude)); }
        }
        /// <summary>m: how near its skin may come to the iron, and how much deeper than the clip has it a kick may press it (it rests on the shoulder in the attacks: with nothing at all it could not slide)</summary>
        const float Skin = 0.05f, Press = 0.02f;
        struct Tri { public Vector3 a, b, c, m, n; public float r; }
        sealed class Tris { public Tri[] T = new Tri[512]; public int Count; public void Clear() => Count = 0; public void Add(in Tri t) { if (Count == T.Length) System.Array.Resize(ref T, Count * 2); T[Count++] = t; } }
        static Quaternion Hang(float ahead, float side) => Quaternion.AngleAxis(-ahead, Vector3.right) * Quaternion.AngleAxis(side, Vector3.forward);
        /// <summary>How far ahead of straight down it leans, as a yoke that keeps the head level would follow it</summary>
        float Level(Quaternion hang, ShepherdNumbers n) { var d = root.InverseTransformDirection(arm.TransformDirection(hang * pin)); return Mathf.Clamp(Mathf.Atan2(d.z, -d.y) * Mathf.Rad2Deg, -n.lampHingeYokeDeg, n.lampHingeYokeDeg); }

        /// <summary>After the clip's pose is on the model</summary>
        public void Pose(IShepherdLamp s, ShepherdNumbers n)
        {
            watch.Restart(); Deg = Deeper = 0f; var d0 = hinge.localRotation * pin.normalized; ClipAhead = Ahead = Mathf.Atan2(d0.z, -d0.y) * Mathf.Rad2Deg; ClipSide = Side = Mathf.Asin(Mathf.Clamp(d0.x, -1f, 1f)) * Mathf.Rad2Deg;
            float y0 = Mathf.DeltaAngle(0f, head.localEulerAngles.x), level0 = Level(hinge.localRotation, n), yoke = n.lampHingeYokeDeg; Yoke = y0; float up = Mathf.SmoothStep(0f, 1f, s.LampUp); var o = LampSwing.Of(s.Kicks, s.Clock, n) * (1f - up); /* raised, a round moves the neck (LampHead) */ var clip = hinge.localRotation;
            // broken, the yoke is loose: the head nods down; where the clip has it tipped to its stop already, up
            Droop = s.LampBroken ? LampSwing.Droop(s.LampBrokenS, n) * Mathf.Lerp(1f, -1f, Mathf.InverseLerp(5f, 35f, y0)) : 0f;
            if (o.sqrMagnitude > 1e-4f)
            {
                var w = Vector3.Cross(Vector3.down, new Vector3(o.x, 0f, o.y)); float ahead = LampSwing.Hinge(ClipAhead, -Vector3.Dot(w, arm.right), -n.lampHingeBackDeg, n.lampHingeAheadDeg, n.lampBounce), side = LampSwing.Hinge(ClipSide, Vector3.Dot(w, hinge.forward), -n.lampHingeSideDeg, n.lampHingeSideDeg, n.lampBounce);
                Quaternion At(float x) => Hang(Mathf.Lerp(ClipAhead, ahead, x), Mathf.Lerp(ClipSide, side, x)); float Tip(Quaternion q) => Mathf.Clamp(y0 + Level(q, n) - level0 + Droop, -yoke, yoke);
                float way; var q0 = Quaternion.AngleAxis(Mathf.Clamp(y0 + Droop, -yoke, yoke), Vector3.right); { var q1 = At(1f); Vector3 a = Spot(0, clip, q0), b = Spot(0, q1, Quaternion.AngleAxis(Tip(q1), Vector3.right)), c = Spot(1, clip, q0), d = Spot(1, q1, q0); way = (a - b).magnitude; Near(a, b, big + Skin + way * 0.1f, c, d, 0.1f + way * 0.1f); /* a tenth: how far the arc bows out from the straight line, and more */ } close.Clear(); Far(near, Spot(0, clip, q0), big + Skin, close); own[0] = Mathf.Min(0f, Far(close, Spot(0, clip, q0), big) - balls[0].r) - Press; own[1] = Mathf.Min(0f, Gap(rod, 1, clip, q0)) - Press; for (int i = 2; i < balls.Length; i++) own[i] = Mathf.Min(0f, Gap(close, i, clip, q0)) - Press; float Free(float x) { var q = At(x); return Worst(q, Quaternion.AngleAxis(Tip(q), Vector3.right)); }
                float room = near.Count + rod.Count == 0 ? 1f : LampSwing.Room(Free, Mathf.Clamp(Mathf.CeilToInt(way / 0.07f), 2, 16)); /* no step longer than its skin is thick */ if (room < 1f) Stopped++; var to = At(room); Yoke = Tip(to); Ahead = Mathf.Lerp(ClipAhead, ahead, room); Side = Mathf.Lerp(ClipSide, side, room); hinge.localRotation = to; head.localRotation = Quaternion.AngleAxis(Yoke, Vector3.right); Deg = Vector3.Angle(clip * pin, to * pin); Most = Mathf.Max(Most, Deg); Deeper = Mathf.Max(0f, -Free(room) - 1e-3f);
                if (ClipAhead <= n.lampHingeAheadDeg && ClipAhead >= -n.lampHingeBackDeg) Over = Mathf.Max(Over, Mathf.Max(Ahead - n.lampHingeAheadDeg, -n.lampHingeBackDeg - Ahead)); if (Mathf.Abs(ClipSide) <= n.lampHingeSideDeg) Over = Mathf.Max(Over, Mathf.Abs(Side) - n.lampHingeSideDeg); Over = Mathf.Max(Over, Mathf.Abs(Yoke) - yoke);
            }
            else if (Mathf.Abs(Droop) > 0.01f) { Yoke = Mathf.Clamp(y0 + Droop, -yoke, yoke); head.localRotation = Quaternion.AngleAxis(Yoke, Vector3.right); }
            Raise(s, up > 0f); Neck(s, n);
            Ms = watch.Elapsed.TotalMilliseconds;
        }
        /// <summary>Where the light comes from</summary>
        public Vector3 Lens => lens ? lens.position : Place; public Transform lens; /// <summary>The rule's neck, and its parts here (made by Segments): STAND-IN for the v13c model, which has no neck: a post and four steel segments; on the walk the last two are Art's own lamp arm. Art 2 draws the real one</summary>
        public LampHead Rule; Transform[] seg; Renderer boom, lampSeen; Collider boomIron; bool raised; readonly Vector3[] pts = new Vector3[LampHead.Joints + 1]; public Vector3 JointAt(int k) => pts[k];
        public void Segments(Transform[] parts, Renderer boomSeen, Collider boomCol) { seg = parts; boom = boomSeen; boomIron = boomCol; for (int i = LampHead.Joints / 2; i < seg.Length; i++) seg[i].gameObject.SetActive(false); }
        void Raise(IShepherdLamp s, bool on) { if (on == raised) return; raised = on; if (boom) boom.enabled = !on; if (boomIron) boomIron.enabled = !on; if (seg != null) for (int i = LampHead.Joints / 2; i < seg.Length; i++) seg[i].gameObject.SetActive(on); if (!on) Flinched = 0f; }
        void Neck(IShepherdLamp s, ShepherdNumbers n)
        {
            float k = Mathf.SmoothStep(0f, 1f, s.LampUp / 0.35f); var hungAt = head.position; var hung = head.rotation; var hook = hinge.position; var from = root.TransformPoint(Rule.Root); var p = from; const int J = LampHead.Joints / 2; Vector3 Hung(int i) => i <= J ? Vector3.Lerp(from, hook, i / (float)J) : Vector3.Lerp(hook, hungAt, (i - J) / (float)J); float len = Rule.LongM / LampHead.Joints; // at first it lies where the hanging arm is
            pts[0] = from; for (int i = 0; i < LampHead.Joints; i++) { p += root.rotation * Rule.Way[i] * len; pts[i + 1] = Vector3.Lerp(Hung(i + 1), p, k); }
            for (int i = 0; i < LampHead.Joints && seg != null; i++) { var d = pts[i + 1] - pts[i]; float m = Mathf.Max(0.05f, d.magnitude); seg[i].SetPositionAndRotation(pts[i], Quaternion.FromToRotation(Vector3.up, d / m)); seg[i].localScale = new Vector3(1f, m, 1f); } if (!raised) return;
            var look = root.rotation * Rule.Looks; var level = root.rotation * (Quaternion.AngleAxis(Rule.Aim.x, Vector3.up) * Vector3.forward); var over = Vector3.Cross(look, Vector3.Cross(Vector3.up, level)); head.SetPositionAndRotation(pts[LampHead.Joints], Quaternion.Slerp(hung, Quaternion.LookRotation(look, over) * Quaternion.AngleAxis(-Rule.Tilt, Vector3.forward), k)); var a = Rule.Aim; Flinched = Vector3.Angle(Rule.Looks, LampHead.Of(a)); Droop = s.LampBroken ? Mathf.Asin(Mathf.Clamp(pts[LampHead.Joints - 1].y - pts[LampHead.Joints].y, -len, len) / len) * Mathf.Rad2Deg : 0f;
        }
        /// <summary>Degrees the rounds have its head off its player, now</summary>
        public float Flinched { get; private set; }
        /// <summary>A check's: its own iron stands between its lamp and that place (the lamp and its neck do not count)</summary>
        public bool Shaded(Vector3 to)
        {
            var d = to - Lens; foreach (var h in Physics.RaycastAll(Lens, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore)) { if (!h.transform.IsChildOf(root)) continue; var p = h.collider.GetComponent<CranePart>(); if (p && p.Id != "shepherd_lamp" && !h.collider.name.StartsWith("Lamp_")) return true; } return false;
        }
        /// <summary>A check's: m from its skin (the head, and all of the neck but where it stands) to the nearest iron as it is now, 1 = a metre or more; below 0: inside it</summary>
        public float Free()
        {
            float d = 1f; void Ball(Vector3 c, float r) { Near(c, c, r + 1f, c, c, 0.1f); d = Mathf.Min(d, Far(near, c, r + 1f) - r); } Ball(head.TransformPoint(balls[0].at), balls[0].r); for (int i = 2; i < balls.Length; i++) Ball(head.TransformPoint(balls[i].at), 0f); if (raised) for (int i = 0; i < LampHead.Joints; i++) for (float u = 0.25f; u <= 1f; u += 0.25f) { var c = Vector3.Lerp(pts[i], pts[i + 1], u); if ((c - pts[0]).magnitude > 0.7f) Ball(c, 0.12f); } return d;
        }
        // the triangles it could meet on its way, in the world: those its head passes (a to b), those its boom passes (c to d)
        void Near(Vector3 a, Vector3 b, float headR, Vector3 c, Vector3 d, float rodR)
        {
            near.Clear(); rod.Clear(); var at = (a + b + c + d) * 0.25f; float reach = Mathf.Max((a - at).magnitude, (b - at).magnitude) + headR; foreach (var p in iron)
            {
                if (!p.seen.enabled || (p.on.TransformPoint(p.middle) - at).magnitude > p.r + reach) continue; var m = p.on.localToWorldMatrix; var back = p.on.worldToLocalMatrix; Vector3 la = back.MultiplyPoint3x4(a), ab = back.MultiplyPoint3x4(b) - la, lc = back.MultiplyPoint3x4(c), cd = back.MultiplyPoint3x4(d) - lc; float iab = 1f / Mathf.Max(1e-9f, ab.sqrMagnitude), icd = 1f / Mathf.Max(1e-9f, cd.sqrMagnitude);
                for (int i = 0; i < p.ball.Length; i++)
                {
                    var s = p.ball[i]; bool h = By(s, la, ab, iab, headR), r = By(s, lc, cd, icd, rodR); if (!h && !r) continue;
                    var t = new Tri { a = m.MultiplyPoint3x4(p.v[3 * i]), b = m.MultiplyPoint3x4(p.v[3 * i + 1]), c = m.MultiplyPoint3x4(p.v[3 * i + 2]), m = m.MultiplyPoint3x4(new Vector3(s.x, s.y, s.z)), r = s.w }; t.n = Vector3.Cross(t.b - t.a, t.c - t.a).normalized; if (h) near.Add(t); if (r) rod.Add(t);
                }
            }
        }
        static bool By(Vector4 s, Vector3 a, Vector3 ab, float inv, float reach)
        {
            float x = s.x - a.x, y = s.y - a.y, z = s.z - a.z, k = (x * ab.x + y * ab.y + z * ab.z) * inv, r = s.w + reach; k = k < 0f ? 0f : k > 1f ? 1f : k; x -= ab.x * k; y -= ab.y * k; z -= ab.z * k; return x * x + y * y + z * z < r * r;
        }
        Vector3 Spot(int i, Quaternion hang, Quaternion tip) => hinge.position + arm.TransformDirection(hang * (balls[i].boom ? balls[i].at : pin + tip * balls[i].at));
        // to the nearest iron, m; nothing nearer than most: most. keep: everything that near, for the places on its skin
        static float Far(Tris of, Vector3 at, float most, Tris keep = null)
        {
            float d = most; var all = of.T; for (int i = 0; i < of.Count; i++) { ref var t = ref all[i]; float dx = t.m.x - at.x, dy = t.m.y - at.y, dz = t.m.z - at.z, r = t.r + (keep != null ? most : d); if (dx * dx + dy * dy + dz * dz >= r * r) continue; float flat = dx * t.n.x + dy * t.n.y + dz * t.n.z; if (flat < 0f) flat = -flat; if (flat >= (keep != null ? most : d)) continue; keep?.Add(t); if (flat >= d) continue; d = Mathf.Min(d, Mathf.Sqrt(LampSwing.Apart2(at, t.a, t.b, t.c))); } return d;
        }
        float Gap(Tris of, int i, Quaternion hang, Quaternion tip) => Far(of, Spot(i, hang, tip), balls[i].r + 0.01f) - balls[i].r;
        /// <summary>The least room of all its places against what the clip leaves them; below 0: deeper in the iron than that</summary>
        float Worst(Quaternion hang, Quaternion tip)
        {
            close.Clear(); float d = Far(near, Spot(0, hang, tip), big + Skin, close), w = Mathf.Min(d - balls[0].r - own[0], Gap(rod, 1, hang, tip) - own[1]); if (w < 0f || d >= big + Skin) return w; for (int i = 2; i < balls.Length; i++) { w = Mathf.Min(w, Gap(close, i, hang, tip) - own[i]); if (w < 0f) return w; } return w;
        }
    }
}
