using UnityEngine;

namespace GrandEngine
{
    // TUNE-1 (the director, 12-09 office play): "turn off auto pickup, sometimes I just walk past something and it just steals my
    // loot". Knob ring1_auto_take: 1 = the old way (walking near is enough), 0 (the new default) = nothing moves until you press E
    // by the thing. The six transfers that used to run on nearness alone (Sack.Step calls them every sim step):
    //   Drop   - a dropped sack / kill scrap lying within ring1_sack_pick_m comes back into the sack (Sack.Step)
    //   Pile   - the base's scrap pile hands out scrap, coal and clips within ring1_pile_take_m (Ring1Make.StepPile)
    //   Hopper - the hopper empties the sack's ore (Hopper.StepSack) and tips a sledge's load parked by it (Sledge.Tip)
    //   Sledge - a sledge within ring1_sledge_reach_m takes ore off the sack, one every ring1_sledge_fill_s (Sledge.Fill)
    //   Stove  - a burner / the home heat source / the campfire feeds itself coal or wood from the sack (Stove.StepSack)
    // One E press starts that transfer; it keeps running (at its old pace) while you stay within ring1_take_leave_m of where you
    // pressed and there is something left to move; walking off or running dry ends it. Player 0 only, like Sack.Step (co-op later).
    public static class Ring1Take
    {
        static readonly KnobF kAuto = new KnobF("ring1_auto_take", 0f), kLeave = new KnobF("ring1_take_leave_m", 2f);
        public static int AutoForTest = -1; // tests: -1 = the knob; FreshStatics puts 1 (the old tests were written for walking near)
        public static bool Auto => AutoForTest >= 0 ? AutoForTest == 1 : kAuto.V > 0.5f;
        public enum What { None, Drop, Pile, Hopper, Sledge, Stove }

        public static What Asked { get; private set; }
        static Vector3 at;

        public static void Reset() => Asked = What.None;
        // the sim may run it: the old way, or the player pressed E for exactly this
        public static bool Go(What w) => Auto || (Asked == w && w != What.None);

        public static void Ask(Engineer en, What w) { if (!en || w == What.None) return; Asked = w; at = en.transform.position; Telemetry.Log("take_ask", "what", w.ToString()); }

        // every sim step, before the transfers: the ask ends when you walk off or there is nothing left to move
        public static void Step(Engineer en)
        {
            if (Asked == What.None) return;
            if (!en || en.Dead || Auto) { Asked = What.None; return; }
            var v = en.transform.position - at; v.y = 0f; float m = Mathf.Max(0.1f, kLeave.V);
            if (v.sqrMagnitude > m * m || !Can(en, Asked)) Asked = What.None;
        }

        // what an E press here would start (None under the old way or with nothing to move), in this order
        public static What Offer(Engineer en)
        {
            if (Auto || !Ring1.On || !en || en.Dead) return What.None;
            if (Can(en, What.Drop)) return What.Drop;
            if (Can(en, What.Pile)) return What.Pile;
            if (Can(en, What.Hopper)) return What.Hopper;
            if (Can(en, What.Sledge)) return What.Sledge;
            if (Can(en, What.Stove)) return What.Stove;
            return What.None;
        }

