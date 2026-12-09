using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R14 (relight and repair). Behind ring1_on, every number a ring1_* knob.
    //   Relight: a stove (field burner or home heat source) that ran dry stays out when new coal arrives (Stove.burntOut). Hold E
    //   by it for ring1_relight_s while a ring fills: it lights on its own coal, else on one coal from your sack.
    //   Repair: a ruin (a ring 1 building that died) is rebuilt by holding E by it for ring1_repair_s; it costs ring1_repair_scrap
    //   scrap from your pockets instead of a building item. Right-click clearing a ruin gives ring1_ruin_scrap scrap back.
    //   The bunk keeps its small warm spot (Ring1.SetHeat, ring1_bunk_warm_m): no fuel, no building, nothing to break.
    //   Health creeps back at ring1_hp_creep_hps while the warmth meter is full (Players.Tick).
    public static class Ring1Hold
    {
        static readonly KnobF kRelight = new KnobF("ring1_relight_s", 2f), kRepair = new KnobF("ring1_repair_s", 6f),
            kScrap = new KnobF("ring1_repair_scrap", 2f), kReach = new KnobF("ring1_repair_reach_m", 2.5f),
            kRuinScrap = new KnobF("ring1_ruin_scrap", 1f), kCreep = new KnobF("ring1_hp_creep_hps", 1f),
            kShare = new KnobF("ring1_repair_share", 0.5f), kMinScrap = new KnobF("ring1_repair_min_scrap", 2f), // HARD-1: half the price, at least 2
            kBunkOnly = new KnobF("ring1_heal_bunk_only", 1f), kBunkHeal = new KnobF("ring1_bunk_heal_hps", 0.2f); // HARD-1: health only at the bunk
        public static bool On => Ring1.On;
        public static float RelightS => Mathf.Max(0.1f, kRelight.V);
        public static float RepairS => Mathf.Max(0.1f, kRepair.V);
        public static int ScrapCost => Mathf.Max(0, kScrap.I); // the flat cost (ring1_repair_share 0)
        // HARD-1: a repair costs ring1_repair_share of the building's price (its ring 1 recipe, items counted), rounded up, at least
        // ring1_repair_min_scrap, paid in scrap. ring1_repair_share 0 = the old flat ring1_repair_scrap.
        public static int ScrapCostFor(Ruin r)
        {
            if (r != null && r.stove == HomeHeat.PointNameC) return Mathf.Max(0, Knobs.GetI("ring1_repair_home_scrap", 10)); // PLAY-0b (Lead): the home fire costs 10 scrap
            if (Turret1.IsTurretRuin(r)) { Turret1.RebuildCost(out _, out int ts); return ts; } // TUR-1: half the turret's scrap (bars: BarCostFor)
            if (kShare.V <= 0f || r == null) return ScrapCost;
            return Mathf.Max(Mathf.Max(0, kMinScrap.I), Mathf.CeilToInt(PriceOf(r) * kShare.V - 1e-4f));
        }
        // TUR-1: iron bars a repair costs on top of the scrap (only the turret's wreck: half its 24 bars)
        public static int BarCostFor(Ruin r) { if (!Turret1.IsTurretRuin(r)) return 0; Turret1.RebuildCost(out int b, out _); return b; }
        public static int PriceOf(Ruin r)
        {
            Craft.Recipe rec = r.stove == FieldBurner.PointNameC ? Craft.ForItem(OreType.FieldBurner)
                : r.stove == FieldMast.PointNameC ? Craft.ForItem(OreType.FieldMast)
                : r.stove == Bench.PointNameC ? Craft.ForItem(OreType.Bench) // INV-1b
                : r.stove == HomeHeat.PointNameC ? null : Craft.For(r.kind);
            int n = 0; if (rec != null && rec.ins != null) n = rec.ins.Length;
            return n;
        }
        // HARD-1: health comes back only at the bunk (ring1_bunk_heal_hps inside its warm spot); ring1_heal_bunk_only 0 = the old creep
        public static bool HealBunkOnly => kBunkOnly.V > 0f;
        public static float BunkHeal => Mathf.Max(0f, kBunkHeal.V);
        public static bool AtBunk(Vector3 p) { if (!Start1.HasBunk) return false; var v = p - Ring1.BunkPos; v.y = 0f; return v.sqrMagnitude <= Ring1.BunkWarmM * Ring1.BunkWarmM; }
        // FUN-1d: the bunk heals in a wider ring than its warm spot (ring1_bunk_heal_m), so warming at the home fire beside it heals too
        public static bool AtBunkHeal(Vector3 p) { if (!Start1.HasBunk) return false; var v = p - Ring1.BunkPos; v.y = 0f; float r = Mathf.Max(Ring1.BunkWarmM, Knobs.Get("ring1_bunk_heal_m", 4.5f)); return v.sqrMagnitude <= r * r; }
        public static int RuinScrap => Mathf.Max(0, kRuinScrap.I);
        public static float Creep => Mathf.Max(0f, kCreep.V);

        // the E targets (the view asks; the sim checks again)
        public static Stove Unlit(Vector3 p)
        {
            if (!On) return null;
            var s = Stove.NearestStove(p);
            return s != null && s.on && s.burntOut && s.burnLeft <= 0f ? s : null;
        }
        public static bool HasCoal(Stove s, Engineer en) => s.Coal > 0 || HandFuel(s, en).HasValue;
        // GATHER-1: the fuel a relight takes from the sack: the stove's own, else wood if it burns wood
        public static OreType? HandFuel(Stove s, Engineer en) => !en ? (OreType?)null : en.CountOf(s.FuelItem) > 0 ? s.FuelItem : s.Burns(OreType.Wood) && en.CountOf(OreType.Wood) > 0 ? OreType.Wood : (OreType?)null;
        // W2: in a row of ruins the one nearest the point you face wins (half the reach ahead), not the nearest centre
        public static Ruin NearRuin(Vector3 p, Vector3 fwd = default)
        {
            if (!On) return null;
            Ruin best = null; float bd = float.MaxValue, reach = kReach.V;
            fwd.y = 0f; var aim = p + (fwd.sqrMagnitude > 0.0001f ? fwd.normalized * reach * 0.5f : Vector3.zero);
            foreach (var r in Ruin.All)
            {
                if (!r || !InReach(r, p)) continue;
                var v = Grid.ToWorld(r.origin) - aim; v.y = 0f; float d = v.sqrMagnitude;
                if (d < bd) { bd = d; best = r; }
            }
            return best;
        }
        // W2 F7: the sim checks the reach the view offers, plus SlackM for the step between the key and the command
        public const float SlackM = 0.5f;
        public static bool InReach(Ruin r, Vector3 p, float slack = 0f) { var v = Grid.ToWorld(r.origin) - p; v.y = 0f; float m = kReach.V + slack; return v.sqrMagnitude <= m * m; }
        public static bool InReach(Stove s, Vector3 p, float slack = 0f) { var v = s.Centre - p; v.y = 0f; float m = s.StoveReachM + slack; return v.sqrMagnitude <= m * m; }
        public static string RuinName(Ruin r) => r.stove == Campfire.PointNameC ? "dead fire" : r.stove == HomeHeat.PointNameC ? "home heat source" : r.stove == FieldBurner.PointNameC ? "field burner" : r.stove == FieldMast.PointNameC ? "field mast" : r.stove == Bench.PointNameC ? "bench" : GameState.BNames[(int)r.kind].Replace(" x2", "").ToLower();
        public static string Hint(Engineer en, Stove s, Ruin r)
        {
            if (s != null) return HasCoal(s, en) ? "Hold E: relight it" : "Out. It needs coal to relight (in it or in your sack)";
            int have = en ? en.CountOf(OreType.Scrap) : 0, cost = ScrapCostFor(r);
            int bars = BarCostFor(r); // TUR-1
            if (r != null && r.stove == Campfire.PointNameC) // START-1b: a broken campfire reads as a dead fire, never a ruined chest
            {
                if (HudLean.On) HudLean.SetRepair(cost, have, 0, 0);
                return have >= cost ? $"Hold E: rebuild the dead fire ({cost} scrap, you have {have})" : $"Dead fire. {cost} scrap to rebuild, you have {have}";
            }
            if (HudLean.On) HudLean.SetRepair(cost, have, bars, bars > 0 && en ? en.CountOf(OreType.IronBar) : 0); // UI-TRIM-1 item 6: the band draws the cost as icons
            if (bars > 0) { int hb = en ? en.CountOf(OreType.IronBar) : 0; return have >= cost && hb >= bars ? $"Hold E: repair the {RuinName(r)} ({bars} bars + {cost} scrap)" : $"Ruined {RuinName(r)}: {bars} bars + {cost} scrap to repair, you have {hb} + {have}"; }
            return have >= cost ? $"Hold E: repair the {RuinName(r)} ({cost} scrap, you have {have})" : $"Ruined {RuinName(r)}: {cost} scrap to repair, you have {have}";
        }
    }

    public static partial class Cmds
    {
        // R14: id = the stove. Lights it on its own coal, else on one coal from the player's sack.
        static CmdResult ApplyRelight(Cmd c)
        {
            var s = Grid.Get(c.id) as Stove; var en = Who(c.player);
            if (s == null || s.wrecked || !s.on) return No("nothing to relight");
            if (s.burnLeft > 0f) return No("it is lit");
            if (!en || !Ring1Hold.InReach(s, en.transform.position, Ring1Hold.SlackM)) return No("Too far"); // W2 F7
            OreType f;
            if (s.Coal > 0) f = s.TakeAt(s.Coal - 1);
            else if (Ring1Hold.HandFuel(s, en) is OreType hf) { f = hf; en.RemoveAt(en.carry.LastIndexOf(hf)); }
            else return No("It needs coal to relight");
            s.burnLeft = s.BurnSOf(f); s.burntOut = false; s.Touch(); s.Tick(0f); // the heat field hears it now
            Telemetry.Log("stove_relit", "name", s.PointName);
            return Done();
        }
        // R14: Rebuild with b = 1, ring 1 only: by hand at the ruin, paid in scrap from the pockets instead of a building item
        static CmdResult RepairByHand(Cmd c, Ruin r)
        {
            var en = Who(c.player);
            if (!Ring1Hold.On) return No("ring 1 only");
            if (!en || !Ring1Hold.InReach(r, en.transform.position, Ring1Hold.SlackM)) return No("Too far"); // W2 F7
            int cost = Ring1Hold.ScrapCostFor(r);
            if (en.CountOf(OreType.Scrap) < cost) return No($"Repair: {cost} scrap");
            int bars = Ring1Hold.BarCostFor(r); // TUR-1: the turret's wreck also costs iron bars
            if (bars > 0 && en.CountOf(OreType.IronBar) < bars) return No($"Repair: {bars} bars + {cost} scrap");
            if (!Grid.Free(r.origin)) return No("Tile is taken");
            if (r.stove == FieldMast.PointNameC) FieldMast.Make(r.origin); // R13
            else if (r.stove == Bench.PointNameC) Bench.Make(r.origin); // INV-1b
            else if (r.stove == Campfire.PointNameC) { var f = Campfire.Make(r.origin); f.items.Clear(); f.SetFuelS(0f); } // START-1b: a campfire comes back as a campfire (was a field burner), cold: feed it wood
            else if (r.stove == Hopper.PointNameC) Hopper.Make(r.origin, r.dir); // W1: the base's hopper again (was a plain chest: no sack or sledge could empty)
            else if (r.stove != null) // a stove comes back cold and empty: feed it, then relight it
            {
                Stove s = r.stove == HomeHeat.PointNameC ? HomeHeat.Make(r.origin) : (Stove)FieldBurner.Make(r.origin);
                s.items.Clear(); s.burnLeft = 0f; s.burntOut = true; Stove.SyncHeat(s.PointName);
            }
            else
            {
                GameState.Stock[(int)r.kind]++; // the Place below spends it
                var p = Place(new Cmd { kind = CmdKind.Place, player = c.player, tile = r.origin, dir = r.dir, bkind = r.kind, tick = c.tick });
                if (!p.Ok) { GameState.Stock[(int)r.kind]--; return No(p.why ?? "Can't repair here"); }
            }
            for (int i = 0; i < cost; i++) en.RemoveAt(en.carry.LastIndexOf(OreType.Scrap));
            for (int i = 0; i < bars; i++) en.RemoveAt(en.carry.LastIndexOf(OreType.IronBar)); // TUR-1 (0 for every other ruin)
            Telemetry.Log("ring1_repair", "kind", Ring1Hold.RuinName(r));
            r.Clear();
            return Done();
        }
    }
}
