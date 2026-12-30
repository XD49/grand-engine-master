using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // LAND-12K-1 (Lead 12-30): what lies under the dead forest's trees, by the forest's row and seed: a heap for some trees and nothing for most, on the lee side, sticks and
    // twigs of every length, a share of them half under the snow. Laid as the game's own wood when he comes near and taken up again behind him while nobody has touched it; what he took or burnt never comes back.
    // The general scatter (Items/WoodScatter) lays only round trees that stood as the axe's own the moment its cell was made, 18 m off, so most of a forest got nothing: what it lays round the forest's trees goes, and this lies there instead.
    public sealed class ForestLitter
    {
        public struct Bit { public Vector2 At; public float Yaw, LenM, Cm, SinkM; public string Kind; }
        public delegate WoodPiece Asking(in WoodAsk k);
        const float LayM = 26f, LiftM = 34f; const int ATick = 12;
        sealed class Down { public WoodPiece P; public Vector3 A; public float Kg; }
        readonly Asking ask; readonly Dictionary<Vector2Int, Down[]> laid = new Dictionary<Vector2Int, Down[]>(); readonly Dictionary<Vector2Int, int> used = new Dictionary<Vector2Int, int>(); // used: a bit per piece that is gone for good
        readonly List<ForestTree> near = new List<ForestTree>(); readonly List<Vector2Int> gone = new List<Vector2Int>(); readonly List<Bit> bits = new List<Bit>(); WoodFire builtFor; TerrainGen gen; GE.Survival.Loop.LoopRig loop; int seen;
        public int Lying { get { int n = 0; foreach (var l in laid.Values) foreach (var d in l) if (d != null) n++; return n; } } public int Swept { get; private set; }
        public ForestLitter(Asking a) { ask = a; }

        static float Hash(Vector2Int c, int k) { unchecked { uint h = (uint)(c.x * 73856093 ^ c.y * 19349663 ^ k * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return (h & 0xffff) / 65535f; } }
        /// <summary>What lies under one tree. Pure</summary>
        public static void Under(ForestRow K, in ForestTree t, Vector2 lee, List<Bit> into)
        {
            into.Clear(); if (t.Burnt || t.Kind == ForestTreeKind.Stump) return; int n = Mathf.Min(30, Mathf.RoundToInt(Mathf.Lerp(K.LitterLo, K.LitterHi, Mathf.Pow(Hash(t.Cell, 300), K.LitterSkew)))); if (n == 0) return;
            var from = t.Kind == ForestTreeKind.Fallen ? Vector2.Lerp(t.Pos, DeadForestView.Tip(t), 0.8f) : t.Pos; float r0 = t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood; lee = lee.sqrMagnitude > 1e-4f ? lee.normalized : Vector2.up;
            float swing = (Hash(t.Cell, 301) - 0.5f) * 1.6f; var way = new Vector2(lee.x * Mathf.Cos(swing) - lee.y * Mathf.Sin(swing), lee.x * Mathf.Sin(swing) + lee.y * Mathf.Cos(swing)); var mid = from + way * (r0 + K.LitterOffM * (0.4f + 0.9f * Hash(t.Cell, 302))); float lie = 360f * Hash(t.Cell, 303);
            for (int i = 0; i < n; i++)
            {
                int k = 310 + 8 * i; float a = Hash(t.Cell, k) * Mathf.PI * 2f, u = Hash(t.Cell, k + 1), r = K.LitterWideM * 1.6f * u * u; var at = mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; // most near the middle, a few well out
                var off = at - from; if (off.magnitude < r0 + 0.15f) at = from + (off.sqrMagnitude > 1e-4f ? off.normalized : way) * (r0 + 0.15f);
                bool stick = Hash(t.Cell, k + 2) < K.LitterStick; float s = Hash(t.Cell, k + 3), len = Mathf.Lerp(K.LitterLongLo, K.LitterLongHi, stick ? s : 0.6f * s * s), cm = stick ? Mathf.Lerp(1.3f, 3f, 0.5f * s + 0.5f * Hash(t.Cell, k + 4)) : Mathf.Lerp(0.7f, 1.5f, Hash(t.Cell, k + 4));
                into.Add(new Bit { At = at, Yaw = lie + 140f * (Hash(t.Cell, k + 5) - 0.5f), LenM = Mathf.Max(0.15f, len), Cm = cm, Kind = stick ? "stick" : "twig", SinkM = Hash(t.Cell, k + 6) < K.LitterBuried ? 0.3f + 0.4f * Hash(t.Cell, k + 7) : 0f });
                // a forked branch: the next piece lies with one end against this one and leaves it at 25 to 50 degrees
                if (!stick || i + 1 >= n || Hash(t.Cell, k + 2) >= K.LitterStick * K.LitterFork) continue; var m = into[into.Count - 1]; i++; float side = Hash(t.Cell, k + 7) < 0.5f ? -1f : 1f, y2 = m.Yaw + side * (25f + 25f * Hash(t.Cell, k + 8)), l2 = m.LenM * 0.45f;
                Vector2 Dir(float y) => new Vector2(Mathf.Sin(y * Mathf.Deg2Rad), Mathf.Cos(y * Mathf.Deg2Rad)); into.Add(new Bit { At = m.At + Dir(m.Yaw) * (0.08f * m.LenM) + Dir(y2) * (0.5f * l2), Yaw = y2, LenM = l2, Cm = Mathf.Min(1.5f, 0.6f * m.Cm), Kind = "twig", SinkM = 0f });
            }
        }

        public void Work(WoodFireRig fire, TerrainOne T, DeadForestView view, Vector3 p, HashSet<Vector2Int> felled)
        {
            var W = fire.W; if (W != builtFor || gen != T.Gen) { builtFor = W; gen = T.Gen; laid.Clear(); used.Clear(); seen = 0; Swept = 0; }
            Sweep(view); var K = view.Forest.K; gone.Clear();
            foreach (var kv in laid)
            {
                bool any = false; for (int i = 0; i < kv.Value.Length; i++)
                {
                    var d = kv.Value[i]; if (d == null) continue;
                    if (d.P.Held || d.P.AnyHot || d.P.Kg < d.Kg - 0.01f || (d.P.A - d.A).sqrMagnitude > 0.04f || !W.Pieces.Contains(d.P)) { used.TryGetValue(kv.Key, out int u); used[kv.Key] = u | 1 << i; kv.Value[i] = null; continue; }
                    any = true;
                }
                var c = (new Vector2(kv.Key.x, kv.Key.y) + new Vector2(0.5f, 0.5f)) * DeadForest.CellM; if ((c - new Vector2(p.x, p.z)).sqrMagnitude < LiftM * LiftM) continue;
                if (any) foreach (var d in kv.Value) if (d != null) ask(WoodAsk.Take(d.P)); gone.Add(kv.Key);
            }
            foreach (var c in gone) laid.Remove(c);
            near.Clear(); view.Near(p.x, p.z, LayM, near); int made = 0; var g = T.Ground;
            foreach (var t in near)
            {
                if (made >= ATick) break; if (laid.ContainsKey(t.Cell)) continue; Under(K, t, T.Gen.Valley.Wind(t.Pos.x, t.Pos.y, out _), bits); bool all = true; foreach (var b in bits) if (!g.Contains(b.At.x, b.At.y)) all = false; if (!all) continue;
                var l = new Down[bits.Count]; laid[t.Cell] = l; used.TryGetValue(t.Cell, out int u);
                for (int i = 0; i < l.Length; i++)
                {
                    if ((u & 1 << i) != 0) continue; var b = bits[i]; if (T.Gen.Valley.WaterWithin(b.At.x, b.At.y, 0.3f)) continue;
                    var dir = Quaternion.Euler(0f, b.Yaw, 0f) * Vector3.forward; var q = ask(WoodAsk.Lay(b.Kind, b.Cm, b.LenM, new Vector3(b.At.x, 0f, b.At.y), dir, false, false)); if (q == null) continue; made++;
                    // half under the snow: one end goes down into it, the middle stays where it shows
                    if (b.SinkM > 0f) { var A = q.A; var B = q.B; A.y = g.SurfaceHeight(A.x, A.z) - b.SinkM * 0.35f * b.LenM; B.y = Mathf.Max(B.y, g.SurfaceHeight(B.x, B.z) + q.R + 0.1f * b.LenM); ask(WoodAsk.Put(q, A, B, false, false)); }
                    l[i] = new Down { P = q, A = q.A, Kg = q.Kg };
                }
            }
        }
        // what the general scatter laid round the forest's own trees since last asked
        void Sweep(DeadForestView view)
        {
            if (!loop) loop = Object.FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var l = loop ? loop.TheScatter?.Pieces : null; if (l == null) return; if (l.Count < seen) seen = 0;
            for (; seen < l.Count; seen++) { var q = l[seen]; if (q.Held || q.AnyHot) continue; near.Clear(); view.Near(q.Mid.x, q.Mid.z, 4.2f, near); bool ours = false; foreach (var t in near) if (!t.Burnt) ours = true; if (ours && ask(WoodAsk.Take(q)) != null) Swept++; }
        }
    }
}
