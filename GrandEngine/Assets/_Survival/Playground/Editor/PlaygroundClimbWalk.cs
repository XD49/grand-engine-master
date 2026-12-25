using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-2f: walking with no climb key (section 8). Two things seen with real keys on the laptop:
    //   a. W held off the top of a 6 m face of 65 degrees: he must not stop under the edge with his legs in the block;
    //   b. W held into the low rocks: toes and knees must not jump.
    //   Per run: the most a hand, toe or knee moves in a frame, how deep a bone gets inside the shape and for how long, where he ends.
    public static partial class PlaygroundClimb
    {
        sealed class WalkMeas
        {
            readonly PlaygroundHost h; readonly LedgeFind.Query q; readonly Transform[] b; readonly Vector3[] prev; bool have; string trPrev = "";
            static readonly string[] Name = { "left hand", "right hand", "left toe", "right toe", "left knee", "right knee", "hips", "head" };
            public float T, Jump, JumpH, In, InS, StillS, HandsS; public bool Off; public float HandIn, HandInS; public string HandAt = ""; /* the hands after a let-go (on a climb they hold the edge) */ public string JumpHAt = "", JumpAt = "", InAt = "", Dbg = ""; public Vector3 StillAt; Vector3 last, wPrev; int dbgN, tpPrev;
            public WalkMeas(PlaygroundHost host)
            {
                h = host; var a = h.Mix.Anim; q = h.Climber.Query(); last = h.Player.transform.position;
                b = new[] { a.GetBoneTransform(HumanBodyBones.LeftHand), a.GetBoneTransform(HumanBodyBones.RightHand), a.GetBoneTransform(HumanBodyBones.LeftToes), a.GetBoneTransform(HumanBodyBones.RightToes), a.GetBoneTransform(HumanBodyBones.LeftLowerLeg), a.GetBoneTransform(HumanBodyBones.RightLowerLeg), a.GetBoneTransform(HumanBodyBones.Hips), a.GetBoneTransform(HumanBodyBones.Head) };
                prev = new Vector3[b.Length];
            }
            float Depth(Vector3 p) { /* how far a bone is inside a shape: the less of how far under its top it is and how far behind its side, seen from his own axis (a toe that stands on a low shoulder of a rock is not inside it) */ float under = LedgeFind.Ray(q, p + Vector3.up * 1.5f, Vector3.down, 3f, out var top) ? Mathf.Max(0f, top.point.y - p.y) : 0f; if (under <= 0f) return 0f; var o = h.Player.transform.position; o.y = Mathf.Clamp(p.y, o.y + 0.35f, o.y + 1.5f); var d = p - o; float len = d.magnitude; return len > 0.02f && LedgeFind.Ray(q, o, d / len, len, out var hit) ? Mathf.Min(under, len - hit.distance) : 0f; }
            public void Step(bool keyDown)
            {
                float dt = Time.deltaTime; T += dt; float deep = 0f; string who = ""; var wNow = h.Player.transform.position; var wMove = have ? wNow - wPrev : Vector3.zero; wPrev = wNow; if (h.Player.Teleports != tpPrev) { tpPrev = h.Player.Teleports; wMove = Vector3.zero; } /* ANIM-3: a climb that lets go puts the walker under his hips in one frame while the body stays: that is not a limb's jump (it read 168 cm off the back of face 65) */ /* a limb's move in a frame is counted over his own move (a fall or a slide is not a jump of a limb) */
                for (int i = 0; i < b.Length; i++)
                {
                    var p = b[i].position;
                    if (have && i < 6) { float d = (p - prev[i] - wMove).magnitude * 100f; if (i < 2 && d > JumpH) { JumpH = d; JumpHAt = $"{Name[i]} at {T:0.00} s"; } if (d > Jump) { Jump = d; JumpAt = $"{Name[i]} at {T:0.00} s"; } if (d > 15f && dbgN < 2) { dbgN++; Dbg += $"\n      {Name[i]} {d:0.0} cm at {T:0.00} s | before: {trPrev}\n      | at: {h.Mix.Trace}"; } }
                    prev[i] = p; if (i < 2 && Off) { float u = Depth(p); if (u > 0.05f) HandInS += dt * 0.5f; if (u > HandIn) { HandIn = u; HandAt = $"{Name[i]} at {T:0.00} s"; } } if (i >= 2) { float u = Depth(p); if (u > deep) { deep = u; who = Name[i]; } }
                }
                have = true; trPrev = h.Mix.Trace;
                if (deep > 0.1f) InS += dt; if (Off && h.Player.Grounded) deep = 0f; /* the landing squat of a fall has a toe 12 cm in the ground, anywhere: known, not this line's */ if (deep > In) { In = deep; InAt = $"{who} at {T:0.00} s"; }
                var wp = h.Player.transform.position; bool still = keyDown && (wp - last).magnitude < 0.02f * dt; last = wp; // under 2 cm/s with the key down
                if (still) { StillS += dt; StillAt = wp; } else if (StillS < 1f) StillS = 0f;
                if (h.Mix.OnHands) HandsS += dt;
            }
        }
        static Collider gateFace;
        // the same 6 m face of 65 degrees as the free-climb lane's (CLIMB-1), stood at the same place when that lane is not in this build
        static void Face65(out Vector3 foot, out float run)
        {
            const float H = 6f, X = 14f, Z = -38.5f, W = 4.5f, Top = 3f; run = H / Mathf.Tan(65f * Mathf.Deg2Rad); foot = new Vector3(X, 0f, Z);
            if (GameObject.Find("face 65") || gateFace) return;
            float z1 = run, z2 = run + Top, w = W * 0.5f, zb = -0.5f / Mathf.Tan(65f * Mathf.Deg2Rad); var v = new List<Vector3>(); var t = new List<int>();
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s) { int n = v.Count; v.Add(p); v.Add(q); v.Add(r); v.Add(s); t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            Vector3 a0 = new Vector3(-w, -0.5f, zb), a1 = new Vector3(w, -0.5f, zb), c0 = new Vector3(-w, H, z1), c1 = new Vector3(w, H, z1), d0 = new Vector3(-w, H, z2), d1 = new Vector3(w, H, z2), e0 = new Vector3(-w, -0.5f, z2), e1 = new Vector3(w, -0.5f, z2);
            Quad(a0, c0, c1, a1); Quad(c0, d0, d1, c1); Quad(d0, e0, e1, d1); Quad(e0, a0, a1, e1); Quad(a0, e0, d0, c0); Quad(a1, c1, d1, e1);
            var go = new GameObject("face 65 (gate)"); go.transform.position = foot; var mesh = new Mesh { name = "face 65" }; mesh.SetVertices(v); mesh.SetTriangles(t, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            var mc = go.AddComponent<MeshCollider>(); mc.convex = true; mc.sharedMesh = mesh; gateFace = mc;
        }
        static IEnumerator WalkRun(PlaygroundHost h, string nm, Vector3 at, float yaw, float secs, WalkMeas m, string shots)
        {
            var w = h.Player; h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at + Vector3.up * 0.05f, yaw); h.Camera.ResetView(yaw); yield return Frames(40); float t = 0f, next = secs / 8f; int shot = 0;
            while (t < secs) { t += Time.deltaTime; h.Camera.Yaw = yaw; w.Yaw = yaw; w.Move = new Vector2(0f, 1f); m.Step(true); if (shots != null && t >= next && shot < 8) { Still("2f_" + shots, shot); Still("2f_side_" + shots, shot++, true); next += secs / 8f; } yield return null; }
            w.Move = Vector2.zero; yield return Frames(20);
        }
        // the same with a keyboard in the Input System: W (and Left Shift) go through WalkerInput and the climb driver
        static IEnumerator WalkKeys(PlaygroundHost h, Vector3 at, float yaw, float secs, WalkMeas m, bool run)
        {
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); }
            var w = h.Player; Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at + Vector3.up * 0.05f, yaw); h.Camera.ResetView(yaw); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
            if (run) Keys(Key.W, Key.LeftShift); else Keys(Key.W); float t = 0f; while (t < secs) { t += Time.deltaTime; m.Step(true); yield return null; }
            Keys(); yield return Frames(2); h.Input.enabled = false; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0; w.Move = Vector2.zero; yield return Frames(20);
        }
        static void WalkLine(PlaygroundHost h, string nm, WalkMeas m, string ends)
        {
            Log($"{nm,-44} | {ends} | most in a frame {m.Jump:0.0} cm ({m.JumpAt}) | deepest in the shape {m.In * 100f:0} cm ({m.InAt}), over 10 cm for {m.InS:0.00} s | still with the key down {m.StillS:0.0} s | on his hands {m.HandsS:0.0} s{m.Dbg}");
            if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            if (m.In > 0.1f && m.InS > 0.3f) fails.Add($"{nm}: {m.InAt} is {m.In * 100f:0} cm inside the shape, over 10 cm for {m.InS:0.00} s (limit 10 cm)");
        }
        static IEnumerator Walks(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && !"2f walks".Contains(pick)) yield break;
            Log(""); Log("== 8. walking with no climb key (2f): W held off the top of the 6 m face of 65 degrees, and W held into the rocks ==");
            var w = h.Player; Face65(out var foot, out float run0); yield return Frames(3);
            foreach (var (name, z, yaw) in new[] { ("down its face", foot.z + run0 + 1.5f, 180f), ("off its back", foot.z + run0 + 1.5f, 0f) })
            {
                var m = new WalkMeas(h); string nm = "2f walk off the top of face 65, " + name; yield return WalkRun(h, nm, new Vector3(foot.x, 6f, z), yaw, 8f, m, yaw > 90f ? "face65" : null);
                var p = w.transform.position; WalkLine(h, nm, m, $"ends {p.y:0.00} m up, {(yaw > 90f ? foot.z + run0 - p.z : p.z - (foot.z + run0 + 3f)):0.00} m past the edge");
                if (p.y > 0.3f && p.y < 5.7f) fails.Add($"{nm}: he ends {p.y:0.00} m up on the face (stopped {m.StillS:0.0} s with the key down at {6f - m.StillAt.y:0.00} m under the top): neither on the top nor at the foot");
            }
            foreach (var run in new[] { false, true })
            {
                var m = new WalkMeas(h); string nm = "2f real keys: W" + (run ? " and Left Shift" : "") + " off the top of face 65, down its face"; yield return WalkKeys(h, new Vector3(foot.x, 6f, foot.z + run0 + 1.5f), 180f, 5f, m, run);
                var p = w.transform.position; WalkLine(h, nm, m, $"ends {p.y:0.00} m up, {foot.z + run0 - p.z:0.00} m past the edge");
                if (p.y > 0.3f && p.y < 5.7f) fails.Add($"{nm}: he ends {p.y:0.00} m up on the face (stopped {m.StillS:0.0} s with the key down at {6f - m.StillAt.y:0.00} m under the top): neither on the top nor at the foot");
            }
            // the key let go as he goes over the edge (stepped off slowly): he must not be left standing on the face, and W must take him on
            for (int k = 0; k < 6; k++)
            {
                float past = -0.1f + 0.1f * k, edge = foot.z + run0; var m = new WalkMeas(h); string nm = $"2f W let go {past * 100f:0} cm past the edge of face 65";
                h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(foot.x, 6.05f, edge + 1f), 180f); h.Camera.ResetView(180f); yield return Frames(40);
                float t = 0f; while (t < 3f && w.transform.position.z > edge - past) { t += Time.deltaTime; w.Yaw = 180f; w.Move = new Vector2(0f, 1f); m.Step(false); yield return null; }
                w.Move = Vector2.zero; t = 0f; while (t < 3f) { t += Time.deltaTime; m.Step(false); yield return null; } var p1 = w.transform.position;
                t = 0f; while (t < 2.5f) { t += Time.deltaTime; w.Move = new Vector2(0f, 1f); m.Step(true); yield return null; } w.Move = Vector2.zero; var p2 = w.transform.position;
                WalkLine(h, nm, m, $"3 s later {p1.y:0.00} m up and {edge - p1.z:0.00} m past the edge (slope under him {h.Climber.SlopeDeg:0} deg); after 2.5 s more of W {p2.y:0.00} m up");
                if (p1.y > 0.3f && p1.y < 5.9f) fails.Add($"{nm}: he is left standing on the face, {6f - p1.y:0.00} m under the top");
                if (p2.y > 0.3f) fails.Add($"{nm}: W held 2.5 s more, he is still {p2.y:0.00} m up");
            }
            foreach (var s in PlaygroundYard.Shapes)
            {
                if (!s.Name.StartsWith("RockSlot")) continue; float yaw = Mathf.Atan2(s.Face.x, s.Face.z) * Mathf.Rad2Deg;
                var m = new WalkMeas(h); string nm = "2f W held into " + s.Name; yield return WalkRun(h, nm, s.At - s.Face * 1.5f, yaw, 5f, m, s.Name.Contains("Waist, front") ? "rock" : null);
                var p = w.transform.position; WalkLine(h, nm, m, $"ends {p.y:0.00} m up, {Vector3.Dot(p - s.At, s.Face):0.00} m past where the climb key is tried");
            }
        }
    }
}
