using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-6 (the director's play on c48cb579a, 12-23 night), real keys: the jump on one beat, no sprint in the air, no spin of the spine in a climb down, the view is his alone on a climb. Alone: ANIM2_PICK="beat"
    public static partial class PlaygroundClimb
    {
        // which way a bone looks over the ground, taken from how it stands in the idle; and how far it has gone round
        sealed class Turn
        {
            readonly Transform b; readonly Vector3 fwd; float last; bool have; public float Yaw, Sum, Most, All, Lo, Hi; public float Span => Hi - Lo; public string Name;
            public Turn(string n, Transform t, Vector3 f) { Name = n; b = t; fwd = Quaternion.Inverse(t.rotation) * f; }
            public void Step()
            {
                var f = b.rotation * fwd; f.y = 0f; if (f.magnitude < 0.35f) { have = false; return; } Yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
                if (have) { float d = Mathf.DeltaAngle(last, Yaw); Sum += d; Lo = Mathf.Min(Lo, Sum); Hi = Mathf.Max(Hi, Sum); All += Mathf.Abs(d); Most = Mathf.Max(Most, Mathf.Abs(d)); }
                last = Yaw; have = true;
            }
        }
        static IEnumerator Beat(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && !pick.StartsWith("beat")) yield break;
            bool Part(string p) => string.IsNullOrEmpty(pick) || pick == "beat" || pick == "beat " + p;
            var w = h.Player; var act = w.GetComponent<MoveAct>(); var C = h.Climber; var M = h.Mix; var A = M.Anim; string trF = System.Environment.GetEnvironmentVariable("ANIM5_TRACE");
            void Tr(string s) { if (!string.IsNullOrEmpty(trF)) System.IO.File.AppendAllText(trF, s + "\n"); }
            Log(""); Log("== 9h. the jump on one beat, no sprint in the air, no spin in a climb down, the view is his alone (real keys) ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); }
            PlaygroundYard.Block At(float hm) { var best = default(PlaygroundYard.Block); float d = 9f; foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < d) { d = Mathf.Abs(b.H - hm); best = b; } return best; }
            IEnumerator Stand(Vector3 at, float yaw) { Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Teleport(at, yaw); h.Camera.ResetView(yaw); if (h.Body) { h.Body.Stamina = 100f; h.Body.Exhausted = false; } yield return Frames(50); h.Input.enabled = true; yield return Frames(3); }
            Transform B(HumanBodyBones b) => A.GetBoneTransform(b); var hips = B(HumanBodyBones.Hips); var tl = B(HumanBodyBones.LeftToes); var tr = B(HumanBodyBones.RightToes);
            float Knee(bool left) { var a = B(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg).position; var k = B(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg).position; var f = B(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot).position; return Vector3.Angle(a - k, f - k); }
            var fc = Object.FindAnyObjectByType<FreeClimber>(); bool gear0 = fc && fc.Gear; if (fc) fc.Gear = false; bool OnGear() => fc && fc.enabled && fc.Now != FreeClimber.Mode.Off;
            var tall = At(3.2f); var open = new Vector3(tall.X, 0.05f, tall.ZFront - 8f);

            // ---- 1: the jump: when the key goes down, when his body leaves the ground, when the clip pushes off (his legs straightest), when his toes leave
            if (Part("jump")) foreach (var (what, keys, run) in new[] { ("standing", new Key[0], 0f), ("walking", new[] { Key.W }, 1f), ("sprinting", new[] { Key.W, Key.LeftShift }, 1f), ("walking backward", new[] { Key.S }, 1f) })
            {
                yield return Stand(open + (keys.Length == 1 && keys[0] == Key.S ? Vector3.forward * 3f : Vector3.back * 2f), 0f); Keys(keys); float r = 0f; while (r < run) { r += Time.deltaTime; yield return null; }
                int j0 = act.Jumps; float y0 = w.transform.position.y, tl0 = tl.position.y, tr0 = tr.position.y; { float lo = 9f; for (int i = 0; i < 40; i++) { yield return null; lo = Mathf.Min(lo, Mathf.Min(tl.position.y, tr.position.y)); y0 = w.transform.position.y; } tl0 = tr0 = lo; }
                var k2 = new Key[keys.Length + 1]; keys.CopyTo(k2, 0); k2[keys.Length] = Key.Space; Keys(k2);
                float t = 0f, key = -1f, root = -1f, toes = -1f, push = -1f, best = 0f, apex = -1f, top = 0f, air = 0f, crouch = 180f, crouchT = -1f, hv = -99f, hvT = -1f, hp = hips.position.y - w.transform.position.y, seen = -1f, land = -1f; var m = new WalkMeas(h); string nm = $"9h jump, {what}";
                while (t < 1.4f)
                {
                    yield return null; t += Time.deltaTime; m.Step(true); if (t > 0.05f) Keys(keys); if (key < 0f) key = t; /* the first frame that can read the key */ float u = t - key, y = w.transform.position.y - y0;
                    if (root < 0f && y > 0.01f) root = u; if (seen < 0f && M.State == "JumpUp") seen = u; float low = Mathf.Min(tl.position.y, tr.position.y) - tl0; if (toes < 0f && low > 0.03f && root >= 0f) toes = u; if (y > top) { top = y; apex = u; } if (!w.Grounded) air += Time.deltaTime; else if (root >= 0f && land < 0f && u > root + 0.2f) land = u;
                    float kn = (Knee(true) + Knee(false)) * 0.5f, hr = hips.position.y - w.transform.position.y; if (root < 0f || u < root + 0.35f) { if (kn < crouch && push < 0f && u < 0.2f) { crouch = kn; crouchT = u; } if (kn > best && u < apex + 0.02f) { best = kn; push = u; } }
                    float v = (hr - hp) / Mathf.Max(1e-4f, Time.deltaTime); hp = hr; if (u < 0.45f && v > hv) { hv = v; hvT = u; }
                    Tr(System.FormattableString.Invariant($"{nm};{u:0.000};y {y:0.000};gr {w.Grounded};{M.State};knee {Knee(true):0}/{Knee(false):0};toes {(tl.position.y - tl0) * 100f:0.0}/{(tr.position.y - tl0) * 100f:0.0};hips {hr:0.000};v {v:0.0};nt {A.GetCurrentAnimatorStateInfo(0).normalizedTime * A.GetCurrentAnimatorStateInfo(0).length:0.00} next {(A.IsInTransition(0) ? A.GetNextAnimatorStateInfo(0).normalizedTime * A.GetNextAnimatorStateInfo(0).length : -1f):0.00}"));
                }
                Keys(); Log($"{nm,-28} | after Space: the body leaves {root * 1000f:0} ms, the toes leave {toes * 1000f:0} ms, legs straightest ({best:0} deg) {push * 1000f:0} ms, top {apex * 1000f:0} ms ({top:0.00} m, {air:0.00} s in the air), lands {land * 1000f:0} ms | deepest crouch before {crouch:0} deg at {crouchT * 1000f:0} ms, the clip's own rise most at {hvT * 1000f:0} ms | most in a frame {m.Jump:0.0} cm ({m.JumpAt})");
                if (act.Jumps != j0 + 1) fails.Add($"{nm}: {act.Jumps - j0} jumps (1)"); if (Mathf.Abs(toes - root) > 0.035f) fails.Add($"{nm}: the toes leave {(toes - root) * 1000f:0} ms after the body rises (limit 35)"); if (Mathf.Abs(push - root) > 0.07f) fails.Add($"{nm}: the push-off is {(push - root) * 1000f:0} ms off the body's rise (limit 70)"); if (root > 0.12f) fails.Add($"{nm}: the body leaves {root * 1000f:0} ms after the key (limit 120)");
                if (m.Jump > 16f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 16)");
            }
            // ---- 2: Shift pressed and let go in the air
            if (Part("sprint")) foreach (var (what, before, inAir, runS) in new[] { ("walks off a 3.2 m top, Shift in the air", new[] { Key.W }, new[] { Key.W, Key.LeftShift }, 0.9f), ("walks, jumps, Shift in the air", new[] { Key.W }, new[] { Key.W, Key.LeftShift }, 0.8f), ("stands, jumps, W and Shift in the air", new Key[0], new[] { Key.W, Key.LeftShift }, 0.3f), ("sprints, jumps, holds Shift", new[] { Key.W, Key.LeftShift }, new[] { Key.W, Key.LeftShift }, 1.2f), ("sprints, jumps, lets Shift go in the air", new[] { Key.W, Key.LeftShift }, new[] { Key.W }, 1.2f) })
            {
                float dn0 = h.MixCopy.ledge.downFromM; bool off = what.Contains("3.2"); if (off) h.MixCopy.ledge.downFromM = 0f; // he falls, no climb down
                yield return Stand(off ? new Vector3(tall.X, tall.H + 0.05f, tall.ZFront + 1.2f) : open + Vector3.back * 2f, off ? 180f : 0f); Keys(before); float t = 0f, air = -1f, v0 = 0f, s0 = 0f, f0 = 0f, vMax = 0f, vMin = 99f, sMax = 0f, sMin = 9f, fD = 0f, land = -1f, after = 0f; bool jump = false, shift0 = System.Array.IndexOf(before, Key.LeftShift) >= 0; string nm = "9h air, " + what; int n = 0;
                while (t < 6f)
                {
                    yield return null; t += Time.deltaTime; if (!off && !jump && t > runS) { var k2 = new Key[before.Length + 1]; before.CopyTo(k2, 0); k2[before.Length] = Key.Space; Keys(k2); jump = true; n = 0; }
                    if (air < 0f && !w.Grounded && (off ? w.transform.position.y < tall.H - 0.02f : jump) && ++n >= 2) { air = t; v0 = new Vector2(w.FlatVelocity.x, w.FlatVelocity.z).magnitude; s0 = w.SprintShare; f0 = h.Camera.Cam.fieldOfView; Keys(inAir); }
                    if (air >= 0f && land < 0f) { if (w.Grounded && t > air + 0.15f) land = t; else { float v = new Vector2(w.FlatVelocity.x, w.FlatVelocity.z).magnitude; vMax = Mathf.Max(vMax, v); vMin = Mathf.Min(vMin, v); sMax = Mathf.Max(sMax, w.SprintShare); sMin = Mathf.Min(sMin, w.SprintShare); fD = Mathf.Max(fD, Mathf.Abs(h.Camera.Cam.fieldOfView - f0)); } }
                    Tr(System.FormattableString.Invariant($"{nm};{t:0.000};gr {w.Grounded};y {w.transform.position.y:0.00};v {w.FlatVelocity.magnitude:0.00};s {w.SprintShare:0.00};fov {h.Camera.Cam.fieldOfView:0.0}")); if (land >= 0f && t > land + 1.6f) { after = w.SprintShare; break; }
                }
                Keys(); h.MixCopy.ledge.downFromM = dn0; float most = Mathf.Max(v0, shift0 ? v0 : w.Settings.walkSpeed);
                Log($"{nm,-52} | leaves at {v0:0.0} m/s, in the air {vMin:0.0} to {vMax:0.0} m/s, sprint share {s0:0.00} -> {sMin:0.00}..{sMax:0.00}, field of view changes {fD:0.0} deg | 1.6 s after the landing the sprint share is {after:0.00}");
                if (land < 0f) { fails.Add($"{nm}: he never lands"); continue; } if (vMax > most + 0.15f) fails.Add($"{nm}: he goes from {v0:0.0} to {vMax:0.0} m/s in the air"); if (shift0 && vMin < v0 - 0.3f) fails.Add($"{nm}: he slows from {v0:0.0} to {vMin:0.0} m/s in the air"); if (sMax > s0 + 0.02f || fD > 0.3f) fails.Add($"{nm}: the sprint camera changes in the air ({s0:0.00} -> {sMax:0.00}, {fD:0.0} deg)");
                bool want = System.Array.IndexOf(inAir, Key.LeftShift) >= 0; if (h.Body.LastFallHurt <= 0f || !off) if ((after > 0.9f) != want) fails.Add($"{nm}: after the landing the sprint share is {after:0.00} ({(want ? 1 : 0)} wanted)");
            }
            // ---- 3 and 4: the climbs down and up: nothing spins, and the view stays where he left it
            float camOff = 0f; Turn[] T = null; WalkMeas M3 = null; float rel = 0f, relOff = 0f; string relAt = "", mostAt = "", shots = null; float mostD = 0f;
            void Begin3() { var f = Quaternion.Euler(0f, M.BodyYaw, 0f) * Vector3.forward; T = new[] { new Turn("hips", hips, f), new Turn("spine", B(HumanBodyBones.Spine), f), new Turn("chest", B(HumanBodyBones.UpperChest) ? B(HumanBodyBones.UpperChest) : B(HumanBodyBones.Chest), f), new Turn("head", B(HumanBodyBones.Head), f) }; M3 = new WalkMeas(h); rel = relOff = camOff = mostD = 0f; relAt = mostAt = ""; }
            IEnumerator Watch(string nm, float secs, System.Func<float, bool> each)
            {
                float t = 0f, sT = 0f, cy = h.Camera.Yaw; int sn = 0; Begin3(); float r0 = 0f; bool h0 = false;
                while (t < secs)
                {
                    float set0 = h.Camera.Yaw; bool stop = each(t); cy += Mathf.DeltaAngle(set0, h.Camera.Yaw); /* what the test itself turned */ yield return null; t += Time.deltaTime; M3.Step(false); foreach (var x in T) { float b4 = x.Most; x.Step(); if (x.Most > b4 && x.Most > mostD) { mostD = x.Most; mostAt = $"{x.Name} at {t:0.00} s"; } }
                    float r = Mathf.DeltaAngle(T[0].Yaw, T[2].Yaw); relOff = Mathf.Max(relOff, Mathf.Abs(r)); if (h0 && Mathf.Abs(Mathf.DeltaAngle(r0, r)) > rel) { rel = Mathf.Abs(Mathf.DeltaAngle(r0, r)); relAt = $"{t:0.00} s"; } r0 = r; h0 = true; camOff = Mathf.Max(camOff, Mathf.Abs(Mathf.DeltaAngle(h.Camera.Yaw, cy)));
                    Tr(System.FormattableString.Invariant($"{nm};{t:0.000};y {w.transform.position.y:0.00};{M.State};{(M.ClimbNow != null ? M.ClimbNow.name + $" {M.ClimbClipS:0.00}" : "-")};gear {(fc ? fc.Now.ToString() : "-")};body {M.BodyYaw:0};root {M.transform.eulerAngles.y:0};hips {T[0].Yaw:0} real {M.HipsYaw:0};spine {T[1].Yaw:0};chest {T[2].Yaw:0};head {T[3].Yaw:0};cam {h.Camera.Yaw:0};jump {M3.Jump:0.0} {M3.JumpAt}"));
                    if (shots != null && framesDir != null && t >= sT) { sT = t + 0.1f; squareYaw = 90f; Still(shots, sn++, true); } if (stop) break;
                }
                Keys(); shots = null; squareYaw = null;
            }
            void Spins(string nm, float need)
            {
                Log($"{nm,-58} | in all: hips {T[0].Sum:0} deg (at most {T[0].Span:0} apart), chest {T[2].Sum:0} ({T[2].Span:0}), head {T[3].Sum:0} | most in a frame {mostD:0.0} deg ({mostAt}), chest over hips {rel:0.0} a frame ({relAt}), {relOff:0} at most | view turned by the climb {camOff:0.0} deg | {M3.Jump:0.0} cm ({M3.JumpAt})");
                for (int i = 0; i < 4; i++) if (T[i].Span > need + 100f) fails.Add($"{nm}: his {T[i].Name} goes round {T[i].Span:0} deg ({need:0} needed, limit {need + 100f:0})") /* the idle's hips stand 56 deg off the way he faces */; if (mostD > 16f) fails.Add($"{nm}: {mostAt} turns {mostD:0.0} deg in one frame (limit 16)"); if (rel > 10f) fails.Add($"{nm}: the chest turns {rel:0.0} deg over the hips in one frame at {relAt} (limit 10)"); if (camOff > 0.5f) fails.Add($"{nm}: the climb turned the view {camOff:0} deg (0 wanted)");
            }
            if (Part("spin")) foreach (bool gear in new[] { false, true }) foreach (float hm in new[] { 1.4f, 2.2f, 2.6f, 3.2f }) foreach (float face in new[] { 180f, 135f, 90f, 45f, 0f })
            {
                if (gear && (!fc || !fc.enabled)) continue; if (fc) fc.Gear = gear; var b = At(hm); string nm = $"9h {(gear ? "gear, " : "")}down {b.H:0.0} m, {(face == 180f ? "walks backward" : face == 0f ? "walks forward" : $"walks {face:0} off")}"; float yaw = 180f + face; // out over the front edge is 180
                yield return Stand(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1f), yaw); var k = face > 100f ? Key.S : face < 80f ? Key.W : Key.A; bool did = false, walks = hm < h.MixCopy.ledge.downFromM || face == 135f || face == 45f /* under climb-down height, or slanting over the edge: he walks off */; float done = -1f; if (face == 180f && (hm == 2.2f || hm == 3.2f)) shots = $"spin_{(gear ? "gear_" : "")}{(int)(hm * 10f)}";
                yield return Watch(nm, 9f, t => { did |= M.Climbing || OnGear(); Keys((did && !OnGear()) || w.transform.position.y < b.H - 0.4f && !OnGear() ? new Key[0] : new[] { k }); if (done < 0f && !M.Climbing && !M.ClimbExiting && !OnGear() && w.Grounded && w.transform.position.y < b.H - 0.8f) done = t; return done >= 0f && t > done + 1.2f; });
                Spins(nm, 180f - face); if (!did && !walks) fails.Add($"{nm}: no climb down"); if (done < 0f) fails.Add($"{nm}: he is not down after 9 s (y {w.transform.position.y:0.0})");
            }
            if (Part("view"))
            {
                if (fc) fc.Gear = false;
                foreach (float hm in new[] { 0.8f, 1.4f, 1.8f, 2.2f }) foreach (float yaw in new[] { 0f, 180f, 90f })
                {
                    var b = At(hm); yield return Stand(new Vector3(b.X, 0.05f, b.ZFront - 0.6f), yaw); var k = yaw == 0f ? Key.W : yaw == 180f ? Key.S : Key.A; string nm = $"9h up {b.H:0.0} m, the view {yaw:0} off the wall"; float up = -1f; yield return Watch(nm, 6f, t => { Keys(t > 0.05f && t < 0.2f ? new[] { k, Key.Space } : t < 1.2f ? new[] { k } : new Key[0]); if (up < 0f && w.transform.position.y > b.H - 0.1f && !M.Climbing && !M.ClimbExiting) up = t; return up >= 0f && t > up + 0.8f; });
                    Log($"{nm,-58} | up after {up:0.0} s | view turned by the climb {camOff:0.0} deg"); if (up < 0f) fails.Add($"{nm}: he is not on the top"); if (camOff > 0.5f) fails.Add($"{nm}: the climb turned the view {camOff:0} deg (0 wanted)");
                }
                // the gear: the key he takes hold with goes on meaning up, whatever the view does, till it is let go; then W is up and S is down
                if (fc && fc.enabled)
                {
                    fc.Gear = true; var f90 = PlaygroundFreeClimb.Faces[4];
                    foreach (var (what, yaw, k, turnTo) in new[] { ("W, the view on the wall", 0f, Key.W, 0f), ("S, his back to the wall", 180f, Key.S, 180f), ("A, the wall at his left", 90f, Key.A, 90f), ("D, the wall at his right", -90f, Key.D, -90f), ("W, then he looks away from the wall", 0f, Key.W, 180f), ("S, his back to it, then he looks at the wall", 180f, Key.S, 0f), ("W, then he looks 90 to the side", 0f, Key.W, 90f) })
                    {
                        yield return Stand(f90.Foot + Vector3.back * 0.75f + Vector3.up * 0.05f, yaw); string nm = $"9h gear, face 90, {what}"; float on = -1f, y0 = 0f, yLow = 9f, yUp = 0f, y1 = 0f, y2 = 0f, yS = 0f; bool lost = false; int stage = 0; float sT9 = 0f;
                        yield return Watch(nm, 9f, t =>
                        {
                            if (on < 0f) { Keys(t > 0.1f && t < 0.25f ? new[] { k, Key.Space } : new[] { k }); if (OnGear() && fc.InT > 0.9f) { on = t; y0 = hips.position.y; } return false; }
                            float u = t - on, y = hips.position.y; lost |= !OnGear(); if (lost) { Keys(); return true; }
                            if (stage == 0) { Keys(k); if (Mathf.Abs(Mathf.DeltaAngle(yaw, turnTo)) > 1f && u > 0.1f) h.Camera.Yaw = Mathf.MoveTowardsAngle(h.Camera.Yaw, turnTo, 400f * Time.deltaTime); yLow = Mathf.Min(yLow, y - y0); yUp = Mathf.Max(yUp, y - y0); if (u > 0.9f) { stage = 1; y1 = y; sT9 = t; } }
                            else if (stage == 1) { Keys(); if (t > sT9 + 0.4f) { stage = 2; sT9 = t; y1 = hips.position.y; } }
                            else if (stage == 2) { Keys(Key.S); if (t > sT9 + 0.7f) { stage = 3; sT9 = t; yS = y - y1; } }
                            else if (stage == 3) { Keys(); if (t > sT9 + 0.4f) { stage = 4; sT9 = t; y2 = y; } }
                            else { Keys(Key.W); if (t > sT9 + 0.7f) { y2 = y - y2; stage = 5; return true; } }
                            return false;
                        });
                        Log($"{nm,-58} | the key held 0.9 s on: {yUp * 100f:0} cm up, {-yLow * 100f:0} cm down | let go, then S: {yS * 100f:0} cm, then W: {y2 * 100f:0} cm | view turned by the climb {camOff:0.0} deg | {M3.Jump:0.0} cm ({M3.JumpAt})");
                        if (on < 0f) { fails.Add($"{nm}: no hold"); continue; } if (lost) fails.Add($"{nm}: he lost the hold"); if (yUp < 0.2f || yLow < -0.06f) fails.Add($"{nm}: the held key takes him {yUp * 100f:0} cm up and {-yLow * 100f:0} cm down (up wanted)"); if (stage == 5 && (yS > -0.1f || y2 < 0.1f)) fails.Add($"{nm}: pressed anew, S goes {yS * 100f:0} cm and W {y2 * 100f:0} cm (down and up wanted)"); if (camOff > 0.5f) fails.Add($"{nm}: the climb turned the view {camOff:0} deg (0 wanted)");
                        Keys(); fc.Gear = false; yield return Frames(40); fc.Gear = true;
                    }
                    // sideways: D goes to the right of the picture, from the wall's side and from the view out
                    foreach (var (what, turnTo) in new[] { ("the view on the wall", 0f), ("he looks away from the wall", 180f), ("he looks 60 to the side", 60f) }) foreach (var k in new[] { Key.A, Key.D })
                    {
                        yield return Stand(f90.Foot + Vector3.back * 0.75f + Vector3.up * 0.05f, 0f); string nm = $"9h gear, sideways {k}, {what}"; float on = -1f, x0 = 0f, by = 0f; Vector3 rt = default;
                        yield return Watch(nm, 7f, t => { if (on < 0f) { Keys(t > 0.1f && t < 0.25f ? new[] { Key.W, Key.Space } : new[] { Key.W }); if (OnGear() && fc.InT > 1.2f) on = t; return false; } float u = t - on; if (u < 0.8f) { Keys(); h.Camera.Yaw = Mathf.MoveTowardsAngle(h.Camera.Yaw, turnTo, 400f * Time.deltaTime); x0 = hips.position.x; rt = Quaternion.Euler(0f, h.Camera.Yaw, 0f) * Vector3.right; return false; } Keys(k); by = (hips.position.x - x0) * Mathf.Sign(rt.x); return u > 1.5f; });
                        Log($"{nm,-58} | {by * 100f:0} cm to the right of the picture | view turned by the climb {camOff:0.0} deg"); if (on < 0f) { fails.Add($"{nm}: no hold"); continue; } if (by * (k == Key.D ? 1f : -1f) < 0.1f) fails.Add($"{nm}: he goes {by * 100f:0} cm to the right of the picture"); if (camOff > 0.5f) fails.Add($"{nm}: the climb turned the view {camOff:0} deg (0 wanted)"); Keys(); fc.Gear = false; yield return Frames(40); fc.Gear = true;
                    }
                }
                // the hang by the hands after a jump that falls short: S let him go and W pull him up, however he looks
                if (fc) fc.Gear = false;
                foreach (float look in new[] { 0f, 180f }) foreach (var k in new[] { Key.W, Key.S })
                {
                    float edge = PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH; yield return Stand(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, edge - 1.6f), 0f); Keys(Key.W); float t0 = 0f; while (t0 < 3f && w.transform.position.z < edge - 0.35f) { t0 += Time.deltaTime; yield return null; }
                    Keys(Key.W, Key.Space); float hang = 0f; int d0 = C.Drops; string nm = $"9h gap hang, the view {look:0} off, {k}"; bool on = false; float end = -1f;
                    yield return Watch(nm, 6f, t => { on |= C.Hanging; if (C.Hanging) hang += Time.deltaTime; if (on && hang < 0.9f) h.Camera.Yaw = Mathf.MoveTowardsAngle(h.Camera.Yaw, look, 400f * Time.deltaTime); Keys(t < 0.45f ? new[] { Key.W } : hang > 0.9f && end < 0f ? new[] { k } : new Key[0]); if (hang > 0.9f && !M.Climbing && !M.ClimbExiting && w.Grounded && end < 0f) end = t; return end >= 0f && t > end + 0.3f; });
                    bool up = w.transform.position.y > top - 0.2f, let = C.Drops != d0; Log($"{nm,-58} | hung {hang:0.0} s, ends {(up ? "on the top" : let ? "let go, on the ground" : "?")} | view turned by the climb {camOff:0.0} deg"); if (!on || (k == Key.W ? !up : !let)) fails.Add($"{nm}: {(up ? "pulled up" : let ? "let go" : "nothing")}"); if (camOff > 0.5f) fails.Add($"{nm}: the climb turned the view {camOff:0} deg (0 wanted)");
                }
            }
            if (fc) fc.Gear = gear0; if (h.Body) { h.Body.Stamina = 100f; h.Body.Exhausted = false; }
            Keys(); yield return null; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            w.Move = Vector2.zero; w.Teleport(new Vector3(tall.X, 0.05f, tall.ZFront - 6f), 0f); yield return Frames(20);
        }
    }
}
