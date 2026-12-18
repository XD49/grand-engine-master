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
    public static class SwarmGate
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
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 2000) { fails.Add("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            if (holdCold) { var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; if (holdHealth) cb.Health = 100f; } }
            GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); if (jobs.Count == 0) Done(); }
            catch (System.Exception e) { Debug.Log("SWARMB exception " + e); fails.Add("exception"); Done(); }
        }
        static void Done()
        {
            running = false; EditorApplication.update -= Step; GateInput.End();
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
            if (System.Environment.GetEnvironmentVariable("SWARM_GATE_ONLY") == "F") { yield return DeathLoop(rig); yield break; } // a quick run of F alone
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
            Check(rig.Kills - k0 > 0, $"2: the rifle (pierce x2, bounce, burst) into the clump + line: {gun.Shots - s0} shots, {gun.Hits - h0} hits, {rig.Kills - k0} killed, best one shot {best} killed; colliders on {rig.CollidersOn}");
            if (!shot) yield return Shot("b2_after_the_shots", null, null);
            yield return Seconds(0.6f); yield return Shot("b2b_corpses_side", me + new Vector3(4f, 6f, -14f), me + new Vector3(14f, 0f, 0f));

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
                        tried++; if (got == k) answered++; else if (got >= 0) other++; else missed.Add($"{d.magnitude:0} m");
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
            pl.Place(me + Vector3.up * 0.1f, 90f); yield return Frames(5);
            var F = me + new Vector3(10f, 0f, 0f); F.y = host.Ground.SurfaceHeight(F.x, F.z); var made = new List<WoodFire_.P>();
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); var at = F + dir * 0.25f;
                var pc = W.W.Make("stick", 0.02f, at - dir * 0.35f, at + dir * 0.35f); W.W.Pieces.Add(pc); W.PlaceAt(pc, at, dir, true); W.W.Light(pc, pc.Mid, false);
                made.Add(new WoodFire_.P { piece = pc, at0 = pc.Mid });
            }
            yield return Seconds(4f);
            int burn = 0; foreach (var m in made) if (m.piece.AnyBurning) burn++;
            Log($"4: the test fire: {burn} of {made.Count} sticks burning at {F.x:0},{F.z:0}");
            int d0 = life.Drags; rig.SpawnGroup(F + new Vector3(32f, 0f, 2f), Vector3.left, 12, SwarmRig.Shape.Clump);
            bool dShot = false; float tf = Time.time;
            while (Time.time - tf < 16f) { if (!dShot && life.Drags > d0) { dShot = true; yield return Seconds(1.2f); yield return Shot("b4_drag_side", F + new Vector3(-2f, 3.5f, -7f), F + Vector3.up * 0.3f); } yield return null; }
            int moved = 0; float far = 0f; foreach (var m in made) { float d = Vector3.Distance(m.piece.Mid, m.at0); if (d > 1.5f) moved++; far = Mathf.Max(far, d); }
            int burnNow = 0; foreach (var m in made) if (m.piece.AnyBurning || m.piece.AnyHot) burnNow++;
            Check(life.Drags - d0 > 0 && moved > 0, $"4: biters at the fire: {life.Drags - d0} drags; {moved} of {made.Count} sticks moved over 1.5 m (farthest {far:0.0} m); hot now {burnNow}");
            yield return Shot("b4b_after", F + new Vector3(-3f, 6f, -9f), F);

            // ===== 5. gnawing the wall row =====
            rig.Clear(); var start = OnGround(rig, 0f, -8f); pl.Place(start + Vector3.up * 0.1f, 180f); yield return Frames(10);
            // the test row is 40 m with open ends: most go round (the design: round if shorter). For the gnaw check close the ends, so the
            // row spans the field and gnawing through is the only way
            var openB = rig.Blocked; rig.Blocked = (x, z) => (Mathf.Abs(x) > 19.6f && z > -16.6f && z < -15.4f) || (openB != null && openB(x, z)); rig.ReadGround();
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
            rig.Blocked = openB; rig.ReadGround();
            int through = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Pos[k].z > -15f) through++;
            Log($"5: crossed z=-16 at x: {string.Join(", ", crossX.ConvertAll(x => x.ToString("0.0")))}");
            Check(life.Gnaws - g0 > 0 && Broken() > broken0, $"5: the wall row (ends closed): gnawed {life.Gnaws - g0} frames, cells broken {Broken() - broken0}, first after {firstBreak:0.0} s; {through} of {rig.Alive} through");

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
            yield return DeathLoop(rig);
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
                bool killedByIt = cb.Dying && br && br.Now != SwarmBreaker.State.Dead && cb.Cause == "a breaker ran you down";
                yield return Frames(3);
                bool lostHim = br && !br.Hunting; int chasers = rig.Chasers;
                t = Time.time; while (cb.Deaths == d0 && Time.time - t < 10f) yield return null; // the wake
                float wokeAt = Time.time; var woke = pl.transform.position; bool woken = cb.Deaths > d0;
                // 14 s after the wake: it must not wind up, charge or hit him; it walks back toward the lit fire
                float d0Fire = br ? Flat(br.transform.position - b.FireSpot) : 0f; bool wound = false; int hitsAfter = br ? br.PlayerHits : 0;
                while (Time.time - wokeAt < 14f) { if (cb.Cold.healthOn) cb.Warmth = 100f; if (br && (br.Now == SwarmBreaker.State.WindUp || br.Now == SwarmBreaker.State.Charge)) wound = true; if (W && W.LastSay != said0 && !lines.Contains(W.LastSay)) lines.Add(W.LastSay); yield return null; }
                float d1Fire = br ? Flat(br.transform.position - b.FireSpot) : 0f; bool safe = !wound && br && br.PlayerHits == hitsAfter && cb.Deaths == d0 + 1 && !cb.Dying;
                bool ok = killedByIt && lostHim && chasers == 0 && woken && safe && (d1Fire < d0Fire - 3f || d1Fire <= br.settings.homeM + 1f);
                if (ok) deaths++; else allOk = false;
                Log($"F round {round}: killed by the breaker {killedByIt} (cause \"{cb.Cause}\", breaker alive {br && br.Now != SwarmBreaker.State.Dead}); at the fall it lost him {lostHim}, swarm chasing {chasers}; woke {woken} {Flat(woke - bp):0} m from B; the next 14 s: wound up {wound}, hits {(br ? br.PlayerHits - hitsAfter : -1)}, deaths {cb.Deaths - d0}; breaker to the lit fire {d0Fire:0} -> {d1Fire:0} m");
            }
            bool oneLine = !lines.Exists(l => l.Contains("froze"));
            Check(allOk && deaths == 3 && oneLine, $"F: three breaker deaths in a row, two sleepers: {deaths} of 3 clean; lines said after the wakes: {string.Join(" / ", lines)}");
            yield return Shot("f_after_three_deaths", null, null);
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
            string word = W.LastSay; bool aimed = slp.Aimed;
            yield return Shot("c5_take_word", null, null);
            SwarmSleeper.GateTake = true; float th = Time.time; while (!slp.Taken && Time.time - th < 4f) yield return null; SwarmSleeper.GateTake = false;
            Check(aimed && word == "the core: hold F to take it" && slp.Taken, $"C3: the take: aimed {aimed}, the word \"{word}\", taken {slp.Taken} after holding {Time.time - th:0.0} s");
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
                if (!shot && rig.Alive >= 100) { shot = true; float ts = Time.timeScale; Time.timeScale = 1f; yield return Shot("c8_crowd_high", slp.FireSpot + new Vector3(-22f, 20f, -22f), slp.FireSpot); yield return Shot("c8b_crowd_eye", stand + Vector3.up * 1.8f - slp.transform.right * 2f, stand + slp.transform.right * -20f + Vector3.up * 0.5f); Time.timeScale = ts; }
                yield return null;
            }
            Time.timeScale = 1f; slp.GateFaceC = -1f;
            frame.Sort(); cpu.Sort(); dustMs.Sort(); float Avg(List<float> l) { float a = 0f; foreach (var v in l) a += v; return l.Count > 0 ? a / l.Count : 0f; }
            float P(List<float> l, float q) => l.Count > 0 ? l[Mathf.Min(l.Count - 1, (int)(q * l.Count))] : 0f;
            var last = new List<int>(); for (int i = Mathf.Max(0, lastMinFrom); i < slp.WaveSizes.Count; i++) last.Add(slp.WaveSizes[i]);
            Check(slp.Thawed && peak >= 100 && peak <= 200,
                $"C2b: the crowd, no defence: thawed {slp.Thawed}; waves {string.Join(" ", slp.WaveSizes)} (the last minute: {string.Join(" ", last)}); spawned {slp.Spawned}; most alive at once {peak} (cap {S.maxAlive}); alive by time {string.Join(" ", aliveAt)}; breakers sent {slp.Breakers}");
            Log($"C2b frame cost over the last minute (real time, windowed editor, {frame.Count} frames): frame avg {Avg(frame):0.0} ms, 95% under {P(frame, 0.95f):0.0} ms, worst {P(frame, 1f):0.0} ms; the swarm's own cpu avg {Avg(cpu):0.00} ms, 95% under {P(cpu, 0.95f):0.00} ms, worst {P(cpu, 1f):0.00} ms");
            Log($"C2b snow dust over the same minute: cpu avg {Avg(dustMs):0.00} ms, worst {P(dustMs, 1f):0.00} ms; most puffs alive {dustLive}");
            rig.Clear(); foreach (var br in SwarmBreaker.All.ToArray()) Object.Destroy(br.gameObject); yield return Frames(2);
        }

        // D. the wall breaker: wind-up (seen, heard), the charge (straight, turns badly), a hit on the player (knock-down, heavy
        // damage), the first wall cell smashed, killable only in the wind-up
        static IEnumerator Breaker(SwarmRig rig, ColdBody cb)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var slp = Object.FindAnyObjectByType<SwarmSleeper>(); if (slp) slp.enabled = false;
            rig.Clear(); foreach (var b0 in SwarmBreaker.All.ToArray()) Object.Destroy(b0.gameObject); holdHealth = false; yield return Frames(2);
            var start = host.StartPoint; Vector3 G(float x, float z) => OnGround(rig, start.x + x, start.z + z);

            // D1. stand still: wind-up, charge, the hit
            var A = G(30f, 25f); pl.Place(A + Vector3.up * 0.1f, 180f); cb.Health = 100f; yield return Frames(3);
            var br = SwarmBreaker.Make(G(30f, 52f), Vector3.back); yield return Frames(2);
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
            br = SwarmBreaker.Make(G(30f, 52f), Vector3.back); t = Time.time;
            while (br && br.Now != SwarmBreaker.State.Charge && Time.time - t < 15f) yield return null;
            float tc = Time.time, chargeS = 0f; while (br && br.Now == SwarmBreaker.State.Charge && Time.time - tc < 6f)
            { var p = pl.transform.position + Vector3.right * 5.5f * Time.deltaTime; p.y = host.Ground.SurfaceHeight(p.x, p.z); pl.Place(p + Vector3.up * 0.05f, 90f); yield return null; chargeS = Time.time - tc; }
            Check(br && br.PlayerHits == 0 && br.ChargeTurned <= br.settings.turnDeg * chargeS + 1f && br.ChargeRan > 20f,
                $"D2: side-stepped at 5.5 m/s as it charged: missed {br && br.PlayerHits == 0}; the charge ran {(br ? br.ChargeRan : 0f):0.0} m in {chargeS:0.0} s and turned only {(br ? br.ChargeTurned : 0f):0.0} deg (turn rate {(br ? br.settings.turnDeg : 0f):0} deg/s; a man running across at 18 m needs about 17 deg/s)");
            yield return Shot("d2b_missed", pl.transform.position + new Vector3(-4f, 5f, -10f), br ? br.transform.position : pl.transform.position);
            if (br) Object.Destroy(br.gameObject); yield return Frames(2);

            // D3. behind the wall row: it smashes the first cell it runs into
            IBreakCell cell = null; foreach (var c in BreakCells.All) if (c.Blocking && Mathf.Abs(c.Bounds.center.x) < 14f && Mathf.Abs(c.Bounds.center.x - 6f) < 3f) { cell = c; break; }
            if (cell == null) foreach (var c in BreakCells.All) if (c.Blocking) { cell = c; break; }
            float wx = cell != null ? cell.Bounds.center.x : 0f, wz = cell != null ? cell.Bounds.center.z : -16f;
            var behind = OnGround(rig, wx, wz - 5f); pl.Place(behind + Vector3.up * 0.1f, 0f); yield return Frames(2);
            int broke0 = Broken(); br = SwarmBreaker.Make(OnGround(rig, wx, wz + 26f), Vector3.back); t = Time.time; bool sShot = false; int brokeAtSmash = -1; float zAtSmash = 0f;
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
