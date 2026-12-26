using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-PLAY-1: Survival_BuildPlay = Survival_Loop's rig list (LoopSceneTools.Make: move, snow, dig, one, the wood fire rig with
    // the night scene, the cold body, the loop, the inventory, the craft; the mannequin) on the pad host in place of TerrainOne, from
    // the same settings assets. Not here: the CampRig (the camp round home of the game's land) and the land's own world.
    // + BuildPlayRules on the fire rig (the playground's switches: the day, the cold, the piles, the wind, the sliders).
    // The day-1 gate (WINDOWED, the real input path):
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.BuildPlayGate -logFile <log>
    public static partial class LoopTools
    {
        public const string BuildPlayScenePath = Root + "/Loop/BuildPlay/Scenes/Survival_BuildPlay.unity";

        [MenuItem("Survival/Loop/Make Survival_BuildPlay (BUILD-PLAY-1)")]
        public static void MakeBuildPlay() => MakePad(BuildPlayScenePath, false);
        // the pad playground; gun = Survival_GunPlay (GUN-PLAY-1): + the rifle and its range; the one-world keys (R = start over) and the
        // dig tool's own input off, so R reloads and the left button is the trigger
        static void MakePad(string path, bool gun, bool grid = false)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            var day = NightSceneTools.Day(); var ns = Night(); var ls = Settings();
            if (!v || !m || !s || !d || !fs || !day || !ns || !ls || !anim) { Debug.LogError("BUILDPLAY scene: missing settings"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("BuildPlay pad").AddComponent<BuildPlayHost>(); root.EditorSet(v);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root); dig.ShowHelp = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(root, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls; loop.buildPlayRules = true;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls;
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls;
            var bp = fire.gameObject.AddComponent<BuildPlayRules>(); bp.settings = ls;
            // the game's placeholder sounds (Coder 4's Camp/LoopSfx, which the CampRig adds in Survival_Loop): the same map here, by name (no reference to Camp)
            var sfx = System.Type.GetType("GE.Survival.Camp.LoopSfx, GE.Survival.Camp"); if (sfx != null) fire.gameObject.AddComponent(sfx); else Debug.LogWarning("BUILDPLAY: Camp's LoopSfx not found: no placeholder sounds");
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim);
            if (gun) { one.InputOn = false; dig.UseInput = false; dig.Stowed = true; EditorUtility.SetDirty(fire.gameObject.AddComponent<GE.Survival.Loop.GunPlay.LoopGun>()); }
            if (grid) EditorUtility.SetDirty(fire.gameObject.AddComponent<GE.Survival.Loop.Grid.GridBuild>()); // GRID-1
            foreach (var o in new Object[] { root, move, snow, dig, one, fire, nsc, cb, loop, inv, craft, bp, mq }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log("BUILDPLAY scene written: " + path);
        }
        [MenuItem("Survival/Loop/Open Survival_BuildPlay")]
        public static void OpenBuildPlay() { MakeBuildPlay(); EditorSceneManager.OpenScene(BuildPlayScenePath); }

        // for a human play: open the scene and enter Play (no gate, no input driven)
        public static void PlayBuildPlay() { OpenBuildPlay(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true; }

        public static void BuildPlayGate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeBuildPlay(); EditorSceneManager.OpenScene(BuildPlayScenePath);
            jobs.Clear(); jobs.Push(BuildPlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // ONE-1 sha 3: the same gate in Survival_Playground, on the one player (PlayerRig) with the world's rigs standing in it.
        // The scene is made and opened by the caller's `open` (the playground's own tools; this assembly does not know them).
        public static void PilesGate(System.Action open)
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            open();
            jobs.Clear(); jobs.Push(BuildPlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IPlayPiles Piles() { foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m is IPlayPiles p) return p; return null; }

        // AXE-MIX-1 (the Lead 12-26, padcarry): the crosshair onto a point at his feet. GateInput.LookAt steers from the camera's own place; with the point inside the circle the camera swings on round him
        // (0.7 m from him, the camera 1 m behind and over him) the wanted yaw runs ahead of the camera and the view spins for good. Here the yaw is steered from where HE stands (he does not move):
        // the view is right when the point lies as far to the side of the view line as the camera does (its shoulder offset), so yaw = the way to the point, less asin(offset / distance).
        static IEnumerator AimClose(Vector3 at, float tolDeg = 0.3f, int maxFrames = 300)
        {
            var cam = O.Valley.Camera; var body = O.Valley.Player.transform; if (!cam || cam.Settings == null) yield break; float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens);
            for (int i = 0; i < maxFrames; i++)
            {
                var c = cam.transform.position; var u = Flat(at - body.position); float d = Mathf.Max(0.05f, u.magnitude); float s = Vector3.Dot(Flat(c - body.position), Quaternion.Euler(0f, cam.Yaw, 0f) * Vector3.right);
                float yawWant = Mathf.Atan2(u.x, u.z) * Mathf.Rad2Deg - Mathf.Asin(Mathf.Clamp(s / d, -0.95f, 0.95f)) * Mathf.Rad2Deg; var dc = at - c;
                float pitchWant = Mathf.Atan2(-dc.y, Mathf.Max(0.05f, Flat(dc).magnitude)) * Mathf.Rad2Deg, ey = Mathf.DeltaAngle(cam.Yaw, yawWant), ep = pitchWant - cam.Pitch;
                if (Mathf.Abs(ey) < tolDeg && Mathf.Abs(ep) < tolDeg * 2f) yield break;
                GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.4f, -15f, 15f) / sens, -Mathf.Clamp(ep * 0.4f, -10f, 10f) / sens)); yield return null;
            }
            Debug.Log($"LOOPC BP aim close: not there after {maxFrames} frames (yaw {cam.Yaw:0.0}, pitch {cam.Pitch:0.0})");
        }
        static IEnumerator BuildPlayRun()
        {
            float t = Time.time; IPlayPiles bp = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (bp = Piles()) == null || bp.Relaid < 3) && Time.time - t < 120f) yield return null;
            var rig = W; var k = K; var inv = I; var o = O; var ls = L.settings; var pl = o.Valley.Player.transform; var g = o.Valley.Ground;
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            var wood = rig.GetComponent<LoopWood>(); var host = Object.FindAnyObjectByType<BuildPlayHost>(); var cold = rig.GetComponent<ColdBody>();

            // ===== 0. the playground =====
            Check(CursorGate.Locked, $"0: a left click locks the cursor ({Cursor.lockState})");
            Check(wood != null && ls != bp.Asset && ls == bp.Copy, $"0: the wood rules on (LoopWood {(wood != null)}); the rigs read the Play copy of LoopSettings ('{ls.name}'), the asset untouched until Save");
            if (host) {
            float s15 = BuildPlayHost.Firm(BuildPlayHost.SlopeX0 + 10f, BuildPlayHost.LaneZ(0)) / 10f, s30 = BuildPlayHost.Firm(BuildPlayHost.SlopeX0 + 10f, BuildPlayHost.LaneZ(1)) / 10f;
            Check(Mathf.Abs(Mathf.Atan(s15) * Mathf.Rad2Deg - 15f) < 0.5f && Mathf.Abs(Mathf.Atan(s30) * Mathf.Rad2Deg - 30f) < 0.5f && Mathf.Abs(g.SurfaceHeight(5f, 5f) - g.SurfaceHeight(-15f, -15f)) < 0.01f,
                $"0: the pad flat ({g.SurfaceHeight(5f, 5f):0.00} / {g.SurfaceHeight(-15f, -15f):0.00} m), the slopes {Mathf.Atan(s15) * Mathf.Rad2Deg:0.0} and {Mathf.Atan(s30) * Mathf.Rad2Deg:0.0} deg; the player on '{BuildPlayHost.Where(pl.position)}'");
            }
            float light0 = o.Clock.Light, warm0 = cold.Warmth; yield return Seconds(3f);
            Check(o.Clock.Paused && o.Clock.Light > 0.9f && Mathf.Abs(cold.Warmth - warm0) < 0.01f, $"0: the day held (light {light0:0.00} -> {o.Clock.Light:0.00}), the cold held (warmth {warm0:0.0} -> {cold.Warmth:0.0} over 3 s)");
            int logs = 0, sticks = 0, kin = 0; foreach (var p in rig.W.Pieces) { if (p.Kind == "trunk" && Flat(p.Mid - bp.LogPile).magnitude < 2.2f) logs++; if (p.Kind == "stick" && Flat(p.Mid - bp.StickPile).magnitude < 2.2f) sticks++; if (p.Kind == "twig" && Flat(p.Mid - bp.KindlingPile).magnitude < 2.2f) kin++; }
            Shot("bp_0_the_pad", rig.CampAt + (bp.LogPile - rig.CampAt).normalized * -6f + Vector3.up * 3.5f, (bp.LogPile + rig.CampAt) * 0.5f, "BUILD-PLAY-1: the pad: the camp fire, the piles of logs, sticks and kindling; the slopes behind");
            Check(logs >= 1 && sticks >= 1 && kin >= 1, $"0: the piles: {logs} logs, {sticks} sticks, {kin} kindling (each refilled every {bp.PileEveryS:0} s)");
            // wind 0 / 6
            if (bp is BuildPlayRules bpr) {
            float w0 = o.Snow.Weather.WindMs; bpr.SetWind(true); yield return Frames(4); float w6 = o.Snow.Weather.WindMs; bpr.SetWind(false); yield return Frames(4); float wOff = o.Snow.Weather.WindMs;
            Check(Mathf.Abs(w6 - 6f) < 0.2f && wOff < 0.2f, $"0: the wind switch: {w0:0.0} -> on {w6:0.0} -> off {wOff:0.0} m/s");
            }

            // ===== 1. the names: three kinds =====
            WoodPiece kd = null; foreach (var p in rig.W.Pieces) if (p.Kind == "twig") { kd = p; break; }
            Check(kd != null && kd.Name == "kindling" && LoopInventory.IdOf(kd) == "kindling", $"1: a twig piece reads '{kd?.Name}', its pack id '{(kd != null ? LoopInventory.IdOf(kd) : "-")}'");
            WoodPiece lg = null; foreach (var p in rig.W.Pieces) if (p.Kind == "trunk" && !p.Held && Flat(p.Mid - bp.LogPile).magnitude < 2.2f) { lg = p; break; }
            string why = ""; bool packs = lg != null && inv.OneHand(lg, out why);
            Check(lg != null && !packs && why.Contains("hauled"), $"2: a log in the pack: refused ('{why}'); it reads '{lg?.Name}'");
            var rnd = rig.W.MakeOf("round", 25f, 0.4f, 0f, bp.LogPile + Vector3.right * 4f, bp.LogPile + Vector3.right * 4f + Vector3.up * 0.4f); string why2 = ""; bool rp = inv.OneHand(rnd, out why2);
            Check(!rp, $"2: a round in the pack: refused ('{why2}')");

            // ===== 3. the split =====
            int axeAt = AxePlace(); yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.8f);
            Check(k.AxeInHand, $"3: the axe in the hand (place {axeAt + 1}, given by the playground)");
            if (lg != null)
            {
                // lay the log clear of the pile, across the way, and stand off its end
                var ax = Flat(pl.position - bp.LogPile).normalized; var side = Vector3.Cross(Vector3.up, ax);
                var lay = bp.LogPile + ax * 3f; lay.y = g.SurfaceHeight(lay.x, lay.z) + lg.R; rig.PlaceAt(lg, lay, side); yield return Frames(10);
                var endB = lg.B; var endA = lg.A; var mid = lg.Mid;
                // aimed at the middle: cut across
                yield return Walk(mid + ax * 1.3f, 0.3f, 60f); yield return Aim(mid + Vector3.up * lg.R * 0.8f, 0.4f); yield return Frames(6);
                string hMid = wood.Hint;
                { var cm = o.Valley.Camera; Debug.Log($"LOOPC DBG mid: player {pl.position} cam {cm.transform.position} yaw {cm.Yaw:0.0} pitch {cm.Pitch:0.0}; log A {lg.A} B {lg.B} mid {mid}; aimed {(rig.Aimed != null ? rig.Aimed.Kind + " " + rig.Aimed.Mid : "none")} direct {rig.AimedDirect} point {rig.AimPoint}; axe in hand {k.AxeInHand}; last say '{rig.LastSay}'"); }
                Check(wood.EndAimed == null && hMid.Contains("cut across"), $"3: aimed at the middle: no end mark, the hint '{hMid}'");
                // aimed at an end: the mark and the split hint
                // AXE-MIX-1 (padcarry): he stands as far from both ends here, so "the nearer end" was a coin flip. The end is named now: the one on the +side of the lay, or the other with BP_END=B (to prove both)
                var near = (Vector3.Dot(endA - mid, side) > 0f) != (System.Environment.GetEnvironmentVariable("BP_END") == "B") ? endA : endB; var inward = (mid - near).normalized;
                var aimAt = near + inward * 0.1f + Vector3.up * lg.R * 0.8f;
                yield return Walk(Flat(near + inward * 0.9f) + ax * 0.7f + Vector3.up * near.y, 0.15f, 60f); /* AXE-MIX-1: inside the axe's reach (1.3 m chest to bark): 0.7 m off the log's side, and 0.9 m in from the end so the aim point is 1.1 m from his feet (straight beside the end the camera would have to look steeper than its 70 degree limit) */ yield return AimClose(aimAt); yield return Frames(6);
                { var ch = pl.position + Vector3.up * 1.2f; var ab = lg.B - lg.A; float tt = Mathf.Clamp01(Vector3.Dot(ch - lg.A, ab) / ab.sqrMagnitude); Debug.Log($"LOOPC BP stand: end {(near == endA ? "A" : "B")}, his feet {Vector3.Distance(Flat(pl.position), Flat(near)):0.00} m from the end, chest to bark {Vector3.Distance(ch, lg.A + ab * tt) - lg.R:0.00} m (the axe reaches {UnityEngine.Object.FindAnyObjectByType<WoodAxe>()?.pieceReach:0.00}); aimed {(rig.Aimed == lg ? "the log" : rig.Aimed != null ? rig.Aimed.Kind : "none")}, yaw {o.Valley.Camera.Yaw:0.0}, pitch {o.Valley.Camera.Pitch:0.0}"); }
                string hEnd = wood.Hint;
                Shot("bp_3_split_line", null, null, $"BUILD-PLAY-1 (director 12-18): the axe aimed within {ls.splitEndM:0.00} m of the log's end: a thin guide line along the log where it will split (no end ring); the hint reads '{hEnd}'");
                Check(wood.EndAimed == lg && hEnd.Contains("SPLIT") && wood.LineShown, $"3: aimed {Vector3.Distance(Flat(aimAt), Flat(near)):0.00} m from the end: EndAimed {(wood.EndAimed == lg)}, the split line shown {wood.LineShown}, the hint '{hEnd}'");
                int need = wood.StrikesOf(lg), sticks0 = 0; foreach (var p in rig.W.Pieces) if (p.Kind == "stick") sticks0++;
                int ls0 = LoopSound.Count(LoopSound.LogSplit), ss0 = LoopSound.Count(LoopSound.SplitStrike), sp0 = wood.Splits, want = wood.SticksOf(lg); float len = lg.Len;
                for (int n = 0; n < need + 3 && wood.Splits == sp0; n++)
                {
                    yield return AimClose(aimAt);
                    int st0 = wood.SplitStrikes; GateInput.Mouse(true); float tp = Time.time; while (Time.time - tp < 2f && wood.SplitStrikes == st0) yield return null; GateInput.Mouse(false);
                    Debug.Log($"LOOPC BP strike {n + 1}: split strikes {wood.SplitStrikes - st0}, progress {wood.Progress(lg)}/{need}, said '{rig.LastSay}'");
                    if (n == 0 && wood.Progress(lg) >= 1 && need > 1) { yield return AimClose(aimAt); yield return Frames(3); string h1 = wood.Hint; Shot("bp_3_split_crack", null, null, $"BUILD-PLAY-1: the first strike at the end: the crack opens along the guide line ({wood.Progress(lg)} / {need}); the hint '{h1}'");
                        Check(h1.Contains("SPLIT into") && !h1.Contains("("), $"3: after the first strike the crack shows progress: the hint drops the count: '{h1}'"); }
                    yield return Seconds(1.2f);
                }
                yield return Seconds(0.8f);
                int sticks1 = 0; foreach (var p in rig.W.Pieces) if (p.Kind == "stick") sticks1++;
                Shot("bp_3_split_sticks", pl.position + ax * 1.5f + Vector3.up * 2.2f, mid, $"BUILD-PLAY-1: the {len:0.0} m log split lengthwise: {sticks1 - sticks0} sticks lie where it was");
                Check(wood.Splits == sp0 + 1 && !rig.W.Pieces.Contains(lg) && sticks1 - sticks0 >= want - 1 && LoopSound.Count(LoopSound.LogSplit) == ls0 + 1 && LoopSound.Count(LoopSound.SplitStrike) - ss0 == need,
                    $"3: {need} strikes at the end split the {len:0.0} m log: {sticks1 - sticks0} new sticks (asked {want} = {len:0.0} m x {ls.sticksPerM:0}; the stick pile may refill too), said '{rig.LastSay}', heard split strikes +{LoopSound.Count(LoopSound.SplitStrike) - ss0}, log_split +{LoopSound.Count(LoopSound.LogSplit) - ls0}");
            }

            // ===== 4. the shave =====
            var s1 = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0f, pl.position, pl.position + Vector3.right); int sat = inv.Inv.Add("stick", s1); yield return Frames(2);
            int KinAll() => inv.Inv.CountOf("kindling") + (rig.Live != null && rig.Live.Kind == "twig" ? 1 : 0);
            int kin0 = KinAll(), stk0 = inv.Inv.CountOf("stick"), sh0 = wood.Shaves;
            if (sat >= 0 && sat < inv.Inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(sat)); yield return Frames(4); }
            string hShave = wood.Hint;
            Check(wood.StickInHand && hShave.Contains("shave"), $"4: a stick selected (place {sat + 1}): the hint '{hShave}'");
            GateInput.Hold(Key.V, true); float th = Time.time; bool shotChips = false; float done = -1f;
            while (Time.time - th < ls.shaveHoldS + 0.6f && done < 0f) { yield return null; if (!shotChips && wood.ShaveK > 0.5f) { shotChips = true; Shot("bp_4_shave_chips", null, null, "BUILD-PLAY-1: V held on a stick: shavings fall from the hand"); } if (wood.Shaves > sh0) done = Time.time - th; }
            GateInput.Hold(Key.V, false); yield return Frames(4);
            Debug.Log($"LOOPC DBG shave: shaves {wood.Shaves - sh0}, kindling {kin0} -> {KinAll()}, sticks in the pack {stk0} -> {inv.Inv.CountOf("stick")}, live {(rig.Live != null ? rig.Live.Kind : "none")}, hands {rig.Hands.Count}, selected {inv.Inv.Selected}, done {done:0.00}");
            if (rig.Live != null && rig.Live.Kind == "twig") { var lv = rig.Live; yield return Frames(3);
                Shot("bp_6_kindling_in_hand", null, null, $"BUILD-PLAY-1 (director 12-18): a kindling item in the hand is a handful: a bundle {WoodFireRig.VisR(lv) * 200f:0.0} cm thick, not one thin twig");
                Check(Mathf.Abs(WoodFireRig.VisR(lv) * 200f - ls.kindlingBundleCm) < 0.3f && wood.BundlesShown > 0, $"6: kindling in the hand: drawn {WoodFireRig.VisR(lv) * 200f:0.0} cm (asked {ls.kindlingBundleCm:0.0}), bundles drawn {wood.BundlesShown}, its kg {lv.Kg:0.000} and {lv.Cm:0.0} cm wood as before"); }
            Check(wood.Shaves == sh0 + 1 && KinAll() == kin0 + ls.shaveKindling && inv.Inv.CountOf("stick") == stk0 - 1 && Mathf.Abs(done - ls.shaveHoldS) < 0.15f,
                $"4: V held {done:0.00} s (asked {ls.shaveHoldS:0.0}): kindling {kin0} -> {KinAll()} (pack + hand: the selected place now holds kindling, one comes to the hand), sticks {stk0} -> {inv.Inv.CountOf("stick")}, said '{rig.LastSay}'");
            // let go early: nothing made
            var s2 = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0f, pl.position, pl.position + Vector3.right); int sat2 = inv.Inv.Add("stick", s2); yield return Frames(2); if (sat2 >= 0 && sat2 < inv.Inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(sat2)); yield return Frames(4); }
            int sh1 = wood.Shaves, stops0 = wood.ShaveStops; yield return GateInput.HoldFor(Key.V, ls.shaveHoldS * 0.4f);
            Check(wood.Shaves == sh1 && wood.ShaveStops == stops0 + 1, $"4: V let go at {ls.shaveHoldS * 0.4f:0.00} s: no kindling, said '{rig.LastSay}'");

            // ===== 5. the bench of sticks =====
            for (int i = inv.Inv.CountOf("stick"); i < ls.benchSticks; i++) inv.Inv.Add("stick", rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0f, pl.position, pl.position + Vector3.right));
            yield return GateInput.Tap(GateInput.Digit(AxePlace())); yield return Frames(3);
            var fwd = Flat(o.Valley.Camera.transform.forward).normalized; var benchAt = pl.position + fwd * 2.5f; benchAt.y = g.SurfaceHeight(benchAt.x, benchAt.z);
            k.StartBench(); yield return null; yield return null;
            if (k.TheBench != null) { k.TheBench.At = benchAt; k.TheBench.Yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg + 90f; }
            typeof(LoopCraft).GetMethod("Pose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(k, new object[] { k.TheBench });
            k.SetBench(); yield return Frames(3);
            int st12 = inv.Inv.CountOf("stick");
            yield return Aim(benchAt + Vector3.up * 0.3f, 0.4f); yield return Frames(3);
            yield return GateInput.Tap(Key.F); yield return Frames(6);
            bool built = k.TheBench != null && k.TheBench.Built;
            if (built) Shot("bp_5_bench_of_12_sticks", benchAt + Vector3.Cross(Vector3.up, fwd) * 2.2f + Vector3.up * 1.6f - fwd * 1f, benchAt + Vector3.up * 0.3f, $"BUILD-PLAY-1: the bench built of {ls.benchSticks} sticks");
            Check(built && k.BenchSticksIn == ls.benchSticks && inv.Inv.CountOf("stick") == st12 - ls.benchSticks, $"5: F on the bench ghost with {st12} sticks: built {built}, sticks in {k.BenchSticksIn} (asked {ls.benchSticks}), {inv.Inv.CountOf("stick")} left; said '{rig.LastSay}'");

            // ===== 6. the look (director 12-18): sticks twice as thick, kindling a handful; kg, stacks and recipes as they were =====
            WoodPiece aStick = null, aKin = null; int kinGround = 0; foreach (var p in rig.W.Pieces) { if (p.Held) continue; if (p.Kind == "stick" && aStick == null && Flat(p.Mid - bp.StickPile).magnitude < 2.2f) aStick = p; if (p.Kind == "twig") { kinGround++; if (aKin == null && Flat(p.Mid - bp.KindlingPile).magnitude < 2.2f) aKin = p; } }
            if (aStick != null) Check(Mathf.Abs(WoodFireRig.VisR(aStick) - aStick.R * ls.stickLookK) < 1e-4f && aStick.Cm == ls.stickCm && inv.Inv.StackOf("stick") == ls.stackStickBuild && ls.benchSticks == 12,
                $"6: a stick: {aStick.Cm:0.0} cm wood drawn {WoodFireRig.VisR(aStick) * 200f:0.0} cm (x{ls.stickLookK:0.0}), {aStick.Kg:0.000} kg, stack {inv.Inv.StackOf("stick")}, bench {ls.benchSticks}");
            else Check(false, "6: no stick at the stick pile");
            Check(aKin != null && wood.BundlesShown >= kinGround && Mathf.Abs(WoodFireRig.VisR(aKin) * 200f - ls.kindlingBundleCm) < 0.3f, $"6: kindling on the ground: {kinGround} items, {wood.BundlesShown} bundles drawn, drawn {(aKin != null ? WoodFireRig.VisR(aKin) * 200f : 0f):0.0} cm");
            Shot("bp_6_thick_sticks", bp.StickPile + Vector3.up * 1.3f - Flat(bp.StickPile - bp.KindlingPile).normalized * 1.6f, bp.StickPile, $"BUILD-PLAY-1 (director 12-18): the stick pile: sticks drawn x{ls.stickLookK:0} thick ({ls.stickCm * ls.stickLookK:0.0} cm), weight and stacks unchanged");
            Shot("bp_6_kindling_handfuls", bp.KindlingPile + Vector3.up * 1.1f + Flat(bp.KindlingPile - bp.StickPile).normalized * 1.3f, bp.KindlingPile, $"BUILD-PLAY-1 (director 12-18): the kindling pile: each item a handful bundle ({ls.kindlingBundleCm:0} cm)");

            yield return Seconds(1f);
            Done();
        }
    }
}
