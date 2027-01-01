using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WORLD-CW-1 probe: -cwSeed N (default 1), -cwLite (300 m only, no extras), -cwOff (the switch off: prove nothing is made).
    // Plays Survival_Loop on seed N with the switch forced on in memory (the asset stays off), writes the facts and the
    // stills into reports/world/crash-watcher/, and weighs the Watcher and the crash site in ms a drawn frame.
    public static partial class CwProbe
    {
        const string ScenePath = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, lite, off; static double t0; static bool siteWas = true; static bool keepWas; static int seed = 1, seedWas = 1; static string outDir, pre; static string tag6 = "";
        static float h0; static bool art0; static CrashWatchSettings set;

        public static void RunAndQuit()
        {
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-cwSeed");
            if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int sd)) seed = sd;
            lite = System.Array.IndexOf(args, "-cwLite") >= 0; off = System.Array.IndexOf(args, "-cwOff") >= 0; cw3 = System.Array.IndexOf(args, "-cw3") >= 0; cw4 = System.Array.IndexOf(args, "-cw4") >= 0; cw5 = System.Array.IndexOf(args, "-cw5") >= 0; cw6 = System.Array.IndexOf(args, "-cw6") >= 0; cw6walk = System.Array.IndexOf(args, "-cw6walk") >= 0; { int a8 = System.Array.IndexOf(args, "-cw8"); cw8 = a8 >= 0; if (cw8 && a8 + 1 < args.Length) kase8 = args[a8 + 1]; } cw9 = System.Array.IndexOf(args, "-cw9") >= 0; cw13 = System.Array.IndexOf(args, "-cw13") >= 0; cw14 = System.Array.IndexOf(args, "-cw14") >= 0; cw15 = System.Array.IndexOf(args, "-cw15") >= 0; cw16 = System.Array.IndexOf(args, "-cw16") >= 0; cw17 = System.Array.IndexOf(args, "-cw17") >= 0; cw19 = System.Array.IndexOf(args, "-cw19") >= 0; cw20 = System.Array.IndexOf(args, "-cw20") >= 0; cw18 = System.Array.IndexOf(args, "-cw18") >= 0; model10 = System.Array.IndexOf(args, "-cwModel") >= 0; { int a10 = System.Array.IndexOf(args, "-cw10"); cw10 = a10 >= 0; if (cw10 && a10 + 1 < args.Length) mode10 = args[a10 + 1]; cm10 = ArgF(args, "-cwCm", cm10); len10 = ArgF(args, "-cwLen", len10); feedKw10 = ArgF(args, "-cwFeedKw", feedKw10); gapH10 = ArgF(args, "-cwGapH", gapH10); hold10 = ArgF(args, "-cwHold", hold10); start10 = (int)ArgF(args, "-cwStart", start10); pile10 = (int)ArgF(args, "-cwPile", pile10); missAt10 = (int)ArgF(args, "-cwMissAt", missAt10); int at = System.Array.IndexOf(args, "-cwTag"); if (at >= 0 && at + 1 < args.Length) tag10 = "_" + args[at + 1]; }
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/")); if (CwSwim) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/water1/stepA/")); if (CwIce) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/water1/iceCrack/")); if (Cw40) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/clothes_craft/")); if (CwCoreF) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/swarm/coreF/")); Directory.CreateDirectory(outDir); pre = cw20 ? $"seed{seed}_" : cw3 || cw4 || cw5 || cw6 || cw6walk || cw8 ? $"seed{seed}_" : $"cw2_seed{seed}_";
            set = CwTools.Prepare(); h0 = set.heightM; art0 = set.artSeat;
            CrashWatchRig.ForceOn = !off && !Cw23; GE.Survival.WatchGaze.GazeRig.ForceOn = Cw24 || Cw25 || Cw28 || Cw29 || Cw41; GE.Survival.WatchBeam.WatchBeamRig.ForceOn = Cw24 || Cw25 || Cw28 || Cw29 || Cw41; CrashWatchRig.ShowOverride = -1f; CrashWatchPatrol.ProbeOff = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19") < 0 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw20") < 0 && !PatrolNight && !CwRound;
            if (Cw34) { cw10 = true; mode10 = "worked"; model10 = false; guardKills = 0; }
            CrashWatchRig.ProbeHearthOff = false; CrashWatchRig.ProbeHoldStart = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHoldStart") >= 0; CrashWatchRig.ProbeNoHullSpot = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNoHull") >= 0;
            CrashWatchRig.ProbeKeepBank = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwKeepBank") >= 0;
            CrashWatchRig.ProbeKeepMaze = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwMaze") >= 0;
            if (Cw36 || Die41) { CrashWatchRig.PlayOn = true; CrashWatchRig.DayStartHour = 0f; } // the restart gate: the sleeper world's restart path, from the crash's own 20:00
            CrashWatchRig.GapsOff = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwGapsOff") >= 0; if (CrashWatchRig.GapsOff) Debug.Log("CWPROBE FORCED in this gate: the gap rule is OFF (a reading only, to tell the model's walls from the rule's snow)");
            CrashWatchPatrol.ProbeRifleInHand = !CwBeamCap && !Cw38 && !CwCoreF && !Die41 && !CwHullNoRifle; CrashWatchPatrol.ProbeKeepWalkedOff = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWalkedOld") >= 0; CrashWatchDeath.ProbeWrongClock = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWrongClock") >= 0; /* ONE-WORLD-1: FORCED in every gate but cw38: the rifle in his hands at the start, as these gates were written */
            if (Cw30 || CwSwim || CwIce || Cw40 || Cw34 || Cw37 || Cw38 || Cw39 || CwCoreF) { CrashWatchRig.ForceOn = false; CrashWatchPatrol.ProbeOff = false; CrashWatchRig.DayStartHour = 0f; GE.Survival.Loop.EditorTools.SleeperStart.Set(true); } // the walk gate: the director's start line throws the switches, nothing else
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed; keepWas = land.keepLandOnRestart; if (System.Array.IndexOf(args, "-cwL5Keep") >= 0) land.keepLandOnRestart = true; /* the kept-land test needs the keeping on, whatever the trunk's default */ siteWas = land.startSiteOn; bigWas = land.shape.valley.land12k; if (CwLayerSheets.On12k) land.shape.valley.land12k = true; /* -cw12k: LAND-12K-1, in memory only */ if (Cw23) land.startSiteOn = !OldCamp; // in memory only
            EditorSceneManager.OpenScene(ScenePath);
            forestWas = land.shape.valley.deadForest; if ((CwLane && !HasArg("-cwNoForest")) || HasArg("-cwForest")) land.shape.valley.deadForest = true; CrashWatchRig.ForceRebuild = (CwLane && !HasArg("-cwNoForce")) || CwFarCut || (CwL5 && !CwL5Off) || System.Array.IndexOf(args, "-cwRebuild") >= 0; // CRASH-REBUILD-1: the one switch, on for the layer 5 stills or by -cwRebuild; off for every other gate
            if (CwL5 && CwL5Side) { CrashLayout.R.TypeSlideOdds = 0f; CrashLayout.R.TypeBrokenOdds = 0f; CrashLayout.R.TypeTumbledOdds = 1f; CrashLayout.R.SideLyingOdds = 1f; }
            saidRifle = false; running = true; jobs.Clear(); jobs.Push(CwThaw ? RunThaw() : CwPSearch != null ? RunPSearch() : CwTrap ? RunTrap() : CwWakeTurn ? RunWakeTurn() : CwBeamCap ? RunBeamCap() : CwRound ? RunRound() : CwBerm ? RunBerm() : CwLogs ? RunLogs() : CwLane || CwFarCut ? RunLane() : WoodTag != null ? RunWood() : CwL5 ? RunL5() : CwFireNight ? RunFireNight() : CwQuiet15 ? RunQuiet15() : CwCoreF ? RunCoreF() : CwIce ? RunIc() : CwSwim ? RunSw() : System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFirstBlack") >= 0 ? RunFirstBlack() : System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFallSave") >= 0 ? RunFallSave() : CrashWatchRig.ProbeNoHullSpot ? RunNoHull() : Cw41 ? Run41() : Cw40 ? Run40() : Cw33 ? Run33() : Cw32 ? Run32() : Cw31 ? Run31() : Cw30 ? Run30() : Cw29 ? Run29() : Cw28 ? Run28() : Cw27 ? Run27() : Cw25 ? Run25() : Cw24 ? Run24() : Cw23 ? Run23() : Cw22 ? Run22(1) : Cw21 ? Run21() : cw20 ? Run20() : cw19 && Cold19On ? Cold19() : cw19 ? Run19() : cw18 ? Run18() : cw17 ? Run17() : cw16 ? Run16() : cw15 ? Run15() : cw14 ? Run14() : cw13 ? Run13() : cw10 ? Run10() : cw9 ? Run9() : cw8 ? Run8() : cw6walk ? Run6Walk() : cw6 ? Run6() : cw5 ? Run5() : cw4 ? Run4() : cw3 ? Run3() : Run()); t0 = EditorApplication.timeSinceStartup;
            if (HasArg("-cwSignals")) SignalsWatch(); // SIGNALS-1
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; CrashWatchRig.ForceRebuild = false; LoopSceneTools.Land().seed = seedWas; LoopSceneTools.Land().keepLandOnRestart = keepWas; LoopSceneTools.Land().startSiteOn = siteWas; LoopSceneTools.Land().shape.valley.land12k = bigWas; LoopSceneTools.Land().shape.valley.deadForest = forestWas; if (set) { set.searchOn = true; set.heightM = h0; set.artSeat = art0; if (pw0 >= 0f) { set.patrolAfterWakeS = pw0; set.patrolAfterAxeS = pa0; pw0 = pa0 = -1f; } }
            CrashWatchRig.GapsOff = false; CrashWatchRig.ProbeNoHullSpot = false;
            CrashWatchPatrol.ProbeRifleInHand = false; CrashWatchPatrol.ProbeKeepWalkedOff = false; CrashWatchDeath.ProbeWrongClock = false; if (Cw30 || CwSwim || CwIce || Cw40 || Cw34 || Cw37 || Cw38 || Cw39 || CwCoreF) GE.Survival.Loop.EditorTools.SleeperStart.Set(false); CrashWatchRig.ForceOn = false; GE.Survival.WatchGaze.GazeRig.ForceOn = false; GE.Survival.WatchBeam.WatchBeamRig.ForceOn = false; CrashWatchRig.ShowOverride = -1f; CrashWatchPatrol.ProbeOff = false; CrashWatchPatrol.ProbeHold = false; CrashWatchRig.ProbeKeepBank = false; CrashWatchPatrol.RocksBlock = true; if (Cw31 || Cw32 || Cw36) CrashWatchRig.PlayOn = false; CrashWatchRig.ProbeClearAir = false; CrashWatchRig.HideBeam = false; CrashWatchRig.HideGlow = false; CrashWatchRig.HideBody = false; GE.Survival.Camp.DayFog.ForceLift = -1f;
            Debug.Log($"CWPROBE seed {seed} done, exit {code}"); EditorApplication.Exit(code);
        }
        static GE.Survival.Camp.PlayLog hush;
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.isPlaying && !hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) { hush.enabled = false; if (Time.timeScale == 0f) { Time.timeScale = 1f; AudioListener.volume = 1f; Say("the play log had paused the game before the gate could stop it: let go"); } } } // the play log pauses the game when someone clicks another window: a gate stood still for 25 minutes (12-25; the same line as WatchBeamTools)
            if (EditorApplication.timeSinceStartup - t0 > (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThawFires") >= 0 ? 4000 : Cw30 || CwSwim || CwIce || Cw40 || Cw22 || CwBerm || CwLogs || CwRound || CwRoofs ? 3000 : 1500)) { Say("TIMEOUT"); Done(2); return; }
            if (stop22) { if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; stop22 = false; Next22(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return; WallWatch();
            try { if (CwCoreF) { if (cb30) { cb30.Hold = true; cb30.Warmth = cb30.Health = 100f; } } if (Cw30 || CwSwim || CwIce || Cw40 || CwCoreF || CwLogs) GE.Survival.Loop.EditorTools.GateInput.Tick(); if (CwSwim || CwIce) LookSw(); if (PatrolNight || Cw34 || Cw35) Guard(); if (Cw35) Keep35(); var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static bool bigWas; static bool saidRifle;
        static int notStaged19;
        static void Say(string s) { if (!saidRifle) { saidRifle = true; if (CrashWatchPatrol.ProbeRifleInHand) Say("FORCED in this gate: the rifle is in his hands at the start (in the game it lies outside at the hull's mouth; the gate cw38 covers that)"); } Debug.Log("CWPROBE " + s); File.AppendAllText(outDir + $"facts{(CwCoreF ? "coreF" : Cw41 ? "41sheet" + Tag41 : Cw34 ? "34night" : Cw40 ? "40" + Tag40 : Cw33 ? "33way" : Cw32 ? "32nan" : Cw31 ? "31fix1" : Cw30 ? "30walk" : Cw29 ? "29sleepers" : Cw28 ? "28rocks" : Cw27 ? "27hull" : Cw26 ? "26field" : Cw25 ? "25" : Cw24 ? "24" : Cw23 ? "23" + (OldCamp ? "old" : "") : Cw22 ? "22" : Cw21 ? "21" : cw20 ? "20" : cw19 ? "19" + tag19 : cw18 ? "18" : cw17 ? "17" : cw16 ? "16" : cw15 ? "13a" : cw14 ? "14" : cw13 ? "13" : cw10 ? (real11 ? (model10 ? "11" : "12") : "10") + mode10 + tag10 + (PatrolNight ? "_patrol" : "") : cw9 ? "9" : cw8 ? "8" + kase8 : cw6walk ? "6walk" + (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHideCrash") >= 0 ? "_nocrash" : System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHideWatcher") >= 0 ? "_nowatcher" : "") : cw6 ? "6" : cw5 ? "5" : cw4 ? 4 : cw3 ? 3 : 2)}_seed{seed}{(off ? "_off" : "")}.txt", s + "\n"); }

        static TerrainOne T => Object.FindAnyObjectByType<TerrainOne>();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static NightScene N => Object.FindAnyObjectByType<NightScene>();
        static WoodFireRig W => Object.FindAnyObjectByType<WoodFireRig>();
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static int fog0; static bool cw3, cw4, cw5, cw6, cw6walk, cw8, cw9, cw10, cw13, cw14, cw15, cw16, cw17, cw18, cw19, cw20, real11, model10; static string mode10 = "worked", tag10 = ""; static float cm10 = 1.8f, len10 = 1.1f, feedKw10 = 5.5f, gapH10 = 1.9f, hold10 = 1f; static int start10 = 2, pile10 = 2, missAt10 = 3;
        static float ArgF(string[] a, string name, float d) { int i = System.Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : d; } static string kase8 = "a";

        static Camera Cam() { var fc = T.Camera; return fc ? fc.Cam : Camera.main; }
        static void Shot(string name, Vector3 camAt, Vector3 lookAt, string note)
        {
            var fc = T.Camera; var cam = Cam(); if (fc) fc.enabled = false;
            cam.transform.position = camAt; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            GameObject mark = null;
            if (note.StartsWith("FORCED")) // the Checker's rule: what was forced stands on the still itself
            {
                int cut = note.IndexOf(". "); string line = cut > 0 ? note.Substring(0, cut) : note; if (line.Length > 110) line = line.Substring(0, 110);
                mark = new GameObject("forced mark"); mark.transform.SetParent(cam.transform, false); float hh = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                mark.transform.localPosition = new Vector3(-hh * 16f / 9f * 0.96f, hh * 0.80f, 1f); var tm = mark.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                mark.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material; tm.text = line; tm.fontSize = 64; tm.characterSize = hh * 0.014f; tm.anchor = TextAnchor.UpperLeft; tm.color = new Color(1f, 0.55f, 0.1f);
            }
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; if (mark) Object.DestroyImmediate(mark);
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + pre + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            if (fc) fc.enabled = true;
            File.AppendAllText(outDir + "stills.txt", $"{pre}{name}.png: {note}\n"); Debug.Log($"CWPROBE still {pre}{name}: {note}");
        }
        // ms for one drawn frame at 1280x720 from the game camera where it stands (a pixel read back each time, so the GPU has finished)
        static float DrawMs(int n = 40)
        {
            var cam = Cam(); var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; var tex = new Texture2D(1, 1, TextureFormat.RGB24, false);
            var ms = new List<double>();
            for (int i = 0; i < n + 5; i++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(640, 360, 1, 1), 0, 0); RenderTexture.active = null; sw.Stop();
                if (i >= 5) ms.Add(sw.Elapsed.TotalMilliseconds);
            }
            cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex);
            ms.Sort(); return (float)ms[ms.Count / 2];
        }
        static IEnumerator Cond(string kind)
        {
            var c = O.DaySettings.clock; CrashWatchRig.ProbeClearAir = kind == "clear";
            if (kind == "night") { O.Clock.Set(CrashWatchRig.HourToT(c, 20f)); T.SetFog(fog0); O.Snow.SetWeatherNow(WeatherKind.Calm); }
            else if (kind == "clear") { O.Clock.Set(CrashWatchRig.HourToT(c, 13f)); T.SetFog(2); O.Snow.SetWeatherNow(WeatherKind.Clear); }
            else { O.Clock.Set(CrashWatchRig.HourToT(c, 13f)); T.SetFog(fog0); O.Snow.SetWeatherNow(WeatherKind.Calm); }
            yield return Seconds(5f);
            if (kind == "night") O.Clock.Set(CrashWatchRig.HourToT(c, 20f)); else O.Clock.Set(CrashWatchRig.HourToT(c, 13f));
            yield return Seconds(1f);
        }
        static Vector3 EyeCam(CrashWatchRig r, Vector3 feet) { var fwd = Flat(r.MidAt - feet).normalized; return feet + Vector3.up * 2.6f + fwd * 1.5f; }

        static Color32[] Grab(Vector3 camAt, Vector3 lookAt, string save)
        {
            var cam = Cam(); cam.transform.position = camAt; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            if (save != null) File.WriteAllBytes(outDir + pre + save + ".png", tex.EncodeToPNG());
            var px = tex.GetPixels32(); Object.DestroyImmediate(tex); return px;
        }
        // what one part adds to the drawn frame: pixels it changes by more than 2/255, and its strongest change
        static string Adds(Color32[] all, Color32[] without, bool[] noisy, out bool seen)
        {
            int n = 0, mx = 0;
            for (int i = 0; i < all.Length; i++) { if (noisy[i]) continue; int d = Mathf.Max(Mathf.Abs(all[i].r - without[i].r), Mathf.Max(Mathf.Abs(all[i].g - without[i].g), Mathf.Abs(all[i].b - without[i].b))); if (d > 2) n++; if (d > mx) mx = d; }
            seen = n >= 12 && mx >= 6; return $"{(seen ? "SEEN" : "not seen")} ({n} px, strongest {mx}/255)";
        }
        // one measured still: the frame, then the same frame with the beam, the source glow and the body each away
        static void Measured(CrashWatchRig r, string name, Vector3 camAt, Vector3 lookAt, string note)
        {
            var fc = T.Camera; if (fc) fc.enabled = false;
            var all = Grab(camAt, lookAt, name);
            // the scene's own flicker (fire, sparks, flakes) between two whole frames is left out of the count, with a 2 px margin
            var again = Grab(camAt, lookAt, null); var again2 = Grab(camAt, lookAt, null); var noisy = new bool[all.Length]; int nn = 0;
            for (int i = 0; i < all.Length; i++) if (Mathf.Abs(all[i].r - again[i].r) > 1 || Mathf.Abs(all[i].g - again[i].g) > 1 || Mathf.Abs(all[i].r - again2[i].r) > 1 || Mathf.Abs(all[i].g - again2[i].g) > 1)
            { nn++; int x = i % 1280, y = i / 1280; for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++) { int xx = x + dx, yy = y + dy; if (xx >= 0 && xx < 1280 && yy >= 0 && yy < 720) noisy[yy * 1280 + xx] = true; } }
            CrashWatchRig.HideBeam = true; var a = Grab(camAt, lookAt, null); CrashWatchRig.HideBeam = false;
            CrashWatchRig.HideGlow = true; var b = Grab(camAt, lookAt, null); CrashWatchRig.HideGlow = false;
            CrashWatchRig.HideBody = true; var c = Grab(camAt, lookAt, null); CrashWatchRig.HideBody = false;
            string line = $"{pre}{name}.png: {note}: beam {Adds(all, a, noisy, out _)}; source glow {Adds(all, b, noisy, out _)}; body {Adds(all, c, noisy, out _)}{(nn > 0 ? $" [{nn} flickering px left out]" : "")}";
            Say("  " + line); File.AppendAllText(outDir + "stills.txt", line + "\n");
            if (fc) fc.enabled = true;
        }
        static IEnumerator Cond3(string kind)
        {
            var c = O.DaySettings.clock; CrashWatchRig.ProbeClearAir = false; T.SetFog(fog0); float h = kind == "night" ? 20f : 13f;
            O.Clock.Set(CrashWatchRig.HourToT(c, h));
            var wk = kind == "clear" ? WeatherKind.Clear : kind == "blizzard" ? WeatherKind.Blizzard : WeatherKind.Calm;
            // the one world's own day changes the weather again within seconds: hold ours every frame until the still
            float t0 = Time.time, hold = kind == "blizzard" ? 12f : 6f;
            while (Time.time - t0 < hold) { if (O.Snow.Weather.Kind != wk) O.Snow.SetWeatherNow(wk); yield return null; }
            O.Clock.Set(CrashWatchRig.HourToT(c, h)); if (O.Snow.Weather.Kind != wk) O.Snow.SetWeatherNow(wk); yield return null; if (O.Snow.Weather.Kind != wk) O.Snow.SetWeatherNow(wk); yield return null;
        }
        // WORLD-CW-4: the panel's calls driven as the director would (the jumps, the sliders, clear air), and the flakes question
        static IEnumerator Run4()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode;
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f); var sp = r.SpawnAt; var S = r.S;
            Say($"=== WORLD-CW-4, seed {T.Seed} ===");
            Say($"the panel is there: {(r.GetComponent<CrashWatchPanel>() ? "yes" : "NO")}; the rig runs on a Play copy of the settings: {(S != r.Defaults ? "yes" : "NO")}; the asset on disk: on = {r.Defaults.on}");
            for (int i = 1; i <= 4; i++)
            {
                int k = i % 4; r.Jump(k); var want = r.SpotAt(k); yield return Seconds(10f); var feet = T.Player.transform.position;
                Say($"jump '{CrashWatchRig.SpotNames[k]}': wanted {Flat(want - r.SeatAt).magnitude:0} m from the seat, 10 s later he stands {Flat(feet - r.SeatAt).magnitude:0} m from it ({Flat(feet - want).magnitude:0} m from the wanted point), ground {feet.y - sp.y:+0;-0} m against the spawn");
            }
            yield return Cond3("fog"); var camAt = EyeCam(r, T.Player.transform.position);
            Measured(r, "cw4_day_fog_default", camAt, r.MidAt, "crash site, day fog, every slider at its default");
            S.bodyShowFog = 0.3f; yield return Seconds(0.5f); Measured(r, "cw4_day_fog_body030", camAt, r.MidAt, "crash site, day fog, 'body seen through day fog' at 0.30");
            S.bodyShowFog = 1f; yield return Seconds(0.5f); Measured(r, "cw4_day_fog_body100", camAt, r.MidAt, "crash site, day fog, 'body seen through day fog' at 1.00"); S.bodyShowFog = 0f;
            r.ClearAir(true); yield return Seconds(3f); Say($"clear air ON: fog mode {T.FogMode}; fog as drawn at 1000 m {r.FogShare(1000f):P0}, at the seat {r.FogShare(Flat(r.SeatAt - sp).magnitude):P0}");
            Measured(r, "cw4_clear_air", camAt, r.MidAt, "crash site, 13:00, clear air ON, sliders at default");
            S.heightM = 600f; r.Seat(); yield return Seconds(1f); Measured(r, "cw4_clear_air_600m", EyeCam(r, T.Player.transform.position), r.MidAt, $"crash site, clear air, 'Watcher height' at 600 (seat now {Flat(r.SeatAt - sp).magnitude:0} m away)");
            S.heightM = 1000f; r.Seat(); r.ClearAir(false); yield return Seconds(2f); Say($"clear air OFF: fog mode back to {T.FogMode} (was {fog0}); fog as drawn at 1000 m {r.FogShare(1000f):P0}");
            yield return Cond3("night"); camAt = EyeCam(r, T.Player.transform.position);
            S.bodyShowNight = 0.5f; yield return Seconds(0.5f); Measured(r, "cw4_night_body050", camAt, r.MidAt, "crash site, night, 'body seen at night' at 0.50"); S.bodyShowNight = 0f;
            S.beamNight = 1.5f; S.beamWidthM = 60f; yield return Seconds(0.5f); Measured(r, "cw4_night_beam_wide_bright", camAt, r.MidAt, "crash site, night, 'beam brightness at night' 1.50 and 'beam width at the eye' 60 m"); S.beamNight = r.Defaults.beamNight; S.beamWidthM = r.Defaults.beamWidthM;
            // the flakes: are there any in a blizzard, here?
            foreach (var kind in new[] { "blizzard", "nightblizzard" })
            {
                var c = O.DaySettings.clock; float h = kind == "blizzard" ? 13f : 20f; O.Clock.Set(CrashWatchRig.HourToT(c, h)); float t0 = Time.time;
                while (Time.time - t0 < 14f) { if (O.Snow.Weather.Kind != WeatherKind.Blizzard) O.Snow.SetWeatherNow(WeatherKind.Blizzard); yield return null; }
                O.Clock.Set(CrashWatchRig.HourToT(c, h)); yield return null;
                string ps = ""; foreach (var p in O.Snow.GetComponentsInChildren<ParticleSystem>(true)) ps += $"'{p.name}' {p.particleCount} alive (emitting {p.emission.rateOverTime.constant:0}/s, playing {p.isPlaying}, size {p.main.startSize.constant:0.000} m, at {Vector3.Distance(p.transform.position, Cam().transform.position):0} m from the camera); ";
                Say($"flakes, {kind} {h:0}:00: weather flakes {O.Snow.Weather.Flakes:0}/s x the view's flake share {ViewOptions.FlakeMul:0.0}; particle systems under the snow rig: {(ps == "" ? "none" : ps)}");
                var feet = T.Player.transform.position; Measured(r, $"cw4_flakes_{kind}_level", feet + Vector3.up * 1.7f, feet + Vector3.up * 1.7f + Flat(r.SeatAt - feet).normalized * 50f, $"crash site, {kind}, looking level (flakes against the land)");
                Measured(r, $"cw4_flakes_{kind}_up", EyeCam(r, feet), r.MidAt, $"crash site, {kind}, looking up at the Watcher as the CW-3 stills did");
            }
            Done(0);
        }
        // WORLD-CW-5: the plain keys and the mouse button, pressed on the Input System's own path (a virtual keyboard and mouse)
        static IEnumerator Run5()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f); var P = r.GetComponent<CrashWatchPanel>();
            Say($"=== WORLD-CW-5, seed {T.Seed}, screen {Screen.width} x {Screen.height} ===");
            In5.Begin(); int bad = 0; GE.Survival.Core.OldHud.ShowTests = true;
            System.Func<Key, IEnumerator> tap = k => Tap5(k);
            System.Action<bool, string> chk = (ok, what) => { if (!ok) bad++; Say($"{(ok ? "ok  " : "FAIL")} {what}"); };
            yield return tap(Key.Period); chk(P.Open, "'.' opens the sliders");
            yield return tap(Key.Period); chk(!P.Open, "'.' closes the sliders");
            yield return tap(Key.Comma); yield return Seconds(1f); chk(r.SpotNow == 1 && Flat(T.Player.transform.position - r.SpotAt(1)).magnitude < 30f, $"',' goes to the next spot ({CrashWatchRig.SpotNames[r.SpotNow]}, he stands {Flat(T.Player.transform.position - r.SeatAt).magnitude:0} m from the seat)");
            yield return tap(Key.Comma); yield return Seconds(1f); chk(r.SpotNow == 2, $"',' again: {CrashWatchRig.SpotNames[r.SpotNow]}");
            yield return tap(Key.Semicolon); yield return Seconds(1f); chk(r.SpotNow == 0 && Flat(T.Player.transform.position - r.SpawnAt).magnitude < 30f, "';' goes back to the crash site");
            yield return tap(Key.Slash); chk(r.ClearAirOn, "'/' turns clear air on"); yield return tap(Key.Slash); chk(!r.ClearAirOn, "'/' turns clear air off");
            In5.Hold(Key.LeftAlt, true); In5.Tick(); yield return null; yield return null;
            yield return tap(Key.Period); chk(P.Open, "Alt+. still opens the sliders"); yield return tap(Key.Period); chk(!P.Open, "Alt+. still closes them");
            In5.Hold(Key.LeftAlt, false); In5.Tick(); yield return null; yield return null;
            // the mouse: Esc frees the cursor, then a click on the button
            GE.Survival.Core.OldHud.ShowTests = true; yield return tap(Key.Escape); var br = CrashWatchPanel.ButtonRect; var at = new Vector2(br.center.x, Screen.height - br.center.y);
            Say($"after Esc the cursor is {Cursor.lockState}");
            yield return Click5(at); chk(P.Open, "a click on the 'Watcher' button opens the sliders");
            yield return Click5(at); chk(!P.Open, "a click on it again closes them");
            // the layout, by the rectangles (this run's own window is small, so it is checked for the screens he may have)
            foreach (var sz in new[] { new Vector2(1920f, 1080f), new Vector2(1280f, 720f), new Vector2(1100f, 620f) })
            {
                var pr = CrashWatchPanel.PanelAt(sz.x, sz.y); var hr = CrashWatchPanel.HelpAt(sz.x, sz.y); var bt = CrashWatchPanel.ButtonAt(sz.x, sz.y); var health = new Rect(0f, sz.y - 140f, 520f, 140f);
                chk(!pr.Overlaps(hr) && !pr.Overlaps(health) && !hr.Overlaps(health) && !bt.Overlaps(pr) && !bt.Overlaps(hr) && pr.yMax <= sz.y,
                    $"{sz.x:0} x {sz.y:0}: the open panel ({pr.x:0},{pr.y:0} {pr.width:0}x{pr.height:0}, scale {CrashWatchPanel.ScaleAt(sz.x, sz.y):0.00}) is clear of the help lines ({hr.x:0},{hr.y:0} {hr.width:0}x{hr.height:0}), of the bottom-left corner (520 x 140: health bar, key hints) and of the button, and fits the height");
            }
            In5.End(); Say(bad == 0 ? "ALL OK" : $"{bad} FAILED"); Done(bad == 0 ? 0 : 1);
        }
        // a virtual keyboard and mouse the game reads as Keyboard.current / Mouse.current (the gates' way, Loop/Editor/GateInput; that
        // helper sits in another assembly, so the few lines are repeated here)
        static class In5
        {
            static Keyboard kb; static Mouse ms; static readonly HashSet<Key> down = new HashSet<Key>(); static bool lmb; static Vector2 pos; public static Vector2 Delta;
            public static void Begin()
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                kb = InputSystem.AddDevice<Keyboard>("CwKeyboard"); ms = InputSystem.AddDevice<Mouse>("CwMouse"); pos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); Tick();
            }
            public static void End() { if (kb != null) InputSystem.RemoveDevice(kb); if (ms != null) InputSystem.RemoveDevice(ms); kb = null; ms = null; down.Clear(); lmb = false; }
            public static void Tick()
            {
                if (kb == null) return; kb.MakeCurrent(); ms.MakeCurrent(); var arr = new Key[down.Count]; down.CopyTo(arr);
                InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState(arr));
                InputSystem.QueueStateEvent(ms, new UnityEngine.InputSystem.LowLevel.MouseState { position = pos, delta = Delta, buttons = (ushort)(lmb ? 1 : 0) });
            }
            public static void Hold(Key k, bool on) { if (on) down.Add(k); else down.Remove(k); }
            public static void Mouse(bool on) { lmb = on; }
            public static void At(Vector2 p) { pos = p; }
        }
        static IEnumerator Tap5(Key k) { In5.Hold(k, true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } In5.Hold(k, false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } }
        static IEnumerator Click5(Vector2 at)
        {
            In5.At(at); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; }
            In5.Mouse(true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; }
            In5.Mouse(false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; }
        }
        // ================= WORLD-CW-6 =================
        static IEnumerator Up6()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
        }
        static string FireLine(CrashWatchRig r, int i, out float kw, out int burning, out int ember)
        {
            kw = 0f; burning = ember = 0; int cold = 0, ash = 0; float kg = 0f, kg0 = 0f;
            foreach (var p in r.FireWood[i]) foreach (var g in p.S) { kw += g.Kw; kg += g.Kg; kg0 += g.Kg0; if (g.S == SegState.Burning) burning++; else if (g.S == SegState.Ember) ember++; else if (g.S == SegState.Ash) ash++; else cold++; }
            return $"{r.FireName(i)} {kw:0.0} kW ({burning} flame, {ember} ember, {cold} cold, {ash} ash; wood left {(kg0 > 0f ? kg / kg0 : 0f):P0})";
        }
        // the night at the crash site: every fire hour by hour, the frame time, the three stills; then the hull as a shelter
        static IEnumerator Run6()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            var sp = r.SpawnAt; var S = r.S; int restarts0 = N.Restarts;
            Say($"=== WORLD-CW-6, seed {T.Seed} ===  start {r.StartFace}; {r.FireWood.Count} fires; hull parts in the wind-shelter rays: {r.HullWalls.Count}; a night is {DayClock.NightS(O.DaySettings.clock) / 60f:0.#} real minutes");
            Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count);
            var back = Flat(sp - mid).sqrMagnitude > 1f ? Flat(sp - mid).normalized : Vector3.forward; var camAt = sp + back * 16f + Vector3.up * 9f;
            for (int i = 0; i < r.FirePoints.Count; i++) Say($"  F{i + 1}: {Flat(r.FirePoints[i] - sp).magnitude:0} m from the spawn, {r.FireWood[i].Count} pieces ({string.Join(", ", r.FireWood[i].ConvertAll(x => $"{x.Kind} {x.Cm:0.#}cm"))}); plan: {(i < r.FirePlan.Count ? r.FirePlan[i] : "-")}");
            // --- the fires through the night ---
            int lastHour = -1; bool dusk = false, midn = false, dawn = false; float tStart = Time.realtimeSinceStartup; var outAt = new string[r.FireWood.Count]; var flameOutAt = new string[r.FireWood.Count];
            var ms = new List<float>(); float worst = 0f, lastR = Time.realtimeSinceStartup; var cb = Object.FindAnyObjectByType<ColdBody>(); bool froze = false;
            while (Time.realtimeSinceStartup - tStart < (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHullOnly") >= 0 ? 5f : 1900f))
            {
                float h = O.Clock.HourNow; int hh = Mathf.FloorToInt(h);
                if (cb) { if (cb.Warmth < 30f && !froze) { froze = true; Say($"  !! at {O.Clock.Face} he would be freezing where he woke (warmth under 30 of 100); the probe keeps him alive from here"); } if (froze) { cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f); } }
                float nowR = Time.realtimeSinceStartup, dms = (nowR - lastR) * 1000f; lastR = nowR; ms.Add(dms); worst = Mathf.Max(worst, dms);
                for (int i = 0; i < r.FireWood.Count; i++)
                {
                    FireLine(r, i, out float kw, out int b, out int e);
                    if (b == 0 && flameOutAt[i] == null) flameOutAt[i] = O.Clock.Face; if (b > 0) flameOutAt[i] = null;
                    if (b == 0 && e == 0 && outAt[i] == null) outAt[i] = O.Clock.Face; if (b + e > 0) outAt[i] = null;
                }
                if (hh != lastHour)
                {
                    lastHour = hh; string line = ""; for (int i = 0; i < r.FireWood.Count; i++) line += "\n      " + FireLine(r, i, out _, out _, out _);
                    ms.Sort(); float mean = 0f; foreach (var m in ms) mean += m; mean /= Mathf.Max(1, ms.Count);
                    Say($"  {O.Clock.Face}  weather {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s, air {O.Snow.AirC:0} C; he feels {O.Snow.Now.FeltC:0}; frames since the last line: mean {mean:0.0} ms, 95% {ms[Mathf.Min(ms.Count - 1, (int)(ms.Count * 0.95f))]:0.0} ms, worst {worst:0} ms ({ms.Count} frames){line}");
                    ms.Clear(); worst = 0f;
                }
                if (!dusk && h >= 20f) { dusk = true; yield return Seconds(4f); Shot("cw6_dusk", camAt, mid, $"the crash site at {O.Clock.Face} (the start)"); }
                if (!midn && dusk && h < 19f && h >= 0f) { midn = true; Shot("cw6_midnight", camAt, mid, $"the crash site at {O.Clock.Face}"); }
                if (!dawn && midn && h >= 6.4f) { dawn = true; Shot("cw6_before_dawn", camAt, mid, $"the crash site at {O.Clock.Face}"); }
                if (dawn && h >= 7f && h < 19f) break;
                if (N.Restarts != restarts0) { Say($"  !! the scene restarted at {O.Clock.Face} (he died?): the fires were laid again"); restarts0 = N.Restarts; }
                yield return null;
            }
            for (int i = 0; i < r.FireWood.Count; i++) Say($"  F{i + 1}: no flame from {(flameOutAt[i] ?? "- (flames to the morning)")}; no glow at all from {(outAt[i] ?? "- (glows to the morning)")}");
            // --- the hull as a shelter: what the model has ---
            var parts = new List<Renderer>(); foreach (var c in r.HullWalls) { var rr = c.GetComponent<Renderer>(); if (rr) parts.Add(rr); }
            Vector3 bestIn = Vector3.zero; int bestRoof = 0; string bestPart = null; var inCells = new List<(string part, Vector3 at)>();
            foreach (var rr in parts)
            {
                if (rr.name != "HULL_Mid" && rr.name != "HULL_Nose" && rr.name != "HULL_Tail") continue;
                var b = rr.bounds; int cells = 0, roofed = 0, stand = 0, crouch = 0, reach = 0; float cell = 0.25f; float headMin = 99f, headMax = 0f;
                int nx = Mathf.CeilToInt(b.size.x / cell) + 8, nz = Mathf.CeilToInt(b.size.z / cell) + 8; var free = new bool[nx * nz]; var roof = new bool[nx * nz]; var tall = new bool[nx * nz];
                float x0 = b.min.x - 4 * cell, z0 = b.min.z - 4 * cell; var ys6 = new float[nx * nz];
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell, y = T.Gen.Height(x, z); cells++;
                    bool Bank(Collider c) => c && (c.name.StartsWith("COL_") || c.name.StartsWith("BERM_")); bool Hit(Collider c) => c && r.CrashRoot && c.transform.IsChildOf(r.CrashRoot) && !Bank(c);
                    // 12-24: he stands on a solid drift wedge or on the bare steel floor where either lies over the snow (as CrashWatchRig.HullCells does)
                    foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 6f, z), Vector3.down, 7f, ~0, QueryTriggerInteraction.Ignore)) if (Bank(hit.collider) && hit.point.y > y) y = hit.point.y;
                    if (Physics.Raycast(new Vector3(x, y + 1f, z), Vector3.down, out var fl, 1.3f, ~0, QueryTriggerInteraction.Ignore) && Hit(fl.collider) && fl.normal.y > 0.7f && fl.point.y > y) y = fl.point.y; ys6[j * nx + i] = y;
                    bool Free(float top) { foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + top - 0.3f, z), 0.3f)) if (Hit(c)) return false; return true; }
                    float head = -1f; foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 0.3f, z), Vector3.up, 12f)) if (Hit(hit.collider) && hit.collider.name.StartsWith("HULL_") && (head < 0f || hit.distance + 0.3f < head)) head = hit.distance + 0.3f;
                    bool cr = Free(1.1f), st = cr && Free(1.8f); free[j * nx + i] = cr; tall[j * nx + i] = st; roof[j * nx + i] = head > 0f;
                    if (head > 0f) { roofed++; if (cr) { crouch++; headMin = Mathf.Min(headMin, head); headMax = Mathf.Max(headMax, head); } if (st) stand++; }
                }
                // can a crouching body get from outside the part to a roofed cell? (a flood from the border)
                var seen = new bool[nx * nz]; var q = new Queue<int>();
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) if ((i == 0 || j == 0 || i == nx - 1 || j == nz - 1) && free[j * nx + i]) { seen[j * nx + i] = true; q.Enqueue(j * nx + i); }
                while (q.Count > 0) { int k = q.Dequeue(), i = k % nx, j = k / nx; foreach (var d in new[] { 1, -1, nx, -nx }) { int n = k + d; if (n < 0 || n >= nx * nz || seen[n] || !free[n]) continue; if ((d == 1 || d == -1) && n / nx != j) continue; seen[n] = true; q.Enqueue(n); } }
                Vector3 sum = Vector3.zero; for (int k = 0; k < nx * nz; k++) if (seen[k] && roof[k]) { reach++; inCells.Add((rr.name, new Vector3(x0 + (k % nx) * cell, ys6[k], z0 + (k / nx) * cell))); sum += new Vector3(x0 + (k % nx) * cell, 0f, z0 + (k / nx) * cell); }
                Say($"  {rr.name}: box {b.size.x:0.0} x {b.size.y:0.0} x {b.size.z:0.0} m; ground under a hull face (a roof overhead): {roofed * cell * cell:0.0} m2; of that a crouching body (1.1 m) fits on {crouch * cell * cell:0.0} m2, a standing body (1.8 m) on {stand * cell * cell:0.0} m2; headroom there {(crouch > 0 ? $"{headMin:0.0}-{headMax:0.0} m" : "-")}; reachable on foot from outside (crouching, 0.6 m wide): {reach * cell * cell:0.0} m2");
                if (reach > bestRoof) { bestRoof = reach; var c = sum / reach; float bd = 1e9f; for (int k = 0; k < nx * nz; k++) if (seen[k] && roof[k]) { var w = new Vector3(x0 + (k % nx) * cell, 0f, z0 + (k / nx) * cell); float d = (w - c).sqrMagnitude; if (d < bd) { bd = d; bestIn = w; } } bestPart = rr.name; }
            }
            // --- feels-like outside against inside, at night, no wind and a 15 m/s wind ---
            if (bestRoof == 0) Say("  NO roofed spot a body can reach: the inside reading is not possible on this model");
            else
            {
                bestIn.y = T.Gen.Height(bestIn.x, bestIn.z); var wt = O.Snow.WindToward; var up = new Vector3(-wt.x, 0f, -wt.y);
                foreach (var kind in new[] { WeatherKind.Calm, WeatherKind.Blizzard })
                {
                    var c = O.DaySettings.clock; O.Clock.Set(CrashWatchRig.HourToT(c, 1f)); float t0 = Time.time;
                    while (Time.time - t0 < 8f) { if (O.Snow.Weather.Kind != kind) O.Snow.SetWeatherNow(kind); yield return null; }
                    wt = O.Snow.WindToward; up = new Vector3(-wt.x, 0f, -wt.y); var outAtP = bestIn + up * 25f; outAtP.y = T.Gen.Height(outAtP.x, outAtP.z);
                    // every reachable roofed cell, by the game's own shelter rays for a standing body
                    float bestSh = -1f; var byPart = new Dictionary<string, (int n, float sum, int half, float best)>();
                    var byBody = new Dictionary<string, (int n, float sum, float best)>(); float bestBody = -1f; Vector3 bestBodyIn = default; string bestBodyPart = "-";
                    foreach (var (part, cellAt) in inCells)
                    {
                        float sh = O.Snow.ShelterAt(cellAt, 1.8f); byPart.TryGetValue(part, out var v); float shB = O.Snow.ShelterAt(cellAt, 1f); byBody.TryGetValue(part, out var vb); byBody[part] = (vb.n + 1, vb.sum + shB, Mathf.Max(vb.best, shB)); if (shB > bestBody) { bestBody = shB; bestBodyIn = cellAt; bestBodyPart = part; } byPart[part] = (v.n + 1, v.sum + sh, v.half + (sh >= 0.5f ? 1 : 0), Mathf.Max(v.best, sh));
                        if (sh > bestSh) { bestSh = sh; bestIn = cellAt; bestPart = part; }
                    }
                    foreach (var kv in byPart) Say($"  {kind}, wind toward ({wt.x:0.00}, {wt.y:0.00}): {kv.Key} roofed floor: shelter mean {kv.Value.sum / kv.Value.n:0.00}, best {kv.Value.best:0.00}; half sheltered or better on {kv.Value.half * 0.0625f:0.0} of {kv.Value.n * 0.0625f:0.0} m2");
                    foreach (var kv in byBody) Say($"  {kind}: {kv.Key} roofed floor, by the rays of his own body (knee and chest; the line above uses rays 1.8 times as high): shelter mean {kv.Value.sum / kv.Value.n:0.00}, best {kv.Value.best:0.00}");
                    { var rb = O.Snow.ReadingAt(bestBodyIn); Say($"  {kind}: the best spot by his own body's rays: in {bestBodyPart}, shelter {rb.Shelter:0.00}, wind on him {rb.WindMs:0.0} m/s, feels like {rb.FeltC:0.0} C"); }
                    foreach (var (name, at) in new[] { ("outside, 25 m upwind of the hull", outAtP), ($"inside {bestPart}, its best spot", bestIn) })
                    {
                        var rd = O.Snow.ReadingAt(at);
                        Say($"  01:00, {kind} (open wind {O.Snow.Weather.WindMs:0.0} m/s): {name}: feels like {rd.FeltC:0.0} C  (air {rd.AirC:0.0}, wind on him {rd.WindMs:0.0} m/s, shelter {rd.Shelter:0.00}, wind chill {rd.ChillC:0.0}, fire heat {rd.HeatC:+0.0;-0.0})");
                    }
                }
                {   // WORLD-CW-7: the same felt rule at the shelter a lean-to gives (the lean-to gate's own bar: bare lattice about 0.1, a full snow wall 0.9 or more at 1 m behind it)
                    var fs = O.Snow.Settings.felt; var rdB = O.Snow.ReadingAt(bestIn); float open = O.Snow.Weather.WindMs;
                    foreach (var (nm, sh) in new[] { ("open ground", 0f), ("a lean-to, bare lattice", 0.1f), ("a lean-to, half its snow wall", 0.5f), ("a lean-to, full snow wall", 0.9f), ("a perfect wall", 1f) })
                    { float wnd = Felt.Wind(fs, open, bestIn.y, sh, O.Snow.ColdFloorY); Say($"  by the same rule at air {rdB.AirC:0.0} C, open wind {open:0.0} m/s: {nm} (shelter {sh:0.00}): wind on him {wnd:0.0} m/s, feels like {Felt.WindChill(rdB.AirC, wnd):0.0} C"); }
                    Say($"  the best hull spot: in {bestPart}, {Flat(bestIn - sp).magnitude:0.0} m from where he wakes, shelter {rdB.Shelter:0.00}, wind on him {rdB.WindMs:0.0} m/s, feels like {rdB.FeltC:0.0} C; where he wakes: shelter {O.Snow.ReadingAt(sp).Shelter:0.00}, wind {O.Snow.ReadingAt(sp).WindMs:0.0} m/s, feels like {O.Snow.ReadingAt(sp).FeltC:0.0} C (fire heat {O.Snow.ReadingAt(sp).HeatC:+0.0;-0.0})");
                }
                Shot("cw6_inside_hull", bestIn + Vector3.up * 1.0f, bestIn + Vector3.up * 1.0f + Flat(sp - bestIn).normalized * 5f, $"from the best sheltered roofed spot in {bestPart}, eye 1.0 m");
            }
            Done(0);
        }
        // ================= WORLD-CW-8 =================
        // the hull's floor a body can reach on foot with a hull face overhead (0.25 m cells); tall = a standing body fits
        static List<(string part, Vector3 at, bool tall)> HullCells8(CrashWatchRig r)
        {
            var res = new List<(string, Vector3, bool)>(); const float cell = 0.25f;
            foreach (var col in r.HullWalls)
            {
                var rr = col.GetComponent<Renderer>(); if (!rr || (rr.name != "HULL_Mid" && rr.name != "HULL_Nose" && rr.name != "HULL_Tail")) continue;
                var b = rr.bounds; int nx = Mathf.CeilToInt(b.size.x / cell) + 8, nz = Mathf.CeilToInt(b.size.z / cell) + 8; var free = new bool[nx * nz]; var roof = new bool[nx * nz]; var tall = new bool[nx * nz];
                float x0 = b.min.x - 4 * cell, z0 = b.min.z - 4 * cell;
                bool Hit(Collider c) => c && r.CrashRoot && c.transform.IsChildOf(r.CrashRoot);
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                {
                    float x = x0 + i * cell, z = z0 + j * cell, y = T.Gen.Height(x, z);
                    bool Free(float top) { foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + top - 0.3f, z), 0.3f)) if (Hit(c)) return false; return true; }
                    bool rf = false; foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 0.3f, z), Vector3.up, 12f)) if (Hit(hit.collider) && hit.collider.name.StartsWith("HULL_")) { rf = true; break; }
                    bool cr = Free(1.1f); free[j * nx + i] = cr; tall[j * nx + i] = cr && Free(1.8f); roof[j * nx + i] = rf;
                }
                var seen = new bool[nx * nz]; var q = new Queue<int>();
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) if ((i == 0 || j == 0 || i == nx - 1 || j == nz - 1) && free[j * nx + i]) { seen[j * nx + i] = true; q.Enqueue(j * nx + i); }
                while (q.Count > 0) { int k = q.Dequeue(), j = k / nx; foreach (var d in new[] { 1, -1, nx, -nx }) { int n = k + d; if (n < 0 || n >= nx * nz || seen[n] || !free[n]) continue; if ((d == 1 || d == -1) && n / nx != j) continue; seen[n] = true; q.Enqueue(n); } }
                for (int k = 0; k < nx * nz; k++) if (seen[k] && roof[k]) { float x = x0 + (k % nx) * cell, z = z0 + (k / nx) * cell; res.Add((rr.name, new Vector3(x, T.Gen.Height(x, z), z), tall[k])); }
            }
            return res;
        }
        // WORLD-CW-9: the place-jump key, as the director pressed it (comma: the next stop), twice round the four stops. After each jump:
        // health, the feet against the ground, the worst seen in the 6 s after, what he stands in. Then the 2 s cover is tried with a
        // real drop (6 m up, inside the cover: no hurt), and the same drop after the cover (it hurts: the test bites).
        static IEnumerator Run9()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            yield return Seconds(3f);
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f);
            var w = T.Player; var body = w.GetComponent<GE.Survival.Move.MoveBody>(); var cb = Object.FindAnyObjectByType<ColdBody>(); var fh = Object.FindAnyObjectByType<GE.Survival.Camp.FallHurt>();
            Say($"=== WORLD-CW-9, seed {T.Seed} ===  the place-jump (comma), twice round: {string.Join(" -> ", CrashWatchRig.SpotNames)}");
            Say($"fall damage is in this scene: {(fh ? "yes" : "NO")} (health on: {cb.Cold.healthOn}); the fall tracker was found: {(r.FallTrackerFound ? "yes" : "NO")}; health at the start {cb.Health:0.0}, warmth {cb.Warmth:0.0}; falls counted so far {body.Falls}");
            int bad = 0;
            for (int n = 0; n < 8; n++)
            {
                float h0 = cb.Health; int falls0 = body.Falls; float tj = Time.realtimeSinceStartup;
                r.Jump(r.SpotNow + 1); int k = r.SpotNow; var want = r.SpotAt(k);
                float held = 0f; while (r.Jumping && Time.realtimeSinceStartup - tj < 20f) { held = Time.realtimeSinceStartup - tj; yield return null; }
                var p0 = w.transform.position; float first = p0.y - w.SupportHeight(p0.x, p0.z);
                float worstUp = first, worstDown = first, minHealth = cb.Health, t1 = Time.time; bool everAir = false;
                while (Time.time - t1 < 6f)
                {
                    yield return null; var q = w.transform.position; float a = q.y - w.SupportHeight(q.x, q.z);
                    worstUp = Mathf.Max(worstUp, a); worstDown = Mathf.Min(worstDown, a); minHealth = Mathf.Min(minHealth, cb.Health); if (!w.Grounded) everAir = true;
                }
                var p = w.transform.position; float sup = w.SupportHeight(p.x, p.z), surf = T.Ground.SurfaceHeight(p.x, p.z), above = p.y - sup;
                // what he stands in: any collider other than his own and the land's chunks that overlaps his body (0.3 m wide, 0.2-1.7 m up)
                var inside = new List<string>();
                foreach (var c in Physics.OverlapCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.4f, 0.3f, ~0, QueryTriggerInteraction.Ignore))
                { if (c.transform.IsChildOf(w.transform) || c.name == "body keep-out" || c.GetComponentInParent<GE.Survival.Core.GroundChunks>() != null || c is MeshCollider mc && mc.GetComponentInParent<TerrainOne>() != null) continue; inside.Add(c.name); }
                bool over = false; RaycastHit hit = default; foreach (var rh in Physics.RaycastAll(p + Vector3.up * 30f, Vector3.down, 29.5f - Mathf.Max(0f, surf - p.y), ~0, QueryTriggerInteraction.Ignore)) if (!rh.collider.transform.IsChildOf(w.transform) && rh.collider.name != "body keep-out" && !(rh.collider is CharacterController)) { over = true; hit = rh; }
                bool ok = Mathf.Abs(cb.Health - h0) < 0.01f && minHealth >= h0 - 0.01f && Mathf.Abs(above) <= 0.2f && worstUp <= 0.2f && inside.Count == 0 && body.Falls == falls0 && !cb.Dying; if (!ok) bad++;
                Say($"cycle {n / 4 + 1} jump {n % 4 + 1} -> '{CrashWatchRig.SpotNames[k]}' ({Flat(want - r.SeatAt).magnitude:0} m from the seat): {(ok ? "OK" : "BAD")}");
                Say($"    health {h0:0.0} -> {cb.Health:0.0} (lowest in the 6 s after {minHealth:0.0}); falls counted {body.Falls - falls0}; dying {cb.Dying}");
                Say($"    feet against the ground he stands on: {first:+0.00;-0.00} m as he was let go, {above:+0.00;-0.00} m 6 s later (highest {worstUp:+0.00;-0.00}, lowest {worstDown:+0.00;-0.00}); off the ground at any time {(everAir ? "yes" : "no")}; snow top {surf - sup:0.00} m over his feet's ground");
                Say($"    {Flat(p - want).magnitude:0.0} m from the wanted point; inside something: {(inside.Count == 0 ? "no" : string.Join(", ", inside))}; something over his head within 30 m: {(over ? hit.collider.name + $" at {hit.point.y - p.y:0.0} m" : "no")}");
                Say($"    the jump: {r.LastJumpLine}");
            }
            Say($"RESULT the eight jumps: {8 - bad} OK, {bad} BAD; health now {cb.Health:0.0}; falls counted in all {body.Falls}");
            // the cover: 6 m up inside the 2 s after a jump -> no hurt; the same drop after the cover -> hurt (the fall rule still works)
            { r.Jump(r.SpotNow + 1); while (r.Jumping) yield return null; yield return null;
              float h0 = cb.Health; int f0 = body.Falls; var p = w.transform.position; float left = r.JumpGraceUntil - Time.time;
              w.Teleport(p + Vector3.up * 2.9f, w.Yaw); yield return Seconds(1.6f);
              Say($"the cover: lifted 2.9 m inside the cover ({left:0.0} s of it left) and dropped: health {h0:0.0} -> {cb.Health:0.0}, falls counted {body.Falls - f0} ({(Mathf.Abs(cb.Health - h0) < 0.01f && body.Falls == f0 ? "OK, no hurt" : "BAD")})");
              yield return Seconds(2f); h0 = cb.Health; f0 = body.Falls; p = w.transform.position; w.Teleport(p + Vector3.up * 2.9f, w.Yaw); yield return Seconds(2.5f);
              Say($"the control: the same 2.9 m drop after the cover ran out: health {h0:0.0} -> {cb.Health:0.0}, falls counted {body.Falls - f0}, the last drop read {body.LastDropM:0.00} m, hurt {body.LastFallHurt:0.0} ({(cb.Health < h0 - 0.01f ? "the fall rule still hurts" : "NO HURT: the control did not bite")})"); }
            Done(0);
        }
        // one night with the body standing in one place: a = the hull's best spot, no fire; b = beside a big fire in the open, fed; c = the hull's best spot with a fire, fed the same
        static IEnumerator Run8()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var wf = W; var sn = O.Snow; var sp = r.SpawnAt; var cs = cb.Cold; var ws = wf.W.Set; int restarts0 = N.Restarts;
            Say($"=== WORLD-CW-8 case {kase8}, seed {T.Seed} ===  start {r.StartFace}, warmth {cb.Warmth:0}, health {cb.Health:0}; a night is {DayClock.NightS(O.DaySettings.clock) / 60f:0.#} real minutes");
            Say($"  the body's rule in this world: zeroRule {cs.zeroRule} (zeroK {cs.zeroK}), healthOn {cs.healthOn}, neutral {cs.neutralC} C, k {cs.k}, pow {cs.pow}, gainX {cs.gainX}, rewarm {cs.rewarmPerS}/s at +{cs.fullRewarmC} C (always {cs.rewarmAlways}), insulation {cs.insulation}, health drain x{cs.healthDrainX}; stages: cold {cs.coldAt}, shivering {cs.shiverAt}, freezing {cs.freezeAt}, collapse {cs.collapseAt}");
            Say($"  the fire's heat on the body: x (1 - {wf.FireWindStripPerMs} x the wind on him), never under {wf.FireWindKeepMin}; warm pool {ws.warmPool}, edge {ws.warmEdgeM.x} + {ws.warmEdgeM.y} x sqrt(kW) m, top {ws.warmGroupMaxC} C");
            var wt = sn.WindToward; var lee = new Vector3(wt.x, 0f, wt.y).normalized; var cells = HullCells8(r);
            // the hull pair: the most sheltered standing cell that has room for a fire 1.3 m away under the same part (a clear 0.5 m disc of floor)
            Vector3 hullBody = sp, hullFire = sp; string part = "-"; float bestSh = -1f, pick = -1f; int cand = 0;
            var shOf = new float[cells.Count]; for (int i = 0; i < cells.Count; i++) { shOf[i] = cells[i].tall ? sn.ShelterAt(cells[i].at, 1.8f) : -1f; bestSh = Mathf.Max(bestSh, shOf[i]); }
            var disc = new int[cells.Count]; for (int i = 0; i < cells.Count; i++) disc[i] = -1;
            for (int i = 0; i < cells.Count; i++)
            {
                if (shOf[i] < bestSh - 0.05f) continue; cand++;
                for (int f = 0; f < cells.Count; f++)
                {
                    if (cells[f].part != cells[i].part) continue; float d = Flat(cells[f].at - cells[i].at).magnitude; if (d < 1.15f || d > 1.45f) continue;
                    if (disc[f] < 0) { int n = 0; foreach (var c in cells) if (Flat(c.at - cells[f].at).sqrMagnitude <= 0.2501f) n++; disc[f] = n; }
                    if (disc[f] < 13) continue;
                    float score = shOf[i] + 0.2f * sn.FireShelterAt(cells[f].at); if (score > pick) { pick = score; hullBody = cells[i].at; hullFire = cells[f].at; part = cells[i].part; }
                }
            }
            if (pick < 0f) { Say("  !! no standing spot in the hull has room for a fire 1.3 m away under the same part"); Done(2); yield break; }
            Say($"  the hull spot: in {part}, {Flat(hullBody - sp).magnitude:0.0} m from where he wakes; body shelter {sn.ShelterAt(hullBody, 1.8f):0.00} (the best standing cell anywhere in the hull: {bestSh:0.00}; {cand} cells within 0.05 of it); the fire's place 1.3 m from him: flame shelter {sn.FireShelterAt(hullFire):0.00}; wind toward ({wt.x:0.00}, {wt.y:0.00})");
            // the open big fire (2 logs, the same lay as the hull fire): the one whose lee side is least sheltered
            int bi = -1; float lo = 9f;
            for (int i = 0; i < r.FirePoints.Count; i++)
            {
                if (i >= r.FirePlan.Count || !r.FirePlan[i].StartsWith("big")) continue; var p = r.FirePoints[i] + lee * 1.3f; p.y = T.Gen.Height(p.x, p.z); float sh = sn.ShelterAt(p, 1.8f);
                Say($"  big fire F{i + 1} ({r.FirePlan[i]}), {Flat(r.FirePoints[i] - sp).magnitude:0} m from where he wakes, {Flat(r.FirePoints[i] - hullBody).magnitude:0} m from the hull spot: body shelter 1.3 m to its lee {sh:0.00}, flame shelter {sn.FireShelterAt(r.FirePoints[i]):0.00}");
                if (r.FirePlan[i].StartsWith("big (2") && sh < lo) { lo = sh; bi = i; }
            }
            Vector3 bodyAt, fireAt; List<WoodPiece> mine = null;
            List<WoodPiece> Lay(Vector3 at)
            {
                var list = new List<WoodPiece>(); at.y = wf.RestY(at, at, 0f, null);
                void Put(string k, float yaw, Vector3 off)
                {
                    float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == k) len = x.len;
                    var p = wf.W.Make(k, 0.1f, at, at + Vector3.forward * len); wf.W.Pieces.Add(p); wf.PlaceAt(p, at + off, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward); list.Add(p);
                }
                Put("log", 0f, new Vector3(-0.09f, 0f, 0f)); Put("log", 0f, new Vector3(0.09f, 0f, 0f)); Put("branch", 90f, Vector3.zero); Put("stick", 45f, Vector3.zero); Put("stick", 135f, Vector3.zero);
                foreach (var p in list) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; }
                return list;
            }
            if (kase8 == "b")
            {
                if (bi < 0) { Say("  !! no 2-log big fire on this site"); Done(2); yield break; }
                fireAt = r.FirePoints[bi]; bodyAt = fireAt + lee * 1.3f; mine = r.FireWood[bi]; Say($"  case b: he stands 1.3 m to the lee of F{bi + 1} (the least sheltered 2-log fire)");
            }
            else
            {
                bodyAt = hullBody; fireAt = hullFire;
                for (int i = 0; i < r.FirePoints.Count; i++)
                    if (Flat(r.FirePoints[i] - bodyAt).magnitude < 15f)
                    {
                        foreach (var p in r.FireWood[i]) for (int k = 0; k < p.S.Length; k++) { var g = p.S[k]; g.Heat = 0f; g.S = SegState.Cold; p.S[k] = g; }
                        Say($"  the site's own fire F{i + 1} is {Flat(r.FirePoints[i] - bodyAt).magnitude:0.0} m from the hull spot: the probe put it out, so only the case's own fire counts");
                    }
                if (kase8 == "c") { mine = Lay(fireAt); Say("  case c: a fire laid and lit 1.3 m from him in the hull: 2 logs, 1 branch, 2 sticks (the site's own 2-log lay)"); }
                else Say("  case a: no fire");
            }
            bodyAt.y = T.Gen.Height(bodyAt.x, bodyAt.z); float yaw = Mathf.Atan2((fireAt - bodyAt).x, (fireAt - bodyAt).z) * Mathf.Rad2Deg; O.Move.Place(bodyAt, yaw); var pt = O.Valley.Player.transform;
            { float head = -1f; foreach (var hit in Physics.RaycastAll(fireAt + Vector3.up * 0.3f, Vector3.up, 20f)) if (hit.collider.transform.IsChildOf(r.CrashRoot) && (head < 0f || hit.distance + 0.3f < head)) head = hit.distance + 0.3f;
              Say($"  over the fire's place: {(head > 0f ? $"a hull face {head:0.0} m up" : "open sky")}; the wood fire counts it as roofed (no snow on the wood): {wf.W.RoofedAt(fireAt + Vector3.up * 0.2f)}"); }
            // the camera for the stills: a hull cell 2.5-4 m from the fire (b: 4 m upwind of it)
            Vector3 camAt = fireAt - lee * 4f; camAt.y = T.Gen.Height(camAt.x, camAt.z); if (kase8 != "b") { float bd = -1f; foreach (var c in cells) { float d = Flat(c.at - fireAt).magnitude, db = Flat(c.at - bodyAt).magnitude; if (c.part == part && d <= 4f && db > 1.2f && d + 0.5f * db > bd) { bd = d + 0.5f * db; camAt = c.at; } } }
            Vector3 lookAt = (bodyAt + fireAt) * 0.5f + Vector3.up * 0.8f;
            float kw0 = -1f, lastFeedH = -99f, tBegin = Time.time, tStart = Time.realtimeSinceStartup, lastHalf = -1f, minW = 999f, minHealth = 999f; int fed = 0, moved = 0; string minWAt = "-", shiverAt = null, freezeAt = null, zeroAt = null, deadAt = null, feeds = ""; bool kept = false, midn = false, dawn = false;
            while (Time.realtimeSinceStartup - tStart < 1350f)
            {
                float h = O.Clock.HourNow, hn = Mathf.Repeat(h - 20f, 24f); if (hn > 11.2f && Time.time - tBegin > 30f) break;
                if (Flat(pt.position - bodyAt).magnitude > 0.4f) { O.Move.Place(bodyAt, yaw); moved++; }
                float kw = 0f; int flames = 0, embers = 0; float snowKg = 0f, kg = 0f, kgStart = 0f;
                if (mine != null) foreach (var p in mine) foreach (var g in p.S) { kw += g.Kw; kg += g.Kg; kgStart += g.Kg0; snowKg += g.SnowKg; if (g.S == SegState.Burning) flames++; else if (g.S == SegState.Ember) embers++; }
                if (mine != null && kw0 < 0f && Time.time - tBegin > 4f) { kw0 = kw; Say($"  the fire at the start: {kw0:0.0} kW; the feeding rule: one dry split log (11 cm, the site's kind) laid on whenever it falls under 75% of that, at most one per half game hour, at most 6 logs (the logs of the site's three other big fires)"); }
                if (mine != null && kw0 > 0f && kw < 0.75f * kw0 && fed < 6 && hn - lastFeedH > 0.5f)
                {
                    float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == "log") len = x.len; var at = fireAt; at.y = wf.RestY(at, at, 0f, null);
                    var p = wf.W.Make("log", 0.1f, at, at + Vector3.forward * len); wf.W.Pieces.Add(p); wf.PlaceAt(p, at + Vector3.up * 0.3f, Quaternion.Euler(0f, fed % 2 == 0 ? 90f : 0f, 0f) * Vector3.forward); mine.Add(p);
                    fed++; lastFeedH = hn; feeds += (feeds.Length > 0 ? ", " : "") + O.Clock.Face; Say($"  {O.Clock.Face}  log {fed} laid on (the fire was at {kw:0.0} kW)");
                }
                if (!kept)
                {
                    if (cb.Warmth < minW) { minW = cb.Warmth; minWAt = O.Clock.Face; } minHealth = Mathf.Min(minHealth, cb.Health);
                    if (shiverAt == null && cb.Warmth < cs.shiverAt) shiverAt = O.Clock.Face; if (freezeAt == null && cb.Warmth < cs.freezeAt) freezeAt = O.Clock.Face; if (zeroAt == null && cb.Warmth <= 0.01f) zeroAt = O.Clock.Face;
                    if (cb.Health <= 3f || cb.Dying || N.Restarts != restarts0) { deadAt = O.Clock.Face; kept = true; Say($"  !! {deadAt}: he is dead of cold here (health {cb.Health:0}); the probe keeps the body alive from here, so the warmth lines below are not real"); }
                }
                if (kept) { cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f); }
                if (Mathf.Floor(hn * 2f) != lastHalf)
                {
                    lastHalf = Mathf.Floor(hn * 2f); var rd = sn.Now; WoodGroup grp = null; float gd = 2f; foreach (var g in wf.W.Groups) { float d = Flat(g.At - fireAt).magnitude; if (d < gd) { gd = d; grp = g; } }
                    Say($"  {O.Clock.Face}  {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {rd.AirC:0.0} C | him: shelter {rd.Shelter:0.00}, wind {rd.WindMs:0.0} m/s, fire heat {cb.HeatNow:+0.0;-0.0} (kept {wf.WindKeepNow:0.00}), clothes {rd.ClothesC:+0.0;-0.0}, wet {-rd.WetC:+0.0;-0.0}, feels {cb.FeltNow:0.0} C, warmth {cb.RateNow:+0.00;-0.00}/s -> warmth {cb.Warmth:0}, health {cb.Health:0}{(kept ? " (kept alive)" : "")}"
                        + (mine != null ? $" | fire {kw:0.0} kW, {flames} flame, {embers} ember, wood left {(kgStart > 0f ? kg / kgStart : 0f):P0}, snow on it {snowKg:0.00} kg, flame {(grp != null ? grp.FlameM : 0f):0.0} m, wind on the flames {(grp != null ? grp.WindMs : -1f):0.0} m/s (flame shelter {sn.FireShelterAt(fireAt):0.00}), logs fed {fed}" : ""));
                }
                if (!midn && hn >= 4f) { midn = true; Shot($"cw8{kase8}_midnight", camAt + Vector3.up * 1.4f, lookAt, $"case {kase8} at {O.Clock.Face}: warmth {cb.Warmth:0}{(kept ? " (dead before; kept alive by the probe)" : "")}"); }
                if (!dawn && hn >= 10.4f) { dawn = true; Shot($"cw8{kase8}_before_dawn", camAt + Vector3.up * 1.4f, lookAt, $"case {kase8} at {O.Clock.Face}: warmth {cb.Warmth:0}{(kept ? " (dead before; kept alive by the probe)" : "")}"); }
                yield return null;
            }
            Say($"  RESULT case {kase8}: lowest warmth {minW:0} at {minWAt}, lowest health {minHealth:0}; shivering (under {cs.shiverAt}) from {shiverAt ?? "never"}; freezing (under {cs.freezeAt}) from {freezeAt ?? "never"}; warmth 0 at {zeroAt ?? "never"}; dead at {deadAt ?? "never"}; logs fed {fed}{(fed > 0 ? " at " + feeds : "")}; the probe put him back in place {moved} times; ended at {O.Clock.Face}");
            Done(0);
        }
        // WORLD-CW-10 (measure only, nothing in the game changes): the hull night on a crash-only fuel, thin wreck wood ("laths") too
        // long for one hand, so each is one hauled trip. Piles of them lie at the site's fire points. He goes for one when the fire
        // falls under feedKw; the trip is real time spent out at the pile (there and back at the walker's own speed in that snow).
        // modes: worked (every feed), miss1 (feed missAt is not fetched; he goes one gap later), miss2 (two in a row), open (the same
        // fed fire in the open), sticks (no feeding: the census and one lit stick, to read what today's wood gives).
        // WORLD-CW-14 (facts only, no game value changed): the warmth budget as distance, every crash fire's life, the ship pieces against the fires
        static IEnumerator Run14()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var sn = O.Snow; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var C = cb.Cold; var pt = O.Valley.Player.transform;
            float nightS = DayClock.NightS(O.DaySettings.clock), hourS = nightS / 12f; float h0g = O.Clock.HourNow;
            Say($"=== WORLD-CW-14 the walk budget, the fires' lives, the ship pieces, seed {T.Seed} ===  start {r.StartFace}; one game hour = {hourS:0.#} s real; warmth a second = {C.zeroK} x the felt number (zero rule {C.zeroRule}); shivering under {C.shiverAt}, freezing under {C.freezeAt}, collapse under {C.collapseAt}");
            var laid = new List<int>(); for (int i = 0; i < r.FireWood.Count; i++) if (r.FireWood[i].Count > 0) laid.Add(i);
            int wakeF = -1; { float bd = 1e9f; foreach (int i in laid) { float d = Flat(r.FirePoints[i] - sp).magnitude; if (d < bd) { bd = d; wakeF = i; } } }
            for (int i = 0; i < r.FirePoints.Count; i++) Say($"  F{i + 1}: {Flat(r.FirePoints[i] - sp).magnitude:0.0} m from where he wakes, {Flat(r.FirePoints[i] - r.HullFireAt).magnitude:0.0} m from the hull fire, {r.FireWood[i].Count} pieces ({string.Join(", ", r.FireWood[i].ConvertAll(x => $"{x.Kind} {x.Cm:0.#}cm"))}); plan: {(i < r.FirePlan.Count ? r.FirePlan[i] : "-")}");
            Say($"  the hull fire: {Flat(r.HullFireAt - sp).magnitude:0.0} m from where he wakes; the fire he wakes by: F{wakeF + 1}");
            for (int a = 0; a < laid.Count; a++) { string s = $"  F{laid[a] + 1} to the other laid fires, m:"; for (int b = 0; b < laid.Count; b++) if (a != b) s += $" F{laid[b] + 1} {Flat(r.FirePoints[laid[a]] - r.FirePoints[laid[b]]).magnitude:0}"; Say(s + $"; the hull fire {Flat(r.FirePoints[laid[a]] - r.HullFireAt).magnitude:0}"); }
            // the ship pieces against the fires
            if (r.CrashRoot)
            {
                Say("  the ship's pieces (LD model): name: m to the nearest laid fire (which) / m from the fire he wakes by / m from the hull fire");
                var rows = new List<(float d, string s)>(); var deb = new List<float>();
                foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>(true))
                {
                    string n = t.name; if (n.Contains("(Clone)")) continue;
                    bool main = (n.StartsWith("HULL_") && n.Split('_').Length == 2) || n.StartsWith("WING_") || n.StartsWith("ENG_") || n.StartsWith("PT_Loot") || n.StartsWith("PT_Bench") || n.StartsWith("PT_Log");
                    bool isDeb = n.StartsWith("DEB_"); if (!main && !isDeb) continue;
                    var mr = t.GetComponent<Renderer>(); var c = mr ? mr.bounds.center : t.position; float bd = 1e9f; int bi = -1;
                    foreach (int i in laid) { float d = Flat(c - r.FirePoints[i]).magnitude; if (d < bd) { bd = d; bi = i; } }
                    float dh = Flat(c - r.HullFireAt).magnitude; string who = $"F{bi + 1}"; if (dh < bd) { bd = dh; who = "the hull fire"; }
                    if (isDeb) { deb.Add(bd); continue; }
                    rows.Add((bd, $"    {n}: {bd:0.0} ({who}) / {(wakeF >= 0 ? Flat(c - r.FirePoints[wakeF]).magnitude : 0f):0.0} / {dh:0.0}"));
                }
                rows.Sort((a, b) => a.d.CompareTo(b.d)); foreach (var x in rows) Say(x.s);
                deb.Sort(); int n10 = 0, n20 = 0, n30 = 0, n40 = 0; foreach (float d in deb) { if (d <= 10f) n10++; if (d <= 20f) n20++; if (d <= 30f) n30++; if (d <= 40f) n40++; }
                Say($"    loose debris (DEB_, {deb.Count} pieces): within 10 m of a fire {n10}, 20 m {n20}, 30 m {n30}, 40 m {n40}; the farthest {(deb.Count > 0 ? deb[deb.Count - 1] : 0f):0.0} m");
            }
            // the open point: 35 m or more from every fire, the least sheltered of a ring
            Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count);
            Vector3 open = sp; { float best = 9f; for (int a = 0; a < 24; a++) for (float rad = 60f; rad <= 120f; rad += 20f) { var p = mid + Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward * rad; p.y = T.Gen.Height(p.x, p.z); float near = Flat(p - r.HullFireAt).magnitude; foreach (int i in laid) near = Mathf.Min(near, Flat(p - r.FirePoints[i]).magnitude); if (near < 35f) continue; float sh = sn.ReadingAt(p).Shelter + 0.001f * rad; if (sh < best) { best = sh; open = p; } } }
            Say($"  the open point for the cold: {Flat(open - sp).magnitude:0} m from where he wakes, shelter {sn.ReadingAt(open).Shelter:0.00}");
            // his real speed on the snow: W, then W + Shift, away from the wreck
            float walkMs = 1.4f, runMs = 3f;
            {
                var dir = Flat(sp - mid).sqrMagnitude > 1f ? Flat(sp - mid).normalized : Vector3.forward; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                O.Move.Place(sp, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 12f; } yield return Seconds(1f); In5.Begin();
                for (int pass = 0; pass < 2; pass++)
                {
                    In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, pass == 1); float t1 = Time.time; Vector3 p1 = pt.position, pm = p1; float tm = t1; string slices = ""; float len = pass == 0 ? 10f : 24f; bool marked = false; Vector3 pa = p1; float ta = t1;
                    while (Time.time - t1 < len)
                    {
                        if (T.Camera) T.Camera.Yaw = yaw; In5.Tick(); cb.Warmth = Mathf.Max(cb.Warmth, 80f); yield return null;
                        if (!marked && Time.time - t1 >= 2f) { marked = true; pa = pt.position; ta = Time.time; pm = pa; tm = ta; }
                        if (marked && Time.time - tm >= 4f) { slices += $" {Flat(pt.position - pm).magnitude / (Time.time - tm):0.00}"; pm = pt.position; tm = Time.time; }
                    }
                    float v = Flat(pt.position - pa).magnitude / Mathf.Max(0.01f, Time.time - ta); if (pass == 0) walkMs = v; else runMs = v;
                    Say($"  {(pass == 0 ? "walking (W)" : "running (W + Shift)")} on the snow away from the wreck: {v:0.00} m/s over {Time.time - ta:0} s (4 s slices:{slices}); he says he is {cb.Doing}; height change {pt.position.y - pa.y:+0.0;-0.0} m");
                    In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Tick(); yield return Seconds(0.5f);
                }
                In5.End(); O.Move.Place(sp, yaw + 180f); yield return Seconds(1f);
            }
            string Budget(float felt)
            {
                float rate = C.zeroK * felt; if (rate >= -0.001f) return "no loss";
                float tS = (100f - C.shiverAt) / -rate, tF = (100f - C.freezeAt) / -rate, t0w = 100f / -rate;
                return $"loses {-rate:0.00}/s: shivering after {tS:0} s = {tS * walkMs:0} m walking / {tS * runMs:0} m running one way (half that out and back); freezing after {tF:0} s = {tF * walkMs:0} / {tF * runMs:0} m; warmth 0 after {t0w:0} s = {t0w * walkMs:0} / {t0w * runMs:0} m";
            }
            float Edge(Vector3 f) { float far = 0f; for (int a = 0; a < 4; a++) { var d = Quaternion.Euler(0f, a * 90f + 20f, 0f) * Vector3.forward; for (float m = 0.5f; m <= 14f; m += 0.5f) { var p = f + d * m; p.y = T.Gen.Height(p.x, p.z); if (sn.ReadingAt(p).HeatC >= 1f) far = Mathf.Max(far, m); else break; } } return far; }
            float HeatNear(Vector3 f, float m) { float best = 0f; for (int a = 0; a < 4; a++) { var p = f + Quaternion.Euler(0f, a * 90f + 20f, 0f) * Vector3.forward * m; p.y = T.Gen.Height(p.x, p.z); best = Mathf.Max(best, sn.ReadingAt(p).HeatC); } return best; }
            Felt.Reading BestNear(Vector3 f, float m) { Felt.Reading br = default; float best = -999f; for (int a = 0; a < 4; a++) { var p = f + Quaternion.Euler(0f, a * 90f + 20f, 0f) * Vector3.forward * m; p.y = T.Gen.Height(p.x, p.z); var rd = sn.ReadingAt(p); if (rd.FeltC > best) { best = rd.FeltC; br = rd; } } return br; }
            string LightAt(Vector3 f) { Light bl = null; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Point && l.enabled && Flat(l.transform.position - f).magnitude < 2.5f && (bl == null || l.intensity > bl.intensity)) bl = l; return bl ? $"light reach {bl.range:0.0} m, strength {bl.intensity:0.0}" : "no light"; }
            int nF = r.FireWood.Count; var flameOut = new float[nF]; var glowOut = new float[nF]; var warmOut = new float[nF]; for (int i = 0; i < nF; i++) flameOut[i] = glowOut[i] = warmOut[i] = -1f;
            float hullFlameless = -1f, hullWarmOut = -1f; float Since() { float h = O.Clock.HourNow - h0g; return h < 0f ? h + 24f : h; }
            string Clock(float since) { if (since < 0f) return "never (to the morning)"; float h = Mathf.Repeat(h0g + since, 24f); return $"{Mathf.FloorToInt(h):00}:{Mathf.FloorToInt((h - Mathf.Floor(h)) * 60f):00} ({since:0.0} game h = {since * hourS / 60f:0.0} min of play after waking)"; }
            int lastHalf = -1; float tStart = Time.realtimeSinceStartup; bool pastMid = false; int warmTick = 0;
            while (Time.realtimeSinceStartup - tStart < 1100f)
            {
                float h = O.Clock.HourNow; if (h < 12f) pastMid = true; if (pastMid && h >= 7f && h < 19f) break;
                cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f);
                bool tick = (++warmTick % 30) == 0;
                for (int i = 0; i < nF; i++)
                {
                    if (r.FireWood[i].Count == 0) continue; FireLine(r, i, out float kw, out int b, out int e);
                    if (b == 0 && flameOut[i] < 0f) flameOut[i] = Since(); if (b > 0) flameOut[i] = -1f;
                    if (b + e == 0 && glowOut[i] < 0f) glowOut[i] = Since(); if (b + e > 0) glowOut[i] = -1f;
                    if (tick) { bool warm = HeatNear(r.FirePoints[i], 1.3f) >= 1f; if (!warm && warmOut[i] < 0f) warmOut[i] = Since(); if (warm) warmOut[i] = -1f; }
                }
                if (tick) { bool warm = HeatNear(r.HullFireAt, 1.3f) >= 1f; if (!warm && hullWarmOut < 0f) hullWarmOut = Since(); if (warm) hullWarmOut = -1f; }
                int half = Mathf.FloorToInt(h * 2f);
                if (half != lastHalf)
                {
                    lastHalf = half; var ro = sn.ReadingAt(open); var rw = sn.ReadingAt(sp); var rh = sn.ReadingAt(r.HullBodyAt);
                    Say($"  {O.Clock.Face}  {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {ro.AirC:0.0} C");
                    Say($"      in the open: feels {ro.FeltC:0.0} C (wind on him {ro.WindMs:0.0}, shelter {ro.Shelter:0.00}): {Budget(ro.FeltC)}");
                    Say($"      where he wakes: feels {rw.FeltC:0.0} C (fire heat {rw.HeatC:+0.0;-0.0}, shelter {rw.Shelter:0.00}): warmth {C.zeroK * rw.FeltC:+0.00;-0.00}/s | his place in the hull: feels {rh.FeltC:0.0} C (fire heat {rh.HeatC:+0.0;-0.0}, shelter {rh.Shelter:0.00}): warmth {C.zeroK * rh.FeltC:+0.00;-0.00}/s");
                    for (int i = 0; i < nF; i++)
                    {
                        if (r.FireWood[i].Count == 0) continue; var br = BestNear(r.FirePoints[i], 1.3f); float rate = C.zeroK * br.FeltC;
                        Say($"      {FireLine(r, i, out _, out _, out _)}; at 1.3 m: fire heat {br.HeatC:+0.0;-0.0}, feels {br.FeltC:0.0} C, warmth {rate:+0.00;-0.00}/s{(rate > 0.01f ? $" (from shivering {C.shiverAt:0} to full in {(100f - C.shiverAt) / rate:0} s, from 0 in {100f / rate:0} s)" : "")}; warm to {Edge(r.FirePoints[i]):0.0} m; {LightAt(r.FirePoints[i])}");
                    }
                    { var br = BestNear(r.HullFireAt, 1.3f); float rate = C.zeroK * br.FeltC; Say($"      the hull fire (unfed): at 1.3 m fire heat {br.HeatC:+0.0;-0.0}, feels {br.FeltC:0.0} C, warmth {rate:+0.00;-0.00}/s; warm to {Edge(r.HullFireAt):0.0} m; {LightAt(r.HullFireAt)}"); }
                }
                yield return null;
            }
            Say("  each fire unfed, as laid today:");
            for (int i = 0; i < nF; i++) if (r.FireWood[i].Count > 0) Say($"    F{i + 1} ({(i < r.FirePlan.Count ? r.FirePlan[i] : "-")}): flames end {Clock(flameOut[i])}; the last glow ends {Clock(glowOut[i])}; no warmth at 1.3 m from {Clock(warmOut[i])}");
            Say($"    the hull fire (2 wreck pieces, unfed): no warmth at 1.3 m from {Clock(hullWarmOut)}");
            Say($"RESULT cw14 seed {T.Seed}: walking {walkMs:0.00} m/s, running {runMs:0.00} m/s");
            Done(0);
        }
        // WORLD-CW-13a proof: with the axe, a run from the wood pile to the nearest tree he can fell (or, if none is made real, to the zone's edge:
        // the nearest a tree can stand), the felling time stood there, and the run back: warmth and health at each stage, three times in the night
        static IEnumerator Run15()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            yield return Seconds(3f);
            var sn = O.Snow; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var C = cb.Cold; var pt = O.Valley.Player.transform; var ax = Object.FindAnyObjectByType<WoodAxe>();
            Say($"=== WORLD-CW-13a the cleared zone and the tree trip, seed {T.Seed} ===  no tree he can fell within {r.S.noTreeM:0} m of the wake spot, a crash fire point or the hull fire; sight line {r.S.sightLineM:0} m");
            // the trees made real about the wake spot, the hull and a ring beyond the zone
            var seen = new List<WoodAxe.Standing>();
            var stops = new List<Vector3> { sp, r.HullFireAt }; Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count);
            for (int a = 0; a < 6; a++) stops.Add(mid + Quaternion.Euler(0f, a * 60f, 0f) * Vector3.forward * (r.S.noTreeM + 60f));
            foreach (var s0 in stops)
            {
                var p0 = s0; p0.y = T.Gen.Height(p0.x, p0.z); O.Move.Place(p0, 0f); yield return Seconds(3.5f); cb.Warmth = 100f; cb.Health = 100f;
                if (ax) foreach (var t in ax.Trees) if (t != null && t.Go && !t.Falling && !seen.Contains(t)) seen.Add(t);
            }
            float zoneIn = 1e9f; int inside = 0; foreach (var t in seen) { float z = r.ZoneDist(t.At); if (z <= r.S.noTreeM) inside++; zoneIn = Mathf.Min(zoneIn, z); }
            Say($"  trees he can fell, made real at the wake spot, the hull and six stops {r.S.noTreeM + 60f:0} m out: {seen.Count}; inside the zone: {inside}; the nearest to any crash fire point, the hull fire or the wake spot: {(seen.Count > 0 ? $"{zoneIn:0.0} m" : "none made real")}");
            foreach (var (label, at) in new[] { ("where he wakes", sp), ("the hull fire", r.HullFireAt), ("the wood pile", r.PileAt) })
            {
                seen.Sort((x, y) => Flat(x.At - at).sqrMagnitude.CompareTo(Flat(y.At - at).sqrMagnitude));
                string s = $"  nearest trees he can fell from {label}:"; for (int i = 0; i < seen.Count && i < 3; i++) s += $" {Flat(seen[i].At - at).magnitude:0.0} m ({(seen[i].Burnt ? "burnt " : "")}{seen[i].Name}, {seen[i].Need} strikes)"; Say(seen.Count > 0 ? s : s + " none made real");
            }
            { var tt = Object.FindAnyObjectByType<TerrainTrees>(); Say($"  the land's drawn scatter trees (TerrainTrees, not in the axe's list: nothing fells them): {(tt ? tt.Count.ToString() : "no such component in the scene")}"); }
            Say($"  taken away by the zone so far: {r.TreesCleared} trees; standing in their place: {r.CharredStumps} charred stumps, {r.CharredSnags} charred snags, {r.CharredTrunks} flattened trunks (stand-in look)");
            // the target of the trip: the nearest tree to the pile, else the zone's edge straight out from the pile
            Vector3 pile = r.PileAt; pile.y = T.Gen.Height(pile.x, pile.z); Vector3 target; int need = 13; string what;
            if (seen.Count > 0) { seen.Sort((x, y) => Flat(x.At - pile).sqrMagnitude.CompareTo(Flat(y.At - pile).sqrMagnitude)); target = seen[0].At; need = seen[0].Need; what = $"the nearest tree ({(seen[0].Burnt ? "burnt " : "")}{seen[0].Name}, {need} strikes)"; }
            else { var d = Flat(pile - mid).sqrMagnitude > 1f ? Flat(pile - mid).normalized : Vector3.forward; target = pile; for (float m = 5f; m < 400f; m += 5f) { target = pile + d * m; if (r.ZoneDist(target) > r.S.noTreeM) break; } what = "the zone's edge (the nearest a tree can stand; a dead tree of 13 strikes taken)"; }
            target.y = T.Gen.Height(target.x, target.z); float fellS = need * 1.6f;
            Say($"  the trip: from the wood pile to {what}, {Flat(target - pile).magnitude:0.0} m, {fellS:0} s of felling there, and back; he runs (W + Shift)");
            O.Move.Place(r.HullBodyAt, 0f); In5.Begin(); bool blizzDone = false; int trip = 0; float tStart = Time.realtimeSinceStartup;
            float[] at3 = { 21f, 23f };
            while (Time.realtimeSinceStartup - tStart < 900f && trip < 3)
            {
                float h = O.Clock.HourNow; cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f);
                bool go = trip < 2 ? (h >= at3[trip] || h < 12f) : (!blizzDone && (sn.Weather.Kind == WeatherKind.Blizzard || (h < 12f && h >= 1.5f)));
                if (!go) { yield return null; continue; }
                trip++; if (trip == 3) blizzDone = true;
                O.Move.Place(pile, 0f); yield return Seconds(0.5f); cb.Warmth = 100f; cb.Health = 100f; var ro = sn.ReadingAt(target);
                Say($"  trip {trip} at {O.Clock.Face}: {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s; at the target it feels {ro.FeltC:0.0} C (shelter {ro.Shelter:0.00}); warmth 100, health 100 at the pile");
                float t0 = Time.time; float zeroAt = -1f; string dead = null; int restarts0 = N.Restarts;
                for (int leg = 0; leg < 2; leg++)
                {
                    var goal = leg == 0 ? target : pile; float tl = Time.time; Vector3 last = pt.position; float lastT = Time.time, sideUntil = 0f; int stuck = 0;
                    while (Flat(goal - pt.position).magnitude > 1.6f && Time.time - tl < 120f)
                    {
                        var dd = Flat(goal - pt.position); if (T.Camera) { T.Camera.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; T.Camera.Pitch = 12f; }
                        In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); In5.Hold(Key.D, Time.time < sideUntil); In5.Tick();
                        if (Time.time - lastT > 1.5f) { if (Flat(pt.position - last).magnitude < 0.6f) { stuck++; sideUntil = Time.time + 1.2f; } last = pt.position; lastT = Time.time; }
                        if (cb.Warmth <= 0f && zeroAt < 0f) zeroAt = Time.time - t0;
                        if (N.Restarts != restarts0 || cb.Health <= 12f) { dead = $"DYING (health {cb.Health:0}, the probe stops the trip before the scene restarts) {Time.time - t0:0} s into the trip, {Flat(pt.position - pile).magnitude:0} m from the pile, {(leg == 0 ? "on the way out" : "on the way back")}"; cb.Health = 100f; cb.Warmth = 100f; break; }
                        yield return null;
                    }
                    In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); In5.Tick();
                    if (dead != null) break;
                    Say($"      {(leg == 0 ? "at the tree" : "back at the pile")} after {Time.time - tl:0} s of running ({Flat(goal - pt.position).magnitude:0.0} m short, side-steps {stuck}): warmth {cb.Warmth:0}, health {cb.Health:0}");
                    if (leg == 0)
                    {
                        float tf = Time.time; bool six = false;
                        while (Time.time - tf < fellS) { if (!six && Time.time - tf >= 6.4f) { six = true; Say($"      after 6 s there (a thin burnt tree's felling): warmth {cb.Warmth:0}, health {cb.Health:0}"); } if (cb.Warmth <= 0f && zeroAt < 0f) zeroAt = Time.time - t0; if (N.Restarts != restarts0 || cb.Health <= 12f) { dead = $"DYING at the tree (health {cb.Health:0}), {Time.time - t0:0} s into the trip"; cb.Health = 100f; cb.Warmth = 100f; break; } yield return null; }
                        if (dead != null) break;
                        Say($"      after {fellS:0} s of felling: warmth {cb.Warmth:0}, health {cb.Health:0}");
                    }
                }
                Say($"      trip {trip}: {(dead ?? $"home after {Time.time - t0:0} s: warmth {cb.Warmth:0}, health {cb.Health:0}")}{(zeroAt >= 0f ? $"; warmth reached 0 at {zeroAt:0} s" : "; warmth never 0")} (a wreck trip costs 3 to 15 warmth and no health)");
                restarts0 = N.Restarts; yield return Seconds(1f); cb.Warmth = 100f; cb.Health = 100f; O.Move.Place(r.HullBodyAt, 0f); yield return Seconds(1f);
            }
            In5.End(); Say($"RESULT cw15 seed {T.Seed}: {trip} trips"); Done(0);
        }
        // WORLD-CW-16 (Lead 12-22, facts only): where trees he can fell come from and what stands past the zone; the crash fires in a
        // dusk wind of 6 m/s (set in memory for this run only, put back at the end); one wreck piece struck with the axe's own Hit
        static IEnumerator Run16()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var sn = O.Snow; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var C = cb.Cold; var wf = W; var ns = N; var g = O.Valley.Ground;
            var axe = Object.FindAnyObjectByType<WoodAxe>();
            Say($"=== WORLD-CW-16 trees past the zone, the wind field, the axe on a wreck piece, seed {T.Seed} ===  start {r.StartFace}, now {O.Clock.Face}");
            // ---- A. trees ----
            float wx = g.Nx * g.Cell, wz = g.Nz * g.Cell; var gc = new Vector3(g.Origin.x + wx * 0.5f, 0f, g.Origin.y + wz * 0.5f);
            Say($"  A. the fine ground window (trees are planted only inside it, once, at the start): {wx:0} x {wz:0} m; its middle is {Flat(gc - sp).magnitude:0} m from where he wakes; the wake spot is {Mathf.Min(Mathf.Min(sp.x - g.Origin.x, g.Origin.x + wx - sp.x), Mathf.Min(sp.z - g.Origin.y, g.Origin.y + wz - sp.z)):0} m from its nearest edge");
            Say($"  the camp point every planter measures from: {Flat(wf.CampAt - sp).magnitude:0.0} m from where he wakes (night scene's camp {Flat(ns.Camp - sp).magnitude:0.0} m); night settings: stand of {ns.Settings.standTrees} at {ns.Settings.forestM:0}-{ns.Settings.forestM + ns.Settings.forestDepthM:0} m over {ns.Settings.forestArcDeg:0} deg upwind, snags at {string.Join(" / ", System.Array.ConvertAll(ns.Settings.snagM, x => x.ToString("0")))} m");
            Say($"  in the axe's list now: {axe.Trees.Count} trees; taken away by the zone: {r.TreesCleared}; the zone {r.S.noTreeM:0} m");
            {
                var tt = Object.FindAnyObjectByType<TerrainTrees>(); var spots = new List<(Vector3 at, float r)>(); if (tt) tt.StandingNear(sp, 700f, spots);
                var outs = new List<(float z, Vector3 at)>(); int inZone = 0, start = 0;
                foreach (var s in spots) { float z = r.ZoneDist(s.at); if (Flat(s.at - sp).magnitude < 58f) { start++; continue; } if (z <= r.S.noTreeM) inZone++; else outs.Add((z, s.at)); }
                outs.Sort((a, b) => a.z.CompareTo(b.z));
                int[] ring = new int[5]; float[] edge = { 110f, 150f, 200f, 300f, 1e9f }; foreach (var o in outs) for (int k = 0; k < 5; k++) if (o.z <= edge[k]) { ring[k]++; break; }
                Say($"  the land's drawn scatter trees within 700 m (TerrainTrees: one chance of {(tt ? tt.chance : 0f):0.00} per {(tt ? tt.cellM : 0f):0} m cell, none within {(tt ? tt.clearM : 0f):0} m of the start; drawn only): {spots.Count} in all; {start} are the start's own drawn copies; {inZone} lie inside the zone; outside it, by distance to the nearest crash fire or the wake spot: {r.S.noTreeM:0}-110 m {ring[0]}, 110-150 m {ring[1]}, 150-200 m {ring[2]}, 200-300 m {ring[3]}, farther {ring[4]}");
                string s5 = ""; for (int k = 0; k < Mathf.Min(6, outs.Count); k++) s5 += $" [{outs[k].z:0} m from the zone's nearest point, {Flat(outs[k].at - sp).magnitude:0} m from the wake spot, {Flat(outs[k].at - r.HullFireAt).magnitude:0} m from the hull fire]";
                Say($"  the nearest scatter trees outside the zone:{(s5 == "" ? " none" : s5)}");
                if (outs.Count > 1) { float gap = 0f; int n = Mathf.Min(8, outs.Count); for (int a = 0; a < n; a++) { float bd = 1e9f; for (int b = 0; b < outs.Count; b++) if (a != b) bd = Mathf.Min(bd, Flat(outs[a].at - outs[b].at).magnitude); gap += bd; } Say($"  each of those {n} stands {gap / n:0} m from its nearest neighbour on average (lone trees, no stand)"); }
            }
            // ---- B. the wind field ----
            var laid = new List<int>(); for (int i = 0; i < r.FireWood.Count; i++) if (r.FireWood[i].Count > 0) laid.Add(i);
            var wt = new Vector3(sn.WindToward.x, 0f, sn.WindToward.y).normalized;
            float HullKw() { float k = 0f; foreach (var p in r.HullFireWood) foreach (var sg in p.S) k += sg.Kw; return k; }
            // ---- C. the axe on a wreck piece ----
            {
                var fireAt = r.HullFireAt; var bodyAt = r.HullBodyAt; var toFire = Flat(fireAt - bodyAt).normalized; float yaw = Mathf.Atan2(toFire.x, toFire.z) * Mathf.Rad2Deg; var tan = Vector3.Cross(Vector3.up, toFire);
                O.Move.Place(bodyAt, yaw); if (T.Camera) T.Camera.Yaw = yaw; yield return Seconds(0.5f);
                string Desc(WoodPiece q) => $"{q.Kind} {q.Cm:0.0} cm x {q.Len:0.00} m, {ArmfulSettings.KgOf(q):0.00} kg, one-at-a-time flag {(q.Alone ? "ON" : "off")}, armful cost {ArmfulSettings.Live.CostOf(q)} of a budget of {ArmfulSettings.Live.budget}";
                var p = r.WreckWood(false, bodyAt - toFire * 0.35f, tan); yield return Seconds(0.6f); /* AXE-MIX-1: the axe reaches 1.3 m from his chest; at 0.8 m the piece lay out of it */
                Say($"  C. a fresh wreck piece laid 0.35 m behind him: {Desc(p)}; the cut rule's next cut on it: {axe.CutL(p, new Stem { ButtCm = p.Cm, TopCm = p.Cm, Len = p.Len }):0.00} m (0 = no cut)");
                var before = new HashSet<WoodPiece>(wf.W.Pieces); wf.AimTest = p; yield return null; yield return null; int strikes = 0; string words = "";
                for (int k = 0; k < 14 && wf.W.Pieces.Contains(p); k++) { string say0 = wf.LastSay; bool hit = axe.Hit(p.Mid); strikes++; yield return Seconds(0.45f); if (wf.LastSay != say0) words += $" [{strikes}: {wf.LastSay}]"; if (!hit) { words += $" [{strikes}: the strike did nothing]"; break; } if (wf.LastSay != say0 && wf.W.Pieces.Contains(p) && k >= 1) break; }
                wf.AimTest = null; var made = new List<WoodPiece>(); foreach (var q in wf.W.Pieces) if (!before.Contains(q)) made.Add(q);
                Say($"     struck with the axe's own strike (aimed at it) {strikes} times: {(wf.W.Pieces.Contains(p) ? "NOT cut" : $"cut into {made.Count}")}; the game said:{(words == "" ? " nothing" : words)}");
                foreach (var q in made) Say($"       made: {Desc(q)}");
                var feed = made.Count > 0 ? made : new List<WoodPiece> { p };
                // carry: the game's own take, one after the other
                int got = 0; foreach (var q in feed) { bool tk = wf.TakeIntoHand(q); yield return Seconds(0.5f); if (tk) got++; Say($"       taken into the hand: {(tk ? "yes" : "NO")} ({q.Kind} {q.Len:0.00} m); arm load now {wf.ArmLoad}; the game said: {wf.LastSay}"); }
                // feed: the crosshair on the hot wood, the game's own set-down
                Vector3 Hot() { Vector3 sum = Vector3.zero; float w = 0f; foreach (var o in r.HullFireWood) foreach (var sg in o.S) if (sg.S == SegState.Burning || sg.S == SegState.Ember) { sum += sg.At * (sg.Kw + 0.05f); w += sg.Kw + 0.05f; } return w > 0f ? sum / w : fireAt; }
                In5.Begin(); int fed0 = wf.Fed, downs = 0;
                for (int k = 0; k < got; k++)
                {
                    float ta = Time.time; while (Time.time - ta < 0.7f) { var cam = Cam(); if (cam && T.Camera) { var d3 = Hot() + Vector3.up * 0.08f - cam.transform.position; if (d3.sqrMagnitude > 0.01f) { T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.y / d3.magnitude, -1f, 1f)) * Mathf.Rad2Deg; } } In5.Tick(); yield return null; }
                    if (wf.SetDown()) downs++; yield return Seconds(0.6f);
                }
                In5.End(); Say($"     set down by the game's own set-down {downs} of {got}; counted as fed {wf.Fed - fed0}; the hull fire was {HullKw():0.0} kW");
                { float t0 = Time.time; while (Time.time - t0 < 45f) { cb.Warmth = Mathf.Max(cb.Warmth, 70f); yield return null; } }
                foreach (var q in feed) { int b = 0, e = 0; if (wf.W.Pieces.Contains(q)) foreach (var sg in q.S) { if (sg.S == SegState.Burning) b++; else if (sg.S == SegState.Ember) e++; } Say($"       45 s later: {q.Kind} {q.Len:0.00} m: {(wf.W.Pieces.Contains(q) ? $"{b} segments burning, {e} ember of {q.S.Length}; {Flat(q.Mid - Hot()).magnitude:0.00} m from the hot wood" : "burnt away")}"); }
            }
            string Spot(Vector3 f, float m)
            {
                Felt.Reading br = default; float best = -999f, sum = 0f; int bestA = 0; var lee = default(Felt.Reading);
                for (int a = 0; a < 12; a++) { var p = f + Quaternion.Euler(0f, a * 30f, 0f) * wt * m; p.y = T.Gen.Height(p.x, p.z); var rd = sn.ReadingAt(p); sum += rd.FeltC; if (a == 0) lee = rd; if (rd.FeltC > best) { best = rd.FeltC; br = rd; bestA = a; } }
                float rate = C.zeroK * best;
                return $"at {m:0.0} m: best side feels {best:+0.0;-0.0} (heat +{br.HeatC:0.0}, wind on him {br.WindMs:0.0}, shelter {br.Shelter:0.00}, {bestA * 30} deg round from downwind) = {rate:+0.00;-0.00}/s{(rate > 0.01f ? $", 45 to 100 in {55f / rate:0} s" : ", NO refill")}; downwind side {lee.FeltC:+0.0;-0.0}; all-round average {sum / 12f:+0.0;-0.0}";
            }
            void Field(string label)
            {
                var o = sn.ReadingAt(sp + wt * 0f); Say($"  -- {label}: {O.Clock.Face}, {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {o.AirC:0.0} C");
                { Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count); Vector3 open = sp; float bestS = 9f; for (int a = 0; a < 24; a++) for (float rad = 60f; rad <= 120f; rad += 20f) { var p = mid + Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward * rad; p.y = T.Gen.Height(p.x, p.z); float near = Flat(p - r.HullFireAt).magnitude; foreach (int i in laid) near = Mathf.Min(near, Flat(p - r.FirePoints[i]).magnitude); if (near < 35f) continue; float sh = sn.ReadingAt(p).Shelter + 0.001f * rad; if (sh < bestS) { bestS = sh; open = p; } }
                  var rd = sn.ReadingAt(open); Say($"     in the open: feels {rd.FeltC:0.0} (wind on him {rd.WindMs:0.0}) = {C.zeroK * rd.FeltC:0.00}/s; shivering after {(rd.FeltC < 0f ? 55f / (-C.zeroK * rd.FeltC) : 999f):0} s"); }
                foreach (int i in laid) { FireLine(r, i, out float kw, out int b, out int e); var f = r.FirePoints[i]; Say($"     F{i + 1}: {kw:0.0} kW, {b} burning / {e} ember; the fire's own shelter {sn.FireShelterAt(f):0.00}; {Spot(f, 1.0f)}; {Spot(f, 1.3f)}"); }
                { var f = r.HullFireAt; int b = 0, e = 0; foreach (var p in r.HullFireWood) foreach (var sg in p.S) { if (sg.S == SegState.Burning) b++; else if (sg.S == SegState.Ember) e++; } Say($"     the hull fire: {HullKw():0.0} kW, {b} burning / {e} ember; the fire's own shelter {sn.FireShelterAt(f):0.00}; {Spot(f, 1.0f)}; {Spot(f, 1.3f)}; his place there feels {sn.ReadingAt(r.HullBodyAt).FeltC:+0.0;-0.0}"); }
            }
            Say($"  B. the wind blows toward ({wt.x:0.00}, {wt.z:0.00}); felt strip rule: fires lose from {wf.W.Set.windStripFromMs:0} m/s, fully at {wf.W.Set.windStripFullMs:0} m/s");
            cb.Warmth = 100f; cb.Health = 100f; Field("calm, as laid today");
            float dusk0 = ns.Settings.duskWindMs; ns.Settings.duskWindMs = 6f;
            { float t0 = Time.time; while (Time.time - t0 < 25f) { cb.Warmth = Mathf.Max(cb.Warmth, 70f); cb.Health = 100f; yield return null; } } Field("dusk wind 6 m/s, 25 s on");
            { float t0 = Time.time; while (Time.time - t0 < 35f) { cb.Warmth = Mathf.Max(cb.Warmth, 70f); cb.Health = 100f; yield return null; } } Field("dusk wind 6 m/s, 60 s on");
            ns.Settings.duskWindMs = dusk0; Say($"  the dusk wind put back to {dusk0:0.0} m/s (never written to disk)");
            { float t0 = Time.time; while (Time.time - t0 < 4f) { cb.Warmth = Mathf.Max(cb.Warmth, 70f); yield return null; } }
            Say($"RESULT cw16 seed {T.Seed}: done"); Done(0);
        }

        // WORLD-CW-16 items 4-6 (Lead 12-22, facts only): what collecting costs in seconds: his speed empty and loaded, the F take and
        // the Q set-down by real keys, the axe's swing time, and what there is to search near the crash
        static IEnumerator Run17()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var sn = O.Snow; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var wf = W; var pt = O.Valley.Player.transform;
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var lr = Object.FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var mb = Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>();
            Say($"=== WORLD-CW-16 what collecting costs, seed {T.Seed} ===  start {r.StartFace}");
            Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count);
            var dir = Flat(sp - mid).sqrMagnitude > 1f ? Flat(sp - mid).normalized : Vector3.forward; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; var tan = Vector3.Cross(Vector3.up, dir);
            In5.Begin();
            // the take and the set-down by real keys
            var ground = sp + dir * 6f; ground.y = T.Gen.Height(ground.x, ground.z);
            for (int n = 0; n < 3; n++)
            {
                O.Move.Place(ground, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 35f; } yield return Seconds(0.6f);
                var p = r.WreckWood(false, ground + dir * 1.0f, tan); yield return Seconds(0.5f); wf.AimTest = p;
                for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; }
                float t0 = Time.time; In5.Hold(Key.F, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.F, false);
                float until = Time.time + 2f; while (!p.Held && Time.time < until) { In5.Tick(); yield return null; }
                float took = Time.time - t0; bool held = p.Held; string say1 = wf.LastSay; wf.AimTest = null;
                float t1 = Time.time; In5.Hold(Key.Q, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.Q, false);
                until = Time.time + 2f; while (p.Held && Time.time < until) { In5.Tick(); yield return null; }
                Say($"  take {n + 1}: F tapped on a wreck piece 1 m ahead: {(held ? $"in his hands after {took:0.00} s" : "NOT taken in 2 s")} (the game said: {say1}); Q tapped: {(p.Held ? "NOT set down in 2 s" : $"down after {Time.time - t1:0.00} s")} (the game said: {wf.LastSay})");
                if (wf.W.Pieces.Contains(p) && !p.Held) { wf.W.Pieces.Remove(p); }
                yield return Seconds(0.3f);
            }
            // speeds: empty, one wreck piece, two cut sticks
            WoodPiece carried = null; var sticks = new List<WoodPiece>();
            for (int load = 0; load < 3; load++)
            {
                O.Move.Place(ground, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 12f; } yield return Seconds(0.8f);
                string what = "empty hands";
                if (load == 1) { carried = r.WreckWood(false, ground + dir * 1.0f, tan); yield return Seconds(0.5f); bool tk = wf.TakeIntoHand(carried); what = $"one wreck piece in the hands ({(tk ? "taken" : "NOT taken")}, {ArmfulSettings.KgOf(carried):0.00} kg)"; }
                if (load == 2)
                {
                    if (carried != null && carried.Held) { wf.SetDown(); yield return Seconds(0.4f); }
                    for (int n = 0; n < 5; n++)
                    {
                        var p = r.WreckWood(false, ground + dir * 0.35f + tan * (n * 0.2f - 0.4f), dir); /* AXE-MIX-1: inside the axe's 1.3 m reach (was 1.0 m ahead) */ yield return Seconds(0.3f); var before = new HashSet<WoodPiece>(wf.W.Pieces); wf.AimTest = p; yield return null; yield return null;
                        for (int k = 0; k < 6 && wf.W.Pieces.Contains(p); k++) { axe.Hit(p.Mid); yield return null; }
                        wf.AimTest = null; foreach (var q in wf.W.Pieces) if (!before.Contains(q)) sticks.Add(q);
                    }
                    int got = 0; foreach (var q in sticks) if (wf.TakeIntoHand(q)) got++; yield return Seconds(0.4f);
                    what = $"an armful: {got} of {sticks.Count} cut sticks in the arms (arm load {wf.ArmLoad} of {ArmfulSettings.Live.budget})";
                }
                for (int pass = 0; pass < 2; pass++)
                {
                    In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, pass == 1); float t1 = Time.time; bool marked = false; Vector3 pa = pt.position; float ta = t1; float st0 = mb ? mb.Stamina : -1f;
                    while (Time.time - t1 < 9f) { if (T.Camera) T.Camera.Yaw = yaw; In5.Tick(); cb.Warmth = Mathf.Max(cb.Warmth, 80f); cb.Health = 100f; yield return null; if (!marked && Time.time - t1 >= 2f) { marked = true; pa = pt.position; ta = Time.time; } }
                    Say($"  {what}, {(pass == 0 ? "walking (W)" : "running (W + Shift)")}: {Flat(pt.position - pa).magnitude / Mathf.Max(0.01f, Time.time - ta):0.00} m/s over {Time.time - ta:0} s; stamina {st0:0} -> {(mb ? mb.Stamina : -1f):0}; height change {pt.position.y - pa.y:+0.0;-0.0} m; still carrying: {wf.Hands.Count}");
                    In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Tick(); yield return Seconds(0.4f); O.Move.Place(ground, yaw); yield return Seconds(1.5f); if (mb) { float tr = Time.time; while (mb.Stamina < 95f && Time.time - tr < 20f) { cb.Warmth = Mathf.Max(cb.Warmth, 80f); yield return null; } }
                }
            }
            In5.End();
            Say($"  the axe: one swing takes {(lr ? lr.AxeSwingS : -1f):0.00} s (x {(mb ? mb.SwingTimeMul : 1f):0.00} now; x 1.4 when exhausted); a wreck piece is cut by 2 swings; a swing costs {(mb ? mb.Settings.stamina.swingCost : -1f):0} stamina of {(mb ? mb.Settings.stamina.max : -1f):0}");
            // what there is to search
            { var fd = Object.FindAnyObjectByType<GE.Survival.Camp.FrozenDead>(); if (!fd) Say("  frozen dead: no such component in the scene"); else { int near = 0; float nd = 1e9f; foreach (var b in fd.Bodies) { float d = r.ZoneDist(b.At); nd = Mathf.Min(nd, d); if (d <= 60f) near++; } Say($"  frozen dead (hold F to search): {fd.Bodies.Count} bodies in the world as made; {near} within 60 m of a crash fire or the wake spot; the nearest {(fd.Bodies.Count > 0 ? $"{nd:0} m" : "-")}"); } }
            { MonoBehaviour ir = null; foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "ItemsRig") ir = m; Say(ir ? $"  small things on the ground (the items rig): {ir.GetType().GetProperty("Things")?.GetValue(ir)} made in the cells near him; picked up by a tap of F within 2 m" : "  the items rig: not in the scene"); }
            { int loot = 0, bench = 0; foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) { if (tr.name.StartsWith("PT_Loot")) loot++; if (tr.name.StartsWith("PT_Bench")) bench++; } Say($"  the Level Designer's points in the crash model: {loot} loot points, {bench} bench point (markers only: nothing can be taken or opened at them today)"); }
            Say($"RESULT cw17 seed {T.Seed}: done"); Done(0);
        }

        // WORLD-CW-17 (Lead 12-22): the first patrol, the rifle, the ammo cases, the day-two stand. Bots prove no bugs; the balance is the director's.
        //   -cw19 [-cw19axe: he takes the axe first] [-cw19wait: he does not shoot for the first 25 s they are on him]
        // CW-17: an older night run with the patrol on (-cwPatrol); this stands in for his rifle: one unit within 10 m falls every half second
        static bool PatrolNight => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwPatrol") >= 0;
        static float guardT; static int guardKills, guardSeen;
        // ================= WORLD-CW-18 =================
        // the crash fires as the plan's heat stops (what burns at 20:00, the warmth each gives, when each dies, one cold piece laid on a
        // dead one), the search of every place in the finds table by a held F, the two fight spots, the health lost at warmth 0
        static float pw0 = -1f, pa0 = -1f;
        static IEnumerator Run20()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; // this run: no patrol (the fight is the -cw19 run)
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var p = CrashWatchPatrol.I; var se = CrashWatchSearch.I; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var sn = O.Snow;
            Say($"=== WORLD-CW-18, seed {T.Seed} ===  start {r.StartFace}; plan fires {(r.S.planFires ? "ON" : "off")}");
            int fails = 0; void Check(bool ok, string what) { if (!ok) fails++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
            float GY(Vector3 q) => T.Ground != null && T.Ground.Contains(q.x, q.z) ? T.Ground.SurfaceHeight(q.x, q.z) : T.Gen.Height(q.x, q.z);
            int nF = r.FirePoints.Count; var flameOut = new string[nF]; var glowOut = new string[nF]; var ringGone = new string[nF]; var ring0 = new float[nF]; var felt0 = new float[nF]; var kw0 = new float[nF]; var flameOutT = new float[nF]; for (int i = 0; i < nF; i++) flameOutT[i] = -1f;
            float Ring(Vector3 at, out float felt1)
            {
                felt1 = -99f; float best = 0f;
                for (int a = 0; a < 4; a++) { var dir = Quaternion.Euler(0f, a * 90f + 20f, 0f) * Vector3.forward; for (float d = 1f; d <= 10f; d += 1f) { var q = at + dir * d; q.y = GY(q); var rd = sn.ReadingAt(q); if (d == 1f) felt1 = Mathf.Max(felt1, rd.FeltC); if (rd.FeltC >= 0f) best = Mathf.Max(best, d); else break; } }
                return best;
            }
            bool keep = true; int lastHalf = -1; float lastRing = -99f;
            void Track()
            {
                if (keep && cb) { cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f); }
                for (int i = 0; i < nF; i++)
                {
                    FireLine(r, i, out _, out int b, out int e);
                    if (b == 0 && flameOut[i] == null) { flameOut[i] = O.Clock.Face; flameOutT[i] = Time.time; } if (b > 0) { flameOut[i] = null; flameOutT[i] = -1f; }
                    if (b == 0 && e == 0 && glowOut[i] == null) glowOut[i] = O.Clock.Face; if (b + e > 0) glowOut[i] = null;
                }
                if (Time.time - lastRing > 8f) { lastRing = Time.time; for (int i = 0; i < nF; i++) { if (r.FireWood[i].Count == 0) continue; float rg = Ring(r.FirePoints[i], out _); if (rg < 2f && ringGone[i] == null) ringGone[i] = O.Clock.Face; if (rg >= 2f) ringGone[i] = null; } }
                int half = Mathf.FloorToInt(O.Clock.HourNow * 2f);
                if (half != lastHalf)
                {
                    lastHalf = half; string line = "";
                    for (int i = 0; i < nF; i++) { if (r.FireWood[i].Count == 0) continue; float rg = Ring(r.FirePoints[i], out float f1); FireLine(r, i, out float kw, out int b, out int e); line += $"\n      {r.FireName(i)}: {kw:0.0} kW, {b} flame / {e} ember segments; at 1 m he feels {f1:+0.0;-0.0} C (warmth {0.104f * f1:+0.00;-0.00}/s); warm (0 C or more) out to {rg:0} m"; }
                    Say($"  {O.Clock.Face}  {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {sn.AirC:0.0} C{line}");
                }
            }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { In5.Tick(); Track(); yield return null; } }
            In5.Begin();
            // ---- 1. which fires burn at 20:00 ----
            Check(r.LdOk && r.LdFitWorstM < 2f, r.LdFitNote);
            int laidN = 0;
            for (int i = 0; i < nF; i++)
            {
                ring0[i] = Ring(r.FirePoints[i], out felt0[i]); FireLine(r, i, out kw0[i], out int b, out _); if (r.FireWood[i].Count > 0) laidN++;
                float nearF = 1e9f; for (int k = 0; k < nF; k++) if (k != i && r.FireWood[k].Count > 0) nearF = Mathf.Min(nearF, Flat(r.FirePoints[k] - r.FirePoints[i]).magnitude);
                float deep = GY(r.FirePoints[i]) - T.Gen.Height(r.FirePoints[i].x, r.FirePoints[i].z);
                Say($"  {r.FireName(i)}: {Flat(r.FirePoints[i] - sp).magnitude:0} m from the wake spot, {Flat(r.FirePoints[i] - r.HullFireAt).magnitude:0} m from the hull fire, the next crash fire {nearF:0} m off; the ground's own snow there {deep:0.0} m deep; {(r.FireWood[i].Count == 0 ? "NOT LAID" : $"{r.FireWood[i].Count} pieces ({string.Join(", ", r.FireWood[i].ConvertAll(x => $"{x.Kind} {x.Cm:0.#}cm"))})")}; {(i < r.FirePlan.Count ? r.FirePlan[i] : "-")}; at {O.Clock.Face}: {kw0[i]:0.0} kW, {b} flame segments; at 1 m he feels {felt0[i]:+0.0;-0.0} C (warmth {0.104f * felt0[i]:+0.00;-0.00}/s); warm (0 C or more) out to {ring0[i]:0} m");
            }
            Check(laidN == nF && nF == (r.S.planFires ? r.S.crashFires.Length : r.S.fires), $"{laidN} of {nF} crash fires burn at the start");
            { float hf1; float hr = Ring(r.HullFireAt, out hf1); Say($"  the hull fire: {r.HullNightNote}; at 1 m he feels {hf1:+0.0;-0.0} C; warm out to {hr:0} m; the pile is {(r.FirePoints.Count > 0 ? System.Linq.Enumerable.Min(r.FirePoints.ConvertAll(f => Flat(f - r.PileAt).magnitude)) : -1f):0.0} m from the nearest crash fire"); }
            { var rd = sn.ReadingAt(sp); Say($"  where he wakes: feels {rd.FeltC:+0.0;-0.0} C (fire heat {rd.HeatC:+0.0;-0.0}); the axe lies {(r.AxeLaid ? Flat(r.AxeAt - r.FirePoints[0]).magnitude : -1f):0.0} m from {r.FireName(0)}"); }
            // ---- 5 (short, first). health lost at warmth 0 ----
            {
                var far = r.Ld(new Vector2(-30f, 30f)); far.y = GY(far); O.Move.Place(far, 0f); yield return Wait(2f);
                keep = false; float h0 = cb.Health = 100f, t0 = Time.time, rate = 0f, wr = 0f; int n = 0; while (Time.time - t0 < 4f) { cb.Warmth = 0f; rate += cb.HealthRateNow; wr += cb.RateNow; n++; In5.Tick(); yield return null; }
                float lost = h0 - cb.Health, dt = Time.time - t0; keep = true; cb.Health = 100f; cb.Warmth = 100f;
                Say($"  health at warmth 0, in the open {Flat(far - sp).magnitude:0} m from the wake spot at {O.Clock.Face}: he feels {cb.FeltNow:0.0} C; warmth would fall {wr / Mathf.Max(1, n):0.00}/s; health fell {lost / dt:0.00}/s (the game's rule: {cb.Cold.healthDrainX:0.0#} times the warmth loss; read {rate / Mathf.Max(1, n):0.00}/s); from 100 he is dead in {100f / Mathf.Max(0.01f, lost / dt):0} s");
                Check(lost > 1f, "health falls at warmth 0");
            }
            // ---- 4. the search ----
            {
                float tw = Time.time; while (se != null && !se.Laid && Time.time - tw < 45f) yield return Wait(0.2f);
                if (se == null) { Check(false, "the search part is there"); }
                else
                {
                    int rows = 0; foreach (var f in r.S.finds) if (f != null && f.model != CrashWatchSettings.FindModel.AmmoCase) rows++;
                    Check(se.Spots.Count == rows, $"{se.Spots.Count} of {rows} places to search laid with Art's grey models; {se.MarkersHidden} of the model's orange markers put away; {p.Cases.Count} ammo cases (a tap) from the same table");
                    int done = 0, early = 0;
                    foreach (var s in se.Spots)
                    {
                        bool aimed = false; Vector3 stood = s.At;
                        for (int a = 0; a < 8 && !aimed; a++)
                        {
                            var from = s.At + Quaternion.Euler(0f, a * 45f, 0f) * Flat(sp - s.At).normalized * 1.3f; from.y = s.Root.position.y;
                            if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                            var to = Flat(s.At - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 35f; }
                            yield return Wait(0.7f); if (T.Camera) { var cam = Cam(); var d3 = s.At - cam.transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; } yield return Wait(0.3f);
                            aimed = se.InAim() == s; stood = pt.position;
                        }
                        string before = s.Holds; float snow = GY(s.Root.position) - s.Root.position.y;
                        if (!aimed) { Check(false, $"{s.Row.name}: the bot found no place to stand and aim at it (it lies {Flat(s.At - sp).magnitude:0} m from the wake spot, snow over it {snow:0.0} m)"); continue; }
                        In5.Hold(Key.F, true); yield return Wait(1.0f); if (s.Searched) early++; yield return Wait(0.8f); In5.Hold(Key.F, false); yield return Wait(0.25f);
                        if (s.Searched) done++;
                        Say($"      {s.Row.name} ({CrashWatchSearch.ModelOf(s.Row.model)}; {Flat(s.At - sp).magnitude:0} m from the wake spot{(s.MovedM > 0.05f ? $", laid {s.MovedM:0.0} m aside" : "")}, {(snow > 0.3f ? $"UNDER {snow:0.0} m of snow" : s.Root.position.y - GY(s.Root.position) > 0.12f ? "on a wreck floor" : "on the snow")}): holds [{before}]; held F 1.8 s from {Flat(stood - s.At).magnitude:0.0} m: {(s.Searched ? "searched" : "NOT searched")}; got [{s.Got}]; the game said: {se.LastSaid}");
                    }
                    Check(done == se.Spots.Count && early == 0, $"{done} of {se.Spots.Count} searched by a held F; {early} gave way before 1.0 s (the hold is {r.S.searchHoldS:0.0} s)");
                    string pack = ""; foreach (var sl in inv.Inv.Slots) if (!sl.Empty) pack += $"{sl.Id} x{sl.Count}, "; Say($"  the pack after every search: {pack}rifle spare magazines {p.Gun.RifleMags}");
                    Check(GE.Survival.Camp.FrozenDead.CoatC > 0f && inv.Inv.CountOf("injector") == 1 && inv.Inv.CountOf("tin") == 2 && inv.Inv.CountOf("flare") == 1 && inv.Inv.CountOf("blanket") == 1, $"the table's things are in the pack: coat worn +{GE.Survival.Camp.FrozenDead.CoatC:0}, injector {inv.Inv.CountOf("injector")}, tin {inv.Inv.CountOf("tin")}, flare {inv.Inv.CountOf("flare")}, blanket {inv.Inv.CountOf("blanket")}, matches {inv.Inv.CountOf(GE.Survival.Loop.LoopInventory.Match)}, cloth {inv.Inv.CountOf("scrap")}");
                    // a searched one gives nothing again
                    if (se.Spots.Count > 0) { var s = se.Spots[0]; int c0 = inv.Inv.CountOf("coat"); var from = s.At + Flat(sp - s.At).normalized * 1.3f; from.y = s.Root.position.y; var to = Flat(s.At - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 35f; } yield return Wait(0.8f); In5.Hold(Key.F, true); yield return Wait(1.8f); In5.Hold(Key.F, false); yield return Wait(0.2f); Check(se.InAim() != s && inv.Inv.CountOf("coat") == c0, "a searched place is not offered again and gives nothing"); }
                    // an ammo case from the table
                    { var c = p.Cases[0]; var stand = c.At + Flat(sp - c.At).normalized * 1.2f; stand.y = c.At.y - 0.1f; var to = Flat(c.At - stand); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(stand, yw); yield return Wait(1f); int m0 = p.Gun.RifleMags, t0n = inv.Inv.CountOf("powder tin"); In5.Hold(Key.F, true); yield return Wait(0.08f); In5.Hold(Key.F, false); yield return Wait(0.2f); Check(p.Gun.RifleMags == m0 + 1 && inv.Inv.CountOf("powder tin") == t0n + 1 && c.Empty && c.Open.activeSelf, $"a tap of F at the ammo case in {c.Name}: spare magazines {m0} -> {p.Gun.RifleMags}, powder tin {t0n} -> {inv.Inv.CountOf("powder tin")}; the game said: {W.LastSay}"); }
                }
            }
            // ---- 3. the two fight spots ----
            foreach (var (name, plan, wantH, file) in new[] { ("fight spot 1, the bench stack by the hold", new Vector2(10.6f, 6f), 0.9f, "bench"), ("fight spot 2, the snow bank the nose dug into", new Vector2(33f, 32f), 1.9f, "bank") })
            {
                var at = r.Ld(plan); float g = T.Gen.Height(at.x, at.z), sf = GY(at); string topName = "nothing solid"; float top = sf - g;
                if (Physics.Raycast(new Vector3(at.x, g + 9f, at.z), Vector3.down, out var h1, 11f, ~0, QueryTriggerInteraction.Ignore)) { top = h1.point.y - g; topName = h1.collider.name; }
                var near = new List<(float d, string s)>();
                if (r.CrashRoot) foreach (var mr in r.CrashRoot.GetComponentsInChildren<MeshRenderer>(true)) { if (!mr.enabled || mr.name.StartsWith("SCORCH_")) continue; var b = mr.bounds; float d = Flat(b.ClosestPoint(new Vector3(at.x, b.center.y, at.z)) - at).magnitude; if (d <= 3.5f) near.Add((d, $"{mr.name} ({d:0.0} m off; top {b.max.y - g:0.0} m over the ground; {(mr.GetComponent<Collider>() ? "solid" : "NOT solid, he walks through it")})")); }
                near.Sort((a, b) => a.d.CompareTo(b.d)); string parts = ""; for (int k = 0; k < near.Count && k < 6; k++) parts += "\n        " + near[k].s;
                // the highest standing place within 3 m (a solid top or the snow), and the tries to get on it
                Vector3 bestTop = at; float bestH = -9f; for (float dx = -3f; dx <= 3f; dx += 0.25f) for (float dz = -3f; dz <= 3f; dz += 0.25f) { var q = at + new Vector3(dx, 0f, dz); float y = GY(q); if (Physics.Raycast(new Vector3(q.x, y + wantH + 0.7f, q.z), Vector3.down, out var hq, wantH + 0.8f, ~0, QueryTriggerInteraction.Ignore) && hq.point.y > y) y = hq.point.y; if (Physics.CheckCapsule(new Vector3(q.x, y + 0.45f, q.z), new Vector3(q.x, y + 1.5f, q.z), 0.28f, ~0, QueryTriggerInteraction.Ignore)) continue; float hh = y - GY(q); if (hh >= wantH - 0.35f && (bestH < 0f || Mathf.Abs(hh - wantH) < Mathf.Abs(bestH - wantH))) { bestH = hh; bestTop = new Vector3(q.x, y, q.z); } }
                Say($"  {name} (plan {plan.x:0.#}, {plan.y:0.#}; {Flat(at - sp).magnitude:0} m from the wake spot): the plan says {wantH:0.0} m up. In the game: the snow there is {sf - g:0.0} m deep; the first solid surface from above is {top:0.00} m over the ground ({topName}); the solid place within 3 m nearest the plan's height that a body fits on is {bestH:0.00} m over the snow under it; {r.SolidParts} model parts made solid for the fight spots; model parts within 3.5 m:{(parts.Length > 0 ? parts : " none")}");
                float got = -9f, stayed = -9f; string how = "";
                for (int a = 0; a < 16; a++)
                {
                    var dir = Quaternion.Euler(0f, (a % 8) * 45f, 0f) * Vector3.forward; var from = bestTop + dir * (a < 8 ? 2.5f : 4.5f); from.y = GY(from); float y0 = from.y, yw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                    if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 10f; } yield return Wait(0.5f);
                    In5.Hold(Key.W, true); float t0 = Time.time, hi = -9f; bool sp2 = false;
                    while (Time.time - t0 < 7f && Flat(pt.position - bestTop).magnitude > 0.35f) { if (T.Camera) T.Camera.Yaw = Mathf.Atan2(bestTop.x - pt.position.x, bestTop.z - pt.position.z) * Mathf.Rad2Deg; float since = Time.time - t0; bool tap = since > 1.2f && Mathf.Repeat(since, 0.8f) < 0.12f; if (tap != sp2) { sp2 = tap; In5.Hold(Key.Space, tap); } hi = Mathf.Max(hi, pt.position.y - y0); yield return Wait(0f); yield return null; In5.Tick(); Track(); }
                    In5.Hold(Key.W, false); In5.Hold(Key.Space, false); yield return Wait(1.5f); float end = pt.position.y - y0, offM = Flat(pt.position - bestTop).magnitude;
                    if (end > stayed) { stayed = end; got = hi; how = $"from {(a % 8) * 45} degrees, {(a < 8 ? 2.5f : 4.5f):0.0} m out: he rose {hi:0.00} m and stood {end:0.00} m over where he started, {offM:0.0} m from the top, after 1.5 s with no key"; }
                    if (end >= wantH - 0.35f && offM < 1.5f) break;
                }
                bool on = stayed >= wantH - 0.35f;
                Say($"      the bot walks at it with W held and taps of Space: {(how.Length > 0 ? how : "no start place was free")}");
                Check(on, $"{name}: he gets onto it and stands ({stayed:0.00} m up; the plan wants {wantH:0.0})");
                var eye = (on ? pt.position : bestTop) + Vector3.up * 1.6f; var look = r.Ld(CrashWatchPatrol.Routes[0][0]) + Vector3.up * 1f; var mid = r.Ld(CrashWatchPatrol.Routes[0][1]) + Vector3.up * 1f;
                Shot($"cw18_{file}_route_a", eye, Vector3.Lerp(mid, look, 0.5f), $"{name}: from his eye {(on ? "where the bot stood" : "at the highest place a body fits (the bot did NOT get up there)")}, looking down route A at {O.Clock.Face}");
                { bool was = CrashWatchRig.ProbeClearAir; r.ClearAir(true); yield return Wait(0.6f); Shot($"cw18_{file}_route_a_clear", eye, Vector3.Lerp(mid, look, 0.5f), $"the same view with the probe's clear air (the shape of the ground; not what he sees)"); r.ClearAir(was); }
            }
            O.Move.Place(sp, 0f);
            // ---- 1 (the rest). the fires through the evening; one cold piece on a dead one ----
            Say("  the fires, every half hour (the probe keeps him alive; nobody feeds anything):");
            int first = -1; WoodPiece pa = null, pb = null; float paT = -1f, pbT = -1f, paLit = -1f, pbLit = -1f; string paAt = "", pbAt = "", pbWhy = "";
            int paE = 0, pbE = 0, pbI = -1; float paGone = -1f, pbGone = -1f; string paSaid = "", pbSaid = ""; Vector3 HotAt(int i) { var c = r.FirePoints[i]; float bd = 9f; var at = c; foreach (var q in r.FireWood[i]) foreach (var sg in q.S) if ((sg.S == SegState.Ember || sg.S == SegState.Burning) && Flat(sg.At - c).magnitude < bd) { bd = Flat(sg.At - c).magnitude; at = sg.At; } return at; }
            bool Lit(WoodPiece q) { if (q == null) return false; foreach (var sg in q.S) if (sg.S == SegState.Burning) return true; return false; }
            float until = Time.realtimeSinceStartup + 900f; int pileHot = 0;
            while (Time.realtimeSinceStartup < until)
            {
                float h = O.Clock.HourNow; if (h < 12f && h >= 1.0f) break;
                yield return Wait(0.25f);
                if (first < 0) { for (int i = 0; i < nF; i++) if (flameOutT[i] > 0f && Time.time - flameOutT[i] > 12f && r.FireWood[i].Count > 0) { first = i; break; } }
                if (first >= 0 && pa == null) { FireLine(r, first, out float kw, out _, out int e); pa = r.WreckWood(false, r.FirePoints[first], Vector3.right); r.ProbeLay(pa, HotAt(first)); paE = e; paT = Time.time; paAt = $"{O.Clock.Face}, {(Time.time - flameOutT[first]) / 50f * 60f:0} game minutes after its flames ended ({e} ember segments, {kw:0.0} kW)"; }
                if (pa != null && paLit < 0f && Lit(pa)) paLit = Time.time - paT;
                if (first >= 0 && pb == null && pa != null && Time.time - paT > 20f)
                {
                    // a second dead fire, later: once its glow is all but gone, or 90 game minutes after its flames
                    for (int i = 0; i < nF; i++) { if (i == first || flameOutT[i] < 0f || r.FireWood[i].Count == 0) continue; FireLine(r, i, out float kw, out _, out int e); bool cold = e == 0, late = Time.time - flameOutT[i] > 75f; if (cold || late) { pb = r.WreckWood(false, r.FirePoints[i], Vector3.right); r.ProbeLay(pb, HotAt(i)); pbE = e; pbI = i; pbT = Time.time; pbAt = $"{r.FireName(i)} at {O.Clock.Face}, {(Time.time - flameOutT[i]) / 50f * 60f:0} game minutes after its flames ended ({e} ember segments, {kw:0.0} kW)"; break; } }
                }
                if (pb != null && pbLit < 0f && Lit(pb)) pbLit = Time.time - pbT;
                if (pa != null && paGone < 0f) { FireLine(r, first, out _, out int b2, out int e2); if (b2 + e2 == 0) paGone = Time.time - paT; }
                if (pb != null && pbGone < 0f) { FireLine(r, pbI, out _, out int b3, out int e3); if (b3 + e3 == 0) pbGone = Time.time - pbT; }
                if (r.CatchSaid != "") { if (pb != null) { if (pbSaid == "" && r.CatchSaid != paSaid) pbSaid = r.CatchSaid; } else paSaid = r.CatchSaid; }
                pileHot = 0; foreach (var q in r.PileWood) { bool hot = false; foreach (var sg in q.S) if (sg.S == SegState.Burning || sg.S == SegState.Ember) hot = true; if (hot) pileHot++; }
            }
            Say("  each crash fire, planned against what happened (nobody fed it):");
            int late2 = 0;
            for (int i = 0; i < nF; i++)
            {
                if (r.FireWood[i].Count == 0) { Say($"      {r.FireName(i)}: not laid"); continue; }
                FireLine(r, i, out _, out int b, out _); if (b > 0) late2++;
                Say($"      {r.FireName(i)}: {(i < r.FirePlan.Count ? r.FirePlan[i] : "-")}; at 20:00 {kw0[i]:0.0} kW, {felt0[i]:+0.0;-0.0} C at 1 m, warm out to {ring0[i]:0} m; flames ended {(flameOut[i] ?? "NOT by the end of the run")}; warm ring under 2 m from {(ringGone[i] ?? "- (still 2 m or more at the end)")}; no glow at all from {(glowOut[i] ?? "- (still glowing at the end)")}");
            }
            Check(late2 == 0, $"no crash fire has flames at {O.Clock.Face} ({late2} still do); the hour hold put out late flames on {r.FiresHeld} fire(s)");
            { int bad = 0; string worst = ""; for (int i = 0; i < nF; i++) { if (flameOut[i] == null || i >= r.S.crashFires.Length) { bad++; continue; } var pp = flameOut[i].Split(':'); float fh = int.Parse(pp[0]) + int.Parse(pp[1].Substring(0, 2)) / 60f; if (fh < 12f) fh += 24f; float ph = r.S.crashFires[i].outHour; if (ph < 12f) ph += 24f; float off = (fh - ph) * 60f; worst += $"{r.FireName(i)} {off:+0;-0}, "; if (Mathf.Abs(off) > 20.5f) bad++; } Check(bad == 0, $"every fire's flames end within 20 game minutes of its plan hour (minutes off: {worst.TrimEnd(' ', ',')})"); }
            Say($"  one cold wreck piece laid on a dead fire ({(first >= 0 ? r.FireName(first) : "-")}) at {paAt}: {(pa == null ? "not tried (no fire died in the run)" : paLit >= 0f ? $"in flame after {paLit:0} s" : $"did NOT catch in {Time.time - paT:0} s")}");
            Say($"  a second one, later ({pbAt}): {(pb == null ? "not tried (no second fire was dead long enough)" : pbLit >= 0f ? $"in flame after {pbLit:0} s" : $"did NOT catch in {Time.time - pbT:0} s")}");
            void Rule(string which, WoodPiece q, int e, float lit, string said, float gone)
            {
                if (q == null) return; string end = gone >= 0f ? $"; the fire's last own ember went {gone:0} s after it was laid" : "";
                if (e > 0) Check(lit >= 0f, $"the rule, the {which} piece: {e} ember segments were left, so wood laid on them catches ({(lit >= 0f ? $"in flame after {lit:0} s" : "it did NOT")}{end})"); else Check(lit < 0f && said.StartsWith("the fire is out"), $"the rule, the {which} piece: no ember was left, so the fire is dead and wood does not catch; the game said: {(said == "" ? "NOTHING" : said)}"); }
            Rule("first", pa, paE, paLit, paSaid, paGone); Rule("second", pb, pbE, pbLit, pbSaid, pbGone);
            Check(pileHot == 0, $"the pile by the hull did not catch from a crash fire ({pileHot} of {r.PileWood.Count} pieces hot at the end)");
            Say($"RESULT cw20 seed {T.Seed}: {(fails == 0 ? "PASS" : fails + " FAILED")}"); In5.End(); Done(fails == 0 ? 0 : 1);
        }
        static void Guard()
        {
            var p = CrashWatchPatrol.I; if (p == null || !p.Swarm || O == null || !O.Valley.Player || Time.time - guardT < 0.5f) return; guardT = Time.time; var me = O.Valley.Player.transform.position;
            if (guardSeen != p.Spawned) { guardSeen = p.Spawned; Say($"  the patrol: {p.Spawned} came at {O.Clock.Face}"); }
            for (int k = 0; k < p.Swarm.Count; k++) if (p.Swarm.IsAlive(k) && Flat(p.Swarm.Pos[k] - me).magnitude < 10f) { p.Swarm.HitAgent(k, 999f, p.Swarm.Pos[k], false); guardKills++; Say($"  the patrol: one shot for him at {O.Clock.Face} ({guardKills} so far, {p.Swarm.Alive} left; rifle out {p.RifleOut})"); break; }
        }
        // the real loss of warmth from waking to 21:00, no clock jump: standing 45 m out in the open, or between the fires (-cw19near)
        static IEnumerator Cold19()
        {
            yield return Up6(); var r = CrashWatchRig.I; bool near = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19near") >= 0; CrashWatchPatrol.ProbeOff = true; if (CrashWatchPatrol.I) CrashWatchPatrol.Lay(r);
            var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var sn = O.Snow; float d = near ? 8f : 45f; var at = sp + Flat(sp - r.FirePoints[0]).normalized * d; at.y = T.Gen.Height(at.x, at.z); O.Move.Place(at, 0f); cb.Warmth = 100f;
            Say($"=== WORLD-CW-17 the real loss of warmth from 20:00, seed {T.Seed}: standing {d:0} m from the wake spot, {r.ZoneDist(at):0} m from the nearest crash fire ===");
            float next = 0f, t0c = Time.time, lost = 0f, last = 100f, at70 = -1f, at45 = -1f, at25 = -1f, at0 = -1f, real = 100f;
            while (Time.time - t0c < 55f)
            {
                float dw = cb.Warmth - last; real = Mathf.Clamp(real + dw, 0f, 100f); if (dw < 0f) lost -= dw; float el = Time.time - t0c; if (at70 < 0f && real <= 70f) at70 = el; if (at45 < 0f && real <= 45f) at45 = el; if (at25 < 0f && real <= 25f) at25 = el; if (at0 < 0f && real <= 0f) at0 = el;
                if (cb.Warmth < 40f) cb.Warmth = 100f; last = cb.Warmth; cb.Health = 100f;
                if (el >= next) { next += 5f; var rd = sn.Now; Say($"  {O.Clock.Face} ({el:0} s): air {rd.AirC:0.0} C, wind on him {rd.WindMs:0.0}, fire heat {cb.HeatNow:+0.0;-0.0}, feels {cb.FeltNow:0.0} C, warmth {cb.RateNow:+0.00;-0.00}/s, warmth he would have {real:0}"); }
                yield return null;
            }
            Say($"RESULT cold seed {T.Seed}: from 100 at waking he reaches 70 after {at70:0} s, 45 after {at45:0} s, 25 after {at25:0} s, 0 after {at0:0} s (-1 = not within 55 s)"); Done(0);
        }
        static bool Cw21 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw21") >= 0;
        static string BodyOf(Transform pt) { foreach (var t in pt.GetComponentsInChildren<Transform>()) if (t.name.StartsWith("Body: ")) return t.name.Substring(6); return "-"; }
        // WORLD-CW-19 (after the merge of the climbing line): which body the crash start uses, and what real Space does there now. Measure only; run with -cw19 -cw21 beside it
        static IEnumerator Run21()
        {
            yield return Up6(); var r = CrashWatchRig.I; if (T == null || !T.Ready || r == null || !r.CrashLaid) { Say("the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var pt = O.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var ma = Object.FindAnyObjectByType<GE.Survival.Move.MoveAct>(); var cm = Object.FindAnyObjectByType<ColdMannequin>();
            int fails = 0; void Check(bool ok, string what) { if (!ok) fails++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
            Say($"=== WORLD-CW-19 the crash start after the merge, seed {T.Seed} ===");
            int mix = 0; foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (m) { string n = m.GetType().Name; if (n == "MixBody" || n == "MixClimber" || n == "FreeClimber") mix++; }
            string an = ""; foreach (var a in pt.GetComponentsInChildren<Animator>()) an += $"{a.name} (avatar {(a.avatar ? a.avatar.name : "none")}); ";
            Check(cm && cm.On && an.Length > 0 && mix == 0, $"the OLD body: ColdMannequin on {(cm && cm.On)}, its body '{BodyOf(pt)}'; new-body parts in the scene {mix}; animators on him: {an}");
            In5.Begin();
            IEnumerator Try(string name, Vector3 at, float yaw, bool walk, int taps)
            {
                O.Move.Place(at, yaw); if (T.Camera) T.Camera.Yaw = yaw; cb.Warmth = 100f; cb.Health = 100f; yield return Seconds(1.2f); cb.Health = 100f; var p0 = pt.position; int j = ma.Jumps, c = ma.Climbs, d = ma.Dives; float top = p0.y; 
                if (walk) { In5.Hold(Key.W, true); for (float t = 0f; t < 0.5f; t += Time.deltaTime) { In5.Tick(); yield return null; } }
                var pj = pt.position; top = pj.y;
                for (int k = 0; k < taps; k++) { In5.Hold(Key.Space, true); for (int q = 0; q < 3; q++) { In5.Tick(); yield return null; } In5.Hold(Key.Space, false); for (float t = 0f; t < 0.12f; t += Time.deltaTime) { In5.Tick(); top = Mathf.Max(top, pt.position.y); yield return null; } }
                for (float t = 0f; t < 1.5f; t += Time.deltaTime) { In5.Tick(); top = Mathf.Max(top, pt.position.y); yield return null; }
                if (walk) { In5.Hold(Key.W, false); In5.Tick(); } yield return Seconds(0.5f);
                Say($"  {name}: jumps {ma.Jumps - j}, climbs {ma.Climbs - c}, dodges {ma.Dives - d}; highest {top - pj.y:0.00} m over where he pressed; ended {pt.position.y - pj.y:+0.00;-0.00} m, {Flat(pt.position - pj).magnitude:0.0} m on; health {cb.Health:0}");
            }
            var sp = r.SpawnAt; float open = 0f; Vector3 oa = sp; for (int k = 0; k < 24; k++) { var q = sp + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * 45f; float z = r.ZoneDist(q); if (z > open) { open = z; oa = q; } } oa.y = T.Gen.Height(oa.x, oa.z);
            jobs.Push(Try("open snow, standing, one tap", oa, 0f, false, 1)); yield return null;
            jobs.Push(Try("open snow, walking, one tap", oa, 0f, true, 1)); yield return null;
            jobs.Push(Try("open snow, walking, two quick taps (it was the dodge before the merge)", oa, 0f, true, 2)); yield return null;
            jobs.Push(Try("where he wakes, standing, one tap", sp, 0f, false, 1)); yield return null;
            jobs.Push(Try("in the hull beside the hull fire, standing, one tap", r.HullBodyAt, 0f, false, 1)); yield return null;
            { var b = CrashWatchPatrol.I ? CrashWatchPatrol.I.Ld(new Vector2(10.6f, 6f)) : sp; for (int k = 0; k < 4; k++) { var a = b + Quaternion.Euler(0f, k * 90f, 0f) * Vector3.back * 2.2f; a.y = T.Gen.Height(a.x, a.z); jobs.Push(Try($"at the bench stack, walking in from side {k + 1}, one tap", a, k * 90f, true, 1)); yield return null; } }
            In5.End(); Say($"RESULT cw21 seed {T.Seed}: {(fails == 0 ? "PASS" : fails + " FAILED")}"); Done(fails == 0 ? 0 : 1);
        }
        static bool Cold19On => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19cold") >= 0;
        static string tag19 => Cold19On ? (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19near") >= 0 ? "coldnear" : "cold") : (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19axe") >= 0 ? "axe" : "") + (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw19wait") >= 0 ? "wait" : "");
        static IEnumerator Run19()
        {
            var args = System.Environment.GetCommandLineArgs(); bool takeAxe = System.Array.IndexOf(args, "-cw19axe") >= 0, waitFirst = System.Array.IndexOf(args, "-cw19wait") >= 0;
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var p = CrashWatchPatrol.I; var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var sn = O.Snow; var ax = Object.FindAnyObjectByType<WoodAxe>();
            Say($"=== WORLD-CW-17 the first patrol, seed {T.Seed} ({(takeAxe ? "he takes the axe" : "he leaves the axe")}{(waitFirst ? ", he holds his fire 25 s" : "")}) ===  start {r.StartFace}");
            if (p == null) { Say("RESULT cw19: the patrol part is not there (switch off?)"); Done(1); yield break; }
            int fails = 0; void Check(bool ok, string what) { if (!ok) fails++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }
            float woke = p.WokeAt; string Cold() { var rd = sn.Now; return $"{O.Clock.Face} ({Time.time - woke:0} s after waking): {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0}, air {rd.AirC:0.0} C, on him feels {cb.FeltNow:0.0} C (fire heat {cb.HeatNow:+0.0;-0.0}), warmth {cb.RateNow:+0.00;-0.00}/s"; }
            // ---- the plan in the world ----
            Check(p.LdOk, $"the plan's fire points are there ({r.FirePoints.Count} fires)");
            Check(p.LdFitWorstM < 2f, p.LdFitNote);
            { int mdl = 0; float hgt = 0f; foreach (var c in p.Cases) if (c.Closed && c.Open && c.Closed.activeSelf && !c.Open.activeSelf) { mdl++; foreach (var mr in c.Closed.GetComponentsInChildren<Renderer>()) hgt = Mathf.Max(hgt, mr.bounds.size.y); } Check(p.Cases.Count == 5 && mdl == 5, $"{p.Cases.Count} ammo cases laid, {mdl} with Art's closed and open models (closed showing; a closed case stands {hgt:0.00} m high)"); } if (p.TailNote.Length > 0) Say("      " + p.TailNote); foreach (var c in p.Cases) { float sf = T.Ground.Contains(c.At.x, c.At.z) ? T.Ground.SurfaceHeight(c.At.x, c.At.z) : float.NaN; Say($"      case {c.Name}: {Flat(c.At - sp).magnitude:0} m from the wake spot, {r.ZoneDist(c.At):0} m from the nearest crash fire, its middle {c.At.y - sf:+0.00;-0.00} m over the snow surface (the snow lies {sf - T.Gen.Height(c.At.x, c.At.z):0.00} m deep there)"); }
            // ---- the rifle ----
            { float tg = Time.time; while (!p.Armed && Time.time - tg < 12f) yield return null; }
            var gun = p.Gun; Check(p.Armed && gun && gun.FrameNow == GE.Survival.Loop.GunPlay.GunFrame.Rifle && gun.InMag == 45 && gun.RifleMags == r.S.startSpareMags, $"he wakes with the rifle: {(gun ? gun.InMag : -1)} in the magazine, {(gun ? gun.RifleMags : -1)} spare, {(Time.time - woke):0.0} s after waking");
            if (!gun) { Say("RESULT cw19: no rifle"); Done(1); yield break; }
            Say("  " + Cold());
            In5.Begin();
            // the hands: a number key puts the rifle away, the same key brings it back
            {
                for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; }
                if (GE.Survival.Loop.LoopModes.Active) // play.two_modes: he wakes in work mode, the rifle on his back; the mode key alone draws it and puts it away. It counts only while the mouse is the game's: FORCED for the three presses
                {
                    bool gate = CursorGate.Driven, back = !gun.enabled, drawn = false, put = false; CursorGate.Driven = true; for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; }
                    for (int t = 0; t < 3; t++) { yield return Tap5(GE.Survival.Loop.LoopModes.SwitchKey); float tw = Time.time; while (Time.time - tw < GE.Survival.Loop.LoopModes.S.drawS + 0.3f) { In5.Tick(); yield return null; } if (t == 0) drawn = gun.enabled; else if (t == 1) put = !gun.enabled; }
                    CursorGate.Driven = gate; Check(back && drawn && put && gun.enabled && inv.Inv.Selected < 0, $"work mode, the rifle on his back ({back}); {GE.Survival.Loop.LoopModes.SwitchKey} draws it ({drawn}), puts it away ({put}) and draws it again (rifle out {gun.enabled}, slot {inv.Inv.Selected}, presses refused {GE.Survival.Loop.LoopModes.Refusals} {GE.Survival.Loop.LoopModes.RefusedWhy})");
                }
                else
                {
                In5.Hold(Key.Digit1, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.Digit1, false); for (int k = 0; k < 4; k++) { In5.Tick(); yield return null; }
                bool away = !gun.enabled && inv.Inv.Selected == 0; bool modelOff = !(gun.Held && gun.Held.gameObject.activeInHierarchy) || !gun.enabled;
                In5.Hold(Key.Digit1, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.Digit1, false); for (int k = 0; k < 6; k++) { In5.Tick(); yield return null; }
                Check(away && gun.enabled && inv.Inv.Selected < 0, $"key 1: the rifle goes away and bar slot 1 is picked ({away}); key 1 again: hands empty, the rifle is out (rifle out {gun.enabled}, slot {inv.Inv.Selected})");
                }
            }
            // the axe, the Loop's own way
            if (takeAxe && r.AxeLaid)
            {
                GE.Survival.Loop.LoopInventory.Bundle mine = null; foreach (var b in inv.Bundles) if (b.Go && Flat(b.Go.position - r.AxeAt).magnitude < 0.3f) mine = b;
                int got = mine != null ? inv.TakeBundle(mine) : 0; yield return null; yield return null;
                Check(got > 0 && r.AxeTaken, $"he takes the axe {Time.time - woke:0.0} s after waking");
            }
            // ---- waiting for the patrol: he stands where he wakes, facing the nose ----
            float lastCold = Time.time; int restarts0 = N.Restarts;
            // with crash.patrol_search on, the night's parts decide (CrashWatchPatrolSearch.SearchDue): the crash draws the first patrol as he wakes, and it
            // comes from a point of its route that the seed picks, at 2.3 m/s (no swarm is made yet). Its own draw again here, for visit 0
            bool byParts = CrashWatchPatrol.SearchOn && r.S.ownJobOn; float alongM = (float)new System.Random(r.T.Seed * 811 + 3).NextDouble() * r.S.routeAlongM, partsS = alongM / 2.3f;
            while (p.Patrol1AtS < 0f && Time.time - woke < (byParts ? partsS : r.S.patrolAfterWakeS) + 20f) { In5.Tick(); if (Time.time - lastCold >= 10f) { lastCold = Time.time; Say("  " + Cold()); } yield return null; }
            float want = takeAxe && p.AxeAtS >= 0f ? Mathf.Min(r.S.patrolAfterWakeS, p.AxeAtS + r.S.patrolAfterAxeS) : r.S.patrolAfterWakeS;
            if (byParts) Check(p.Patrol1AtS >= 0f && Mathf.Abs(p.Patrol1AtS - partsS) < 1.5f, $"the first patrol appears {p.Patrol1AtS:0.0} s after waking (wanted {partsS:0.0}: the night's part draws it at once, {alongM:0} m along its route at 2.3 m/s), the clock {O.Clock.Face}");
            else Check(p.Patrol1AtS >= 0f && Mathf.Abs(p.Patrol1AtS - want) < 1.5f, $"the first patrol appears {p.Patrol1AtS:0.0} s after waking (wanted {want:0.0}: {r.S.patrolAfterAxeS:0} s after the axe at {p.AxeAtS:0.0}, or {r.S.patrolAfterWakeS:0} s after waking), the clock {O.Clock.Face}");
            var sw = p.Swarm; var life = p.Life;
            if (!sw) { Say("RESULT cw19: no swarm"); In5.End(); Done(1); yield break; }
            Check(sw.Alive == r.S.patrolN, $"{sw.Alive} of {r.S.patrolN} came, {Flat(p.LastSpawnAt - sp).magnitude:0} m from him, {r.ZoneDist(p.LastSpawnAt):0} m from the nearest crash fire; health {sw.settings.hp:0}; speed (his walk x {sw.settings.walkShare.x:0.00}-{sw.settings.walkShare.y:0.00} ; snow slows them as it slows him); bite {life.settings.biteHurt:0} per {life.settings.biteEveryS:0.0} s within {life.settings.meleeM:0.00} m; fire role {(life.settings.dragsMax > 0 ? "ON" : "off")}");
            // is the spawn in his view as he wakes facing the nose, and lit?
            { var to = Flat(p.LastSpawnAt - sp); var nose = Flat(r.FirePoints[r.FireIndex("F7")] - sp); Say($"      the patrol appears {Vector3.Angle(to, nose):0} deg off the line from him to the nose fire F7; F7 is {Flat(r.FirePoints[r.FireIndex("F7")] - p.LastSpawnAt).magnitude:0} m from them, F6 {Flat(r.FirePoints[r.FireIndex("F6")] - p.LastSpawnAt).magnitude:0} m"); }
            // ---- the fight ----
            float t0 = Time.time, hp0 = cb.Health, w0 = cb.Warmth, firstSeen25 = -1f, firstShot = -1f, firstBite = -1f, lastKill = -1f, nearest = 99f, next = 0f, hpLow = 100f; int shots0 = gun.Shots, hits0 = gun.Hits, kills0 = sw.Kills, burst = 0, mags0 = gun.RifleMags; bool dry = false;
            var heardSum = new float[16]; var heardN = new int[16]; var heardBy = new float[16]; for (int k = 0; k < 16; k++) heardBy[k] = 9f; float f7 = 99f, f6 = 99f, f7T = -1f, f6T = -1f, farMax = 0f, bedMax = 0f, heardAt = -1f, heardM = -1f; bool died = false; while (Time.time - t0 < 150f && sw && sw.Alive > 0 && !died)
            {
                In5.Tick(); int best = -1; float bd = 1e9f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { float d = Flat(sw.Pos[k] - pt.position).magnitude; if (d < bd) { bd = d; best = k; } }
                for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { float a7 = Flat(sw.Pos[k] - r.FirePoints[r.FireIndex("F7")]).magnitude, a6 = Flat(sw.Pos[k] - r.FirePoints[r.FireIndex("F6")]).magnitude; if (a7 < f7) { f7 = a7; f7T = Time.time - t0; } if (a6 < f6) { f6 = a6; f6T = Time.time - t0; } }
                { float fl = 0f; foreach (var v in life.FarLoud) fl = Mathf.Max(fl, v); farMax = Mathf.Max(farMax, fl); bedMax = Mathf.Max(bedMax, life.BedLoud); { float Roll(float d) => Mathf.Clamp01(1f - (d - 2f) / 43f); var ear = Cam() ? Cam().transform.position : pt.position; float fsum = 0f; foreach (var v in life.FarLoud) fsum += v; float heard = fsum * Roll(6f) + life.BedLoud * Roll((life.BedAt - ear).magnitude); int bk = Mathf.Clamp(Mathf.FloorToInt(bd / 5f), 0, 15); if (sw.Alive == r.S.patrolN && Time.time - t0 > 3f) { if (heard < heardBy[bk]) heardBy[bk] = heard; heardSum[bk] += heard; heardN[bk]++; } } if (heardAt < 0f && Mathf.Max(fl, life.BedLoud) >= 0.15f) { heardAt = Time.time - t0; heardM = bd; } }
                nearest = Mathf.Min(nearest, bd); hpLow = Mathf.Min(hpLow, cb.Health); if (firstBite < 0f && cb.Health < hp0 - 1f) firstBite = Time.time - t0;
                if (firstSeen25 < 0f && bd <= 25f) firstSeen25 = Time.time - t0;
                bool may = firstSeen25 >= 0f && (!waitFirst || Time.time - t0 - firstSeen25 >= 25f);
                bool pull = false;
                if (best >= 0 && T.Camera && may)
                {
                    var c = T.Camera.transform.position; var d = sw.Pos[best] + Vector3.up * (sw.BellyM + 0.12f) - c; var fl = Flat(d);
                    T.Camera.Yaw = Mathf.Atan2(fl.x, fl.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Atan2(-d.y, Mathf.Max(0.05f, fl.magnitude)) * Mathf.Rad2Deg;
                    pull = (Time.time - t0) % 0.5f < 0.12f; // a short pull twice a second, so the rifle's spread settles between
                    if (gun.InMag <= 0 && !gun.Reloading) { if (gun.RifleMags > 0) GE.Survival.Loop.GunPlay.LoopGun.GateReload = true; else dry = true; }
                }
                GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = pull; if (pull && firstShot < 0f) firstShot = Time.time - t0;
                if (sw.Kills - kills0 > 0 && sw.Alive == 0) lastKill = Time.time - t0;
                if (waitFirst) { cb.Health = Mathf.Max(cb.Health, 25f); } if (cb.Health <= 1f || cb.Dying || N.Restarts != restarts0) died = true;
                if (Time.time - t0 >= next) { next += 5f; Say($"    {Time.time - t0:00} s: alive {sw.Alive}, chasing {sw.Chasers}, nearest {bd:0.0} m, shots {gun.Shots - shots0}, hits {gun.Hits - hits0}, kills {sw.Kills - kills0}, magazine {gun.InMag} + {gun.RifleMags}, health {cb.Health:0}, warmth {cb.Warmth:0} ({cb.RateNow:+0.00;-0.00}/s)"); }
                yield return null;
            }
            GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false; if (died || !sw) { Say($"  !! he died in the fight {Time.time - t0:0} s after they appeared (shots {gun.Shots - shots0}, hits {gun.Hits - hits0})"); Say($"RESULT cw19 seed {T.Seed}: he DIED in the fight"); In5.End(); Done(1); yield break; } lastKill = sw.Alive == 0 ? Time.time - t0 : -1f;
            Say($"  their walk speed read {sw.WalkMs:0.00} m/s, so they run at {sw.settings.speedMs.x:0.00}-{sw.settings.speedMs.y:0.00} m/s. The fight: they were within 25 m {firstSeen25:0.0} s after appearing; first shot {firstShot:0.0} s; all dead {lastKill:0.0} s (a fight of {(lastKill >= 0f && firstShot >= 0f ? lastKill - firstShot : -1f):0.0} s); shots {gun.Shots - shots0}, hits {gun.Hits - hits0}, kills {sw.Kills - kills0}; rounds left {gun.InMag} + {gun.RifleMags} spare (of {mags0}); nearest they came {nearest:0.0} m; first bite {firstBite:0.0} s; health {hp0:0} -> lowest {hpLow:0}; warmth {w0:0} -> {cb.Warmth:0}; ran dry {dry}");
            { float k7 = 0f, k6 = 0f; foreach (var q in r.FireWood[r.FireIndex("F7")]) foreach (var g in q.S) k7 += g.Kw; foreach (var q in r.FireWood[r.FireIndex("F6")]) foreach (var g in q.S) k6 += g.Kw;
              Say($"  heard and seen: the cue sounded {p.Cues} time(s) as they appeared; the legs reached loudness 0.15 (of 1) {heardAt:0.0} s after they appeared, with the nearest {heardM:0} m off (the loudest they got: far {farMax:0.00}, near {bedMax:0.00}); they passed {f7:0.0} m from the nose fire F7 at {f7T:0.0} s and {f6:0.0} m from F6 at {f6T:0.0} s (those fires now give {k7:0.0} and {k6:0.0} kW)");
              Check(p.Cues >= 1 && f7 < 12f, "they are announced: the cue sounded and they passed within 12 m of the nose fire");
              string prof = ""; float worstDrop = 0f, prev = -1f, low = 9f; for (int k = 13; k >= 0; k--) { if (heardBy[k] > 8f) continue; float mean = heardSum[k] / Mathf.Max(1, heardN[k]); prof += $"{k * 5}-{k * 5 + 5} m: {mean:0.00} (lowest moment {heardBy[k]:0.00}); "; if (prev >= 0f) worstDrop = Mathf.Max(worstDrop, prev - heardBy[k]); prev = Mathf.Max(prev, heardBy[k]); low = Mathf.Min(low, heardBy[k]); }
              Say($"  the legs as heard at his ear (the mean loudness (all sources summed) while the nearest one was in each 5 m band, far to near, all of them alive; near legs take over inside {life.settings.bedNearM:0} m): {prof}");
              Check(low >= 0.15f && worstDrop <= 0.05f, $"they never go quiet as they come: lowest {low:0.00}, the biggest fall below any band farther out {worstDrop:0.00} (lowest moments)"); }
            Check(sw.Alive == 0, "all of the patrol are shot and he lives");
            if (waitFirst) Check(firstBite >= 0f, $"left alone they reach him and bite (first bite {firstBite:0.0} s after appearing)");
            Say("  " + Cold());
            // ---- an ammo case by a tap of F ----
            {
                var c = p.Cases[0]; var stand = c.At + Flat(sp - c.At).normalized * 1.2f; stand.y = c.At.y - 0.1f; cb.Warmth = 100f; cb.Health = 100f;
                var to = Flat(c.At - stand); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(stand, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 30f; } yield return Seconds(1.2f);
                int m0 = gun.RifleMags; float tf = Time.time; bool reach = p.CaseInReach() == c;
                In5.Hold(Key.F, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.F, false); for (int k = 0; k < 5; k++) { In5.Tick(); yield return null; }
                Check(reach && gun.RifleMags == Mathf.Min(r.S.spareMagsMax, m0 + 1) && c.Empty && c.Open && c.Open.activeSelf && !c.Closed.activeSelf, $"the case shows open after the take; a tap of F at the case in {c.Name} (he stands {Flat(pt.position - c.At).magnitude:0.0} m from it): spare magazines {m0} -> {gun.RifleMags}; the case is empty now ({p.CasesTaken} taken); the game said: {W.LastSay}");
                In5.Hold(Key.F, true); for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } In5.Hold(Key.F, false); for (int k = 0; k < 5; k++) { In5.Tick(); yield return null; }
                Check(gun.RifleMags == Mathf.Min(r.S.spareMagsMax, m0 + 1), "a second tap at the empty case gives nothing");
            }
            // ---- the hold's roof (the Level Designer's fight spot 1) ----
            {
                var at = p.Ld(new Vector2(15.5f, 4.5f)); float g = T.Gen.Height(at.x, at.z), top = float.NaN, floor = float.NaN;
                if (Physics.Raycast(new Vector3(at.x, g + 12f, at.z), Vector3.down, out var h1, 14f, ~0, QueryTriggerInteraction.Ignore)) top = h1.point.y - g;
                if (Physics.Raycast(new Vector3(at.x, g + 1.5f, at.z), Vector3.down, out var h2, 3f, ~0, QueryTriggerInteraction.Ignore)) floor = h2.point.y - g;
                var ma = Object.FindAnyObjectByType<GE.Survival.Move.MoveAct>(); var hm = r.CrashRoot ? r.CrashRoot.Find("CrashSite_v02") : null; float hullTop = float.NaN; if (hm) foreach (var t in hm.GetComponentsInChildren<Renderer>(true)) if (t.name == "HULL_Mid") hullTop = t.bounds.max.y - g;
                Say($"  the hold's roof at fight spot 1: the first surface from above is {top:0.00} m over the ground ({(float.IsNaN(top) ? "no collider there" : h1.collider.name)}); the hold's floor there {floor:0.00} m; the mid hull's highest point {hullTop:0.00} m; a Space climb takes a ledge from {(ma ? ma.settings.climbMinM : -1f):0.00} to {(ma ? ma.settings.climbMaxM : -1f):0.00} m");
            }
            // ---- the day-two stand ----
            {
                yield return Seconds(1.5f); int there = 0, inZone = 0; float lo = 1e9f, hi = 0f; foreach (var t in p.Stand) { if (ax.Trees.Contains(t)) there++; float z = r.ZoneDist(t.At); lo = Mathf.Min(lo, z); hi = Mathf.Max(hi, z); if (z < r.S.noTreeM) inZone++; }
                Say("  the stand: " + p.StandNote);
                Check(p.Stand.Count == r.S.standN && there == p.Stand.Count && inZone == 0, $"{p.Stand.Count} of {r.S.standN} stand trees planted; {there} are in the axe's list after the cleared zone's own pass; {lo:0}-{hi:0} m from the nearest crash fire or the wake spot; {inZone} inside the zone; the axe's list holds {ax.Trees.Count} trees in all");
                if (p.Stand.Count > 0)
                {
                    var t = p.Stand[0]; var stand = t.At + Flat(sp - t.At).normalized * 1.3f; stand.y = T.Gen.Height(stand.x, stand.z); var to = Flat(t.At - stand); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                    O.Move.Place(stand, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 5f; } cb.Warmth = 100f; cb.Health = 100f; yield return Seconds(1f);
                    int n = 0, need = t.Need; int pieces0 = W.W.Pieces.Count; while (ax.Trees.Contains(t) && !t.Falling && n < 40) { ax.Hit(t.At + Vector3.up * 0.6f); n++; yield return null; }
                    yield return Seconds(4f); Check(t.Falling || !ax.Trees.Contains(t), $"a stand tree is felled by the axe's own strike: {n} strikes (it needs {need}); wood pieces in the world {pieces0} -> {W.W.Pieces.Count}");
                }
            }
            // ---- the axe on a small machine (the Lead 12-26: the axe hurt no enemy in this world) ----
            {
                var liAx = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var fcAx = Object.FindAnyObjectByType<GE.Survival.Core.FollowCamera>();
                O.Move.Place(sp, 0f); cb.Warmth = 100f; cb.Health = 100f; sw.Clear(); { string was = O.Clock.Face; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 22f)); Say($"  FORCED for the axe on a machine: the clock is set to {O.Clock.Face} (it read {was}), so the machine does not meet the patrol's midnight rule on its way (12-27: at 23:04 it was sent off at 00:00, 40 m short of him)"); } int madeAx = p.SpawnPatrol(1, 1);
                if (liAx.Inv.CountOf("axe") == 0) liAx.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999));
                int slotAx = -1; for (int i = 0; i < liAx.Inv.BarSlots; i++) if (liAx.Inv.Slots[i].Id == "axe") slotAx = i;
                if (slotAx < 0) { int inPack = -1; for (int i = liAx.Inv.BarSlots; i < liAx.Inv.Slots.Length; i++) if (liAx.Inv.Slots[i].Id == "axe") { inPack = i; break; } slotAx = liAx.Inv.BarSlots - 1; for (int i = 0; i < liAx.Inv.BarSlots; i++) if (liAx.Inv.Slots[i].Empty) { slotAx = i; break; } Say($"  the axe lay in the pack (place {inPack}: a new thing goes there first, pack.pickups_to_pack); moved to the bar, place {slotAx + 1}: {GE.Survival.Inventory.Moves.Move(liAx.Inv, inPack, slotAx, 1)}"); } liAx.Inv.Selected = slotAx;
                if (GE.Survival.Loop.LoopModes.Active && p.Gun && p.Gun.enabled) // play.two_modes: the axe is swung in work mode only, and the fight above left the rifle out: the mode key puts it on his back (FORCED: the cursor is the game's)
                { bool gate = CursorGate.Driven; CursorGate.Driven = true; for (int k = 0; k < 3; k++) { In5.Tick(); yield return null; } yield return Tap5(GE.Survival.Loop.LoopModes.SwitchKey); float tw = Time.time; while (Time.time - tw < GE.Survival.Loop.LoopModes.S.drawS + 0.3f) { In5.Tick(); yield return null; } CursorGate.Driven = gate; liAx.Inv.Selected = slotAx; }
                int k0Ax = -1; float t0Ax = Time.time; float nearAx = 99f; float nextAxSay = 0f;
                float waitAx = 150f; /* 12-26: 60 s was too short on seed 3: it starts 81 m off and walks 1.6 to 1.9 m/s, and was 17.4 m off at 60 s */ while (Time.time - t0Ax < waitAx) { cb.Warmth = 100f; cb.Health = 100f; nearAx = 99f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { float m = Flat(sw.Pos[k] - O.Valley.Player.transform.position).magnitude; if (m < nearAx) { nearAx = m; k0Ax = k; } } if (k0Ax >= 0 && nearAx < 1.8f) break;
                    if (Time.time >= nextAxSay && k0Ax >= 0) { nextAxSay = Time.time + (Time.time - t0Ax < 60f ? 5f : 1f); var me = O.Valley.Player.transform.position; var mp = sw.Pos[k0Ax]; string hit = "nothing"; if (Physics.Linecast(mp + Vector3.up * 0.4f, me + Vector3.up * 0.9f, out var hAx, ~0, QueryTriggerInteraction.Ignore)) hit = $"{hAx.collider.name} at {hAx.distance:0.0} m";
                      Say($"  axe trace {Time.time - t0Ax:0} s: the machine at ({mp.x:0.0}, {mp.y:0.0}, {mp.z:0.0}), {nearAx:0.0} m from him ({me.x:0.0}, {me.y:0.0}, {me.z:0.0}); its speed {Flat(sw.Vel[k0Ax]).magnitude:0.00} m/s; its goal ({sw.Goal[k0Ax].x:0.0}, {sw.Goal[k0Ax].z:0.0}), {Flat(sw.Goal[k0Ax] - mp).magnitude:0.0} m from it and {Flat(sw.Goal[k0Ax] - me).magnitude:0.0} m from him; the swarm's target ({sw.Target.x:0.0}, {sw.Target.z:0.0}), {Flat(sw.Target - me).magnitude:0.0} m from him, following him {sw.FollowPlayer}; between it and him: {hit}; the ground under it {O.Valley.Ground.SurfaceHeight(mp.x, mp.z):0.0}"); }
                    yield return null; }
                float hp0Ax = k0Ax >= 0 ? sw.Hp[k0Ax] : -1f; int hits0Ax = p.AxeMachineHits, kills0Ax = sw.Kills; bool gunOffAx = p.Gun && !p.Gun.enabled;
                float t1Ax = Time.time; In5.Mouse(true); { var lcAx = Object.FindAnyObjectByType<GE.Survival.Loop.LoopCraft>(); if (lcAx) lcAx.GateChop = true; }
                bool otherAx = false; while (Time.time - t1Ax < 6f && p.AxeMachineHits == hits0Ax) { cb.Warmth = 100f; cb.Health = 100f; if (O.Dig && O.Dig.AxeOtherTarget != null && O.Dig.AxeOtherTarget()) otherAx = true; if (k0Ax >= 0 && sw.IsAlive(k0Ax) && fcAx) { var d = sw.Pos[k0Ax] - fcAx.transform.position; fcAx.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } In5.Tick(); yield return null; }
                In5.Mouse(false); { var lcAx = Object.FindAnyObjectByType<GE.Survival.Loop.LoopCraft>(); if (lcAx) lcAx.GateChop = false; } In5.Tick(); yield return Seconds(0.3f);
                float hp1Ax = k0Ax >= 0 && sw.IsAlive(k0Ax) ? sw.Hp[k0Ax] : 0f;
                Check(otherAx, $"the axe, the Checker's note 12-26: while the machine stood in the arc the dig rig was told 'something else the axe would hit' (AxeOtherTarget read true: {otherAx}), so 'wood too far' cannot refuse the swing. Read from the hook; a swing with far wood under the crosshair is NOT staged here");
                Check(madeAx == 1 && slotAx >= 0 && gunOffAx && p.AxeMachineHits > hits0Ax && (hp1Ax < hp0Ax || sw.Kills > kills0Ax), $"the axe on a small machine: {madeAx} came, it was {nearAx:0.0} m off; the axe in his hand (bar place {slotAx + 1}), the rifle's script off {gunOffAx}; the swing asked for by the gate (FORCED: LoopCraft.GateChop stands in for the left mouse, which needs a locked cursor, and the gate turned the camera to it; the swing, its hit moment and the hit are the game's own): swings that landed on a machine {hits0Ax} -> {p.AxeMachineHits}; its health {hp0Ax:0} -> {hp1Ax:0}, kills {kills0Ax} -> {sw.Kills}");
                // ---- the Lead 12-26 (the Checker's note 4): a strike that comes due while he dives or is down does nothing, wood or machine ----
                {
                    var wfD = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); var lcD = Object.FindAnyObjectByType<GE.Survival.Loop.LoopCraft>(); var actD = Object.FindAnyObjectByType<GE.Survival.Move.MoveAct>();
                    sw.Clear(); O.Move.Place(sp, 0f); cb.Warmth = 100f; cb.Health = 100f; liAx.Inv.Selected = slotAx; yield return Seconds(0.8f);
                    System.Func<Vector3> fwD = () => { var c = Camera.main ? Flat(Camera.main.transform.forward) : Vector3.forward; return c.sqrMagnitude > 1e-4f ? c.normalized : Vector3.forward; };
                    System.Func<WoodPiece> layD = () => { var f = fwD(); return r.WreckWood(false, pt.position + f * 0.35f, Vector3.Cross(Vector3.up, f)); };
                    // the control: he stands, the strike lands on the wood
                    var c1 = layD(); yield return Seconds(0.6f); wfD.AimTest = c1; yield return null; yield return null;
                    int sa0 = ax.SwingsAll, st0 = O.Dig.Strikes, bn0 = p.AxeBusyNos; if (lcD) lcD.GateChop = true;
                    { float t = Time.time; while (Time.time - t < 5f && O.Dig.Strikes == st0) { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); yield return null; } }
                    if (lcD) lcD.GateChop = false; yield return Seconds(1.0f);
                    int ctlWood = ax.SwingsAll - sa0, ctlStr = O.Dig.Strikes - st0, ctlNo = p.AxeBusyNos - bn0; bool gunOffD = p.Gun && !p.Gun.enabled;
                    Check(ctlStr == 1 && ctlWood == 1 && ctlNo == 0 && gunOffD, $"the axe on wood, the control (he stands, the rifle's script off {gunOffD}): a wreck piece 0.35 m ahead under the crosshair (FORCED: the wood rig's AimTest and LoopCraft.GateChop stand in for the crosshair and the left mouse); strikes that came due {ctlStr}, strikes the wood rule counted {ctlWood}, swallowed {ctlNo}");
                    // the dive: the swing starts on the wood, then Left Ctrl + W; the strike comes due 1.05 s after the swing began, while he lies
                    if (!wfD.W.Pieces.Contains(c1)) { c1 = layD(); yield return Seconds(0.6f); } wfD.AimTest = c1; yield return null; yield return null;
                    sa0 = ax.SwingsAll; st0 = O.Dig.Strikes; bn0 = p.AxeBusyNos; int sg0 = O.Dig.Swings, dv0 = actD ? actD.Dives : 0; if (lcD) lcD.GateChop = true;
                    { float t = Time.time; while (Time.time - t < 3f && O.Dig.Swings == sg0) { In5.Tick(); yield return null; } }
                    float tSw = Time.time; if (lcD) lcD.GateChop = false; bool swung = O.Dig.Swings > sg0;
                    In5.Hold(Key.W, true); In5.Tick(); yield return null; In5.Hold(Key.LeftCtrl, true); In5.Tick(); yield return null; In5.Tick(); yield return null; In5.Hold(Key.LeftCtrl, false); In5.Tick(); yield return null;
                    bool keyDive = actD && actD.Dives > dv0; if (!keyDive && actD) actD.Dive(fwD(), "the gate"); float diveAfter = Time.time - tSw;
                    bool missD = false, missNew = !(O.Dig.Status ?? "").Contains("the swing misses"); /* the Checker 12-27: the words stay up 1.8 s; only words that came after a moment without them, since the swing began, count */ float missAtD = -1f; string missActD = "-"; WoodPiece c2 = null; bool busyAtStrike = false; string actAtStrike = "-"; float strikeAt = -1f; string acts = "";
                    while (Time.time - tSw < 2.4f)
                    {
                        cb.Warmth = 100f; cb.Health = 100f; string now = actD ? actD.Now.ToString() : "-"; if (!acts.EndsWith(now)) acts += (acts.Length > 0 ? " > " : "") + now;
                        if (c2 == null && actD && actD.Now == GE.Survival.Move.MoveAct.Act.Prone) { In5.Hold(Key.W, false); c2 = layD(); wfD.AimTest = c2; } // the wood where he lies: the strike has wood in reach
                        bool busy = GE.Survival.Move.MoveAct.Busy; int s0 = O.Dig.Strikes; In5.Tick(); yield return null; if (!(O.Dig.Status ?? "").Contains("the swing misses")) missNew = true; else if (!missD && missNew) { missD = true; missAtD = Time.time - tSw; missActD = now; }
                        if (O.Dig.Strikes > s0 && strikeAt < 0f) { strikeAt = Time.time - tSw; busyAtStrike = busy && GE.Survival.Move.MoveAct.Busy; actAtStrike = now; }
                    }
                    In5.Hold(Key.W, false); In5.Tick(); wfD.AimTest = null;
                    int dvWood = ax.SwingsAll - sa0, dvStr = O.Dig.Strikes - st0, dvNo = p.AxeBusyNos - bn0;
                    if (swung && missD && dvStr == 0 && dvWood == 0 && dvNo == 0) { notStaged19++; Say($"  NOT STAGED: the axe on wood in a dive: the strike's moment came {missAtD:0.00} s after the swing began, while he was {missActD}, and the dig rig said \"nothing in reach: the swing misses\" (its own words, read by the gate, new since the swing began): the gate's wood did not lie in reach yet (the dive came {diveAfter:0.00} s after the swing began; he went {acts}). Nothing landed on the wood (the wood rule counted 0). Not a pass of the swallow, not a red line; the RESULT line counts it"); }
                    else Check(swung && dvStr == 1 && busyAtStrike && dvWood == 0 && dvNo == 1, $"the axe on wood, the strike comes due in a dive: the swing began on the wood, Left Ctrl + W {diveAfter:0.00} s after ({(keyDive ? "the dive came by the keys" : "FORCED: the keys gave no dive, the gate called the dive")}; he went {acts}); the strike came due {strikeAt:0.00} s after the swing began, while he was {actAtStrike} (busy {busyAtStrike}), a wreck piece 0.35 m ahead of where he lay (laid by the gate as he landed); strikes that came due {dvStr}, strikes the wood rule counted {dvWood} (wanted 0), swallowed {dvNo} (wanted 1)");
                    // knocked down (FORCED by the body's own switch): the same in place
                    { float t = Time.time; while (GE.Survival.Move.MoveAct.Busy && Time.time - t < 4f) yield return null; }
                    O.Move.Place(sp, 0f); yield return Seconds(0.6f); var c3 = layD(); yield return Seconds(0.6f); wfD.AimTest = c3; yield return null; yield return null;
                    sa0 = ax.SwingsAll; st0 = O.Dig.Strikes; bn0 = p.AxeBusyNos; sg0 = O.Dig.Swings; if (lcD) lcD.GateChop = true;
                    { float t = Time.time; while (Time.time - t < 3f && O.Dig.Swings == sg0) { In5.Tick(); yield return null; } }
                    if (lcD) lcD.GateChop = false; bool swung3 = O.Dig.Swings > sg0; GE.Survival.Move.MoveAct.KnockedUntil = Time.time + 2.0f;
                    { float t = Time.time; while (Time.time - t < 2.3f) { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); yield return null; } }
                    wfD.AimTest = null; int kdWood = ax.SwingsAll - sa0, kdStr = O.Dig.Strikes - st0, kdNo = p.AxeBusyNos - bn0;
                    Check(swung3 && kdStr == 1 && kdWood == 0 && kdNo == 1, $"the axe on wood, the strike comes due while he is knocked down (FORCED: MoveAct.KnockedUntil set for 2 s as the swing began): strikes that came due {kdStr}, strikes the wood rule counted {kdWood} (wanted 0), swallowed {kdNo} (wanted 1)");
                }
                liAx.Inv.Selected = -1; sw.Clear(); yield return Seconds(0.5f);
            }
            // ---- the second group and midnight (forced here: the switch is off by default) ----
            if (r.S.ownJobOn)
            {
                Say("  NOT ASKED: the three claims that the patrol loses him and walks off at midnight: with its own job on (CrashWatchSettings.ownJobOn) none leaves by the clock any more (CrashWatchPatrol.PatrolTick). Asked instead: what does end a patrol, one far from him and unseen is taken out of the world");
                O.Move.Place(sp, 0f); cb.Warmth = 100f; cb.Health = 100f; sw.Clear(); yield return Seconds(1f); int made = p.SpawnPatrol(3, 1); yield return Seconds(6f); int left0 = 0, near = 0, seen = 0, out0 = p.OwnRemoved; float last = -1f; var mine = new int[GE.Survival.Swarm.SwarmRig.Max]; var far = new float[mine.Length]; for (int k = 0; k < mine.Length; k++) if (k < sw.Count && sw.IsAlive(k)) { mine[k] = sw.Gen[k] + 1; left0++; }
                // FORCED: he is put 300 m from the wake spot, on the side farthest from every sleeper (one near him would draw the map)
                var to = Vector3.forward; float clear = -1f; for (int a = 0; a < 360; a += 15) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; float n = 9999f; foreach (var s in CrashWatchSleepers.Made) if (s) n = Mathf.Min(n, Flat(s.transform.position - (sp + d * 300f)).magnitude); if (n > clear) { clear = n; to = d; } }
                var at = sp + to * 300f; O.Move.Place(new Vector3(at.x, T.Gen.Height(at.x, at.z) + 0.5f, at.z), 0f); int left = left0; float tF = Time.time, limit = r.S.removeUnseenS + 30f;
                while (Time.time - tF < limit && left > 0)
                {
                    cb.Warmth = 100f; cb.Health = 100f; yield return null; var me = O.Valley.Player.transform.position; left = 0;
                    for (int k = 0; k < mine.Length && k < sw.Count; k++) { if (mine[k] == 0) continue; if (sw.IsAlive(k) && sw.Gen[k] + 1 == mine[k]) { left++; far[k] = Flat(sw.Pos[k] - me).magnitude; if (p.SeesAt(sw.Pos[k])) seen++; continue; } mine[k] = 0; last = Time.time - tF; if (far[k] < r.S.removeFarM) near++; }
                }
                Check(made == 3 && left0 == 3 && left == 0 && near == 0 && p.OwnRemoved - out0 >= 3, $"what ends a patrol with its own job on: {made} made, {left0} alive as he is put 300 m away (FORCED, {clear:0} m from the nearest sleeper); {left0 - left} are taken out of the world, the last after {last:0} s ({r.S.removeUnseenS:0} s unseen are asked, {limit:0} s allowed), {left} left, {near} of them nearer than {r.S.removeFarM:0} m to him (wanted 0); by the job's own rule {p.OwnRemoved - out0}; frames in which his camera had one in its picture {seen}. That a search which finds nothing ends by itself is the gate cw38's, not asked here");
                O.Move.Place(sp, 0f); sw.Clear();
            }
            else
            {
                O.Move.Place(sp, 0f); cb.Warmth = 100f; cb.Health = 100f; int outA = p.WalkedOut; int made = p.SpawnPatrol(3, 1); yield return Seconds(6f); float d0 = 0f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) d0 += Flat(sw.Pos[k] - sp).magnitude;
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 0.1f)); yield return Seconds(12f); float d1 = 0f; int alive = 0; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { d1 += Flat(sw.Pos[k] - sp).magnitude; alive++; }
                Check(made == 3 && p.Left && sw.Chasers == 0 && (d1 > d0 || (alive < made && p.WalkedOut - outA == made - alive)), /* mend 9b: the ones still alive are farther; ones taken out were 40 m off or more by the rule */ $"a group on route B ({made} came); at {O.Clock.Face} they lose him and walk off: chasing {sw.Chasers}, their summed distance from him {d0:0} -> {d1:0} m, {alive} alive 12 s after (taken out by the walked-off rule meanwhile: {p.WalkedOut - outA})");
                // ONE-WORLD-1 mend 9b (the Lead 12-27): a walked-off one walks away from him and is taken out only 40 m off and out of his picture (or 150 m off), as the raid's leavers
                bool old9 = CrashWatchPatrol.ProbeKeepWalkedOff; var cam9 = Camera.main; var fc9 = Object.FindAnyObjectByType<GE.Survival.Core.FollowCamera>();
                bool InPic9(Vector3 q) { if (!cam9) return false; var v = cam9.WorldToViewportPoint(q + Vector3.up * 0.6f); return v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; } // the gate's own reading: inside the picture, no margin, fog not asked
                string Where9(int k) { var q = sw.Pos[k]; var me = O.Valley.Player.transform.position; return $"[{k}: ({q.x:0.0}, {q.z:0.0}), {Flat(q - me).magnitude:0.0} m from him, speed {Flat(sw.Vel[k]).magnitude:0.00} m/s, {(sw.InWindowPub(q) ? "on the map" : "off the map")}, {(InPic9(q) ? "in" : "out of")} his picture, fog there {(cam9 ? r.FogShare((q - cam9.transform.position).magnitude) * 100f : 0f):0} %]"; }
                sw.Clear();
                {
                    // FORCED: the clock back to 22:00, a group made on route B, waited for until all are on the map and the nearest within 45 m; then the clock past midnight.
                    // His camera (FORCED, every frame): 4 s turned away from them, 20 s on them, then away again.
                    O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 22f)); string face0 = O.Clock.Face; O.Move.Place(sp, 0f); int made2 = p.SpawnPatrol(3, 1); float t9 = Time.time;
                    while (Time.time - t9 < 120f) { cb.Warmth = 100f; cb.Health = 100f; bool all = sw.Alive > 0; float near = 999f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { if (!sw.InWindowPub(sw.Pos[k]) || Flat(sw.Pos[k] - sp).magnitude > 32f) all = false; near = Mathf.Min(near, Flat(sw.Pos[k] - sp).magnitude); } if (all) break; yield return null; }
                    float came = Time.time - t9; int alive2 = sw.Alive, kills9 = sw.Kills, out9 = p.WalkedOut; Vector3 site0 = sw.Site;
                    bool away = true; void Look9() { if (!fc9) return; Vector3 c = Vector3.zero; int n = 0; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { c += sw.Pos[k]; n++; } if (n == 0) return; var d = c / n - fc9.transform.position; fc9.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + (away ? 180f : 0f); }
                    var was = new bool[GE.Survival.Swarm.SwarmRig.Max]; var picWas = new bool[was.Length]; var dWas = new float[was.Length]; var dAt0 = new float[was.Length]; var stood = new float[was.Length];
                    string at0 = ""; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { was[k] = true; dAt0[k] = dWas[k] = Flat(sw.Pos[k] - O.Valley.Player.transform.position).magnitude; at0 += Where9(k) + " "; }
                    O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 0.1f)); string face1 = O.Clock.Face;
                    int goneAll = 0, gonePic = 0, goneNear = 0, goneWatched = 0, grew = 0; float nearestGone = 999f, longestStood = 0f, tGone = -1f; string gone = "";
                    t9 = Time.time;
                    while (Time.time - t9 < 90f && sw.Alive > 0)
                    {
                        float e = Time.time - t9; away = e < 2f || e >= 24f; cb.Warmth = 100f; cb.Health = 100f; Look9(); yield return null; var me = O.Valley.Player.transform.position;
                        for (int k = 0; k < sw.Count && k < was.Length; k++)
                        {
                            bool a = sw.IsAlive(k);
                            if (was[k] && !a) { goneAll++; if (picWas[k]) gonePic++; if (dWas[k] < 40f) goneNear++; if (!away) goneWatched++; nearestGone = Mathf.Min(nearestGone, dWas[k]); if (dWas[k] > dAt0[k] + 1f) grew++; gone += $"[{k} went {e:0.0} s after the walk-off, {dWas[k]:0.0} m from him (it began {dAt0[k]:0.0} m off), {(picWas[k] ? "IN" : "out of")} his picture the frame before, his camera {(away ? "turned away" : "on them")}] "; }
                            was[k] = a; if (!a) continue; picWas[k] = InPic9(sw.Pos[k]); dWas[k] = Flat(sw.Pos[k] - me).magnitude;
                            if (e > 3f) { stood[k] = Flat(sw.Vel[k]).magnitude < 0.2f ? stood[k] + Time.deltaTime : 0f; longestStood = Mathf.Max(longestStood, stood[k]); }
                        }
                        if (tGone < 0f && sw.Alive == 0) tGone = e;
                    }
                    string at1 = ""; int left = 0; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { left++; at1 += Where9(k) + " "; }
                    string staged = $"FORCED: the clock set to {face0}, a group of {made2} made on route B, all on the map and within 32 m of him after {came:0} s, then the clock set to {face1}; his camera turned away from them for 2 s, on them for 22 s, then away; the night's own fog, {r.FogShare(10f) * 100f:0} % at 10 m, {r.FogShare(30f) * 100f:0} % at 30 m. At the walk-off: {at0}";
                    if ((sw.Site - site0).sqrMagnitude > 1f) { notStaged19++; Say($"  NOT STAGED: the walk-off: the swarm's map moved meanwhile (a sleeper is near): from ({site0.x:0}, {site0.z:0}) to ({sw.Site.x:0}, {sw.Site.z:0})"); }
                    else if (old9) Check(left > 0, $"FORCED: the mend is switched off (the code as it was). {staged} 90 s after the walk-off {left} of {alive2} are still in the world; the longest any stood (under 0.2 m/s) {longestStood:0.0} s: {at1}");
                    else
                    {
                        Check(made2 == 3 && alive2 == 3 && goneNear == 0 && gonePic == 0 && goneWatched == 0, $"the walk-off, none is taken out near him or in his picture. {staged} Taken out {goneAll} of {alive2}: nearer than 40 m {goneNear} (wanted 0; the nearest went {(goneAll > 0 ? nearestGone.ToString("0.0") : "-")} m off), in his picture the frame before {gonePic} (wanted 0), while his camera was on them {goneWatched} (wanted 0): {gone}");
                        Check(goneAll == alive2 && left == 0 && grew == goneAll && longestStood < 3f && sw.Kills == kills9 && p.WalkedOut - out9 == alive2, $"the walk-off, they walk away from him and all go: {goneAll} of {alive2} gone ({(tGone < 0f ? "not all in 90 s" : $"the last {tGone:0} s after the walk-off")}), {left} left; each was farther from him when it went than at the walk-off: {grew} of {goneAll}; the longest any stood (under 0.2 m/s, counted from 3 s on) {longestStood:0.0} s (wanted under 3); taken out by the rule {p.WalkedOut - out9}; kills counted {sw.Kills - kills9} (wanted 0) {at1}");
                    }
                    O.Move.Place(sp, 0f);
                }
                sw.Clear();
            }
            In5.End();
            Say($"RESULT cw19 seed {T.Seed}: {(fails == 0 ? "PASS" : $"{fails} FAILED")}{(notStaged19 > 0 ? $", {notStaged19} NOT STAGED" : "")}"); Done(fails == 0 ? 0 : 1);
        }

        // WORLD-CW-17 proof (Lead 12-22): 4 swarm units on the one world's real ground, shot with the rifle. Measure only.
        static IEnumerator Run18()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var sp = r.SpawnAt; var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
            Say($"=== WORLD-CW-17 proof: the swarm on the one world's ground, seed {T.Seed} ===");
            var swGo = new GameObject("SwarmRig (CW-17 proof)"); var sw = swGo.AddComponent<GE.Survival.Swarm.SwarmRig>(); var life = swGo.AddComponent<GE.Survival.Swarm.SwarmLife>();
            sw.Host = T; sw.settings.hp = 20f; sw.FollowPlayer = true; sw.SetSite(sp);
            GE.Survival.Loop.GunPlay.LoopGun.RifleOnly = true;
            var gun = inv.gameObject.AddComponent<GE.Survival.Loop.GunPlay.LoopGun>(); gun.makeRange = false;
            { float tg = Time.time; while (!gun.Ready && Time.time - tg < 10f) yield return null; }
            Say($"  the rifle: ready {gun.Ready}; the swarm's ground host: {(sw.Host != null ? sw.Host.GetType().Name : "none")}, ready {(sw.Host != null && sw.Host.Ready)}, ground {(sw.Host != null && sw.Host.Ground != null)}, player {(sw.Host != null && sw.Host.Player)}");
            if (!gun.Ready) { Say("RESULT cw18: the rifle did not come up"); Done(1); yield break; }
            gun.SetFrame(GE.Survival.Loop.GunPlay.GunFrame.Rifle, true); gun.TopUpRifle(2);
            Say($"  the rifle in hand: {gun.FrameNow}, {gun.InMag} in the magazine, {gun.RifleMags} spare");
            Vector3 mid = Vector3.zero; foreach (var f in r.FirePoints) mid += f; mid /= Mathf.Max(1, r.FirePoints.Count);
            var dir = Flat(sp - mid).sqrMagnitude > 1f ? Flat(sp - mid).normalized : Vector3.forward; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            var me = sp + dir * 8f; me.y = T.Gen.Height(me.x, me.z); O.Move.Place(me, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 8f; } yield return Seconds(1.5f);
            var from = me + dir * 40f; from.y = T.Gen.Height(from.x, from.z);
            int made = sw.SpawnGroup(from, me - from, 4, GE.Survival.Swarm.SwarmRig.Shape.Line);
            Say($"  spawned {made} of 4 in a line 40 m ahead of him; their walk speed read from him: {sw.WalkMs:0.00} m/s; health {sw.settings.hp:0}; bite {life.settings.biteHurt:0} per {life.settings.biteEveryS:0.0} s within {life.settings.meleeM:0.00} m; they go for him within {life.settings.reachM:0} m");
            float t0 = Time.time, hp0 = cb.Health, w0 = cb.Warmth; int shots0 = gun.Shots, hits0 = gun.Hits, kills0 = sw.Kills; float next = 0f, worstOff = 0f, firstKill = -1f, nearest = 99f; bool fire = false;
            var p0 = new Vector3[sw.Count]; for (int k = 0; k < sw.Count; k++) p0[k] = sw.Pos[k]; float moved = 0f;
            while (Time.time - t0 < 60f && sw.Alive > 0)
            {
                int best = -1; float bd = 1e9f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { float d = Flat(sw.Pos[k] - pt.position).magnitude; if (d < bd) { bd = d; best = k; } worstOff = Mathf.Max(worstOff, Mathf.Abs(sw.Pos[k].y - sw.Host.Ground.SurfaceHeight(sw.Pos[k].x, sw.Pos[k].z))); }
                nearest = Mathf.Min(nearest, bd);
                if (best >= 0 && T.Camera)
                {
                    var cam = T.Camera.Cam.transform; var aim = sw.Pos[best] + Vector3.up * (sw.BellyM + 0.1f) - cam.position;
                    T.Camera.Yaw = Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-aim.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
                    fire = Time.time - t0 > 8f && bd < 30f; // let them walk 8 s first
                }
                GE.Survival.Loop.GunPlay.LoopGun.GateAim = fire; GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = fire;
                if (firstKill < 0f && sw.Kills > kills0) firstKill = Time.time - t0;
                if (Time.time - t0 >= next) { next += 4f; Say($"    {Time.time - t0:00} s: alive {sw.Alive}, chasing {sw.Chasers}, nearest {bd:0.0} m, shots {gun.Shots - shots0}, hits {gun.Hits - hits0}, kills {sw.Kills - kills0}, magazine {gun.InMag}, his health {cb.Health:0}, warmth {cb.Warmth:0}"); }
                yield return null;
            }
            for (int k = 0; k < p0.Length; k++) moved = Mathf.Max(moved, Flat(sw.Pos[k] - p0[k]).magnitude);
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false;
            Say($"  after {Time.time - t0:0} s: alive {sw.Alive} of {made}; kills {sw.Kills - kills0}; first kill at {firstKill:0.0} s; shots {gun.Shots - shots0}, hits {gun.Hits - hits0}; the farthest one moved {moved:0} m; nearest they came {nearest:0.0} m; feet off the snow surface at most {worstOff:0.00} m; his health {hp0:0} -> {cb.Health:0}, warmth {w0:0} -> {cb.Warmth:0}; deaths {cb.Deaths}");
            Say($"RESULT cw18 seed {T.Seed}: {(made == 4 && sw.Alive == 0 ? "PASS: all four shot" : "NOT PASSED")}"); Done(0);
        }

        // WORLD-CW-11 (the axe) + the CW-13 proposal's facts: the wake spot, the axe, the nearest trees, the wreck parts, a bigger fire by the rules
        static IEnumerator Run13()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            { float tw = Time.time; while (r.S.hullNight && (!r.HullNightLaid || !r.AxeLaid) && Time.time - tw < 15f) yield return null; }
            var sn = O.Snow; var sp = r.SpawnAt; var wf = W; var ws = wf.W.Set; float nightS = DayClock.NightS(O.DaySettings.clock), hourS = nightS / 12f;
            Say($"=== WORLD-CW-11 the axe, the trees; CW-13 facts: the wreck parts, a bigger fire, seed {T.Seed} ===");
            Say("  " + r.HullNightNote); Say("  " + (r.AxeNote.Length > 0 ? r.AxeNote : "no axe laid"));
            Say($"  where he wakes -> the hull fire: {Flat(r.HullFireAt - sp).magnitude:0.0} m; -> the pile: {Flat(r.PileAt - sp).magnitude:0.0} m");
            var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var loop = Object.FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var ax = Object.FindAnyObjectByType<WoodAxe>();
            float swingS = loop && loop.settings ? loop.settings.swingS : 1.6f;
            // the axe: taken the Loop's own way
            if (inv && r.AxeLaid)
            {
                GE.Survival.Loop.LoopInventory.Bundle mine = null; foreach (var b in inv.Bundles) if (b.Go && Flat(b.Go.position - r.AxeAt).magnitude < 0.3f) mine = b;
                var to = Flat(r.AxeAt - sp); float yawA = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(sp, yawA); if (T.Camera) T.Camera.Yaw = yawA; yield return Seconds(1.5f);
                bool aimed = inv.BundleAimed(out var ab) && ab == mine; int had = inv.Inv.CountOf("axe"); var worn = mine != null && mine.Things.Count > 0 ? mine.Things[0] as GE.Survival.Inventory.Worn : null;
                int got = mine != null ? inv.TakeBundle(mine) : 0; yield return null;
                Say($"  the axe taken: standing where he wakes and turned to it, the Loop's own aim {(aimed ? "names it" : "does NOT name it (he must look down at it or step nearer)")}; F's own take gave {got} thing(s): axes in the inventory {had} -> {inv.Inv.CountOf("axe")}, strikes left {(worn != null ? worn.Left + " / " + worn.Max : "-")}; the rig says taken {r.AxeTaken}; bundles left {inv.Bundles.Count}");
            }
            // what the axe does to wreck wood, by the cut rule
            if (ax)
            {
                var st = new Stem { ButtCm = r.S.wreckWoodCm, TopCm = r.S.wreckWoodCm, Len = r.S.wreckWoodLenM }; float cut = WoodCut.NextCutM(ax.Cut, st);
                Say(cut > 0f ? $"  the axe on a wreck piece ({st.ButtCm} cm x {st.Len} m, a \"branch\"): the cut rule offers a cut {cut} m from its end (thin poles are cut into {ax.Cut.poleCutM} m lengths, one swing): it leaves {cut} m and {st.Len - cut:0.0#} m; a piece of {st.ButtCm} cm made by a cut is named by its thickness: \"{WoodFire.KindOf(st.ButtCm)}\"" : $"  the axe on a wreck piece ({st.ButtCm} cm x {st.Len} m): the cut rule offers no cut");
                Say("  the axe on hull parts, crates, drums, seats: nothing (they are not wood pieces or trees; no rule reads them)");
            }
            // the trees: made real about him; read at the wake spot and at the hull
            foreach (var (label, at) in new[] { ("where he wakes", sp), ("the hull fire", r.HullFireAt) })
            {
                var p0 = at; p0.y = T.Gen.Height(p0.x, p0.z); O.Move.Place(p0, 0f); yield return Seconds(4f);
                if (!ax) { Say("  no WoodAxe in the scene: no trees read"); break; }
                var near = new List<WoodAxe.Standing>(ax.Trees); near.RemoveAll(t => t == null || !t.Go || t.Falling); near.Sort((a, b) => Flat(a.At - at).sqrMagnitude.CompareTo(Flat(b.At - at).sqrMagnitude));
                int n20 = 0, n40 = 0, n80 = 0; foreach (var t in near) { float d = Flat(t.At - at).magnitude; if (d <= 20f) n20++; if (d <= 40f) n40++; if (d <= 80f) n80++; }
                Say($"  trees standing about {label} (the ones made real now: {near.Count}): within 20 m {n20}, 40 m {n40}, 80 m {n80}");
                for (int i = 0; i < near.Count && i < 4; i++)
                {
                    var t = near[i]; float kg = WoodCut.FrustumKg(ax.Cut, t.ButtCm, t.TopCm, t.H), lathKg = Mathf.PI * r.S.wreckWoodCm * r.S.wreckWoodCm / 40000f * r.S.wreckWoodLenM * 500f;
                    float life = wf.W.LifeS(t.ButtCm), play = life / ws.burnSpeed * ws.fuelLastsMul, fl = play * (1f - Mathf.Sqrt(ws.emberShare));
                    Say($"    {Flat(t.At - at).magnitude:0.0} m: {(t.Burnt ? "burnt " : "")}{t.Name}, butt {t.ButtCm:0} cm, top {t.TopCm:0} cm, {t.H:0.0} m tall; {t.Need} axe strikes to fell = {t.Need * swingS:0} s at {swingS} s a strike ({t.Need * swingS / hourS * 60f:0} game minutes, rests not counted); the stem holds {kg:0.0} kg = {kg / lathKg:0} wreck pieces by weight; by the burn rule a piece as thick as its butt flames {fl / hourS:0.0} game hours");
                }
            }
            // the cold he works in: the open by the nearest tree, now (the evening, clear) and as the rule reads a night blizzard
            { var rd = sn.ReadingAt(sp); float perS = Object.FindAnyObjectByType<ColdBody>() ? 0.104f * rd.FeltC : 0f; Say($"  the cold where he wakes at {O.Clock.Face}: feels {rd.FeltC:0.0} C (wind {rd.WindMs:0.0} m/s, shelter {rd.Shelter:0.00}): warmth {perS:+0.00;-0.00}/s by the body rule, so 100 warmth lasts {(perS < 0f ? (100f / -perS).ToString("0") + " s" : "for ever")} of work out there"); }
            // the wreck parts: where each stands from the hull fire and the wake spot
            if (r.CrashRoot)
            {
                Say("  the wreck's parts (LD model CrashSite_v02), m from the hull fire / m from where he wakes / size m:");
                var rows = new List<(float d, string s)>();
                foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>(true))
                {
                    string n = t.name; if (n.StartsWith("BERM_") || n.StartsWith("SCORCH_") || n.Contains("(Clone)") || n.StartsWith("Axe on")) continue;
                    if (!(n.StartsWith("HULL_") || n.StartsWith("WING_") || n.StartsWith("ENG_") || n.StartsWith("DEB_") || n.StartsWith("MRK_") || n.StartsWith("PT_"))) continue;
                    var mr = t.GetComponent<Renderer>(); var c = mr ? mr.bounds.center : t.position; var sz = mr ? mr.bounds.size : Vector3.zero; float d = Flat(c - r.HullFireAt).magnitude;
                    rows.Add((d, $"    {n}: {d:0.0} / {Flat(c - sp).magnitude:0.0}{(mr ? $" / {sz.x:0.0} x {sz.y:0.0} x {sz.z:0.0}" : " / a point")}{(mr && t.GetComponent<Collider>() ? "" : mr ? " (no collider: walked through)" : "")}"));
                }
                rows.Sort((a, b) => a.d.CompareTo(b.d)); foreach (var x in rows) Say(x.s);
            }
            // a bigger fire by the rules
            Say("  a bigger fire by the wood rule (the warm edge is the lit pool's edge; felt warmth near it before the body's cap):");
            foreach (float kw in new[] { 2.5f, 5f, 9f, 18f, 36f, 72f })
                Say($"    {kw} kW: warm and lit to {WoodFire.WarmEdgeM(ws, kw):0.0} m; felt +{WoodFire.PoolFeltC(ws, kw, 1.3f):0} C at 1.3 m, +{WoodFire.PoolFeltC(ws, kw, 3f):0} C at 3 m, +{WoodFire.PoolFeltC(ws, kw, 5f):0} C at 5 m");
            { float cm = r.S.wreckWoodCm, life = wf.W.LifeS(cm), kg = Mathf.PI * cm * cm / 40000f * r.S.wreckWoodLenM * 500f, play = life / ws.burnSpeed * ws.fuelLastsMul, fl = play * (1f - Mathf.Sqrt(ws.emberShare));
              Say($"    one wreck piece: {kg:0.00} kg, about {2f * ws.kjPerKg * kg / life:0.0} kW fresh, flames {fl / hourS:0.0} game hours whatever the fire's size: more pieces at once make the fire wider and hotter, not longer; only thicker wood burns longer"); }
            Done(0);
        }
        static IEnumerator Run10()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || r == null || !r.Built || !r.CrashLaid) { Say("the scene or the crash site did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var wf = W; var sn = O.Snow; var sp = r.SpawnAt; var cs = cb.Cold; var ws = wf.W.Set; int restarts0 = N.Restarts; var wk = T.Player;
            // WORLD-CW-11: with the hull night laid, the case runs on the rig's own real pieces (its hull fire, its pile); else the CW-10 stand-ins
            { float tw = Time.time; while (r.S.hullNight && !r.HullNightLaid && Time.time - tw < 15f) yield return null; }
            bool real = r.HullNightLaid; real11 = real;
            float nightS = DayClock.NightS(O.DaySettings.clock), hourS = nightS / 12f;
            Say($"=== {(real ? "WORLD-CW-11 (real pieces: " + r.HullNightNote + ")" : "WORLD-CW-10")} {mode10}{tag10}, seed {T.Seed} ===  start {r.StartFace}; a night is {nightS / 60f:0.#} real minutes (one game hour = {hourS:0} s)");
            Say($"  the wood rule in this world: burnSpeed {ws.burnSpeed}, fuelLastsMul {ws.fuelLastsMul}, a 1 cm piece lives {ws.lifeS} s x cm^{ws.lifePow}, flame until {ws.emberShare:P0} is left, {ws.kjPerKg} kJ/kg; felt warmth near a fire {ws.feltCPerKw * 4f} C per kW (soft cap {ws.warmGroupMaxC}), edge {ws.warmEdgeM.x} + {ws.warmEdgeM.y} x sqrt(kW) m");
            { string L(string k, float cm, float len) { float kg = Mathf.PI * cm * cm / 40000f * len * 500f, life = wf.W.LifeS(cm), play = life / ws.burnSpeed * ws.fuelLastsMul, fl = play * (1f - Mathf.Sqrt(ws.emberShare)); return $"{k} {cm} cm x {len} m: {kg:0.00} kg, starts at {2f * ws.kjPerKg * kg / life:0.0} kW, flames {fl / hourS:0.0} game hours ({fl / nightS * 12f / 10.5f:0.0} of this night)"; }
              Say("  by that rule, one dry piece burning well: " + L("stick", 2f, 0.7f) + "; " + L("branch", 4f, 1f) + "; " + L("log", 11f, 0.45f) + "; " + L("the wreck lath", cm10, len10)); }
            var wt = sn.WindToward; var lee = new Vector3(wt.x, 0f, wt.y).normalized; var cells = HullCells8(r);
            Vector3 hullBody = sp, hullFire = sp; string part = "-"; float bestSh = -1f, pick = -1f;
            var shOf = new float[cells.Count]; for (int i = 0; i < cells.Count; i++) { shOf[i] = cells[i].tall ? sn.ShelterAt(cells[i].at, 1.8f) : -1f; bestSh = Mathf.Max(bestSh, shOf[i]); }
            var disc = new int[cells.Count]; for (int i = 0; i < cells.Count; i++) disc[i] = -1;
            for (int i = 0; i < cells.Count; i++)
            {
                if (shOf[i] < bestSh - 0.05f) continue;
                for (int f = 0; f < cells.Count; f++)
                {
                    if (cells[f].part != cells[i].part) continue; float d = Flat(cells[f].at - cells[i].at).magnitude; if (d < 1.15f || d > 1.45f) continue;
                    if (disc[f] < 0) { int n = 0; foreach (var c in cells) if (Flat(c.at - cells[f].at).sqrMagnitude <= 0.2501f) n++; disc[f] = n; }
                    if (disc[f] < 13) continue;
                    float score = shOf[i] + 0.2f * sn.FireShelterAt(cells[f].at); if (score > pick) { pick = score; hullBody = cells[i].at; hullFire = cells[f].at; part = cells[i].part; }
                }
            }
            if (real) { hullBody = r.HullBodyAt; hullFire = r.HullFireAt; part = r.HullPart; pick = 1f; }
            if (pick < 0f) { Say("  !! no standing spot in the hull has room for a fire 1.3 m away"); Done(2); yield break; }
            Vector3 bodyAt = hullBody, fireAt = hullFire; bool open = mode10 == "open";
            if (open)
            {
                // the least sheltered ground about the site (rings round every fire point): body and flame both in the wind
                float lo = 9f; Vector3 bestF = hullFire; for (int i = 0; i < r.FirePoints.Count; i++) foreach (float dist in new[] { 8f, 14f, 20f }) for (int a = 0; a < 12; a++)
                { var q = r.FirePoints[i] + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * dist; q.y = T.Gen.Height(q.x, q.z); float sh = sn.ShelterAt(q + lee * 1.3f, 1.8f) + sn.FireShelterAt(q); if (sh < lo) { lo = sh; bestF = q; } }
                fireAt = bestF; bodyAt = fireAt + lee * 1.3f;
                Say($"  open: the same fire laid in the open, {Flat(fireAt - hullFire).magnitude:0} m from the hull fire's place; he stands 1.3 m to its lee, body shelter there {sn.ShelterAt(bodyAt, 1.8f):0.00}, flame shelter {sn.FireShelterAt(fireAt):0.00}");
            }
            else Say($"  the hull spot: in {part}, {Flat(hullBody - sp).magnitude:0.0} m from where he wakes; body shelter {sn.ShelterAt(hullBody, 1.8f):0.00}; the fire's place 1.3 m from him, flame shelter {sn.FireShelterAt(hullFire):0.00}");
            bodyAt.y = T.Gen.Height(bodyAt.x, bodyAt.z); float yaw = Mathf.Atan2((fireAt - bodyAt).x, (fireAt - bodyAt).z) * Mathf.Rad2Deg; if (!Cw34) O.Move.Place(bodyAt, yaw); var pt = O.Valley.Player.transform; if (Cw34) { float wakeYaw10 = pt.eulerAngles.y; Vector3 wake10 = pt.position; yield return Walk34(r, bodyAt, yaw); if (CwHull10) { yield return Hull10(r, wake10, wakeYaw10, bodyAt, yaw); Done(hull10Fails == 0 ? 0 : 1); yield break; } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw34walk") >= 0) { Say($"RESULT cw34 walk only: {(walk34Ok ? "PASS" : "1 FAILED")}"); Done(walk34Ok ? 0 : 1); yield break; } }
            yield return Seconds(3f);
            // what wood lies about today (the world's own scatter is made real within 35 m of him): loose, cold, not the site's fires
            { var site = new HashSet<WoodPiece>(); foreach (var l in r.FireWood) foreach (var p in l) site.Add(p);
              var cnt = new Dictionary<string, int[]>(); float nearStick = 999f, nearLog = 999f;
              foreach (var p in wf.W.Pieces) { if (site.Contains(p) || p.AnyHot || p.AllAsh || p.Fixed) continue; float d = Flat((p.A + p.B) * 0.5f - bodyAt).magnitude; if (!cnt.TryGetValue(p.Kind, out var c)) cnt[p.Kind] = c = new int[3]; if (d <= 10f) c[0]++; if (d <= 20f) c[1]++; if (d <= 35f) c[2]++; if (p.Kind == "stick") nearStick = Mathf.Min(nearStick, d); if (p.Kind == "log") nearLog = Mathf.Min(nearLog, d); }
              string line = ""; foreach (var kv in cnt) line += $"{kv.Key} {kv.Value[0]} / {kv.Value[1]} / {kv.Value[2]}; ";
              Say($"  loose cold wood about him today, within 10 / 20 / 35 m: {(line.Length > 0 ? line : "none; ")}nearest stick {(nearStick < 900f ? $"{nearStick:0.0} m" : "none")}, nearest loose log {(nearLog < 900f ? $"{nearLog:0.0} m" : "none")}; one bar place holds {O.GetComponentInChildren<GE.Survival.Loop.LoopInventory>()?.settings?.stackStick ?? Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>()?.settings?.stackStick ?? -1} sticks; wood over {Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>()?.settings?.oneHandMaxLenM ?? -1f} m or {Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>()?.settings?.oneHandMaxKg ?? -1f} kg is hauled, one piece a trip");
              int logs = 0; foreach (var l in r.FireWood) foreach (var p in l) if (p.Kind == "log" && p.Cm >= 8f) logs++; Say($"  the site's own fires hold {logs} logs (11 cm): a burning piece can be taken by its cold end (carryFire {Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>()?.settings?.carryFire})"); }
            for (int i = 0; i < r.FirePoints.Count; i++)
                if (!real && Flat(r.FirePoints[i] - bodyAt).magnitude < 15f)
                {
                    foreach (var p in r.FireWood[i]) for (int k = 0; k < p.S.Length; k++) { var g = p.S[k]; g.Heat = 0f; g.S = SegState.Cold; p.S[k] = g; }
                    Say($"  the site's own fire F{i + 1} is {Flat(r.FirePoints[i] - bodyAt).magnitude:0.0} m from him: the probe put it out, so only the case's own fire counts");
                }
            // the piles: pile10 laths at every fire point of the site
            var piles = new List<(Vector3 at, int left, int f)>(); for (int i = 0; i < r.FirePoints.Count && !real; i++) piles.Add((r.FirePoints[i], pile10, i + 1));
            var realPile = new List<WoodPiece>(); int taken = 0;
            if (real)
            {
                realPile.AddRange(r.PileWood); var pileAt = r.PileAt; pile34 = realPile.Count; // cw34 line 5: how many pieces his set lays in the pile
                if (open)
                {   // the same fire and the same pile, carried out into the open: the pile as far from him as it is from the hull spot
                    var side2 = new Vector3(lee.z, 0f, -lee.x); float pd = Flat(r.PileAt - r.HullBodyAt).magnitude; pileAt = bodyAt + side2 * pd; pileAt.y = T.Gen.Height(pileAt.x, pileAt.z);
                    CrashWatchRig.ProbeHearthOff = true; Say("  FORCED for this run: the crash's rule that holds the hull fire's wood where it lies (CW-19) is off, or it pulls the wood back into the hull every step (the runs before 12-25 evening had that fault: fire heat +0.0 all night)");
                    int k = 0; foreach (var p in r.HullFireWood) { wf.PlaceAt(p, fireAt, Quaternion.Euler(0f, k % 2 == 0 ? -12f : 12f, 0f) * Vector3.Cross(Vector3.up, Flat(fireAt - bodyAt).normalized)); k++; }
                    k = 0; foreach (var p in realPile) { wf.PlaceAt(p, pileAt + side2 * ((k % 4) * 0.06f - 0.09f), lee); k++; }
                }
                if (mode10 == "alone") { foreach (var p in r.HullFireWood) wf.W.Pieces.Remove(p); }
                piles.Add((pileAt, realPile.Count, 0)); pile10 = realPile.Count;
            }
            { var ds = new List<string>(); var srt = new List<(float d, int f)>(); foreach (var pl in piles) srt.Add((Flat(pl.at - bodyAt).magnitude, pl.f)); srt.Sort((x, y) => x.d.CompareTo(y.d)); foreach (var x in srt) ds.Add($"F{x.f} {x.d:0} m");
              Say($"  the wreck wood: {pile10} laths ({cm10} cm x {len10} m, dry) at each of the site's {piles.Count} fire points; from him: {string.Join(", ", ds)}"); }
            var mine = new List<WoodPiece>(); int laid = 0; var tan10 = Vector3.Cross(Vector3.up, Flat(fireAt - bodyAt).normalized); WoodPiece lastLaid = null; float checkAt = -1f; int tries = 0, putBack = 0; float burnS = 0f; var nh = Object.FindAnyObjectByType<GE.Survival.FireScene.NightHealth>();
            // the middle of the hot wood of this fire (where a hand would lay the next piece), and how far a piece rests from it
            Vector3 HotMid(WoodPiece self) { Vector3 sum = Vector3.zero; float w = 0f; foreach (var o in mine) { if (o == self) continue; foreach (var g in o.S) if (g.S == SegState.Burning || g.S == SegState.Ember) { sum += g.At * (g.Kw + 0.05f); w += g.Kw + 0.05f; } } var m = w > 0f ? sum / w : fireAt; m.y = fireAt.y; return Flat(m - fireAt).magnitude > 0.6f ? fireAt : m; }
            float HotGap(WoodPiece self) { float best = 9f; foreach (var o in mine) { if (o == self) continue; for (int i = 0; i < o.S.Length; i++) { if (o.S[i].S != SegState.Burning && o.S[i].S != SegState.Ember) continue; WoodFire.SegEnds(o, i, out var a0, out var a1); WoodFire.Closest(a0, a1, self.A, self.B, out var c1, out var c2); best = Mathf.Min(best, Mathf.Max(0f, (c2 - c1).magnitude - o.R - self.R)); } } return best; }
            WoodPiece Lath(bool lit)
            {
                if (real)
                {   // a real piece of the pile, laid across the fire and left to settle on it (the game's own drop)
                    if (lit || taken >= realPile.Count) return null; var rp = realPile[taken++];
                    wf.PlaceAt(rp, HotMid(rp), Quaternion.Euler(0f, laid % 2 == 0 ? 35f : -35f, 0f) * tan10); laid++; mine.Add(rp); lastLaid = rp; checkAt = Time.time + 1.5f; tries = 0; return rp;
                }
                var at = fireAt; at.y = wf.RestY(at, at, 0f, null); bool stick = mode10 == "sticks";
                var p = stick ? wf.W.Make("stick", 0.1f, at, at + Vector3.forward * 0.7f) : wf.W.MakeOf("branch", cm10, len10, 0.1f, at, at + Vector3.forward * len10); wf.W.Pieces.Add(p);
                wf.PlaceAt(p, at + new Vector3(((laid % 3) - 1) * 0.05f, lit ? 0f : 0.04f, 0f), Quaternion.Euler(0f, laid % 2 == 0 ? 0f : 25f, 0f) * Vector3.forward); laid++;
                if (lit) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; }
                mine.Add(p); return p;
            }
            int startN = mode10 == "sticks" ? 1 : start10; for (int i = 0; i < startN && !real; i++) Lath(true);
            if (real && mode10 != "alone") { mine.AddRange(r.HullFireWood); startN = r.HullFireWood.Count; }
            if (mode10 == "alone") Say("  alone: the hull fire's wood is taken away; he sits in the hull with no fire, and fetches nothing");
            Say(mode10 == "sticks" ? "  the fire: ONE lit stick (2 cm x 0.7 m) 1.3 m from him, never fed" : $"  the fire: {startN} lit laths 1.3 m from him; he goes for one more lath whenever the fire is under {feedKw10} kW, but never sooner than {hold10} game hours after the last one (SURE-CATCH: a fresh piece touching flame catches within {ws.sureCatchS} s = {ws.sureCatchS / hourS * 60f:0} game minutes, on hot embers within {ws.sureCatchEmberS} s = {ws.sureCatchEmberS / hourS * 60f:0} game minutes){(mode10 == "miss1" ? $"; feed {missAt10} is missed (he goes {gapH10} game hours later)" : mode10 == "miss2" ? $"; feeds {missAt10} and {missAt10 + 1} are missed (he goes {2f * gapH10} game hours later)" : "")}");
            // WORLD-CW-12: no help. He walks to the pile and back on his own feet (W + Shift on a virtual keyboard, the view turned to the goal),
            // takes the piece into his hand by the game's own hold, turns the crosshair on the hot wood and sets it down by the game's own
            // set-down (Q). A piece that rolls off stays off. -cwModel: the old modelled trip (placed at the pile, put-backs).
            bool walk10 = real && !model10 && !open && mode10 != "alone" && mode10 != "sticks";
            void AimAt(Vector3 tgt) { var cam = Cam(); if (!cam || !T.Camera) return; var d3 = tgt - cam.transform.position; if (d3.sqrMagnitude < 0.01f) return; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.y / d3.magnitude, -1f, 1f)) * Mathf.Rad2Deg; }
            float FeetGap(WoodPiece p, Vector3 feet) { float best = 9f; for (int i = 0; i < p.S.Length; i++) { WoodFire.SegEnds(p, i, out var a0, out var a1); for (int k = 0; k <= 4; k++) best = Mathf.Min(best, Flat(Vector3.Lerp(a0, a1, k / 4f) - feet).magnitude); } return best; }
            var fedList = new List<WoodPiece>(); int leg = 0, stuck = 0, helped = 0, onFireSaid = 0; float legT = 0f, tripT0 = 0f, progT = 0f, sideUntil = -1f, walkedM = 0f, maxDrift = 0f; Vector3 progAt = Vector3.zero, lastPos = Vector3.zero; WoodPiece carried = null; string rests = "";
            // the way round the fire: if the straight line from his place to the pile passes within 1 m of the fire's middle, he goes by a point
            // beside the fire (the side with room for a body), as a player would; the room there is written down
            bool useVia = false; Vector3 via = fireAt; float setDownS = ArgF(System.Environment.GetCommandLineArgs(), "-cwSetDownS", 1.6f); /* he stands and faces the fire this long before he sets the piece down: at 0.7 s after a quarter turn the hand's swing flung it 1.3 to 3.7 m (seed 2) */ int wp = 0, viaStuck = 0, crumbStuck = 0; var crumbs = new List<Vector3>(); int crumbK = -1; float upMax = 0f; /* the way back = the way he walked out, step for step (the straight line back took him onto the hull roof on seed 2) */ float burnTrip = 0f; string burnWhen = "";
            if (walk10 && realPile.Count > 0)
            {
                Vector3 a = bodyAt, b = r.PileAt; var ab = Flat(b - a); float tt = Mathf.Clamp01(Vector3.Dot(Flat(fireAt - a), ab) / Mathf.Max(0.01f, ab.sqrMagnitude)); float pass = Flat(a + ab * tt - fireAt).magnitude;
                if (pass < 1f)
                {
                    var side = Vector3.Cross(Vector3.up, ab.normalized); float bestRoom = -1f;
                    foreach (float sg in new[] { 1f, -1f }) { float room = 0f; for (float m = 0.7f; m <= 2.01f; m += 0.1f) { var q = fireAt + side * sg * m; q.y = T.Gen.Height(q.x, q.z); bool blocked = false; foreach (var c in Physics.OverlapCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.5f, 0.25f)) if (!c.isTrigger && c.transform.root != pt.root && c.GetComponentInParent<WoodFireRig>() == null && !c.name.StartsWith("Chunk")) { blocked = true; break; } if (blocked) break; room = m; } if (room > bestRoom) { bestRoom = room; via = fireAt + side * sg * Mathf.Min(room, 1.2f); } }
                    useVia = bestRoom >= 1.3f; via.y = T.Gen.Height(via.x, via.z);
                    Say($"  the way to the pile: the straight line from his place passes {pass:0.00} m from the fire's middle (a burning piece is 1.1 m long, flame burns the feet within 0.3 m); room to pass beside the fire: {bestRoom:0.0} m from its middle{(useVia ? $"; he goes round by a point {Flat(via - fireAt).magnitude:0.0} m to the side" : "; NO room: he walks the straight line")}");
                }
                else Say($"  the way to the pile: the straight line from his place passes {pass:0.00} m from the fire's middle: clear");
            }
            // the way on foot from his place to the pile, round the wreck's colliders (a standing body); walked out and back along it
            List<Vector3> way = null; int wayK = 0; string stuckAt = "";
            if (walk10 && realPile.Count > 0)
            {
                way = r.WayOnFoot(bodyAt, r.PileAt); float len = 0f; if (way != null) for (int k = 1; k < way.Count; k++) len += Flat(way[k] - way[k - 1]).magnitude;
                var low = way == null ? r.WayOnFoot(bodyAt, r.PileAt, 1.1f) : null;
                if (way == null) Say("  why no way: " + r.WayWhy(bodyAt, r.PileAt));
                Say(way != null ? $"  the way on foot from his place to the pile, standing (1.8 m of head room): {len:0.0} m (the straight line is {Flat(r.PileAt - bodyAt).magnitude:0.0} m)" : $"  !! NO way on foot from his place to the pile for a standing body{(low != null ? " (there is one under 1.1 m of head room only: he cannot walk it)" : "")}: he walks the straight line");
                if (way != null) useVia = false;
            }
            if (walk10 || mode10 == "drops") In5.Begin();
            if (mode10 == "drops")
            {
                Say($"  DROPS: 30 wreck pieces, one at a time: taken into his hand at his place ({Flat(fireAt - bodyAt).magnitude:0.0} m from the fire), the crosshair turned on the hot wood, set down by the game's own Q (drops 1-10 aimed at the middle of the hot wood, 11-20 15 cm off it all round, 21-30 30 cm off); left 3 s to come to rest; then taken away, so each lands on the same small fire");
                int caughtN = 0, offN = 0, nearN = 0, saidN = 0; float worstGap = 0f, nearest = 9f, nearestHot = 9f;
                for (int n = 0; n < 30; n++)
                {
                    O.Move.Place(bodyAt, yaw); if (T.Camera) T.Camera.Yaw = yaw; yield return Seconds(0.3f);
                    var p = r.WreckWood(false, bodyAt - Flat(fireAt - bodyAt).normalized * 0.7f, tan10); yield return Seconds(0.4f);
                    bool tk = wf.TakeIntoHand(p); float ta = Time.time; var off = n < 10 ? Vector3.zero : Quaternion.Euler(0f, n * 36f, 0f) * Vector3.forward * (n < 20 ? 0.15f : 0.3f); while (Time.time - ta < 0.7f) { AimAt(HotMid(p) + off + Vector3.up * 0.08f); In5.Tick(); yield return null; }
                    int f0 = wf.Fed; bool dn = tk && wf.SetDown(); bool said = wf.Fed > f0; if (said) saidN++;
                    float tw = Time.time; float minFeet = 9f; while (Time.time - tw < 3f) { minFeet = Mathf.Min(minFeet, FeetGap(p, bodyAt)); In5.Tick(); yield return null; }
                    float gp = HotGap(p), feet = FeetGap(p, bodyAt); bool hot = false; foreach (var g in p.S) if (g.S != SegState.Cold) hot = true;
                    bool on = hot || gp <= ws.sureGapM; if (on) caughtN++; else offN++; if (feet < 0.5f) nearN++; worstGap = Mathf.Max(worstGap, hot ? 0f : gp); nearest = Mathf.Min(nearest, minFeet); if (hot) nearestHot = Mathf.Min(nearestHot, feet);
                    Say($"    drop {n + 1}: {(tk ? "" : "NOT taken into the hand; ")}{(dn ? "" : "NOT set down; ")}the game says {(said ? "on the fire" : "set down (not on a fire)")}; at rest {(hot ? "alight" : $"{gp * 100f:0} cm off the hot wood")}, its nearest point {feet:0.00} m from his feet (nearest on the way {minFeet:0.00} m), mid {Flat(p.Mid - fireAt).magnitude * 100f:0} cm from the fire's middle, {p.Mid.y - fireAt.y:+0.00;-0.00} m in height; it moved {(p.Mid - r.FeedMid).magnitude * 100f:0} cm since it was laid ({r.FeedsLaid} laid, {r.FeedGapM * 100f:0.0} cm from hot wood then)");
                    wf.W.Pieces.Remove(p); AimAt(fireAt + Vector3.up * 1.2f); yield return Seconds(0.2f);
                }
                float kwE = 0f; foreach (var p in mine) foreach (var g in p.S) kwE += g.Kw;
                Say($"  RESULT drops: 30 set down; {caughtN} on the fire (alight or within {ws.sureGapM * 100f:0} cm of hot wood), {offN} off it (worst {worstGap * 100f:0} cm off); the game said \"on the fire\" {saidN} times; pieces at rest within 0.5 m of his feet (flame burns the feet within 0.3 m): {nearN}; the nearest any came on the way down (out of his hand): {nearest:0.00} m; the nearest a burning one rested: {(nearestHot < 9f ? nearestHot.ToString("0.00") + " m" : "-")}; the fire at the end {kwE:0.0} kW");
                In5.End(); Done(0); yield break;
            }
            float tBegin = Time.time, tStart = Time.realtimeSinceStartup, lastHalf = -1f, minW = 999f, minHealth = 999f, holdUntilH = -1f, tripEnd = -1f, tripMinFelt = 0f, tripW0 = 0f, tripD = 0f, sumD = 0f; int fed = 0, trig = 0, moved = 0, missed = 0; string minWAt = "-", shiverAt = null, freezeAt = null, zeroAt = null, deadAt = null, feeds = "", walks = ""; bool kept = false, onTrip = false, emptySaid = false; Vector3 standAt = bodyAt; float shiverS = 0f, freezeS = 0f, zeroS = 0f; float deadH = -1f;
            // the Checker's note (12-25): where the game counts this fire, against where he stands and where the probe laid it
            string FireWhere() { float bd = 1e9f; foreach (var g in wf.W.Groups) if (g.Kw > 0f) bd = Mathf.Min(bd, Flat(g.At - pt.position).magnitude); return bd > 1e8f ? "no burning fire counted" : $"the nearest fire the game counts is {bd:0.0} m from him"; }
            while (Time.realtimeSinceStartup - tStart < 1350f)
            {
                float h = O.Clock.HourNow, hn = Mathf.Repeat(h - 20f, 24f); if (hn > 11.2f && Time.time - tBegin > 30f) break; if (kept && deadH < 0f) deadH = hn; if (kept && hn > deadH + 0.75f) { Say("  (the run ends here: he is dead)"); break; }
                if (walk10) { In5.Tick(); if (!onTrip) maxDrift = Mathf.Max(maxDrift, Flat(pt.position - bodyAt).magnitude); }
                else if (Flat(pt.position - standAt).magnitude > 0.4f)
                {
                    if (moved == 0) { var dv = pt.position - standAt; string cols = ""; foreach (var c in Physics.OverlapCapsule(standAt + Vector3.up * 0.3f, standAt + Vector3.up * 1.6f, 0.5f)) cols += (cols.Length > 0 ? ", " : "") + c.name; Say($"  (the first time he is put back: he was {Flat(dv).magnitude:0.00} m off his place, {dv.y:+0.00;-0.00} m in height, {(onTrip ? "at the pile" : "at the fire")}; things within 0.5 m of that place: {(cols.Length > 0 ? cols : "none")})"); }
                    O.Move.Place(standAt, yaw); moved++;
                }
                float kw = 0f; int flames = 0, embers = 0; float kg = 0f;
                foreach (var p in mine) foreach (var g in p.S) { kw += g.Kw; kg += g.Kg; if (g.S == SegState.Burning) flames++; else if (g.S == SegState.Ember) embers++; }
                if (nh && nh.BurnPerS > 0f && !kept) { burnS += Time.deltaTime; if (burnWhen.Length < 400 && (burnWhen.Length == 0 || !burnWhen.EndsWith(O.Clock.Face + (onTrip ? " (on a trip)" : " (at his place)")))) burnWhen += (burnWhen.Length > 0 ? ", " : "") + O.Clock.Face + (onTrip ? " (on a trip)" : " (at his place)"); }
                if (lastLaid != null && Time.time >= checkAt)
                {   // a hand would see a piece that rolled off the fire and put it back on: twice by the drop, then laid down by hand
                    float gp = HotGap(lastLaid); bool anyHot = false; foreach (var g in lastLaid.S) if (g.S != SegState.Cold) anyHot = true;
                    if (walk10) { float ft = FeetGap(lastLaid, pt.position); bool onIt = anyHot || gp <= ws.sureGapM; if (onIt) onFireSaid++; Say($"  {O.Clock.Face}  3 s after he set it down: the piece is {(anyHot ? "alight" : gp <= ws.sureGapM ? "on the hot wood" : $"{gp * 100f:0} cm OFF the hot wood (nobody puts it back)")}; its nearest point {ft:0.00} m from his feet"); rests += (rests.Length > 0 ? ", " : "") + (onIt ? "on" : $"{gp * 100f:0} cm off"); lastLaid = null; }
                    else if (anyHot || gp <= ws.sureGapM || gp > 8f || tries >= 3) lastLaid = null;
                    else { tries++; putBack++; wf.PlaceAt(lastLaid, HotMid(lastLaid), Quaternion.Euler(0f, tries * 40f, 0f) * tan10, tries < 3); checkAt = Time.time + 1.5f; Say($"  {O.Clock.Face}  the piece came to rest {gp * 100f:0} cm off the hot wood: he puts it back on ({(tries < 3 ? "dropped again" : "laid down by hand")})"); }
                }
                if (onTrip)
                {
                    tripMinFelt = Mathf.Min(tripMinFelt, cb.FeltNow);
                    if (walk10)
                    {
                        var me = pt.position; walkedM += Flat(me - lastPos).magnitude; lastPos = me;
                        if (leg < 2)
                        {
                            Vector3 goal = leg == 0 && carried != null ? carried.Mid : bodyAt; var fin = goal;
                            if (leg == 0 && way != null) { while (wayK < way.Count && (Flat(way[wayK] - me).magnitude < 0.4f || crumbStuck >= 2)) { wayK++; crumbStuck = 0; } if (wayK < way.Count && Flat(goal - me).magnitude > 1.3f) goal = way[wayK]; }
                            else if (leg == 0 && (crumbs.Count == 0 || Flat(me - crumbs[crumbs.Count - 1]).magnitude >= 0.5f)) crumbs.Add(me);
                            if (leg == 1) { while (crumbK >= 0 && (Flat(crumbs[crumbK] - me).magnitude < 0.4f || crumbStuck >= 2)) { crumbK--; crumbStuck = 0; } if (crumbK >= 0) goal = crumbs[crumbK]; }
                            if (useVia && wp == 0 && leg == 0) { var along = Flat(goal - via); if (Flat(via - me).magnitude < 0.6f || Vector3.Dot(Flat(me - via), along) > 0f || viaStuck >= 2) wp = 1; else goal = via; } var dd = Flat(goal - me); float dg = Flat(fin - me).magnitude; /* to the pile or to his place itself, not to the next point of the way */
                            if (T.Camera && dd.magnitude > 0.05f) { T.Camera.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; T.Camera.Pitch = 12f; }
                            In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, dg > 1.5f); In5.Hold(Key.D, Time.time < sideUntil);
                            if (Time.time - progT > 2.5f) { if (Flat(me - progAt).magnitude < 0.3f) { stuck++; if (useVia && wp == 0) viaStuck++; if (leg == 1 || way != null) crumbStuck++; sideUntil = Time.time + 0.9f; stuckAt += (stuckAt.Length < 600 ? $" ({me.x:0.0}, {me.z:0.0}) leg {leg} toward ({goal.x:0.0}, {goal.z:0.0});" : ""); Say($"  {O.Clock.Face}  he is STUCK on the way {(leg == 0 ? "to the pile" : "back")} ({Flat((leg == 0 && carried != null ? carried.Mid : bodyAt) - me).magnitude:0.0} m to go{(useVia && wp == 0 ? ", before the point beside the fire" : "")}): he steps to the side at ({me.x:0.0}, {me.z:0.0}); {Touching41(me)}"); } progT = Time.time; progAt = me; }
                            if (leg == 0 && dg < 1.3f) { bool tk = carried != null && wf.TakeIntoHand(carried); if (!tk) Say($"  {O.Clock.Face}  !! the piece did not come into his hand"); leg = 1; wp = 0; viaStuck = 0; var back = r.WayOnFoot(me, bodyAt); /* ONE-WORLD-1: the way home from where he took it, not the nearest point of the way out (that point could lie behind the hull wall) */ if (back != null) { crumbs.Clear(); for (int k = back.Count - 1; k >= 0; k--) crumbs.Add(back[k]); crumbK = crumbs.Count - 1; } else if (way != null) { crumbs.Clear(); crumbs.AddRange(way); crumbK = 0; float nb = 1e9f; for (int k = 0; k < crumbs.Count; k++) { float d = Flat(crumbs[k] - me).magnitude; if (d < nb) { nb = d; crumbK = k; } } } else crumbK = crumbs.Count - 1; crumbStuck = 0; progT = Time.time; progAt = me; }
                            else if (leg == 1 && dg < 0.35f) { In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); leg = 2; legT = Time.time; }
                            if (Time.time - tripT0 > 45f) { helped++; Say($"  {O.Clock.Face}  !! the trip is not done after 45 s ({dg:0.0} m to go, leg {leg}): the probe PUTS him at his place (help, counted)"); In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.Hold(Key.D, false); O.Move.Place(bodyAt, yaw); if (leg == 0 && carried != null) wf.TakeIntoHand(carried); leg = 2; legT = Time.time; }
                        }
                        else
                        {
                            AimAt(HotMid(carried) + Vector3.up * 0.08f);
                            if (Time.time - legT > setDownS)
                            {
                                int f0 = wf.Fed; bool dn = wf.SetDown(); bool said = wf.Fed > f0; if (carried != null) { fedList.Add(carried); mine.Add(carried); lastLaid = carried; checkAt = Time.time + 3f; }
                                onTrip = false; holdUntilH = hn + hold10; fed++; feeds += (feeds.Length > 0 ? ", " : "") + O.Clock.Face; walks += (walks.Length > 0 ? ", " : "") + $"{tripD:0} m"; sumD += 2f * tripD; if (T.Camera) T.Camera.Pitch = 12f;
                                Say($"  {O.Clock.Face}  back with lath {fed} after {Time.time - tripT0:0.0} s on his own feet ({(Time.time - tripT0) / hourS * 60f:0} game minutes): warmth {tripW0:0} -> {cb.Warmth:0} (it felt as low as {tripMinFelt:0.0} C out there), health {cb.Health:0}; the fire was at {kw:0.0} kW; {(dn ? "" : "NOT set down; ")}the game says {(said ? "on the fire" : "set down (NOT on a fire)")}; he stands {Flat(pt.position - bodyAt).magnitude:0.00} m from his place{(Mathf.Abs(pt.position.y - bodyAt.y) > 0.4f ? $", but {pt.position.y - bodyAt.y:+0.0;-0.0} m in HEIGHT off it (not in the hull)" : "")}"); upMax = Mathf.Max(upMax, Mathf.Abs(pt.position.y - bodyAt.y));
                                carried = null;
                            }
                        }
                    }
                    else if (Time.time >= tripEnd)
                    {
                        onTrip = false; holdUntilH = hn + hold10; standAt = bodyAt; O.Move.Place(bodyAt, yaw); Lath(false); fed++; feeds += (feeds.Length > 0 ? ", " : "") + O.Clock.Face; walks += (walks.Length > 0 ? ", " : "") + $"{tripD:0} m"; sumD += 2f * tripD;
                        Say($"  {O.Clock.Face}  back with lath {fed}: warmth {tripW0:0} -> {cb.Warmth:0} on the trip (it felt as low as {tripMinFelt:0.0} C out there), health {cb.Health:0}; the fire was at {kw:0.0} kW when he laid it on");
                    }
                }
                else if (mode10 != "sticks" && mode10 != "alone" && Time.time - tBegin > 6f && kw < feedKw10 && hn >= holdUntilH)
                {
                    trig++;
                    bool miss = (mode10 == "miss1" && trig == missAt10) || (mode10 == "miss2" && (trig == missAt10 || trig == missAt10 + 1));
                    if (miss) { missed++; holdUntilH = hn + gapH10; Say($"  {O.Clock.Face}  the fire is at {kw:0.0} kW: feed {trig} is MISSED (he stays; warmth {cb.Warmth:0})"); }
                    else
                    {
                        int best = -1; float bd = 1e9f; for (int i = 0; i < piles.Count; i++) { if (piles[i].left <= 0) continue; float d = Flat(piles[i].at - bodyAt).magnitude; if (d < bd) { bd = d; best = i; } }
                        if (best < 0) { if (!emptySaid) { emptySaid = true; Say($"  {O.Clock.Face}  no lath is left on the site"); } holdUntilH = hn + 0.5f; }
                        else
                        {
                            var pl = piles[best]; pl.left--; piles[best] = pl; var at = pl.at + (bodyAt - pl.at).normalized * 2f; at.y = T.Gen.Height(at.x, at.z);
                            float v = Mathf.Max(0.5f, wk.Settings.walkSpeed * wk.SpeedFactor), tripS = 2f * bd / v + 3f; tripD = bd; tripW0 = cb.Warmth; tripMinFelt = 99f; onTrip = true; tripEnd = Time.time + tripS; holdUntilH = hn + 0.3f; if (walk10) { carried = taken < realPile.Count ? realPile[taken++] : null; leg = 0; wp = 0; viaStuck = 0; crumbs.Clear(); crumbK = -1; crumbStuck = 0; wayK = 0; burnTrip = 0f; tripT0 = progT = Time.time; progAt = lastPos = pt.position; /* ONE-WORLD-1: the way to THIS lath, from where he stands */ if (carried != null) { var w2 = r.WayOnFoot(pt.position, carried.Mid); if (w2 != null) way = w2; } } else { standAt = at; O.Move.Place(at, yaw); }
                            Say($"  {O.Clock.Face}  the fire is at {kw:0.0} kW: he goes for lath {fed + 1} to the pile at F{pl.f}, {bd:0.0} m off ({2f * bd:0} m there and back at {v:0.0} m/s + 3 s for the hands = {tripS:0} s, {tripS / hourS * 60f:0} game minutes); warmth {cb.Warmth:0} as he leaves");
                        }
                    }
                }
                if (!kept)
                {
                    if (cb.Warmth < minW) { minW = cb.Warmth; minWAt = O.Clock.Face; } minHealth = Mathf.Min(minHealth, cb.Health);
                    if (cb.Warmth < cs.shiverAt) { shiverS += Time.deltaTime; if (shiverAt == null) shiverAt = O.Clock.Face; } if (cb.Warmth < cs.freezeAt) { freezeS += Time.deltaTime; if (freezeAt == null) freezeAt = O.Clock.Face; } if (cb.Warmth <= 0.01f) { zeroS += Time.deltaTime; if (zeroAt == null) zeroAt = O.Clock.Face; }
                    if (cb.Health <= 3f || cb.Dying || N.Restarts != restarts0) { deadAt = O.Clock.Face; kept = true; Say($"  !! {deadAt}: he is dead of {(nh && nh.BurnPerS > 0f ? "the FIRE (his feet in the flame)" : "cold")} here (health {cb.Health:0}); the probe keeps the body alive from here, so the warmth lines below are not real"); }
                }
                if (kept) { cb.Warmth = Mathf.Max(cb.Warmth, 60f); cb.Health = Mathf.Max(cb.Health, 60f); }
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwShort") >= 0 && hn > 0.6f) break; // a trace run: the first lines only
                if (Mathf.Floor(hn * 2f) != lastHalf)
                {
                    lastHalf = Mathf.Floor(hn * 2f); var rd = sn.Now;
                    Say($"  {O.Clock.Face}  {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {rd.AirC:0.0} C | him ({(onTrip ? "OUT at the pile" : "at the fire")}): shelter {rd.Shelter:0.00}, wind {rd.WindMs:0.0} m/s, fire heat {cb.HeatNow:+0.0;-0.0} [{FireWhere()}], feels {cb.FeltNow:0.0} C, warmth {cb.RateNow:+0.00;-0.00}/s -> warmth {cb.Warmth:0}, health {cb.Health:0}{(kept ? " (kept alive)" : "")} | fire {kw:0.0} kW, {flames} seg in flame, {embers} ember, {kg:0.00} kg of wood on it, snow on it {SnowOn(mine):0.00} kg, fed {fed}{(Cw34 ? Gaze34() : "")}");
                }
                yield return null;
            }
            int left = 0; foreach (var pl in piles) left += pl.left; float kgEnd = 0f; foreach (var p in mine) kgEnd += p.Kg;
            Say($"  RESULT {mode10}{tag10}: laths fetched {fed}{(fed > 0 ? " at " + feeds : "")}; walks one way {(walks.Length > 0 ? walks : "-")}; walked in all {sumD:0} m; feeds missed {missed}");
            Say($"  RESULT warmth: lowest {minW:0} at {minWAt}; lowest health {minHealth:0}; shivering (under {cs.shiverAt}) first {shiverAt ?? "never"}, {shiverS / hourS * 60f:0} game minutes in all; freezing (under {cs.freezeAt}) first {freezeAt ?? "never"}, {freezeS / hourS * 60f:0} game minutes; warmth 0 first {zeroAt ?? "never"}, {zeroS / hourS * 60f:0} game minutes; dead at {deadAt ?? "never"}");
            if (walk10) { if (stuckAt.Length > 0) Say("  where he stuck:" + stuckAt); Say($"  RESULT real trips: he walked {walkedM:0} m on his own feet; stuck {stuck} times; the probe helped (put him at his place) {helped} times; fed pieces at rest: {(rests.Length > 0 ? rests : "-")}; on the fire {onFireSaid} of {fed}; caught by morning {fedList.FindAll(q => System.Array.Exists(q.S, g => g.S != SegState.Cold)).Count} of {fedList.Count}; laid by the crash's own rule {r.FeedsLaid} (last gap {r.FeedGapM * 100f:0.0} cm), wood held in place {r.HearthHolds} times; the farthest he drifted from his place while at the fire {maxDrift:0.00} m; the most his feet were off its height when he came back {upMax:0.0} m"); In5.End(); }
            Say($"  RESULT wood at the morning ({O.Clock.Face}): {left} laths left on the site of {piles.Count * pile10}; {kgEnd:0.00} kg unburnt on the fire; the probe put him back in place {moved} times; fed pieces put back on the fire {putBack} times; feet in the flame {burnS:0.0} s{(burnWhen.Length > 0 ? " at " + burnWhen : "")}");
            if (Cw34) { if (walk10) In5.End(); Done(End34(deadAt, helped, moved, fed, missed, minW, minHealth, stuck, 0)); yield break; }
            Done(0);
        }
        static float SnowOn(List<WoodPiece> l) { float k = 0f; foreach (var p in l) k += p.SnowKg; return k; }
        // the first minutes of the walk down from the wreck: frame times and what spikes (W + Shift held on a virtual keyboard)
        static IEnumerator Run6Walk()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || !T.Ready || (!off && (r == null || !r.Built))) { Say("the scene did not come up"); Done(2); yield break; }
            var names = new[] { "GE.Chunks.Bake", "GE.Chunks.Flush", "GE.Chunks.Recheck", "GE.Chunks.Ring", "GE.FarLand.Late", "GE.MoveRig.Late", "GE.Prints.Heights", "GE.Prints.Late", "GE.Prints.Upload", "GE.Prints.Verts", "GE.Skirts.Late", "GE.SnowRig.Late", "GC.Collect", "Shadows.RenderShadowMap", "Physics.Simulate", "Gfx.WaitForPresentOnGfxThread" };
            var recs = new List<Unity.Profiling.ProfilerRecorder>(); foreach (var n in names) recs.Add(Unity.Profiling.ProfilerRecorder.StartNew(new Unity.Profiling.ProfilerCategory(n.StartsWith("GE.") ? "Scripts" : n.StartsWith("GC") ? "Memory" : n.StartsWith("Physics") ? "Physics" : "Render"), n, 1));
            var gcAlloc = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame", 1);
            var mainT = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, "Main Thread", 1);
            var sp = T.Player.transform.position; float y0 = sp.y;
            // downhill: the steepest way down within 150 m of the spawn
            Vector3 dirDown = Vector3.forward; float lowest = 1e9f; for (int a = 0; a < 360; a += 10) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; float hh = T.Gen.Height(sp.x + d.x * 150f, sp.z + d.z * 150f); if (hh < lowest) { lowest = hh; dirDown = d; } }
            float yaw = Mathf.Atan2(dirDown.x, dirDown.z) * Mathf.Rad2Deg; O.Move.Place(sp, yaw); if (T.Camera) T.Camera.Yaw = yaw; yield return Seconds(1f);
            Say($"=== WORLD-CW-6 walk, seed {T.Seed}, the switch {(off ? "OFF" : "ON")} ===  walking downhill (yaw {yaw:0}) for 160 s; lights in the scene: {Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length}");
            bool hideCrash = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHideCrash") >= 0, hideWatcher = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwHideWatcher") >= 0, walk = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwWalk") >= 0;
            if (r && (hideCrash || hideWatcher)) r.Hide(hideWatcher, hideCrash);
            int shadowLights = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && l.shadows != LightShadows.None) shadowLights++;
            Say($"  state: crash site {(off || hideCrash ? "AWAY" : "there")}, Watcher {(off || hideWatcher ? "AWAY" : "there")}; he {(walk ? "runs downhill" : "stands where he woke")}; lights now {Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length}, of them casting shadows {shadowLights}");
            var cbW = Object.FindAnyObjectByType<ColdBody>();
            In5.Begin(); if (walk) { In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); }
            float t0 = Time.realtimeSinceStartup, tWin = t0; var ms = new List<float>(); int win = 0; int gc0 = System.GC.CollectionCount(0); var top = new double[names.Length]; var sumN = new double[names.Length]; long alloc = 0; var last = T.Player.transform.position; float walked = 0f; float stuckT = Time.realtimeSinceStartup; var stuckP = last;
            var spikes = new List<string>();
            // WORLD-CW-7: every time marker the profiler knows, to name what a very long frame was spent in
            bool trace = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwTrace") >= 0; var all = new List<(string name, Unity.Profiling.ProfilerRecorder rec)>(); int lastFrame = Time.frameCount, traceLeft = 0; float lastUn = Time.unscaledTime;
            if (trace)
            {
                var hs = new List<Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle>(); Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetAvailable(hs);
                foreach (var h in hs) { var d = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(h); if (d.UnitType != Unity.Profiling.ProfilerMarkerDataUnit.TimeNanoseconds) continue; var rc = new Unity.Profiling.ProfilerRecorder(h, 1, Unity.Profiling.ProfilerRecorderOptions.Default | Unity.Profiling.ProfilerRecorderOptions.CollectOnlyOnCurrentThread); rc.Start(); all.Add((d.Name, rc)); }
                Say($"  trace: {all.Count} time markers watched on the main thread");
            }
            while (Time.realtimeSinceStartup - t0 < (trace ? 330f : 160f))
            {
                In5.Tick(); float r0 = Time.realtimeSinceStartup; yield return null; float dtm = (Time.realtimeSinceStartup - r0) * 1000f; ms.Add(dtm); alloc += gcAlloc.LastValue; if (cbW) { cbW.Warmth = Mathf.Max(cbW.Warmth, 60f); cbW.Health = Mathf.Max(cbW.Health, 60f); }
                for (int i = 0; i < names.Length; i++) { double v = recs[i].Valid ? recs[i].LastValue * 1e-6 : 0; sumN[i] += v; if (v > top[i]) top[i] = v; }
                var p = T.Player.transform.position; walked += Flat(p - last).magnitude; last = p;
                if (trace)
                {
                    if (dtm > 5000f) { traceLeft = 2; Say($"  LONG FRAME {dtm:0} ms, wall clock {System.DateTime.Now:HH:mm:ss}, {Time.realtimeSinceStartup - t0:0} s in: game frames since the last probe step {Time.frameCount - lastFrame}, game unscaled time moved {Time.unscaledTime - lastUn:0.0} s, Time.deltaTime {Time.deltaTime * 1000f:0} ms, unscaledDeltaTime {Time.unscaledDeltaTime * 1000f:0} ms, editor focused {UnityEditorInternal.InternalEditorUtility.isApplicationActive}"); }
                    if (traceLeft > 0)
                    {
                        traceLeft--; var tops = new List<(string, double)>(); foreach (var (nm, rc) in all) if (rc.Valid && rc.LastValue > 20000000L) tops.Add((nm, rc.LastValue * 1e-6)); tops.Sort((a, b) => b.Item2.CompareTo(a.Item2));
                        string w2 = ""; for (int i = 0; i < Mathf.Min(40, tops.Count); i++) w2 += $" [{tops[i].Item1} {tops[i].Item2:0}]"; Say($"    markers over 20 ms in the frame just ended ({(traceLeft == 1 ? "the long one or the one before" : "the next")}):{(w2 == "" ? " none" : w2)}");
                    }
                    lastFrame = Time.frameCount; lastUn = Time.unscaledTime;
                }
                if (walk && T.Camera && Time.realtimeSinceStartup - stuckT > 2f) { T.Camera.Yaw = Flat(p - stuckP).magnitude < 1f ? T.Camera.Yaw + 50f : Mathf.MoveTowardsAngle(T.Camera.Yaw, yaw, 25f); stuckT = Time.realtimeSinceStartup; stuckP = p; }
                if (dtm > 50f && spikes.Count < 40)
                {
                    string w = ""; for (int i = 0; i < names.Length; i++) { double v = recs[i].Valid ? recs[i].LastValue * 1e-6 : 0; if (v > 4.0) w += $" {names[i]} {v:0}"; }
                    spikes.Add($"    spike {dtm:0} ms at {Time.realtimeSinceStartup - t0:0} s, {Flat(p - sp).magnitude:0} m out:{(w == "" ? " (none of the watched markers over 4 ms)" : w)}; allocated {gcAlloc.LastValue / 1024} KB");
                }
                if (Time.realtimeSinceStartup - tWin >= 20f)
                {
                    ms.Sort(); float mean = 0f; int over33 = 0, over50 = 0; foreach (var m in ms) { mean += m; if (m > 33.3f) over33++; if (m > 50f) over50++; } mean /= ms.Count;
                    string tops = ""; for (int i = 0; i < names.Length; i++) if (top[i] > 2.0 || sumN[i] / ms.Count > 0.5) tops += $" {names[i]} mean {sumN[i] / ms.Count:0.0}/worst {top[i]:0}";
                    Say($"  {win * 20,3}-{win * 20 + 20,3} s: {Flat(p - sp).magnitude:0} m out, {p.y - y0:+0;-0} m; mean {mean:0.0} ms, 95% {ms[(int)(ms.Count * 0.95f)]:0.0}, worst {ms[ms.Count - 1]:0} ms; frames over 33 ms {over33}, over 50 ms {over50} of {ms.Count}; GC runs {System.GC.CollectionCount(0) - gc0}, allocated {alloc / 1024 / Mathf.Max(1, ms.Count)} KB a frame; ms:{tops}");
                    win++; tWin = Time.realtimeSinceStartup; ms.Clear(); gc0 = System.GC.CollectionCount(0); alloc = 0; for (int i = 0; i < names.Length; i++) { top[i] = 0; sumN[i] = 0; }
                }
            }
            foreach (var l in spikes) Say(l);
            Say($"  walked {walked:0} m");
            In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false); In5.End(); foreach (var x in recs) x.Dispose(); gcAlloc.Dispose(); mainT.Dispose();
            Done(0);
        }
        static IEnumerator Run3()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            yield return Seconds(3f); fog0 = T.FogMode;
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f);
            var g = T.Gen; var sp = r.SpawnAt; float H = set.heightM; float dist0 = Flat(r.SeatAt - sp).magnitude; var back = Flat(sp - r.SeatAt).normalized;
            Say($"=== WORLD-CW-3, seed {T.Seed} ===");
            Say($"Watcher {H:0} m, seat {dist0:0} m from the spawn; eye {r.EyeAt.y - sp.y:0} m above the spawn. Day clear = the game's own Clear weather (no clear spell exists, by order). Each still is drawn 4 times in one frame: whole, then without the beam, without the source glow, without the body; 'SEEN' = that part changes at least 12 pixels, one of them by 6/255 or more.");
            Say($"the beam: one ribbon of {48} triangles + one landing glow quad, additive, drawn after the fog veil with no fog of its own; it casts no light and no shadow, so it cannot light the body or rim it. A fully fogged body is not drawn and writes no depth, so it cuts no hole in the beam or the glow either.");
            var stops = new List<(string, float)> { ("crash", -1f), ("2000m", 2000f), ("820m", 820f), ("300m", 300f) };
            double march = 0; int marchN = 0;
            foreach (var (label, fromSeat) in stops)
            {
                Vector3 feet = sp;
                if (fromSeat > 0f)
                {
                    if (fromSeat > dist0 + 400f) { Say($"{label}: skipped, the spawn itself is {dist0:0} m from the seat"); continue; }
                    var at = r.SeatAt + back * fromSeat; at.y = g.Height(at.x, at.z); float yaw = Mathf.Atan2(-back.x, -back.z) * Mathf.Rad2Deg;
                    O.Move.Place(at, yaw); if (T.Camera) T.Camera.Yaw = yaw; yield return Seconds(12f); feet = T.Player.transform.position;
                    if (Flat(feet - at).magnitude > 60f) { Say($"{label}: NOT REACHED: the player was put at the point {fromSeat:0} m from the seat (ground {at.y - sp.y:+0;-0} m, slope {g.SlopeDeg(at.x, at.z, 4f):0} deg) and {12} s later stood {Flat(feet - at).magnitude:0} m from it; no stills here"); continue; }
                }
                else { O.Move.Place(sp, Mathf.Atan2(-back.x, -back.z) * Mathf.Rad2Deg); yield return Seconds(6f); feet = T.Player.transform.position; }
                var e2 = feet + Vector3.up * 1.7f; float dSeat = Flat(r.SeatAt - feet).magnitude, dEye = Vector3.Distance(e2, r.EyeAt); bool see = r.Sight(e2, r.EyeAt, out float bl);
                Say($"{label}: stood {dSeat:0} m from the seat, {Flat(feet - sp).magnitude:0} m from the spawn, ground {feet.y - sp.y:+0;-0} m against the spawn; {dEye:0} m to the eye, looked up at {Mathf.Asin(Mathf.Clamp((r.EyeAt.y - e2.y) / dEye, -1f, 1f)) * Mathf.Rad2Deg:0} deg; line to the eye over the ground {(see ? "clear" : $"BLOCKED by land at {bl:0} m")}");
                foreach (var kind in new[] { "clear", "fog", "night", "blizzard" })
                {
                    yield return Cond3(kind); march += r.BeamMarchMs; marchN++;
                    Say($" {label}, {kind}: weather {O.Snow.Weather?.Kind} (wind {O.Snow.Weather.WindMs:0} m/s, {O.Snow.Weather.Flakes:0} flakes/s, its own sight {O.Snow.Weather.Fog.x:0}-{O.Snow.Weather.Fog.y:0} m); the fog as drawn: 90% at {r.FogReach(0.9f):0} m, 99% at {r.FogReach(0.99f):0} m, total at {r.FogReach(0.999f):0} m ({RenderSettings.fogMode} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m)");
                    var camAt = EyeCam(r, feet); float dLand = Vector3.Distance(camAt, r.BeamLandAt);
                    string wx = kind == "clear" ? "day clear" : kind == "fog" ? "day fog" : kind == "night" ? "night" : "blizzard";
                    string land = r.BeamLands ? $"lands {dLand:0} m from the camera, beam {r.BeamLen:0} m long" : "meets no ground";
                    Measured(r, $"cw3_{label}_{kind}_eye", camAt, Vector3.Lerp(r.EyeAt, r.BeamLandAt, 0.1f), $"{label}, {wx}, aimed at the beam just off the eye; fog at the eye {r.FogShare(dEye):P0}; {land}");
                    if (r.BeamLands) Measured(r, $"cw3_{label}_{kind}_land", camAt, r.BeamLandAt, $"{label}, {wx}, aimed at where the beam meets the ground; fog at the landing {r.FogShare(dLand):P0}; {land}");
                }
            }
            Say($"cost on the CPU: finding where the beam lands takes {march / Mathf.Max(1, marchN):0.000} ms a frame (mean of {marchN} readings)");
            yield return Cond3("fog");
            { var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam(); O.Move.Place(sp, 0f); yield return Seconds(3f);
              void Aim() { c2.transform.position = EyeCam(r, sp); c2.transform.LookAt(Vector3.Lerp(r.EyeAt, r.BeamLandAt, 0.25f)); }
              Aim(); float all = DrawMs(60); CrashWatchRig.HideBeam = true; Aim(); float noBeam = DrawMs(60); CrashWatchRig.HideBeam = false; Aim(); float all2 = DrawMs(60);
              Say($"ms day fog, a drawn frame 1280x720 from the spawn: all on {all:0.00} / {all2:0.00} ms, beam + landing glow away {noBeam:0.00} ms -> they cost {(all + all2) * 0.5f - noBeam:+0.00;-0.00} ms");
              if (fc) fc.enabled = true; }
            Done(0);
        }
        static IEnumerator Run()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done) && Time.time - t < 180f) yield return null;
            if (T == null || !T.Ready || N == null || !N.Done) { Say("the scene did not come up"); Done(2); yield break; }
            yield return Seconds(3f);
            fog0 = T.FogMode; var cam = Cam();
            if (off)
            {
                int roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().rootCount;
                Say($"OFF run, seed {T.Seed}: CrashWatchRig in the scene: {(Object.FindAnyObjectByType<CrashWatchRig>() ? "YES (WRONG)" : "none")}; objects named CW/Crash/Watcher: {CountMine()}; clock {O.Clock.Face}; far clip {cam.farClipPlane:0} m; fog mode {T.FogMode}; wood pieces {W.W.Pieces.Count}; scene roots {roots}; player {T.Player.transform.position:0.00}");
                Done(Object.FindAnyObjectByType<CrashWatchRig>() ? 1 : 0); yield break;
            }
            var r = CrashWatchRig.I; t = Time.time;
            while ((r == null || !r.Built || !r.CrashLaid) && Time.time - t < 240f) { r = CrashWatchRig.I; yield return null; }
            if (r == null || !r.Built) { Say("the Watcher did not build"); Done(2); yield break; }
            yield return Seconds(2f);
            var g = T.Gen; var sp = r.SpawnAt; float H = set.heightM; var eye = sp + Vector3.up * 1.7f;
            Say($"=== WORLD-CW-2, seed {T.Seed} ===");
            Say($"the clock as the start was laid: {r.StartFace} (wanted {set.startHour:0}:00); read {Time.time - t:0} s of play later: {O.Clock.Face} (the night runs 12 clock hours in {O.DaySettings.clock.nightMin:0} min, so 5 s of play = 6 clock minutes: CW-1's '20:06' was the late reading, not a late start)");
            Say($"mountain: highest ground within {set.searchRadiusM:0} m is {r.PeakAbove:0} m above the spawn, {r.PeakDist:0} m away");
            float dist0 = Flat(r.SeatAt - sp).magnitude;
            bool seeEye = r.Sight(eye, r.EyeAt, out float be);
            Say($"Watcher {H:0} m: seat {dist0:0} m from the spawn, {r.SeatDropGot:0} m below the peak; head top {r.HeadTopY - sp.y:0} m above the spawn, {r.HeadTopY - r.PeakAt.y:+0;-0} m against the peak; stands {Mathf.Atan2(H, dist0) * Mathf.Rad2Deg:0.0} deg tall from the spawn; eye {Vector3.Distance(eye, r.EyeAt):0} m from the spawn's eye, line over the generator's ground {(seeEye ? "clear" : $"BLOCKED at {be:0} m")}");

            // 3. the day fog as the one world really draws it
            string Fog() => $"half gone at {r.FogReach(0.5f):0} m, 90% at {r.FogReach(0.9f):0} m, 99% at {r.FogReach(0.99f):0} m, total at {r.FogReach(0.999f):0} m; share at 250 m {r.FogShare(250f):P0}, 500 m {r.FogShare(500f):P0}, 1000 m {r.FogShare(1000f):P0}, the Watcher's seat ({dist0:0} m) {r.FogShare(dist0):P0}; Unity fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, density {RenderSettings.fogDensity:0.000}";
            var df = Object.FindAnyObjectByType<GE.Survival.Camp.DayFog>(); var ts = T.Settings;
            yield return Cond("fog");
            Say($"DAY FOG (normal day, calm, 13:00): {Fog()}");
            if (df) Say($"  its parts: day fog {(df.On ? "on" : "OFF")}; near fade clear/half/ninety/knee {df.Points.x:0}/{df.Points.y:0}/{df.Points.z:0}/{df.Points.w:0} m (x the start site's sight {ts.siteSightMul:0.0}); tail ends {df.TailEndM:0} m, its level {df.Cap:P0}; the distance haze {ts.siteHazeM.x:0}-{ts.siteHazeM.y:0} m is CUT at far land {ts.farRadius:0} m x {ts.farFogShut:0.00} = {ts.farRadius * ts.farFogShut:0} m: that cut is what makes the day total");
            Shot("spawn_day_fog", EyeCam(r, sp), r.MidAt, $"from the spawn, normal day fog 13:00, Watcher {H:0} m; fog at the seat {r.FogShare(dist0):P0}");
            Shot("spawn_day_fog_wide", EyeCam(r, sp), Vector3.Lerp(r.EyeAt, sp, 0.5f), "from the spawn, normal day fog, aimed half way down the gaze (the beam's length in frame)");
            // the sweep: the same view a quarter and a half swing later
            yield return Seconds(set.beamSweepS * 0.25f); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f));
            Shot("spawn_day_fog_sweep2", EyeCam(r, sp), r.MidAt, "from the spawn, normal day fog, a quarter swing later (the beam has moved)");
            O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Seconds(6f); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); yield return Seconds(1f);
            Say($"CLEAR SPELL (the game's own Clear weather, same fog mode): {Fog()}");
            Shot("spawn_clear_spell_game", EyeCam(r, sp), r.MidAt, $"from the spawn, the game's own Clear weather 13:00; fog at the seat {r.FogShare(dist0):P0}");
            if (df) { GE.Survival.Camp.DayFog.ForceLift = 1f; yield return Seconds(2f); Say($"FOG LIFT (the day fog's own once-a-day lift, forced full): {Fog()}"); Shot("spawn_fog_lift", EyeCam(r, sp), r.MidAt, $"from the spawn, the day fog's own lift at full; fog at the seat {r.FogShare(dist0):P0}"); GE.Survival.Camp.DayFog.ForceLift = -1f; }
            yield return Cond("clear");
            Say($"FORCED CLEAR (probe only: fog mode 2 and the land's fog pushed out; the game has no weather that does this): {Fog()}");
            Shot("spawn_clear_forced", EyeCam(r, sp), r.MidAt, $"from the spawn, a forced clear day (probe only), Watcher {H:0} m");
            yield return Cond("night");
            Say($"NIGHT 20:00: {Fog()}");
            Shot("spawn_night", EyeCam(r, sp), r.MidAt, $"from the spawn, night 20:00, Watcher {H:0} m (body by the fog's own rule)");
            Shot("spawn_night_wide", EyeCam(r, sp), Vector3.Lerp(r.EyeAt, sp, 0.5f), "from the spawn, night, aimed half way down the gaze");
            if (r.FirePoints.Count > 0) Shot("crash_2000_from_spawn", sp + Vector3.up * 1.8f - Flat(r.FirePoints[0] - sp).normalized * 2.5f, r.FirePoints[0] + Vector3.up, "the crash site at 20:00 from the spawn");

            // the beam's cost
            foreach (var kind in new[] { "fog", "night" })
            {
                yield return Cond(kind); var fc = T.Camera; if (fc) fc.enabled = false; var c2 = Cam();
                void Aim() { c2.transform.position = EyeCam(r, sp); c2.transform.LookAt(r.MidAt); }
                Aim(); float all = DrawMs(60); CrashWatchRig.HideBeam = true; yield return Seconds(0.5f); Aim(); float noBeam = DrawMs(60); CrashWatchRig.HideBeam = false; yield return Seconds(0.5f); Aim(); float all2 = DrawMs(60);
                r.Hide(true, false); yield return Seconds(1f); Aim(); float noW = DrawMs(60); r.Hide(false, false); yield return Seconds(0.5f);
                Say($"ms {kind}: a drawn frame 1280x720 from the spawn toward the Watcher: all on {all:0.00} / {all2:0.00} ms (twice), beam away {noBeam:0.00} ms -> the beam costs {(all + all2) * 0.5f - noBeam:+0.00;-0.00} ms; Watcher + far land + far clip away {noW:0.00} ms -> all of it costs {(all + all2) * 0.5f - noW:+0.00;-0.00} ms. The beam is one ribbon of 48 triangles, additive, no light.");
                if (fc) fc.enabled = true;
            }

            // walking toward it: 500, 1000, 1500 m closer along the straight line to the seat
            float headM = 52f * H / 304f;
            foreach (float closer in new[] { 500f, 1000f, 1500f })
            {
                if (closer > dist0 - 200f) { Say($"approach {closer:0} m closer: skipped, the seat is only {dist0:0} m away"); continue; }
                var dir = Flat(r.SeatAt - sp).normalized; var at = sp + dir * closer; at.y = g.Height(at.x, at.z);
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; O.Move.Place(at, yaw); if (T.Camera) T.Camera.Yaw = yaw;
                yield return Seconds(12f); var feet = T.Player.transform.position; var e2 = feet + Vector3.up * 1.7f;
                float dEye = Vector3.Distance(e2, r.EyeAt), dSeat = Flat(r.SeatAt - feet).magnitude; bool see = r.Sight(e2, r.EyeAt, out float bl);
                yield return Cond("fog");
                Say($"approach {closer:0} m closer: ground {feet.y - sp.y:+0;-0} m against the spawn; {dSeat:0} m from the seat, {dEye:0} m from the eye; it stands {Mathf.Atan2(H, dSeat) * Mathf.Rad2Deg:0} deg tall, the head {2f * Mathf.Atan2(headM * 0.5f, dEye) * Mathf.Rad2Deg:0.0} deg across, the eye looked up at {Mathf.Asin(Mathf.Clamp((r.EyeAt.y - e2.y) / dEye, -1f, 1f)) * Mathf.Rad2Deg:0} deg; line to the eye {(see ? "clear" : $"BLOCKED at {bl:0} m")}; normal day fog at the head {r.FogShare(dEye):P0}, at its feet {r.FogShare(dSeat):P0}");
                Shot($"closer{closer:0}_day_fog", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, normal day fog, aimed at the head; fog at the head {r.FogShare(dEye):P0}");
                Shot($"closer{closer:0}_day_fog_body", EyeCam(r, feet), r.MidAt, $"{closer:0} m closer, normal day fog, aimed at the middle of the body");
                yield return Cond("clear");
                Shot($"closer{closer:0}_clear_forced", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, forced clear day (probe only), aimed at the head: what the face would be without fog");
                yield return Cond("night");
                Shot($"closer{closer:0}_night", EyeCam(r, feet), r.EyeAt, $"{closer:0} m closer, night 20:00, aimed at the head");
            }
            // where the face first reads in normal day fog, by the fog's own numbers: the head's fog share along the walk
            { yield return Cond("fog"); string line = ""; var dir = Flat(r.SeatAt - sp).normalized;
              for (float c = 0f; c < dist0 - 100f; c += 250f) { var p = sp + dir * c; p.y = g.Height(p.x, p.z) + 1.7f; float d = Vector3.Distance(p, r.EyeAt); line += $"{c:0} m: {1f - r.FogShare(d):P0} left ({d:0} m to the eye, ground {p.y - 1.7f - sp.y:+0;-0}); "; }
              Say("the head through normal day fog along the straight walk (share of it left): " + line); }
            Done(0);
        }
        static int CountMine() { int n = 0; foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None)) if (go.name.StartsWith("CW ") || go.name.StartsWith("Crash site") || go.name.StartsWith("Watcher") || go.name.StartsWith("CrashWatch")) n++; return n; }
    }
}
