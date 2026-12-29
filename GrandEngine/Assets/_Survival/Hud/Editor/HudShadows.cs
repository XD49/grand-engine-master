using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // FIRE-SHADOW-RANK-1 (the director, 12-29: "sometime the light cast shadow.. and sometimes it didnt"). His start at the hull by night, seed 1:
    // which fire lamps cast, four times a second. Forced: his place, his health and warmth, and the sticks are lit by the probe.
    public static partial class HudGate
    {
        public static void Shadows()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("shadows_" + (System.Environment.GetEnvironmentVariable("SHADOWS_TO") ?? "before") + ".txt", RunShadows());
        }

        struct LampRow
        {
            public Light L;
            public WoodGroup G;
            public float M;
        }

        static Vector3 Ground(Vector3 at)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
            return at;
        }
        static List<LampRow> LampRows()
        {
            var me = O.Valley.Player.transform.position;
            var rows = new List<LampRow>();
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            {
                if (l.type != LightType.Point || l.name != "Firelight") continue;
                var row = new LampRow { L = l, M = (l.transform.position - me).magnitude };
                string of = l.transform.parent ? l.transform.parent.name : "";
                if (of.StartsWith("Wood fire ") && int.TryParse(of.Substring(10), out int k) && k < Wood.W.Groups.Count) row.G = Wood.W.Groups[k];
                rows.Add(row);
            }
            return rows.OrderBy(r => r.M).ToList();
        }
        static string LampText(LampRow r, Vector3 hull)
        {
            var at = r.G != null ? r.G.At : r.L.transform.position;
            float off = new Vector2(at.x - hull.x, at.z - hull.z).magnitude;
            string of = r.G == null ? "not wood" : $"{r.G.Kw:0.00} kW {r.G.WoodKg:0.00} kg {r.G.Pieces} pc{(r.G.Held ? " HELD" : "")}";
            string on = r.L.enabled ? "" : " off";
            string casts = r.L.shadows == LightShadows.None ? "-" : $"CASTS {r.L.shadowStrength:0.00}";
            return $"[{(off < 1.2f ? "HULL" : "fire")} {off:0.0} m from hull fire; {r.M:0.0} m from him; {of}; light {r.L.intensity:0.00}{on} range {r.L.range:0.0}; {casts}]";
        }
        // logs each re-rank for some seconds, he goes round the points
        static IEnumerator LampWatch(string name, float seconds, List<Vector3> way, float speed)
        {
            var hull = CrashWatchRig.I.HullFireAt;
            float t0s = Time.time;
            float next = 0f;
            int seen = 0;
            int hullCasts = 0;
            int hullLit = 0;
            int flips = 0;
            bool was = false;
            int leg = 0;
            var who = new Dictionary<string, int>();
            shadN = 0;
            var at = way[0];
            while (Time.time - t0s < seconds)
            {
                if (way.Count > 1)
                {
                    at = Vector3.MoveTowards(at, way[leg], speed * Time.deltaTime);
                    if ((at - way[leg]).magnitude < 0.05f) leg = (leg + 1) % way.Count;
                }
                Keep();
                O.Move.Place(Ground(at), Quaternion.LookRotation(new Vector3(hull.x - at.x, 0f, hull.z - at.z)).eulerAngles.y);
                if (Time.time >= next)
                {
                    next = Time.time + 0.25f;
                    var rows = LampRows();
                    seen++;
                    bool lit = rows.Any(r => IsHull(r, hull) && r.L.enabled);
                    bool casts = rows.Any(r => IsHull(r, hull) && r.L.enabled && r.L.shadows != LightShadows.None);
                    if (lit) hullLit++;
                    foreach (var r in rows)
                    {
                        if (!r.L.enabled || r.L.shadows == LightShadows.None || r.G == null) continue;
                        string id = r.G.Kw < 5f ? "a burning stick" : $"the fire {new Vector2(r.G.At.x - hull.x, r.G.At.z - hull.z).magnitude:0} m from the hull fire";
                        who[id] = who.TryGetValue(id, out int c) ? c + 1 : 1;
                    }
                    if (casts) hullCasts++;
                    if (seen > 1 && casts != was) flips++;
                    was = casts;
                    Log($"{name} t {Time.time - t0s:00.00}: {rows.Count} lamps, casting {rows.Count(r => r.L.enabled && r.L.shadows != LightShadows.None)}, hull {(casts ? "CASTS" : lit ? "lit, NO shadow" : "NO LAMP")}: " + string.Join(" ", rows.Take(10).Select(r => LampText(r, hull))));
                }
                ShadFrame();
                yield return null;
            }
            Log($"SUM {name}: {seen} looks, hull lit {hullLit}, hull casts {hullCasts}, changes {flips}; casting: " + string.Join(", ", who.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value} of {seen}")));
        }
        static bool IsHull(LampRow r, Vector3 hull)
        {
            var at = r.G != null ? r.G.At : r.L.transform.position;
            return new Vector2(at.x - hull.x, at.z - hull.z).magnitude < 1.2f;
        }
        static void BurningStick(Vector3 at, float turn)
        {
            at = Ground(at) + Vector3.up * 0.04f;
            var half = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 0.35f;
            var p = Wood.W.Make("stick", 0.1f, at - half, at + half);
            Wood.W.Pieces.Add(p);
            laid.Add(p);
            for (int i = 0; i < p.S.Length; i++) Wood.W.Light(p, p.S[i].At, false);
        }

        static IEnumerator RunShadows()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            GateInput.Begin();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(12);
            keepWell = true;
            // the patrol tore him apart half way through the first run: no bites here, and no death
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            Time.captureFramerate = 30;
            var hull = CrashWatchRig.I.HullFireAt;
            var ranks = Object.FindObjectsByType<FireLampShadows>(FindObjectsSortMode.None);
            Log($"clock {O.Clock.T:0} (day is {DayClock.DayS(O.Clock.S):0}), hull fire at {hull}, he woke {(O.Valley.Player.transform.position - hull).magnitude:0.0} m from it; {ranks.Length} FireLampShadows, places {string.Join(",", ranks.Select(r => r.maxShadowed))}");
            Log("fires: " + string.Join(" ", LampRows().Select(r => LampText(r, hull))));
            // 8 m off, the hull fire in plain sight, on the ground of the fire's own level
            Vector3 spot = default;
            float bestS = 1e9f;
            for (int a = 0; a < 360; a += 10)
            {
                var q = Ground(hull + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 8f);
                bool blocked = Physics.Linecast(hull + Vector3.up * 0.7f, q + Vector3.up * 1.3f, ~0, QueryTriggerInteraction.Ignore);
                float s = Mathf.Abs(q.y - hull.y) + (blocked ? 100f : 0f);
                if (s >= bestS) continue;
                bestS = s;
                spot = q;
            }
            Log($"he stands at {spot}, score {bestS:0.0} (100 and over = the fire is not in sight)");
            yield return LampWatch("A as the world is, standing", 5f, new List<Vector3> { spot }, 0f);
            var into = new Vector3(hull.x - spot.x, 0f, hull.z - spot.z).normalized;
            var side = Vector3.Cross(Vector3.up, into);
            var sticks = new[] { spot + into * 2f + side * 1f, spot + side * 2.5f, spot - side * 2.5f, spot - into * 2f - side * 0.5f, spot + into * 3f - side * 2f, spot - into * 2.5f + side * 2.5f };
            var way = new List<Vector3> { spot, spot + into * 1f + side * 2f, spot + into * 3.5f, spot - side * 1.2f, spot - into * 2.5f + side * 1f };
            bool costOnly = System.Environment.GetEnvironmentVariable("SHADOWS_COST") == "1";
            if (costOnly)
            {
                for (int k = 0; k < sticks.Length; k++) BurningStick(sticks[k], 40f * k);
            }
            foreach (bool on in costOnly ? new bool[0] : new[] { false, true })
            {
                // the sticks of the round before burn out or not: each round has its own six, alight
                Wood.W.Pieces.RemoveAll(p => laid.Contains(p));
                laid.Clear();
                for (int k = 0; k < sticks.Length; k++) BurningStick(sticks[k], 40f * k);
                FireShadowRules.On = on;
                shadFrames = on ? "walk_on" : "walk_off";
                yield return LampWatch($"B among six burning sticks, walking, switch {(on ? "ON" : "off")}", 20f, way, 1.6f);
                shadFrames = null;
            }
            yield return ShadowCost("hull, six burning sticks", spot);
            Wood.W.Pieces.RemoveAll(p => laid.Contains(p));
            yield return Seconds(1f);
            yield return ShadowCost("hull, no burning sticks", spot);
            FireShadowRules.On = true;
            if (!costOnly) yield return ThreeFires(hull);
            FireShadowRules.On = false;
            Time.captureFramerate = 0;
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
        static readonly HashSet<WoodPiece> laid = new HashSet<WoodPiece>();
        static string shadFrames;
        static int shadN;

        static IEnumerator Seconds(float s)
        {
            float to = Time.time + s;
            while (Time.time < to) yield return null;
        }
        // his own camera, one picture a frame; pictures stay on disk
        static void ShadFrame()
        {
            string to = System.Environment.GetEnvironmentVariable("SHADOWS_FRAMES");
            if (shadFrames == null || string.IsNullOrEmpty(to)) return;
            string dir = System.IO.Path.Combine(to, shadFrames);
            System.IO.Directory.CreateDirectory(dir);
            ShadRender(1280, 720, System.IO.Path.Combine(dir, $"f{shadN++:0000}.jpg"));
        }
        static double ShadRender(int w, int h, string file)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return 0;
            var cam = O.Valley.Camera.Cam;
            var rt = RenderTexture.GetTemporary(w, h, 24);
            var was = cam.targetTexture;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = was;
            RenderTexture.active = rt;
            // reading a pixel back waits until the graphics card is done with the picture
            var tex = new Texture2D(file == null ? 1 : w, file == null ? 1 : h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
            double ms = sw.Elapsed.TotalMilliseconds;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            if (file != null) System.IO.File.WriteAllBytes(file, tex.EncodeToJPG(90));
            Object.DestroyImmediate(tex);
            return ms;
        }
        // one picture's time, the switch off and on in turn, he stands still
        static IEnumerator ShadowCost(string name, Vector3 spot)
        {
            var hull = CrashWatchRig.I.HullFireAt;
            foreach (float turn in new[] { 0f, 180f })
            {
                var ms = new[] { new List<double>(), new List<double>() };
                var casting = new int[2];
                for (int round = 0; round < 6; round++)
                {
                    for (int turnOf = 0; turnOf < 2; turnOf++)
                    {
                        // every second round the switch is on first: what is measured second must not always be the same one
                        int on = round % 2 == 0 ? turnOf : 1 - turnOf;
                        FireShadowRules.On = on == 1;
                        float yaw = Quaternion.LookRotation(new Vector3(hull.x - spot.x, 0f, hull.z - spot.z)).eulerAngles.y + turn;
                        for (int f = 0; f < 90; f++)
                        {
                            Keep();
                            O.Move.Place(Ground(spot), yaw);
                            O.Valley.Camera.Yaw = yaw;
                            yield return null;
                            if (f >= 60) ms[on].Add(ShadRender(1920, 1080, null));
                        }
                        casting[on] = LampRows().Count(r => r.L.enabled && r.L.shadows != LightShadows.None);
                    }
                }
                double Mid(List<double> l) => l.OrderBy(x => x).ElementAt(l.Count / 2);
                Log($"COST {name}, {(turn == 0f ? "facing the hull fire" : "facing away")}: a picture takes {Mid(ms[0]):0.00} ms off ({casting[0]} casting), {Mid(ms[1]):0.00} ms on ({casting[1]} casting); middle of {ms[0].Count} each, 1920 x 1080, {SystemInfo.graphicsDeviceName}");
            }
        }

        static void Fire(Vector3 at, int sticks, int logs)
        {
            at = Ground(at) + Vector3.up * 0.05f;
            for (int k = 0; k < logs + sticks; k++)
            {
                bool log = k < logs;
                var half = Quaternion.Euler(0f, 47f * k, 0f) * Vector3.forward * (log ? 0.22f : 0.35f);
                var up = Vector3.up * (0.05f * k);
                var p = Wood.W.Make(log ? "log" : "stick", 0.1f, at - half + up, at + half + up);
                Wood.W.Pieces.Add(p);
                for (int i = 0; i < p.S.Length; i++) Wood.W.Light(p, p.S[i].At, false);
            }
        }
        // three built fires far from the others: sticks alone burn bright and short; the logs last
        static IEnumerator ThreeFires(Vector3 hull)
        {
            Vector3 mid = default;
            float bestS = 1e9f;
            for (int a = 0; a < 360; a += 15)
            {
                for (float m = 60f; m <= 140f; m += 10f)
                {
                    var q = Ground(hull + Quaternion.Euler(0f, a, 0f) * Vector3.forward * m);
                    float s = Wood.W.Groups.Any(g => (g.At - q).magnitude < 45f) ? 1000f : 0f;
                    for (int b = 0; b < 360; b += 45) s += Mathf.Abs(Ground(q + Quaternion.Euler(0f, b, 0f) * Vector3.forward * 4f).y - q.y);
                    if (s >= bestS) continue;
                    bestS = s;
                    mid = q;
                }
            }
            Log($"three fires round {mid}, score {bestS:0.0} (1000 and over = another fire is near)");
            for (int k = 0; k < 60; k++)
            {
                Keep();
                O.Move.Place(Ground(mid), 0f);
                yield return null;
            }
            var spots = new Vector3[3];
            for (int k = 0; k < 3; k++) spots[k] = mid + Quaternion.Euler(0f, 120f * k - 60f, 0f) * Vector3.forward * 4f;
            Fire(spots[0], 14, 0);
            Fire(spots[1], 6, 5);
            Fire(spots[2], 3, 4);
            string[] names = { "sticks", "big", "small" };
            // small fires at the head of the wood's list go out one after another: every fire behind them moves to another view
            var small = new List<WoodPiece>();
            for (int k = 0; k < 6; k++)
            {
                BurningStick(mid + Quaternion.Euler(0f, 60f * k, 0f) * Vector3.forward * 9f, 0f);
                var p = Wood.W.Pieces[Wood.W.Pieces.Count - 1];
                Wood.W.Pieces.RemoveAt(Wood.W.Pieces.Count - 1);
                Wood.W.Pieces.Insert(0, p);
                small.Add(p);
            }
            float t0s = Time.time;
            int gone = 0;
            int dark = 0;
            float next = 0f;
            var last = new float[3];
            int most = 0;
            float jump = 0f;
            while (Time.time - t0s < 150f)
            {
                Keep();
                O.Move.Place(Ground(mid), 0f);
                if (gone < small.Count && Time.time - t0s > 5f * (gone + 1)) Wood.W.Pieces.Remove(small[gone++]);
                var now = new float[3];
                var txt = new string[3];
                int casting = 0;
                foreach (var v in FireView.All)
                {
                    if (!v || !v.isActiveAndEnabled || !v.Lamp) continue;
                    float strength = v.Lamp.enabled && v.Lamp.shadows != LightShadows.None ? v.Lamp.shadowStrength : 0f;
                    if (strength > 0f) casting++;
                    for (int k = 0; k < 3; k++)
                    {
                        var d = v.transform.position - spots[k];
                        if (new Vector2(d.x, d.z).magnitude > 1f) continue;
                        if (Time.time - t0s > 1f && !v.Lamp.enabled) dark++;
                        now[k] = Mathf.Max(now[k], strength);
                        txt[k] = $"{v.KwShown:0.0} kW lamp {(v.Lamp.enabled ? v.Lamp.intensity : 0f):0.0}";
                    }
                }
                most = Mathf.Max(most, casting);
                bool moving = false;
                for (int k = 0; k < 3; k++)
                {
                    float step = Mathf.Abs(now[k] - last[k]);
                    jump = Mathf.Max(jump, step);
                    if (step > 0f) moving = true;
                }
                if (moving || Time.time >= next)
                {
                    next = Time.time + 5f;
                    Log($"THREE t {Time.time - t0s:000.00}: {casting} casting; " + string.Join("; ", Enumerable.Range(0, 3).Select(k => $"{names[k]} {txt[k] ?? "out"} shadow {now[k]:0.00}")));
                }
                last = now;
                yield return null;
            }
            Log($"SUM three fires: at most {most} casting; the biggest step of a shadow in one frame {jump:0.000}; frames with one of the three lamps off {dark} (a frame is 1/30 s; 0.8 s of fade is 0.042 a frame)");
        }
    }
}
