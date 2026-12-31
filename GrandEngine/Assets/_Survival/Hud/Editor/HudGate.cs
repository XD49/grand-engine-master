using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // HUD-1's gates, both in a real Game view (no -batchmode: letters and old OnGUI drawings are only there then).
    // Hud: the test scene. Count: one player and one HUD in each live scene, twice.
    public static partial class HudGate
    {
        static string Out => Path.GetFullPath(Application.dataPath + "/../../reports/hud1/");
        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> fails = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static readonly List<string> errors = new List<string>();
        static string file;
        static double t0;

        static void Log(string s)
        {
            log.AppendLine(s);
            Debug.Log("HUD1 " + s);
        }
        static void Say(bool ok, string s)
        {
            Log((ok ? "   ok   " : "   FAIL ") + s);
            if (!ok) fails.Add(s);
        }
        static void Begin(string to, IEnumerator run)
        {
            file = to;
            log.Clear();
            fails.Clear();
            errors.Clear();
            jobs.Clear();
            jobs.Push(run);
            Directory.CreateDirectory(Out);
            t0 = EditorApplication.timeSinceStartup;
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            Size(1920, 1080);
        }
        static void Size(int w, int h)
        {
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution((uint)w, (uint)h, $"HUD1 {w}x{h}");
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type == LogType.Log || type == LogType.Warning) return;
            errors.Add(msg);
        }
        // a run longer than this is stopped, s
        static double mostS = 3000;
        static double stillG, stillR = -1;
        // the clock the waits count on: the real one, or the game's own where a gate runs the game on a fixed step
        static double NowS => EditorApplication.isPlaying && Time.captureDeltaTime > 0f ? Time.timeAsDouble : EditorApplication.timeSinceStartup;

        static void Tick()
        {
            int code = -1;
            try
            {
                Loop.EditorTools.GateInput.Tick();
                if (EditorApplication.timeSinceStartup - t0 > mostS) throw new Exception("timeout");
                // the Lead 1 Jan: a game whose time stands still (a question or a pause nobody answers) ends red in a minute, not at the time out
                if (EditorApplication.isPlaying) { double g = Time.timeAsDouble, r = EditorApplication.timeSinceStartup; if (g != stillG || stillR < 0) { stillG = g; stillR = r; } else if (r - stillR > 60.0) { stillR = -1; throw new Exception($"time stands still: the game's time has been {g:0.0} s for 60 s of real time (time scale {Time.timeScale})"); } } else stillR = -1;
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                if (jobs.Count == 0)
                {
                    Sheets();
                    code = fails.Count == 0 ? 0 : 1;
                }
            }
            catch (Exception e)
            {
                fails.Add("exception " + e);
                code = 1;
            }
            if (code < 0) return;
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            Log(code == 0 ? "GATE PASSED" : $"GATE FAILED ({fails.Count} lines)");
            foreach (var f in fails) Log("   FAIL " + f);
            File.WriteAllText(Out + file, log.ToString());
            EditorApplication.Exit(code);
        }
        // every run ends with this: a refused sheet is replaced by an older copy without a word on the screen, so its run proves nothing
        static void Sheets()
        {
            var refused = new List<string>();
            foreach (string n in Core.TableReader.Names)
            {
                var t = Core.TableReader.Get(n);
                if (t.Refused) refused.Add(t.Faults.Count > 0 ? t.Faults[0] : n);
            }
            Say(refused.Count == 0, $"no sheet is refused{(refused.Count > 0 ? ": " + string.Join("; ", refused) : "")}");
        }
        static IEnumerator Frames(int n)
        {
            int f = Time.frameCount + n;
            while (Time.frameCount < f) yield return null;
        }
        static IEnumerator Wait(double s)
        {
            double to = NowS + s;
            while (NowS < to) yield return null;
        }
        static IEnumerator Play(bool on)
        {
            EditorApplication.isPlaying = on;
            while (EditorApplication.isPlaying != on || EditorApplication.isPlayingOrWillChangePlaymode != on) yield return null;
            yield return on ? Frames(5) : Wait(1);
        }

        // ---- a picture of what is drawn over the world: a camera that sees nothing covers everything, so each lit point is a HUD, whoever draws it ----
        sealed class Lit
        {
            public int Count;
            public RectInt Box;
            public Texture2D Picture;
        }
        static Lit seen;
        static IEnumerator OverTheWorld()
        {
            var cover = new GameObject("HUD1 cover").AddComponent<Camera>();
            cover.cullingMask = 0;
            cover.clearFlags = CameraClearFlags.SolidColor;
            cover.backgroundColor = Color.black;
            cover.depth = 1000f;
            yield return Frames(3);
            yield return Shot();
            UnityEngine.Object.Destroy(cover.gameObject);
            int w = shot.width, h = shot.height, x0 = w, y0 = h, x1 = 0, y1 = 0, n = 0;
            var px = shot.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                if (Mathf.Max(px[i].r, Mathf.Max(px[i].g, px[i].b)) < 6) continue;
                int x = i % w, y = h - 1 - i / w;
                n++;
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                y0 = Mathf.Min(y0, y);
                y1 = Mathf.Max(y1, y);
            }
            seen = new Lit { Count = n, Box = n == 0 ? default : new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1), Picture = shot };
        }
        static Texture2D shot;
        static IEnumerator Shot()
        {
            shot = null;
            var by = new GameObject("HUD1 shot").AddComponent<HudShot>();
            by.Done = t => shot = t;
            int f = Time.frameCount;
            while (!shot)
            {
                if (Time.frameCount > f + 200) throw new Exception("no picture came");
                yield return null;
            }
            UnityEngine.Object.Destroy(by.gameObject);
        }
        static void Save(Texture2D t, string name) => File.WriteAllBytes(Out + name + ".png", t.EncodeToPNG());

        // ---- the test scene ----
        public static void Hud()
        {
            HudImport.MakeScene();
            Begin("hud_gate.txt", RunHud());
        }
        static GameHud H;
        static HudBench B;
        static void Find()
        {
            H = UnityEngine.Object.FindAnyObjectByType<GameHud>();
            B = UnityEngine.Object.FindAnyObjectByType<HudBench>();
        }
        static readonly string[] plates = { HudParts.BarPlate, HudParts.LifePlate, HudParts.InjectorPlate, HudParts.InjectorClockPlate, HudParts.GunPlate, HudParts.PromptPlate, HudParts.PromptHoldPlate, HudParts.FirePlate, HudParts.ClimbPlate };

        static IEnumerator RunHud()
        {
            yield return Play(true);
            Find();
            var look = H.look;
            Log("-- the importer");
            string again = HudImport.Import(HudImport.Positions);
            Say(again.Contains(" 0 parts placed anew") && again.Contains(" 0 not found"), "read a second time nothing moves, every layer is found: " + again.Trim());
            string broken = Path.Combine(Path.GetTempPath(), "hud1_broken.json");
            File.WriteAllText(broken, File.ReadAllText(HudImport.Positions).Replace("\"gun block metal\"", "\"gun [block metal\""));
            string lost = HudImport.Import(broken);
            Say(lost.Contains("2 not found: gun plate"), "a renamed layer is named, the rest is read: " + lost.Trim());
            var layers = HudImport.Read(HudImport.Positions, HudImport.Screen1);
            yield return Frames(3);

            Log("-- places, 1920 x 1080");
            Say(Screen.width == 1920 && Screen.height == 1080, $"the screen is {Screen.width} x {Screen.height}");
            float worst = 0f;
            string worstAt = "";
            int checkedN = 0;
            foreach (var p in look.parts)
            {
                if (string.IsNullOrEmpty(p.layer) || !H.OnScreen.Contains(p.name)) continue;
                // these change with their value
                if (p.name == HudParts.LifeRed || p.name == HudParts.Warm || p.name == HudParts.Frost || p.name == HudParts.ClimbFill || p.name == HudParts.PromptHold) continue;
                var l = layers.Find(x => x.name == p.layer);
                var want = HudImport.Want(p, l);
                var got = H.Drawn(p.name);
                float off = Mathf.Max(Vector2.Distance(want.min, got.min), Vector2.Distance(want.max, got.max));
                checkedN++;
                if (off <= worst) continue;
                worst = off;
                worstAt = p.name;
            }
            Say(checkedN > 20 && worst < 0.6f, $"{checkedN} parts are where the UI Designer has them, the farthest off by {worst:0.00} px ({worstAt})");
            Say(Mathf.Abs(H.Drawn(HudParts.LifeRed).width - 0.62f * 243f) < 1f, "the red is 62 % of its glass");
            for (int i = 0; i < 10; i++)
            {
                var last = layers.Find(x => x.name == "slot 10 shade");
                var f = new Rect(last.left - 1f - (9 - i) * 75f, last.top - 1f, last.width + 2f, last.height + 2f);
                var g = H.Pack.PlaceRect(i);
                if (Vector2.Distance(g.position, f.position) > 0.6f || Mathf.Abs(g.width - f.width) > 0.6f || H.Pack.DrawnOff(i) > 0.6f) Say(false, $"place {i + 1} of the bar: drawn or clicked at {g}, the layer at {f}");
            }
            var frost = H.Drawn(HudParts.Frost);
            Say(Mathf.Abs(frost.xMin - H.Drawn(HudParts.Warm).xMax) < 1f && Mathf.Abs(frost.xMax - H.Drawn(HudParts.WarmGlass).xMax) < 1f, "the frost fills what the warmth has left");
            Say(H.Pack.Inv.BarSlots == 10 && H.Pack.Inv.PackSlots == 30, "ten places on the bar, thirty in the pack; the bar's are in the layout's places");
            Say(H.Canvases(out int canvases), $"one canvas ({canvases})");

            Log("-- five screens");
            foreach (var s in new[] { new Vector2Int(1920, 1080), new Vector2Int(2560, 1080), new Vector2Int(1920, 1200), new Vector2Int(1440, 1080), new Vector2Int(1280, 720) })
            {
                Size(s.x, s.y);
                yield return Frames(12);
                Edges($"{s.x} x {s.y}");
                yield return Shot();
                Save(shot, $"all_{s.x}x{s.y}");
            }
            Size(1920, 1080);
            yield return Frames(12);

            Log("-- the pack");
            H.Pack.Show(true);
            yield return Frames(3);
            yield return Shot();
            Save(shot, "pack_open");
            Say(!H.OnScreen.Contains(HudParts.PromptPlate) && !H.OnScreen.Contains(HudParts.Aim) && !H.OnScreen.Contains(HudParts.ClimbPlate), "open, no prompt, aim mark or climb line behind it");
            Say(Enumerable.Range(0, 40).All(i => H.Pack.DrawnOff(i) < 0.6f), "forty places, each drawn where a click finds it");
            H.Pack.Press(Mouse(H.Pack.PlaceRect(0)), false);
            H.Pack.Press(Mouse(H.Pack.PlaceRect(25)), false);
            Say(H.Pack.Inv.Slots[25].Id == "stick" && H.Pack.Inv.Slots[0].Empty, "a stack goes from the bar to the pack by two clicks");
            H.Pack.Show(false);

            Log("-- each value alone: its own parts and no other");
            Say(H.OnScreen.Contains(HudParts.BarPlate), "the item bar has its plate");
            // the plate goes with the bar: from here there is neither
            H.Pack.Visible(false);
            B.Nothing();
            yield return Alone("nothing", () => { });
            yield return Alone("life", () => B.life = 0.5f, HudParts.LifePlate, HudParts.LifeGlass, HudParts.LifeRed, HudParts.Plus);
            yield return Alone("life at 0", () => B.life = 0f, HudParts.LifePlate, HudParts.LifeGlass, HudParts.Plus);
            yield return Alone("warm", () => B.warmth = 1f, HudParts.LifePlate, HudParts.WarmGlass, HudParts.Warm, HudParts.Flame);
            yield return Alone("no warmth", () => B.warmth = 0f, HudParts.LifePlate, HudParts.WarmGlass, HudParts.Frost, HudParts.Flame);
            yield return Alone("no warmth, with life: the frost is on both", () => { B.life = 0.8f; B.warmth = 0f; }, HudParts.LifePlate, HudParts.LifeGlass, HudParts.LifeRed, HudParts.LifeFrost, HudParts.Plus, HudParts.WarmGlass, HudParts.Frost, HudParts.Flame);
            yield return Alone("a tool with no rounds", () => B.gun = "Axe", HudParts.GunPlate, HudParts.GunName);
            yield return Alone("the last rounds", () => { B.gun = "Rifle"; B.rounds = 9; B.magazine = 45; }, HudParts.GunPlate, HudParts.GunPicture, HudParts.GunRounds);
            yield return Alone("spare magazines, a gun without a picture", () => { B.gun = "Pistol"; B.spare = 3; }, HudParts.GunPlate, HudParts.GunName, HudParts.GunMark, HudParts.GunSpare);
            yield return Alone("no injector left", () => B.injectors = 0, HudParts.InjectorPlate, HudParts.Injector, HudParts.InjectorCount);
            yield return Alone("climb line", () => B.climb = 0.2f, HudParts.ClimbPlate, HudParts.ClimbGlass, HudParts.ClimbFill);
            Say(Mathf.Abs(H.Drawn(HudParts.ClimbFill).yMax - look.Full(look.Of(HudParts.ClimbFill)).yMax) < 0.6f, "the line empties from its top");
            yield return Alone("out of breath", () => { B.climb = 0.1f; B.tired = true; }, HudParts.ClimbPlate, HudParts.ClimbGlass, HudParts.ClimbFill, HudParts.ClimbMark);
            var glass = H.Drawn(HudParts.ClimbGlass);
            Say(Mathf.Abs(H.Drawn(HudParts.ClimbMark).center.y - (glass.yMax - 0.3f * glass.height)) < 1f, "the mark stands where the breath is back, at 30 of 100");
            yield return Alone("a long prompt", () => { B.promptKey = "F"; B.promptWord = "hold to search the frozen soldier"; }, HudParts.PromptPlate, HudParts.PromptKey, HudParts.PromptWord);
            Say(H.Drawn(HudParts.PromptPlate).width > 300f, $"the plate goes on behind a long word ({H.Drawn(HudParts.PromptPlate).width:0} px)");
            yield return Alone("the fire's words", () => B.fireWords = "Will not last the night", HudParts.FirePlate, HudParts.FireWords);
            Say(H.Drawn(HudParts.FirePlate).width > H.Drawn(HudParts.FireWords).width, "their plate is as wide as they are");
            yield return Alone("aim", () => B.aim = true, HudParts.Aim);
            yield return Alone("message", () => B.message = "too heavy", HudParts.Message);

            Log("-- the gun block made double, the injector put in it, by the look alone");
            var block = look.Of(HudParts.GunPlate);
            var inj = look.Of(HudParts.InjectorPlate);
            Rect block0 = block.at, inj0 = inj.at;
            block.at = new Rect(1626f, 930f, 294f, 150f);
            inj.parent = HudParts.GunPlate;
            inj.with = HudWith.ShowsIt;
            inj.at = new Rect(10f, 40f, 60f, 60f);
            look.Touch();
            string[] tile = { HudParts.InjectorPlate, HudParts.Injector, HudParts.InjectorCount };
            yield return Alone("injector in the block, no gun", () => B.injectors = 2, tile.Append(HudParts.GunPlate).Append(HudParts.InjectorFeet).ToArray());
            var at = H.Drawn(HudParts.InjectorPlate);
            Say(Near(at, new Rect(1636f, 970f, 60f, 60f)) && Near(H.Drawn(HudParts.GunPlate), block.at), $"it is in the double block, {at}");
            block.at = new Rect(1526f, 930f, 294f, 150f);
            look.Touch();
            yield return Frames(3);
            Say(Near(H.Drawn(HudParts.InjectorPlate), new Rect(1536f, 970f, 60f, 60f)), "the block moves, and what is in it goes along");
            inj.with = HudWith.HidesWithIt;
            look.Touch();
            yield return Alone("the injector hidden with the block", () => B.injectors = 2);
            block.at = block0;
            inj.at = inj0;
            inj.parent = "";
            inj.with = HudWith.Alone;
            look.Touch();
            yield return Alone("the injector alone again", () => B.injectors = 2, tile);

            Log("-- the giver goes away");
            B.life = 1f;
            yield return Frames(3);
            bool was = H.OnScreen.Contains(HudParts.LifePlate);
            B.enabled = false;
            yield return Frames(3);
            Say(was && !H.OnScreen.Contains(HudParts.LifePlate), "nothing stays on the screen after its giver");
            var bar = look.Of(HudParts.BarPlate);
            bar.shown = false;
            yield return OverTheWorld();
            Say(seen.Count == 0, $"no value and no bar: {seen.Count} points of the screen are lit");
            bar.shown = true;
            B.enabled = true;

            Log("-- the look, changed in Play");
            var life = look.Of(HudParts.LifePlate);
            var had = life.at;
            life.at = new Rect(had.x + 50f, had.y, had.width, had.height);
            look.Touch();
            yield return Frames(3);
            Say(Mathf.Abs(H.Drawn(HudParts.LifePlate).x - had.x - 50f) < 0.6f, "a part moved in the asset moves at once");

            Log("-- a second HUD");
            int e0 = errors.Count;
            var two = new GameObject("a second HUD").AddComponent<GameHud>();
            two.look = look;
            yield return Frames(3);
            Say(!two.enabled && errors.Count == e0 + 1, "it goes off at once and says so");
            if (errors.Count > e0) errors.RemoveAt(e0);
            UnityEngine.Object.Destroy(two.gameObject);
            yield return Frames(2);

            Log("-- a second Play");
            yield return Play(false);
            yield return Play(true);
            Find();
            Say(Mathf.Abs(H.Drawn(HudParts.LifePlate).x - had.x - 50f) < 0.6f, "the part is still where it was moved to");
            life = H.look.Of(HudParts.LifePlate);
            life.at = had;
            H.look.Touch();
            Say(H.Canvases(out canvases), "one canvas again");
            UnityEngine.Object.FindAnyObjectByType<Camera>().backgroundColor = new Color(0.03f, 0.04f, 0.06f);
            yield return Frames(4);
            yield return Shot();
            Save(shot, "all_dark");
            yield return RunTop();
            yield return Play(false);
            EditorUtility.SetDirty(HudImport.Look());
            AssetDatabase.SaveAssets();
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
        static bool Near(Rect a, Rect b) => Vector2.Distance(a.min, b.min) < 0.6f && Vector2.Distance(a.max, b.max) < 0.6f;
        static Vector2 Mouse(Rect r) => new Vector2(r.center.x, Screen.height - r.center.y);
        static IEnumerator Alone(string what, Action set, params string[] want)
        {
            B.Nothing();
            set();
            yield return Frames(3);
            var on = H.OnScreen.ToList();
            var more = on.Except(want).ToList();
            var less = want.Except(on).ToList();
            Say(more.Count == 0 && less.Count == 0, $"{what}: {on.Count} parts{(more.Count > 0 ? ", too many: " + string.Join(", ", more) : "")}{(less.Count > 0 ? ", missing: " + string.Join(", ", less) : "")}");
        }
        static void Edges(string screen)
        {
            float u = Screen.height / 1080f;
            var bar = H.Drawn(HudParts.BarPlate);
            var gun = H.Drawn(HudParts.GunPlate);
            Say(Mathf.Abs(bar.yMax - Screen.height) < 0.6f && Mathf.Abs(bar.center.x - Screen.width * 0.5f) < 2f * u, $"{screen}: the item bar is on the bottom edge ({Screen.height - bar.yMax:0.0} px), in the middle");
            Say(Mathf.Abs(gun.xMax - Screen.width) < 0.6f && Mathf.Abs(gun.yMax - Screen.height) < 0.6f, $"{screen}: the gun block is in its corner");
            Say(Mathf.Abs(H.Drawn(HudParts.LifePlate).xMin) < 0.6f, $"{screen}: life is on the left edge");
            foreach (var n in H.OnScreen)
            {
                var r = H.Drawn(n);
                if (r.xMin < -0.6f || r.yMin < -0.6f || r.xMax > Screen.width + 0.6f || r.yMax > Screen.height + 0.6f) Say(false, $"{screen}: '{n}' leaves the screen: {r}");
            }
            for (int a = 0; a < plates.Length; a++)
                for (int b = a + 1; b < plates.Length; b++)
                {
                    Rect p = H.Drawn(plates[a]), q = H.Drawn(plates[b]);
                    float x = Mathf.Min(p.xMax, q.xMax) - Mathf.Max(p.xMin, q.xMin), y = Mathf.Min(p.yMax, q.yMax) - Mathf.Max(p.yMin, q.yMin);
                    if (x > 1.5f && y > 1.5f) Say(false, $"{screen}: '{plates[a]}' lies on '{plates[b]}', {x:0} x {y:0} px");
                }
        }
    }
}
