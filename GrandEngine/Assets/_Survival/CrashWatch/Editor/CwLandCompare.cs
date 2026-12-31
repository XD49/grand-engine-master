using System.Collections.Generic;
using System.Text;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 on LAND-12K-1: today's land beside the 12 km land, the crash layout on seeds 1 to 12, numbers only. Its own checks (dry walk, water, sight) read the land, not the layout's notes.
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwLandCompare.RunAndQuit
    public static class CwLandCompare
    {
        const float EyeUpM = 1.6f;
        static bool Wet(TerrainGen g, Vector2 p) => g.WaterLevel(p.x, p.y) > g.BareHeight(p.x, p.y) + 0.05f;
        static float Slope(TerrainGen g, Vector2 p, float c = 2f) { float gx = (g.BareHeight(p.x + c, p.y) - g.BareHeight(p.x - c, p.y)) / (2f * c), gz = (g.BareHeight(p.x, p.y + c) - g.BareHeight(p.x, p.y - c)) / (2f * c); return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }
        static float WetOnWay(TerrainGen g, Vector2 a, Vector2 b) { float len = Vector2.Distance(a, b), wet = 0f; int n = Mathf.Max(1, Mathf.CeilToInt(len)); for (int i = 0; i <= n; i++) if (Wet(g, Vector2.Lerp(a, b, i / (float)n))) wet += len / n; return wet; }
        // the easiest dry way on foot from a to each b on the land as cut: the steepest 2 m step he cannot avoid, deg (999 = no dry way within 260 m of a). Straight lines tell nothing of a bank between two pieces
        static float[] EasiestWay(TerrainGen g, Vector2 a, List<Vector2> to)
        {
            const float C = 2f; const int H = 130, W = 2 * H + 1; var h = new float[W * W]; var wet = new bool[W * W]; var need = new int[W * W]; for (int i = 0; i < W * W; i++) { var p = a + new Vector2(i % W - H, i / W - H) * C; h[i] = g.BareHeight(p.x, p.y); wet[i] = Wet(g, p); need[i] = int.MaxValue; }
            var b = new List<int>[181]; for (int i = 0; i < b.Length; i++) b[i] = new List<int>(); int s0 = H * W + H; need[s0] = 0; b[0].Add(s0);
            for (int v = 0; v < b.Length; v++) for (int n = 0; n < b[v].Count; n++)
            {
                int c = b[v][n]; if (need[c] != v) continue; int cx = c % W, cz = c / W;
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int x = cx + dx, z = cz + dz, q = z * W + x; if ((dx == 0 && dz == 0) || x < 0 || z < 0 || x >= W || z >= W || wet[q]) continue; int d = Mathf.Max(v, Mathf.CeilToInt(2f * Mathf.Rad2Deg * Mathf.Atan(Mathf.Abs(h[q] - h[c]) / (C * Mathf.Sqrt(dx * dx + dz * dz))))); if (d < need[q]) { need[q] = d; b[Mathf.Min(d, 180)].Add(q); } }
            }
            var r = new float[to.Count]; for (int k = 0; k < r.Length; k++) { int x = Mathf.RoundToInt((to[k].x - a.x) / C) + H, z = Mathf.RoundToInt((to[k].y - a.y) / C) + H; int m = x < 0 || z < 0 || x >= W || z >= W ? int.MaxValue : need[z * W + x]; r[k] = m == int.MaxValue ? 999f : m * 0.5f; } return r;
        }
        // the Watcher's mountain by the rig's own rule (highest ground 500 to searchRadiusM out, 64 m cells, then 8 m), inside the land's edge
        static Vector3 Peak(TerrainGen g, Vector3 sp, float radius, Vector2 mid, float edge)
        {
            const float cell = 64f; float best = float.MinValue; Vector3 pk = sp; float R = radius + 1000f, x0 = Mathf.Max(mid.x - edge, sp.x - R), x1 = Mathf.Min(mid.x + edge, sp.x + R), z0 = Mathf.Max(mid.y - edge, sp.z - R), z1 = Mathf.Min(mid.y + edge, sp.z + R);
            for (float z = z0; z <= z1; z += cell) for (float x = x0; x <= x1; x += cell) { float d = new Vector2(x - sp.x, z - sp.z).magnitude; if (d > radius || d < 500f) continue; float h = g.Height(x, z); if (h > best) { best = h; pk = new Vector3(x, h, z); } }
            var c = pk; for (float dz = -cell; dz <= cell; dz += 8f) for (float dx = -cell; dx <= cell; dx += 8f) { float y = g.Height(c.x + dx, c.z + dz); if (y > pk.y) pk = new Vector3(c.x + dx, y, c.z + dz); }
            return pk;
        }
        // his eye by the rig's own rule (CrashWatchRig.Seat): from the peak toward the wake place until the ground has dropped by seatDrop of his height; the eye at 0.90 of it. It was read from the bare peak before, where he does not sit
        static Vector3 Eye(TerrainGen g, Vector3 pk, Vector3 sp, CrashWatchSettings S)
        {
            float H = Mathf.Max(10f, S.heightM), want = S.seatDrop * H, got = 0f; var to = new Vector2(sp.x - pk.x, sp.z - pk.z); float reach = Mathf.Min(to.magnitude - 300f, Mathf.Max(600f, 0.9f * H)); to = to.normalized; var seat = pk;
            for (float s = 0f; s <= reach; s += 8f) { float x = pk.x + to.x * s, z = pk.z + to.y * s, y = g.Height(x, z), drop = pk.y - y; if (drop > got) { got = drop; seat = new Vector3(x, y, z); } if (drop >= want) break; }
            return seat + Vector3.up * (0.90f * H);
        }
        static bool Seen(TerrainGen g, float x, float z, Vector3 eye) { var p = new Vector3(x, g.Height(x, z) + EyeUpM, z); var d = eye - p; int n = Mathf.Max(2, Mathf.CeilToInt(new Vector2(d.x, d.z).magnitude / 10f)); for (int k = 1; k < n; k++) { var q = p + d * (k / (float)n); if (g.Height(q.x, q.z) > q.y) return false; } return true; }
        static float Steepest(TerrainGen g, float x, float z, float ray) { float worst = 0f, h00 = g.Height(x, z); for (int a = 0; a < 36; a++) { float r = a * 10f * Mathf.Deg2Rad, sx = Mathf.Sin(r), sz = Mathf.Cos(r), h0 = h00; for (float d = 1f; d <= ray; d += 1f) { float h = g.Height(x + sx * d, z + sz * d); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0)) * Mathf.Rad2Deg); h0 = h; } } return worst; }

        // the sleepers' rule (CrashWatchSleepers.Place without the list) on this land: how many of its candidates each test turns away, and how many sleepers it places
        static string Sleepers(TerrainGen g, int seed, Vector3 crash, Vector3 eye, CrashWatchSettings S)
        {
            int all = 0, steepN = 0, wetN = 0, hidN = 0, good = 0;
            for (int a = 0; a < 72; a++) for (float m = S.sleeperRingM.x; m <= S.sleeperRingM.y; m += 20f)
            {
                float rad = (a * 5f + seed * 37f) * Mathf.Deg2Rad; var q = new Vector2(crash.x + Mathf.Sin(rad) * m, crash.z + Mathf.Cos(rad) * m); all++;
                float st = Steepest(g, q.x, q.y, S.sleeperRayM); bool steep = st > S.sleeperRayDeg, wet = !(g.Info(q.x, q.y, S.sleeperWaterM + 4f).WaterDist > S.sleeperWaterM), hid = !Seen(g, q.x, q.y, eye);
                if (steep) steepN++; if (wet) wetN++; if (hid) hidN++; if (steep || wet || hid) continue; good++;
            }
            int put = 0; var avoid = new List<Vector3> { crash }; var reads = new CrashWatchSleepers.Reads(); while (put < S.sleeperN) { var o = CrashWatchSleepers.Place(S, g, crash, eye, false, seed, avoid, reads); if (!o.Ok) break; put++; avoid.Add(o.At); } // the game's own choice, not a copy of it
            string how = ""; if (put < S.sleeperN) { var all3 = new List<CrashWatchSleepers.Spot>(); if (CrashWatchSleepers.Together(S, g, crash, eye, seed, S.sleeperN, reads, all3, out float farM)) { put = all3.Count; how = $" (chosen together, out to {farM:0} m)"; } }
            return $"{put} of {S.sleeperN} placed{how}; {all} candidates: too steep {steepN}, water {wetN}, hidden from the Watcher {hidN}, pass {good}";
        }

        // 5b: does each hull's own cut show? On its gouge (as wide as it is cut) and on the 4 m round the hull: how much of it is torn earth, how much of that he sees (under 4 cm of snow), how far the land moved, the snow's lie there.
        //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwLandCompare.Cuts [-cw12k]
        static string Look(TerrainGen g, IEnumerable<Vector2> pts)
        {
            int n = 0, torn = 0, seen = 0, buried = 0; float moved = 0f, lie = 0f;
            foreach (var p in pts) { float h = g.Height(p.x, p.y), gx = (g.Height(p.x + 0.5f, p.y) - g.Height(p.x - 0.5f, p.y)), gz = (g.Height(p.x, p.y + 0.5f) - g.Height(p.x, p.y - 0.5f)), sl = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg, sh = 1f, l = g.Stamps.SnowShareAt(p.x, p.y); var k = g.KindAt(p.x, p.y, h, sl, ref sh); n++; moved += Mathf.Abs(h - g.BareHeight(p.x, p.y)); lie += l; if (l >= CrashLayout.R.TornBuryShare) buried++; if (k == GE.Survival.Core.GroundKind.TornEarth) { torn++; if (sh * (g.BornSnowM > 0f ? g.BornSnowM : 0.2f) < 0.04f) seen++; } }
            if (n == 0) return "none of it lies clear of the hull"; return $"torn {100 * torn / n} %, seen {100 * seen / n} %, moved {100f * moved / n:0} cm, lie {lie / n:0.0}, under a drift {100 * buried / n} %";
        }
        public static void Cuts()
        {
            int code = 0; try
            {
                bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw12k") >= 0; var t = CwLayerSheets.LandSet(on); CrashLayout.ReadSheet(); // Make alone reads no sheet, the game's cut does
                for (int id = 1; id <= 12; id++)
                {
                    var g = t.GameLand(id); if (t.bornSnowM > 0f) g.BornSnowM = t.bornSnowM; var site = CwLayerSheets.At(t, id); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)); if (!l.Ok) { Debug.Log($"CWCUT seed {id:00} REFUSED"); continue; } CrashLayout.Dress(g, l);
                    foreach (var p in l.Puts)
                    {
                        if (!p.WalkIn) continue; var line = new List<Vector2>(); var ring = new List<Vector2>(); var fw = p.Fwd; var rt = new Vector2(fw.y, -fw.x); float w = Mathf.Max(0.5f, p.F.GougeWidth * 0.5f);
                        for (float s = 0.5f; s < p.GougeM; s += 0.5f) for (float a = -w; a <= w; a += 0.5f) { var q = p.G0 - fw * s + rt * a; if (!p.Inside(q, 0.3f)) line.Add(q); }
                        for (float x = -p.Rad - 5f; x <= p.Rad + 5f; x += 0.5f) for (float z = -p.Rad - 5f; z <= p.Rad + 5f; z += 0.5f) { var q = p.Centre + new Vector2(x, z); if (!p.Inside(q, 0.3f) && p.Inside(q, 4f)) ring.Add(q); }
                        Debug.Log($"CWCUT {(on ? "12K" : "TODAY")} seed {id:00} {p.Name.Replace("Hauler_", "")}{(p.Side != null ? " on its side" : "")}{(p.Wake ? " (wake)" : "")}: GOUGE {p.GougeM:0} m: {Look(g, line)} | ROUND IT: {Look(g, ring)}");
                    }
                }
            }
            catch (System.Exception e) { code = 1; Debug.LogException(e); }
            EditorApplication.Exit(code);
        }

        public static void RunAndQuit()
        {
            int code = 0; var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); string[] tn = { "slide", "broken", "tumbled" };
            try
            {
                var ids = new List<int>(); foreach (var a in System.Environment.GetCommandLineArgs()) if (a.StartsWith("-cwSeeds=")) foreach (var x in a.Substring(9).Split(',')) ids.Add(int.Parse(x)); bool only = ids.Count > 0; /* -cwSeeds=1,2,3: those seeds, the 12 km land with the rule only */ if (!only) for (int i = 1; i <= 12; i++) ids.Add(i);
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNoPlace") >= 0) CrashLayout.R.WakeLandDeg = 0f; /* FORCED: no land is level enough, so every place is refused at the last guard: what a seed with no place costs */ float offM = CrashLayout.R.OffFlatM; foreach (int run in only ? new[] { 2 } : new[] { 0, 1, 2 })
                {
                    bool on = run > 0; var t = CwLayerSheets.LandSet(on); GE.Survival.Terrain.LandSide.SeedWind = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSeedWind") >= 0; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwBiomes") >= 0) { GE.Survival.Terrain.LandGeo.On = true; t.shape.valley.deadForest = true; } /* land.biomes_by_land on, with the dead forest */ else if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwForest") >= 0) t.shape.valley.deadForest = true; CrashLayout.R.OffFlatM = run == 2 ? offM : 0f; string land = run == 0 ? "TODAY" : run == 1 ? "12KM-CENTRE" : "12KM-OFF"; int refused = 0, walkBad = 0;
                    foreach (int id in ids)
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew(); var g = t.GameLand(id); double made = sw.Elapsed.TotalSeconds; var site = CwLayerSheets.At(t, id); g.Stamps = new LandStamps(); var c0 = new Vector2(site.x, site.z);
                        // the land about the start place, before anything is cut
                        string rel = ""; foreach (float r in new[] { 60f, 100f, 200f }) { float lo = float.MaxValue, hi = float.MinValue, sum = 0f; int n = 0, wet = 0, over25 = 0; for (float z = -r; z <= r; z += 4f) for (float x = -r; x <= r; x += 4f) { if (x * x + z * z > r * r) continue; var p = c0 + new Vector2(x, z); float h = g.BareHeight(p.x, p.y), sl = Slope(g, p); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); sum += sl; n++; if (Wet(g, p)) wet++; if (sl > 25f) over25++; } rel += $" r{r:0}: relief {hi - lo:0.0} m, mean slope {sum / n:0.0}, over 25 deg {100f * over25 / n:0} %, water {100f * wet / n:0} %;"; }
                        float wind = CrashLayout.WindTowardDeg(g, site); string old = null; double layOld = 0; string Sum(CrashLayout q) => $"{(q.Ok ? "placed" : "REFUSED")} {q.ShiftUpM:0.000} {q.ShiftRightM:0.000} {q.OffWindDeg:0.000} {q.RoughM:0.000} near {q.NearS:0.000}; " + string.Join(" ", q.Puts.ConvertAll(p => $"{p.At.x:0.000},{p.At.y:0.000},{p.Yaw:0.000}")) + "; " + string.Join(" ", q.Fires.ConvertAll(f => $"{f.At.x:0.000},{f.At.y:0.000}"));
                        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwBothSearches") >= 0) { CrashLayout.FastSearch = false; sw.Restart(); var o = CrashLayout.Make(g, site, wind); layOld = sw.Elapsed.TotalSeconds; old = Sum(o); CrashLayout.FastSearch = true; g.Stamps = new LandStamps(); }
                        sw.Restart(); var l = CrashLayout.Make(g, site, wind); double lay = sw.Elapsed.TotalSeconds; if (old != null) { bool same = Sum(l) == old; if (!same) code = 1; Debug.Log($"CWCMP {land} seed {id:00} SEARCHES {(same ? "the SAME crash" : "FAIL: DIFFERENT")}: {(l.Ok ? "placed" : "REFUSED")}, before {layOld:0.0} s, now {lay:0.0} s" + (same ? "" : $" | {old} | {Sum(l)}")); }
                        if (!l.Ok && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWhy") >= 0) foreach (float m in new[] { 200f }) Debug.Log($"CWCMP {land} seed {id:00} WHY {CrashLayout.Why(g, site, wind, m)}"); if (!l.Ok) { refused++; code = 1; Debug.Log($"CWCMP {land} seed {id:00} REFUSED as {tn[l.Type]}; {string.Join("; ", l.Notes)} |{rel} wind toward {wind:0}"); }
                        else
                        {
                            float meanS = 0f, maxS = 0f; int ns = 0, outside = 0; float farthest = 0f; string walk = ""; int bad = 0; string far = "";
                            foreach (var p in l.Puts) { float sl = Slope(g, p.Centre); meanS += sl; maxS = Mathf.Max(maxS, sl); ns++; float d = Vector2.Distance(p.Centre, c0); farthest = Mathf.Max(farthest, d); if (d > 60f) outside++; float w = WetOnWay(g, l.WakePut.Centre, p.Centre); if (w > 0f) { bad++; walk += $" {p.Name} {w:0} m;"; } }
                            if (bad > 0) { walkBad++; code = 1; }
                            int fireWet = 0; foreach (var f in l.Fires) { if (Wet(g, f.At)) fireWet++; if (f.Kind == "far" || f.Kind == "ring") far += $" {f.Kind} {Vector2.Distance(f.At, l.WakePut.Centre):0}{(WetOnWay(g, l.WakePut.Centre, f.At) > 0f ? " (WATER ON THE WAY)" : "")},"; }
                            Vector2 mid = on ? new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - g.Valley.SpawnM : Vector2.zero; var wakeAt = new Vector3(l.Stand.x, g.Height(l.Stand.x, l.Stand.y), l.Stand.y); var pk = Peak(g, wakeAt, S.searchRadiusM, mid, on ? Land12k.EdgeM : TerrainOne.EdgeM); var eye = Eye(g, pk, wakeAt, S);
                            int seen = 0; foreach (var p in l.Puts) if (Seen(g, p.Centre.x, p.Centre.y, eye)) seen++;
                            { float own = g.Valley.RegionalWindDeg, offW = Mathf.Abs(Mathf.DeltaAngle(l.WindToward, own)); bool byW = GE.Survival.Terrain.LandSide.BySeedWind(g), okW = !byW || offW <= 5.01f; if (!okW) code = 1;
                              Debug.Log($"CWCMP {land} seed {id:00} WIND{(okW ? "" : " FAIL")} toward {l.WindToward:0.000} where the crash lies, the seed's own {own:0.0}, {offW:0.0} apart ({(byW ? "asked" : "not asked")})"); }
                            if (g.Valley?.Forest != null) { var fo = g.Valley.Forest; float a = fo.Share(l.Stand.x, l.Stand.y), b = fo.Share(l.WakePut.At.x, l.WakePut.At.y); bool by = CrashLayout.ByShare(g), okF = !by || (a >= CrashLayout.ForestShareLeast && b >= CrashLayout.ForestShareLeast); if (!okF) code = 1; Debug.Log($"CWCMP {land} seed {id:00} FOREST{(okF ? "" : " FAIL")} share {a:0.00} where he wakes, {b:0.00} at the nose ({(by ? "asked" : "not asked: land.biomes_by_land is off")})"); }
                            Debug.Log($"CWCMP {land} seed {id:00} PLACED {tn[l.Type]}; moved {Mathf.Sqrt(l.ShiftUpM * l.ShiftUpM + l.ShiftRightM * l.ShiftRightM):0} m, turned {l.OffWindDeg - l.RolledOffWindDeg:+0;-0;0}; unevenness {l.RoughM:0.0} m; slope under the pieces mean {meanS / ns:0.0} most {maxS:0.0}, under the wake place {l.WakeLandWasDeg:0.0}, shelf {(l.Shelf != null ? "yes" : "no")}; water nearest the crash {l.ShapeToWaterM:0.0} m; dry walk to every piece {(bad == 0 ? "yes" : "NO:" + walk)}; fires in water {fireWet}; fires from the wake hull, m:{far} pieces over 60 m from the start {outside} of {ns}, farthest {farthest:0}; wind toward {wind:0}; Watcher: peak {pk.x:0},{pk.z:0}, {pk.y - g.Height(site.x, site.z):0} m up, {new Vector2(pk.x - site.x, pk.z - site.z).magnitude:0} m off, sees his place {(Seen(g, l.Stand.x, l.Stand.y, eye) ? "yes" : "NO")} and {seen} of {ns} pieces |{rel} land {made:0.0} s, layout {lay:0.0} s");
                            { float near = float.MaxValue; int inC = 0, firesIn = 0; foreach (var p in l.Puts) { near = Mathf.Min(near, Vector2.Distance(p.Centre, c0) - p.Rad); if (Vector2.Distance(p.Centre, c0) < 60f) inC++; } foreach (var f in l.Fires) if (Vector2.Distance(f.At, c0) < 60f) firesIn++;
                              float gLo = float.MaxValue, gHi = float.MinValue; foreach (var p in l.Puts) { float h = g.BareHeight(p.Centre.x, p.Centre.y); gLo = Mathf.Min(gLo, h); gHi = Mathf.Max(gHi, h); }
                              Debug.Log($"CWCMP {land} seed {id:00} PLACE he wakes {Vector2.Distance(l.Stand, c0):0} m from the start centre, bearing {CrashLayout.Bearing(l.Stand - c0):0}; pieces in the 60 m circle {inC} of {l.Puts.Count}, fires in it {firesIn} of {l.Fires.Count}; the pieces span {gHi - gLo:0.0} m of height; the circle lies {g.BareHeight(c0.x, c0.y) - g.BareHeight(l.Stand.x, l.Stand.y):+0.0;-0.0} m against his place; dry walk to the circle {(WetOnWay(g, l.Stand, c0) == 0f ? "yes" : "NO")}"); }
                            { var to = new List<Vector2>(); var nm = new List<string>(); foreach (var p in l.Puts) if (!p.Wake) { to.Add(p.Centre); nm.Add(p.Name); } foreach (var f in l.Fires) if (f.Kind == "far") { to.Add(f.At); nm.Add("far fire"); }
                              var e = EasiestWay(g, l.Stand, to); int wk = 0; string over = ""; for (int k = 0; k < e.Length; k++) { if (e[k] > e[wk]) wk = k; if (e[k] > 35f) over += $" {nm[k]} {e[k]:0};"; } var keep = g.Stamps; g.Stamps = new LandStamps(); float bareS = 0f; foreach (var p in l.Puts) bareS = Mathf.Max(bareS, Slope(g, p.Centre)); g.Stamps = keep;
                              Debug.Log($"CWCMP {land} seed {id:00} WAY on foot, the steepest 2 m step he cannot avoid: {e[wk]:0.0} deg, to {nm[wk]}{(over == "" ? "" : "; over 35:" + over)}; the bare land under the pieces is {bareS:0.0} deg at most"); }
                            Debug.Log($"CWCMP {land} seed {id:00} SLEEPERS {Sleepers(g, id, wakeAt, eye, S)}");
                        }
                    }
                    CrashLayout.R.OffFlatM = offM; Debug.Log($"CWCMP {land} SUM: refused {refused}, seeds with a wet walk {walkBad}");
                }
            }
            catch (System.Exception e) { Debug.LogError("CWCMP Exception " + e); code = 3; }
            EditorApplication.Exit(code);
        }
    }
}
