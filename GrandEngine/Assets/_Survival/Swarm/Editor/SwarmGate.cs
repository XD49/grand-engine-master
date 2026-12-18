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
            if (EditorApplication.timeSinceStartup - t0 > 1200) { fails.Add("timeout"); Done(); return; }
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

            // ===== 1. a clump and a line hold together on the run =====
            rig.Clear(); var me = OnGround(rig, 40f, 0f); pl.Place(me + Vector3.up * 0.1f, 90f); yield return Frames(10);
            int a0 = rig.Count; rig.SpawnGroup(OnGround(rig, 95f, -7f), Vector3.left, 12, SwarmRig.Shape.Clump); int a1 = rig.Count;
            rig.SpawnGroup(OnGround(rig, 92f, 9f), Vector3.left, 10, SwarmRig.Shape.Line); int a2 = rig.Count;
            float c0 = Spread(rig, a0, a1), l0 = Spread(rig, a1, a2);
            yield return Seconds(3.5f);
            float c1 = Spread(rig, a0, a1), l1 = Spread(rig, a1, a2);
            Check(c1 < c0 * 1.8f + 1f && l1 < l0 * 1.6f + 1f, $"1: groups hold on the run: clump of 12 radius {c0:0.0} -> {c1:0.0} m after 3.5 s; line of 10 half-width {l0:0.0} -> {l1:0.0} m");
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
            foreach (var id in new[] { "machine_die_01", "swarm_legs_loop_01", "wall_smash_wood_01", "stone_clack_01", "bullet_hit_01" }) Log($"heard: {id} {(Resources.Load<AudioClip>("Sfx/" + id) ? "clip found (unjudged placeholder)" : "MISSING")}");
            rig.Clear();
            if (slp) yield return Sleeper(rig, slp, W, cb, life);
        }

        // ===== SWARM-1c: the sleeper: stall, thaw + pulses + waves, the take, the carry and the escape =====
        static bool holdHealth;
        static IEnumerator Sleeper(SwarmRig rig, SwarmSleeper slp, WoodFireRig W, ColdBody cb, SwarmLife life)
        {
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var S = slp.settings;
            slp.enabled = true; slp.Arm(); holdHealth = true; yield return Frames(5);
            var spot = slp.FireSpot; spot.y = host.Ground.SurfaceHeight(spot.x, spot.z); var side = slp.transform.right;
            var stand = spot + side * -2.6f; pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(5);
            int laid = 0; foreach (var p in W.W.Pieces) if (Flat(p.Mid - spot) < 0.7f) laid++;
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
            var pile = new List<GE.Survival.Fire.WoodPiece>(); foreach (var p in W.W.Pieces) if (Flat(p.Mid - (spot + slp.transform.right * 2.4f)) < 1f && !p.AnyBurning) pile.Add(p);
            while (!slp.Thawed && Time.time - t0 < 420f)
            {
                faceSum += slp.FaceC; faceN++;
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Flat(rig.Pos[k] - spot) < 9f) { rig.HitAgent(k, 10f, rig.Pos[k] + Vector3.up * 0.5f, true); defended++; }
                if (slp.FaceC < S.fullC && Time.time - feedT > 25f && pile.Count > 0 && Time.time - t0 > 20f) { feedT = Time.time; var lg = pile[pile.Count - 1]; pile.RemoveAt(pile.Count - 1); W.PlaceAt(lg, spot + Vector3.up * 0.2f + Random.insideUnitSphere * 0.1f, Quaternion.Euler(0f, Random.value * 180f, 0f) * Vector3.right, true); fed++; }
                if (slp.Pulses > pulsesSeen)
                {
                    pulsesSeen = slp.Pulses; yield return null;
                    foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (src.isPlaying && src.clip && src.clip.name.StartsWith("core_pulse_knock")) { heardKnock++; break; }
                    if (!ringShot && slp.Thaw > 0.3f) { ringShot = true; Time.timeScale = 1f; yield return Seconds(0.7f); yield return Shot("c2_pulse_ring", slp.transform.position + new Vector3(-14f, 16f, -26f), slp.transform.position + new Vector3(8f, 0f, 0f)); Time.timeScale = 3f; }
                }
                if (!midShot && slp.Thaw > 0.55f) { midShot = true; Time.timeScale = 1f; yield return Shot("c3_ice_half", spot + side * -2.2f + Vector3.up * 1.6f + slp.transform.forward * 1.2f, slp.transform.position + Vector3.up * 1.2f); Time.timeScale = 3f; }
                yield return null;
            }
            Time.timeScale = 1f; float thawGame = Time.time - t0;
            var iv = new List<string>(); for (int i = 1; i < slp.PulseTimes.Count; i++) iv.Add((slp.PulseTimes[i] - slp.PulseTimes[i - 1]).ToString("0.0"));
            Check(slp.Thawed && slp.Pulses >= 5 && slp.Spawned > 0 && slp.MaxAliveSeen <= S.maxAlive && slp.Spawned <= S.totalMax,
                $"C2: thawed {slp.Thawed} after {thawGame:0} s (game); face warmth avg {(faceN > 0 ? faceSum / faceN : 0f):0} C; {slp.Pulses} pulses, gaps {string.Join(" ", iv)} s; waves {string.Join(" ", slp.WaveSizes)}; spawned {slp.Spawned} (max {S.totalMax}), most alive at once {slp.MaxAliveSeen} (max {S.maxAlive}); the gate killed {defended} at the fire and fed {fed} logs; knock heard at {heardKnock} of the pulses");
            yield return Shot("c4_thawed", spot + side * -2.4f + Vector3.up * 1.7f + slp.transform.forward * 1.6f, slp.transform.position + Vector3.up * 1.2f);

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
            Log($"heard: core_pulse_knock {(Resources.Load<AudioClip>("Sfx/core_pulse_knock_01") ? "found" : "MISSING")}, core_whine_rise {(Resources.Load<AudioClip>("Sfx/core_whine_rise_01") ? "found" : "MISSING")}, ice_crack_big {(Resources.Load<AudioClip>("Sfx/ice_crack_big_01") ? "found" : "MISSING")} (unjudged placeholders)");
            holdHealth = false; rig.Clear();
        }
        static float Flat(Vector3 d) { d.y = 0f; return d.magnitude; }
        static int Broken() { int n = 0; foreach (var c in BreakCells.All) if (!c.Blocking) n++; return n; }
        static class WoodFire_ { public sealed class P { public GE.Survival.Fire.WoodPiece piece; public Vector3 at0; } }
    }
}
