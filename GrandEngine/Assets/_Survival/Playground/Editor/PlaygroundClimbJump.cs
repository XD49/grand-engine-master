using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-3: the jump (section 9), with a keyboard in the Input System. Space on open ground is a jump, standing, walking and
    // sprinting; two taps of Space are two jumps and no dive; Left Ctrl with a direction is the dive; Space at a low block is the
    // climb as before; Space in the air at an edge within reach takes the edge.
    public static partial class PlaygroundClimb
    {
        static IEnumerator Jumps(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && !"3 jump".Contains(pick)) yield break;
            Log(""); Log("== 9. the jump (ANIM-3): Space on open ground, real keys ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); }
            var w = h.Player; var act = w.GetComponent<MoveAct>(); var C = h.Climber; var M = h.Mix;
            if (!act) { fails.Add("3 jump: the player has no MoveAct"); yield break; }
            PlaygroundYard.Block tall = default, low = default, mid = default; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0) { if (Mathf.Abs(b.H - 3.2f) < 0.05f) tall = b; if (Mathf.Abs(b.H - 0.8f) < 0.05f) low = b; if (Mathf.Abs(b.H - 1.4f) < 0.05f) mid = b; }
            IEnumerator Place(Vector3 at) { Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at + Vector3.up * 0.05f, 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3); }
            var open = new Vector3(tall.X, 0f, tall.ZFront - 10f);
            // a. to d.: one Space; before it nothing / W for a moment / W for 1.5 s / W and Left Shift for 1.5 s
            foreach (var (name, pre, keys, wantM) in new[] { ("standing, no direction", 0f, new Key[0], 0f), ("standing, W pressed with it", 0f, new[] { Key.W }, 0.8f), ("walking", 1.5f, new[] { Key.W }, 1.0f), ("sprinting", 1.5f, new[] { Key.W, Key.LeftShift }, 2.0f) })
            {
                yield return Place(open); var m = new WalkMeas(h); int j0 = act.Jumps, s0 = C.Starts, d0 = act.Dives; string states = "";
                if (pre > 0f) { Keys(keys); float tp = 0f; while (tp < pre) { tp += Time.deltaTime; m.Step(true); yield return null; } }
                var with = new Key[keys.Length + 1]; keys.CopyTo(with, 0); with[keys.Length] = Key.Space; float v0 = w.Speed; var p0 = w.transform.position; float y0 = p0.y, peak = 0f, air = 0f, t = 0f; Vector3 land = p0; bool up = false, down = false;
                Keys(with); yield return null; yield return null; Keys(keys);
                while (t < 1.5f && !down) { t += Time.deltaTime; m.Step(true); if (!states.EndsWith(M.State)) states += (states == "" ? "" : " > ") + M.State; float y = w.transform.position.y - y0; peak = Mathf.Max(peak, y); if (!w.Grounded) { up = true; air += Time.deltaTime; } else if (up) { down = true; land = w.transform.position; } yield return null; }
                Keys(); float t2 = 0f; while (t2 < 0.6f) { t2 += Time.deltaTime; m.Step(true); if (!states.EndsWith(M.State)) states += " > " + M.State; yield return null; }
                float far = new Vector2(land.x - p0.x, land.z - p0.z).magnitude; string nm = "3 jump, " + name;
                Log($"{nm,-44} | speed before {v0:0.00} m/s | up {peak:0.00} m | in the air {air:0.00} s | lands {far:0.00} m on | jumps {act.Jumps - j0}, climbs {C.Starts - s0}, dives {act.Dives - d0} | states {states} | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                if (act.Jumps - j0 != 1) fails.Add($"{nm}: {act.Jumps - j0} jumps (1 wanted)"); if (C.Starts != s0 || act.Dives != d0) fails.Add($"{nm}: a climb or a dive started");
                if (!down) fails.Add($"{nm}: he did not come down in 1.5 s"); if (peak < 0.4f || peak > 0.65f) fails.Add($"{nm}: he went {peak:0.00} m up (0.4 to 0.65 wanted)");
                if (far < wantM) fails.Add($"{nm}: he lands {far:0.00} m on (at least {wantM:0.0} wanted)"); if (!states.Contains("JumpUp") || !states.Contains("Fall")) fails.Add($"{nm}: the jump was not shown (states {states})");
                if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            }
            // e. two taps of Space with W held: two jumps at most, no dive
            {
                yield return Place(open); int j0 = act.Jumps, d0 = act.Dives; Keys(Key.W); yield return Frames(20); Keys(Key.W, Key.Space); yield return Frames(2); Keys(Key.W); yield return Frames(6); Keys(Key.W, Key.Space); yield return Frames(2); Keys(Key.W);
                float t = 0f; while (t < 1.2f) { t += Time.deltaTime; yield return null; } Keys(); yield return Frames(20);
                Log($"{"3 two taps of Space, W held",-44} | jumps {act.Jumps - j0}, dives {act.Dives - d0}"); if (act.Dives != d0) fails.Add("3 two taps of Space, W held: he dived (the dodge is on Left Ctrl only)"); if (act.Jumps - j0 < 1) fails.Add("3 two taps of Space, W held: no jump");
            }
            // f. Left Ctrl with W held: the dive
            {
                yield return Place(open); int j0 = act.Jumps, d0 = act.Dives; Keys(Key.W); yield return Frames(20); Keys(Key.W, Key.LeftCtrl); yield return Frames(2); Keys(Key.W);
                float t = 0f; while (t < 2.5f) { t += Time.deltaTime; yield return null; } Keys(); yield return Frames(20);
                Log($"{"3 Left Ctrl, W held",-44} | jumps {act.Jumps - j0}, dives {act.Dives - d0}"); if (act.Dives - d0 != 1) fails.Add($"3 Left Ctrl, W held: {act.Dives - d0} dives (1 wanted)"); if (act.Jumps != j0) fails.Add("3 Left Ctrl, W held: he jumped");
            }
            // g. Space at the 0.8 m block with W held: the climb, no jump
            {
                yield return Place(new Vector3(low.X, 0f, low.ZFront - 0.55f)); int j0 = act.Jumps, s0 = C.Starts; Keys(Key.W); yield return Frames(6); Keys(Key.W, Key.Space); yield return Frames(2); Keys(Key.W);
                float t = 0f; while (t < 1.1f) { t += Time.deltaTime; yield return null; } Keys(); yield return Frames(30); float y = w.transform.position.y;
                Log($"{"3 Space at the 0.8 m block, W held",-44} | jumps {act.Jumps - j0}, climbs {C.Starts - s0} | ends {y:0.00} m up"); if (C.Starts - s0 != 1 || act.Jumps != j0) fails.Add($"3 Space at the 0.8 m block, W held: {C.Starts - s0} climbs and {act.Jumps - j0} jumps (1 and 0 wanted)"); if (Mathf.Abs(y - low.H) > 0.2f) fails.Add($"3 Space at the 0.8 m block, W held: he ends {y:0.00} m up (the top is {low.H:0.0})");
            }
            // h. the edge taken in the air: a sprint at the 1.4 m block, Space out of reach (a jump), Space again in the air at the face
            {
                yield return Place(new Vector3(mid.X, 0f, mid.ZFront - 9f)); int j0 = act.Jumps, s0 = C.Starts, a0 = C.AirCatches; Keys(Key.W, Key.LeftShift); float jumpAt = float.NaN; bool second = false; float t = 0f, yAt = 0f, dAt = 0f;
                while (t < 6f && C.Starts == s0) { t += Time.deltaTime; float d = mid.ZFront - w.transform.position.z;
                    if (float.IsNaN(jumpAt) && d < 2.0f) { Keys(Key.W, Key.LeftShift, Key.Space); yield return null; yield return null; Keys(Key.W, Key.LeftShift); jumpAt = t; }
                    else if (!float.IsNaN(jumpAt) && !second && !w.Grounded && d < 0.8f && t > jumpAt + 0.15f) { yAt = w.transform.position.y; dAt = d; Keys(Key.W, Key.LeftShift, Key.Space); yield return null; yield return null; Keys(Key.W, Key.LeftShift); second = true; }
                    else if (second && w.Grounded && t > jumpAt + 1.2f) break; yield return null; }
                float t3 = 0f; while (t3 < 3f && (M.Climbing || M.ClimbExiting)) { t3 += Time.deltaTime; yield return null; } Keys(); yield return Frames(20); float y = w.transform.position.y;
                Log($"{"3 Space in the air at the 1.4 m block",-44} | jumps {act.Jumps - j0}, climbs {C.Starts - s0}, of them in the air {C.AirCatches - a0} | second Space {(second ? $"{yAt:0.00} m up, {dAt:0.00} m from the face" : "never pressed (he was not in the air within 0.8 m of the face)")} | the ledge read: {C.LastLedge.Verdict} | ends {y:0.00} m up");
                if (second && C.AirCatches - a0 != 1) fails.Add("3 Space in the air at the 1.4 m block: the edge was not taken"); if (C.AirCatches - a0 == 1 && Mathf.Abs(y - mid.H) > 0.2f) fails.Add($"3 Space in the air at the 1.4 m block: he ends {y:0.00} m up (the top is {mid.H:0.0})");
            }
            Keys(); yield return Frames(2); h.Input.enabled = false; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0; w.Move = Vector2.zero; yield return Frames(20);
        }
    }
}