        public static bool Can(Engineer en, What w)
        {
            if (!en) return false;
            var p = en.transform.position;
            switch (w)
            {
                case What.Drop:
                {
                    float r2 = Sack.PickM * Sack.PickM;
                    foreach (var d in Sack.Drops)
                    {
                        var v = d.pos - p; v.y = 0f; if (v.sqrMagnitude > r2) continue;
                        foreach (var t in d.ore) if (Inv1.On ? Inv1.Room(t, en) > 0 : !Sack.IsSackOre(t) || Sack.Room(en) > 0) return true;
                    }
                    return false;
                }
                case What.Pile:
                {
                    if (Ring1Make.PileScrap + Ring1Make.PileCoal + Ring1Make.PileClips <= 0) return false;
                    var v = Ring1.ScrapPos - p; v.y = 0f; float m = Knobs.Get("ring1_pile_take_m", 2.5f);
                    if (v.sqrMagnitude > m * m) return false;
                    return (Ring1Make.PileScrap > 0 && Pack.Room(OreType.Scrap, en, 0, null) > 0) || (Ring1Make.PileCoal > 0 && Pack.Room(OreType.Coal, en, 0, null) > 0)
                        || (Ring1Make.PileClips > 0 && (!Inv1.On || Inv1.Room(Item.Clip, en) > 0));
                }
                case What.Hopper:
                {
                    var h = Hopper.I; if (!Building.Live(h) || h.wrecked || h.Room == 0) return false;
                    if (Hopper.NearWithOre(en)) return true;
                    var v = h.Centre - p; v.y = 0f; if (v.sqrMagnitude > Hopper.ReachM * Hopper.ReachM) return false;
                    return Sledge.TipReady(h); // a sledge with a load parked by it
                }
                case What.Sledge:
                {
                    foreach (var s in Sledge.All)
                    {
                        var v = s.pos - p; v.y = 0f;
                        if (v.sqrMagnitude <= Sledge.ReachM * Sledge.ReachM && Sledge.OreIn(en) > 0 && Sledge.AnyFits(s, en)) return true;
                    }
                    return false;
                }
                case What.Stove:
                {
                    var b = Stove.NearestStove(p); if (b == null) return false;
                    var f = en.CountOf(b.FuelItem) > 0 ? b.FuelItem : OreType.Wood;
                    return b.Coal < b.Limit && b.Burns(f) && en.CountOf(f) > 0;
                }
            }
            return false;
        }

        // TUNE-1 (b): G drops the held stack (an item in hand, not a building) as a pile ring1_drop_ahead_m in front of you; E picks
        // it up again like any dropped sack. G is the engine tree's key outside ring 1 (and in ring 1 with no item in hand).
        public static bool DropKey => Ring1.On && (Item.IsOre(Quick.HeldItem) || DropFrame == Time.frameCount) && !Hud.WindowOpen;
        public static int DropFrame = -1; // the frame G dropped something (the tree key stays shut that frame)
        public static int DropHeld(Engineer en)
        {
            if (!Ring1.On || !en || en.Dead || !Item.IsOre(Quick.HeldItem)) return 0;
            var t = Item.OreOf(Quick.HeldItem); int have = en.CountOf(t); if (have <= 0) return 0;
            int n = Inv1.On ? Mathf.Min(have, Mathf.Max(1, Inv1.Stack(Inv1.IdOf(t)))) : have; // one stack (a slot) under INV-1, else all of it
            if (Quick.HeldN > 0) n = Mathf.Min(n, Quick.HeldN);
            if (!en.Take(t, n)) return 0;
            var f = en.transform.forward; f.y = 0f; f = f.sqrMagnitude > 1e-4f ? f.normalized : Vector3.forward;
            Sack.Leave(en.transform.position + f * Mathf.Max(0f, Knobs.Get("ring1_drop_ahead_m", 1.8f)), t, n);
            Telemetry.Log("drop_held", "item", t.ToString(), "n", n); DropFrame = Time.frameCount;
            return n;
        }

        // the E line: key cap and two words, the running one says so
        public static string Hint(What w, Engineer en)
        {
            bool run = Asked == w;
            switch (w)
            {
                case What.Drop: return run ? "Picking up" : "E: Pick up";
                case What.Pile: return run ? "Taking" : "E: Take";
                case What.Hopper: return run ? "Emptying" : "E: Empty sack";
                case What.Sledge: return run ? "Loading sledge" : "E: Load sledge";
                case What.Stove:
                {
                    var b = en ? Stove.NearestStove(en.transform.position) : null;
                    string n = b == null ? "" : $" ({b.Coal}/{b.Limit})";
                    return (run ? "Feeding" : "E: Feed") + n;
                }
            }
            return "";
        }
    }
}
