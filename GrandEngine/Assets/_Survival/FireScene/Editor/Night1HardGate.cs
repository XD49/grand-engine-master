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
            var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up);
            string only = System.Environment.GetEnvironmentVariable("HARD_ONLY") ?? "12345";

            // (0) the loose snow over the crust around the camp (prints need loose snow to press)
            {
                var sb = new StringBuilder("LOOSE snow over the crust by distance from the fire (cm: min / median / max of 24 directions): ");
                var pk = o.Move.PlayerBody ? o.Move.PlayerBody.Pack : null;
                foreach (float rr in new[] { 2f, 5f, 10f, 20f, 35f, 50f })
                {
                    var l = new System.Collections.Generic.List<float>();
                    for (int k = 0; k < 24; k++) { var q = ns.Camp + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * rr; l.Add(pk != null ? pk.LooseDepth(q.x, q.z) : o.Valley.Ground.SnowDepth(q.x, q.z)); }
                    l.Sort(); sb.Append($"{rr:0} m {l[0] * 100f:0.0}/{l[12] * 100f:0.0}/{l[23] * 100f:0.0}; ");
                }
                Log(sb.ToString());
            }
            if (only.IndexOf('1') < 0) goto prints;

            // (1) the start
            var sn = o.Snow; float minWind = 99f, maxWind = 0f; for (int k = 0; k < 240; k++) { minWind = Mathf.Min(minWind, sn.Weather.WindMs); maxWind = Mathf.Max(maxWind, sn.Weather.WindMs); yield return null; }
            float nearest = 999f; foreach (var t in ns.Stand) nearest = Mathf.Min(nearest, Flat(t.At - ns.Camp).magnitude);
            var rd = sn.ReadingAt(o.Valley.Player.transform.position);
            Log($"START weather {sn.Weather.Kind}, wind {minWind:0.0}-{maxWind:0.0} m/s over 4 s, fall {sn.Weather.FallCmPerHour:0.0} cm/h, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, air {sn.AirC:0.0} C, felt {rd.FeltC:0.0} C (wind there {rd.WindMs:0.0}); nearest stand tree {nearest:0.0} m");
            // COLD-ZERO-1: the start area's mild fixed weather (HARD-1's wind, gusts and heavy snowfall off)
            var nst = ns.settings; var mw = nst.mild;
            HCheck($"HARD-1 weather off in the scene's default", !nst.hardWeather);
            HCheck($"the area's wind, steady ({mw.windMs:0.0} m/s +-0.3, gusts {mw.gustMs:0})", Mathf.Abs(minWind - mw.windMs) < 0.3f && Mathf.Abs(maxWind - mw.windMs) < 0.3f);
            HCheck($"light snow falling from the first second ({mw.fallCmH:0.0} cm/h, the ladder's step 1)", sn.Weather.Kind == mw.kind && Mathf.Abs(sn.Weather.FallCmPerHour - mw.fallCmH) < 0.01f);
            var siN = Object.FindAnyObjectByType<GE.Survival.WeatherLook.SnowIntensity>(); HCheck("the snow look's near layer off", siN != null && !siN.NearOn);
            {
                var dsA = o.DaySettings.clock; float keepT = o.Clock.T; var openAt = ns.Camp + up * 25f - side * 4f; var airRow = new StringBuilder("AREA AIR");
                foreach (var (nm, ts, want) in new[] { ("warmest (mid-afternoon)", -1f, mw.dayAirC), ("start", nst.startMinAfterDawn * 60f, float.NaN), ("dusk", DayClock.DayS(dsA), float.NaN), ("midnight", DayClock.DayS(dsA) + DayClock.NightS(dsA) * 0.5f, float.NaN), ("coldest (end of the night)", mw.flatAir ? DayClock.DayS(dsA) + DayClock.NightS(dsA) * 0.6f : DayClock.CycleS(dsA) - 30f, mw.nightAirC) })
                {
                    float tt = ts;
                    if (ts < 0f) { float best = -1f; for (float x = 0f; x < DayClock.DayS(dsA); x += 10f) if (DayClock.Warmth(dsA, x) > best) { best = DayClock.Warmth(dsA, x); tt = x; } }
                    o.Clock.Set(tt); o.Clock.Paused = true; yield return Frames(10);
                    var ro = sn.ReadingAt(openAt);
                    airRow.Append($" | {nm} {o.Clock.Face}: air {sn.AirC:0.0}, open felt {ro.FeltC:0.0} (wind {ro.WindMs:0.0}, shelter {ro.Shelter:0.00}; fully open {ro.OpenWindMs:0.0} m/s: {Felt.WindChill(ro.AirC, ro.OpenWindMs):0.0})");
                    if (!float.IsNaN(want)) HCheck($"area air at its {nm} {want:0} C +-1 (got {sn.AirC:0.0})", Mathf.Abs(sn.AirC - want) < 1f);
                }
                Log(airRow.ToString()); o.Clock.Set(keepT); o.Clock.Paused = false; yield return Frames(10);
            }
            float seen = FogSeen(nearest); Log($"START the nearest stand tree through the fog ({RenderSettings.fogMode}, density {RenderSettings.fogDensity:0.000}): {seen * 100f:0.0} % seen");
            HCheck("the forest not seen from the fire (the nearest stand tree under 5 % through the fog)", seen < 0.05f);
            yield return Stand(ns.Camp - ns.Upwind * 2.5f, ns.Camp + ns.Upwind * 30f, 5f); yield return Shot("hard_01_start_toward_forest");

            // (2) the breath table
            var places = new (string name, Vector3 at, bool wall, float wallUp)[]
            {
                ("fire edge, lee (downwind 1.3 m)", ns.Camp - up * 1.3f, false, 0f),
                ("fire edge, windward (upwind 1.3 m)", ns.Camp + up * 1.3f, false, 0f),
                // Lead 12-13 (report 3): the lean-to's job: the same fire with a wall 2.4 m upwind of it, the body inside (between wall and
                // fire) and on the far side
                ("lean-to + fire: inside (wall, me, fire)", ns.Camp + up * 1.3f, true, 1.1f),
                ("lean-to + fire: far side of the fire", ns.Camp - up * 1.3f, true, 3.7f),
                ("8 m out (upwind)", ns.Camp + up * 8f + side * 2f, false, 0f),
                ("behind a lean-to wall, no fire (14 m)", ns.Camp - side * 14f, true, 0.9f),
                ("open, 25 m out", ns.Camp + up * 25f - side * 4f, false, 0f),
            };
            float zeroErr = 0f, hudErr = 0f, hudWait = 99f;
            var table = new StringBuilder("BREATH TABLE (s to empty from 100; '+x/s' = filling)\n");
            foreach (var pl in places)
            {
                GameObject wall = null;
                if (pl.wall)
                {
                    wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.name = "gate lean-to stand-in"; var wp = OnGround(pl.at + up * pl.wallUp) + Vector3.up * 0.8f;
                    wall.transform.SetPositionAndRotation(wp, Quaternion.LookRotation(up)); wall.transform.localScale = new Vector3(2.6f, 1.6f, 0.15f);
                    sn.ExtraWalls.Add(wall.GetComponent<Collider>()); Physics.SyncTransforms();
                }
                table.Append($"  {pl.name,-40}");
                foreach (var mode in new[] { "stand", "walk", "run" })
                {
                    o.Move.Place(OnGround(pl.at - side * (mode == "stand" ? 0f : 1.5f)), Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Frames(6);
                    float sum = 0f, heat = 0f, keep = 0f, shel = 0f, feltSum = 0f; int n = 0; float end = Time.time + 5f; int dir = 1; var c = pl.at; float real0 = Time.unscaledTime;
                    while (Time.time < end)
                    {
                        cb.Warmth = 60f; cb.Health = 100f;
                        if (mode != "stand")
                        {
                            var me = w.transform.position; var d = Flat(c + side * 1.5f * dir - me); if (d.magnitude < 0.4f) dir = -dir;
                            w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = mode == "run";
                        }
                        else w.Move = Vector2.zero;
                        if (Time.time > end - 4f) { sum += cb.RateNow; heat += cb.HeatNow; keep += rig.WindKeepNow; shel += sn.ShelterAt(w.transform.position, 1f); n++; feltSum += cb.FeltNow;
                            zeroErr = Mathf.Max(zeroErr, Mathf.Abs(cb.RateNow - cb.Cold.zeroK * cb.FeltNow)); }
                        yield return null;
                    }
                    // the HUD's average runs on real time (the gate runs faster than real): stand on until 3.5 real s have passed, then compare
                    if (mode == "stand") { float wall0 = Time.realtimeSinceStartup; while (Time.unscaledTime - real0 < 3.5f && Time.realtimeSinceStartup - wall0 < 15f) { cb.Warmth = 60f; w.Move = Vector2.zero; yield return null; } hudWait = Mathf.Min(hudWait, Time.unscaledTime - real0); hudErr = Mathf.Max(hudErr, Mathf.Abs(sn.ShownFeltC - cb.FeltNow)); }
                    w.Move = Vector2.zero; w.Sprint = false;
                    float r = n > 0 ? sum / n : 0f; string cell = r < -1e-3f ? $"{100f / -r,5:0} s" : $"+{r:0.0}/s";
                    table.Append($" | {mode} {cell} (felt {feltSum / Mathf.Max(1, n):0.0}, fire +{heat / Mathf.Max(1, n):0}, keep {keep / Mathf.Max(1, n):0.00}, shelter {shel / Mathf.Max(1, n):0.00})");
                }
                table.Append('\n');
                if (wall) { sn.ExtraWalls.Remove(wall.GetComponent<Collider>()); Object.Destroy(wall); }
            }
            Log(table.ToString());
            HCheck($"COLD-ZERO-1: the bar moves by zeroK x felt alone, standing, walking and running (largest gap {zeroErr:0.0000}/s)", cb.Cold.zeroRule && zeroErr < 0.001f);
            Log($"HUD the shown felt (a 3 s average) vs the bar's felt, standing still {Mathf.Min(hudWait, 3.5f):0.0} of 3.5 HUD-clock s in (capped at 15 wall s): largest gap {hudErr:0.00} C");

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

            // (4) the dusk shadow: by the fire at dusk (no torch in the hand since NIGHT1-FIX-2), camera turned two ways
            yield return Fresh(ns);
            var ds = o.DaySettings.clock; o.Clock.Set(DayClock.DayS(ds) - 20f); yield return Frames(30);
            o.Move.Place(OnGround(ns.Camp - up * 1.5f), 0f); yield return Frames(10);
            // NIGHT1-FIX-2: burning wood stays in the camp, so no torch in the hand: the dusk shadows are read standing by the fire
            var torch = ns.Torch; bool took = torch != null && torch.AnyHot && rig.CanTake(torch, out _); yield return Frames(30);
            HCheck("NIGHT1-FIX-2: the burning torch stick cannot be taken", torch == null || !torch.AnyHot || !took);
            var sunL = RenderSettings.sun; var shadowsLog = new StringBuilder();
            foreach (float yaw in new[] { 0f, 120f })
            {
                o.Valley.Camera.Yaw = yaw; yield return Frames(20);
                var lamps = new StringBuilder(); foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) if (l.enabled && l.shadows != LightShadows.None && l.intensity > 0.01f) lamps.Append($"{l.name} ({l.type}, {Flat(l.transform.position - w.transform.position).magnitude:0.0} m, rot {l.transform.eulerAngles.y:0}); ");
                shadowsLog.Append($"cam yaw {yaw:0}: shadow lights {lamps}| ");
                yield return Shot($"hard_04_dusk_fire_cam{yaw:0}");
            }
            Log($"DUSK by the fire (torch taken {took}, refused since FIX-2); sun {(sunL ? sunL.intensity.ToString("0.00") : "-")}; {shadowsLog}");

            prints:
            // (5a) the fresh layer (Lead 12-13): prints from the first steps out of the fire ring, and what 3-4 cm costs the walk
            {
                var nsS = ns.Settings; float keepFresh = nsS.freshLooseM; float[] speed = new float[2], firstAt = new float[2]; int[] near = new int[2], along14 = new int[2];
                for (int pass = 0; pass < 2; pass++)
                {
                    nsS.freshLooseM = pass == 0 ? 0f : keepFresh; yield return Fresh(ns);
                    var gF = o.Valley.Ground as GE.Survival.Core.GroundData; float looseAt4 = -1f;
                    if (gF != null)
                    {   // the walk corridor (2-15 m out, 1.5 m wide): 'off' clears its loose snow (the crust stays), whatever an earlier
                        // section's fresh layer left; 'on' is the scene's own FreshLayer as laid by this start
                        gF.Nearest(ns.Camp.x, ns.Camp.z, out int ci, out int cj); int rr = Mathf.CeilToInt(16f / gF.Cell);
                        for (int jj = cj - rr; jj <= cj + rr; jj++) for (int ii = ci - rr; ii <= ci + rr; ii++)
                        {
                            if (ii < 0 || jj < 0 || ii >= gF.Nx || jj >= gF.Nz) continue;
                            var pt = gF.PointAt(ii, jj); var rel = Flat(pt - ns.Camp); float al = Vector3.Dot(rel, side), off = Mathf.Abs(Vector3.Dot(rel, Upwind3(ns)));
                            if (pass == 0 && al > 2f && al < 15f && off < 1.5f) gF.LooseLayer[gF.Index(ii, jj)] = 0f;
                        }
                        if (pass == 0) gF.MarkSnowChanged(ci - rr, cj - rr, ci + rr, cj + rr);
                        var p4 = ns.Camp + side * 4f; gF.Nearest(p4.x, p4.z, out int i4, out int j4); looseAt4 = gF.LooseAt(i4, j4);
                    }
                    var cmF = Object.FindAnyObjectByType<ColdMannequin>(); int q0 = cmF ? cmF.Prints : 0, plants0 = cmF ? cmF.PlantCalls : 0; if (cmF) cmF.PrintAt.Clear();
                    var from = OnGround(ns.Camp + side * 2f); var to = OnGround(ns.Camp + side * 14f); o.Move.Place(from, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg); yield return Frames(10);
                    float tA = -1f, tB = -1f, endW = Time.time + 25f; int atSix = -1;
                    while (Flat(to - w.transform.position).magnitude > 0.6f && Time.time < endW)
                    {
                        var d = Flat(to - w.transform.position); w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); cb.Warmth = 100f;
                        float out2 = Flat(w.transform.position - ns.Camp).magnitude;
                        if (tA < 0f && out2 > 5f) tA = Time.time; if (tB < 0f && out2 > 13f) tB = Time.time; if (atSix < 0 && out2 > 6f && cmF) atSix = cmF.Prints - q0;
                        yield return null;
                    }
                    w.Move = Vector2.zero;
                    float first = 99f; if (cmF) foreach (var pa in cmF.PrintAt) first = Mathf.Min(first, Flat(pa - ns.Camp).magnitude);
                    firstAt[pass] = first; along14[pass] = cmF ? cmF.Prints - q0 : 0;
                    if (cmF) Log($"FRESH plants {cmF.PlantCalls - plants0}, prints {cmF.Prints - q0}, last miss: {cmF.LastWhy}");
                    speed[pass] = tA > 0f && tB > tA ? 8f / (tB - tA) : -1f; near[pass] = atSix;
                    Log($"FRESH {(pass == 0 ? "off" : $"on ({keepFresh * 100f:0.0} cm from {nsS.freshFromM:0.0} m, {ns.FreshPoints} points)")}: loose at 4 m {looseAt4 * 100f:0.0} cm; first print {first:0.0} m from the fire; prints by 6 m out {atSix}, by 14 m {(cmF ? cmF.Prints - q0 : -1)}; walk 5-13 m {speed[pass]:0.00} m/s");
                    { yield return Stand(ns.Camp + side * 8f - up * 3f, ns.Camp + side * 6f, 35f); yield return Shot(pass == 1 ? "hard_05_fresh_prints_near_fire" : "hard_05_fresh_off_same_view"); }
                    if (pass == 1)
                    {   // what the dark band right of the walk is: the walked line seen from straight above, then the same with the sun's shadows off
                        yield return Stand(ns.Camp + side * 8f + Vector3.up * 0.01f, ns.Camp + side * 8f + side * 0.01f, 80f); yield return Shot("hard_05_fresh_from_above");
                        var sunB = RenderSettings.sun; float shB = sunB ? sunB.shadowStrength : 0f; if (sunB) sunB.shadowStrength = 0f;
                        yield return Stand(ns.Camp + side * 8f - up * 3f, ns.Camp + side * 6f, 35f); yield return Shot("hard_05_fresh_no_sun_shadow");
                        if (sunB) sunB.shadowStrength = shB;
                        Log($"FRESH band probe: sun pitch {(sunB ? sunB.transform.eulerAngles.x : 0f):0}, yaw {(sunB ? sunB.transform.eulerAngles.y : 0f):0}");
                    }
                }
                nsS.freshLooseM = keepFresh;
                float cost = speed[0] > 0f && speed[1] > 0f ? 1f - speed[1] / speed[0] : -1f;
                Log($"FRESH walk speed cost {cost * 100f:0.0} %");
                HCheck($"prints from the first steps out of the fire ring (first print within 2 m of the ring's full depth, {nsS.freshFromM + nsS.freshFadeM:0.0} m)", firstAt[1] <= nsS.freshFromM + nsS.freshFadeM + 2f);
                HCheck($"every step prints in the fresh layer (14 or more on the 12 m walk out: {along14[1]})", along14[1] >= 14);
                HCheck("the fresh layer slows the walk under 5 %", cost >= 0f && cost < 0.05f);
            }
            // (5) the prints
            yield return Fresh(ns); var cm = Object.FindAnyObjectByType<ColdMannequin>(); int p0 = cm ? cm.Prints : 0, tr0 = cm ? cm.TracePresses : 0; if (cm) cm.PrintAt.Clear(); var sp = o.Move.Prints; int pressed0 = sp ? sp.PressedPoints : 0;
            // where the loose snow is 8-40 cm deep 30 m out (the camp ring is bare crust: feet press only over 2 cm)
            var pk2 = o.Move.PlayerBody ? o.Move.PlayerBody.Pack : null; Vector3 dirBest = side; float bestL = -1f;
            for (int k = 0; k < 24; k++)
            {
                var dd = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward; float ok = 0f;
                for (float rr = 24f; rr <= 36f; rr += 3f) { var q = ns.Camp + dd * rr; float l = pk2 != null ? pk2.LooseDepth(q.x, q.z) : 0f; ok += l > 0.08f && l < 0.4f ? 1f : 0f; }
                if (ok > bestL) { bestL = ok; dirBest = dd; }
            }
            var across = Vector3.Cross(Vector3.up, dirBest);
            var a = OnGround(ns.Camp + dirBest * 30f + across * 6f); o.Move.Place(a, Mathf.Atan2(-across.x, -across.z) * Mathf.Rad2Deg); yield return Frames(10);
            Log($"PRINTS walk 30 m out, loose snow there {(pk2 != null ? pk2.LooseDepth(a.x, a.z) * 100f : -1f):0.0} cm");
            float pe = Time.time + 20f; var goal = a - across * 12f; side = across;
            while (Flat(goal - w.transform.position).magnitude > 0.6f && Time.time < pe) { var d = Flat(goal - w.transform.position); w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); cb.Warmth = 100f; yield return null; }
            w.Move = Vector2.zero;
            int prints = cm ? cm.Prints - p0 : -1;
            var br = cm && cm.Rig ? cm.Rig.Body : null; var me2 = w.transform.position;
            Log($"PRINTS why: foot prints on {(cm ? cm.FootPrints : false)}, plant calls {(cm ? cm.PlantCalls : -1)}, last {(cm ? cm.LastWhy : "-")}; body {(br ? "yes" : "no")}, layers.snow {(br ? br.Settings.layers.snow : false)}, pressPrints {(br ? br.Settings.snow.pressPrints : false)}, sink here {(br ? br.SnowSink(me2.x, me2.z) : -1f):0.000} m, core firm {(br ? br.CoreFirm : false)}");
            Log($"PRINTS 12 m walk: {prints} prints pressed (about 2 per 1.4 m stride expected: ~17), fine points {(sp ? sp.PressedPoints - pressed0 : -1)}; trench off {(o.Move.PlayerBody && o.Move.PlayerBody.FootPrintsOnly)}");
            HCheck("feet press their own prints (10 or more on 12 m)", prints >= 10);
            int trace = cm ? cm.TracePresses - tr0 : -1; Log($"PRINTS the drag trace between them (NIGHT1-FIX-2): {trace} pieces on the 12 m walk");
            HCheck("NIGHT1-FIX-2: the prints are joined by a drag trace", trace > 10);
            var mid = a - across * 6f;
            yield return Stand(mid - dirBest * 3.5f, mid, 38f); yield return Shot("hard_05_prints_one_pass");
            // a path only from repeats: three more passes on the same line (back, there, back), the last one running
            for (int pass = 0; pass < 3; pass++)
            {
                var to = pass % 2 == 0 ? a : goal; o.Move.Place(OnGround(pass % 2 == 0 ? goal : a), 0f); yield return Frames(6); float pe2 = Time.time + 20f;
                while (Flat(to - w.transform.position).magnitude > 0.6f && Time.time < pe2) { var d = Flat(to - w.transform.position); w.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = pass == 2; cb.Warmth = 100f; yield return null; }
                w.Move = Vector2.zero; w.Sprint = false;
            }
            Log($"PRINTS after 4 passes: {(cm ? cm.Prints - p0 : -1)} prints, fine points {(sp ? sp.PressedPoints - pressed0 : -1)}, hidden ground points {(sp ? sp.HiddenPoints : -1)}");
            yield return Stand(mid - dirBest * 3.5f, mid, 38f); yield return Shot("hard_05_prints_four_passes");
            yield return Stand(mid + across * 9f - dirBest * 1.2f, mid, 14f); yield return Shot("hard_05_prints_along");
            if (cm && cm.PrintAt.Count > 4)
            {
                // left / right: each print's signed offset from the walk line, and how often the side flips print to print
                float sumAbs = 0f; int flips = 0, n2 = 0; float prev = 0f; var off = new StringBuilder();
                foreach (var pc in cm.PrintAt) { float s2 = Vector3.Dot(Flat(pc - a), dirBest); sumAbs += Mathf.Abs(s2); if (n2 > 0 && Mathf.Sign(s2) != Mathf.Sign(prev)) flips++; prev = s2; if (n2 < 12) off.Append($"{s2 * 100f:+0;-0} "); n2++; }
                float stride = 0f; for (int k = 2; k < Mathf.Min(cm.PrintAt.Count, 20); k++) stride += Flat(cm.PrintAt[k] - cm.PrintAt[k - 2]).magnitude; stride /= Mathf.Max(1, Mathf.Min(cm.PrintAt.Count, 20) - 2);
                Log($"PRINTS left/right: mean offset from the line {sumAbs / n2 * 100f:0.0} cm, side flips {flips} of {n2 - 1}; first offsets (cm) {off}; stride (same foot) {stride:0.00} m");
            }
            if (System.Environment.GetEnvironmentVariable("HARD_DEBUG") == "1")
            {   // C9 hunt (HARD_DEBUG=1): what shades the fine print mesh darker than the chunks
            {   // the packed tint off: is the saw-tooth the tint or the shape?
                var mats = new System.Collections.Generic.HashSet<Material>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.HasProperty("_PackedTint")) mats.Add(r.sharedMaterial);
                var keep = new System.Collections.Generic.Dictionary<Material, Color>(); foreach (var m in mats) { keep[m] = m.GetColor("_PackedTint"); m.SetColor("_PackedTint", Color.white); }
                yield return Stand(mid - dirBest * 3.5f, mid, 38f); yield return Shot("hard_05_prints_tint_off");
                foreach (var kv in keep) kv.Key.SetColor("_PackedTint", kv.Value);
                Log($"PRINTS tint-off still: {mats.Count} ground materials");
            }
            {   // the saw-tooth: shadows? (a) the fine print mesh takes no shadows, (b) the sun casts none
                var fineR = new System.Collections.Generic.List<MeshRenderer>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.name.StartsWith("Snow prints")) fineR.Add(r);
                { MeshRenderer ch = null; foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.name.StartsWith("Chunk")) { ch = r; break; }
                  var b1 = new MaterialPropertyBlock(); var b2 = new MaterialPropertyBlock(); if (ch) ch.GetPropertyBlock(b1); if (fineR.Count > 0) fineR[0].GetPropertyBlock(b2);
                  Log($"PRINTS snow colour as drawn: chunk {b1.GetColor("_SnowColor")} (material {(ch ? ch.sharedMaterial.name : "-")}), fine {b2.GetColor("_SnowColor")} (material {(fineR.Count > 0 ? fineR[0].sharedMaterial.name : "-")})"); }
                Log($"PRINTS fine meshes {fineR.Count}: cast {(fineR.Count > 0 ? fineR[0].shadowCastingMode.ToString() : "-")}, receive {(fineR.Count > 0 ? fineR[0].receiveShadows : false)}");
                foreach (var r in fineR) r.receiveShadows = false;
                yield return Stand(mid - dirBest * 3.5f, mid, 38f); yield return Shot("hard_05_prints_fine_no_receive");
                foreach (var r in fineR) { r.receiveShadows = true; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
                yield return Shot("hard_05_prints_fine_no_cast");
                foreach (var r in fineR) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                foreach (var r in fineR) { var bl = new MaterialPropertyBlock(); r.GetPropertyBlock(bl); bl.SetColor("_SnowColor", new Color(1f, 0.2f, 0.2f)); r.SetPropertyBlock(bl); }
                yield return Shot("hard_05_prints_fine_red");
                foreach (var r in fineR) r.enabled = false;
                yield return Shot("hard_05_prints_fine_hidden");
                foreach (var r in fineR) r.enabled = true;
                var allG = new System.Collections.Generic.List<MeshRenderer>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.HasProperty("_PackedTint")) allG.Add(r);
                foreach (var r in fineR) { var bl = new MaterialPropertyBlock(); r.GetPropertyBlock(bl); bl.SetColor("_SnowColor", O.FixedValley.Settings.look.snow); r.SetPropertyBlock(bl); }
                foreach (var r in allG) { var bl = new MaterialPropertyBlock(); r.GetPropertyBlock(bl); bl.SetColor("_PackedTint", Color.white); bl.SetFloat("_PackedGloss", 0f); r.SetPropertyBlock(bl); }
                yield return Shot("hard_05_prints_no_tint_no_gloss");
                Log($"PRINTS no-tint-no-gloss still on {allG.Count} renderers");
                var chunkR = allG.Find(r => r.name.StartsWith("Chunk"));
                { var b1 = new MaterialPropertyBlock(); var b2 = new MaterialPropertyBlock(); if (chunkR) chunkR.GetPropertyBlock(b1); if (fineR.Count > 0) fineR[0].GetPropertyBlock(b2);
                  Log($"PRINTS snow colour (after the gate's own blocks): chunk {b1.GetColor("_SnowColor")}, fine {b2.GetColor("_SnowColor")}, valley look {O.FixedValley.Settings.look.snow}"); }
                Log($"PRINTS probes: fine {(fineR.Count > 0 ? fineR[0].lightProbeUsage.ToString() : "-")}, chunk {(chunkR ? chunkR.lightProbeUsage.ToString() : "-")}; probes in the scene {(LightmapSettings.lightProbes ? LightmapSettings.lightProbes.count : 0)}; ambient {RenderSettings.ambientMode}");
                foreach (var r in allG) r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes;
                O.enabled = false; var sun3 = RenderSettings.sun;
                foreach (var r in allG) if (r.name.StartsWith("Chunk")) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                yield return Shot("hard_05_prints_chunks_no_cast");
                foreach (var r in allG) if (r.name.StartsWith("Chunk")) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                float si3 = sun3 ? sun3.intensity : 0f; if (sun3) sun3.intensity = 0f;
                yield return Shot("hard_05_prints_sun_zero");
                if (sun3) { sun3.intensity = si3; sun3.shadowStrength = 0f; }
                yield return Shot("hard_05_prints_sun_no_shadow2");
                var lightsOn = new System.Collections.Generic.List<Light>(); var ls2 = new StringBuilder();
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && l.type != LightType.Directional) { lightsOn.Add(l); ls2.Append($"{l.name} {l.type} range {l.range:0} int {l.intensity:0.00} at {Flat(l.transform.position - mid).magnitude:0} m; "); }
                Log($"PRINTS other lights: {ls2}");
                foreach (var l in lightsOn) l.enabled = false;
                yield return Shot("hard_05_prints_no_other_lights");
                foreach (var l in lightsOn) l.enabled = true;
                O.enabled = true;
                Log($"PRINTS sun {(sun3 ? sun3.name : "-")} intensity {si3:0.00}, pitch {(sun3 ? sun3.transform.eulerAngles.x : 0f):0}");
                {   // heights across the path, every 0.1 m: the fine top, the untouched top, the grid surface, the press (cm above the first point)
                    var sb2 = new StringBuilder("PRINTS across the path (cm, from the near side; fine top / untouched top / grid surface / press): ");
                    var c0 = mid - dirBest * 2f; float y0 = sp.TopHeight(c0.x, c0.z);
                    for (int k = 0; k <= 40; k += 2) { var q = c0 + dirBest * (k * 0.1f); sb2.Append($"{k * 10}: {(sp.TopHeight(q.x, q.z) - y0) * 100f:0.0}/{(sp.UntouchedTop(q.x, q.z) - y0) * 100f:0.0}/{(O.Valley.Ground.SurfaceHeight(q.x, q.z) - y0) * 100f:0.0}/{sp.PressDepth(q.x, q.z) * 100f:0.0}; "); }
                    Log(sb2.ToString());
                }
                // the same world points as the chunk draws them and as the fine mesh draws them: normal, colour, uv0, uv1
                var g2 = o.Valley.Ground as GE.Survival.Core.GroundData; int shown = 0;
                if (g2 != null && sp)
                    for (int k = -12; k <= 12 && shown < 4; k++)
                    {
                        var q = mid + across * (k * 0.5f) + dirBest * 0.9f; g2.Nearest(q.x, q.z, out int gi, out int gj);
                        bool hid = sp.IsHidden(gi, gj), nb = sp.IsHidden(gi + 1, gj) || sp.IsHidden(gi - 1, gj) || sp.IsHidden(gi, gj + 1) || sp.IsHidden(gi, gj - 1);
                        if (hid || !nb) continue;
                        var at = g2.PointAt(gi, gj); string Read(string prefix)
                        {
                            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
                            {
                                if (!mf.name.StartsWith(prefix) || !mf.sharedMesh) continue; var m = mf.sharedMesh; var vs = m.vertices; var tr = mf.transform;
                                for (int v = 0; v < vs.Length; v++)
                                {
                                    var wv = tr.TransformPoint(vs[v]); if (Mathf.Abs(wv.x - at.x) > 0.01f || Mathf.Abs(wv.z - at.z) > 0.01f) continue;
                                    var nn = m.normals; var cc = m.colors; var u0 = new System.Collections.Generic.List<Vector2>(); m.GetUVs(0, u0); var u1 = new System.Collections.Generic.List<Vector2>(); m.GetUVs(1, u1);
                                    return $"y {wv.y:0.000} n {(nn.Length > v ? nn[v].ToString("F3") : "-")} col {(cc.Length > v ? cc[v].ToString("F3") : "-")} uv0 {(u0.Count > v ? u0[v].ToString("F3") : "-")} uv1 {(u1.Count > v ? u1[v].ToString("F3") : "-")}";
                                }
                            }
                            return "none";
                        }
                        Log($"PRINTS edge point {gi},{gj}: chunk [{Read("Chunk")}] | fine [{Read("Snow prints")}]"); shown++;
                    }
            }
            }

            if (input) input.enabled = true;
        }
        // how much of a thing at d metres shows through the scene's fog (1 = clear), by the fog mode in use
        static float FogSeen(float d)
        {
            if (!RenderSettings.fog) return 1f;
            switch (RenderSettings.fogMode)
            {
                case FogMode.Linear: { float s0 = RenderSettings.fogStartDistance, e = RenderSettings.fogEndDistance; return e > s0 ? Mathf.Clamp01((e - d) / (e - s0)) : 0f; }
                case FogMode.Exponential: return Mathf.Exp(-RenderSettings.fogDensity * d);
                default: { float x = RenderSettings.fogDensity * d; return Mathf.Exp(-x * x); }
            }
        }
        static Vector3 Upwind3(NightScene ns) { var u = ns.Upwind; u.y = 0f; return u.normalized; }
    }
}
