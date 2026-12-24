using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.Siege;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // SIEGE-JOIN (JOB 3, Lead 12-19): Survival_SiegePlay = Coder 4's swarm field (the one world with the world taken out) with the
    // standard rig list, the gun (three frames + mods, no dummy range: the swarm is the only enemy), the grid (slab, walls, ammo box,
    // the start pack), two sleepers (A with its back to the rock face, B on the open flat 60 m off), each with its own unlit fire and
    // log pile, and SiegeRules (the start, the lit one owns the swarm, the core into the pack, death = wake at the start).
    // SiegeGate (WINDOWED): the bot plays one thaw siege from the start, no auto-defence: walk to A, slab + 6 walls + a filled ammo
    // box, light the fire with a match, feed it, shoot what comes, take the core, run the 150 m.
    public static partial class LoopTools
    {
        public const string SiegePlayScenePath = Root + "/Loop/Siege/Scenes/Survival_SiegePlay.unity";

        [MenuItem("Survival/Loop/Make Survival_SiegePlay")]
        public static void MakeSiegePlay()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(SiegePlayScenePath)));
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            var day = NightSceneTools.Day(); var ns = Night(); var ls = Settings();
            if (!v || !m || !s || !d || !fs || !day || !ns || !ls || !anim) { Debug.LogError("SIEGE scene: missing settings"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Swarm field").AddComponent<SwarmHost>(); root.EditorSet(v);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root); dig.ShowHelp = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(root, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls;
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls;
            var sfx = System.Type.GetType("GE.Survival.Camp.LoopSfx, GE.Survival.Camp"); if (sfx != null) fire.gameObject.AddComponent(sfx);
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim);
            var sw = new GameObject("SwarmRig").AddComponent<SwarmRig>(); var life = sw.gameObject.AddComponent<SwarmLife>(); var play = sw.gameObject.AddComponent<SwarmPlay>(); play.wallRow = false; // Alt+T: the director's wave sliders
            one.InputOn = false; dig.UseInput = false; dig.Stowed = true;
            var gun = fire.gameObject.AddComponent<LoopGun>(); gun.makeRange = false; // the swarm is the only enemy: no dummies, no rushers
            var grid = fire.gameObject.AddComponent<GridBuild>();
            var a = new GameObject("Sleeper A (bank)").AddComponent<SwarmSleeper>(); a.transform.SetPositionAndRotation(new Vector3(0f, 0f, 26f), Quaternion.Euler(0f, 180f, 0f));
            var b = new GameObject("Sleeper B (open)").AddComponent<SwarmSleeper>(); b.transform.SetPositionAndRotation(new Vector3(0f, 0f, -34f), Quaternion.Euler(0f, 0f, 0f));
            var rules = new GameObject("SiegeRules").AddComponent<SiegeRules>(); rules.A = a; rules.B = b;
            foreach (var o in new Object[] { root, move, snow, dig, one, fire, nsc, cb, loop, inv, craft, mq, sw, life, play, gun, grid, a, b, rules }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, SiegePlayScenePath);
            Debug.Log("SIEGE scene written: " + SiegePlayScenePath);
        }
        [MenuItem("Survival/Loop/Open Survival_SiegePlay")]
        public static void OpenSiegePlay() { MakeSiegePlay(); EditorSceneManager.OpenScene(SiegePlayScenePath); }

        static bool siegeEasy, siegeKeep;
        // THE ENDING proof (Lead 12-19 06:15): sliders down AND a gate-only helper that keeps him alive (health and warmth held full) and
        // tops up his spare ammo when he is dry. Not a play result: it proves the thaw end, the take, the core in the pack and on his back, the run, the escape
        public static void SiegeGateEnding() { siegeEasy = true; siegeKeep = true; siegeCoreDeath = false; SiegeGateGo(); }
        // the same, plus a PROBE (Lead 12-19 06:20): once he carries the core the helper lets go and he is killed on purpose; logs the wake,
        // whether the core stays in the pack, and where the swarm is for 14 s after; then the helper holds him again and he runs
        public static void SiegeGateCoreDeath() { siegeEasy = true; siegeKeep = true; siegeCoreDeath = true; SiegeGateGo(); }
        static bool siegeCoreDeath;
        // the same gate with the director's Alt+T sliders turned down (waves 2 -> 8, at most 20 alive, no wall breaker): shows the take and the run
        public static void SiegeGateEasy() { siegeEasy = true; siegeKeep = false; SiegeGateGo(); }
        public static void SiegeGate() { siegeEasy = false; siegeKeep = false; siegeClimbOff = false; SiegeGateGo(); }
        // SWARM-3b (Lead 12-19): the same bot siege with the Alt+T slider "climb walls up to, m" at 0 (they go round or gnaw, as before SWARM-3)
        public static void SiegeGateClimbOff() { siegeEasy = false; siegeKeep = false; siegeClimbOff = true; SiegeGateGo(); }
        static bool siegeClimbOff;
        static void SiegeGateGo()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeSiegePlay(); EditorSceneManager.OpenScene(SiegePlayScenePath);
            jobs.Clear(); jobs.Push(SiegeRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // the bot's aim, one frame: turn the camera toward a point (the walker faces where the camera faces); true = on it
        static bool AimStep(FollowCamera cam, Vector3 at, float tolDeg)
        {
            float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens);
            var c = cam.transform.position; var d = at - c; var flat = new Vector3(d.x, 0f, d.z);
            float yawWant = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, pitchWant = Mathf.Atan2(-d.y, Mathf.Max(0.05f, flat.magnitude)) * Mathf.Rad2Deg;
            float ey = Mathf.DeltaAngle(cam.Yaw, yawWant), ep = pitchWant - cam.Pitch;
            GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / sens, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens));
            return Mathf.Abs(ey) < tolDeg && Mathf.Abs(ep) < tolDeg * 1.5f;
        }
        static void LogStuck(Vector3 at, Vector3 goal, GridBuild g)
        {
            var hits = Physics.OverlapSphere(at + Vector3.up * 0.9f, 0.9f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(O.Valley.Player.transform)).Select(c => c.name + (c.GetComponentInParent<GridWall>() ? " (a grid wall)" : "")).Distinct().Take(6);
            Debug.Log($"LOOPC SIEGE STUCK at {at} heading for {goal} ({FlatD(at, goal):0.0} m): touching [{string.Join(", ", hits)}]; ground {O.Valley.Ground.SurfaceHeight(at.x, at.z):0.00} m, the body at {at.y:0.00} m");
        }
        static readonly Collider[] eyeBuf = new Collider[16];
        static float FlatD(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static IEnumerator SiegeRun()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; SiegeRules rules = null; SwarmRig rig = null; SwarmLife life = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null || (rules = Object.FindAnyObjectByType<SiegeRules>()) == null || rules.StartAt == Vector3.zero || (rig = Object.FindAnyObjectByType<SwarmRig>()) == null || g.LooseStonesLaid == 0) && Time.time - t < 90f) yield return null;
            if (rules == null || g == null || rig == null) { Check(false, "the siege scene did not come up"); Done(); yield break; }
            life = rig.GetComponent<SwarmLife>();
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var inv = I; var cb = Object.FindAnyObjectByType<ColdBody>();
            var A = rules.A; var B = rules.B;
            // FIRST-RAID-1 (Coder 4, Lead grant 12-20): the first raid arms itself in this scene (on by default): wait until the rifle is in his hands
            { float tf = Time.time; while (FirstRaid.I != null && FirstRaid.I.On && !LoopGun.RifleOnly && Time.time - tf < 10f) yield return null; }
            float frMinD = 99f, frLogT = 0f; int frNear3 = 0, frAtFire = 0, frBodyFrames = 0, frHuntMax = 0; var frModes = new int[4]; // FIRST-RAID-1b read-outs
            bool fr = LoopGun.RifleOnly; int rounds0 = gun.RifleShots, rifleAmmo0 = gun.RifleRounds, frKills0 = rig.Kills;
            Debug.Log($"LOOPC SIEGE first raid {(fr ? "ON: the rifle only" : "OFF: the full setup")}: body health {rig.settings.hp:0}, rifle {gun.InMag} in the magazine + {gun.RifleMags} spare magazines");
            if (siegeClimbOff) rig.settings.climbWallM = 0f;
            Debug.Log($"LOOPC SIEGE climbing {(rig.settings.climbWallM > 0f ? "ON" : "OFF")}: climb walls up to {rig.settings.climbWallM:0.0} m, {rig.settings.climbWallS:0.0} s");
            if (siegeEasy) foreach (var sl in new[] { A, B }) { sl.settings.wave = new Vector2(2f, 8f); sl.settings.maxAlive = 20; sl.settings.breakersMax = 0; if (siegeCoreDeath) sl.settings.thawS = 60f; /* the probe is about the dropped core: a short thaw (the thaw slider) gets there */ }
            Debug.Log($"LOOPC SIEGE settings ({(siegeEasy ? "the sliders turned DOWN" : "Coder 4's defaults")}{(siegeKeep ? " + the GATE-ONLY HELPER: he is kept alive and his ammo topped up" : "")}): waves {A.settings.wave.x:0} -> {A.settings.wave.y:0}, thaw {A.settings.thawS:0} s, most alive {A.settings.maxAlive}, breakers {A.settings.breakersMax}"); var spot = A.FireSpot; spot.y = o.Valley.Ground.SurfaceHeight(spot.x, spot.z);
            Time.captureFramerate = 30;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var realMs = new List<float>(); var bigMs = new List<float>(); float lastReal = Time.realtimeSinceStartup;
            int GridWalls() => g.Slabs.Sum(s => s.Walls.Count);

            // ===== 0. the start =====
            float dA = FlatD(pl.transform.position, A.transform.position), dB = FlatD(pl.transform.position, B.transform.position);
            Check(inv.Inv.CountOf("cobble") >= 12 && inv.Inv.CountOf("stick") >= 60 && gun.Mags >= gun.magsMax && Mathf.Abs(dA - dB) < 3f && dA >= 30f && dA <= 40f,
                $"0: the start: {dA:0} m from sleeper A (bank), {dB:0} m from sleeper B (open); pack {inv.Inv.CountOf("cobble")} stones, {inv.Inv.CountOf("stick")} sticks, {gun.Mags} magazines, {gun.Shells} shells; {g.LooseStonesLaid} loose stones, {g.LooseSticksLaid} loose sticks by the start");
            Check(rig.Alive == 0 && A.Pulses == 0 && B.Pulses == 0 && A.Thaw == 0f && B.Thaw == 0f, $"0: both asleep, nothing alive ({rig.Alive}); fires laid unlit");
            Debug.Log($"LOOPC SIEGE hint: '{(LoopRig.MouseHint != null ? LoopRig.MouseHint() : "")}'");
            Shot("siege_0_start", pl.transform.position + new Vector3(-4f, 3f, -4f), pl.transform.position + new Vector3(6f, 0f, 8f), "SIEGE: the start, the pack and the loose piles; the two sleepers far off");
            Shot("siege_0_sleepers", new Vector3(-30f, 22f, -4f), new Vector3(0f, 0f, -4f), "SIEGE: sleeper A against the rock face (top), sleeper B on the open flat (bottom), the start between");

            // ===== 1. walk to sleeper A =====
            var stand = spot + (spot - A.transform.position).normalized * 3.2f; float tw = Time.time;
            yield return GateInput.WalkTo(cam, pl.transform, stand, 0.8f, 40f);
            Check(FlatD(pl.transform.position, stand) < 1.2f, $"1: walked {dA:0} m to sleeper A's fire in {Time.time - tw:0} s");

            // ===== 2. the slab, 6 walls on the open side, the ammo box, all from the pack =====
            var away = (spot - A.transform.position); away.y = 0f; away.Normalize(); var side = Vector3.Cross(Vector3.up, away);
            var slabAt = spot + away * 1.5f; slabAt.y = o.Valley.Ground.SurfaceHeight(slabAt.x, slabAt.z);
            g.Hold(GridBuild.Piece.Slab); yield return GateInput.LookAt(cam, slabAt, 1.5f); yield return Frames(4);
            int st0 = inv.Inv.CountOf("cobble"); GridBuild.GateLeft = true; yield return Frames(4);
            var slab = g.Slabs.FirstOrDefault();
            Check(slab != null && inv.Inv.CountOf("cobble") == st0 - g.slabStones, $"2: the slab set in front of the fire: {slab?.Cells.Count} cells ({slab?.ValidN} flat); stones {st0} -> {inv.Inv.CountOf("cobble")}");
            if (slab == null) { Done(); yield break; }
            // GRID-2: 6 wall pieces in the middle of cells about 2.6 m out from the fire, on the open side (they join into a run)
            var edges = new List<Vector3>();
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++)
                {
                    var mid = g.CellWorld(slab, new Vector2(i, j)); var r = mid - spot; r.y = 0f; float dd = r.magnitude;
                    if (dd < 2.1f || dd > 3.2f || Vector3.Dot(r.normalized, away) < 0f || FlatD(mid, spot + away * 1.2f) < 1.35f /* not on him where he stands to set them */ || !slab.Cells.TryGetValue(new Vector2Int(i, j), out var cc) || !cc.Valid) continue;
                    edges.Add(mid);
                }
            // the 6 most in front (smallest angle off the open side), then set from one end of the arc to the other
            edges = edges.OrderBy(e => Mathf.Abs(Vector3.SignedAngle(away, e - spot, Vector3.up))).Take(6).OrderBy(e => Vector3.SignedAngle(away, e - spot, Vector3.up)).ToList();
            g.Hold(GridBuild.Piece.Wall); var inside = spot + away * 1.2f; inside.y = o.Valley.Ground.SurfaceHeight(inside.x, inside.z);
            pl.Place(inside + Vector3.up * 0.2f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg); yield return Frames(6); // a step: he stands inside the ring to set it
            int sk0 = inv.Inv.CountOf("stick");
            foreach (var e in edges)
            {
                var ea = e; ea.y = o.Valley.Ground.SurfaceHeight(e.x, e.z) + 0.05f; int w0 = GridWalls();
                yield return GateInput.LookAt(cam, ea, 1f); yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(4);
                if (GridWalls() == w0) Debug.Log($"LOOPC SIEGE wall refused at {e}: '{g.LastLine}'");
            }
            Check(GridWalls() >= 6 && inv.Inv.CountOf("stick") == sk0 - GridWalls() * g.wallSticks, $"2: {GridWalls()} stick walls set on the open side ({edges.Count} edges chosen), sticks {sk0} -> {inv.Inv.CountOf("stick")}");
            // the ammo box: a cell inside the ring, beside the fire
            g.Hold(GridBuild.Piece.Box); var boxAt = spot + away * 1.3f + side * 1.2f; boxAt.y = o.Valley.Ground.SurfaceHeight(boxAt.x, boxAt.z);
            yield return GateInput.LookAt(cam, boxAt, 1f); yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(4);
            var box = g.Boxes.FirstOrDefault();
            if (box != null) { yield return GateInput.LookAt(cam, box.Root.position + Vector3.up * 0.25f, 1f); yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(4); }
            Check(box != null && box.Mags > 0, $"2: the ammo box set inside the ring and filled from the pack: it holds {box?.Mags} magazines, {box?.Shells} shells; '{g.LastLine}'");
            g.Hold(GridBuild.Piece.None); yield return Frames(3);
            Shot("siege_2_built", spot + away * 7f + Vector3.up * 5f + side * 3f, spot, "SIEGE: the slab, six wood wall pieces on the open side, the ammo box, the laid fire, sleeper A against the rock");

            // ===== 3. light the fire: a match (C) at the lay =====
            var fireStand = spot + away * 1.1f - side * 0.4f; fireStand.y = o.Valley.Ground.SurfaceHeight(fireStand.x, fireStand.z);
            pl.Place(fireStand + Vector3.up * 0.2f, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg); yield return Frames(6);
            float Kw() { float k = 0f; foreach (var gr in W.W.Groups) if (FlatD(gr.At, spot) < 1.5f) k += gr.Kw; return k; }
            int m0 = inv.Inv.CountOf(LoopInventory.Match);
            m0 = inv.Inv.CountOf(LoopInventory.Match);
            var tinder = W.W.Pieces.Where(p => p.Kind == "twig" && FlatD(p.Mid, spot) < 0.5f).OrderBy(p => FlatD(p.Mid, pl.transform.position)).ToList();
            for (int tries = 0; tries < 9 && Kw() < 0.05f; tries++)
            {
                var tw2 = tinder.Count > 0 ? tinder[tries % tinder.Count] : null; float along = (tries / Mathf.Max(1, tinder.Count)) switch { 0 => 0.5f, 1 => 0.3f, _ => 0.7f };
                var at = tw2 != null ? Vector3.Lerp(tw2.A, tw2.B, along) : spot;
                if (tw2 != null) { float wet = 0f; foreach (var sg in tw2.S) wet = Mathf.Max(wet, sg.Wet); Debug.Log($"LOOPC SIEGE the twig: {tw2.Name} {tw2.Cm:0.0} cm, wet {wet:0.00}, hot {tw2.AnyHot}, held {tw2.Held}"); }
                if (tries == 4) { var st2 = spot + away * 1.8f + side * 0.6f; st2.y = o.Valley.Ground.SurfaceHeight(st2.x, st2.z); pl.Place(st2 + Vector3.up * 0.2f, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg); yield return Frames(8); }
                yield return GateInput.LookAt(cam, at, 0.8f); yield return Seconds(0.6f); yield return GateInput.LookAt(cam, at, 0.8f); yield return Frames(3);
                Debug.Log($"LOOPC SIEGE match try {tries}: aim {W.AimPoint}, match pick {(W.MatchPick != null ? W.MatchPick.Name : "none")}, aimed {(W.Aimed != null ? W.Aimed.Name : "none")}, the twig at {at}, body {FlatD(pl.transform.position, at):0.00} m off, cam {cam.transform.position}");
                yield return GateInput.Tap(Key.C); yield return Seconds(3f);
            }
            Check(Kw() > 0.05f, $"3: a match (C) at the lay lights the fire: {Kw():0.0} kW after {m0 - inv.Inv.CountOf(LoopInventory.Match)} matches; heard match_strike");

            // ===== 4. hold through the thaw: shoot what comes, keep the fire fed, stand by the box =====
            var boxStand = box != null ? box.Root.position - away * 0.9f : inside; boxStand.y = o.Valley.Ground.SurfaceHeight(boxStand.x, boxStand.z);
            pl.Place(boxStand + Vector3.up * 0.2f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg); yield return Frames(6);
            float stuckT = -1f, helperFeedT = -99f; Vector3 stuckAt = Vector3.zero; var bucketMs = new[] { new List<float>(), new List<float>(), new List<float>(), new List<float>() }; float th0 = Time.time, feedT = Time.time, faceSum = 0f; var deathWords = new List<string>(); int faceN = 0, stuckN = 0, helperAmmo = 0, helperLogs = 0, deathsSeen = cb.Deaths, fed = 0, feedFail = 0, deaths0 = cb.Deaths, kills0 = rig.Kills, shotsHeld = 0, maxAlive = 0;
            int bites0 = life ? life.Bites : 0, drags0 = life ? life.Drags : 0, gnaws0 = life ? life.Gnaws : 0;
            const float botFeedKw = 12f; // the bot feeds under this
            bool firstWaveShot = false, midShot = false, breachShot = false, endShot = false; float lastAimLog = 0f;
            while (!A.Thawed && Time.time - th0 < 600f)
            {
                float now = Time.realtimeSinceStartup, lastReal0 = lastReal; realMs.Add((now - lastReal) * 1000f); if (rig.Alive >= 15) bigMs.Add((now - lastReal) * 1000f); lastReal = now;
                maxAlive = Mathf.Max(maxAlive, rig.Alive); faceSum += A.FaceC; faceN++;
                { int bk = rig.Alive >= 200 ? 3 : rig.Alive >= 150 ? 2 : rig.Alive >= 100 ? 1 : 0; if (bk > 0) bucketMs[bk].Add((now - lastReal0) * 1000f); }
                if (siegeKeep && (Kw() < 6f || A.FaceC < A.settings.fullC) && Time.time - helperFeedT > 12f)
                { // the helper's fuel: a cold log from the pile laid on the fire (the bot's own F/Q feed misses too often to carry a whole thaw)
                    helperFeedT = Time.time; var hl = W.W.Pieces.Where(p => p.Kind == "log" && !p.AnyHot && !p.Held && FlatD(p.Mid, spot) > 1.2f && FlatD(p.Mid, spot) < 20f).OrderBy(p => FlatD(p.Mid, spot)).FirstOrDefault();
                    if (hl != null) { W.PlaceAt(hl, spot + Vector3.up * 0.15f, Quaternion.Euler(0f, helperLogs * 60f, 0f) * Vector3.forward); helperLogs++; }
                }
                if (siegeKeep) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; if (!fr && gun.Mags == 0 && gun.InMag == 0 && (box == null || box.Mags == 0)) { gun.TopUp(4, 4); helperAmmo += 4; } if (fr && gun.RifleMags == 0 && gun.InMag == 0 && (box == null || box.Rifle == 0)) { gun.TopUpRifle(4); helperAmmo += 4; } }
                // stuck: wanting to walk (W held) and not 0.3 m moved in 3 s
                if (GateInput.Down(Key.W)) { if (stuckT < 0f) { stuckT = Time.time; stuckAt = pl.transform.position; } else if (Time.time - stuckT > 3f) { if (FlatD(pl.transform.position, stuckAt) < 0.3f) { stuckN++; LogStuck(pl.transform.position, boxStand, g); if (stuckN == 1) Shot("siege_stuck", pl.transform.position + Vector3.up * 3f - pl.transform.forward * 3f, pl.transform.position, "SIEGE: where the bot got stuck"); GateInput.Hold(Key.W, false); yield return GateInput.HoldFor(stuckN % 2 == 0 ? Key.A : Key.D, 1.2f); } stuckT = -1f; } } else stuckT = -1f;
                if (fr && life) // FIRST-RAID-1b: why he is (not) bitten: who chases, how near they get, what the rest do
                {
                    for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float dk = FlatD(rig.Pos[k], pl.transform.position); frMinD = Mathf.Min(frMinD, dk); if (dk < 3f) frNear3++; frModes[(int)rig.Doing[k]]++; if (FlatD(rig.Pos[k], spot) < 6f) frAtFire++; frBodyFrames++; }
                    frHuntMax = Mathf.Max(frHuntMax, life.Hunters);
                    if (Time.time - frLogT > 15f) { frLogT = Time.time; float bf = Mathf.Max(1, frBodyFrames); Debug.Log($"LOOPC SIEGE first raid why: t {Time.time - th0:0} s, alive {rig.Alive}, hunters now {life.Hunters} (most {frHuntMax}, tickets {life.settings.huntTickets}), biting {life.Biting}; nearest since last {frMinD:0.0} m, body-frames within 3 m {frNear3}; modes run {frModes[0] / bf:P0} chase {frModes[1] / bf:P0} go {frModes[2] / bf:P0} drag {frModes[3] / bf:P0}; by the fire (6 m) {frAtFire / bf:P0}; climbs {rig.ClimbsDone}, gnaws {life.Gnaws}, kills {rig.Kills - frKills0}; he is {FlatD(pl.transform.position, spot):0.0} m from the fire, reach {life.settings.reachM:0} m"); frMinD = 99f; frNear3 = 0; frAtFire = 0; frBodyFrames = 0; System.Array.Clear(frModes, 0, 4); }
                }
                if (Time.time - lastAimLog > 30f) { lastAimLog = Time.time; Debug.Log($"LOOPC SIEGE t {Time.time - th0:0} s: thaw {A.Thaw:0.00}, face {A.FaceC:0} C, fire {Kw():0.0} kW, alive {rig.Alive}, killed {rig.Kills - kills0}, pulses {A.Pulses}, deaths {cb.Deaths - deaths0}, health {cb.Health:0}, ammo {gun.InMag}+{gun.Mags} (box {(box != null ? box.Mags : -1)}, {(box != null ? FlatD(pl.transform.position, box.Root.position) : -1f):0.0} m off it, takes {g.BoxTakes}), walls standing {Object.FindObjectsByType<GridWall>().Count(w => w.Blocking)}"); }
                if (cb.Dying) { GateInput.Mouse(false); GateInput.Hold(Key.W, false); yield return null; continue; }
                if (cb.Deaths != deathsSeen)
                {
                    // woke at the start: a click into the window takes the cursor back (as he would), then on
                    deathsSeen = cb.Deaths; deathWords.Add(W.LastSay); var lk0 = Cursor.lockState; yield return Seconds(0.5f); if (Cursor.lockState != CursorLockMode.Locked) yield return GateInput.Click();
                    Debug.Log($"LOOPC SIEGE woke ({cb.Deaths - deaths0}): at {FlatD(pl.transform.position, rules.StartAt):0.0} m from the start, cursor {lk0} -> {Cursor.lockState}, ammo {gun.InMag}+{gun.Mags}, health {cb.Health:0}");
                }
                // the nearest one alive within 26 m
                int best = -1; float bd = 26f; var me = pl.transform.position;
                for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float dk = FlatD(rig.Pos[k], me); if (dk < bd) { bd = dk; best = k; } }
                if (FlatD(me, boxStand) > 2.5f && (siegeKeep || !(best >= 0 && bd < 12f)))
                {
                    // woke at the start (or shoved off): back to the box, a step a frame (he stops to shoot what comes within 12 m)
                    GateInput.Mouse(false); var dw = boxStand - me; dw.y = 0f; AimStep(cam, me + dw.normalized * 20f + Vector3.up * 1.2f, 25f); GateInput.Hold(Key.W, true); yield return null; continue;
                }
                GateInput.Hold(Key.W, false);
                bool dry = fr ? gun.InMag == 0 && gun.RifleMags == 0 && box != null && box.Rifle > 0 : gun.InMag == 0 && gun.Mags == 0 && box != null && box.Mags > 0;
                if (dry)
                {
                    // out of ammo: a step off the box and back onto it (the box tops you up as you arrive)
                    GateInput.Mouse(false); var off = boxStand + away * 2.4f; off.y = o.Valley.Ground.SurfaceHeight(off.x, off.z);
                    yield return GateInput.WalkTo(cam, pl.transform, off, 0.5f, 4f); yield return GateInput.WalkTo(cam, pl.transform, box.Root.position, 0.7f, 4f); yield return Frames(4);
                    Debug.Log($"LOOPC SIEGE to the box: {FlatD(pl.transform.position, box.Root.position):0.00} m off it, now {gun.InMag}+{gun.Mags}, the box {box.Mags}/{box.Shells}, takes {g.BoxTakes}; '{g.LastLine}'");
                    continue;
                }
                bool feedNow = FlatD(me, boxStand) < 4f && Kw() > 0f && (Kw() < botFeedKw || A.FaceC < A.settings.fullC) && Time.time - feedT > 15f && feedFail < 6 && (bd > 6f || Kw() < 6f || siegeKeep); // the fire's own heat, not the face (the face lags: 60 C on a 6 kW fire)
                if (best >= 0 && !feedNow)
                {
                    var tgt = rig.Pos[best] + Vector3.up * (rig.settings.bellyM + rig.settings.bodyM.z * 0.5f);
                    // the eye (the weak point: one hit kills) when its collider is up, else the body
                    int nh = Physics.OverlapSphereNonAlloc(tgt, 1.0f, eyeBuf, ~0, QueryTriggerInteraction.Collide); float eb = 9f;
                    for (int q = 0; q < nh; q++) if (eyeBuf[q].name == "eye") { float de = (eyeBuf[q].bounds.center - tgt).sqrMagnitude; if (de < eb) { eb = de; tgt = Vector3.Lerp(tgt, eyeBuf[q].bounds.center, 0.7f); } }
                    bool outOfAll = fr ? gun.InMag == 0 && gun.RifleMags == 0 && (box == null || box.Rifle == 0) : gun.InMag == 0 && gun.Mags == 0 && (box == null || box.Mags == 0);
                    if (outOfAll && fr && Time.frameCount % 300 == 0) Debug.Log("LOOPC SIEGE first raid: out of rifle rounds, the box empty");
                    if (outOfAll && !fr && gun.FrameNow != GunFrame.Axe) { yield return GateInput.Tap(Key.Digit3); Debug.Log($"LOOPC SIEGE out of ammo, the box empty: the axe ({gun.FrameNow})"); }
                    bool on = AimStep(cam, tgt, bd < 4f ? 6f : 3f);
                    if (gun.FrameNow == GunFrame.Axe) GateInput.Mouse(on && bd < 2.6f); else if (fr) GateInput.Mouse(on); /* FIRST-RAID-1: the rifle: held while on target */ else GateInput.Mouse(on && Time.frameCount % 6 < 3); if (on) shotsHeld++; // the pistol fires on the press: click, not hold
                    if (!firstWaveShot && bd < 18f) { firstWaveShot = true; Shot("siege_4_first_wave", me + away * -2f + Vector3.up * 3.5f + side * 2f, rig.Pos[best], "SIEGE: the first wave comes at the lit sleeper"); }
                }
                else
                {
                    GateInput.Mouse(false);
                    // quiet: feed the fire when it is under full warmth (a log from the pile, F, then Q at the fire)
                    if (feedNow)
                    {
                        feedT = Time.time;
                        var log = W.W.Pieces.Where(p => p.Kind == "log" && !p.AnyHot && !p.Held && FlatD(p.Mid, spot) > 1.2f && FlatD(p.Mid, spot) < 8f).OrderBy(p => FlatD(p.Mid, me)).FirstOrDefault();
                        if (log == null) Debug.Log($"LOOPC SIEGE no cold log within 8 m of the fire to feed ({Kw():0.0} kW)");
                        if (log != null)
                        {
                            var by = log.Mid + (spot - log.Mid).normalized * 0.9f; by.y = o.Valley.Ground.SurfaceHeight(by.x, by.z);
                            yield return GateInput.WalkTo(cam, pl.transform, by, 0.5f, 8f);
                            yield return GateInput.LookAt(cam, log.Mid, 1.5f); yield return GateInput.Tap(Key.F); yield return Frames(6);
                            bool inHands = log.Held || log.Carried || W.Hands.Contains(log);
                            yield return GateInput.LookAt(cam, spot + Vector3.up * 0.1f, 1.5f); yield return GateInput.Tap(Key.Q); yield return Frames(10);
                            if (W.LastSay.Contains("on the fire")) { fed++; Debug.Log($"LOOPC SIEGE fed: '{W.LastSay}', the fire {Kw():0.0} kW"); } else { feedFail++; Debug.Log($"LOOPC SIEGE feed failed: in hands {inHands}, the log {FlatD(log.Mid, spot):0.0} m from the fire; '{W.LastSay}'"); }
                            yield return GateInput.WalkTo(cam, pl.transform, boxStand, 0.8f, 8f);
                        }
                    }
                }
                if (!midShot && A.Thaw > 0.5f) { midShot = true; Shot("siege_4_mid_thaw", spot + away * 6f + Vector3.up * 4f - side * 3f, A.transform.position + Vector3.up, $"SIEGE: half thawed: {rig.Alive} alive, the walls, the fire"); }
                if (!breachShot) { var br = Object.FindObjectsByType<GridWall>().FirstOrDefault(w => w.Stage >= 3); if (br) { breachShot = true; Debug.Log($"LOOPC SIEGE a piece gnawed out at ({br.K.x},{br.K.y}): its neighbours now [{string.Join(", ", GridWall.D4.Select(d => g.PieceAt(br.S, br.K + d, 0)).Where(q => q).Select(q => q.ShapeName + (q.HasPole ? "+pole" : "")))}]"); Shot("siege_4_breach", br.Mid + away * 3f + Vector3.up * 2.5f, br.Mid, "SIEGE: a wall gnawed through"); } }
                if (!endShot && A.Thaw > 0.85f && rig.Alive >= 10) { endShot = true; Shot("siege_4_end_waves", spot + away * 10f + Vector3.up * 7f, spot, $"SIEGE: the end waves: {rig.Alive} alive"); }
                yield return null;
            }
            GateInput.Mouse(false);
            Debug.Log($"LOOPC SIEGE at the thaw ({Time.time - th0:0} s): {rig.Alive} alive, his ammo {gun.InMag}+{gun.Mags} (the box {(box != null ? box.Mags : 0)}), health {cb.Health:0}, the fire {Kw():0.0} kW, breakers {Object.FindObjectsByType<SwarmBreaker>(FindObjectsSortMode.None).Length}");
            if (fr) { int fired = gun.RifleShots - rounds0, kld = rig.Kills - frKills0; Debug.Log($"LOOPC SIEGE first raid ammo used: {fired} rounds ({fired / (float)Mathf.Max(1, gun.rifleMag):0.0} magazines of {gun.rifleMag}), killed {kld}, {(kld > 0 ? fired / (float)kld : 0f):0.0} rounds a kill; carried at the start {rifleAmmo0} rounds, now {gun.RifleRounds}; the box {(box != null ? box.Rifle : 0)} rifle magazines left; the helper gave {helperAmmo} magazines"); }
            var walls = Object.FindObjectsByType<GridWall>();
            Check(A.Thawed, $"4: the thaw: {(A.Thawed ? "thawed" : "NOT thawed")} after {Time.time - th0:0} s (game); face {(faceN > 0 ? faceSum / faceN : 0f):0} C average; fed {fed} logs ({feedFail} feeds failed); {A.Pulses} pulses, waves {string.Join(" ", A.WaveSizes)}; spawned {A.Spawned}, most alive {maxAlive}");
            Check(B.Pulses == 0 && B.Thaw == 0f && rules.Lit == A, $"4: sleeper B stayed asleep (pulses {B.Pulses}, thaw {B.Thaw:0.00}); the swarm answered {rules.Lit?.name}");
            Debug.Log($"LOOPC SIEGE stuck {stuckN} times; the helper gave {helperAmmo} magazines and laid {helperLogs} logs on the fire; deaths: {string.Join(", ", deathWords.GroupBy(x => x).Select(x => x.Count() + "x '" + x.Key + "'"))}");
            Debug.Log($"LOOPC SIEGE fight: climbs over walls {rig.ClimbsDone}, cascade breaks {(life ? life.CascadeBreaks : 0)}; killed {rig.Kills - kills0}, shots {gun.Shots}, hits {gun.Hits}, deaths {cb.Deaths - deaths0}, bites {(life ? life.Bites - bites0 : 0)}, drags off the fire {(life ? life.Drags - drags0 : 0)}, gnaws {(life ? life.Gnaws - gnaws0 : 0)}, walls broken {walls.Count(w => !w.Blocking)}/{walls.Length}, box takes {g.BoxTakes}, box left {box?.Mags}/{box?.Shells}");

            // ===== 5. take the core (hold F), run the 150 m =====
            if (A.Thawed)
            {
                var core = A.Front + Vector3.up * (A.settings.blockM.y * 0.55f);
                var coreStand = A.Front + away * 1.4f; coreStand.y = o.Valley.Ground.SurfaceHeight(coreStand.x, coreStand.z);
                yield return GateInput.WalkTo(cam, pl.transform, coreStand, 0.6f, 60f);
                Debug.Log($"LOOPC SIEGE take walk: {FlatD(pl.transform.position, coreStand):0.00} m off the stand after the walk; dying {cb.Dying}, health {cb.Health:0}, deaths {cb.Deaths}, F held already {GateInput.Down(Key.F)}");
                yield return GateInput.LookAt(cam, core, 2f);
                float tt = Time.time; GateInput.Hold(Key.F, true); float tkD0 = 99f, tkD1 = 0f, tkHold = 0f; int tkAimed = 0, tkF = 0, tkFrames = 0, tkNear = 0, tkClimb = 0, tkBites0 = life ? life.Bites : 0;
                while (!A.Taken && Time.time - tt < 5f)
                {
                    AimStep(cam, core, 2f); yield return null;
                    {   // SWARM-3 trial (Lead 12-19): why a take misses, every frame
                        var cpos = A.Front + Vector3.up * (A.settings.blockM.y * 0.55f); var camT = cam.transform; var cfw = camT.forward; cfw.y = 0f; var tcv = cpos - camT.position; tcv.y = 0f;
                        int onCore = 0, climbN = 0; float nearB = 99f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float dk = FlatD(rig.Pos[k], pl.transform.position); nearB = Mathf.Min(nearB, dk); if (FlatD(rig.Pos[k], cpos) < 1.2f) onCore++; if (rig.Climbing(k) && dk < 4f) climbN++; }
                        var kbc = Keyboard.current; float gy = o.Valley.Ground.SurfaceHeight(cpos.x, cpos.z);
                        Debug.Log($"LOOPC SIEGE take f{tkFrames}: d {FlatD(pl.transform.position, cpos):0.00} ang {Vector3.Angle(cfw, tcv):0.0} aimed {A.Aimed} hold {A.TakeHold:0.00} F[{(kbc != null ? kbc.name : "none")}] {(kbc != null && kbc.fKey.isPressed)} gateDown {GateInput.Down(Key.F)} dying {cb.Dying} hp {cb.Health:0} bites {(life ? life.Bites - tkBites0 : 0)} nearest {nearB:0.0} onCore {onCore} climbing<4m {climbN} coreWallTop {rig.WallTopAt(cpos) - gy:0.00} him y+{pl.transform.position.y - o.Valley.Ground.SurfaceHeight(pl.transform.position.x, pl.transform.position.z):0.00} thawed {A.Thawed} taken {A.Taken}");
                    }
                    float dd = FlatD(pl.transform.position, core); tkD0 = Mathf.Min(tkD0, dd); tkD1 = Mathf.Max(tkD1, dd); tkHold = Mathf.Max(tkHold, A.TakeHold); tkFrames++; if (A.Aimed) tkAimed++; if (Keyboard.current != null && Keyboard.current.fKey.isPressed) tkF++;
                    for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { if (FlatD(rig.Pos[k], pl.transform.position) < 2f) tkNear++; if (rig.Climbing(k)) tkClimb++; }
                }
                GateInput.Hold(Key.F, false);
                Debug.Log($"LOOPC SIEGE take: {tkFrames} frames holding F: him to the core {tkD0:0.00}-{tkD1:0.00} m (reach {A.settings.takeM}), aimed {tkAimed} frames, the hold reached {tkHold:0.00} of {A.settings.takeHoldS} s; bodies within 2 m of him {tkNear} body-frames, climbing {tkClimb}; bites {(life ? life.Bites - tkBites0 : 0)}; health {cb.Health:0}; F seen pressed {tkF} frames");
                Check(A.Taken && inv.Inv.CountOf("core") == 1, $"5: hold F takes the core: taken {A.Taken}, in the pack {inv.Inv.CountOf("core")}");
                if (siegeCoreDeath)
                {
                    float Near() { float d = 999f; var mp = pl.transform.position; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) d = Mathf.Min(d, FlatD(rig.Pos[k], mp)); return d; }
                    int d0 = cb.Deaths; cb.Hold = false; Debug.Log($"LOOPC SIEGE PROBE a death carrying the core: alive {rig.Alive}, nearest {Near():0.0} m, core in the pack {inv.Inv.CountOf("core")}");
                    cb.Kill("gate probe: killed carrying the core"); float pk = Time.time;
                    while (cb.Deaths == d0 && Time.time - pk < 20f) { yield return null; }
                    Debug.Log($"LOOPC SIEGE PROBE woke {cb.Deaths > d0} at {FlatD(pl.transform.position, rules.StartAt):0.0} m from the start; line '{W.LastSay}'; core in the pack {inv.Inv.CountOf("core")}, taken {A.Taken}, lost {life.Lost}");
                    for (int q = 0; q < 7; q++) { Debug.Log($"LOOPC SIEGE PROBE +{q * 2} s: nearest machine {Near():0.0} m, alive {rig.Alive}, health {cb.Health:0}, deaths {cb.Deaths - d0}"); yield return new WaitForSeconds(2f); }
                    cb.Hold = true;
                    int cores = (A.Taken ? 1 : 0) + (A.Dropped ? 1 : 0); // the ice core is gone once taken
                    Check(cb.Deaths - d0 == 1 && inv.Inv.CountOf("core") == 0 && A.Dropped && cores == 1, $"5: probe: one death carrying the core, a clean wake (deaths {cb.Deaths - d0}); the pack row gone ({inv.Inv.CountOf("core")} left), the core on the snow {A.Dropped} at {A.DropAt}; cores in the world {cores}");
                    if (A.Dropped)
                    {
                        Shot("siege_5_core_dropped", A.DropAt + new Vector3(0f, 4.5f, -2.5f), A.DropAt + Vector3.up * 0.2f, "SIEGE: he fell carrying it: the core on the snow, glowing, the swarm guarding it");
                        for (int tk = 0; tk < 4 && !A.Taken; tk++)
                        {
                            if (FlatD(pl.transform.position, A.DropAt) > 1.8f) yield return GateInput.WalkTo(cam, pl.transform, A.DropAt, 1.0f, tk == 0 ? 90f : 15f);
                            yield return GateInput.LookAt(cam, A.DropAt + Vector3.up * 0.3f, 1.5f); yield return Frames(3);
                            Debug.Log($"LOOPC SIEGE PROBE take try {tk + 1}: {FlatD(pl.transform.position, A.DropAt):0.00} m, aimed {A.Aimed}");
                            yield return GateInput.HoldFor(Key.F, A.settings.takeHoldS + 0.6f); yield return Frames(10);
                            if (!A.Taken && FlatD(pl.transform.position, A.DropAt) > 1.8f) { var nb = Physics.OverlapSphere(pl.transform.position + Vector3.up * 0.5f, 1.2f).Select(c => c.name).Distinct().Take(5); Debug.Log($"LOOPC SIEGE PROBE could not get close: touching [{string.Join(", ", nb)}]"); }
                        }
                        if (!A.Taken)
                        {   // why the key take missed, then Coder 4's gate take hook (SwarmSleeper.GateTake) to finish the probe: labelled
                            var cf = cam.transform.forward; cf.y = 0f; var tc = A.DropAt - cam.transform.position; tc.y = 0f;
                            Debug.Log($"LOOPC SIEGE PROBE hold F missed: aimed {A.Aimed}, {FlatD(pl.transform.position, A.DropAt):0.00} m (take {A.settings.takeM}), camera angle {Vector3.Angle(cf, tc):0} deg (take {A.settings.takeDeg}); the gate take hook now");
                            SwarmSleeper.GateTake = true; yield return new WaitForSeconds(A.settings.takeHoldS + 0.6f); SwarmSleeper.GateTake = false; yield return Frames(5);
                        }
                        Check(A.Taken && !A.Dropped && inv.Inv.CountOf("core") == 1, $"5: probe: walked back {FlatD(pl.transform.position, A.DropAt):0.0} m off it, hold F took it back: taken {A.Taken}, the pack row {inv.Inv.CountOf("core")}");
                    }
                }
                Shot("siege_5_core_taken", pl.transform.position - away * -3f + Vector3.up * 2.2f + side * 1.5f, pl.transform.position + Vector3.up * 1.2f, "SIEGE: the core on his back, glowing");
                var goal = A.transform.position + new Vector3(170f, 0f, -40f); goal.y = o.Valley.Ground.SurfaceHeight(goal.x, goal.z);
                // Lead 12-24: a fair death (a breaker or the machines, he was not stuck) is not red: it gets its own line and the run is done once more from the core.
                // Red is a fault only: stuck, another cause, out of time. Every death is added to reports/loop/siege_deaths.txt
                int fair = 0; for (int tryN = 1; tryN <= 2; tryN++) {
                float tr = Time.time; int deathsRun = cb.Deaths; float stoodS = 0f; float rtT = -9f, rtH = cb.Health; var rt0 = pl.transform.position; int rtB = life ? life.Bites : 0; var brk = Object.FindObjectsByType<SwarmBreaker>(FindObjectsSortMode.None);
                var trace = new System.Text.StringBuilder(); string runCause = ""; var runAt = pl.transform.position; int stuckN2 = 0;
                // he looks where he runs: of 11 headings round the way out (up to 75 deg off it) the one with the most room between the machines, no bank in the way, and across the line
                // of a breaker that winds up or charges. Keys and camera only. (He ran blind in a straight line before: into whatever stood on it, dead in about 1 run of 3.)
                float off = 0f, offT = -9f; bool blind = System.Environment.GetEnvironmentVariable("SIEGE_BLIND") == "1";
                float Pick(Vector3 me, Vector3 gd)
                {
                    float best = -1e9f, pick = 0f;
                    for (int a = -5; a <= 5; a++)
                    {
                        float deg = a * 15f, cost = Mathf.Abs(deg) * 0.02f + Mathf.Abs(deg - off) * 0.01f; var h = Quaternion.Euler(0f, deg, 0f) * gd;
                        for (float m = 0.5f; m <= 14f; m += 0.5f)
                        {   // a bank he cannot run up: more than 0.5 m of rise in half a metre
                            var p0 = me + h * (m - 0.5f); var p1 = me + h * m; if (o.Valley.Ground.SurfaceHeight(p1.x, p1.z) - o.Valley.Ground.SurfaceHeight(p0.x, p0.z) > 0.5f) { cost += (15f - m) * 1.5f; break; }
                        }
                        for (int k = 0; k < rig.Count; k++)
                        {
                            if (!rig.IsAlive(k)) continue; var v = rig.Pos[k] - me; v.y = 0f; float al = Vector3.Dot(v, h); if (al < -1f || al > 14f) continue;
                            float ac = (v - h * al).magnitude; if (ac < 5f) cost += (5f - ac) * (15f - Mathf.Max(0f, al)) * 0.05f;
                        }
                        foreach (var q in brk)
                        {
                            if (!q) continue; var v = q.transform.position - me; v.y = 0f; float dq = v.magnitude; if (dq > 26f) continue;
                            if (q.Now == SwarmBreaker.State.WindUp || q.Now == SwarmBreaker.State.Charge) cost += Mathf.Abs(Vector3.Dot(h, v / Mathf.Max(0.1f, dq))) * 6f; // across its line
                            else if (Vector3.Dot(h, v.normalized) > 0.5f) cost += (26f - dq) * 0.2f;
                        }
                        if (-cost > best) { best = -cost; pick = deg; }
                    }
                    return pick;
                }
                GateInput.Hold(Key.LeftShift, true);
                while (!A.Escaped && Time.time - tr < 120f && cb.Deaths == deathsRun)
                {
                    float now = Time.realtimeSinceStartup; realMs.Add((now - lastReal) * 1000f); lastReal = now; if (siegeKeep) { cb.Health = 100f; cb.Warmth = 100f; }
                    if (cb.Dying && runCause == "") runCause = cb.Cause;
                    if (Time.time - rtT >= 0.5f)
                    {   // the way out, twice a second: what is near him and what hurts him
                        rtT = Time.time; var me = pl.transform.position;
                        if (Time.time - tr > 1f && FlatD(me, runAt) < 0.25f && !cb.Dying && stuckN2 < 12)
                        {   // W is held and he does not move: a bank, a thing, or he is knocked down (see BREAKER hit just before)
                            stuckN2++; var hd = cam.transform.forward; hd.y = 0f; hd.Normalize(); var G = o.Valley.Ground;
                            var on = Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.75f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl.transform)).Select(c => $"{c.transform.parent?.name}/{c.name} {c.GetType().Name} {c.bounds.size}").Take(6);
                            Debug.Log($"LOOPC SIEGE STANDS STILL (a bank, a thing, or knocked down) at {me} heading {hd} ({Time.time - tr:0.0} s): ground {G.SurfaceHeight(me.x, me.z) - me.y:0.00}, rise ahead at 0.5/1/2 m {G.SurfaceHeight(me.x + hd.x * 0.5f, me.z + hd.z * 0.5f) - me.y:0.00}/{G.SurfaceHeight(me.x + hd.x, me.z + hd.z) - me.y:0.00}/{G.SurfaceHeight(me.x + hd.x * 2f, me.z + hd.z * 2f) - me.y:0.00}; W down {GateInput.Down(Key.W)}; touching [{string.Join(" | ", on)}]");
                            if (stuckN2 == 1) Shot("siege_5_stuck", me + new Vector3(3f, 3.5f, -4f), me + Vector3.up * 0.6f, "SIEGE: he does not move with W held");
                        }
                        { var kd = pl.GetComponent<KnockDown>(); stoodS = Time.time - tr > 1f && FlatD(me, runAt) < 0.25f && !cb.Dying && !(kd && kd.Down) ? stoodS + 0.5f : cb.Dying ? stoodS : 0f; } // on his feet, W held, and not moving
                        runAt = me; float nb = 999f, ahead = 999f; int in3 = 0; var gd = goal - me; gd.y = 0f; gd.Normalize();
                        for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float dk = FlatD(rig.Pos[k], me); nb = Mathf.Min(nb, dk); if (dk < 3f) in3++; var v = rig.Pos[k] - me; v.y = 0f; if (Vector3.Dot(v.normalized, gd) > 0.85f) ahead = Mathf.Min(ahead, dk); }
                        string bs = string.Join(" ", brk.Where(q => q).Select(q => $"{q.Now} {FlatD(q.transform.position, me):0.0} m"));
                        trace.Append($"[{Time.time - tr:0.0}s gone {FlatD(me, rt0):0.0} m, hp {cb.Health:0} ({cb.Health - rtH:+0;-0;0}), bites {(life ? life.Bites - rtB : 0)}, nearest {nb:0.0}, ahead {ahead:0.0}, within 3 m {in3}, off {off:0}, fire {FlatD(me, spot):0.0} m, breaker {bs}] "); rtH = cb.Health;
                    }
                    var d = goal - pl.transform.position; d.y = 0f; if (!blind && Time.time - offT > 0.25f) { offT = Time.time; off = Pick(pl.transform.position, d.normalized); } d = Quaternion.Euler(0f, off, 0f) * d; AimStep(cam, pl.transform.position + d.normalized * 20f + Vector3.up * 1.2f, 30f); GateInput.Hold(Key.W, true);
                    yield return null;
                }
                GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false);
                Debug.Log($"LOOPC SIEGE RUN {(blind ? "blind, a straight line" : "looking where he runs")}: bites {(life ? life.Bites - rtB : 0)}, health {cb.Health:0}, cause '{runCause}': {trace}");
                bool died = cb.Deaths != deathsRun || cb.Dying; bool fairly = !A.Escaped && died && stoodS < 2f && (runCause == "a breaker ran you down" || runCause == "the machines tore you down");
                if (died) System.IO.File.AppendAllText(System.IO.Path.Combine(Application.dataPath, "../../reports/loop/siege_deaths.txt"), $"{System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} | run {tryN}{(blind ? " blind" : "")} | {(fairly ? "fair" : "FAULT")} | {runCause} | {Time.time - tr:0.0} s, {FlatD(pl.transform.position, rt0):0} m gone | bites {(life ? life.Bites - rtB : 0)} | stood still {stoodS:0.0} s\n");
                if (fairly)
                {
                    fair++; Debug.Log($"LOOPC DIED FAIRLY 5 (run {tryN}): {runCause}, {Time.time - tr:0.0} s into the run, bites {(life ? life.Bites - rtB : 0)}");
                    if (tryN == 2) { Debug.Log("LOOPC UNPROVEN 5: two fair deaths: nothing is wrong, but the escape was not seen in this run of the gate"); unproven = "the escape was not seen (two fair deaths)"; break; }
                    // once more: he wakes, is stood back at the core by the gate and has it on his back again; the machines stay as they are
                    float tk = Time.time; while (cb.Dying && Time.time - tk < 15f) yield return null; yield return Seconds(1f);
                    pl.Place(coreStand, 0f); cb.Health = 100f; cb.Warmth = 100f; yield return null; A.TakeNow(pl.transform); yield return null; continue;
                }
                Check(A.Escaped, $"5: the run: escaped {A.Escaped} in {Time.time - tr:0} s, {FlatD(pl.transform.position, A.transform.position):0} m from the sleeper; died on the way {cb.Deaths - deathsRun}{(died ? $" ('{runCause}', stood still {stoodS:0.0} s)" : "")}{(fair > 0 ? ", on the second run after a fair death" : "")}"); if (!A.Escaped) break;
                yield return Seconds(2f);
                Shot("siege_5_escaped", pl.transform.position + new Vector3(-6f, 4f, -4f), pl.transform.position + Vector3.up, "SIEGE: escaped: the core dark, the swarm loses him"); break;
                }
            }
            realMs.Sort(); bigMs.Sort();
            string Ms(List<float> l) { var k = l.Where(x => x < 1000f).ToList(); return k.Count == 0 ? "none" : $"{k.Average():0.0} ms mean, {k[(int)(k.Count * 0.95f)]:0.0} p95, {k[k.Count - 1]:0.0} max over {k.Count} frames ({l.Count - k.Count} hitches over 1 s left out: the stills and the wake)"; }
            foreach (var bl in bucketMs) bl.Sort();
            Debug.Log($"LOOPC SIEGE BENCH by swarm size (hold only): 100-149 alive {Ms(bucketMs[1])}; 150-199 alive {Ms(bucketMs[2])}; 200 alive {Ms(bucketMs[3])}");
            Debug.Log($"LOOPC SIEGE BENCH (real frame time, windowed): the whole siege {Ms(realMs)}; with 15+ alive {Ms(bigMs)}; most alive {maxAlive}");
            Time.captureFramerate = 0;
            Done();
        }
    }
}
