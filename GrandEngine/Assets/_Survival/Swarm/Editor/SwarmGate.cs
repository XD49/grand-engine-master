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
            if (holdCold) { var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; } }
            GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); if (jobs.Count == 0) Done(); }
            catch (System.Exception e) { Debug.Log("SWARMB exception " + e); fails.Add("exception"); Done(); }
        }
        static void Done()
        {
            running = false; EditorApplication.update -= Step; GateInput.End();
            Debug.Log(fails.Count == 0 ? "SWARMB DONE: all ok" : $"SWARMB DONE: {fails.Count} NOT: {string.Join(" | ", fails)}");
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

            // the collider limit: 200 alive within 90 m
            rig.Clear(); for (int i = 0; i < 10; i++) rig.SpawnGroup(OnGround(rig, 60f + i * 5f, -30f + i * 6f), Vector3.left, 20, SwarmRig.Shape.Clump);
            yield return Frames(3);
            Log($"2c: the collider pool: {rig.Alive} alive within 90 m, {rig.CollidersOn} have colliders (the nearest); {Mathf.Max(0, rig.Alive - rig.CollidersOn)} farther ones cannot be hit until they come nearer");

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
            int g0 = life.Gnaws; int broken0 = Broken(); rig.SpawnGroup(OnGround(rig, 0f, -45f), Vector3.forward, 10, SwarmRig.Shape.Clump);
            float tg = Time.time, firstBreak = -1f; bool gShot = false; var crossX = new List<float>(); var lastZ = new Dictionary<int, float>();
            { var cells = Object.FindObjectsByType<SwarmWallCell>(FindObjectsSortMode.None); Log($"5: {cells.Length} wall cells; first bounds {(cells.Length > 0 ? cells[0].Bounds.ToString() : "-")}"); }
            Log($"5: wall at (0,-16) {rig.WallAt(new Vector3(0f, start.y, -16f))}, at (0.5,-16) {rig.WallAt(new Vector3(0.5f, start.y, -16f))}, at (0,-15.6) {rig.WallAt(new Vector3(0f, start.y, -15.6f))}, at (0,-16.4) {rig.WallAt(new Vector3(0f, start.y, -16.4f))}");
            while (Time.time - tg < 30f)
            {
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float z = rig.Pos[k].z; if (lastZ.TryGetValue(k, out float lz) && lz <= -16f && z > -16f) crossX.Add(rig.Pos[k].x); lastZ[k] = z; }
                if (firstBreak < 0f && Broken() > broken0) firstBreak = Time.time - tg;
                if (!gShot && life.Gnaws - g0 > 30) { gShot = true; yield return Shot("b5_gnaw_side", new Vector3(7f, start.y + 3.5f, -10f), new Vector3(0f, start.y, -16f)); }
                if (firstBreak >= 0f && Time.time - tg > firstBreak + 4f) break;
                yield return null;
            }
            int through = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Pos[k].z > -15f) through++;
            Log($"5: crossed z=-16 at x: {string.Join(", ", crossX.ConvertAll(x => x.ToString("0.0")))}");
            Check(life.Gnaws - g0 > 0 && Broken() > broken0, $"5: the wall row: gnawed {life.Gnaws - g0} frames, cells broken {Broken() - broken0}, first after {firstBreak:0.0} s; {through} of {rig.Alive} through");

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
            foreach (var id in new[] { "machine_die_01", "swarm_bed_loop_01", "wall_smash_wood_01", "stone_clack_01", "bullet_hit_01" }) Log($"heard: {id} {(Resources.Load<AudioClip>("Sfx/" + id) ? "clip found (unjudged placeholder)" : "MISSING")}");
            rig.Clear();
        }
        static int Broken() { int n = 0; foreach (var c in BreakCells.All) if (!c.Blocking) n++; return n; }
        static class WoodFire_ { public sealed class P { public GE.Survival.Fire.WoodPiece piece; public Vector3 at0; } }
    }
}
