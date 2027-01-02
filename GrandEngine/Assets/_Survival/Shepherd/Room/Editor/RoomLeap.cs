using System;
using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // Space in Fight mode with his own keys (the director 3 Jan): the leap, lying till a move key, the landing roll, Left Ctrl as the crouch, Explore as it was, and a wall he can climb
    static partial class RoomGate
    {
        static IEnumerator TwentyOne()
        {
            R.GateHidden = R.GateSafe = true; Time.captureFramerate = 60; var L = R.Leap; var n = LeapNumbers.Now; var P = R.Rig.Player; WalkFilm film = null; float slowest = 0f; var start = Vector3.zero; Vector3 way0 = Vector3.forward; yield return Fresh(-R.Forward * 30f, "the leap");
            void Cam() { if (film == null) return; var mid = R.Me; var side = Vector3.Cross(Vector3.up, way0); film.Tick(mid + side * 4.2f + Vector3.up * 1.3f - way0 * 0.6f, mid + Vector3.up * 0.6f); }
            IEnumerator Hold1(Func<bool> f, float s) { float t = Time.time + s; while (!f() && Time.time < t) { Cam(); yield return null; } }
            IEnumerator Put(float yaw = 0f) { foreach (var k in new[] { Key.W, Key.A, Key.S, Key.D, Key.Space, Key.LeftShift, Key.LeftCtrl }) GateInput.Hold(k, false); yield return Secs(0.3f); L.Stop("gate"); Stand(R.StartAt + Vector3.Cross(Vector3.up, R.Forward) * 4f, R.StartYaw + yaw); R.Rig.Body.Stamina = 100f; yield return Secs(0.8f); }
            IEnumerator Side(string name) { Cam(); var s = Vector3.Cross(Vector3.up, L.Way); yield return Look(name, R.Me + s * 3.4f + Vector3.up * 1.2f, R.Me + Vector3.up * 0.5f); }
            yield return Put(); L.GetComponent<FightLeap>().Ask(R.Forward); yield return Secs(0.2f); var pose = L.Pose; Check(pose != null && pose.Ok, "its poses are there"); if (pose != null && pose.Ok) { string h = ""; for (float s = 0f; s < pose.RollLen; s += 0.1f) { var (a, b) = pose.Heights(s); h += $"{s:0.0}:{a:0.00}/{b:0.00} "; } Debug.Log($"ROOMGATE measured roll clip {pose.RollLen:0.00} s, lying clip {pose.FlatLen:0.00} s, hips/head over the ground by its time: {h}"); }
            foreach (bool running in new[] { false, true })
            {   // the leap, and he lies
                yield return Put(); string m = running ? "a run" : "a stand"; if (running) { GateInput.Hold(Key.W, true); GateInput.Hold(Key.LeftShift, true); yield return Secs(1.2f); } float v0 = P.Speed; int c0 = L.Leaps; film = running ? new WalkFilm(Path.Combine(outDir, "film_lie")) { Soft = 1000f } : null; way0 = R.Forward; yield return Hold1(() => false, 0.3f); var at = R.Me;
                GateInput.Hold(Key.W, true); GateInput.Hold(Key.Space, true); float t0 = Time.time; yield return Hold1(() => L.Leaps > c0, 1f); float lag = Time.time - t0; at = R.Me; float a0 = Time.time; yield return Hold1(() => R.Me != at, 0.2f); Check(L.Leaps == c0 + 1, $"from {m} ({v0:0.0} m/s) Space leaps; the first movement {(Time.time - a0) * 1000f:0} ms after he took the key (the test's own key came {lag * 1000f:0} ms late)"); GateInput.Hold(Key.Space, false); GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false);
                yield return Hold1(() => L.Rule.T > 0.2f, 1f); if (!running) yield return Side("l_1_leap"); yield return Hold1(() => L.Rule.Now != LeapRule.Phase.Leap, 2f); float air = Time.time - a0; Check(L.Rule.Now == LeapRule.Phase.Lie && Mathf.Abs(air - n.airS) < 0.12f, $"he lands lying after {air:0.00} s (row {n.airS:0.00})"); yield return Hold1(() => false, 0.5f); Check(Mathf.Abs(L.WentM - n.farM) < 0.6f, $"{L.WentM:0.0} m from where he leapt (row {n.farM:0.0})"); if (!running) { yield return Side("l_2_lying"); yield return Pic("l_2_lying_his_view"); }
                int shot0 = R.Gun.InMag; LoopGun.GateTrigger = true; yield return Hold1(() => false, 0.5f); LoopGun.GateTrigger = false; Check(R.Gun.InMag == shot0, "lying he does not shoot"); yield return Hold1(() => false, 1f); Check(L.Rule.Now == LeapRule.Phase.Lie, "with no key he goes on lying"); var lay = R.Me; GateInput.Hold(Key.W, true); GateInput.Hold(Key.LeftShift, true); yield return Hold1(() => L.Rule.Now == LeapRule.Phase.Stand, 1f); float s0 = Time.time; yield return Hold1(() => L.Rule.T > n.standS * 0.5f, 1f); if (!running) yield return Side("l_3_standing_up"); yield return Hold1(() => !L.Rule.On, 2f); Check(Mathf.Abs(Time.time - s0 - n.standS) < 0.12f, $"a move key stands him up in {Time.time - s0:0.00} s"); yield return Hold1(() => P.Speed > 3f, 2f); Check(P.Speed > 3f, $"and he runs, {P.Speed:0.0} m/s {Time.time - s0:0.00} s after the key"); yield return Hold1(() => false, 0.6f); film?.End(); film = null;
            }
            {   // the landing roll
                yield return Put(); film = new WalkFilm(Path.Combine(outDir, "film_roll")) { Soft = 1000f }; GateInput.Hold(Key.W, true); GateInput.Hold(Key.LeftShift, true); yield return Hold1(() => false, 1.3f); float v0 = P.Speed; int r0 = L.Rolls, l0 = L.Leaps; GateInput.Hold(Key.Space, true); yield return Hold1(() => L.Leaps > l0, 1f); GateInput.Hold(Key.Space, false); yield return Hold1(() => L.Rule.T > n.airS - n.rollWindowS - 0.02f, 1f); GateInput.Hold(Key.Space, true); yield return Hold1(() => L.Rule.Now != LeapRule.Phase.Leap, 2f); GateInput.Hold(Key.Space, false); Check(L.Rolls == r0 + 1, $"the second Space just before the ground rolls him (early by {L.Rule.EarlyBy:0.00})"); yield return Hold1(() => L.Rule.T > n.rollS * 0.4f, 1f); slowest = 99f; var was = R.Me; float end = Time.time + 1.2f; while (Time.time < end) { Cam(); yield return null; slowest = Mathf.Min(slowest, Vector3.ProjectOnPlane(R.Me - was, Vector3.up).magnitude / Mathf.Max(1e-4f, Time.deltaTime)); was = R.Me; }
                Check(!L.Rule.On && P.Speed > v0 * 0.7f, $"he ran {v0:0.0} m/s before, the slowest from the roll on was {slowest:0.0}, then {P.Speed:0.0}"); film.End(); film = null;
                yield return Put(); l0 = L.Leaps; GateInput.Hold(Key.D, true); GateInput.Hold(Key.Space, true); yield return Until(() => L.Leaps > l0, 1f); GateInput.Hold(Key.Space, false); yield return Until(() => L.Rule.T > n.airS - n.rollWindowS + 0.03f, 1f); GateInput.Hold(Key.Space, true); yield return Until(() => L.Rule.Now == LeapRule.Phase.Roll && L.Rule.T > n.rollS * 0.4f, 1f); yield return Side("l_4_roll"); Check(Vector3.Angle(L.Way, Quaternion.Euler(0f, R.StartYaw + 90f, 0f) * Vector3.forward) < 3f, "D leaps to his right");
                yield return Put(); l0 = L.Leaps; r0 = L.Rolls; GateInput.Hold(Key.W, true); GateInput.Hold(Key.Space, true); yield return Until(() => L.Leaps > l0, 1f); GateInput.Hold(Key.Space, false); yield return null; yield return null; GateInput.Hold(Key.Space, true); yield return Until(() => L.Rule.Now != LeapRule.Phase.Leap, 2f); Check(L.Rolls == r0 && L.Rule.EarlyBy > 0f, $"a second Space {L.Rule.EarlyBy:0.00} s before the ground is too early: no roll"); GateInput.Hold(Key.Space, false); yield return Until(() => !L.Rule.On, 2f); Check(!L.Rule.On, "the move key held all the time stands him up at once");
            }
            {   // no key, and Left Ctrl
                yield return Put(); int l0 = L.Leaps; GateInput.Hold(Key.Space, true); yield return Until(() => L.Leaps > l0, 1f); GateInput.Hold(Key.Space, false); yield return Secs(0.8f); Check(L.Leaps == l0 + 1 && Vector3.Angle(L.Way, -R.Forward) < 3f && Vector3.Dot(R.Me - (R.StartAt + Vector3.Cross(Vector3.up, R.Forward) * 4f), -R.Forward) > n.farM * 0.7f, "with no key held he leaps back from where he looks"); yield return Side("l_5_back");
                yield return Put(); int d0 = R.Rig.Act.Dives; l0 = L.Leaps; foreach (bool walks in new[] { true, false }) { if (walks) { GateInput.Hold(Key.W, true); yield return Secs(0.6f); } bool was = R.Rig.Mix.Crouched; GateInput.Hold(Key.LeftCtrl, true); yield return Secs(0.4f); GateInput.Hold(Key.LeftCtrl, false); yield return Secs(0.2f); bool now = R.Rig.Mix.Crouched; GateInput.Hold(Key.LeftCtrl, true); yield return Secs(0.4f); GateInput.Hold(Key.LeftCtrl, false); yield return Secs(0.2f); Check(!was && now && !R.Rig.Mix.Crouched && R.Rig.Act.Dives == d0 && L.Leaps == l0, $"{(walks ? "walking" : "standing")}, Left Ctrl crouches him and stands him up again; no roll"); GateInput.Hold(Key.W, false); yield return Secs(0.3f); }
            }
            {   // the wall he can climb: in front of the hide wall
                var w = R.Pieces[1].transform; foreach (var (key, name) in new[] { (Key.W, "toward it"), (Key.S, "away from it"), (Key.None, "no key") })
                {
                    yield return Put(); Stand(w.position - R.Forward * 0.85f, R.StartYaw); yield return Secs(0.6f); int l0 = L.Leaps, c0 = R.LeapKeys.Climbs; if (key != Key.None) GateInput.Hold(key, true); GateInput.Hold(Key.Space, true); yield return Until(() => L.Leaps > l0 || R.LeapKeys.Climbs > c0, 1f); GateInput.Hold(Key.Space, false); if (key != Key.None) GateInput.Hold(key, false); bool climbs = R.LeapKeys.Climbs > c0;
                    Check(key == Key.W ? climbs && L.Leaps == l0 : !climbs && L.Leaps == l0 + 1, $"at a 2.3 m wall, {name}: he {(climbs ? "climbs" : L.Leaps > l0 ? "leaps" : "does nothing")}"); yield return Until(() => !R.Rig.Mix.Climbing && !R.Rig.Mix.ClimbExiting, 6f); yield return Secs(0.5f);
                }
            }
            if (LoopModes.Active)
            {   // Explore as it was
                yield return Put(); yield return GateInput.Tap(LoopModes.SwitchKey); yield return Secs(1.5f); int l0 = L.Leaps, j0 = R.Rig.Act.Jumps; GateInput.Hold(Key.W, true); GateInput.Hold(Key.Space, true); yield return Secs(0.4f); GateInput.Hold(Key.Space, false); GateInput.Hold(Key.W, false); Check(!LoopModes.WeaponOut && L.Leaps == l0 && R.Rig.Act.Jumps == j0 + 1, $"in Explore mode Space jumps ({R.Rig.Act.Jumps - j0}) and does not leap ({L.Leaps - l0})"); yield return Secs(1f); yield return GateInput.Tap(LoopModes.SwitchKey); yield return Secs(1.5f);
            }
            {   // thrown while he lies, and the fight begun again while he lies
                yield return Put(); GateInput.Hold(Key.Space, true); yield return Secs(0.3f); GateInput.Hold(Key.Space, false); yield return Until(() => L.Rule.Now == LeapRule.Phase.Lie, 2f); F.Thrown(0, R.Forward, 2f, 1.2f); yield return Secs(0.2f); Check(!L.Rule.On && R.Knock.Down, "a charged strike throws him out of his lying"); yield return Until(() => !R.Knock.Down, 3f); yield return Secs(0.3f); Check(!GE.Survival.Move.MoveAct.Busy && P.HeldSpeedShare > 0.9f, "and then he has his keys again");
                yield return Secs(1.2f); GateInput.Hold(Key.Space, true); yield return Secs(0.3f); GateInput.Hold(Key.Space, false); yield return Until(() => L.Rule.Now == LeapRule.Phase.Lie, 2f); R.Restart("again"); yield return Secs(0.5f); Check(!L.Rule.On && !GE.Survival.Move.MoveAct.Busy && P.HeldSpeedShare > 0.9f, "the fight begun again while he lies: he stands at the start with his keys");
            }
            Time.captureFramerate = 30; R.GateHidden = false;
        }
    }
}
