using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Items
{
    // HARM-1 (home 30 Dec, first piece): one rule for harm. The damage a target takes = the hit's own number x its material's share for
    // that kind of hit, from Tables/materials.csv (columns bullet, blast, cut, crush, heat; spec Items/ItemsTables.cs). The hit names its
    // kind (IHit.Hit with a kind); the sum sits on the target, which knows its material. A hit without a kind (the old call, the axe today)
    // takes share 1. Switch harm.materials, OFF: nothing is read and every hit is as before. ON with the shares at 1 (all rows today):
    // also as before, to the bit, as x * 1 is x. Nothing here counts crash sites or cores: each target reads its own material.
    public static class Harm
    {
        public const string Bullet = "bullet", Blast = "blast";

        /// <summary>harm.materials (read at Play start). Off: Take gives the hit back untouched</summary>
        public static bool On;

        static readonly HashSet<string> told = new HashSet<string>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => told.Clear();

        /// <summary>The share of a kind of hit a material takes, from its row; 1 (as before) when there is no kind, no row or no cell</summary>
        public static float Share(string material, string kind)
        {
            if (string.IsNullOrEmpty(material) || string.IsNullOrEmpty(kind)) return 1f;
            GE.Survival.Core.TableRow r = null;
            try { r = GE.Survival.Core.TableReader.Get("materials")[material]; }
            catch (KeyNotFoundException) { }
            if (r != null && r.Has(kind)) return r.Number(kind);
            if (told.Add(material + ":" + kind)) Debug.LogWarning($"HARM: no {kind} share for {material} in Tables/materials.csv; it takes the whole hit, as before");
            return 1f;
        }

        /// <summary>The damage a target of this material takes from a hit of this kind (off, or no kind: the hit as it came)</summary>
        public static float Take(float dmg, string material, string kind) => !On || string.IsNullOrEmpty(kind) ? dmg : dmg * Share(material, kind);
    }
}
