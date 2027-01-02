using System;
using System.Collections;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // How hurt it is, for the body and for the core apart: what is seen and heard at each stage, from his own view and from beside
    static partial class RoomGate
    {
        static IEnumerator Ten()
        {
            var n = ShepherdNumbers.Now; EnemyLife L() => Q.Life; float throwWas = n.swingThrowM; n.swingThrowM = 0f; IEnumerator Views(string name) { Q.Rollers.Clear(); var at = F.Crane.Torso.position; for (float t = Time.time + 1.5f; Time.time < t;) { Aim(at); Q.Rollers.Clear(); yield return null; } yield return Pic($"a_{name}_his_view"); yield return Look($"a_{name}", By(5.5f, 2.6f, 8f), By(0f, 2.3f, 0f)); }
            IEnumerator Begin(string say) { yield return Fresh(-R.Forward * 14f, say); R.GateSafe = true; Q.Rollers.Clear(); yield return Until(() => Q.State == ShepherdState.Stands, 40f); yield return Secs(1f); Q.HitShepherd(0, R.Me, "shepherd_front", 99999f); yield return Secs(1f); }
            yield return Begin("its body is worn down"); var v = F.Crane.Vitals; float glow = v.Glow; yield return Views("body_0_whole"); Check(v.Wounds.Stage == 0 && v.Wounds.Puffs == 0, "whole: no wound smokes"); int puffs = 0;
            for (int i = 1; i <= 3; i++) { Q.HitShepherd(0, R.Me, "shepherd_body", L().Health - L().Full * (n.HurtShare(i - 1) - (i == 3 ? 0.1f : 0.03f))); yield return Secs(2f); int p0 = v.Wounds.Puffs; float t0 = Time.time; yield return Secs(2f); int a = Mathf.RoundToInt((v.Wounds.Puffs - p0) / (Time.time - t0)); Check(v.Wounds.Stage == i && a > puffs, $"the body at {L().Health:0} of {L().Full:0}: {v.Wounds.Stage} wounds, {a} puffs a second (before: {puffs})"); puffs = a; yield return Views($"body_{i}"); }
            Check(v.CoreStage == 0 && Mathf.Approximately(v.Glow, glow) && v.Beats == 0, $"the core shows nothing of it: light {v.Glow:0.00}, stage {v.CoreStage}"); Check(v.Wounds.Sparks > 2, $"its wounds spat sparks {v.Wounds.Sparks} times");
            // it limps
            var was = F.Players; F.Players = () => Array.Empty<Seen>(); yield return Until(() => Q.State == ShepherdState.Walks && Q.WalkSpeed > 0f, 60f); yield return Secs(2f); float s0 = F.Walked, t1 = Time.time, roll = 0f; bool pic = false; for (float t = Time.time + 9f; Time.time < t && Q.State == ShepherdState.Walks;) { float r = Mathf.Abs(Mathf.DeltaAngle(0f, F.Crane.Torso.localEulerAngles.z)); roll = Mathf.Max(roll, r); if (!pic && r > 0.85f * n.hurtLimpDeg) { pic = true; yield return Look("a_limps", By(1.5f, 2.2f, 9f), By(0f, 2f, 0f)); } yield return null; }
            Check(roll > 0.6f * n.hurtLimpDeg, $"it walks {(F.Walked - s0) / Mathf.Max(0.1f, Time.time - t1):0.00} m/s (whole {n.walkMs:0.00}) and drops {roll:0} degrees to one side"); F.Players = was;
            yield return Begin("its core is worn down"); v = F.Crane.Vitals; Check(v.Leaks == 0, "a whole core leaks nothing"); yield return Views("core_0_whole"); foreach (var (share, name, want) in new[] { (0.45f, "core_1_half", 1), (0.15f, "core_2_nearly_lost", 2) })
            {
                int b0 = v.Beats; Q.HitShepherd(0, R.Me, "shepherd_core", L().Left("shepherd_core") - L().Most("shepherd_core") * share); yield return Secs(3f); Check(v.CoreStage == want && v.Beats > b0 && v.Leaks > 0 && !L().Dead && v.Wounds.Stage == 0, $"the core at {L().Left("shepherd_core"):0} of {L().Most("shepherd_core"):0}: stage {v.CoreStage}, {v.Beats - b0} beats heard in 3 s, light {v.Glow:0.00}; the body shows {v.Wounds.Stage} wounds"); yield return Views(name); for (int k = 0; k < 3; k++) { yield return Look($"a_{name}_near{k}", F.Crane.CoreAt + (R.Me - Q.At).normalized * 4f + Vector3.up * 0.4f, F.Crane.CoreAt); yield return Secs(0.13f); }
            }
            n.swingThrowM = throwWas;
        }
    }
}
