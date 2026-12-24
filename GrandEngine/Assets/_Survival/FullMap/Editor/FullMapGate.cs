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

        public static void Gate()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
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
                if (EditorApplication.timeSinceStartup - t0 > 2400) throw new Exception("timeout");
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
            Log($"   still {name}: clock {O.Clock.Light:0.00} light, weather {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s, felt {O.Snow.ShownFeltC:0.0}, warmth {Cold.Warmth:0}, life {Cold.Health:0}, machines drawn {V.Blips.Count}, warm dots {V.WarmDots}, ground dots {V.GroundDots}, radar {M.Radar}, sleepers found {M.Memory.Found.Count}, fires known {M.Memory.Fires.Count}, gaze {(GazeRig.I ? GazeRig.I.State.ToString() : "none")}, the map's asking: mean {V.MeanReadMs:0.0} ms a frame, worst {V.WorstReadMs:0.0} ms, height step {V.Step:0} m");
        }

        static string Placed = "";
        // what was set by hand is written on the picture
        static GameObject Note(string name)
        {
            var c = new GameObject("note").AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 200;
            var t = new GameObject("words").AddComponent<UnityEngine.UI.Text>();
            t.transform.SetParent(c.transform, false);
            var r = t.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(24f, -24f);
            r.sizeDelta = new Vector2(440f, 340f);
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = 18;
            t.text = $"THE GAME, crash world. Radar {M.ReachM:0} m.\nThe game's own weather: {O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s.\nSet by hand: the clock, his warmth{Placed}";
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
            yield return Up();
            yield return GateInput.HoldFor(Key.Space, .6f);
            yield return Wait(1f);
            Say(!M.IsUp && act.Jumps == jumps + 1, $"Space held: down, then one jump ({act.Jumps - jumps})");
            yield return Until(() => him.Grounded, 3);
            foreach (var k in new[] { Key.Escape, Key.Digit5, Key.LeftCtrl })
            {
                int crouch = WorldPlayer.I.CrouchToggles;
                bool low = WorldPlayer.I.Rig.Mix.Crouched;
                yield return Up();
                bool was = M.IsUp;
                yield return GateInput.HoldFor(k, .5f);
                yield return Wait(.5f);
                Say(was && !M.IsUp && CursorGate.Locked && In.enabled, $"{k} drops it, the mouse stays locked");
                if (k != Key.LeftCtrl) continue;
                Say(WorldPlayer.I.Rig.Mix.Crouched != low, "and he crouches");
                yield return GateInput.Tap(Key.LeftCtrl);
                yield return Wait(.5f);
            }
            yield return Up();
            yield return GateInput.Tap(Key.Tab);
            yield return Until(() => !M.IsUp, 2);
            yield return Frames(4);
            Say(H.Pack && Cursor.lockState != CursorLockMode.Locked, "Tab: the map is down and the pack is open with a free mouse");
            yield return GateInput.Tap(Key.Tab);
            yield return Frames(4);
            Say(Cursor.lockState == CursorLockMode.Locked || CursorGate.Driven, "Tab again: closed");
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
            yield return Up();
            Cold.Health = 80f;
            Cold.Warmth = Mathf.Max(1f, Cold.Warmth - 20f);
            yield return Wait(.5f);
            Say(M.IsUp, "health and warmth fall by cold: it stays up");
            var sw = SwarmRig.I;
            int hits = M.Hits, bites0 = SwarmLife.I.Bites;
            Cold.Health = 100f;
            var near = Me + Quaternion.Euler(0f, him.Yaw, 0f) * Vector3.forward * 3f;
            near.y = O.Valley.Ground.SurfaceHeight(near.x, near.z);
            int biter = sw.Spawn(near, him.Yaw + 180f);
            int seenAt = -1, goneAt = -1;
            double end = EditorApplication.timeSinceStartup + 25;
            while (EditorApplication.timeSinceStartup < end && goneAt < 0)
            {
                if (seenAt < 0 && SwarmLife.I.Bites > bites0) seenAt = Time.frameCount;
                if (!M.IsUp) goneAt = Time.frameCount;
                if (goneAt < 0) yield return null;
            }
            Say(goneAt >= 0 && seenAt == goneAt && M.Hits == hits + 1, $"a real bite: gone in the same frame ({M.LastWhy}, frames {seenAt} and {goneAt}), {SwarmLife.I.Bites - bites0} bite");
            Say(In.enabled && !LoopHaul.StandStill, "his keys are back at once");
            sw.Remove(biter);
            Cold.Health = 100f;
            yield return Wait(1f);
            yield return Up();
            hits = M.Hits;
            var bigAt = Me + Quaternion.Euler(0f, way, 0f) * Vector3.forward * 9f;
            bigAt.y = O.Valley.Ground.SurfaceHeight(bigAt.x, bigAt.z);
            var big = SwarmBreaker.Make(bigAt, Me - bigAt);
            end = EditorApplication.timeSinceStartup + 40;
            while (EditorApplication.timeSinceStartup < end && M.IsUp)
            {
                Cold.Health = 100f;
                yield return null;
            }
            if (big.PlayerHits > 0) Say(M.Hits == hits + 1, $"a charger's hit: {M.LastWhy}");
            else Log($"   the charger did not reach him (map up {M.IsUp}, {M.LastWhy}): not proved");
            if (big) Object.Destroy(big.gameObject);
            Cold.Health = 100f;
            yield return Wait(4f);
            yield return Down();

            Log("-- the save");
            M.Memory.Walk(Me);
            M.Radar = FullMapSettings.Radar.Middle120;
            int cells = M.Memory.Walked.Count, found = M.Memory.Found.Count;
            string world = Path.Combine(to, "world_test.sav");
            Log("   " + O.SaveDebug(world));
            M.Memory.Clear();
            Log("   " + O.LoadDebug(world));
            yield return Wait(1f);
            Say(M.Memory.Walked.Count >= cells && M.Memory.Found.Count >= found && M.Radar == FullMapSettings.Radar.Middle120, $"saved and loaded: {M.Memory.Walked.Count} of {cells} places walked, {M.Memory.Found.Count} of {found} sleepers, radar {M.Radar}");
            File.Delete(Path.Combine(to, "map_test.sav"));
            O.LoadDebug(world);
            yield return Wait(1f);
            Say(!M.IsUp && M.Memory.Radar < 0, "an old save without a map: loads, the map knows nothing");
            File.Delete(world);

            yield return Edges();
            yield return Pictures();

            Log("-- the end");
            yield return Down();
            EditorApplication.isPlaying = false;
            while (EditorApplication.isPlaying) yield return null;
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
        static readonly HashSet<string> Bars = new HashSet<string>
        {
            HudParts.BarPlate, HudParts.LifePlate, HudParts.LifeRed, HudParts.LifeGlass, HudParts.Plus, HudParts.Warm, HudParts.WarmGlass, HudParts.Flame, HudParts.Frost, HudParts.LifeFrost
        };

        // ---- the stills: by the hull's own fire, at night, the game's own weather ----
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
            }
            var bq = at + new Vector3(34f, 0f, 51f);
            bq.y = O.Valley.Ground.SurfaceHeight(bq.x, bq.z);
            var big = SwarmBreaker.Make(bq, Vector3.left);
            foreach (FullMapSettings.Radar r in Enum.GetValues(typeof(FullMapSettings.Radar)))
            {
                yield return Down();
                M.Radar = r;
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

            Log("-- a sleeper found, and the Watcher's hold");
            var sl = CrashWatchSleepers.Made.Where(x => x && !x.Taken).OrderBy(x => FullMapMemory.Flat(x.transform.position - at)).First();
            bool saw = false;
            for (int i = 0; i < 12 && !saw; i++)
            {
                var q = sl.transform.position + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 19f;
                O.Valley.Player.Place(q, 0f);
                yield return Wait(.8f);
                yield return GateInput.LookAt(O.Valley.Camera, sl.CorePos);
                yield return Wait(.8f);
                saw = M.Memory.IsFound(sl.transform.position);
            }
            Say(saw, "a sleeper seen from 19 m is found");
            Cold.Health = Cold.Warmth = 100f;
            string before = Placed;
            Placed += "\nHe stands by a sleeper he has found.\nThe white boxes (the Watcher\nholds him) are forced.";
            yield return Up();
            yield return Wait(8.6f);
            FullMapView.HoldShown = true;
            yield return Still("6_sleeper_and_hold");
            FullMapView.HoldShown = false;
            Placed = before;
            yield return Down();
            O.Valley.Player.Place(at, 0f);
            yield return Wait(6);
            Cold.Health = Cold.Warmth = 100f;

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
            }
            yield return Up();
            yield return Wait(4.2f);
            yield return Still("5_forty_machines_day");
            var gone = made.Where(k => sw.IsAlive(k)).ToArray();
            int drawnNow = V.Blips.Count(b => made.Contains(b.K));
            int inReach = gone.Count(k => FullMapMemory.Flat(sw.Pos[k] - Me) < M.ReachM);
            Say(!M.IsUp || Mathf.Abs(drawnNow - inReach) <= 3, $"{drawnNow} drawn of {inReach} alive in reach");
            foreach (int k in made) sw.Remove(k);
            yield return Down();
            yield return Wait(1f);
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
                Say(tried == 0 || right >= tried - 1, $"the amber's edge: {right} of {tried}");
                Log($"   {(n == 0 ? "noon" : "night")}: {amber} amber dots of {reachDot:0.0} m, open wind {O.Snow.Weather.WindMs:0.0} m/s; at the edge the ring agrees at {right} of {tried} places");
            }
        }
    }
}
