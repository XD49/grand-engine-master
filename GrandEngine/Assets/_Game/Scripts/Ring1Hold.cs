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
        static readonly KnobF kRelight = new KnobF("ring1_relight_s", 2f), kRepair = new KnobF("ring1_repair_s", 3f),
            kScrap = new KnobF("ring1_repair_scrap", 2f), kReach = new KnobF("ring1_repair_reach_m", 2.5f),
            kRuinScrap = new KnobF("ring1_ruin_scrap", 1f), kCreep = new KnobF("ring1_hp_creep_hps", 1f);
        public static bool On => Ring1.On;
        public static float RelightS => Mathf.Max(0.1f, kRelight.V);
        public static float RepairS => Mathf.Max(0.1f, kRepair.V);
        public static int ScrapCost => Mathf.Max(0, kScrap.I);
        public static int RuinScrap => Mathf.Max(0, kRuinScrap.I);
        public static float Creep => Mathf.Max(0f, kCreep.V);

        // the E targets (the view asks; the sim checks again)
        public static Stove Unlit(Vector3 p)
        {
            if (!On) return null;
            var s = Stove.NearestStove(p);
            return s != null && s.on && s.burntOut && s.burnLeft <= 0f ? s : null;
        }
        public static bool HasCoal(Stove s, Engineer en) => s.Coal > 0 || (en && en.CountOf(OreType.Coal) > 0);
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
        public static string RuinName(Ruin r) => r.stove == HomeHeat.PointNameC ? "home heat source" : r.stove == FieldBurner.PointNameC ? "field burner" : r.stove == FieldMast.PointNameC ? "field mast" : GameState.BNames[(int)r.kind].Replace(" x2", "").ToLower();
        public static string Hint(Engineer en, Stove s, Ruin r)
        {
            if (s != null) return HasCoal(s, en) ? "Hold E: relight it" : "Out. It needs coal to relight (in it or in your sack)";
            int have = en ? en.CountOf(OreType.Scrap) : 0;
            return have >= ScrapCost ? $"Hold E: repair the {RuinName(r)} ({ScrapCost} scrap, you have {have})" : $"Ruined {RuinName(r)}: {ScrapCost} scrap to repair, you have {have}";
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
            if (s.Coal > 0) s.TakeAt(s.Coal - 1);
            else if (en && en.CountOf(OreType.Coal) > 0) en.RemoveAt(en.carry.LastIndexOf(OreType.Coal));
            else return No("It needs coal to relight");
            s.burnLeft = s.StoveBurnS; s.burntOut = false; s.Touch(); s.Tick(0f); // the heat field hears it now
            Telemetry.Log("stove_relit", "name", s.PointName);
            return Done();
        }
        // R14: Rebuild with b = 1, ring 1 only: by hand at the ruin, paid in scrap from the pockets instead of a building item
        static CmdResult RepairByHand(Cmd c, Ruin r)
        {
            var en = Who(c.player);
            if (!Ring1Hold.On) return No("ring 1 only");
            if (!en || !Ring1Hold.InReach(r, en.transform.position, Ring1Hold.SlackM)) return No("Too far"); // W2 F7
            if (en.CountOf(OreType.Scrap) < Ring1Hold.ScrapCost) return No($"Repair: {Ring1Hold.ScrapCost} scrap");
            if (!Grid.Free(r.origin)) return No("Tile is taken");
            if (r.stove == FieldMast.PointNameC) FieldMast.Make(r.origin); // R13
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
            for (int i = 0; i < Ring1Hold.ScrapCost; i++) en.RemoveAt(en.carry.LastIndexOf(OreType.Scrap));
            Telemetry.Log("ring1_repair", "kind", Ring1Hold.RuinName(r));
            r.Clear();
            return Done();
        }
    }
}
