using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.LoopScene.EditorTools
{
    // LIGHT-OFF-1: the menu's own start on seed 1, night. U does nothing before the box lamp (no light, no word, no sound, no play log line), a burning stick held
    // in the hand gives light, the box opens with F and gives no lamp, and U is silent after it too. With -hlOn (and a -mySwitches file that turns light.hand_from_start
    // and light.box_lamp on) both old lights must be found by the same looks: they can fail.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.HandLightGate.RunAndQuit -hlOut <file> [-hlOn -mySwitches <file>]      needs GE_PLAYLOG_TEST=1
    public static class HandLightGate
    {
        static string file; static bool on; static int bad, seedWas, lastF; static double t0; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static System.Reflection.PropertyInfo blackUp; static readonly List<string> errors = new List<string>(); static ColdBody cb;
        static void Say(string s) { Debug.Log("HANDLIGHT " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hlOn") >= 0; file = Path.GetFullPath(Arg("-hlOut")); Directory.CreateDirectory(Path.GetDirectoryName(file)); File.Delete(file);
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; Say($"=== seed 1, night, both light switches {(on ? "ON (control)" : "at their default")} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; jobs.Push(Run()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Heard(string s, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 600) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; GateInput.Tick(); if (!cb) cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; GateInput.End(); LoopSceneTools.Land().seed = seedWas; Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(6)) Say("  " + e);
            Say(bad == 0 ? "HAND LIGHT GATE PASS" : $"HAND LIGHT GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
        // every light that shines within r of a point
        static HashSet<Light> Lights(Vector3 at, float r) => new HashSet<Light>(Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.isActiveAndEnabled && l.type != LightType.Directional && l.intensity > 0.01f && (l.transform.position - at).magnitude < r));
        static int LampSounds() => Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(a => a.isPlaying && a.clip && a.clip.name.StartsWith("lamp_"));
        // the play log's own file, as written so far
        static string PlayLogText()
        {
            var pl = Object.FindAnyObjectByType<PlayLog>(); if (!pl) return null; var f = typeof(PlayLog).GetField("path", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var p = f?.GetValue(pl) as string; if (p == null || !File.Exists(p)) return null;
            using (var s = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) using (var r = new StreamReader(s)) return r.ReadToEnd();
        }
        static IEnumerator Run()
        {
            TerrainOne t = null; Expedition ex = null; WoodFireRig rig = null; OneRig one = null;
            while (true)
            {
                t = Object.FindAnyObjectByType<TerrainOne>(); ex = Object.FindAnyObjectByType<Expedition>(); rig = Object.FindAnyObjectByType<WoodFireRig>(); one = Object.FindAnyObjectByType<OneRig>();
                if (t && t.Ready && ex && ex.MazeN > 0 && rig && rig.Ready && one && one.Ready && blackUp != null && !(bool)blackUp.GetValue(null)) break; yield return null;
            }
            yield return Secs(3f); var c = one.Clock; c.Set(GE.Survival.One.DayClock.DayS(c.S) + 0.4f * GE.Survival.One.DayClock.NightS(c.S)); yield return Secs(4f); GateInput.Begin(); yield return Secs(0.5f);
            var p = t.Player.transform; Say($"  FORCED: the clock set to {c.Face}, warmth and health held full; he is at {p.position}"); Check(Expedition.HandFromStart == on, $"light.hand_from_start is {(Expedition.HandFromStart ? "on" : "off")}"); Check(!ex.BoxOpen && Expedition.BoxLamp == on, $"the box is shut, light.box_lamp is {(Expedition.BoxLamp ? "on" : "off")}");
            // 1: U before the box lamp, three presses
            string Text() => PlayLogText() ?? ""; Check(PlayLogText() != null, "a play log to read"); int lines0 = Text().Split('\n').Count(l => l.Contains("hand light")); string said0 = rig.LastSay; var before = Lights(p.position + Vector3.up, 1.5f); bool lit = false, word = false; int sounds = 0;
            for (int k = 0; k < 3; k++) { yield return GateInput.Tap(Key.U); for (int f = 0; f < 20; f++) { if (Lights(p.position + Vector3.up, 1.5f).Any(l => !before.Contains(l)) || ex.HandOn) lit = true; if (rig.LastSay != said0 && rig.LastSay.Contains("light")) word = true; sounds = Mathf.Max(sounds, LampSounds()); yield return null; } }
            yield return Secs(1f); int lines = Text().Split('\n').Count(l => l.Contains("hand light")) - lines0; bool made = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(l => l.name == "Hand light (FAST-1)");
            string found = $"U three times: a new light {lit}, a word {word}, lamp sounds at once {sounds}, play log lines {lines}, the light's object {made}, HandLight {(ex.HandLight ? "there" : "none")}";
            if (on) Check(lit && word && sounds > 0 && lines > 0 && made, "control, the old light is back: " + found); else Check(!lit && !word && sounds == 0 && lines == 0 && !made && !ex.HandLight, found);
            // 2: a burning stick in the hand, 25 m off the crash's fires
            var away = p.position + new Vector3(ex.BoxAt.x - p.position.x, 0f, ex.BoxAt.z - p.position.z).normalized * 25f; one.Move.Place(new Vector3(away.x, t.Ground.SurfaceHeight(away.x, away.z), away.z), 0f); yield return Secs(1.5f);
            var a0 = p.position + p.forward * 0.6f + Vector3.up * 0.1f; before = Lights(p.position + Vector3.up, 2.5f); var st = rig.W.Make("stick", 0.1f, a0, a0 + p.right * 0.7f); rig.W.Pieces.Add(st); rig.PlaceAt(st, a0, p.right); yield return Secs(0.4f); var res = rig.W.Light(st, a0, false); bool took = rig.TakeIntoHand(st); yield return Secs(2f);
            var fresh = Lights(p.position + Vector3.up, 2.5f).Where(l => !before.Contains(l)).ToList(); Check(took && st.AnyBurning && fresh.Count > 0, $"a burning stick in the hand lights (FORCED: made, lit {res} and put in his hand {took}): burning {st.AnyBurning}, {fresh.Count} new lights by him: {string.Join(", ", fresh.Select(l => $"{l.name} {l.intensity:0.0} to {l.range:0.0} m"))}");
            rig.Hands.Remove(st); st.Held = false; rig.W.Pieces.Remove(st); yield return Secs(1f);
            // 3: the box: 2 m from it, looked at, dug out and opened with F held
            var box = ex.BoxAt; var dir = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; var s2 = box - dir * 2f; one.Move.Place(new Vector3(s2.x, t.Ground.SurfaceHeight(s2.x, s2.z), s2.z), Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); yield return Secs(1.5f);
            yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); float th = Time.time; for (int n = 0; n < 2 && !ex.BoxOpen; n++) { GateInput.Hold(Key.F, true); while (!ex.BoxOpen && !(n == 0 && ex.Uncovered) && Time.time - th < 60f) yield return null; GateInput.Hold(Key.F, false); yield return Secs(0.5f); if (n == 0) yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); }
            Check(ex.BoxOpen, $"the box dug out and opened with F held, {Time.time - th:0.0} s and {ex.FScoops} scoops");
            Light Lamp() => Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(l => l.name == "Lamp light");
            if (on)
            {
                Check(ex.HasLamp && ex.LampOn, $"control, the box's lamp in the hand {ex.HasLamp}, lit {ex.LampOn}");
                yield return GateInput.Tap(Key.U); bool off1 = !ex.LampOn && Lamp() && !Lamp().enabled; yield return Secs(0.5f); yield return GateInput.Tap(Key.U); bool on1 = ex.LampOn && Lamp() && Lamp().enabled; yield return Secs(1f);
                var tx = Text(); Check(off1 && on1 && tx.Contains("lamp taken") && tx.Contains("lamp off") && tx.Contains("lamp on"), $"control, U switches the box's lamp: off {off1}, on again {on1}; the play log has it taken, off and on"); yield break;
            }
            // 4: U after the box, once the box's own short glow is over
            yield return Secs(4f); int us0 = LampSounds(); said0 = rig.LastSay; before = Lights(p.position + Vector3.up, 1.5f); lit = false; word = false; sounds = 0;
            for (int k = 0; k < 3; k++) { yield return GateInput.Tap(Key.U); for (int f = 0; f < 20; f++) { if (Lights(p.position + Vector3.up, 1.5f).Any(l => !before.Contains(l)) || ex.HandOn || ex.LampOn) lit = true; if (rig.LastSay != said0 && (rig.LastSay.Contains("light") || rig.LastSay.Contains("lamp"))) word = true; sounds = Mathf.Max(sounds, LampSounds()); yield return null; } }
            yield return Secs(1f); var log = Text(); bool onHim = p.GetComponentsInChildren<Light>(true).Any(l => l.isActiveAndEnabled && l.intensity > 0.01f);
            Check(!ex.HasLamp && !Lamp() && !lit && !word && us0 == 0 && sounds == 0 && !onHim, $"after the box, U three times: lamp in the hand {ex.HasLamp}, a new light {lit}, a word {word}, lamp sounds {sounds}, any light on his body {onHim}");
            Check(!log.Contains("hand light") && !log.Contains("lamp taken") && !log.Contains("lamp on") && log.Contains("box opened"), "the play log has the box opened and names no hand light and no lamp");
        }
    }
}
