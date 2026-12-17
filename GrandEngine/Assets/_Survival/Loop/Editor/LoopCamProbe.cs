using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Fire;
using GE.Survival.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // CAM-CLIP gate (director 12-17, Lead's order), Survival_Loop, real input only (GateInput):
    //   the director's repro first (night, flashlight, a dragged thin tree / the axe in hand, up to a standing tree, the view swept);
    //   then by day: through the thin-tree stand, back against a big trunk, a rock, a steep bank, a tree dragged, a round carried,
    //   straight down at the fire. Every frame: the camera's offset from the body in the view's own frame (turns do not count) must
    //   not jump over jumpM; never inside the body; never under the snow. A 3x3 sheet of the tight spots (reports/camclip/).
    // WINDOWED: Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.CamProbe
    public static partial class LoopTools
    {
        const float JumpM = 0.10f;
        public static void CamProbe()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            if (st == null) { Debug.LogError("CAMP: LoopSceneTools not found"); EditorApplication.Exit(1); return; }
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(CamProbeRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static string PathOf(Transform t) { var sb = new StringBuilder(); int n = 0; while (t && n < 4) { sb.Insert(0, "/" + t.name); t = t.parent; n++; } return sb.ToString(); }

        // ---- the per-frame watch ----
        sealed class Worst { public float V; public string Note = "-"; public void Put(float v, string n) { if (v > V) { V = v; Note = n; } } }
        static readonly Dictionary<string, Worst> jumpBy = new Dictionary<string, Worst>();
        static Worst viewWorst = new Worst(), bodyWorst = new Worst(), snowWorst = new Worst(); static int jumpsOver, insideBody, underSnow, framesSeen;
        static float minAxis = 99f, minSnow = 99f;
        static float lastDist, lastBoom, lastRise, lastSide; static int lastFrame = -9; static Worst headWorst = new Worst();
        static void Watch(string phase, WoodAxe.Standing tree)
        {
            var fc = O.Valley.Camera; var pl = O.Valley.Player; var c = fc.transform.position; var body = pl.transform.position;
            // the camera's distance from the head (the boom's own up), frame to frame: turns do not count, only the boom giving way or letting out
            float dist = (c - (body + Vector3.up * (fc.Boom != null ? fc.Boom.up : fc.Settings.up))).magnitude;
            // the jump: what the clip itself moves the camera by in a frame (the boom, the rise, the side), not the calm boom's travel with the pitch
            bool next = Time.frameCount == lastFrame + 1;
            float jump = next ? Mathf.Max(Mathf.Abs(fc.DistNow - lastBoom), Mathf.Max(Mathf.Abs(fc.RiseNow - lastRise), Mathf.Abs(fc.SideM - lastSide))) : 0f;
            if (next) headWorst.Put(Mathf.Abs(dist - lastDist), phase);
            lastDist = dist; lastBoom = fc.DistNow; lastRise = fc.RiseNow; lastSide = fc.SideM; lastFrame = Time.frameCount; framesSeen++;
            float h = pl.Settings != null ? pl.Settings.height : 1.8f, r = pl.Settings != null ? pl.Settings.radius : 0.3f;
            var a0 = body + Vector3.up * r; var a1 = body + Vector3.up * Mathf.Max(r, h - r); var ab = a1 - a0; float tt = Mathf.Clamp01(Vector3.Dot(c - a0, ab) / ab.sqrMagnitude); float axis = (c - (a0 + ab * tt)).magnitude;
            float top = fc.SnowTop != null ? fc.SnowTop(c.x, c.z) : O.Valley.Ground.SurfaceHeight(c.x, c.z); float above = c.y - top;
            float vx = float.NaN; if (tree != null) { var vp = fc.Cam.WorldToViewportPoint(tree.At + Vector3.up * 1.2f); vx = vp.x; }
            var axe = W.GetComponent<WoodAxe>(); var hit = fc.LastHit; fc.LastHit = null;
            string line = $"CAMP {phase} f{Time.frameCount} dist {dist:0.000} jump {jump:0.000} boom {fc.DistNow:0.00}/{fc.WantDist:0.00} rise {fc.RiseNow:0.00} orbit {fc.OrbitNow:0.0} axis {axis:0.00} snow+{above:0.00} near {fc.NearDrawn:0.000} faded {fc.Faded} yaw {fc.Yaw:0.0} pitch {fc.Pitch:0.0}" +
                          (tree != null ? $" treeX {vx:0.000}" : "") + $" lastHit {(hit ? PathOf(hit.transform) : "-")} onTree {(axe && axe.OnTree != null ? axe.OnTree.Name : "-")} dragged {(W.Dragged != null ? W.Dragged.Name : "-")} hands {W.Hands.Count}";
            Debug.Log(line);
            if (!jumpBy.TryGetValue(phase, out var w)) jumpBy[phase] = w = new Worst(); w.Put(jump, line);
            if (jump > JumpM) jumpsOver++;
            if (axis < r) insideBody++; minAxis = Mathf.Min(minAxis, axis);
            if (above < 0f) underSnow++; minSnow = Mathf.Min(minSnow, above);
        }
        static float lastVx = float.NaN;
        static IEnumerator Watched(string phase, WoodAxe.Standing tree, float s, System.Func<float, Vector2> mouse, Key hold = Key.None)
        {
            var fc = O.Valley.Camera; float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens); float t0p = Time.time; lastVx = float.NaN;
            if (hold != Key.None) GateInput.Hold(hold, true);
            while (Time.time - t0p < s)
            {
                float u = (Time.time - t0p) / s; GateInput.MoveDelta(mouse(u) / sens);
                yield return null; Watch(phase, tree);
                if (tree != null) { var vp = fc.Cam.WorldToViewportPoint(tree.At + Vector3.up * 1.2f); if (!float.IsNaN(lastVx) && vp.z > 0f) viewWorst.Put(Mathf.Abs(vp.x - lastVx), phase); lastVx = vp.x; }
            }
            if (hold != Key.None) GateInput.Hold(hold, false);
            for (int i = 0; i < 3; i++) { yield return null; Watch(phase, tree); }
        }
        // walk and look with the watch on
        static IEnumerator WalkW(string phase, Vector3 to, float within, float maxS = 90f) { var w = Walk(to, within, maxS); while (w.MoveNext()) { yield return w.Current; Watch(phase, null); } }
        static IEnumerator LookW(string phase, Vector3 at) { var w = Look(at); while (w.MoveNext()) { yield return w.Current; Watch(phase, null); } }
        static IEnumerator FaceAway(string phase, Vector3 from) { var pl = O.Valley.Player.transform.position; var away = pl + Flat(pl - from).normalized * 6f + Vector3.up * 1.4f; yield return LookW(phase, away); }

        // ---- the 3x3 sheet of the tight spots ----
        static Texture2D sheet; static int sheetN; static readonly List<string> sheetNames = new List<string>();
        static IEnumerator Snap(string name)
        {
            yield return null;
            const int tw = 640, th = 360; if (sheet == null) { sheet = new Texture2D(tw * 3, th * 3, TextureFormat.RGB24, false); var black = new Color32[sheet.width * sheet.height]; sheet.SetPixels32(black); }
            var cam = O.Valley.Camera.Cam; var small = RenderTexture.GetTemporary(tw, th, 24); var old = cam.targetTexture; cam.targetTexture = small; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = small;
            int c = sheetN % 3, r = sheetN / 3; if (sheetN < 9) sheet.ReadPixels(new Rect(0, 0, tw, th), c * tw, (2 - r) * th, false);
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(small); sheetN++; sheetNames.Add(name);
            Debug.Log($"CAMP sheet tile {sheetN}: {name}");
        }
        // a whole still from the play camera (1280 x 720), for the before / after of the fade
        static void Still(string name)
        {
            var cam = O.Valley.Camera.Cam; const int w = 1280, h = 720; var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/camclip")); Directory.CreateDirectory(dir);
            var p = Path.Combine(dir, name + ".png"); File.WriteAllBytes(p, t.EncodeToPNG()); Object.DestroyImmediate(t); Debug.Log($"CAMP still: {p}");
        }
        static void SaveSheet()
        {
            if (sheet == null) return; sheet.Apply(false);
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/camclip")); Directory.CreateDirectory(dir);
            var p = Path.Combine(dir, "camclip_tight_spots.png"); File.WriteAllBytes(p, sheet.EncodeToPNG());
            Debug.Log($"CAMP sheet: {p} (row by row: {string.Join(" | ", sheetNames)})");
        }

        static IEnumerator CamProbeRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || I == null || I.Inv == null || L == null) && Time.time - t < 120f) yield return null;
            var rig = W; var o = O; var inv = I; var ls = L.settings; var axe = rig.GetComponent<WoodAxe>(); var pl = o.Valley.Player.transform; var fire = N.Camp; var g = o.Valley.Ground;
            Time.captureFramerate = 30; ls.runEndsWhenFireDies = false;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var fc = o.Valley.Camera;
            Debug.Log($"CAMP camera: clip {(fc.Clip != null ? "on" : "OFF")}, snow top {(fc.SnowTop != null ? "on" : "OFF")}, near {fc.Clip?.nearM:0.000} (drawn) far {fc.Cam.farClipPlane:0} fov {fc.Cam.fieldOfView:0} castRadius {fc.Settings.castRadius} boom {(fc.Boom != null ? $"up {fc.Boom.up:0.00} back {fc.Boom.back:0.00} right {fc.Boom.right:0.00}" : "none")} seeThrough {(fc.SeeThrough != null)}, dither shader {(Shader.Find("GE/Survival/CamDither") ? "found" : "MISSING")}");
            Check(fc.Clip != null && fc.SnowTop != null, "CAM-CLIP and the snow top are on in Survival_Loop");

            // ================= the director's repro: night, flashlight, a dragged thin tree / the axe, at a standing tree =================
            var ds = o.DaySettings.clock; o.Clock.Set(DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f); o.Clock.Paused = true; yield return Seconds(1f);
            yield return GateInput.Tap(Key.J); yield return Frames(5);
            WoodAxe.Standing tree = null; float bd = float.MaxValue;
            foreach (var s in axe.Trees) { if (s.Falling || !s.Go) continue; float d = Flat(s.At - fire).magnitude; if (d > 4f && d < bd) { bd = d; tree = s; } }
            if (tree == null) { Check(false, "a standing tree near the camp"); Done(); yield break; }
            Debug.Log($"CAMP the repro tree: {tree.Name} at {Flat(tree.At - fire).magnitude:0.0} m from the fire, butt {tree.ButtCm:0} cm");
            WoodPiece thin = null; foreach (var p in rig.W.Pieces) if (p.Name == "thin tree" && (thin == null || p.Len > thin.Len)) thin = p;
            if (thin != null)
            {
                yield return TakeEnd(thin, Flat(thin.A - pl.position).magnitude < Flat(thin.B - pl.position).magnitude);
                Debug.Log($"CAMP repro A: dragging {(rig.Dragged != null ? rig.Dragged.Name : "nothing")}");
                yield return WalkW("A-to", Stop(tree.At, 2.6f), 0.3f, 120f); yield return LookW("A-look", tree.At + Vector3.up * 1.2f);
                yield return Watched("A-walkin", tree, 2.0f, u => Vector2.zero, Key.W);
                yield return LookW("A-look", tree.At + Vector3.up * 1.2f);
                yield return Watched("A-sweep", tree, 4.0f, u => new Vector2(Mathf.Cos(u * Mathf.PI * 4f) * 0.8f, 0f));
                if (rig.Dragged != null) yield return GateInput.Tap(Key.F); yield return Frames(5);
            }
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", ls.axeDurability));
            int at = AxePlace(); if (at >= 0 && at < 10) yield return GateInput.Tap(GateInput.Digit(at)); yield return Seconds(0.8f);
            yield return WalkW("B-to", Stop(tree.At, 2.8f), 0.3f, 120f); yield return LookW("B-look", tree.At + Vector3.up * 1.2f);
            yield return Watched("B-walkin", tree, 2.0f, u => Vector2.zero, Key.W);
            yield return LookW("B-look", tree.At + Vector3.up * 1.0f);
            yield return Watched("B-sweep", tree, 4.0f, u => new Vector2(Mathf.Cos(u * Mathf.PI * 4f) * 0.8f, 0f));
            var side = Quaternion.Euler(0f, 90f, 0f) * Flat(pl.position - tree.At).normalized; var round = tree.At + (Flat(pl.position - tree.At).normalized + side).normalized * 0.9f; round.y = g.SurfaceHeight(round.x, round.z);
            yield return WalkW("B-to", round, 0.25f, 60f); yield return LookW("B-look", tree.At + Vector3.up * 1.0f);
            yield return Watched("B-close", tree, 4.0f, u => new Vector2(Mathf.Cos(u * Mathf.PI * 4f) * 1.0f, 0f));
            yield return Snap("night: the axe at a standing tree, close");
            float reproView = viewWorst.V;
            Check(reproView < 0.02f, $"the repro: the tree moves at most {reproView:0.000} of the screen's width in a frame ({viewWorst.Note}) while the view is swept at it (was 0.029 before CAM-CLIP)");
            // put the axe away (hands free for the rest)
            if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Frames(10);

            // ================= by day: the tight spots =================
            float noon = 0f, best = -1f; for (float x = 0f; x < DayClock.DayS(ds); x += 10f) if (DayClock.Daylight(ds, x) > best) { best = DayClock.Daylight(ds, x); noon = x; }
            o.Clock.Set(noon); yield return Seconds(1f);

            // 1. through the thin-tree stand: the three thin trees nearest one another, walked between
            var thins = new List<WoodAxe.Standing>(); foreach (var s in axe.Trees) if (!s.Falling && s.Go && s.ButtCm < 25f) thins.Add(s);
            WoodAxe.Standing a0 = null, a1 = null; float bp = float.MaxValue;
            foreach (var x1 in thins) foreach (var x2 in thins) { if (x1 == x2) continue; float d = Flat(x1.At - x2.At).magnitude + Flat(x1.At - fire).magnitude * 0.05f; if (d < bp && d > 0.8f) { bp = d; a0 = x1; a1 = x2; } }
            if (a0 != null)
            {
                var mid = (a0.At + a1.At) * 0.5f; var across = Vector3.Cross(Vector3.up, Flat(a1.At - a0.At)).normalized;
                var s0 = mid - across * 4f; s0.y = g.SurfaceHeight(s0.x, s0.z); var s1 = mid + across * 4f; s1.y = g.SurfaceHeight(s1.x, s1.z);
                Debug.Log($"CAMP stand: between {a0.Name} ({a0.ButtCm:0} cm) and {a1.Name} ({a1.ButtCm:0} cm), {Flat(a0.At - a1.At).magnitude:0.0} m apart");
                yield return WalkW("stand-to", s0, 0.3f, 120f);
                // walk through, the camera looking a little aside so the trunks pass between it and the body
                bool snapped = false; var w = Walk(s1, 0.3f, 30f);
                while (w.MoveNext()) { yield return w.Current; Watch("stand", a0); if (!snapped && fc.Faded > 0) { snapped = true; yield return Snap("thin stand: a trunk between, dithered"); } }
                // a thin trunk right behind: the boom goes through it and the trunk dithers out
                var thinOne = a0.ButtCm <= a1.ButtCm ? a0 : a1; var outDir = Flat(pl.position - thinOne.At).normalized; var spot = thinOne.At + outDir * 0.8f; spot.y = g.SurfaceHeight(spot.x, spot.z);
                yield return WalkW("stand-to", spot, 0.2f, 30f); yield return FaceAway("stand-look", thinOne.At);
                // the view turned slowly through it: the trunk crosses the line from the camera to the head
                int maxFaded = 0; float minBoom = 9f, boomAt = fc.DistNow; bool shot = false; float tq = Time.time; var sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
                while (Time.time - tq < 3f)
                {
                    float u = (Time.time - tq) / 3f; GateInput.MoveDelta(new Vector2(Mathf.Sin(u * Mathf.PI * 2f) * 1.2f, 0f) / sens);
                    yield return null; Watch("stand-behind", null); minBoom = Mathf.Min(minBoom, fc.DistNow);
                    if (fc.Faded > maxFaded) maxFaded = fc.Faded;
                    if (!shot && fc.Faded > 0)
                    {
                        // the view held still with the trunk on the line: the old dither, then the smooth fade (Lead 12-17)
                        shot = true; yield return Frames(8);
                        fc.Clip.fadeSoft = false; fc.ResetFades(); yield return Frames(10); Still("fade_before_dither"); Debug.Log($"CAMP fade before (dither): faded {fc.Faded}");
                        fc.Clip.fadeSoft = true; fc.ResetFades(); yield return Frames(10); Still("fade_after_soft"); Debug.Log($"CAMP fade after (soft): faded {fc.Faded}");
                        maxFaded = Mathf.Max(maxFaded, fc.Faded);
                        yield return Snap($"thin trunk ({thinOne.ButtCm:0} cm) behind: faded"); tq = Time.time - 3f;
                    }
                }
                Debug.Log($"CAMP stand: {thinOne.Name} ({thinOne.ButtCm:0} cm) behind, boom {boomAt:0.00} at the start, least {minBoom:0.00}; faded at most {maxFaded}");
                Check(maxFaded > 0 && minBoom > boomAt - 0.1f, $"a thin trunk ({thinOne.ButtCm:0} cm) between the camera and the head is dithered ({maxFaded} renderers) and does not move the camera (boom {boomAt:0.00} -> least {minBoom:0.00} m)");
                if (!shot) yield return Snap($"thin trunk ({thinOne.ButtCm:0} cm) behind: not crossed");
            }
            else Debug.Log("CAMP stand: no two thin trees");

            // 2. back against a big trunk
            WoodAxe.Standing big = null; foreach (var s in axe.Trees) if (!s.Falling && s.Go && (big == null || s.ButtCm > big.ButtCm)) big = s;
            if (big != null && big.ButtCm >= 25f)
            {
                var awayDir = Flat(pl.position - big.At).normalized; var spot = big.At + awayDir * (big.ButtCm * 0.005f + 0.5f); spot.y = g.SurfaceHeight(spot.x, spot.z);
                yield return WalkW("trunk-to", spot + awayDir * 2.5f, 0.3f, 120f); yield return FaceAway("trunk-look", big.At);
                yield return Watched("trunk-back", null, 2.5f, u => Vector2.zero, Key.S); // backs up to the trunk
                yield return Snap($"back against a big trunk ({big.ButtCm:0} cm)");
                yield return Watched("trunk-turn", null, 3.0f, u => new Vector2(Mathf.Sin(u * Mathf.PI * 2f) * 3f, 0f));
                yield return Watched("trunk-walk", null, 2.0f, u => Vector2.zero, Key.W);
            }
            else Debug.Log($"CAMP trunk: no trunk over 25 cm (thickest {(big != null ? big.ButtCm : 0):0} cm)");

            // 3. a rock (a boulder or an edge rock from the items)
            ItemThing rock = null; float rd = 80f;
            foreach (var th in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) if ((th.Id == "boulder" || th.Id == "edge_rock") && Flat(th.transform.position - pl.position).magnitude < rd) { rd = Flat(th.transform.position - pl.position).magnitude; rock = th; }
            if (rock != null)
            {
                var rp = rock.transform.position; var col = rock.GetComponent<Collider>(); float rr = col ? Mathf.Max(col.bounds.extents.x, col.bounds.extents.z) : 0.6f;
                var awayDir = Flat(pl.position - rp).normalized; var spot = rp + awayDir * (rr + 0.5f); spot.y = g.SurfaceHeight(spot.x, spot.z);
                Debug.Log($"CAMP rock: {rock.Id} {rd:0} m off, {rr * 2f:0.0} m across");
                yield return WalkW("rock-to", spot + awayDir * 2.5f, 0.3f, 120f); yield return FaceAway("rock-look", rp);
                yield return Watched("rock-back", null, 2.5f, u => Vector2.zero, Key.S);
                yield return Snap($"back against a rock ({rock.Id})");
                yield return Watched("rock-round", null, 4.0f, u => new Vector2(0f, 0f), Key.D); // sidestep round it
            }
            else Debug.Log("CAMP rock: none within 80 m");


            // 5. a tree dragged, 6. a round carried
            thin = null; foreach (var p in rig.W.Pieces) if (p.Name == "thin tree" && (thin == null || p.Len > thin.Len)) thin = p;
            if (thin != null)
            {
                yield return TakeEnd(thin, Flat(thin.A - pl.position).magnitude < Flat(thin.B - pl.position).magnitude);
                var dragTo = pl.position + Flat(pl.position - thin.Mid).normalized * 6f; dragTo.y = g.SurfaceHeight(dragTo.x, dragTo.z);
                var w = Walk(dragTo, 0.3f, 40f); bool sn = false; float ts = Time.time;
                while (w.MoveNext()) { yield return w.Current; Watch("drag", null); if (!sn && Time.time - ts > 2f) { sn = true; yield return Snap("dragging a thin tree"); } }
                yield return Watched("drag-turn", null, 3.0f, u => new Vector2(Mathf.Sin(u * Mathf.PI * 2f) * 4f, 0f));
                if (rig.Dragged != null) yield return GateInput.Tap(Key.F); yield return Frames(5);
            }
            // a round (the big tree's 1 m cut, 25 cm) laid 3 m ahead: none lie on the land at the start (they come from felling)
            WoodPiece carry;
            {
                var fwd = Flat(Quaternion.Euler(0f, fc.Yaw, 0f) * Vector3.forward).normalized; var mid = pl.position + fwd * 3f; mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.13f;
                var ax = Vector3.Cross(Vector3.up, fwd) * 0.5f; carry = rig.W.MakeOf("round", 25f, 1f, 0.3f, mid - ax, mid + ax); rig.W.Pieces.Add(carry); rig.PlaceAt(carry, mid, ax.normalized);
                yield return Frames(10);
            }
            {
                Debug.Log($"CAMP carry: {carry.Name} ({carry.Kind}, {carry.Cm:0} cm x {carry.Len:0.0} m, {carry.Kg:0} kg)");
                yield return WalkW("carry-to", Beside(carry, 0.9f), 0.25f, 60f); yield return Aim(carry.Mid + Vector3.up * carry.R, 0.5f); yield return Frames(3);
                Debug.Log($"CAMP carry: aimed {(rig.Aimed != null ? rig.Aimed.Name + " #" + rig.Aimed.Id : "nothing")} (the round is #{carry.Id})");
                yield return GateInput.Tap(Key.F); yield return Frames(6);
                Debug.Log($"CAMP carry: hands {rig.Hands.Count}, dragged {(rig.Dragged != null ? rig.Dragged.Name : "-")}");
                Check(rig.Hands.Contains(carry) || rig.Dragged == carry, $"the round is taken by F ({(rig.Hands.Contains(carry) ? "in the hands" : rig.Dragged == carry ? "dragged" : "not taken")})");
                var to = pl.position + Flat(fire - pl.position).normalized * 4f; to.y = g.SurfaceHeight(to.x, to.z);
                yield return WalkW("carry", to, 0.3f, 30f); yield return Snap($"carrying {carry.Name}");
                yield return Watched("carry-look", null, 2.0f, u => new Vector2(Mathf.Sin(u * Mathf.PI * 2f) * 3f, u < 0.5f ? -2f : 2f));
            }

            // 7. straight down at the fire
            yield return WalkW("fire-to", Stop(fire, 1.4f), 0.3f, 90f); yield return LookW("fire-look", fire);
            yield return Watched("fire-down", null, 2.0f, u => new Vector2(0f, -6f));
            yield return Snap("straight down at the fire");

            // 8 (last: the walker stays down in the gorge). a steep bank: the steepest 3 m rise within 80 m of the fire (the play area: further out is the land's rim)
            Vector3 foot = Vector3.zero, upDir = Vector3.zero; float steep = 0f;
            for (float x = -80f; x <= 80f; x += 2f) for (float z = -80f; z <= 80f; z += 2f)
            {
                if (x * x + z * z > 80f * 80f) continue;
                var p = fire + new Vector3(x, 0f, z); float h0 = g.SurfaceHeight(p.x, p.z);
                for (int k = 0; k < 8; k++) { var dd = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward; float h1 = g.SurfaceHeight(p.x + dd.x * 3f, p.z + dd.z * 3f); if (h1 - h0 > steep) { steep = h1 - h0; foot = new Vector3(p.x, h0, p.z); upDir = dd; } }
            }
            if (steep > 0.6f)
            {
                Debug.Log($"CAMP bank: {Mathf.Atan2(steep, 3f) * Mathf.Rad2Deg:0} deg over 3 m at {Flat(foot - fire).magnitude:0} m from the fire");
                yield return WalkW("bank-to", foot - upDir * 2.5f, 0.3f, 120f); yield return FaceAway("bank-look", foot + upDir * 3f);
                yield return Watched("bank-back", null, 2.5f, u => Vector2.zero, Key.S);
                Debug.Log($"CAMP bank: the body {Flat(pl.position - foot).magnitude:0.0} m from the bank's foot, {pl.position.y - foot.y:+0.00;-0.00} m above it; boom {fc.DistNow:0.00}/{fc.WantDist:0.00}, rise {fc.RiseNow:0.00}");
                yield return Snap($"back to a steep bank ({Mathf.Atan2(steep, 3f) * Mathf.Rad2Deg:0} deg)");
                yield return Watched("bank-lookup", null, 2.0f, u => new Vector2(0f, u < 0.5f ? 4f : 0f)); // look up: the camera swings down toward the slope
                yield return Snap("bank: looking up");
            }
            else Check(false, $"a steep bank within 80 m of the fire (the most: {steep:0.00} m rise over 3 m)");
            SaveSheet();
            foreach (var kv in jumpBy) Debug.Log($"CAMP worst jump in {kv.Key}: {kv.Value.V:0.000} m");
            Debug.Log($"CAMP the camera's distance from the head (the calm boom's travel with the pitch included): worst change in a frame {headWorst.V:0.000} m ({headWorst.Note})");
            Debug.Log($"CAMP frames watched {framesSeen}; over {JumpM} m: {jumpsOver}; inside the body: {insideBody} (nearest the axis {minAxis:0.00} m); under the snow: {underSnow} (least above {minSnow:0.00} m)");
            Worst all = new Worst(); foreach (var kv in jumpBy) all.Put(kv.Value.V, kv.Value.Note);
            Check(jumpsOver == 0, $"no frame jumps over {JumpM} m (worst {all.V:0.000}: {all.Note})");
            Check(insideBody == 0, $"never inside the body (nearest the axis {minAxis:0.00} m)");
            Check(underSnow == 0, $"never under the snow (least {minSnow:0.00} m above the top)");
            Done();
        }
    }
}
