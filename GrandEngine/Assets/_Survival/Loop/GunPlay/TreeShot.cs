using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop
{
    // TREE-HARM: a bullet and a blast reach a tree (or its stump) through the one health it has (Fire/TreeHarm.cs). LoopGun asks here in two lines, only with
    // tree.harm on; off, nothing here runs. How much it takes is its OWN row, "wood_standing", of Tables/materials.csv (columns bullet, blast), read whether
    // harm.materials is on or not. Never the row "wood": that one is for built things (the Lead 1 Jan). A tree stays no target: the shot stops, chips and sounds as it does today.
    // Only a tree that is a real thing (within Camp/ForestWood's reach of him) has a body to hit; a drawn one far off has none, as today.
    // Co-op: the harm is the world's; the call says which player fired.
    public static class TreeShot
    {
        public const string Row = "wood_standing";
        static WoodAxe axe; static WoodAxe Axe => axe ? axe : axe = Object.FindAnyObjectByType<WoodAxe>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => axe = null;

        /// <summary>A shot stopped at this: if it is a tree, it takes the bullet</summary>
        public static void Bullet(RaycastHit h, Vector3 dir, float dmg, int player)
        {
            if (!TreeHarm.On || !Axe || !h.collider) return; var c = h.collider.transform;
            foreach (var t in axe.Trees) if (t.Go && !t.Falling && c.IsChildOf(t.Go)) { Take(t, dmg * Harm.Share(Row, Harm.Bullet), dir, player); return; } // Take may change the list: out at once
        }
        /// <summary>A blast: every tree whose trunk it reaches takes it whole, as every other target does</summary>
        public static void Blast(Vector3 p, float r, float dmg, int player)
        {
            if (!TreeHarm.On || !Axe) return; float harm = dmg * Harm.Share(Row, Harm.Blast);
            for (int i = axe.Trees.Count - 1; i >= 0; i--)
            {
                if (i >= axe.Trees.Count) continue; var t = axe.Trees[i]; if (!t.Go || t.Falling) continue;
                var foot = t.At; foot.y = Mathf.Clamp(p.y, t.At.y, t.At.y + t.H * SizeLook.Tall); if ((foot - p).magnitude - WoodAxe.TrunkR(t) <= r) Take(t, harm, t.At - p, player);
            }
        }
        static void Take(WoodAxe.Standing t, float harm, Vector3 away, int player)
        {
            if (harm <= 0f || !axe.Harm(t, TreeHarm.Take(t.Gone, harm, WoodAxe.StrokesOf(t)), player) || t.Stump) return;
            away.y = 0f; t.Falling = true; t.FallT = 0f; t.FallDir = away.sqrMagnitude > 1e-3f ? away.normalized : Vector3.forward; // it falls away from the shot
        }
    }
}
