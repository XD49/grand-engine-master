using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // HEAVY-1 (ring1_heavy_on, ships 0): the slow heavy enemy of ring 1. Grey box only: the walker's primitive body at
    // ring1_heavy_size (2.2), dark, no plates.
    //   It ignores the player completely (a shot never turns it). From where the raid comes out of the fog it walks ONE straight
    //   line to the home heat source: the strongest heat number the shared heat field gives off within ring1_heavy_home_m of the
    //   start point (read off Heat.Points, never off a building's kind). Any building of another side on that line is broken with
    //   one blow each (ring1_heavy_blow hp a blow, ring1_heavy_hit_s between blows); then it breaks the fire and goes back.
    //   It comes with every ring1_heavy_every-th raid (3), with the normal raiders, after the same horn (Ring1Visits.Come).
    //   Slow and tough: ring1_heavy_speed 2 m/s, health = ring1_heavy_hp_mult x a raider's. The feel layer watches every ring 1
    //   raider's health, so its ting and clang come for free.
    public static class Ring1Heavy
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_heavy_on", 0) == 1;
        public static float Speed => Mathf.Max(0.1f, Knobs.Get("ring1_heavy_speed", 2f));
        public static float Hp => Mathf.Max(1f, Knobs.Get("ring1_heavy_hp_mult", 15f)) * Ring1Enemy.Hp;
        public static float HitS => Mathf.Max(0.05f, Knobs.Get("ring1_heavy_hit_s", 1.5f));
        public static float Blow => Knobs.Get("ring1_heavy_blow", 8f);
        public static float Size => Mathf.Max(0.5f, Knobs.Get("ring1_heavy_size", 2.2f));
        public static float ReachM => Knobs.Get("ring1_heavy_reach_m", 2.6f);
        public static int Every => Mathf.Max(1, Knobs.GetI("ring1_heavy_every", 3));
        public static bool Due(int visit) => On && visit > 0 && visit % Every == 0; // visit = the raid's number, counted from 1
        public static int HomeVisits { get => Ring1Visits.HomeVisits; set => Ring1Visits.HomeVisits = value; } // raids on the home site so far (one count with TUR-1's Ring1Visits.HomeVisits; a far site's raid is not counted)
        public static bool Home(Vector3 at) { var v = at - (ColdRule.On ? ColdRule.HomePos : Ring1.Base); // PLAY3-4
            v.y = 0f; float m = Knobs.Get("ring1_heavy_home_m", 25f); return v.sqrMagnitude <= m * m; }
        // THU-PACK: a rock on its line (scenery, not a building: found by its collider) stops it like a building does
        public static GameObject RockAhead(Vector3 pos, Vector3 dir)
        {
            if (Knobs.GetI("ring1_heavy_rocks", 1) != 1) return null;
            foreach (var c in Physics.OverlapSphere(pos + dir * ReachM + Vector3.up * 0.6f, 0.5f * Size))
                if (c && c.name == "Rock") return c.gameObject;
            return null;
        }
        internal static bool Making; // Gleaner.Make reads it: the raider being made is a heavy

        public static Raider Spawn(Vector3 at)
        {
            Making = true; Raider r;
            try { r = Gleaner.Make(at, 0, false, false, ring1: true).r; } finally { Making = false; }
            r.raider = true; Telemetry.Log("ring1_heavy_spawn", "x", at.x, "z", at.z, "hp", r.hp);
            return r;
        }

        // the home heat source, read off the field: the strongest heat number within ring1_heavy_home_m of the start point
        // (a tie: the nearer one). false = no heat there (the fire is out or gone).
        public static bool Goal(out Vector3 goal)
        {
            var home = ColdRule.HomePos; goal = home; bool any = false; float bh = 0f, bd = 0f, m = Knobs.Get("ring1_heavy_home_m", 25f);
            foreach (var p in Heat.Points)
            {
                if (p.heat <= 0f) continue;
                var v = p.pos - (ColdRule.On ? home : Ring1.Base); v.y = 0f; float d = v.sqrMagnitude; if (d > m * m) continue; // PLAY3-4: around the base
                if (!any || p.heat > bh + 1e-4f || (Mathf.Abs(p.heat - bh) <= 1e-4f && d < bd)) { any = true; bh = p.heat; bd = d; goal = p.pos; }
            }
            goal.y = 0f; return any;
        }

        // the first standing building of another side on the line ahead, within reach (sampled every half metre)
        public static Building Ahead(Vector3 pos, Vector3 dir, float reach)
        {
            for (float k = 0f; k <= reach + 1e-3f; k += 0.5f)
            {
                var b = Grid.At(Grid.ToTile(pos + dir * k)); if (b == null) continue;
                IFighter f = b; if (!f.Down && Sides.Foes(Side.Raiders, f.Side)) return b;
            }
            return null;
        }

        // the maths (one player, the starting gun, every shot a hit at full strength, i.e. inside fight_falloff_from_m):
        // seconds of sustained fire to kill it, reloads from empty included; and how far from the fire it dies when the fire
        // on it starts with startM still to walk (blows on buildings in its way only help the player)
        public static float KillS(float hp)
        {
            int shots = Mathf.CeilToInt(hp / Mathf.Max(0.01f, Fight.GunDamage) - 1e-4f), mags = Mathf.CeilToInt(shots / (float)Fight.Mag - 1e-4f);
            return shots / Fight.FireRate + Mathf.Max(0, mags - 1) * Fight.ReloadEmptyS;
        }
        public static float DiesAtM(float startM) => startM - KillS(Hp) * Speed; // under 0: it reaches the fire first
    }

    public sealed partial class Raider
    {
        public bool heavy;
        bool hvSet, hvAtRock; Vector3 hvGoal; GameObject hvRock; public Vector3 HeavyGoal => hvGoal;

        void HeavyTick(float dt)
        {
            actT -= dt;
            if (r1Leaving) { if (Flat(home - pos).magnitude < 1.5f) Remove(); else Step(Flat(home - pos).normalized, dt); return; }
            if (!hvSet) { hvSet = true; Ring1Heavy.Goal(out hvGoal); Telemetry.Log("ring1_heavy_goal", "x", hvGoal.x, "z", hvGoal.z); } // one line, set once
            var to = Flat(hvGoal - pos); float d = to.magnitude;
            var dir = d > 1e-3f ? to / d : Flat(rot * Vector3.forward).normalized;
            var b = Ring1Heavy.Ahead(pos, dir, Mathf.Min(Ring1Heavy.ReachM, d + 0.6f));
            if (b != null) // something of theirs stands in the way (or it is the fire): stop, one blow every ring1_heavy_hit_s
            {
                rot = Quaternion.LookRotation(dir);
                if (r1Biting != (IFighter)b) { r1Biting = b; actT = Ring1Heavy.HitS; }
                if (actT > 0f) return;
                actT = Ring1Heavy.HitS; lastBite = age; Lunge(0.8f); Sfx.Bite();
                Sides.Hit(b, Ring1Heavy.Blow, dir, this); Telemetry.Log("ring1_heavy_blow");
                return;
            }
            r1Biting = null;
            if (!hvRock) hvRock = Ring1Heavy.RockAhead(pos, dir); // (the view's own check: a rock is scenery, the sim does not know it)
            if (hvRock)
            {
                if (!hvAtRock) { hvAtRock = true; actT = Ring1Heavy.HitS; }
                if (actT > 0f) return;
                hvAtRock = false; Lunge(0.8f); Sfx.Bite(); Telemetry.Log("ring1_heavy_rock");
                if (Application.isPlaying) Object.Destroy(hvRock); else Object.DestroyImmediate(hvRock);
                hvRock = null; return;
            }
            if (d <= 0.4f) { r1Leaving = true; Telemetry.Log("ring1_heavy_leaves"); return; } // the fire is broken (or was never there): back into the fog
            float step = Mathf.Min(d, Ring1Heavy.Speed * DragMult * dt);
            pos += dir * step; rot = Quaternion.LookRotation(dir);
        }
    }

    public partial class Gleaner
    {
        // grey box: the walker's primitive body, ring1_heavy_size times as big, dark, a red eye
        void BuildHeavy(Color dark)
        {
            float k = Ring1Heavy.Size;
            var col = gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(1.1f, 1.4f, 2f) * k; col.center = new Vector3(0, 0.8f, 0.1f) * k;
            var hull = new GameObject("Heavy").transform; hull.SetParent(body, false); hull.localScale = Vector3.one * k;
            var iron = new Color(0.42f, 0.44f, 0.47f); dark = new Color(0.31f, 0.32f, 0.35f); // forged steel, mid-grey: not near-black
            Prim.Shape(PrimitiveType.Cube, "Body", hull, new Vector3(1.05f, 0.7f, 1.7f), new Vector3(0, 1f, 0), iron);
            Prim.Shape(PrimitiveType.Cube, "Hump", hull, new Vector3(0.8f, 0.35f, 0.9f), new Vector3(0, 1.45f, -0.25f), dark);
            Prim.Shape(PrimitiveType.Cube, "Ram", hull, new Vector3(0.9f, 0.6f, 0.35f), new Vector3(0, 0.85f, 1f), dark);
            legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var pv = new GameObject("LegPivot").transform; pv.SetParent(hull, false);
                pv.localPosition = new Vector3(i % 2 == 0 ? -0.5f : 0.5f, 0.8f, i < 2 ? 0.6f : -0.6f);
                Prim.Shape(PrimitiveType.Cube, "Leg", pv, new Vector3(0.26f, 0.8f, 0.26f), new Vector3(0, -0.4f, 0), dark);
                legs[i] = pv;
            }
            var e = Prim.Shape(PrimitiveType.Cube, "Eye", hull, new Vector3(0.5f, 0.1f, 0.06f), new Vector3(0, 1.12f, 1.19f), Color.white);
            e.GetComponent<Renderer>().sharedMaterial = bruteEye;
        }
    }
}
