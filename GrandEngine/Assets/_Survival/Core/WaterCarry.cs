using UnityEngine;

namespace GE.Survival.Core
{
    // WATER-1 step B: the one rule for every thing in the water that is not the player. A thing has the depth it floats in and its share of
    // the flow. Light things lie on the surface and drift; heavy ones lie on the bed and roll. What is too shallow ahead, a bank or an ice
    // edge stops them, and nothing drifts under the ice.
    public static class WaterCarry
    {
        public enum State { Dry, Afloat, Bed }
        /// <summary>One step. needsM: the depth it floats in (a heavy thing: the depth that still moves it). at.y is set to the surface or the bed; a dry thing is left alone</summary>
        public static State Step(IWaterGround w, BedOf bed, ref Vector3 at, float needsM, float share, bool floats, float dt)
        {
            if (w == null || w.WaterDepth(at.x, at.z) <= needsM || !w.WaterLevel(at.x, at.z, out float level)) return State.Dry;
            var f = w.Flow(at.x, at.z) * share; var q = at + new Vector3(f.x, 0f, f.y) * dt;
            if (f != Vector2.zero && w.WaterDepth(q.x, q.z) > needsM && w.WaterLevel(q.x, q.z, out float l2)) { at = q; level = l2; }
            at.y = floats ? level : bed(at.x, at.z); return floats ? State.Afloat : State.Bed;
        }
        public delegate float BedOf(float x, float z);
        /// <summary>What floats, by its name in the pack: wood, reeds, cloth, clothes. All else (metal, stone, guns, magazines, tins) sinks</summary>
        public static bool Floats(string id)
        {
            if (string.IsNullOrEmpty(id)) return false; id = id.ToLowerInvariant(); if (id == "machine_scrap") return false;
            foreach (var s in Light) if (id.Contains(s)) return true; return false;
        }
        static readonly string[] Light = { "stick", "twig", "kindling", "log", "branch", "bough", "wood", "bark", "reed", "grass", "cloth", "scrap", "coat", "boots", "wrap", "suit" };
    }
}
