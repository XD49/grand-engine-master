using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R10: the receiving hopper, the one way in for ore (walkthrough steps 10, 11, 21, 25; Factorio's train
    // unloading in small). Behind ring1_on. A Chest at the base edge (ring1_hopper_dx_m / dz_m from the base) that takes sack ore
    // only, up to ring1_hopper_cap (200), and pushes one ore every ring1_hopper_out_s onto a belt on its front tile (the player lays
    // the belt on to the smelter).
    //   Pour(load) is the ONE way to empty into it: the sack (here), the sledge (R4) and anything else that tips a load. A belt
    //   that ends in it uses the chest's Take, as every belt does.
    //   The sack: standing within ring1_hopper_reach_m for ring1_hopper_empty_s (1 s) empties it (Sack.Step calls StepSack).
    public class Hopper : Chest
    {
        public static Hopper I; // the base's hopper (Ring1.Build places it)
        public const string PointNameC = "hopper"; // W1: its ruin remembers it by this (Ruin.stove)
        public static int CapN => Mathf.Max(1, Knobs.GetI("ring1_hopper_cap", 200));
        public static float ReachM => Knobs.Get("ring1_hopper_reach_m", 2.5f);
        float outT, sackT;

        public static Vector2Int Tile
        {
            get { var p = Ring1.Base + new Vector3(Knobs.Get("ring1_hopper_dx_m", 0f), 0f, Knobs.Get("ring1_hopper_dz_m", -8f)); return Grid.ToTile(p); }
        }

        public static Hopper Make(Vector2Int tile, int dir)
        {
            var h = new Hopper { kind = BKind.Chest, origin = tile, dir = dir & 3 };
            h.Limit = CapN;
            Grid.Register(h);
            All.Add(h);
            if (BaseArt.Use(BaseArt.Hopper)) Views.Spawn<HopperView>(h, "Hopper", Grid.ToWorld(tile), Grid.Rot(h.dir)); // ART-IN-1
            else
            {
                var v = Views.Spawn<ChestView>(h, "Hopper", Grid.ToWorld(tile));
                if (v) v.transform.localScale = new Vector3(1.6f, 1.8f, 1.6f); // grey box: reads as the base's big bin, not a chest
            }
            I = h;
            return h;
        }

        public override bool AltInfo(out string name, out int n, out int cap) { name = "hopper"; n = items.Count; cap = Limit; return true; }
        // W2 (Lead): ore only - coal stays in the sack (it fuels the home and the burners; a hopper that ate it starved the relight)
        public static bool IsHopperOre(OreType t) => Sack.IsSackOre(t) && t != OreType.Coal;
        public override bool CanTake(OreType t, Vector2Int from) => IsHopperOre(t) && base.CanTake(t, from);
        public int Room => Mathf.Max(0, Limit - items.Count);

        // THE entry point: tips what fits from the end of `load` into the hopper; what is poured leaves `load`. Returns how many.
        public int Pour(List<OreType> load)
        {
            int n = 0;
            for (int i = load.Count - 1; i >= 0 && items.Count < Limit; i--)
            {
                if (!IsHopperOre(load[i])) continue;
                items.Add(load[i]); load.RemoveAt(i); n++;
            }
            if (n == 0) return 0;
            Version++; // INV-1b (Coder 3 find): the view redraws its cubes on a pour
            Touch(); // wakes it (and the belt in front)
            Telemetry.Log("hopper_pour", "n", n, "held", items.Count);
            return n;
        }

        // one ore every ring1_hopper_out_s onto the belt in front; asleep when empty
        public override void Tick(float dt)
        {
            if (wrecked || items.Count == 0) { outT = 0f; Sleep(); return; }
            outT += dt;
            if (outT < Knobs.Get("ring1_hopper_out_s", 0.5f)) return;
            if (PushBelt(items[items.Count - 1], origin, Front)) { outT = 0f; TakeAt(items.Count - 1); }
        }

        // the sack: stand by the hopper for ring1_hopper_empty_s and the whole sack goes in (what fits)
        // PLAY-0b: you carry hopper ore and stand within reach (reachM < 0: ring1_hopper_reach_m) of a live hopper: the hint says "Empty sack" and right mouse does not lift it
        public static bool NearWithOre(Engineer en, float reachM = -1f)
        {
            var h = I; if (!Sack.On || !en || !Live(h) || h.wrecked) return false;
            bool ore = false; foreach (var t in en.carry) if (IsHopperOre(t)) { ore = true; break; }
            var v = h.Centre - en.transform.position; v.y = 0f; float r = reachM < 0f ? ReachM : reachM;
            return ore && v.sqrMagnitude <= r * r;
        }

        public static void StepSack(Engineer en, float dt)
        {
            var h = I;
            if (!Live(h) || h.wrecked) return;
            var v = h.Centre - en.transform.position; v.y = 0f;
            int ore = 0; foreach (var t in en.carry) if (IsHopperOre(t)) ore++;
            if (!Ring1Take.Go(Ring1Take.What.Hopper) || v.sqrMagnitude > ReachM * ReachM || ore == 0 || h.Room == 0) { h.sackT = 0f; return; } // TUNE-1: only after E
            h.sackT += dt;
            if (h.sackT < Knobs.Get("ring1_hopper_empty_s", 1f)) return;
            h.sackT = 0f;
            var load = new List<OreType>();
            for (int i = en.carry.Count - 1; i >= 0; i--) if (IsHopperOre(en.carry[i])) { load.Add(en.carry[i]); en.RemoveAt(i); }
            h.Pour(load);
            foreach (var t in load) en.Add(t); // what did not fit stays in the sack
            Emptied?.Invoke();
        }
        public static System.Action Emptied; // the view: a sound
    }
}
