using System.Collections;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // The bare head (the director 2 Jan): with the real rifle, the cowl on and the cowl off
    static partial class RoomGate
    {
        static IEnumerator Thirteen()
        {
            yield return Fresh(-R.Forward * 16f, "the head under its cowl"); Front(12f); yield return Until(() => Q.State == ShepherdState.Stands, 40f); int crits = 0; void Told(ShepherdSign s) { if (s.Kind == ShepherdSignKind.CriticalHit) crits++; } Q.Shows += Told;
            var by = new System.Collections.Generic.Dictionary<string, float>(); void Tally(ShepherdHit h) { by.TryGetValue(h.Part, out float was); by[h.Part] = was + h.Strength; } Q.WasHit += Tally; float Of(string id) => by.TryGetValue(id, out float x) ? x : 0f; float body = Q.Life.Health;
            Front(9f); yield return Shoot(() => F.Crane.PlaceOf("shepherd_head"), () => Of("shepherd_hood") > 100f, 20f); Check(Of("shepherd_hood") > 100f && Of("shepherd_head") == 0f && crits == 0 && Mathf.Approximately(Q.Life.Health, body), $"cowl on, aimed at the head: {Of("shepherd_hood"):0} into the cowl, {Of("shepherd_head"):0} into the head, body {body:0} -> {Q.Life.Health:0}"); yield return Look("d_cowl_on", By(2.2f, 3.2f, 6f), F.Crane.PlaceOf("shepherd_head"));
            Q.HitShepherd(0, R.Me, "shepherd_hood", 99999f); F.Crane.Broke("shepherd_hood", R.Me); yield return Secs(0.6f); yield return Look("d_cowl_off", By(2.2f, 3.2f, 6f), F.Crane.PlaceOf("shepherd_head")); Front(9f); Aim(F.Crane.PlaceOf("shepherd_head")); yield return Pic("d_cowl_off_his_view");
            by.Clear(); body = Q.Life.Health; float core = Q.Life.Left("shepherd_core"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_head"), () => crits > 0, 20f); yield return Pic("d_critical_his_view"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_head"), () => Of("shepherd_head") > 150f, 30f); float into = Of("shepherd_head"), took = body - Q.Life.Health; string rest = ""; foreach (var x in by) rest += $" {x.Key} {x.Value:0}";
            Check(into > 150f && Mathf.Abs(took - into * N.headCritX) < 1f && crits > 5 && Q.Life.Left("shepherd_core") == core, $"cowl off: {into:0} harm into the head took {took:0} from the body, {crits} critical signs; all hits:{rest}"); Q.WasHit -= Tally; Q.Shows -= Told;
        }
    }
}
