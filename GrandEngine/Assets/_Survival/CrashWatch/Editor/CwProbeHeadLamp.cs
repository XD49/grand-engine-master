using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Hud;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Rig;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // HEADLAMP-1 (Coder 5): the head light at night, by the game's own keys. -cw31 -cw38 -cwHeadLamp -cwSeed 1, with BOTH gear.head_lamp,1 and craft.slice,1 in the -mySwitches file (the lamp is made at the bench). Short runs: -cwLampSign, -cwLampLook.
    // With gear.head_lamp at 0 or missing (craft.slice either way: with no bench its lines are skipped) it only checks that nothing of the lamp exists and that U makes none.
    // FORCED and said in the lines: the night, calm weather, his warmth, no machines, two walls stood up by the probe, the climbing gear, a sledge with its rope in his hand, the rifle taken by the game's own call.
    public static partial class CwProbe
    {
        static bool CwHeadLamp => Arg("-cwHeadLamp");
        static string LampDir => Arg("-cwFeetOld") ? "../reports/anim/knees-1/full_before/" : Arg("-cwFeetNew") ? "../reports/anim/knees-1/full_after/" : "../reports/anim/headlamp-2/";
        static float LampStill(string name) // gives back the share of the picture that is flat bright, %: this picture's tones end at about 213, so 200 is a burnt patch
        {
            Directory.CreateDirectory(LampDir); var cam = Cam(); const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            var px = tex.GetPixels32(); long sum = 0; int flat = 0; foreach (var c in px) { int l = (c.r * 2 + c.g * 5 + c.b) / 8; sum += l; if (l >= 200) flat++; }
            string file = Path.GetFullPath(LampDir + $"seed{T.Seed}_{name}.png"); File.WriteAllBytes(file, tex.EncodeToPNG()); Object.DestroyImmediate(tex); Say($"  still {file}: mean light {sum / (float)px.Length:0.0} of 255, flat bright {flat * 100f / px.Length:0.00} %"); return flat * 100f / px.Length;
        }
        // the light that leaves these places toward the camera, before the picture's tones (no post, real numbers); each a mean of 5 x 5 points of the picture
        static float[] LampLin(Vector3[] pts)
        {
            var cam = Cam(); const int N = 1024; var rt = RenderTexture.GetTemporary(N, N, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); var old = cam.targetTexture; var d = cam.GetComponent("UniversalAdditionalCameraData"); var post = d ? d.GetType().GetProperty("renderPostProcessing") : null; bool had = post != null && (bool)post.GetValue(d);
            post?.SetValue(d, false); cam.targetTexture = rt; cam.Render(); var scr = new Vector3[pts.Length]; for (int i = 0; i < pts.Length; i++) scr[i] = cam.WorldToScreenPoint(pts[i]); RenderTexture.active = rt; var tex = new Texture2D(N, N, TextureFormat.RGBAFloat, false, true); tex.ReadPixels(new Rect(0, 0, N, N), 0, 0); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); post?.SetValue(d, had);
            var o = new float[pts.Length]; for (int i = 0; i < pts.Length; i++) { int x = Mathf.RoundToInt(scr[i].x), y = Mathf.RoundToInt(scr[i].y); if (scr[i].z <= 0f || x < 2 || y < 2 || x > N - 3 || y > N - 3) { o[i] = -1f; continue; } float s = 0f; for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++) { var c = tex.GetPixel(x + a, y + b); s += c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f; } o[i] = s / 25f; }
            Object.DestroyImmediate(tex); return o;
        }
        // the same places with the lamp's two lights and without them, in one frame
        static (float[] lit, float[] dark) LampOnOff(Vector3[] pts)
        {
            var l = HeadLamp.I; var lit = LampLin(pts); bool sp = l.Spill.enabled; l.Centre.enabled = l.Pool.enabled = l.Spill.enabled = false; var dark = LampLin(pts); l.Centre.enabled = l.Pool.enabled = true; l.Spill.enabled = sp; return (lit, dark);
        }
        // the beam in plain numbers: he stands and looks level; seen from high over the snow ahead of him
        static void LampBeam(string how)
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; float f0 = cam.fieldOfView, a0 = cam.aspect; var me = T.Player.transform; var fwd = me.forward; fwd.y = 0f; fwd.Normalize(); var right = Vector3.Cross(Vector3.up, fwd);
            Vector3 On(float ahead, float side) { var q = me.position + fwd * ahead + right * side; q.y = TightY(q.x, q.z); return q; }
            var ah = new[] { 0.5f, 1f, 2f, 3f, 4f, 5f, 6f, 8f, 10f, 12f, 15f, 20f, 25f, 30f }; var sd = new[] { 1f, 2f, 3f, 4f, 5f, 6f, 8f, 10f }; var pts = new List<Vector3>(); foreach (var a in ah) pts.Add(On(a, 0f)); foreach (var s in sd) pts.Add(On(5f, s)); foreach (var s in sd) pts.Add(On(5f, -s)); pts.Add(On(-0.6f, 0f)); pts.Add(On(-2f, 0f)); pts.Add(On(-3f, 0f));
            cam.fieldOfView = 90f; cam.aspect = 1f; cam.transform.SetPositionAndRotation(me.position + fwd * 14f + Vector3.up * 18f, Quaternion.LookRotation(Vector3.down, fwd)); var (lit, dark) = LampOnOff(pts.ToArray()); cam.transform.SetPositionAndRotation(p0, r0); cam.fieldOfView = f0; cam.aspect = a0; cam.ResetAspect();
            float at5 = Mathf.Max(1e-6f, lit[5] - dark[5]); var inv = System.Globalization.CultureInfo.InvariantCulture; string A(int i) => lit[i] < 0f ? "-" : ((lit[i] - dark[i]) / at5).ToString("0.00", inv);
            string far = "", wide = ""; float reach = 0f, w = 0f; int top = 0; for (int i = 0; i < ah.Length; i++) { if (lit[i] - dark[i] > lit[top] - dark[top]) top = i; far += $" {ah[i]:0.#} m {A(i)}"; if (lit[i] >= dark[i] * 2f) reach = ah[i]; } for (int i = 0; i < sd.Length; i++) { int l = ah.Length + sd.Length + i, k = ah.Length + i; wide += $" {sd[i]:0} m {A(l)} / {A(k)}"; if (lit[l] >= dark[l] * 2f && lit[k] >= dark[k] * 2f) w = sd[i]; }
            Say($"  BEAM ({how}), the light it adds to the snow, 1.00 = 5 m ahead (there the lit snow is {lit[5] / Mathf.Max(1e-6f, dark[5]):0.0} times the dark night's): ahead{far}; to the left / right at 5 m ahead{wide}. It at least doubles the night's own light as far as {reach:0.#} m ahead and {w:0} m to each side at 5 m; at his feet (0.5 m) {A(0)} times the light at 5 m; behind him 2 m {A(pts.Count - 2)}, 3 m {A(pts.Count - 1)}; the brightest snow lies {ah[top]:0.#} m ahead"); LampTopM = ah[top]; float X(int i) => lit[i] / Mathf.Max(1e-6f, dark[i]); LampFeet = Mathf.Min(X(0), Mathf.Min(X(1), X(2))); LampHeel = X(pts.Count - 3); Say($"  SPILL ({how}), times the dark snow: 0.5 m ahead {X(0):0.00}, 1 m {X(1):0.00}, 2 m {X(2):0.00}, 3 m {X(3):0.00}; 0.6 m behind his heels {LampHeel:0.00}"); LampEven = (lit[ah.Length + sd.Length] - dark[ah.Length + sd.Length]) / Mathf.Max(1e-6f, lit[ah.Length] - dark[ah.Length]); LampBack = (lit[pts.Count - 2] - dark[pts.Count - 2]) / Mathf.Max(1e-6f, lit[top] - dark[top]);
        }
        static float LampTopM, LampBack, LampEven, LampFeet, LampHeel;
        static void LampFrom(string name, Vector3 at, Vector3 to) // the same moment from another place
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(to - at)); HeadLamp.I.FaceEye(at); LampStill(name); cam.transform.SetPositionAndRotation(p0, r0); HeadLamp.I.FaceEye(p0);
        }
        static void LampTones(Vector3 at, Vector3 to, out Color32[] px)
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(to - at)); HeadLamp.I.FaceEye(at); var rt = RenderTexture.GetTemporary(640, 360, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(640, 360, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); tex.Apply(); px = tex.GetPixels32(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(tex); cam.transform.SetPositionAndRotation(p0, r0); HeadLamp.I.FaceEye(p0);
        }
        // a thing that stands: a board 2 m by 2 m, square to him, this far ahead
        static void LampBoards()
        {
            var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var me = T.Player.transform; var fwd = me.forward; fwd.y = 0f; fwd.Normalize(); string line = "";
            foreach (float d in new[] { 10f, 20f, 30f, 40f, 50f })
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "board (probe)"; g.GetComponent<Renderer>().sharedMaterial = lampWood; Object.DestroyImmediate(g.GetComponent<Collider>()); var q = me.position + fwd * d; q.y = TightY(q.x, q.z) + 1f; g.transform.SetPositionAndRotation(q, Quaternion.LookRotation(fwd)); g.transform.localScale = new Vector3(2f, 2f, 0.1f);
                var face = q - fwd * 0.05f + Vector3.up * 0.5f; cam.transform.SetPositionAndRotation(face - fwd * 3f, Quaternion.LookRotation(fwd)); var (lit, dark) = LampOnOff(new[] { face }); line += $" {d:0} m {lit[0] / Mathf.Max(1e-6f, dark[0]):0.0}"; Object.DestroyImmediate(g);
            }
            cam.transform.SetPositionAndRotation(p0, r0); Say($"  BEAM on a standing board (times as bright as without the lamp, looking level):{line}");
        }
        // the lamp made at the bench: the bench stands, the list is open, the mouse clicks MAKE. FORCED: the metal for the bench, his place beside it, the things for the lamp
        static IEnumerator LampCraft(LoopInventory inv, System.Func<float, IEnumerator> go, System.Func<Key, IEnumerator> tap)
        {
            var cs = CraftSlice.I; var r = CrashWatchRig.I; void Give(string id, int n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); } int Has(string id) => inv.Inv.CountOf(id);
            if (!cs.BenchBuilt)
            {
                Give(CraftSlice.BenchPays, CraftSlice.BenchCosts); for (int a = 0; a < 12 && !cs.BenchBuilt; a++) { var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z); O.Move.Place(at, a * 30f + 180f); yield return go(0.4f); inv.ByHand(1); yield return go(0.4f); }
                yield return go(1f); Say($"  FORCED: {CraftSlice.BenchCosts} {CraftSlice.BenchPays}s and a place beside the bench's spot; BY HAND, BENCH: '{cs.LastSaid}'");
            }
            if (!cs.BenchBuilt) { Check22(false, "the bench was not built"); yield break; } KneeLine("on the hull's floor at the bench");
            while (Has("lens") > 0) inv.TakeOne("lens"); cs.OpenList(); yield return go(0.4f); Check22(cs.ListOpen && cs.Rows == 2, "before he has held a lens the bench shows its two recipes, no head light"); cs.CloseList(); yield return go(0.2f); bool held0 = HeadLamp.I.LensHeld;
            Give("lens", 1); yield return null; yield return null; bool held1 = HeadLamp.I.LensHeld; inv.TakeOne("lens"); yield return go(0.2f); bool gone = Has("lens") == 0; cs.OpenList(); yield return go(0.4f);
            Check22(!held0 && held1 && gone && cs.ListOpen && cs.Rows == 3, $"a lens was in his pack for two frames with the list closed, then lost: the recipe was unlocked at once and stays ({cs.Rows} recipes, {Has("lens")} lenses)"); cs.CloseList(); yield return go(0.2f);
            Give("lens", 1); cs.OpenList(); yield return go(0.4f); var k = cs.HeadLight(); string cost = ""; foreach (var c in k.Costs) cost += $"{c.Word} {c.Have} / {c.Want}, ";
            Check22(cs.ListOpen && cs.Rows == 3 && k.Costs.Count == 3 && k.Costs[0].Want == 1 && k.Costs[1].Want == 2 && k.Costs[2].Want == 2, $"with a lens in his pack the head light is on the list: {cost}");
            int l0 = Has("lens"), w0 = Has("wire"), c0 = Has(CraftSlice.Cloth); if (!k.Ready) { yield return Click5(cs.MakeAt2); yield return go(0.3f); Check22(!HeadLamp.I.Worn && Has("lens") == l0 && Has("wire") == w0, $"MAKE without the rest is refused: '{cs.LastSaid}'"); }
            Give("wire", 2); Give(CraftSlice.Cloth, 2); yield return go(0.4f); l0 = Has("lens"); w0 = Has("wire"); c0 = Has(CraftSlice.Cloth); int lie = cs.Have(CraftSlice.Cloth) - c0; Say($"  FORCED: 1 lens, 2 wire, 2 cloth put into his pack ({lie} more cloth lies by the bench)");
            LampList(cs, "7_bench_list"); yield return Click5(cs.MakeAt2); yield return go(0.3f);
            Check22(HeadLamp.I.Worn && !HeadLamp.I.On && HeadLamp.I.Power.Empty && HeadLamp.I.Lens.gameObject.activeInHierarchy && Has("lens") == l0 - 1 && Has("wire") == w0 - 2 && cs.Have(CraftSlice.Cloth) == c0 + lie - 2, $"a click on MAKE: the lamp is on his head, dark and empty; it took 1 lens, 2 wire, 2 cloth ('{cs.LastSaid}')");
            Give("lens", 1); Give("wire", 2); Give(CraftSlice.Cloth, 2); yield return go(0.2f); l0 = Has("lens"); yield return Click5(cs.MakeAt2); yield return go(0.3f); Check22(Has("lens") == l0, $"a second one is not made while he wears one: '{cs.LastSaid}'"); cs.CloseList(); yield return go(0.3f);
            yield return tap(Key.U); Check22(!HeadLamp.I.On && HeadLamp.I.Power.Empty, "U on the new lamp with no cell in his pack: it stays dark");
        }
        static void LampList(CraftSlice cs, string name)
        {
            var cam = Cam(); var lc = cs.ListCanvas; lc.renderMode = RenderMode.ScreenSpaceCamera; lc.worldCamera = cam; lc.planeDistance = 0.4f; Canvas.ForceUpdateCanvases(); LampStill(name); lc.renderMode = RenderMode.ScreenSpaceOverlay; lc.worldCamera = null; Canvas.ForceUpdateCanvases();
        }
        static float LampRenderMs(int n)
        {
            var cam = Cam(); var rt = RenderTexture.GetTemporary(1920, 1080, 24); var one = new Texture2D(1, 1, TextureFormat.RGB24, false); var old = cam.targetTexture; cam.targetTexture = rt; var w = new System.Diagnostics.Stopwatch();
            for (int i = 0; i < n + 5; i++) { if (i == 5) w.Start(); cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; } // the read waits for the picture to be done
            w.Stop(); cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.DestroyImmediate(one); return (float)w.Elapsed.TotalMilliseconds / n;
        }
        // what is watched while a movement plays: the lamp on the head, the beam's turn from frame to frame, the head's own
        sealed class LampWatch
        {
            public int N, Seen; public float OffMax, StepMax, StepSum, HeadStepMax, HeadStepSum, ApartSum, ApartMax; Vector3 home, beam, headW; bool any;
            public void Tick(HeadLamp l, bool doing)
            {
                if (!l || !l.Worn || !l.Head) return; var p = l.Head.InverseTransformPoint(l.Lens.position); if (!any) home = p; OffMax = Mathf.Max(OffMax, Vector3.Scale(p - home, l.Head.lossyScale).magnitude);
                var b = l.Centre.transform.forward; var h = l.HeadWay;
                if (any && l.On) { float s = Vector3.Angle(b, beam), q = Vector3.Angle(h, headW); StepMax = Mathf.Max(StepMax, s); StepSum += s; HeadStepMax = Mathf.Max(HeadStepMax, q); HeadStepSum += q; float a = Vector3.Angle(b, h); ApartSum += a; ApartMax = Mathf.Max(ApartMax, a); N++; }
                beam = b; headW = h; any = true; if (doing) Seen++;
            }
            public string Tell() { float n = Mathf.Max(1, N); return $"{N} frames, {Seen} of them in the movement; the lamp left its place on the head by {OffMax * 100f:0.00} cm at most; the beam turned {StepSum / n:0.0} deg a frame, at most {StepMax:0.0} (the head itself {HeadStepSum / n:0.0}, at most {HeadStepMax:0.0}); beam and head {ApartSum / n:0} deg apart, at most {ApartMax:0}"; }
        }
        static Material lampWood, lampDark;
        static void LampWall(Transform root, TightRoom rm, int i0, int i1, int j, int levels)
        {
            var has = new HashSet<Vector3Int>(); for (int i = i0; i <= i1; i++) for (int lv = 0; lv < levels; lv++) has.Add(new Vector3Int(i, lv, j));
            foreach (var c in has) { var at = rm.Origin + rm.Rot * new Vector3(c.x, 0f, c.z); at.y = rm.BaseY + c.y * GridWall.LevelH; var w = GridWall.Make(root, at, rm.Yaw, lampWood, lampDark, (wl, st) => { }); var nb = new bool[4]; for (int d = 0; d < 4; d++) nb[d] = has.Contains(new Vector3Int(c.x + GridWall.D4[d].x, c.y, c.z + GridWall.D4[d].y)); w.Shape(nb, true); }
        }
        // is the wall he climbs lit: places on its face round his head, with the lamp and without
        static void LampOnWall(TightRoom rm, bool feet = false)
        {
            var h = HeadLamp.I.Lens.position; var fwd = rm.Rot * Vector3.forward; var right = rm.Rot * Vector3.right; var names = new List<string>(); var pts = new List<Vector3>();
            foreach (var (n, x, y) in feet ? new[] { ("left, 1 m under", -0.4f, -1f), ("right, 1 m under", 0.4f, -1f), ("far left, 1.2 m under", -0.7f, -1.2f), ("far right, 1.2 m under", 0.7f, -1.2f), ("left, 1.5 m under", -0.4f, -1.5f), ("right, 1.5 m under", 0.4f, -1.5f) } : new[] { ("0.5 m over the lamp", 0f, 0.5f), ("1 m over", 0f, 1f), ("0.7 m left", -0.7f, 0f), ("0.7 m right", 0.7f, 0f), ("1.2 m left", -1.2f, 0f), ("1.2 m right", 1.2f, 0f), ("left, 1 m under", -0.7f, -1f), ("right, 1 m under", 0.7f, -1f) })
            { var from = h + right * x + Vector3.up * y - fwd * 0.6f; if (!Physics.Raycast(from, fwd, out var hit, 2f, ~0, QueryTriggerInteraction.Ignore) || hit.collider.transform.IsChildOf(T.Player.transform)) continue; var c = Cam().transform.position; if (!feet && CamLine(c, hit.point - fwd * 0.02f, T.Player, out _, 0f)) continue; names.Add(n); pts.Add(hit.point); }
            if (pts.Count == 0) { Check22(false, "the wall he climbs: no place on it to look at"); return; }
            var wc = Cam(); var wp = wc.transform.position; var wr = wc.transform.rotation; if (feet) wc.transform.SetPositionAndRotation(h - fwd * 3f + right * 2.5f, Quaternion.LookRotation(fwd * 3.4f - right * 2.5f - Vector3.up * 1.2f)); // his footholds, seen past him
            var (lit, dark) = LampOnOff(pts.ToArray()); wc.transform.SetPositionAndRotation(wp, wr); string line = ""; int good = 0; int all = 0; for (int i = 0; i < pts.Count; i++) { if (lit[i] < 0f || dark[i] < 0f) { line += $"; {names[i]} off the picture"; continue; } all++; float k = lit[i] / Mathf.Max(1e-6f, dark[i]); line += $"; {names[i]} {k:0.0}"; if (k >= 2f) good++; }
            Check22(all >= 4 && good * 2 > all, $"{(feet ? "looking down, his footholds are lit" : "the wall he climbs is lit")}: {good} of {all} places on it at least twice as bright as without the lamp (times the dark wall{line})");
        }
        static float LampFullS => CellPower.ChargeOf(CellPower.PowerCell) / HeadLampSettings.Live.drainPerS;
        static HeadLamp.Kept LampKept(bool on, float leftS) => new HeadLamp.Kept { worn = true, on = on, cell = new CellPower.Kept { kind = CellPower.PowerCell, charge = leftS * HeadLampSettings.Live.drainPerS } };
        // BENT-KNEES (the office's find): how his legs stand here: knees (180 = straight), hips over his soles, his own height against the snow's top, the firm layer under it and what is under each toe. It only measures
        static void KneeLine(string where)
        {
            var m = Object.FindAnyObjectByType<GE.Survival.AnimMix.MixBody>(); var g = T.Ground; if (!m || !m.Anim || g == null) { Say($"  knees, {where}: no body"); return; }
            Transform B(HumanBodyBones b) => m.Anim.GetBoneTransform(b); float y = m.Walker.transform.position.y;
            float Knee(HumanBodyBones u, HumanBodyBones k, HumanBodyBones f) => Vector3.Angle(B(u).position - B(k).position, B(f).position - B(k).position);
            string Toe(HumanBodyBones b)
            {
                var q = B(b).position; string n = "nothing"; float top = -999f; foreach (var h in Physics.RaycastAll(new Vector3(q.x, y + 0.6f, q.z), Vector3.down, 1.6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(m.Walker.transform) && h.point.y > top) { top = h.point.y; n = h.collider.name; }
                return $"toe {(q.y - y) * 100f:0} cm, snow top {(g.SurfaceHeight(q.x, q.z) - y) * 100f:0}, firm {(g.FirmHeight(q.x, q.z) - y) * 100f:0}, solid {(top < -900f ? "none" : ((top - y) * 100f).ToString("0"))} ('{n}')";
            }
            float feet = Mathf.Min(B(HumanBodyBones.LeftFoot).position.y, B(HumanBodyBones.RightFoot).position.y);
            Say($"  knees, {where}: left {Knee(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot):0}, right {Knee(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot):0} deg; hips {B(HumanBodyBones.Hips).position.y - feet:0.00} m over the lower ankle, {B(HumanBodyBones.Hips).position.y - y:0.00} over his place, put down {m.HipDrop * 100f:0} cm; state {m.State}, crouched {m.Crouched}, sinks {m.Walker.SinkInLooseSnow}, body drawn {(m.transform.position.y - y) * 100f:0} cm off his place | heights against his place: left {Toe(HumanBodyBones.LeftToes)}; right {Toe(HumanBodyBones.RightToes)}");
        }

        static IEnumerator HeadLampRun()
        {
            var r = CrashWatchRig.I; bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.head_lamp", out var row) && row > 0.5f; HeadLamp L() => HeadLamp.I;
            Say($"=== HEADLAMP-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 23f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin();
            IEnumerator Go(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; } }
            IEnumerator Tap(Key k) { In5.Hold(k, true); yield return Go(0.1f); In5.Hold(k, false); yield return Go(0.1f); }
            Light Old() { var g = GameObject.Find("Hand light (FAST-1)"); return g ? g.GetComponent<Light>() : null; }
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var fromPack = CellPower.TakeCell; { float tw = Time.realtimeSinceStartup; while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < (want ? 90f : 30f)) { yield return null; if (!inv) inv = Object.FindAnyObjectByType<LoopInventory>(); } }
            int Cells() => inv.Inv.CountOf(CellPower.PowerCell); void SetCells(int n) { while (Cells() > n && inv.TakeOne(CellPower.PowerCell) != null) { } while (Cells() < n && inv.Inv.Add(CellPower.PowerCell, CellPower.PowerCell) >= 0) { } }
            Check22(fromPack != null && inv, "the pack gives a device its cells"); if (want || CraftSlice.I) Check22(CraftSlice.I, "the bench's list runs in this world" + (CraftSlice.I ? "" : ": it does not; the -mySwitches file needs the line craft.slice,1 beside gear.head_lamp")); if (!inv || (want && !CraftSlice.I)) { In5.End(); yield break; }
            yield return Go(2f); KneeLine("where he woke"); if (Arg("-cwKnees")) { yield return KneeRun(Go); In5.End(); Time.captureFramerate = 0; yield break; }
            if (!want)
            {
                if (!CraftSlice.I) Say("  no bench in this world (craft.slice is off): its lines are skipped");
                foreach (var (id, n) in new[] { ("lens", 1), ("wire", 2), (CraftSlice.Cloth, 2) }) for (int i = 0; i < n; i++) inv.Inv.Add(id, id); yield return Go(0.2f); int lens0 = inv.Inv.CountOf("lens");
                if (CraftSlice.I) Check22(lens0 >= 1 && CraftSlice.I.Rows == 2 && !CraftSlice.I.Make(2) && inv.Inv.CountOf("lens") == lens0, "off: with a lens, wire and cloth in his pack the bench still shows its two recipes and makes no head light");
                inv.Inv.Add(HeadLamp.ThingId, HeadLamp.ThingId); yield return Go(0.5f); Check22(inv.Inv.CountOf(HeadLamp.ThingId) == 1, "off: a head light put into his pack just stays there");
                yield return Tap(Key.U); int made = 0; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name.StartsWith("Head light")) made++;
                Check22(!HeadLamp.SwitchOn && !L() && made == 0 && !Object.FindAnyObjectByType<HeadLamp>(), $"off: no head light exists after U was pressed ({made} things of it)"); In5.End(); yield break;
            }
            Check22(L() && !L().Worn && CellPower.DebugCells == 0, "on: he has no head light at the start, and no cell is granted"); if (!L()) { In5.End(); yield break; }
            yield return Tap(Key.U); Check22(!L().Worn && !L().On && !L().Centre.enabled && !L().Pool.enabled && !L().Lens.gameObject.activeInHierarchy, "U before he has one: nothing");
            yield return LampCraft(inv, Go, Tap); if (!L().Worn) { Check22(false, "no lamp was made: put on by the probe so the rest can run"); L().Wear(); }
            SetCells(2); Say("  FORCED: two power cells put into his pack");
            // the charge is the office's own table: the file is read here a second time, by hand, and must say what the lamp was told
            { var tb = TableReader.Get("cells"); string file = Path.Combine(Application.streamingAssetsPath, "Tables/cells.csv"); float byHand = -1f; foreach (var line in File.ReadAllLines(file)) { var c = line.Trim().Split(','); if (c.Length > 1 && c[0] == CellPower.PowerCell) byHand = float.Parse(c[1], System.Globalization.CultureInfo.InvariantCulture); }
              Check22(!tb.Refused && !tb.LastGood && byHand > 0f && CellPower.ChargeOf(CellPower.PowerCell) == byHand && CellPower.ChargeOf("no_such_cell") == 0f, $"a full cell's charge is read from Tables/cells.csv: the file says {byHand:0.##}, the lamp was told {CellPower.ChargeOf(CellPower.PowerCell):0.##} = {LampFullS / 60f:0.0} min of light; the table was {(tb.Refused ? "REFUSED" : "taken")}, {tb.Rows.Count} kinds of cell; a kind that is not in it holds nothing"); }
            Say("  the strap, read from his head: " + L().Fitted);
            var free = T.Player ? Object.FindAnyObjectByType<GE.Survival.AnimMix.FreeClimber>() : null; var mix = Object.FindAnyObjectByType<GE.Survival.AnimMix.MixBody>(); var act = T.Player.GetComponent<GE.Survival.Move.MoveAct>(); var fc = T.Camera;

            if (Arg("-cwFeetOld") || Arg("-cwFeetNew")) { GE.Survival.Rig.PlayerRig.KneeReach = Arg("-cwFeetNew"); Say($"  FORCED: anim.knee_reach {(GE.Survival.Rig.PlayerRig.KneeReach ? "on" : "off")}"); }
            // ---- the place: open ground, a high wall and a low one ----
            var rm = new TightRoom { Name = "the lamp's ground", File = "lamp", Nx = 9, Nz = 10 }; var hull = r.HullFireAt; if (!TightFind(rm, r.WakeAt, hull, new List<Vector3>())) { Check22(false, "a flat free place for the walls"); In5.End(); yield break; }
            var sh = Shader.Find("Universal Render Pipeline/Lit"); lampWood = new Material(sh); lampWood.SetColor("_BaseColor", new Color(0.36f, 0.27f, 0.18f)); lampDark = new Material(sh); lampDark.SetColor("_BaseColor", new Color(0.15f, 0.11f, 0.07f));
            var walls = new GameObject("HEADLAMP-1 walls (probe)").transform; LampWall(walls, rm, 0, 3, 9, 5); { var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = "low block (probe)"; b.transform.SetParent(walls, false); var bp = rm.At(7f, 9.5f); bp.y = rm.BaseY + 0.5f; b.transform.SetPositionAndRotation(bp, rm.Rot); b.transform.localScale = new Vector3(3f, 1f, 2f); b.GetComponent<Renderer>().sharedMaterial = lampWood; } Physics.SyncTransforms(); // a block 2 m deep: he needs room to stand on what he climbs
            Say($"  FORCED: 23:00 and held there, calm, no machines; a wall {5 * GridWall.LevelH:0.0} m high and a block 1.0 m high stood up on open ground; the ground's spread there {rm.Spread * 100f:0} cm");
            IEnumerator Stand(float x, float z, float pitch) { T.Player.Teleport(rm.At(x, z) + Vector3.up * 0.1f, rm.Yaw); fc.Yaw = rm.Yaw; fc.Pitch = pitch; fc.ResetClip(); yield return Go(1.5f); }

            if (!Arg("-cwLampSign"))
            { // ---- HEADLAMP-2: before and after, open ground, the turn, the glow from the side ----
                IEnumerator StandO(float yaw, float pitch) { T.Player.Teleport(rm.At(4.5f, 0.5f) + Vector3.up * 0.1f, rm.Yaw + yaw); fc.Yaw = rm.Yaw + yaw; fc.Pitch = pitch; fc.ResetClip(); yield return Go(1.5f); }
                var s = HeadLampSettings.Live; L().Put(LampKept(true, LampFullS)); float gl = s.glowLight, pd = s.poolDeg, pl = s.poolLight, pw = s.poolDownDeg, ps = s.poolSoft, pn = s.poolNearLight, pa = s.poolAheadM, sl = s.spillLight;
                void Now() { s.glowLight = gl; s.poolDeg = pd; s.poolLight = pl; s.poolDownDeg = pw; s.poolSoft = ps; s.poolNearLight = pn; s.poolAheadM = pa; s.spillLight = sl; } void Was() { s.spillLight = 0f; s.glowLight = 0f; s.poolDeg = 174f; s.poolLight = 14f; s.poolDownDeg = 0f; s.poolSoft = 0.1f; s.poolNearLight = 0.45f; s.poolAheadM = 0.1f; }
                foreach (var (place, yaw) in new[] { ("walls", 0f), ("open", 180f) })
                {
                    Was(); yield return StandO(yaw, 8f); LampStill($"9_{place}_before"); LampBeam(place + ", as it was"); Now(); yield return StandO(yaw, 8f); float burnt = LampStill($"9_{place}_after"); LampBeam(place + ", now"); Check22(burnt < 0.5f, $"{place}: the near snow is not burnt ({burnt:0.0} % of the picture)");
                    Check22(LampFeet >= 1.3f, $"{place}: the ground at his feet is dimly readable: from 0.5 to 2 m ahead at least {LampFeet:0.00} times the dark snow (1.3 wanted, my own limit)"); Check22(LampHeel < 1.1f, $"{place}: nothing behind his heels ({LampHeel:0.00} times the dark snow 0.6 m behind)");
                    Check22(LampTopM >= 3f && LampTopM <= 5f && LampBack < 0.03f, $"{place}: it points: the brightest snow is {LampTopM:0.#} m ahead, and 2 m behind his heels it gives {LampBack * 100f:0.0} % of that");
                    Check22(LampEven > 0.8f && LampEven < 1.25f, $"{place}: even: 1 m to the left gives {LampEven:0.00} times the light of 1 m to the right, 5 m ahead"); { var own = Quaternion.Inverse(T.Player.transform.rotation) * L().HeadWay; Say($"  his head is held {Mathf.Atan2(own.x, own.z) * Mathf.Rad2Deg:0} deg to the right in this stance; the beam {Vector3.SignedAngle(T.Player.transform.forward, Vector3.ProjectOnPlane(L().Centre.transform.forward, Vector3.up), Vector3.up):0.0}"); }
                    { var me = T.Player.transform; Say($"  the lamp hangs {Vector3.Dot(L().Lens.position - me.position, me.right) * 100f:0} cm to the right of his own line"); } Now();
                }
                yield return StandO(0f, 8f); var way0 = L().Centre.transform.forward; fc.Yaw -= 50f; yield return Go(1f); float swung = Vector3.Angle(way0, L().Centre.transform.forward); LampStill("9_view_turned_left"); Check22(swung > 35f, $"the view turned 50 deg left: the beam swung {swung:0} deg with it");
                yield return StandO(0f, 8f); { var h0 = L().Lens.position; var b = T.Player.transform; LampFrom("9_from_the_side", h0 + b.right * 3.2f + Vector3.up * 0.3f, h0 + b.forward * 1.2f - Vector3.up * 0.4f); // from every side of his head, by the way his head points: near, and from 3 m
                  var hw = L().HeadWay; hw.y = 0f; hw.Normalize(); var hc = h0 - hw * 0.12f; Vector3 Eye(float deg, float m) => hc + Quaternion.Euler(0f, deg, 0f) * hw * m + Vector3.up * (0.12f * m); LampFrom("9_head_side_with_breath", Eye(90f, 0.9f), hc); var breaths = new List<Renderer>(); foreach (var r2 in Object.FindObjectsByType<ParticleSystemRenderer>()) if (r2.enabled && r2.sharedMaterial && r2.sharedMaterial.name == "breath") { r2.enabled = false; breaths.Add(r2); } Say($"  FORCED: his breath is not drawn in the pictures of his head ({breaths.Count} taken away); with it: 9_head_side_with_breath");
                  foreach (var (tag, deg) in new[] { ("front", 0f), ("front_right", 45f), ("side", 90f), ("behind_right", 135f), ("behind", 180f), ("behind_left", 225f) }) { LampFrom("9_head_" + tag, Eye(deg, 0.9f), hc); LampFrom("9_far_" + tag, Eye(deg, 3f), hc); }
                  float Glows(float deg) { Now(); L().Relight(); LampTones(Eye(deg, 1.5f), hc, out var with); s.glowLight = 0f; L().Relight(); LampTones(Eye(deg, 1.5f), hc, out var no); Now(); L().Relight(); int top = 0; for (int i = 0; i < no.Length; i++) top = Mathf.Max(top, with[i].g - no[i].g); return top; }
                  float gF = Glows(0f), gS = Glows(90f), gB = Mathf.Max(Glows(180f), Mathf.Max(Glows(135f), Glows(225f))); Check22(gF > 40f && gB <= 3f, $"the glow is seen from before him and not from behind: it brightens the picture by at most {gF:0} of 255 from the front, {gS:0} square from the side, {gB:0} from behind (straight and 45 deg to both sides)"); foreach (var r2 in breaths) r2.enabled = true; }
                if (Arg("-cwLampLook")) foreach (var (tag, deg, down, light, sh2, g2) in new[] { ("a_wider", 80f, 8f, 18f, 1f, 1f), ("b_brighter", 62f, 6f, 30f, 2f, 2f), ("c_dimmer", 62f, 6f, 10f, 3f, 1f), ("d_higher", 62f, 2f, 24f, 5f, 3f) })
                { Now(); s.poolDeg = deg; s.poolDownDeg = down; s.poolLight = light; s.poolNearLight = pn * light / pl; s.glowLight = gl * g2; yield return StandO(0f, 8f); LampStill("try_" + tag); LampBeam("try " + tag); }
                Now(); L().Put(new HeadLamp.Kept { worn = true }); if (Arg("-cwLampLook")) { Object.Destroy(walls.gameObject); In5.End(); Time.captureFramerate = 0; yield break; }
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwLampSign") < 0) // the short run: only the bench, a found one and the sign
            {
            // ---- U ----
            yield return Stand(4.5f, 0.5f, 8f); LampStill("0_dark_lamp_off"); int c0 = L().Clicks; yield return Tap(Key.U); Check22(L().On && L().Clicks == c0 + 1 && L().Centre.enabled && L().Pool.enabled, "the first U puts a cell in and turns it on: both lights burn"); Check22(Cells() == 1 && L().Power.Share > 0.99f, $"one cell gone, {Cells()} left; full");
            Check22(!Old(), "that U lit only the head light: the old hand light is not in this world (LIGHT-OFF-1)");
            yield return Tap(Key.U); Check22(!L().On && !L().Centre.enabled && !L().Pool.enabled && !L().Spill.enabled, "U turns it off: no light left"); bool oldOff = !Old() || !Old().enabled; Say($"  for the pictures and the rest: the old hand light is {(oldOff ? "off" : "ON")}");

            // ---- the battery ----
            float a0 = L().LeftS, t0 = Time.time; yield return Go(3f); Check22(L().LeftS == a0, $"off for {Time.time - t0:0.0} s: the battery stays at {L().LeftS:0.0} s"); L().Click(); a0 = L().LeftS; t0 = Time.time; yield return Go(3f);
            Check22(Mathf.Abs((a0 - L().LeftS) - (Time.time - t0)) < 0.1f, $"on for {Time.time - t0:0.0} s: the battery gave {a0 - L().LeftS:0.0} s of its {LampFullS:0} s; the night is {O.DaySettings.clock.nightMin:0} min, so full is {LampFullS / (O.DaySettings.clock.nightMin * 60f):0.0} nights");
            var sg = HeadLamp.Shining(); Check22(sg.On && sg.Kind == "light" && (sg.At - L().Lens.position).magnitude < 0.01f && Vector3.Angle(sg.Way, L().Centre.transform.forward) < 1f, $"the signal says: {sg.Kind}, on, at the lamp, its way, seen from {sg.FarM:0} m, {sg.WideDeg:0} deg wide");

            // ---- the pictures and the light at his feet ----
            float f1 = LampStill("1_standing"); KneeLine("on snow, no rifle"); fc.Pitch = 45f; yield return Go(1f); float f2 = LampStill("2_looking_down"); Check22(f1 < 0.5f && f2 < 0.5f, $"the snow is not burnt to a flat patch: {f1:0.0} % of the picture standing, {f2:0.0} % looking down");
            // the same three views, half as bright and twice as bright, for whoever judges the light
            yield return Stand(4.5f, 0.5f, 8f); LampBeam("looking 8 deg down, the start view"); yield return Stand(4.5f, 0.5f, 0f); LampBeam("looking level"); LampBoards();
            { var s = HeadLampSettings.Live; float n0 = s.nearLight, p0 = s.poolLight, c0b = s.centreLight, q0 = s.poolNearLight, w0 = s.wallLight; foreach (var (tag, m) in new[] { ("half", 0.5f), ("twice", 2f) }) { s.nearLight = n0 * m; s.poolLight = p0 * m; s.centreLight = c0b * m; s.poolNearLight = q0 * m; s.wallLight = w0 * m; fc.Pitch = 45f; yield return Go(1f); LampStill("look_down_" + tag); yield return Stand(4.5f, 0.5f, 8f); LampStill("look_standing_" + tag); LampBeam(tag + " as bright"); yield return Stand(1.5f, 5.5f, 0f); LampStill("look_wall_" + tag); } s.poolNearLight = q0; s.wallLight = w0; s.nearLight = n0; s.poolLight = p0; s.centreLight = c0b; yield return Stand(1.5f, 5.5f, 0f); LampStill("look_wall_now"); yield return Stand(4.5f, 0.5f, 45f); }

            // ---- the movements; U twice in each ----
            IEnumerator Move(string name, float s, System.Func<bool> doing, string still, System.Action each = null)
            {
                var w = new LampWatch(); var feet = new FeetWatch(); int c1 = L().Clicks; float t = Time.time; bool on0 = L().On, tapped = false, shot = still == null; int seenAt = 0; bool flipped = false;
                while (Time.time - t < s)
                {
                    each?.Invoke(); TightKeep(); In5.Tick(); yield return null; if (!L()) break; bool d = doing(); w.Tick(L(), d); feet.Tick(d);
                    if (!shot && w.Seen >= 12) { shot = true; float fl = LampStill(still); Check22(fl < 0.5f, $"{name}: nothing is burnt white ({fl:0.00} % of the picture)"); var me = T.Player.transform; if (still == "5_hauling") LampFrom("5_hauling_sledge", me.position + me.right * 4.5f - me.forward * 2.5f + Vector3.up * 1.8f, me.position + Vector3.up * 0.7f); if (still == "6_aiming") LampFrom("6_aiming_side", me.position + me.right * 2.2f + me.forward * 0.6f + Vector3.up * 1.7f, me.position + me.forward * 0.5f + Vector3.up * 1.4f); if (still == "4_on_the_wall") LampOnWall(rm); }
                    if (!tapped && shot && w.Seen >= 14) { tapped = true; seenAt = w.Seen; In5.Hold(Key.U, true); } else if (tapped && w.Seen == seenAt + 3) In5.Hold(Key.U, false); else if (tapped && w.Seen == seenAt + 6) { flipped = L().On != on0; In5.Hold(Key.U, true); } else if (tapped && w.Seen == seenAt + 9) In5.Hold(Key.U, false);
                }
                In5.Hold(Key.U, false); In5.Tick(); yield return null; if (L().On != on0) L().Click(); // the movement ended between the two presses
                Say($"  {name}: {w.Tell()}"); Say($"  FEET, {name}: {feet.Tell()}"); Check22(w.Seen >= 12 && w.OffMax < 0.002f, $"{name}: it was played ({w.Seen} frames) and the lamp stays on his head"); Check22(tapped && flipped, $"{name}: U works in it ({L().Clicks - c1} presses taken)"); Check22(w.StepMax < 12f, $"{name}: the beam never jumps (at most {w.StepMax:0.0} deg in a frame of 1/30 s)");
            }
            float Speed() { var v = T.Player.GetComponent<CharacterController>().velocity; v.y = 0f; return v.magnitude; }
            { // hard ground: a floor laid over the snow for one walk
                float top = -999f; for (float x = 3f; x <= 6f; x += 0.5f) for (float z = -1.5f; z <= 6f; z += 0.5f) { var q = rm.At(x, z); top = Mathf.Max(top, T.Ground.SurfaceHeight(q.x, q.z)); } top += 0.05f; var fl = GameObject.CreatePrimitive(PrimitiveType.Cube); fl.name = "hard floor (probe)"; var c = rm.At(4.5f, 2.25f); c.y = top - 0.15f; fl.transform.SetPositionAndRotation(c, rm.Rot); fl.transform.localScale = new Vector3(3f, 0.3f, 7.5f); fl.GetComponent<Renderer>().sharedMaterial = lampWood; Physics.SyncTransforms();
                var st = rm.At(4.5f, -1f); st.y = top + 0.1f; T.Player.Teleport(st, rm.Yaw); fc.Yaw = rm.Yaw; fc.Pitch = 8f; fc.ResetClip(); yield return Go(1.5f); KneeLine("on a hard flat floor"); In5.Hold(Key.W, true); yield return Move("walk on a hard floor", 1.6f, () => Speed() > 0.5f && T.Player.transform.position.y > top - 0.05f, null); In5.Hold(Key.W, false); Object.Destroy(fl); yield return Go(0.5f);
            }
            yield return Stand(4.5f, 0f, 8f); In5.Hold(Key.W, true); yield return Move("walk", 2.5f, () => Speed() > 0.5f, "3_walking"); In5.Hold(Key.W, false);
            yield return Stand(4.5f, -1f, 8f); In5.Hold(Key.LeftShift, true); In5.Hold(Key.W, true); yield return Move("run", 2f, () => Speed() > 1.5f, null); In5.Hold(Key.W, false); In5.Hold(Key.LeftShift, false);
            yield return Stand(4.5f, 0f, 8f); In5.Hold(Key.W, true); yield return Go(0.4f); In5.Hold(Key.LeftCtrl, true); yield return Go(0.1f); In5.Hold(Key.LeftCtrl, false); yield return Move("tumble (Left Ctrl)", 1.8f, () => act && act.Now != GE.Survival.Move.MoveAct.Act.None, null); In5.Hold(Key.W, false); yield return Go(1f);
            // the low wall: Space
            yield return Stand(7f, 7.6f, 8f); In5.Hold(Key.W, true); yield return Go(0.5f); In5.Hold(Key.Space, true); yield return Go(0.1f); In5.Hold(Key.Space, false); Say($"  the block, as the game reads it: {(act ? act.LedgeNote : "no climber")}"); yield return Move("mantle (Space at the low block)", 2.5f, () => (mix && mix.Climbing) || (act && act.Now == GE.Survival.Move.MoveAct.Act.Climb) || (free && free.OnWall), null); In5.Hold(Key.W, false);
            // the high wall
            if (free) { bool gear = free.Gear; free.Gear = true; yield return Stand(1.5f, 8.4f, -10f); In5.Hold(Key.W, true); yield return Move("climb (the high wall)", 5f, () => free.OnWall, "4_on_the_wall"); In5.Hold(Key.W, false); yield return Go(0.5f); yield return Stand(1.5f, 8.4f, -10f); In5.Hold(Key.W, true); for (float t = Time.time; Time.time - t < 3f && !free.OnWall;) yield return Go(0.05f); yield return Go(1.6f); In5.Hold(Key.W, false); fc.Pitch = 50f; yield return Go(1f); LampStill("4_wall_looking_down"); { var me = T.Player.transform; LampFrom("4_wall_looking_down_side", me.position + me.right * 2.5f - me.forward * 1.6f + Vector3.up * 2f, me.position + Vector3.up * 0.3f); } Check22(free.OnWall, "he hangs on the wall and looks down"); LampOnWall(rm, true); free.Gear = gear; } else Check22(false, "climb: no climber");
            // hauling: the sledge's rope
            {
                var haul = Object.FindAnyObjectByType<LoopHaul>(); yield return Stand(4.5f, 1f, 8f);
                if (!haul) Check22(false, "haul: the world has no hauling"); else { var s = haul.MakeSledge(rm.At(4.5f, -0.6f), rm.Yaw); s.Roped = true; Say("  FORCED: a sledge behind him, its rope put in his hand"); In5.Hold(Key.W, true); yield return Move("haul (the sledge's rope)", 3f, () => haul.Roped && Speed() > 0.2f, "5_hauling"); In5.Hold(Key.W, false); haul.ClearSledge(); }
            }
            // aiming
            {
                var pat = CrashWatchPatrol.I; T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, 0f); yield return Go(0.6f); bool took = pat.TakeRifle(); yield return Go(0.6f); Say($"  FORCED: set down at the lying rifle, the game's own TakeRifle: {took}"); yield return Stand(4.5f, 0f, 3f); KneeLine("on snow, the rifle out");
                // the same place with his feet told to stand where his body stands (the firm layer): does the bend go? Put back after
                if (mix) { var me = T.Player.transform; var side = me.position + me.right * 2.6f + Vector3.up * 1f; var was = mix.Ground; LampFrom("10_knees_as_it_is", side, me.position + Vector3.up * 0.8f); mix.Ground = (x, z) => T.Ground.FirmHeight(x, z); yield return Go(1f); KneeLine("the same, feet on the firm layer"); LampFrom("10_knees_feet_on_firm", side, me.position + Vector3.up * 0.8f); mix.Ground = was; yield return Go(0.5f); }
                GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Go(0.8f); yield return Move("aim (the gate's aim switch)", 2f, () => mix && mix.AimLayerW > 0.5f, "6_aiming", () => fc.Yaw += 0.5f); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false;
            }

            // ---- keep and put back ----
            {
                yield return Go(0.5f); if (!L().On) L().Click(); var k = L().Keep(); string f = Path.Combine(Application.temporaryCachePath, "headlamp_probe.json"); File.WriteAllText(f, JsonUtility.ToJson(k)); L().Put(LampKept(false, 5f)); yield return Go(0.2f);
                L().Put(JsonUtility.FromJson<HeadLamp.Kept>(File.ReadAllText(f))); Check22(L().Worn && L().On && Mathf.Abs(L().Power.Charge - k.cell.charge) < 0.001f && L().Power.Kind == k.cell.kind, $"written to a file, changed, read back: {L().Power.Charge:0.00} (was {k.cell.charge:0.00} of charge), worn and on (by the lamp's own calls: this world has no save of his things)"); File.Delete(f);
            }
            // ---- the cost ----
            {
                yield return Stand(4.5f, 0f, 8f); var s = HeadLampSettings.Live; float shWas = s.shadow; var ms = new float[3]; for (int k = 0; k < 9; k++) { int m = k % 3; if (L().On != (m > 0)) L().Click(); s.shadow = m >= 2 ? 1f : 0f; yield return Go(0.2f); ms[m] += LampRenderMs(40) / 3f; } s.shadow = shWas; if (!L().On) L().Click();
                Say($"  COST, one 1920 x 1080 picture drawn and waited for, 120 of each: lamp off {ms[0]:0.00} ms, on without a shadow {ms[1]:0.00} ms, on with its shadow {ms[2]:0.00} ms (this PC, batch)");
            }
            // ---- the last tenth, and the end ----
            {
                L().Put(LampKept(true, LampFullS * 0.5f)); int drops = 0; for (float t = Time.time; Time.time - t < 4f;) { yield return Go(0.03f); if (L().Pool.intensity < HeadLampSettings.Live.poolLight * 0.9f) drops++; } Check22(drops == 0, $"at half charge it burns steady ({drops} dim frames in 4 s)");
                L().Put(LampKept(true, LampFullS * 0.05f)); drops = 0; int all = 0; for (float t = Time.time; Time.time - t < 4f;) { yield return Go(0.03f); all++; if (L().Pool.intensity < HeadLampSettings.Live.poolLight * 0.9f) drops++; } Check22(drops > 0 && drops < all, $"in the last tenth it flickers ({drops} dim of {all} frames)");
                SetCells(1); float part = L().Power.Charge; Check22(part > 0f && !L().Refill() && Cells() == 1 && L().Power.Charge == part, "a lamp with charge left takes no cell: the cell stays his");
                int b0 = L().RanOut; L().Put(LampKept(true, 1f)); yield return Go(1.5f); Check22(L().RanOut == b0 + 1 && L().Worn && !L().On && L().LeftS == 0f && !L().Centre.enabled && !L().Pool.enabled && L().Lens.gameObject.activeInHierarchy && !HeadLamp.Shining().On, "empty: it goes dark and stays on his head");
                var ke = L().Keep(); L().Put(LampKept(true, LampFullS)); L().Put(ke); Check22(L().Worn && !L().On && L().LeftS == 0f, "an empty lamp is kept as an empty lamp");
                SetCells(0); yield return Tap(Key.U); Check22(!L().On && L().LeftS == 0f, "U on the empty lamp without a cell: it stays dark"); SetCells(1); yield return Tap(Key.U); Check22(L().On && Cells() == 0 && L().LeftS > LampFullS - 1f, "U on the empty lamp with a cell: one cell gone, full, and lit");
                int asked = 0; CellPower.TakeCell = kind => { asked++; return asked > 1; }; L().Put(ke); bool no = L().Refill(), yes = L().Refill(); CellPower.TakeCell = fromPack; Check22(!no && yes && asked == 2 && L().LeftS == LampFullS, "the inventory's call: refused when it has no cell, full when it gives one");
            }
            // ---- the shared part: a second device, and a better cell of the same shape (both made up by the probe) ----
            {
                SetCells(1); var heater = new CellPower(() => 0.3f); float lamp0 = L().Power.Charge; Check22(heater.Empty && heater.Refill() && Cells() == 0 && heater.Kind == CellPower.PowerCell, "a second device takes the same power cell from the same stock");
                Check22(Mathf.Abs(heater.FullS * 0.3f - LampFullS * HeadLampSettings.Live.drainPerS) < 1f, $"its own drain gives its own time: {heater.FullS:0} s from a full cell, the lamp {LampFullS:0} s"); Check22(!heater.Refill(), "a full device takes no cell");
                bool lampOn = L().On; if (lampOn) L().Click(); lamp0 = L().Power.Charge; float h0 = heater.Charge, th = Time.time; while (Time.time - th < 2f) { TightKeep(); In5.Tick(); yield return null; heater.Drain(Time.deltaTime); } Check22(Mathf.Abs(h0 - heater.Charge - (Time.time - th) * 0.3f) < 0.02f && L().Power.Charge == lamp0, $"it drained {h0 - heater.Charge:0.00} in {Time.time - th:0.0} s and the lamp's cell did not move");
                var hk = JsonUtility.FromJson<CellPower.Kept>(JsonUtility.ToJson(heater.Keep())); var again = new CellPower(() => 0.3f); again.Put(hk); Check22(Mathf.Abs(again.Charge - heater.Charge) < 0.001f && again.Kind == heater.Kind, "its cell and charge are kept and put back");
                CellPower.GateKinds["probe_better_cell"] = CellPower.ChargeOf(CellPower.PowerCell) * 2f; int took = 0; CellPower.TakeCell = kind => { if (kind != "probe_better_cell") return false; took++; return true; }; bool no2 = L().Refill(); L().Put(new HeadLamp.Kept { worn = true }); bool up = L().Refill(); Check22(!no2 && up && took == 1 && Mathf.Abs(L().LeftS - LampFullS * 2f) < 1f, $"a better cell of the same shape is refused while the lamp has charge, and fits the empty lamp: {L().LeftS / 60f:0} min of light instead of {LampFullS / 60f:0}");
                CellPower.TakeCell = fromPack; CellPower.GateKinds.Remove("probe_better_cell"); L().Put(LampKept(lampOn, LampFullS));
            }
            }
            // ---- one he finds: laid on the snow as the machines' drops are, taken by walking over it ----
            {
                var sr = CrashWatchPatrol.I.Swarm; int Own() => inv.Inv.CountOf(HeadLamp.ThingId); if (L().On) L().Click(); SetCells(0); var at = T.Player.transform.position;
                var d1 = sr ? GE.Survival.Swarm.GroundDrops.Lay(HeadLamp.ThingId, 1, at, sr.Host, Vector3.zero) : null; yield return Go(2f); Check22(d1 != null && Own() == 1 && L().Worn, "FORCED: a head light laid at his feet while he wears one: taken, and it stays in the pack");
                L().TakeOff(); yield return Go(0.3f); Check22(Own() == 0 && L().Worn && !L().On && L().Power.Empty && L().Lens.gameObject.activeInHierarchy, "FORCED: the worn one taken off: the found one goes on his head at once, dark and empty");
                L().TakeOff(); yield return Go(0.3f); Check22(!L().Worn, "none in the pack: none on his head"); at = T.Player.transform.position; var d2 = sr ? GE.Survival.Swarm.GroundDrops.Lay(HeadLamp.ThingId, 1, at, sr.Host, Vector3.zero) : null; yield return Go(2f);
                Check22(d2 != null && Own() == 0 && L().Worn && L().Power.Empty, "FORCED: a head light laid at his feet while he wears none: walked over, and worn at once, empty"); yield return Tap(Key.U); bool dark = !L().On; SetCells(1); yield return Tap(Key.U); Check22(dark && L().On && Cells() == 0, "it works as the made one: dark without a cell, U with a cell lights it");
            }
            // ---- its sign on the one HUD: full, half, empty ----
            {
                var hud = Object.FindAnyObjectByType<GameHud>(); var top = hud && hud.look ? hud.look.top : null; if (!top) Check22(false, "the one HUD is in this world");
                else
                {
                    HudTopLook.Sign own = null; Texture2D disc = null;
                    if (!top.signs.Exists(x => x.name == HeadLamp.HudName))
                    { // the HUD's list has no row for it before its picture comes: the probe's own row for the run, a plain disc on another sign's plate; taken out again below
                        disc = new Texture2D(64, 64, TextureFormat.RGBA32, false); for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) disc.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(14f - new Vector2(x - 31.5f, y - 31.5f).magnitude))); disc.Apply();
                        var like = top.signs.Find(x => x.good && x.timed); own = new HudTopLook.Sign { name = HeadLamp.HudName, good = true, timed = true, plate = like != null ? like.plate : null, picture = disc }; top.signs.Add(own); top.Touch();
                    }
                    Say($"  the HUD's list {(own == null ? "has its own row for the head light" : "has NO row for the head light yet: FORCED a stand-in row, a plain disc for its picture")}; HudSigns.HeadLight is '{HudSigns.HeadLight}', the lamp says '{HeadLamp.HudName}'"); Check22(HudSigns.HeadLight == HeadLamp.HudName, "the HUD and the lamp call the sign by one name");
                    yield return Stand(4.5f, 0.5f, 8f); var cam = Cam(); var rt = new RenderTexture(1920, 1080, 24); 
                    foreach (var (tag, share) in new[] { ("full", 1f), ("half", 0.5f), ("empty", 0f) })
                    {
                        if (share == 1f) { L().Put(new HeadLamp.Kept { worn = true }); SetCells(0); CellPower.DebugCells = 1; yield return Tap(Key.U); Check22(L().On && CellPower.DebugCells == 0, "a cell of lamp.debug_cells lights it"); } else if (share > 0f) L().Put(LampKept(true, LampFullS * share)); else { L().Put(LampKept(true, 0.5f)); yield return Go(1f); }
                        yield return Go(1f); LoopInventory.StillCam = cam; LoopInventory.StillMode = true; var old = cam.targetTexture; cam.targetTexture = rt; for (int i = 0; i < 4; i++) yield return null; Canvas.ForceUpdateCanvases(); cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; bool drawn = hud.GetComponentInChildren<Canvas>().renderMode == RenderMode.ScreenSpaceCamera; LoopInventory.StillMode = false; LoopInventory.StillCam = null; Check22(drawn, "the HUD is drawn into the picture");
                        string f = Path.GetFullPath(LampDir + $"seed{T.Seed}_8_sign_{tag}.png"); File.WriteAllBytes(f, tex.EncodeToPNG()); Object.DestroyImmediate(tex); Say($"  still {f}: {L().LeftS:0} of {L().Power.FullS:0} s left, light {(L().On ? "on" : "off")}");
                    }
                    if (own != null) { top.signs.Remove(own); top.Touch(); yield return null; Object.Destroy(disc); } rt.Release(); Object.Destroy(rt);
                }
            }
            Object.Destroy(walls.gameObject); In5.End(); Time.captureFramerate = 0; CrashWatchPatrol.ProbeHold = false; O.Clock.Paused = false;
        }
    }
}
