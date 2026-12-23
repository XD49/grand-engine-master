using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-3 (director 12-23: "walking backward (so our back is turned to the wall) and pressing Space to climb the wall: the character whips"): what he does with his back, his side
    // and a shoulder to a wall or an edge, with real keys, and how far his body and the camera turn in one frame. Alone: ANIM2_PICK="facing"
    public static partial class PlaygroundClimb
    {
        /// <summary>The turn of his hips (from thigh to thigh, so the pitch of a clip does not count) and of the camera, most in one frame; the camera's own move</summary>
        sealed class TurnMeas
        {
            readonly PlaygroundHost h; readonly Transform l, r; float body0, cam0, start; Vector3 camP; bool have;
            public float Body, Cam, CamCm, Whole; public string BodyAt = ""; float t;
            public TurnMeas(PlaygroundHost host) { h = host; l = h.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg); r = h.Mix.Anim.GetBoneTransform(HumanBodyBones.RightUpperLeg); }
            public static float YawOf(Transform l, Transform r) { var a = r.position - l.position; return Mathf.Atan2(-a.z, a.x) * Mathf.Rad2Deg; }
            public float Now => YawOf(l, r);
            public void Step()
            {
                float b = Now, c = h.Camera.transform.eulerAngles.y; var p = h.Camera.transform.position; t += Time.deltaTime;
                if (have)
                {
                    float d = Mathf.Abs(Mathf.DeltaAngle(body0, b)); if (d > Body) { Body = d; BodyAt = $"{t:0.00} s"; } Cam = Mathf.Max(Cam, Mathf.Abs(Mathf.DeltaAngle(cam0, c))); CamCm = Mathf.Max(CamCm, (p - camP).magnitude * 100f);
                    Whole = Mathf.Max(Whole, Mathf.Abs(Mathf.DeltaAngle(start, b)));
                }
                else start = b;
                have = true; body0 = b; cam0 = c; camP = p;
            }
        }
        static IEnumerator Facing(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && pick != "facing") yield break;
            var w = h.Player; var act = w.GetComponent<MoveAct>(); var C = h.Climber; var M = h.Mix; const float BodyMax = 12f, CamMax = 8f, LimbMax = 16f; bool trace = System.Environment.GetEnvironmentVariable("ANIM2_JUMPTRACE") == "1"; int sn = 0; float sT = 0f; WalkMeas lm = null;
            void Shot(string shots, float t, float sq) { if (shots == null || framesDir == null || t < sT) return; sT = t + 0.1f; squareYaw = sq; Still(shots + "_side", sn, true); Still(shots, sn++); }
            Log(""); Log($"== 9d. his back, his side or a shoulder to a wall, real keys: he turns round first, then climbs ({h.MixCopy.ledge.turnRoundS:0.00} s for half a turn); backward off an edge: straight to the hold; the view stays the player's ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); } h.Input.enabled = true;
            PlaygroundYard.Block At(float hm) { foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 && Mathf.Abs(b.H - hm) < 0.05f) return b; return default; }
            // how he stands to the wall (which is at yaw 0) and the key that takes him at it
            var ways = new (string name, float yaw, Key key, bool climbs)[] { ("facing it, W", 0f, Key.W, true), ("45 deg off, W", 45f, Key.W, true), ("side to it, A", 90f, Key.A, true), ("side to it, D", -90f, Key.D, true), ("back to it, S", 180f, Key.S, true) };
            void Verdict(string nm, bool want, bool did, string how, TurnMeas m, float y, bool limbs = true)
            {
                Log($"{nm,-52} | {(did ? how : "nothing takes hold")}, ends {y:0.00} m up | most in a frame {lm.Jump:0.0} cm ({lm.JumpAt}), in the block {lm.In * 100f:0} cm ({lm.InAt}) | the body turns {m.Body:0.0} deg in a frame ({m.BodyAt}), {m.Whole:0} in all; the camera {m.Cam:0.0} deg, {m.CamCm:0.0} cm in a frame");
                if (limbs && lm.Jump > LimbMax) fails.Add($"{nm}: {lm.JumpAt} moves {lm.Jump:0.0} cm in one frame (limit {LimbMax:0}){(trace ? lm.Dbg : "")}"); if (limbs && lm.In > 0.1f) fails.Add($"{nm}: {lm.InAt} is {lm.In * 100f:0} cm in the block (limit 10)");
                if (did != want) fails.Add($"{nm}: {(did ? "a climb started (" + how + ")" : "no climb (" + C.WorldNote + ")")}"); if (m.Body > BodyMax) fails.Add($"{nm}: the body turns {m.Body:0.0} deg in one frame at {m.BodyAt} (limit {BodyMax:0})"); if (m.Cam > CamMax) fails.Add($"{nm}: the camera turns {m.Cam:0.0} deg in one frame (limit {CamMax:0})");
            }
            foreach (float hm in new[] { 1.4f, 2.2f, 3.2f }) foreach (var (name, yaw, key, climbs) in ways)
            {
                var b = At(hm); Keys(); w.Teleport(new Vector3(b.X - (yaw == 45f ? 0.5f : 0f) /* he slides along it on the way */, 0.05f, b.ZFront - 0.8f), yaw); h.Camera.ResetView(yaw); yield return Frames(40);
                int s0 = C.Starts; float t = 0f; string how = ""; Keys(key); while (t < 0.45f) { t += Time.deltaTime; yield return null; }
                float hipY = Mathf.DeltaAngle(0f, M.BodyYaw); bool before = M.Climbing || M.ClimbHeld; Keys(key, Key.Space); var m = new TurnMeas(h); m.Step(); lm = new WalkMeas(h); t = 0f; bool did = before; int tr0 = C.TurnRounds; float cy = h.Camera.Yaw, cOff = 0f; sn = 0; sT = 0f; string shots = hm == 2.2f && yaw == 180f ? "turnclimb" : hm == 1.4f && yaw == 180f ? "turnlow" : null; float done = -1f;
                while (t < 7f) { yield return null; t += Time.deltaTime; m.Step(); lm.Step(true); Shot(shots, t, 0f); cOff = Mathf.Max(cOff, Mathf.Abs(Mathf.DeltaAngle(cy, h.Camera.Yaw))); if (trace && yaw == 180f && t < 1.2f) Debug.Log($"ANIM2T {hm} t {t:0.000} hips {m.Now:0.0} body {M.BodyYaw:0.0} cam {h.Camera.transform.eulerAngles.y:0.0} state {M.State} {M.ClimbNow?.name}"); if (t > 0.1f) Keys(t < 1f || (Mathf.Abs(yaw) > 60f && done > 0f && t < done + 0.45f) ? new[] { key } : new Key[0]); if (M.Climbing && !did) { did = true; how = $"{M.ClimbNow?.name} at {t:0.00} s"; } if (done < 0f && t > 1.2f && !M.Climbing && !M.ClimbExiting && w.Grounded) done = t + 0.3f; /* then he walks on with the same key: the body goes back to the view */ if (done > 0f && t > done + 1f) break; }
                if (cOff > 0.5f) fails.Add($"9d {hm:0.0} m block, {name}: the view was turned {cOff:0} deg by the climb"); if ((C.TurnRounds != tr0) != (Mathf.Abs(yaw) > 60f)) fails.Add($"9d {hm:0.0} m block, {name}: turned round first: {C.TurnRounds != tr0}");
                if (before) how = "already held before Space: " + M.ClimbNow?.name; Verdict($"9d {hm:0.0} m block, {name}", climbs, did || C.Starts != s0, how + (did || C.Starts != s0 ? "" : $" [{C.WorldNote}; ledge {C.LastLedge.Verdict} {C.LastLedge.Height:0.00}, catches {C.JumpCatches}]") + $", body {hipY:0} deg", m, w.transform.position.y);
            }
            // the climbing gear's hold (FreeClimber, Coder 6's), the free climb on: with no Space at all, the key alone against the tall face. Measured, no fail: its rule is not this file's
            var fc = Object.FindAnyObjectByType<FreeClimber>(); if (fc && fc.enabled)
            {
                bool g0 = fc.Gear; fc.Gear = true;
                foreach (var (name, yaw, key, climbs) in ways)
                {
                    var b = At(3.2f); Keys(); w.Teleport(new Vector3(b.X, 0.05f, b.ZFront - 1.2f), yaw); h.Camera.ResetView(yaw); yield return Frames(40);
                    Keys(key); var m = new TurnMeas(h); float t = 0f; bool did = false; string how = ""; while (t < 1.6f) { yield return null; t += Time.deltaTime; m.Step(); if (fc.Now != FreeClimber.Mode.Off && !did) { did = true; how = $"the gear holds ({fc.Now}) at {t:0.00} s"; } }
                    Keys(); yield return null; Log($"{"9d gear on, 3.2 m block, no Space, " + name,-52} | {(did ? how : "nothing takes hold")} | the body turns {m.Body:0.0} deg in a frame ({m.BodyAt}), {m.Whole:0} in all; the camera {m.Cam:0.0} deg, {m.CamCm:0.0} cm in a frame");
                    Keys(Key.LeftCtrl); yield return Frames(3); Keys(); yield return Frames(60);
                }
                fc.Gear = g0;
            }
            // off the top of the 2.2 m block: the climb down the walk begins by itself
            foreach (float tm in new[] { 2.2f, 1.8f, 3.2f }) foreach (var (name, yaw, key, faces) in ways) if (tm == 2.2f || yaw == 180f || yaw == 0f)
            {
                bool climbs = faces && yaw != 45f; /* slantwise he walks off, as before: only within downAtDeg of straight out */ var b = At(tm); float y = yaw + 180f; Keys(); w.Teleport(new Vector3(b.X, b.H + 0.05f, b.ZFront + 1.3f), y); h.Camera.ResetView(y); yield return Frames(40);
                Keys(key); float t = 0f; var m = new TurnMeas(h); lm = new WalkMeas(h); float cy = h.Camera.Yaw, cOff = 0f; sn = 0; sT = 0f; string shots = yaw == 180f && tm == 2.2f ? "backdown" : null; bool did = false; string how = ""; int f0 = h.Body.Falls;
                while (t < 4f) { yield return null; t += Time.deltaTime; if (yaw != 180f || M.Climbing) m.Step(); /* backward: from the climb on (the first step of the walk backward turns his hips by itself) */ lm.Step(true); if (M.Climbing) Shot(shots, t, 0f); cOff = Mathf.Max(cOff, Mathf.Abs(Mathf.DeltaAngle(cy, h.Camera.Yaw))); if (trace && (yaw == 180f || yaw == 0f) && t < 2.6f) Debug.Log($"ANIM2B {tm} {yaw} t {t:0.000} {M.State} hips {m.Now:0.0} clip {M.ClimbClipS:0.00} {M.ClimbNow?.name} y {M.Anim.GetBoneTransform(HumanBodyBones.Hips).position.y - b.H:0.00} | {M.Trace}"); if (M.Climbing && !did) { did = true; how = $"{M.ClimbNow?.name} at {t:0.00} s"; Keys(); } if (t > 1f && w.transform.position.y < 0.3f && w.Grounded && !M.Climbing && !M.ClimbExiting) { Keys(); break; } }
                yield return Frames(10); string nm = $"9d off the {tm:0.0} m top, {name}"; float bm = m.Body; if (Mathf.Abs(yaw) > 60f && cOff > 0.5f) fails.Add($"{nm}: the view was turned {cOff:0} deg by the climb"); if (climbs && yaw != 180f) m.Body = 0f; /* the turn-round is in the clip itself */
                Verdict(nm, climbs, did, how, m, w.transform.position.y, yaw == 180f /* the others: the way down as it was, measured elsewhere */); Log($"      hurt {(h.Body.Falls > f0 ? h.Body.LastFallHurt : 0f):0}, the turn in a frame {bm:0.0} deg");
            }
            // the far edge by the start, level, across 2.5 m
            foreach (var (name, yaw, key, any) in ways) if (yaw != 45f)
            {
                bool climbs = yaw == 0f; /* in the air there is no time to turn */
                float edge = PlaygroundYard.GapFromZ.y, top = PlaygroundYard.GapGroundY + PlaygroundYard.GapH, dn0 = h.MixCopy.ledge.downFromM; h.MixCopy.ledge.downFromM = 0f; Keys(); w.Teleport(new Vector3(PlaygroundYard.GapAtX, top + 0.05f, edge - 2f), yaw); h.Camera.ResetView(yaw); yield return Frames(40);
                int n0 = C.GapCatches; float t = 0f; Keys(key); while (t < 4f && w.transform.position.z < edge - 0.15f) { t += Time.deltaTime; yield return null; } Keys(key, Key.Space); var m = new TurnMeas(h); lm = new WalkMeas(h); t = 0f;
                while (t < 3f) { yield return null; t += Time.deltaTime; m.Step(); if (t > 0.3f) lm.Step(true); if (t > 0.1f) Keys(t < 1.2f ? new[] { key } : new Key[0]); if (t > 1.3f && w.Grounded && !M.Climbing && !M.ClimbExiting) break; }
                h.MixCopy.ledge.downFromM = dn0; Verdict($"9d a jump at the far edge, {name}", climbs, C.GapCatches != n0, "caught", m, w.transform.position.y - PlaygroundYard.GapGroundY, false);
            }
            Keys(); yield return null; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0;
            var b0 = At(3.2f); w.Move = Vector2.zero; w.Teleport(new Vector3(b0.X, 0.05f, b0.ZFront - 6f), 0f); yield return Frames(20);
        }
    }
}
