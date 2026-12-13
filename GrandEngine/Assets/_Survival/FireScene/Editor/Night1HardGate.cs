using System.Collections;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // HARD-1 gate (Lead 12-13): measures the hard start in Survival_Night1, from a fresh start each leg.
    //  (1) the start: weather kind, wind (with gusts), fog, air, felt; the forest not seen from the fire (fog end < the nearest stand tree).
    //  (2) the breath table: seconds to empty (or fill rate) at the fire's lee edge, its windward edge, 8 m, behind a lean-to-sized wall
    //      (no fire), and in the open 25 m out; standing, walking, running. Measured from ColdBody.RateNow while the body does it.
    //  (3) the trips: the 8 m stick run and the forest and back (walking / running), the warmth left or death.
    //  (4) the dusk shadow (C11): which lamps cast shadows with a torch in the hand, camera turned two ways.
    //  (5) the prints (C10): a 12 m walk, prints pressed, the trench off; a still.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Night1Gate.RunHardAndQuit -logFile Logs/hard.log
    public static partial class Night1Gate
    {
        public static void RunHardAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("NIGHT1GATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            limitS = 1500; jobs.Clear(); jobs.Push(Hard()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static void HCheck(string what, bool ok) => Log($"CHECK {what}: {(ok ? "reached" : "NOT reached FAIL")}");

        static IEnumerator Fresh(NightScene ns)
        {
            var bed = ns.EmberBed; O.StartOver(); while (ns.EmberBed == bed || ns.EmberBed == null) yield return null; yield return Frames(10);
            var cb = R.GetComponent<ColdBody>(); float end = Time.realtimeSinceStartup + 20f; while (cb.Dying && Time.realtimeSinceStartup < end) yield return null;
            if (cb.Dying) Log("STUCK still dying after the fresh start");
        }

        static IEnumerator Hard()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            if (!grab) grab = R.gameObject.AddComponent<Grabber>();
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            var o = O; var rig = R; var cb = rig.GetComponent<ColdBody>(); var w = o.Valley.Player.GetComponent<Walker>();
            yield return Fresh(ns);

            // (1) the start
            var sn = o.Snow; float minWind = 99f, maxWind = 0f; for (int k = 0; k < 240; k++) { minWind = Mathf.Min(minWind, sn.Weather.WindMs); maxWind = Mathf.Max(maxWind, sn.Weather.WindMs); yield return null; }
            float nearest = 999f; foreach (var t in ns.Stand) nearest = Mathf.Min(nearest, Flat(t.At - ns.Camp).magnitude);
            var rd = sn.ReadingAt(o.Valley.Player.transform.position);
            Log($"START weather {sn.Weather.Kind}, wind {minWind:0.0}-{maxWind:0.0} m/s over 4 s, fall {sn.Weather.FallCmPerHour:0.0} cm/h, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, air {sn.AirC:0.0} C, felt {rd.FeltC:0.0} C (wind there {rd.WindMs:0.0}); nearest stand tree {nearest:0.0} m");
            HCheck("wind from the first second (over 5 m/s)", minWind > 5f);
            HCheck("snow falling from the first second", sn.Weather.Kind == WeatherKind.Snowfall && sn.Weather.FallCmPerHour > 0.1f);
            HCheck("the forest not seen from the fire (fog end under the nearest stand tree)", RenderSettings.fogEndDistance < nearest);
            yield return Stand(ns.Camp - ns.Upwind * 2.5f, ns.Upwind, 5f); yield return Shot("hard_01_start_toward_forest");

            // (2) the breath table
            var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up);
            var places = new (string name, Vector3 at, bool wall)[]
            {
                ("fire edge, lee (downwind 1.3 m)", ns.Camp - up * 1.3f, false),
                ("fire edge, windward (upwind 1.3 m)", ns.Camp + up * 1.3f, false),
                ("8 m out (upwind)", ns.Camp + up * 8f + side * 2f, false),
                ("behind a lean-to wall, no fire (14 m)", ns.Camp - side * 14f, true),
                ("open, 25 m out", ns.Camp + up * 25f - side * 4f, false),
            };
            var table = new StringBuilder("BREATH TABLE (s to empty from 100; '+x/s' = filling)\n");
            foreach (var pl in places)
            {
                GameObject wall = null;
                if (pl.wall)
                {
                    wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name = "gate lean-to stand-in"; var wp = OnGround(pl.at + up * 0.9f) + Vector3.up * 0.8f;
                    wall.transform.SetPositionAndRotation(wp, Quaternion.LookRotation(up)); wall.transform.localScale = new Vector3(2.6f, 1.6f, 0.15f);
                    sn.ExtraWalls.Add(wall.GetComponent<Collider>()); Physics.SyncTransforms();
                }
                table.Append($"  {pl.name,-40}");
                foreach (var mode in new[] { "stand", "walk", "run" })
                {
                    o.Move.Place(OnGround(pl.at - side * (mode == "stand" ? 0f : 1.5f)), Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Frames(6);
                    float sum = 0f, heat = 0f, keep = 0f, shel = 0f; int n = 0; float end = Time.time + 5f; int dir = 1; var c = pl.at;
                    while (Time.time < end)
                    {
                        cb.Warmth = 60f; cb.Health = 100f;
                        if (mode != "stand")
                        {
                            var me = w.transform.position; var d = Flat(c + side * 1.5f * dir - me); if (d.magnitude < 0.4f) dir = -dir;
                            w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = mode == "run";
                        }
                        else w.Move = Vector2.zero;
                        if (Time.time > end - 4f) { sum += cb.RateNow; heat += cb.HeatNow; keep += rig.WindKeepNow; shel += sn.ShelterAt(w.transform.position, 1f); n++; }
                        yield return null;
                    }
                    w.Move = Vector2.zero; w.Sprint = false;
                    float r = n > 0 ? sum / n : 0f; string cell = r < -1e-3f ? $"{100f / -r,5:0} s" : $"+{r:0.0}/s";
                    table.Append($" | {mode} {cell} (fire +{heat / Mathf.Max(1, n):0}, keep {keep / Mathf.Max(1, n):0.00}, shelter {shel / Mathf.Max(1, n):0.00})");
                }
                table.Append('\n');
                if (wall) { sn.ExtraWalls.Remove(wall.GetComponent<Collider>()); Object.Destroy(wall); }
            }
            Log(table.ToString());

            // (3) the trips, from the fire, warmth 100
            foreach (var (name, far, run, pause) in new[] { ("stick run 8 m (walk, 4 s to pick)", 8f, false, 4f), ("forest and back, walking (8 s to gather)", 42f, false, 8f), ("forest and back, running (8 s to gather)", 42f, true, 8f) })
            {
                yield return Fresh(ns); cb.Warmth = 100f; cb.Health = 100f; var start = ns.Camp - up * 1.2f; o.Move.Place(OnGround(start), Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg); yield return Frames(10);
                float t0s = Time.time, lowest = 100f; bool died = false;
                foreach (var to in new[] { ns.Camp + up * far, ns.Camp - up * 1.2f })
                {
                    float end = Time.time + 60f;
                    while (Flat(to - w.transform.position).magnitude > 0.8f && Time.time < end && !cb.Dying)
                    { var d = Flat(to - w.transform.position); w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = run; lowest = Mathf.Min(lowest, cb.Warmth); yield return null; }
                    w.Move = Vector2.zero; w.Sprint = false; if (cb.Dying) { died = true; break; }
                    if (to != ns.Camp - up * 1.2f) { float p = Time.time + pause; while (Time.time < p && !cb.Dying) { lowest = Mathf.Min(lowest, cb.Warmth); yield return null; } if (cb.Dying) { died = true; break; } }
                }
                Log($"TRIP {name}: {(died ? "DIED" : "back")} after {Time.time - t0s:0} s; warmth lowest {lowest:0}, now {cb.Warmth:0}, health {cb.Health:0}");
            }

            // (4) the dusk shadow: a torch in the hand at dusk, camera turned two ways
            yield return Fresh(ns);
            var ds = o.DaySettings.clock; o.Clock.Set(DayClock.DayS(ds) - 20f); yield return Frames(30);
            o.Move.Place(OnGround(ns.Camp - up * 1.5f), 0f); yield return Frames(10);
            var torch = ns.Torch; bool took = torch != null && rig.CanTake(torch, out _); if (took) { torch.Held = true; rig.Hands.Add(torch); } yield return Frames(30);
            var sunL = RenderSettings.sun; var shadowsLog = new StringBuilder();
            foreach (float yaw in new[] { 0f, 120f })
            {
                o.Valley.Camera.Yaw = yaw; yield return Frames(20);
                var lamps = new StringBuilder(); foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) if (l.enabled && l.shadows != LightShadows.None && l.intensity > 0.01f) lamps.Append($"{l.name} ({l.type}, {Flat(l.transform.position - w.transform.position).magnitude:0.0} m, rot {l.transform.eulerAngles.y:0}); ");
                shadowsLog.Append($"cam yaw {yaw:0}: shadow lights {lamps}| ");
                yield return Shot($"hard_04_dusk_torch_cam{yaw:0}");
            }
            Log($"DUSK torch taken {took}; sun {(sunL ? sunL.intensity.ToString("0.00") : "-")}; {shadowsLog}");

            // (5) the prints
            yield return Fresh(ns); var cm = Object.FindAnyObjectByType<ColdMannequin>(); int p0 = cm ? cm.Prints : 0; var sp = o.Move.Prints; int pressed0 = sp ? sp.PressedPoints : 0;
            var a = OnGround(ns.Camp - side * 6f); o.Move.Place(a, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Frames(10);
            float pe = Time.time + 20f; var goal = a - side * 12f;
            while (Flat(goal - w.transform.position).magnitude > 0.6f && Time.time < pe) { var d = Flat(goal - w.transform.position); w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); cb.Warmth = 100f; yield return null; }
            w.Move = Vector2.zero;
            int prints = cm ? cm.Prints - p0 : -1;
            var br = cm && cm.Rig ? cm.Rig.Body : null; var me2 = w.transform.position;
            Log($"PRINTS why: foot prints on {(cm ? cm.FootPrints : false)}, plant calls {(cm ? cm.PlantCalls : -1)}, last {(cm ? cm.LastWhy : "-")}; body {(br ? "yes" : "no")}, layers.snow {(br ? br.Settings.layers.snow : false)}, pressPrints {(br ? br.Settings.snow.pressPrints : false)}, sink here {(br ? br.SnowSink(me2.x, me2.z) : -1f):0.000} m, core firm {(br ? br.CoreFirm : false)}");
            Log($"PRINTS 12 m walk: {prints} prints pressed (about 2 per 1.4 m stride expected: ~17), fine points {(sp ? sp.PressedPoints - pressed0 : -1)}; trench off {(o.Move.PlayerBody && o.Move.PlayerBody.FootPrintsOnly)}");
            HCheck("feet press their own prints (10 or more on 12 m)", prints >= 10);
            yield return Stand(a - side * 6f + up * 2.5f, -up, 40f); yield return Shot("hard_05_prints");

            if (input) input.enabled = true;
        }
    }
}
