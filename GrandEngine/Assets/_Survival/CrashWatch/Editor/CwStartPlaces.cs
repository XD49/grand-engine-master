using System.Collections.Generic;
using System.Globalization;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FAST-START-1 (office, 12-30): the faster search for the sleepers' places and the cover rocks must choose EXACTLY what the old one chose.
    // Class Old holds the old code as it stood at 749869ef6, word for word but for its reads of the rig. Both run on the same land in the same run,
    // and every number is compared bit for bit. The eye here is a stand-in near the Watcher's seat, the same for both.
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwStartPlaces.RunAndQuit [-spSeeds=1,2,4]
    public static class CwStartPlaces
    {
        sealed class Rig { public CrashWatchSettings S; public TerrainGen Gen; public Vector3 SpawnAt, EyeAt; public bool Land12k; public float GroundY(float x, float z) => Gen.Height(x, z); }
        static class Old
        {
            const float CellM = 64f; const int Tries = 4;
        static Dictionary<int, float[]> table;
        static void Load()
        {
            table = new Dictionary<int, float[]>(); var ta = Resources.Load<TextAsset>("CrashWatch/first_sleepers"); if (!ta) { Debug.LogError("SLEEPER-1: first_sleepers.txt missing"); return; }
            foreach (var line in ta.text.Split('\n'))
            {
                var l = line.Trim(); if (l.Length == 0 || l[0] == '#') continue; var p = l.Split(' '); if (p.Length < 3) continue;
                var v = new float[p.Length - 1]; for (int i = 1; i < p.Length; i++) v[i - 1] = float.Parse(p[i], CultureInfo.InvariantCulture);
                table[int.Parse(p[0], CultureInfo.InvariantCulture)] = v;
            }
        }

        static float Steepest(Rig r, float x, float z, float rayM = 25f)
        {
            float worst = 0f; var g = r.Gen;
            for (int a = 0; a < 36; a++)
            {
                float rad = a * 10f * Mathf.Deg2Rad, sx = Mathf.Sin(rad), sz = Mathf.Cos(rad), h0 = g.Height(x, z);
                for (float d = 1f; d <= rayM; d += 1f) { float h = g.Height(x + sx * d, z + sz * d); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0)) * Mathf.Rad2Deg); h0 = h; }
            }
            return worst;
        }
        // the straight way from a to b on the game's ground: the steepest 2 m step, degrees; metres of it within 3 m of water
        static float Way(Rig r, Vector3 a, Vector3 b, out float waterM)
        {
            var g = r.Gen; float len = new Vector2(b.x - a.x, b.z - a.z).magnitude, worst = 0f; waterM = 0f; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f)); float h0 = g.Height(a.x, a.z);
            for (int i = 1; i <= n; i++) { float x = Mathf.Lerp(a.x, b.x, i / (float)n), z = Mathf.Lerp(a.z, b.z, i / (float)n), h = g.Height(x, z); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0) / (len / n)) * Mathf.Rad2Deg); h0 = h; if (i % 5 == 0 && g.Info(x, z, 8f).WaterDist < 3f) waterM += 10f; }
            return worst;
        }
        // the bearing down the slope, degrees from +z towards +x (the sleeper's face and fire place look that way)
        static float Downhill(Rig r, float x, float z) { var g = r.Gen; float dx = g.Height(x + 6f, z) - g.Height(x - 6f, z), dz = g.Height(x, z + 6f) - g.Height(x, z - 6f); return Mathf.Atan2(-dx, -dz) * Mathf.Rad2Deg; }
        static bool Dry(Rig r, float x, float z, float m) => r.Gen.Info(x, z, m + 4f).WaterDist > m;

        static CrashWatchSleepers.Spot Place(Rig r, int seed, List<Vector3> avoid)
        {
            var S = r.S; if (table == null) Load(); var crash = r.SpawnAt;
            bool Far(Vector3 p) { if (avoid != null) foreach (var a in avoid) if (new Vector2(p.x - a.x, p.z - a.z).magnitude < S.sleeperApartM) return false; return true; }
            bool Good(float x, float z, out float steep) { steep = Steepest(r, x, z, S.sleeperRayM); return steep <= S.sleeperRayDeg && Dry(r, x, z, S.sleeperWaterM); }
            if (S.sleeperUseList && !r.Land12k /* the list was counted on today's land */ && table != null && table.TryGetValue(seed, out var v))
            {
                int n = (v.Length - 2) / 6;
                for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++)
                {
                    int o = 2 + i * 6; bool easy = v[o + 3] > 0.5f; if (easy != (pass == 0)) continue;
                    var at = new Vector3(crash.x + v[o], 0f, crash.z + v[o + 1]); if (!Far(at)) continue;
                    var s = new CrashWatchSleepers.Spot { FaceDeg = v[o + 2], Easy = easy, WayDeg = v[o + 4], IceM = v[o + 5], FromList = true };
                    if (Good(at.x, at.z, out float st)) { s.At = at; s.SteepDeg = st; s.Ok = true; s.Note = "as listed"; }
                    else
                    {
                        float first = st; bool found = false;
                        for (float m = 5f; m <= S.sleeperMoveM + 0.01f && !found; m += 5f) for (int a = 0; a < 8 && !found; a++)
                        {
                            float rad = a * 45f * Mathf.Deg2Rad; var q = new Vector3(at.x + Mathf.Sin(rad) * m, 0f, at.z + Mathf.Cos(rad) * m);
                            if (Far(q) && Good(q.x, q.z, out float st2)) { s.At = q; s.SteepDeg = st2; s.MovedM = m; s.Ok = true; found = true; s.Note = $"MOVED {m:0} m towards {a * 45} degrees: the listed place had {first:0.0} degrees within {S.sleeperRayM:0} m or water within {S.sleeperWaterM:0} m"; }
                        }
                        if (!found) { s.At = at; s.SteepDeg = first; s.Ok = false; s.Note = $"FAILS the ray check ({first:0.0} degrees) and no place within {S.sleeperMoveM:0} m passes: left where listed"; }
                    }
                    s.At.y = r.GroundY(s.At.x, s.At.z); return s;
                }
            }
            // the rule on the game's own ground (Lead 12-24: the list was counted on another land): flat, dry, 300-600 m out, away from the
            // others and in another direction, seen by the Watcher (else its beat cannot bring the raid), and a straight way from the crash
            // with nothing over sleeperWayDeg and no water. The flattest such place nearest 400 m wins
            float bestS = float.MaxValue; CrashWatchSleepers.Spot best = new CrashWatchSleepers.Spot { Ok = false, Note = "NO PLACE FOUND" };
            bool Turned(Vector3 q) { if (avoid != null) foreach (var a in avoid) { var da = a - crash; if (new Vector2(da.x, da.z).magnitude < 50f) continue; if (Vector3.Angle(new Vector3(da.x, 0f, da.z), new Vector3(q.x - crash.x, 0f, q.z - crash.z)) < S.sleeperTurnDeg) return false; } return true; }
            for (int a = 0; a < 72; a++) for (float m = S.sleeperRingM.x; m <= S.sleeperRingM.y; m += 20f)
            {
                float rad = (a * 5f + seed * 37f) * Mathf.Deg2Rad; var q = new Vector3(crash.x + Mathf.Sin(rad) * m, 0f, crash.z + Mathf.Cos(rad) * m);
                if (!Far(q) || !Turned(q) || !Good(q.x, q.z, out float st) || !LandSeen(r, q.x, q.z)) continue;
                float way = Way(r, crash, q, out float ice); // he walks round a bank: the straight way only ranks the places (Lead 12-24)
                float sc = st + Mathf.Min(way, 45f) * 0.3f + (ice > 0f ? 5f : 0f) + Mathf.Abs(m - 400f) * 0.02f; if (sc < bestS) { bestS = sc; var down = Downhill(r, q.x, q.z); best = new CrashWatchSleepers.Spot { At = q, SteepDeg = st, WayDeg = way, IceM = ice, Ok = true, Easy = way <= 15f && ice <= 0f, FromList = false, FaceDeg = down, Note = "placed by the rule on the game's ground" }; }
            }
            best.At.y = r.GroundY(best.At.x, best.At.z); return best;
        }

        static bool LandSeen(Rig r, float x, float z)
        {
            var p = new Vector3(x, r.Gen.Height(x, z) + 1.6f, z); var d = r.EyeAt - p; float len = new Vector2(d.x, d.z).magnitude; int n = Mathf.Max(2, Mathf.CeilToInt(len / 10f));
            for (int k = 1; k < n; k++) { var q = p + d * (k / (float)n); if (r.Gen.Height(q.x, q.z) > q.y) return false; }
            return true;
        }
        static float SlopeDeg(Rig r, float x, float z) { float gx = (r.Gen.Height(x + 5f, z) - r.Gen.Height(x - 5f, z)) / 10f, gz = (r.Gen.Height(x, z + 5f) - r.Gen.Height(x, z - 5f)) / 10f; return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }

        static float Field(int s, float x, float z, float L)
        {
            float gx = x / L, gz = z / L; int i = Mathf.FloorToInt(gx), j = Mathf.FloorToInt(gz); float u = gx - i, w = gz - j; u = u * u * (3f - 2f * u); w = w * w * (3f - 2f * w);
            return (CrashWatchRocks.H01(s, i, j, 77) * (1f - u) + CrashWatchRocks.H01(s, i + 1, j, 77) * u) * (1f - w) + (CrashWatchRocks.H01(s, i, j + 1, 77) * (1f - u) + CrashWatchRocks.H01(s, i + 1, j + 1, 77) * u) * w;
        }

        internal static CrashWatchSleepers.Spot PlaceOld(Rig r, int seed, List<Vector3> avoid) => Place(r, seed, avoid);
        internal static List<CrashWatchRocks.Group> Rule(Rig r, int seed, List<Vector3> sleepers, int[] why, out int tried, out int allowed, out int nearSleeper)
        {
            tried = allowed = nearSleeper = 0; var S = r.S; var sp = r.SpawnAt; float R = S.coverRockRuleM, reach = R + 2f * CellM;
            // the land the Watcher sees, on a 15 m grid: "cover within one sprint (45 m)" is unseen ground that near
            const float g = 15f; int n = Mathf.CeilToInt((reach + 60f) * 2f / g) + 1; float x0 = sp.x - (n - 1) * g * 0.5f, z0 = sp.z - (n - 1) * g * 0.5f; var seen = new bool[n * n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) seen[j * n + i] = LandSeen(r, x0 + i * g, z0 + j * g);
            bool CoverNear(float x, float z)
            {
                int ci = Mathf.RoundToInt((x - x0) / g), cj = Mathf.RoundToInt((z - z0) / g);
                for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++)
                { int i = ci + di, j = cj + dj; if (i < 0 || j < 0 || i >= n || j >= n || seen[j * n + i]) continue; float ex = x0 + i * g - x, ez = z0 + j * g - z; if (ex * ex + ez * ez <= 45f * 45f) return true; }
                return false;
            }
            var cand = new List<CrashWatchRocks.Group>();
            int c0x = Mathf.FloorToInt((sp.x - reach) / CellM), c1x = Mathf.FloorToInt((sp.x + reach) / CellM), c0z = Mathf.FloorToInt((sp.z - reach) / CellM), c1z = Mathf.FloorToInt((sp.z + reach) / CellM);
            for (int cz = c0z; cz <= c1z; cz++) for (int cx = c0x; cx <= c1x; cx++) for (int k = 0; k < Tries; k++)
            {
                float x = (cx + CrashWatchRocks.H01(seed, cx, cz, k, 1)) * CellM, z = (cz + CrashWatchRocks.H01(seed, cx, cz, k, 2)) * CellM; tried++;
                float ds = new Vector2(x - sp.x, z - sp.z).magnitude; if (ds > reach) continue;
                if (ds <= S.coverRockStartM) { why[0]++; continue; }
                { bool bySleeper = false; foreach (var sl in sleepers) if (new Vector2(x - sl.x, z - sl.z).magnitude < S.sleeperRockFreeM) bySleeper = true; if (bySleeper) { nearSleeper++; continue; } }
                if (SlopeDeg(r, x, z) > 25f) { why[1]++; continue; }
                if (Field(seed, x, z, S.coverRockFieldM) >= S.coverRockBare) { why[2]++; continue; }
                if (!LandSeen(r, x, z)) { why[3]++; continue; }
                if (CoverNear(x, z)) { why[4]++; continue; }
                if (r.Gen.Info(x, z, 16f).WaterDist <= 12f) { why[5]++; continue; }
                allowed++; float pick = CrashWatchRocks.H01(seed, cx, cz, k, 4);
                cand.Add(new CrashWatchRocks.Group { Cx = cx, Cz = cz, K = k, Rank = CrashWatchRocks.H01(seed, cx, cz, k, 3), Spot = new Vector3(x, r.Gen.Height(x, z), z), Kind = pick < S.coverRockShares.x ? 0 : pick < S.coverRockShares.x + S.coverRockShares.y ? 1 : 2 });
            }
            // the beat rule: of two spots too close the higher rank stays; three rounds, so gaps fill up
            var kept = new List<CrashWatchRocks.Group>(); var left = cand; float sp2 = S.coverRockSpaceM * S.coverRockSpaceM;
            for (int round = 0; round < 3 && left.Count > 0; round++)
            {
                left = left.FindAll(c => { foreach (var q in kept) if ((q.Spot.x - c.Spot.x) * (q.Spot.x - c.Spot.x) + (q.Spot.z - c.Spot.z) * (q.Spot.z - c.Spot.z) <= sp2) return false; return true; });
                var win = left.FindAll(c => { foreach (var q in left) if (q != c && q.Rank > c.Rank && (q.Spot.x - c.Spot.x) * (q.Spot.x - c.Spot.x) + (q.Spot.z - c.Spot.z) * (q.Spot.z - c.Spot.z) <= sp2) return false; return true; });
                kept.AddRange(win); left = left.FindAll(c => !win.Contains(c));
            }
            return kept;
        }
        }
        static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        static string Say(CrashWatchSleepers.Spot s) => $"{F(s.At.x)} {F(s.At.y)} {F(s.At.z)} steep {F(s.SteepDeg)} way {F(s.WayDeg)} ice {F(s.IceM)} face {F(s.FaceDeg)} moved {F(s.MovedM)} easy {s.Easy} listed {s.FromList} ok {s.Ok} {s.Note}";
        static string Say(CrashWatchRocks.Group g) => $"{g.Cx} {g.Cz} {g.K} {g.Kind} {F(g.Rank)} {F(g.Spot.x)} {F(g.Spot.y)} {F(g.Spot.z)}";
        static Vector3 Eye(TerrainGen g, Vector3 sp, float radius, Vector2 mid, float edge)
        {
            float best = float.MinValue; var pk = sp; for (float z = Mathf.Max(mid.y - edge, sp.z - radius); z <= Mathf.Min(mid.y + edge, sp.z + radius); z += 64f) for (float x = Mathf.Max(mid.x - edge, sp.x - radius); x <= Mathf.Min(mid.x + edge, sp.x + radius); x += 64f)
            { float d = new Vector2(x - sp.x, z - sp.z).magnitude; if (d > radius || d < 500f) continue; float h = g.Height(x, z); if (h > best) { best = h; pk = new Vector3(x, h, z); } }
            var to = new Vector3(sp.x - pk.x, 0f, sp.z - pk.z).normalized; return pk + to * Mathf.Min(900f, new Vector2(sp.x - pk.x, sp.z - pk.z).magnitude * 0.5f) + Vector3.up * 200f;
        }
        public static void RunAndQuit()
        {
            int bad = 0; try
            {
                var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); var ids = new List<int> { 1, 2, 4, 19, 40, 91 };
                foreach (var a in System.Environment.GetCommandLineArgs()) if (a.StartsWith("-spSeeds=")) { ids.Clear(); foreach (var x in a.Substring(9).Split(',')) ids.Add(int.Parse(x)); }
                foreach (bool on in new[] { false, true })
                {
                    var t = CwLayerSheets.LandSet(on); CrashLayout.ReadSheet(); string land = on ? "12KM" : "TODAY";
                    foreach (int id in ids)
                    {
                        var g = t.GameLand(id); var site = CwLayerSheets.At(t, id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site));
                        var at = l.Ok ? new Vector2(l.Stand.x, l.Stand.y) : new Vector2(site.x, site.z); var sp = new Vector3(at.x, g.Height(at.x, at.y), at.y);
                        Vector2 mid = on ? new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - g.Valley.SpawnM : Vector2.zero; var eye = Eye(g, sp, S.searchRadiusM, mid, on ? Land12k.EdgeM : TerrainOne.EdgeM);
                        var rig = new Rig { S = S, Gen = g, SpawnAt = sp, EyeAt = eye, Land12k = on };
                        foreach (bool list in on ? new[] { false } : new[] { true, false }) // today's land: by the Level Designer's list, and by the rule as well
                        {
                            rig.Land12k = !list; var was = new List<string>(); var now = new List<string>(); var avoid = new List<Vector3> { sp }; var sw = System.Diagnostics.Stopwatch.StartNew(); var each = new List<string>();
                            for (int i = 0; i < S.sleeperN; i++) { double b0 = sw.Elapsed.TotalMilliseconds; var s = Old.PlaceOld(rig, id, avoid); each.Add($"{sw.Elapsed.TotalMilliseconds - b0:0}"); was.Add(Say(s)); if (!s.Ok) break; avoid.Add(s.At); }
                            double oldMs = sw.Elapsed.TotalMilliseconds; var sleepers = avoid.GetRange(1, avoid.Count - 1); sw.Restart(); avoid = new List<Vector3> { sp }; var reads = new CrashWatchSleepers.Reads();
                            for (int i = 0; i < S.sleeperN; i++) { var s = CrashWatchSleepers.Place(S, g, sp, eye, S.sleeperUseList && list, id, avoid, reads); s.At.y = g.Height(s.At.x, s.At.z); now.Add(Say(s)); if (!s.Ok) break; avoid.Add(s.At); }
                            double newMs = sw.Elapsed.TotalMilliseconds; bool same = was.Count == now.Count; for (int i = 0; same && i < was.Count; i++) same = was[i] == now[i]; if (!same) bad++;
                            Debug.Log($"STARTPLACES {land} seed {id} sleepers by {(list ? "the list" : "the rule")}: {(same ? "SAME" : "NOT THE SAME")}, {was.Count} places; old {oldMs:0} ms ({string.Join(" + ", each)}), new {newMs:0} ms");
                            for (int i = 0; i < was.Count; i++) Debug.Log($"STARTPLACES {land} seed {id}   {i + 1}: {was[i]}"); if (!same) foreach (var x in now) Debug.Log($"STARTPLACES {land} seed {id}   NEW: {x}");
                            if (list) continue;
                            var w0 = new int[7]; var w1 = new int[7]; sw.Restart(); var r0 = Old.Rule(rig, id, sleepers, w0, out int t0, out int a0, out int n0); oldMs = sw.Elapsed.TotalMilliseconds; sw.Restart();
                            var r1 = CrashWatchRocks.Rule(S, g, sp, eye, id, sleepers, w1, out int t1, out int a1, out int n1); newMs = sw.Elapsed.TotalMilliseconds;
                            same = t0 == t1 && a0 == a1 && n0 == n1 && string.Join(",", w0) == string.Join(",", w1) && r0.Count == r1.Count; for (int i = 0; same && i < r0.Count; i++) same = Say(r0[i]) == Say(r1[i]); if (!same) bad++;
                            uint h = 2166136261; foreach (var x in r1) foreach (char c in Say(x)) h = unchecked((h ^ c) * 16777619u);
                            Debug.Log($"STARTPLACES {land} seed {id} cover rocks: {(same ? "SAME" : "NOT THE SAME")}, {r0.Count} groups of {a0} allowed of {t0} tried, sum {h}; old {oldMs:0} ms, new {newMs:0} ms");
                        }
                    }
                }
            }
            catch (System.Exception e) { bad += 100; Debug.LogException(e); }
            Debug.Log($"STARTPLACES {(bad == 0 ? "PASS" : "FAIL")}: {bad} not the same"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
