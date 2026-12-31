using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-REBUILD-1 layer 7: the lane the crash cut through the dead forest (Terrain/DeadForest, Coder 4). Made inside the land's stamp maker, from the layout alone.
    // It gives the forest its two answers: where the crash burnt it (Burnt) and where no tree stands (KeepFree). Both only read numbers made here once, so worker threads may ask.
    // It also picks the trees the hauler felled: trees of the forest itself along the lane's sides, laid down the way it slid. They carry no wood and are no axe trees.
    // No forest on this land: nothing is made here.
    public sealed class CrashLane
    {
        // one row of Tables/crash_lanes.csv: a second crash place takes these or its own row. All stand-ins
        //   half_m: the lane's half width, the hull and what was left of its wings. entry_m: it starts this far behind the last hull of one long slide; own_entry_m: this far behind each hull that has its own gouge
        //   singe_m: burnt this far past the lane's edge, all the way along. fire_ring_m: burnt round each fire; wake_ring_m: burnt round his wake place (the director 12-28: the wreck crashes INTO the forest, wood is easy near it; before 12-30 one ring of 91 m round all of them).
        //   lee_from_m: nearer than this to his wake place or a fire the live trees give no lee and no deeper snow. The night walk between the fires stays as cold as it is (locked): it is the crash's old ring, now only for the cold
        //   bed_clear_m: no felled trunk within this of the middle of the lane, the hull went over them there. felled_share: of the trees that stood along the sides, how many still lie there
        //   *_clear_m, way_half_m: room round the pieces, the fires, the pile, his ways between them. float_m: a trunk that would hang higher than this over a dip is not laid there
        public sealed class Shape
        {
            public readonly float HalfM, EntryM, OwnEntryM, SingeM, FireRingM, WakeRingM, LeeFromM, BedClearM, FelledShare, HullClearM, PieceClearM, FireClearM, PileClearM, WayHalfM, StandClearM, FloatM;
            public Shape(TableRow r) { HalfM = r.Number("half_m"); EntryM = r.Number("entry_m"); OwnEntryM = r.Number("own_entry_m"); SingeM = r.Number("singe_m"); FireRingM = r.Number("fire_ring_m"); WakeRingM = r.Number("wake_ring_m"); LeeFromM = r.Number("lee_from_m"); BedClearM = r.Number("bed_clear_m"); FelledShare = r.Number("felled_share"); HullClearM = r.Number("hull_clear_m"); PieceClearM = r.Number("piece_clear_m"); FireClearM = r.Number("fire_clear_m"); PileClearM = r.Number("pile_clear_m"); WayHalfM = r.Number("way_half_m"); StandClearM = r.Number("stand_clear_m"); FloatM = r.Number("float_m"); }
        }
        public readonly Shape R; CrashLane(Shape shape) { R = shape; }
        struct Leg { public Vector2 A, B; }
        public struct Trunk { public Vector2 Foot, Tip; public float ButtM, TopM; }         // radii as the sim's, m; Foot is where the thick end lies
        public struct Stub { public Vector2 At; public float ButtM, HighM, LeanDeg, LeanYaw; } // what is left standing of a felled tree
        public readonly List<Trunk> Trunks = new List<Trunk>(); public readonly List<Stub> Stubs = new List<Stub>();
        public int Stood; public float LongM; public string Note = "";
        Leg[] legs; Vector2[] burn; float[] burnR; Vector2[] free; float[] freeR; Leg[] ways; CrashLayout.Put[] puts; (Vector2 a, Vector2 b, float foot)[] banks; Vector2 lo, hi; int seed;

        public static float Seg(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return Vector2.Distance(p, a + ab * t); }
        public float Axis(Vector2 p) { float d = float.MaxValue; foreach (var l in legs) d = Mathf.Min(d, Seg(p, l.A, l.B)); return d; }
        public bool Burnt(float x, float z)
        {
            if (x < lo.x || z < lo.y || x > hi.x || z > hi.y) return false; var p = new Vector2(x, z);
            for (int i = 0; i < burn.Length; i++) if ((burn[i] - p).sqrMagnitude <= burnR[i] * burnR[i]) return true;
            return Axis(p) <= R.HalfM + R.SingeM;
        }
        // metres from where the live forest's lee and deeper snow begin: the burnt ground's edge, or lee_from_m from his wake place and the fires where that is further. 0 inside. Far outside it is the way to the box round the burnt ground, less than the true way but well past what the forest fades over
        public float BurntOffM(float x, float z)
        {
            float bx = Mathf.Max(0f, Mathf.Max(lo.x - x, x - hi.x)), bz = Mathf.Max(0f, Mathf.Max(lo.y - z, z - hi.y)), box = Mathf.Sqrt(bx * bx + bz * bz); if (box > 60f) return box; var p = new Vector2(x, z);
            float d = Axis(p) - R.HalfM - R.SingeM; for (int i = 0; i < burn.Length; i++) d = Mathf.Min(d, Vector2.Distance(burn[i], p) - Mathf.Max(burnR[i], R.LeeFromM)); return Mathf.Max(0f, d);
        }
        public bool KeepFree(float x, float z)
        {
            if (x < lo.x || z < lo.y || x > hi.x || z > hi.y) return false; var p = new Vector2(x, z);
            if (Axis(p) <= EdgeM(x, z)) return true;
            return Taken(p, 1.5f);
        }
        float EdgeM(float x, float z) => R.HalfM + 1.5f * Wander(x / 7f, z / 7f); // the edge is not a ruled line
        // the room the crash itself needs: its pieces, its banks, the fires, the pile, his ways
        bool Taken(Vector2 p, float pieceM)
        {
            for (int i = 0; i < free.Length; i++) if ((free[i] - p).sqrMagnitude < freeR[i] * freeR[i]) return true;
            foreach (var w in ways) if (Seg(p, w.A, w.B) < R.WayHalfM) return true;
            foreach (var q in puts) if (q.Inside(p, q.WalkIn ? R.HullClearM : pieceM)) return true;
            return false;
        }
        bool OnBank(Vector2 p) { foreach (var (a, b, foot) in banks) if (Seg(p, a, b) < foot) return true; return false; }

        public static CrashLane Give(TerrainGen g, CrashLayout l, string row = "crash")
        {
            var f = g?.Valley?.Forest; if (f == null) return null; f.BurntOffM = null; f.Burnt = null; f.KeepFree = null; // a kept land keeps its forest: the crash's last answers go first
            if (l == null || !l.Ok || l.WakePut == null) return null; var cells = TableReader.Get("crash_lanes")[row]; if (cells == null) { Debug.LogError($"CW lane: crash_lanes.csv has no row {row}; no lane is cut"); return null; }
            var R = new Shape(cells);
            var n = new CrashLane(R) { seed = l.Seed, puts = l.Puts.ToArray(), banks = l.Banks.ToArray() }; var sw = System.Diagnostics.Stopwatch.StartNew();
            var legs = new List<Leg>(); void Line(float s0, float s1) { for (float s = s0; s < s1 - 0.1f; s += 8f) legs.Add(new Leg { A = l.PathAt(Mathf.Min(s + 8f, s1), 0f), B = l.PathAt(s, 0f) }); } // each leg runs the way it slid
            Line(0f, l.LineLen + (l.Type == 0 ? R.EntryM : R.OwnEntryM));
            if (l.Type != 0) foreach (var p in l.Puts) if (p.WalkIn && !p.Wake) legs.Add(new Leg { A = p.Centre - p.Fwd * (p.GougeM + R.OwnEntryM), B = p.Centre });
            n.legs = legs.ToArray(); foreach (var q in n.legs) n.LongM += Vector2.Distance(q.A, q.B);
            var burn = new List<Vector2> { l.Stand }; var free = new List<Vector2> { l.Stand, l.Pile }; var fr = new List<float> { R.StandClearM, R.PileClearM }; foreach (var q in l.Fires) { burn.Add(q.At); free.Add(q.At); fr.Add(R.FireClearM); }
            n.burn = burn.ToArray(); n.burnR = new float[burn.Count]; for (int i = 0; i < burn.Count; i++) n.burnR[i] = i == 0 ? R.WakeRingM : R.FireRingM; n.free = free.ToArray(); n.freeR = fr.ToArray();
            { var ways = new List<Leg> { new Leg { A = l.Stand, B = l.Pile }, new Leg { A = l.Pile, B = l.Fires[1].At } }; foreach (var q in l.Fires) if (q.AtWake && q.Kind != "hull") ways.Add(new Leg { A = l.OpenEdge, B = q.At }); n.ways = ways.ToArray(); }
            n.lo = new Vector2(float.MaxValue, float.MaxValue); n.hi = -n.lo; void Box(Vector2 p, float r) { n.lo = Vector2.Min(n.lo, p - Vector2.one * r); n.hi = Vector2.Max(n.hi, p + Vector2.one * r); }
            for (int i = 0; i < n.burn.Length; i++) Box(n.burn[i], Mathf.Max(10f, Mathf.Max(n.burnR[i], R.LeeFromM))); foreach (var q in n.legs) { Box(q.A, R.HalfM + 10f); Box(q.B, R.HalfM + 10f); } foreach (var p in l.Puts) Box(p.Centre, p.Rad + 10f);
            n.Fell(g, f); // leaves the forest with its two answers
            n.Note = $"the lane through the forest: {n.legs.Length} legs, {n.LongM:0} m long, {2f * R.HalfM:0} m wide; burnt within {R.WakeRingM:0} m of his wake place and {R.FireRingM:0} m of each of {n.burn.Length - 1} fires, no lee within {R.LeeFromM:0} m of them; {n.Stood} trees stood along it, {n.Trunks.Count} lie felled, {n.Stubs.Count} broken stumps; {sw.ElapsedMilliseconds} ms";
            Debug.Log("CW lane: " + n.Note); return n;
        }
        static float Hash(int x, int z, int k) { unchecked { uint h = (uint)(x * 73856093) ^ (uint)(z * 19349663) ^ (uint)(k * 83492791); h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; return (h & 0xFFFFFF) / 16777216f; } }
        static float H(Vector2Int c, int k) => Hash(c.x, c.y, 5200 + k);
        float Wander(float x, float z) { int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z); float u = x - i, v = z - j; u = u * u * (3f - 2f * u); v = v * v * (3f - 2f * v); return 2f * Mathf.Lerp(Mathf.Lerp(Hash(i, j, seed + 733), Hash(i + 1, j, seed + 733), u), Mathf.Lerp(Hash(i, j + 1, seed + 733), Hash(i + 1, j + 1, seed + 733), u), v) - 1f; } // -1 to 1
        // read while the forest has no answers from the crash: every tree is a live one, at its own size
        void Fell(TerrainGen g, DeadForest f)
        {
            // each cell of the forest is asked once, however many legs reach it (the trees' own water test is the dear part)
            var seen = new HashSet<Vector2Int>(); var had = new List<ForestTree>(); f.Burnt = (x, z) => false; /* unanswered, the forest burns its own circle round the start */ f.KeepFree = null;
            float reach = R.HalfM + 16f; var spots = new HashSet<Vector2Int>();
            foreach (var a in legs) for (float s = 0f; ; s += 8f) { float len = Vector2.Distance(a.A, a.B); var m = Vector2.Lerp(a.A, a.B, len > 0f ? Mathf.Min(1f, s / len) : 0f); int x0 = Mathf.FloorToInt((m.x - reach) / DeadForest.CellM), x1 = Mathf.FloorToInt((m.x + reach) / DeadForest.CellM), z0 = Mathf.FloorToInt((m.y - reach) / DeadForest.CellM), z1 = Mathf.FloorToInt((m.y + reach) / DeadForest.CellM); for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) spots.Add(new Vector2Int(x, z)); if (s >= len) break; }
            foreach (var c in spots) if (Axis(new Vector2((c.x + 0.5f) * DeadForest.CellM, (c.y + 0.5f) * DeadForest.CellM)) < reach + DeadForest.CellM && f.TreeInCell(c, out var t0)) had.Add(t0);
            f.BurntOffM = BurntOffM; f.Burnt = Burnt; f.KeepFree = KeepFree; // from here on the forest is as the crash left it: what still stands is in the felled ones' way
            foreach (var h in had) if (!KeepFree(h.Pos.x, h.Pos.y) && f.TreeInCell(h.Cell, out var t1)) standing.Add(t1.Pos);
            had.RemoveAll(h => Axis(h.Pos) > R.HalfM + 2f);
            for (int li = 0; li < legs.Length; li++)
            {
                var q = legs[li]; var near = had; var dir = (q.B - q.A).normalized; var right = new Vector2(dir.y, -dir.x);
                foreach (var t in near)
                {
                    float ax = Axis(t.Pos); if (ax > EdgeM(t.Pos.x, t.Pos.y) /* a tree past the edge still stands */ || t.Kind == ForestTreeKind.Stump || Seg(t.Pos, q.A, q.B) > ax + 0.01f || !seen.Add(t.Cell)) continue; Stood++;
                    if (ax > R.BedClearM && !Taken(t.Pos, R.PieceClearM) && !OnBank(t.Pos)) Stubs.Add(new Stub { At = t.Pos, ButtM = t.ButtCm * 0.005f, HighM = 0.25f + 0.6f * H(t.Cell, 1), LeanDeg = 4f + 14f * H(t.Cell, 2), LeanYaw = CrashLayout.Bearing(dir) });
                    if (H(t.Cell, 3) > R.FelledShare) continue;
                    // pushed on a little the way it slid, and out to the side it stood on; the top points down the slide and outward
                    float side = Vector2.Dot(t.Pos - q.A, right) >= 0f ? 1f : -1f;
                    for (int tr0 = 0; tr0 < 8; tr0++) // where it cannot lie one way it lies another: turned further out, broken shorter
                    {
                    float len = t.HeightM * SizeLook.Tall * Mathf.Lerp(0.55f, 0.95f, H(t.Cell, 4 + 10 * tr0)) * (1f - 0.06f * tr0), turn = side * Mathf.Lerp(-6f, 32f + 5f * tr0, H(t.Cell, 5 + 10 * tr0));
                    var way = CrashLayout.Dir(CrashLayout.Bearing(dir) + turn); var foot = t.Pos + dir * (5f * H(t.Cell, 6 + 10 * tr0)) + right * (side * Mathf.Max(0f, R.BedClearM + 0.5f - ax));
                    var tr = new Trunk { Foot = foot, Tip = foot + way * len, ButtM = t.ButtCm * 0.005f, TopM = Mathf.Lerp(t.ButtCm, t.TopCm, len / Mathf.Max(0.1f, t.HeightM * SizeLook.Tall)) * 0.005f }; if (Lies(g, tr)) { Trunks.Add(tr); break; }
                    }
                }
            }
        }
        readonly List<Vector2> standing = new List<Vector2>();
        bool Lies(TerrainGen g, Trunk t)
        {
            int n = Mathf.Max(2, Mathf.CeilToInt(Vector2.Distance(t.Foot, t.Tip)));
            for (int i = 0; i <= n; i++) { var p = Vector2.Lerp(t.Foot, t.Tip, i / (float)n); if (Axis(p) < R.BedClearM || Taken(p, R.PieceClearM) || OnBank(p) || g.WaterLevel(p.x, p.y) > g.BareHeight(p.x, p.y) - 0.05f) return false; }
            foreach (var o in Trunks) if (Cross(t, o)) return false; foreach (var o in standing) if (Seg(o, t.Foot, t.Tip) < 0.6f) return false;
            return true;
        }
        static bool Cross(Trunk a, Trunk b)
        {
            const float gap = 0.45f; if (Seg(a.Foot, b.Foot, b.Tip) < gap || Seg(a.Tip, b.Foot, b.Tip) < gap || Seg(b.Foot, a.Foot, a.Tip) < gap || Seg(b.Tip, a.Foot, a.Tip) < gap) return true;
            float S(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
            return S(a.Foot, a.Tip, b.Foot) * S(a.Foot, a.Tip, b.Tip) < 0f && S(b.Foot, b.Tip, a.Foot) * S(b.Foot, b.Tip, a.Tip) < 0f;
        }

        // ---- laid once under the crash root: one mesh for all, a capsule for each trunk. groundY is the snow's top
        public int Laid { get; private set; } public int Skipped { get; private set; } public int StubsUnder { get; private set; }
        // CRASH-LOGS-1: each laid trunk as it is drawn; one is taken out of the picture (and its shape off) while it is real wood
        public sealed class Drawn { public Vector3 A, B; public float ButtCm, TopCm; public Collider Col; internal int From, N; public bool Shown = true; }
        public readonly List<Drawn> Lying = new List<Drawn>(); Mesh all; List<int> allIx;
        public void Show(Drawn d, bool on)
        {
            if (d.Shown == on || !all) return; d.Shown = on; if (d.Col) d.Col.enabled = on;
            var ix = new List<int>(allIx.Count); int at = 0; foreach (var q in Lying) { if (q.Shown) continue; for (int i = at; i < q.From; i++) ix.Add(allIx[i]); at = q.From + q.N; } for (int i = at; i < allIx.Count; i++) ix.Add(allIx[i]); all.SetTriangles(ix, 0, false);
        }
        public GameObject Build(Transform root, Func<float, float, float> groundY, Material mat)
        {
            var go = new GameObject("Felled trees of the lane (no wood)"); go.transform.SetParent(root, true); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); Laid = Skipped = 0; Lying.Clear();
            var v = new List<Vector3>(); var nm = new List<Vector3>(); var ix = new List<int>(); float wk = SizeLook.Wood; var o = new Vector3(legs[0].B.x, groundY(legs[0].B.x, legs[0].B.y), legs[0].B.y); go.transform.position = o;
            foreach (var t in Trunks)
            {
                float len = Vector2.Distance(t.Foot, t.Tip), y0 = groundY(t.Foot.x, t.Foot.y), y1 = groundY(t.Tip.x, t.Tip.y), up = 0f, hang = 0f; int n = Mathf.Max(2, Mathf.CeilToInt(len));
                for (int i = 0; i <= n; i++) { float k = i / (float)n; var p = Vector2.Lerp(t.Foot, t.Tip, k); up = Mathf.Max(up, groundY(p.x, p.y) - Mathf.Lerp(y0, y1, k)); }
                for (int i = 0; i <= n; i++) { float k = i / (float)n; var p = Vector2.Lerp(t.Foot, t.Tip, k); hang = Mathf.Max(hang, Mathf.Lerp(y0, y1, k) + up - groundY(p.x, p.y)); }
                if (hang > R.FloatM) { Skipped++; continue; }
                float r0 = t.ButtM * wk, r1 = t.TopM * wk; var a = new Vector3(t.Foot.x, y0 + up + r0 * 0.4f, t.Foot.y); var b = new Vector3(t.Tip.x, y1 + up + r1 * 0.4f, t.Tip.y); // a little more than a quarter of it lies in the snow
                int from = ix.Count; Pole(v, nm, ix, a - o, b - o, r0, r1);
                var c = new GameObject("felled trunk"); c.transform.SetParent(go.transform, false); c.transform.SetPositionAndRotation(a, Quaternion.FromToRotation(Vector3.up, (b - a).normalized)); var cc = c.AddComponent<CapsuleCollider>(); cc.radius = 0.5f * (r0 + r1); cc.height = (b - a).magnitude; cc.center = Vector3.up * cc.height * 0.5f; Laid++; Lying.Add(new Drawn { A = a, B = b, ButtCm = t.ButtM * 200f, TopCm = t.TopM * 200f, Col = cc, From = from, N = ix.Count - from });
            }
            // a broken stump that a laid trunk lies over was pushed flat by it: it is not drawn. The trunks keep their places (the save counts on them)
            StubsUnder += Stubs.RemoveAll(s => { var top = s.At + CrashLayout.Dir(s.LeanYaw) * (s.HighM * Mathf.Sin(s.LeanDeg * Mathf.Deg2Rad)); foreach (var d in Lying) { Vector2 p = new Vector2(d.A.x, d.A.z), q = new Vector2(d.B.x, d.B.z); float clear = s.ButtM * wk + d.ButtCm * 0.005f * wk + 0.03f; if (Seg(s.At, p, q) < clear || Seg(top, p, q) < clear) return true; } return false; });
            foreach (var s in Stubs) { float y = groundY(s.At.x, s.At.y), r = s.ButtM * wk; var foot = new Vector3(s.At.x, y - 0.6f, s.At.y); var ax = Quaternion.AngleAxis(s.LeanDeg, new Vector3(Mathf.Cos(s.LeanYaw * Mathf.Deg2Rad), 0f, -Mathf.Sin(s.LeanYaw * Mathf.Deg2Rad))) * Vector3.up; Pole(v, nm, ix, foot - o, foot + ax * (0.6f + s.HighM) - o, r, r * 0.86f); }
            var m = new Mesh { name = "felled trees", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(nm); m.SetTriangles(ix, 0); m.RecalculateBounds(); all = m; allIx = ix; go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = mat; return go;
        }
        static void Pole(List<Vector3> v, List<Vector3> nm, List<int> ix, Vector3 a, Vector3 b, float r0, float r1)
        {
            const int n = 7; var q = Quaternion.FromToRotation(Vector3.up, (b - a).normalized); int s = v.Count;
            for (int i = 0; i < n; i++) { float an = i * Mathf.PI * 2f / n; var d = q * new Vector3(Mathf.Cos(an), 0f, Mathf.Sin(an)); v.Add(a + d * r0); v.Add(b + d * r1); nm.Add(d); nm.Add(d); }
            for (int i = 0; i < n; i++) { int k = (i + 1) % n, a0 = s + 2 * i, a1 = a0 + 1, c0 = s + 2 * k, c1 = c0 + 1; ix.Add(a0); ix.Add(a1); ix.Add(c0); ix.Add(c0); ix.Add(a1); ix.Add(c1); }
            for (int e = 0; e < 2; e++)
            {   // both ends closed
                var nn = q * (e == 0 ? Vector3.down : Vector3.up); int c = v.Count; v.Add(e == 0 ? a : b); nm.Add(nn); for (int i = 0; i < n; i++) { v.Add(v[s + 2 * i + e]); nm.Add(nn); }
                for (int i = 0; i < n; i++) { int k = (i + 1) % n; ix.Add(c); if (e == 0) { ix.Add(c + 1 + i); ix.Add(c + 1 + k); } else { ix.Add(c + 1 + k); ix.Add(c + 1 + i); } }
            }
        }
    }
}
