using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-1b gate (WINDOWED: the real rifle path, screenshots of the game view):
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.LifeGate -logFile <log>
    // groups (clump + line hold together), the rifle with pierce/bounce/burst into a clump (kills per shot), the collider limit,
    // melee (bites take health), the fire (biters drag burning sticks off), gnawing the wall row, ledges (none left unreachable),
    // tracks and scrap, the flow rebuild spread over frames. Logs "SWARMB" lines; stills to reports/swarm/b.
    public static partial class SwarmGate
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static bool running, holdCold = true;
        static readonly List<string> fails = new List<string>();
        static string Dir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/swarm/b"));

        public static void LifeGate()
        {
            SwarmTools.Make(); EditorSceneManager.OpenScene(SwarmTools.ScenePath);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(Dir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // any exception while a gate plays makes it red, whoever threw it (Lead 12-24: the swarm's sound code threw 4 a run and no gate saw it)
        static bool listening; static int excs, excsSwarm; static string excFirst = "";
        static void Listen()
        {
            if (listening) return; listening = true; excs = excsSwarm = 0; excFirst = "";
            Application.logMessageReceived += (msg, stack, type) =>
            {
                if (type != LogType.Exception) return; excs++; if ((stack ?? "").Contains("GE.Survival.Swarm.Swarm")) excsSwarm++;
                if (excs == 1) excFirst = msg + " at " + System.Array.Find((stack ?? "").Split('\n'), l => l.Contains("GE.Survival"));
            };
        }
        static void Step()
        {
            if (!running) return; Listen();
            if (EditorApplication.timeSinceStartup - t0 > 2000) { fails.Add("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            if (holdCold) { var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; if (holdHealth) cb.Health = 100f; } }
            GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); if (jobs.Count == 0) Done(); }
            catch (System.Exception e) { Debug.Log("SWARMB exception " + e); fails.Add("exception"); Done(); }
        }
        static void Done()
        {
            running = false; EditorApplication.update -= Step; GateInput.End(); Check(excs == 0, $"X: no exception while it played: {excs}, of them from the swarm's code {excsSwarm}{(excs > 0 ? ": first " + excFirst : "")}");
            Time.timeScale = 1f; Debug.Log(fails.Count == 0 ? "SWARMB DONE: all ok" : $"SWARMB DONE: {fails.Count} NOT: {string.Join(" | ", fails)}");
            EditorApplication.isPlaying = false; EditorApplication.delayCall += () => EditorApplication.Exit(0);
        }
        static void Check(bool ok, string what) { Debug.Log($"SWARMB {(ok ? "ok" : "NOT")}: {what}"); if (!ok) fails.Add(what); }
        static void Log(string s) => Debug.Log("SWARMB " + s);
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }

        static SwarmRig R => Object.FindAnyObjectByType<SwarmRig>();
        // a still of the game view (the swarm is drawn instanced: only the real frame shows it); from a placed camera or the player's view
        static IEnumerator Shot(string name, Vector3? camAt, Vector3? look)
        {
            var fc = R.Host.Camera; var cam = fc ? fc.GetComponent<Camera>() : Camera.main;
            if (camAt.HasValue && fc) fc.enabled = false;
            if (camAt.HasValue) { cam.transform.position = camAt.Value; cam.transform.LookAt(look.Value); }
            yield return null; ScreenCapture.CaptureScreenshot(Path.Combine(Dir, name + ".png")); yield return null; yield return null;
            if (camAt.HasValue && fc) fc.enabled = true;
            Log($"still {name}.png");
        }
        static Vector3 Mid(SwarmRig r, out int n) { Vector3 m = Vector3.zero; n = 0; for (int k = 0; k < r.Count; k++) if (r.IsAlive(k)) { m += r.Pos[k]; n++; } return n > 0 ? m / n : m; }
        static float Spread(SwarmRig r, int from, int to)
        {
            Vector3 m = Vector3.zero; int n = 0; for (int k = from; k < to; k++) if (r.IsAlive(k)) { m += r.Pos[k]; n++; } if (n == 0) return 0f; m /= n;
            float s = 0f; for (int k = from; k < to; k++) if (r.IsAlive(k)) { var d = r.Pos[k] - m; d.y = 0f; s = Mathf.Max(s, d.magnitude); }
            return s;
        }
        static Vector3 OnGround(SwarmRig r, float x, float z) => new Vector3(x, r.Host.Ground.SurfaceHeight(x, z), z);

        static IEnumerator Run()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null; WoodFireRig W = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (W = Object.FindAnyObjectByType<WoodFireRig>()) == null || !W.Ready || Time.time - t < 3f)
            { if (Time.time - t > 120f) { Check(false, "0: the playground never got ready"); yield break; } yield return null; }
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var life = rig.GetComponent<SwarmLife>(); var cb = Object.FindAnyObjectByType<ColdBody>();
            GateInput.Begin(); yield return Frames(2); yield return GateInput.Click(); yield return Frames(4);
            gun.SetAmmo(false);
            var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false; rig.SetSite(host.StartPoint); rig.FollowPlayer = true; yield return Frames(3);
            int burning0 = 0; foreach (var p in W.W.Pieces) if (p.AnyBurning) burning0++;
            Log($"0: ready: wall cells {BreakCells.All.Count}, burning pieces {burning0}, gun mods free; flow window {rig.Nx}x{rig.Nz}");
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "5") { SwarmRig.GateOldMove = System.Environment.GetEnvironmentVariable("SWARM_OLD_MOVE") == "1"; yield return WallProbe(rig, life, pl); SwarmRig.GateOldMove = false; yield break; } // step 5 alone, every crossing logged
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "W") { yield return WakeLoop(rig, Object.FindAnyObjectByType<ColdBody>()); yield break; }
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "K") { var kcb = Object.FindAnyObjectByType<ColdBody>(); yield return KnockLoop(rig, kcb); yield return WakeLoop(rig, kcb); yield break; } // KNOCK-FIX + WAKE-LOOP alone
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "4") { yield return Health(rig, gun, pl, fc); yield break; } // SWARM-4 alone
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "F") { yield return SlopeCharge(rig); yield return TreeCharge(rig); yield return SwarmDeath(rig); yield return DeathLoop(rig); yield break; } // a quick run of FG + FS + F alone
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "G")
            {   // a quick run: the dust by day (two looks) and G, the core dropped at a death
                var gSlp = Object.FindAnyObjectByType<SwarmSleeper>(); var gDust = rig.GetComponent<SwarmDust>();
                if (gSlp && gDust && System.Environment.GetEnvironmentVariable("SWARM_GATE_DUST") == "1")
                {
                    var gStand = gSlp.FireSpot + gSlp.transform.right * -2.6f; gStand.y = host.Ground.SurfaceHeight(gStand.x, gStand.z);
                    foreach (var gLook in new[] { "white", "grey" })
                    {
                        var GS = gDust.settings; GS.amount = 1f; GS.lifeS = new Vector2(3f, 4.5f); GS.sizeM = new Vector2(1.4f, 2.4f); GS.growX = 3.5f; GS.riseMs = new Vector2(1.0f, 2.0f);
                        GS.colour = gLook == "white" ? new Color(1f, 1f, 1f, 0.55f) : new Color(0.52f, 0.54f, 0.57f, 0.5f); gDust.Remake();
                        Log($"G dust gLook {gLook}: colour {GS.colour}, life {GS.lifeS}, size {GS.sizeM} x{GS.growX}, rise {GS.riseMs}");
                        yield return Approach(rig, gSlp, pl, gStand, false, "_" + gLook);
                    }
                }
                yield return CoreDrop(rig); yield break;
            }

            // ===== 1. a clump and a line hold together on the run =====
            // SWARM-1e: with the fan off (a group's own cohesion); 1b below checks the shapes still differ with it on
            float fan0 = rig.settings.fanShare; rig.settings.fanShare = 0f;
            rig.Clear(); var me = OnGround(rig, 40f, 0f); pl.Place(me + Vector3.up * 0.1f, 90f); yield return Frames(10);
            int a0 = rig.Count; rig.SpawnGroup(OnGround(rig, 95f, -7f), Vector3.left, 12, SwarmRig.Shape.Clump); int a1 = rig.Count;
            rig.SpawnGroup(OnGround(rig, 92f, 9f), Vector3.left, 10, SwarmRig.Shape.Line); int a2 = rig.Count;
            float c0 = Spread(rig, a0, a1), l0 = Spread(rig, a1, a2);
            yield return Seconds(3.5f);
            float c1 = Spread(rig, a0, a1), l1 = Spread(rig, a1, a2);
            Check(c1 < c0 * 1.8f + 1f && l1 < l0 * 1.6f + 1f, $"1: groups hold on the run: clump of 12 radius {c0:0.0} -> {c1:0.0} m after 3.5 s; line of 10 half-width {l0:0.0} -> {l1:0.0} m");
            rig.settings.fanShare = fan0; rig.Clear(); yield return Frames(3);
            { int fanG0 = rig.Count; rig.SpawnGroup(OnGround(rig, 95f, -7f), Vector3.left, 12, SwarmRig.Shape.Clump); int fanG1 = rig.Count;
              rig.SpawnGroup(OnGround(rig, 92f, 9f), Vector3.left, 10, SwarmRig.Shape.Line); int fanG2 = rig.Count; yield return Seconds(3.5f);
              float fanC1 = Spread(rig, fanG0, fanG1), fanL1 = Spread(rig, fanG1, fanG2);
              Check(fanL1 > fanC1 * 1.2f, $"1b: with the fan on ({fan0:0.00}) a line still spreads wider than a clump: clump of 12 radius {fanC1:0.0} m, line of 10 half-width {fanL1:0.0} m after 3.5 s"); }
            var mid = Mid(rig, out _); yield return GateInput.LookAt(fc, mid + Vector3.up * 0.5f);
            yield return Shot("b1_clump_and_line_player_view", null, null);
            yield return Shot("b1_clump_and_line_side", me + new Vector3(10f, 7f, -22f), mid);

            // ===== 2. the rifle with pierce, bounce, burst into a clump =====
            float tw = Time.time; while (Time.time - tw < 8f) { var m = Mid(rig, out _); if ((m - me).magnitude < 26f) break; yield return null; }
            gun.ClearMods(); gun.SlotMod(GunMod.Pierce); gun.SlotMod(GunMod.Pierce); gun.SlotMod(GunMod.Bounce); gun.SlotMod(GunMod.Burst);
            int k0 = rig.Kills, h0 = gun.Hits, s0 = gun.Shots, best = 0; bool shot = false;
            for (int f = 0; f < 140 && rig.Alive > 0; f++)
            {
                if (f % 10 == 0)
                {
                    var m = Mid(rig, out _); // aim at the nearest live one's eye height
                    float bd = float.MaxValue; Vector3 aim = m; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float d = (rig.Pos[k] - me).sqrMagnitude; if (d < bd) { bd = d; aim = rig.Pos[k]; } }
                    yield return GateInput.LookAt(fc, aim + Vector3.up * 0.62f, 0.6f, 40);
                    int kb = rig.Kills; if (gun.InMag <= 0) gun.GateFill(); LoopGun.GateTrigger = true; yield return Frames(4);
                    best = Mathf.Max(best, rig.Kills - kb);
                    if (!shot && rig.Kills - kb >= 2) { shot = true; yield return Shot("b2_many_die_at_once", null, null); }
                }
                yield return null;
            }
            Log($"2 (moving, not judged: luck decides the kills): the rifle into the clump + line: {gun.Shots - s0} shots, {gun.Hits - h0} hits, {rig.Kills - k0} killed, best one shot {best} killed; colliders on {rig.CollidersOn}");
            if (!shot) yield return Shot("b2_after_the_shots", null, null);
            yield return Seconds(0.6f); yield return Shot("b2b_corpses_side", me + new Vector3(4f, 6f, -14f), me + new Vector3(14f, 0f, 0f));

            // 2, judged (12-23): nobody moves, no spread, one target: two in line, the same thing twice must give the same numbers
            {
                float sp0 = gun.rifleSpreadDeg, bl0 = gun.rifleBloomPerShot; gun.rifleSpreadDeg = 0f; gun.rifleBloomPerShot = 0f; bool fz0 = rig.Frozen; var runs = new List<string>(); var same = new List<string>(); bool all2 = true;
                for (int r = 0; r < 2; r++)
                {
                    Random.InitState(1223); rig.Clear(); rig.Frozen = true; pl.Place(OnGround(rig, me.x, me.z) + Vector3.up * 0.1f, 90f); yield return Frames(20);
                    int a = rig.Spawn(OnGround(rig, me.x + 10f, me.z), 90f); yield return Frames(3); // its back to him: the eye (one hit kills) is hidden
                    yield return GateInput.LookAt(fc, rig.Pos[a] + Vector3.up * 0.55f, 0.1f, 90); var ray = rig.Pos[a] - fc.transform.position; ray.y = 0f; ray.Normalize();
                    var bp = rig.Pos[a] + ray * 1.3f; int b = rig.Spawn(OnGround(rig, bp.x, bp.z), 90f); yield return Frames(4);
                    int s1 = gun.Shots, h1 = gun.Hits, k1 = rig.Kills, p1 = gun.PassedThrough; int first = 0;
                    for (int i = 0; i < 12 && rig.IsAlive(a); i++)
                    {
                        yield return GateInput.LookAt(fc, rig.Pos[a] + Vector3.up * 0.55f, 0.1f, 90); if (gun.InMag <= 0) gun.GateFill(); int h2 = gun.Hits;
                        LoopGun.GateTrigger = true; yield return Frames(12); if (i == 0) first = gun.Hits - h2;
                    }
                    all2 &= !rig.IsAlive(a) && gun.PassedThrough > p1 && first >= 2;
                    same.Add($"{gun.Hits - h1} {gun.PassedThrough - p1} {rig.Kills - k1} {rig.IsAlive(b)} {first}"); // not the shots: on a slow frame the rifle fires once more after the target is dead
                    runs.Add($"shots {gun.Shots - s1}, hits {gun.Hits - h1}, went through {gun.PassedThrough - p1}, killed {rig.Kills - k1} (the first {(rig.IsAlive(a) ? "alive" : "dead")}, the one behind {(rig.IsAlive(b) ? "alive" : "dead")}), the first shot hit {first}");
                }
                rig.Frozen = fz0; gun.rifleSpreadDeg = sp0; gun.rifleBloomPerShot = bl0; Random.InitState(System.Environment.TickCount);
                Check(all2 && same[0] == same[1], $"2: the rifle (pierce x2, bounce, burst) at two standing in line, {rig.settings.hp:0} health: {runs[0]} | again: {runs[1]}");
            }

            // ===== 2c. every one you can see answers a shot: 200 spread round the player out to 85 m (inside the gun's 90 m) =====
            rig.Clear(); var me2 = OnGround(rig, 40f, 0f); pl.Place(me2 + Vector3.up * 0.1f, 90f); yield return Frames(5);
            for (int i = 0; i < 200; i++) { float a = Random.value * 360f, r = 18f + Random.value * 67f; var p = me2 + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * r; if (!host.Ground.Contains(p.x, p.z)) continue; p.y = host.Ground.SurfaceHeight(p.x, p.z); rig.Spawn(p, a + 180f); }
            rig.Frozen = true; yield return Frames(3);
            { // sample the far ones (beyond the nearest 96): aim at each, cast the camera's ray, does a swarm body answer?
                var cand = new List<int>(); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) cand.Add(k);
                cand.Sort((x, y) => (rig.Pos[y] - me2).sqrMagnitude.CompareTo((rig.Pos[x] - me2).sqrMagnitude));
                int tried = 0, answered = 0, other = 0, hidden = 0; float poolMax = 0f, farthest = 0f; var missed = new List<string>();
                var cam = fc.GetComponent<Camera>();
                for (int i = 0; i < cand.Count && tried + hidden < 40; i += 2)
                {
                    int k = cand[i]; if (!rig.IsAlive(k)) continue; var tgt = rig.Pos[k] + Vector3.up * 0.53f;
                    yield return GateInput.LookAt(fc, tgt, 0.3f, 30); yield return null; yield return null; tgt = rig.Pos[k] + Vector3.up * 0.53f;
                    poolMax = Mathf.Max(poolMax, rig.PoolMs); var o = cam.transform.position; var d = tgt - o;
                    if (Physics.Raycast(o, d.normalized, out var hit, 150f, ~0, QueryTriggerInteraction.Ignore))
                    {
                        int got = SwarmRig.AgentOf(hit.collider);
                        if (got < 0 && hit.distance < d.magnitude - 0.6f) { hidden++; continue; } // the ground or the plateau in between: not seen
                        tried++; if (got == k) answered++; else if (got >= 0) other++; else { bool box = false; string own = "none"; foreach (var c in Physics.OverlapSphere(tgt, 0.5f)) if (SwarmRig.AgentOf(c) == k) { box = true; own += $" [{c.name} physics {c.bounds.center - tgt} size {c.bounds.size}, drawn {c.transform.position - tgt}]"; } Physics.SyncTransforms(); bool then = Physics.Raycast(o, d.normalized, out var h9, 150f, ~0, QueryTriggerInteraction.Ignore) && SwarmRig.AgentOf(h9.collider) == k; missed.Add($"{d.magnitude:0} m: the ray met {hit.collider.name} at {hit.distance:0.0}, its own box there {box} {own}, hit once the boxes are synced {then}, at {SwarmHost.Where(rig.Pos[k])} {rig.Pos[k]}"); }
                        farthest = Mathf.Max(farthest, d.magnitude);
                    }
                    else { tried++; missed.Add($"{d.magnitude:0} m (nothing)"); }
                }
                Check(tried > 0 && answered + other == tried, $"2c: every one seen answers a shot: {rig.Alive} alive, {rig.CollidersOn} colliders; of {tried} far ones aimed at (beyond the nearest 96, out to {farthest:0} m) {answered} hit, {other} hit one in front, {tried - answered - other} passed through{(missed.Count > 0 ? " (" + string.Join(", ", missed) + ")" : "")}; {hidden} hidden by the ground; choosing the pool at 200 took at most {poolMax:0.000} ms a frame");
            }

            rig.Frozen = false;
            // ===== 3. melee: bites take health =====
            rig.Clear(); holdCold = false; cb.Hold = false; cb.Warmth = 100f; cb.Health = 100f; yield return Frames(2);
            float hp0 = cb.Health, w0 = cb.Warmth; int b0 = life.Bites;
            var fwd = pl.transform.forward; rig.SpawnGroup(me + fwd * 12f, -fwd, 5, SwarmRig.Shape.Clump);
            bool bitShot = false; float tb = Time.time;
            while (Time.time - tb < 7f && life.Bites - b0 < 4) { if (!bitShot && life.Bites > b0) { bitShot = true; yield return Frames(3); yield return Shot("b3_bite_side", me + new Vector3(3.5f, 2.2f, 3.5f), me + Vector3.up * 0.6f); } yield return null; }
            float hp1 = cb.Health, w1 = cb.Warmth; bool died = cb.Dying;
            holdCold = true; cb.Hold = true;
            Check(life.Bites - b0 > 0 && (hp1 < hp0 || w1 < w0 || died), $"3: melee: {life.Bites - b0} bites in {Time.time - tb:0.0} s; health {hp0:0} -> {hp1:0}, warmth {w0:0} -> {w1:0} (health on {cb.Cold.healthOn}){(died ? ", the player died" : "")}");
            rig.Clear(); float td = Time.time; while (cb.Dying && Time.time - td < 15f) yield return null; cb.Health = 100f;

            // ===== 4. the fire: biters drag burning sticks off it =====
            var F = me + new Vector3(10f, 0f, 0f); { var aw = OnGround(rig, F.x - 45f, F.z - 30f); pl.Place(aw + Vector3.up * 0.1f, 90f); } yield return Frames(5); // SWARM-2: he stands out of the reach, else they come for him
 F.y = host.Ground.SurfaceHeight(F.x, F.z); var made = new List<WoodFire_.P>();
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var at = F + dir * 0.25f;
                var pc = W.W.Make("stick", 0.02f, at - dir * 0.35f, at + dir * 0.35f); W.W.Pieces.Add(pc); W.PlaceAt(pc, at, dir, true); W.W.Light(pc, pc.Mid, false);
                made.Add(new WoodFire_.P { piece = pc, at0 = pc.Mid });
            }
            yield return Seconds(4f);
            int burn = 0; foreach (var m in made) if (m.piece.AnyBurning) burn++;
            Log($"4: the test fire: {burn} of {made.Count} sticks burning at {F.x:0},{F.z:0}");
            /* SWARM-5: the fire role runs to the site; the site is this fire (as in the siege), not him */
            rig.SetSite(F); rig.FollowPlayer = false; rig.Target = F; yield return Frames(3);
            int d0 = life.Drags; rig.SpawnGroup(F + new Vector3(32f, 0f, 2f), Vector3.left, 12, SwarmRig.Shape.Clump);
            bool dShot = false; float tf = Time.time;
            float trT = 0f;
            while (Time.time - tf < 26f) { if (Time.time - trT > 4f) { trT = Time.time; int[] rc = new int[3]; var md = new System.Collections.Generic.Dictionary<string, int>(); float nd = 999f; for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; rc[life.RoleOf(k)]++; string mk = rig.Doing[k] + "/L" + rig.Look[k]; md[mk] = md.TryGetValue(mk, out var c) ? c + 1 : 1; nd = Mathf.Min(nd, Flat(rig.Pos[k] - F)); } Log($"4 trace t {Time.time - tf:0}: roles fire/wall/guard {rc[0]}/{rc[1]}/{rc[2]}; {string.Join(" ", md)}; nearest to the fire {nd:0.0} m; target {rig.Target.x:0},{rig.Target.z:0}"); }
                if (!dShot && life.Drags > d0) { dShot = true; yield return Seconds(1.2f); yield return Shot("b4_drag_side", F + new Vector3(-2f, 3.5f, -7f), F + Vector3.up * 0.3f); } yield return null; }
            int moved = 0; float far = 0f; foreach (var m in made) { float d = Vector3.Distance(m.piece.Mid, m.at0); if (d > 1.5f) moved++; far = Mathf.Max(far, d); }
            int burnNow = 0; foreach (var m in made) if (m.piece.AnyBurning || m.piece.AnyHot) burnNow++;
            Check(life.Drags - d0 > 0 && moved > 0, $"4: biters at the fire: {life.Drags - d0} drags; {moved} of {made.Count} sticks moved over 1.5 m (farthest {far:0.0} m); hot now {burnNow}");
            yield return Shot("b4b_after", F + new Vector3(-3f, 6f, -9f), F);
            rig.SetSite(host.StartPoint); rig.FollowPlayer = true;

            // ===== 5. gnawing the wall row =====
            rig.Clear(); Log($"5: wall cells already down from the earlier steps: {MendWalls()} (mended)"); var start = OnGround(rig, 0f, -8f); pl.Place(start + Vector3.up * 0.1f, 180f); yield return Frames(10);
            // the test row is 40 m with open ends: most go round (the design: round if shorter). For the gnaw check close the ends, so the
            // row spans the field and gnawing through is the only way
            var openB = rig.Blocked; rig.Blocked = (x, z) => (Mathf.Abs(x) > 19.6f && z > -16.6f && z < -15.4f) || (openB != null && openB(x, z)); rig.ReadGround();
            {   // 5a (SWARM-3): the row is 1.4 m, under the climb height: they go over it and gnaw nothing
                int cl = rig.Climbs, gz = life.Gnaws, bz = Broken(); rig.SpawnGroup(OnGround(rig, 0f, -45f), Vector3.forward, 10, SwarmRig.Shape.Clump);
                float tc = Time.time; int over = 0; while (Time.time - tc < 30f && over < 10) { over = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Pos[k].z > -15f) over++; yield return null; }
                Check(over == 10 && rig.Climbs - cl >= 10 && life.Gnaws == gz && Broken() == bz, $"5a: the wall row, climb height {rig.settings.climbWallM:0.0} m: {over} of 10 over in {Time.time - tc:0.0} s, climbs {rig.Climbs - cl} ({rig.settings.climbWallS:0.0} s each), gnawed {life.Gnaws - gz} frames, broken {Broken() - bz}");
                rig.Clear(); yield return Frames(3);
            }
            float climb0 = rig.settings.climbWallM; rig.settings.climbWallM = 0f; yield return Frames(3); // too high to climb: now they must gnaw
            int g0 = life.Gnaws; int broken0 = Broken(); rig.SpawnGroup(OnGround(rig, 0f, -45f), Vector3.forward, 10, SwarmRig.Shape.Clump);
            float tg = Time.time, firstBreak = -1f; bool gShot = false; var crossX = new List<float>(); var lastZ = new Dictionary<int, float>();
            { var cells = Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None); Log($"5: {cells.Length} wall cells; first bounds {(cells.Length > 0 ? cells[0].Bounds.ToString() : "-")}"); }
            Log($"5: wall at (0,-16) {rig.WallAt(new Vector3(0f, start.y, -16f))}, at (0.5,-16) {rig.WallAt(new Vector3(0.5f, start.y, -16f))}, at (0,-15.6) {rig.WallAt(new Vector3(0f, start.y, -15.6f))}, at (0,-16.4) {rig.WallAt(new Vector3(0f, start.y, -16.4f))}");
            while (Time.time - tg < 30f)
            {
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float z = rig.Pos[k].z; if (lastZ.TryGetValue(k, out float lz) && lz <= -16f && z > -16f) crossX.Add(rig.Pos[k].x); lastZ[k] = z; }
                if (firstBreak < 0f && Broken() > broken0) firstBreak = Time.time - tg;
                if (!gShot && life.Gnaws - g0 > 30)
                {
                    Vector3 gm = Vector3.zero; int gn = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Pos[k].z < -16f && rig.Pos[k].z > -19f && Mathf.Abs(rig.Pos[k].x) < 19f) { gm += rig.Pos[k]; gn++; }
                    if (gn > 0) { gShot = true; gm /= gn; yield return Shot("b5_gnaw_side", gm + new Vector3(3.5f, 2.6f, -5.5f), gm + Vector3.up * 0.5f); Log($"5: still from the gnawers' side: {gn} at the wall round x {gm.x:0.0}"); }
                }
                if (firstBreak >= 0f && Time.time - tg > firstBreak + 4f) break;
                yield return null;
            }
            rig.settings.climbWallM = climb0; rig.Blocked = openB; rig.ReadGround();
            int through = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Pos[k].z > -15f) through++;
            Log($"5: crossed z=-16 at x: {string.Join(", ", crossX.ConvertAll(x => x.ToString("0.0")))}");
            Check(life.Gnaws - g0 > 0 && Broken() > broken0, $"5: the wall row (ends closed, climbing off): gnawed {life.Gnaws - g0} frames, cells broken {Broken() - broken0}, first after {firstBreak:0.0} s; {through} of {rig.Alive} through");

            // ===== 6. ledges and pockets: a ring of 120, none left unreachable =====
            rig.Clear(); yield return Frames(3);
            for (int i = 0; i < 120; i++) { float a = Random.value * 360f, r = 40f + Random.value * 25f; var p = start + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * r; if (!host.Ground.Contains(p.x, p.z)) continue; p.y = host.Ground.SurfaceHeight(p.x, p.z); rig.Spawn(p, a + 180f); }
            int maxStuck = 0; float ts = Time.time; while (Time.time - ts < 25f) { maxStuck = Mathf.Max(maxStuck, Time.time - ts > 2f ? rig.StuckNow : 0); yield return null; }
            int atMe = 0, plate = 0; for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; if ((rig.Pos[k] - pl.transform.position).magnitude < 6f) atMe++; if (SwarmHost.Where(rig.Pos[k]) == "the plateau") plate++; }
            Check(rig.StuckNow == 0, $"6: ledges: {rig.Alive} alive after 25 s, at the player {atMe}, still on the plateau {plate}, unreachable now {rig.StuckNow} (most at once {maxStuck})");
            Log($"6: one flow rebuild {rig.FlowMs:0.00} ms in all, spread so the most one frame spent was {rig.FlowSliceMs:0.00} ms; swarm cpu this frame {rig.UpdateMs:0.00} ms");

            // ===== 7. tracks and scrap =====
            Log($"7: footprints stamped {life.Footprints}; scraps dropped {life.ScrapsDropped}, lying {life.ScrapsLying}");
            GameObject sc = null; foreach (Transform c in rig.transform) if (c.name.StartsWith("scrap")) { sc = c.gameObject; break; }
            if (sc) { rig.Clear(); int tk0 = life.ScrapsTaken; pl.Place(sc.transform.position + Vector3.up * 0.1f, 0f); yield return Seconds(1f); Check(life.ScrapsTaken > tk0, $"7: walking over a scrap took it into the pack ({life.ScrapsTaken - tk0})"); }
            else Log("7: no scrap lay about to walk over (chance per kill)");
            yield return Shot("b7_tracks", start + new Vector3(0f, 14f, -12f), start + new Vector3(0f, 0f, -20f));

            // ===== heard =====
            foreach (var id in new[] { "machine_die_01", "swarm_legs_loop_01", "swarm_bed_loop_02", "wall_smash_wood_03", "stone_clack_01", "bullet_hit_01" }) Log($"heard: {id} {(Resources.Load<AudioClip>("Sfx/" + id) ? "clip found (unjudged placeholder)" : "MISSING")}");
            rig.Clear();
            if (slp) yield return Sleeper(rig, slp, W, cb, life);
            yield return Breaker(rig, cb);
            yield return TwoSleepers(rig);
            yield return SlopeCharge(rig); yield return TreeCharge(rig); yield return SwarmDeath(rig); yield return DeathLoop(rig);
        }

        // F. SIEGE-DEATH (Lead 12-20, Coder 2's joined scene): three deaths in a row to a breaker, two sleepers, the wake spot 35 m from
        // both. At each death the breaker is alive; when he goes down the breaker and the swarm lose him; after the wake the breaker
        // goes back to the lit fire and does not wind up on him; one cause, one line (no "you froze" for a breaker death)
        // G. CORE-DROP (Lead 12-20): three deaths in a row while carrying the core, 30+ swarm and a breaker alive: the core lies where he
        // fell (one core, never two or none), the swarm gathers on it, he wakes away from it and takes it again (hold F); then one
        // death NOT carrying, the swarm alive (F ran on an empty field)
        static IEnumerator CoreDrop(SwarmRig rig)
        {
            var slp = Object.FindAnyObjectByType<SwarmSleeper>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var host = rig.Host; var pl = host.Player; var fc = host.Camera;
            if (!slp || !cb) { Check(false, "G: no sleeper or no cold body"); yield break; }
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject);
            slp.enabled = true; slp.Refreeze(); slp.Arm(); slp.GateFaceC = slp.settings.fullC; yield return Frames(5); slp.GateThaw(); yield return Frames(3);
            var fs = slp.FireSpot; var fw = slp.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
            var wake = OnGround(rig, fs.x - side.x * 55f + fw.x * 10f, fs.z - side.z * 55f + fw.z * 10f);
            var oldWake = cb.WakeAt; cb.WakeAt = () => (wake, 0f);
            holdCold = false; holdHealth = false; cb.Hold = false; cb.Warmth = 100f; cb.Health = 100f;
            var sp = OnGround(rig, fs.x + side.x * 30f, fs.z + side.z * 30f); rig.SpawnGroup(sp, fs - sp, 36, SwarmRig.Shape.Clump); yield return Frames(3);
            Log($"G: the sleeper thawed {slp.Thawed}; swarm alive {rig.Alive}; the wake spot {Flat(wake - fs):0} m from the fire spot");
            SwarmBreaker br = null; int clean = 0; var notes = new List<string>();
            for (int round = 1; round <= 4; round++)
            {
                bool carry = round <= 3;
                if (carry)
                {
                    // he takes the core (hold F, aimed): health held while he does (the swarm may be on it)
                    var cp = slp.CorePos; var away = cp - fs; away.y = 0f; var from = round == 1 ? fs : cp - (away.sqrMagnitude > 0.01f ? away.normalized : fw) * 1.0f;
                    if (round == 1) from = cp + fw * 1.0f;
                    from = OnGround(rig, from.x, from.z); var face = cp - from; face.y = 0f; pl.Place(from + Vector3.up * 0.1f, Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg);
                    cb.Hold = true; // the swarm sits on the core: the gate tests the take, not the fight through them
                    yield return GateInput.LookAt(fc, cp); SwarmSleeper.GateTake = true; float tt = Time.time;
                    while (!slp.Taken && Time.time - tt < 8f) { cb.Health = 100f; cb.Warmth = 100f; yield return null; }
                    SwarmSleeper.GateTake = false; cb.Hold = false;
                    bool one = slp.Taken && slp.CarriedShown && !slp.CoreShown && !slp.Dropped;
                    if (!one) { notes.Add($"round {round}: the take failed (taken {slp.Taken}, on his back {slp.CarriedShown}, core shown {slp.CoreShown}, dropped {slp.Dropped})"); break; }
                    // he walks off with it; a breaker 14 m ahead; weak
                    var go = OnGround(rig, cp.x - side.x * 25f, cp.z - side.z * 25f); pl.Place(go + Vector3.up * 0.1f, 0f); yield return Frames(2);
                    if (!br || br.Now == SwarmBreaker.State.Dead) { var bp = OnGround(rig, go.x - side.x * 14f, go.z - side.z * 14f); br = SwarmBreaker.Make(bp, go - bp); }
                }
                else
                {   // not carrying: he walks into the swarm gathered on the dropped core
                    var cp = slp.CorePos; var go = OnGround(rig, cp.x - side.x * 6f, cp.z - side.z * 6f); pl.Place(go + Vector3.up * 0.1f, 0f); yield return Frames(2);
                }
                cb.Health = 30f; int d0 = cb.Deaths; float t = Time.time;
                while (!cb.Dying && Time.time - t < 40f) { cb.Warmth = 100f; yield return null; }
                bool died = cb.Dying; bool brAlive = br && br.Now != SwarmBreaker.State.Dead; var fell = pl.transform.position; int alive = rig.Alive;
                yield return Frames(3);
                bool dropped = !carry || (slp.Dropped && !slp.Taken && !slp.CarriedShown && slp.CoreShown && Flat(slp.CorePos - fell) < 2.5f);
                bool targetOk = slp.Dropped && Flat(rig.Target - slp.DropAt) < 1f && !rig.FollowPlayer; int chasers = rig.Chasers;
                t = Time.time; while (cb.Deaths == d0 && Time.time - t < 10f) yield return null;
                float wokeAt = Time.time; var woke = pl.transform.position; bool woken = cb.Deaths == d0 + 1;
                int near0 = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - slp.DropAt) < 15f) near0++;
                bool wound = false;
                while (Time.time - wokeAt < 14f) { cb.Warmth = 100f; if (br && (br.Now == SwarmBreaker.State.WindUp || br.Now == SwarmBreaker.State.Charge)) wound = true; yield return null; }
                int near1 = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - slp.DropAt) < 15f) near1++;
                bool safe = !cb.Dying && cb.Deaths == d0 + 1 && !wound && rig.Chasers == 0 && !slp.Taken && slp.Dropped && slp.CoreShown && !slp.CarriedShown;
                bool ok = died && (!carry || brAlive) && alive >= 30 && dropped && targetOk && chasers == 0 && woken && safe && (!carry || near1 >= near0);
                if (ok) clean++;
                Log($"G round {round} ({(carry ? "carrying" : "NOT carrying")}): died {died} (cause \"{cb.Cause}\"), swarm alive {alive}, breaker alive {brAlive}; the core on the snow {dropped} ({Flat(slp.CorePos - fell):0.0} m from the fall), one core (on back {slp.CarriedShown}, shown {slp.CoreShown}); the swarm's target the core {targetOk}, chasing at the fall {chasers}; woke {woken} {Flat(woke - slp.DropAt):0} m from the core; the next 14 s: deaths {cb.Deaths - d0}, wound up {wound}, chasing {rig.Chasers}, by the core {near0} -> {near1}");
                if (!ok) notes.Add($"round {round} not clean");
            }
            Check(clean == 4, $"G: core dropped at a death: {clean} of 4 rounds clean (3 carrying, 1 not){(notes.Count > 0 ? "; " + string.Join("; ", notes) : "")}");
            {   // the dropped core seen: nothing in front of the camera (the swarm, the breaker and he cleared away), day and night, 10 m and 30 m
                if (br) Object.Destroy(br.gameObject); br = null; rig.Clear(); var away = OnGround(rig, slp.DropAt.x + side.x * 45f, slp.DropAt.z + side.z * 45f); pl.Place(away + Vector3.up * 0.1f, 0f);
                yield return Frames(10); var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); float keepT = one && one.Clock != null ? one.Clock.T : 0f;
                foreach (var night in new[] { false, true })
                {
                    if (night && one && one.Clock != null) { var ds = one.DaySettings.clock; one.Clock.Set(GE.Survival.One.DayClock.DayS(ds) + GE.Survival.One.DayClock.NightS(ds) * 0.5f); yield return Frames(20); }
                    foreach (var m in new[] { 10f, 30f })
                    {
                        var e = OnGround(rig, slp.DropAt.x - side.x * m, slp.DropAt.z - side.z * m) + Vector3.up * 1.7f;
                        yield return Shot($"g_core_{(night ? "night" : "day")}_{m:00}m", e, slp.DropAt + Vector3.up * 0.3f);
                    }
                }
                if (one && one.Clock != null) one.Clock.Set(keepT);
                Log($"G core stills: dropped {slp.Dropped}, shown {slp.CoreShown}, at {slp.CorePos.x:0.0},{slp.CorePos.z:0.0}");
            }
            cb.WakeAt = oldWake; holdCold = true; cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; slp.GateFaceC = -1f; slp.Refreeze();
            if (br) Object.Destroy(br.gameObject); rig.Clear(); yield return Frames(2);
        }

        // ===================== SWARM-2 (Lead 12-20): in the joined siege scene (Coder 2's Survival_SiegePlay, read only) =====================
        //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.SiegeTwo -logFile <log>
        // T: the player first (reach + hold), the swarm and a breaker; H: the thaw stops with the fire; S: 200 bodies, he stands behind each
        // sleeper, none stuck after 20 s (SWARM_OLD_MOVE=1 runs S with the movement before the fix, to show the cause)
        const string SiegeScene = "Assets/_Survival/Loop/Siege/Scenes/Survival_SiegePlay.unity";
        public static void SiegeTwo()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunSiege()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(Dir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static SwarmSleeper Named(string start) { foreach (var s in Object.FindObjectsByType<SwarmSleeper>(FindObjectsSortMode.None)) if (s.name.StartsWith(start)) return s; return null; }
        static IEnumerator RunSiege()
        {
            float t = Time.time; SwarmRig rig = null;
            while (Time.time - t < 30f) { rig = R; if (rig && rig.Host != null && rig.Host.Ready && rig.Host.Player && SwarmSleeper.All.Count >= 2) break; yield return null; }
            if (!rig || SwarmSleeper.All.Count < 2) { Check(false, "S0: the siege scene did not come up (rig, host, two sleepers)"); yield break; }
            yield return Seconds(2f);
            var A = Named("Sleeper A"); var B = Named("Sleeper B"); if (!A || !B) { Check(false, "S0: no sleeper A or B"); yield break; }
            foreach (var s in new[] { A, B }) { s.enabled = true; s.Arm(); s.GateLit = 0; }
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Clock != null) one.Clock.Set(GE.Survival.One.DayClock.DayS(one.DaySettings.clock) * 0.25f); // by day
            Log($"S0: siege scene up; A at {A.transform.position.x:0},{A.transform.position.z:0}, B at {B.transform.position.x:0},{B.transform.position.z:0}; old move {System.Environment.GetEnvironmentVariable("SWARM_OLD_MOVE") == "1"}");
            string only = System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") ?? "";
            if (int.TryParse(System.Environment.GetEnvironmentVariable("SWARM_RELAX") ?? "", out int rp) && rp > 0) { SwarmRig.RelaxPasses = rp; Log($"S0: relax passes {rp}"); }
            if (only == "" || only.Contains("T")) yield return Targeting(rig, A, B);
            if (only == "" || only.Contains("H")) yield return ThawFire(rig, A, B);
            if (only == "" || only.Contains("S")) yield return Stuck(rig, A, B);
            if (only == "" || only.Contains("M")) yield return MoveOne(rig);
            if (only == "" || only.Contains("R")) yield return ScrapIds(rig);
            if (only == "" || only.Contains("P")) yield return Tickets(rig, A, B);
            if (only == "" || only.Contains("C")) yield return ClimbWalls(rig, A, B);
        }
        // ---- C: SWARM-3, a wall one piece high they climb over (slowed); two pieces high they go round or gnaw; him up on a 2-high block ----
        // gate C (SWARM-3c): bodies not climbing whose middle is inside one of these pieces (body-frames), and how deep the shell came in
        static int InsideNow(SwarmRig rig, List<GameObject> made, int from, ref float shellMin)
        {
            int n = 0; float up = rig.BodyM.y * 0.5f;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || rig.Climbing(k)) continue; var c = rig.Pos[k] + Vector3.up * up;
                for (int i = from; i < made.Count; i++)
                {
                    if (!made[i]) continue; var wc = made[i].GetComponent<SwarmWallCell>(); if (wc == null || wc.Down) continue; var col = made[i].GetComponent<Collider>(); if (!col) continue;
                    var cp = col.ClosestPoint(c); var d = c - cp; d.y = 0f; float dl = d.magnitude; if ((cp - c).sqrMagnitude < 1e-8f) { n++; shellMin = 0f; break; }
                    if (Mathf.Abs(cp.y - c.y) < up && dl < shellMin) shellMin = dl;
                }
            }
            return n;
        }
        static GameObject Piece(Vector3 foot, Vector3 fwd, int level, string name)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name;
            go.transform.SetPositionAndRotation(foot + Vector3.up * (0.6f + 1.2f * level), Quaternion.LookRotation(fwd)); go.transform.localScale = new Vector3(1f, 1.2f, 0.3f);
            go.AddComponent<SwarmWallCell>(); return go;
        }
        static IEnumerator ClimbWalls(SwarmRig rig, SwarmSleeper A, SwarmSleeper B)
        {
            var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var RS = rig.settings;
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(2);
            Lead(rig, B, A); yield return Seconds(1f);
            var fs = B.FireSpot; var fw = B.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
            if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; }
            bool clips = Resources.Load<AudioClip>("Sfx/swarm_scrabble_wood_01") && Resources.Load<AudioClip>("Sfx/swarm_scrabble_wood_02") && Resources.Load<AudioClip>("Sfx/swarm_scrabble_wood_03");
            Log($"C: body x{RS.size:0.00}: {rig.BodyM.x:0.00} long, back at {rig.BellyM + rig.BodyM.z:0.00} m; a piece 1.2 m; climbs walls up to {RS.climbWallM:0.0} m in {RS.climbWallS:0.0} s (flow cost {RS.climbWallCost} cells, gnaw {RS.wallCost})");
            var made = new List<GameObject>();
            void Gone() { foreach (var g in made) if (g) Object.Destroy(g); made.Clear(); BreakCells.Changed(); }
            float SideOf(Vector3 p, Vector3 me) => Vector3.Dot(p - me, side);

            // C1: a row of 20 pieces one high, 4 m in front of him (across the line from them); 10 come from 18 m the far side.
            // C1 at 1.2 m (a SwarmWallCell), C1b at 1.0 m (the real wood fence's height). SWARM-3b: they spread along it (a busy cell)
            var me = OnGround(rig, fs.x + side.x * 9f + fw.x * 3f, fs.z + side.z * 9f + fw.z * 3f);
            pl.Place(me + Vector3.up * 0.1f, Quaternion.LookRotation(side).eulerAngles.y); yield return Frames(3); me = pl.transform.position;
            var sp = OnGround(rig, me.x + side.x * 18f, me.z + side.z * 18f);
            bool s3 = false; int c0 = 0, g0 = 0; float t = 0f;
            foreach (float ph in new[] { 1.2f, 1.0f })
            {
                string tag = ph > 1.1f ? "C1" : "C1b", fn = ph > 1.1f ? "c1" : "c1b_1m";
                for (int i = 0; i < 20; i++) { var go = Piece(OnGround(rig, me.x + side.x * 4f + fw.x * (i - 9.5f), me.z + side.z * 4f + fw.z * (i - 9.5f)), side, 0, "GateLow" + i); go.transform.localScale = ph > 1.1f ? new Vector3(1f, ph, 0.3f) : new Vector3(0.95f, ph, 0.33f); /* C1b: the real fence, 0.95 m planks 0.33 m across, 5 cm seams */ go.transform.position += Vector3.up * (ph - 1.2f) * 0.5f; made.Add(go); }
                Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(3);
                c0 = rig.Climbs; g0 = life.Gnaws; int cd0 = rig.ClimbsDone, a0 = rig.ClimbAims; rig.ClimbSMin = 99f; rig.ClimbSMax = 0f;
                rig.SpawnGroup(sp, me - sp, 10, SwarmRig.Shape.Clump);
                int from1 = made.Count - 20, inside1 = 0; float shell1 = 99f;
                t = Time.time; bool s1 = false, s2 = false; int through = 0, mostAtOnce = 0; float firstOver = -1f; var places = new HashSet<int>(); var seen = new bool[SwarmRig.Max];
                while (Time.time - t < 20f)
                {
                    int climbing = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climbing(k)) { climbing++; if (!seen[k]) { seen[k] = true; places.Add(Mathf.RoundToInt(Vector3.Dot(rig.Pos[k] - me, fw))); } } else if (k < seen.Length) seen[k] = false;
                    mostAtOnce = Mathf.Max(mostAtOnce, climbing); inside1 += InsideNow(rig, made, from1, ref shell1);
                    if (climbing >= 3 && !s1) { s1 = true; var ct = host.Camera.transform; yield return Shot($"{fn}_his_camera_climb", ct.position, me + side * 4f + Vector3.up * 0.6f); }
                    if (s1 && !s2 && climbing >= 2) { s2 = true; var wallMid = me + side * 4f; yield return Shot($"{fn}_side_eye_level_climb", wallMid + side * -2.5f + fw * 7f + Vector3.up * 1.7f, wallMid + Vector3.up * 0.6f); }
                    if (firstOver < 0f && rig.ClimbsDone - cd0 > 0) firstOver = Time.time - t;
                    yield return null;
                }
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && SideOf(rig.Pos[k], me) < 3.6f) through++;
                int alive1 = rig.Alive, climbs1 = rig.Climbs - c0, done1 = rig.ClimbsDone - cd0, gn1 = life.Gnaws - g0; int down1 = 0; foreach (var g in made) if (g && g.GetComponent<SwarmWallCell>().Down) down1++;
                Check(climbs1 > 0 && done1 > 0 && through >= alive1 / 2 && rig.ClimbSMin > RS.climbWallS * 0.9f && rig.ClimbSMax < RS.climbWallS * 1.2f && clips && places.Count >= 4 && mostAtOnce >= 2 && inside1 == 0 && shell1 >= rig.BodyM.x * 0.5f - 0.05f,
                    $"{tag}: a fence one piece high (20 pieces, {ph:0.0} m) between him and 10: climbs started {climbs1}, over {done1}, first over after {firstOver:0.0} s; went over at {places.Count} places along it (1 m apart: {string.Join(" ", places)}), most on it at once {mostAtOnce}, sent to a free place {rig.ClimbAims - a0}; one climb took {rig.ClimbSMin:0.00}-{rig.ClimbSMax:0.00} s (slider {RS.climbWallS:0.0}); on his side now {through} of {alive1}; gnaw frames {gn1}, pieces down {down1}; clips swarm_scrabble_wood_01..03 {clips}; stills {s1}/{s2}; not climbing and inside a piece {inside1} body-frames, nearest shell to a piece {shell1:0.00} m (half width {rig.BodyM.x * 0.5f:0.00}); pushed out {rig.WallPushes}");
                Gone(); rig.Clear(); yield return Frames(3);
            }
            // C2: a row of 10 two high (stacked), ends open, 4 m in front of him: no climbs; round the ends (or gnaw)
            for (int i = 0; i < 10; i++) for (int lv = 0; lv < 2; lv++) made.Add(Piece(OnGround(rig, me.x + side.x * 4f + fw.x * (i - 4.5f), me.z + side.z * 4f + fw.z * (i - 4.5f)), side, lv, $"GateHigh{i}_{lv}"));
            Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(3);
            c0 = rig.Climbs; g0 = life.Gnaws; rig.SpawnGroup(sp, me - sp, 10, SwarmRig.Shape.Clump); t = Time.time; float reachT = -1f; float nearMin = 99f;
            while (Time.time - t < 22f)
            {
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float d = Flat(rig.Pos[k] - me); if (SideOf(rig.Pos[k], me) < 3.6f) nearMin = Mathf.Min(nearMin, d); }
                if (reachT < 0f && nearMin < 4f) reachT = Time.time - t;
                if (!s3 && Time.time - t > 9f) { s3 = true; var wallMid = me + side * 4f; yield return Shot("c2_side_eye_level_two_high", wallMid + side * -1.5f + fw * 9f + Vector3.up * 1.7f, wallMid + side * 3f + Vector3.up * 0.6f); }
                yield return null;
            }
            int down2 = 0; foreach (var g in made) if (g && g.GetComponent<SwarmWallCell>().Down) down2++;
            Check(rig.Climbs - c0 == 0 && reachT >= 0f, $"C2: a fence two pieces high (10 x 2, 2.4 m, ends open): climbs {rig.Climbs - c0}; came round to him (on his side within 4 m) after {reachT:0.0} s (nearest {nearMin:0.0} m); gnaw frames {life.Gnaws - g0}, pieces down {down2}");
            Gone(); rig.Clear(); yield return Frames(3);

            // C3: him up on a block two pieces high (3 x 3 stacks, 2.4 m): none climbs up, no bite reaches him; they surround it
            var bc = OnGround(rig, me.x, me.z);
            for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++) for (int lv = 0; lv < 2; lv++)
                    {
                        var go = Piece(OnGround(rig, bc.x + side.x * x + fw.x * z, bc.z + side.z * x + fw.z * z), side, lv, $"GateBlock{x}{z}{lv}"); go.transform.localScale = new Vector3(1f, 1.2f, 1f); made.Add(go);
                    }
            Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(2);
            pl.Teleport(bc + Vector3.up * 2.55f, Quaternion.LookRotation(side).eulerAngles.y); yield return Seconds(0.8f); /* Place snaps to the ground under the block */
            float hy0 = pl.transform.position.y - bc.y;
            c0 = rig.Climbs; g0 = life.Gnaws; int b0 = life.Bites; rig.SpawnGroup(sp, me - sp, 10, SwarmRig.Shape.Clump); t = Time.time;
            float firstDown = -1f; int bitesStanding = 0, climbsStanding = 0, round4Max = 0; bool s4 = false, s5 = false; float hyMin = 99f;
            while (Time.time - t < 25f)
            {
                bool standing = true; foreach (var g in made) if (g && g.GetComponent<SwarmWallCell>().Down) standing = false;
                if (!standing && firstDown < 0f) { firstDown = Time.time - t; bitesStanding = life.Bites - b0; climbsStanding = rig.Climbs - c0; }
                hyMin = Mathf.Min(hyMin, pl.transform.position.y - bc.y);
                int round = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - bc) < 4f) round++; round4Max = Mathf.Max(round4Max, round);
                if (!s4 && Time.time - t > 8f) { s4 = true; var ct = host.Camera.transform; yield return Shot("c3_his_camera_on_the_block", ct.position, bc + side * 4f); }
                if (!s5 && Time.time - t > 8.5f) { s5 = true; yield return Shot("c3_side_eye_level_block", bc + side * -7f + fw * 3f + Vector3.up * 1.7f, bc + Vector3.up * 1.4f); }
                yield return null;
            }
            if (firstDown < 0f) { bitesStanding = life.Bites - b0; climbsStanding = rig.Climbs - c0; }
            Check(hy0 > 2f && bitesStanding == 0 && climbsStanding == 0 && round4Max >= 5,
                $"C3: him up on a block two pieces high (he stood {hy0:0.00} m up, lowest {hyMin:0.00}): while it all stood: climbs {climbsStanding}, bites {bitesStanding}; round the block (within 4 m) at most {round4Max} of 10; first piece gnawed down {(firstDown < 0f ? "never (25 s)" : $"after {firstDown:0.0} s")}; after: climbs {rig.Climbs - c0}, bites {life.Bites - b0}; gnaw frames {life.Gnaws - g0}");
            Gone(); rig.Clear(); pl.Place(me + Vector3.up * 0.1f, 0f); yield return Frames(3);

            // C4 (Lead 12-19: a pen 3 high was never gnawed): him inside a pen of 1.0 m pieces 3 high (7 x 7 m, no gap); 10 come.
            // The top is out of their reach, so they gnaw the lowest piece; a piece left hanging blocks nothing (they walk under it)
            var pc = OnGround(rig, me.x, me.z); int made0 = made.Count;
            for (int x = -3; x <= 3; x++) for (int z = -3; z <= 3; z++)
                {
                    if (Mathf.Abs(x) != 3 && Mathf.Abs(z) != 3) continue;
                    var foot = OnGround(rig, pc.x + side.x * x + fw.x * z, pc.z + side.z * x + fw.z * z); var face = Mathf.Abs(x) == 3 ? side : fw;
                    for (int lv = 0; lv < 3; lv++)
                    {
                        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = $"GatePen{x}{z}{lv}";
                        go.transform.SetPositionAndRotation(foot + Vector3.up * (0.5f + 1.0f * lv), Quaternion.LookRotation(face)); go.transform.localScale = new Vector3(1f, 1.0f, 0.3f);
                        go.AddComponent<SwarmWallCell>(); made.Add(go);
                    }
                }
            Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(3);
            pl.Place(pc + Vector3.up * 0.1f, Quaternion.LookRotation(side).eulerAngles.y); yield return Frames(3);
            c0 = rig.Climbs; g0 = life.Gnaws; int b4 = life.Bites; rig.SpawnGroup(sp, pc - sp, 10, SwarmRig.Shape.Clump); t = Time.time;
            float down4 = -1f, inside4 = -1f, bite4 = -1f; bool s6 = false; int in4 = 0; float shell4 = 99f;
            while (Time.time - t < 45f && bite4 < 0f)
            {
                int dn = 0; for (int i = made0; i < made.Count; i++) if (made[i] && made[i].GetComponent<SwarmWallCell>().Down) dn++;
                if (dn > 0 && down4 < 0f) down4 = Time.time - t;
                if (inside4 < 0f) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - pc) < 2.4f) { inside4 = Time.time - t; break; }
                if (life.Bites > b4 && bite4 < 0f) bite4 = Time.time - t;
                in4 += InsideNow(rig, made, made0, ref shell4);
                if (!s6 && down4 >= 0f) { s6 = true; yield return Shot("c4_side_eye_level_pen_gnawed", pc + side * 8f + fw * 4f + Vector3.up * 1.7f, pc + side * 3f + Vector3.up * 1f); }
                yield return null;
            }
            int dnEnd = 0, hanging = 0; for (int i = made0; i < made.Count; i++) if (made[i]) { var wc = made[i].GetComponent<SwarmWallCell>(); if (wc.Down) dnEnd++; else if (wc.Bounds.min.y > OnGround(rig, wc.Bounds.center.x, wc.Bounds.center.z).y + 0.5f) { bool held = false; for (int j = made0; j < made.Count; j++) if (j != i && made[j] && !made[j].GetComponent<SwarmWallCell>().Down) { var ob = made[j].GetComponent<SwarmWallCell>().Bounds; if (Mathf.Abs(ob.max.y - wc.Bounds.min.y) < 0.15f && Flat(ob.center - wc.Bounds.center) < 0.5f) held = true; } if (!held) hanging++; } }
            yield return Shot("c4_side_eye_level_pen_end", pc + side * 8f + fw * 4f + Vector3.up * 1.7f, pc + side * 3f + Vector3.up * 1f);
            Check(life.Gnaws - g0 > 0 && down4 >= 0f && inside4 >= 0f && hanging == 0 && in4 == 0,
                $"C4: him in a pen three pieces high (1.0 m pieces, 3.0 m, 7 x 7, no gap): gnaw frames {life.Gnaws - g0}; first piece down {(down4 < 0f ? "never" : $"after {down4:0.0} s")}; pieces down {dnEnd}; first body inside {(inside4 < 0f ? "never" : $"after {inside4:0.0} s")}; first bite {(bite4 < 0f ? "never" : $"after {bite4:0.0} s")} (45 s); climbs {rig.Climbs - c0}; broke with the one under them {life.CascadeBreaks}; left hanging {hanging}; not climbing and inside a piece {in4} body-frames (nearest shell {shell4:0.00} m)");
            Gone(); rig.Clear(); pl.Place(me + Vector3.up * 0.1f, 0f); yield return Frames(3);
        }
        // ---- M: MOVE-1, climb a 1 m ledge (refuse 2 m), dive both bindings on flat and in deep snow, the "no", dodge 5 breaker charges ----
        static GameObject Block(string name, Vector3 foot, Vector3 fwd, Vector3 size)
        {   // a grey gate block standing on the ground: its face toward -fwd, its top size.y above the foot
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name;
            go.transform.rotation = Quaternion.LookRotation(fwd); go.transform.localScale = new Vector3(size.x, size.y + 0.5f, size.z);
            go.transform.position = foot + Vector3.up * (size.y - (size.y + 0.5f) * 0.5f); return go;
        }
        static bool ClipFor(string id) { foreach (var c in Resources.LoadAll<AudioClip>("Sfx")) if (c.name.StartsWith(id)) return true; return false; }
        static IEnumerator Dbl(float gap) { yield return GateInput.Tap(UnityEngine.InputSystem.Key.Space); yield return Seconds(gap); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Space); }
        // ---- R: RAID-FIX-1, a machine's scrap goes in under its own id; the soldiers' cloth ("scrap", what the bench makes clothes of) stays as it was ----
        static IEnumerator ScrapIds(SwarmRig rig)
        {
            var pl = rig.Host.Player; var life = rig.GetComponent<SwarmLife>(); var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
            if (!inv || inv.Inv == null) { Check(false, "R: no pack in the scene"); yield break; }
            rig.Clear(); yield return Frames(2); var spot = FlatSpot(rig, rig.Host.StartPoint); pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Seconds(1f); var me = pl.transform.position; // where he really stands
            const string Cloth = "scrap"; string mine = SwarmLife.MachineScrap; float ch0 = life.settings.scrapChance; life.settings.scrapChance = 1f;
            inv.Inv.Add(Cloth, Cloth); int c0 = inv.Inv.CountOf(Cloth), m0 = inv.Inv.CountOf(mine), t0k = life.ScrapsTaken, d0 = life.ScrapsDropped;
            var fell = new List<Vector3>(); // the swarm keeps bodies out from between him and the camera (3 m behind his back), so one dies further off: he goes over each
            for (int i = 0; i < 3; i++) { var p = OnGround(rig, me.x + (i - 1) * 0.5f, me.z + 0.5f); int k = rig.Spawn(p, 180f); yield return null; Log($"R: machine {i + 1} dies {Flat(rig.Pos[k] - pl.transform.position):0.00} m from him (he is {Flat(me - spot):0.00} m from the spot asked)"); fell.Add(rig.Pos[k]); rig.HitAgent(k, 999f, rig.Pos[k] + Vector3.up * 0.5f, false); }
            life.settings.scrapChance = ch0; foreach (var p in fell) { pl.Place(p + Vector3.up * 0.1f, 0f); yield return Seconds(0.3f); }
            int dropped = life.ScrapsDropped - d0, took = life.ScrapsTaken - t0k, m = inv.Inv.CountOf(mine) - m0, c = inv.Inv.CountOf(Cloth);
            Check(mine != Cloth && dropped == 3 && took == 3 && m == 3 && c == c0, $"R: 3 machines killed, he goes over each: scraps dropped {dropped}, taken {took}; pack: '{mine}' +{m}, cloth '{Cloth}' {c0} -> {c} (unchanged)");
            inv.PackShown = true; yield return Frames(3); var words = new List<string>(); foreach (var tx in Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsSortMode.None)) if (tx.isActiveAndEnabled && tx.text.Contains("scrap")) { words.Add(tx.text.Replace('\n', ' ')); Log($"R: '{tx.text}' is written by {tx.name} under {tx.transform.parent.name}"); }
            Check(inv.ShownName(mine) == "machine scrap" && words.Exists(w => w == "machine scrap" || w.StartsWith("machine scrap ")) && words.Exists(w => w == "cloth scrap" || w.StartsWith("cloth scrap ")) && !words.Exists(w => w.Contains("_")), $"R: the pack's words: {string.Join(" | ", words)} (no raw id)");
            inv.PackShown = false;
            inv.TakeOne(Cloth); while (inv.Inv.CountOf(mine) > m0) inv.TakeOne(mine);
        }
        static Vector3 FlatSpot(SwarmRig rig, Vector3 near)
        {   // the flattest ground within 30 m, away from the sleepers
            var g = rig.Host.Ground; Vector3 best = near; float bestD = 99f;
            for (float x = -30f; x <= 30f; x += 3f) for (float z = -30f; z <= 30f; z += 3f)
            {
                float px = near.x + x, pz = near.z + z; bool far = true; foreach (var s in SwarmSleeper.All) if (Flat(s.transform.position - new Vector3(px, 0f, pz)) < 14f) far = false; if (!far) continue;
                float h = g.SurfaceHeight(px, pz), d = 0f; for (int k = 0; k < 8; k++) { float a = k * 45f * Mathf.Deg2Rad; d = Mathf.Max(d, Mathf.Abs(g.SurfaceHeight(px + Mathf.Sin(a) * 5f, pz + Mathf.Cos(a) * 5f) - h)); }
                if (d < bestD) { bestD = d; best = new Vector3(px, h, pz); }
            }
            Log($"M: flat spot {best.x:0},{best.z:0}: rise within 5 m {bestD:0.00} m"); return best;
        }
        static IEnumerator MoveOne(SwarmRig rig)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var act = pl.GetComponent<GE.Survival.Move.MoveAct>(); var body = pl.GetComponent<GE.Survival.Move.MoveBody>();
            if (!act) { Check(false, "M0: the player has no MoveAct (MoveRig did not add it)"); yield break; }
            GateInput.Begin(); yield return Frames(3); rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject);
            foreach (var s in SwarmSleeper.All) { s.GateSetThaw(0f); s.GateLit = 0; }
            var M = act.settings; GE.Survival.Move.MoveAct.Heard.Clear(); var W = UnityEngine.InputSystem.Key.W;
            Log($"M0: Left Ctrl free (nothing else reads it: WalkerInput reads WASD/Shift/mouse); climb {M.climbMinM:0.00}-{M.climbMaxM:0.00} m in {M.climbS:0.0} s; dive {M.diveM:0.0} m, stamina {M.diveStamina:0}, get up {M.getUpS:0.0} s, double tap within {M.tapS:0.00} s");
            var spot = FlatSpot(rig, host.StartPoint); var fwd = Vector3.forward;

            // M1. climb a 1 m ledge, refuse a 2 m one, Space in the open does nothing
            foreach (float h in new[] { 1.0f, 2.0f })
            {
                body.ResetStamina(); pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Frames(2); yield return GateInput.LookAt(fc, spot + fwd * 12f + Vector3.up * 1.6f, 1.5f);
                var cf = fc.transform.forward; cf.y = 0f; cf.Normalize(); var bc = spot + cf * 2.6f; // along the way W walks (the camera's)
                var blk = Block($"gate ledge {h:0.0} m", OnGround(rig, bc.x, bc.z), cf, new Vector3(3f, h, 2.4f)); Physics.SyncTransforms();
                int c0 = act.Climbs, th0 = act.ClimbTooHigh; float y0 = pl.transform.position.y, st0 = body.StaminaSpent;
                GateInput.Hold(W, true); yield return Seconds(1.0f); var near = Flat(pl.transform.position - spot); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Space); GateInput.Hold(W, false);
                Log($"M1: {h:0.0} m: walked {near:0.00} m toward the face (face at 1.4 m), ledge: {act.LedgeNote}");
                bool busySeen = false, shot = false; float t = Time.time;
                while (Time.time - t < 2.5f) { if (act.Now == GE.Survival.Move.MoveAct.Act.Climb) { busySeen |= GE.Survival.Move.MoveAct.Busy; if (!shot && Time.time - t > 0.45f) { shot = true; yield return Shot($"m1_climb_{h:0}m", pl.transform.position + new Vector3(4.5f, 1.6f, 0.6f), pl.transform.position + Vector3.up * 1.1f); } } yield return null; }
                float rise = pl.transform.position.y - y0;
                if (h < 1.5f) Check(act.Climbs == c0 + 1 && Mathf.Abs(rise - h) < 0.2f && busySeen && body.StaminaSpent - st0 >= M.climbStamina - 0.5f && shot,
                    $"M1: a {h:0.0} m ledge: Space with W held climbed it: climbs {act.Climbs - c0}, rose {rise:0.00} m (ledge {act.LastRise:0.00}), busy (no shooting) {busySeen}, stamina spent {body.StaminaSpent - st0:0.0} (cost {M.climbStamina:0}); still {shot}");
                else { yield return Shot("m1b_refused_2m", pl.transform.position + new Vector3(4.5f, 1.8f, -1.5f), pl.transform.position + fwd * 1.5f + Vector3.up * 1f);
                    Check(act.Climbs == c0 && Mathf.Abs(rise) < 0.2f && act.ClimbTooHigh > th0, $"M1b: a {h:0.0} m wall: no climb (climbs {act.Climbs - c0}, rose {rise:0.00} m, seen as too high {act.ClimbTooHigh - th0})"); }
                Object.Destroy(blk); yield return Frames(2);
            }
            {   // Space in the open, one tap: nothing
                body.ResetStamina(); pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Frames(2); int d0 = act.Dives, c0 = act.Climbs, j0 = act.Jumps; var p0 = pl.transform.position;
                GateInput.Hold(W, true); yield return Seconds(0.3f); yield return GateInput.Tap(UnityEngine.InputSystem.Key.Space); yield return Seconds(0.8f); GateInput.Hold(W, false); yield return Seconds(0.3f);
                Check(act.Jumps == j0 + 1 && act.Dives == d0 && act.Climbs == c0 && act.Now == GE.Survival.Move.MoveAct.Act.None, $"M1c: one tap of Space in the open, walking: one jump (ANIM-3), no dive, no climb (jumps {act.Jumps - j0}, dives {act.Dives - d0}, climbs {act.Climbs - c0})");
            }

            // M2. dive each way on Left Ctrl (the only binding since ANIM-3), from a stand and on the walk, on the flat; M2c: double-tap Space never dives
            var keys = new[] { UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.A, UnityEngine.InputSystem.Key.S, UnityEngine.InputSystem.Key.D };
            var names = new[] { "forward", "left", "back", "right" };
            int good = 0, tries = 0; float minM = 99f, maxM = 0f, minProne = 99f; bool shotAir = false, shotProne = false; string bad = "";
            for (int b = 0; b < 2; b++) for (int i = 0; i < 4; i++)
            {
                body.ResetStamina(); pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Frames(3); yield return GateInput.LookAt(fc, spot + fwd * 12f + Vector3.up * 1.6f, 1.5f);
                var camF = fc.transform.forward; camF.y = 0f; camF.Normalize(); var camR = Vector3.Cross(Vector3.up, camF);
                var want = i == 0 ? camF : i == 1 ? -camR : i == 2 ? -camF : camR;
                int d0 = act.Dives; tries++;
                GateInput.Hold(keys[i], true); if (b == 0) yield return Seconds(0.5f); else yield return Frames(4);
                float st0 = body.Stamina; var p0 = pl.transform.position; // from the press: the walk-in is not the dive
                yield return GateInput.Tap(UnityEngine.InputSystem.Key.LeftCtrl);
                GateInput.Hold(keys[i], false);
                float t = Time.time; bool busy = false, proneSeen = false;
                while (act.Now != GE.Survival.Move.MoveAct.Act.None && Time.time - t < 3f)
                {
                    busy |= GE.Survival.Move.MoveAct.Busy; proneSeen |= act.Now == GE.Survival.Move.MoveAct.Act.Prone;
                    if (!shotAir && act.Now == GE.Survival.Move.MoveAct.Act.Dive && Time.time - t > 0.12f) { shotAir = true; yield return Shot("m2_dive_in_the_air", pl.transform.position + camR * 5f + Vector3.up * 1.4f - camF * 1f, pl.transform.position + Vector3.up * 0.6f); }
                    if (!shotProne && act.Now == GE.Survival.Move.MoveAct.Act.Prone && Time.time - t > 0.5f) { shotProne = true; yield return Shot("m2b_prone_snow_puff", pl.transform.position + camR * 3.5f + Vector3.up * 1.6f - camF * 2f, pl.transform.position + Vector3.up * 0.3f); }
                    yield return null;
                }
                // the cap is on the dive itself (LastDiveM)
                var mv = pl.transform.position - p0; mv.y = 0f; float along = Vector3.Dot(mv, want);
                bool ok = act.Dives == d0 + 1 && along > M.diveM * 0.75f && act.LastDiveM < M.diveM * 1.15f && busy && proneSeen && act.LastProneS >= M.getUpS - 0.05f && body.Stamina < st0;
                if (ok) good++; else bad += $" [{names[i]} {(b == 0 ? "walking" : "standing")}: dives {act.Dives - d0}, along {along:0.00} m, moved {mv.magnitude:0.00}, prone {proneSeen} {act.LastProneS:0.00} s]";
                minM = Mathf.Min(minM, along); maxM = Mathf.Max(maxM, along); minProne = Mathf.Min(minProne, act.LastProneS);
                yield return Seconds(0.2f);
            }
            Check(good == tries, $"M2: dives on the flat, Left Ctrl, 4 ways x 2 (on the walk, from a stand): {good}/{tries} right; went {minM:0.00}-{maxM:0.00} m the held way (asked {M.diveM:0.0}), lay {minProne:0.00} s at least, busy and prone each time; stills {shotAir}/{shotProne}{bad}");

            {   // M2c. the old binding is gone: double-tap Space with a way held jumps, and never dives
                int j0 = act.Jumps, d0 = act.Dives, jumped = 0;
                for (int i = 0; i < 4; i++)
                {
                    body.ResetStamina(); pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Frames(3); int j1 = act.Jumps;
                    GateInput.Hold(keys[i], true); yield return Frames(4); yield return Dbl(0.08f); GateInput.Hold(keys[i], false); yield return Seconds(1f); if (act.Jumps > j1) jumped++;
                }
                Check(act.Dives == d0 && jumped == 4, $"M2c: double-tap Space, 4 ways: no dive (dives {act.Dives - d0}), a jump each way {jumped}/4 (jumps {act.Jumps - j0})");
            }

            // M3. in deep snow: shorter by the walk's own snow share
            {
                Vector3 deep = spot; float lowest = 9f;
                for (float x = -60f; x <= 60f; x += 6f) for (float z = -60f; z <= 60f; z += 6f)
                {
                    var p = new Vector3(host.StartPoint.x + x, 0f, host.StartPoint.z + z); bool far = true; foreach (var s in SwarmSleeper.All) if (Flat(s.transform.position - p) < 12f) far = false; if (!far) continue;
                    pl.Place(p + Vector3.up * 0.1f, 0f); yield return Frames(2); if (body.SnowShare < lowest) { lowest = body.SnowShare; deep = pl.transform.position; }
                }
                Log($"M3: the deepest snow found: walk share x{lowest:0.00} at {deep.x:0},{deep.z:0}");
                body.ResetStamina(); pl.Place(deep + Vector3.up * 0.1f, 0f); yield return Frames(4); yield return GateInput.LookAt(fc, deep + fwd * 12f + Vector3.up * 1.6f, 1.5f);
                float share = body.SnowShare; var p0 = pl.transform.position; int d0 = act.Dives;
                GateInput.Hold(W, true); yield return Frames(4); yield return GateInput.Tap(UnityEngine.InputSystem.Key.LeftCtrl); GateInput.Hold(W, false);
                float t = Time.time; bool shot = false; while (act.Now != GE.Survival.Move.MoveAct.Act.None && Time.time - t < 3f) { if (!shot && act.Now == GE.Survival.Move.MoveAct.Act.Prone) { shot = true; yield return Shot("m3_dive_deep_snow", pl.transform.position + new Vector3(4f, 1.6f, -2f), pl.transform.position + Vector3.up * 0.3f); } yield return null; }
                var mv = pl.transform.position - p0; mv.y = 0f;
                float k = act.LastDiveWant / M.diveM; // the walk's snow share when he threw himself
                Check(act.Dives == d0 + 1 && k < 0.97f && Mathf.Abs(act.LastDiveM - act.LastDiveWant) < 0.15f && act.LastDiveM < M.diveM * 0.97f, // the dive itself: the steps before the key are not the dive
                    $"M3: a dive in the deepest snow found here (walk share x{k:0.00} as he threw himself; the siege scene has no waist-deep snow): asked {act.LastDiveWant:0.00} m (= {M.diveM:0.0} x {k:0.00}), the dive went {act.LastDiveM:0.00} m, with the steps before it {mv.magnitude:0.00} (flat, with steps, {minM:0.00}); still {shot}");
            }

            // M4. no stamina: a seen and heard "no"
            {
                pl.Place(spot + Vector3.up * 0.1f, 0f); yield return Frames(3); body.Stamina = 3f; int r0 = act.Refusals, d0 = act.Dives, h0 = GE.Survival.Move.MoveAct.Heard.Count;
                GateInput.Hold(W, true); yield return Frames(4); yield return GateInput.Tap(UnityEngine.InputSystem.Key.LeftCtrl); GateInput.Hold(W, false);
                bool seen = false; float t = Time.time; while (Time.time - t < 1f) { seen |= act.Now == GE.Survival.Move.MoveAct.Act.Refuse && act.Tip > 0.05f; yield return null; }
                var said = GE.Survival.Move.MoveAct.Heard.GetRange(h0, GE.Survival.Move.MoveAct.Heard.Count - h0);
                Check(act.Refusals == r0 + 1 && act.Dives == d0 && seen && said.Contains("effort_breath"), $"M4: no stamina (3): no dive, a stumble seen {seen}, heard: {string.Join(", ", said)}");
                body.ResetStamina();
            }

            // M5. a bot dodges 5 breaker charges by diving late; the charge runs on into a sleeper or a rock and crashes (stunned, eye open)
            {
                int dodged = 0, crashed = 0, eyeOpen = 0, locked = 0; string rows = ""; float stunMin = 99f, stunMax = 0f; bool shotDodge = false, shotCrash = false;
                var targets = new List<SwarmSleeper>(SwarmSleeper.All);
                for (int n = 0; n < 5; n++)
                {
                    rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); yield return Frames(2);
                    Vector3 stand, away; GameObject rock = null; string into;
                    if (n % 2 == 0 && n / 2 < targets.Count && targets.Count > 0) { var s = targets[(n / 2) % targets.Count]; away = s.transform.forward; away.y = 0f; away.Normalize(); stand = OnGround(rig, s.Front.x + away.x * 5f, s.Front.z + away.z * 5f); into = "a sleeper"; }
                    else { stand = OnGround(rig, spot.x, spot.z); away = Vector3.forward; // a way with a clear run (no tree in its 23 m, nor the rock's)
                        for (int a = 0; a < 18; a++)
                        {
                            away = Quaternion.Euler(0f, n * 70f + a * 20f, 0f) * Vector3.forward; bool clear = true;
                            foreach (var hh in Physics.SphereCastAll(stand + Vector3.up * 1.1f + away * 26f, 0.9f, -away, 26f, ~0, QueryTriggerInteraction.Ignore)) if (!hh.collider.GetComponentInParent<Walker>()) { clear = false; break; }
                            if (clear) break;
                        }
                        var rf = stand - away * 5f; rock = Block("gate rock", OnGround(rig, rf.x, rf.z) - away * 1f, away, new Vector3(4f, 2.2f, 2f)); into = "a rock"; }
                    body.ResetStamina(); var cbo = Object.FindAnyObjectByType<ColdBody>(); if (cbo) cbo.Health = 100f; pl.Place(stand + Vector3.up * 0.1f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg); Physics.SyncTransforms(); yield return Frames(3);
                    var bAt = OnGround(rig, stand.x + away.x * 23f, stand.z + away.z * 23f); yield return GateInput.LookAt(fc, bAt + Vector3.up * 1.5f, 1.5f);
                    var br = SwarmBreaker.Make(bAt, -away); float t = Time.time; bool hit0 = false;
                    while (br && br.Now != SwarmBreaker.State.Charge && Time.time - t < 20f) yield return null; // he stands still (no re-placing: Place resets his walk yaw)
                    if (!br || br.Now != SwarmBreaker.State.Charge) { rows += $" [{n + 1}: no charge, state {(br ? br.Now.ToString() : "gone")}]"; if (rock) Object.Destroy(rock); continue; }
                    float yaw0 = br.transform.eulerAngles.y, br0Ms = br.settings.chargeMs; var dk = n % 2 == 0 ? UnityEngine.InputSystem.Key.D : UnityEngine.InputSystem.Key.A; bool dove = false; float diveAt = 0f, startAt = -1f, side = 0f, ahead = 0f, diveAcross = -1f; bool diveDirSet = false; Vector3 diveFrom = Vector3.zero;
                    while (br && Time.time - t < 30f && (br.Now == SwarmBreaker.State.Charge || act.Now != GE.Survival.Move.MoveAct.Act.None))
                    {
                        float d = Flat(br.transform.position - pl.transform.position) - br.settings.bodyM.z * 0.5f;
                        if (dove && startAt < 0f && act.Now == GE.Survival.Move.MoveAct.Act.Dive) { startAt = d; diveFrom = pl.transform.position; }
                        if (startAt >= 0f && !diveDirSet && act.Now == GE.Survival.Move.MoveAct.Act.Prone) { diveDirSet = true; var dv = pl.transform.position - diveFrom; dv.y = 0f; diveAcross = dv.sqrMagnitude > 0.01f ? Mathf.Abs(Vector3.Dot(dv.normalized, Quaternion.Euler(0f, yaw0, 0f) * Vector3.right)) : 0f; }
                        // late: the body starts to move about 0.55 s before the nose reaches him (the key taps take ~8 frames)
                        float trig = br0Ms * (0.55f + 6f * Time.smoothDeltaTime);
                        if (!dove && d < trig)
                        {   // the key most across the charge line in his walk frame (W/A/S/D turn with the camera's yaw)
                            dove = true; diveAt = d; var across = Quaternion.Euler(0f, yaw0, 0f) * Vector3.right; float best = -1f;
                            foreach (var kk in new[] { (UnityEngine.InputSystem.Key.W, new Vector3(0f, 0f, 1f)), (UnityEngine.InputSystem.Key.S, new Vector3(0f, 0f, -1f)), (UnityEngine.InputSystem.Key.A, new Vector3(-1f, 0f, 0f)), (UnityEngine.InputSystem.Key.D, new Vector3(1f, 0f, 0f)) })
                            { float dot = Vector3.Dot(Quaternion.Euler(0f, pl.Yaw, 0f) * kk.Item2, across) * (n % 2 == 0 ? 1f : -1f); if (dot > best) { best = dot; dk = kk.Item1; } }
                            GateInput.Hold(dk, true); yield return Frames(2); yield return GateInput.Tap(UnityEngine.InputSystem.Key.LeftCtrl); GateInput.Hold(dk, false); continue;
                        }
                        if (dove && !shotDodge && act.Now == GE.Survival.Move.MoveAct.Act.Dive) { shotDodge = true; yield return Shot("m5_dodge_dive", pl.transform.position - away * -2f + Vector3.Cross(Vector3.up, away) * -6f + Vector3.up * 2.5f, pl.transform.position + Vector3.up * 0.6f); }
                        if (br.PlayerHits == 0) { side = Mathf.Abs(Vector3.Cross(Quaternion.Euler(0f, yaw0, 0f) * Vector3.forward, pl.transform.position - br.ChargeFrom).y); ahead = Vector3.Dot(Quaternion.Euler(0f, yaw0, 0f) * Vector3.forward, pl.transform.position - br.transform.position); }
                        hit0 |= br.PlayerHits > 0; yield return null;
                    }
                    float turned = br ? Mathf.Abs(Mathf.DeltaAngle(yaw0, br.transform.eulerAngles.y)) : 0f;
                    bool stunned = br && br.Now == SwarmBreaker.State.Stunned, eye = br && br.EyeOpen;
                    if (stunned && !shotCrash) { shotCrash = true; yield return Seconds(0.3f); var bp = br.transform.position; yield return Shot("m5b_breaker_crashed_eye_open", bp + br.transform.right * 6f + br.transform.forward * -3f + Vector3.up * 2.4f, bp + Vector3.up * 1f); }
                    float ts = Time.time; while (br && br.Now == SwarmBreaker.State.Stunned && Time.time - ts < 8f) yield return null;
                    bool ok = br && br.PlayerHits == 0 && !hit0 && br.Crashes == 1 && br.LastCrash == into;
                    if (br && br.PlayerHits == 0) dodged++; if (br && br.Crashes == 1) crashed++; if (eye) eyeOpen++; if (turned < 0.5f) locked++;
                    if (br) { stunMin = Mathf.Min(stunMin, br.StunnedFor); stunMax = Mathf.Max(stunMax, br.StunnedFor); }
                    rows += $" [{n + 1}: Ctrl+{dk} pressed at {diveAt:0.0} m, moving at {startAt:0.0} m ({startAt / br0Ms:0.00} s before), dove {act.LastDiveM:0.0} m ({diveAcross:0.00} of it across the line), {side:0.0} m off the line ({ahead:0.0} m ahead of its middle) at the last frame before any hit, hit {(br ? br.PlayerHits : -1)}, crashed into {(br ? br.LastCrash + " " + br.LastCrashOn : "?")} (want {into}) after {(br ? br.ChargeRan : 0f):0.0} m, turned {turned:0.0} deg, eye open {eye}{(ok ? "" : " NOT")}]";
                    if (br) Object.Destroy(br.gameObject); if (rock) Object.Destroy(rock); yield return Frames(2);
                }
                Check(dodged == 5 && crashed == 5 && eyeOpen == 5 && locked == 5 && stunMin >= SwarmTune.BreakerStunS - 0.1f,
                    $"M5: 5 charges dodged by a late dive: dodged {dodged}, crashed {crashed}, eye open while stunned {eyeOpen}, line held (no turn) {locked}; stunned {stunMin:0.00}-{stunMax:0.00} s (slider {SwarmTune.BreakerStunS:0.0}); stills {shotDodge}/{shotCrash}{rows}");
            }

            // heard: every sound the acts played has a clip
            {
                var ids = new HashSet<string>(GE.Survival.Move.MoveAct.Heard); var missing = new List<string>(); foreach (var id in ids) if (!ClipFor(id)) missing.Add(id);
                foreach (var id in new[] { "breaker_crash" }) if (!ClipFor(id)) missing.Add(id);
                Check(missing.Count == 0 && ids.Contains("climb_ledge") && ids.Contains("dive_snow") && ids.Contains("getup_snow_rustle"), $"M6: heard: {string.Join(", ", ids)}; the crash: breaker_crash; clips missing: {(missing.Count == 0 ? "none" : string.Join(", ", missing))}");
            }
            Log($"M: puffs emitted {GE.Survival.Move.MoveAct.Puffs}");
        }

        static void Lead(SwarmRig rig, SwarmSleeper x, SwarmSleeper other)
        {   // x leads (a little thaw, no fire: no pulses, no waves): the site, the flow target and the breakers' home are its fire spot
            other.GateSetThaw(0f); x.GateSetThaw(0.05f); x.GateLit = 0; other.GateLit = 0; x.Arm();
            rig.SetSite(x.transform.position); rig.Target = x.FireSpot; rig.FollowPlayer = false;
        }
        static Vector3 WaveMid(SwarmRig rig) { return Mid(rig, out _); }
        static Vector3 ChaseMid(SwarmRig r, out int n) { Vector3 m = Vector3.zero; n = 0; for (int k = 0; k < r.Count; k++) if (r.IsAlive(k) && r.Doing[k] == SwarmRig.Mode.Chase) { m += r.Pos[k]; n++; } return n > 0 ? m / n : m; }

        // ---- T: the player first ----
        static IEnumerator Targeting(SwarmRig rig, SwarmSleeper A, SwarmSleeper B)
        {
            var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var L = life.settings;
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(2);
            Lead(rig, B, A); yield return Seconds(1.5f);
            var fs = B.FireSpot; var fw = B.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
            // the wave 48 m out to the side, running at the fire; he stands 20 m off its path, 28 m from it at the start
            var w0 = OnGround(rig, fs.x + side.x * 48f, fs.z + side.z * 48f); var me0 = OnGround(rig, fs.x + side.x * 26f + fw.x * 20f, fs.z + side.z * 26f + fw.z * 20f);
            pl.Place(me0 + Vector3.up * 0.1f, 0f); yield return Frames(3);
            int made = rig.SpawnGroup(w0, fs - w0, 30, SwarmRig.Shape.Line); float tt = Time.time; float near0 = Flat(WaveMid(rig) - me0);
            Log($"T: reach {L.reachM:0} m, hold {L.reachHoldS:0.0} s; the wave of {made} {near0:0} m from him, he is {Flat(me0 - fs):0} m from the fire");
            int most = 0; float closest = 999f, bed0 = -1f, bedD0 = 0f, bedD1 = 0f; bool shot = false;
            while (Time.time - tt < 30f) // SWARM-5: they walk at his walk speed now (was 14 s at 4.2-5.4 m/s)
            {
                most = Mathf.Max(most, rig.Chasers); var mid = WaveMid(rig); var hm = ChaseMid(rig, out int hn); float d = Flat((hn > 0 ? hm : mid) - pl.transform.position); closest = Mathf.Min(closest, d); // SWARM-5: the hunters' middle (the rest go to the fire)
                if (bed0 < 0f && life.BedLoud > 0.05f) { bed0 = life.BedLoud; bedD0 = Flat(life.BedAt - pl.transform.position); }
                if (!shot && rig.Chasers >= 10 && d < 18f) { shot = true; var eye = pl.transform.position + Vector3.up * 1.65f; yield return Shot("t_bends_to_him_day", eye - (mid - eye).normalized * 0.5f, mid + Vector3.up * 0.4f); }
                if (d < 3f && Time.time - tt > 4f) break;
                yield return null;
            }
            bedD1 = Flat(life.BedAt - pl.transform.position);
            int want = Mathf.Min(made, L.huntTickets); // SWARM-5: only the hunt-ticket holders chase
            Check(most >= want - 2 && most <= want && closest < 8f, $"T1: the wave went for him (tickets {L.huntTickets}): chasing {most} of {made}, came to {closest:0.0} m of him (it started {near0:0} m off, running at the fire)");
            Log($"T1 heard: the legs bed loudness {life.BedLoud:0.00}, it sounded {bedD0:0} m from him at first, {bedD1:0} m now");
            // he runs out of reach: they keep on him the hold, then turn to the fire
            var far = OnGround(rig, fs.x - side.x * 40f + fw.x * 60f, fs.z - side.z * 40f + fw.z * 60f); pl.Place(far + Vector3.up * 0.1f, 0f);
            float tl = Time.time; float heldUntil = -1f;
            while (Time.time - tl < L.reachHoldS + 3f) { if (rig.Chasers > 0) heldUntil = Time.time - tl; yield return null; }
            var m1 = WaveMid(rig); float toFire1 = Flat(m1 - fs); yield return Seconds(3f); var m2 = WaveMid(rig); float toFire2 = Flat(m2 - fs);
            yield return Shot("t_turns_to_the_fire_day", fs + side * -6f + fw * 3f + Vector3.up * 1.65f, m2 + Vector3.up * 0.4f);
            Check(rig.Chasers == 0 && heldUntil > L.reachHoldS - 1f && heldUntil < L.reachHoldS + 1.2f && toFire2 < toFire1 - 2f,
                $"T2: out of reach ({Flat(far - m1):0} m): kept on him {heldUntil:0.0} s (hold {L.reachHoldS:0.0}), then none chasing; to the fire {toFire1:0} -> {toFire2:0} m in 3 s");
            // back inside reach: they turn on him again
            var back = OnGround(rig, m2.x + side.x * 15f, m2.z + side.z * 15f); pl.Place(back + Vector3.up * 0.1f, 0f); float tb = Time.time; int ch = 0;
            while (Time.time - tb < 2f) { ch = Mathf.Max(ch, rig.Chasers); yield return null; }
            Check(ch >= Mathf.Min(L.huntTickets, 20) - 2, $"T3: back within reach ({Flat(back - m2):0} m): {ch} on him again within 2 s");
            // the breaker: hunts him in reach, walks back to the fire out of it
            rig.Clear(); var bp = OnGround(rig, fs.x + side.x * 12f, fs.z + side.z * 12f); var br = SwarmBreaker.Make(bp, fs - bp); pl.Place(far + Vector3.up * 0.1f, 0f); yield return Seconds(1f);
            bool farHunt = br.Hunting; var nearB = OnGround(rig, bp.x + side.x * 18f, bp.z + side.z * 18f); pl.Place(nearB + Vector3.up * 0.1f, 0f); yield return Seconds(0.5f);
            bool nearHunt = br.Hunting; pl.Place(far + Vector3.up * 0.1f, 0f); float th = Time.time; float lostAt = -1f;
            while (Time.time - th < L.reachHoldS + 3f) { if (!br.Hunting && lostAt < 0f) lostAt = Time.time - th; yield return null; }
            float bh0 = Flat(br.transform.position - fs); yield return Seconds(4f); float bh1 = Flat(br.transform.position - fs);
            Check(!farHunt && nearHunt && lostAt > 0f && lostAt < L.reachHoldS + 1.2f && bh1 <= Mathf.Max(bh0 - 1f, 8.5f),
                $"T4: the breaker: hunting out of reach {farHunt}, in reach {nearHunt}; let him go {lostAt:0.0} s after he left; to the fire {bh0:0} -> {bh1:0} m");
            Object.Destroy(br.gameObject); rig.Clear(); yield return Frames(2);
        }

        // ---- P: SWARM-5 tickets. 80 alive round him (all in reach), he stands 60 s and kills 30 hunters (one each 2 s; each kill
        // is made up by a fresh one 34 m out so 80 stay alive): 20 +-2 hunt, never over 5 bite, none stuck, the rest at the fire.
        // Then two breakers in reach: one hunts him, the other goes home ----
        static IEnumerator Tickets(SwarmRig rig, SwarmSleeper A, SwarmSleeper B)
        {
            var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var L = life.settings; var cb = Object.FindAnyObjectByType<ColdBody>();
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(2);
            Lead(rig, B, A); yield return Seconds(1f);
            var fs = B.FireSpot; var fw = B.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
            var me = OnGround(rig, fs.x + side.x * 9f + fw.x * 3f, fs.z + side.z * 9f + fw.z * 3f); var want = me; // 9.5 m from the fire: the crowd there stays in reach (the refills come from it)
            pl.Place(me + Vector3.up * 0.1f, 0f); yield return Frames(3); me = pl.transform.position;
            Log($"P: he stands at {me.x:0.0},{me.z:0.0} (asked {want.x:0.0},{want.z:0.0}), {Flat(me - fs):0.0} m from the fire spot {fs.x:0.0},{fs.z:0.0}; guarding {SwarmSleeper.Guarding(me)}; lost {life.Lost}");
            if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; }
            // P9 (Coder 2 12-19): a fence of 8 pieces 30 m from the fire, on the far side from him: the wall role must reach it and break pieces
            var fence = new List<GameObject>(); var fc0 = OnGround(rig, fs.x - fw.x * 30f, fs.z - fw.z * 30f);
            for (int i = 0; i < 8; i++)
            {
                var at = OnGround(rig, fc0.x + side.x * (i - 3.5f), fc0.z + side.z * (i - 3.5f)); var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = "GateFence" + i;
                go.transform.SetPositionAndRotation(at + Vector3.up * 0.6f, Quaternion.LookRotation(fw)); go.transform.localScale = new Vector3(1f, 1.2f, 0.3f);
                go.AddComponent<SwarmWallCell>(); fence.Add(go);
            }
            Physics.SyncTransforms(); BreakCells.Changed(); int fenceBroken0 = 0, g0p = life.Gnaws;
            int made = 0; for (int q = 0; q < 4; q++) { float a = q * 90f + 45f; var dir = Quaternion.Euler(0f, a, 0f) * side; var at = OnGround(rig, me.x + dir.x * 20f, me.z + dir.z * 20f); made += rig.SpawnGroup(at, me - at, 20, q % 2 == 0 ? SwarmRig.Shape.Clump : SwarmRig.Shape.Line); }
            Log($"P: {made} bodies 20 m round him (all in reach {L.reachM:0} m); hunt tickets {L.huntTickets}, refill {L.refillS:0.0} s, bite tickets {L.biteTickets}, behind waits {L.behindWaitS:0.0} s; body size x{rig.settings.size:0.00}, health {rig.settings.hp:0}, bite {L.biteHurt:0}; his walk {rig.WalkMs:0.00} m/s, bodies {rig.settings.speedMs.x:0.00}-{rig.settings.speedMs.y:0.00} m/s");
            yield return Seconds(1f); life.ResetMaxBiting(); int b0 = life.Bites, w0 = life.WindUps, r0 = life.Refills, k0 = rig.Kills;
            float t = Time.time, nextKill = t + 2f; int kills = 0, hMin = 999, hMax = 0, samples = 0, stuckMax = 0; float hSum = 0f, msSum = 0f, msMax = 0f, lifeSum = 0f, lifeMax = 0f, ringSum = 0f; int ringN = 0, frames = 0;
            bool shot = false, shotHigh = false; var lastP = new Vector3[SwarmRig.Max]; var lastT = new float[SwarmRig.Max]; int stuckBodies = 0; float stuckCheck = t + 10f;
            for (int k = 0; k < rig.Count; k++) { lastP[k] = rig.Pos[k]; lastT[k] = t; }
            float inMin = 99f, pairMin = 99f, ringPairMin = 99f; int camIn = 0; string inWho = "", pairWho = ""; int ringRun = 0, ringRunMax = 0, sqzRun = 0, sqzRunMax = 0, sqzLogs = 0, pairLogs = 0, spikeLogs = 0; float spikeMax = 0f; bool shotHis = false, shotHis2 = false; int boK = -1, boGen = 0; float boD0 = 0f, boD1 = 0f, boD2 = -1f; bool boSet = false;
            while (Time.time - t < 60f)
            {
                if (frames % 600 == 0) Log($"P t {Time.time - t:0}: he at {pl.transform.position.x:0.0},{pl.transform.position.z:0.0}, hunters {life.Hunters}, biting {life.Biting}, chasers {rig.Chasers}, lost {life.Lost}, guarding {SwarmSleeper.Guarding(pl.transform.position)}, dying {(cb && cb.Dying)}");
                // P10 (Coder 2 12-19: one 320 ms frame a run on the laptop): every frame over 50 ms, with the swarm's own share
                float fdt = Time.unscaledDeltaTime * 1000f; if (fdt > 50f && spikeLogs < 8 && frames > 5) { spikeLogs++; Log($"P10 spike {fdt:0} ms at t {Time.time - t:0.00}: rig {rig.UpdateMs:0.00} (pool {rig.PoolMs:0.00}, relaxed {rig.Relaxed}), life {life.LifeMs:0.00}, kills {kills}, refills {life.Refills - r0}, calls {life.Calls}, colliders {rig.CollidersOn}"); }
                if (fdt > spikeMax && frames > 5) spikeMax = fdt;
                frames++; msSum += rig.UpdateMs; msMax = Mathf.Max(msMax, rig.UpdateMs); lifeSum += life.LifeMs; lifeMax = Mathf.Max(lifeMax, life.LifeMs); stuckMax = Mathf.Max(stuckMax, rig.StuckNow);
                if (Time.time - t > 4f) { samples++; hSum += life.Hunters; hMin = Mathf.Min(hMin, life.Hunters); hMax = Mathf.Max(hMax, life.Hunters); }
                if (Time.time >= nextKill && kills < 30)
                {   // he kills the nearest hunter; a fresh one comes from 34 m out on the far side of the fire, so 80 stay alive
                    int best = -1; float bd = float.MaxValue; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && life.HuntOf(k) >= 0) { float d = Flat(rig.Pos[k] - me); if (d < bd) { bd = d; best = k; } }
                    if (best >= 0) { rig.HitAgent(best, 999f, rig.Pos[best] + Vector3.up * 0.5f, false); kills++; var sp = OnGround(rig, fs.x - side.x * 34f + Random.Range(-6f, 6f), fs.z - side.z * 34f + Random.Range(-6f, 6f)); int nk = rig.Spawn(sp, 0f); if (nk >= 0) { lastP[nk] = rig.Pos[nk]; lastT[nk] = Time.time; } }
                    nextKill += 2f;
                }
                if (Time.time - t > 20f && !shot) { shot = true; var eye = me + Vector3.up * 1.65f; var cam = eye + (fw * 0.8f + side * 0.6f).normalized * 7f; yield return Shot("p_ring_round_him_eye_level_day", cam, me + Vector3.up * 0.5f); }
                if (Time.time - t > 30f && boK < 0)
                {   // SWARM-5 back-off: a hunter hit and alive backs away from him, facing him, then comes again
                    for (int k = 0; k < rig.Count && boK < 0; k++) if (rig.IsAlive(k) && life.HuntOf(k) >= 0 && Flat(rig.Pos[k] - me) < 6f) boK = k;
                    if (boK >= 0)
                    {
                        boGen = rig.Gen[boK]; boD0 = Flat(rig.Pos[boK] - me); int bo0 = life.BackOffs; rig.HitAgent(boK, 4f, rig.Pos[boK] + Vector3.up * 0.5f, false); boSet = life.BackOffs > bo0;
                        float tb0 = Time.time; bool boShot = false;
                        while (Time.time - tb0 < 1.4f && rig.IsAlive(boK) && rig.Gen[boK] == boGen)
                        {
                            boD1 = Mathf.Max(boD1, Flat(rig.Pos[boK] - me));
                            if (Time.frameCount % 15 == 0) Log($"P7 backing: {Time.time - tb0:0.00} s, {Flat(rig.Pos[boK] - me):0.00} m, look {rig.Look[boK]}, {rig.Doing[boK]}, bite {life.BiteOf(boK)}, back left {rig.BackUntil[boK] - Time.time:0.00}, vel {rig.Vel[boK].magnitude:0.00}, ring {rig.Ring[boK]:0.0}");
                            if (!boShot && Time.time - tb0 > 0.7f) { boShot = true; var bp = rig.Pos[boK]; var sd = Vector3.Cross(Vector3.up, (bp - me).normalized); yield return Shot("p_back_off_eye_level_day", bp + sd * 4.5f + Vector3.up * 1.5f, (bp + me) * 0.5f + Vector3.up * 0.4f); }
                            yield return null;
                        }
                        yield return Seconds(2.5f); if (rig.IsAlive(boK) && rig.Gen[boK] == boGen) boD2 = Flat(rig.Pos[boK] - me);
                    }
                }
                // HIS camera, as it is (Lead 12-19: from his view the bodies piled on his head and over the camera)
                if (Time.time - t > 24f && !shotHis) { shotHis = true; var ct = host.Camera.transform; yield return Shot("p_his_camera_20_hunters_5_biters", ct.position, ct.position + ct.forward * 10f); }
                if (Time.time - t > 44f && !shotHis2) { shotHis2 = true; var ct = host.Camera.transform; yield return Shot("p_his_camera_b", ct.position, ct.position + ct.forward * 10f); }
                if (Time.time - t > 21f && !shotHigh) { shotHigh = true; yield return Shot("p_ring_and_fire_high_day", me + side * 9f + fw * -12f + Vector3.up * 9f, (me + fs) * 0.5f); }
                // ring: the hunters without a bite ticket, how far from him
                if (Time.time - t > 15f) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && life.HuntOf(k) >= 0 && life.BiteOf(k) < 0) { ringSum += Flat(rig.Pos[k] - me); ringN++; }
                // P8 (Lead 12-19): no non-biter's shell inside the keep-out; no two hunters' shells closer than the hard floor
                float frameMin = 99f, ringFrameMin = 99f;
                if (Time.time - t > 10f)
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue;
                        if (rig.Look[k] != 2 && rig.CamKeepC > 0f) { var dmc = rig.Pos[k] - pl.transform.position; dmc.y = 0f; float dlc = dmc.magnitude; if (dlc > 0.01f && Vector3.Dot(dmc / dlc, rig.CamBack) > rig.CamCos + 0.02f && dlc < rig.CamKeepC - 0.25f) camIn++; }
                        if (rig.Look[k] != 2) { float edge = Flat(rig.Pos[k] - pl.transform.position) - rig.BodyM.x * 0.5f; if (edge < inMin) { inMin = edge; inWho = $"look {rig.Look[k]}, {rig.Doing[k]}, hunt {life.HuntOf(k)}, bite {life.BiteOf(k)}, ring {rig.Ring[k]:0.0}, back {rig.BackUntil[k] - Time.time:0.0}, t {Time.time - t:0.0}"; } }
                        if (life.HuntOf(k) < 0) continue;
                        for (int o = k + 1; o < rig.Count; o++) if (rig.IsAlive(o) && life.HuntOf(o) >= 0) { float d = Flat(rig.Pos[o] - rig.Pos[k]); if (d < 0.3f && pairLogs < 6) { pairLogs++; Log($"P8 pair {k}/{o} {d:0.00} m t {Time.time - t:0.00}: pos {rig.Pos[k].x:0.00},{rig.Pos[k].z:0.00} / {rig.Pos[o].x:0.00},{rig.Pos[o].z:0.00}; vel {rig.Vel[k].x:0.00},{rig.Vel[k].z:0.00} / {rig.Vel[o].x:0.00},{rig.Vel[o].z:0.00}; ringdeg {rig.RingDeg[k]:0.0}/{rig.RingDeg[o]:0.0}; ring {rig.Ring[k]:0.00}/{rig.Ring[o]:0.00}; look {rig.Look[k]}/{rig.Look[o]}; gen {rig.Gen[k]}/{rig.Gen[o]}; inwin {rig.InWindowPub(rig.Pos[k])}"); }
                                if (rig.Look[k] != 2 && rig.Look[o] != 2) { if (d < ringPairMin) ringPairMin = d; if (d < ringFrameMin) ringFrameMin = d; }
                                if (d < rig.BodyM.y && sqzLogs < 8) { sqzLogs++; var mid = (rig.Pos[k] + rig.Pos[o]) * 0.5f; var away = rig.Pos[k] - rig.Pos[o]; away.y = 0f; away = away.sqrMagnitude > 1e-6f ? away.normalized : Vector3.right;
                                    Log($"P8 squeeze {k}/{o} {d:0.00} m t {Time.time - t:0.00}: look {rig.Look[k]}/{rig.Look[o]}, {rig.Doing[k]}/{rig.Doing[o]}, climbing {rig.Climbing(k)}/{rig.Climbing(o)}, from him {Flat(rig.Pos[k] - pl.transform.position):0.00}/{Flat(rig.Pos[o] - pl.transform.position):0.00} (keep-out c {rig.KeepOutC:0.00}, cam {rig.CamKeepC:0.00}); open apart {rig.OpenPub(rig.Pos[k], rig.Pos[k] + away * 0.5f)}/{rig.OpenPub(rig.Pos[o], rig.Pos[o] - away * 0.5f)}; relax refused so far {rig.RelaxRefused}; vel {rig.Vel[k].magnitude:0.00}/{rig.Vel[o].magnitude:0.00}; frame {Time.frameCount}"); }
                                if (d < frameMin) frameMin = d;
                                if (d < pairMin) { pairMin = d; pairWho = $"{k}/{o}: {rig.Doing[k]}/{rig.Doing[o]}, look {rig.Look[k]}/{rig.Look[o]}, bite {life.BiteOf(k)}/{life.BiteOf(o)}, at {Flat(rig.Pos[k] - pl.transform.position):0.0} m from him, t {Time.time - t:0.0}"; } }
                    }
                // known tolerance (Lead 12-19): a biter may squeeze inside a shell down to 0.5 m for at most 3 frames in a row (one frame cannot be seen)
                if (ringFrameMin < rig.ApartM * rig.settings.hardShare * 0.85f) { ringRun++; ringRunMax = Mathf.Max(ringRunMax, ringRun); } else ringRun = 0;
                if (frameMin < rig.BodyM.y) { sqzRun++; sqzRunMax = Mathf.Max(sqzRunMax, sqzRun); } else sqzRun = 0;
                // stuck: a body not a hunter, more than 4 m from the fire, that moved under 0.5 m in 10 s
                if (Time.time >= stuckCheck)
                {
                    stuckCheck += 10f;
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue;
                        bool still = Flat(rig.Pos[k] - lastP[k]) < 0.5f && Time.time - lastT[k] >= 9.5f;
                        if (still && life.HuntOf(k) < 0 && Flat(rig.Pos[k] - fs) > 4f + rig.ApartM * 4f && rig.Doing[k] == SwarmRig.Mode.Run)
                        {
                            stuckBodies++; Vector3 wa; var wn = rig.WallAhead(k, out wa);
                            Log($"P3 still {k}: role {life.RoleOf(k)}, look {rig.Look[k]}, fire {Flat(rig.Pos[k] - fs):0.0} m, him {Flat(rig.Pos[k] - pl.transform.position):0.0} m, at {rig.Pos[k].x:0.0},{rig.Pos[k].z:0.0}; flow {rig.FlowNote(k)}; wall ahead {(wn != null ? wn.GetType().Name + " " + wn.Bounds.center.ToString("0.0") + " size " + wn.Bounds.size.ToString("0.0") : "none")}; climbing {rig.Climbing(k)}; vel {rig.Vel[k].magnitude:0.00}; t {Time.time - t:0}");
                        }
                        lastP[k] = rig.Pos[k]; lastT[k] = Time.time;
                    }
                }
                yield return null;
            }
            Check(boSet && boD1 > boD0 + 0.5f && boD2 >= 0f && boD2 < boD1, $"P7: back-off: a hunter hit for 4 (alive) {boD0:0.0} m from him backed off to {boD1:0.0} m, then came again to {boD2:0.0} m; back-offs {life.BackOffs}; calls on refill {life.Calls}");
            float hAvg = samples > 0 ? hSum / samples : 0f; int atFire = 0, rest = 0, going = 0, atOwn = 0;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || life.HuntOf(k) >= 0) continue; rest++;
                if (rig.HasRunTo[k] != 0 && Flat(rig.Pos[k] - rig.RunTo[k]) < 3f * rig.SizeK) atOwn++; // a gnawer at its wall, a guard on its round
                else if (Flat(rig.Pos[k] - fs) < 8f + rig.ApartM * 3f) atFire++; else if (rig.Doing[k] == SwarmRig.Mode.Run || rig.Doing[k] == SwarmRig.Mode.Go || rig.Doing[k] == SwarmRig.Mode.Drag) going++;
            }
            Check(hMin >= L.huntTickets - 2 && hMax <= L.huntTickets + 2, $"P1: hunters with {rig.Alive} alive while he stood 60 s and killed {kills}: {hMin}-{hMax}, mean {hAvg:0.0} (tickets {L.huntTickets}, refill {L.refillS:0.0} s; refills taken {life.Refills - r0})");
            Check(life.MaxBiting <= L.biteTickets && life.Bites - b0 > 0, $"P2: biting at once at most {life.MaxBiting} (tickets {L.biteTickets}); bites {life.Bites - b0}, wind-ups {life.WindUps - w0}");
            Check(stuckMax == 0 && stuckBodies == 0, $"P3: stuck: flow-stuck most {stuckMax}, bodies standing 10 s away from the fire {stuckBodies}");
            Check(atFire + atOwn + going == rest && atFire + atOwn >= rest / 2, $"P4: the rest ({rest} not hunting; roles now fire {life.RoleCount[0]}, walls {life.RoleCount[1]}, guard {life.RoleCount[2]}): {atFire} at the fire, {atOwn} at their wall or guard round, {going} on the way, {rest - atFire - atOwn - going} elsewhere; gnaws {life.Gnaws}, drags {life.Drags}");
            Check(inMin >= L.keepOutM - 0.15f && ringPairMin >= rig.BodyM.y && ringRunMax <= 3 && pairMin >= 0.5f && sqzRunMax <= 3 && camIn == 0, $"P8: keep-out {L.keepOutM:0.0} m: the nearest non-biter's shell edge came to {inMin:0.00} m of him; non-biters in the camera's wedge (body-frames) {camIn}; ring hunters' centres never closer than {ringPairMin:0.00} m (floor {rig.ApartM * rig.settings.hardShare * 0.85f:0.00}; tolerance: under it for at most 3 frames in a row, never under the shell width; longest run {ringRunMax} frames); a biter squeezing past came to {pairMin:0.00} m (shell width {rig.BodyM.y:0.00}; tolerance: down to 0.50 m for at most 3 frames in a row; longest run {sqzRunMax} frames) (keep-apart {rig.ApartM:0.00}, floor {rig.ApartM * rig.settings.hardShare:0.00}); body {rig.BodyM.x:0.00} long, {rig.BodyM.y:0.00} wide, back at {rig.BellyM + rig.BodyM.z:0.00} m; the bot is immune here (bites land, no health taken); worst in: {inWho}; worst pair: {pairWho}");
            int fenceDown = 0, atFence = 0; foreach (var go in fence) { var wc = go.GetComponent<SwarmWallCell>(); if (wc && wc.Down) fenceDown++; }
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - fc0) < 6f) atFence++;
            Check(life.Gnaws - g0p > 0 && fenceDown >= 1, $"P9: the fence (8 pieces, 30 m from the fire): gnawed {life.Gnaws - g0p} frames, pieces down {fenceDown}; bodies at it now {atFence}; wall role now {life.RoleCount[1]}");
            if (fenceDown > 0 || true) { var fm = (fc0 + fs) * 0.5f; yield return Shot("p9_fence_gnawed_eye_level_day", fc0 + side * 7f - fw * 4f + Vector3.up * 1.6f, fc0 + Vector3.up * 0.4f); }
            Log($"P10 frames over 50 ms: {spikeLogs} (worst {spikeMax:0} ms) over {frames} frames");
            foreach (var go in fence) Object.Destroy(go); BreakCells.Changed();
            Log($"P5 cost at {rig.Alive} alive: swarm rig {msSum / Mathf.Max(1, frames):0.00} ms mean, {msMax:0.00} max; tickets+life {lifeSum / Mathf.Max(1, frames):0.00} ms mean, {lifeMax:0.00} max; the ring holds {(ringN > 0 ? ringSum / ringN : 0f):0.0} m from him (press {rig.settings.pressM:0.0})");
            // two breakers in reach: only one hunts him
            rig.Clear(); yield return Frames(2);
            var b1 = SwarmBreaker.Make(OnGround(rig, me.x + side.x * 14f, me.z + side.z * 14f), -side); var b2 = SwarmBreaker.Make(OnGround(rig, me.x - side.x * 14f, me.z - side.z * 14f), side);
            float tb = Time.time; int both = 0, one = 0; SwarmBreaker.Deferred = 0;
            bool logged = false;
            while (Time.time - tb < 8f)
            {
                if (Time.time - tb > 0.1f) { if (b1.Hunting && b2.Hunting) both++; else if (b1.Hunting || b2.Hunting) one++; } // after their first update (both start out hunting)
                if (!logged && Time.time - tb > 1f) { logged = true; foreach (var x in new[] { b1, b2 }) Log($"P6 state: {x.name} hunting {x.Hunting}, {x.Now}, {Flat(x.transform.position - pl.transform.position):0.0} m from him, lost him {x.LostHim}, wakes {x.Wakes}, clear of wake {x.ClearOfWake}, holder {(SwarmBreaker.HuntsHim ? SwarmBreaker.HuntsHim.name : "none")}"); }
                yield return null;
            }
            var other = b1.Hunting ? b2 : b1; float oh = Flat(other.transform.position - fs);
            Check(both == 0 && one > 0, $"P6: two breakers in reach for 8 s: both hunting {both} frames, one hunting {one} frames; the other {oh:0} m from the fire (deferred {SwarmBreaker.Deferred} frames)");
            Object.Destroy(b1.gameObject); Object.Destroy(b2.gameObject); rig.Clear(); if (cb) { cb.Health = 100f; cb.Warmth = 100f; } yield return Frames(2);
        }

        // ---- H: the thaw and the fire ----
        static void Douse(WoodFireRig W, Vector3 spot, float r)
        {   // the gate puts it out (as if smothered for good): every segment by the spot cold, quenched, its heat input gone (its water is left as it was)
            foreach (var p in W.W.Pieces)
            {
                if (Flat(p.Mid - spot) > r) continue;
                // every segment, heat and heat input (H2, 12-20: the heat input left from the fire relit a far, unmoved piece that skipped its heat pass)
                for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S == GE.Survival.Fire.SegState.Burning || s.S == GE.Survival.Fire.SegState.Ember || s.S == GE.Survival.Fire.SegState.Cold) { s.S = GE.Survival.Fire.SegState.Cold; s.Heat = 0f; s.Kw = 0f; s.Quench = 1f; s.Q = s.QOther = 0f; } p.S[i] = s; }
            }
        }
        static IEnumerator ThawFire(SwarmRig rig, SwarmSleeper A, SwarmSleeper B)
        {
            var W = Object.FindAnyObjectByType<WoodFireRig>(); var pl = rig.Host.Player; var fc = rig.Host.Camera;
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject);
            B.GateSetThaw(0f); B.GateLit = 0; A.GateSetThaw(0.2f); A.GateLit = -1; A.GateFaceC = -1f; A.Arm(); yield return Frames(3);
            var spot = A.FireSpot; spot.y = rig.Host.Ground.SurfaceHeight(spot.x, spot.z); var fw = A.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
            var stand = OnGround(rig, spot.x + fw.x * 4f, spot.z + fw.z * 4f); pl.Place(stand + Vector3.up * 0.1f, Mathf.Atan2(-fw.x, -fw.z) * Mathf.Rad2Deg);
            { float tl = Time.time; while (A.LaidPieces == 0 && Time.time - tl < 4f) yield return null; }
            // light it: a few sticks and a twig on the laid fire
            void Kindle() { for (int i = 0; i < 4; i++) { var dir = Quaternion.Euler(0f, i * 45f, 0f) * side; var at = spot + Vector3.up * 0.1f; var pc = W.W.Make(i == 0 ? "twig" : "stick", 0.02f, at - dir * 0.35f, at + dir * 0.35f); W.W.Pieces.Add(pc); W.PlaceAt(pc, at, dir, true); W.W.Light(pc, pc.Mid, false); } foreach (var p in W.W.Pieces) if (Flat(p.Mid - spot) < 0.7f && p.Kind == "twig") W.W.Light(p, p.Mid, false); }
            Kindle(); float t = Time.time; while (!A.FireLit && Time.time - t < 15f) yield return null;
            float th0 = A.Thaw; int p0 = A.Pulses; { float tw = Time.time; while (A.Pulses == p0 && Time.time - tw < 45f) yield return null; } yield return Seconds(1f); float th1 = A.Thaw; int p1 = A.Pulses;
            Check(A.FireLit && p1 > p0, $"H1: lit: thaw {th0:0.000} -> {th1:0.000} (face {A.FaceC:0} C), pulses {p0} -> {p1}");
            yield return Shot("h_lit_day", stand + Vector3.up * 1.65f + side * 2f, A.transform.position + Vector3.up * 1.2f);
            { var TR = GE.Survival.Fire.WoodFire.Traces; TR.Clear(); var sbT = new System.Text.StringBuilder();
              foreach (var pc in W.W.Pieces) if (Flat(pc.Mid - spot) < 1f) { TR.Add(pc); sbT.Append($"#{pc.Id} {pc.Kind} {pc.Cm:0.0} cm at {Flat(pc.Mid - spot):0.00} m; "); }
              GE.Survival.Fire.WoodFire.TraceT0 = Time.time; Log($"H2T traced (every piece within 1 m of the spot): {TR.Count}: {sbT}"); } // H2: heat input and heat every step from the douse on
            Douse(W, spot, 8f); t = Time.time; while (A.FireLit && Time.time - t < 5f) yield return null; float outAt = Time.time - t;
            float th2 = A.Thaw; int p2 = A.Pulses;
            { // H2 flake hunt (12-19): every frame the fire reads lit again in the out window, say what burns and where
                float tq = Time.time; int litLogs = 0, litFrames = 0, pw = A.Pulses;
                var atDouse = new Dictionary<GE.Survival.Fire.WoodPiece, Vector3>(); foreach (var pc in W.W.Pieces) atDouse[pc] = pc.Mid;
                while (Time.time - tq < 12f)
                {
                    if (A.Pulses != pw) { pw = A.Pulses; Log($"H2 pulse at {Time.time - tq:0.00} s in the out window; lit {A.FireLit}; face {A.FaceC:0.0} C; alive {rig.Alive}"); }
                    if (A.FireLit)
                    {
                        litFrames++;
                        if (litLogs < 6)
                        {
                            litLogs++; var sb = new System.Text.StringBuilder();
                            foreach (var g in W.W.Groups) if (g.Burning > 0) sb.Append($"[at {Flat(g.At - spot):0.00} m, burning {g.Burning}, kw {g.Kw:0.00}, carried {g.CarriedKw:0.00}, held {g.Held}, r {g.Radius:0.00}] ");
                            int nb = 0, ne = 0, nbFar = 0; foreach (var pc in W.W.Pieces) for (int i = 0; i < pc.S.Length; i++) { bool far = Flat(pc.Mid - spot) > 8f; if (pc.S[i].S == GE.Survival.Fire.SegState.Burning) { if (far) nbFar++; else nb++; } if (pc.S[i].S == GE.Survival.Fire.SegState.Ember && !far) ne++; }
                            Log($"H2 lit again at {Time.time - tq:0.00} s (frame {Time.frameCount}): segs burning {nb} (beyond 8 m {nbFar}), ember {ne}; groups {sb}; face {A.FaceC:0.0} C; alive {rig.Alive}");
                            foreach (var pc in W.W.Pieces) { if (!pc.AnyBurning || Flat(pc.Mid - spot) > 8f) continue; bool known = atDouse.TryGetValue(pc, out var m0);
                                Log($"H2 burning piece {pc.Kind} {pc.Cm:0.0} cm, {Vector3.Distance(pc.A, pc.B):0.00} m, mid {Flat(pc.Mid - spot):0.00} m from the spot; {(known ? $"there at the douse, moved {Vector3.Distance(pc.Mid, m0):0.00} m (from {Flat(m0 - spot):0.00} m)" : "NEW since the douse")}; carried {pc.Carried}, held {pc.Held}"); }
                        }
                    }
                    yield return null;
                }
                Log($"H2 out window: lit frames {litFrames}; out after {outAt:0.000} s");
                GE.Survival.Fire.WoodFire.Traces.Clear();
            }
            float th3 = A.Thaw; int p3 = A.Pulses; float face3 = A.FaceC;
            Check(!A.FireLit && th3 == th2 && th2 >= th1 && p3 == p2, $"H2: out ({outAt:0.0} s after the douse): thaw held {th2:0.000} -> {th3:0.000} over 12 s (face {face3:0} C), pulses {p2} -> {p3} (the whine is the pulse's: silent)");
            yield return Shot("h_out_day", stand + Vector3.up * 1.65f + side * 2f, A.transform.position + Vector3.up * 1.2f);
            Kindle(); t = Time.time; while (!A.FireLit && Time.time - t < 15f) yield return null; float relit = Time.time - t;
            int p4 = A.Pulses; float th4 = A.Thaw; { float tw = Time.time; while (A.Pulses == p4 && Time.time - tw < 45f) yield return null; } yield return Seconds(1f); int p5 = A.Pulses; float th5 = A.Thaw;
            Check(A.FireLit && p5 > p4 && th5 >= th4, $"H3: lit again ({relit:0.0} s): thaw {th4:0.000} -> {th5:0.000}, pulses {p4} -> {p5}");
            Douse(W, spot, 8f); A.GateSetThaw(0f); A.GateLit = 0; rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(3);
        }

        // ---- S: none stuck behind a sleeper ----
        static IEnumerator Stuck(SwarmRig rig, SwarmSleeper A, SwarmSleeper B)
        {
            SwarmRig.GateOldMove = System.Environment.GetEnvironmentVariable("SWARM_OLD_MOVE") == "1";
            var pl = rig.Host.Player; var S = rig.settings;
            foreach (var x in new[] { A, B })
            {
                var other = x == A ? B : A;
                rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); Lead(rig, x, other); yield return Seconds(1.5f);
                var fw = x.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw); var back = x.transform.position - fw * (x.settings.blockM.z * 0.5f + 0.4f);
                // he stands behind it: the nearest walkable cell straight back from its back face
                Vector3 stand = back; float gap = -1f;
                // right against its back (where his cell reads closed: the cause found 12-20), else the nearest walkable cell further back
                { var q0 = OnGround(rig, back.x - fw.x * 0.2f, back.z - fw.z * 0.2f); var q1 = OnGround(rig, back.x - fw.x * 0.7f, back.z - fw.z * 0.7f); if (rig.Reachable(q1)) { stand = q0; gap = 0.2f; } }
                if (gap < 0f) for (float m = 0.7f; m <= 6f; m += 0.25f) { var q = OnGround(rig, back.x - fw.x * m, back.z - fw.z * m); if (rig.Reachable(q)) { stand = q; gap = m; break; } }
                if (gap < 0f) { Log($"S {x.name}: no walkable cell behind it within 6 m (rock face); he stands at its side instead"); for (float m = 2.5f; m <= 8f; m += 0.25f) { var q = OnGround(rig, x.transform.position.x + side.x * m, x.transform.position.z + side.z * m); if (rig.Reachable(q)) { stand = q; break; } } }
                pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(3);
                int made = 0;
                for (int g = 0; g < 8; g++)
                {
                    float a = g * 45f * Mathf.Deg2Rad; Vector3? at = null;
                    for (float r = 34f; r <= 46f && at == null; r += 3f) { var q = OnGround(rig, x.transform.position.x + Mathf.Sin(a) * r, x.transform.position.z + Mathf.Cos(a) * r); if (rig.Reachable(q)) at = q; }
                    if (at != null) made += rig.SpawnGroup(at.Value, stand - at.Value, 25, g % 2 == 0 ? SwarmRig.Shape.Clump : SwarmRig.Shape.Line);
                }
                int slides0 = rig.Slides; yield return Seconds(17f);
                var p17 = new Vector3[rig.Count]; for (int k = 0; k < rig.Count; k++) p17[k] = rig.Pos[k];
                yield return Seconds(3f);
                int chasing = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase) chasing++;
                Log($"S {x.name}: he at {pl.transform.position.x:0.0},{pl.transform.position.z:0.0} (placed {stand.x:0.0},{stand.z:0.0}); reachable his cell {rig.Reachable(pl.transform.position)}; chasing {chasing}; follow {rig.FollowPlayer}; target {rig.Target.x:0.0},{rig.Target.z:0.0}; lost {rig.GetComponent<SwarmLife>().Lost}");
                int stuck = 0, crowd = 0, alive = 0, atFire = 0; float worst = 0f; var stuckAt = new List<string>();
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue; alive++; float d = Flat(rig.Pos[k] - stand), mv = Flat(rig.Pos[k] - p17[k]);
                    if (d <= 12f) { crowd++; continue; }
                    // a fire-role body packed in the crowd at the fire is waiting, not stuck (cause found 12-19: body on role fire, 7 m from the fire
                    // spot, 4-6 within 1.6 m, flow ready; it was counted only for being 12 m from him). The same rule as P3
                    // any role (12-19 second catch: a guard-role body 7.6 m from the fire, pressed in the crowd on the way to its post), as P3
                    if (Flat(rig.Pos[k] - x.FireSpot) <= 4f + rig.ApartM * 4f) { atFire++; continue; }
                    if (mv < 0.5f)
                    {
                        stuck++; worst = Mathf.Max(worst, d); if (stuckAt.Count < 6) stuckAt.Add($"{rig.Pos[k].x:0},{rig.Pos[k].z:0} ({d:0} m)");
                        var lf = rig.GetComponent<SwarmLife>(); int near = 0; float nn = 99f; for (int o = 0; o < rig.Count; o++) if (o != k && rig.IsAlive(o)) { float dd = Flat(rig.Pos[o] - rig.Pos[k]); if (dd < 1.6f) near++; nn = Mathf.Min(nn, dd); }
                        Log($"S stuck {k}: {rig.Doing[k]} look {rig.Look[k]} role {lf.RoleOf(k)} runTo {rig.HasRunTo[k]} ({Flat(rig.RunTo[k] - rig.Pos[k]):0.0} m) target {Flat(rig.Target - rig.Pos[k]):0.0} m, fire spot {Flat(x.FireSpot - rig.Pos[k]):0.0} m, him {d:0.0} m; flow {rig.FlowNote(k)}; climbing {rig.Climbing(k)}; within 1.6 m {near} (nearest {nn:0.00}); vel {rig.Vel[k].magnitude:0.00}");
                    }
                }
                var eye = stand + Vector3.up * 1.65f; var lookTo = x.transform.position + fw * 8f;
                yield return Shot($"s_behind_{(x == A ? "A" : "B")}{(SwarmRig.GateOldMove ? "_oldmove" : "")}_day", OnGround(rig, stand.x + side.x * 6f - fw.x * 3f, stand.z + side.z * 6f - fw.z * 3f) + Vector3.up * 1.65f, stand + fw * 1f + Vector3.up * 0.6f);
                Check(stuck == 0, $"S {x.name}: he {(gap >= 0f ? $"{gap:0.0} m behind its back" : "at its side")}; {made} spawned, {alive} alive after 20 s: {crowd} round him (12 m), waiting in the crowd at the fire {atFire}; stuck (still, further, not at the fire) {stuck}{(stuck > 0 ? " at " + string.Join(", ", stuckAt) : "")}; no-way cells {rig.StuckNow}; slides {rig.Slides - slides0}");
            }
            SwarmRig.GateOldMove = false; rig.Clear(); yield return Frames(2);
        }

        static int MendWalls() { int n = 0; foreach (var c in Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None)) { if (c.Down) n++; c.Mend(); } return n; } // the row stood up again: earlier steps may have broken cells
        static IEnumerator WallProbe(SwarmRig rig, SwarmLife life, Walker pl)
        {
            rig.Clear(); var start = OnGround(rig, 0f, -8f); pl.Place(start + Vector3.up * 0.1f, 180f); yield return Frames(10);
            var openB = rig.Blocked; rig.Blocked = (x, z) => (Mathf.Abs(x) > 19.6f && z > -16.6f && z < -15.4f) || (openB != null && openB(x, z)); rig.ReadGround();
            int g0 = life.Gnaws; int broken0 = Broken(); rig.SpawnGroup(OnGround(rig, 0f, -45f), Vector3.forward, 10, SwarmRig.Shape.Clump);
            var lastZ = new Dictionary<int, float>(); var lastNote = new Dictionary<int, string>(); float tg = Time.time; int crossed = 0;
            while (Time.time - tg < 30f)
            {
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k))
                {
                    float z = rig.Pos[k].z; string note = rig.FlowNote(k);
                    if (lastZ.TryGetValue(k, out float lz) && lz <= -16.2f && z > -16.2f) Log($"5p: {k} entered the wall row at x {rig.Pos[k].x:0.00} z {z:0.00} (t {Time.time - tg:0.0}); before: {lastNote[k]}; now: {note}");
                    if (lastZ.TryGetValue(k, out lz) && lz <= -15.8f && z > -15.8f) { crossed++; Log($"5p: {k} out the far side at x {rig.Pos[k].x:0.00} (t {Time.time - tg:0.0}); before: {lastNote[k]}; now: {note}"); }
                    lastZ[k] = z; lastNote[k] = note;
                }
                if (Broken() > broken0 && crossed > 0) break;
                yield return null;
            }
            rig.Blocked = openB; rig.ReadGround();
            Check(Broken() > broken0 || crossed == 0, $"5p: old move {SwarmRig.GateOldMove}: gnawed {life.Gnaws - g0} frames, broken {Broken() - broken0}, crossed {crossed}, slides {rig.Slides}");
        }
        // ---- SWARM-4: real health (hp each, the damage passed in), the reaction to a hit it lives through, the cost at 200 alive ----
        static IEnumerator Health(SwarmRig rig, LoopGun gun, Walker pl, FollowCamera fc)
        {
            var S = rig.settings; rig.Clear(); yield return Frames(2);
            var fw = fc.transform.forward; fw.y = 0f; fw.Normalize(); var at = pl.transform.position + fw * 9f;
            Log($"4: body health {S.hp:0}; the gun: pistol/rifle {gun.damage:0}, eye x{gun.weakX:0.0}, axe {gun.axeDmg:0}, blast {gun.blastDmg:0}, shell hit {gun.shellHitDmg:0}");
            // how many hits of this damage kill one (each on a fresh body, from the side)
            int HitsToKill(float dmg, bool weak, out string trail)
            {
                trail = ""; int k = rig.Spawn(OnGround(rig, at.x, at.z), 180f); if (k < 0) return -1;
                for (int n = 1; n <= 12; n++) { rig.HitAgent(k, dmg, rig.Pos[k] + fw * -0.5f + Vector3.up * 0.3f, weak); if (!rig.IsAlive(k)) return n; trail += $"{rig.Hp[k]:0.#} "; }
                return 99;
            }
            var cases = new (string name, float dmg, bool weak, int want)[] { ("pistol/rifle", gun.damage, false, 2), ("10 a hit", 10f, false, 2), ("30 a hit (axe as asked)", 30f, false, 1), ($"axe as set ({gun.axeDmg:0})", gun.axeDmg, false, 1),
                ("7 a hit", 7f, false, 3), ("eye, 10", 10f, true, 1), ($"blast ({gun.blastDmg:0})", gun.blastDmg, false, 1), ("blast at 20", 20f, false, 1), ("blast at 19", 19f, false, 2) };
            int okN = 0; string rows = "";
            foreach (var c in cases) { int n = HitsToKill(c.dmg, c.weak, out string tr); bool ok = n == c.want; if (ok) okN++; rows += $" [{c.name}: {n} (want {c.want}){(tr.Length > 0 ? ", hp after each " + tr.Trim() : "")}{(ok ? "" : " NOT")}]"; yield return Frames(1); }
            Check(okN == cases.Length, $"4a: hits to kill at body health {S.hp:0}: {okN}/{cases.Length} right{rows}");
            rig.Clear(); yield return Frames(2);

            // a hit it lives through: rears back (scaled by the share), flashes, knocked back, its own knock heard; a small hit still a jolt
            int f0 = rig.Flinches, s0 = rig.FlinchSounds; var r = new List<string>();
            foreach (var dmg in new[] { 10f, 4f, 1f })
            {
                int k = rig.Spawn(OnGround(rig, at.x, at.z), 180f); var v0 = rig.Vel[k]; rig.HitAgent(k, dmg, rig.Pos[k] + fw * -0.5f, false);
                var dv = rig.Vel[k] - v0; dv.y = 0f; r.Add($"{dmg:0} dmg: rear {rig.FlinchOf(k) * S.flinchDeg:0} deg, shove {dv.magnitude:0.0} m/s");
                yield return Seconds(0.08f);
            }
            Check(rig.Flinches - f0 == 3 && rig.FlinchSounds - s0 >= 3 && S.flinchVol > 0f, $"4b: hits it lives through: {string.Join("; ", r)}; flash each; its own knock heard {rig.FlinchSounds - s0}/3 (core_pulse_knock, high, {S.flinchVol:0.00} loud, under the weapon's own hit sound)");
            rig.Clear(); yield return Frames(2);
            {   // seen: a clump hit by pistol damage, one frame after
                int k0 = rig.SpawnGroup(OnGround(rig, at.x + fw.x * 4f, at.z + fw.z * 4f), -fw, 12, SwarmRig.Shape.Clump); yield return Seconds(0.6f);
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && (k % 2 == 0)) rig.HitAgent(k, gun.damage, rig.Pos[k] + fw * -0.6f + Vector3.up * 0.3f, false);
                yield return Seconds(0.1f); yield return Shot("s4_hit_bodies_rear_back", null, null);
                var side = Vector3.Cross(Vector3.up, fw); var mid = Mid(rig, out _); yield return Shot("s4b_rear_back_side", mid + side * 6f + Vector3.up * 1.6f, mid + Vector3.up * 0.4f);
            }
            rig.Clear(); yield return Frames(2);

            // the cost: 200 alive, calm, then hit 10 a frame (1 dmg each: they live, every one rears and is voiced at most every 50 ms)
            for (int g = 0; g < 4; g++) { var c = OnGround(rig, at.x + fw.x * (25f + g * 6f), at.z + fw.z * (25f + g * 6f)); rig.SpawnGroup(c, -fw, 50, SwarmRig.Shape.Clump); }
            yield return Seconds(1f); var calm = new List<float>(); var hit = new List<float>(); int alive = rig.Alive;
            for (int i = 0; i < 240; i++) { calm.Add(rig.UpdateMs); yield return null; }
            for (int i = 0; i < 240; i++)
            {
                int done = 0; for (int k = (i * 37) % Mathf.Max(1, rig.Count); done < 10 && k < rig.Count; k++) if (rig.IsAlive(k)) { rig.HitAgent(k, 1f, rig.Pos[k] + Vector3.up * 0.3f, false); done++; }
                hit.Add(rig.UpdateMs); yield return null;
            }
            calm.Sort(); hit.Sort(); float Avg(List<float> l) { float a = 0f; foreach (var v in l) a += v; return l.Count > 0 ? a / l.Count : 0f; }
            float P95(List<float> l) => l.Count > 0 ? l[(int)(0.95f * (l.Count - 1))] : 0f;
            Check(alive >= 190 && Avg(hit) < Avg(calm) + 0.15f, $"4c: the cost at {alive} alive: swarm cpu calm avg {Avg(calm):0.00} ms (95% {P95(calm):0.00}); hit 10 a frame avg {Avg(hit):0.00} ms (95% {P95(hit):0.00})");
            rig.Clear();
        }

        // FG (12-23): a charge ALONG a slope. The box it feels ahead with is 1.8 m wide and starts 0.45 m over the ground under its nose, so
        // on a side slope the hill itself reached into it: 'a rock', 0 m run, stunned, and again from the same spot. Eight such places of the real ground.
        static IEnumerator SlopeCharge(SwarmRig rig)
        {
            var host = rig.Host; var g = host.Ground; var pl = host.Player; var start = host.StartPoint; var cb = Object.FindAnyObjectByType<ColdBody>();
            holdCold = true; if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; }
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) if (o) Object.Destroy(o.gameObject); yield return Frames(3);
            var spots = new List<(Vector3 at, Vector3 fwd, float side)>(); var buf = new Collider[16];
            for (float x = -110f; x <= 110f && spots.Count < 8; x += 1.25f) for (float z = -110f; z <= 110f && spots.Count < 8; z += 1.25f) for (int d = 0; d < 16; d++)
            {
                var p = new Vector3(start.x + x, 0f, start.z + z); var f = Quaternion.Euler(0f, d * 22.5f, 0f) * Vector3.forward; var r = Vector3.Cross(Vector3.up, f);
                if (!g.Contains(p.x - 16f, p.z - 16f) || !g.Contains(p.x + 16f, p.z + 16f)) break; var nose = p + f * 2.1f; float gy = g.SurfaceHeight(nose.x, nose.z);
                float side = Mathf.Max(g.SurfaceHeight(nose.x + r.x * 0.85f, nose.z + r.z * 0.85f), g.SurfaceHeight(nose.x - r.x * 0.85f, nose.z - r.z * 0.85f)) - gy; if (side < 0.5f || side > 1.05f) continue; // 30 to 50 degrees: a slope, not a bank it scrapes along
                bool clean = true; // no real rock face and nothing solid on the first 6 m
                for (float s = 0f; s <= 6f && clean; s += 0.25f) for (int k = -1; k <= 1; k++)
                { var n = nose + f * s + r * (0.8f * k); var b = n - f * 0.5f; if (g.SurfaceHeight(n.x, n.z) - g.SurfaceHeight(b.x, b.z) > 0.38f || g.WaterDepth(n.x, n.z) > 0.05f) clean = false; }
                if (clean) { int c = Physics.OverlapCapsuleNonAlloc(new Vector3(p.x, gy + 1f, p.z), new Vector3(nose.x, gy + 1f, nose.z) + f * 7f, 2.2f, buf, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < c; i++) if (!buf[i].name.EndsWith(" ground") && !(buf[i] is CharacterController)) clean = false; }
                foreach (var o in spots) if (Flat(o.at - p) < 5f) clean = false; foreach (var sl in SwarmSleeper.All) if (sl && Flat(sl.transform.position - p) < 14f) clean = false;
                if (clean) { p.y = g.SurfaceHeight(p.x, p.z); spots.Add((p, f, side)); break; }
            }
            int crash = 0, ran = 0, never = 0; string all = "";
            foreach (var s in spots)
            {
                var to = s.at + s.fwd * 12f; pl.Place(OnGround(rig, to.x, to.z) + Vector3.up * 0.1f, 0f); var br = SwarmBreaker.Make(s.at, s.fwd); float t = Time.time; float most = 0f;
                while (Time.time - t < 8f && br && br.Crashes == 0 && most < 3f) { pl.Place(OnGround(rig, to.x, to.z) + Vector3.up * 0.1f, 0f); if (br.Now == SwarmBreaker.State.Charge) most = Mathf.Max(most, br.ChargeRan); yield return null; }
                bool shortCrash = br.Crashes > 0 && br.ChargeRan < 0.5f; if (shortCrash) crash++; else if (most >= 0.5f) ran++; else never++;
                all += $" [{s.at.x:0},{s.at.z:0} side rise {s.side:0.00} m: {(br.Crashes > 0 ? $"crashed into {br.LastCrash} ({br.LastCrashOn}) after {br.ChargeRan:0.0} m" : $"ran {most:0.0} m")}]";
                Object.Destroy(br.gameObject); yield return Frames(2);
            }
            Check(spots.Count >= 4 && crash == 0 && never == 0, $"FG: charges along a side slope, no crash at under 0.5 m: {spots.Count} places, {ran} ran, {crash} crashed at once, {never} never charged:{all}");
            pl.Place(start + Vector3.up * 0.1f, 0f); yield return Frames(3);
        }

        // FT (Lead 12-23): a thin tree (under treeSmashCm) goes down and it charges on; a thick one stops it as a rock does
        static IEnumerator TreeCharge(SwarmRig rig)
        {
            var host = rig.Host; var g = host.Ground; var pl = host.Player; var start = host.StartPoint; var axe = Object.FindAnyObjectByType<WoodAxe>(); var fire = Object.FindAnyObjectByType<WoodFireRig>();
            if (!axe || !fire) { Check(false, "FT: no axe or no wood in the scene"); yield break; }
            holdCold = true; rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) if (o) Object.Destroy(o.gameObject); yield return Frames(3);
            // a clear, level lane, 20 m long
            Vector3 at = Vector3.zero, fwd = Vector3.forward; bool got = false; var buf = new Collider[16];
            for (float r = 0f; r <= 90f && !got; r += 6f) for (int d = 0; d < 24 && !got; d++)
            {
                var p = start + Quaternion.Euler(0f, d * 15f, 0f) * Vector3.forward * r; var f = Quaternion.Euler(0f, d * 45f, 0f) * Vector3.forward; if (!g.Contains(p.x - 24f, p.z - 24f) || !g.Contains(p.x + 24f, p.z + 24f)) continue; bool ok = true; float y0 = g.SurfaceHeight(p.x, p.z);
                for (float s = -2f; s <= 20f && ok; s += 1f) for (int k = -1; k <= 1; k++) { var q = p + f * s + Vector3.Cross(Vector3.up, f) * k * 1.5f; if (Mathf.Abs(g.SurfaceHeight(q.x, q.z) - y0) > 0.45f || g.WaterDepth(q.x, q.z) > 0.05f) ok = false; }
                if (ok) { int c = Physics.OverlapCapsuleNonAlloc(p + Vector3.up - f * 2f, p + Vector3.up + f * 20f, 2.4f, buf, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < c; i++) if (!buf[i].name.EndsWith(" ground") && !(buf[i] is CharacterController) && !buf[i].attachedRigidbody) ok = false; }
                foreach (var sl in SwarmSleeper.All) if (sl && Flat(sl.transform.position - p) < 26f) ok = false; if (ok) { got = true; at = p; at.y = y0; fwd = f; }
            }
            if (!got) { Check(false, "FT: no clear level lane of 20 m near the start"); yield break; }
            foreach (float cm in new[] { 9f, 14f, 16f, 32f })
            {
                bool thin = cm < 15f; var foot = at + fwd * 7f; foot.y = g.SurfaceHeight(foot.x, foot.z); var tree = axe.PlantAt(foot, cm, cm * 0.4f, 5f, "gate tree"); var to = at + fwd * 15f; int wood0 = fire.W.Pieces.Count;
                pl.Place(OnGround(rig, to.x, to.z) + Vector3.up * 0.1f, 0f); yield return Frames(3); var br = SwarmBreaker.Make(at, fwd); float t = Time.time, most = 0f;
                while (Time.time - t < 9f && br.Crashes == 0 && most < 8.5f) { pl.Place(OnGround(rig, to.x, to.z) + Vector3.up * 0.1f, 0f); if (br.Now == SwarmBreaker.State.Charge) most = Mathf.Max(most, br.ChargeRan); yield return null; }
                int sm = br.TreesSmashed, cr = br.Crashes; float ran = br.ChargeRan; string on = br.LastCrash; int again = 0; if (!thin) { float t2 = Time.time; while (Time.time - t2 < 25f) { pl.Place(OnGround(rig, to.x, to.z) + Vector3.up * 0.1f, 0f); yield return null; } again = br.Crashes - cr; }
                Object.Destroy(br.gameObject); yield return Seconds(thin ? 2.5f : 0.1f); bool stands = axe.Trees.Contains(tree); int wood = fire.W.Pieces.Count - wood0;
                if (thin) Check(sm == 1 && cr == 0 && most >= 8.5f && !stands && wood > 0, $"FT: a {cm:0} cm tree 7 m ahead: smashed {sm}, crashes {cr}, it ran on to {most:0.0} m, the tree is {(stands ? "standing" : "down")}, {wood} pieces of wood lie there");
                else { Check(sm == 0 && cr >= 1 && stands && ran > 0.5f, $"FT: a {cm:0} cm tree 7 m ahead: crashed into {on} after {ran:0.0} m, the tree stands"); Log($"FT measure: held behind that tree 25 s more, it crashed {again} times again"); }
                foreach (var p in fire.W.Pieces.GetRange(wood0, Mathf.Max(0, wood))) fire.PlaceAt(p, at - fwd * 14f + Vector3.up * 0.1f, fwd); if (axe.Trees.Remove(tree) && tree.Go) Object.Destroy(tree.Go.gameObject); yield return Frames(3); // out of the lane
            }
            // for the Watcher raid's plan: what moving the path window costs
            rig.SpawnGroup(OnGround(rig, start.x + 20f, start.z), Vector3.left, 30, SwarmRig.Shape.Clump); yield return Seconds(2f); var site0 = rig.Site; float calm = 0f; for (int i = 0; i < 60; i++) { calm = Mathf.Max(calm, rig.UpdateMs); yield return null; }
            rig.SetSite(site0 + new Vector3(16f, 0f, 0f)); float big = 0f, tt = Time.time; int blind = 0; for (int i = 0; i < 120; i++) { yield return null; big = Mathf.Max(big, rig.UpdateMs); if (rig.IsAlive(0) && rig.FlowNote(0).Contains("ready False")) blind++; }
            Log($"FT measure: the path window moved 16 m with {rig.Alive} alive: worst swarm frame {big:0.0} ms (before {calm:0.0}), {blind} frames with no way known"); rig.SetSite(site0); rig.Clear(); pl.Place(start + Vector3.up * 0.1f, 0f); yield return Frames(5);
        }

        // FS (Lead 12-23): the SWARM kills him with a breaker hunting him close by: does the breaker drop him as after its own kill?
        // Six deaths: the breaker walking up / winding up / charging, him waking 35 m off or right where he fell.
        static IEnumerator SwarmDeath(SwarmRig rig)
        {
            var cb = Object.FindAnyObjectByType<ColdBody>(); var life = rig.GetComponent<SwarmLife>(); if (!cb) { Check(false, "FS: no cold body"); yield break; }
            var pl = rig.Host.Player; var start = rig.Host.StartPoint; var oldWake = cb.WakeAt; float bite0 = life.settings.biteHurt; int good = 0; string all = "";
            holdCold = false; holdHealth = false; cb.Hold = false;
            for (int c = 0; c < 6; c++)
            {
                var want = c % 3 == 0 ? SwarmBreaker.State.Walk : c % 3 == 1 ? SwarmBreaker.State.WindUp : SwarmBreaker.State.Charge; bool here = c >= 3;
                rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) if (o) Object.Destroy(o.gameObject);
                yield return Frames(2); cb.Health = 100f; cb.Warmth = 100f; var at = OnGround(rig, start.x + 30f, start.z + 20f); pl.Place(at + Vector3.up * 0.1f, 0f);
                float t = Time.time; while (Time.time - life.WokeT < life.settings.wokeGraceS + 0.5f && Time.time - t < 12f) { cb.Health = 100f; cb.Warmth = 100f; yield return null; }
                cb.WakeAt = () => (here ? at : OnGround(rig, at.x - 35f, at.z), 0f); life.settings.biteHurt = 0f; // no bite counts till the breaker is where the case wants it
                rig.SpawnGroup(OnGround(rig, at.x - 5f, at.z), Vector3.right, 8, SwarmRig.Shape.Clump);
                var br = SwarmBreaker.Make(OnGround(rig, at.x, at.z + (want == SwarmBreaker.State.Walk ? 24f : 19f)), Vector3.back);
                t = Time.time; bool ready = false; while (Time.time - t < 20f && !ready) { cb.Health = 100f; cb.Warmth = 100f; ready = br.Hunting && br.Now == want && rig.Chasers > 0; if (!ready) yield return null; }
                int hits0 = br.PlayerHits, deaths0 = cb.Deaths; life.settings.biteHurt = 1000f; t = Time.time; // the next bite kills
                while (!cb.Dying && Time.time - t < 6f) { cb.Warmth = 100f; yield return null; }
                bool fell = cb.Dying; string cause = fell ? cb.Cause : "nobody"; var atFall = br.Now; bool hunting = br.Hunting; life.settings.biteHurt = bite0; yield return Frames(3);
                bool lost = !br.Hunting && br.LostDown, calm = br.Now != SwarmBreaker.State.WindUp && br.Now != SwarmBreaker.State.Charge; int chasers = rig.Chasers, bad = 0; float upAt = -1f, wound = -1f;
                t = Time.time;
                while (Time.time - t < 20f)
                {
                    cb.Warmth = 100f; if (upAt < 0f && fell && !cb.Dying) upAt = Time.time;
                    bool threat = br.Now == SwarmBreaker.State.WindUp || br.Now == SwarmBreaker.State.Charge;
                    if (cb.Dying && (br.Hunting || threat)) bad++;
                    if (upAt > 0f) { if (threat && wound < 0f) wound = Time.time - upAt; if (Time.time - upAt > br.settings.wokeGraceS) break; }
                    yield return null;
                }
                bool ok = ready && fell && cause == "the machines tore you down" && lost && calm && chasers == 0 && bad == 0 && upAt > 0f && wound < 0f && cb.Deaths == deaths0 + 1 && br.PlayerHits == hits0;
                if (ok) good++;
                all += $" [{want}, wakes {(here ? "where he fell" : "35 m off")}: {(ok ? "ok" : "NOT")}: ready {ready}, killed by \"{cause}\", at the fall {atFall} hunting {hunting}; 3 frames on: lost him {lost}, {br.Now}, swarm chasing {chasers}; hunting or charging while he lay {bad} frames; up {upAt > 0f}, wound up {(wound < 0f ? "no" : $"{wound:0.0} s after")} in {br.settings.wokeGraceS:0} s; breaker hits {br.PlayerHits - hits0}, deaths {cb.Deaths - deaths0}]";
                Log("FS" + all.Substring(all.LastIndexOf(" [")));
            }
            Check(good == 6, $"FS: the swarm kills him with a breaker on him: it drops him in {good} of 6");
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) if (o) Object.Destroy(o.gameObject); life.settings.biteHurt = bite0; cb.WakeAt = oldWake; holdCold = true; cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; pl.Place(start + Vector3.up * 0.1f, 0f); yield return Frames(3);
        }

        static IEnumerator DeathLoop(SwarmRig rig)
        {
            var a = Object.FindAnyObjectByType<SwarmSleeper>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var W = Object.FindAnyObjectByType<WoodFireRig>();
            if (!a || !cb) { Check(false, "F: no sleeper or no cold body"); yield break; }
            var host = rig.Host; var pl = host.Player; var start = host.StartPoint;
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject);
            var bp = OnGround(rig, start.x + 45f, start.z + 30f);
            var b = new GameObject("Sleeper B").AddComponent<SwarmSleeper>(); b.transform.SetPositionAndRotation(bp, Quaternion.Euler(0f, 200f, 0f)); b.layFire = false;
            a.enabled = true; a.Refreeze(); a.GateFaceC = 0f; yield return Frames(5);
            float t = Time.time; while (b.Thaw < 0.001f && Time.time - t < 3f) yield return null;
            b.GateFaceC = a.settings.fullC; t = Time.time; while (!b.Leads && Time.time - t < 10f) yield return null; // B is lit and leads
            // the wake spot: 35 m from both
            var ap = a.transform.position; var ab = bp - ap; ab.y = 0f; float half = ab.magnitude * 0.5f; var mid = ap + ab * 0.5f;
            var perp = Vector3.Cross(Vector3.up, ab.normalized); float h = half < 35f ? Mathf.Sqrt(35f * 35f - half * half) : 0f;
            var wake = OnGround(rig, mid.x + perp.x * h, mid.z + perp.z * h);
            var oldWake = cb.WakeAt; cb.WakeAt = () => (wake, 0f);
            holdCold = false; holdHealth = false; cb.Hold = false; cb.Warmth = 100f; cb.Health = 100f; yield return Frames(2);
            Log($"F: sleepers {Flat(ab):0} m apart (B lit, leads {b.Leads}); the wake spot {Flat(wake - ap):0} m from A, {Flat(wake - bp):0} m from B; health on {cb.Cold.healthOn}");
            var fw = (b.FireSpot - wake); fw.y = 0f; fw.Normalize();
            var br = SwarmBreaker.Make(OnGround(rig, wake.x + fw.x * 14f, wake.z + fw.z * 14f), -fw); yield return Frames(3);
            var fl = Object.FindAnyObjectByType<SwarmLife>(); float bite0 = fl.settings.biteHurt; fl.settings.biteHurt = 0f; // the breaker's deaths are the test: he has 30 health and the lit sleeper's waves bite
            int deaths = 0; bool allOk = true; var lines = new List<string>();
            for (int round = 1; round <= 3; round++)
            {
                // him 14 m in front of the breaker, weak: one hit kills
                var bpos = br.transform.position; var toB = wake - bpos; toB.y = 0f; toB = toB.sqrMagnitude > 0.01f ? toB.normalized : -fw;
                if (round > 1) { var at = OnGround(rig, bpos.x + toB.x * 14f, bpos.z + toB.z * 14f); pl.Place(at + Vector3.up * 0.1f, Mathf.Atan2(-toB.x, -toB.z) * Mathf.Rad2Deg); }
                else pl.Place(wake + Vector3.up * 0.1f, Mathf.Atan2(-toB.x, -toB.z) * Mathf.Rad2Deg);
                yield return Frames(2); cb.Warmth = 100f; if (cb.Cold.healthOn) cb.Health = 30f; else cb.Warmth = 30f;
                int d0 = cb.Deaths, hits0 = br.PlayerHits; string said0 = W ? W.LastSay : "";
                t = Time.time; while (!cb.Dying && Time.time - t < 30f) { if (cb.Cold.healthOn) cb.Warmth = 100f; yield return null; }
                bool fell = cb.Dying; string causeThen = fell ? cb.Cause : "nobody killed him in 30 s"; // at the fall: a later death must not lend this one its words
                bool killedByIt = cb.Dying && br && br.Now != SwarmBreaker.State.Dead && cb.Cause == "a breaker ran you down";
                yield return Frames(3);
                bool lostHim = br && !br.Hunting; int chasers = rig.Chasers;
                t = Time.time; while (cb.Deaths == d0 && Time.time - t < 10f) yield return null; // the wake
                float wokeAt = Time.time; var woke = pl.transform.position; bool woken = cb.Deaths > d0;
                // 14 s after the wake: it must not wind up, charge or hit him; it walks back toward the lit fire
                float d0Fire = br ? Flat(br.transform.position - b.FireSpot) : 0f; bool wound = false, woundEarly = false; float woundAt = -1f, woundD = 0f; int hitsAfter = br ? br.PlayerHits : 0;
                while (Time.time - wokeAt < 14f) { if (cb.Cold.healthOn) cb.Warmth = 100f; if (br && !wound && (br.Now == SwarmBreaker.State.WindUp || br.Now == SwarmBreaker.State.Charge)) { wound = true; woundAt = Time.time - wokeAt; woundD = Flat(br.transform.position - pl.transform.position); woundEarly = br.LostDown || woundAt < br.settings.wokeGraceS; } if (W && W.LastSay != said0 && !lines.Contains(W.LastSay)) lines.Add(W.LastSay); yield return null; }
                float d1Fire = br ? Flat(br.transform.position - b.FireSpot) : 0f; bool safe = !woundEarly && br && br.PlayerHits == hitsAfter && cb.Deaths == d0 + 1 && !cb.Dying;
                // WAKE-LOOP (Lead 12-19): it no longer walks back to the lit fire (he wakes by it); it leaves the wake spot past the reach and stands
                float rch = SwarmLife.I ? SwarmLife.I.settings.reachM : 25f, fromWake = br ? Flat(br.transform.position - woke) : 0f;
                bool ok = killedByIt && lostHim && chasers == 0 && woken && safe && br && fromWake >= rch + 5f - 0.5f; // past the reach (still leaving or standing)
                if (ok) deaths++; else allOk = false;
                Log($"F round {round}: killed by the breaker {killedByIt} (cause \"{causeThen}\", breaker alive {br && br.Now != SwarmBreaker.State.Dead}); at the fall it lost him {lostHim}, swarm chasing {chasers}; woke {woken} {Flat(woke - bp):0} m from B; the next 14 s: wound up {wound}{(wound ? $" at {woundAt:0.0} s, {woundD:0} m from him, {(woundEarly ? "TOO EARLY (still lost or in the grace)" : "after the grace, home again, him in reach: the SWARM-2 rule")}" : "")}, hits {(br ? br.PlayerHits - hitsAfter : -1)}, deaths {cb.Deaths - d0}; breaker to the lit fire {d0Fire:0} -> {d1Fire:0} m, from the wake spot {fromWake:0} m (reach {rch:0}), clear {(br && br.ClearOfWake)}");
            }
            bool oneLine = !lines.Exists(l => l.Contains("froze"));
            Check(allOk && deaths == 3 && oneLine, $"F: three breaker deaths in a row, two sleepers: {deaths} of 3 clean; lines said after the wakes: {string.Join(" / ", lines)}");
            fl.settings.biteHurt = bite0; yield return Shot("f_after_three_deaths", null, null);
            cb.WakeAt = oldWake; holdCold = true; cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f;
            if (br) Object.Destroy(br.gameObject); Object.Destroy(b.gameObject); a.GateFaceC = -1f; rig.Clear(); yield return Frames(2);
        }

        // E. two sleepers in one scene (SiegePlay): only the lit one thaws, pulses and leads the swarm; both blocks stay closed to the flow
        static IEnumerator TwoSleepers(SwarmRig rig)
        {
            var a = Object.FindAnyObjectByType<SwarmSleeper>(); if (!a) { Check(false, "E: no sleeper"); yield break; }
            var start = rig.Host.StartPoint; var bp = OnGround(rig, start.x + 45f, start.z + 30f);
            var b = new GameObject("Sleeper B").AddComponent<SwarmSleeper>(); b.transform.SetPositionAndRotation(bp, Quaternion.Euler(0f, 200f, 0f)); b.layFire = false;
            a.enabled = true; a.Refreeze(); a.GateFaceC = 0f; yield return Frames(5);
            float t = Time.time; while (!b.Leads && b.Thaw < 0.001f && Time.time - t < 3f) yield return null; // b armed
            b.GateFaceC = a.settings.fullC; Time.timeScale = 3f; int aP = a.Pulses;
            t = Time.time; while (b.Pulses < 3 && Time.time - t < 200f) yield return null; Time.timeScale = 1f;
            bool blocksA = rig.Blocked != null && rig.Blocked(a.transform.position.x, a.transform.position.z), blocksB = rig.Blocked != null && rig.Blocked(bp.x, bp.z);
            Check(b.Pulses >= 3 && a.Pulses == aP && b.Leads && !a.Leads && a.Thaw < 0.001f && blocksA && blocksB,
                $"E: two sleepers {Flat(bp - a.transform.position):0} m apart, B lit: B pulses {b.Pulses}, thaw {b.Thaw:0.00}, leads {b.Leads}; A (unlit) pulses {a.Pulses - aP}, thaw {a.Thaw:0.000}, leads {a.Leads}; both blocks closed to the flow {blocksA} {blocksB}; B spawned {b.Spawned}");
            Object.Destroy(b.gameObject); a.GateFaceC = -1f; yield return Frames(2);
        }

        // ===== SWARM-1c: the sleeper: stall, thaw + pulses + waves, the take, the carry and the escape =====
        static bool holdHealth;
        static IEnumerator Sleeper(SwarmRig rig, SwarmSleeper slp, WoodFireRig W, ColdBody cb, SwarmLife life)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var S = slp.settings;
            slp.enabled = true; slp.Arm(); holdHealth = true; yield return Frames(5);
            { float tl = Time.time; while (slp.LaidPieces == 0 && Time.time - tl < 4f) yield return null; } // it lays the fire once it finds the fire rig (looked for once a second)
            var spot = slp.FireSpot; spot.y = host.Ground.SurfaceHeight(spot.x, spot.z); var side = slp.transform.right;
            var stand = spot + side * -2.6f; pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(5);
            int laid = 0; float near = 999f; foreach (var p in W.W.Pieces) { float f = Flat(p.Mid - spot); near = Mathf.Min(near, f); if (f < 0.7f) laid++; }
            Log($"C0 pieces in the wood fire {W.W.Pieces.Count}, the nearest to the spot {near:0.0} m; the sleeper laid {slp.LaidPieces}");
            if (laid < 6) { float gone = slp.RelayFire(); yield return Frames(10); laid = 0; foreach (var p in W.W.Pieces) if (Flat(p.Mid - spot) < 0.7f) laid++; Log($"C0 the laid fire had been moved {gone:0.0} m on average by the checks before it; laid again: {laid} pieces"); }
            Log($"C0: the sleeper at {slp.transform.position.x:0},{slp.transform.position.z:0}, fire spot {spot.x:0.0},{spot.z:0.0}, laid fire {laid} pieces; flow site moved to the sleeper; thaw {slp.Thaw:0.00}");
            yield return Shot("c0_sleeper_cold", spot + side * -5f + Vector3.up * 2.5f - slp.transform.forward * -6f, slp.transform.position + Vector3.up * 1f);

            // C1. no fire, then a weak one too far off: the thaw stalls
            float th0 = slp.Thaw; yield return Seconds(4f); float th1 = slp.Thaw;
            var weakAt = spot + slp.transform.forward * 3.2f; weakAt.y = host.Ground.SurfaceHeight(weakAt.x, weakAt.z);
            var weak = W.W.Make("twig", 0.02f, weakAt - side * 0.25f, weakAt + side * 0.25f); W.W.Pieces.Add(weak); W.PlaceAt(weak, weakAt, side, true); W.W.Light(weak, weak.Mid, false);
            yield return Seconds(1.5f); float th2 = slp.Thaw, fMax = 0f; float tw = Time.time; while (Time.time - tw < 5f) { fMax = Mathf.Max(fMax, slp.FaceC); yield return null; }
            Check(th1 - th0 < 1e-4f && slp.Thaw - th2 < 0.002f, $"C1: the thaw stalls: no fire {th0:0.000} -> {th1:0.000} in 4 s; one kindling burning 5.4 m from the face (felt there at most {fMax:0.0} C, stall below {S.stallC:0}) {th2:0.000} -> {slp.Thaw:0.000} in 5 s; pulses {slp.Pulses}");

            // C2. light the laid fire; the thaw runs, the pulses quicken, waves come (the gate defends the fire: any within 9 m of it dies)
            foreach (var p in W.W.Pieces) if (Flat(p.Mid - spot) < 0.7f && p.Kind == "twig") W.W.Light(p, p.Mid, false);
            float t0 = Time.time; Time.timeScale = 3f; int defended = 0, fed = 0; float feedT = -99f, faceSum = 0f; int faceN = 0; bool ringShot = false, midShot = false; int heardKnock = 0, pulsesSeen = slp.Pulses;
            int brGone = 0; bool eyeShot = false, nightShot = false; var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>();
            var pile = new List<GE.Survival.Fire.WoodPiece>(); foreach (var p in W.W.Pieces) if (Flat(p.Mid - (spot + slp.transform.right * 2.4f)) < 1f && !p.AnyBurning) pile.Add(p);
            while (!slp.Thawed && Time.time - t0 < 420f)
            {
                faceSum += slp.FaceC; faceN++;
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - spot) < 9f) { rig.HitAgent(k, 10f, rig.Pos[k] + Vector3.up * 0.5f, true); defended++; }
                foreach (var br in SwarmBreaker.All.ToArray()) if (Flat(br.transform.position - spot) < 24f) { Object.Destroy(br.gameObject); brGone++; }
                if (slp.FaceC < S.fullC && Time.time - feedT > 25f && pile.Count > 0 && Time.time - t0 > 20f) { feedT = Time.time; var lg = pile[pile.Count - 1]; pile.RemoveAt(pile.Count - 1); W.PlaceAt(lg, spot + Vector3.up * 0.2f + Random.insideUnitSphere * 0.1f, Quaternion.Euler(0f, Random.value * 180f, 0f) * Vector3.right, true); fed++; }
                if (slp.Pulses > pulsesSeen)
                {
                    pulsesSeen = slp.Pulses; yield return null;
                    foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (src.isPlaying && src.clip && src.clip.name.StartsWith("core_pulse_knock")) { heardKnock++; break; }
                    if (ringShot && !eyeShot && slp.Thaw > 0.36f) { eyeShot = true; Time.timeScale = 1f; yield return RingNear(slp); yield return Shot("c2b_ring_eye_day", spot + side * -3f + Vector3.up * 1.8f - slp.transform.forward * -1f, spot + side * -3f + Vector3.up * 0.2f + side * -30f); Time.timeScale = 3f; }
                    else if (eyeShot && !nightShot && slp.Thaw > 0.42f && one && one.Clock != null)
                    {
                        nightShot = true; Time.timeScale = 1f; float keepT = one.Clock.T; var ds = one.DaySettings.clock;
                        one.Clock.Set(GE.Survival.One.DayClock.DayS(ds) + GE.Survival.One.DayClock.NightS(ds) * 0.5f); yield return RingNear(slp);
                        yield return Shot("c2c_ring_eye_night", spot + side * -3f + Vector3.up * 1.8f - slp.transform.forward * -1f, spot + side * -3f + Vector3.up * 0.2f + side * -30f);
                        yield return Shot("c2d_ring_high_night", slp.transform.position + new Vector3(-14f, 16f, -26f), slp.transform.position + new Vector3(8f, 0f, 0f));
                        one.Clock.Set(keepT); Time.timeScale = 3f;
                    }
                    if (!ringShot && slp.Thaw > 0.3f) { ringShot = true; Time.timeScale = 1f; yield return Seconds(0.7f); yield return Shot("c2_pulse_ring", slp.transform.position + new Vector3(-14f, 16f, -26f), slp.transform.position + new Vector3(8f, 0f, 0f)); Time.timeScale = 3f; }
                }
                if (!midShot && slp.Thaw > 0.55f) { midShot = true; Time.timeScale = 1f; yield return Shot("c3_ice_half", spot + side * -2.2f + Vector3.up * 1.6f + slp.transform.forward * 1.2f, slp.transform.position + Vector3.up * 1.2f); Time.timeScale = 3f; }
                yield return null;
            }
            Time.timeScale = 1f; float thawGame = Time.time - t0;
            var iv = new List<string>(); for (int i = 1; i < slp.PulseTimes.Count; i++) iv.Add((slp.PulseTimes[i] - slp.PulseTimes[i - 1]).ToString("0.0"));
            Check(slp.Thawed && slp.Pulses >= 5 && slp.Spawned > 0 && slp.MaxAliveSeen <= S.maxAlive && slp.Spawned <= S.totalMax,
                $"C2: thawed {slp.Thawed} after {thawGame:0} s (game); face warmth avg {(faceN > 0 ? faceSum / faceN : 0f):0} C; {slp.Pulses} pulses, gaps {string.Join(" ", iv)} s; waves {string.Join(" ", slp.WaveSizes)}; spawned {slp.Spawned} (max {S.totalMax}), most alive at once {slp.MaxAliveSeen} (max {S.maxAlive}); the gate killed {defended} at the fire, removed {brGone} breakers and fed {fed} logs; knock heard at {heardKnock} of the pulses; breakers sent {slp.Breakers}");
            yield return Shot("c4_thawed", spot + side * -2.4f + Vector3.up * 1.7f + slp.transform.forward * 1.6f, slp.transform.position + Vector3.up * 1.2f);

            // C2b. the crowd: frozen again, NO defence; the warmth at the face held at full (a real crowd tears the fire apart, so the
            // fire cannot carry this run); the thaw at x3 till 2/3, then the last minute in real time, measured
            yield return Crowd(rig, slp, pl, stand);
            yield return Approach(rig, slp, pl, stand, false); yield return Approach(rig, slp, pl, stand, true);

            // C3. the take: aimed at the core, the word, hold F
            rig.Clear(); var core = slp.transform.position + Vector3.up * S.blockM.y * 0.55f + slp.transform.forward * (S.blockM.z * 0.5f);
            var at = core + slp.transform.forward * 1.6f; at.y = host.Ground.SurfaceHeight(at.x, at.z); pl.Place(at + Vector3.up * 0.1f, 0f); yield return Frames(4);
            yield return GateInput.LookAt(fc, core, 1f, 60); yield return Frames(4);
            // CORE-F-1: the word is read where he reads it, off the one HUD as it is drawn; the real F is held, and the bag must say and take nothing in it
            var hud = Object.FindAnyObjectByType<GE.Survival.Hud.GameHud>(); string OnHud(string part) { if (hud) foreach (var n in hud.OnScreen) if (n == part) return hud.Written(part); return ""; }
            string word = OnHud(GE.Survival.Hud.HudParts.PromptWord), key = OnHud(GE.Survival.Hud.HudParts.PromptKey); bool aimed = slp.Aimed; var bag = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
            yield return Shot("c5_take_word", null, null);
            float th = Time.time; while (W.SayNow != "" && Time.time - th < 6f) yield return null; int got0 = bag.Stored + bag.Gathered + W.Hands.Count; string says = ""; th = Time.time; GateInput.Hold(UnityEngine.InputSystem.Key.F, true);
            while (!slp.Taken && Time.time - th < 4f) { if (W.SayNow != "") says = W.SayNow; yield return null; } float held = Time.time - th; GateInput.Hold(UnityEngine.InputSystem.Key.F, false); yield return Frames(4); if (W.SayNow != "") says = W.SayNow; int got1 = bag.Stored + bag.Gathered + W.Hands.Count;
            Check(aimed && key == "F" && word == "hold to take the core" && slp.Taken && says == "" && got1 == got0, $"C3: the take: aimed {aimed}, drawn on the HUD \"{key} {word}\", taken {slp.Taken} after F held {held:0.0} s; the bag said \"{says}\" and took {got1 - got0} in it");
            yield return Frames(3); yield return Shot("c6_carried", pl.transform.position + pl.transform.forward * -3.5f + Vector3.up * 2.2f + pl.transform.right * 1.5f, pl.transform.position + Vector3.up * 1.2f);

            // C4. the carry: run east; carried pulses slow down and call the swarm; at 150 m the core goes dark and the swarm loses him
            for (int i = 0; i < 3; i++) rig.SpawnGroup(OnGround(rig, slp.transform.position.x + 30f, -30f + i * 30f), Vector3.left, 5, SwarmRig.Shape.Clump);
            int p0 = slp.Pulses; float tc = Time.time; var start = pl.transform.position; var end = slp.transform.position + Vector3.right * (S.escapeM + 3f); end.z = start.z;
            int chasersMax = 0; float distAtEscape = -1f;
            while (!slp.Escaped && Time.time - tc < 60f)
            {
                var p = Vector3.MoveTowards(pl.transform.position, end, 5.5f * Time.deltaTime); p.y = host.Ground.SurfaceHeight(p.x, p.z); pl.Place(p + Vector3.up * 0.05f, 90f);
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - p) < 2.5f) rig.HitAgent(k, 10f, rig.Pos[k], true); // the gate shoots the ones that reach him
                chasersMax = Mathf.Max(chasersMax, rig.Chasers); yield return null;
            }
            distAtEscape = Flat(pl.transform.position - slp.transform.position);
            var civ = new List<string>(); for (int i = p0 + 1; i < slp.PulseTimes.Count; i++) civ.Add((slp.PulseTimes[i] - slp.PulseTimes[i - 1]).ToString("0.0"));
            Vector3 mid0 = Mid(rig, out int alive0); float d0 = Flat(mid0 - pl.transform.position);
            yield return Seconds(5f); int pAfter = slp.Pulses; yield return Seconds(4f);
            Vector3 mid1 = Mid(rig, out int alive1); float d1 = Flat(mid1 - pl.transform.position);
            Check(slp.Escaped && slp.Pulses == pAfter && rig.Chasers == 0 && (alive1 == 0 || d1 > d0),
                $"C4: the carry: {slp.Pulses - p0} carried pulses, gaps {string.Join(" ", civ)} s (slowing toward {S.carryEveryS.y:0}); most chasing at once {chasersMax}; escaped {slp.Escaped} at {distAtEscape:0} m from the sleeper after {Time.time - tc - 9f:0} s; after: no more pulses ({slp.Pulses == pAfter}), chasing {rig.Chasers}, the swarm {d0:0} -> {d1:0} m from him ({alive1} alive)");
            yield return Shot("c7_escaped", pl.transform.position + new Vector3(-6f, 4f, -6f), pl.transform.position + Vector3.left * 20f);
            Log($"heard: core_pulse_knock {(Resources.Load<AudioClip>("Sfx/core_pulse_knock_01") ? "found" : "MISSING")}, core_whine_rise {(Resources.Load<AudioClip>("Sfx/core_whine_rise_02") ? "found" : "MISSING")}, ice_crack_big {(Resources.Load<AudioClip>("Sfx/ice_crack_big_01") ? "found" : "MISSING")} (unjudged placeholders)");
            holdHealth = false; rig.Clear();
        }
        // eye-level ring stills: the next ring, caught as it passes about 12-14 m out (looking out from beside the fire)
        static IEnumerator RingNear(SwarmSleeper slp)
        {
            float t = Time.time; while (slp.RingR > 9f && Time.time - t < 25f) yield return null;
            t = Time.time; while (slp.RingR < 13f && Time.time - t < 30f) yield return null;
            Log($"ring still at radius {slp.RingR:0.0} m");
        }
        // C2c (Lead 12-19): can he SEE a mass coming? From the fire at eye level, looking out: a wave of 35 walks in from 60 m while 70 more come
        // from three other sides (105+ alive); stills as the wave's middle passes 60, 45, 30, 20, 15, 10 and 5 m; the fog numbers logged
        static IEnumerator Approach(SwarmRig rig, SwarmSleeper slp, Walker pl, Vector3 stand, bool night, string suffix = "")
        {
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); float keepT = one && one.Clock != null ? one.Clock.T : 0f;
            if (night && one && one.Clock != null) { var ds = one.DaySettings.clock; one.Clock.Set(GE.Survival.One.DayClock.DayS(ds) + GE.Survival.One.DayClock.NightS(ds) * 0.5f); }
            rig.Clear(); foreach (var br in SwarmBreaker.All.ToArray()) Object.Destroy(br.gameObject);
            bool slpOn = slp.enabled; slp.enabled = false; // no pulse waves in the frame: only the counted ones
            var fw = slp.transform.forward; fw.y = 0f; fw.Normalize(); var at = stand; pl.Place(at + Vector3.up * 0.1f, Mathf.Atan2(fw.x, fw.z) * Mathf.Rad2Deg);
            rig.FollowPlayer = true; holdHealth = true; Time.timeScale = 1f; yield return Seconds(1.5f);
            var side = Vector3.Cross(Vector3.up, fw);
            foreach (var d in new[] { -fw, side, -side }) { var c = OnGround(rig, at.x + d.x * 45f, at.z + d.z * 45f); rig.SpawnGroup(c, at - c, 24, SwarmRig.Shape.Clump); }
            var before = new bool[rig.Count + 64]; for (int k = 0; k < rig.Count; k++) before[k] = rig.IsAlive(k);
            var wc = OnGround(rig, at.x + fw.x * 62f, at.z + fw.z * 62f); rig.SpawnGroup(wc, at - wc, 35, SwarmRig.Shape.Clump);
            var wave = new List<int>(); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && (k >= before.Length || !before[k])) wave.Add(k);
            string tag = night ? "night" : "day";
            Log($"C2c {tag}: fog {(RenderSettings.fog ? "on" : "off")} {RenderSettings.fogMode} start {RenderSettings.fogStartDistance:0} m end {RenderSettings.fogEndDistance:0} m colour {RenderSettings.fogColor}; alive {rig.Alive}, the wave {wave.Count}");
            var eye = at + Vector3.up * 1.75f + fw * 0.5f; var look = at + fw * 40f + Vector3.up * 0.3f;
            var marks = new List<float> { 60f, 45f, 30f, 20f, 15f, 10f, 5f }; float t0 = Time.time;
            var life = rig.GetComponent<SwarmLife>(); var dust = rig.GetComponent<SwarmDust>(); float heardAt = -1f; var lats = new List<float>();
            int wq = Mathf.Abs(fw.x) > Mathf.Abs(fw.z) ? (fw.x > 0f ? 1 : 3) : (fw.z > 0f ? 0 : 2); // the wave's quarter for the far legs
            while (marks.Count > 0 && Time.time - t0 < 40f)
            {
                Vector3 mid = Vector3.zero; int n = 0; float nearest = 999f;
                foreach (var k in wave) if (rig.IsAlive(k)) { mid += rig.Pos[k]; n++; nearest = Mathf.Min(nearest, Flat(rig.Pos[k] - at)); }
                if (n == 0) break; mid /= n; float dm = Flat(mid - at);
                if (heardAt < 0f && life && life.FarLoud[wq] > 0.05f) { heardAt = dm; Log($"C2c {tag}: the far legs heard from the wave's quarter at {dm:0} m (loudness {life.FarLoud[wq]:0.00})"); }
                if (dm <= marks[0]) { int m = Mathf.RoundToInt(marks[0]); marks.RemoveAt(0); yield return Shot($"c9_{tag}_{m:00}m{suffix}", eye, look); lats.Clear(); foreach (var k in wave) if (rig.IsAlive(k)) lats.Add(Vector3.Dot(rig.Pos[k] - at, side)); lats.Sort();
                    float wide = lats.Count > 3 ? lats[(int)(lats.Count * 0.9f)] - lats[(int)(lats.Count * 0.1f)] : 0f, all = lats.Count > 0 ? lats[lats.Count - 1] - lats[0] : 0f;
                    Log($"C2c {tag} {m} m: the wave's middle {dm:0.0} m, nearest {nearest:0.0} m, alive {rig.Alive}; wide {wide:0.0} m (80% of it), {all:0.0} m all; dust puffs {(dust ? dust.Live : 0)}; far legs {(life ? string.Join(" ", System.Array.ConvertAll(life.FarLoud, f => f.ToString("0.00"))) : "-")} (its quarter {wq})"); Log($"C2c {tag} fan: share {rig.settings.fanShare:0.00}, tried {rig.FanTried}, side shut {rig.FanShut}, off window {rig.FanOut}; lanes {string.Join(" ", wave.ConvertAll(k => rig.Lane[k].ToString("0.0")).GetRange(0, Mathf.Min(10, wave.Count)))}"); rig.FanTried = rig.FanShut = rig.FanOut = 0; }
                yield return null;
            }
            // the wave may stop short on the crowd already at him (the night run 12-19 stopped at about 10 m): 30 m and 15 m are the ones that count
            Check(!marks.Contains(30f) && !marks.Contains(15f), $"C2c {tag}: approach stills taken ({7 - marks.Count} of 7; 30 m and 15 m needed)");
            if (night && one && one.Clock != null) one.Clock.Set(keepT);
            rig.Clear(); slp.enabled = slpOn; yield return Frames(2);
        }
        static IEnumerator Crowd(SwarmRig rig, SwarmSleeper slp, Walker pl, Vector3 stand)
        {
            var S = slp.settings; rig.Clear(); foreach (var br in SwarmBreaker.All.ToArray()) Object.Destroy(br.gameObject); yield return Frames(2);
            slp.Refreeze(); slp.GateFaceC = S.fullC; holdHealth = true; pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(3);
            float t0 = Time.time, thawedT = -1f; Time.timeScale = 3f; var frame = new List<float>(); var cpu = new List<float>(); int peak = 0; bool shot = false;
            int lastMinFrom = -1; var aliveAt = new List<string>(); float nextNote = 0f; var dustMs = new List<float>(); int dustLive = 0;
            while (Time.time - t0 < 420f && (thawedT < 0f || Time.time - thawedT < 12f))
            {
                if (slp.Thawed && thawedT < 0f) thawedT = Time.time;
                if (Time.timeScale > 1f && slp.Thaw > 0.66f) { Time.timeScale = 1f; lastMinFrom = slp.WaveSizes.Count; }
                if (Time.timeScale == 1f) { frame.Add(Time.unscaledDeltaTime * 1000f); cpu.Add(rig.UpdateMs); var du = rig.GetComponent<SwarmDust>(); if (du) { dustMs.Add(du.Ms); dustLive = Mathf.Max(dustLive, du.Live); } }
                peak = Mathf.Max(peak, rig.Alive);
                if (Time.time >= nextNote) { nextNote = Time.time + 20f; aliveAt.Add($"{Time.time - t0:0}s:{rig.Alive}"); }
                if (!shot && rig.Alive >= slp.settings.maxAlive * 0.9f) { shot = true; float ts = Time.timeScale; Time.timeScale = 1f; yield return Shot("c8_crowd_high", slp.FireSpot + new Vector3(-22f, 20f, -22f), slp.FireSpot); yield return Shot("c8b_crowd_eye", stand + Vector3.up * 1.8f - slp.transform.right * 2f, stand + slp.transform.right * -20f + Vector3.up * 0.5f); Time.timeScale = ts; }
                yield return null;
            }
            Time.timeScale = 1f; slp.GateFaceC = -1f;
            frame.Sort(); cpu.Sort(); dustMs.Sort(); float Avg(List<float> l) { float a = 0f; foreach (var v in l) a += v; return l.Count > 0 ? a / l.Count : 0f; }
            float P(List<float> l, float q) => l.Count > 0 ? l[Mathf.Min(l.Count - 1, (int)(q * l.Count))] : 0f;
            var last = new List<int>(); for (int i = Mathf.Max(0, lastMinFrom); i < slp.WaveSizes.Count; i++) last.Add(slp.WaveSizes[i]);
            Check(slp.Thawed && peak >= S.maxAlive * 0.9f && peak <= S.maxAlive, // SWARM-5: the cap is 80 now (was 100-200)
                $"C2b: the crowd, no defence: thawed {slp.Thawed}; waves {string.Join(" ", slp.WaveSizes)} (the last minute: {string.Join(" ", last)}); spawned {slp.Spawned}; most alive at once {peak} (cap {S.maxAlive}); alive by time {string.Join(" ", aliveAt)}; breakers sent {slp.Breakers}");
            Log($"C2b frame cost over the last minute (real time, windowed editor, {frame.Count} frames): frame avg {Avg(frame):0.0} ms, 95% under {P(frame, 0.95f):0.0} ms, worst {P(frame, 1f):0.0} ms; the swarm's own cpu avg {Avg(cpu):0.00} ms, 95% under {P(cpu, 0.95f):0.00} ms, worst {P(cpu, 1f):0.00} ms");
            Log($"C2b snow dust over the same minute: cpu avg {Avg(dustMs):0.00} ms, worst {P(dustMs, 1f):0.00} ms; most puffs alive {dustLive}");
            rig.Clear(); foreach (var br in SwarmBreaker.All.ToArray()) Object.Destroy(br.gameObject); yield return Frames(2);
        }

        // KNOCK-FIX (director's play 12-19: run down, never got up, the gun at the floor): a breaker hits him with 30 bodies on him, 5
        // times; each time up again within the set time, the body back to the pose it had, walking and the gun back; a second knock-down
        // while down or getting up is refused
        static IEnumerator KnockLoop(SwarmRig rig, ColdBody cb)
        {
            var host = rig.Host; var pl = host.Player; var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false;
            rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); yield return Frames(2);
            var start = host.StartPoint; Vector3 G(float x, float z) => OnGround(rig, start.x + x, start.z + z);
            var an = pl.GetComponentInChildren<Animator>(); var look = an ? an.transform : pl.transform.Find("Body");
            int okN = 0, heard0 = KnockDown.Heard.Count; var rows = new List<string>(); bool shot = false; float downS = 0f;
            for (int round = 1; round <= 5; round++)
            {
                var A = G(30f, 25f); pl.Place(A + Vector3.up * 0.1f, 180f); cb.Health = 100f; yield return Frames(3);
                var pose0 = look ? look.localRotation : Quaternion.identity;
                rig.Clear(); rig.SpawnGroup(G(31.5f, 23.5f), A - G(31.5f, 23.5f), 30, SwarmRig.Shape.Clump); rig.FollowPlayer = true; // 30 fresh, on him
                var br = SwarmBreaker.Make(G(30f, 47f), Vector3.back); downS = br.settings.downS; float t = Time.time; yield return Frames(2);
                while (br && br.PlayerHits == 0 && Time.time - t < 45f) { cb.Health = 100f; yield return null; }
                var kd = pl.GetComponent<KnockDown>(); if (!kd || br.PlayerHits == 0) { rows.Add($"#{round}: never hit (near him {Near(rig, pl.transform.position, 3f)}; breaker {br.Now}, crashes {br.Crashes} {br.LastCrash}, spared {br.Spared}, {Flat(br.transform.position - pl.transform.position):0} m off)"); if (br) Object.Destroy(br.gameObject); continue; }
                float hitT = Time.time; bool busyDown = false, chain = true; float tipMax = 0f; int near = 0, up0 = kd.GetUps;
                while (kd.Down && Time.time - hitT < downS + 3f)
                {
                    cb.Health = 100f; tipMax = Mathf.Max(tipMax, kd.TipNow); near = Mathf.Max(near, Near(rig, pl.transform.position, 3f));
                    if (Time.time - hitT > 0.4f && !busyDown) { busyDown = GE.Survival.Move.MoveAct.Busy; if (round == 3) chain = !kd.Begin(Vector3.forward, 4f, 1.8f); } // a second knock-down while down: refused
                    if (!shot && Time.time - hitT > 0.6f) { shot = true; yield return Shot("k1_knocked_down_30_on_him", pl.transform.position + new Vector3(5f, 2.5f, 4f), pl.transform.position + Vector3.up * 0.4f); }
                    yield return null;
                }
                float took = Time.time - hitT; yield return Frames(2);
                float poseOff = look ? Quaternion.Angle(look.localRotation, pose0) : -1f; bool walk = pl.HeldSpeedShare > 0.99f || cb.Health < 100f; bool busyUp = GE.Survival.Move.MoveAct.Busy;
                if (round == 5) yield return Shot("k2_up_again", pl.transform.position + new Vector3(5f, 2.5f, 4f), pl.transform.position + Vector3.up * 0.9f);
                bool ok = !kd.Down && kd.GetUps == up0 + 1 && took <= downS + 0.15f && poseOff >= 0f && poseOff < 3f && busyDown && !busyUp && tipMax > 0.9f && chain;
                if (ok) okN++;
                rows.Add($"#{round}: {near} bodies within 3 m; up after {took:0.00} s (set {downS:0.0}); tipped {tipMax:0.00}; pose back within {poseOff:0.0} deg; no gun down {busyDown}, gun back {!busyUp}; walk share {pl.HeldSpeedShare:0.00}{(round == 3 ? $"; a 2nd knock-down while down refused {chain}" : "")}{(ok ? "" : " NOT")}");
                Object.Destroy(br.gameObject); yield return Seconds(1.3f);
            }
            var ids = KnockDown.Heard.GetRange(heard0, KnockDown.Heard.Count - heard0);
            Check(okN == 5, $"K: run down 5 times with 30 bodies on him: up every time {okN}/5; {string.Join("; ", rows)}");
            Check(ids.Contains("getup_snow_rustle") && ids.Contains("effort_breath") && ClipFor("getup_snow_rustle"), $"K2: heard getting up: {string.Join(", ", new HashSet<string>(ids))}");
            rig.Clear(); yield return Frames(2);
        }
        // WAKE-LOOP (the laptop log: hit -> dead -> wake -> hit, again and again): killed by a breaker 3 times with 20 bodies about; after
        // each wake nothing bites or charges for the grace, the breaker leaves the wake spot past the reach and stands; 20 s after the wake
        // no breaker hit on him
        static IEnumerator WakeLoop(SwarmRig rig, ColdBody cb)
        {
            var host = rig.Host; var pl = host.Player; var lf = rig.GetComponent<SwarmLife>(); float reach = lf ? lf.settings.reachM : 25f, grace = lf ? lf.settings.wokeGraceS : 8f;
            rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); yield return Frames(2);
            var start = host.StartPoint; Vector3 G(float x, float z) => OnGround(rig, start.x + x, start.z + z);
            int okN = 0; var rows = new List<string>(); bool shot = false;
            for (int round = 1; round <= 3; round++)
            {
                var A = G(30f, 25f); pl.Place(A + Vector3.up * 0.1f, 180f); cb.Health = 100f; yield return Frames(3);
                rig.Clear(); rig.SpawnGroup(G(31.5f, 23.5f), A - G(31.5f, 23.5f), 20, SwarmRig.Shape.Clump); rig.FollowPlayer = true;
                var br = SwarmBreaker.Make(G(30f, 47f), Vector3.back); float t = Time.time; yield return Frames(2);
                while (br && br.PlayerHits == 0 && Time.time - t < 45f) { cb.Health = 100f; yield return null; }
                if (!br || br.PlayerHits == 0) { rows.Add($"#{round}: never hit"); if (br) Object.Destroy(br.gameObject); continue; }
                holdCold = false; holdHealth = false; cb.Hold = false; yield return Frames(2); int d0 = cb.Deaths; cb.Kill("a breaker ran you down (gate)"); if (!cb.Dying) Log("W: the kill did not take"); float tk = Time.time;
                while ((cb.Dying || cb.Deaths == d0) && Time.time - tk < 10f) yield return null;
                var wake = pl.transform.position; float upT = Time.time; int hits0 = br.PlayerHits, bites0 = lf ? lf.Bites : 0, bitesGrace = 0; float nearest = 999f, brAtGrace = 0f; bool graceNoted = false; float dbgT = 0f;
                while (Time.time - upT < 20f)
                {
                    cb.Health = 100f; nearest = Mathf.Min(nearest, Flat(br.transform.position - wake));
                    if (!graceNoted && Time.time - upT >= grace - 0.25f) { graceNoted = true; bitesGrace = (lf ? lf.Bites : 0) - bites0; brAtGrace = Flat(br.transform.position - wake); }
                    if (!shot && Time.time - upT > 6f) { shot = true; yield return Shot("w1_after_wake_breaker_leaves", wake + new Vector3(6f, 9f, 6f), wake); }
                    yield return null;
                }
                float brEnd = Flat(br.transform.position - wake); int newHits = br.PlayerHits - hits0;
                bool ok = newHits == 0 && bitesGrace == 0 && br.ClearOfWake && brEnd >= reach + 5f;
                if (ok) okN++;
                rows.Add($"#{round}: woke {Flat(wake - A):0} m from where he fell; in the {grace:0} s grace: bites {bitesGrace}; the breaker {brAtGrace:0} m from the wake spot at the grace end, {brEnd:0} m at 20 s (reach {reach:0}), clear {br.ClearOfWake}, state {br.Now}; breaker hits in 20 s {newHits}{(ok ? "" : " NOT")}");
                Object.Destroy(br.gameObject); rig.Clear(); yield return Seconds(1f);
            }
            Check(okN == 3, $"W: killed and woken 3 times: no loop {okN}/3; {string.Join("; ", rows)}");
        }
        static int Near(SwarmRig rig, Vector3 p, float r) { int n = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && (rig.Pos[k] - p).sqrMagnitude < r * r) n++; return n; }

        // D. the wall breaker: wind-up (seen, heard), the charge (straight, turns badly), a hit on the player (knock-down, heavy
        // damage), the first wall cell smashed, killable only in the wind-up
        static IEnumerator Breaker(SwarmRig rig, ColdBody cb)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false;
            rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); holdHealth = false; yield return Frames(2);
            var start = host.StartPoint; Vector3 G(float x, float z) => OnGround(rig, start.x + x, start.z + z);

            // D1. stand still: wind-up, charge, the hit
            var A = G(30f, 25f); pl.Place(A + Vector3.up * 0.1f, 180f); cb.Health = 100f; yield return Frames(3);
            var br = SwarmBreaker.Make(G(30f, 47f), Vector3.back); yield return Frames(2);
            float t = Time.time; bool wound = false, heard = false, wShot = false; float lowMax = 0f, glowMax = 0f;
            while (br && br.PlayerHits == 0 && Time.time - t < 20f)
            {
                if (br.Now == SwarmBreaker.State.WindUp) { wound = true; lowMax = Mathf.Max(lowMax, br.Lowered); glowMax = Mathf.Max(glowMax, br.Glow); if (br.Whine && br.Whine.isPlaying && br.Whine.clip && br.Whine.clip.name.StartsWith("breaker_windup")) heard = true;
                    if (!wShot && br.Lowered > 0.7f) { wShot = true; yield return Shot("d1_windup", br.transform.position + br.transform.right * 6f + br.transform.forward * 7f + Vector3.up * 2.2f, br.transform.position + Vector3.up * 1f); } }
                yield return null;
            }
            float hp1 = cb.Health; var kd = pl.GetComponent<KnockDown>(); yield return Seconds(0.5f);
            bool down = kd && kd.Down; float thrown = kd ? kd.Thrown : 0f, share = pl.HeldSpeedShare;
            yield return Shot("d2_knocked_down", pl.transform.position + new Vector3(5f, 2.5f, 4f), pl.transform.position + Vector3.up * 0.4f);
            Check(wound && heard && br && br.PlayerHits == 1 && 100f - hp1 >= 40f && down && thrown > 2f && share < 0.01f,
                $"D1: stood still: wound up {wound} (crouched to {lowMax:0.00}, vent glow {glowMax:0.00}), the whine heard {heard}; charged {(br ? br.ChargeRan : 0f):0.0} m and hit him: health 100 -> {hp1:0}; knocked down {down}, thrown {thrown:0.0} m, walking share {share:0.00} while down");
            yield return Seconds(1.6f); cb.Health = 100f; yield return Frames(3); // health back to full: the hurt walk slows him on its own
            Check(kd && !kd.Down && pl.HeldSpeedShare > 0.99f, $"D1b: up again after {br.settings.downS:0.0} s: down {kd && kd.Down}, walking share {pl.HeldSpeedShare:0.00} (health reset to 100 first)");
            if (br) Object.Destroy(br.gameObject); cb.Health = 100f; yield return Frames(2);

            // D2. side-step as it charges: it turns badly and misses
            pl.Place(A + Vector3.up * 0.1f, 180f); yield return Frames(2);
            br = SwarmBreaker.Make(G(30f, 47f), Vector3.back); t = Time.time;
            while (br && br.Now != SwarmBreaker.State.Charge && Time.time - t < 15f) yield return null;
            float tc = Time.time, chargeS = 0f; while (br && br.Now == SwarmBreaker.State.Charge && Time.time - tc < 6f)
            { var p = pl.transform.position + Vector3.right * 5.5f * Time.deltaTime; p.y = host.Ground.SurfaceHeight(p.x, p.z); pl.Place(p + Vector3.up * 0.05f, 90f); yield return null; chargeS = Time.time - tc; }
            Check(br && br.PlayerHits == 0 && br.ChargeTurned <= br.settings.turnDeg * chargeS + 1f && br.ChargeRan > 20f,
                $"D2: side-stepped at 5.5 m/s as it charged: missed {br && br.PlayerHits == 0}; the charge ran {(br ? br.ChargeRan : 0f):0.0} m in {chargeS:0.0} s and turned only {(br ? br.ChargeTurned : 0f):0.0} deg (turn rate {(br ? br.settings.turnDeg : 0f):0} deg/s; a man running across at 18 m needs about 17 deg/s)");
            yield return Shot("d2b_missed", pl.transform.position + new Vector3(-4f, 5f, -10f), br ? br.transform.position : pl.transform.position);
            if (br) Object.Destroy(br.gameObject); yield return Frames(2);

            // D3. behind the wall row: it smashes the first cell it runs into
            Log($"D3: wall cells down before it: {MendWalls()} (mended)"); yield return Frames(2);
            IBreakCell cell = null; foreach (var c in BreakCells.All) if (c.Blocking && Mathf.Abs(c.Bounds.center.x) < 14f && Mathf.Abs(c.Bounds.center.x - 6f) < 3f) { cell = c; break; }
            if (cell == null) foreach (var c in BreakCells.All) if (c.Blocking) { cell = c; break; }
            float wx = cell != null ? cell.Bounds.center.x : 0f, wz = cell != null ? cell.Bounds.center.z : -16f;
            var behind = OnGround(rig, wx, wz - 5f); pl.Place(behind + Vector3.up * 0.1f, 0f); yield return Frames(2);
            int broke0 = Broken(); br = SwarmBreaker.Make(OnGround(rig, wx, wz + 18f), Vector3.back); t = Time.time; bool sShot = false; int brokeAtSmash = -1; float zAtSmash = 0f;
            while (br && Time.time - t < 25f)
            {
                if (br.Smashed > 0 && brokeAtSmash < 0) { brokeAtSmash = Broken() - broke0; zAtSmash = br.transform.position.z; yield return Seconds(0.4f); sShot = true; yield return Shot("d3_wall_smashed", new Vector3(wx + 7f, behind.y + 3f, wz + 6f), new Vector3(wx, behind.y + 0.5f, wz)); break; }
                yield return null;
            }
            Check(br && br.Smashed == 1 && brokeAtSmash == 1 && br.PlayerHits == 0 && zAtSmash > wz,
                $"D3: him behind the wall row: the breaker smashed {(br ? br.Smashed : 0)} cell (wall cells broken by the charge {brokeAtSmash}), stopped at z {zAtSmash:0.0} (wall at {wz:0.0}), him not hit {(br && br.PlayerHits == 0)}; still {sShot}");
            if (br) Object.Destroy(br.gameObject); yield return Frames(2);

            // D4. killable only in the wind-up: the gun's own numbers (10 a shot, x2.5 on the eye), the ray from the camera
            const float dmg = 10f, weakX = 2.5f; pl.Place(A + Vector3.up * 0.1f, 180f); yield return Frames(2);
            // put it in his sight: ahead of the camera, closer until the ground no longer hides its body
            { var fw = fc.transform.forward; fw.y = 0f; fw.Normalize(); Vector3 at = A; for (float d = 26f; d >= 12f; d -= 2f) { at = OnGround(rig, A.x + fw.x * d, A.z + fw.z * d); var o = fc.transform.position; var to = at + Vector3.up * 1.25f - o;
                bool clear = true; foreach (var h in Physics.RaycastAll(o, to.normalized, to.magnitude, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl.transform) && h.distance > 0.3f) { clear = false; break; } if (clear) break; }
              br = SwarmBreaker.Make(at, -fw); Log($"D4: the breaker set {Flat(at - A):0.0} m ahead of him"); }
            yield return Frames(3);
            int armHits = 0; for (int i = 0; i < 6; i++) { if (Shoot(fc, br.transform.position + Vector3.up * 1.25f, dmg, weakX, out _)) armHits++; yield return Frames(2); }
            float hpWalk = br.Hp; var stateWalk = br.Now;
            t = Time.time; while (br.Now != SwarmBreaker.State.WindUp && Time.time - t < 20f) yield return null;
            float tw = Time.time; int eyeHits = 0;
            while (br.Now == SwarmBreaker.State.WindUp && Time.time - tw < 4f)
            {
                var eye = br.transform.Find("breaker body/eye"); if (eye && Shoot(fc, eye.position, dmg, weakX, out bool weak) && weak) eyeHits++;
                yield return Seconds(0.15f);
            }
            bool dead = br.Now == SwarmBreaker.State.Dead; float inWind = Time.time - tw;
            if (dead) yield return Shot("d4_dead", br.transform.position + new Vector3(5f, 3f, -6f), br.transform.position + Vector3.up * 0.6f);
            Check(stateWalk == SwarmBreaker.State.Walk && armHits >= 4 && hpWalk > 95f && dead && inWind <= br.settings.windS,
                $"D4: walking, {armHits} of 6 shots hit the shell: health 100 -> {hpWalk:0.0} (armour x{br.settings.armourX}); in the wind-up {eyeHits} vent hits killed it after {inWind:0.0} s of its {br.settings.windS:0.0} s wind-up (dead {dead})");
            Log($"heard: breaker_windup {(Resources.Load<AudioClip>("Sfx/breaker_windup_01") ? "found" : "MISSING")}, breaker_hit {(Resources.Load<AudioClip>("Sfx/breaker_hit_01") ? "found" : "MISSING")}, breaker_step {(Resources.Load<AudioClip>("Sfx/breaker_step_01") ? "found" : "MISSING")} (unjudged placeholders)");
            if (br) Object.Destroy(br.gameObject); holdHealth = false;
        }
        // one shot as the gun takes it: the first collider on the camera's ray to the point, its IHit, the eye = weak
        static bool Shoot(FollowCamera fc, Vector3 at, float dmg, float weakX, out bool weak)
        {
            weak = false; var o = fc.transform.position; var d = at - o; var me = R.Host.Player.transform; // as the gun: his own colliders never stop the shot
            var hits = Physics.RaycastAll(o, d.normalized, 90f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
            RaycastHit hit = default; bool any = false; foreach (var hh in hits) { if (hh.collider.transform.IsChildOf(me) || hh.distance < 0.3f) continue; hit = hh; any = true; break; }
            if (!any) return false;
            var h = hit.collider.GetComponentInParent<IHit>(); if (h == null) { Log($"shot: the ray to {at.x:0.0},{at.y:0.0},{at.z:0.0} stopped on {hit.collider.name} at {hit.distance:0.0} m"); return false; }
            weak = hit.collider.name == "eye"; h.Hit(dmg * (weak ? weakX : 1f), hit.point, weak); return true;
        }
        static float Flat(Vector3 d) { d.y = 0f; return d.magnitude; }
        static int Broken() { int n = 0; foreach (var c in BreakCells.All) if (!c.Blocking) n++; return n; }
        static class WoodFire_ { public sealed class P { public GE.Survival.Fire.WoodPiece piece; public Vector3 at0; } }
    }
}
