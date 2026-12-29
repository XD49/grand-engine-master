using UnityEngine;

namespace GE.Survival.Fire
{
    // ONE-WEIGHT-1 (home 12-29, the director's one weight): every density lives in one place, StreamingAssets/Tables/materials.csv
    // (its spec is Items/ItemsTables.cs). This reads it for the fire, the haul rules and the items. The number in each call is only
    // what the game used before the table had the row; it is the same number, so moving the densities changed nothing. A missing row
    // or an unset cell says so once in the log and keeps that number.
    public static class Materials
    {
        static readonly System.Collections.Generic.HashSet<string> told = new System.Collections.Generic.HashSet<string>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => told.Clear();

        /// <summary>kg in a cubic metre of the material, from Tables/materials.csv</summary>
        public static float KgM3(string material, float before)
        {
            GE.Survival.Core.TableRow r = null;
            try { r = GE.Survival.Core.TableReader.Get("materials")[material]; }
            catch (System.Collections.Generic.KeyNotFoundException) { }
            if (r != null && r.Has("density")) return r.Number("density");
            if (told.Add(material)) Debug.LogWarning($"MATERIALS: no density for {material} in Tables/materials.csv; {before} kg/m3 as before");
            return before;
        }
    }
}
