using System.Collections; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Linq; using UnityEngine; using Debug = UnityEngine.Debug;
using GE.Survival.One; using GE.Survival.Terrain; using GE.Survival.CrashWatch; using GE.Survival.FireScene; using GE.Survival.Fire; using GE.Survival.Snow; using GE.Survival.Core;
namespace GE.Survival.WatchBeam
{
    // WIND-RAYS-1: the same fire from one save burnt through one whole night several times over, side by side; the copies differ only in when they ask the
    // wind rays. Compiled only with GE_BUILDWALK. Started with: -gerays <save> <folder for the answers>
    // SET BY THE COMPARISON, not the game: the wind (6 m/s with gusts), its turn a third into the night, a wall two thirds in, wood laid on by a timetable.
    // With -geall: ALL the wood of the save the game would ask for, the wind turned at uneven times (never on a count), counts every 5 s, the copies
    // stepped in a changing order (the first one pays for the cold cache), and every step but the very first is in the cost.
    // The copies do not melt the snow, their wood does not roll, no snow falls. The fire's own steps (0.1 s) and rules are the game's.
    public sealed class RaysCompare : MonoBehaviour
    {
        static float feedCm = 11f, feedS = 45f, feedWide = 0.25f; static int feedMost = 999; static bool whole; static int upTo; static readonly float[] turnAt = { 0.11f, 0.24f, 0.37f, 0.52f, 0.71f, 0.86f }, turnBy = { 60f, -90f, 45f, 120f, -60f, 90f }; // -gefeed <cm>,<every s>,<how far from the middle, m>,<at most so many>
        static string save, to; TerrainOne T; OneRig O;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-gerays"); if (i < 0 || i + 2 >= a.Length) return; whole = System.Array.IndexOf(a, "-geall") > 0; int m = System.Array.IndexOf(a, "-geplaces"); if (m > 0) upTo = int.Parse(a[m + 1]); save = a[i + 1]; to = a[i + 2]; int k = System.Array.IndexOf(a, "-gefeed"); if (k > 0) { var v = a[k + 1].Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); feedCm = v[0]; feedS = v[1]; feedWide = v[2]; feedMost = (int)v[3]; } Directory.CreateDirectory(to);
            CrashWatchRig.ForceOn = true; Application.runInBackground = true; var g = new GameObject("rays compare"); DontDestroyOnLoad(g); g.AddComponent<RaysCompare>();
        }
        void Say(string s) { Debug.Log("RAYS " + s); File.AppendAllText(Path.Combine(to, "facts.txt"), s + "\n"); }
        // the snow as the copies see it: the game's, but nothing they do changes it
        sealed class Seen : IWoodSnow { public GridWoodSnow G; public float SurfaceAt(Vector2 p) => G.SurfaceAt(p); public float Melt(Vector2 p, float r, float m) => 0f; public float ShelterAt(Vector2 p) => G.ShelterAt(p); }
        sealed class Copy
        {
            public string Name; public WoodFire F; public GridWoodSnow G; public float Phase, NextCount; public readonly Queue<float> Wind = new Queue<float>(); public float WindSum;
            public double RayMs, WorstRay, StepRay, Ms, WorstMs; public int WorstN, N, FirstN; public double FirstMs; public float Oldest; public readonly List<float> Rays = new List<float>(), Steps = new List<float>(); public readonly Dictionary<int, int> Many = new Dictionary<int, int>();
            public bool Has, Yes; public float Left; public int Flips, Counts; public readonly List<(float t, bool yes, float left)> Said = new List<(float, bool, float)>(); public readonly List<(float kg, float kw)> Line = new List<(float, float)>();
        }
        float now; Vector2 windTo; float windMs; readonly List<Collider> walls = new List<Collider>(); readonly Dictionary<Collider, float> share = new Dictionary<Collider, float>();
        static float Kg(WoodFire f) { float k = 0f; foreach (var p in f.Pieces) foreach (var s in p.S) k += s.Kg; return k; }
        static float Kw(WoodFire f) { float k = 0f; foreach (var g in f.Groups) k += g.Kw; return k; }
        static WoodGroup Big(WoodFire f) { WoodGroup b = null; foreach (var g in f.Groups) if (!g.Held && (b == null || g.Kw > b.Kw)) b = g; return b; }
        static WoodPiece Same(WoodPiece p) => new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone };
        IEnumerator Run()
        {
            float t0 = Time.realtimeSinceStartup;
            while (true) { T = FindAnyObjectByType<TerrainOne>(); O = FindAnyObjectByType<OneRig>(); var R = CrashWatchRig.I; if (T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid) break; if (Time.realtimeSinceStartup - t0 > 240f) { Say("the world did not come up"); Application.Quit(2); yield break; } yield return null; }
            for (float u = Time.time + 5f; Time.time < u;) yield return null;
            Say($"{Path.GetFileName(save)}: {O.LoadDebug(save)}"); for (float u = Time.time + 6f; Time.time < u;) yield return null;
            var rig = FindAnyObjectByType<WoodFireRig>(); var snow = O.Snow; var L = rig.Last; var hot = Big(rig.W); if (hot == null) { Say("no fire in this save"); Application.Quit(2); yield break; }
            var at = hot.At; float reach = hot.Radius + 4f, night = DayClock.NightS(O.DaySettings.clock); windTo = snow.WindToward; walls.AddRange(snow.ExtraWalls); foreach (var k in snow.ExtraShare) share[k.Key] = k.Value;
            var from = rig.W.Pieces.Where(p => !p.Held && (whole || !p.Carried && p.S.Any(s => (s.At - at).magnitude < reach))).ToList(); var f0 = snow.Settings.felt; var gd = O.Valley.Ground;
            Say($"the fire: {hot.Kw:0.0} kW, {rig.W.Groups.Count} fires in the save, {from.Count} of its {rig.W.Pieces.Count} pieces copied{(whole ? " (all he does not hold)" : $" (within {reach:0.0} m)")} on {from.Select(p => (Mathf.FloorToInt(p.Mid.x), Mathf.FloorToInt(p.Mid.z))).Distinct().Count()} places, {from.Sum(p => p.S.Sum(s => s.Kg)):0.0} kg; the night {night:0} s; wind eats x(1 + {rig.Fire.windEatPerMs:0.00} per m/s)");
            if (upTo > 0)
            {
                // a made-up camp: cold branches laid on new places round the fire, one a place, until there are so many places
                (int, int) Sq(Vector3 v) => (Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.z)); var have = new HashSet<(int, int)>(from.SelectMany(p => p.S.Select(s => Sq(s.At)))); int made = 0;
                for (int r = 2; r < 14 && have.Count < upTo; r++) for (int x = -r; x <= r && have.Count < upTo; x++) for (int z = -r; z <= r && have.Count < upTo; z++) { if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) != r) continue; var v = new Vector3(Mathf.Floor(at.x) + x + 0.5f, 0f, Mathf.Floor(at.z) + z + 0.5f); if (have.Contains(Sq(v))) continue; v.y = gd.SurfaceHeight(v.x, v.z) + 0.05f; var p = rig.W.MakeOf("branch", 4f, 0.6f, 0.15f, v - Vector3.right * 0.3f, v + Vector3.right * 0.3f); p.Id = 2000000 + made++; from.Add(p); have.Add(Sq(v)); }
                Say($"MADE UP by the comparison: {made} cold branches laid one a place round the fire, {have.Count} places in all");
            }
            Copy New(string name, int spread, float phase)
            {
                var c = new Copy { Name = name, Phase = phase, F = new WoodFire(rig.W.Set) { HeldNeverCatch = rig.W.HeldNeverCatch }, G = new GridWoodSnow(snow.Field) { SpreadRays = spread } }; foreach (var p in from) c.F.Pieces.Add(Same(p));
                c.G.Clock = () => name == "every step" ? now * 100f : now; // every step: each answer is old by the next step (the rays never late)
                c.G.RayShelter = p => { long a = Stopwatch.GetTimestamp(); float v = WindRays(p); double ms = (Stopwatch.GetTimestamp() - a) * 1000.0 / Stopwatch.Frequency; c.RayMs += ms; c.StepRay += ms; return v; };
                c.F.Snow = new Seen { G = c.G }; return c;
            }
            float WindRays(Vector3 p) => SnowRig.Rays(f0, gd, p, windTo, f0.fireRayLowM, f0.fireRayHighM, snow.WallCollider, walls, share);
            var all = new[] { New("as it is", 0, 0f), New("spread", 2, 0f), New("as it is, asked 1 s later", 0, 1f), New("every step", 0, 0f) }; var last = all[all.Length - 1]; float low = 1e9f, lowAt = 0f, outAt = -1f; int turns = 0;
            float turn = Mathf.Round(night / 3f), wallAt = Mathf.Round(night * 2f / 3f), feedEvery = feedS; int nSteps = Mathf.RoundToInt(night / 0.1f), feeds = 0; GameObject wall = null; var rows = new List<string>(); long tick = Stopwatch.GetTimestamp();
            for (int i = 0; i < nSteps; i++)
            {
                now = i * 0.1f; windMs = Mathf.Max(0f, 6f + 1.5f * Mathf.Sin(now * 0.21f) + 1.0f * Mathf.Sin(now * 0.83f + 1f));
                if (whole && turns < turnAt.Length && now >= Mathf.Round(turnAt[turns] * night) + 0.3f) { float by = turnBy[turns++] * Mathf.Deg2Rad; windTo = new Vector2(windTo.x * Mathf.Cos(by) - windTo.y * Mathf.Sin(by), windTo.x * Mathf.Sin(by) + windTo.y * Mathf.Cos(by)); Say($"{now:0.0} s: the wind turns by {by * Mathf.Rad2Deg:0} degrees"); }
                if (!whole && Mathf.Abs(now - turn) < 0.05f) { windTo = new Vector2(-windTo.y, windTo.x); Say($"{now:0} s: the wind turns by 90 degrees"); }
                if (Mathf.Abs(now - wallAt) < 0.05f)
                {
                    wall = new GameObject("compare wall"); wall.hideFlags = HideFlags.DontSave; var bc = wall.AddComponent<BoxCollider>(); var up = new Vector3(-windTo.x, 0f, -windTo.y); var w = at + up * (hot0R(from, at) + 1f); w.y = gd.SurfaceHeight(w.x, w.z) + 0.8f;
                    wall.transform.SetPositionAndRotation(w, Quaternion.LookRotation(up)); bc.size = new Vector3(5f, 2.2f, 0.4f); Physics.SyncTransforms(); walls.Add(bc); share[bc] = 1f; Say($"{now:0} s: a wall 5 m long and 1.9 m high, {new Vector2(w.x - at.x, w.z - at.z).magnitude:0.0} m upwind of the fire's middle");
                }
                if (i > 0 && feeds < feedMost && i % Mathf.RoundToInt(feedEvery / 0.1f) == 0)
                {
                    feeds++; var dir = Quaternion.Euler(0f, feeds * 53f, 0f) * Vector3.forward; float y = gd.SurfaceHeight(at.x, at.z) + 0.15f; var m = new Vector3(at.x, Mathf.Max(y, at.y), at.z) + Quaternion.Euler(0f, feeds * 97f, 0f) * Vector3.forward * (feedWide <= 0.3f ? feedWide : feedWide * Mathf.Sqrt((feeds % 24) / 24f));
                    foreach (var c in all) { var p = c.F.MakeOf("log", feedCm, 0.6f, 0.15f, m - dir * 0.3f, m + dir * 0.3f); p.Id = 1000000 + feeds; c.F.Pieces.Add(p); }
                }
                for (int q = 0; q < all.Length; q++)
                {
                    var c = all[whole ? (q + i) % all.Length : q];
                    if (c.Phase > 0f && Mathf.Abs(now - c.Phase) < 0.05f) { var old = c.G; c.G = new GridWoodSnow(snow.Field) { RayShelter = old.RayShelter, Clock = old.Clock }; ((Seen)c.F.Snow).G = c.G; } // its rays asked anew from here on: the other phase
                    int r0 = c.G.RaysAsked; c.StepRay = 0; long a = Stopwatch.GetTimestamp(); c.F.Step(0.1f, windTo, windMs); double ms = (Stopwatch.GetTimestamp() - a) * 1000.0 / Stopwatch.Frequency; c.Ms += ms; int n = c.G.RaysAsked - r0; c.N += n;
                    c.Oldest = Mathf.Max(c.Oldest, c.G.OldestS); if (i == 0) { c.FirstN = n; c.FirstMs = c.StepRay; } else { c.Rays.Add((float)c.StepRay); c.Steps.Add((float)ms); c.Many[n] = c.Many.TryGetValue(n, out int had) ? had + 1 : 1; }
                    if (i > (whole ? 0 : 30)) { c.WorstMs = System.Math.Max(c.WorstMs, ms); c.WorstRay = System.Math.Max(c.WorstRay, c.StepRay); c.WorstN = Mathf.Max(c.WorstN, n); }
                    if (i % 10 == 0) { c.Wind.Enqueue(windMs); c.WindSum += windMs; while (c.Wind.Count > Mathf.RoundToInt(L.windMeanS)) c.WindSum -= c.Wind.Dequeue(); }
                    if (i % (whole ? 50 : 100) == 0) Count(c, night - now, L);
                    if (i % 10 == 0) c.Line.Add((Kg(c.F), Kw(c.F)));
                }
                { var g0 = Big(all[0].F); float k0 = g0 != null ? g0.Kw : 0f; if (k0 < low) { low = k0; lowAt = now; } if (g0 == null && outAt < 0f) outAt = now; }
                if (i % 600 == 0) { var g = Big(all[0].F); Say($"{now:0} s, wind {windMs:0.0}: " + string.Join(" | ", all.Select(c => $"{c.Name}: {Kg(c.F):0.000} kg, {Kw(c.F):0.00} kW, {(c.Has ? c.Yes ? "lasts" : "will not last" : "no fire")} {c.Left:0} s"))); }
                if ((Stopwatch.GetTimestamp() - tick) * 1000.0 / Stopwatch.Frequency > 200) { yield return null; tick = Stopwatch.GetTimestamp(); }
            }
            Say($"{feeds} logs of {feedCm:0} cm laid on, one every {feedEvery:0} s, up to {feedWide:0.0} m from the middle; {all[0].Line.Count} readings, one a second");
            Say($"the biggest fire of 'as it is' at its lowest {low:0.00} kW ({lowAt:0} s){(outAt >= 0f ? $", OUT at {outAt:0} s" : ", never out")}");
            foreach (var c in all)
            {
                foreach (var (b, what) in new[] { (all[0], "as it is"), (last, "every step") })
                {
                    if (b == c) continue; int n = Mathf.Min(c.Line.Count, b.Line.Count); float dKg = 0f, dKw = 0f, sKw = 0f; for (int k = 0; k < n; k++) { dKg = Mathf.Max(dKg, Mathf.Abs(c.Line[k].kg - b.Line[k].kg)); float d = Mathf.Abs(c.Line[k].kw - b.Line[k].kw); dKw = Mathf.Max(dKw, d); sKw += d; }
                    int other = 0; float dl = 0f; var when = new List<string>(); for (int k = 0; k < c.Said.Count; k++) { if (c.Said[k].yes != b.Said[k].yes) { other++; when.Add($"{c.Said[k].t:0}"); } dl = Mathf.Max(dl, Mathf.Abs(c.Said[k].left - b.Said[k].left)); }
                    Say($"DIFF '{c.Name}' against '{what}': wood at most {dKg:0.000} kg, at dawn {c.Line[n - 1].kg - b.Line[n - 1].kg:+0.000;-0.000} kg; heat at most {dKw:0.00} kW, mean {sKw / n:0.000}; the answer differs in {other} of {c.Said.Count} counts{(other > 0 ? " (at " + string.Join(", ", when.Take(12)) + " s)" : "")}, the time left by at most {dl:0} s");
                }
                Say($"COST '{c.Name}': {c.N} places asked, at most {c.WorstN} in one step; rays at most {c.WorstRay:0.00} ms a step, {c.RayMs / nSteps:0.000} on the mean; the whole step at most {c.WorstMs:0.00} ms, {c.Ms / nSteps:0.000} on the mean; the answer turned {c.Flips} times");
                c.Rays.Sort(); c.Steps.Sort(); int m0 = c.Rays.Count; Say($"MORE '{c.Name}': the first step {c.FirstN} places {c.FirstMs:0.00} ms (not in the rest); steps with rays over 1 / 2 / 4 ms: {c.Rays.Count(x => x > 1f)} / {c.Rays.Count(x => x > 2f)} / {c.Rays.Count(x => x > 4f)} of {m0}; the ten dearest rays {string.Join(" ", c.Rays.Skip(m0 - 10).Select(x => x.ToString("0.0")))} ms; the ten dearest whole steps {string.Join(" ", c.Steps.Skip(m0 - 10).Select(x => x.ToString("0.0")))} ms; places in a step, how often: {string.Join(", ", c.Many.OrderBy(x => x.Key).Select(x => $"{x.Key}: {x.Value}"))}; the oldest answer used {c.Oldest:0.000} s old{(c.G.Plan != null ? $"; {c.G.Plan.Live} places kept fresh at the end, {c.G.Plan.Share} a step; more than its share in {c.G.Plan.Over} steps; LIMIT 2 s: {(c.Oldest <= 2f ? "PASS" : "FAIL")}" : "")}");
            }
            Say("done"); Application.Quit(0);
        }
        static float hot0R(List<WoodPiece> ps, Vector3 at) { float r = 0f; foreach (var p in ps) foreach (var s in p.S) if (s.S != SegState.Cold) r = Mathf.Max(r, new Vector2(s.At.x - at.x, s.At.z - at.z).magnitude); return Mathf.Min(r, 3f); }
        // the game's count (WoodFireLast.LastStart / LastRun / LastTake), on this copy's own wood and its own answer for the wind at the fire
        void Count(Copy c, float dawn, FireLastSettings L)
        {
            var g = Big(c.F); if (g == null) { if (c.Has && c.Yes) c.Flips++; c.Yes = false; c.Has = false; c.Left = 0f; c.Said.Add((now, false, 0f)); return; }
            float wind = Mathf.Max(0f, c.WindSum / Mathf.Max(1, c.Wind.Count)) * (1f - Mathf.Clamp01(c.F.Snow.ShelterAt(new Vector2(g.At.x, g.At.z)))), r = g.Radius + 1.5f; var f = new WoodFire(c.F.Set) { HeldNeverCatch = c.F.HeldNeverCatch };
            foreach (var p in c.F.Pieces) if (p.S.Any(s => (s.At - g.At).sqrMagnitude <= r * r)) f.Pieces.Add(Same(p));
            f.Step(1e-4f, windTo, wind); float t = 0f, flame = 0f; while (t - flame < L.flameGoneS && t < dawn + L.yesPastS) { for (int k = 0; k < 4; k++) f.Step(L.countStepS, windTo, wind); t += 4f * L.countStepS; if (f.Pieces.Any(p => p.AnyBurning)) flame = t; }
            bool yes = flame >= dawn + (c.Has && c.Yes ? 0f : L.yesPastS); if (c.Has && yes != c.Yes) c.Flips++; c.Has = true; c.Yes = yes; c.Left = flame; c.Counts++; c.Said.Add((now, yes, flame));
        }
        void Start() { Application.logMessageReceived += (m, st, k) => { if (k == LogType.Exception && bad++ < 5) Say("EXCEPTION " + m + " " + st.Split('\n')[0]); }; StartCoroutine(Run()); }
        int bad;
    }
}
