using System.Collections;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // It plants again after so many seconds of walking, and its rollers go round it while its staff is out (the director 2 Jan)
    static partial class RoomGate
    {
        static IEnumerator Twelve()
        {
            yield return Fresh(-R.Forward * 40f, "the walking guard"); Front(17f); yield return Until(() => Q.State == ShepherdState.Stands, 30f); int b = F.Blows; yield return Until(() => F.Blows >= b + 3, 30f);
            StandOpen(42f); var far = R.Me; yield return Until(() => Q.LastHit, 20f); int w0 = F.Woke, awake = Q.Rollers.Count; yield return Secs(3.5f); Aim(Q.At + Vector3.up * 2f); yield return Pic("c_last_hit_his_view"); yield return Until(() => Q.State == ShepherdState.Pulls, 20f); int fresh = Mathf.Min(N.lastWakes, F.Tier.Cap - awake); Check(F.Woke - w0 == fresh && fresh > 0, $"its last hit: {awake} awake before, {F.Woke - w0} woken at once, cap {F.Tier.Cap}"); yield return Look("c_last_hit", By(9f, 5f, 9f), By(0f, 1f, 0f)); yield return Secs(0.1f); int all = Q.Rollers.Count(r => !r.Under); Check(Q.State == ShepherdState.Pulls && Q.Guard.Count >= Mathf.Min(2, all) && Q.Guard.Count == Mathf.Min(all, Mathf.Max(2, Mathf.CeilToInt(all * N.guardWalkShare - 1e-3f))), $"its staff comes out: {Q.Guard.Count} of {all} rollers guard it");
            yield return Until(() => Q.State == ShepherdState.Walks, 6f); float t = Time.time; var from = Q.At; yield return Secs(5f); float off = 0f, back = 0f; int n = 0, before = 0; var ring = Q.Rollers.Where(r => r.Guards).ToList(); foreach (var r in ring) { off = Mathf.Max(off, Flat2(r.At - r.Goal)); if (Vector3.Angle(Flat3(r.At - Q.At), Flat3(far - Q.At)) < 90f) before++; else back++; n++; }
            Check(n > 0 && off < 1f, $"after 5 s of walking {n} guards, the farthest {off:0.0} m from its slot"); Check(before >= back, $"{before} on his side, {back} behind"); Check(Q.Rollers.Any(r => !r.Under && !r.Guards && r.Prey == 0), "the others go on chasing him"); yield return Look("c_guard", By(7f, 3.5f, 9f), By(0f, 1.5f, 1f)); yield return Look("c_guard_front", By(1f, 2.2f, 13f), By(0f, 1.5f, 0f)); yield return Look("c_guard_above", By(0f, 16f, 1f), By(0f, 0f, 1.5f)); Aim(Q.At + Vector3.up * 2f); yield return Pic("c_guard_his_view");
            yield return Until(() => Q.State == ShepherdState.Plants, 20f); float took = Time.time - t, left = Flat2(far - Q.At); Check(Q.State == ShepherdState.Plants && Mathf.Abs(took - N.walkMaxS) < 1f && left > N.keepM, $"after {took:0.0} s and {Flat2(Q.At - from):0.0} m of walking it plants again, {left:0} m from him"); Check(Q.Guard.Count > 0, "its guards stay until the staff stands");
            yield return Until(() => Q.State == ShepherdState.Stands, 9f); yield return null; t = Time.time; int woke = F.Woke; bool full = Q.Rollers.Count >= F.Tier.Cap; Check(Q.Guard.Count == 0 && !Q.Rollers.Any(r => r.Guards), "the staff stands: all chase again"); yield return Until(() => Q.State == ShepherdState.Pulls, 25f); Check(Q.State == ShepherdState.Pulls && Time.time - t >= N.plantHoldS - N.chargeSpreadS - 0.2f && Time.time - t < N.plantHoldS + F.Tier.WakeS + 0.5f && (F.Woke > woke || full), $"it stands {Time.time - t:0.0} s, {F.Woke - woke} woken{(full ? " (already as many as it may have)" : "")}, and comes on");
            // he comes inside the guard radius (its own planting range drawn in, so that it still walks)
            float pr = N.plantRangeM; N.plantRangeM = 2f; yield return Until(() => Q.State == ShepherdState.Walks, 6f); yield return Secs(1.5f); foreach (var r in Q.Rollers.Where(r => !r.Guards && !r.Under)) r.At = Q.At - Q.Face * 60f; Front(6f); int bites = F.Bites; yield return Secs(1f); int go = Q.Rollers.Count(r => r.Guards && r.Prey == 0); yield return Look("c_guard_attacks", By(7f, 3.5f, 9f), By(0f, 1.5f, 3f)); yield return Secs(3f); Check(go > 0 && F.Bites > bites, $"he stands 6 m before it: {go} guards go for him, {F.Bites - bites} bites in 4 s"); N.plantRangeM = pr;
            // switched off: nobody guards
            N.guardWalkOn = 0f; yield return Fresh(-R.Forward * 40f, "no guard"); Front(17f); yield return Until(() => Q.State == ShepherdState.Stands, 30f); StandOpen(42f); yield return Until(() => Q.State == ShepherdState.Walks, 25f); yield return Secs(1f); Check(Q.State == ShepherdState.Walks && Q.Guard.Count == 0, "with its switch off nobody guards"); N.guardWalkOn = 1f;
        }
    }
}
