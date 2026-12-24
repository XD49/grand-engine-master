using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.WatchBeam.RaidLight
{
    // RAID-LIGHT-1's proof. A bot runs from the sleeper to the rocks with the raid on, by W, Left Shift and the mouse, and crouches behind one.
    // WINDOWED: -executeMethod GE.Survival.WatchBeam.RaidLight.RaidLightTools.RunAndQuit -rlOut <file> [-rlOld] [-rlAtLight] [-rlSeed n] [-rlRock n] [-rlLeave wave] [-rlStay] [-rlTake] [-rlView] [-rlShots <folder>]
    // -rlRock 1 = the second nearest rocks. -rlLeave: he leaves 2 s after this wave (3). -rlTake: he stays and holds the core (taken by code). -rlView: the view closes in.
    // -rlOld: the switch off. -rlAtLight: the second switch on. -rlStay: he stays at the fire (the raid must be as it was).
    // FORCED: warmth and health 100 (bites are counted, he does not die), the sleeper's face at 80 C, its thaw held at 0.3 to 0.5, 12:00, seed 1, sleeper 1.
    // -executeMethod ...RaidLightTools.Draws: the waves' own random places with nothing in the hook, to compare with the code before it.
    public static class RaidLightTools
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, draws; static double t0, beatAt, movedAt; static float beatT = -1f; static string file, shots; static int seedWas; static GE.Survival.Camp.PlayLog hush;
        static bool Has(string n) => System.Environment.GetCommandLineArgs().Contains(n);
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void Draws() { draws = true; RunAndQuit(); }
        public static void RunAndQuit()
        {
            file = Arg("-rlOut") ?? Path.Combine(Path.GetTempPath(), "raidlight.txt"); File.WriteAllText(file, ""); shots = Arg("-rlShots"); if (shots != null) Directory.CreateDirectory(shots);
            CwTools.Prepare(); SleeperStart.Set(true); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; EditorApplication.update -= Step; if (GateInput.On) GateInput.End(); LoopSceneTools.Land().seed = seedWas; SleeperStart.Set(false, false); Say("exit " + code); EditorApplication.Exit(code); }
        static void Say(string s) { Debug.Log("RAIDLIGHT-RUN " + s); File.AppendAllText(file, s + "\n"); }
        static void Step()
        {
            if (!running) return; double rt = EditorApplication.timeSinceStartup;
            if (EditorApplication.isPlaying && !hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) hush.enabled = false; } // else the game pauses itself when another window is in front
            if (EditorApplication.isPlaying && rt - beatAt > 20) { beatAt = rt; if (Time.time != beatT || movedAt < t0) movedAt = rt; beatT = Time.time; if (rt - movedAt > 150) { Say("FROZEN"); Done(4); return; } }
            if (rt - t0 > 1200) { Say("TIMEOUT"); Done(2); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return; if (GateInput.On) GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static TerrainOne T; static OneRig O; static CrashWatchRig R; static SwarmRig rig; static SwarmLife life; static SwarmSleeper sl; static ColdBody cb; static bool hold;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } if (hold && sl) { sl.GateFaceC = 80f; sl.GateLit = 1; if (sl.Thaw > 0.5f) sl.GateSetThaw(0.3f); } }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static IEnumerator Until(System.Func<bool> ok, float max) { float u = Time.time + max; while (Time.time < u && !ok()) { Keep(); yield return null; } }

        static IEnumerator Run()
        {
            float t = Time.time; while (Time.time - t < 240f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; if (T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid && GazeRig.I && GazeRig.I.Ready && CrashWatchSleepers.Made.Count > 0) break; yield return null; }
            if (CrashWatchSleepers.Made.Count == 0) { Say("the crash world, the gaze or the sleepers did not come up"); Done(2); yield break; }
            cb = Object.FindAnyObjectByType<ColdBody>(); sl = CrashWatchSleepers.Made[0]; var pl = T.Player.transform;
            var stand = sl.transform.position + sl.transform.forward * (sl.settings.blockM.z * 0.5f + sl.settings.fireSpotM + 3.5f); stand.y = R.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.5f, T.Player.Yaw);
            yield return Until(() => sl.layFire && sl.LaidPieces > 0, 30f); yield return Wait(2f);
            stand = sl.FireSpot + sl.transform.forward * 3.5f; stand.y = R.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.3f, Quaternion.LookRotation(sl.transform.forward).eulerAngles.y); yield return Wait(3f);
            rig = SwarmRig.I; life = rig.GetComponent<SwarmLife>(); int sd = int.TryParse(Arg("-rlSeed"), out int q0) ? q0 : 1;
            if (draws) { yield return DrawAll(); Done(0); yield break; }
            var wf = Object.FindAnyObjectByType<WoodFireRig>().W; foreach (var q in wf.Pieces.ToArray()) if (q.Kind == "twig" && Flat(q.Mid - sl.FireSpot).magnitude < 1.2f) wf.Light(q, q.A, false);
            var cam = T.Camera.Cam; var rt = new RenderTexture(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = cam.targetTexture; cam.targetTexture = rt;
            var me = RaidLight.I; if (!me) { Say("RaidLight is not there"); Done(1); yield break; }
            me.follow = !Has("-rlOld"); me.spawnAtLight = Has("-rlAtLight"); var view = WatchedView.I; if (view) view.on = Has("-rlView"); var made = new HashSet<long>(); Vector3 waveAt = Vector3.zero; float waveT = -99f; int wavePic = 9;
            Say($"RUN {(me.follow ? me.spawnAtLight ? "NEW, spawn at the light" : "NEW" : "OLD (switch off)")}, draw seed {sd}, the view closes in: {(view && view.on ? $"ON, {view.viewM:0} m, ring {view.ringM}" : "off")}, {(Has("-rlStay") ? "he stays at the fire" : "he runs to the rocks")}; the light pulls from {me.fromM:0} m; {O.Clock.Face}; reach {life.settings.reachM:0} m, hunt tickets {life.settings.huntTickets}, bite tickets {life.settings.biteTickets}, body health {rig.settings.hp:0}, machine speed {rig.settings.speedMs}");
            // the rock: the nearest group with a place where the eye does not see him, standing or crouched (the gaze's own check)
            var gz = GazeRig.I; Vector3 hide = Vector3.zero, rockAt = Vector3.zero; bool found = false; int skip = int.TryParse(Arg("-rlRock"), out int q1) ? q1 : 0, leave = int.TryParse(Arg("-rlLeave"), out int q2) ? q2 : 3;
            foreach (var g in CrashWatchRocks.Groups.Where(g => g.Rocks.Count > 0).OrderBy(g => Flat(g.Spot - sl.transform.position).sqrMagnitude))
            {
                float gd = Flat(g.Spot - sl.transform.position).magnitude; int ok = 0; float bs = 1e9f; Vector3 bp = Vector3.zero;
                foreach (var rk in g.Rocks) { var bo = new Bounds(rk.position, Vector3.zero); foreach (var c in rk.GetComponentsInChildren<Collider>()) bo.Encapsulate(c.bounds);
                    for (int i = 0; i < 24; i++) for (float m = 0.5f; m <= 4.5f; m += 0.5f)
                    {
                        var d = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward; var p = bo.center + d * m; if (Flat(p - R.EyeAt).magnitude < Flat(bo.center - R.EyeAt).magnitude) continue; p.y = R.GroundY(p.x, p.z);
                        if (Physics.CheckCapsule(p + Vector3.up * 0.55f, p + Vector3.up * 1.5f, 0.4f, ~0, QueryTriggerInteraction.Ignore)) continue; if (gz.SightFree(p)) continue;
                        bool near = true; for (int j = 0; j < 6 && near; j++) near = !gz.SightFree(p + Quaternion.Euler(0f, j * 60f, 0f) * Vector3.forward * 0.5f); if (!near) continue; // 0.5 m to spare
                        ok++; float sc = Flat(p - bo.center).magnitude; if (sc < bs) { bs = sc; bp = p; }
                    } }
                Say($"  rocks '{CrashWatchRocks.KindName[g.Kind]}' {gd:0} m from the sleeper: {ok} places out of the eye's sight"); if (ok > 0) { hide = bp; rockAt = g.Spot; found = skip-- == 0; } if (gd > 220f || found) break;
            }
            if (!found) { Say("no rock to hide behind"); Done(1); yield break; }
            Say($"  he hides {Flat(hide - rockAt).magnitude:0.0} m from the middle of the group, {Flat(hide - sl.transform.position).magnitude:0} m from the sleeper");
            hold = true; yield return Until(() => RaidClock.I && RaidClock.I.Running, 180f); var rc = RaidClock.I; if (!rc || !rc.Running) { Say("the raid did not start"); Done(1); yield break; }
            Random.InitState(1000 + sd); yield return Until(() => rc.Wave >= leave, 120f); if (leave > 1) yield return Wait(2f); if (Has("-rlTake")) { hold = false; sl.TakeNow(pl); Say("  FORCED: the core is taken by code"); }
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click();
            var reached = new HashSet<long>(); var after = new HashSet<long>(); var near25 = new HashSet<long>(); var fs = new List<float>(); float ts = Time.time, next = 0f, hidAt = -1f, firstAfter = -1f, sprintFrom = 0f, swarmMs = 0f, sentDist = 0f; int bites0 = life.Bites, bitesHid = 0, sent0 = rc.Sent, rec0 = me.Recentres, f0 = Time.frameCount, shot = 0, seenWave = rc.Wave; Vector3 lostAt = gz.LostAt; bool arrived = false, crouch = false; float off = 0f, offT = -9f, stuckT = Time.time; Vector3 stuckAt = pl.position; int stuck = 0; double nearSum = 0; int nearN = 0; var hold1 = new List<string>(); bool stay = Has("-rlStay") || Has("-rlTake"); var body = GE.Survival.Loop.WorldPlayer.I && GE.Survival.Loop.WorldPlayer.I.Rig ? GE.Survival.Loop.WorldPlayer.I.Rig.Body : null; bool sprint = true;
            Say($"he leaves at wave {rc.Wave}, {rig.Alive} alive ({rc.Sent} sent)");
            while (Time.time - ts < 120f)
            {
                Keep(); float el = Time.time - ts; var mp = pl.position; float left = Flat(hide - mp).magnitude;
                if (Time.frameCount != f0)
                {
                    f0 = Time.frameCount; fs.Add(Time.unscaledDeltaTime * 1000f); swarmMs += rig.UpdateMs; float nr = 999f; int n25 = 0, n10 = 0, n4 = 0;
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue; float d = Flat(rig.Pos[k] - mp).magnitude; if (d < nr) nr = d; long id = (long)rig.Gen[k] * 100000 + k;
                        if (d <= 25f) { n25++; if (el <= 60f) near25.Add(id); } if (d <= 10f) n10++;
                        if (d <= 4f) { n4++; if (el <= 60f) reached.Add(id); if (arrived) { if (after.Count == 0) firstAfter = Time.time - hidAt; after.Add(id); } }
                    }
                    if (arrived) { nearSum += nr; nearN++; }
                    if (rc.Wave != seenWave) { seenWave = rc.Wave; made.Clear(); Vector3 c = Vector3.zero; int cn = 0; waveT = Time.time; wavePic = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - rig.Born[k]).magnitude < 0.6f) { c += rig.Pos[k]; cn++; made.Add((long)rig.Gen[k] * 100000 + k); if (cn == 1) waveAt = rig.Pos[k]; } Say($"  wave {rc.Wave} at {el:0} s: {rc.WaveSizes[rc.WaveSizes.Count - 1]} made, their middle {(cn > 0 ? $"{Flat(c / cn - sl.transform.position).magnitude:0} m from the sleeper, {Flat(c / cn - gz.LandAt).magnitude:0} m from the light, {Flat(c / cn - mp).magnitude:0} m from him" : "-")}; the nearest group {Flat(waveAt - cam.transform.position).magnitude:0} m from the eye: the fog hides {WatchBeamRig.I.FogShare(Vector3.Distance(waveAt, cam.transform.position)) * 100f:0} % of it, {WatchBeamRig.I.FogShare(30f) * 100f:0} % at 30 m, {WatchBeamRig.I.FogShare(50f) * 100f:0} % at 50 m; view share {(view ? view.Share : 0f):0.00}, gaze {gz.State}"); }
                    if (shots != null && wavePic < 3 && Time.time - waveT >= wavePic * 3f && waveT > 0f) { Wavepic(cam, rt, $"wave{rc.Wave}_{wavePic * 3}s", waveAt);
                        // who stands in the picture, and how far off: this wave's own, and those that came before
                        float fogEnd = RenderSettings.fogEndDistance; var mine = new List<float>(); var older = new List<float>();
                        for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var v = above.WorldToViewportPoint(rig.Pos[k] + Vector3.up * 0.5f); if (v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f) (made.Contains((long)rig.Gen[k] * 100000 + k) ? mine : older).Add((rig.Pos[k] - above.transform.position).magnitude); }
                        Say($"    picture wave{rc.Wave}_{wavePic * 3}s: fog ends at {fogEnd:0} m; this wave's in it {mine.Count}{(mine.Count > 0 ? $", {mine.Min():0} to {mine.Max():0} m" : "")}, {mine.Count(x => x < fogEnd)} nearer than that; older ones past 10 m {string.Join(" ", older.Where(x => x > 10f).OrderBy(x => x).Select(x => x.ToString("0")))}");
                        if (wavePic == 0) Wavepic(cam, rt, $"beam{rc.Wave}", R.EyeAt); wavePic++; }
                    if (el >= next) { next += 5f; Say($"  {el,3:0} s: {Flat(mp - sl.transform.position).magnitude,3:0} m from the sleeper, {left:0} m to go; gaze {gz.State}, wanted {gz.Wanted:0}, sees him {gz.Sees}, light {Flat(gz.LandAt - mp).magnitude:0} m from him; raid {(rc.Running ? "on" : "over")}, alive {rig.Alive}: {n25} within 25 m, {n10} within 10, {n4} at him, nearest {nr:0} m; hunters {life.Hunters}, bites {life.Bites - bites0}; goes to {(me.Spot == null ? "the fire" : "the light")}"); }
                    if (shots != null && !stay && shot < 6 && el >= new[] { 1f, 12f, 25f, 40f, 58f, 72f }[shot]) { shot++; Shot(cam, rt, $"{shot}_{el:00}s_game", null, mp); Shot(cam, rt, $"{shot}_{el:00}s_above", gz.LandAt, mp); int nk = -1; float nd = 1e9f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - mp).magnitude < nd) { nd = Flat(rig.Pos[k] - mp).magnitude; nk = k; } if (nk >= 0) Wavepic(cam, rt, $"{shot}_{el:00}s_eye_to_nearest_{nd:0}m", rig.Pos[nk]); }
                }
                if (stay) { yield return null; continue; }
                if (!arrived)
                {
                    if (body) { if (body.Stamina < 12f) sprint = false; else if (body.Stamina > 45f) sprint = true; }
                    if (left <= 0.6f || (left <= 2.6f && !gz.SightFree(mp))) { // the machines or the rock can stand on the very spot: out of the eye's sight is enough
                        arrived = true; hidAt = Time.time; bitesHid = life.Bites; lostAt = gz.LostAt; GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); jobs.Push(GateInput.Tap(Key.LeftCtrl)); crouch = true; Say($"  HIDDEN at {el:0.0} s: the eye sees him {(gz.SightFree(mp) ? "STILL" : "no more")}; gaze {gz.State}, the light {Flat(gz.LandAt - mp).magnitude:0} m from him, it lost him last {Flat(lostAt - mp).magnitude:0} m from here"); yield return null; continue; }
                    var gd = Flat(hide - mp).normalized; if (Time.time - offT > 0.25f) { offT = Time.time; off = left < 2.5f ? 0f : Pick(mp, gd, off, Mathf.Min(left - 0.3f, 12f)); }
                    var h = Quaternion.Euler(0f, off, 0f) * gd; float yaw = Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg, ey = Mathf.DeltaAngle(T.Camera.Yaw, yaw); GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / Mathf.Max(1e-4f, T.Camera.Settings.mouseSens), 0f));
                    GateInput.Hold(Key.LeftShift, sprint && left > 3f); GateInput.Hold(Key.W, Mathf.Abs(ey) < 50f);
                    if (Time.time - stuckT > 2f) { if (Flat(mp - stuckAt).magnitude < 0.3f) { stuck++; jobs.Push(GateInput.Tap(Key.Space)); off = stuck % 2 == 1 ? 60f : -60f; offT = Time.time + 1f; } stuckT = Time.time; stuckAt = mp; }
                }
                yield return null;
            }
            float Avg(List<float> l) => l.Count > 0 ? l.Average() : 0f; float avg = Avg(fs); int over50 = fs.Count(x => x > 50f); var fsw = fs.Max(); fs.Sort();
            Say($"RESULT {(me.follow ? me.spawnAtLight ? "at-light" : "new" : "old")}{(stay ? "-stay" : "")} seed {sd}: in the first 60 s {reached.Count} machines reached him (4 m), {near25.Count} came within 25 m; {(arrived ? $"hidden after {hidAt - ts:0.0} s, {Flat(lostAt - hide).magnitude:0} m from where the light lost him; behind the rock {after.Count} reached him, the first {(after.Count > 0 ? $"{firstAfter:0.0} s after he hid" : "never")}, {life.Bites - bitesHid} bites there; nearest machine on average {nearSum / System.Math.Max(1, nearN):0} m" : stay ? "at the fire" : "HE DID NOT GET THERE")}; bites in all {life.Bites - bites0}; stuck {stuck}; found {gz.Found}, raid {(rc.Running ? "on" : "over")}, wave {rc.Wave}, alive {rig.Alive}, sent {rc.Sent}; map moved {me.Recentres - rec0} times; frames: average {avg:0.0} ms, 95 of 100 under {fs[(int)(fs.Count * 0.95f)]:0.0}, worst {fsw:0.0}, over 50 ms {over50} of {fs.Count}; swarm walk {swarmMs / fs.Count:0.00} ms");
            Say($"waves made {string.Join(" ", rc.WaveSizes)}; breakers {SwarmBreaker.All.Count}; {O.Clock.Face}"); cam.targetTexture = old; rt.Release(); Done(0);
        }
        // of 15 headings the cheapest: banks, rocks, trees and open water in the way (the walk gate's rule, without the machines)
        static float Pick(Vector3 me, Vector3 gd, float was, float look)
        {
            float best = 1e9f, pick = 0f; var gr = T.Ground;
            for (int a = -7; a <= 7; a++)
            {
                float deg = a * 15f, cost = Mathf.Abs(deg) * 0.02f + Mathf.Abs(deg - was) * 0.01f; var h = Quaternion.Euler(0f, deg, 0f) * gd;
                for (float m = 1f; m <= 24f; m += 1f) { var w = me + h * m; if (gr.WaterDepth(w.x, w.z) > 0.08f) { cost += (25f - m) * 0.8f; break; } }
                float y0 = R.GroundY(me.x, me.z); for (float m = 0.5f; m <= look; m += 0.5f) { var p = me + h * m; float y1 = R.GroundY(p.x, p.z); if (y1 - y0 > 0.5f) { cost += (15f - m) * 1.5f; break; } y0 = y1; }
                if (Physics.SphereCast(me + Vector3.up, 0.4f, h, out var hit, Mathf.Min(look, 6f), ~0, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.6f) cost += 7f - hit.distance;
                if (cost < best) { best = cost; pick = deg; }
            }
            return pick;
        }
        static Camera above;
        // his own eye, turned to where the wave's first group was made (he looks elsewhere): is it seen appearing?
        static void Wavepic(Camera cam, RenderTexture rt, string name, Vector3 at)
        {
            if (!above) { above = new GameObject("RaidLightAbove").AddComponent<Camera>(); above.enabled = false; } above.CopyFrom(cam); above.enabled = false; above.targetTexture = rt; above.transform.position = cam.transform.position; above.transform.LookAt(at + Vector3.up * 1f); above.Render(); Shot(cam, rt, name, null, at);
        }
        static void Shot(Camera cam, RenderTexture rt, string name, Vector3? light, Vector3 him)
        {
            if (light != null)
            {   // from above and behind him, looking at him: the machines and the light round him
                if (!above) { above = new GameObject("RaidLightAbove").AddComponent<Camera>(); above.enabled = false; } above.CopyFrom(cam); above.enabled = false; above.targetTexture = rt; above.fieldOfView = 55f;
                var d = Flat(him - sl.transform.position).normalized; above.transform.position = him + d * 26f + Vector3.up * 34f; above.transform.LookAt(him - d * 10f); above.Render();
            }
            var o = RenderTexture.GetTemporary(1600, 900, 0); Graphics.Blit(rt, o); RenderTexture.active = o; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tx.Apply(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(o);
            File.WriteAllBytes(Path.Combine(shots, name + ".png"), tx.EncodeToPNG()); Object.DestroyImmediate(tx);
        }
        // every wave of the table by the raid clock's own Send, with nothing in the hook: where each machine stands and the next random number
        static IEnumerator DrawAll()
        {
            foreach (var f in new[] { "Side" }) { var fi = typeof(RaidClock).GetField(f); if (fi != null) fi.SetValue(null, null); }
            SwarmSleeper.WatcherRaid = true; var rc = RaidClock.Ensure(); var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public; var send = typeof(RaidClock).GetMethod("Send", bf); var wave = typeof(RaidClock).GetProperty("Wave"); typeof(RaidClock).GetProperty("Source").SetValue(rc, sl);
            rig.SetSite(sl.transform.position); rig.FollowPlayer = false; rig.Target = sl.FireSpot; yield return Until(() => rig.FlowReady, 20f); yield return Wait(1f); rc.settings.maxAlive = 100; var him = new Vector3(sl.FireSpot.x, 0f, sl.FireSpot.z); int n = 0;
            for (int s = 1; s <= 5; s++) for (int w = 0; w < 9; w++)
            {
                rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.DestroyImmediate(b.gameObject); wave.SetValue(rc, w); Random.InitState(s * 100 + w); send.Invoke(rc, new object[] { rig, him });
                var sb = new System.Text.StringBuilder(); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { n++; sb.Append(FormattableString(rig.Pos[k], rig.Yaw(k))); } foreach (var b in SwarmBreaker.All) if (b) sb.Append(" big " + FormattableString(b.transform.position, 0f));
                Say($"DRAW seed {s} wave {w + 1}: {rig.Alive} machines, next number {Random.value:R};{sb}");
            }
            rig.Clear(); Say($"DRAWS {n} machines in 45 waves");
        }
        static string FormattableString(Vector3 p, float y) => string.Format(System.Globalization.CultureInfo.InvariantCulture, " {0:0.000},{1:0.000},{2:0.0}", p.x, p.z, y);
    }
}
