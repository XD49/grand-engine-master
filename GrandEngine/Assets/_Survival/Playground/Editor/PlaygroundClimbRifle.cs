using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-3 (director 12-23: "a lot of the time the gun is not in the hand after the climb ... acting like he is holding a gun, but no gun in hand"): the rifle's place and what
    // his arms do, at every way out of a climb, with real keys. Both are read from the bones, not from the code's own weights. Alone: ANIM2_PICK="rifle"
    public static partial class PlaygroundClimb
    {
        /// <summary>His arms hold: the left hand is where the fore-end would be if the rifle lay in his right. The rifle is in the hand: it lies in the right hand's grip.</summary>
        sealed class RifleMeas
        {
            readonly MixBody m; readonly Transform l, r; float empty, full, t; bool climbed; int swaps; bool? was;
            public const float HoldM = 0.25f, HandM = 0.10f; public float Empty, EmptyAll, Full, EmptyAt, FullAt; public string EmptyIn = "", FullIn = ""; public int Swaps => swaps; public float Err, Off;
            public RifleMeas(PlaygroundHost h) { m = h.Mix; l = m.Anim.GetBoneTransform(HumanBodyBones.LeftHand); r = m.Anim.GetBoneTransform(HumanBodyBones.RightHand); }
            public void Step()
            {
                var s = m.Settings; float dt = Time.deltaTime; t += dt; var gp = r.TransformPoint(s.gripPos); var gq = r.rotation * s.gripRot;
                Err = Vector3.Distance(l.position, gp + gq * Vector3.Scale(s.leftPos + Vector3.down * s.leftDown, m.Rifle.lossyScale)); Off = Vector3.Distance(m.Rifle.position, gp);
                bool hold = Err < HoldM, hand = Off < HandM; string what = m.ClimbNow != null ? m.ClimbNow.name : m.State; if (was.HasValue && was.Value != hand) swaps++; was = hand;
                empty = hold && !hand ? empty + dt : 0f; if (empty > 0f) EmptyAll += dt; if (empty > Empty) { Empty = empty; EmptyAt = t; EmptyIn = what; }
                full = hand && !hold && m.Climbing && MixBody.Tall(m.ClimbNow.name) ? full + dt : 0f; if (full > Full) { Full = full; FullAt = t; FullIn = what; }
            }
        }
        static IEnumerator RifleHands(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "rifle") yield break;
            var w = h.Player; var C = h.Climber; var M = h.Mix; const float Max = 0.167f /* 0.15 s and a frame */; bool trace = System.Environment.GetEnvironmentVariable("ANIM2_JUMPTRACE") == "1";
            Log(""); Log("== 9e. the rifle and his arms, at every way out of a climb, real keys: never a holding pose with empty hands, never the rifle in the hand in a climbing pose (0.15 s at most) ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var oldM = Mouse.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); var ms = InputSystem.AddDevice<Mouse>("gate mouse"); ms.MakeCurrent();
            void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } void Aim(bool d) { InputSystem.QueueStateEvent(ms, new MouseState().WithButton(MouseButton.Right, d)); } h.Input.enabled = true;
            PlaygroundYard.Block At(float hm) { var best = default(PlaygroundYard.Block); float d = 9f; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < d) { d = Mathf.Abs(b.H - hm); best = b; } return best; }
            var fc = Object.FindAnyObjectByType<FreeClimber>(); bool gear = fc && fc.enabled; RifleMeas rm = null; WalkMeas lm = null; int sn = 0; float sT = 0f; string shots = null;
            IEnumerator Watch(string nm, float secs, System.Func<float, bool> each)
            {   // each: called every frame with the time, true = this line is over
                rm = new RifleMeas(h); lm = new WalkMeas(h); float t = 0f; sn = 0; sT = 0f;
                while (t < secs) { yield return null; t += Time.deltaTime; rm.Step(); lm.Step(true); if (trace) Debug.Log($"ANIM2R {nm} t {t:0.000} relax {M.RelaxW:0.00} reach {M.Reaching} {M.State} {M.ClimbNow?.name} hold {rm.Err * 100f:0} off {rm.Off * 100f:0} stow {M.StowW:0.00} exit {M.ClimbExiting} jump {lm.Jump:0.0} {lm.JumpAt}"); if (shots != null && framesDir != null && t >= sT) { sT = t + 0.1f; squareYaw = 0f; Still(shots + "_side", sn, true); Still(shots, sn++); } if (each(t)) break; }
                Keys(); Aim(false); shots = null;
                Log($"{nm,-66} | arms hold, no rifle: {rm.Empty:0.00} s at most{(rm.Empty > 0f ? $" (to {rm.EmptyAt:0.00} s, {rm.EmptyIn})" : "")}, {rm.EmptyAll:0.00} s in all | rifle in the hand, arms climb: {rm.Full:0.00} s{(rm.Full > 0f ? $" (to {rm.FullAt:0.00} s, {rm.FullIn})" : "")} | swaps {rm.Swaps} | most in a frame {lm.Jump:0.0} cm ({lm.JumpAt})");
                if (rm.Empty > Max) fails.Add($"{nm}: his arms hold a rifle that is not in his hands for {rm.Empty:0.00} s, to {rm.EmptyAt:0.00} s ({rm.EmptyIn}; limit {Max:0.00})"); if (rm.Full > Max) fails.Add($"{nm}: the rifle is in his hand while he climbs for {rm.Full:0.00} s, to {rm.FullAt:0.00} s ({rm.FullIn}; limit {Max:0.00})");
                for (int i = 0; i < 90; i++) yield return null;
            }
            IEnumerator Stand(Vector3 at, float yaw) { Keys(); Aim(false); w.Teleport(at, yaw); h.Camera.ResetView(yaw); yield return Frames(60); }
            bool Over() => !M.Climbing && !M.ClimbExiting && w.Grounded;
            // up: what he does the moment he is on top
            var afters = new (string, Key[], bool)[] { ("then stands", new Key[0], false), ("then walks", new[] { Key.W }, false), ("then sprints", new[] { Key.W, Key.LeftShift }, false), ("then aims", new Key[0], true) };
            foreach (float hm in new[] { 0.6f, 0.8f, 1.2f, 1.8f, 2.2f, 2.8f }) foreach (var (an, ak, aim) in afters)
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); Keys(Key.W); yield return Frames(12); Keys(Key.W, Key.Space); float on = -1f; bool did = false; 
                yield return Watch($"9e up {b.H:0.0} m, {an}", 9f, t => { did |= M.Climbing; if (t < 0.1f) return false; if (on < 0f) Keys(t < 0.5f ? new[] { Key.W } : new Key[0]); if (on < 0f && t > 0.4f && (did ? !M.Climbing : w.Grounded)) { on = t; Keys(ak); Aim(aim); } if (on > 0f && ak.Length > 0 && t > on + (ak.Length > 1 ? 0.35f : 0.8f)) Keys(); return on > 0f && t > on + 1.6f; });
            }
            // the mantle cut by Space
            foreach (float hm in new[] { 1.2f, 1.8f, 2.2f })
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); Keys(Key.W); yield return Frames(12); Keys(Key.W, Key.Space); float on = -1f, sp = 0f; int c0 = C.Cuts; bool did = false;
                yield return Watch($"9e up {b.H:0.0} m, cut by Space", 9f, t => { did |= M.Climbing; if (t > 0.1f && on < 0f) { bool press = t > 0.5f && t - sp > 0.12f; if (press) sp = t; Keys(press ? new[] { Key.W, Key.Space } : new[] { Key.W }); } if (did && !M.Climbing && on < 0f) { on = t; Keys(); } return on > 0f && t > on + 1.6f; }); Log($"      cuts {C.Cuts - c0}");
            }
            // down: the walk off the edge; the tall one lets go and falls
            foreach (float hm in new[] { 2.2f, 3.2f })
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1.2f), 180f); Keys(Key.W); bool did = false; float on = -1f;
                yield return Watch($"9e down {b.H:0.0} m, then walks", 10f, t => { if (M.Climbing && !did) { did = true; Keys(); } if (did && Over() && on < 0f) { on = t; Keys(Key.W); } if (on > 0f && t > on + 0.8f) Keys(); return on > 0f && t > on + 1.6f; });
            }
            // the drop key in a hang
            {
                var b = At(2.8f); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); Keys(Key.W); yield return Frames(12); Keys(Key.W, Key.Space); float on = -1f; bool did = false; int d0 = C.Drops;
                yield return Watch($"9e up {b.H:0.0} m, let go (S)", 9f, t => { did |= M.Climbing; if (t > 0.1f && t < 0.9f) Keys(); if (on < 0f && t > 0.9f) Keys(((int)(t * 8f) & 1) == 0 ? new[] { Key.S } : new Key[0]); if (on < 0f && t > 1f && did && Over()) { on = t; Keys(Key.W); } if (on > 0f && t > on + 0.8f) Keys(); return on > 0f && t > on + 1.6f; }); Log($"      drops {C.Drops - d0}");
            }
            // the jump that falls short, and the pull-up
            {
                float edge = PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH, dn0 = h.MixCopy.ledge.downFromM; h.MixCopy.ledge.downFromM = 0f; yield return Stand(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, edge - 2f), 0f); int n0 = C.GapCatches; Keys(Key.W); float t9 = 0f; while (t9 < 4f && w.transform.position.z < edge - 0.15f) { t9 += Time.deltaTime; yield return null; }
                Keys(Key.W, Key.Space); float on = -1f; bool did = false; yield return Watch("9e jump short, catch, pull-up, then walks", 8f, t => { did |= M.Climbing; if (t > 0.1f && on < 0f) Keys(t < 1f ? new[] { Key.W } : new Key[0]); if (did && !M.Climbing && on < 0f) { on = t; Keys(Key.W); } if (on > 0f && t > on + 0.8f) Keys(); return on > 0f && t > on + 1.6f; }); h.MixCopy.ledge.downFromM = dn0; Log($"      catches {C.GapCatches - n0}");
            }
            // the gear's hold (Coder 6's FreeClimber): the rifle stays on his back 3 s after it
            if (gear)
            {
                bool g0 = fc.Gear; fc.Gear = true; float st0 = h.Body ? h.Body.Stamina : 0f;
                foreach (var (what, key, up) in new[] { ("let go (Ctrl)", new[] { Key.LeftCtrl }, 1.2f), ("push-off (S + Space)", new[] { Key.S, Key.Space }, 1.2f), ("over the top (W)", new[] { Key.W }, 9f), ("over the top (W), sprint", new[] { Key.W }, 9f), ("out of stamina", new Key[0], 1.4f) }) foreach (bool aim in new[] { false, true }) if (!aim || !what.EndsWith("sprint"))
                {
                    var b = At(3.2f); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); if (h.Body) { h.Body.Stamina = 100f; h.Body.Exhausted = false; } Keys(Key.W); bool held = false; float on = -1f, off = -1f; if (!aim && what.StartsWith("over")) shots = what.EndsWith("sprint") ? "rifle_run" : "rifle_over";
                    yield return Watch($"9e gear, 3.2 m, {what}, {(aim ? "then aims" : "then walks")}", 14f, t =>
                    {
                        if (fc.Now != FreeClimber.Mode.Off && !held) { held = true; on = t; } if (!held) return t > 4f;
                        if (off < 0f && t - on < up) { Keys(Key.W); if (fc.Now == FreeClimber.Mode.Off) off = t; else return false; }
                        else if (off < 0f && fc.Now != FreeClimber.Mode.Off) { if (key.Length == 0 && h.Body) { h.Body.Stamina = 0f; h.Body.Exhausted = true; } Keys(((int)(t * 8f) & 1) == 0 ? key : new Key[0]); return false; }
                        else if (off < 0f) off = t;
                        if (Over() || t > off + 1.5f) { if (aim) { Keys(); Aim(true); } else Keys(t < off + 2.5f ? new[] { what.StartsWith("over") ? Key.W : Key.S } : new Key[0]); if (what.EndsWith("sprint") && t < off + 1.6f) Keys(Key.W, Key.LeftShift); /* away from the wall: with W he takes it again */ } else Keys(); return t > off + 5f;
                    }); Aim(false); Log($"      held {held}");
                }
                fc.Gear = g0; if (h.Body) { h.Body.Stamina = st0; h.Body.Exhausted = false; }
            }
            Keys(); yield return null; InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(ms); if (old != null && old.added) old.MakeCurrent(); if (oldM != null && oldM.added) oldM.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            var b0 = At(3.2f); w.Move = Vector2.zero; w.Teleport(new Vector3(b0.X, 0.05f, b0.ZFront - 6f), 0f); yield return Frames(20);
        }
    }
}
