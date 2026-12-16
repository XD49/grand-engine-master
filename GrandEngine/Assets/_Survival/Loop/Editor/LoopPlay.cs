using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // LOOP play-through (Lead 12-17): the bot plays tier 0 (a burnt tree broken by hand, its pieces picked up, fed to the fire) then
    // tier 1 (a cobble, flakes off an edge rock, sticks, the axe made BY HAND in the pack, a thin dead tree felled with it) through the
    // real input path only: a virtual keyboard and mouse (GateInput): the cursor locked by a left click, the camera turned by mouse delta,
    // walking by W, every action by its key or button, the pack's list clicked at its screen point. No Face, no teleport, no gate hooks.
    // Run WINDOWED (the cursor lock is real only there): Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlayClip
    // It records one continuous mp4 (30 fps, 1280x720) to reports/loop/clip/ (not committed) and logs LOOPC ok / NOT lines.
    public static partial class LoopTools
    {
        public static string ClipPath => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/clip/loop_tier0_tier1.mp4"));

        public static void PlayClip()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(PlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator Look(Vector3 at, float tol = 1.0f) => GateInput.LookAt(O.Valley.Camera, at, tol, 180);
        static IEnumerator Walk(Vector3 to, float within, float maxS = 150f) { var w = GateInput.WalkTo(O.Valley.Camera, O.Valley.Player.transform, to, within, maxS); while (w.MoveNext()) { Warm(); yield return w.Current; } }
        static Vector3 Mid(WoodPiece p) => (p.A + p.B) * 0.5f;
        static Vector3 Stop(Vector3 target, float m) { var pl = O.Valley.Player.transform.position; var d = Flat(pl - target); d = d.sqrMagnitude > 1e-4f ? d.normalized : Vector3.back; var s = target + d * m; s.y = O.Valley.Ground.SurfaceHeight(s.x, s.z); return s; }

        static IEnumerator PlayRun()
        {
            float t = Time.time; while ((L == null || L.Burnt.Count == 0 || W == null || !W.Ready || N == null || K == null || K.Stream == null) && Time.time - t < 60f) yield return null;
            if (L == null || L.Burnt.Count == 0) { fails.Add("no burnt trees planted"); Done(); yield break; }
            var loop = L; var ns = N; var rig = W; var inv = I; var k = K; var o = O; var axe = rig.GetComponent<WoodAxe>(); var fire = ns.Camp;
            var pl = o.Valley.Player.transform; var cam = o.Valley.Camera;
            Time.captureFramerate = 30;
            yield return Seconds(1.5f);
            var rec = new GameObject("LOOP clip recorder").AddComponent<ClipRecorder>(); rec.Begin(ClipPath, 1280, 720, 30);
            GateInput.Begin(); yield return null; yield return null;
            Debug.Log($"LOOPC play: focused {Application.isFocused}, cursor {Cursor.lockState}, keyboard {Keyboard.current?.name}, mouse {Mouse.current?.name}");

            // the cursor: a left click in the game view locks it (WalkerInput), the same press that starts a hold
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"a left click locks the cursor (lockState {Cursor.lockState}, focused {Application.isFocused})");
            float yaw0 = cam.Yaw; GateInput.MoveDelta(new Vector2(60f, 0f)); yield return null; yield return null; yield return null;
            Check(Mathf.Abs(Mathf.DeltaAngle(yaw0, cam.Yaw)) > 1f, $"the mouse turns the camera (yaw {yaw0:0.0} -> {cam.Yaw:0.0})");

            // ---------------- TIER 0: hands only ----------------
            // 1. walk to the nearest burnt tree, look at it, hold the left mouse till it comes down
            WoodAxe.Standing bt = null; foreach (var b in loop.Burnt) if (!b.Falling && (bt == null || Flat(b.At - fire).magnitude < Flat(bt.At - fire).magnitude)) bt = b;
            float barkR = bt.ButtCm * 0.005f;
            yield return Walk(Stop(bt.At, 1.4f + barkR), 0.35f);
            yield return Look(bt.At + Vector3.up * 1.2f);
            int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            int felled0 = loop.BurntFelled; float th = Time.time;
            GateInput.Mouse(true);
            while (loop.BurntFelled == felled0 && Time.time - th < 120f) { Warm(); yield return null; }
            GateInput.Mouse(false); yield return null;
            Check(loop.BurntFelled > felled0, $"tier 0: the burnt tree broken by hand by holding the left mouse on it: {loop.StrikesAll} strikes, {Time.time - th:0} s");
            yield return Seconds(3f);
            // 2. pick up its pieces: walk to each, look at it, F
            var bits = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (p.Id > maxId && !p.Held && p.Kind != "twig") bits.Add(p);
            bits.Sort((a, b) => Flat(Mid(a) - pl.position).magnitude.CompareTo(Flat(Mid(b) - pl.position).magnitude));
            int took = 0, stored0 = inv.Inv.Total, hands0 = rig.Hands.Count;
            foreach (var p in bits)
            {
                if (took >= 4) break; if (!rig.W.Pieces.Contains(p) || p.Held) continue;
                yield return Walk(Stop(Mid(p), 0.9f), 0.3f, 30f); yield return Look(Mid(p));
                int before = inv.Inv.Total + rig.Hands.Count; yield return GateInput.Tap(Key.F); yield return null;
                if (inv.Inv.Total + rig.Hands.Count > before) took++;
            }
            Check(took >= 2, $"tier 0: picked up {took} pieces of it by F (inventory {stored0} -> {inv.Inv.Total}, arms {hands0} -> {rig.Hands.Count})");
            // 3. to the fire: what the arms hold, then each bar piece, onto it by hold Q (the help says which Q first)
            yield return Walk(Stop(fire, 1.4f), 0.35f);
            yield return Look(fire + Vector3.up * 0.1f, 0.8f);
            float kw0 = ns.CampKw(); int fed = 0; string hintSeen = "";
            for (int round = 0; round < 8; round++)
            {
                if (rig.Hands.Count == 0)
                {
                    int place = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Things[inv.Inv.Slots[i].Count - 1] is WoodPiece) { place = i; break; }
                    if (place < 0) break;
                    if (inv.Inv.Selected != place) yield return GateInput.Tap(GateInput.Digit(place));
                    float w0 = Time.time; while (rig.Live == null && Time.time - w0 < 3f) yield return null;
                    if (rig.Live == null) break;
                }
                yield return Look(fire + Vector3.up * 0.1f, 0.8f); yield return Seconds(0.3f);
                hintSeen = loop.QHint; int n0 = rig.Hands.Count;
                yield return GateInput.HoldFor(Key.Q, 0.8f); yield return Seconds(0.4f);
                if (hintSeen.Contains("on the fire") && rig.Hands.Count < n0) fed += n0 - rig.Hands.Count;
            }
            if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); // hands empty
            yield return Seconds(12f);
            float kw1 = ns.CampKw();
            Check(fed >= 2 && kw1 > kw0, $"tier 0: fed {fed} pieces by hold Q (the help said \"{hintSeen}\" before the press): the fire {kw0:0.0} -> {kw1:0.0} kW");

            // ---------------- TIER 1: stones, the axe by hand, a thin dead tree ----------------
            var items = k.Items;
            ItemThing Nearest(string id) { ItemThing b = null; float bd = float.MaxValue; foreach (var it in items.ByHand) if (it && it.Id == id) { float d = Flat(it.transform.position - pl.position).magnitude; if (d < bd) { bd = d; b = it; } } return b; }
            var ls = k.settings;
            // 4. a cobble
            var cob = Nearest("cobble"); float tw = Time.time;
            yield return Walk(Stop(cob.transform.position, 0.9f), 0.3f);
            yield return Look(cob.transform.position); yield return GateInput.Tap(Key.F); yield return null;
            Check(inv.Inv.CountOf("cobble") >= 1, $"tier 1: walked {Time.time - tw:0} s to the stones, F on a cobble: cobbles {inv.Inv.CountOf("cobble")}");
            // 5. flakes off an edge rock
            var rock = Nearest("edge_rock");
            yield return Walk(Stop(rock.transform.position, 1.1f), 0.3f); yield return Look(rock.transform.position);
            for (int i = 0; i < ls.flakesPerRock; i++) { yield return GateInput.Tap(Key.F); yield return Seconds(0.3f); }
            Check(inv.Inv.CountOf("flake") >= ls.axeFlakes, $"tier 1: F on the edge rock with the cobble: flakes {inv.Inv.CountOf("flake")}");
            // 6. sticks for the axe: the nearest lying sticks (the scatter), F
            for (int tries = 0; tries < 8 && inv.Inv.CountOf("stick") < ls.axeSticks; tries++)
            {
                WoodPiece s = null; float sd = float.MaxValue;
                foreach (var p in rig.W.Pieces) if (p.Kind == "stick" && !p.Held) { float d = Flat(Mid(p) - pl.position).magnitude; if (d < sd && Flat(Mid(p) - fire).magnitude > 3f) { sd = d; s = p; } }
                if (s == null) break;
                yield return Walk(Stop(Mid(s), 0.9f), 0.3f, 40f); yield return Look(Mid(s)); yield return GateInput.Tap(Key.F); yield return null;
            }
            Check(inv.Inv.CountOf("stick") >= ls.axeSticks, $"tier 1: sticks from the ground by F: {inv.Inv.CountOf("stick")} (the axe needs {ls.axeSticks})");
            // 7. B: the pack; click the axe line of BY HAND; B again
            yield return GateInput.Tap(Key.B); yield return Seconds(0.3f);
            var row = inv.ByHandRect(0); bool packOpen = inv.PackShown;
            if (row) yield return GateInput.ClickOn(row, null);
            yield return Seconds(0.5f);
            int axeAt = -1; for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") { axeAt = i; break; }
            Check(packOpen && axeAt >= 0 && ns.Has("axe"), $"tier 1: B opens the pack ({packOpen}), a click on BY HAND: the axe makes it: bar place {axeAt + 1}");
            yield return GateInput.Tap(Key.B); yield return Seconds(0.3f);
            if (!CursorGate.Locked) { yield return GateInput.Click(); yield return null; }
            Check(!inv.PackShown && CursorGate.Locked, $"tier 1: B closes the pack, the cursor locked again ({Cursor.lockState})");
            // 8. the axe in the hand by its bar key; a thin dead tree felled by holding the left mouse on it
            if (axeAt >= 0 && axeAt < inv.Inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.5f); }
            Check(k.AxeInHand, $"tier 1: the axe's bar key: the axe in the hand");
            WoodAxe.Standing thin = null; foreach (var tr in axe.Trees) if (!tr.Burnt && !tr.Falling && (thin == null || Flat(tr.At - pl.position).magnitude + tr.ButtCm * 0.05f < Flat(thin.At - pl.position).magnitude + thin.ButtCm * 0.05f) && tr.ButtCm < 16f) thin = tr;
            if (thin != null)
            {
                yield return Walk(Stop(thin.At, 1.0f + thin.ButtCm * 0.005f), 0.3f); yield return Look(thin.At + Vector3.up * 1.0f);
                float tc = Time.time; GateInput.Mouse(true);
                while (!thin.Falling && Time.time - tc < 120f) { Warm(); yield return null; }
                GateInput.Mouse(false);
                Check(thin.Falling, $"tier 1: a thin dead tree ({thin.ButtCm:0} cm) felled with the axe by holding the left mouse: {thin.Swings} swings, {Time.time - tc:0} s");
                yield return Seconds(4f);
            }
            else fails.Add("tier 1: no thin dead tree");
            if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected));
            // the shake, frame by frame (Lead 12-17): sticks off the ground by F, then from the bar one Q put-down and one G throw, 30 frames each
            for (int tries = 0; tries < 10 && inv.Inv.CountOf("stick") < 3; tries++)
            {
                WoodPiece s = null; float sd = float.MaxValue;
                foreach (var p in rig.W.Pieces) if (p.Kind == "stick" && !p.Held) { float d = Flat(Mid(p) - pl.position).magnitude; if (d < sd) { sd = d; s = p; } }
                if (s == null) break;
                yield return Walk(Stop(Mid(s), 0.9f), 0.3f, 40f); yield return Look(Mid(s)); yield return GateInput.Tap(Key.F); yield return null;
            }
            int sp0 = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "stick") { sp0 = i; break; }
            if (sp0 >= 0 && inv.Inv.Slots[sp0].Count >= 2)
            {
                yield return Look(pl.position + pl.forward * 6f + Vector3.up * 1.2f, 2f); // the horizon in the view
                yield return GateInput.Tap(GateInput.Digit(sp0)); float w1 = Time.time; while (rig.Live == null && Time.time - w1 < 3f) yield return null; yield return Seconds(1f);
                foreach (var key in new[] { Key.Q, Key.G })
                {
                    float w2 = Time.time; while (rig.Live == null && Time.time - w2 < 3f) yield return null; yield return Seconds(0.8f);
                    var by = pl.position.y; rec.Burst(key == Key.Q ? "shake_Q_put_down_from_bar_30frames" : "shake_G_throw_from_bar_30frames");
                    GateInput.Hold(key, true); yield return null; yield return null; GateInput.Hold(key, false);
                    float bodyMax = 0f; while (rec.BurstBusy) { bodyMax = Mathf.Max(bodyMax, Mathf.Abs(pl.position.y - by)); yield return null; }
                    Check(bodyMax < 0.01f, $"the {(key == Key.Q ? "Q put-down" : "G throw")} from the bar on the 30-frame sheet: the body moved {bodyMax * 100f:0.0} cm up/down");
                }
                if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected));
            }
            else Check(false, $"the shake sheets: sticks on the bar for Q and G ({(sp0 >= 0 ? inv.Inv.Slots[sp0].Count : 0)})");
            yield return Look(fire + Vector3.up * 0.5f, 2f); yield return Seconds(2f);
            float secs = rec.Seconds; rec.End(); Object.Destroy(rec.gameObject);
            Debug.Log($"LOOPC clip: {ClipPath} ({secs:0} s, {new FileInfo(ClipPath).Length / 1048576f:0.0} MB)");
            GateInput.End(); Time.captureFramerate = 0;
            Done();
        }
    }

    // one continuous mp4 of the game view (with its overlay UI) at the end of each frame
    public sealed class ClipRecorder : MonoBehaviour
    {
        MediaEncoder enc; RenderTexture full, small; Texture2D tex; int w, h; bool on; int frames; float fps;
        // Lead 12-17: contact sheets (a frame every contactEvery frames, 480 px wide, 5x5) and bursts (n frames in a row, 640 px, 6x5)
        public int contactEvery = 90; string sheetDir; Sheet contact; int contactN; Sheet burst; string burstName; int burstLeft;
        public readonly List<string> Saved = new List<string>();
        sealed class Sheet { public Texture2D T; public RenderTexture R; public int Cols, Rows, W, H, N; }
        static Sheet NewSheet(int cols, int rows, int tw, int th) => new Sheet { Cols = cols, Rows = rows, W = tw, H = th, T = new Texture2D(cols * tw, rows * th, TextureFormat.RGB24, false), R = new RenderTexture(tw, th, 0, RenderTextureFormat.ARGB32) };
        void Put(Sheet sh, RenderTexture src)
        {
            Graphics.Blit(src, sh.R); var prev = RenderTexture.active; RenderTexture.active = sh.R;
            int c = sh.N % sh.Cols, r = sh.N / sh.Cols; sh.T.ReadPixels(new Rect(0, 0, sh.W, sh.H), c * sh.W, (sh.Rows - 1 - r) * sh.H, false); RenderTexture.active = prev; sh.N++;
        }
        void Save(Sheet sh, string name)
        {
            if (sh == null || sh.N == 0) return;
            // the empty tiles stay black
            sh.T.Apply(false); var path = Path.Combine(sheetDir, name + ".png"); File.WriteAllBytes(path, sh.T.EncodeToPNG()); Saved.Add(path); Debug.Log($"LOOPC sheet: {path} ({sh.N} frames)");
        }
        public void Burst(string name, int n = 30) { burstName = name; burstLeft = n; burst = NewSheet(6, 5, 640, 360); var black = new Color32[burst.T.width * burst.T.height]; burst.T.SetPixels32(black); }
        public bool BurstBusy => burstLeft > 0;
        public float Seconds => frames / Mathf.Max(1f, fps);
        public void Begin(string path, int width, int height, int rate)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)); if (File.Exists(path)) File.Delete(path);
            w = width; h = height; fps = rate;
            var a = new VideoTrackAttributes { frameRate = new MediaRational(rate), width = (uint)w, height = (uint)h, includeAlpha = false, bitRateMode = VideoBitrateMode.High };
            enc = new MediaEncoder(path, a); small = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32); tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            sheetDir = Path.GetDirectoryName(path); contact = null; contactN = 0;
            on = true; StartCoroutine(Grab());
        }
        IEnumerator Grab()
        {
            var eof = new WaitForEndOfFrame();
            while (on)
            {
                yield return eof; if (!on) break;
                int sw = Mathf.Max(2, Screen.width), sh = Mathf.Max(2, Screen.height);
                if (!full || full.width != sw || full.height != sh) { if (full) full.Release(); full = new RenderTexture(sw, sh, 0, RenderTextureFormat.ARGB32); }
                ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
                // the capture is upside down on D3D: flipped back in the blit
                if (SystemInfo.graphicsUVStartsAtTop) Graphics.Blit(full, small, new Vector2(1f, -1f), new Vector2(0f, 1f)); else Graphics.Blit(full, small);
                var prev = RenderTexture.active; RenderTexture.active = small; tex.ReadPixels(new Rect(0, 0, w, h), 0, 0, false); tex.Apply(false); RenderTexture.active = prev;
                enc.AddFrame(tex); frames++;
                if ((frames - 1) % contactEvery == 0)
                {
                    if (contact == null) { contact = NewSheet(5, 5, 480, 270); contact.T.SetPixels32(new Color32[contact.T.width * contact.T.height]); }
                    Put(contact, small); if (contact.N == 25) { Save(contact, $"contact_{++contactN:00}_every3s"); contact = null; }
                }
                if (burstLeft > 0) { Put(burst, small); if (--burstLeft == 0) { Save(burst, burstName); burst = null; } }
                if (frames == 30) File.WriteAllBytes(Path.ChangeExtension(LoopTools.ClipPath, ".frame30.png"), tex.EncodeToPNG());
            }
        }
        public void End() { if (on && contact != null) { Save(contact, $"contact_{++contactN:00}_every3s"); contact = null; } on = false; if (enc != null) { enc.Dispose(); enc = null; } if (full) full.Release(); if (small) small.Release(); }
        void OnDestroy() => End();
    }
}
