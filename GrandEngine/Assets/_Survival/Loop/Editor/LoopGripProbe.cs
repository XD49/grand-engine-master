using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // HAND-HOLD gate (Lead 12-17), Survival_Loop by day, real input only (GateInput): the axe drawn (its number), at rest, swung
    // overhead at lying wood and sideways at a standing tree (the top and the hit shot side + front by a close-up camera, the
    // palm to the handle and the head to the aimed point measured), left to rest until it goes to the back (the worst move in a
    // frame); then a stick taken in the hand, a round across the arms, a trunk dragged; then F7 to the next body and the axe again.
    // A close-up sheet (reports/loop/grip/hand_hold_check.png): each pose a side | front pair, two pairs a row.
    // WINDOWED: Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GripProbe
    public static partial class LoopTools
    {
        public static void GripProbe()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            if (st == null) { Debug.LogError("GRIP: LoopSceneTools not found"); EditorApplication.Exit(1); return; }
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(GripRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // ---- the close-up camera and the sheet ----
        static Camera gripCam; static Texture2D gripSheet; static int gripN; static readonly List<string> gripNames = new List<string>();
        static GameObject aimDot;
        const int GT = 400, GCols = 4, GRows = 7;
        static void GripShot(string name)
        {
            var o = O; var pl = o.Valley.Player.transform; var g = O.Valley.Ground;
            if (!gripCam)
            {
                var go = new GameObject("GripCloseUp"); gripCam = go.AddComponent<Camera>(); gripCam.enabled = false; gripCam.fieldOfView = 46f; gripCam.nearClipPlane = 0.05f; gripCam.farClipPlane = 60f;
                gripSheet = new Texture2D(GT * GCols, GT * GRows, TextureFormat.RGB24, false); gripSheet.SetPixels32(new Color32[gripSheet.width * gripSheet.height]);
            }
            var grip = L ? L.GetComponent<LoopGrip>() : null;
            if (aimDot) aimDot.SetActive(grip && grip.HasAim); if (aimDot && grip && grip.HasAim) aimDot.transform.position = grip.AimAt;
            var c = pl.position + Vector3.up * 1.35f;
            foreach (var side in new[] { true, false })
            {
                var dir = side ? pl.right : pl.forward; var at = c + dir * 3.3f; float gy = g.SurfaceHeight(at.x, at.z) + 0.4f; if (at.y < gy) at.y = gy;
                gripCam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(c - at));
                var rt = RenderTexture.GetTemporary(GT, GT, 24); gripCam.targetTexture = rt; gripCam.Render(); gripCam.targetTexture = null;
                var prev = RenderTexture.active; RenderTexture.active = rt;
                int k = gripN; if (k < GCols * GRows) gripSheet.ReadPixels(new Rect(0, 0, GT, GT), (k % GCols) * GT, (GRows - 1 - k / GCols) * GT, false);
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); gripN++;
            }
            if (aimDot) aimDot.SetActive(false);
            gripNames.Add(name); Debug.Log($"GRIP shot {gripNames.Count}: {name} (palm to handle {(grip ? grip.PalmCm : -1f):0.0} cm{(grip && grip.HasAim ? $", head to aim {Vector3.Distance(grip.HeadAt, grip.AimAt) * 100f:0.0} cm" : "")})");
        }
        static void GripSave()
        {
            if (!gripSheet) return; gripSheet.Apply(false);
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/grip")); Directory.CreateDirectory(dir);
            var p = Path.Combine(dir, "hand_hold_check.png"); File.WriteAllBytes(p, gripSheet.EncodeToPNG());
            Debug.Log($"GRIP sheet: {p} (side | front pairs, two a row: {string.Join(" | ", gripNames)})");
        }

        // holds the mouse until the swing's top and hit have been shot (the n-th swing: the first is the quick draw), then lets go
        static IEnumerator SwingShots(string what, int swingN, System.Func<bool> stop)
        {
            var sw = L.GetComponent<LoopSwing>(); var grip = L.GetComponent<LoopGrip>(); int seen = 0; float last = -1f, tp = Time.time; bool topShot = false, hitShot = false;
            int st0 = grip.DigStrikes; float tHit = -1f, tHead = -1f, headAtHit = -1f; // FOLLOW-UP 1: the press to the tree's hit and to the drawn head's arrival, the first swing
            GateInput.Mouse(true);
            while (Time.time - tp < 40f && !(topShot && hitShot) && !stop())
            {
                Warm(); yield return null;
                float t = sw.SwingT; if (t >= 0f && (last < 0f || t < last)) seen++;
                if (tHit < 0f && grip.DigStrikes != st0) { tHit = Time.time - tp; headAtHit = grip.HasAim ? Vector3.Distance(grip.HeadAt, grip.AimAt) * 100f : -1f; }
                if (tHead < 0f && seen == 1 && t >= 0f && t >= sw.SwingUp + sw.SwingStrike) tHead = Time.time - tp;
                if (seen == swingN && t >= 0f)
                {
                    if (!topShot && last >= 0f && last < sw.SwingUp && t >= sw.SwingUp) { topShot = true; GripShot($"{what}: the top"); }
                    if (!hitShot && last >= 0f && last < sw.SwingUp + sw.SwingStrike && t >= sw.SwingUp + sw.SwingStrike) { hitShot = true; GripShot($"{what}: the hit"); Debug.Log($"GRIP {what}: the hit at {sw.SwingUp + sw.SwingStrike:0.000} s into the swing (up {sw.SwingUp:0.000} + strike {sw.SwingStrike:0.000})"); }
                }
                last = t;
            }
            GateInput.Mouse(false); yield return Frames(4);
            Debug.Log($"GRIP TIMING {what}: press to the tree's hit {tHit:0.000} s, press to the drawn head's arrival (the swing clock at the strike) {tHead:0.000} s, the head {headAtHit:0.0} cm from the aim on the hit frame");
            if (tHit >= 0f && tHead >= 0f) Check(Mathf.Abs(tHit - tHead) <= 0.04f, $"{what}: the drawn head arrives on the hit (press to hit {tHit:0.000} s, head {tHead:0.000} s)");
            Check(topShot && hitShot, $"{what}: the top and the hit shot (swing {swingN})");
        }

        static void PrintSamples(LoopGrip grip, int from, string what)
        {
            for (int i = from; i < grip.Samples.Count; i++)
            {
                var s = grip.Samples[i];
                Debug.Log($"GRIP {what} {(s.Side ? "side" : "overhead")} {s.Phase}{(s.HandW < 1f ? $" (coming out of the back, {s.HandW:0.00})" : "")}: palm to handle {s.PalmCm:0.0} cm, head to aim {s.HeadAimCm:0.0} cm, edge to aim {s.EdgeAimCm:0.0} cm, forearm twist {s.TwistDeg:0} deg, wrist {s.WristDeg:0} deg, lean {s.LeanDeg:0} deg, shoulder steer {s.SteerDeg:0} deg, shoulder to aim {s.ArmToAimM:0.00} m");
            }
        }

        static IEnumerator AxeBeats(string bodyName, bool full)
        {
            var rig = W; var o = O; var axe = rig.GetComponent<WoodAxe>(); var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var fire = N.Camp;
            var grip = L.GetComponent<LoopGrip>(); var k = K;
            int at = AxePlace(); Check(at >= 0, $"[{bodyName}] the axe in the bar (place {at + 1})");
            if (at < 0) yield break;
            if (!k.AxeInHand) yield return GateInput.Tap(GateInput.Digit(at)); yield return Seconds(0.5f);
            Check(k.AxeInHand && grip.InHand, $"[{bodyName}] the axe drawn: in the hand (weight {grip.HandW:0.00}, palm to handle {grip.PalmCm:0.0} cm)");
            { var dg = o.Dig; var pk = (Transform)typeof(GE.Survival.Dig2.Dig2Rig).GetField("pick", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(dg);
              Debug.Log($"GRIP state: dig ready {dg.Ready}, tool {dg.Tool}, stowed {dg.Stowed}, stowIdle {dg.StowIdle}, onBack {dg.OnBack}, pick {(pk ? $"{pk.name} active {pk.gameObject.activeSelf} under '{(pk.parent ? pk.parent.name : "-")}' (player '{pl.name}')" : "null")}, grip on {grip.On} enabled {grip.isActiveAndEnabled}"); }
            GripShot($"[{bodyName}] the axe at rest in the hand");
            float restPalm = grip.PalmCm;

            // overhead at lying wood: a 14 cm trunk laid 1.6 m ahead
            int s0 = grip.Samples.Count;
            var fwd = Flat(pl.forward).normalized; var mid = pl.position + fwd * 2.6f + pl.right * 0.8f; mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.07f;
            var lax = pl.right; var log = rig.W.MakeOf("trunk", 14f, 2.5f, 0.3f, mid - lax * 1.25f, mid + lax * 1.25f); rig.W.Pieces.Add(log); rig.PlaceAt(log, mid, lax);
            yield return Frames(6);
            var stand = mid - fwd * 1.0f; stand.y = g.SurfaceHeight(stand.x, stand.z);
            yield return Walk(stand, 0.25f, 40f); yield return Aim(log.Mid + Vector3.up * log.R, 0.5f); yield return Frames(3);
            yield return SwingShots($"[{bodyName}] overhead at lying wood", 2, () => false);
            PrintSamples(grip, s0, $"[{bodyName}]");

            // sideways at a standing tree (stops before it falls)
            WoodAxe.Standing tree = null; float bd = float.MaxValue;
            foreach (var s in axe.Trees) { if (s.Falling || !s.Go || s.Swings > 0) continue; float d = Flat(s.At - pl.position).magnitude; if (d > 3f && d < 60f && s.Need >= 4 && d < bd) { bd = d; tree = s; } }
            Check(tree != null, $"[{bodyName}] a standing tree to swing at ({(tree != null ? $"{tree.ButtCm:0} cm, need {tree.Need}" : "none")})");
            if (tree != null)
            {
                s0 = grip.Samples.Count;
                yield return Walk(Stop(tree.At, 1.2f + tree.ButtCm * 0.005f), 0.3f, 120f); yield return Aim(tree.At + Vector3.up * 1.4f); yield return Frames(3);
                var tr = tree; yield return SwingShots($"[{bodyName}] sideways at a standing tree", 2, () => tr.Falling);
                PrintSamples(grip, s0, $"[{bodyName}]");
            }

            if (!full) yield break;
            // rest, then to the back: the worst move of the axe in a frame (body-local), and when it went
            var pick = (Transform)typeof(GE.Survival.Dig2.Dig2Rig).GetField("pick", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o.Dig);
            yield return Frames(20); // the swing's recovery
            float tr0 = Time.time, worst = 0f, wentAt = -1f; Vector3 lastL = pl.InverseTransformPoint(pick.position); bool shotMid = false, shotRest = false;
            while (Time.time - tr0 < 3f)
            {
                yield return null; var l = pl.InverseTransformPoint(pick.position); worst = Mathf.Max(worst, Vector3.Distance(l, lastL)); lastL = l;
                if (wentAt < 0f && grip.HandW <= 0f) wentAt = Time.time - tr0;
                if (!shotMid && grip.HandW < 0.6f && grip.HandW > 0.2f) { shotMid = true; GripShot($"[{bodyName}] going to the back"); }
                if (!shotRest && Time.time - tr0 > 0.6f && grip.HandW >= 1f) { shotRest = true; GripShot($"[{bodyName}] at rest after the swings"); }
            }
            GripShot($"[{bodyName}] on the back");
            Check(wentAt > 0f && worst < 0.2f, $"[{bodyName}] to the back {wentAt:0.00} s after standing still (Dig2's own 1.5 s from the last use), the worst move in a frame {worst * 100f:0.0} cm (no pop)");
            Check(restPalm >= 0f && restPalm < 6f, $"[{bodyName}] at rest the handle through the fist ({restPalm:0.0} cm from the palm's centre)");
        }

        static IEnumerator GripRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || I == null || I.Inv == null || L == null) && Time.time - t < 120f) yield return null;
            var rig = W; var o = O; var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var ls = L.settings;
            Time.captureFramerate = 30; ls.runEndsWhenFireDies = false;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            aimDot = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(aimDot.GetComponent<Collider>()); aimDot.transform.localScale = Vector3.one * 0.07f;
            var dm = new Material(Shader.Find("Universal Render Pipeline/Unlit")); dm.SetColor("_BaseColor", new Color(1f, 0.1f, 0.1f)); aimDot.GetComponent<Renderer>().sharedMaterial = dm; aimDot.SetActive(false);
            var mq = Object.FindAnyObjectByType<ColdMannequin>(); var grip = L.GetComponent<LoopGrip>();
            Check(grip != null, "LoopGrip is on the loop");
            string body0 = mq && mq.Rig ? mq.Rig.BodyName : "?"; Debug.Log($"GRIP body: {body0} (of {(mq && mq.Rig ? mq.Rig.BodyCount : 0)}), the plain body setting '{mq?.body}'");
            if (I.Inv.CountOf("axe") == 0) { I.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); yield return Frames(3); }

            yield return AxeBeats(body0, true);

            // ---- held wood: a stick in the hand, a round across the arms, a trunk dragged ----
            var k = K; if (k.AxeInHand) yield return GateInput.Tap(GateInput.Digit(AxePlace())); yield return Seconds(0.4f);
            {
                var fwd = Flat(pl.forward).normalized; var mid = pl.position + fwd * 1.4f; mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.03f; var ax = pl.right * 0.45f;
                var stick = rig.W.MakeOf("stick", 3f, 0.9f, 0.2f, mid - ax, mid + ax); rig.W.Pieces.Add(stick); rig.PlaceAt(stick, mid, ax.normalized); yield return Frames(6);
                yield return Walk(Beside(stick, 0.8f), 0.25f, 30f); yield return Aim(stick.Mid, 0.5f); yield return Frames(3);
                Debug.Log($"GRIP stick: aimed {(rig.Aimed != null ? rig.Aimed.Name + " #" + rig.Aimed.Id : "nothing")} (the stick is #{stick.Id})");
                yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                int sp = -1; for (int i = 0; i < I.Inv.Size; i++) if (I.Inv.Slots[i].Id == "stick") sp = i;
                Debug.Log($"GRIP stick: F put it {(sp >= 0 ? $"in the bar (place {sp + 1})" : "nowhere on the bar")}; its key puts one in the hand");
                if (sp >= 0 && sp < 10) yield return GateInput.Tap(GateInput.Digit(sp)); yield return Seconds(0.8f);
                stick = rig.Live ?? (rig.Hands.Count > 0 ? rig.Hands[rig.Hands.Count - 1] : stick);
                Check(rig.Hands.Contains(stick), $"a stick taken in the hand ({rig.Hands.Count} in the hands)");
                Debug.Log($"GRIP stick in the hand: pose '{grip.WoodPose}', palm to the held stick {grip.WoodHandCm:0.0} cm (its physics twin), to the fire model's stick {grip.WoodModelCm:0.0} cm; the shoulder to the hold's grip point {grip.WoodReachM:0.00} m, the arm {grip.ArmM:0.00} m; the grip point {grip.WoodTargetLocal} (body-local)");
                GripShot("a stick in the hand (looking down at where it lay)");
                Debug.Log($"GRIP SIZE-C: the drawn wood radius x {LoopGrip.WoodLook:0.00} (SizeLook.Wood; 1 = off or not merged yet): the hands go on the drawn surface");
                yield return Aim(pl.position + Flat(pl.forward).normalized * 6f + Vector3.up * 1.5f, 1f); yield return Seconds(0.6f);
                Debug.Log($"GRIP stick, the view level: palm to the held stick {grip.WoodHandCm:0.0} cm ({(grip.WoodLeftHand ? "left" : "right")} hand); the shoulder to the grip point {grip.WoodReachM:0.00} m, the arm {grip.ArmM:0.00} m; the grip point {grip.WoodTargetLocal} (body-local)");
                GripShot("a stick in the hand (the view level)");
                Check(grip.WoodPose == "hand" && grip.WoodHandCm >= 0f && grip.WoodHandCm < 8f, $"the stick sits in the hand ({grip.WoodHandCm:0.0} cm from the palm)");
                yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f); // put it down
                if (rig.Hands.Contains(stick)) yield return GateInput.Tap(Key.G); yield return Seconds(0.6f);
            }
            {
                var fwd = Flat(pl.forward).normalized; var mid = pl.position + fwd * 1.6f; mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.13f; var ax = Vector3.Cross(Vector3.up, fwd) * 0.5f;
                var round = rig.W.MakeOf("round", 25f, 1f, 0.3f, mid - ax, mid + ax); rig.W.Pieces.Add(round); rig.PlaceAt(round, mid, ax.normalized); yield return Frames(10);
                yield return Walk(Beside(round, 0.9f), 0.25f, 40f); yield return Aim(round.Mid + Vector3.up * round.R, 0.5f); yield return Frames(3);
                yield return GateInput.Tap(Key.F); yield return Seconds(1.0f);
                Debug.Log($"GRIP round: hands {rig.Hands.Count}, pose '{grip.WoodPose}', right palm {grip.WoodHandCm:0.0} cm, left palm {grip.WoodLeftCm:0.0} cm from it");
                GripShot($"a round ({(rig.Hands.Contains(round) ? "in the hands" : "not taken")})");
                Check(rig.Hands.Contains(round) && grip.WoodPose == "across" && grip.WoodHandCm < 10f && grip.WoodLeftCm < 10f, $"the round across the arms, the hands under it (right {grip.WoodHandCm:0.0}, left {grip.WoodLeftCm:0.0} cm)");
                yield return GateInput.Tap(Key.Q); yield return Seconds(1.0f);
            }
            {
                WoodAxe.Standing thin = null; var axe = rig.GetComponent<WoodAxe>(); float bd = float.MaxValue;
                WoodPiece trunk = null; foreach (var p in rig.W.Pieces) if (p.Kind == "trunk" && p.Len > 2f && !rig.Hands.Contains(p)) { float d = Flat(p.Mid - pl.position).magnitude; if (d < bd) { bd = d; trunk = p; } }
                if (trunk != null)
                {
                    yield return TakeEnd(trunk, Flat(trunk.A - pl.position).magnitude < Flat(trunk.B - pl.position).magnitude);
                    if (rig.Dragged == trunk)
                    {
                        var to = pl.position + Flat(pl.forward).normalized * 3f; yield return Walk(to, 0.3f, 10f); yield return Seconds(0.3f);
                        Debug.Log($"GRIP drag: pose '{grip.WoodPose}', palm to the dragged end {grip.WoodHandCm:0.0} cm");
                        GripShot("dragging a trunk by its end");
                        Check(grip.WoodPose == "drag", $"dragging: the hand goes to the end ({grip.WoodHandCm:0.0} cm from it)");
                        yield return GateInput.Tap(Key.F); yield return Frames(5);
                    }
                    else Check(false, "a trunk taken by its end to drag");
                }
            }

            // ---- the other body (F7), the axe again (the hands emptied first: anything held hangs the axe on the back) ----
            for (int i = 0; i < 4 && (rig.Hands.Count > 0 || rig.Dragged != null); i++) { yield return GateInput.Tap(rig.Dragged != null ? Key.F : Key.G); yield return Seconds(0.6f); }
            Debug.Log($"GRIP hands before the other body: {rig.Hands.Count}, dragged {(rig.Dragged != null ? rig.Dragged.Name : "-")}");
            if (mq && mq.Rig && mq.Rig.BodyCount > 1)
            {
                yield return GateInput.Tap(Key.F7); yield return Seconds(1.0f);
                string body1 = mq.Rig.BodyName; Debug.Log($"GRIP body now: {body1}");
                Check(body1 != body0, $"F7 put another body on ({body0} -> {body1})");
                yield return AxeBeats(body1, false);
            }

            // the head can reach about arm + handle (0.64 + 0.78 m) from the shoulder, plus the lean: past that it falls short by geometry
            foreach (var s in grip.Samples) if (s.Phase == "hit")
            {
                if (s.ArmToAimM <= 1.45f) Check(s.HeadAimCm >= 0f && s.HeadAimCm < 10f, $"{(s.Side ? "side" : "overhead")} hit in reach ({s.ArmToAimM:0.00} m from the shoulder): the head on the aimed point ({s.HeadAimCm:0.0} cm, edge {s.EdgeAimCm:0.0} cm)");
                else Debug.Log($"GRIP GAP {(s.Side ? "side" : "overhead")} hit out of reach ({s.ArmToAimM:0.00} m from the shoulder): the head {s.HeadAimCm:0.0} cm short of the aimed point");
            }
            foreach (var s in grip.Samples) if (s.HandW >= 1f) Check(s.PalmCm < 6f, $"{(s.Side ? "side" : "overhead")} {s.Phase}: the handle through the fist ({s.PalmCm:0.0} cm)");
            GripSave(); Done();
        }
    }
}
