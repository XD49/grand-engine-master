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
        // the Watcher's mountain by the rig's own rule (highest ground 500 to searchRadiusM out, 64 m cells, then 8 m), inside the land's edge
        static Vector3 Peak(TerrainGen g, Vector3 sp, float radius, Vector2 mid, float edge)
        {
            const float cell = 64f; float best = float.MinValue; Vector3 pk = sp; float R = radius + 1000f, x0 = Mathf.Max(mid.x - edge, sp.x - R), x1 = Mathf.Min(mid.x + edge, sp.x + R), z0 = Mathf.Max(mid.y - edge, sp.z - R), z1 = Mathf.Min(mid.y + edge, sp.z + R);
            for (float z = z0; z <= z1; z += cell) for (float x = x0; x <= x1; x += cell) { float d = new Vector2(x - sp.x, z - sp.z).magnitude; if (d > radius || d < 500f) continue; float h = g.Height(x, z); if (h > best) { best = h; pk = new Vector3(x, h, z); } }
            var c = pk; for (float dz = -cell; dz <= cell; dz += 8f) for (float dx = -cell; dx <= cell; dx += 8f) { float y = g.Height(c.x + dx, c.z + dz); if (y > pk.y) pk = new Vector3(c.x + dx, y, c.z + dz); }
            return pk;
        }
        static bool Seen(TerrainGen g, float x, float z, Vector3 eye) { var p = new Vector3(x, g.Height(x, z) + EyeUpM, z); var d = eye - p; int n = Mathf.Max(2, Mathf.CeilToInt(new Vector2(d.x, d.z).magnitude / 10f)); for (int k = 1; k < n; k++) { var q = p + d * (k / (float)n); if (g.Height(q.x, q.z) > q.y) return false; } return true; }
        static float Steepest(TerrainGen g, float x, float z, float ray) { float worst = 0f, h00 = g.Height(x, z); for (int a = 0; a < 36; a++) { float r = a * 10f * Mathf.Deg2Rad, sx = Mathf.Sin(r), sz = Mathf.Cos(r), h0 = h00; for (float d = 1f; d <= ray; d += 1f) { float h = g.Height(x + sx * d, z + sz * d); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0)) * Mathf.Rad2Deg); h0 = h; } } return worst; }

        // the sleepers' rule (CrashWatchSleepers.Place without the list) on this land: how many of its candidates each test turns away, and how many sleepers it places
        static string Sleepers(TerrainGen g, int seed, Vector3 crash, Vector3 eye, CrashWatchSettings S)
        {
            int all = 0, steepN = 0, wetN = 0, hidN = 0, good = 0; var ok = new List<(Vector2 at, float score)>();
            for (int a = 0; a < 72; a++) for (float m = S.sleeperRingM.x; m <= S.sleeperRingM.y; m += 20f)
            {
                float rad = (a * 5f + seed * 37f) * Mathf.Deg2Rad; var q = new Vector2(crash.x + Mathf.Sin(rad) * m, crash.z + Mathf.Cos(rad) * m); all++;
                float st = Steepest(g, q.x, q.y, S.sleeperRayM); bool steep = st > S.sleeperRayDeg, wet = !(g.Info(q.x, q.y, S.sleeperWaterM + 4f).WaterDist > S.sleeperWaterM), hid = !Seen(g, q.x, q.y, eye);
                if (steep) steepN++; if (wet) wetN++; if (hid) hidN++; if (steep || wet || hid) continue; good++; ok.Add((q, st + Mathf.Abs(m - 400f) * 0.02f));
            }
            ok.Sort((x, y) => x.score.CompareTo(y.score)); var put = new List<Vector2>(); var c2 = new Vector2(crash.x, crash.z);
            foreach (var o in ok) { if (put.Count >= S.sleeperN) break; bool bad = false; foreach (var p in put) if (Vector2.Distance(p, o.at) < S.sleeperApartM || Vector2.Angle(p - c2, o.at - c2) < S.sleeperTurnDeg) bad = true; if (!bad) put.Add(o.at); }
            return $"{put.Count} of {S.sleeperN} placed; {all} candidates: too steep {steepN}, water {wetN}, hidden from the Watcher {hidN}, pass {good}";
        }

        public static void RunAndQuit()
        {
            int code = 0; var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); string[] tn = { "slide", "broken", "tumbled" };
            try
            {
                float eyeOver = 0f; foreach (var a in System.Environment.GetCommandLineArgs()) if (a.StartsWith("-cwEyeOver=")) eyeOver = float.Parse(a.Substring(11), System.Globalization.CultureInfo.InvariantCulture);
                foreach (bool on in new[] { false, true })
                {
                    var t = CwLayerSheets.LandSet(on); string land = on ? "12KM" : "TODAY"; int refused = 0, walkBad = 0;
                    for (int id = 1; id <= 12; id++)
                    {
                        var sw = System.Diagnostics.Stopwatch.StartNew(); var g = t.GameLand(id); double made = sw.Elapsed.TotalSeconds; var site = CwLayerSheets.At(t, id); g.Stamps = new LandStamps(); var c0 = new Vector2(site.x, site.z);
                        // the land about the start place, before anything is cut
                        string rel = ""; foreach (float r in new[] { 60f, 100f, 200f }) { float lo = float.MaxValue, hi = float.MinValue, sum = 0f; int n = 0, wet = 0, over25 = 0; for (float z = -r; z <= r; z += 4f) for (float x = -r; x <= r; x += 4f) { if (x * x + z * z > r * r) continue; var p = c0 + new Vector2(x, z); float h = g.BareHeight(p.x, p.y), sl = Slope(g, p); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); sum += sl; n++; if (Wet(g, p)) wet++; if (sl > 25f) over25++; } rel += $" r{r:0}: relief {hi - lo:0.0} m, mean slope {sum / n:0.0}, over 25 deg {100f * over25 / n:0} %, water {100f * wet / n:0} %;"; }
                        float wind = CrashLayout.WindTowardDeg(g, site); sw.Restart(); var l = CrashLayout.Make(g, site, wind); double lay = sw.Elapsed.TotalSeconds;
                        if (!l.Ok) { refused++; code = 1; Debug.Log($"CWCMP {land} seed {id:00} REFUSED as {tn[l.Type]}; {string.Join("; ", l.Notes)} |{rel} wind toward {wind:0}"); }
                        else
                        {
                            float meanS = 0f, maxS = 0f; int ns = 0, outside = 0; float farthest = 0f; string walk = ""; int bad = 0; string far = "";
                            foreach (var p in l.Puts) { float sl = Slope(g, p.Centre); meanS += sl; maxS = Mathf.Max(maxS, sl); ns++; float d = Vector2.Distance(p.Centre, c0); farthest = Mathf.Max(farthest, d); if (d > 60f) outside++; float w = WetOnWay(g, l.WakePut.Centre, p.Centre); if (w > 0f) { bad++; walk += $" {p.Name} {w:0} m;"; } }
                            if (bad > 0) { walkBad++; code = 1; }
                            int fireWet = 0; foreach (var f in l.Fires) { if (Wet(g, f.At)) fireWet++; if (f.Kind == "far" || f.Kind == "ring") far += $" {f.Kind} {Vector2.Distance(f.At, l.WakePut.Centre):0}{(WetOnWay(g, l.WakePut.Centre, f.At) > 0f ? " (WATER ON THE WAY)" : "")},"; }
                            Vector2 mid = on ? new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - g.Valley.SpawnM : Vector2.zero; var pk = Peak(g, site, S.searchRadiusM, mid, on ? Land12k.EdgeM : TerrainOne.EdgeM); var eye = pk + Vector3.up * eyeOver;
                            int seen = 0; foreach (var p in l.Puts) if (Seen(g, p.Centre.x, p.Centre.y, eye)) seen++;
                            Debug.Log($"CWCMP {land} seed {id:00} PLACED {tn[l.Type]}; moved {Mathf.Sqrt(l.ShiftUpM * l.ShiftUpM + l.ShiftRightM * l.ShiftRightM):0} m, turned {l.OffWindDeg - l.RolledOffWindDeg:+0;-0;0}; unevenness {l.RoughM:0.0} m; slope under the pieces mean {meanS / ns:0.0} most {maxS:0.0}, under the wake place {l.WakeLandWasDeg:0.0}, shelf {(l.Shelf != null ? "yes" : "no")}; water nearest the crash {l.ShapeToWaterM:0.0} m; dry walk to every piece {(bad == 0 ? "yes" : "NO:" + walk)}; fires in water {fireWet}; fires from the wake hull, m:{far} pieces over 60 m from the start {outside} of {ns}, farthest {farthest:0}; wind toward {wind:0}; Watcher: peak {pk.x:0},{pk.z:0}, {pk.y - g.Height(site.x, site.z):0} m up, {new Vector2(pk.x - site.x, pk.z - site.z).magnitude:0} m off, sees his place {(Seen(g, l.Stand.x, l.Stand.y, eye) ? "yes" : "NO")} and {seen} of {ns} pieces |{rel} land {made:0.0} s, layout {lay:0.0} s");
                            Debug.Log($"CWCMP {land} seed {id:00} SLEEPERS {Sleepers(g, id, site, eye, S)}");
                        }
                    }
                    Debug.Log($"CWCMP {land} SUM: refused {refused}, seeds with a wet walk {walkBad}");
                }
            }
            catch (System.Exception e) { Debug.LogError("CWCMP Exception " + e); code = 3; }
            EditorApplication.Exit(code);
        }
    }
}
