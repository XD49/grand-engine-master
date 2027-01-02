using System.Collections;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // Art 2's play model (v13 and later), each clip once: standing, walking, the plant, the haul, the charge in both looks, its bare head, the pull-out. Every blow is shown in the frame Art made for it
    static partial class RoomGate
    {
        static IEnumerator Fourteen()
        {
            yield return Fresh(-R.Forward * 30f, "Art 2's model"); KeepOn(); yield return Secs(1f);
            yield return Look("e_walk_front", By(2.5f, 2f, 8.5f), By(0f, 2.3f, 0f)); yield return Look("e_walk_right", By(9.5f, 2.2f, -0.5f), By(0f, 2.3f, -0.5f)); yield return Look("e_walk_left", By(-9f, 2.2f, 1f), By(0f, 2.3f, 0f)); yield return Look("e_walk_back", By(-3f, 2.6f, -9f), By(0f, 2.3f, 0f)); yield return Secs(3f); yield return Look("e_walk_later", By(7f, 1.6f, 6f), By(0f, 2.3f, 0f));
            foreach (float x in new[] { 1f, 2.5f, 5f }) { N.armourBright = x; yield return Secs(0.2f); yield return Look($"e_armour_x{x:0.0}", By(-6.5f, 2f, 6.5f), By(0f, 2.3f, 0f)); } N.armourBright = 1f;
            Front(14f); yield return Until(() => Q.State == ShepherdState.Plants && Q.PlantT > N.WindS, 40f); yield return Look("e_plant_up", By(7.5f, 2f, 6.5f), By(1f, 3.2f, 0f)); yield return Until(() => Q.State == ShepherdState.Stands, 9f); yield return Look("e_plant_hit", By(7.5f, 2f, 6.5f), By(1f, 2.8f, 0f));
            float off = Vector3.Distance(Flat3At(F.Crane.StaffFoot), Flat3At(Q.Hammer)); Check(off < 0.15f, $"its staff stands {off:0.00} m from the middle of its ring"); int b = F.Blows; float low = 99f, high = 0f; yield return Until(() => { KeepOn(); float y = F.Crane.WeightAt.y - F.Crane.StaffFoot.y; high = Mathf.Max(high, y); return F.Blows > b + 1; }, 20f); low = F.Crane.WeightAt.y - F.Crane.StaffFoot.y;
            Check(low < 1.3f && high > 2.5f, $"as a drop lands its weight is {low:0.00} m over the ground; hauled up it was {high:0.00} m"); yield return Look("e_drop_hit", By(7.5f, 2f, 6.5f), By(1f, 2.8f, 0f)); yield return Until(() => Q.DropIn < 0.7f && Q.DropIn > 0f, 9f); yield return Look("e_drop_top", By(7.5f, 2f, 6.5f), By(1f, 2.8f, 0f)); yield return Look("e_his_view_planted", By(1f, 1.7f, 13f), By(0f, 2.4f, 0f));
            for (int k = 0; k < 2; k++) { N.chargeLook = k; yield return Until(() => { Beside(4f); KeepOn(); return Q.State == ShepherdState.Charges && Q.WeightShare > 0.72f; }, 25f); yield return Look(k == 0 ? "e_charge_glow" : "e_charge_spin", By(7.5f, 2f, 6.5f), By(1f, 2.8f, 0f)); yield return Until(() => Q.State != ShepherdState.Charges, 6f); if (k == 0) yield return Look("e_charged_drop_hit", By(7.5f, 2f, 6.5f), By(1f, 2.8f, 0f)); low = F.Crane.WeightAt.y - F.Crane.StaffFoot.y; Check(low < 1.3f, $"as the charged strike lands its weight is {low:0.00} m over the ground"); } N.chargeLook = 0f;
            Q.HitShepherd(0, R.Me, "shepherd_hood", 99999f); F.Crane.Broke("shepherd_hood", R.Me); yield return Secs(0.8f); var h = F.Crane.PlaceOf("shepherd_head"); yield return Look("e_head_front", By(-1.4f, 4.1f, 4.6f), h); yield return Look("e_head_side", By(-3.4f, 4.2f, 1.6f), h); var hb = F.Crane.GetComponentsInChildren<CranePart>(true).First(x => x.Id == "shepherd_head"); var hc = hb.GetComponent<Collider>(); Check(hc.enabled, $"its bare head can be hit: {hc.bounds.size.x:0.00} x {hc.bounds.size.y:0.00} x {hc.bounds.size.z:0.00} m about the world's axes, middle {hc.bounds.center.y - Q.At.y:0.00} m over the ground, planted");
            foreach (var p in new[] { "shepherd_front", "shepherd_back", "shepherd_left", "shepherd_right", "shepherd_shoulder", "shepherd_hip", "shepherd_hip_right" }) { Q.HitShepherd(0, R.Me, p, 99999f); F.Crane.Broke(p, R.Me); } yield return Secs(1f); yield return Look("e_bare", By(6f, 2.2f, 6.5f), By(0f, 2.4f, 0f)); yield return Look("e_bare_left", By(-7.5f, 2.2f, 4.5f), By(0f, 2.4f, 0f));
            Away(); yield return Until(() => Q.State == ShepherdState.Pulls && Q.PullShare > 0.55f, 60f); Check(Q.State == ShepherdState.Pulls, "it draws its staff out"); yield return Look("e_pull", By(8f, 2f, 5f), By(1f, 2.8f, 0f)); yield return Until(() => Q.State == ShepherdState.Walks || Q.State == ShepherdState.Looks, 9f); yield return Secs(1f); yield return Look("e_after", By(8f, 2f, -2f), By(0f, 2.3f, -1f));
        }
        static Vector3 Flat3At(Vector3 p) { p.y = 0f; return p; } static void Away() { Stand(Q.At + R.Forward * 75f, 0f); }
    }
}
