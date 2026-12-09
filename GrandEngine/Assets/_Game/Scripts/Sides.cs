using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R6a, build rule 2 (director, Wed 9 Dec): every thing that can fight or be hit has a side. Choosing a target
    // and dealing damage go through ONE routine each (Sides.Pick, Sides.Hit) for all: the player, the enemy, buildings (later the
    // turret). Nothing asks "is this a raider / a player / a burner": only its side, where it is, whether it moves (a fighter) or
    // stands (a building), and the heat the shared field gives off at it (build rule 1).
    public enum Side : byte { None = 0, Ours = 1, Raiders = 2 }

    public interface IFighter
    {
        Side Side { get; }
        Vector3 At { get; }
        bool Down { get; }     // dead, wrecked or gone: not a target
        bool Mobile { get; }   // a fighter (walks, fights back) or a building (stands)
        void TakeHit(float dmg, Vector3 dir, IFighter by);
    }

    public static class Sides
    {
        public static bool Foes(Side a, Side b) => a != Side.None && b != Side.None && a != b;
        public static Side OfPlayer(int player) => Side.Ours; // ring 1: every player is ours (co-op later: still ours)

        // everything that moves and fights: the players and the raiders (turrets later stand, so they come in as buildings)
        static readonly List<IFighter> fighters = new List<IFighter>();
        public static List<IFighter> Fighters()
        {
            fighters.Clear();
            if (Engineer.I) fighters.Add(Engineer.I);
            foreach (var r in Raider.All) if (!r.dead) fighters.Add(r);
            return fighters;
        }

        // the heat the shared field gives off at a place (build rule 1: from the field, never from the kind)
        public static float HeatAt(Vector3 p, float within = 1.5f)
        {
            float h = 0f;
            foreach (var q in Heat.Points) { var d = q.pos - p; d.y = 0; if (d.sqrMagnitude <= within * within) h = Mathf.Max(h, q.heat); }
            return h;
        }

        static float Dist2(Vector3 a, Vector3 b) { var d = a - b; d.y = 0; return d.sqrMagnitude; }

        // ONE target pick. 1) whoever hit us (grudge) while it is up and within loseM; 2) the nearest fighter of another side within
        // aggroM; 3) the nearest building of another side (tie: the one with more heat). null = nothing to fight.
        // FUN-1c: the nearest (or smartest) building of another side, skipping the ones in skip (taken by another raider)
        public static IFighter PickBuilding(IFighter self, bool smart, ICollection<IFighter> skip)
        {
            if (smart) return Smart(self, skip);
            var at = self.At; var me = self.Side; IFighter best = null; float bd = float.MaxValue;
            foreach (var b in Grid.all) { IFighter f = b; if (f.Down || !Foes(me, f.Side) || (skip != null && skip.Contains(f))) continue; float d = Dist2(f.At, at); if (d < bd) { bd = d; best = f; } }
            return best;
        }

        public static IFighter Pick(IFighter self, float aggroM, float loseM, IFighter grudge, bool buildings = true, bool smart = false)
        {
            var at = self.At; var me = self.Side;
            if (grudge != null && !grudge.Down && Foes(me, grudge.Side) && Dist2(grudge.At, at) <= loseM * loseM) return grudge;
            IFighter best = null; float bd = aggroM * aggroM;
            foreach (var f in Fighters()) { if (f == self || f.Down || !Foes(me, f.Side)) continue; float d = Dist2(f.At, at); if (d <= bd) { bd = d; best = f; } }
            if (best != null || !buildings) return best;
            if (smart) return Smart(self);
            bd = float.MaxValue; float bh = -1f; const float tie = 0.25f; // within 0.5 m counts as the same distance
            foreach (var b in Grid.all)
            {
                IFighter f = b; if (f.Down || !Foes(me, f.Side)) continue;
                float d = Dist2(f.At, at); if (d > bd + tie) continue;
                float h = HeatAt(f.At);
                if (d < bd - tie || h > bh) { bd = Mathf.Min(bd, d); bh = h; best = f; }
            }
            return best;
        }

        // RAID-4: targets that hurt. Every building of another side gets a weight by what it does for its owner: it gives off heat
        // (read off the shared field: the burner or stove that keeps a warm field alive), it is the middle tile of a belt run (one
        // bite cuts the run in two), or neither. The pick is the smallest distance / weight, so a heat source 6 times as far as a
        // plain wall still wins; a tie goes to more heat. Weights are knobs; all 1 = the plain nearest building.
        public static IFighter Smart(IFighter self, ICollection<IFighter> skip = null)
        {
            var at = self.At; var me = self.Side; IFighter best = null; float bs = float.MaxValue, bh = -1f;
            float wh = Knobs.Get("ring1_enemy_w_heat", 6f), wb = Knobs.Get("ring1_enemy_w_belt", 2.5f), wo = Knobs.Get("ring1_enemy_w_other", 1f);
            Belts.Ensure();
            foreach (var b in Grid.all)
            {
                IFighter f = b; if (f.Down || !Foes(me, f.Side) || (skip != null && skip.Contains(f))) continue;
                float h = HeatAt(f.At), w = h > 0f ? wh : MidOfRun(b) ? wb : wo;
                float s = (Mathf.Sqrt(Dist2(f.At, at)) + 1f) / Mathf.Max(0.01f, w);
                if (s < bs - 1e-3f || (s < bs + 1e-3f && h > bh)) { bs = s; bh = h; best = f; }
            }
            return best;
        }
        public static bool MidOfRun(Building b) => b is BeltTile t && t.line != null && t.line.tiles.Count >= 3 && t.index == t.line.tiles.Count / 2;

        // ONE damage routine: every hit by anyone on anything goes through here
        public static int Hits; // tests/telemetry
        public static void Hit(IFighter target, float dmg, Vector3 dir, IFighter by)
        {
            if (target == null || target.Down || dmg <= 0f) return;
            if (by != null && !Foes(by.Side, target.Side)) return; // no friendly fire
            Hits++;
            // RAID-FIX-1 (director 12-09: "they gang me, all my base wiped out"): a raider (any kind) takes ring1_enemy_wreck_time_k
            // times longer to wreck a building; its hits on the player and the rest are unchanged. 1 = as before.
            if (by is Raider && target is Building) dmg /= Mathf.Max(0.01f, Knobs.Get("ring1_enemy_wreck_time_k", 2.5f));
            target.TakeHit(dmg, dir, by);
        }

        // a building's toughness in ring 1 = seconds for one enemy to destroy it (the enemy takes 1 hp a second off it)
        public static float BreakHp(Building b) => b.kind == BKind.Belt ? Knobs.Get("ring1_break_belt_s", 2f) : Knobs.Get("ring1_break_s", 8f);

        // F1: a destroyed building explodes (a flash, a light, a boom); Ruin.Break adds the rubble
        public static void Explode(Vector3 at)
        {
            Sfx.Boom();
            if (!Application.isPlaying) return;
            var f = Prim.Shape(PrimitiveType.Sphere, "Blast", null, Vector3.one * Knobs.Get("ring1_blast_m", 2.5f), at + Vector3.up * 0.8f, new Color(1f, 0.55f, 0.15f), false);
            var r = f.GetComponent<Renderer>(); if (r) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(4f, 1.6f, 0.3f)); }
            var l = f.AddComponent<Light>(); l.type = LightType.Point; l.color = new Color(1f, 0.6f, 0.25f); l.range = 12f; l.intensity = 6f;
            Object.Destroy(f, 0.25f);
        }
    }
}
