using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // TOWER-1, numbers for the plan, nothing built: the Watcher's eye where the game puts it today (the seat by CrashWatchRig.Seat's own walk, the eye node of its own model) against an eye on top of a tower
    // that stands on the land's highest cell (LandTiers.Tower), for a few tower heights. For each eye: the share of ground it sees round the wreck, whether it sees the wreck, the sleeper_first places
    // (the one row with seen_by = watcher) and the cover rocks' groups. With land.start_low off and on.
    // -executeMethod GE.Survival.Place.EditorTools.TowerCount.RunAndQuit -tcOut <file> [-tcSeeds 1,2,4,7,19] [-tcHigh 60,120,240]
    public static class TowerCount
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        // the model's eye as shares of the figure's height: how high over the feet, how far in front of the middle (turned upright as CrashWatchRig.MakeWatcher does)
        static void Model(out float up, out float front)
        {
            var m = Object.Instantiate(Resources.Load<GameObject>("CrashWatch/Watcher_v04_greybox")).transform; m.position = Vector3.zero; Transform body = null, head = null, eye = null;
            foreach (var t in m.GetComponentsInChildren<Transform>(true)) { if (t.name.Contains("Body")) body = t; else if (t.name.Contains("Head")) head = t; if (t.name.Contains("Eye")) eye = t; }
            Bounds B(Transform t) => t.GetComponent<Renderer>().bounds; if (B(head).max.y < B(body).max.y * 0.5f) { var q = Quaternion.Euler(-90f, 0f, 0f); foreach (Transform c in body) { c.position = q * c.position; c.rotation = q * c.rotation; } }
            float h = B(head).max.y - B(body).min.y; var e = B(eye).center; up = (e.y - B(body).min.y) / h; front = new Vector2(e.x, e.z).magnitude / h; Object.DestroyImmediate(m.gameObject);
        }
        static Vector3 Today(TerrainGen g, CrashWatchSettings S, Vector3 sp, Vector3 peak, float up, float front, out Vector3 seat)
        {
            float H = S.heightM; var to = new Vector3(sp.x - peak.x, 0f, sp.z - peak.z); float far = to.magnitude; to /= far; seat = peak; float got = 0f;
            for (float s = 0f; s <= Mathf.Min(far - 300f, Mathf.Max(600f, 0.9f * H)); s += 8f) { var p = peak + to * s; float y = g.Height(p.x, p.z), drop = peak.y - y; if (drop > got) { got = drop; seat = new Vector3(p.x, y, p.z); } if (drop >= S.seatDrop * H) break; }
            return seat + Vector3.up * up * H + to * front * H;
        }
        static float Share(TerrainGen g, Vector3 eye, Vector3 c, float lo, float hi)
        {
            var l = new List<Vector2>(); for (float z = -hi; z <= hi; z += 20f) for (float x = -hi; x <= hi; x += 20f) { float d = new Vector2(x, z).magnitude; if (d >= lo && d <= hi) l.Add(new Vector2(c.x + x, c.z + z)); }
            int n = 0; Parallel.For(0, l.Count, i => { if (CrashWatchRocks.LandSeen(g, eye, l[i].x, l[i].y)) System.Threading.Interlocked.Increment(ref n); }); return 100f * n / l.Count;
        }
        public static void RunAndQuit()
        {
            int code = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("TOWER " + s); } bool on0 = LandGeo.On, low0 = LandGeo.StartLow;
            try
            {
                Model(out float up, out float front); Say($"the model's eye: {up:0.000} of the figure's height over its feet, {front:0.000} in front of its middle");
                var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); var highs = System.Array.ConvertAll((Arg("-tcHigh") ?? "60,120,240").Split(','), float.Parse); var faults = new List<string>(); var row = PlaceRule.All(TableReader.Get("places"), faults).Find(r => r.Id == "sleeper_first");
                LandGeo.On = true;
                foreach (var word in (Arg("-tcSeeds") ?? "1,2,4,7,19").Split(',')) foreach (bool low in new[] { false, true })
                {
                    int seed = int.Parse(word); LandGeo.StartLow = low; CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(true); t.shape.valley.deadForest = true; var g = t.GameLand(seed); var site = CwLayerSheets.At(t, seed); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site));
                    var at = l.Ok ? l.Stand : new Vector2(site.x, site.z); var crash = new Vector3(at.x, g.Height(at.x, at.y), at.y); string name = $"seed {seed} {(low ? "NEW START" : "TODAY'S START")}";
                    // the peak: the highest drawn ground within 60 m of the land's highest cell
                    int cell = g.Valley.Tiers.Tower; var rough = g.Valley.Geo.Place(cell);
                    var peak = new Vector3(rough.x, g.Height(rough.x, rough.y), rough.y); for (float z = -60f; z <= 60f; z += 4f) for (float x = -60f; x <= 60f; x += 4f) { float h = g.Height(rough.x + x, rough.y + z); if (h > peak.y) peak = new Vector3(rough.x + x, h, rough.y + z); }
                    Say($"{name}: the wreck {(l.Ok ? "placed" : "REFUSED")}, he wakes at ({at.x:0}, {at.y:0}), {(at - new Vector2(site.x, site.z)).magnitude:0} m from the start place, the wind toward {l.WindToward:0}; the peak ({peak.x:0}, {peak.z:0}), {peak.y - crash.y:0} m over him, {new Vector2(peak.x - crash.x, peak.z - crash.z).magnitude:0} m away");
                    var eyes = new List<(string n, Vector3 e)>(); var e0 = Today(g, S, crash, peak, up, front, out var seat); eyes.Add(("today's body", e0)); foreach (float hi in highs) eyes.Add(($"tower {hi:0} m", peak + Vector3.up * hi));
                    Say($"{name}: today's seat ({seat.x:0}, {seat.z:0}), {peak.y - seat.y:0} m under the peak; its eye ({e0.x:0}, {e0.z:0}), {e0.y - peak.y:+0;-0} m against the peak, {new Vector2(e0.x - crash.x, e0.z - crash.z).magnitude:0} m from him");
                    List<Vector2> was = null;
                    foreach (var (n, e) in eyes)
                    {
                        var p = PlaceShadow.World(seed, g, crash, e).Place(row, out string why); var sl = new List<Vector3>(); string s = ""; if (p != null) foreach (var q in p.At) { sl.Add(new Vector3(q.x, 0f, q.y)); s += $" ({q.x:0}, {q.y:0})"; }
                        int kept = 0; if (was == null) was = p?.At ?? new List<Vector2>(); foreach (var q in was) if (CrashWatchRocks.LandSeen(g, e, q.x, q.y)) kept++;
                        var no = new int[7]; var rocks = CrashWatchRocks.Rule(S, g, crash, e, seed, sl, no, out int tried, out int ok, out _); float away = new Vector2(e.x - crash.x, e.z - crash.z).magnitude;
                        Say($"{name}, {n}: sees him where he wakes {(CrashWatchRocks.LandSeen(g, e, crash.x, crash.z) ? "YES" : "no")}; sees of the ground within 300 m {Share(g, e, crash, 0f, 300f):0} %, 300 to 600 m {Share(g, e, crash, 300f, 600f):0} %, 600 to 1700 m {Share(g, e, crash, 600f, 1700f):0} %; looks down {Mathf.Atan2(e.y - crash.y, away) * Mathf.Rad2Deg:0.0} deg from {away:0} m; sleeper_first {(p == null ? "FAULT " + why : $"{p.At.Count} of {row.Count}, dropped {(p.Dropped.Count == 0 ? "none" : string.Join(" ", p.Dropped))}:{s}")}; of today's {was.Count} it sees {kept}; cover rocks {rocks.Count} groups");
                    }
                }
            }
            catch (System.Exception e) { code = 1; Say("FAIL " + e); }
            LandGeo.On = on0; LandGeo.StartLow = low0; File.WriteAllLines(Arg("-tcOut"), o); EditorApplication.Exit(code);
        }
    }
}
