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
        // ANIM-3 (director 12-23): Space at a low top is the normal jump: he must land on the top and no part may go through the block. No key, and W held from before
        static IEnumerator JumpOn(PlaygroundYard.Block b, bool held, string shots)
        {
            var h = H; var w = h.Player; var C = h.Climber; var M = h.Mix; var act = w.GetComponent<MoveAct>(); string nm = b.Name + (held ? ", key held" : "");
            h.Input.enabled = false; w.Move = Vector2.zero; w.Sprint = false; w.Teleport(new Vector3(b.X, 0.05f, b.ZFront - 0.55f), 0f); h.Camera.ResetView(0f); yield return Frames(45);
            int j0 = act ? act.Jumps : 0, s0 = C.Starts; var m = new WalkMeas(h); var mv = held ? new Vector2(0f, 1f) : Vector2.zero; w.Yaw = 0f; w.Move = mv; C.TestDir = Vector3.forward; C.TestKey = true; yield return null; w.Move = mv; yield return null;
            float t = 0f, onT = -1f, peak = 0f, sNext = 0f; int sn = 0; string states = "";
            while (t < 1.6f) { t += Time.deltaTime; w.Move = mv; m.Step(true); if (!states.EndsWith(M.State)) states += (states == "" ? "" : " > ") + M.State; peak = Mathf.Max(peak, w.transform.position.y); if (onT < 0f && t > 0.1f && w.Grounded) onT = t; if (onT >= 0f && t > onT + 0.5f) break;
                if (shots != null && framesDir != null && t >= sNext) { sNext += 0.05f; squareYaw = 0f; Still(shots + "_side", sn++, true); } yield return null; }
            w.Move = Vector2.zero; var e = w.transform.position; float top = PlaygroundYard.TopAt(b, e.x, e.z - b.ZFront); bool on = e.z > b.ZFront && Mathf.Abs(e.y - top) < 0.12f;
            Log($"{nm,-42} | the jump | lands {(onT < 0f ? "never" : $"{onT:0.00} s")} | up {peak:0.00} m | ends {e.z - b.ZFront:0.00} m past the face, {e.y:0.00} m up (top {top:0.00}) | jumps {(act ? act.Jumps - j0 : 0)}, climbs {C.Starts - s0} | states {states} | biggest move in a frame {m.Jump,5:0.0} cm ({m.JumpAt}) | in the shape {m.In * 100f,4:0.0} cm, over 10 cm for {m.InS:0.00} s{(m.In > 0.05f ? " (" + m.InAt + ")" : "")}");
            if (!act || act.Jumps - j0 != 1) fails.Add($"{nm}: {(act ? act.Jumps - j0 : 0)} jumps (1 wanted)"); if (C.Starts != s0) fails.Add($"{nm}: a climb started (a low top is a jump)"); if (!on) fails.Add($"{nm}: he does not end on the top ({e.z - b.ZFront:0.00} m past the face, {e.y:0.00} m up, top {top:0.00})");
            if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)"); if (m.In > 0.15f || m.InS > 0.15f) /* the fall pose has his toes 8 cm under his feet: on a top tilted toward him they read 11-14 cm in it for about 0.1 s */ fails.Add($"{nm}: {m.InAt} is {m.In * 100f:0.0} cm inside the block, over 10 cm for {m.InS:0.00} s");
            yield return Frames(20);
        }
        // ANIM-3 (director 12-23: 'jump from one ground to another ledge and catch' 'yes, it felt intuitive to have it'): across a gap between two boxes, the far top higher, level or lower. Alone: ANIM2_PICK="jump across"
        static IEnumerator JumpAcross(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "jump across") yield break;
            var w = h.Player; var act = w.GetComponent<MoveAct>(); var C = h.Climber; var M = h.Mix; var R = h.MixCopy.ledge; h.Input.enabled = false; float dn0 = R.downFromM; R.downFromM = 0f; bool trace = System.Environment.GetEnvironmentVariable("ANIM2_JUMPTRACE") == "1";
            Log(""); Log($"== 9c. a jump across a gap that falls short: his hands take the far edge (jump {act.settings.jumpM:0.00} m, {act.settings.jumpAirS:0.00} s; edge {R.gapFromM:0.00} to {R.gapToM:0.00} m over his feet, within {R.gapArmM:0.00} m of his shoulders, {R.gapFaceDeg:0} deg) ==");
            PlaygroundYard.Block tall = default; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - 3.2f) < 0.05f) tall = b; const float H9 = 30f; float z0 = tall.ZFront - 4f;
            var a = GameObject.CreatePrimitive(PrimitiveType.Cube); var far = GameObject.CreatePrimitive(PrimitiveType.Cube); a.transform.localScale = new Vector3(3f, H9, 5f); a.transform.position = new Vector3(tall.X, H9 * 0.5f, z0 - 2.5f);
            float goAt = 0.68f; string res = ""; WalkMeas m = null; bool caught = false, up = false, fell = false; float hangS = 0f; int sn = 0; float sT = 0f, hipsLow = 9f;
            void Shot(string shots, float t) { if (shots == null || framesDir == null || t < sT) return; sT = t + 0.1f; squareYaw = 0f; Still(shots + "_side", sn, true); Still(shots, sn++); }
            // one jump: then = what he does at the edge: 'up' W stays held; 'hang' W is let go in the air, he hangs 1 s and pulls up; 'drop' the same, then lets go
            IEnumerator One(float dh, float g, float run, bool sprint, string then, float off, string shots)
            {
                far.transform.rotation = Quaternion.Euler(0f, off, 0f); far.transform.localScale = new Vector3(off == 0f ? 3f : 9f, H9 + dh, 5f); far.transform.position = new Vector3(tall.X, (H9 + dh) * 0.5f, z0 + g) + far.transform.rotation * new Vector3(0f, 0f, 2.5f); Physics.SyncTransforms(); float topY = H9 + dh;
                w.Move = Vector2.zero; w.Sprint = false; w.Teleport(new Vector3(tall.X, H9 + 0.05f, z0 - 0.1f - run), 0f); h.Camera.ResetView(0f); yield return Frames(20); w.Yaw = 0f; w.Move = new Vector2(0f, 1f); w.Sprint = sprint; float t = 0f; if (run > 0f) while (t < 3f && w.transform.position.z < z0 - 0.1f) { t += Time.deltaTime; yield return null; }
                int n0 = C.GapCatches; act.Jump("gate"); t = 0f; res = ""; caught = up = fell = false; hangS = 0f; sn = 0; sT = 0f; m = new WalkMeas(h); float minEdge = float.NaN; var hp = M.Anim.GetBoneTransform(HumanBodyBones.Hips);
                while (t < 2.5f && res == "")
                {
                    yield return null; t += Time.deltaTime; if (t > 0.3f) m.Step(true); Shot(shots, t); var p = w.transform.position; if (trace && t > 0.3f && t < 0.9f) Debug.Log($"ANIM2FLY {dh:0.0} {g:0.0} {run:0.0} t {t:0.000} y {p.y - topY:0.00} d {z0 + g - p.z:0.00} inJump {act.InJump} gr {w.Grounded} jumps {act.Jumps} noJump {act.NoJump} share {w.HeldSpeedShare:0.00} pend {C.CatchPending} busy {MoveAct.Busy} climb {M.Climbing}/{M.ClimbExiting} move {w.Move} v {w.FlatVelocity.magnitude:0.00} yaw {w.Yaw:0} led {C.LastLedge.Verdict} | {C.GapNote} | {C.WorldNote}"); if (then != "up" && t >= goAt) w.Move = Vector2.zero;
                    if (C.GapCatches != n0) { caught = true; res = $"CAUGHT at {t:0.00} s, {C.LastLedge.Height:0.00} m over his feet, {Vector3.Dot(C.LastLedge.Crest - p, C.LastLedge.Into):0.00} m ahead"; break; }
                    if (t > 0.2f && w.Grounded && p.y > topY - 0.1f && p.z > z0 + g - 0.4f) res = "lands on it"; else if (p.y < Mathf.Min(topY, H9) - 3.5f) { fell = true; res = $"falls ({C.GapNote})"; }
                }
                if (caught)
                {
                    float tw = 0f, h0 = C.HangS; string st = ""; bool asked = false;
                    while ((M.Climbing || M.ClimbExiting) && tw < 6f)
                    {
                        tw += Time.deltaTime; yield return null; m.Step(true); Shot(shots, t + tw); if (trace && (tw < 1.4f || hangS > 0.9f)) Debug.Log($"ANIM2GRAB {dh:0.0} {g:0.0} {then} {tw:0.000} | clip {M.ClimbClipS:0.00} held {M.ClimbHeld} | {M.Trace}");
                        if (C.Hanging) { hangS = C.HangS; hipsLow = C.LastLedge.Crest.y - hp.position.y; if (hangS > 1f && !asked) { asked = true; if (then == "hang") C.TestPull = true; else if (then == "drop") { C.TestDrop = true; yield return null; m.Step(true); C.TestDrop = false; } } }
                    }
                    if (then == "drop") { float td = 0f; int n1 = C.GapCatches; m.Off = true; while (td < 0.8f) { td += Time.deltaTime; yield return null; m.Step(true); Shot(shots, t + tw + td); } fell = w.transform.position.y < topY - 2.5f && C.GapCatches == n1; res += fell ? $", hung {hangS:0.0} s, let go, falls" : ", let go but DID NOT FALL"; }
                    else { yield return Frames(15); up = w.transform.position.y > topY - 0.15f && w.transform.position.y < topY + 0.2f; res += (then == "hang" ? $", hung {hangS:0.0} s (hips {hipsLow:0.00} m under the edge)" : "") + (up ? $", up in {tw:0.00} s" : ", NOT up"); }
                    res += $" | most in a frame {m.Jump:0.0} cm ({m.JumpAt}), in the block {m.In * 100f:0} cm ({m.InAt})" + (m.Off ? $", hands {m.HandIn * 100f:0} cm in after the let-go ({m.HandAt}, {m.HandInS:0.00} s)" : "");
                }
                w.Move = Vector2.zero; w.Sprint = false;
            }
            void Judge(string nm) { if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)" + m.Dbg); if (m.In > 0.1f) fails.Add($"{nm}: {m.InAt} is {m.In * 100f:0} cm in the block (limit 10)"); if (m.HandIn > 0.05f) fails.Add($"{nm}: {m.HandAt} is {m.HandIn * 100f:0} cm in the block after the let-go (limit 5)"); }
            foreach (float dh in new[] { 0.5f, 0f, -0.5f }) foreach (float g in new[] { 1.5f, 2.5f, 3f }) foreach (var (what, run, sprint) in new[] { ("standing", 0f, false), ("walking", 2.2f, false), ("sprinting", 3.8f, true) })
            {
                yield return One(dh, g, run, sprint, "up", 0f, dh == 0f && g == 2.5f && what == "walking" ? "gapcatch" : null); string nm = $"9c far top {(dh == 0f ? "level" : dh > 0f ? "0.5 m higher" : "0.5 m lower")}, gap {g:0.0} m, {what}"; Log($"{nm,-52} | {res}");
                if (caught) { Judge(nm); if (!up) fails.Add($"{nm}: he is not up on the top"); } else if (fell && g < 2.9f) fails.Add($"{nm}: {res}");
            }
            foreach (var (nm2, dh, then) in new[] { ("he hangs, then pulls up", 0f, "hang"), ("he hangs, then lets go", 0f, "drop"), ("0.5 m higher: he hangs, then pulls up", 0.5f, "hang") })
            {
                yield return One(dh, 2.5f, 2.2f, false, then, 0f, dh == 0f && then == "hang" ? "gaphang" : null); string nm = "9c W let go in the air, " + nm2; Log($"{nm,-52} | {res}"); Judge(nm);
                if (!caught) fails.Add($"{nm}: no catch"); else if (then == "drop" ? !fell : !up || hangS < 0.95f) fails.Add($"{nm}: {res}");
            }
            // W let go early in the air (Coder 2, 12-23): the jump's speed carries him, he catches and hangs
            foreach (var (what, run) in new[] { ("standing", 0f), ("walking", 2.2f) }) foreach (float at in new[] { 0.35f, 0.45f, 0.55f, 0.65f }) foreach (string then in new[] { "hang", "drop" })
            {
                if (then == "drop" && at != 0.45f) continue; goAt = at; yield return One(0f, 2.5f, run, false, then, 0f, then == "drop" && run > 0f ? "gapdrop" : null); goAt = 0.68f; string nm = $"9c W let go {at:0.00} s after Space, {what}, {(then == "drop" ? "lets go" : "hangs")}"; Log($"{nm,-52} | {res}");
                if (!caught) fails.Add($"{nm}: no catch: {res}"); else { Judge(nm); if (then == "drop" ? !fell : !up || hangS < 0.95f) fails.Add($"{nm}: {res}"); }
            }
            // no catch
            foreach (float off in new[] { 30f, 60f }) { yield return One(0f, 2.3f, 0f, false, "up", off, null); string nm = $"9c the far face {off:0} deg off square"; Log($"{nm,-52} | {res}"); if (caught != off < 45f) fails.Add($"{nm}: {res}"); if (caught) Judge(nm); }
            { yield return One(0f, 3.6f, 0f, false, "up", 0f, null); string nm = "9c out of reach (3.6 m, standing)"; Log($"{nm,-52} | {res}"); if (caught) fails.Add($"{nm}: {res}"); }
            { R.gapCatch = false; yield return One(0f, 2.5f, 2.2f, false, "up", 0f, null); R.gapCatch = true; string nm = "9c the setting off (gapCatch)"; Log($"{nm,-52} | {res}"); if (caught) fails.Add($"{nm}: {res}"); }
            { float s0 = R.hangStaminaS; R.hangStaminaS = 80f; h.Body.ResetStamina(); yield return One(0f, 2.5f, 2.2f, false, "none", 0f, null); R.hangStaminaS = s0; bool let = w.transform.position.y < H9 - 1f; string nm = "9c a hang that costs stamina (80 a second)"; Log($"{nm,-52} | hung {hangS:0.0} s, then {(let ? "lets go" : "STILL THERE")}, stamina {h.Body.Stamina:0}"); if (!let) fails.Add($"{nm}: he did not let go"); h.Body.ResetStamina(); }
            Object.Destroy(a); Object.Destroy(far); R.downFromM = dn0; yield return null;
            // the blocks by the start, with the real keys
            {
                var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } h.Input.enabled = true; float gx = PlaygroundYard.GapAtX, gy = PlaygroundYard.GapGroundY;
                foreach (var (what, yaw, dh, end) in new[] { ("level", 0f, 0f, "W held"), ("level, Space late", 0f, 0f, "W held"), ("0.5 m higher", 180f, PlaygroundYard.GapUpM, "W held"), ("level", 0f, 0f, "Space"), ("level", 0f, 0f, "W"), ("level", 0f, 0f, "S"), ("level", 0f, 0f, "Left Ctrl") })
                {
                    var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float edge = yaw == 0f ? PlaygroundYard.GapFromZ.y : -PlaygroundYard.GapFromZ.x, top = gy + PlaygroundYard.GapH; Keys(); w.Teleport(new Vector3(gx, top + 0.05f, d.z * (edge - 2f)), yaw); h.Camera.ResetView(yaw); yield return Frames(20);
                    int n0 = C.GapCatches; float t = 0f; Keys(Key.W); while (t < 3f && d.z * w.transform.position.z < edge - 0.5f || (what.EndsWith("late") && !M.Climbing)) { t += Time.deltaTime; yield return null; } Keys(Key.W, Key.Space); if (trace) Debug.Log($"ANIM2KS {what} {end} t {t:0.00} z {w.transform.position.z:0.00} climb {M.ClimbNow?.name} {M.ClimbTime:0.00} cancels {C.DownCancels}"); m = new WalkMeas(h); t = 0f; bool asked = false; float hung = 0f; int falls0 = h.Body.Falls;
                    while (t < 4f) { yield return null; t += Time.deltaTime; if (t > 0.3f) m.Step(true); /* the take-off is section 3's */ if (trace && t < 0.9f) Debug.Log($"ANIM2KF {what} {end} {t:0.00} z {w.transform.position.z:0.00} y {w.transform.position.y - gy:0.00} air {act.InJump} jumps {act.Jumps} move {w.Move} climb {M.Climbing} {M.ClimbNow?.name} | {C.GapNote}"); bool close = d.z * w.transform.position.z > edge + PlaygroundYard.GapM - 0.85f; if (t > 0.1f && !close && !C.Hanging && !asked) Keys(Key.W); if (close && end != "W held" && !asked && !C.Hanging) Keys(); if (C.Hanging) { hung += Time.deltaTime; if (hung > 0.5f && !asked) { asked = true; Keys(end == "Space" ? Key.Space : end == "W" ? Key.W : end == "S" ? Key.S : Key.LeftCtrl); } } else if (asked) Keys(); m.Off = C.GapCatches != n0 && !M.Climbing && (end == "S" || end == "Left Ctrl"); if (C.GapCatches != n0 && !M.Climbing && !M.ClimbExiting && w.Grounded && !m.Off) break; }
                    if (trace) Debug.Log($"ANIM2KEY {what} {end} pos {w.transform.position} move {w.Move} share {w.HeldSpeedShare:0.00} in {h.Input.enabled} cur {Keyboard.current?.name} climb {M.Climbing}/{M.ClimbExiting} busy {MoveAct.Busy} note {C.WorldNote}");
                    Keys(); yield return Frames(15); float y = w.transform.position.y - gy; bool onTop = Mathf.Abs(y - PlaygroundYard.GapH - dh) < 0.15f, want = end != "S" && end != "Left Ctrl"; string nm = $"9c by the start, real keys, {what}, {end}"; bool cg = C.GapCatches != n0;
                    Log($"{nm,-52} | {(cg ? $"caught, hung {hung:0.0} s" : "NO CATCH")}, ends {y:0.00} m up, {t:0.0} s after Space, hurt {(h.Body.Falls > falls0 ? h.Body.LastFallHurt : 0f):0} | most in a frame {m.Jump:0.0} cm ({m.JumpAt}), in the block {m.In * 100f:0} cm ({m.InAt}), hands {m.HandIn * 100f:0} cm ({m.HandAt}, {m.HandInS:0.00} s)"); if (h.Body.Falls > falls0 && h.Body.LastFallHurt > 0f) fails.Add($"{nm}: hurt {h.Body.LastFallHurt:0} (drop {h.Body.LastDropM:0.00} m)"); if (!cg || onTop != want || (!want && y > 0.4f)) fails.Add($"{nm}: caught {cg}, ends {y:0.00} m up"); Judge(nm);
                }
                Keys(); yield return null; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            }
            w.Move = Vector2.zero; w.Teleport(new Vector3(tall.X, 0.05f, tall.ZFront - 6f), 0f); yield return Frames(20); h.Input.enabled = true;
        }
        // ANIM-3 (Lead 12-23): the gaps the jump clears, its two settings over their range (0.5-1.0 m, 0.45-0.9 s), the low step and the catch. Alone: ANIM2_PICK="jump reach"
        static IEnumerator JumpReach(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "jump reach" && pick != "3 jump") yield break;
            var w = h.Player; var act = w.GetComponent<MoveAct>(); var C = h.Climber; var M = h.Mix; var R = h.MixCopy.ledge; var J = act.settings; h.Input.enabled = false;
            Log(""); Log($"== 9b. what the jump reaches (jump height {J.jumpM:0.00} m, air time {J.jumpAirS:0.00} s) ==");
            PlaygroundYard.Block At(float hm) { foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < 0.05f) return b; return default; }
            var tall = At(3.2f); var open = new Vector3(tall.X, 0f, tall.ZFront - 10f);
            IEnumerator Stand(Vector3 at, float yaw) { w.Move = Vector2.zero; w.Sprint = false; w.Teleport(at + Vector3.up * 0.05f, yaw); h.Camera.ResetView(yaw); yield return Frames(20); }
            // the gaps: two test boxes 30 m high, over everything in the yard; no climb down at their edge, the gap between them wider each time; he leaves 0.1 m before the edge
            var a = GameObject.CreatePrimitive(PrimitiveType.Cube); var b9 = GameObject.CreatePrimitive(PrimitiveType.Cube); const float H9 = 30f; float z0 = open.z + 6f /* the yard's edge wall is just behind 'open' */; float dn0 = R.downFromM; R.downFromM = 0f; R.gapCatch = false; /* the plain jump: no hands (9c has those) */ a.transform.localScale = b9.transform.localScale = new Vector3(3f, H9, 5f); a.transform.position = new Vector3(open.x, H9 * 0.5f, z0 - 2.5f);
            foreach (var (what, run, sprint, from, to) in new[] { ("standing, W pressed with it", 0f, false, 1f, 3f), ("walking", 2.2f, false, 1.2f, 3.4f), ("sprinting", 3.8f, true, 2.2f, 5f) })
            {
                float best = 0f, miss = 0f;
                for (float g = from; g <= to; g += 0.2f)
                {
                    b9.transform.position = new Vector3(open.x, H9 * 0.5f, z0 + g + 2.5f); Physics.SyncTransforms(); yield return Stand(new Vector3(open.x, H9, z0 - 0.1f - run), 0f); w.Yaw = 0f; w.Move = new Vector2(0f, 1f); w.Sprint = sprint;
                    float t = 0f; if (run > 0f) while (t < 3f && w.transform.position.z < z0 - 0.1f) { t += Time.deltaTime; yield return null; } bool j9 = act.Jump("gate"); float zj = w.transform.position.z - z0; t = 0f; while (t < 1.1f && !(t > 0.2f && w.Grounded)) { t += Time.deltaTime; yield return null; }
                    bool over = w.transform.position.y > H9 - 0.1f && w.transform.position.z > z0 + g - 0.35f; w.Move = Vector2.zero; w.Sprint = false; yield return Frames(6); over &= w.transform.position.y > H9 - 0.1f; Debug.Log($"ANIM2GAP {what} {g:0.0}: jumped {j9} at {zj:0.00}, speed {w.Speed:0.00}, down after {t:0.00} s at z {w.transform.position.z - z0:0.00}, y {w.transform.position.y:0.00}"); if (over) best = g; else { miss = g; break; }
                }
                Log($"9b gap, {what,-28} | clears {best:0.0} m{(miss > 0f ? $", falls in at {miss:0.0} m" : " (the widest tried)")}");
            }
            R.downFromM = dn0; R.gapCatch = true; Object.Destroy(a); Object.Destroy(b9); yield return null;
            // the settings' range: at every corner the height and the time are what is set, his hips are at their highest at the top of the jump, and nothing jerks
            {
                float m0 = J.jumpM, s0 = J.jumpAirS; var hips = M.Anim.GetBoneTransform(HumanBodyBones.Hips);
                foreach (var (hm, sec) in new[] { (m0, s0), (0.5f, 0.45f), (0.5f, 0.9f), (0.75f, 0.65f), (1f, 0.45f), (1f, 0.65f), (1f, 0.85f), (1f, 0.9f) })
                {
                    J.jumpM = hm; J.jumpAirS = sec; yield return Stand(open, 0f); yield return Frames(20); float y0 = w.transform.position.y, top = 0f, topT = 0f, air = 0f, hTop = 0f, hTopT = 0f, t = 0f, hp = hips.position.y, dv = 0f, dvT = 0f, vp = 0f, squat = 9f; string at = ""; act.Jump("gate"); var m = new WalkMeas(h);
                    while (t < sec + 0.6f) { yield return null; float dt = Time.deltaTime; t += dt; m.Step(true); float y = w.transform.position.y - y0, hy = hips.position.y; if (y > top + 0.0005f) { top = y; topT = t; at = M.State; } if (hy > hTop + 0.0005f) { hTop = hy; hTopT = t; } if (!w.Grounded) { air += dt; float v = (hy - hp) / dt; if (t > 0.1f && v - vp < dv) { dv = v - vp; dvT = t; } vp = v; } else if (t > 0.2f) squat = Mathf.Min(squat, hy - w.transform.position.y); hp = hy; }
                    string nm = $"9b range, {hm:0.00} m and {sec:0.00} s"; Log($"{nm,-30} | up {top:0.00} m, in the air {air:0.00} s | top at {topT:0.00} s, his hips' top at {hTopT:0.00} s ({at}) | hips' biggest change of speed in a frame {dv:0.0} m/s (at {dvT:0.00} s) | squat: hips {squat:0.00} m over the ground at the landing | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                    if (Mathf.Abs(top - hm) > 0.04f) fails.Add($"{nm}: he went {top:0.00} m up"); if (Mathf.Abs(air - sec) > 0.05f) fails.Add($"{nm}: he was {air:0.00} s in the air"); if (Mathf.Abs(hTopT - topT) > 0.08f) fails.Add($"{nm}: his hips are highest {hTopT - topT:+0.00;-0.00} s off the top of the jump (limit 0.08)"); if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)"); if (squat > 0.75f) fails.Add($"{nm}: no landing squat (hips {squat:0.00} m)");
                }
                // the low step and the catch with the jump as it is set, and at 1 m
                foreach (var (hm, sec) in new[] { (m0, s0), (1f, 0.85f) })
                {
                    J.jumpM = hm; J.jumpAirS = sec; Log($"9b with {hm:0.00} m and {sec:0.00} s:"); foreach (float bh in new[] { 0.4f, 0.6f }) { yield return JumpOn(At(bh), false, null); yield return JumpOn(At(bh), true, null); }
                    foreach (float bh in new[] { 2.0f, 2.2f, 2.4f }) { var b = At(bh); var r = new Res(); float pre = Time.time; string nm = $"9b catch, {bh:0.0} m block"; yield return Try(new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward, r); Log(Line(nm, r)); Check(nm, r, true, bh); } h.Input.enabled = false;
                }
                J.jumpM = m0; J.jumpAirS = s0;
            }
            // the old jump by the settings
            { float m0 = J.jumpM, s0 = J.jumpAirS; J.jumpM = 0.55f; J.jumpAirS = 0f; yield return Stand(open, 0f); float y0 = w.transform.position.y, top = 0f, air = 0f; act.Jump("gate"); for (int i = 0; i < 60; i++) { yield return null; top = Mathf.Max(top, w.transform.position.y - y0); if (!w.Grounded) air += Time.deltaTime; } J.jumpM = m0; J.jumpAirS = s0; Log($"9b the old jump by the settings (jumpM 0.55, jumpAirS 0) | up {top:0.00} m, in the air {air:0.00} s"); }
            h.Input.enabled = true;
        }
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
            // ANIM-3 (Lead 12-23): aim: the right button of a mouse in the Input System, standing and walking; the rifle comes onto the view's line and goes back when it is let go
            {
                var oldM = Mouse.current; var ms = InputSystem.AddDevice<Mouse>("gate mouse"); ms.MakeCurrent(); void Right(bool d) { InputSystem.QueueStateEvent(ms, new MouseState().WithButton(MouseButton.Right, d)); }
                float Off() => M.Rifle ? Vector3.Angle(M.Rifle.forward, h.Camera.transform.forward) : 999f;
                foreach (bool walk in new[] { false, true })
                {
                    string nm = $"3 right mouse button, {(walk ? "walking" : "standing")}: he aims"; yield return Place(open + Vector3.forward * 4f); /* clear of the yard's south wall behind him */ h.Camera.Pitch = -10f; Right(false); if (walk) Keys(Key.W); yield return Frames(50);
                    float off0 = Off(), w0 = M.AimW, yaw0 = h.Camera.Yaw; bool was = M.Aiming; if (!walk) Still("aim_before", 0); Right(true); int meas = 0; float t = 0f, tOn = -1f, tFull = -1f, worstOff = 0f, yLo = 999f, yHi = -999f, near = 0f; var p0 = w.transform.position;
                    while (t < 1.5f) { yield return null; t += Time.deltaTime; if (tOn < 0f && M.Aiming) tOn = t; if (tFull < 0f && M.AimW > 0.99f) tFull = t; near = Mathf.Max(near, M.NearW); if (walk ? t > 0.4f && near <= 0f && tall.ZFront - w.transform.position.z > 1.5f /* ONE-1: walking, he reaches the 3.2 m block within the 1.5 s and the rifle turns aside for the wall, as made: judged from whole aim till he is 1.5 m from it */ : t > 1f) { meas++; worstOff = Mathf.Max(worstOff, Off()); yLo = Mathf.Min(yLo, M.RifleYawOff); yHi = Mathf.Max(yHi, M.RifleYawOff); } }
                    float on = M.AimW, went = (w.transform.position - p0).magnitude; bool held = M.Aiming; if (!walk) Still("aim_on", 0); Right(false); yield return Frames(60); float off = M.AimW; bool still = M.Aiming; Keys(); yield return Frames(10);
                    Log($"{nm,-44} | before: aiming {was}, weight {w0:0.00}, rifle {off0:0} deg from the view | held 1.5 s: aiming after {tOn:0.00} s, whole after {tFull:0.00} s, weight {on:0.00}, rifle at most {worstOff:0.0} deg from the view over {meas} frames (to the side {yLo:+0;-0;0} to {yHi:+0;-0;0}), he went {went:0.0} m, ends {tall.ZFront - w.transform.position.z:0.0} m from the 3.2 m block, the rifle raised for a wall {near:0.00}, the view turned {Mathf.DeltaAngle(yaw0, h.Camera.Yaw):0} deg | let go 1 s: aiming {still}, weight {off:0.00}");
                    if (was || w0 > 0.01f) fails.Add($"{nm}: he aims before the button goes down"); if (!held || on < 0.99f) fails.Add($"{nm}: the button held 1.5 s: aiming {held}, weight {on:0.00} (1 wanted)"); if (worstOff > 10f) fails.Add($"{nm}: the rifle is {worstOff:0.0} deg from the view (limit 10)"); if (meas < 10) fails.Add($"{nm}: only {meas} frames to judge the rifle on (he was at the block too soon)"); if (still || off > 0.01f) fails.Add($"{nm}: he goes on aiming after the button is let go (weight {off:0.00})"); if (walk && went < 1f) fails.Add($"{nm}: he does not walk while he aims ({went:0.0} m)");
                }
                // the input off (a menu): the button does nothing
                { yield return Place(open); h.Input.enabled = false; Right(true); yield return Frames(20); if (M.Aiming) fails.Add("3 right mouse button, the input off: he aims"); Right(false); h.Input.enabled = true; yield return Frames(3); }
                InputSystem.RemoveDevice(ms); if (oldM != null) oldM.MakeCurrent();
            }
            // a. to d.: one Space; before it nothing / W for a moment / W for 1.5 s / W and Left Shift for 1.5 s
            foreach (var (name, pre, keys, wantM) in new[] { ("standing, no direction", 0f, new Key[0], 0f), ("standing, W pressed with it", 0f, new[] { Key.W }, 0.8f), ("walking", 1.5f, new[] { Key.W }, 1.0f), ("sprinting", 1.5f, new[] { Key.W, Key.LeftShift }, 2.0f) })
            {
                yield return Place(open); var m = new WalkMeas(h); int j0 = act.Jumps, s0 = C.Starts, d0 = act.Dives, fl0 = h.Body ? h.Body.Falls : 0; string states = "";
                if (pre > 0f) { Keys(keys); float tp = 0f; while (tp < pre) { tp += Time.deltaTime; m.Step(true); yield return null; } }
                var with = new Key[keys.Length + 1]; keys.CopyTo(with, 0); with[keys.Length] = Key.Space; float v0 = w.Speed; var p0 = w.transform.position; float y0 = p0.y, peak = 0f, air = 0f, t = 0f; Vector3 land = p0; bool up = false, down = false;
                Keys(with); yield return null; yield return null; Keys(keys);
                bool jt = System.Environment.GetEnvironmentVariable("ANIM2_JUMPTRACE") == "1"; /* the jump frame by frame, in the log */
                int sn = 0; float sNext = 0f; void Shot(float tt) { if (!jt || framesDir == null || name != "standing, no direction" || tt < sNext) return; sNext += 0.05f; squareYaw = 270f; Still("jump_side", sn++, true); } /* with ANIM2_JUMPTRACE and ANIM2_FRAMES: side stills of the standing jump every 0.05 s */
                while (t < 1.5f && !down) { t += Time.deltaTime; m.Step(true); Shot(t); if (jt) { var A9 = M.Anim; float lo9 = Mathf.Min(A9.GetBoneTransform(HumanBodyBones.LeftToes).position.y, A9.GetBoneTransform(HumanBodyBones.RightToes).position.y) - y0; Debug.Log($"ANIM2JUMP {name} t {t:0.000} walker up {w.transform.position.y - y0:0.00} grounded {w.Grounded} state {M.State} hips over walker {A9.GetBoneTransform(HumanBodyBones.Hips).position.y - w.transform.position.y:0.00} lower toe over the ground {lo9:0.00}"); }  if (!states.EndsWith(M.State)) states += (states == "" ? "" : " > ") + M.State; float y = w.transform.position.y - y0; peak = Mathf.Max(peak, y); if (!w.Grounded) { up = true; air += Time.deltaTime; } else if (up) { down = true; land = w.transform.position; } yield return null; }
                Keys(); float t2 = 0f; while (t2 < 0.6f) { t2 += Time.deltaTime; m.Step(true); Shot(t + t2); if (jt) { var A9 = M.Anim; float lo9 = Mathf.Min(A9.GetBoneTransform(HumanBodyBones.LeftToes).position.y, A9.GetBoneTransform(HumanBodyBones.RightToes).position.y) - y0; Debug.Log($"ANIM2JUMP {name} t {t + t2:0.000} walker up {w.transform.position.y - y0:0.00} grounded {w.Grounded} state {M.State} hips over walker {A9.GetBoneTransform(HumanBodyBones.Hips).position.y - w.transform.position.y:0.00} lower toe over the ground {lo9:0.00}"); }  if (!states.EndsWith(M.State)) states += " > " + M.State; yield return null; }
                float far = new Vector2(land.x - p0.x, land.z - p0.z).magnitude; string nm = "3 jump, " + name;
                Log($"{nm,-44} | speed before {v0:0.00} m/s | up {peak:0.00} m | in the air {air:0.00} s | lands {far:0.00} m on | jumps {act.Jumps - j0}, climbs {C.Starts - s0}, dives {act.Dives - d0} | states {states} | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                if (act.Jumps - j0 != 1) fails.Add($"{nm}: {act.Jumps - j0} jumps (1 wanted)"); if (C.Starts != s0 || act.Dives != d0) fails.Add($"{nm}: a climb or a dive started");
                if (!down) fails.Add($"{nm}: he did not come down in 1.5 s"); if (Mathf.Abs(peak - act.settings.jumpM) > 0.06f) fails.Add($"{nm}: he went {peak:0.00} m up ({act.settings.jumpM:0.00} wanted)"); if (Mathf.Abs(air - act.settings.jumpAirS) > 0.06f) fails.Add($"{nm}: he was {air:0.00} s in the air ({act.settings.jumpAirS:0.00} wanted)"); if (h.Body && h.Body.Falls != fl0 && h.Body.LastFallHurt > 0f) fails.Add($"{nm}: the jump on flat ground hurt {h.Body.LastFallHurt:0.0}");
                if (far < wantM) fails.Add($"{nm}: he lands {far:0.00} m on (at least {wantM:0.0} wanted)"); if (!states.Contains("JumpUp") || !states.Contains("Fall")) fails.Add($"{nm}: the jump was not shown (states {states})");
                if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
            }
            // ANIM-3 (director 12-23): Space at a drop is a jump, never a climb down: on the 3.2 m block, 0.5 m and 1.5 m from its front edge, facing out, W held, real keys
            foreach (var back in new[] { 0.5f, 1.5f })
            {
                Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(tall.X, tall.H + 0.05f, tall.ZFront + back), 180f); h.Camera.ResetView(180f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                int j0 = act.Jumps, s0 = C.Starts; var p0 = w.transform.position; Keys(Key.W); yield return Frames(back > 1f ? 20 : 2); Keys(Key.W, Key.Space); yield return null; yield return null; Keys(Key.W); float t = 0f; while (t < 1.2f) { t += Time.deltaTime; yield return null; } Keys(); yield return Frames(20);
                string nm = $"3 Space at a drop, {back:0.0} m from the edge of the 3.2 m block, W held"; float out9 = p0.z - w.transform.position.z, fell = p0.y - w.transform.position.y;
                Log($"{nm,-44} | jumps {act.Jumps - j0}, climbs {C.Starts - s0} | he ends {out9:0.00} m out and {fell:0.00} m lower | last drop read: {C.LastDrop.Verdict}");
                if (act.Jumps - j0 != 1) fails.Add($"{nm}: {act.Jumps - j0} jumps (1 wanted)"); if (C.Starts != s0) fails.Add($"{nm}: a climb started"); if (fell < 2f) fails.Add($"{nm}: he ends {fell:0.00} m lower (he should have jumped off: 3.2 m)");
            }
            // ANIM-3 (director 12-23): the climb down starts by walking straight at a tall edge, no key; a low edge, a walk along the edge and a sprint do not start it
            foreach (var (what, bH, yawOff, sprint, want) in new[] { ("walks straight at the edge of the 3.2 m block", 3.2f, 0f, false, true), ("walks straight at the edge of the 2.8 m block", 2.8f, 0f, false, true), ("walks straight at the edge of the 2.2 m block", 2.2f, 0f, false, true), ("walks straight at the edge of the 2.0 m block", 2.0f, 0f, false, true), ("walks 20 deg off straight at the edge of the 2.8 m block", 2.8f, 20f, false, true), ("walks straight at the edge of the 1.8 m block", 1.8f, 0f, false, true), ("walks straight at the edge of the 1.6 m block", 1.6f, 0f, false, true), ("walks at the edge of the 1.4 m block", 1.4f, 0f, false, false), ("walks 50 deg off straight at the edge of the 2.8 m block", 2.8f, 50f, false, false), ("sprints at the edge of the 2.8 m block", 2.8f, 0f, true, false) })
            {
                var b = tall; foreach (var x in PlaygroundYard.Blocks) if (x.Row == 0 && Mathf.Abs(x.H - bH) < 0.05f) b = x; Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1.2f), 180f + yawOff); h.Camera.ResetView(180f + yawOff); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                int j0 = act.Jumps, s0 = C.Starts, a0 = C.AutoDowns, f0 = h.Body ? h.Body.Falls : 0; var p0 = w.transform.position; var keys = sprint ? new[] { Key.W, Key.LeftShift } : new[] { Key.W }; Keys(keys); float t = 0f, startT = -1f; var m = new WalkMeas(h); string states = "";
                while (t < 2.5f) { t += Time.deltaTime; m.Step(true); if (startT < 0f && C.Starts != s0) startT = t; if (startT >= 0f && t > startT + 1.2f) { Keys(); break; } /* the key stays down 1.2 s into the climb, as a player holds it */ if (startT >= 0f && !states.EndsWith(C.WorldNote)) states += " > " + C.WorldNote; if (startT < 0f && p0.y - w.transform.position.y > 0.5f) break; yield return null; }
                Keys(); float tw = 0f; while ((M.Climbing || M.ClimbExiting) && tw < 8f) { tw += Time.deltaTime; yield return null; } yield return Frames(30);
                string nm = "3 no key, he " + what; float fell = p0.y - w.transform.position.y;
                Log($"{nm,-44} | climb over after {tw:0.00} s | climbs down begun by the walk {C.AutoDowns - a0}{(startT >= 0f ? $" (after {startT:0.00} s of W)" : "")}, jumps {act.Jumps - j0} | ends {fell:0.00} m lower{(h.Body && h.Body.Falls != f0 ? $", a real fall of {h.Body.LastDropM:0.00} m, hurt {h.Body.LastFallHurt:0.0}" : "")} | notes{states}");
                if ((C.AutoDowns - a0 == 1) != want) fails.Add($"{nm}: {C.AutoDowns - a0} climbs down begun by the walk ({(want ? 1 : 0)} wanted)"); if (act.Jumps != j0) fails.Add($"{nm}: a jump"); if (fell < b.H - 0.3f) fails.Add($"{nm}: he ends {fell:0.00} m lower (the block is {b.H:0.0} m)");
            }
            foreach (int late in new[] { 1, 6, 12, 18, 30, 42, 60 })
            {   // ANIM-3 (Lead 12-23, Coder 2): Space just after the walk began the climb down: the climb is dropped, he jumps off
                var b = tall; foreach (var x in PlaygroundYard.Blocks) if (x.Row == 0 && Mathf.Abs(x.H - 2.4f) < 0.05f) b = x; Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1.2f), 180f); h.Camera.ResetView(180f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                int a0 = C.AutoDowns, j0 = act.Jumps; var p0 = w.transform.position; Keys(Key.W); float t = 0f; while (t < 2.5f && C.AutoDowns == a0) { t += Time.deltaTime; yield return null; } bool began = C.AutoDowns != a0; yield return Frames(late);
                var hipsB = M.Anim.GetBoneTransform(HumanBodyBones.Hips); var hp = hipsB.position; var wp9 = w.transform.position; var cp = h.Camera.transform.position; float pop = 0f, camPop = 0f; string popAt = ""; float clipAt = M.ClimbClipS; Keys(Key.W, Key.Space); t = 0f; bool on = false; int fr = 0;
                while (t < 4.5f) { yield return null; t += Time.deltaTime; fr++; if (fr == 2) { Keys(Key.W); on = M.Climbing; } if (t < 0.5f) { { var dv = hipsB.position - hp - (w.transform.position - wp9); if (dv.magnitude * 100f > pop) { pop = dv.magnitude * 100f; popAt = $"frame {fr}, {dv * 100f:0.0}, state {M.State}, climbing {M.Climbing}"; } } /* over the walker's own move: the jump is not a pop */ camPop = Mathf.Max(camPop, (h.Camera.transform.position - cp).magnitude * 100f); } hp = hipsB.position; wp9 = w.transform.position; cp = h.Camera.transform.position; if (t > 1.5f && !M.Climbing && !M.ClimbExiting) break; } Keys(); yield return Frames(20);
                string nm = $"3 Space {late} frames into the climb down the walk began, 2.4 m block"; float fell = p0.y - w.transform.position.y, out9 = p0.z - w.transform.position.z;
                Log($"{nm,-44} | the climb down began {began}, Space at {clipAt:0.00} s of the clip, still climbing after Space {on}, jumps {act.Jumps - j0}, he ends {out9:0.00} m out and {fell:0.00} m lower | in the 0.5 s after Space: hips {pop:0.0} cm in a frame at most ({popAt}), camera {camPop:0.0} cm");
                if (!began) fails.Add($"{nm}: the climb down did not begin"); if (on != (act.Jumps == j0)) fails.Add($"{nm}: still climbing {on} and {act.Jumps - j0} jumps (a jump and no climb, or the climb and no jump)"); if (late <= 6 && on) fails.Add($"{nm}: Space did not win in the first 0.1 s"); /* 12 frames is on the 0.25 s line: either way */ if (late >= 18 && !on) fails.Add($"{nm}: the climb down was dropped after 0.25 s"); if (fell < 2f) fails.Add($"{nm}: he ends {fell:0.00} m lower (2.4 m either way)"); if (pop > 15f) fails.Add($"{nm}: the hips move {pop:0.0} cm in a frame after Space (limit 15)"); if (camPop > 15f) fails.Add($"{nm}: the camera moves {camPop:0.0} cm in a frame after Space (limit 15)");
            }
            if (h.Course != null && h.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane) >= 0)
            {   // ANIM-3 (Lead 12-23, Coder 2): the 1.0 m gap between the two 2.2 m blocks beside the start: the walk begins no climb down into it
                float gx = h.Course.Lanes[h.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane)].X + PlaygroundFreeClimb.CornerX, gz = PlaygroundFreeClimb.HighZ.x + 1.0f, gy = h.Course.Data.SurfaceHeight(gx - 1.5f, (PlaygroundFreeClimb.HighZ.x + PlaygroundFreeClimb.HighZ.y) * 0.5f) + PlaygroundFreeClimb.HighH;
                Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(gx, gy + 0.05f, gz), 180f); h.Camera.ResetView(180f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                int a0 = C.AutoDowns, s0 = C.Starts; var p0 = w.transform.position; Keys(Key.W); float t = 0f; while (t < 1.6f) { t += Time.deltaTime; yield return null; } Keys(); string note = C.WorldNote; float tw = 0f; while ((M.Climbing || M.ClimbExiting) && tw < 8f) { tw += Time.deltaTime; yield return null; } yield return Frames(20);
                string nm = "3 no key, he walks at the 1.0 m gap between the 2.2 m blocks";
                {   // ANIM-3 (Lead 12-23, Coder 2): the picture in the gap: is he in it (head, chest and hips inside the frame, nothing of the world between)
                    if (!string.IsNullOrEmpty(framesDir)) { h.Camera.Clip.slotOn = false; yield return Frames(120); Still("gap_before", 0); h.Camera.Clip.slotOn = true; yield return Frames(120); Still("gap_after", 0); }
                    var cam = h.Camera.Cam; var bones = new[] { HumanBodyBones.Head, HumanBodyBones.Chest, HumanBodyBones.Hips }; var inPic = new int[3]; int n9 = 0; float tg = 0f;
                    while (tg < 3f) { tg += Time.deltaTime; n9++; for (int i = 0; i < 3; i++) { var bp = M.Anim.GetBoneTransform(bones[i]).position; var vp = cam.WorldToViewportPoint(bp); bool seen = vp.z > 0.05f && vp.x > 0.02f && vp.x < 0.98f && vp.y > 0.02f && vp.y < 0.98f; if (seen) foreach (var hit in Physics.RaycastAll(cam.transform.position, bp - cam.transform.position, (bp - cam.transform.position).magnitude - 0.15f, ~0, QueryTriggerInteraction.Ignore)) if (!hit.collider.transform.IsChildOf(w.transform)) seen = false; if (seen) inPic[i]++; } yield return null; }
                    var cp = cam.transform.position; var ax = w.transform.position; float axis = new Vector2(cp.x - ax.x, cp.z - ax.z).magnitude;
                    Log($"{nm,-44} | the picture over 3 s standing in the gap: head in it {inPic[0] * 100 / n9}% of the frames, chest {inPic[1] * 100 / n9}%, hips {inPic[2] * 100 / n9}% | boom {h.Camera.DistNow:0.00} m, rise {h.Camera.RiseNow:0.00} m, side {h.Camera.SideM:0.00} m, camera {axis:0.00} m from his axis and {cp.y - ax.y:0.00} m over his feet, pitch {h.Camera.Pitch:0} (shown {cam.transform.eulerAngles.x:0}), slot {h.Camera.SlotNow:0.00}");
                    if (Mathf.Min(inPic[0], Mathf.Min(inPic[1], inPic[2])) * 100 / n9 < 90) fails.Add($"{nm}: the follow camera in the gap: head, chest, hips in the picture {inPic[0] * 100 / n9}, {inPic[1] * 100 / n9}, {inPic[2] * 100 / n9}% of 3 s (90 wanted)");
                }
                Log($"{nm,-44} | stood {p0.y - gy:0.00} m over the block's top | climbs down begun by the walk {C.AutoDowns - a0}, climbs {C.Starts - s0} | ends {p0.y - w.transform.position.y:0.00} m lower, {p0.z - w.transform.position.z:0.00} m on | {note}");
                if (Mathf.Abs(p0.y - gy) > 0.2f) fails.Add($"{nm}: he was not on the block ({p0.y - gy:0.00} m over its top)"); if (C.AutoDowns != a0) fails.Add($"{nm}: the walk began a climb down into the gap");
            }
            {   // ANIM-3 (Lead 12-23): moved away in the middle of a climb down (a respawn, a test): no climb is left running, the next Space is a plain jump
                var b = tall; foreach (var x in PlaygroundYard.Blocks) if (x.Row == 0 && Mathf.Abs(x.H - 2.8f) < 0.05f) b = x; Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1.2f), 180f); h.Camera.ResetView(180f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                int s0 = C.Starts; Keys(Key.W); float t = 0f; while (t < 2.5f && C.Starts == s0) { t += Time.deltaTime; yield return null; } bool began = C.Starts != s0; yield return Frames(30); Keys();
                h.Input.enabled = false; w.Teleport(new Vector3(tall.X, 0.05f, tall.ZFront - 3f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                bool still = M.Climbing || M.ClimbExiting; int j0 = act.Jumps; float y0 = w.transform.position.y, top = 0f; Keys(Key.Space); yield return null; yield return null; Keys(); for (int i = 0; i < 40; i++) { top = Mathf.Max(top, w.transform.position.y - y0); yield return null; }
                string nm = "3 moved away in a climb down, then Space"; Log($"{nm,-44} | the climb down began {began}, a climb still on after the move {still}, jumps {act.Jumps - j0}, he rises {top:0.00} m");
                if (!began) fails.Add($"{nm}: the climb down did not begin"); if (still) fails.Add($"{nm}: a climb is still on after he was moved"); if (act.Jumps - j0 != 1 || top < 0.3f) fails.Add($"{nm}: {act.Jumps - j0} jumps, he rises {top:0.00} m (1 jump wanted)");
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
            // i. the slide (Lead, traced by Coder 6): Left Ctrl with W, facing down a 55 and a 60 degree lane: after the dive he slides down; his hips must go down with the walker (they dropped 15-20 cm in one frame every 3 to 5 frames)
            foreach (var l in h.Course.Lanes)
            {
                if (l.Ground != Footing.Rock || (Mathf.Abs(l.Deg - 55f) > 0.1f && Mathf.Abs(l.Deg - 60f) > 0.1f)) continue;
                var cl = h.Body.Settings.climb; float from0 = cl.handsFromDeg; cl.handsFromDeg = 0f; /* no hands state (it goes away: the wall-climb takes the slopes), so he slides here as he will */ Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Place(h.Course.At(l, 9f), 180f); h.Camera.ResetView(180f); yield return Frames(3); h.Input.enabled = true; yield return Frames(2);
                var hip = M.Anim.GetBoneTransform(HumanBodyBones.Hips); int d0 = act.Dives; Keys(Key.W, Key.LeftCtrl); yield return Frames(2); Keys(Key.W);
                float t = 0f, worst = 0f, worstW = 0f, at = 0f, sumW = 0f; int air = 0, n = 0, hands = 0; string states = ""; Vector3 hp = hip.position, wp = w.transform.position; float y0 = wp.y;
                while (t < 4f && w.transform.position.y > 0.6f)
                {
                    yield return null; float dt = Mathf.Max(1e-4f, Time.deltaTime); t += dt; var a2 = hip.position; var b2 = w.transform.position;
                    if (!states.EndsWith(M.State)) states += (states == "" ? "" : " > ") + M.State; if (M.OnHands) hands++; if (act.Now == MoveAct.Act.None && t > 0.25f) { n++; if (!w.Grounded) air++; float d = (a2 - hp).magnitude / dt / 60f * 100f, dw = (b2 - wp).magnitude / dt / 60f * 100f; if (d > worst) { worst = d; at = t; } worstW = Mathf.Max(worstW, dw); sumW += dw; }
                    hp = a2; wp = b2;
                }
                cl.handsFromDeg = from0; Keys(); string nm = $"3 slide down the {l.Deg:0} lane, no hands state, W and Left Ctrl";
                Log($"{nm,-44} | dives {act.Dives - d0} | {n} frames measured, {air} of them off the ground, {hands} on his hands | states {states} | down {y0 - w.transform.position.y:0.0} m | hips' biggest move in a frame {worst:0.0} cm (at {at:0.00} s) | the walker's {worstW:0.0} cm, {(n > 0 ? sumW / n : 0f):0.0} cm on average");
                if (n < 20) fails.Add($"{nm}: no slide to measure ({n} frames)"); if (worst > 15f) fails.Add($"{nm}: his hips move {worst:0.0} cm in one frame (limit 15; the walker {worstW:0.0})");
            }
            // j. the hands state's one switch (MixSettings ledge.handsState): W up the 45 degree rock lane for 2.5 s, on and off
            foreach (var l in h.Course.Lanes)
            {
                if (l.Ground != Footing.Rock || Mathf.Abs(l.Deg - 45f) > 0.1f) continue; var fcS = Object.FindAnyObjectByType<FreeClimber>(); if (fcS && fcS.enabled) { Log("3 hands switch: not run, the free climb has the 45 lane (the crawl never comes with it on)"); continue; }
                foreach (var on in new[] { true, false })
                {
                    h.MixCopy.ledge.handsState = on; Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Place(h.Course.At(l, -2f), 0f); h.Camera.ResetView(0f); yield return Frames(90); h.Input.enabled = true; yield return Frames(2);
                    Keys(Key.W); float t = 0f, layer = 0f, y0 = w.transform.position.y; bool stowed = false; var m = new WalkMeas(h); while (t < 2.5f) { t += Time.deltaTime; m.Step(true); layer = Mathf.Max(layer, M.HandsLayerW); stowed |= M.RifleStowed; yield return null; }
                    Keys(); string nm = $"3 hands switch {(on ? "on" : "off")}, W up the 45 lane";
                    Log($"{nm,-44} | hands layer at most {layer:0.00} | rifle put away: {(stowed ? "yes" : "no")} | up {w.transform.position.y - y0:0.00} m | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                    if (on && layer < 0.9f) fails.Add($"{nm}: the hands state did not come (layer {layer:0.00})"); if (!on && (layer > 0f || stowed)) fails.Add($"{nm}: the hands state is shown (layer {layer:0.00}, rifle put away: {stowed})"); if (!on && m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)");
                }
                h.MixCopy.ledge.handsState = true;
            }
            Keys(); yield return Frames(2); h.Input.enabled = false; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0; w.Move = Vector2.zero; yield return Frames(20);
        }
    }
}
