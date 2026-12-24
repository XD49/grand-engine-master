using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm.EditorTools
{
    // FIRST-RAID-1 probe (WINDOWED, the siege scene with the first raid on):
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.FirstRaidProbe -logFile <log>
    // Every action of the rifle loop, and what answers it (seen = the counters and effects that ran, heard = the sound ids played,
    // with "stand-in" where the clip is missing). Stills from his own camera to reports/swarm/firstraid.
    public static partial class SwarmGate
    {
        static string FrDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/swarm/firstraid"));
        public static void FirstRaidProbe()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunFirstRaid()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(FrDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // PILE-1 (FR12): alone, in the siege scene
        public static void PileProbe()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunPile()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(FrDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator RunPile()
        {
            float t = Time.time; SwarmRig rig = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || SwarmSleeper.All.Count == 0 || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, "0: the siege scene never got ready"); yield break; } yield return null; }
            holdCold = true; holdHealth = true; yield return Fr12(rig); yield return Fr13(rig);
        }
        // PILE-1 (director 12-20): a closed box two pieces high (2.4 m) round him, the gnaw paused so only a pile gets them over.
        // 12 with the switch on: seconds from the first press to the first one over; 12 held under the top (no climb): one base kill;
        // a throw off the pile; 6 with the switch on; 12 with it off (as before: none over)
        // FALL-1b (Lead 12-20): a ring of 1 m blocks with a floor on top (capped): 8 bodies gnaw it and do not climb over; the same ring
        // uncapped (gnaw paused): they climb it (the cap is what stops them)
        static IEnumerator Fr13(SwarmRig rig)
        {
            var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var RS = rig.settings;
            var cbp = Object.FindAnyObjectByType<ColdBody>(); float gn0 = life.settings.gnawDps; bool on0 = RS.pileOn;
            if (cbp) { cbp.Hold = true; cbp.Health = 100f; cbp.Warmth = 100f; }
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(2);
            var home = pl.transform.position; var me = home; bool flat = false; const float H = 2.5f;
            for (int a = 0; a < 16 && !flat; a++)
            {
                var c = home + Quaternion.Euler(0f, a * 45f + 22f, 0f) * Vector3.forward * (a < 8 ? 26f : 38f); float lo = 1e9f, hi = -1e9f;
                for (int i = -5; i <= 5; i++) for (int j = -5; j <= 5; j++) { float h = host.Ground.SurfaceHeight(c.x + i, c.z + j); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                bool clear = true; foreach (var b in BreakCells.All) if (b != null && b.Blocking && Vector3.Distance(b.Bounds.center, c) < 10f) { clear = false; break; }
                if (host.Ground.Contains(c.x - 18f, c.z - 18f) && host.Ground.Contains(c.x + 18f, c.z + 18f) && hi - lo < 0.5f && clear) { me = c; flat = true; }
            }
            me.y = host.Ground.SurfaceHeight(me.x, me.z); pl.Teleport(me + Vector3.up * 0.1f, 90f); yield return Seconds(1f); yield return GateInput.LookAt(host.Camera, me + Vector3.right * 20f + Vector3.up * 1.5f, 2f);
            var made = new System.Collections.Generic.List<GameObject>();
            for (int i = 0; i < 6; i++) foreach (float zs in new[] { -H, H }) made.Add(Piece(OnGround(rig, me.x - H + i, me.z + zs), Vector3.forward, 0, $"Fr13_x{i}_{zs}"));
            for (int i = 1; i < 5; i++) foreach (float xs in new[] { -H, H }) made.Add(Piece(OnGround(rig, me.x + xs, me.z - H + i), Vector3.right, 0, $"Fr13_z{i}_{xs}"));
            foreach (var g in made) { var t = g.transform; t.localScale = new Vector3(1f, 1f, 0.3f); t.position += Vector3.down * 0.1f; } // 1 m high
            IEnumerator Ring(bool cap, bool gnaw)
            {
                foreach (var g in made) { g.SetActive(false); g.GetComponent<SwarmWallCell>().Capped = cap; }
                foreach (var g in made) g.SetActive(true); // re-registers: fresh hp and bounds
                Physics.SyncTransforms(); BreakCells.Changed(); rig.Clear(); yield return Frames(4);
                life.settings.gnawDps = gnaw ? gn0 : 0f; RS.pileOn = false;
                float topM = rig.WallTopAt(me + new Vector3(H, 0f, 0f)) - me.y;
                int cd0 = rig.ClimbsDone, gw0 = life.Gnaws; var sp = OnGround(rig, me.x + 12f, me.z + 2f); CamSays(rig, me); rig.SpawnGroup(sp, me - sp, 8, SwarmRig.Shape.Clump);
                float tw = Time.time; while (Time.time - tw < 25f) { if (Time.frameCount % 300 == 0) Log($"FR13 capped {cap}: t {Time.time - tw:0} s, climbs {rig.ClimbsDone - cd0}, gnaw frames {life.Gnaws - gw0}"); yield return null; }
                int inside = 0, broken = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var d = rig.Pos[k] - me; if (Mathf.Abs(d.x) < H - 0.3f && Mathf.Abs(d.z) < H - 0.3f) inside++; }
                foreach (var g in made) if (!g.GetComponent<SwarmWallCell>().Blocking) broken++;
                lastClimbs = rig.ClimbsDone - cd0; lastGnaw = life.Gnaws - gw0; lastInside = inside; lastBroken = broken; lastTop = topM;
            }
            yield return Ring(true, true);
            Check(lastClimbs == 0 && lastGnaw > 0 && (lastInside == 0 || lastBroken > 0), $"FR13: 8 at a capped {lastTop:0.00} m ring (climb reach {RS.climbWallM:0.0} m), gnaw on, 25 s: climbs over {lastClimbs}, gnaw frames {lastGnaw}, pieces broken {lastBroken}, inside {lastInside} (only through a broken piece)");
            yield return Ring(false, false);
            Check(lastClimbs > 0, $"FR13: the same ring uncapped, gnaw paused: climbs over {lastClimbs}, inside {lastInside} (the cap is what stopped them)");
            rig.Clear(); foreach (var g in made) Object.Destroy(g); BreakCells.Changed(); life.settings.gnawDps = gn0; RS.pileOn = on0; yield return Frames(2);
        }
        // Camp's FallHurt read by name (this editor assembly does not reference Camp's)
        sealed class FallHeard
        {
            Component c; System.Type t; FallHeard(Component c) { this.c = c; t = c.GetType(); }
            public static FallHeard Find() { foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "FallHurt") return new FallHeard(m); return null; }
            string P(string n) => t.GetProperty(n)?.GetValue(c) as string ?? "?";
            public string LastThud => P("LastThud"); public string LastGrunt => P("LastGrunt");
            public static implicit operator bool(FallHeard f) => f != null;
        }
        // FR12/FR13 (Lead 12-20, the laptop: 0 joins): Teleport turns him, not the camera; the camera kept its yaw from the steps before, so its
        // keep-out wedge could sit over the wall the wave presses (0 joins, all held ~5 m out). The gate now turns the camera to look at the waves
        static void CamSays(SwarmRig rig, Vector3 me)
        {
            var cam = rig.Host.Camera ? rig.Host.Camera.transform : null; var back = cam ? cam.position - me : Vector3.zero; back.y = 0f;
            Log($"FR12 the camera sits {(back.sqrMagnitude > 1e-4f ? back.normalized.ToString("0.00") : "?")} from him (the wave comes from +x)");
        }
        static int lastClimbs, lastGnaw, lastInside, lastBroken; static float lastTop;
        static IEnumerator Fr12(SwarmRig rig)
        {
            var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var RS = rig.settings; var cam = host.Camera.GetComponent<Camera>();
            var cbp = Object.FindAnyObjectByType<ColdBody>(); bool on0 = RS.pileOn; float gn0 = life.settings.gnawDps, cw0 = RS.climbWallM; life.settings.gnawDps = 0f;
            if (cbp) { cbp.Hold = true; cbp.Health = 100f; cbp.Warmth = 100f; } SwarmRig.PileWhy = true; float slow0 = RS.pileSPer2M; RS.pileSPer2M = 0f; /* SWARM-PILE-1: FR12 is PILE-1's quick pile */
            rig.Clear(); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Frames(2);
            var home = pl.transform.position; var me = home; bool flat = false; const float H = 3.5f;
            for (int a = 0; a < 16 && !flat; a++)
            {   // a flat open place 22-34 m out, no wall within 12 m
                var c = home + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * (a < 8 ? 22f : 34f); float lo = 1e9f, hi = -1e9f;
                for (int i = -6; i <= 6; i++) for (int j = -6; j <= 6; j++) { float h = host.Ground.SurfaceHeight(c.x + i, c.z + j); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                bool clear = true; foreach (var b in BreakCells.All) if (b != null && b.Blocking && Vector3.Distance(b.Bounds.center, c) < 12f) { clear = false; break; }
                if (host.Ground.Contains(c.x - 20f, c.z - 20f) && host.Ground.Contains(c.x + 20f, c.z + 20f) && hi - lo < 0.5f && clear) { me = c; flat = true; }
            }
            me.y = host.Ground.SurfaceHeight(me.x, me.z); pl.Teleport(me + Vector3.up * 0.1f, 90f); yield return Seconds(1f); yield return GateInput.LookAt(host.Camera, me + Vector3.right * 20f + Vector3.up * 1.5f, 2f); // facing the waves (+x): the camera's keep-out wedge behind him is off the side they press
            var made = new System.Collections.Generic.List<GameObject>();
            for (int lv = 0; lv < 2; lv++)
            {
                for (int i = 0; i < 8; i++) foreach (float zs in new[] { -H, H }) made.Add(Piece(OnGround(rig, me.x - H + i, me.z + zs), Vector3.forward, lv, $"Fr12_{lv}_x{i}_{zs}"));
                for (int i = 1; i < 7; i++) foreach (float xs in new[] { -H, H }) made.Add(Piece(OnGround(rig, me.x + xs, me.z - H + i), Vector3.right, lv, $"Fr12_{lv}_z{i}_{xs}"));
            }
            Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(4);
            float topM = rig.WallTopAt(me + new Vector3(H, 0f, 0f)) - me.y;
            Log($"FR12 the box: flat place found {flat}, {Vector3.Distance(me, home):0} m from home; {made.Count} pieces, wall top {topM:0.00} m over the ground; climb reach {RS.climbWallM:0.0} m; a layer {RS.pileLayerN} bodies, {RS.pileLayerM:0.00} m; pile up to {RS.pileMaxM:0.0} m");
            IEnumerator PileShot(string name)
            {   // from the outside, off to one side, at the biggest pile
                var f = rig.PileFaceOf(out var inD); var sd = Vector3.Cross(Vector3.up, inD); f.y = host.Ground.SurfaceHeight(f.x, f.z);
                yield return FrShotSide(name, cam, f - inD * 5.5f + sd * 3.5f + Vector3.up * 2.2f, f - inD * 0.8f + Vector3.up * 1.0f);
            }
            float firstOver = -1f, pressT = -1f; int overs = 0, inside = 0, cdN = 0; bool dumped = false; SwarmRig.PressN.Clear(); SwarmRig.PressSaid.Clear(); int joinsSeen = -1, pilesN = 0; string pilesAt = "";
            string WaveWhere()
            {   // where they are and what they do (the full run: something after FR11 may draw them off)
                int nA = 0; float dS = 0f; var md = new System.Collections.Generic.Dictionary<SwarmRig.Mode, int>();
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { nA++; var d = rig.Pos[k] - me; d.y = 0f; dS += d.magnitude; md.TryGetValue(rig.Doing[k], out int c); md[rig.Doing[k]] = c + 1; }
                var sb = new System.Text.StringBuilder(); foreach (var kv in md) sb.Append($"{kv.Key} {kv.Value} ");
                var tg = rig.Target - me; tg.y = 0f; return $"window has him {rig.InWindowPub(me)} (site {Vector3.Distance(rig.Site, me):0.0} m off), the +x wall on the grid {rig.WallAt(me + Vector3.right * H)}, first press {(rig.FirstPressT < 0f ? -1f : Time.time - rig.FirstPressT):0.0} s ago; keep-out {rig.KeepOutC:0.0} m, the camera's {rig.CamKeepC:0.0} m, alive {nA}, mean from him {(nA > 0 ? dS / nA : 0f):0.0} m, doing [{sb}], the target {tg.magnitude:0.0} m from him";
            }
            IEnumerator Wave(int n, float waitS, bool on, string shot)
            {
                rig.Clear(); yield return Frames(2); RS.pileOn = on; rig.FirstPressT = -1f; rig.PileJoins = 0; rig.PileClimbs = 0; rig.PileCollapses = 0; rig.PileDropped = 0; rig.PileLayerMost = 0; rig.RiseSMin = 99f;
                int cd0 = rig.ClimbsDone; firstOver = -1f; pressT = -1f; overs = 0; inside = 0;
                var sp = OnGround(rig, me.x + 14f, me.z + 3f); CamSays(rig, me); rig.SpawnGroup(sp, me - sp, n, SwarmRig.Shape.Clump); float tw = Time.time; bool shotDone = shot == null;
                while (Time.time - tw < waitS)
                {
                    if (firstOver < 0f && rig.ClimbsDone > cd0) firstOver = Time.time;
                    if (on && !dumped && Time.time - tw > 12f && rig.PileJoins < 4) { dumped = true; Log($"FR12 STALL at {Time.time - tw:0} s, joins {rig.PileJoins}: every body (x, z from him; the +x wall at {H:0.0} m)"); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var d = rig.Pos[k] - me; SwarmRig.PressN.TryGetValue(k, out int pn); SwarmRig.PressSaid.TryGetValue(k, out var ps); Log($"FR12 STALL body {k}: at ({d.x:0.00}, {d.z:0.00}), {rig.Doing[k]}, the wall at its feet {rig.WallAt(rig.Pos[k])}, the wall 0.6 m toward him {rig.WallAt(rig.Pos[k] - new Vector3(d.x, 0f, d.z).normalized * 0.6f)}, {rig.PileOfSay(k)}; Press calls {pn}, last '{ps ?? "never"}'"); } }
                    if (rig.PileJoins != joinsSeen) { joinsSeen = rig.PileJoins; pilesAt = rig.PileList; pilesN = rig.Piles; }
                    if (Time.frameCount % 300 == 0) Log($"FR12 {n} on {on} t {Time.time - tw:0} s: piles [{rig.PileList}], joins {rig.PileJoins}, most layers {rig.PileLayerMost + 1}, collapses {rig.PileCollapses}; {WaveWhere()}");
                    if (!shotDone && rig.PileTop >= 2) { shotDone = true; yield return PileShot(shot); }
                    if (firstOver > 0f && Time.time - firstOver > 3f) break;
                    yield return null;
                }
                pressT = rig.FirstPressT; overs = rig.PileClimbs; cdN = rig.ClimbsDone - cd0;
                if (on) { var ob = new System.Text.StringBuilder(); int no = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && !rig.InPile(k)) { var d = rig.Pos[k] - me; if (Mathf.Abs(d.x) < H - 0.3f && Mathf.Abs(d.z) < H - 0.3f) continue; no++; ob.Append($"({d.x:0.0}, {d.z:0.0}) "); }
                          Log($"FR12 {n}: at the end, {no} outside the box in no pile: {ob}(not explained yet)"); }
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var d = rig.Pos[k] - me; if (Mathf.Abs(d.x) < H - 0.3f && Mathf.Abs(d.z) < H - 0.3f) inside++; }
            }
            // a: 12, on
            yield return Wave(12, 45f, true, "fr12_pile_12");
            float t12 = firstOver > 0f && pressT > 0f ? firstOver - pressT : -1f;
            // Lead 12-20: pass/fail is the mechanism only (presses, joins, 2 layers, the rise time); getting over and how the piles split are
            // facts (they wait on the director: merging split piles is behaviour tuning)
            Check(pressT > 0f && rig.PileJoins >= 8 && rig.PileLayerMost + 1 >= 2 && rig.RiseSMin >= RS.pileRiseS - 0.02f && rig.RiseSMin < 9f,
                $"FR12: 12 at the 2.4 m box, switch on (gnaw paused): presses {(pressT > 0f ? "yes" : "none")}; joins {rig.PileJoins} (8 needed); most layers {rig.PileLayerMost + 1} (2 needed); a rise took at least {rig.RiseSMin:0.00} s (setting {RS.pileRiseS:0.00})");
            Log($"FR12 fact: someone over the 2.4 m wall: {(overs > 0 ? $"yes, {overs} from a pile, first {t12:0.0} s after the first press" : "no")} (all climbs over {cdN}), inside the box {inside}");
            Log($"FR12 fact: piles {pilesN} at the last join (size@cell: {pilesAt})");
            if (pilesN > 1) Log($"FR12 SPLIT: {pilesAt.Trim().Replace(" ", " + ")}");
            // b: 12, on, held under the top (climb reach 0.5 m: the top one never reaches): one base kill, then a throw off the pile
            RS.climbWallM = 0.5f; rig.Clear(); yield return Frames(2); RS.pileOn = true; rig.PileCollapses = 0; rig.PileDropped = 0;
            { var sp = OnGround(rig, me.x + 14f, me.z + 3f); CamSays(rig, me); rig.SpawnGroup(sp, me - sp, 12, SwarmRig.Shape.Clump); }
            { float tb = Time.time; while (rig.PileSize < 8 && Time.time - tb < 40f) yield return null; }
            yield return Seconds(0.6f); int size0 = rig.PileSize, top0 = rig.PileTop, base0 = rig.PileAt(0);
            yield return PileShot("fr12_pile_held");
            rig.Kill(base0); yield return Seconds(0.15f); int size1 = rig.PileSize, top1 = rig.PileTop, drop1 = rig.PileDropped;
            yield return Seconds(0.3f); float y1 = 0f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && !rig.InPile(k)) y1 = Mathf.Max(y1, rig.Pos[k].y - host.Ground.SurfaceHeight(rig.Pos[k].x, rig.Pos[k].z));
            Check(base0 >= 0 && size0 >= 4 && top0 >= 1 && drop1 == size0 - RS.pileLayerN && size1 <= size0 - drop1 + 1 && y1 < 0.05f,
                $"FR12: one base kill under a pile of {size0} ({top0 + 1} layers): dropped {drop1} (every one above the base layer), left {size1} ({top1 + 1} layer); the dropped ones on the ground 0.45 s later (highest {y1:0.00} m up)");
            { float tr = Time.time; while (rig.PileSize < 5 && Time.time - tr < 20f) yield return null; }
            int size2 = rig.PileSize, thr = rig.PileAt(RS.pileLayerN), drop2 = rig.PileDropped; var inF = thr >= 0 ? rig.Pos[thr] - me : Vector3.right; inF.y = 0f;
            if (thr >= 0) rig.Throw(thr, inF, 4f, 1f); else Log($"FR12 no one at place {RS.pileLayerN}: piles [{rig.PileList}]"); yield return Frames(2);
            Check(thr >= 0 && !rig.InPile(thr) && rig.PileDropped - drop2 == Mathf.Max(0, size2 - 2 * RS.pileLayerN),
                $"FR12: re-formed to {size2}; the one at place {RS.pileLayerN} (layer 2) thrown: off the pile {(thr >= 0 && !rig.InPile(thr))}, dropped with it {rig.PileDropped - drop2}, left {rig.PileSize}");
            RS.climbWallM = cw0;
            // c: 6, on
            yield return Wave(6, 35f, true, null);
            Log($"FR12: 6 at the 2.4 m box, switch on: {(firstOver > 0f ? $"first press to first over {firstOver - pressT:0.0} s" : "none over in 35 s")}; over from a pile {overs}, most layers {rig.PileLayerMost + 1} (the top one's feet {rig.PileLayerMost * RS.pileLayerM:0.00} m + climb {RS.climbWallM:0.0} m vs the top {topM:0.00} m)");
            // d: 12, off (as before)
            yield return Wave(12, 25f, false, null);
            Check(rig.PileJoins == 0 && overs == 0 && cdN == 0 && inside == 0, $"FR12: switch off: 12 at the box 25 s: joins {rig.PileJoins}, climbs over {cdN}, inside {inside} (as before: they cannot cross 2.4 m)");
            foreach (var g in made) if (g) Object.Destroy(g); BreakCells.Changed(); rig.Clear();
            SwarmRig.PileWhy = false; RS.pileSPer2M = slow0; life.settings.gnawDps = gn0; RS.pileOn = on0; RS.climbWallM = cw0; pl.Teleport(home + Vector3.up * 0.1f, pl.Yaw); yield return Frames(3);
        }
        static IEnumerator FrShot(string name)
        {
            yield return null; ScreenCapture.CaptureScreenshot(Path.Combine(FrDir, name + ".png")); yield return null; yield return null; Log($"still firstraid/{name}.png");
        }
        // FIRST-RAID-1b: where the rifle, its muzzle and the hand are (side stills, close), and what else hangs at the hand
        public static void FirstRaidLook()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunLook()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(FrDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator FrShotAt(string name, Camera cam, FollowCamera fc, Vector3 at, Vector3 look)
        {
            fc.enabled = false; cam.transform.position = at; cam.transform.LookAt(look); yield return null;
            ScreenCapture.CaptureScreenshot(Path.Combine(FrDir, name + ".png")); yield return null; yield return null; fc.enabled = true; Log($"still firstraid/{name}.png");
        }
        // PULSE-1b (Lead 12-20): a still from a second camera; the play camera (and so his aim, the rifle pose) stays where it was
        static IEnumerator FrShotSide(string name, Camera cam, Vector3 at, Vector3 look)
        {
            yield return null; var go = new GameObject("still camera"); var c2 = go.AddComponent<Camera>(); c2.CopyFrom(cam); c2.enabled = false;
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(look - at, Vector3.up));
            int W = Mathf.Max(640, Screen.width), H = Mathf.Max(360, Screen.height); var rt = RenderTexture.GetTemporary(W, H, 24); c2.targetTexture = rt; c2.Render();
            var was = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = was;
            File.WriteAllBytes(Path.Combine(FrDir, name + ".png"), tex.EncodeToPNG()); c2.targetTexture = null; RenderTexture.ReleaseTemporary(rt); Object.Destroy(tex); Object.Destroy(go);
            Log($"still firstraid/{name}.png (second camera; his aim kept downrange)"); yield return null;
        }
        static float RigUp() => SwarmRig.ThrowFlightS + SwarmSleeper.All[0].settings.blastDownS + 0.4f;
        // PULSE-1: the bot siege with the last pulse blast switched off (the same gate, the switch off for this run)
        public static void SiegeGateBlastOff() { BlastOffNextPlay(); GE.Survival.Loop.EditorTools.LoopTools.SiegeGate(); }
        // for ONE Play: set once in Play (the reset at its start clears one set before it), then the handler takes itself off, so the next Play has its blast (AUDIT-STATICS-1 F12)
        static void BlastOffNextPlay() { EditorApplication.playModeStateChanged -= BlastOffOnce; EditorApplication.playModeStateChanged += BlastOffOnce; }
        static void BlastOffOnce(PlayModeStateChange s) { if (s != PlayModeStateChange.EnteredPlayMode) return; EditorApplication.playModeStateChanged -= BlastOffOnce; SwarmSleeper.GateBlastOff = true; }
        static string V(Vector3 v) => $"({v.x:0.00}, {v.y:0.00}, {v.z:0.00})";
        static IEnumerator RunLook()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, "0: never ready"); yield break; } yield return null; }
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var cam = fc.GetComponent<Camera>();
            holdCold = true; holdHealth = true; GateInput.Begin(); yield return Frames(2); yield return GateInput.Click(); yield return Frames(10);
            var me = pl.transform.position; var fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized; var right = Vector3.Cross(Vector3.up, fwd);
            yield return GateInput.LookAt(fc, me + fwd * 15f + Vector3.up * 1.2f, 1f); yield return Frames(10);
            var g = gun.Held; var mz = g ? g.Find("muzzle") : null; var hb = gun.HandBone;
            Log($"LOOK frame {gun.FrameNow}, in hand {gun.InHand}, player {V(pl.transform.position)}; hand {(hb ? V(hb.position - pl.transform.position) : "none")}; rifle {(g ? V(g.position - pl.transform.position) + " fwd " + V(g.forward) + " active " + g.gameObject.activeInHierarchy + " scale " + V(g.lossyScale) : "none")}; muzzle {(mz ? V(mz.position - pl.transform.position) : "none")}; cam fwd {V(fc.transform.forward)}");
            if (hb) foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.enabled && r.gameObject.activeInHierarchy && Vector3.Distance(r.bounds.center, hb.position) < 0.45f) Log($"LOOK near the hand: '{r.name}' (parent '{(r.transform.parent ? r.transform.parent.name : "")}') at {V(r.bounds.center - pl.transform.position)}, size {V(r.bounds.size)}");
            var c = me + Vector3.up * 1.3f;
            { var mq = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdMannequin>(); var an = Object.FindAnyObjectByType<GE.Survival.Anim.AnimRig>(); Log($"LOOK body: '{(mq ? mq.body : "no mannequin")}' (empty = AnimSettings.defaultBody '{(an && an.Settings ? an.Settings.defaultBody : "?")}'), drawn {(an ? an.name : "?")}"); }
            yield return FrShotSide("look_rifle_held_3q", cam, c + fwd * 2.6f + right * 1.8f + Vector3.up * 0.2f, c - Vector3.up * 0.3f);
            LoopGun.GateHold = true; yield return Seconds(0.2f);
            yield return FrShotSide("look_side_firing", cam, c + right * 2.2f + fwd * 0.4f, c + fwd * 0.3f);
            yield return FrShotSide("look_top_firing", cam, c + Vector3.up * 2f - fwd * 0.3f + right * 0.2f, c + fwd * 0.4f);
            mz = gun.Held ? gun.Held.Find("muzzle") : null; Log($"LOOK firing: muzzle {(mz ? V(mz.position - pl.transform.position) : "none")}, rifle fwd {(gun.Held ? V(gun.Held.forward) : "")}");
            LoopGun.GateHold = false; yield return Seconds(0.3f);
        }
        static string HeardOf(LoopGun g, params string[] ids) => string.Join(", ", ids.Select(i => $"{i} x{(g.Heard.TryGetValue(i, out int n) ? n : 0)}{(g.HeardStandIn.Contains(i) ? " (stand-in)" : "")}"));

        static IEnumerator RunFirstRaid()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || SwarmSleeper.All.Count == 0 || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, "0: the siege scene never got ready"); yield break; } yield return null; }
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var life = rig.GetComponent<SwarmLife>(); var cb = Object.FindAnyObjectByType<ColdBody>();
            holdCold = true; holdHealth = true;
            GateInput.Begin(); yield return Frames(2); yield return GateInput.Click(); yield return Frames(4);
            var S = SwarmSleeper.All[0].settings;
            Check(FirstRaid.I != null && FirstRaid.I.On && LoopGun.RifleOnly && gun.FrameNow == GunFrame.Rifle && rig.settings.hp == 20f && S.maxAlive == 40 && S.breakersMax == 1 && S.thawS == 120f && life.settings.huntTickets == 12 && life.settings.biteTickets == 3,
                $"FR0: first raid on: rifle in the hands {gun.FrameNow}, health {rig.settings.hp:0}, most alive {S.maxAlive}, breakers {S.breakersMax} from thaw {S.breakerFrom:0.00}, thaw {S.thawS:0} s, hunt {life.settings.huntTickets} / bite {life.settings.biteTickets}; rifle {gun.InMag} + {gun.RifleMags} spare (max {gun.rifleSpareMax})");
            yield return GateInput.Tap(Key.Digit1); yield return GateInput.Tap(Key.Digit3); yield return GateInput.Tap(Key.K); yield return Frames(3);
            Check(gun.FrameNow == GunFrame.Rifle && !gun.PanelOpen, $"FR0: keys 1, 3 and K do nothing in the first raid: frame {gun.FrameNow}, the mods panel {(gun.PanelOpen ? "open" : "shut")}");
            var me = pl.transform.position; var fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized;

            // 1. fire into the snow: flash, kick, a casing a round, a white puff and a soft thud where it lands
            var snowAt = me + fwd * 9f; snowAt.y = host.Ground.SurfaceHeight(snowAt.x, snowAt.z);
            yield return GateInput.LookAt(fc, snowAt, 1f);
            int sh0 = gun.RifleShots, ca0 = gun.Casings, ms0 = gun.MissSnow; float kick = 0f; bool flashSeen = false;
            LoopGun.GateHold = true; float tf = Time.time; bool shot1 = false;
            while (Time.time - tf < 0.6f) { kick = Mathf.Max(kick, gun.KickNow); if (gun.transform.GetComponentsInChildren<Light>(true).Any(l => l.gameObject.activeInHierarchy && l.name != "blast light")) flashSeen = true; if (!shot1 && Time.time - tf > 0.25f) { shot1 = true; yield return FrShot("fr_1_fire_into_snow"); } yield return null; }
            LoopGun.GateHold = false; yield return Seconds(0.6f);
            Check(gun.RifleShots > sh0 && gun.Casings - ca0 == gun.RifleShots - sh0 && gun.MissSnow > ms0 && kick > 0f,
                $"FR1: fire into snow: rounds {gun.RifleShots - sh0}, casings {gun.Casings - ca0}, snow puffs {gun.MissSnow - ms0}, view kick up to {kick:0.00}, muzzle flash light seen {flashSeen}; heard {HeardOf(gun, "rifle_auto_loop", "rifle_auto_shot", "rifle_auto_tail", "rifle_shot_heavy", "bullet_snow", "casing_snow", "casing_hard")} (casing sounds {gun.CaseSounds})");
            yield return FrShot("fr_1b_casings_in_snow");

            // 2. a wood post and a rock: chips and a knock, sparks and a ping
            var postAt = me + Quaternion.Euler(0f, -25f, 0f) * fwd * 7f; postAt.y = host.Ground.SurfaceHeight(postAt.x, postAt.z);
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube); post.name = "wood post (probe)"; post.transform.position = postAt + Vector3.up * 0.8f; post.transform.localScale = new Vector3(0.3f, 1.6f, 0.3f);
            var rockAt = me + Quaternion.Euler(0f, 25f, 0f) * fwd * 7f; rockAt.y = host.Ground.SurfaceHeight(rockAt.x, rockAt.z);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Cube); rock.name = "rock (probe)"; rock.transform.position = rockAt + Vector3.up * 0.6f; rock.transform.localScale = new Vector3(1f, 1.2f, 1f); rock.transform.rotation = Quaternion.Euler(0f, 0f, 30f);
            Physics.SyncTransforms(); yield return Frames(2);
            int mw0 = gun.MissWood, mh0 = gun.MissHard;
            yield return GateInput.LookAt(fc, post.transform.position, 0.6f); LoopGun.GateHold = true; yield return Seconds(0.25f); yield return FrShot("fr_2_wood_chips"); yield return Seconds(0.1f); LoopGun.GateHold = false; yield return Seconds(0.3f);
            yield return GateInput.LookAt(fc, rock.transform.position, 0.6f); LoopGun.GateHold = true; yield return Seconds(0.25f); yield return FrShot("fr_2b_rock_sparks"); yield return Seconds(0.1f); LoopGun.GateHold = false; yield return Seconds(0.3f);
            Check(gun.MissWood > mw0 && gun.MissHard > mh0, $"FR2: misses: wood {gun.MissWood - mw0} (brown chips), hard {gun.MissHard - mh0} (sparks); heard {HeardOf(gun, "bullet_wood", "bullet_hit_metal")}");
            Object.Destroy(post); Object.Destroy(rock); yield return Frames(2);

            // 3. empty: the dry click; then the reload start and end
            int spare = gun.HandOverRifle(); gun.GateEmpty(); int dc0 = gun.DryClicks; yield return Frames(2);
            LoopGun.GateHold = true; yield return Seconds(0.3f); LoopGun.GateHold = false; yield return Frames(3);
            bool dry = gun.DryClicks > dc0; string dryLine = gun.LastLine;
            gun.TopUpRifle(Mathf.Max(spare, 6)); yield return Frames(2); if (!gun.Reloading) { LoopGun.GateReload = true; yield return Frames(2); }
            bool started = gun.Reloading; float rt = Time.time; while (gun.Reloading && Time.time - rt < 5f) yield return null; float took = Time.time - rt;
            Check(dry && started && !gun.Reloading && gun.InMag == gun.rifleMag, $"FR3: empty click {gun.DryClicks - dc0} ('{dryLine}'); reload started {started}, ended after {took:0.0} s (slider {gun.rifleReloadS:0.0}), {gun.InMag} in the magazine; heard {HeardOf(gun, "rifle_empty", "rifle_reload", "reload_end")}");

            // 4. hit and kill: a clump of 8 comes at him; hold on the nearest
            var play = Object.FindAnyObjectByType<SwarmPlay>(); int k0 = rig.Kills, f0 = rig.Flinches, h0 = gun.Hits, s0 = gun.RifleShots;
            var from = me + fwd * 22f; from.y = host.Ground.SurfaceHeight(from.x, from.z); rig.SpawnGroup(from, me - from, 8, SwarmRig.Shape.Clump); yield return Seconds(1.5f);
            bool sk = false, sb = false; float tk = Time.time; int bites0 = life.Bites; float joltAtBite = -1f; int bitesSeen = life.Bites;
            while (Time.time - tk < 25f && (rig.Kills - k0 < 6 || life.Bites == bites0))
            {
                me = pl.transform.position; int best = -1; float bd = 40f;
                for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float d = Vector3.Distance(rig.Pos[k], me); if (d < bd) { bd = d; best = k; } }
                // let them reach him once for the bite (hold fire under 3 m until one bite lands), then shoot again
                bool letBite = life.Bites == bites0 && rig.Kills - k0 >= 3;
                if (best >= 0 && !letBite) { var tg = rig.Pos[best] + Vector3.up * (rig.settings.bellyM + rig.settings.bodyM.z * 0.5f); fc.transform.rotation = Quaternion.LookRotation(tg - fc.transform.position); yield return GateInput.LookAt(fc, tg, 2f, 4); LoopGun.GateHold = true; }
                else LoopGun.GateHold = false;
                if (!sk && rig.Kills - k0 >= 1 && rig.Flinches > f0) { sk = true; yield return FrShot("fr_4_hits_and_a_kill"); }
                if (life.Bites != bitesSeen) { bitesSeen = life.Bites; joltAtBite = Mathf.Max(joltAtBite, gun.ShakeNow); if (!sb) { sb = true; yield return FrShot("fr_5_bitten"); } }
                yield return null;
            }
            LoopGun.GateHold = false;
            int fired = gun.RifleShots - s0, kills = rig.Kills - k0;
            Check(kills >= 3 && rig.Flinches > f0, $"FR4: hits {gun.Hits - h0} (flinches {rig.Flinches - f0}, flinch knocks {rig.FlinchSounds}), kills {kills} for {fired} rounds ({(kills > 0 ? fired / (float)kills : 0f):0.0} a kill; health 20 = two hits); corpses fall and roll, debris; heard {HeardOf(gun, "bullet_hit_metal")} + machine_die on each kill (the swarm's own)");
            Check(life.Bites > bites0 && joltAtBite > 0f, $"FR5: bitten {life.Bites - bites0} times: the view jolts ({joltAtBite:0.00}), the red edge; heard bite (Sound SND-RAID-1)");
            rig.Clear(); yield return Frames(3);

            // 5. the breaker: wind-up (the vent glows, breaker_windup), the charge and the crash
            KnockDown.Heard.Clear(); me = pl.transform.position; fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized;
            var bAt = me + fwd * Mathf.Max(6f, life.settings.reachM - 2f); /* inside the reach: it hunts him */ bAt.y = host.Ground.SurfaceHeight(bAt.x, bAt.z); var br = SwarmBreaker.Make(bAt, me - bAt);
            bool sw = false; float tb = Time.time, wu0 = -1f; int cr0 = br.Crashes;
            while (Time.time - tb < 30f && br && br.Crashes == cr0 && br.Now != SwarmBreaker.State.Dead)
            {
                yield return GateInput.LookAt(fc, br.transform.position + Vector3.up * 1.2f, 3f, 3);
                if (br.Now == SwarmBreaker.State.WindUp && wu0 < 0f) wu0 = Time.time;
                if (!sw && br.Now == SwarmBreaker.State.WindUp && Time.time - wu0 > 0.45f) { sw = true; Log($"breaker glow at the still {br.Glow:0.00}, {Vector3.Distance(br.transform.position, pl.transform.position):0.0} m from him"); yield return FrShot("fr_6_breaker_wind_up"); }
                yield return null;
            }
            Check(br && br.WindT > 0f, $"FR6: breaker: wound up {(br ? br.WindT > 0f : false)}, crashes {(br ? br.Crashes - cr0 : 0)} ('{(br ? br.LastCrash : "")}' on '{(br ? br.LastCrashOn : "")}'), state {(br ? br.Now.ToString() : "gone")}; heard breaker_windup, breaker_step, breaker_crash (its own clips); his knock-down [{string.Join(", ", KnockDown.Heard.Distinct())}]");
            if (br) Object.Destroy(br.gameObject); rig.Clear(); yield return Frames(3);

            // 6. the sleeper: a pulse, the wave it sends, the thaw done
            var A = SwarmSleeper.All.FirstOrDefault(s => s.name.StartsWith("sleeper A")) ?? SwarmSleeper.All[0];
            A.GateLit = 1; A.GateFaceC = 80f; int p0 = A.Pulses, sp0 = A.Spawned; float tp = Time.time; bool sv = false;
            while (Time.time - tp < 60f && (A.Pulses == p0 || A.Spawned == sp0)) yield return null;
            Check(A.Pulses > p0 && A.Spawned > sp0, $"FR7: a pulse after {Time.time - tp:0.0} s (knock + whine, the core flash); the wave {A.Spawned - sp0} bodies, {Vector3.Distance(A.FireSpot, pl.transform.position):0} m from him: the legs bed rises as they come");
            { float tw = Time.time; while (Time.time - tw < 12f && !sv) { if (rig.Alive > 0) { int n = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Vector3.Distance(rig.Pos[k], pl.transform.position) < 30f) n++; if (n >= 3) { sv = true; var c = Vector3.zero; int m = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { c += rig.Pos[k]; m++; } yield return GateInput.LookAt(fc, c / m + Vector3.up, 3f); yield return FrShot("fr_7_wave_arriving"); } } yield return null; } }
            A.GateSetThaw(0.99f); float tt = Time.time; while (!A.Thawed && Time.time - tt < 20f) yield return null;
            yield return GateInput.LookAt(fc, A.transform.position + Vector3.up * 1.2f, 3f); yield return FrShot("fr_8_thaw_done");
            Check(A.Thawed, $"FR8: the thaw done after {Time.time - tt:0.0} s (ice_crack_big + knock, the ice off the core)");
            A.GateLit = -1; A.GateFaceC = -1f;

            // 9. BOX-1: the ammo box comes full and refills his spares a magazine a beat while he stands by it; empty gives nothing
            var g = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>();
            if (!g) { Check(false, "FR9: no GridBuild in the scene"); yield break; }
            var side = Vector3.Cross(Vector3.up, fwd).normalized; var home = pl.transform.position;
            var slab = g.SetSlab(home + side * 7f, Quaternion.LookRotation(fwd).eulerAngles.y, 4f); yield return Frames(3);
            GE.Survival.Loop.Grid.GridBuild.Cell Near(Vector2Int k0) { GE.Survival.Loop.Grid.GridBuild.Cell best = null; float bd = 99f; foreach (var c in slab.Cells.Values) if (c.Valid && c.Box == null) { float d = (c.K - k0).magnitude; if (d < bd) { bd = d; best = c; } } return best; }
            int max = gun.rifleSpareMax; gun.HandOverRifle(); int beats0 = g.BoxBeats;
            var b1 = g.SetBox(slab, Near(new Vector2Int(-2, 0))); int held1 = b1.Rifle; string setLine = g.LastLine;
            Check(held1 == g.boxFullMags && g.boxFullMags == 10, $"FR9: a placed ammo box holds {held1} rifle magazines (slider {g.boxFullMags}); '{setLine}'");
            Vector3 By(GE.Survival.Loop.Grid.GridBuild.AmmoBox b) { var d = home - b.Root.position; d.y = 0f; return b.Root.position + d.normalized * 0.8f; }
            var rises = new System.Collections.Generic.List<float>(); int last = gun.RifleMags; bool shot9 = false;
            pl.Teleport(By(b1), Quaternion.LookRotation(b1.Root.position - By(b1)).eulerAngles.y); float t9 = Time.time;
            while (Time.time - t9 < 10f && b1.Rifle > 0) { if (gun.RifleMags != last) { if (gun.RifleMags - last != 1) rises.Add(-1f); else rises.Add(Time.time); last = gun.RifleMags; } if (!shot9 && b1.Rifle == 6) { shot9 = true; yield return FrShotAt("fr_9_ammo_box_refill", fc.GetComponent<Camera>(), fc, b1.Root.position - b1.Root.forward * 1.3f + b1.Root.right * 0.35f + Vector3.up * 1.15f, b1.Root.position + Vector3.up * 0.45f); } yield return null; }
            yield return Seconds(0.6f); if (gun.RifleMags != last) { rises.Add(gun.RifleMags - last == 1 ? Time.time : -1f); last = gun.RifleMags; }
            float gapMin = 99f, gapMax = 0f; for (int i = 1; i < rises.Count; i++) { float d = rises[i] - rises[i - 1]; gapMin = Mathf.Min(gapMin, d); gapMax = Mathf.Max(gapMax, d); }
            Check(!rises.Contains(-1f) && rises.Count == held1 && b1.Rifle == 0 && gun.RifleMags == held1 && gapMin > g.boxBeatS * 0.6f,
                $"FR9: by the box with 0 of {max}: the spares rose one by one {rises.Count} times ({gapMin:0.00}-{gapMax:0.00} s apart, beat {g.boxBeatS:0.00}) to {gun.RifleMags}; the box ends at {b1.Rifle}, its stack shows {b1.Shown.Count(m => m.activeSelf)}; heard reload_end x{g.BoxBeats - beats0}; '{g.LastLine}'");
            var b2 = g.SetBox(slab, Near(new Vector2Int(2, 0))); yield return Frames(4); /* the stack shows the stock (BoxesTick) */
            yield return FrShotAt("fr_9b_ammo_box_full", fc.GetComponent<Camera>(), fc, b2.Root.position - b2.Root.forward * 1.3f + b2.Root.right * 0.35f + Vector3.up * 1.15f, b2.Root.position + Vector3.up * 0.45f);
            pl.Teleport(By(b2), Quaternion.LookRotation(b2.Root.position - By(b2)).eulerAngles.y); t9 = Time.time;
            while (Time.time - t9 < 6f && gun.RifleMags < max) yield return null; yield return Seconds(1f);
            Check(gun.RifleMags == max && b2.Rifle == 10 - (max - held1), $"FR9: a second box: the spares topped up to the most {gun.RifleMags} of {max} and stopped; the box ends at {b2.Rifle} (10 - {max - held1})");
            gun.HandOverRifle(); pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Seconds(0.5f); int dry0 = g.BoxDryClicks;
            pl.Teleport(By(b1), Quaternion.LookRotation(b1.Root.position - By(b1)).eulerAngles.y); yield return Seconds(2f);
            Check(gun.RifleMags == 0 && g.BoxDryClicks == dry0 + 1, $"FR9: an empty box gives nothing: spares {gun.RifleMags} after 2 s by it, its stack shows {b1.Shown.Count(m => m.activeSelf)}; dry clicks on stepping up {g.BoxDryClicks - dry0} (rifle_empty); '{g.LastLine}'");
            // 10. BOX-1b: his run (Shift) with the shared settings (director 12-20: walk x1.45): the speed reached and the planted feet's slide (the anim rig's meter)
            {
                var ar = Object.FindAnyObjectByType<GE.Survival.Anim.AnimRig>(); var mv = pl.GetComponent<GE.Survival.Move.MoveBody>();
                pl.Teleport(home, Quaternion.LookRotation(-side).eulerAngles.y); yield return Seconds(0.6f); yield return GateInput.LookAt(fc, home - side * 20f + Vector3.up * 1.5f, 0.5f);
                var res = new System.Collections.Generic.List<string>(); var vs = new System.Collections.Generic.List<float>();
                {
                    pl.Teleport(home, Quaternion.LookRotation(-side).eulerAngles.y); yield return Seconds(0.5f);
                    GateInput.Hold(Key.W, true); GateInput.Hold(Key.LeftShift, true); yield return Seconds(0.8f); if (ar != null && ar.Meter != null) ar.Meter.Reset();
                    float vSum = 0f; int vn = 0; float tr = Time.time; var q0 = pl.transform.position;
                    while (Time.time - tr < 2f) { var q1 = pl.transform.position; if (Time.deltaTime > 0f) { vSum += Vector3.ProjectOnPlane(q1 - q0, Vector3.up).magnitude / Time.deltaTime; vn++; } q0 = q1; yield return null; }
                    GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Seconds(0.6f);
                    float mean = vn > 0 ? vSum / vn : 0f; vs.Add(mean); float mul = mv && mv.Settings && mv.Settings.climb != null ? mv.Settings.climb.walkSpeedMul : 1f;
                    res.Add($"set {(mv && mv.Spec != null ? mv.Spec.sprintSpeed * mul : 0f):0.00} (run {(mv && mv.Spec != null ? mv.Spec.sprintSpeed : 0f):0.00} x {mul:0.00}): ran {mean:0.00} m/s mean{(mv ? $" (snow x{mv.SnowShare:0.00})" : "")}, feet slide {(ar != null && ar.Meter != null ? $"{ar.Meter.MeanSlide:0.000} mean / {ar.Meter.SlideMax:0.000} max m a frame over {ar.Meter.ContactFrames} planted frames, forward {ar.Meter.MeanSlideForward:+0.000;-0.000}" : "(no anim rig)")}");
                }
                pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Seconds(0.3f);
                Check(vs.Count == 1 && vs[0] > 2f, $"FR10: his run (the shared settings): {string.Join(" | ", res)}; the bodies walk {rig.settings.speedMs.x:0.00}-{rig.settings.speedMs.y:0.00} (his walk {rig.WalkMs:0.00} x the share)");
            }
            // 11. PULSE-1 (director 12-20): the thaw's last pulse is a blast: inside the kill ring they die, in the push ring they are thrown
            //     back and downed, past it nothing; the breaker is thrown and downed, not killed; he stands inside and is not hurt.
            //     Then the same with the switch off: nothing happens (as before)
            {
                var c11 = A.transform.position; c11.y = host.Ground.SurfaceHeight(c11.x, c11.z); var dP = Vector3.ProjectOnPlane(home - c11, Vector3.up); dP = dP.sqrMagnitude > 1f ? dP.normalized : -fwd;
                var dS = Vector3.Cross(Vector3.up, dP).normalized; var cam11 = fc.GetComponent<Camera>();
                var inner = new System.Collections.Generic.List<int>(); var ring = new System.Collections.Generic.List<int>(); var outer = new System.Collections.Generic.List<int>(); SwarmBreaker br11 = null;
                Vector3 G(Vector3 q) { q.y = host.Ground.SurfaceHeight(q.x, q.z); return q; }
                float D(Vector3 q) { var d = q - c11; d.y = 0f; return d.magnitude; }
                void Lay()
                {
                    rig.Clear(); inner.Clear(); ring.Clear(); outer.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject);
                    for (int i = 0; i < 4; i++) { var q = G(c11 - dP * 5f + dS * (i - 1.5f) * 1.2f); int k = rig.Spawn(q, 0f); if (k >= 0) inner.Add(k); }
                    for (int i = 0; i < 6; i++) { var q = G(c11 + Quaternion.Euler(0f, 60f * i + 30f, 0f) * dP * 12f); int k = rig.Spawn(q, 0f); if (k >= 0) ring.Add(k); }
                    for (int i = 0; i < 3; i++) { var q = G(c11 + dS * 24f + dP * (i - 1) * 2f); int k = rig.Spawn(q, 0f); if (k >= 0) outer.Add(k); }
                    var bq = G(c11 - dS * 11f); br11 = SwarmBreaker.Make(bq, c11 - bq);
                }
                A.Refreeze(); A.GateLit = 0; A.GateFaceC = -1f; S.lastBlast = true;
                pl.Teleport(G(c11 + dP * 3f), Quaternion.LookRotation(-dP).eulerAngles.y); yield return Seconds(0.5f);
                Lay(); yield return Frames(2);
                var camAt = c11 + dP * 30f + dS * 8f + Vector3.up * 15f;
                yield return FrShotAt("fr_11a_blast_before", cam11, fc, camAt, c11);
                var before = new System.Collections.Generic.Dictionary<int, float>(); foreach (var k in ring) before[k] = D(rig.Pos[k]); var bp0 = br11.transform.position;
                int innerIn = inner.Count(k => rig.IsAlive(k) && D(rig.Pos[k]) < S.blastKillM); var inRing = ring.Where(k => rig.IsAlive(k) && D(rig.Pos[k]) >= S.blastKillM && D(rig.Pos[k]) < S.blastPushM).ToList(); int ringIn = inRing.Count;
                Log($"FR11 laid: inner at {string.Join(", ", inner.Select(k => D(rig.Pos[k]).ToString("0.0")))} m; ring at {string.Join(", ", ring.Select(k => D(rig.Pos[k]).ToString("0.0")))} m; outer at {string.Join(", ", outer.Select(k => D(rig.Pos[k]).ToString("0.0")))} m");
                float hp0 = cb ? cb.Health : 0f; bool hh = holdHealth; holdHealth = false; int thrown0 = rig.Thrown;
                A.GateThaw(); float tb11 = Time.time; yield return Frames(2); float shake = gun.ShakeNow;
                while (Time.time - tb11 < 0.3f) yield return null;
                yield return FrShotAt("fr_11b_blast_frame", cam11, fc, camAt, c11);
                while (Time.time - tb11 < 1.0f) yield return null;
                int downedAt1 = inRing.Count(k => rig.IsAlive(k) && rig.Downed(k)); var brState1 = br11 ? br11.Now : SwarmBreaker.State.Dead;
                var gains = inRing.Where(k => rig.IsAlive(k)).Select(k => D(rig.Pos[k]) - before[k]).ToList(); float brMoved = br11 ? Vector3.Distance(Vector3.ProjectOnPlane(br11.transform.position - bp0, Vector3.up), Vector3.zero) : 0f;
                while (Time.time - tb11 < 2.0f) yield return null;
                yield return FrShotAt("fr_11c_blast_2s_after", cam11, fc, camAt, c11);
                while (Time.time - tb11 < RigUp()) yield return null;
                int downedLate = ring.Count(k => rig.IsAlive(k) && rig.Downed(k)); float hp1 = cb ? cb.Health : 0f; holdHealth = hh;
                Check(A.BlastKilled == innerIn && innerIn == inner.Count && inner.All(k => !rig.IsAlive(k)) && outer.All(k => rig.IsAlive(k) && !rig.Downed(k)),
                    $"FR11: the blast killed {A.BlastKilled} of {inner.Count} bodies within {S.blastKillM:0} m; the {outer.Count} past {S.blastPushM:0} m untouched {outer.Count(k => rig.IsAlive(k))}");
                Check(A.BlastThrown == ringIn && ringIn >= ring.Count - 1 && rig.Thrown - thrown0 == ringIn && gains.Count == ringIn && gains.Min() > S.blastThrowM * 0.6f && downedAt1 == ringIn && downedLate == 0,
                    $"FR11: thrown {A.BlastThrown} of the {ringIn} in the push ring at the thaw ({ring.Count} laid): they landed {gains.Min():0.0}-{gains.Max():0.0} m further out (throw {S.blastThrowM:0}), down at 1 s {downedAt1}, still down at {RigUp():0.0} s {downedLate}");
                Check(br11 && br11.Blasted == 1 && br11.Now != SwarmBreaker.State.Dead && brState1 == SwarmBreaker.State.Stunned && brMoved > S.blastThrowM * 0.6f,
                    $"FR11: the breaker thrown {brMoved:0.0} m and downed ({brState1} at 1 s), alive {(br11 ? br11.Now.ToString() : "gone")}");
                Check(hp1 >= hp0 - 0.01f && shake > 0.3f, $"FR11: he stood {D(pl.transform.position):0.0} m from the core: health {hp0:0} -> {hp1:0} (not hurt), the view shook {shake:0.00}; heard core_blast_boom (clip {(Resources.Load<AudioClip>("Sfx/core_blast_boom") ? "in" : "MISSING")}, alt {(Resources.Load<AudioClip>("Sfx/core_blast_boom_alt") ? "in" : "MISSING")}), body_thrown_land x{(Resources.Load<AudioClip>("Sfx/body_thrown_land_01") ? 4 : 0)}, breaker_thrown_land x{(Resources.Load<AudioClip>("Sfx/breaker_thrown_land_01") ? 2 : 0)} (SND-RAID-2)");
                // PULSE-1b: the quiet after the blast: the fire lit now (pulses would come at once), none until the quiet is over, then they go on
                { A.GateLit = 1; int pq0 = A.Pulses; float qEnd = A.BlastT + S.blastQuietS; float firstP = -1f;
                  while (Time.time < qEnd + 1.5f) { if (firstP < 0f && A.Pulses > pq0) firstP = Time.time - A.BlastT; yield return null; }
                  Check(S.blastQuietS > 1f && firstP >= S.blastQuietS - 0.05f && firstP <= S.blastQuietS + 1.0f,
                    $"FR11: the quiet after the blast: the fire lit, the first pulse came {firstP:0.0} s after the blast (quiet {S.blastQuietS:0.0} s), none before");
                  A.GateLit = 0; }
                Log($"PULSE-1 on: killed {A.BlastKilled}, thrown {A.BlastThrown}, breakers {A.BlastBreakers}, dust {rig.GetComponent<SwarmDust>()?.Emitted}");
                // the switch off: the thaw completes and nothing else happens
                A.Refreeze(); A.GateLit = 0; S.lastBlast = false; Lay(); yield return Frames(2);
                int alive0 = rig.Alive, thrownOff = rig.Thrown; var bpOff = br11.transform.position;
                A.GateThaw(); float tOff = Time.time; A.GateLit = 1; int pOff = A.Pulses; while (Time.time - tOff < 1.0f) yield return null; int pulsedOff = A.Pulses - pOff; A.GateLit = 0;
                Check(pulsedOff >= 1, $"FR11: switch off: the fire lit after the thaw, {pulsedOff} pulse(s) within 1 s: no quiet window, as before");
                Check(A.Thawed && A.BlastT < 0f && rig.Alive >= alive0 && rig.Thrown == thrownOff && br11 && br11.Blasted == 0,
                    $"FR11: switch off: thawed {A.Thawed}, no blast (blast time {A.BlastT:0}), alive {alive0} -> {rig.Alive}, thrown {rig.Thrown - thrownOff}, the breaker blasted {(br11 ? br11.Blasted : -1)}: as before");
                S.lastBlast = true; foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject); rig.Clear(); A.Refreeze(); A.GateLit = -1; pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Frames(3);
            }
            // FALL-1 (director 12-20): dropped from above where he stands (under 3 m, else it reads as a teleport): the drop is read,
            // the hurt is the fall rules', his health (or warmth) falls by it
            {
                var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); var cbf = Object.FindAnyObjectByType<ColdBody>(); bool hhf = holdHealth; holdHealth = false;
                foreach (float up in new[] { 1.2f, 2.2f, 2.9f })
                {
                    if (!mb || !cbf) { Check(false, "FALL: no MoveBody or ColdBody"); break; }
                    yield return Seconds(0.6f); var atF = pl.transform.position; int fl0 = mb.Falls; float hl0 = cbf.Cold.healthOn ? cbf.Health : cbf.Warmth;
                    pl.Teleport(atF + Vector3.up * up, pl.Yaw); float tfl = Time.time; while (mb.Falls == fl0 && Time.time - tfl < 4f) yield return null; yield return Frames(2);
                    float hl1 = cbf.Cold.healthOn ? cbf.Health : cbf.Warmth, lostF = hl0 - hl1, wantF = mb.Settings.fall.Hurt(mb.LastDropM, mb.LooseUnder(pl.transform.position.x, pl.transform.position.z));
                    Check(mb.Falls == fl0 + 1 && Mathf.Abs(mb.LastDropM - up) < 0.35f && Mathf.Abs(lostF - mb.LastFallHurt) < 0.6f && Mathf.Abs(mb.LastFallHurt - wantF) < 0.01f && (up < 1.5f) == (mb.LastFallHurt <= 0f),
                        $"FALL: dropped from {up:0.0} m: read a drop of {mb.LastDropM:0.00} m onto {mb.LooseUnder(pl.transform.position.x, pl.transform.position.z):0.00} m loose snow, hurt {mb.LastFallHurt:0.0} (the rules: {wantF:0.0}), {(cbf.Cold.healthOn ? "health" : "warmth")} {hl0:0} -> {hl1:0}");
                    var fh = FallHeard.Find();
                    if (fh) Check(fh.LastThud == "fall_land_thud_snow" && fh.LastGrunt == (mb.LastFallHurt <= 0f ? "" : mb.LastFallHurt < 20f ? "fall_grunt_hurt_light" : "fall_grunt_hurt_hard"),
                        $"FALL-1b: heard on {up:0.0} m into snow: thud '{fh.LastThud}', grunt '{fh.LastGrunt}' (hurt {mb.LastFallHurt:0.0}: none under 0, light under 20, hard from 20)");
                    if (cbf.Cold.healthOn) cbf.Health = 100f; else cbf.Warmth = 100f;
                }
                {   // FALL-1b: a hard fall (lifted in two steps of under 3 m, so it is not a teleport) and one onto a built piece (the wood thud)
                    var fh = FallHeard.Find();
                    if (mb && cbf && fh)
                    {
                        yield return Seconds(0.6f); var atF = pl.transform.position; int fl0 = mb.Falls;
                        pl.Teleport(atF + Vector3.up * 2.4f, pl.Yaw); yield return null; pl.Teleport(atF + Vector3.up * 4.6f, pl.Yaw);
                        float tfl = Time.time; while (mb.Falls == fl0 && Time.time - tfl < 4f) yield return null; yield return Frames(2);
                        Check(mb.LastFallHurt >= 20f && fh.LastGrunt == "fall_grunt_hurt_hard" && fh.LastThud == "fall_land_thud_snow",
                            $"FALL-1b: a {mb.LastDropM:0.00} m fall into snow: hurt {mb.LastFallHurt:0.0}, grunt '{fh.LastGrunt}', thud '{fh.LastThud}'");
                        if (cbf.Cold.healthOn) cbf.Health = 100f; else cbf.Warmth = 100f;
                        var at2 = pl.transform.position + pl.transform.right * 3f; at2.y = rig.Host.Ground.SurfaceHeight(at2.x, at2.z);
                        var blk = Piece(at2, Vector3.forward, 0, "FallWoodBlock"); blk.transform.localScale = new Vector3(1.6f, 1.2f, 1.6f); Physics.SyncTransforms();
                        pl.Teleport(at2 + Vector3.up * 1.3f, pl.Yaw); yield return Seconds(1f); var top = pl.transform.position; fl0 = mb.Falls;
                        pl.Teleport(top + Vector3.up * 2.2f, pl.Yaw); tfl = Time.time; while (mb.Falls == fl0 && Time.time - tfl < 4f) yield return null; yield return Frames(2);
                        Check(mb.Falls == fl0 + 1 && fh.LastThud == "fall_land_thud_wood" && fh.LastGrunt == (mb.LastFallHurt <= 0f ? "" : "fall_grunt_hurt_light"),
                            $"FALL-1b: onto a built piece (its top {top.y - at2.y:0.00} m up) from 2.2 m over it: drop {mb.LastDropM:0.00} m, hurt {mb.LastFallHurt:0.0}, thud '{fh.LastThud}', grunt '{fh.LastGrunt}'");
                        if (cbf.Cold.healthOn) cbf.Health = 100f; else cbf.Warmth = 100f;
                        Object.DestroyImmediate(blk); BreakCells.Changed(); pl.Teleport(atF, pl.Yaw); yield return Seconds(0.5f);
                    }
                }
                holdHealth = hhf;
            }
            yield return Fr12(rig); // PILE-1
            yield return Fr13(rig); // FALL-1b
            Log($"FR stand-ins (no clip of their own yet): [{string.Join(", ", gun.HeardStandIn)}]");
        }
    }
}
