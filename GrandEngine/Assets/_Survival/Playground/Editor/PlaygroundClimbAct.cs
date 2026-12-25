using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-FOOD-1: the arm movements (the injector; eating, setting down, picking up and searching once their clips are in). Alone: ANIM2_PICK="arms"
    public static partial class PlaygroundClimb
    {
        /// <summary>How far a point is outside his trunk's skin, m (under 0: inside), on the mesh as it stands now</summary>
        static float OffTrunk(MixBody M, Vector3 p, out Vector3 normal, bool head = false)
        {
            var trunk = new HashSet<Transform>(); foreach (var b in head ? new[] { HumanBodyBones.Head } : new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.LeftShoulder, HumanBodyBones.RightShoulder }) { var t = M.Anim.GetBoneTransform(b); if (t) trunk.Add(t); }
            normal = Vector3.up; float best = 9f, off = 9f; var mesh = new Mesh();
            foreach (var r in M.Anim.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!r.sharedMesh || !r.enabled) continue; r.BakeMesh(mesh, true); var v = mesh.vertices; var n = mesh.normals; var w = r.sharedMesh.boneWeights; var bones = r.bones; if (w.Length != v.Length) continue;
                for (int i = 0; i < v.Length; i++) { if (!trunk.Contains(bones[w[i].boneIndex0])) continue; var q = r.transform.TransformPoint(v[i]); float d = (q - p).sqrMagnitude; if (d < best) { best = d; normal = r.transform.TransformDirection(n[i]).normalized; off = Vector3.Dot(p - q, normal); } }
            }
            Object.DestroyImmediate(mesh); return Mathf.Abs(off) > 8f ? 9f : off;
        }

        /// <summary>A picture of his upper body from 2.2 m, yaw degrees round from his front (-90: his left side)</summary>
        static void Shot(string name, int n, float yaw)
        {
            if (string.IsNullOrEmpty(framesDir)) return; var cam = H.Camera.Cam; var p0 = cam.transform.position; var q0 = cam.transform.rotation; float f0 = cam.fieldOfView, n0 = cam.nearClipPlane; const int W = 480, Ht = 480;
            var at = H.Player.transform.position + Vector3.up * 1.05f; var d = Quaternion.Euler(0f, yaw, 0f) * H.Mix.transform.forward; cam.transform.position = at + d * 2.2f + Vector3.up * 0.2f; cam.transform.LookAt(at); cam.fieldOfView = 50f; cam.nearClipPlane = 0.1f;
            var rt = RenderTexture.GetTemporary(W, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(W, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); cam.transform.SetPositionAndRotation(p0, q0); cam.fieldOfView = f0; cam.nearClipPlane = n0; System.IO.File.WriteAllBytes(System.IO.Path.Combine(framesDir, $"{name}_{n:00}.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }

        static IEnumerator Arms(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "arms") yield break;
            var w = h.Player; var M = h.Mix; var act = w.GetComponent<MoveAct>(); var A = M.Settings.act; var body = M.Anim;
            Log(""); Log("== 10. the arm movements: the injector (real keys for the walk; Act asked by the test) ==");
            var li = new List<string>(); for (int i = 0; i < body.layerCount; i++) li.Add(body.GetLayerName(i)); int iu = li.IndexOf(MixBody.ActUpper), iw = li.IndexOf(MixBody.ActWhole), ih = li.IndexOf("Hands (all fours)");
            Log($"10 layers: {string.Join(", ", li)}"); if (iu < 0 || iw < 0 || ih < iu || ih < iw) fails.Add("10 the two act layers are not there, under 'Hands (all fours)'");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var oldM = Mouse.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); var ms = InputSystem.AddDevice<Mouse>("gate mouse"); ms.MakeCurrent();
            void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } void Aim(bool d) { InputSystem.QueueStateEvent(ms, new MouseState().WithButton(MouseButton.Right, d)); }
            var b0 = default(PlaygroundYard.Block); float bd = 9f; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - 3.2f) < bd) { bd = Mathf.Abs(b.H - 3.2f); b0 = b; }
            var open = new Vector3(b0.X, 0.05f, b0.ZFront - 9f); IEnumerator Stand(float yaw, Vector3? at = null) { Keys(); Aim(false); M.Crouched = false; h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at ?? open, yaw); h.Camera.ResetView(yaw); yield return Frames(60); h.Input.enabled = true; yield return Frames(3); }
            Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var toes = new[] { B(HumanBodyBones.LeftToes), B(HumanBodyBones.RightToes) }; var handR = B(HumanBodyBones.RightHand);
            // the needle's end, from the palm
            Vector3 Needle() => M.ActHand.position + M.ActHand.forward * A.needle;
            float idleIn = 0f; yield return Stand(0f); for (int i = 0; i < 30; i++) { yield return null; idleIn = Mathf.Max(idleIn, M.RifleInBody(out _)); }
            int touches = 0; void Touch(ArmAct k) { touches++; } M.ActTouch += Touch;
            // a stand-in injector for the pictures: from the palm to the needle's end
            var inj = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(inj.GetComponent<Collider>()); inj.transform.SetParent(M.ActHand, false); inj.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); { float k = 1f / M.ActHand.lossyScale.x; inj.transform.localScale = new Vector3(0.025f, 0.07f, 0.025f) * k; } inj.GetComponent<Renderer>().material.color = new Color(0.9f, 0.25f, 0.1f);
            // ---- 1: used to the end
            foreach (var (what, keys, crouch, aim, seconds) in new[] { ("standing", new Key[0], false, false, 1f), ("walking", new[] { Key.W }, false, false, 1f), ("walking back", new[] { Key.S }, false, false, 1f), ("walking right", new[] { Key.D }, false, false, 1f), ("walking left", new[] { Key.A }, false, false, 1f), ("crouched, walking", new[] { Key.W }, true, false, 1f), ("standing, right mouse button held", new Key[0], false, true, 1f), ("walking, in 0.7 s", new[] { Key.W }, false, false, 0.7f) })
            {
                yield return Stand(0f, what == "walking back" ? open + Vector3.forward * 6f : (Vector3?)null); M.Crouched = crouch; Aim(aim); Keys(keys); yield return Frames(50); float carry = idleIn; for (int i = 0; i < 30; i++) { yield return null; carry = Mathf.Max(carry, M.RifleInBody(out _)); }
                var from0 = w.transform.position; var m = new WalkMeas(h); touches = 0; float t = 0f, back = -1f, atT = -1f, off = 9f, inB = 0f, grip = 0f, aimW = 0f, turn = 0f, tilt = 180f, wrist = 0f; var lh = B(HumanBodyBones.LeftHand); var lf = B(HumanBodyBones.LeftLowerArm); string vecs = "", part = ""; var q0 = M.Rifle.rotation; var grip0 = handR.InverseTransformPoint(M.Rifle.position); m.Step(false); bool ok = M.Act(ArmAct.Inject, seconds); int sn = 0; float sT = 0f; string tag = what.Replace(' ', '_').Replace(",", "");
                while (t < seconds + 1.2f)
                {
                    int n0 = touches; yield return null; t += Time.deltaTime; m.Step(false); float d = M.RifleInBody(out var pt); if (d > inB) { inB = d; part = pt; } grip = Mathf.Max(grip, (handR.InverseTransformPoint(M.Rifle.position) - grip0).magnitude * handR.lossyScale.x); if (t > 0.35f && t < seconds * 0.8f) aimW = Mathf.Max(aimW, M.AimW);
                    turn = Mathf.Max(turn, Quaternion.Angle(q0, M.Rifle.rotation)); q0 = M.Rifle.rotation;
                    if (touches > n0) { atT = t; off = OffTrunk(M, Needle(), out var sk); tilt = Vector3.Angle(M.ActHand.forward, -sk); var it = M.transform; string V(Vector3 x) => it.InverseTransformDirection(x).ToString("0.00"); vecs = $"needle {V(M.ActHand.forward)} skin {V(sk)} fingers {V(B(HumanBodyBones.LeftIndexProximal).position - lh.position)}"; } wrist = Mathf.Max(wrist, M.ActW > 0.9f ? Vector3.Angle(lh.position - lf.position, B(HumanBodyBones.LeftIndexProximal).position - lh.position) : 0f); if (t > seconds * 0.9f && back < 0f && M.ActW <= 0f && M.LeftHandError < 0.02f) back = t - seconds;
                    if (framesDir != null && t >= sT && t < 1.5f && (what == "standing" || what == "walking" || what == "crouched, walking")) { sT = t + 0.1f; Shot("act_" + tag + "_front", sn, 25f); Shot("act_" + tag, sn++, -90f); }
                }
                string nm = $"10 injector, {what}"; Log($"{nm,-50} | begun {ok}, goes {Vector3.Distance(from0, w.transform.position):0.0} m | in at {atT:0.00} s, the needle {off * 100f:0.0} cm off his chest, {tilt:0} deg off square to it, wrist bent {wrist:0} deg at most, touch told {touches}x | left hand back on the rifle {(back > -1f ? $"{back:0.00} s after" : "NEVER")} | rifle at most {inB * 100f:0.0} cm in his {part} (carried: {carry * 100f:0.0}), {grip * 100f:0.0} cm off its place in the hand, turns {turn:0.0} deg a frame | aim weight {aimW:0.00} | most in a frame {m.Jump:0.0} cm ({m.JumpAt}) | {vecs}");
                if (tilt > 20f) fails.Add($"{nm}: the needle goes in {tilt:0} deg off square (limit 20)"); if (wrist > 80f) fails.Add($"{nm}: the wrist bends {wrist:0} deg (limit 80)");
                if (!ok) fails.Add($"{nm}: not begun"); if (keys.Length > 0 && Vector3.Distance(from0, w.transform.position) < 0.8f) fails.Add($"{nm}: he does not walk (test)"); if (touches != 1) fails.Add($"{nm}: the touch was told {touches} times"); if (Mathf.Abs(off) > 0.05f) fails.Add($"{nm}: the needle is {off * 100f:0.0} cm off his chest (limit 5)"); if (back < -0.9f || back > 0.6f) fails.Add($"{nm}: the left hand is back on the rifle after {back:0.00} s (limit 0.6)"); if (inB > carry + 0.02f) fails.Add($"{nm}: the rifle is {inB * 100f:0.0} cm in his {part} (carried: {carry * 100f:0.0})"); if (grip > 0.01f) fails.Add($"{nm}: the rifle leaves the right hand by {grip * 100f:0.0} cm"); if (aimW > 0.01f) fails.Add($"{nm}: he aims ({aimW:0.00})"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            }
            // ---- 2: the legs know nothing of it: the same walk three times, the toes from the walker at the same times
            {
                float went = 9f; var rec = new[] { new List<Vector4>(), new List<Vector4>(), new List<Vector4>() }; for (int r = 0; r < 3; r++) { yield return Stand(0f); Keys(Key.W); float t = 0f; bool did = false; while (t < 2.2f) { yield return null; t += Time.deltaTime; if (r == 2 && !did && t > 0.6f) { did = true; M.Act(ArmAct.Inject, 1f); } var inv = Quaternion.Inverse(M.transform.rotation); var a = inv * (toes[0].position - w.transform.position); var c = inv * (toes[1].position - w.transform.position); rec[r].Add(new Vector4(t, a.y, a.z, c.z)); } went = Mathf.Min(went, Vector3.Distance(open, w.transform.position)); }
                float Worst(List<Vector4> x, List<Vector4> y) { float worst = 0f; int j = 0; foreach (var p in x) { if (p.x < 0.6f) continue; while (j < y.Count - 2 && y[j + 1].x < p.x) j++; if (y[j].x > p.x || y[j + 1].x < p.x) continue; var q = Vector4.Lerp(y[j], y[j + 1], Mathf.InverseLerp(y[j].x, y[j + 1].x, p.x)); worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(p.y - q.y), Mathf.Max(Mathf.Abs(p.z - q.z), Mathf.Abs(p.w - q.w)))); } return worst; }
                float plain = Worst(rec[1], rec[0]), with = Worst(rec[2], rec[0]); Log($"10 the toes of a walk with the injector against a plain walk: {with * 100f:0.0} cm apart at most (two plain walks: {plain * 100f:0.0}); he went {went:0.0} m"); if (went < 1.5f) fails.Add("10 toes: he does not walk (test)"); if (with > plain + 0.01f) fails.Add($"10 injector: the toes are {with * 100f:0.0} cm off a plain walk's (two plain walks: {plain * 100f:0.0}, limit 1 more)");
            }
            // ---- 3: broken off
            var plainOut = new Dictionary<string, float>(); foreach (float from in new[] { -0.15f, 0.15f, 0.4f, 0.62f }) foreach (var how in new[] { "ActStop", "a dive", "a knock-down", "a climb" })
            {
                bool cl = how == "a climb"; yield return Stand(0f, cl ? new Vector3(b0.X, 0.05f, b0.ZFront - 0.6f) : (Vector3?)null); if (!cl) Keys(Key.W); yield return Frames(30); var m = new WalkMeas(h); m.Step(false); if (from > 0f) M.Act(ArmAct.Inject, 1f); float t = 0f, gone = -1f, tb = -1f; bool did = false; string was = "";
                while (t < 3.2f)
                {
                    yield return null; t += Time.deltaTime; m.Step(false);
                    if (!did && t >= Mathf.Abs(from)) { did = true; tb = t; if (how == "ActStop") M.ActStop(); else if (how == "a dive") Keys(Key.W, Key.LeftCtrl); else if (how == "a knock-down") MoveAct.KnockedUntil = Time.time + 0.8f; else Keys(Key.W, Key.Space); }
                    else if (did && t > tb + 0.15f) Keys(how == "ActStop" || cl && t < tb + 0.6f ? new[] { Key.W } : new Key[0]);
                    if (did && was == "" && (MoveAct.Busy || M.Climbing)) was = M.Climbing ? "climbs" : $"busy ({act.Now})"; if (did && gone < 0f && M.ActW <= 0f) gone = t - tb;
                }
                if (from < 0f) { plainOut[how] = m.Jump; Log($"10 {how}, no injector: most in a frame {m.Jump:0.0} cm ({m.JumpAt})"); }
                else {
                string nm = $"10 injector, {how} at {from:0.00} s"; Log($"{nm,-50} | {(was == "" ? "-" : was)} | the movement is gone {gone:0.00} s after | most in a frame {m.Jump:0.0} cm ({m.JumpAt})"); if (how != "ActStop" && was == "") fails.Add($"{nm}: it did not happen (test)"); if (gone < 0f || gone > 0.45f) fails.Add($"{nm}: the movement is still there {gone:0.00} s after (limit 0.45)"); if (m.Jump > Mathf.Max(15f, plainOut[how] + 0.5f)) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15, or as without the injector: {plainOut[how]:0.0})"); }
                MoveAct.KnockedUntil = -9f; Keys(Key.S); yield return Frames(4); Keys(); yield return Frames(20);
            }
            // ---- 5: the ones with a clip
            inj.transform.localScale = new Vector3(0.08f, 0.05f, 0.08f) / M.ActHand.lossyScale.x; inj.transform.localRotation = Quaternion.identity; var props = new List<GameObject>();
            GameObject Box(Vector3 at, Vector3 size, Quaternion rot) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.SetPositionAndRotation(at, rot); g.transform.localScale = size; props.Add(g); Physics.SyncTransforms(); return g; }
            float Floor(Vector3 p) => Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore) ? hit.point.y : p.y;
            float backDive = 0f, walkOff = 0f;
            IEnumerator One(string nm, string tag, ArmAct kind, float seconds, Vector3? at, float limit, string breakBy = null, float breakAt = -1f, bool crouch = false, bool stopIt = false)
            {
                M.Crouched = crouch; yield return Frames(30); touches = 0; float face = 9f; var m = new WalkMeas(h); m.Step(false); float t = 0f, off = 9f, worst = 0f, worstR = 0f, stow = 1f, stowFrom = -1f, back = -1f, end = -1f, inB = 0f, feet = 0f, muzzle = 9f, gone = -1f, tT = -1f, mouthSkin = 9f; string part = ""; int sn = 0; float sT = 0f; bool did = false; Vector3 f0 = toes[0].position, f1 = toes[1].position; string was = "", was2 = "", feetAt = ""; var w0 = w.transform.position; float y0 = M.BodyYaw, turned = 0f;
                bool ok = M.Act(kind, seconds, at); if (!ok) { Log($"{nm,-50} | NOT BEGUN"); fails.Add($"{nm}: not begun"); yield break; }
                while (t < seconds + 1.8f)
                {
                    int n0 = touches; yield return null; t += Time.deltaTime; m.Step(false); if (touches > n0) { tT = t; if (at.HasValue) { off = Vector3.Distance(M.ActHand.position, at.Value); was2 = M.ActDbg; } }
                    bool on = M.Acting == kind; if (on && t > 0.5f) { stow = Mathf.Min(stow, M.StowW); } if (stowFrom < 0f && M.StowW > 0.95f) stowFrom = t; if (!on && end < 0f) end = t; if (end >= 0f && gone < 0f && M.ActW <= 0f) gone = t - end; if (end >= 0f && back < 0f && !M.Reaching && M.StowW <= 0f && M.ActW <= 0f && M.LeftHandError < 0.02f) back = t - end;
                    if (kind == ArmAct.Eat && on && M.ActU > A.mouthIn.y && M.ActU < A.mouthOut.x) { worst = Mathf.Max(worst, Vector3.Distance(M.ActHand.position, M.Mouth)); if (mouthSkin > 8f) mouthSkin = OffTrunk(M, M.Mouth, out _, true); }
                    if (kind == ArmAct.Search && on) face = Mathf.Min(face, M.Mouth.y - at.Value.y);
                    if (kind == ArmAct.Search && on && t > A.searchInS + 0.1f) { worst = Mathf.Max(worst, Vector3.Distance(M.ActHand.position, at.Value)); worstR = Mathf.Max(worstR, Vector3.Distance(handR.TransformPoint(M.Settings.gripPos), at.Value)); }
                    if (kind == ArmAct.SetDown || kind == ArmAct.PickUp) { float d = M.RifleInBody(out var pt); if (d > inB) { inB = d; part = pt; } var mz = M.Rifle.position + M.Rifle.forward * 0.6f; muzzle = Mathf.Min(muzzle, mz.y - Floor(mz)); }
                    if (breakBy == null && on) foreach (int i in new[] { 0, 1 }) { var d = toes[i].position - w0 - Quaternion.Euler(0f, M.BodyYaw - y0, 0f) * ((i == 0 ? f0 : f1) - w0); turned = Mathf.DeltaAngle(y0, M.BodyYaw); if (d.magnitude > feet) { feet = d.magnitude; feetAt = $"{(i == 0 ? "left" : "right")} at {t:0.00} s, up {d.y * 100f:0.0}, him {Vector3.Distance(w.transform.position, w0) * 100f:0.0}"; } }
                    if (breakBy == "a dive" && !did && t >= breakAt - 0.05f) Keys(Key.S);
                    if (breakBy != null && !did && t >= breakAt) { did = true; if (breakBy == "a dive") Keys(Key.S, Key.LeftCtrl); else if (breakBy == "a knock-down") MoveAct.KnockedUntil = Time.time + 0.8f; else if (breakBy == "ActStop") M.ActStop(); else Keys(Key.S); } else if (did && t > breakAt + 0.3f) Keys();
                    if (did && was == "" && MoveAct.Busy) was = "busy"; if (tag != null && framesDir != null && t >= sT) { sT = t + (seconds + 0.6f) / 12f; Shot("act_" + tag + "_front", sn, 35f); Shot("act_" + tag, sn++, -90f); }
                }
                MoveAct.KnockedUntil = -9f; Keys(); M.Crouched = false;
                Log($"{nm,-50} | touch told {touches}x at {tT:0.00} s{(at.HasValue && kind != ArmAct.Search ? $", hand {off * 100f:0.0} cm off the tin" : "")}{(worst > 0f ? $", hand at most {worst * 100f:0.0} cm off {(kind == ArmAct.Eat ? $"his mouth (the mouth's point is {mouthSkin * 100f:0.0} cm off his skin)" : $"the middle, right {worstR * 100f:0.0}")}" : "")} | on for {end:0.00} s, gone {gone:0.00} s after | rifle {(kind == ArmAct.Eat || kind == ArmAct.Search ? $"on his back from {stowFrom:0.00} s, least {stow:0.00}" : $"at most {inB * 100f:0.0} cm in his {part}, muzzle at least {muzzle * 100f:0} cm over the ground")} | both hands on the rifle {back:0.00} s after | {(kind == ArmAct.Search ? $"mouth at least {face * 100f:0} cm over what he searches | " : "")}feet moved {feet * 100f:0.0} cm ({feetAt}), he turned {turned:0.0} deg | most in a frame {m.Jump:0.0} cm ({m.JumpAt}){(off > 0.05f ? " | " + was2 : "")}");
                if (m.Jump > Mathf.Max(15f, 0.5f + (breakBy == "a dive" ? backDive : breakBy == "walking off" ? walkOff : 0f))) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame"); if (gone < 0f || gone > 0.45f) fails.Add($"{nm}: the movement is gone after {gone:0.00} s (limit 0.45)");
                if (kind == ArmAct.Search && face < 0.2f && !nm.Contains("shelf")) fails.Add($"{nm}: his mouth is {face * 100f:0} cm over what he searches (least 20)");
                if (breakBy != null) { if (end > breakAt + 0.1f) fails.Add($"{nm}: it goes on"); yield break; }
                if (touches != 1) fails.Add($"{nm}: the touch was told {touches} times"); if (kind != ArmAct.Search && at.HasValue && off > 0.05f) fails.Add($"{nm}: the hand is {off * 100f:0.0} cm off the tin (limit 5)"); if (limit > 0f && Mathf.Max(worst, worstR) > limit) fails.Add($"{nm}: a hand is {Mathf.Max(worst, worstR) * 100f:0.0} cm off (limit {limit * 100f:0})");
                if ((kind == ArmAct.Eat || kind == ArmAct.Search) && stow < 0.95f) fails.Add($"{nm}: the rifle is not on his back ({stow:0.00})"); if (back < 0f || back > (kind == ArmAct.Eat || kind == ArmAct.Search ? 1.1f : 0.6f)) fails.Add($"{nm}: both hands are on the rifle {back:0.00} s after"); if (inB > idleIn + 0.02f) fails.Add($"{nm}: the rifle is {inB * 100f:0.0} cm in his {part}"); if (muzzle < 0f) fails.Add($"{nm}: the muzzle is {-muzzle * 100f:0} cm in the ground"); if (feet > 0.06f && kind != ArmAct.Eat && !crouch) fails.Add($"{nm}: his feet move {feet * 100f:0.0} cm (limit 6)");
            }
            var lay = new HashSet<string>(); foreach (var k in new[] { "Eat", "SetDown", "PickUp", "Search", "SearchHigh" }) if (body.HasState(k == "Eat" ? iu : iw, Animator.StringToHash("Act " + k))) lay.Add(k); if (lay.Count < 5) fails.Add($"10 only {lay.Count} of 5 clips are in the controller");
            yield return Stand(0f); yield return One("10 eating, standing", "eat", ArmAct.Eat, 3f, null, 0.08f);
            yield return Stand(0f); yield return One("10 eating, crouched", null, ArmAct.Eat, 3f, null, 0.08f, null, -1f, true);
            foreach (bool dive in new[] { true, false }) { yield return Stand(0f, open + Vector3.forward * 6f); var m = new WalkMeas(h); m.Step(false); Keys(Key.S); for (float t = 0f; t < 1.5f; t += Time.deltaTime) { if (dive && t > 0.05f && t < 0.3f) Keys(Key.S, Key.LeftCtrl); else if (t > 0.3f) Keys(); yield return null; m.Step(false); } if (dive) backDive = m.Jump; else walkOff = m.Jump; Log($"10 {(dive ? "a dive back from standing" : "a step back")}, no movement: most in a frame {m.Jump:0.0} cm ({m.JumpAt})"); }
            foreach (var how in new[] { "ActStop", "a dive", "a knock-down" }) { yield return Stand(0f, open + Vector3.forward * 6f); yield return One($"10 eating, {how} at 1.2 s", null, ArmAct.Eat, 3f, null, 0f, how, 1.2f); }
            foreach (var kind in new[] { ArmAct.SetDown, ArmAct.PickUp }) foreach (var (nm, rel, tilt, cr) in new[] { ("0.4 m", new Vector3(0f, 0f, 0.4f), 0f, false), ("0.7 m", new Vector3(0f, 0f, 0.7f), 0f, false), ("0.95 m", new Vector3(0f, 0f, 0.95f), 0f, false), ("0.6 m to his right side", new Vector3(0.6f, 0f, 0.05f), 0f, false), ("0.6 m to his left side", new Vector3(-0.6f, 0f, 0.05f), 0f, false), ("0.6 m, 15 deg up", new Vector3(0f, 0f, 0.6f), -15f, false), ("0.6 m, 15 deg down", new Vector3(0f, 0f, 0.6f), 15f, false), ("0.6 m, crouched", new Vector3(0f, 0f, 0.6f), 0f, true) })
            {
                if (tilt != 0f) Box(open + Vector3.up * 0.7f, new Vector3(5f, 0.3f, 5f), Quaternion.Euler(tilt, 0f, 0f)); yield return Stand(0f, tilt != 0f ? open + Vector3.up * 1.2f : (Vector3?)null); var p = w.transform.position + rel; p.y = Floor(p) + 0.05f; string kn = kind == ArmAct.SetDown ? "set down" : "pick up";
                yield return One($"10 {kn}, {nm}", nm == "0.7 m" || nm == "0.6 m, 15 deg down" ? kn.Replace(' ', '_') + (tilt != 0f ? "_slope" : "") : null, kind, 1f, p, 0f, null, -1f, cr); foreach (var g in props) Object.DestroyImmediate(g); props.Clear();
            }
            foreach (var how in new[] { "ActStop", "a dive", "a knock-down", "walking off" }) { yield return Stand(0f, open + Vector3.forward * 6f); var p = w.transform.position + Vector3.forward * 0.6f; yield return One($"10 pick up, {how} at 0.45 s", null, ArmAct.PickUp, 1f, p, 0f, how, 0.45f); }
            foreach (var (nm, y, size, z) in new[] { ("a box 0.5 m high", 0.42f, new Vector3(0.9f, 0.5f, 0.5f), 0.7f), ("a crate 0.9 m high", 0.82f, new Vector3(0.9f, 0.9f, 0.5f), 0.7f), ("a shelf at 1.3 m", 1.35f, new Vector3(0.9f, 1.25f, 0.4f), 0.7f) })
            {
                yield return Stand(0f); var f = w.transform.position; Box(new Vector3(f.x, f.y + size.y * 0.5f, f.z + z), size, Quaternion.identity).GetComponent<Renderer>().material.color = new Color(0.45f, 0.4f, 0.32f); yield return Frames(3);
                yield return One($"10 search, {nm}", nm.Contains("shelf") ? "search_high" : nm.Contains("0.5") ? "search_low" : "search_mid", ArmAct.Search, 3f, new Vector3(f.x, f.y + y, f.z + z - size.z * 0.25f), 0.3f); if (nm.Contains("0.5")) { yield return Stand(0f); yield return One($"10 search, {nm}, E let go at 1.5 s", null, ArmAct.Search, 3f, new Vector3(f.x, f.y + y, f.z + z - size.z * 0.25f), 0f, "ActStop", 1.5f); } foreach (var g in props) Object.DestroyImmediate(g); props.Clear();
            }
            yield return Stand(0f); { bool far = M.Act(ArmAct.PickUp, 1f, w.transform.position + Vector3.forward * 1.5f); yield return null; Log($"10 pick up, 1.5 m off: shown {far}"); if (far) fails.Add("10 pick up 1.5 m off: begun, he cannot reach it"); }
            // ---- 4: no movement: seconds 0 and a kind with no clip
            yield return Stand(0f); touches = 0; bool r0 = M.Act(ArmAct.SetDown), r1 = M.Act(ArmAct.PickUp, 0f); yield return null; Log($"10 set down and pick up with their setting at {A.reachS:0.0} s: shown {r0} {r1}, touch told {touches}x, act {M.Acting}"); if (A.reachS <= 0f && (r0 || r1 || touches != 2 || M.Acting != ArmAct.None)) fails.Add("10 set down / pick up at 0 s: something is shown, or the touch is not told at once");
            Object.DestroyImmediate(inj); M.ActTouch -= Touch; Keys(); Aim(false); yield return null; InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(ms); if (old != null && old.added) old.MakeCurrent(); if (oldM != null && oldM.added) oldM.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0; h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(open, 0f); yield return Frames(20);
        }
    }
}
