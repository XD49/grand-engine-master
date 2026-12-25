using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-5 (Coder 2's key pass on c48cb579a, 12-23), real keys: the muzzle after a let-go and along a wall at his side, one swap when he aims at once off the gear, the reach at the quick ways out. Alone: ANIM2_PICK="exits"
    public static partial class PlaygroundClimb
    {
        static readonly Collider[] solidHits = new Collider[16];
        /// <summary>How deep a point is in something solid that stands still, m, to the nearest of its sides (0: it is free)</summary>
        static float InSolid(PlaygroundHost h, Vector3 p)
        {
            float deep = 0f; int n = Physics.OverlapSphereNonAlloc(p, 0.001f, solidHits, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (!(solidHits[i] is BoxCollider b) || b.transform.IsChildOf(h.Player.transform) || (b.attachedRigidbody && !b.attachedRigidbody.isKinematic)) continue;
                var l = b.transform.InverseTransformPoint(p) - b.center; var e = b.size * 0.5f; var k = b.transform.lossyScale; float d = 9f;
                for (int a = 0; a < 3; a++) d = Mathf.Min(d, (e[a] - Mathf.Abs(l[a])) * Mathf.Abs(k[a])); deep = Mathf.Max(deep, d);
            }
            return deep;
        }
        static IEnumerator Exits(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "exits") yield break;
            var w = h.Player; var C = h.Climber; var M = h.Mix; string trF = System.Environment.GetEnvironmentVariable("ANIM5_TRACE");
            Log(""); Log("== 9g. the muzzle after a let-go and at a wall beside him, one swap, the hand reaches back at every quick way out (real keys) ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var oldM = Mouse.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); var ms = InputSystem.AddDevice<Mouse>("gate mouse"); ms.MakeCurrent();
            void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } void Aim(bool d) { InputSystem.QueueStateEvent(ms, new MouseState().WithButton(MouseButton.Right, d)); }
            PlaygroundYard.Block At(float hm) { var best = default(PlaygroundYard.Block); float d = 9f; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < d) { d = Mathf.Abs(b.H - hm); best = b; } return best; }
            IEnumerator Stand(Vector3 at, float yaw) { Keys(); Aim(false); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at, yaw); h.Camera.ResetView(yaw); yield return Frames(50); h.Input.enabled = true; yield return Frames(3); }
            float k9 = M.Settings.rifleLength / 0.9f; var chest = M.Anim.GetBoneTransform(HumanBodyBones.UpperChest); if (!chest) chest = M.Anim.GetBoneTransform(HumanBodyBones.Chest); var handR = M.Anim.GetBoneTransform(HumanBodyBones.RightHand);
            Vector3 Muzzle() => M.Rifle.TransformPoint(new Vector3(0f, 0.06f, 0.65f) * k9);
            var fc = Object.FindAnyObjectByType<FreeClimber>(); bool gear0 = fc && fc.Gear; if (fc) fc.Gear = false;
            bool OnGear() => fc && fc.enabled && fc.Now != FreeClimber.Mode.Off;

            // one case, watched to its end: Each is called every frame with the time and says when he is out of the climb (once) and when the line is over
            float mz = 0f, mzS = 0f, mzAt = 0f, fly = 0f, alone = 0f, inHand = -1f, outAt = -1f; int swaps = 0, reaches = 0; WalkMeas m = null; string shots = null;
            IEnumerator Watch(string nm, float secs, System.Func<float, bool> each, System.Func<bool> isOut)
            {
                m = new WalkMeas(h); mz = mzS = mzAt = fly = alone = 0f; inHand = outAt = -1f; swaps = reaches = 0; float t = 0f, sT = 0f; int sn = 0; bool? was = null; bool wasReach = false, back = false; Vector3 lastP = default;
                while (t < secs)
                {
                    yield return null; t += Time.deltaTime; if (outAt < 0f) { m.JumpH = 0f; m.JumpHAt = ""; } /* only from the way out on */ m.Step(false); float d = InSolid(h, Muzzle()), off = Vector3.Distance(M.Rifle.position, handR.TransformPoint(M.Settings.gripPos)); bool hand = off < 0.1f; var p = chest.InverseTransformPoint(M.Rifle.position);
                    if (outAt < 0f && isOut()) { outAt = t; was = hand; }
                    if (hand && d > 0.02f && !M.Climbing) { mzS += Time.deltaTime; if (d > mz) { mz = d; mzAt = t; } }
                    if (outAt >= 0f) { if (was.HasValue && was.Value != hand) { swaps++; if (hand && inHand < 0f) inHand = t - outAt; } was = hand; }
                    if (M.StowW >= 1f && !M.Reaching) back = true; if (hand) back = false; if (back && outAt >= 0f && !hand) { fly += Vector3.Distance(p, lastP); alone = Mathf.Max(alone, off); } lastP = p; if (M.Reaching && !wasReach) reaches++; wasReach = M.Reaching;
                    if (!string.IsNullOrEmpty(trF)) System.IO.File.AppendAllText(trF, System.FormattableString.Invariant($"{nm};{t:0.000};out {outAt:0.00};y {w.transform.position.y:0.00};gr {w.Grounded};{M.State};{(M.ClimbNow != null ? M.ClimbNow.name + $" {M.ClimbClipS:0.00}" : "-")};exit {M.ClimbExiting};stow {M.StowW:0.00};reach {M.Reaching};relax {M.RelaxW:0.00};aim {M.Aiming};off {off * 100f:0};mz {d * 100f:0};near {M.NearW:0.00}/{M.NearAsk:0.00};gear {(fc ? fc.Now.ToString() : "-")} k {(fc ? fc.RifleK : 0f):0.00} kept {(fc && fc.RifleKept)};jump {m.JumpH:0.0} {m.JumpHAt}\n"));
                    if (shots != null && framesDir != null && t >= sT && outAt >= 0f) { sT = t + 0.05f; squareYaw = 0f; Still(shots, sn++, true); }
                    if (each(t)) break;
                }
                Keys(); Aim(false); shots = null; squareYaw = null;
            }
            void Line(string nm, bool muzzle, bool reach)
            {
                Log($"{nm,-62} | muzzle {mz * 100f:0} cm in, over 2 cm for {mzS:0.00} s{(mzS > 0f ? $" (worst at {mzAt:0.00} s, out at {outAt:0.00})" : "")}{(reach ? $" | swaps {swaps}, reaches {reaches}, in the hand {inHand:0.00} s after, the rifle moves {fly * 100f:0} cm over his back with no hand on it" : "")} | a hand, most in a frame {m.JumpH:0.0} cm ({m.JumpHAt})");
                if (muzzle && (mzS > 0.05f || mz > 0.05f)) fails.Add($"{nm}: the muzzle is {mz * 100f:0} cm in the wall, {mzS:0.00} s (limit 5 cm, 0.05 s)"); if (m.JumpH > 16f) fails.Add($"{nm}: {m.JumpHAt} moves {m.JumpH:0.0} cm in one frame (limit 16)");
                if (!reach) return; if (outAt < 0f) { fails.Add($"{nm}: he is never out of it"); return; } if (swaps != 1) fails.Add($"{nm}: the rifle changes place {swaps} times (1)"); if (reaches != 1) fails.Add($"{nm}: his hand reaches back {reaches} times (1)"); if (fly > 0.2f) fails.Add($"{nm}: the rifle moves {fly * 100f:0} cm with no hand on it (limit 20)"); if (inHand > 0.95f) fails.Add($"{nm}: the rifle is in his hand {inHand:0.00} s after (limit 0.95)");
            }
            // ---- 1: the hang after the jump that falls short, let go
            foreach (bool high in new[] { false, true }) foreach (var key in new[] { Key.S, Key.LeftCtrl }) foreach (bool aim in new[] { false, true })
            {
                float yaw = high ? 180f : 0f; var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float edge = high ? -PlaygroundYard.GapFromZ.x : PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH;
                yield return Stand(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, d.z * (edge - 1.6f)), yaw); Keys(Key.W); float t0 = 0f; while (t0 < 3f && d.z * w.transform.position.z < edge - 0.35f) { t0 += Time.deltaTime; yield return null; }
                Keys(Key.W, Key.Space); float hang = 0f; int d0 = C.Drops; if (!aim && key == Key.S && !high) shots = "exit_gap"; string nm = $"9g gap hang, {(high ? "2.7" : "2.2")} m side, let go ({(key == Key.S ? "S" : "Ctrl")}){(aim ? ", aims at once" : "")}";
                yield return Watch(nm, 8f, t => { Keys(t < 0.45f ? new[] { Key.W } : new Key[0]); if (C.Hanging) hang += Time.deltaTime; if (hang > 0.5f && C.Drops == d0) Keys(((int)(t * 8f) & 1) == 0 ? new[] { key } : new Key[0]); if (outAt > 0f && aim) Aim(true); return outAt > 0f && t > outAt + 2f; }, () => C.Drops != d0); Line(nm, true, true);
            }
            // ---- 2: a wall at his side: he walks at it 40 to 80 degrees off, and sideways at it; a long wall, and the end of one
            {
                var o = At(3.2f); var open = new Vector3(o.X, 0.05f, o.ZFront - 9f); var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.localScale = new Vector3(14f, 3f, 0.5f); wall.transform.position = open + new Vector3(0f, 1.45f, 1.25f); Physics.SyncTransforms(); // its face 1 m in front of the spot
                foreach (var (what, yaw, keys, x) in new[] { ("walks, 40 deg off", 40f, new[] { Key.W }, 0f), ("walks, -40 deg off", -40f, new[] { Key.W }, 0f), ("walks, 65 deg off", 65f, new[] { Key.W }, -2f), ("walks, -65 deg off", -65f, new[] { Key.W }, 2f), ("walks, 80 deg off", 80f, new[] { Key.W }, -3f), ("walks, -80 deg off", -80f, new[] { Key.W }, 3f), ("sideways, the wall 65 deg to his left", 65f, new[] { Key.A }, 0f), ("sideways, the wall 65 deg to his right", -65f, new[] { Key.D }, 0f), ("forward and sideways, 65 deg to his left", 65f, new[] { Key.W, Key.A }, 0f), ("forward and sideways, 65 deg to his right", -65f, new[] { Key.W, Key.D }, 0f), ("sprints, 65 deg off", 65f, new[] { Key.W, Key.LeftShift }, -4f), ("walks, 65 deg off, on to the wall's end", 65f, new[] { Key.W }, 4.6f), ("walks, -65 deg off, on to the wall's end", -65f, new[] { Key.W }, -4.6f) })
                {
                    yield return Stand(open + Vector3.right * x, yaw); outAt = 0f; string nm = $"9g wall, {what}"; yield return Watch(nm, 3f, t => { Keys(keys); return false; }, () => true); Line(nm, true, false);
                }
                // he stands square to the wall or away from it and the view is turned first: the body comes round as he sets off; and a turn of the view on the way
                foreach (float dist in new[] { 0.45f, 0.7f, 1f }) foreach (float yaw in new[] { 0f, 40f, -40f, 65f, -65f }) foreach (float from in new[] { 0f, 180f, 90f, -90f })
                { yield return Stand(open + new Vector3(0f, 0f, 1f - dist), from); if (dist < 0.5f && yaw == 65f && from == -90f) shots = "exit_side65"; string nm = $"9g wall {dist:0.00} m off, he faces {from:0}, the view goes to {yaw:0} and he walks"; yield return Watch(nm, 1.8f, t => { h.Camera.Yaw = yaw; if (t > 0.1f) Keys(Key.W); return false; }, () => true); Line(nm, true, false); }
                foreach (float yaw in new[] { 65f, -65f, 40f, -40f }) { yield return Stand(open + new Vector3(-1f * Mathf.Sign(yaw), 0f, 0f), 0f); string nm = $"9g wall, walks at it, the view swings to {yaw:0} as he comes to it"; yield return Watch(nm, 3f, t => { Keys(Key.W); if (t > 0.15f) h.Camera.Yaw = Mathf.MoveTowards(h.Camera.Yaw, yaw, 300f * Time.deltaTime); return false; }, () => true); Line(nm, true, false); }
                Object.DestroyImmediate(wall); Physics.SyncTransforms();
            }
            // ---- 3: gear on, let go and aims at once
            if (fc && fc.enabled)
            {
                fc.Gear = true; float st0 = h.Body ? h.Body.Stamina : 0f;
                foreach (bool edge in new[] { false, true }) foreach (float after in new[] { 0f, 0.05f, 0.2f })
                {
                    var b = At(3.2f); if (h.Body) { h.Body.Stamina = 100f; h.Body.Exhausted = false; } yield return Stand(edge ? new Vector3(b.X, b.H + 0.05f, b.ZFront + 0.6f) : new Vector3(b.X, 0.05f, b.ZFront - 0.9f), edge ? 180f : 0f); float on = -1f, off = -1f; string nm = $"9g gear, 3.2 m, {(edge ? "the hold off the edge" : "the wall")}, Ctrl, aims {after:0.00} s after";
                    yield return Watch(nm, 9f, t => { if (on < 0f) { Keys(Key.W); if (OnGear()) on = t; } else if (off < 0f && t < on + 1.2f) Keys(edge ? new Key[0] : new[] { Key.W }); else if (off < 0f) { Keys(((int)(t * 8f) & 1) == 0 ? new[] { Key.LeftCtrl } : new Key[0]); if (!OnGear()) off = t; } else Keys(); if (off >= 0f && t >= off + after) Aim(true); return off >= 0f && t > off + 2.5f; }, () => on >= 0f && !OnGear()); Line(nm, false, true);
                }
                fc.Gear = false; if (h.Body) { h.Body.Stamina = st0; h.Body.Exhausted = false; }
            }
            // ---- 4: the quick ways out
            foreach (float hm in new[] { 0.8f, 1.2f, 1.8f, 2.2f }) foreach (string then in new[] { "stands", "walks", "aims" })
            {
                var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.9f), 0f); Keys(Key.W); yield return Frames(12); Keys(Key.W, Key.Space); bool did = false, stowed = false; string nm = $"9g up {b.H:0.0} m, then {then}"; if (then == "stands" && hm == 1.2f) shots = "exit_low";
                yield return Watch(nm, 8f, t => { did |= M.Climbing; stowed |= M.StowW > 0.9f; Keys(t < 0.4f || (outAt >= 0f && then == "walks" && t < outAt + 0.8f) ? new[] { Key.W } : new Key[0]); if (outAt >= 0f && then == "aims") Aim(true); return outAt >= 0f && t > outAt + 1.6f; }, () => did && !M.Climbing); Line(nm, false, stowed); if (!stowed) Log("      (the rifle stays in his hand on this one)");
            }
            {
                float edge = PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH;
                foreach (string then in new[] { "walks", "aims" })
                {
                    yield return Stand(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, edge - 1.6f), 0f); Keys(Key.W); float t0 = 0f; while (t0 < 3f && w.transform.position.z < edge - 0.35f) { t0 += Time.deltaTime; yield return null; } Keys(Key.W, Key.Space); bool did = false; string nm = $"9g gap catch, 2.2 m side, up, then {then}";
                    yield return Watch(nm, 8f, t => { did |= M.Climbing; Keys(outAt < 0f || (then == "walks" && t < outAt + 0.4f) ? new[] { Key.W } : new Key[0]); if (outAt >= 0f && then == "aims") Aim(true); return outAt >= 0f && t > outAt + 1.6f; }, () => did && !M.Climbing); Line(nm, false, true);
                }
                foreach (float hm in new[] { 1.4f, 2.2f }) foreach (string then in new[] { "stands", "aims" })
                {
                    var b = At(hm); yield return Stand(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1f), 180f); bool did = false, stowed = false; string nm = $"9g down {b.H:0.0} m, then {then}"; if (hm == 2.2f && then == "stands") shots = "exit_down";
                    yield return Watch(nm, 9f, t => { did |= M.Climbing; stowed |= M.StowW > 0.9f; Keys(did ? new Key[0] : new[] { Key.W }); if (outAt >= 0f && then == "aims") Aim(true); return outAt >= 0f && t > outAt + 1.6f; }, () => did && !M.Climbing); Line(nm, true, stowed); if (!stowed) Log("      (the rifle stays in his hand on this one)");
                }
            }
            if (fc) fc.Gear = gear0;
            Keys(); yield return null; InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(ms); if (old != null && old.added) old.MakeCurrent(); if (oldM != null && oldM.added) oldM.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            var bz = At(3.2f); w.Move = Vector2.zero; w.Teleport(new Vector3(bz.X, 0.05f, bz.ZFront - 6f), 0f); yield return Frames(20);
        }
    }
}
