using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // LOOP-C test scene and gate. Survival_LoopC = Night1's rigs (as NightSceneTools makes them) with Loop's own NightSettings copy
    // (no axe, no match in the kit; the thin snags pushed out past the burnt patch) + LoopRig (LoopSettings).
    // The gate (batch Play, exits itself): the five beats with stills in reports/loop/: start by the dying fire, break one burnt tree
    // by hand, feed the fire, the fire dies -> run over, R -> a new start, die of cold -> wake by the fire. Lines start "LOOPC".
    //   -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.Gate -logFile <log>
    public static class LoopTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Loop/Scenes/Survival_LoopC.unity";
        public const string SettingsPath = Root + "/Loop/Settings/LoopSettings.asset";
        public const string NightPath = Root + "/Loop/Settings/LoopNight.asset";
        const string OneDir = Root + "/One/Settings";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/"));

        public static LoopSettings Settings()
        {
            var s = AssetDatabase.LoadAssetAtPath<LoopSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<LoopSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); AssetDatabase.SaveAssets(); }
            return s;
        }
        public static NightSettings Night()
        {
            var n = AssetDatabase.LoadAssetAtPath<NightSettings>(NightPath);
            if (!n)
            {
                NightSceneTools.Settings(); AssetDatabase.CopyAsset(NightSceneTools.NightPath, NightPath); n = AssetDatabase.LoadAssetAtPath<NightSettings>(NightPath);
                n.startKit = new List<string>(); n.startMatches = 0; n.wakeMatches = 0; // hands only: no axe, no match, no carried fire
                n.snagM = new[] { 31f, 36f, 43f, 50f };                                // the thin dead trees a bit past the burnt patch
                EditorUtility.SetDirty(n); AssetDatabase.SaveAssets();
            }
            return n;
        }

        [MenuItem("Survival/Loop/Make LOOP-C test scene")]
        public static void Make()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ScenePath)));
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var ss = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(OneDir + "/OneSnowSettings.asset");
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(OneDir + "/OneValleySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var ds = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var day = NightSceneTools.Day(); var ns = Night(); var ls = Settings();
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            if (!fs || !ss || !vs || !day || !ms || !ds || !ns || !ls) { Debug.LogError("LOOPC: settings missing"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSet(ms, valley); move.OneScene = true;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSet(ds, valley); dig.OneGrid = true; dig.ShowHelp = false;
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSet(ss, valley); snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSet(valley, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls;
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim);
            foreach (var o in new Object[] { valley, move, dig, snow, one, fire, nsc, cb, loop, inv, mq }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("LOOPC scene written: " + ScenePath);
        }
        public static void MakeAndQuit() { int code = 0; try { Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        [MenuItem("Survival/Loop/Open LOOP-C test scene")]
        public static void Open() { if (!File.Exists(Path.GetFullPath(ScenePath))) Make(); EditorSceneManager.OpenScene(ScenePath); }

        // ---------------- the gate ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = ""; static double t0;
        static readonly List<string> fails = new List<string>();

        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Directory.CreateDirectory(Out); File.Delete(Out + "stills.txt");
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done()
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            Debug.Log($"LOOPC errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            foreach (var f in fails) Debug.Log("LOOPC FAIL " + f);
            bool ok = errors == 0 && fails.Count == 0;
            Debug.Log(ok ? "LOOPC GATE PASSED" : "LOOPC GATE FAILED");
            EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1800) { fails.Add("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("LOOPC exception " + e); fails.Add("exception"); Done(); }
        }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static void Check(bool ok, string what) { Debug.Log($"LOOPC {(ok ? "ok" : "NOT")}: {what}"); if (!ok) fails.Add(what); }

        static LoopRig L => Object.FindAnyObjectByType<LoopRig>();
        static LoopInventory I => Object.FindAnyObjectByType<LoopInventory>();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static NightScene N => Object.FindAnyObjectByType<NightScene>();
        static WoodFireRig W => Object.FindAnyObjectByType<WoodFireRig>();
        static ColdBody C => Object.FindAnyObjectByType<ColdBody>();
        static MoveBody B => O.Valley.Player.GetComponent<MoveBody>();
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static void Face(Vector3 from, Vector3 to)
        {
            var d = Flat(to - from); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(from, yaw); var fc = O.Valley.Camera; if (fc) { fc.Yaw = yaw; fc.Pitch = 12f; }
        }
        static string Shown()
        {
            var f = typeof(SnowRig).GetField("help", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var t = f != null ? f.GetValue(O.Snow) as UnityEngine.UI.Text : null; return t ? t.text : "(no help text)";
        }
        static IEnumerator HelpCheck(string when)
        {
            var rig = W;
            foreach (bool full in new[] { false, true })
            {
                rig.FullHelp = full; yield return null; yield return null;
                var t = Shown(); string bad = "";
                foreach (var k in new[] { "C match", "1 shovel", "2 pick", "5 axe", "1 axe", "tool bar", "to chop" }) if (t.Contains(k)) bad += (bad == "" ? "" : ", ") + k;
                Check(bad == "" && t.Contains("burnt tree"), $"{when}, {(full ? "full (H)" : "short")} help: no key for a missing tool or match{(bad == "" ? "" : ": FOUND " + bad)}");
                Debug.Log($"LOOPC help {when} {(full ? "full" : "short")}: {t.Replace("\n", " / ")}");
            }
            rig.FullHelp = false; yield return null;
        }
        static IEnumerator Run()
        {
            float t = Time.time; while ((L == null || L.Burnt.Count == 0 || W == null || !W.Ready || N == null) && Time.time - t < 60f) yield return null;
            if (L == null || L.Burnt.Count == 0) { fails.Add("no burnt trees planted"); Done(); yield break; }
            var loop = L; var ns = N; var rig = W; var axe = rig.GetComponent<WoodAxe>(); var body = B;
            yield return Seconds(2f);

            // 1. the start: a dying fire, hands only
            Check(ns.Settings.startKit.Count == 0 && rig.Matches == 0, $"hands only: kit [{string.Join(",", ns.Settings.startKit)}], matches {rig.Matches}");
            Check(O.Dig != null && !O.Dig.UseInput, "no tool swings (the dig rig takes no input, shows no tool)");
            Check(!loop.CampDead(), $"the starter fire is alive: {ns.CampKw():0.0} kW");
            int thinDead = 0; foreach (var tr in axe.Trees) if (!tr.Burnt) thinDead++;
            float nearBurnt = 1e9f, farBurnt = 0f; foreach (var b in loop.Burnt) { float d = Flat(b.At - ns.Camp).magnitude; nearBurnt = Mathf.Min(nearBurnt, d); farBurnt = Mathf.Max(farBurnt, d); }
            Debug.Log($"LOOPC start: {loop.Burnt.Count} burnt trees {nearBurnt:0}-{farBurnt:0} m from the fire, {thinDead} trees not burnt (snags, the stand)");
            yield return HelpCheck("start");
            Face(ns.Camp - ns.Upwind * 3f, ns.Camp + ns.Upwind * 12f);
            yield return Seconds(1f);
            Shot("01_start_dying_fire", null, null, $"the start: a dying fire ({ns.CampKw():0.0} kW), no axe, no match; the burnt patch upwind {nearBurnt:0}-{farBurnt:0} m");

            // a thin dead snag refuses bare hands
            WoodAxe.Standing snag = null; foreach (var tr in axe.Trees) if (!tr.Burnt && (snag == null || Flat(tr.At - ns.Camp).magnitude < Flat(snag.At - ns.Camp).magnitude)) snag = tr;
            if (snag != null)
            {
                loop.GateTree = snag; loop.GateHold = true; float s0 = body.Stamina; yield return Seconds(4f);
                Check(axe.Trees.Contains(snag) && loop.Strikes == 0 && body.Stamina >= s0 - 0.01f, $"a thin dead tree ({snag.ButtCm:0} cm) refuses bare hands: no strike, no stamina");
                loop.GateHold = false; loop.GateTree = null;
            }

            // 2. break one burnt tree by hand
            WoodAxe.Standing bt = null; foreach (var b in loop.Burnt) if (bt == null || Flat(b.At - ns.Camp).magnitude < Flat(bt.At - ns.Camp).magnitude) bt = b;
            var toward = Flat(bt.At - ns.Camp).normalized; var stand = bt.At - toward * 1.1f; stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
            Face(stand, bt.At); yield return Seconds(0.5f);
            int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            float st0 = body.Stamina, tt0 = Time.time; int felledBefore = loop.BurntFelled; bool shotMid = false;
            loop.GateTree = bt; loop.GateHold = true;
            while (loop.BurntFelled == felledBefore && Time.time - tt0 < 90f)
            {
                if (!shotMid && loop.Strikes >= loop.settings.strikesToFell / 2) { shotMid = true; Shot("02_breaking_burnt_tree", null, null, $"breaking a burnt tree by hand: strike {loop.Strikes} / {loop.settings.strikesToFell}, stamina {body.Stamina:0}"); }
                yield return null;
            }
            loop.GateHold = false; loop.GateTree = null;
            float spent = st0 - body.Stamina, took = Time.time - tt0;
            Check(loop.BurntFelled > felledBefore, $"the burnt tree came down by hand: {loop.settings.strikesToFell} strikes in {took:0.0} s, stamina {st0:0} -> {body.Stamina:0} (net of refill)");
            yield return Seconds(3f); // the fall, then the break
            var bits = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (p.Id > maxId && !p.Held) bits.Add(p);
            float longest = 0f; foreach (var p in bits) longest = Mathf.Max(longest, p.Len);
            float shortest = 9f, maxTurn = 0f; Vector3 fallDir = Vector3.zero;
            foreach (var p in bits) { shortest = Mathf.Min(shortest, p.Len); if (p.Len > 0.3f) { var d = Flat(p.B - p.A).normalized; if (fallDir == Vector3.zero) fallDir = d; else maxTurn = Mathf.Max(maxTurn, Mathf.Min(Vector3.Angle(fallDir, d), Vector3.Angle(fallDir, -d))); } }
            Check(bits.Count >= 2 && longest <= loop.settings.pieceLenM * (1f + loop.settings.pieceLenJitter) * 1.15f + 0.01f, $"it broke into pieces by itself: {bits.Count} pieces, {shortest:0.00}-{longest:0.00} m, up to {maxTurn:0} deg off the line");
            var side = Vector3.Cross(Vector3.up, toward); var camAt = bt.At + toward * 1.2f + side * 3.2f + Vector3.up * 1.7f;
            Shot("03_burnt_tree_broken", camAt, bt.At + toward * 1.2f, $"down and broken: {bits.Count} pieces (longest {longest:0.00} m)");

            // 3. feed the fire: the gate lays the broken pieces on the embers (the hands' carry is Night1's own)
            float kw0 = ns.CampKw(); int fed = 0;
            foreach (var p in bits) { if (fed >= 4 || p.Kind == "twig") continue; var at = ns.Camp + Quaternion.Euler(0f, fed * 70f, 0f) * Vector3.forward * 0.15f; rig.PlaceAt(p, at, Quaternion.Euler(0f, fed * 70f + 30f, 0f) * Vector3.forward); fed++; }
            Face(ns.Camp - toward * 2.6f, ns.Camp); yield return Seconds(25f);
            float kw1 = ns.CampKw();
            Check(kw1 > kw0, $"fed {fed} burnt pieces: the fire {kw0:0.0} -> {kw1:0.0} kW after 25 s");
            // the play camera at the fire: turn him round it and log how close the camera comes to his head (Lead 12-17: the hood still)
            var head0 = Vector3.up * 1.6f; float closest = 99f; string where = "";
            for (int k = 0; k < 12; k++)
            {
                var pos = ns.Camp + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * 1.3f; pos.y = O.Valley.Ground.SurfaceHeight(pos.x, pos.z);
                for (int face = 0; face < 2; face++) // facing the fire, then the back to it (the camera over the fire)
                {
                    O.Valley.Camera.LastHit = null; Face(pos, face == 0 ? ns.Camp : pos + (pos - ns.Camp)); yield return null; yield return null;
                    float dist = (O.Valley.Camera.transform.position - (O.Valley.Player.transform.position + head0)).magnitude;
                    if (dist < closest) { closest = dist; where = $"{k * 30} deg {(face == 0 ? "facing it" : "back to it")}, cast hit {(O.Valley.Camera.LastHit ? O.Valley.Camera.LastHit.name : "none")}"; }
                }
            }
            Check(closest > 0.8f, $"the play camera standing 1.3 m from the fire, facing it and back to it, all round: nearest {closest:0.00} m from the head ({where})");
            var side4 = Vector3.Cross(Vector3.up, toward);
            Shot("04_fire_fed", ns.Camp + side4 * 2.6f - toward * 1.2f + Vector3.up * 1.5f, ns.Camp, $"the fire fed with the burnt pieces: {kw1:0.0} kW");

            yield return StepD();

            // 4. the fire dies -> the run is over (the gate burns the camp to ash at once: the clock's own burn-down takes minutes)
            foreach (var p in rig.W.Pieces) if (!p.Held && Flat(p.Mid - ns.Camp).magnitude < 1.6f) for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Ash; p.S[i].Heat = 0f; }
            t = Time.time; while (!loop.RunOver && Time.time - t < 10f) yield return null;
            Check(loop.RunOver, "the fire cold ash: the run is over (grey screen, R starts again)");
            Shot("05_fire_dead_run_over", ns.Camp + side4 * 2.6f - toward * 1.2f + Vector3.up * 1.5f, ns.Camp, "the fire is cold ash: RUN OVER (the grey screen is drawn by OnGUI over the game; not in a camera still)");

            // R: a new start by a dying fire (the inventory is emptied)
            var invR = I; int beforeR = invR.Inv.Total;
            O.StartOver(); t = Time.time; while (loop.RunOver && Time.time - t < 20f) yield return null;
            Check(!loop.RunOver && !loop.CampDead(), "R: a new start, the dying fire laid again");
            Check(beforeR > 0 && invR.Inv.Total == 0, $"R empties the inventory: {beforeR} -> {invR.Inv.Total}");
            yield return Seconds(2f);
            yield return HelpCheck("after R");

            // 5. die of cold -> wake by the fire (Night1's rule: the clock runs, what you carried lies where you fell)
            var cold = C; var away = ns.Camp + ns.Upwind * 20f; away.y = O.Valley.Ground.SurfaceHeight(away.x, away.z); Face(away, ns.Camp); yield return Seconds(1f);
            var invD = I; for (int k = 0; k < 3; k++) { var sp = Stick(away + Quaternion.Euler(0f, k * 40f, 0f) * Vector3.forward * 0.8f, 2f, 0.6f); yield return null; invD.Store(sp); }
            int carried = invD.Inv.Total;
            int deaths0 = cold.Deaths; float clock0 = Time.time;
            cold.Warmth = 0f; cold.Health = 0f;
            t = Time.time; while (cold.Deaths == deaths0 && Time.time - t < 30f) yield return null;
            yield return Seconds(1.5f);
            float fromFire = Flat(O.Valley.Player.transform.position - ns.Camp).magnitude;
            Check(cold.Deaths > deaths0 && fromFire < 6f && !loop.RunOver, $"died of cold 20 m out: woke {fromFire:0.0} m from the fire, health {cold.Health:0}, warmth {cold.Warmth:0}; the run goes on");
            int nearFall = 0; foreach (var p in W.W.Pieces) if (Flat(p.Mid - away).magnitude < 2.5f) nearFall++;
            Check(carried >= 3 && invD.Inv.Total == 0 && nearFall >= carried, $"death drops the inventory where he fell: {carried} carried, {nearFall} pieces now within 2.5 m of that spot, inventory {invD.Inv.Total}");
            Shot("06_woke_by_fire", null, null, $"woke by the fire after dying of cold ({fromFire:0.0} m from it)");
            Done();
        }

        // a cold dead stick lying at `at` (cm thick, len long)
        static WoodPiece Stick(Vector3 at, float cm, float len, float yawDeg = 0f)
        {
            var rig = W; var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.right; at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
            var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, len, 0.1f, at - d * len * 0.5f, at + d * len * 0.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, d); return p;
        }
        // where the crosshair meets the ground now
        static Vector3 CrossOnGround()
        {
            var ray = O.Valley.Camera.AimRay; var g = O.Valley.Ground;
            for (float t = 0.5f; t < 30f; t += 0.05f) { var q = ray.GetPoint(t); if (q.y <= g.SurfaceHeight(q.x, q.z)) return q; }
            return ray.GetPoint(3f);
        }

        // ---------------- step D: the inventory ----------------
        static IEnumerator StepD()
        {
            var inv = I; var rig = W; var ns = N; var o = O;
            if (inv == null || inv.Inv == null) { fails.Add("no inventory"); yield break; }
            var spot = ns.Camp - ns.Upwind * 6f; spot.y = o.Valley.Ground.SurfaceHeight(spot.x, spot.z);
            Face(spot, spot + Vector3.Cross(Vector3.up, ns.Upwind) * 5f); o.Valley.Camera.Pitch = 38f;
            yield return null; yield return null;
            // tap F on a stick under the crosshair
            var on = CrossOnGround(); var s1 = Stick(on, 2f, 0.7f, o.Valley.Camera.Yaw); yield return null; yield return null; yield return null;
            Debug.Log($"LOOPC D aimed: {(rig.Aimed != null ? rig.Aimed.Kind + " #" + rig.Aimed.Id : "nothing")} (the stick #{s1.Id})");
            inv.TapF(); yield return null;
            Check(inv.Inv.CountOf("stick") == 1 && !rig.W.Pieces.Contains(s1), $"tap F: the stick under the crosshair into the inventory (sticks {inv.Inv.CountOf("stick")})");
            // hold F: all sticks in reach (a twig among them stays)
            var me = o.Valley.Player.transform.position; var round = new List<WoodPiece>();
            for (int k = 0; k < 6; k++) round.Add(Stick(me + Quaternion.Euler(0f, 60f * k, 0f) * Vector3.forward * (1.2f + 0.15f * k), 2f, 0.6f + 0.03f * k, k * 35f));
            var twig = Stick(me + Vector3.left * 1.0f, 1f, 0.45f);
            on = CrossOnGround(); var s2 = Stick(on, 2f, 0.7f, o.Valley.Camera.Yaw); yield return null; yield return null; yield return null;
            int got = inv.GatherAll(); yield return null;
            Check(got >= 7 && inv.Inv.CountOf("stick") >= 8 && rig.W.Pieces.Contains(twig), $"hold F: every stick in reach ({got} taken, {inv.Inv.CountOf("stick")} in all), the twig left lying");
            inv.Store(twig);
            // too thick for one hand: F falls through to the arms (no dead press)
            on = CrossOnGround(); var thick = Stick(on, 8.5f, 0.7f, o.Valley.Camera.Yaw); yield return null; yield return null; yield return null;
            bool aimedThick = rig.Aimed == thick; inv.TapF(); yield return null; yield return null;
            Check(inv.Inv.CountOf(thick.Kind) == 0 && rig.Hands.Contains(thick), $"the thick piece ({thick.Cm:0.0} cm, {ArmfulSettings.KgOf(thick):0.0} kg, aimed {aimedThick}) goes to the arms, not the pack");
            rig.QAll(); yield return Seconds(1f);
            // the bar: sticks in the hand one at a time; after a throw the next comes up
            int place = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "stick") { place = i; break; }
            int n0 = inv.Inv.Slots[place].Count; inv.Select(place); yield return Seconds(0.3f);
            var first = inv.FromBar;
            Check(first != null && rig.Live == first && inv.Inv.Slots[place].Count == n0 - 1, $"bar key {place + 1}: one stick in the hand ({n0} -> {inv.Inv.Slots[place].Count} in the place)");
            var uiCam = new GameObject("still UI camera").AddComponent<Camera>(); uiCam.enabled = false; uiCam.cullingMask = 1 << 5; uiCam.clearFlags = CameraClearFlags.Nothing;
            uiCam.nearClipPlane = 0.1f; LoopInventory.StillCam = uiCam; LoopInventory.StillMode = true; uiShotCam = uiCam; yield return null;
            var pl = o.Valley.Player.transform; var side = pl.right;
            var stillAt = pl.position + side * 1.6f + pl.forward * 1.3f + Vector3.up * 1.4f; var stillLook = pl.position + Vector3.up * 1.1f + pl.forward * 0.2f;
            Shot("07_bar_stick_in_hand", stillAt, stillLook, $"the bar: {inv.Inv.Total} things; key {place + 1} put one stick in the hand");
            rig.ThrowTop(); yield return Seconds(0.4f);
            Check(inv.FromBar != null && inv.FromBar != first && rig.Live == inv.FromBar && inv.Inv.Slots[place].Count == n0 - 2, $"after the throw the next stick came up ({inv.CameUp} came up in all)");
            inv.Select(place); yield return null; // the same key again: hands empty, the stick back in its place
            Check(rig.Live == null && inv.Inv.Slots[place].Count == n0 - 1, $"the same key again: hands empty, the stick back ({inv.Inv.Slots[place].Count})");
            // B: the pack grid, two clicks swap
            inv.PackShown = true; inv.Click(place); inv.Click(inv.Inv.BarSlots + 7); yield return null; yield return null;
            Check(inv.Inv.Slots[inv.Inv.BarSlots + 7].Id == "stick" && inv.Inv.Slots[place].Id != "stick", $"B grid: place {place + 1} and pack place 8 swapped");
            Shot("08_pack_grid", stillAt, stillLook, "B: the pack (20) over the bar (10); the sticks moved into the pack");
            LoopInventory.StillMode = false; LoopInventory.StillCam = null; uiShotCam = null; Object.DestroyImmediate(uiCam.gameObject);
            inv.Click(inv.Inv.BarSlots + 7); inv.Click(place); inv.PackShown = false; yield return null;
            Face(ns.Camp - ns.Upwind * 3f, ns.Camp); o.Valley.Camera.Pitch = 12f;
        }

        static Camera uiShotCam;
        static void Shot(string name, Vector3? camAt, Vector3? lookAt, string note)
        {
            var fc = O.Valley.Camera; var cam = fc ? fc.GetComponent<Camera>() : Camera.main;
            if (camAt.HasValue && fc) fc.enabled = false;
            if (camAt.HasValue) { cam.transform.position = camAt.Value; cam.transform.LookAt(lookAt.Value); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; int mask = cam.cullingMask;
            if (uiShotCam) cam.cullingMask &= ~(1 << 5);
            cam.Render(); cam.cullingMask = mask;
            RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            if (uiShotCam) // the inventory, a screen overlay in play, laid over the world for the still: drawn on black and on white, alpha solved
            {
                uiShotCam.transform.SetPositionAndRotation(cam.transform.position, cam.transform.rotation); uiShotCam.fieldOfView = cam.fieldOfView;
                uiShotCam.clearFlags = CameraClearFlags.SolidColor; Canvas.ForceUpdateCanvases();
                var on = new Color[2][];
                for (int k = 0; k < 2; k++)
                {
                    uiShotCam.backgroundColor = k == 0 ? Color.black : Color.white; uiShotCam.targetTexture = rt; uiShotCam.Render(); uiShotCam.targetTexture = null;
                    RenderTexture.active = rt; var t2 = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); t2.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); t2.Apply(); on[k] = t2.GetPixels(); Object.DestroyImmediate(t2);
                }
                var px = tex.GetPixels();
                for (int i = 0; i < px.Length; i++)
                {
                    var b = on[0][i]; var w = on[1][i]; float a = Mathf.Clamp01(1f - ((w.r - b.r) + (w.g - b.g) + (w.b - b.b)) / 3f);
                    if (a > 0.002f) px[i] = new Color(b.r + px[i].r * (1f - a), b.g + px[i].g * (1f - a), b.b + px[i].b * (1f - a));
                }
                tex.SetPixels(px); tex.Apply();
            }
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            if (fc) fc.enabled = true;
            File.AppendAllText(Out + "stills.txt", $"{name}.png: {note}\n");
            Debug.Log($"LOOPC still {name}: {note}");
        }
    }
}
