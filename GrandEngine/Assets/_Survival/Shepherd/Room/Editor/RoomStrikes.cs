using System;
using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1, the three ground strikes: each is seen coming, lands round the hammer, does to him what its rows say, and his roll saves him (his own keys)
    static partial class RoomGate
    {
        static WalkFilm film; static ShepherdNumbers N => ShepherdNumbers.Now;
        static Vector3 Flat3(Vector3 v) { v.y = 0f; return v.normalized; }
        /// <summary>No roller disturbs the measure: gone, or (the pulse needs one that is out) far off</summary>
        static void KeepOn(bool one = false) { if (!one) { if (Q.Rollers.Count > 0) Q.Rollers.Clear(); return; } foreach (var r in Q.Rollers) if (!r.Under) { var p = Q.At + R.Forward * (22f + r.Id % 7); p.y = R.T.Ground.SurfaceHeight(p.x, p.z); r.At = p; } }
        static void Fit() { var mb = R.Rig.Player.GetComponent<GE.Survival.Move.MoveBody>(); if (mb) mb.Stamina = 100f; }
        /// <summary>He stands so far from the hammer, on the side away from the machine</summary>
        static Vector3 Out3 => Flat3(Q.Hammer - Q.At); static void Beside(float m, float turn = 0f) { Fit(); var w = Quaternion.Euler(0f, turn, 0f) * Out3; Stand(Q.Hammer + w * m, Quaternion.LookRotation(-w).eulerAngles.y); }
        static float Left(StrikeKind k) => Q.NextStrike(out var m) && m.Kind == k ? m.LeftS : 99f;
        static void Film() => film?.Tick(Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(11f, 4.5f, 9f), Q.Hammer + Vector3.up * 1.2f);
        static IEnumerator Keep(Func<bool> f, float s, bool one = false, bool filmed = false) { float t = Time.time + s; while (!f() && Time.time < t) { KeepOn(one); if (filmed) Film(); yield return null; } }
        static IEnumerator Planted() { yield return Until(() => Q.State == ShepherdState.Stands, 40f); }
        static float High() => R.Me.y - R.T.Ground.SurfaceHeight(R.Me.x, R.Me.z);

        static IEnumerator Eight()
        {
            float near = N.chargeNearM, call = N.callHarm; F.Shake.Most = 0f;
            // 1 the call
            yield return Fresh(-R.Forward * 15f, "the call slam"); R.GateSafe = false; R.Body.Health = 100f; yield return Keep(() => Left(StrikeKind.Call) < N.SwingS * 0.6f, 40f); Check(F.Ring.On && F.Ring.Kind == StrikeKind.Call, "its ring is on the snow before it lands"); Beside(2.4f); var c0 = R.Me; int a = F.StrikeHits; yield return Look("8_call_comes", By(9f, 4f, 9f), Q.Hammer + Vector3.up); yield return Pic("8_call_his_view"); yield return Keep(() => F.Strikes[0] > 0, 4f); yield return Secs(0.1f); yield return Look("8_call_lands", By(9f, 4f, 9f), Q.Hammer + Vector3.up);
            Check(F.StrikeHits == a + 1 && Mathf.Abs(100f - N.callHarm - R.Body.Health) < 1.5f, $"2.4 m from the hammer the call hits him once: health {R.Body.Health:0}"); R.GateSafe = true; yield return Secs(0.3f); { var w = R.Me - c0; Check(Mathf.Abs(Flat2(w) - N.callPushM) < 0.35f && Vector3.Angle(Flat3(w), Flat3(c0 - Q.Hammer)) < 12f, $"and pushes him {Flat2(w):0.00} m off"); } float off = Flat2(Q.Hammer - F.Crane.StaffFoot); Check(off < 0.2f, $"the ring's middle is where the staff stands: {off:0.00} m off");
            // 2 the pulse
            N.chargeNearM = 0f; yield return Fresh(-R.Forward * 15f, "the pulse"); yield return Planted(); yield return Until(() => Q.Rollers.Any(r => !r.Under) && F.Strikes[1] > 0, 20f); var gaps = ""; float last = -1f; bool even = true, upright = true;
            for (int i = 0; i < 4; i++)
            {
                yield return Keep(() => Left(StrikeKind.Pulse) < 1.2f && Left(StrikeKind.Pulse) > 0.8f, 9f, true); Beside(3f, i * 40f - 60f); var p0 = R.Me; int h = F.Pushes, s0 = F.Strikes[1], downs = R.Knock ? R.Knock.Downs : 0; R.GateSafe = i > 0; R.Body.Health = 100f; yield return Keep(() => Left(StrikeKind.Pulse) < 0.35f, 2f, true); if (i == 0) { yield return Look("8_pulse_comes", By(9f, 4f, 9f), Q.Hammer + Vector3.up); }
                yield return Keep(() => F.Strikes[1] > s0, 2f, true); float at = Time.time; if (i > 1 && last > 0f) { gaps += $"{at - last:0.00} "; even &= Mathf.Abs(Mathf.Repeat(at - last + 0.5f, F.Tier.WakeS) - 0.5f) < 0.07f; } last = at; yield return Keep(() => false, 0.1f, true); if (i == 1) yield return Pic("8_pulse_his_view"); yield return Keep(() => false, 0.4f, true); var went = R.Me - p0; float side = Vector3.Angle(Flat3(went), Flat3(p0 - Q.Hammer)); upright &= !(R.Knock && R.Knock.Down) && (R.Knock ? R.Knock.Downs : 0) == downs && !GE.Survival.Move.MoveAct.Busy;
                Check(F.Pushes == h + 1 && Mathf.Abs(Flat2(went) - N.pulsePushM) < 0.3f && side < 10f && High() < 0.3f, $"pulse {i + 1}: pushed {Flat2(went):0.00} m, {side:0} degrees off the line from the hammer, {High():0.00} m over the snow{(i == 0 ? $", health {R.Body.Health:0}" : "")}"); if (i == 0) Check(Mathf.Abs(100f - N.pulseHarm - R.Body.Health) < 1.5f, "it hurts a little"); R.GateSafe = true;
            }
            Check(even, $"with the drops, on their beat of {F.Tier.WakeS:0.0} s: {gaps}"); Check(upright, "he stays on his feet and may shoot"); { Beside(3f); int s = F.Strikes[1], b0 = F.Blows; N.wakesABlow = 0; yield return Keep(() => false, 9f); Check(F.Strikes[1] - s == F.Blows - b0 && F.Blows > b0, $"it wakes nobody: {F.Strikes[1] - s} pulse(s) in 9 s, {F.Blows - b0} blows"); N.wakesABlow = 2; }
            {   // rollers all round him do not hold him
                yield return Until(() => Q.Rollers.Count(r => !r.Under) > 3, 25f); yield return Until(() => Left(StrikeKind.Pulse) < 0.2f, 9f); Beside(3f); int k = 0; foreach (var x in Q.Rollers) if (!x.Under && x.State == RollerState.Free) x.At = R.Me + Quaternion.Euler(0f, 15f - 30f * (k % 2) + 180f * (k++ / 2), 0f) * Out3 * 0.9f; var p0 = R.Me; int h = F.Pushes; yield return Until(() => F.Pushes > h, 2f); yield return Secs(0.35f); float far = Vector3.Dot(R.Me - p0, Out3); Check(F.Pushes > h && far > 1.1f, $"with {k} rollers round him the pulse still pushes him {far:0.00} m");
            }
            {   // a wall in the way he is pushed
                yield return Until(() => Q.Rollers.Any(r => !r.Under), 15f); var wall = R.Pieces.First(x => x.name.StartsWith("hide wall")).transform; yield return Keep(() => Left(StrikeKind.Pulse) < 1.5f && Left(StrikeKind.Pulse) > 0.8f, 9f, true); Beside(3f); wall.SetPositionAndRotation(Q.Hammer + Out3 * 4f + Vector3.up, Quaternion.LookRotation(Out3)); wall.localScale = new Vector3(6f, 3f, 0.15f); Physics.SyncTransforms(); var p0 = R.Me; int h = F.Pushes; yield return Keep(() => F.Pushes > h, 3f, true); yield return Keep(() => false, 0.5f, true); float far = Vector3.Dot(R.Me - p0, Out3); Check(F.Pushes > h && far < 1f && far > 0.1f, $"a wall 1 m behind him stops it: {far:0.00} m"); wall.position += Vector3.down * 30f;
            }
            N.chargeNearM = near;
            // 3 the charged one
            film = new WalkFilm(Path.Combine(outDir, "film_strike")); yield return Fresh(-R.Forward * 15f, "the charged slam"); yield return Planted(); yield return Secs(6f); R.GateSafe = false; R.Body.Health = 100f; foreach (var r in Q.Rollers) if (!r.Under) r.At = Q.Hammer + Quaternion.Euler(0f, r.Id * 67f, 0f) * Out3 * 3f; Beside(4f, 25f); float t0 = Time.time; yield return Until(() => { if (Q.State != ShepherdState.Charges) { R.Body.Health = 100f; Beside(4f, 25f); } Film(); return Q.State == ShepherdState.Charges; }, 9f); float hold = Time.time - t0; R.GateSafe = true; Check(Q.State == ShepherdState.Charges && Mathf.Abs(hold - N.chargeHoldS) < 0.4f, $"he stays near {hold:0.0} s: it charges"); if (Q.State != ShepherdState.Charges) yield break;
            t0 = Time.time; int blows = F.Blows, pulses = F.Strikes[1], woke = F.Woke, scat = F.Scattered; var p = R.Me; foreach (var (share, name) in new[] { (0.3f, "8_charge_1"), (0.75f, "8_charge_2"), (0.88f, "8_charge_3_top") }) { yield return Until(() => { Film(); return Q.WeightShare > share || Q.State != ShepherdState.Charges; }, 6f); if (share > 0.7f && share < 0.9f) { Beside(4f, 25f); yield return null; yield return Pic("8_charge_his_view"); } else if (share > 0.9f) { Beside(4f, 25f); p = R.Me; } yield return Look(name, By(10f, 4.5f, 9f), Q.Hammer + Vector3.up * 1.5f); }
            yield return Until(() => { Film(); if (F.Strikes[2] == 0) p = R.Me; /* the crowd shoves him about until then */ return F.Strikes[2] > 0; }, 3f); float lasted = Time.time - t0, hitAt = Time.time; Check(Mathf.Abs(lasted - N.chargeS) < N.chargeSpreadS + 0.15f, $"it charged {lasted:0.0} s"); Check(F.Blows == blows && F.Strikes[1] == pulses && F.Woke == woke, "while it charged it woke nobody and did not pulse"); int inRing = F.Scattered - scat; for (float t = Time.time + 0.12f; Time.time < t;) { Film(); yield return null; }
            yield return Pic("8_strike_his_view"); yield return Look("8_strike", By(12f, 6f, 10f), Q.Hammer + Vector3.up * 0.5f); yield return Until(() => { Film(); return Time.time > hitAt + 0.6f; }, 1f); { var went = R.Me - p; float ang = Vector3.Angle(Flat3(went), Flat3(p - Q.Hammer)); Check(Mathf.Abs(Flat2(went) - N.chargeThrowM) < 0.5f && ang < 10f && R.Knock && R.Knock.Down, $"it throws him {Flat2(went):0.0} m, {ang:0} degrees off the line from the hammer, and he lies"); } yield return Look("8_strike_after", By(12f, 6f, 10f), Q.Hammer + Vector3.up * 0.5f);  yield return Until(() => { Film(); return !R.Knock || !R.Knock.Down; }, 4f); Debug.Log($"ROOMGATE measured up again {Time.time - hitAt:0.0} s after it; {inRing} rollers thrown about"); Check(inRing > 0, $"{inRing} rollers were in the ring and flew"); Check(F.Shake.Most > 0.3f, $"the camera shook: {F.Shake.Most:0.00} of 1"); for (float t = Time.time + 2f; Time.time < t;) { Film(); yield return null; } film.End(); film = null;
            // he walks out of it
            yield return Until(() => { Beside(4f); KeepOn(); return Q.State == ShepherdState.Charges; }, 12f); yield return Until(() => Left(StrikeKind.Charged) < 2f, 6f); { int h = F.StrikeHits, s = F.Strikes[2]; var q = Q.Hammer + Out3 * 6.3f; Stand(q, 0f); yield return Keep(() => F.Strikes[2] > s, 4f); yield return Secs(0.3f); Check(F.Strikes[2] == s + 1 && F.StrikeHits == h, $"he stands 6.3 m from the hammer: it comes ({F.Strikes[2] - s}) and misses him"); }
            // its arm drive shot off while it charges
            yield return Until(() => { Beside(4f); KeepOn(); return Q.State == ShepherdState.Charges; }, 15f); yield return Secs(1f); { Q.HitShepherd(0, R.Me, "shepherd_shoulder", 99999f); Q.HitShepherd(0, R.Me, "shepherd_arm_drive", 281f); int s = F.Strikes.Sum(), b0 = F.Blows; yield return Keep(() => false, 1.2f); yield return Look("8_arm_broken", By(9f, 4f, 9f), Q.Hammer + Vector3.up); yield return Keep(() => false, 8f); Check(F.Strikes.Sum() == s && F.Blows == b0 && !F.Ring.On, $"its arm drive broke in the charge: no strike and no blow in 9 s, it {Q.State}"); }
        }

        /// <summary>His roll with his own keys against each of the three, and its lamp</summary>
        static Key DodgeKey => GE.Survival.Move.MoveAct.LeapOn ? Key.Space : Key.LeftCtrl; // fight.leap: Space leaps, Left Ctrl only crouches
        static IEnumerator Nine()
        {
            float near = N.chargeNearM; var dn = Dodge.Numbers.Now; R.GateSafe = true; bool sign = false;
            foreach (StrikeKind k in new[] { StrikeKind.Pulse, StrikeKind.Charged, StrikeKind.Call })
            {
                int good = 0, early = 0, late = 0; string row = "", odd = ""; N.chargeNearM = k == StrikeKind.Charged ? near : 0f; yield return Fresh(-R.Forward * 15f, $"he rolls through the {k}"); if (k != StrikeKind.Call) { yield return Planted(); yield return Until(() => Q.Rollers.Any(r => !r.Under), 15f); } Time.captureFramerate = 60;
                foreach (var key in k == StrikeKind.Call ? new[] { Key.S } : new[] { Key.S, Key.D, Key.A }) foreach (float before in new[] { 0.5f, 0.28f, 0.22f, 0.1f }) // the gate's own keys come about 0.1 s late
                {
                    if (k == StrikeKind.Call) { Time.captureFramerate = 30; yield return Fresh(-R.Forward * 15f, "again"); Time.captureFramerate = 60; yield return Keep(() => Left(k) < 0.9f, 40f); } else yield return Until(() => { KeepOn(k == StrikeKind.Pulse); if (Left(k) > 1f) Beside(2f); return Left(k) < 0.9f && Left(k) > 0.6f && !(R.Knock && R.Knock.Down); }, 20f);
                    Beside(2f); int hits = F.StrikeHits, dodged = F.StrikesDodged, dives = R.Rig.Act.Dives, s0 = F.Strikes[(int)k]; yield return Keep(() => Left(k) <= before, 2f, k == StrikeKind.Pulse); GateInput.Hold(key, true); yield return null; GateInput.Hold(DodgeKey, true); float age = 9f; yield return Until(() => { KeepOn(k == StrikeKind.Pulse); return F.Strikes[(int)k] > s0; }, 1.5f); age = Dodge.Since(0, Time.time); bool hit = F.StrikeHits > hits, saved = F.StrikesDodged > dodged; if (saved && !sign) { sign = true; yield return Pic("9_dodged_his_view"); } yield return Secs(0.1f); GateInput.Hold(DodgeKey, false); GateInput.Hold(key, false); if (age > 2f) age = -1f; if (GE.Survival.Move.MoveAct.LeapOn) { yield return Secs(0.3f); GateInput.Hold(Key.W, true); yield return Until(() => !R.Rig.Act.Leaping, 2f); GateInput.Hold(Key.W, false); } /* he lies after a leap: up again */
                    row += $"{key} {(saved ? "DODGED" : hit ? "hit" : "?")} {age:0.00}; "; const float Slack = 0.034f; if (saved) { good++; if (age < dn.safeFromS - 0.001f || age > dn.safeFromS + dn.safeS + Slack) odd += $" dodged at {age:0.00}"; } else if (hit) { if (age > dn.safeFromS + dn.safeS) early++; else late++; if (age > dn.safeFromS + Slack && age < dn.safeFromS + dn.safeS - 0.001f) odd += $" hit at {age:0.00}"; } else odd += " neither hit nor dodged"; yield return Secs(0.6f); yield return Until(() => !(R.Knock && R.Knock.Down), 3f);
                }
                Time.captureFramerate = 30; Debug.Log($"ROOMGATE measured his roll and the {k} (s since the press): {row}"); Check(good > 0 && early > 0 && late > 0 && odd == "", $"{k}: {good} rolls on the moment go through it, {early} too early and {late} too late are hit{odd}");
            }
            N.chargeNearM = near; var feel = F.Feel; var nowhere = new Vector3(90000f, 0f, 90000f); Check(feel.Solid(nowhere, Vector3.right, 3.5f) == 0f && feel.Solid(R.Me, R.Forward, 3.5f) == 3.5f, "where no ground is he is not thrown");
            // the lamp: shot out with the real rifle, then the night
            yield return Fresh(-R.Forward * 16f, "its lamp"); yield return Planted(); Sees("shepherd_lamp", 9f); KeepOn(); yield return Look("9_lamp_lit", F.Crane.PlaceOf("shepherd_lamp") + Out3 * 3.5f + Vector3.up * 0.3f, F.Crane.PlaceOf("shepherd_lamp")); int rounds = R.Gun.RifleMags; float body = Q.Life.Health; yield return Shoot(() => F.Crane.PlaceOf("shepherd_lamp"), () => { KeepOn(); return Q.Life.Lost("shepherd_lamp"); }, 20f); Check(Q.Life.Lost("shepherd_lamp"), $"its lamp is shot out; the body went {body:0} -> {Q.Life.Health:0}"); yield return Secs(0.5f); yield return Look("9_lamp_out", F.Crane.PlaceOf("shepherd_lamp") + Out3 * 3.5f + Vector3.up * 0.3f, F.Crane.PlaceOf("shepherd_lamp"));
            R.Night = true; yield return Secs(2f); foreach (bool lost in new[] { false, true })
            {
                yield return Fresh(-R.Forward * 30f, lost ? "night, its lamp out" : "night, its lamp lit"); KeepOn(); if (lost) Q.HitShepherd(0, Q.At + Vector3.up, "shepherd_lamp", 99999f); yield return Secs(0.5f); yield return Look($"9_night_{(lost ? "out" : "lit")}", By(5f, 2.5f, 9f), By(0f, 2.5f, 0f)); float dist = 14f; yield return Until(() => { KeepOn(); var w = Q.BodyFace; Stand(Q.At + Flat3(w) * dist, Quaternion.LookRotation(-w).eulerAngles.y); return Q.Fights; }, 5f); bool sees = Q.Fights; if (!sees) { dist = 8f; yield return Until(() => { KeepOn(); var w = Q.BodyFace; Stand(Q.At + Flat3(w) * dist, Quaternion.LookRotation(-w).eulerAngles.y); return Q.Fights; }, 5f); }
                Check(sees == !lost && Q.Fights, $"at night, its lamp {(lost ? "out" : "lit")}: at 14 m it {(sees ? "sees" : "does not see")} him{(lost ? $", at 8 m it {(Q.Fights ? "sees" : "does not see")} him" : "")}");
            }
            // its lamp out, he 40 m off in the dark, its rollers round him: with the row at 1 they hold him for it, at 0 it loses him
            float eyes0 = N.sightByRollers; foreach (float by in new[] { 1f, 0f })
            {
                N.sightByRollers = by; yield return Fresh(-R.Forward * 12f, $"night, its lamp out, rollers' eyes {by:0}"); Front(9f); yield return Until(() => Q.Fights, 10f); Q.HitShepherd(0, Q.At + Vector3.up, "shepherd_lamp", 99999f); bool was = Q.Fights; Stand(Q.At - R.Forward * 40f, R.StartYaw); var him = R.Me; float t0 = Time.time;
                yield return Until(() => { for (int i = 0; i < Q.Rollers.Count && i < 3; i++) if (Flat2(Q.Rollers[i].At - him) > 12f) { Q.Rollers[i].At = him + Quaternion.Euler(0f, 120f * i, 0f) * Vector3.forward * 8f; Q.Rollers[i].Face = -(Quaternion.Euler(0f, 120f * i, 0f) * Vector3.forward); } return !Q.Fights; }, N.loseS + 2f);
                Check(was && Q.Fights == by > 0.5f, by > 0.5f ? $"by its rollers' eyes it still has him after {Time.time - t0:0.0} s" : $"by its own eye it loses him after {Time.time - t0:0.0} s");
                Check(Q.Rollers.Exists(r => r.Prey == 0), "its rollers go for him all the same");
            }
            N.sightByRollers = eyes0; yield return Fresh(-R.Forward * 30f, "night, the charge");
            yield return Planted(); Beside(4f); yield return Until(() => { Beside(4f); return Q.State == ShepherdState.Charges && Q.WeightShare > 0.7f; }, 14f); yield return Pic("9_night_charge_his_view"); R.Night = false; yield return Secs(1f);
        }
    }
}
