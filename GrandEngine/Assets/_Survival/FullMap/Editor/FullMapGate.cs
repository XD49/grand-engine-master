using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Hud;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.FullMap.EditorTools
{
    // The full map in the crash world, by real keys, windowed. For bugs only: opens, closes, holds and lets go, no exception. The stills and the clip come from the same run.
    //   -executeMethod GE.Survival.FullMap.EditorTools.FullMapGate.Gate      (pictures go to the folder in GE_MAP_OUT)
    public static class FullMapGate
    {
        const string Dir = "Assets/_Survival/FullMap/", AssetPath = Dir + "Resources/FullMapSettings.asset", Plate = "Assets/_Survival/Loop/Grid/MatTrial/Plate_Frosted_";

        /// <summary>The settings file and the ring's import. The switch stays as it is on disk (off when made)</summary>
        public static void Make()
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(Dir + "Art/map_ring.png");
            imp.mipmapEnabled = true;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            var s = AssetDatabase.LoadAssetAtPath<FullMapSettings>(AssetPath);
            if (!s)
            {
                s = ScriptableObject.CreateInstance<FullMapSettings>();
                AssetDatabase.CreateAsset(s, AssetPath);
            }
            s.ring = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "Art/map_ring.png");
            s.plate = AssetDatabase.LoadAssetAtPath<Texture2D>(Plate + "colour.png");
            s.plateNormal = AssetDatabase.LoadAssetAtPath<Texture2D>(Plate + "normal.png");
            s.glassShader = AssetDatabase.LoadAssetAtPath<Shader>(Dir + "MapGlass.shader");
            s.plateShader = AssetDatabase.LoadAssetAtPath<Shader>(Dir + "MapPlate.shader");
            EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            Debug.Log($"MAPGATE made: ring {s.ring}, plate {s.plate}, normal {s.plateNormal}, shaders {s.glassShader} {s.plateShader}, on {s.on}");
        }

        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> fails = new List<string>(), errors = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static double t0;
        static string to;

        static void Log(string s)
        {
            log.AppendLine(s);
            Debug.Log("MAPGATE " + s);
        }
        static void Say(bool ok, string s)
        {
            Log((ok ? "   ok   " : "   FAIL ") + s);
            if (!ok) fails.Add(s);
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Log && type != LogType.Warning) errors.Add(msg + " @ " + stack.Split('\n')[0]);
        }

        // the director's first look: the game's own first night (he wakes at 20:00, the start before the day start was switched in), minute one, real keys, nothing set by hand
        static bool first;
        public static void First()
        {
            first = true;
            Gate();
        }
        public static void Gate()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            CrashWatchRig.DayStartHour = first ? 0f : 12f;
            FullMapRig.ForceOn = true;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            to = Environment.GetEnvironmentVariable("GE_MAP_OUT");
            if (string.IsNullOrEmpty(to)) to = Path.GetFullPath(Application.dataPath + "/../Temp/fullmap/");
            Directory.CreateDirectory(to);
            jobs.Push(Run());
            t0 = EditorApplication.timeSinceStartup;
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Full map 1920x1080");
        }
        static void Tick()
        {
            int code = -1;
            try
            {
                GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 3000) throw new Exception("timeout");
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                if (jobs.Count == 0) code = 0;
            }
            catch (Exception e)
            {
                fails.Add("exception " + e);
                code = 1;
            }
            if (code < 0) return;
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            foreach (var e in errors.Distinct()) fails.Add("logged: " + e);
            Log(fails.Count == 0 ? "GATE PASSED" : $"GATE FAILED ({fails.Count})");
            foreach (var f in fails) Log("   FAIL " + f);
            File.WriteAllText(Path.Combine(to, "gate.txt"), log.ToString());
            EditorApplication.Exit(fails.Count == 0 ? 0 : 1);
        }

        static IEnumerator Frames(int n)
        {
            int f = Time.frameCount + n;
            while (Time.frameCount < f) yield return null;
        }
        static IEnumerator Wait(float s)
        {
            float until = Time.time + s;
            while (Time.time < until) yield return null;
        }
        static IEnumerator Until(Func<bool> ok, float s)
        {
            double end = EditorApplication.timeSinceStartup + s;
            while (!ok() && EditorApplication.timeSinceStartup < end) yield return null;
        }
        static Texture2D shot;
        static IEnumerator Shot()
        {
            shot = null;
            var by = new GameObject("map shot").AddComponent<HudShot>();
            by.Done = t => shot = t;
            while (!shot) yield return null;
            Object.Destroy(by.gameObject);
        }
        static IEnumerator Still(string name)
        {
            var note = Note(name);
            yield return null;
            yield return Shot();
            if (note) Object.Destroy(note);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            Log($"   still {name}: clock {O.Clock.Light:0.00} light, weather {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s, felt {O.Snow.ShownFeltC:0.0}, warmth {Cold.Warmth:0}, life {Cold.Health:0}, machines drawn {V.Blips.Count}, warm dots {V.WarmDots}, ground dots {V.GroundDots}, radar {M.Radar}, sleepers found {M.Memory.Found.Count}, fires known {M.Memory.Fires.Count}, gaze {(GazeRig.I ? GazeRig.I.State.ToString() : "none")}, the map's asking: mean {V.MeanReadMs:0.0} ms a frame, worst {V.WorstReadMs:0.0} ms, height step {V.Step:0} m, labels over something: {V.LabelsOver}");
            var pat = CrashWatchPatrol.I;
            foreach (var b in V.Blips)
                if (!b.Big && !placed.Contains(b.K)) Log($"      not placed by the test: machine {b.K}, made {FullMapMemory.Flat(SwarmRig.I.Born[b.K] - pat.LastSpawnAt):0.0} m from where the crash's own patrol was made ({pat.Spawned} made, the first {pat.Patrol1AtS:0} s after he woke), of a raid {SwarmRig.I.FromRaid[b.K]}");
        }

        static string Placed = "";
        static readonly HashSet<int> placed = new HashSet<int>();
        // what was set by hand is written on the picture
        static GameObject Note(string name)
        {
            var c = new GameObject("note").AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 200;
            var back = new GameObject("back").AddComponent<UnityEngine.UI.Image>();
            back.transform.SetParent(c.transform, false);
            back.color = new Color(0f, 0f, 0f, .72f);
            var br = back.rectTransform;
            br.anchorMin = br.anchorMax = br.pivot = new Vector2(0f, 1f);
            br.anchoredPosition = new Vector2(12f, -12f);
            br.sizeDelta = new Vector2(420f, 190f);
            var t = new GameObject("words").AddComponent<UnityEngine.UI.Text>();
            t.transform.SetParent(c.transform, false);
            var r = t.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(24f, -24f);
            r.sizeDelta = new Vector2(440f, 340f);
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = 18;
            var words = $"THE GAME, crash world. Radar {M.ReachM:0} m.\nThe game's own weather: {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s.\n{(honest != "" ? honest : "Set by hand: the clock, his warmth" + Placed)}";
            t.text = words;
            br.sizeDelta = new Vector2(420f, 24f + 21f * words.Split('\n').Length);
            return c.gameObject;
        }

        static OneRig O;
        static FullMapRig M;
        static FullMapView V;
        static ColdBody Cold;
        static GameHud H;
        static WalkerInput In => WorldPlayer.I.Rig.Input;
        static Vector3 Me => O.Valley.Player.transform.position;
        static float Moved(Vector3 from) => FullMapMemory.Flat(Me - from);
        static IEnumerator Up()
        {
            if (!M.IsUp) yield return GateInput.Tap(Key.M);
            yield return Until(() => M.State == FullMapRig.Now.Up, 3);
        }
        static IEnumerator Down()
        {
            if (M.IsUp) yield return GateInput.Tap(Key.M);
            yield return Until(() => !M.IsUp, 3);
        }

        static IEnumerator Run()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                M = FullMapRig.I;
                Cold = Object.FindAnyObjectByType<ColdBody>();
                H = Object.FindAnyObjectByType<GameHud>();
                return O && O.Ready && M && M.One && Cold && H && H.Top != null && WorldPlayer.I && WorldPlayer.I.Rig && WorldPlayer.I.Rig.Mix && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0;
            }, 300);
            bool there = O && O.Ready && M && H && H.Top != null;
            Say(there, "the crash world, the HUD and the map are there");
            if (!there) yield break;
            V = M.GetComponent<FullMapView>();
            FullMapRig.SavePath = Path.Combine(to, "map_test.sav");
            Terrain.TerrainOne.DebugHud = false;
            GateInput.Begin();
            yield return Wait(8);
            yield return GateInput.Click();
            var him = O.Valley.Player;
            spy = new GameObject("key spy").AddComponent<KeySpy>();
            var woke = Me;
            bool noPictures = Environment.GetEnvironmentVariable("GE_MAP_ONLY") == "play";
            bool keysOnly = Environment.GetEnvironmentVariable("GE_MAP_ONLY") == "keys";
            if (Environment.GetEnvironmentVariable("GE_MAP_ONLY") == "sleeper")
            {
                O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + DayClock.NightS(O.DaySettings.clock) * .5f);
                yield return Wait(3);
                yield return SleeperStill(woke);
                yield break;
            }
            if (!keysOnly && !noPictures) yield return Honest(first ? "7_first_minute_night" : "8_first_minute_day");
            if (first)
            {
                yield return Down();
                EditorApplication.isPlaying = false;
                while (EditorApplication.isPlaying) yield return null;
                Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
                yield break;
            }

            // the pictures first: the wreck's fires burn out in some ten minutes
            if (!keysOnly && !noPictures)
            {
                yield return Rim();
                yield return Edges();
                yield return Pictures();
                M.Memory.Clear();
                // back to where he woke: by the hull he stands among rocks
                O.Valley.Player.Place(woke, 0f);
                yield return Wait(3f);
                Cold.Health = Cold.Warmth = 100f;
                Log("   " + Body());
            }
            if (WorldPlayer.I.Rig.Mix.Crouched) yield return GateInput.Tap(Key.LeftCtrl);
            yield return Wait(1f);

            Log("-- up and down");
            float vol = AudioListener.volume, master = Sfx.Master;
            Say(CursorGate.Locked, "the mouse is his before");
            float t = Time.time;
            GateInput.Hold(Key.M, true);
            yield return Until(() => M.IsUp, 2);
            float up0 = Time.time;
            yield return Until(() => M.State == FullMapRig.Now.Up, 2);
            GateInput.Hold(Key.M, false);
            Say(M.State == FullMapRig.Now.Up && Time.time - up0 < .25f + 2.5f * Time.deltaTime + .02f, $"M raises it in {Time.time - up0:0.00} s (one frame is {Time.deltaTime:0.000})");
            yield return Frames(3);
            Say(Mathf.Approximately(AudioListener.volume, vol) && Mathf.Approximately(Sfx.Master, master) && !AudioListener.pause && Time.timeScale > .99f, "the sound is as loud as before, the game does not pause");
            Say(CursorGate.Locked && !In.enabled, "his keys are held, the mouse is still locked");
            var odd = H.OnScreen.Where(n => !Bars.Contains(n)).ToArray();
            Say(odd.Length == 0, $"of the HUD only the two bars are left ({string.Join(", ", odd)})");
            var cam = O.Valley.Camera;
            float yaw = cam.Yaw;
            for (int i = 0; i < 10; i++)
            {
                GateInput.MoveDelta(new Vector2(60f, 10f));
                yield return null;
            }
            yield return Frames(3);
            Say(M.IsUp && Mathf.Abs(Mathf.DeltaAngle(yaw, cam.Yaw)) < .1f, "the mouse turns nothing");
            yield return Wait(4.5f);
            yield return Down();
            Say(!M.IsUp && In.enabled && CursorGate.Locked, "M drops it: his keys are back, the mouse is locked");
            yield return Frames(3);
            Say(H.OnScreen.Any(n => !Bars.Contains(n)), "the rest of the HUD is back");

            Log("-- a key that acts drops it and is then done");
            yield return Free();
            // an open way: he wakes among the wreck
            float way = cam.Yaw;
            for (int i = 0; i < 16; i++)
            {
                float a = i * 22.5f;
                if (Physics.SphereCast(Me + Vector3.up, .45f, Quaternion.Euler(0f, a, 0f) * Vector3.forward, out _, 9f, ~0, QueryTriggerInteraction.Ignore)) continue;
                way = a;
                break;
            }
            cam.ResetView(way);
            yield return Wait(.5f);
            yield return Up();
            var from = Me;
            GateInput.Hold(Key.W, true);
            yield return Until(() => M.State == FullMapRig.Now.Dropping, 2);
            yield return null;
            Say(Moved(from) < .1f, $"while it drops he stands ({Moved(from):0.00} m)");
            yield return Until(() => !M.IsUp, 2);
            yield return Wait(1.2f);
            Say(Moved(from) > .8f, $"W still held: he walks right after ({Moved(from):0.0} m in 1.2 s)");
            from = Me;
            // M pressed while he walks: he stops, though W is held
            yield return GateInput.Tap(Key.M);
            yield return Until(() => M.State == FullMapRig.Now.Up, 2);
            yield return Wait(.6f);
            from = Me;
            yield return Wait(1f);
            Say(M.IsUp && Moved(from) < .05f, $"M while he walks: it stays up and he stands, W held ({Moved(from):0.00} m)");
            yield return Down();
            yield return Wait(.8f);
            Say(Moved(from) > .4f, $"dropped with M: he walks on ({Moved(from):0.0} m)");
            GateInput.Hold(Key.W, false);
            yield return Wait(.8f);

            var act = him.GetComponent<GE.Survival.Move.MoveAct>();
            int jumps = act.Jumps;
            spy.Pressed.Clear();
            Log("   " + Body() + $", low {WorldPlayer.I.Rig.Mix.Crouched}");
            yield return Up();
            yield return GateInput.HoldFor(Key.Space, .6f);
            yield return Wait(1f);
            Say(!M.IsUp && act.Jumps == jumps + 1, $"Space held: down, then one jump ({act.Jumps - jumps}; the game heard: {string.Join(", ", spy.Pressed)})");
            Log("   " + Body());
            yield return Until(() => him.Grounded, 3);
            foreach (var k in new[] { Key.Escape, Key.Digit5, Key.LeftCtrl })
            {
                int crouch = WorldPlayer.I.CrouchToggles;
                bool low = WorldPlayer.I.Rig.Mix.Crouched;
                spy.Pressed.Clear();
                yield return Up();
                bool was = M.IsUp;
                yield return GateInput.HoldFor(k, .5f);
                yield return Wait(.5f);
                Say(was && !M.IsUp && CursorGate.Locked && In.enabled, $"{k} drops it, the mouse stays locked");
                if (k != Key.LeftCtrl) continue;
                Say(WorldPlayer.I.Rig.Mix.Crouched != low, $"and he crouches ({WorldPlayer.I.CrouchToggles - crouch}; the game heard: {string.Join(", ", spy.Pressed)})");
                yield return GateInput.Tap(Key.LeftCtrl);
                yield return Wait(.5f);
            }
            yield return Up();
            yield return GateInput.Tap(Key.Tab);
            yield return Until(() => !M.IsUp, 2);
            yield return Frames(4);
            var pack = Object.FindAnyObjectByType<LoopInventory>();
            Say(!pack.PackShown && CursorGate.Locked, $"a tap on Tab only drops the map (pack open {pack.PackShown}, mouse {Cursor.lockState})");
            yield return Up();
            yield return GateInput.HoldFor(Key.Tab, .5f);
            yield return Frames(4);
            Say(!M.IsUp && pack.PackShown && Cursor.lockState != CursorLockMode.Locked, "Tab held: the map is down and the pack is open with a free mouse");
            yield return GateInput.Tap(Key.Tab);
            yield return Frames(4);
            Say(!pack.PackShown && CursorGate.Locked, "Tab again: closed");
            var gun = M.Gun;
            if (gun && gun.Ready && gun.enabled)
            {
                yield return GateInput.Tap(GateInput.Digit(0));
                yield return Wait(1f);
                int mag = gun.InMag;
                yield return Up();
                GateInput.Mouse(true);
                yield return Until(() => !M.IsUp, 2);
                int during = gun.InMag;
                yield return Wait(.5f);
                GateInput.Mouse(false);
                yield return Wait(.5f);
                Say(during == mag, "left mouse: no shot while it drops");
                Log($"   then the rifle, if it is out ({gun.enabled}): {mag} to {gun.InMag}");
            }

            yield return EveryKey();
            if (keysOnly)
            {
                EditorApplication.isPlaying = false;
                while (EditorApplication.isPlaying) yield return null;
                yield break;
            }

            Log("-- in the air it is refused");
            int no = M.Refusals;
            var stand = Me;
            him.Teleport(stand + Vector3.up * 5f, him.Yaw);
            yield return Frames(3);
            GateInput.Hold(Key.M, true);
            yield return Frames(3);
            GateInput.Hold(Key.M, false);
            Say(M.Refusals > no && !M.IsUp, $"falling: refused ({M.LastWhy}), not a word");
            yield return Until(() => him.Grounded, 5);
            yield return Wait(2.5f);

            // the crash's own patrol comes to bite him in what follows: set so that it has lost him, but for the bite's own check
            bool blind = SwarmLife.I.Lost;
            SwarmLife.I.Lost = true;
            Log("-- with a log");
            var haul = Object.FindAnyObjectByType<LoopHaul>();
            var wood = M.Fire;
            var ahead = Me + Quaternion.Euler(0f, cam.Yaw, 0f) * Vector3.forward * 1.3f;
            ahead.y = O.Valley.Ground.SurfaceHeight(ahead.x, ahead.z) + .15f;
            var log1 = wood.W.MakeOf("log", 20f, 1.2f, .1f, ahead - cam.transform.right * .6f, ahead + cam.transform.right * .6f);
            wood.W.Pieces.Add(log1);
            wood.PlaceAt(log1, ahead, cam.transform.right);
            yield return Wait(1.5f);
            yield return GateInput.LookAt(cam, log1.Mid);
            yield return Wait(.3f);
            wood.CanTake(wood.Aimed, out string why);
            Log($"   the log {FullMapMemory.Flat(log1.Mid - Me):0.0} m off, {log1.Kg:0} kg; aimed: {Object.FindAnyObjectByType<LoopInventory>().AimNote()}; {why}");
            GateInput.Hold(Key.F, true);
            yield return Frames(2);
            GateInput.Hold(Key.F, false);
            yield return Wait(1f);
            bool has = wood.Dragged != null || wood.Hands.Count > 0;
            Log($"   after F: hands {wood.Hands.Count}, held {log1.Held}, still lying about {wood.W.Pieces.Contains(log1)}, said '{wood.LastSay}'");
            Log($"   a log ({log1.Name}) taken with F: {has} (dragged {wood.Dragged != null}, no run {haul && haul.NoRun})");
            if (has)
            {
                yield return Up();
                GateInput.Hold(Key.W, false);
                from = Me;
                yield return Wait(.5f);
                Say(M.IsUp && Moved(from) < .05f, "the map is up over a log, he stands");
                GateInput.Hold(Key.W, true);
                yield return Until(() => !M.IsUp, 2);
                float stood = Moved(from);
                yield return Wait(1.5f);
                Say(stood < .1f && Moved(from) > .3f && (wood.Dragged != null || wood.Hands.Count > 0), $"W: he stands till it is down ({stood:0.00} m), then hauls on ({Moved(from):0.0} m), the log still his");
                GateInput.Hold(Key.W, false);
                yield return GateInput.Tap(Key.Q);
                yield return Wait(.6f);
            }
            else Say(false, "no log could be taken: hauling is not tried");

            Log("-- hits");
            O.Valley.Player.Place(woke, 0f);
            yield return Wait(1.5f);
            yield return Free();
            yield return Wait(1f);
            yield return Up();
            Cold.Health = 80f;
            Cold.Warmth = Mathf.Max(1f, Cold.Warmth - 20f);
            yield return Wait(.5f);
            Say(M.IsUp, "health and warmth fall by cold: it stays up");
            var sw = SwarmRig.I;
            int hits = 0, bites0 = 0, seenAt = -1, goneAt = -1;
            double end = 0;
            // from another side each time: one that cannot get at him is no answer
            for (int go = 0; go < 6 && seenAt < 0; go++)
            {
                yield return Up();
                hits = M.Hits;
                bites0 = SwarmLife.I.Bites;
                goneAt = -1;
                Cold.Health = Cold.Warmth = 100f;
                var near = Me + Quaternion.Euler(0f, him.Yaw + go * 60f, 0f) * Vector3.forward * 3f;
                near.y = O.Valley.Ground.SurfaceHeight(near.x, near.z);
                int biter = sw.Spawn(near, him.Yaw + go * 60f + 180f);
                end = EditorApplication.timeSinceStartup + 15;
                while (EditorApplication.timeSinceStartup < end && goneAt < 0)
                {
                    SwarmLife.I.Lost = false; // each frame: the patrol's hour to go home may come just now
                    if (seenAt < 0 && SwarmLife.I.Bites > bites0) seenAt = Time.frameCount;
                    if (!M.IsUp) goneAt = Time.frameCount;
                    if (goneAt < 0) yield return null;
                }
                if (seenAt < 0) Log($"   try {go + 1}: no bite (map up {M.IsUp}, '{M.LastWhy}', it is {FullMapMemory.Flat(sw.Pos[biter] - Me):0.0} m off, alive {sw.IsAlive(biter)}, he is at {Me})");
                sw.Remove(biter);
            }
            Say(goneAt >= 0 && seenAt == goneAt && M.Hits == hits + 1, $"a real bite: gone in the same frame ({M.LastWhy}, frames {seenAt} and {goneAt}), {SwarmLife.I.Bites - bites0} bite");
            Say(goneAt >= 0 && !M.IsUp && In.enabled && !LoopHaul.StandStill, "his keys are back at once");
            SwarmLife.I.Lost = true;
            Cold.Health = 100f;
            yield return Wait(1f);
            yield return Up();
            bool struck = false;
            for (int go = 0; go < 6 && !struck; go++)
            {
                // a clear lane, another one each time
                var lane = Vector3.zero;
                for (int i = 0; i < 24 && lane == Vector3.zero; i++)
                {
                    var d = Quaternion.Euler(0f, way + (go * 7 + i) * 15f, 0f) * Vector3.forward;
                    if (!Physics.SphereCast(Me + Vector3.up * 1.6f, 1.2f, d, out _, 12f, ~0, QueryTriggerInteraction.Ignore)) lane = d;
                }
                if (lane == Vector3.zero) lane = Quaternion.Euler(0f, way, 0f) * Vector3.forward;
                yield return Up();
                hits = M.Hits;
                var bigAt = Me + lane * 9f;
                bigAt.y = O.Valley.Ground.SurfaceHeight(bigAt.x, bigAt.z);
                var big = SwarmBreaker.Make(bigAt, Me - bigAt);
                end = EditorApplication.timeSinceStartup + 25;
                int hitAt = -1, downAt = -1;
                while (EditorApplication.timeSinceStartup < end && downAt < 0)
                {
                    Cold.Health = 100f;
                    if (hitAt < 0 && big.PlayerHits > 0) hitAt = Time.frameCount;
                    if (!M.IsUp) downAt = Time.frameCount;
                    if (downAt < 0) yield return null;
                }
                struck = big.PlayerHits > 0;
                if (struck) Say(M.Hits == hits + 1 && hitAt == downAt, $"a charger's hit: gone in the same frame ({M.LastWhy}, frames {hitAt} and {downAt}, try {go + 1})");
                else Log($"   try {go + 1}: the charger did not reach him (map up {M.IsUp}, '{M.LastWhy}', it ended on '{big.LastCrash}')");
                Object.Destroy(big.gameObject);
                Cold.Health = 100f;
                yield return Wait(4f);
                yield return Down();
            }
            SwarmLife.I.Lost = blind;
            if (!struck) Say(false, "a charger never reached him: its hit is not proved");

            Log("-- the save");
            var back = Me;
            yield return FindSleeper(Me);
            M.Memory.Walk(Me);
            M.Radar = FullMapSettings.Radar.Middle120;
            var foundAt = M.Memory.Found.Count > 0 ? M.Memory.Found[0] : Vector3.zero;
            int cells = M.Memory.Walked.Count, found = M.Memory.Found.Count;
            string world = Path.Combine(to, "world_test.sav");
            Log("   " + O.SaveDebug(world));
            M.Memory.Clear();
            Log("   " + O.LoadDebug(world));
            yield return Wait(1f);
            Say(found > 0 && M.Memory.IsFound(foundAt), $"the sleeper he had found is there after loading ({found} found before)");
            Say(M.Memory.Walked.Count >= cells && M.Memory.Found.Count >= found && M.Radar == FullMapSettings.Radar.Middle120, $"saved and loaded: {M.Memory.Walked.Count} of {cells} places walked, {M.Memory.Found.Count} of {found} sleepers, radar {M.Radar}");
            File.Delete(Path.Combine(to, "map_test.sav"));
            O.LoadDebug(world);
            yield return Wait(1f);
            Say(!M.IsUp && M.Memory.Radar < 0, "an old save without a map: loads, the map knows nothing");
            File.Delete(world);
            O.Valley.Player.Place(back, 0f);
            yield return Wait(3f);

            Log("-- the end");
            yield return Down();
            EditorApplication.isPlaying = false;
            while (EditorApplication.isPlaying) yield return null;
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
        static IEnumerator Honest(string name)
        {
            Log("-- the first minute, nothing set by hand");
            var from = Me;
            float went = 0f;
            // he looks about for an open way and walks, as a player would
            for (int leg = 0; leg < 3; leg++)
            {
                for (int i = 0; i < 16; i++)
                {
                    var d = Quaternion.Euler(0f, i * 22.5f + leg * 60f, 0f) * Vector3.forward;
                    if (Physics.SphereCast(Me + Vector3.up, .45f, d, out _, 9f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    yield return GateInput.LookAt(O.Valley.Camera, Me + Vector3.up * 1.5f + d * 12f);
                    break;
                }
                var was = Me;
                yield return GateInput.HoldFor(Key.W, 4f);
                went += Moved(was);
                var mix = WorldPlayer.I.Rig.Mix;
                if (!mix.Climbing) continue;
                yield return Wait(3f);
                if (!mix.Climbing) continue;
                // walking alone put him on a wall (a fault of the climb, not of the map): a player lets go
                Log("   W alone and he hangs: " + Body());
                foreach (var k in new[] { Key.W, Key.S, Key.LeftCtrl, Key.Space })
                {
                    yield return GateInput.HoldFor(k, 1f);
                    yield return Wait(1.5f);
                    Log($"   after {k} for 1 s: " + Body());
                    if (!mix.Climbing) break;
                }
            }
            float left = 45f - (Time.time - CrashWatchPatrol.I.WokeAt);
            for (float to1 = Time.time + left; Time.time < to1;)
            {
                Log("   " + Body());
                yield return Wait(Mathf.Min(2f, to1 - Time.time + .01f));
            }
            yield return Up();
            Say(M.IsUp, $"M raises it at {Time.time - CrashWatchPatrol.I.WokeAt:0} s (state {M.State}, up {M.Opens} times, refused {M.Refusals}, hits {M.Hits}, last '{M.LastWhy}'; busy {GE.Survival.Move.MoveAct.Busy}, on the ground {O.Valley.Player.Grounded}, life {Cold.Health:0}, warmth {Cold.Warmth:0})");
            yield return Wait(8.6f);
            if (!M.IsUp) Log($"   it is down again before the still: '{M.LastWhy}', hits {M.Hits}");
            honest = $"Nothing set by hand. {Time.time - CrashWatchPatrol.I.WokeAt:0} s after he wakes, {O.Clock.Face}.\nHe has walked {went:0} m.";
            yield return Still(name);
            honest = "";
            yield return Down();
            Say(M.Opens > 0 && V.GroundDots > 0, $"the first minute: walked {went:0} m, {M.Memory.Walked.Count} places known, {V.GroundDots} ground dots");
        }
        // walking on the snow can leave him hanging in a climb (a fault of the climb, not of the map): a player lets go with Ctrl
        static IEnumerator Free()
        {
            var mix = WorldPlayer.I.Rig.Mix;
            if (mix.Climbing)
            {
                Log("   he hangs: " + Body());
                yield return GateInput.HoldFor(Key.LeftCtrl, 1f);
                yield return Wait(1.5f);
            }
            if (mix.Crouched) yield return GateInput.Tap(Key.LeftCtrl);
            yield return Wait(.5f);
        }
        static string Body()
        {
            var r = WorldPlayer.I.Rig;
            var m = r.Mix;
            var cc = O.Valley.Player.GetComponent<CharacterController>();
            string by = "";
            foreach (var h in Physics.OverlapSphere(Me + Vector3.up * .3f, .8f, ~0, QueryTriggerInteraction.Ignore)) if (!h.transform.IsChildOf(O.Valley.Player.transform)) by += h.name + ", ";
            return $"{Time.time - CrashWatchPatrol.I.WokeAt:0.0} s: at {Me} (snow {O.Valley.Ground.SurfaceHeight(Me.x, Me.z):0.00}), on the ground {O.Valley.Player.Grounded}, climbs {m.Climbing} {(m.ClimbNow != null ? m.ClimbNow.name : "")}, climbs out {m.ClimbExiting}, falls {m.Falling}, state {m.State}, on a wall {r.Free && r.Free.OnWall}, controller {cc.enabled} {cc.velocity}, by him: {by}";
        }
        static string honest = "";
        static readonly HashSet<string> Bars = new HashSet<string>
        {
            HudParts.BarPlate, HudParts.LifePlate, HudParts.LifeRed, HudParts.LifeGlass, HudParts.Plus, HudParts.Warm, HudParts.WarmGlass, HudParts.Flame, HudParts.Frost, HudParts.LifeFrost
        };

        // ---- the stills: by the hull's own fire, at night, the game's own weather ----
        static IEnumerator SleeperStill(Vector3 at)
        {
            Log("-- a sleeper found, and the Watcher's hold");
            yield return FindSleeper(at);
            Cold.Health = Cold.Warmth = 100f;
            string before = Placed;
            Placed = ",\nthe ground as if he had walked all\nof it, his place.\nHe stands by a sleeper he has found.\nThe white boxes (the Watcher\nholds him) are forced.";
            yield return Up();
            yield return Wait(8.6f);
            FullMapView.HoldAt = .72f;
            yield return Still("6_sleeper_and_hold");
            Say(M.IsUp && V.SleeperM > 14f && V.SleeperM < 24f && V.LabelsOver == 0, $"the found sleeper is drawn, {V.SleeperM:0} m written beside it, over nothing ({V.LabelsOver})");
            Say(V.RingNosHidden == 1, $"the ring's 20 gives way to the sleeper's mark that lies on it ({V.RingNosHidden} hidden)");
            Say(O.Clock.Light < .1f, "it is still night");
            FullMapView.HoldAt = -1f;
            Placed = before;
            yield return Down();
            O.Valley.Player.Place(at, 0f);
            yield return Wait(6);
            Cold.Health = Cold.Warmth = 100f;
        }
        static IEnumerator Pictures()
        {
            Log("-- stills");
            var c = O.DaySettings.clock;
            float noon = DayClock.DayS(c) * .5f, night = DayClock.DayS(c) + DayClock.NightS(c) * .5f;
            var crash = CrashWatchRig.I;
            var at = crash.HullBodyAt;
            O.Valley.Player.Place(at, 0f);
            O.Clock.Set(night);
            yield return Wait(2);
            // the clear dusk goes by itself: then it is the night's own weather
            Time.timeScale = 4f;
            float dusk = Time.time;
            while (Time.time - dusk < 500f && O.Snow.Weather.Kind == GE.Survival.Snow.WeatherKind.Clear)
            {
                Cold.Health = Cold.Warmth = 100f;
                yield return null;
            }
            Time.timeScale = 1f;
            Log($"   the night's own weather after {Time.time - dusk:0} s: {O.Snow.Weather.Kind}");
            O.Clock.Set(night);
            yield return Wait(8);
            M.Memory.Radar = -1;
            yield return Up();
            yield return Wait(5);
            yield return Still("0_night_80_nothing_placed");
            yield return Down();

            // by hand, and written on the stills: ground known as if he had walked it, a few machines
            for (int i = 0; i < 4000; i++)
            {
                float a = i * .15f, r = i * .042f;
                M.Memory.Walk(at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r);
            }
            Placed = ",\nthe machines, the ground as if\nhe had walked all of it.\nThe fires are the wreck's own.";
            var sw = SwarmRig.I;
            var made = new List<int>();
            foreach (var p in new[] { new Vector2(18, 42), new Vector2(23, 46), new Vector2(28, 40), new Vector2(12, 53), new Vector2(43, 41), new Vector2(-62, 12), new Vector2(-35, -50), new Vector2(66, -84), new Vector2(-90, 74) })
            {
                var q = at + new Vector3(p.x, 0f, p.y);
                q.y = O.Valley.Ground.SurfaceHeight(q.x, q.z);
                made.Add(sw.Spawn(q, 0f));
                placed.Add(made[made.Count - 1]);
            }
            var bq = at + new Vector3(34f, 0f, 51f);
            bq.y = O.Valley.Ground.SurfaceHeight(bq.x, bq.z);
            var big = SwarmBreaker.Make(bq, Vector3.left);
            foreach (FullMapSettings.Radar r in Enum.GetValues(typeof(FullMapSettings.Radar)))
            {
                yield return Down();
                M.Radar = r;
                Cold.Health = Cold.Warmth = 100f;
                yield return Wait(.3f);
                yield return Up();
                yield return Wait(8.6f);
                if (!M.IsUp) Log($"   it went down before the still: {M.LastWhy}");
                yield return Still($"{(int)r + 1}_night_{FullMapSettings.ReachOf(r):0}");
                if (r != FullMapSettings.Radar.Early80) continue;
                // the other way of the director's question, the same moment (the settings are a file: put back at once)
                yield return Down();
                string mine = Placed;
                Placed += "\nTHE OTHER CHOICE: fires in open\nwind that warm nobody are shown too.";
                M.S.openFire = FullMapSettings.OpenFire.Shown;
                yield return Up();
                yield return Wait(8.6f);
                yield return Still("1b_night_80_open_fires_shown");
                M.S.openFire = FullMapSettings.OpenFire.NotShown;
                Placed = mine;
            }
            yield return Down();
            M.Radar = FullMapSettings.Radar.Early80;
            Cold.Health = 100f;
            // the machines placed for the pictures stay out of it
            big.gameObject.SetActive(false);
            bool blind = SwarmLife.I.Lost;
            SwarmLife.I.Lost = true;
            yield return WindyNight();
            SwarmLife.I.Lost = blind;
            big.gameObject.SetActive(true);
            O.Valley.Player.Place(at, 0f);
            yield return Wait(3);

            yield return SleeperStill(at);

            Log("-- the clip");
            Directory.CreateDirectory(Path.Combine(to, "clip"));
            Time.captureFramerate = 50;
            float was = Time.time;
            for (int i = 0; i < 90; i++)
            {
                if (i == 8 || i == 62) GateInput.Hold(Key.M, true);
                if (i == 11 || i == 65) GateInput.Hold(Key.M, false);
                yield return Shot();
                int dt = Mathf.RoundToInt((Time.time - was) * 1000f);
                was = Time.time;
                File.WriteAllBytes(Path.Combine(to, $"clip/f{i:000}_map_{M.State}_dt{dt}_.png"), shot.EncodeToPNG());
                Object.Destroy(shot);
            }
            Time.captureFramerate = 0;
            foreach (int k in made) sw.Remove(k);
            if (big) Object.Destroy(big.gameObject);

            O.Clock.Set(noon);
            yield return Wait(8);
            yield return Up();
            yield return Wait(8.6f);
            Placed = ",\nthe ground as if he had walked all\nof it. The fires are the wreck's own.";
            yield return Still("4_day_80");
            yield return Down();

            Log("-- forty machines");
            made.Clear();
            for (int i = 0; i < 40; i++)
            {
                var q = at + Quaternion.Euler(0f, i * 9f, 0f) * Vector3.forward * (45f + i % 5 * 6f);
                q.y = O.Valley.Ground.SurfaceHeight(q.x, q.z);
                made.Add(sw.Spawn(q, 0f));
                placed.Add(made[made.Count - 1]);
            }
            yield return Up();
            yield return Wait(4.2f);
            Placed = ",\nforty machines, the ground as if\nhe had walked all of it.\nThe fires are the wreck's own.";
            yield return Still("5_forty_machines_day");
            var gone = made.Where(k => sw.IsAlive(k)).ToArray();
            int drawnNow = V.Blips.Count(b => made.Contains(b.K));
            int inReach = gone.Count(k => FullMapMemory.Flat(sw.Pos[k] - Me) < M.ReachM);
            Say(!M.IsUp || Mathf.Abs(drawnNow - inReach) <= 3, $"{drawnNow} drawn of {inReach} alive in reach");
            yield return OnlyTheDots(made);
            foreach (int k in made) sw.Remove(k);
            yield return Down();
            yield return Wait(1f);
        }

        // what the game's own scripts read, asked where they ask: in the frame's Update (outside it the editor answers with its own keys)
        [DefaultExecutionOrder(10)] sealed class KeySpy : MonoBehaviour
        {
            public readonly HashSet<Key> Under = new HashSet<Key>(), Pressed = new HashSet<Key>();
            public bool Mouse;
            void Update()
            {
                var kb = Keyboard.current;
                if (kb == null || !M) return;
                foreach (var c in kb.allKeys)
                {
                    if (c == null) continue;
                    if (c.wasPressedThisFrame) Pressed.Add(c.keyCode);
                    if (M.IsUp && c.isPressed && c.keyCode != Key.M) Under.Add(c.keyCode);
                }
                var ms = UnityEngine.InputSystem.Mouse.current;
                Mouse = M.IsUp && ms != null && (ms.leftButton.isPressed || ms.rightButton.isPressed);
            }
        }
        static KeySpy spy;

        // ---- every key there is, the V that shaves, the mouse: nothing reaches the game under the map ----
        static IEnumerator EveryKey()
        {
            Log("-- every key under the map");
            var kb = Keyboard.current;
            spy.Under.Clear();
            int tried = 0;
            var leaked = new List<string>();
            var stays = new List<string>();
            foreach (var c in kb.allKeys.ToArray())
            {
                var k = c.keyCode;
                if (k == Key.None || k == Key.M || c.synthetic) continue;
                // the crash's patrol comes to bite him meanwhile: that drops the map too, so again
                for (int go = 0; go < 6 && M.State != FullMapRig.Now.Up; go++)
                {
                    Cold.Health = Cold.Warmth = 100f;
                    yield return Up();
                    if (!M.IsUp) yield return Wait(.5f);
                }
                if (!M.IsUp)
                {
                    leaked.Add($"{k}: not tried, the map did not come up ({M.LastWhy})");
                    continue;
                }
                tried++;
                GateInput.Hold(k, true);
                for (int i = 0; i < 6 && M.IsUp; i++)
                {
                    yield return null;
                    if (i == 2) GateInput.Hold(k, false);
                }
                GateInput.Hold(k, false);
                yield return Frames(2);
                if (spy.Under.Remove(k)) leaked.Add(k.ToString());
                if (Time.timeScale < .5f)
                {
                    leaked.Add($"{k}: the game stopped");
                    yield return GateInput.Tap(Key.P);
                    if (Time.timeScale < .5f) Time.timeScale = 1f;
                }
                if (M.State == FullMapRig.Now.Up) stays.Add(k.ToString());
                else yield return Until(() => !M.IsUp, 2);
            }
            yield return Down();
            Say(leaked.Count == 0 && tried > 90, $"{tried} keys pressed one by one: the game heard none while the map was up{(leaked.Count > 0 ? ": " + string.Join(", ", leaked) : "")}");
            Log($"   these do not drop it: {string.Join(", ", stays)}");

            // V with a stick in his hand, both ways: the way it was shows that this check can fail
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var wood = Object.FindAnyObjectByType<LoopWood>();
            if (!wood)
            {
                // the wood rules (shaving is one) are off in the crash world: put on here for this check alone
                var lr = Object.FindAnyObjectByType<LoopRig>();
                wood = lr.gameObject.AddComponent<LoopWood>();
                wood.settings = lr.settings;
                Log("   shaving is not in the crash world (its wood rules are off): switched on for this check");
                yield return Frames(3);
            }
            var W = M.Fire.W;
            int slot = 6;
            for (int i = 0; i < 6; i++) bag.Inv.Add("stick", W.MakeOf("stick", 5f, .5f, .1f, Me, Me + Vector3.forward * .5f));
            for (int i = 0; i < bag.Inv.BarSlots; i++) if (bag.Inv.Slots[i].Id == "stick") slot = i;
            yield return GateInput.Tap(GateInput.Digit(slot));
            yield return Wait(.6f);
            Log($"   sticks {bag.Inv.CountOf("stick")}, selected {bag.Inv.Selected} ({slot}), in his hand {wood.StickInHand}, pack open {bag.PackShown}");
            foreach (bool old in new[] { true, false })
            {
                FullMapRig.CatchOff = old;
                int shaves = wood.Shaves;
                float most = 0f;
                GateInput.Hold(Key.V, true);
                yield return Wait(.15f);
                float began = wood.ShaveK;
                yield return GateInput.Tap(Key.M);
                yield return Until(() => M.State == FullMapRig.Now.Up, 2);
                bool up = M.IsUp;
                int s0 = wood.Shaves;
                float end = Time.time + 1.6f;
                while (Time.time < end && M.IsUp)
                {
                    most = Mathf.Max(most, wood.ShaveK);
                    yield return null;
                }
                int under = wood.Shaves - s0;
                if (old) Say(up && began > 0f && under > 0, $"as it was before, V held shaves under the map: {under} sticks (the fault is real)");
                else Say(up && began > 0f && M.IsUp && under == 0 && most <= 0f, $"now V held does nothing under it: {under} sticks, most {most:0.00} of one");
                if (!old)
                {
                    yield return Down();
                    yield return Wait(.3f);
                    Say(wood.ShaveK > 0f || wood.Shaves > shaves, "the map down and V still held: he shaves on");
                }
                GateInput.Hold(Key.V, false);
                yield return Wait(.4f);
                yield return Down();
                yield return Wait(.4f);
            }
            FullMapRig.CatchOff = false;
            // pressed while it is up
            yield return Up();
            int was = wood.Shaves;
            GateInput.Hold(Key.V, true);
            float top = 0f;
            while (M.IsUp)
            {
                yield return null;
                if (M.IsUp) top = Mathf.Max(top, wood.ShaveK);
            }
            GateInput.Hold(Key.V, false);
            Say(top <= 0f && wood.Shaves == was, "V pressed under the map: it drops, nothing is shaved till it is down");
            yield return Wait(.5f);
            foreach (var k in new[] { Key.F, Key.Q })
            {
                int no = M.Refusals;
                GateInput.Hold(k, true);
                yield return Frames(3);
                yield return GateInput.Tap(Key.M);
                Say(!M.IsUp && M.Refusals == no + 1, $"{k} held and M: refused ({M.LastWhy})");
                GateInput.Hold(k, false);
                yield return Wait(.6f);
            }
            var ms = Mouse.current;
            GateInput.Mouse(true);
            yield return Frames(3);
            yield return GateInput.Tap(Key.M);
            yield return Until(() => M.State == FullMapRig.Now.Up, 2);
            Say(M.IsUp && !spy.Mouse, "left button held and M: it comes up and the game sees the button let go");
            GateInput.Mouse(false);
            yield return Frames(3);
            yield return Down();
            while (bag.Inv.CountOf("stick") > 0) bag.TakeOne("stick");
            yield return Wait(.5f);
        }

        // land he comes to in one jump is still being made: its height changes under him, and he once fell to his death so.
        // Put back on the snow until it holds still for a second and a half
        static IEnumerator Put(Vector3 q)
        {
            var him = O.Valley.Player;
            him.Place(q, 0f);
            float still = Time.time, from = Time.time, first = Me.y;
            int again = 0;
            while (Time.time - still < 1.5f && Time.time - from < 20f)
            {
                yield return null;
                if (Mathf.Abs(Me.y - him.SupportHeight(Me.x, Me.z)) < .4f && FullMapMemory.Flat(Me - q) < 2f) continue;
                him.Place(q, 0f);
                still = Time.time;
                again++;
            }
            Log($"   put at {Me}, first height {first:0.0}, {again} times put back, after {Time.time - from:0.0} s; {Body()}");
        }
        static IEnumerator FindSleeper(Vector3 at)
        {
            var sl = CrashWatchSleepers.Made.Where(x => x && !x.Taken).OrderBy(x => FullMapMemory.Flat(x.transform.position - at)).First();
            bool saw = false;
            for (int i = 0; i < 12 && !saw; i++)
            {
                // first from the side that puts the sleeper beside the ring's own number (20, at about 130 degrees)
                var q = sl.transform.position + Quaternion.Euler(0f, 310f + i * 30f, 0f) * Vector3.forward * 19f;
                yield return Put(q);
                yield return Wait(.8f);
                yield return GateInput.LookAt(O.Valley.Camera, sl.CorePos);
                yield return Wait(.8f);
                saw = M.Memory.IsFound(sl.transform.position);
            }
            float off = FullMapMemory.Flat(sl.transform.position - Me);
            yield return Wait(1f);
            Say(saw && !Cold.Dying && Mathf.Abs(off - 19f) < 4f, $"a sleeper seen from 19 m is found (he stands {off:0} m from it, alive {!Cold.Dying})");
        }

        // ---- a windy night in the open: beside the fire he freezes, and the map shows no amber there ----
        static IEnumerator WindyNight()
        {
            Log("-- a windy night in the open");
            Time.timeScale = 4f;
            float from = Time.time;
            while (O.Snow.Weather.WindMs < 5.8f && Time.time - from < 600f)
            {
                Cold.Health = Cold.Warmth = 100f;
                yield return null;
            }
            Time.timeScale = 1f;
            var W = M.Fire.W;
            var fires = W.Groups.Where(g => !g.Held && g.Kw > 1f).OrderBy(g => O.Snow.FireShelterAt(g.At)).ToArray();
            foreach (var g in fires) Log($"   a fire of {g.Kw:0.0} kW, {FullMapMemory.Flat(g.At - Me):0} m off, sheltered {O.Snow.FireShelterAt(g.At):0.00}, edge {W.WarmEdgeM(g):0.0} m");
            Say(fires.Length > 0 && O.Snow.Weather.WindMs > 5.5f, $"there is a fire in the open and the wind is {O.Snow.Weather.WindMs:0.0} m/s");
            if (fires.Length == 0) yield break;
            var f = fires[0];
            var at = f.At;
            float edge = W.WarmEdgeM(f), top = -99f;
            int stood = 0;
            for (int i = 0; i < 4; i++)
            {
                var p = at + Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * (f.Radius + .9f);
                p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z) + .05f;
                Cold.Health = Cold.Warmth = 100f;
                O.Valley.Player.Place(p, 0f);
                yield return Wait(1f);
                float felt = O.Snow.Now.FeltC, off = FullMapMemory.Flat(Me - at);
                if (off > f.Radius + 2f) continue;
                stood++;
                top = Mathf.Max(top, felt);
                Log($"   {off:0.0} m from its middle, wind {O.Snow.Weather.WindMs:0.0} m/s: he feels {felt:0.0}");
            }
            for (int go = 0; go < 6; go++)
            {
                Cold.Health = Cold.Warmth = 100f;
                yield return Up();
                yield return Wait(8.6f);
                if (M.IsUp) break;
                Log($"   the map is not up: {M.LastWhy}; again");
            }
            int amber = 0;
            float windNow = O.Snow.Weather.WindMs;
            for (int i = 0; i < FullMapView.N * FullMapView.N; i++) if (V.WarmAt(i) >= 0f && FullMapMemory.Flat(V.DotPos(i) - at) < edge) amber++;
            Say(stood > 0 && top < 0f && amber == 0 && M.IsUp && windNow > 5.5f && f.Kw > 1f, $"{f.Kw:0} kW in the open, {O.Snow.Weather.WindMs:0.0} m/s: beside it at most {top:0.0} degrees ({stood} places), {amber} amber dots round it");
            yield return Down();
            Cold.Health = Cold.Warmth = 100f;
        }

        // ---- a warm fire past the edge of the reach: amber at the rim, on its side only ----
        static IEnumerator Rim()
        {
            Log("-- amber at the rim");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * .5f);
            Cold.Health = Cold.Warmth = 100f;
            O.Valley.Player.Place(CrashWatchRig.I.HullBodyAt, 0f);
            yield return Wait(6);
            yield return Up();
            yield return Wait(5);
            yield return Down();
            var hull = CrashWatchRig.I.HullBodyAt;
            for (int i = 0; i < 12; i++)
            {
                var p = hull + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 115f;
                p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z) + .1f;
                O.Valley.Player.Place(p, 0f);
                yield return Wait(2f);
                if (O.Valley.Player.Grounded && Mathf.Abs(FullMapMemory.Flat(Me - hull) - 115f) < 6f) break;
            }
            Cold.Health = Cold.Warmth = 100f;
            yield return Up();
            yield return Wait(8.6f);
            var past = M.Memory.Fires.Where(f => f.WarmM > 0f && FullMapMemory.Flat(f.At - Me) > M.ReachM && FullMapMemory.Flat(f.At - Me) < 2f * M.ReachM).ToArray();
            int lit = 0, wrong = 0;
            float R = FullMapView.R, D = FullMapView.Dot;
            for (int i = 0; i < FullMapView.N * FullMapView.N; i++)
            {
                if (V.RimAt(i) < .15f) continue;
                lit++;
                var d = V.DotPos(i) - Me;
                if (!past.Any(f => Vector3.Angle(new Vector3(d.x, 0f, d.z), new Vector3(f.At.x - Me.x, 0f, f.At.z - Me.z)) < 25f) || FullMapMemory.Flat(d) < M.ReachM * (1f - 8f * D / R)) wrong++;
            }
            foreach (var f in M.Memory.Fires) Log($"   a fire {FullMapMemory.Flat(f.At - Me):0} m off, warms out to {f.WarmM:0.0} m, awake {f.Live}");
            Say(M.IsUp && past.Length > 0 && lit > 20 && wrong == 0, $"{past.Length} warm fires past the {M.ReachM:0} m: {lit} amber dots at the rim, {wrong} on a wrong side");
            Placed = ", his place";
            yield return Still("9_rim_day");
            Placed = "";
            yield return Down();
        }

        // ---- the faults move only the dots, the dead side hides no machine, a machine jumps only with the arm. The first two are read off the picture ----
        static IEnumerator OnlyTheDots(List<int> made)
        {
            Log("-- machines, faults, the dead side");
            // the dead side is far out to the south-west, and the machines walk in: some fresh ones there
            foreach (float b in new[] { 212f, 224f, 236f, 248f })
            {
                var q = Me + Quaternion.Euler(0f, b, 0f) * Vector3.forward * 77f;
                q.y = O.Valley.Ground.SurfaceHeight(q.x, q.z);
                made.Add(SwarmRig.I.Spawn(q, b));
                placed.Add(made[made.Count - 1]);
            }
            if (!M.IsUp) yield return Up();
            yield return Wait(4.2f);
            int read = 0, faults = 0, dead = 0, lost = 0;
            float worst = 0f;
            for (int n = 0; n < 14; n++)
            {
                yield return Shot();
                float scale = shot.height / 1080f;
                var all = V.Machine().ToArray();
                float armDeg = V.Arm * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Sin(armDeg), Mathf.Cos(armDeg));
                foreach (var m in all)
                {
                    // alone, and away from what is drawn in its own red (corners and metres of the nearest)
                    if (all.Any(o => o.at != m.at && (o.at - m.at).magnitude < 64f)) continue;
                    if (Vector2.Dot(m.at, way) > 0f && Mathf.Abs(m.at.x * way.y - m.at.y * way.x) < 60f) continue;
                    float near = all.Min(o => o.at.magnitude);
                    if (m.at.magnitude < near + 1f) continue;
                    Vector2 sum = default;
                    int count = 0, box = 24;
                    for (int y = -box; y <= box; y++)
                        for (int x = -box; x <= box; x++)
                        {
                            var c = shot.GetPixel(Mathf.RoundToInt((m.at.x + x) * scale + shot.width * .5f), Mathf.RoundToInt((m.at.y + y) * scale + shot.height * .5f));
                            if (c.r < .55f || c.g > c.r * .62f || c.b > c.r * .62f || c.g < c.b * .9f || c.g > c.b * 1.6f) continue;
                            sum += new Vector2(x, y);
                            count++;
                        }
                    float full = Mathf.PI * m.r * m.r;
                    bool inDead = V.DeadAt(V.DotOf(m.at)) > .5f;
                    read++;
                    if (count < full * .55f)
                    {
                        lost++;
                        Log($"   a machine at {m.at} is not in the picture: {count} of {full:0} px (dead side {inDead})");
                        continue;
                    }
                    if (inDead) dead++;
                    if (V.FaultOver(m.at.y)) faults++;
                    worst = Mathf.Max(worst, (sum / count).magnitude);
                }
                Object.Destroy(shot);
                yield return Wait(.17f);
            }
            Say(read > 20 && lost == 0, $"{read} machines read off 14 pictures, {lost} missing");
            Say(faults > 5 && worst < 2.5f, $"a fault ran over {faults} of them: none is off its place by more than {worst:0.0} px (a fault moves dots by up to 34)");
            Say(dead > 3, $"{dead} of them stood in the dead side and were drawn");

            // frame by frame over two turns of the arm
            var at0 = new Dictionary<int, (Vector3 at, float met)>();
            int jumps = 0, early = 0;
            float before = V.Arm, until = Time.time + 8.2f;
            yield return null;
            while (Time.time < until && M.IsUp)
            {
                float arm = V.Arm, span = Mathf.Repeat(arm - before, 360f) + 1.5f;
                foreach (var b in V.Blips)
                {
                    if (b.Big) continue;
                    if (at0.TryGetValue(b.K, out var o) && o.at != b.At)
                    {
                        jumps++;
                        bool Passed(Vector3 p) => Mathf.Repeat(arm + .75f - Mathf.Repeat(Mathf.Atan2(p.x - Me.x, p.z - Me.z) * Mathf.Rad2Deg, 360f), 360f) <= span;
                        if (!Passed(o.at) && !Passed(b.At) && Time.time - o.met < M.S.turnS) early++;
                    }
                    at0[b.K] = (b.At, b.Met);
                }
                before = arm;
                yield return null;
            }
            Say(M.IsUp && jumps > 20 && early == 0, $"{jumps} jumps of machines in 8 s, {early} without the arm over them");
        }

        // ---- the edge of the amber against the number in the ring ----
        static IEnumerator Edges()
        {
            Log("-- the amber's edge");
            Cold.Health = 100f;
            var c = O.DaySettings.clock;
            for (int n = 0; n < 2; n++)
            {
                O.Clock.Set(n == 0 ? DayClock.DayS(c) * .5f : DayClock.DayS(c) + DayClock.NightS(c) * .5f);
                O.Valley.Player.Place(CrashWatchRig.I.HullBodyAt, 0f);
                yield return Wait(6);
                yield return Up();
                yield return Wait(10f);
                float reachDot = 2f * M.ReachM / FullMapView.N;
                int amber = V.WarmDots, right = 0, tried = 0;
                var tests = new List<(Vector3 p, bool warm)>();
                // two dots off the edge on both sides: there map and ring must say the same (the page allows one dot)
                int n0 = FullMapView.N;
                bool W(int x, int y) => V.WarmAt(y * n0 + x) >= 0f;
                for (int y = 3; y < n0 - 3; y++)
                    for (int x = 3; x < n0 - 3; x++)
                    {
                        bool own = W(x, y), same = true, near = false;
                        for (int j = -2; j <= 2; j++)
                            for (int i = -2; i <= 2; i++)
                                if (W(x + i, y + j) != own)
                                {
                                    near = true;
                                    if (Mathf.Abs(i) < 2 && Mathf.Abs(j) < 2) same = false;
                                }
                        if (near && same) tests.Add((V.DotPos(y * n0 + x), own));
                    }
                yield return Down();
                int skip = Mathf.Max(1, tests.Count / 16);
                for (int i = 0; i < tests.Count; i += skip)
                {
                    var p = tests[i].p;
                    p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z) + .05f;
                    O.Valley.Player.Place(p, 0f);
                    yield return Wait(.6f);
                    float off = FullMapMemory.Flat(Me - p), felt = O.Snow.Now.FeltC;
                    if (off > .5f) continue;
                    tried++;
                    // within one dot: a few degrees at the edge
                    bool ok = felt > 0f == tests[i].warm;
                    if (ok) right++;
                    else Log($"   {(tests[i].warm ? "amber" : "dark")} but he feels {felt:0.0} there ({off:0.0} m off the place; the map's own rule asked now: {V.Felt(Me):0.0})");
                }
                Say(tried >= 8 && right >= tried - 1, $"the amber's edge: {right} of {tried}");
                Log($"   {(n == 0 ? "noon" : "night")}: {amber} amber dots of {reachDot:0.0} m, open wind {O.Snow.Weather.WindMs:0.0} m/s; at the edge the ring agrees at {right} of {tried} places");
            }
        }
    }
}
