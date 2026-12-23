using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-4 (Coder 2's key pass, 12-23), real keys: the rifle close to a wall, W let go late in a jump that falls short, the toes on a landing, the wide leg of the mantle. Alone: ANIM2_PICK="near"
    public static partial class PlaygroundClimb
    {
        static IEnumerator NearWall(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "near") yield break;
            var w = h.Player; var C = h.Climber; var M = h.Mix; var act = w.GetComponent<MoveAct>();
            Log(""); Log("== 9f. the rifle close to a wall, W let go late over the gap, the landing's toes, the mantle's leg (real keys) ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var oldM = Mouse.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); var ms = InputSystem.AddDevice<Mouse>("gate mouse"); ms.MakeCurrent();
            void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } void Aim(bool d) { InputSystem.QueueStateEvent(ms, new MouseState().WithButton(MouseButton.Right, d)); }
            PlaygroundYard.Block At(float hm) { var best = default(PlaygroundYard.Block); float d = 9f; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < d) { d = Mathf.Abs(b.H - hm); best = b; } return best; }
            IEnumerator Stand(Vector3 at, float yaw) { Keys(); Aim(false); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at, yaw); h.Camera.ResetView(yaw); yield return Frames(50); h.Input.enabled = true; yield return Frames(3); }
            float k9 = M.Settings.rifleLength / 0.9f; var hL = M.Anim.GetBoneTransform(HumanBodyBones.LeftHand); var hR = M.Anim.GetBoneTransform(HumanBodyBones.RightHand); var toes = new[] { M.Anim.GetBoneTransform(HumanBodyBones.LeftToes), M.Anim.GetBoneTransform(HumanBodyBones.RightToes) }; var hipB = M.Anim.GetBoneTransform(HumanBodyBones.Hips);
            Vector3 Muzzle() => M.Rifle.TransformPoint(new Vector3(0f, 0.06f, 0.65f) * k9);
            float Up() => Mathf.Asin(Mathf.Clamp(M.Rifle.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            // ANIM4_TRACE=<file>: every frame of the moving cases
            string trF = System.Environment.GetEnvironmentVariable("ANIM4_TRACE"); void Trace(string what, float t) { if (string.IsNullOrEmpty(trF)) return; var p = w.transform.position; var z = Muzzle(); System.IO.File.AppendAllText(trF, System.FormattableString.Invariant($"{what};{t:0.000};{p.x:0.000};{p.y:0.000};{p.z:0.000};yaw {w.transform.eulerAngles.y:0};mz {z.x:0.000} {z.y:0.000} {z.z:0.000};up {Up():0};near {M.NearW:0.00}/{M.NearAsk:0.00};L {toes[0].position.x:0.000} {toes[0].position.y:0.000} {toes[0].position.z:0.000};R {toes[1].position.x:0.000} {toes[1].position.y:0.000} {toes[1].position.z:0.000};{M.State};{(M.ClimbNow != null ? M.ClimbNow.name : "-")};exit {M.ClimbExiting};{M.Dbg.Replace('\n', ' ')}\n")); }
            // ---- 1: the muzzle and the block's front (the plane z = ZFront; he is south of it)
            foreach (var (what, hm, dist, aim, crouch) in new[] { ("stands 0.35 m from it", 3.2f, 0.35f, false, false), ("stands 0.5 m from it", 3.2f, 0.5f, false, false), ("stands 0.7 m from it", 3.2f, 0.7f, false, false), ("stands 0.9 m from it", 3.2f, 0.9f, false, false), ("stands 1.5 m from it", 3.2f, 1.5f, false, false), ("aims, 0.35 m from it", 3.2f, 0.35f, true, false), ("aims, 0.6 m from it", 3.2f, 0.6f, true, false), ("aims, 1.5 m from it", 3.2f, 1.5f, true, false), ("crouched, 0.4 m from it", 3.2f, 0.4f, false, true), ("stands 0.4 m from a 0.6 m block", 0.6f, 0.4f, false, false) })
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - dist), 0f); M.Crouched = crouch; Aim(aim); yield return Frames(60); float inW = 0f, up = 0f, hold = 0f, hand = 0f; int n = 0;
                for (int i = 0; i < 60; i++) { yield return null; n++; var p = Muzzle(); if (p.y < b.H) inW = Mathf.Max(inW, p.z - b.ZFront); foreach (var hb in new[] { hL, hR }) if (hb.position.y < b.H) hand = Mathf.Max(hand, hb.position.z - b.ZFront); up += Up(); hold = Mathf.Max(hold, M.LeftHandError); }
                string nm = $"9f {b.H:0.0} m block, {what}"; Log($"{nm,-56} | muzzle {inW * 100f:0} cm in it, a hand {hand * 100f:0} cm | the barrel {up / n:0} deg up | left hand {hold * 100f:0} cm off the fore-end | he is {b.ZFront - w.transform.position.z:0.00} m from it"); squareYaw = 0f; Still("near_" + what.Replace(' ', '_').Replace(",", ""), 0, true); Still("near_" + what.Replace(' ', '_').Replace(",", "") + "_back", 0);
                if (inW > 0.02f) fails.Add($"{nm}: the muzzle is {inW * 100f:0} cm in the wall (limit 2)"); if (hand > 0.02f) fails.Add($"{nm}: a hand is {hand * 100f:0} cm in the wall (limit 2)"); if ((dist > 1.4f || hm < 1f) && up / n > 25f && !aim) fails.Add($"{nm}: the rifle is raised ({up / n:0} deg) with nothing in front of it"); M.Crouched = false; Aim(false);
            }
            foreach (var (what, keys, from, yaw) in new[] { ("walks into it", new[] { Key.W }, 3f, 0f), ("sprints into it", new[] { Key.W, Key.LeftShift }, 5f, 0f), ("walks into it 40 deg off", new[] { Key.W }, 2.5f, 40f), ("backs away from it", new[] { Key.S }, 0.4f, 0f), ("backs away to the right, crouched", new[] { Key.S, Key.D }, 0.4f, 0f), ("backs away to the left, crouched", new[] { Key.S, Key.A }, 0.4f, 0f), ("walks along it (D)", new[] { Key.D }, 0.4f, 0f), ("turns to it from the side", new Key[0], 0.4f, 90f) })
            {
                var b = At(3.2f); yield return Stand(new Vector3(b.X - (yaw > 1f && yaw < 80f ? 1.5f : 0f), 0.05f, b.ZFront - from), yaw); M.Crouched = what.EndsWith("crouched"); if (M.Crouched) yield return Frames(40); var m = new WalkMeas(h); float inW = 0f, inS = 0f, inAt = 0f, t = 0f, turn = 0f; var q0 = M.Rifle.rotation; float dur = what.StartsWith("sprints") ? 2f : 2.4f; Keys(keys); float bx = b.X;
                while (t < dur) { if (what.StartsWith("turns")) h.Camera.Yaw = Mathf.MoveTowardsAngle(h.Camera.Yaw, 0f, 180f * Time.deltaTime); yield return null; t += Time.deltaTime; m.Step(false); Trace(what, t); if (t > 0.1f) turn = Mathf.Max(turn, Quaternion.Angle(q0, M.Rifle.rotation)); q0 = M.Rifle.rotation; var p = Muzzle(); float d = p.z - b.ZFront; if (d > 0.02f && Mathf.Abs(p.x - bx) < (b.Col ? b.Col.bounds.extents.x : 1f)) { inS += Time.deltaTime; if (d > inW) { inW = d; inAt = t; } } }
                Keys(); M.Crouched = false; string nm = $"9f 3.2 m block, {what}"; Log($"{nm,-56} | muzzle at most {inW * 100f:0} cm in it, over 2 cm for {inS:0.00} s (worst at {inAt:0.00} s) | the rifle turns {turn:0.0} deg in a frame at most | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                if (inS > 0.1f) fails.Add($"{nm}: the muzzle is in the wall for {inS:0.00} s, {inW * 100f:0} cm at most (limit 0.1 s)"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            }
            // ---- 2: W let go late, both gaps, gear off and on
            var fc = Object.FindAnyObjectByType<FreeClimber>(); bool gear0 = fc && fc.Gear;
            foreach (bool gear in fc && fc.enabled ? new[] { false, true } : new[] { false }) foreach (bool high in new[] { false, true }) foreach (float rel in new[] { 0.45f, 0.6f, 0.65f, 0.7f, 0.75f, 0.8f, 0.85f, 0.9f, 1.0f, 9f })
            {
                if (fc) fc.Gear = gear; float yaw = high ? 180f : 0f; var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float edge = high ? -PlaygroundYard.GapFromZ.x : PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH; float farTop = top + (high ? PlaygroundYard.GapUpM : 0f);
                yield return Stand(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, d.z * (edge - 1.6f)), yaw); int n0 = C.GapCatches, a0 = fc ? fc.Attaches : 0; Keys(Key.W); float t = 0f; while (t < 3f && d.z * w.transform.position.z < edge - 0.35f) { t += Time.deltaTime; yield return null; }
                Keys(Key.W, Key.Space); var m = new WalkMeas(h); t = 0f; float at = -1f, hang = 0f, upAt = -1f; string clip = ""; 
                while (t < 3.2f) { yield return null; t += Time.deltaTime; if (t > 0.3f) m.Step(false); if (rel > 5f && gear) Trace(high ? "gear 2.7" : "gear 2.2", t); Keys(t < rel ? new[] { Key.W } : new Key[0]); if (at < 0f && C.GapCatches != n0) at = t; if (C.Hanging) hang += Time.deltaTime; if (M.ClimbNow != null && !clip.EndsWith(M.ClimbNow.name)) clip += (clip == "" ? "" : " > ") + M.ClimbNow.name; if (upAt < 0f && at > 0f && w.transform.position.y > farTop - 0.15f && !M.Climbing) upAt = t; }
                bool caught = at > 0f; string nm = $"9f gap to the {(high ? "2.7" : "2.2")} m side, gear {(gear ? "on" : "off")}, W {(rel > 5f ? "held" : $"let go at {rel:0.00} s")}"; Log($"{nm,-56} | {(caught ? $"catch at {at:0.00} s" : "NO CATCH")}, hangs {hang:0.00} s, {(upAt > 0f ? $"up at {upAt:0.00} s" : "not up")} | {clip} | most in a frame {m.Jump:0.0} cm ({m.JumpAt}), in the block {m.In * 100f:0} cm ({m.InAt}) | gear holds {(fc ? fc.Attaches - a0 : 0)}");
                if (!caught) fails.Add($"{nm}: no catch ({C.GapNote})"); else if (rel > 5f ? upAt < 0f : rel < at + 0.2f && hang < 0.8f) fails.Add($"{nm}: {(rel > 5f ? "he is not up" : $"he does not hang ({hang:0.00} s)")}"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)"); if (m.In > 0.1f) fails.Add($"{nm}: {m.InAt} is {m.In * 100f:0} cm in the block (limit 10)");
                if (M.Climbing) { Keys(Key.S); yield return Frames(6); Keys(); yield return Frames(70); }
            }
            if (fc) fc.Gear = false;
            // ---- 3: the toes on a landing: off a hang, and jumped off a block
            foreach (var (what, hm) in new[] { ("a hang let go", 2.8f), ("jumped off", 1.4f), ("jumped off", 2.2f), ("jumped off", 3.2f) })
            {
                var b = At(hm); bool hang = what == "a hang let go"; float low = 0f, lowS = 0f, lowAt = 0f, t = 0f, land = -1f, drop = 0f; string inSt = ""; var m = new WalkMeas(h); int d0 = C.Drops;
                if (hang) { yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); Keys(Key.W); yield return Frames(12); Keys(Key.W, Key.Space); yield return Frames(3); Keys(); } else { yield return Stand(new Vector3(b.X, b.H + 0.05f, b.ZFront + 0.7f), 180f); Keys(Key.W); yield return Frames(4); Keys(Key.W, Key.Space); yield return Frames(2); }
                float mz = 0f, mzS = 0f; bool wasUp = false;
                while (t < 6f && (land < 0f || t < land + 1.6f)) { yield return null; t += Time.deltaTime; if (hang && t > 0.9f && land < 0f && C.Drops == d0) Keys(((int)(t * 8f) & 1) == 0 ? new[] { Key.S } : new Key[0]); else Keys(land < 0f && !hang ? new[] { Key.W } : new Key[0]); if (w.transform.position.y > 0.5f && !w.Grounded) wasUp = true; if (land < 0f && w.Grounded && !M.Climbing && !M.ClimbExiting && wasUp && w.transform.position.y < 0.3f) land = t;
                    if (land > 0f) { m.Step(false); foreach (var to in toes) { float u = M.GroundAt(to.position.x, to.position.z, w.transform.position.y + 0.4f) - to.position.y; if (u > 0.03f) lowS += Time.deltaTime * 0.5f; if (u > low) { low = u; lowAt = t - land; inSt = M.State; } } drop = Mathf.Max(drop, w.transform.position.y + 0.95f - hipB.position.y); if (hang) { float d = Muzzle().z - b.ZFront; if (d > 0.02f) { mzS += Time.deltaTime; mz = Mathf.Max(mz, d); } } } }
                Keys(); string nm = $"9f {what}, {b.H:0.0} m, he lands"; Log($"{nm,-56} | landed {(land > 0f)} | a toe at most {low * 100f:0} cm under the ground ({lowAt:0.00} s after, {inSt}), over 3 cm for {lowS:0.00} s | hips {drop:0.00} m under standing | most in a frame {m.Jump:0.0} cm ({m.JumpAt}){(hang ? $" | muzzle {mz * 100f:0} cm in the wall, {mzS:0.00} s" : "")}");
                if (land < 0f) fails.Add($"{nm}: no landing seen"); if (low > 0.05f) fails.Add($"{nm}: a toe is {low * 100f:0} cm under the ground (limit 5)"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)"); if (mzS > 0.1f) fails.Add($"{nm}: the muzzle is in the wall for {mzS:0.00} s, {mz * 100f:0} cm at most");
            }
            // ---- 4: how far a toe goes out to the side of the hips on the mantle
            foreach (float hm in new[] { 0.8f, 1.2f, 1.4f, 1.8f })
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.6f), 0f); var most = new float[2]; var at = new float[2]; var m = new WalkMeas(h); float t = 0f; int sn = 0; float sT = 0f; Keys(Key.W, Key.Space); yield return Frames(2);
                while (t < 2.4f) { yield return null; t += Time.deltaTime; Keys(t < 0.4f ? new[] { Key.W } : new Key[0]); m.Step(false); if (!M.Climbing && !M.ClimbExiting) continue; for (int i = 0; i < 2; i++) { float x = (toes[i].position.x - hipB.position.x) * (i == 0 ? -1f : 1f); if (x > most[i]) { most[i] = x; at[i] = M.ClimbClipS; } } if (framesDir != null && hm == 1.4f && t >= sT) { sT = t + 0.1f; Still("leg14", sn++); } }
                Keys(); string nm = $"9f up {b.H:0.0} m, his legs"; Log($"{nm,-56} | left toe at most {most[0] * 100f:0} cm out from the hips (clip {at[0]:0.00} s), right {most[1] * 100f:0} cm ({at[1]:0.00} s) | most in a frame {m.Jump:0.0} cm ({m.JumpAt}), in the block {m.In * 100f:0} cm ({m.InAt})");
                if (Mathf.Max(most[0], most[1]) > 0.55f) fails.Add($"{nm}: a toe is {Mathf.Max(most[0], most[1]) * 100f:0} cm out to the side (limit 55)"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            }
            if (fc) fc.Gear = gear0;
            Keys(); yield return null; InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(ms); if (old != null && old.added) old.MakeCurrent(); if (oldM != null && oldM.added) oldM.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            var b0 = At(3.2f); w.Move = Vector2.zero; w.Teleport(new Vector3(b0.X, 0.05f, b0.ZFront - 6f), 0f); yield return Frames(20);
        }
    }
}
