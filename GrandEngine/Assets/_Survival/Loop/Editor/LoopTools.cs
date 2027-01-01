using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Items;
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
    public static partial class LoopTools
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
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls;
            var haul = fire.gameObject.AddComponent<LoopHaul>(); haul.settings = ls;
            var items = new GameObject("Items (LOOP-E: set by hand)").AddComponent<GE.Survival.Items.ItemsRig>();
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim);
            foreach (var o in new Object[] { valley, move, dig, snow, one, fire, nsc, cb, loop, inv, craft, haul, items, mq }) EditorUtility.SetDirty(o);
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
        // a short run: the virtual input path, and the bar drop's camera (CAM-DROP) old against new
        public static void Probe()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(ProbeRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator ProbeRun()
        {
            float t = Time.time; while ((L == null || L.Burnt.Count == 0 || W == null || !W.Ready || N == null) && Time.time - t < 60f) yield return null;
            yield return Seconds(2f);
            Time.captureFramerate = 60; // real-play frames: 1/60 s each, physics steps as in play
            GateInput.Begin(); yield return null; yield return null;
            var o = O; var fc = o.Valley.Camera; var pl = o.Valley.Player.transform;
            Debug.Log($"LOOPC probe: cursor {Cursor.lockState}, CursorGate.Locked {CursorGate.Locked}, focused {Application.isFocused}, keyboard {UnityEngine.InputSystem.Keyboard.current?.name}, mouse {UnityEngine.InputSystem.Mouse.current?.name}");
            yield return GateInput.Click();
            Debug.Log($"LOOPC probe: after a click: cursor {Cursor.lockState}, CursorGate.Locked {CursorGate.Locked}");
            float y0 = fc.Yaw; GateInput.MoveDelta(new Vector2(100f, 0f)); yield return null; yield return null; yield return null;
            Debug.Log($"LOOPC probe: mouse delta 100 px: yaw {y0:0.0} -> {fc.Yaw:0.0}");
            var p0 = pl.position; yield return GateInput.HoldFor(UnityEngine.InputSystem.Key.W, 2f);
            Debug.Log($"LOOPC probe: W held 2 s: walked {Flat(pl.position - p0).magnitude:0.00} m");
            var inv = I; bool b0 = inv.PackShown; yield return GateInput.Tap(UnityEngine.InputSystem.Key.Tab); bool b1 = inv.PackShown; yield return GateInput.Tap(UnityEngine.InputSystem.Key.Tab);
            Debug.Log($"LOOPC probe: B: pack {b0} -> {b1} -> {inv.PackShown}, cursor {Cursor.lockState}");
            LoopInventory.OldBarSpawn = true; yield return DropBeat("OLD spawn (PlaceAt)", false);
            LoopInventory.OldBarSpawn = false; yield return DropBeat("NEW spawn + grace", true);
            GateInput.End(); Done();
        }
        // CAM-DROP beat: put down from the bar ten times by Q, then G (throw), then the bar key (back to the bar): the camera and the body
        // must not move (the body stands still; the camera follows it)
        static readonly System.Reflection.FieldInfo swY = typeof(ColdBody).GetField("swayYaw", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance),
            swP = typeof(ColdBody).GetField("swayPitch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        // the camera's turn and boom pose without the cold's aim sway (ColdBody adds it to Yaw / Pitch and takes it back each frame)
        static Quaternion NoSway(FollowCamera fc) { var cb = C; float y = cb && swY != null ? (float)swY.GetValue(cb) : 0f, p = cb && swP != null ? (float)swP.GetValue(cb) : 0f; return Quaternion.Euler(fc.Pitch - p, fc.Yaw - y, 0f); }
        // the camera's position with the sway's turn taken out: the boom's end turned back about the pivot by the sway (close enough)
        static Vector3 NoSwayPos(FollowCamera fc, Transform body) { var r = NoSway(fc); var back = Quaternion.Inverse(fc.transform.rotation) * (fc.transform.position - body.position); return body.position + r * back; }
        static IEnumerator DropBeat(string label, bool check)
        {
            var o = O; var fc = o.Valley.Camera; var pl = o.Valley.Player.transform; var inv = I; var rig = W; var ns = N;
            var spot = ns.Camp - ns.Upwind * 9f + Vector3.Cross(Vector3.up, ns.Upwind) * 6f; spot.y = o.Valley.Ground.SurfaceHeight(spot.x, spot.z);
            Face(spot, spot - ns.Upwind * 5f); yield return Seconds(1f);
            yield return GateInput.LookAt(fc, spot - ns.Upwind * 2.2f + Vector3.up * 0.2f);
            foreach (var key in new[] { UnityEngine.InputSystem.Key.Q, UnityEngine.InputSystem.Key.G, UnityEngine.InputSystem.Key.None })
            {
                // the bar: twelve sticks in place 1
                int place = -1;
                for (int k = 0; k < 12; k++) { var sp = Stick(pl.position + pl.right * 3f + Vector3.forward * (0.1f * k), 2f, 0.7f); yield return null; inv.Store(sp); }
                for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "stick") { place = i; break; }
                if (place < 0) { Check(false, $"{label}: no sticks on the bar"); yield break; }
                int have = inv.Inv.Slots[place].Count; // the place's stack holds what it holds: the beat drops what there is in it, up to ten
                if (inv.Inv.Selected != place) yield return GateInput.Tap(GateInput.Digit(place));
                float worstPos = 0f, worstRot = 0f, worstBody = 0f; int n = 0; string hits = "";
                // the baseline: the same 90 frames standing with the piece in the hand, no key (the cold's sway turns the view a little)
                float basePos = 0f, baseRot = 0f; { float w1 = Time.time; while (rig.Live == null && Time.time - w1 < 3f) yield return null; for (int f = 0; f < 10; f++) yield return null;
                    var bp = NoSwayPos(fc, pl); var br = NoSway(fc); for (int f = 0; f < 90; f++) { basePos = Mathf.Max(basePos, (NoSwayPos(fc, pl) - bp).magnitude); baseRot = Mathf.Max(baseRot, Quaternion.Angle(NoSway(fc), br)); yield return null; } }
                for (int i = 0; i < 10; i++)
                {
                    float w0 = Time.time; while (rig.Live == null && Time.time - w0 < 3f) yield return null; // the next from the bar in the hand
                    if (key == UnityEngine.InputSystem.Key.None && rig.Live == null) { yield return GateInput.Tap(GateInput.Digit(place)); w0 = Time.time; while (rig.Live == null && Time.time - w0 < 3f) yield return null; }
                    if (rig.Live == null) break;
                    for (int f = 0; f < 10; f++) yield return null;
                    var cp = NoSwayPos(fc, pl); var cr = NoSway(fc); float by = pl.position.y; var bxz = Flat(pl.position); var last = fc.LastHit;
                    if (key != UnityEngine.InputSystem.Key.None) yield return GateInput.Tap(key); else yield return GateInput.Tap(GateInput.Digit(place));
                    string trace = ""; float tq = Time.time;
                    for (int f = 0; f < 90; f++)
                    {
                        if (i == 0 && f % 3 == 0) trace += $" {f}:{(NoSwayPos(fc, pl) - cp).magnitude * 100f:0.0}cm/{pl.position.y - by:+0.000;-0.000}/{(fc.LastHit ? fc.LastHit.name : "-")}";
                        worstPos = Mathf.Max(worstPos, (NoSwayPos(fc, pl) - cp).magnitude); worstRot = Mathf.Max(worstRot, Quaternion.Angle(NoSway(fc), cr));
                        worstBody = Mathf.Max(worstBody, Mathf.Abs(pl.position.y - by), (Flat(pl.position) - bxz).magnitude);
                        if (fc.LastHit != last && fc.LastHit) { last = fc.LastHit; if (!hits.Contains(last.name)) hits += last.name + ";"; }
                        yield return null;
                    }
                    if (i == 0) Debug.Log($"LOOPC trace {label} {key}: dt {Time.deltaTime:0.000}{trace}");
                    n++;
                }
                string kn = key == UnityEngine.InputSystem.Key.None ? "the bar key (back to the bar)" : key == UnityEngine.InputSystem.Key.Q ? "Q (put down)" : "G (throw)";
                string what = $"{label}: {n} x {kn} from the bar ({have} sticks in the place): camera moved up to {worstPos * 100f:0.0} cm, turned up to {worstRot:0.00} deg (without the cold's sway; standing still: {basePos * 100f:0.0} cm, {baseRot:0.00} deg); body moved up to {worstBody * 100f:0.0} cm; camera cast hits [{hits}]";
                if (check) Check(n >= Mathf.Min(10, have) && n >= 4 && worstPos < basePos + 0.02f && worstRot < baseRot + 0.3f && worstBody < 0.01f, what); else Debug.Log("LOOPC measure " + what);
                if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); // hands empty
                rig.QAll(); yield return null;
            }
        }
        static string unproven = ""; // what a gate without a fault could not show; the last line then says so (the exit code stays 0: it is not a fault)
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done()
        {
            if (mouseUnproven > 0) Debug.Log($"LOOPC NOT PROVEN IN BATCH: {mouseUnproven} left mouse lines"); mouseLines = false; mouseUnproven = 0;
            afterGate?.Invoke(); afterGate = null; // JOINT-17 (the Lead 1 Jan): a gate that rewrites a scene to run in puts the file back: a check leaves no asset changed
            running = false; EditorApplication.update -= Step; GateInput.End(); LoopInventory.OldBarSpawn = false; Application.logMessageReceived -= OnLog;
            Debug.Log($"LOOPC errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            foreach (var f in fails) Debug.Log("LOOPC FAIL " + f);
            bool ok = errors == 0 && fails.Count == 0;
            Debug.Log(!ok ? "LOOPC GATE FAILED" : unproven != "" ? "LOOPC GATE UNPROVEN: no fault, but " + unproven : "LOOPC GATE PASSED"); unproven = "";
            EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 3600) { fails.Add("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("LOOPC exception " + e); fails.Add("exception"); Done(); }
        }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static void Check(bool ok, string what)
        {
            // JOINT-17 (the Lead 1 Jan): a claim only the real left mouse proves. In batch the cursor never locks, so the game does not take the button:
            // such a line reads NOT PROVEN IN BATCH, neither red nor green (the gate then ends UNPROVEN, not PASSED)
            // batch alone decides (Lead 1 Jan): Cursor.lockState can read Locked in batch while the button still never reaches the game (j17-b); home proved these lines with the real mouse (mail 20270101-080950)
            if (mouseLines && Application.isBatchMode) { mouseUnproven++; Debug.Log($"LOOPC NOT PROVEN IN BATCH (left mouse): {what} (it read {(ok ? "true" : "false")})"); if (!unproven.Contains("left mouse")) unproven += (unproven == "" ? "" : "; ") + "the left mouse lines cannot be proven in batch"; return; }
            Debug.Log($"LOOPC {(ok ? "ok" : "NOT")}: {what}"); if (!ok) fails.Add(what);
        }
        static bool mouseLines; static int mouseUnproven; static System.Action afterGate;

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

            // the general scatter (director 12-17): dead wood about the land, more under trees, bare round the fire
            {
                var sc = loop.TheScatter; int near = 0, inBare = 0; float bare = loop.settings.scatter.bareM;
                foreach (var p in rig.W.Pieces) { var m = (p.A + p.B) * 0.5f; float d = Flat(m - ns.Camp).magnitude; if (d < 20f && (p.Kind == "twig" || p.Kind == "stick" || p.Kind == "branch")) near++; }
                if (sc != null) foreach (var p in sc.Pieces) { var m = (p.A + p.B) * 0.5f; if (Flat(m - ns.Camp).magnitude < bare) inBare++; }
                Check(sc != null && sc.Made > 0 && near >= 20 && inBare == 0, $"general scatter: {(sc != null ? sc.Made : 0)} pieces laid in {(sc != null ? sc.Cells : 0)} cells ({loop.settings.scatter.openPer100:0.#}/100 m2 open, {loop.settings.scatter.underPer100:0.#} under trees, bare {bare:0.#} m round the fire); {near} twigs/sticks/branches within 20 m of the fire, {inBare} of the scatter inside the bare ring");
            }
            // 1. the start: a dying fire, hands only
            Check(ns.Settings.startKit.Count == 0 && rig.Matches == loop.settings.startMatches, $"hands only: kit [{string.Join(",", ns.Settings.startKit)}], matches {rig.Matches} (CAMP-ANYWHERE-1: the pack's {loop.settings.startMatches})");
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
            var toward = Flat(bt.At - ns.Camp).normalized; float barkR = bt.ButtCm * 0.005f;
            // the real aim/reach path (director's play 12-17): no GateTree, the gate only holds the button. Out of reach: "closer"
            var far = bt.At - toward * (3.5f + barkR); far.y = O.Valley.Ground.SurfaceHeight(far.x, far.z);
            Face(far, bt.At); yield return Seconds(0.5f);
            loop.GateHold = true; yield return Seconds(0.6f);
            Check(loop.Strikes == 0 && loop.HandHint.Contains("closer") && loop.Working == null, $"holding on a burnt tree 3.5 m off: no strike, the help line says \"{loop.HandHint}\" ({loop.HelpNow.Contains("closer")})");
            loop.GateHold = false;
            var stand = bt.At - toward * (1.5f + barkR); stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
            Face(stand, bt.At); yield return Seconds(0.5f);
            int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            float st0 = body.Stamina, tt0 = Time.time; int felledBefore = loop.BurntFelled, shakes0 = loop.Shakes; bool shotMid = false;
            loop.GateHold = true; yield return null;
            Check(loop.Working == bt, $"at 1.5 m from the bark, looking at it: the aim picks the burnt tree (reach {loop.settings.reachM:0.0} m, aim {loop.settings.aimDeg:0} deg)");
            for (float w = 0f; w < loop.settings.swingS * 1.3f; w += Time.deltaTime) yield return null;
            Check(loop.Strikes == 1 && loop.Shakes > shakes0 && loop.HandHint.Contains("1 /"), $"the first strike lands by the aim path after {loop.settings.swingS:0.0} s of holding: the trunk shakes ({loop.Shakes - shakes0}), help \"{loop.HandHint}\"");
            while (loop.BurntFelled == felledBefore && Time.time - tt0 < 90f)
            {
                if (!shotMid && loop.Strikes >= loop.FistStrikes(bt) / 2) { shotMid = true; Shot("02_breaking_burnt_tree", null, null, $"breaking a burnt tree by hand: strike {loop.Strikes} / {loop.FistStrikes(bt)}, stamina {body.Stamina:0}"); }
                yield return null;
            }
            loop.GateHold = false; loop.GateTree = null;
            float spent = st0 - body.Stamina, took = Time.time - tt0;
            Check(loop.BurntFelled > felledBefore, $"the burnt tree came down by hand: {loop.FistStrikes(bt)} strikes in {took:0.0} s, stamina {st0:0} -> {body.Stamina:0} (net of refill)");
            yield return Seconds(3f); // the fall, then the break
            var bits = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (p.Id > maxId && !p.Held) bits.Add(p);
            float longest = 0f; foreach (var p in bits) longest = Mathf.Max(longest, p.Len);
            float shortest = 9f, maxTurn = 0f; Vector3 fallDir = Vector3.zero;
            foreach (var p in bits) { shortest = Mathf.Min(shortest, p.Len); if (p.Len > 0.3f) { var d = Flat(p.B - p.A).normalized; if (fallDir == Vector3.zero) fallDir = d; else maxTurn = Mathf.Max(maxTurn, Mathf.Min(Vector3.Angle(fallDir, d), Vector3.Angle(fallDir, -d))); } }
            Check(longest >= loop.settings.wholeTreeMinM, $"TIER-0: it lies whole (no shattering): {bits.Count} pieces, {shortest:0.00}-{longest:0.00} m, up to {maxTurn:0} deg off the line");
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
            yield return StepE();
            yield return StepF();
            yield return BurnTable();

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
            var axeT = GE.Survival.Loop.LoopCraft.NewAxe(); invD.Inv.Add("axe", axeT); invD.Inv.Add("cobble", "cobble"); yield return null; bool axeKit = N.Has("axe");
            int carried = invD.Inv.CountOf("stick");
            int deaths0 = cold.Deaths; float clock0 = Time.time;
            cold.Warmth = 0f; cold.Health = 0f;
            t = Time.time; while (cold.Deaths == deaths0 && Time.time - t < 30f) yield return null;
            yield return Seconds(1.5f);
            float fromFire = Flat(O.Valley.Player.transform.position - ns.Camp).magnitude;
            Check(cold.Deaths > deaths0 && fromFire < 6f && !loop.RunOver, $"died of cold 20 m out: woke {fromFire:0.0} m from the fire, health {cold.Health:0}, warmth {cold.Warmth:0}; the run goes on");
            int nearFall = 0; foreach (var p in W.W.Pieces) if (Flat(p.Mid - away).magnitude < 2.5f) nearFall++;
            Check(carried >= 3 && invD.Inv.Total == 0 && nearFall >= carried, $"death drops the inventory where he fell: {carried} carried, {nearFall} pieces now within 2.5 m of that spot, inventory {invD.Inv.Total}");
            Shot("06_woke_by_fire", null, null, $"woke by the fire after dying of cold ({fromFire:0.0} m from it)");
            // LOOP-E: the axe went with the inventory, as a grey bundle where he fell; F takes it back
            var bun = invD.Bundles.Count > 0 ? invD.Bundles[invD.Bundles.Count - 1] : null;
            Check(axeKit && !N.Has("axe") && bun != null && bun.Things.Contains(axeT) && bun.Things.Contains("cobble") && Flat(bun.Go.position - away).magnitude < 2.5f, $"death drops the axe: a bundle where he fell ({(bun != null ? string.Join(", ", bun.Things) : "none")}), the kit has no axe");
            if (bun != null)
            {
                Face(bun.Go.position + Flat(ns.Camp - bun.Go.position).normalized * 1.2f, bun.Go.position); O.Valley.Camera.Pitch = 35f; yield return null; yield return null;
                invD.TapF(); yield return null; yield return null;
                Check(invD.Inv.CountOf("axe") == 1 && invD.Bundles.Count == 0 && N.Has("axe"), $"F on the bundle: the axe back (axes {invD.Inv.CountOf("axe")}, kit axe {N.Has("axe")})");
            }
            // R resets all: the inventory, the axe, the bench, the stones taken
            var kR = K; var oldStream = kR.Stream; O.StartOver(); t = Time.time; while (Time.time - t < 20f && (kR.Stream == oldStream || kR.Stream == null)) yield return null; yield return Seconds(1f);
            int stones = 0; foreach (var s2 in kR.Items.ByHand) if (s2) stones++;
            Check(invD.Inv.Total == 0 && !N.Has("axe") && kR.TheBench == null && H.TheSledge == null && kR.RockLeft.Count == 0 && kR.Items.Taken.Count == 0 && stones == ls0.edgeRocks + ls0.cobbles + ls0.reedTufts && invD.Bundles.Count == 0,
                $"R resets all: inventory {invD.Inv.Total}, kit axe {N.Has("axe")}, bench {(kR.TheBench == null ? "gone" : "still there")}, stones laid again {stones}, bundles {invD.Bundles.Count}");
            // CAM-DROP (director 12-17): ten puts-down from the bar by Q, G and the bar key, through the real keys; the camera and body hold
            Time.captureFramerate = 60; GateInput.Begin(); yield return null; yield return null;
            yield return DropBeat("bar drop", true);
            // the Q hint (Lead 12-17): with a stick in the hand, aimed at the fire / away, the help says which Q it is before the press
            {
                var lp = L; var invQ = I; var rq = W; var fireQ = N.Camp; var plq = O.Valley.Player.transform;
                for (int k = 0; k < 3; k++) { var sp = Stick(plq.position + plq.right * 2f + Vector3.forward * (0.1f * k), 2f, 0.7f); yield return null; invQ.Store(sp); }
                int pq = -1; for (int i = 0; i < invQ.Inv.BarSlots; i++) if (invQ.Inv.Slots[i].Id == "stick") { pq = i; break; }
                if (pq >= 0 && invQ.Inv.Selected != pq) yield return GateInput.Tap(GateInput.Digit(pq));
                float wq = Time.time; while (rq.Live == null && Time.time - wq < 3f) yield return null;
                Face(fireQ - N.Upwind * 2.2f, fireQ); O.Valley.Camera.Pitch = 35f; yield return Seconds(0.6f);
                string onFire = lp.QHint; bool feeds = lp.QFeeds; float campKw = N.CampKw();
                Face(fireQ - N.Upwind * 2.2f, fireQ - N.Upwind * 8f); O.Valley.Camera.Pitch = 35f; yield return Seconds(0.6f);
                string awayQ = lp.QHint;
                Check(rq.Live != null && (campKw <= 0f || (feeds && onFire == "hold Q: on the fire")) && awayQ == "hold Q: drop here" && Shown().Contains(awayQ),
                    $"Q hint with a stick in the hand: aimed at the fire ({campKw:0.0} kW) \"{onFire}\", aimed away \"{awayQ}\" (in the help line: {Shown().Contains(awayQ)})");
                if (invQ.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(invQ.Inv.Selected));
            }
            GateInput.End(); Time.captureFramerate = 0;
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

        // ---------------- the burn-time table (Lead 12-17, with step F: "fire size = reach" is burn time) ----------------

        // ---------------- step F: the big tree, logs, the sledge (LOOP-F) ----------------
        static LoopHaul H => Object.FindAnyObjectByType<LoopHaul>();
        public static string HaulTable = "";
        static IEnumerator StepF()
        {
            var h = H; var k = K; var inv = I; var rig = W; var ns = N; var o = O; var ls = k.settings; var axe = rig.GetComponent<WoodAxe>(); var body = B; var fire = ns.Camp;
            if (!h || h.Big.Count == 0 || k.TheBench == null || !k.TheBench.Built) { fails.Add($"LOOP-F: no big trees / bench (haul {h != null}, big {(h ? h.Big.Count : 0)}, bench {(k.TheBench != null)})"); yield break; }
            // the gate keeps the camp fire alive through this long step (two thick sticks laid on): the loop's run-over is not this step's test
            for (int i = 0; i < 2; i++) { var fd = Stick(fire + Quaternion.Euler(0f, 90f * i, 0f) * Vector3.right * 0.15f, 9f, 0.6f, 90f * i); }
            var bench = k.TheBench.At; var home = bench + Flat(fire - bench).normalized * 1.5f + Vector3.Cross(Vector3.up, Flat(fire - bench).normalized) * 1.5f;
            WoodAxe.Standing bt = null; foreach (var t in h.Big) if (bt == null || Flat(t.At - fire).magnitude < Flat(bt.At - fire).magnitude) bt = t;
            float treeM = Flat(bt.At - fire).magnitude, felt = 0f;
            Check(treeM >= 120f && treeM <= 150f && bt.ButtCm >= 30f && bt.H >= 12f, $"the big trees: {h.Big.Count}, the nearer {treeM:0} m from the fire ({bt.ButtCm:0} cm butt, {bt.H:0.0} m)");
            // bare hands refuse it
            int axeAt = -1; for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") { axeAt = i; break; }
            if (axeAt < 0) { inv.Inv.Add("axe", "axe"); for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") { axeAt = i; break; } }
            // 1. the walk out (empty)
            var toFire = Flat(fire - bt.At).normalized; var side = Vector3.Cross(Vector3.up, toFire);
            yield return WalkTo(bt.At + toFire * 1.1f, "to the big tree", 200f); var walkOut = LastRun; float walkOutDrain = LastDrain;
            Check(Flat(o.Valley.Player.transform.position - bt.At).magnitude < 3f, $"walked out to the big tree: {walkOut.Dist:0} m in {walkOut.Time:0} s ({walkOut.Dist / Mathf.Max(1f, walkOut.Time):0.00} m/s), stamina spent {walkOut.Spent:0}");
            if (Flat(o.Valley.Player.transform.position - bt.At).magnitude >= 3f) Face(bt.At + toFire * 1.1f, bt.At);
            // 2. fell it with the axe
            Face(bt.At + toFire * 1.1f, bt.At); yield return null;
            if (inv.Inv.Selected != axeAt) inv.Select(axeAt); yield return null; yield return null;
            int burnt0 = L.BurntIds.Count; float st0 = body.Stamina, stMin = body.Stamina, exT = 0f, tc = Time.time; float drain = 0f;
            axe.GateTree = bt; k.GateChop = true;
            while (!bt.Falling && Time.time - tc < 400f) { stMin = Mathf.Min(stMin, body.Stamina); if (body.Exhausted) exT += Time.deltaTime; drain += Mathf.Min(0f, C.RateNow) * Time.deltaTime; Warm(); yield return null; }
            k.GateChop = false; axe.GateTree = null; float fellS = Time.time - tc; felt = -drain;
            Check(bt.Falling && h.StrikesOn(bt) >= ls.bigFellStrikes && fellS >= 60f && fellS <= 180f, $"the big tree felled with the axe: {h.StrikesOn(bt)} strikes (bigFellStrikes {ls.bigFellStrikes}; the axe's own count {bt.Need}), {fellS:0} s of chopping, stamina {st0:0} -> lowest {stMin:0}, exhausted {exT:0} s (the rests)");
            for (float w = 0f; w < 4f; w += Time.deltaTime) { Warm(); yield return null; }
            var stem = axe.LastStem;
            Check(stem != null && rig.W.Pieces.Contains(stem) && stem.Cm >= ls.logMinCm && stem.Len >= 8f && L.BurntIds.Count == burnt0, $"it did not shatter: one stem {(stem != null ? $"{stem.Len:0.0} m, {stem.Cm:0} cm" : "none")} on the ground");
            Shot("15_big_tree_felled", bt.At + toFire * 4f + side * 6f + Vector3.up * 2.6f, stem != null ? stem.Mid : bt.At, $"the big tree ({bt.ButtCm:0} cm, {bt.H:0} m) down after {fellS:0} s of chopping: one stem, not shattered");
            // 3. cut it into logs (the axe's cut ring offered logLenM)
            int Logs(out List<WoodPiece> l) { l = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (!p.Held && h.IsLog(p) && Flat(p.Mid - bt.At).magnitude < 20f) l.Add(p); return l.Count; }
            int cuts = 0; float cutT0 = Time.time, cutSt = 0f; var cutLens = new List<float>();
            for (int guard = 0; guard < 14 && Logs(out _) < 8; guard++)
            {
                WoodPiece s2 = null; foreach (var p in rig.W.Pieces) if (!p.Held && p.Cm >= ls.logMinCm && p.Len > ls.logLenM + 0.3f && Flat(p.Mid - bt.At).magnitude < 20f && (s2 == null || p.Len > s2.Len)) s2 = p;
                if (s2 == null) break;
                var at = s2.A + (s2.B - s2.A).normalized * ls.logLenM; var ax = Flat(s2.B - s2.A).normalized; var perp = Vector3.Cross(Vector3.up, ax);
                Face(at + perp * 1.0f, at); o.Valley.Camera.Pitch = 30f; yield return null; yield return null;
                int n0 = rig.W.Pieces.Count; axe.GateTarget = s2; k.GateChop = true; float t1 = Time.time; float sA = body.StaminaSpent;
                while (rig.W.Pieces.Count == n0 && Time.time - t1 < 90f) { Warm(); yield return null; }
                k.GateChop = false; axe.GateTarget = null; cutSt += body.StaminaSpent - sA; cuts++;
                yield return null;
            }
            int nl = Logs(out var logs); foreach (var p in logs) cutLens.Add(p.Len);
            string lens = ""; foreach (var p in logs) lens += $"{p.Len:0.00}m/{p.Cm:0}cm/{p.Kg:0}kg ";
            Check(nl >= 6, $"cut into logs with the axe: {cuts} cuts in {Time.time - cutT0:0} s, {nl} logs ({lens})");
            Shot("16_logs_cut", bt.At + toFire * 3f + side * 5f + Vector3.up * 2.4f, logs.Count > 0 ? logs[logs.Count / 2].Mid : bt.At, $"the stem cut into {nl} logs of about {ls.logLenM:0.0} m");
            if (inv.Inv.Selected == axeAt) inv.Select(axeAt); yield return null; // the axe away: empty hands
            // 4. one log home by the arms (or dragged, over the hands' weight line)
            logs.Sort((a, b) => a.Kg.CompareTo(b.Kg)); var log = logs[logs.Count / 2];
            var ldir = Flat(log.B - log.A).normalized; var lp = Vector3.Cross(Vector3.up, ldir);
            Face(log.Mid + lp * 0.9f, log.Mid); o.Valley.Camera.Pitch = 35f; yield return null; yield return null;
            Debug.Log($"LOOPC F on a log: aiming at log id {log.Id}; F would take: {inv.AimNote()}");
            int bagBefore = inv.Inv.Total; inv.TapF(); yield return null; yield return null;
            bool dragged = rig.Dragged == log, inArms = rig.Hands.Contains(log);
            Check((dragged || inArms) && inv.Inv.Total == bagBefore && h.NoRun, $"F on a log ({log.Kg:0} kg, {log.Cm:0} cm, {log.Len:0.0} m): {(dragged ? "dragged by one end (over the hands' line)" : inArms ? "in the arms, alone" : "NOT taken")}, inventory {bagBefore} -> {inv.Inv.Total}; NoRun {h.NoRun} (log in hands {(h.LogInHands != null)}, hands {rig.Hands.Count}, live {(rig.Live != null ? rig.Live.Kind : "none")})");
            yield return WalkTo(home, "a log home", 400f); var armHome = LastRun; float armDrain = LastDrain;
            Debug.Log($"LOOPC log home: after the walk the log is {(rig.Hands.Contains(log) ? "in the arms" : rig.Dragged == log ? "dragged" : "NOT held")}, {Flat(log.Mid - o.Valley.Player.transform.position).magnitude:0.0} m from him, held flag {log.Held}, hands {rig.Hands.Count}");
            Shot("17_log_home", home + side * 3f + Vector3.up * 2f - toFire * 2f, o.Valley.Player.transform.position + Vector3.up * 0.6f, $"a log home {(dragged ? "dragged" : "in the arms")}: {armHome.Dist:0} m in {armHome.Time:0} s");
            if (rig.Dragged == log) rig.FTap(); else rig.QAll(); yield return Seconds(1f);
            Check(Flat(log.Mid - bench).magnitude <= ls.benchLogReachM && armHome.Dist > 100f, $"the log home by {(dragged ? "drag" : "arms")}: {armHome.Dist:0} m in {armHome.Time:0} s ({armHome.Dist / Mathf.Max(1f, armHome.Time):0.00} m/s), stamina spent {armHome.Spent:0}, lowest {armHome.MinStamina:0}; it lies {Flat(log.Mid - bench).magnitude:0.0} m from the bench");
            // the walk back out, empty (the arm trip's second half)
            yield return WalkTo(bt.At + toFire * 3f, "back out for the next log", 200f); var armBack = LastRun; float backDrain = LastDrain;
            // 5. the other three logs for the sledge: the gate lays them by the bench (the same trip three more times; measured once above)
            int moved = 0; foreach (var p in logs) { if (p == log || moved >= ls.sledgeLogs - 1) continue; var at = bench + Quaternion.Euler(0f, 40f * moved, 0f) * Vector3.right * 2.2f; rig.PlaceAt(p, at, Vector3.forward); moved++; }
            Face(bench + Flat(fire - bench).normalized * 2f, bench); yield return null;
            int reeds0 = inv.Inv.CountOf("reeds"), byBench0 = k.LogsByBench().Count;
            Check(byBench0 >= ls.sledgeLogs && reeds0 >= ls.sledgeCord && k.SledgeReady, $"by the bench: {byBench0} logs (one carried, {moved} laid there by the gate), reeds {reeds0}: the sledge line is live");
            // 6. the bench: the sledge
            o.Valley.Camera.Pitch = 30f; yield return null; inv.TapF(); yield return null; yield return null;
            Check(k.ListShown && k.BenchList().Contains("READY"), $"F on the bench: {k.BenchList().Replace("\n", " | ")}");
            var uiCam = new GameObject("still UI camera").AddComponent<Camera>(); uiCam.enabled = false; uiCam.cullingMask = 1 << 5; uiCam.clearFlags = CameraClearFlags.Nothing;
            uiCam.nearClipPlane = 0.1f; LoopInventory.StillCam = uiCam; LoopInventory.StillMode = true; uiShotCam = uiCam; yield return null;
            var pl = o.Valley.Player.transform; Vector3 StillAt() => pl.position + pl.right * 1.6f + pl.forward * 1.3f + Vector3.up * 1.4f; Vector3 StillLook() => pl.position + Vector3.up * 1.1f + pl.forward * 0.2f;
            Shot("18_bench_sledge_ready", StillAt(), StillLook(), "F on the bench: 4 logs by it and 6 reeds: the sledge line is live (click it)");
            bool made = k.MakeSledge(); yield return null; yield return null; // the list's click calls this
            var sl = h.TheSledge;
            Check(made && sl != null && k.LogsByBench().Count == byBench0 - ls.sledgeLogs && inv.Inv.CountOf("reeds") == reeds0 - ls.sledgeCord && k.BenchList().Contains("nothing more yet"),
                $"the sledge made beside the bench ({(sl != null ? Flat(sl.At - bench).magnitude : -1f):0.0} m off): logs by the bench {byBench0} -> {k.LogsByBench().Count}, reeds {reeds0} -> {inv.Inv.CountOf("reeds")}; the list: nothing more yet");
            Shot("19_sledge_made", bench + side * 3.5f + Vector3.up * 2.2f + toFire * 2.5f, bench + Vector3.up * 0.3f, "the sledge (grey), made beside the bench");
            inv.TapF(); yield return null;
            LoopInventory.StillMode = false; LoopInventory.StillCam = null; uiShotCam = null; Object.DestroyImmediate(uiCam.gameObject);
            if (sl == null) yield break;
            // 7. the rope; out to the logs with the empty sledge
            var sf = Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.forward;
            Face(sl.Front.position + sf * 1.0f, sl.At); o.Valley.Camera.Pitch = 25f; yield return null; yield return null;
            inv.TapF(); yield return null;
            Check(h.Roped && h.NoRun, "F on the sledge's front: the rope in the hand (no run)");
            yield return WalkTo(bt.At + toFire * 5f, "the sledge out", 300f); var slOut = LastRun; float slOutDrain = LastDrain;
            Check(Flat(sl.At - o.Valley.Player.transform.position).magnitude < ls.ropeM + 1.5f && sl.TravelM > 100f, $"the empty sledge pulled out: {slOut.Dist:0} m in {slOut.Time:0} s, stamina spent {slOut.Spent:0}; it followed {sl.TravelM:0} m on the rope");
            inv.TapF(); yield return null; Check(!h.Roped, "F: let the rope go");
            // 8. four logs on it
            int laid = 0;
            for (int guard = 0; guard < 10 && sl.Load.Count < ls.sledgeCap; guard++)
            {
                Logs(out var left); left.RemoveAll(p => p.Carried || p.Held); if (left.Count == 0) break;
                left.Sort((a, b) => Flat(a.Mid - sl.At).magnitude.CompareTo(Flat(b.Mid - sl.At).magnitude)); var lg = left[0];
                var d2 = Vector3.Cross(Vector3.up, Flat(lg.B - lg.A).normalized);
                Face(lg.Mid + d2 * 0.9f, lg.Mid); o.Valley.Camera.Pitch = 35f; yield return null; yield return null;
                inv.TapF(); yield return null; yield return null;
                if (rig.Dragged != lg && !rig.Hands.Contains(lg)) { Debug.Log($"LOOPC F: could not take log #{lg.Id}"); continue; }
                var sledgeSide = sl.At + Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.right * 1.6f;
                yield return WalkTo(sledgeSide, "a log to the sledge", 40f);
                Face(sledgeSide, sl.At); o.Valley.Camera.Pitch = 30f; yield return null; yield return null;
                inv.TapF(); yield return null; if (sl.Load.Count > laid) laid = sl.Load.Count;
            }
            Check(sl.Load.Count == ls.sledgeCap, $"F with a log at the sledge: laid on ({sl.Load.Count} / {ls.sledgeCap}, {h.LoadKg:0} kg)");
            // 9. home with four logs in one trip
            sf = Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.forward; Face(sl.Front.position + sf * 1.0f, sl.At); o.Valley.Camera.Pitch = 25f; yield return null; yield return null;
            inv.TapF(); yield return null;
            Shot("20_sledge_loaded", sl.At + Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.right * 3.2f + Vector3.up * 2.0f - sf * 1.5f, sl.At + sf * 1.5f + Vector3.up * 0.3f, $"the sledge with {sl.Load.Count} logs ({h.LoadKg:0} kg), the rope in his hand");
            float pullSum = 0f; int pullN = 0; var hrun = O.Move.Drive("four logs home on the sledge", new[] { home }, false, 600f); float slDrain = 0f;
            while (!hrun.Done) { pullSum += h.PullKg; pullN++; slDrain += Mathf.Min(0f, C.RateNow) * Time.deltaTime; Warm(); yield return null; }
            O.Move.StopDriving(); yield return null; var slHome = hrun; slDrain = -slDrain;
            Check(h.Roped && Flat(sl.At - home).magnitude < 6f && sl.Load.Count == ls.sledgeCap, $"four logs home on the sledge in one trip: {slHome.Dist:0} m in {slHome.Time:0} s ({slHome.Dist / Mathf.Max(1f, slHome.Time):0.00} m/s), stamina spent {slHome.Spent:0}, lowest {slHome.MinStamina:0}, pull {pullSum / Mathf.Max(1, pullN):0} kg on the walker");
            inv.TapF(); yield return null;
            Shot("21_sledge_home", sl.At + Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.right * 3.5f + Vector3.up * 2.2f + sf * 2.5f, sl.At + Vector3.up * 0.3f, "home: the sledge and its four logs by the camp");
            // one off at home (F on its back with empty hands)
            var back = sl.At - sf * 2.0f; Face(back, sl.At); o.Valley.Camera.Pitch = 30f; yield return null; yield return null; inv.TapF(); yield return null;
            Check(sl.Load.Count == ls.sledgeCap - 1, $"F on the sledge's back: one log off beside it ({sl.Load.Count} left)");
            // the table: four logs by the arms (one trip measured, x4) against the sledge (one trip)
            float armT = walkOut.Time + 4f * armHome.Time + 3f * armBack.Time, armS = walkOut.Spent + 4f * armHome.Spent + 3f * armBack.Spent, armW = walkOutDrain + 4f * armDrain + 3f * backDrain;
            float slT = walkOut.Time + slOut.Time + slHome.Time, slS = walkOut.Spent + slOut.Spent + slHome.Spent, slW = walkOutDrain + slOutDrain + slDrain;
            HaulTable = $"the big tree {treeM:0} m from the fire; walk {walkOut.Dist / Mathf.Max(1f, walkOut.Time):0.00} m/s empty\n" +
                "| leg | distance | time | stamina spent | lowest stamina | warmth it costs (held in the gate) |\n|---|---|---|---|---|---|\n" +
                $"| out, empty hands | {walkOut.Dist:0} m | {walkOut.Time:0} s | {walkOut.Spent:0} | {walkOut.MinStamina:0} | {walkOutDrain:0} |\n" +
                $"| home with 1 log ({log.Kg:0} kg, {(dragged ? "dragged" : "arms")}) | {armHome.Dist:0} m | {armHome.Time:0} s | {armHome.Spent:0} | {armHome.MinStamina:0} | {armDrain:0} |\n" +
                $"| back out, empty | {armBack.Dist:0} m | {armBack.Time:0} s | {armBack.Spent:0} | {armBack.MinStamina:0} | {backDrain:0} |\n" +
                $"| out with the empty sledge | {slOut.Dist:0} m | {slOut.Time:0} s | {slOut.Spent:0} | {slOut.MinStamina:0} | {slOutDrain:0} |\n" +
                $"| home with the sledge, 4 logs ({h.LoadKg + log.Kg:0} kg) | {slHome.Dist:0} m | {slHome.Time:0} s | {slHome.Spent:0} | {slHome.MinStamina:0} | {slDrain:0} |\n\n" +
                "| 4 logs home | time | stamina spent | warmth it costs |\n|---|---|---|---|\n" +
                $"| by arms: out + 4 x home + 3 x back | {armT / 60f:0.0} min | {armS:0} | {armW:0} |\n" +
                $"| by sledge (once made): out + out with the sledge + home | {slT / 60f:0.0} min | {slS:0} | {slW:0} |\n\n" +
                $"felling: {fellS:0} s of chopping, {h.StrikesOn(bt)} strikes, warmth it costs {felt:0}; cutting: {cuts} cuts";
            File.WriteAllText(Out + "haul.md", HaulTable); Debug.Log("LOOPC F haul table:\n" + HaulTable);
            Check(slT < armT, $"the sledge beats the arms for 4 logs: {slT / 60f:0.0} min against {armT / 60f:0.0} min");
            Face(fire - ns.Upwind * 3f, fire); o.Valley.Camera.Pitch = 12f;
        }

        // ---------------- step E: the stones, the axe, the bench (LOOP-E) ----------------
        static LoopCraft K => Object.FindAnyObjectByType<LoopCraft>();
        static void Warm() { var c = C; c.Warmth = 100f; c.Health = 100f; } // the beats away from the fire are not about the cold
        static IEnumerator WalkTo(Vector3 to, string name, float maxS = 120f)
        {
            var run = O.Move.Drive(name, new[] { to }, false, maxS); float drain = 0f;
            var pl = O.Valley.Player.transform; float nextLog = Time.time + 10f; var lastP = pl.position;
            while (!run.Done)
            {
                drain += Mathf.Min(0f, C.RateNow) * Time.deltaTime; Warm();
                if (Time.time >= nextLog) // LOOP-F diagnosis: where the walk is and what is in front of him
                {
                    nextLog = Time.time + 10f; var fwd = Flat(to - pl.position).normalized; string ahead = "nothing";
                    if (Physics.SphereCast(pl.position + Vector3.up * 0.9f, 0.3f, fwd, out var hit, 2f, ~0, QueryTriggerInteraction.Ignore)) ahead = $"{hit.collider.name} ({hit.distance:0.0} m, layer {LayerMask.LayerToName(hit.collider.gameObject.layer)})";
                    Debug.Log($"LOOPC walk '{name}': at {pl.position.x:0.0},{pl.position.y:0.0},{pl.position.z:0.0}, {Flat(to - pl.position).magnitude:0.0} m to go, moved {Flat(pl.position - lastP).magnitude:0.0} m in 10 s, ahead: {ahead}, stamina {B.Stamina:0}, exhausted {B.Exhausted}");
                    lastP = pl.position;
                }
                yield return null;
            }
            O.Move.StopDriving(); LastRun = run; LastDrain = -drain; yield return null;
        }
        static MoveRig.Run LastRun; static float LastDrain; // the last walk: its time, distance, stamina spent; the warmth it would have cost
        static IEnumerator StepE()
        {
            var k = K; var inv = I; var rig = W; var ns = N; var o = O; var ls = k ? k.settings : null; var axe = rig.GetComponent<WoodAxe>();
            if (!k || !k.Items || k.Stream == null) { fails.Add($"LOOP-E: no craft/items/stream (craft {k != null}, items {(k ? k.Items != null : false)}, stream {(k ? k.Stream != null : false)})"); yield break; }
            var items = k.Items; var fire = ns.Camp;
            ItemThing Nearest(string id, Vector3 from) { ItemThing b = null; float bd = float.MaxValue; foreach (var t in items.ByHand) if (t && t.Id == id) { float d = Flat(t.transform.position - from).magnitude; if (d < bd) { bd = d; b = t; } } return b; }
            // 1. the walk to the stones (the walker's own autopilot, walk speed)
            Face(fire - ns.Upwind * 2.5f, k.StreamAt); yield return null;
            var cob = Nearest("cobble", fire); var startP = o.Valley.Player.transform.position;
            var stand = cob.transform.position + Flat(fire - cob.transform.position).normalized * 1.3f;
            float t0 = Time.time; yield return WalkTo(stand, "to the stones"); float walkS = Time.time - t0;
            float walked = Flat(o.Valley.Player.transform.position - startP).magnitude, streamM = Flat(k.StreamAt - fire).magnitude;
            WalkMs = walked / Mathf.Max(0.1f, walkS);
            Check(streamM >= 60f && streamM <= 80f && Flat(o.Valley.Player.transform.position - stand).magnitude < 1.5f, $"the walk to the stones: the stream {streamM:0} m from the fire, walked {walked:0} m in {walkS:0} s ({WalkMs:0.00} m/s)");
            // 2. (TIER-0: no flake: the edge rocks are not struck)
            var toFire = Flat(fire - k.StreamAt).normalized;
            Shot("09_stones_edge_rock", k.StreamAt + toFire * 11f + ns.Upwind * 5f + Vector3.up * 3.2f, k.StreamAt + toFire * 2f, "the stones: the frozen stream stand-in (grey ice), edge rocks on its line, cobbles on the bar");
            // 3. a cobble (the ItemsRig F path)
            cob = Nearest("cobble", o.Valley.Player.transform.position);
            Face(cob.transform.position + Flat(fire - cob.transform.position).normalized * 1.0f, cob.transform.position); o.Valley.Camera.Pitch = 35f; yield return null; yield return null;
            int taken0 = items.TakenCount; inv.TapF(); yield return null;
            Check(inv.Inv.CountOf("cobble") == 1 && items.TakenCount > taken0 && !items.ByHand.Contains(cob), $"F on a cobble: into the inventory by the items' own F path (cobbles {inv.Inv.CountOf("cobble")}, items taken {items.TakenCount})");
            // 4. (TIER-0: no flakes)
            // 5. reeds stay reeds (cord for the sledge)
            for (int r = 0; r < ls.reedTufts; r++) // every tuft (the sledge's cord)
            {
                var reed = Nearest("reeds", o.Valley.Player.transform.position); if (!reed) break;
                Face(reed.transform.position + Flat(fire - reed.transform.position).normalized * 1.0f, reed.transform.position); o.Valley.Camera.Pitch = 35f; yield return null; yield return null; inv.TapF(); yield return null;
            }
            Check(inv.Inv.CountOf("reeds") >= 1 && inv.Inv.CountOf("kindling") == 0, $"F on reeds: stored as reeds ({inv.Inv.CountOf("reeds")}), not kindling");
            // 6. by hand: the axe (a stick + a stone), onto the first free bar place
            if (inv.Inv.CountOf("stick") < ls.axeSticks) for (int i = 0; i < ls.axeSticks; i++) { var sp = Stick(o.Valley.Player.transform.position + Vector3.right * 0.6f, 2f, 0.6f); yield return null; inv.Store(sp); }
            int firstFree = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Empty) { firstFree = i; break; }
            int sticks0 = inv.Inv.CountOf("stick"), flakes0 = inv.Inv.CountOf("cobble");
            var uiCam = new GameObject("still UI camera").AddComponent<Camera>(); uiCam.enabled = false; uiCam.cullingMask = 1 << 5; uiCam.clearFlags = CameraClearFlags.Nothing;
            uiCam.nearClipPlane = 0.1f; LoopInventory.StillCam = uiCam; LoopInventory.StillMode = true; uiShotCam = uiCam;
            inv.PackShown = true; yield return null; yield return null;
            var pl = o.Valley.Player.transform; Vector3 StillAt() => pl.position + pl.right * 1.6f + pl.forward * 1.3f + Vector3.up * 1.4f; Vector3 StillLook() => pl.position + Vector3.up * 1.1f + pl.forward * 0.2f;
            Check(k.CanAxe, $"by hand: the axe line is lit ({k.AxeNeeds})");
            Shot("10_by_hand_list", StillAt(), StillLook(), $"Tab: the pack with BY HAND: the axe ({k.AxeNeeds}) lit, the bench");
            inv.ByHand(0); yield return null; yield return null;
            int axeAt = -1; for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") { axeAt = i; break; }
            Check(axeAt == firstFree && axeAt >= 0 && axeAt < inv.Inv.BarSlots && inv.Inv.CountOf("stick") == sticks0 - ls.axeSticks && inv.Inv.CountOf("cobble") == flakes0 - ls.axeStones && ns.Has("axe") && inv.Inv.WornAt(axeAt) != null && inv.Inv.WornAt(axeAt).Full && !k.CanAxe == (inv.Inv.CountOf("cobble") < ls.axeStones || inv.Inv.CountOf("stick") < ls.axeSticks),
                $"made the axe: place {axeAt + 1} (first free bar place {firstFree + 1}), sticks {sticks0} -> {inv.Inv.CountOf("stick")}, stones {flakes0} -> {inv.Inv.CountOf("cobble")}, kit has axe {ns.Has("axe")}");
            inv.PackShown = false; yield return null;
            // back to the fire
            yield return WalkTo(fire - ns.Upwind * 4f, "back to the fire");
            // 7. fell a thin dead tree with the axe, by the axe's own numbers
            WoodAxe.Standing thin = null; foreach (var t in axe.Trees) if (!t.Burnt && !t.Falling && t.Swings == 0 && (thin == null || t.ButtCm < thin.ButtCm) && Flat(t.At - fire).magnitude < 60f) thin = t;
            if (thin == null) { fails.Add("LOOP-E: no thin dead tree standing"); }
            else
            {
                Face(thin.At + Flat(fire - thin.At).normalized * 1.0f, thin.At); yield return null;
                inv.Select(axeAt); yield return null; yield return null;
                Check(k.AxeInHand && o.Dig.Tool == GE.Survival.Dig2.Dig2Tool.Axe, $"the axe's bar key: the axe in the hand (dig tool {o.Dig.Tool}, stowed {o.Dig.Stowed})");
                Shot("11_axe_in_hand", StillAt(), StillLook(), "the axe made by hand, in the hand from its bar place");
                axe.GateTree = thin; k.GateChop = true; int need = thin.Need; float tc = Time.time;
                while (!thin.Falling && Time.time - tc < 90f) { Warm(); yield return null; }
                k.GateChop = false; axe.GateTree = null; int swung = thin.Swings;
                Check(thin.Falling, $"a thin dead tree ({thin.ButtCm:0} cm butt, {thin.H:0.0} m) felled with the axe: {swung} strikes, the axe's own need {need}, {Time.time - tc:0} s");
                yield return Seconds(3f);
            }
            // 8. a burnt tree with the axe: Night1's own numbers (TIER-0: no burnt override)
            WoodAxe.Standing bt = null; foreach (var t in L.Burnt) if (!t.Falling) { bt = t; break; }
            if (bt == null) Debug.Log("LOOPC E: no burnt tree left standing for the axe beat");
            else
            {
                Face(bt.At + Flat(fire - bt.At).normalized * 1.0f, bt.At); yield return null;
                int needB = WoodCut.FellSwings(axe.Cut, bt.ButtCm * 0.01f); int sw0 = axe.SwingsFell, felled0 = L.BurntFelled;
                axe.GateTree = bt; k.GateChop = true; float tc = Time.time;
                while (!bt.Falling && Time.time - tc < 60f) { Warm(); yield return null; }
                k.GateChop = false; axe.GateTree = null; int strikes = axe.SwingsFell - sw0;
                Check(bt.Falling && L.BurntFelled > felled0, $"a burnt tree ({bt.ButtCm:0} cm) with the axe: down in {strikes} strikes (its need {bt.Need}; by the cut table {needB})");
                yield return Seconds(4f);
                int bpieces = 0; foreach (var p in rig.W.Pieces) if (L.BurntIds.Contains(p.Id)) bpieces++;
                Check(bpieces > 0, $"it lies in {bpieces} burnt pieces (marked burnt: the bench refuses them)");
            }
            inv.Select(axeAt); yield return null; // the axe back in its place
            // 9. the bench: a ghost at the aim point, F sets it, thin dead wood carried to it
            var benchFrom = fire - ns.Upwind * 4f + Vector3.Cross(Vector3.up, ns.Upwind) * 4f; Face(benchFrom, benchFrom + Vector3.Cross(Vector3.up, ns.Upwind) * 3f); yield return null;
            inv.PackShown = true; yield return null; inv.ByHand(1); yield return null; yield return null;
            Check(k.PlacingBench && k.TheBench != null && !inv.PackShown, "by hand: the bench line -> a ghost at the aim point");
            inv.TapF(); yield return null;
            var b = k.TheBench;
            Check(!k.PlacingBench && b != null && !b.Built && Flat(b.At - o.Valley.Player.transform.position).magnitude > 2f, $"F: the ghost set {Flat(b.At - o.Valley.Player.transform.position).magnitude:0.0} m ahead");
            Vector3 benchStand = b.At - Flat(b.At - o.Valley.Player.transform.position).normalized * 1.6f;
            // a short piece and a burnt piece are refused, with the reason in the help line
            var shortP = Stick(benchStand + Vector3.Cross(Vector3.up, ns.Upwind) * 0.5f, 6f, 0.4f); yield return null; yield return null;
            rig.TakeIntoHand(shortP); Face(benchStand, b.At); o.Valley.Camera.Pitch = 30f; yield return null; yield return null;
            inv.TapF(); yield return null;
            Check(b.Filled == 0 && k.Hint.Contains("short"), $"a 0.4 m piece at the bench: refused (\"{k.Hint}\")");
            rig.QAll(); yield return Seconds(0.5f);
            WoodPiece burntP = null; foreach (var p in rig.W.Pieces) if (L.BurntIds.Contains(p.Id) && !p.AnyHot && !p.Held && p.Cm >= ls.benchPieceCm.x && p.Cm <= ls.benchPieceCm.y && p.Len >= ls.benchPieceMinLenM && ArmfulSettings.KgOf(p) < 12f) { burntP = p; break; }
            if (burntP != null)
            {
                rig.PlaceAt(burntP, benchStand + Vector3.Cross(Vector3.up, ns.Upwind) * 0.6f, Vector3.right); yield return null; yield return null;
                if (rig.TakeIntoHand(burntP)) { Face(benchStand, b.At); o.Valley.Camera.Pitch = 30f; yield return null; inv.TapF(); yield return null; Check(b.Filled == 0 && k.Hint.Contains("burnt"), $"a burnt piece at the bench: refused (\"{k.Hint}\")"); rig.QAll(); yield return Seconds(0.5f); }
            }
            int fills = 0;
            for (int i = 0; i < ls.benchPieces; i++)
            {
                // a cold dead piece lying 3 m off; he takes it into the hands, walks it to the bench, F on the ghost
                var lie = benchStand - Flat(b.At - benchStand).normalized * 3f + Vector3.Cross(Vector3.up, ns.Upwind) * (0.3f * (i - 4));
                var piece = Stick(lie, Mathf.Lerp(ls.benchPieceCm.x + 1f, 8f, i / 8f), 1.0f, 90f); yield return null;
                Face(lie + Flat(benchStand - lie).normalized * 0.8f, lie); yield return null; yield return null;
                rig.TakeIntoHand(piece); yield return null;
                yield return WalkTo(benchStand, "to the bench", 20f);
                Face(benchStand, b.At); o.Valley.Camera.Pitch = 30f; yield return null; yield return null;
                if (i == ls.benchPieces / 2 - 1) { o.Valley.Camera.Pitch = 12f; yield return null; yield return null; yield return null; }
                if (i == ls.benchPieces / 2 - 1) Shot("12_bench_ghost_carrying", benchStand + Vector3.Cross(Vector3.up, ns.Upwind) * 3.2f + Vector3.up * 2.0f - Flat(b.At - benchStand).normalized * 2.0f, b.At + Vector3.up * 0.3f, $"the bench ghost: a piece of thin dead wood carried to it ({b.Filled} / {ls.benchPieces} set)");
                o.Valley.Camera.Pitch = 30f; yield return null;
                inv.TapF(); yield return null; if (b.Filled > fills) fills = b.Filled;
            }
            Check(b.Built && fills == ls.benchPieces, $"the bench built from {fills} pieces of thin dead wood carried to it (benchPieces {ls.benchPieces})");
            // 10. F on the bench: the sledge's needs only
            inv.TapF(); yield return null; yield return null;
            var list = k.TheBench != null && k.TheBench.Built ? k.BenchList() : "";
            Check(k.ListShown && list.Contains("SLEDGE") && list.Contains($"/ {ls.sledgeLogs}") && list.Contains($"{inv.Inv.CountOf("reeds")} / {ls.sledgeCord}") && !list.Contains("AXE"), $"F on the bench: the list shows only the sledge: {list.Replace("\n", " | ")}");
            Shot("13_bench_list_sledge", StillAt(), StillLook(), "F on the bench: the next tier only, the SLEDGE, and what it needs");
            inv.TapF(); yield return null;
            Check(!k.ListShown, "F again closes the list");
            Shot("14_bench_built", b.At + Vector3.Cross(Vector3.up, ns.Upwind) * 2.4f + Vector3.up * 1.5f - Flat(b.At - benchStand).normalized * 1.0f, b.At + Vector3.up * 0.3f, "the bench, built where it was set (fixed, not carried)");
            LoopInventory.StillMode = false; LoopInventory.StillCam = null; uiShotCam = null; Object.DestroyImmediate(uiCam.gameObject);
            yield return ReachProof();
            Face(fire - ns.Upwind * 3f, fire); o.Valley.Camera.Pitch = 12f;
        }
        public static float WalkMs = 2.2f;

        // FIRE SIZE = REACH (Lead step E, 4): at 5, 25 and 60 kW, the warm radius (where his warmth stops falling, standing) and how far past
        // it he can walk out and back before the cold takes him (full warmth and health at the start, walking both ways at the measured
        // walk speed). The live model: the snow's own reading (air, wind, shelter) with the fire's heat put in by the fire rig's own law
        // (feltCPerKw kW / d^2, the felt cap, the wind's strip), and ColdBody's own rate and health numbers.
        static IEnumerator ReachProof()
        {
            var ns = N; var rig = W; var cold = C; var snow = O.Snow; var fire = ns.Camp;
            var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var view = typeof(WoodFireRig).GetField("view", bf)?.GetValue(rig) as FireSceneSettings; float cap = view ? view.feltFireMaxC : 35f;
            var windKeep = typeof(WoodFireRig).GetMethod("WindKeep", bf);
            float perKw = rig.W.Set.feltCPerKw;
            var hook = snow.ExtraHeat; float kwNow = ns.CampKw();
            // the camp fire's own heat field (its groups, flame caps, feltCPerKw kW / d^2) scaled to `kw` (the law is linear in kW under the cap)
            System.Func<Vector3, float> Law(float kw) => chest => { float wk = windKeep != null ? (float)windKeep.Invoke(rig, new object[] { chest }) : 1f; return FireRig.FeltCap(rig.W.FeltC(chest) * kw / Mathf.Max(0.1f, kwNow), cap) * wk; };
            // the law against the live fire (the camp fire now: its own groups, flame caps)
            var lee = -ns.Upwind; string spot = ""; float worst = 0f;
            foreach (float d in new[] { 2f, 4f }) { var c = fire + lee * d; c.y = O.Valley.Ground.SurfaceHeight(c.x, c.z) + 1.2f; float a = hook(c), b = Law(kwNow)(c); worst = Mathf.Max(worst, Mathf.Abs(a - b)); spot += $"{d:0} m lee: live {a:0.0} C, law {b:0.0} C; "; }
            Check(worst < 0.2f, $"the reach law matches the live fire's heat at its own kW ({spot})");
            Debug.Log($"LOOPC E reach: the law against the live camp fire ({kwNow:0.0} kW): {spot}");
            var cs = cold.Cold; float light = O.Clock != null ? O.Clock.Light : 1f; var wk2 = snow.Weather.Kind; float sun = wk2 == WeatherKind.Blizzard ? 0.2f : wk2 == WeatherKind.Snowfall ? 0.5f : 1f;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"| fire kW | warm radius (lee / crosswind) | out-and-back past it, walking | furthest from the fire | rewarm 0 -> 100 standing 1.2 m lee |");
            sb.AppendLine("|---|---|---|---|---|");
            var cross = Vector3.Cross(Vector3.up, ns.Upwind).normalized;
            foreach (float kw in ls0.reachKw)
            {
                snow.ExtraHeat = Law(kw);
                float Rate(Vector3 feet, bool walking, out float heat)
                {
                    var r = snow.ReadingAt(feet); heat = r.HeatC;
                    if (cs.zeroRule) return GE.Survival.Fire.Cold.ZeroRate(cs, r.FeltC);
                    float eff = GE.Survival.Fire.Cold.Effective(cs, r.FeltC, light, sun, walking, false);
                    return cs.healthOn ? GE.Survival.Fire.Cold.Rate(cs, eff, false, false, r.HeatC) : GE.Survival.Fire.Cold.Rate(cs, eff);
                }
                Vector3 At(Vector3 dir, float d) { var p = fire + dir * d; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
                float Radius(Vector3 dir) { float last = 0f; for (float d = 0.6f; d < 80f; d += 0.1f) { if (Rate(At(dir, d), false, out _) >= 0f) last = d; else if (d > last + 1f) break; } return last; }
                float rLee = Radius(lee), rX = Radius(cross);
                // out along the lee line from the warm radius and back at walk speed: the furthest turn point he comes back from alive
                bool Back(float turn)
                {
                    float w = 100f, h = 100f, dt = 0.1f, pos = rLee; bool outward = true;
                    for (int i = 0; i < 20000; i++)
                    {
                        pos += (outward ? 1f : -1f) * WalkMs * dt; if (outward && pos >= rLee + turn) outward = false; if (!outward && pos <= rLee) return true;
                        float rt = Rate(At(lee, pos), true, out _); float hr = cs.healthOn ? GE.Survival.Fire.Cold.HealthRate(cs, w, rt) : 0f;
                        w = Mathf.Clamp(w + rt * dt, 0f, 100f); h = Mathf.Clamp(h + hr * dt, 0f, 100f); if (cs.healthOn ? h <= 0f : w <= 0f) return false;
                    }
                    return false;
                }
                float lo = 0f, hi = 600f; if (Back(hi)) lo = hi; else for (int it = 0; it < 22; it++) { float m = (lo + hi) * 0.5f; if (Back(m)) lo = m; else hi = m; }
                Reach.Add((kw, rLee, rX, lo));
                float rw = Rate(At(lee, 1.2f), false, out float h12), rewarm = 0f; { float w = 0f; while (w < 100f && rewarm < 3600f) { w += Rate(At(lee, 1.2f), false, out _) * 0.5f; rewarm += 0.5f; if (rw <= 0f) { rewarm = -1f; break; } } }
                sb.AppendLine($"| {kw:0} | {rLee:0.0} m / {rX:0.0} m | {lo:0} m out ({2f * lo / WalkMs:0} s there and back) | {rLee + lo:0} m | {(rewarm < 0f ? "never (losing)" : rewarm >= 3600f ? "> 1 h" : $"{rewarm:0} s")} (fire heat {h12:0.0} C) |");
                yield return null;
            }
            snow.ExtraHeat = hook;
            ReachTable = $"air {snow.AirC:0.0} C, wind {snow.Weather.WindMs:0.0} m/s ({wk2}), light {light:0.00}; walk {WalkMs:0.00} m/s (measured on the walk to the stones); felt fire law: {perKw} C a kW at 1 m, cap {cap} C, the wind's strip\n" + sb +
                $"\nThe law against the live camp fire ({kwNow:0.0} kW): {spot}";
            Debug.Log("LOOPC E reach table:\n" + ReachTable); File.WriteAllText(Out + "reach.md", ReachTable);
            bool grows = Reach.Count == 3 && Reach[0].lee < Reach[1].lee && Reach[1].lee < Reach[2].lee && Reach[0].far < Reach[2].far;
            Check(grows, $"fire size = reach: the warm radius {Reach[0].lee:0.0} / {Reach[1].lee:0.0} / {Reach[2].lee:0.0} m and the furthest out and back {Reach[0].lee + Reach[0].far:0} / {Reach[1].lee + Reach[1].far:0} / {Reach[2].lee + Reach[2].far:0} m at 5 / 25 / 60 kW");
        }
        static LoopSettings ls0 => K.settings;
        public static readonly List<(float kw, float lee, float cross, float far)> Reach = new List<(float, float, float, float)>();
        public static string ReachTable = "";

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
            // no graphics card in this run (-nographics): nothing to draw, and Render would crash
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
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
