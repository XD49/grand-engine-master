using UnityEngine;

namespace GrandEngine
{
    // TUR-1 (Coder 4, Wed 9 Dec; work order reports/session-log/2026-12-10 TUR-1 plan.md): the first base turret in ring 1. Behind
    // ring1_turret_on (ships 0: with 0 the game is exactly as before). Director's calls (12-09):
    //   - Factorio-style tower defence. Expensive and precious: recipe turret_r1 = 24 iron bars + 12 scrap, unlocked once raid 2 has
    //     come (survived or died). Its wreck rebuilds by hand for ring1_turret_rebuild_share (half) of BOTH amounts: 12 bars + 6 scrap.
    //   - Turns the full 360 degrees but is deliberately poor: 45 deg/s, 1 round/s, 14 m (ring1_turret_* knobs; the old turret_* knobs
    //     stay for the Gym).
    //   - Hand-loaded with the pistol's clips (3 in the hopper), works only in the warm field (Heat.WarmAt), frozen outside it.
    //   - Its hits go through Sides.Hit with the turret as the shooter, so the raider and its pack turn on it (Ring1Enemy.TakeHit).
    //   - Building hp ring1_turret_hp; it wrecks like any building. Raids grow to ring1_visit_grow_max_turret while one stands.
    //   - Home only: placed inside the home build circle, never at a field mast.
    public static class Turret1
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_turret_on", 0) == 1;
        public const string RecipeId = "turret_r1";

        // a ring 1 knob when the switch is on, else the old one (the Gym and the old loop keep theirs)
        public static float K(string ring1Key, string oldKey, float ring1Def, float oldDef) => On ? Knobs.Get(ring1Key, ring1Def) : Knobs.Get(oldKey, oldDef);

        public static float Hp => Mathf.Max(0.1f, Knobs.Get("ring1_turret_hp", 8f));
        public static int UnlockRaids => Mathf.Max(0, Knobs.GetI("ring1_turret_unlock_raids", 2));
        public static bool Unlocked => On && Ring1Visits.Visits >= UnlockRaids;
        public static bool NeedsWarm => Knobs.GetI("ring1_turret_needs_warm", 1) == 1;
        // is this turret frozen (outside the warm field)? Only under the switch; the old rule is TurretFire's turret_needs_heat
        public static bool Cold(Turret t) => On && NeedsWarm && t != null && !Heat.WarmAt(t.Centre);

        // is any turret standing (not wrecked)? The raid cap reads this.
        public static bool Standing { get { if (!On) return false; foreach (var t in Turret.All) if (t != null && t.Alive && !t.wrecked) return true; return false; } }
        public static int RaidCap(int plain) => Standing ? Mathf.Max(1, Knobs.GetI("ring1_visit_grow_max_turret", 3)) : plain;

        // home only (director 12-09: factory machines only in the HOME build circle, never at a field mast)
        public const string HomeOnly = "Turrets go only inside the home build circle";
        public static bool AtHome(Vector2Int origin)
        {
            var c = Grid.ToWorld(origin) + new Vector3((Turret.Size - 1) * 0.5f, 0f, (Turret.Size - 1) * 0.5f) - BuildCircle.BaseAt; c.y = 0f;
            return c.sqrMagnitude <= BuildCircle.BaseM * BuildCircle.BaseM;
        }
        public static string PlaceWhy(Vector2Int origin) => On && BuildCircle.On && !AtHome(origin) ? HomeOnly : null; // with the build circle off (tests, old layouts) no home rule

        // a new turret under the switch: its own building hp (raider-seconds, like the other ring 1 buildings)
        public static void Setup(Turret t) { if (!On || t == null) return; t.hpMax = Hp; t.hp = -1f; }

        // the recipe gate (Ring1Make.Shows): the ring 1 row only once unlocked; the old row never under ring 1 with the switch on
        public static bool? Shows(Craft.Recipe r)
        {
            if (r == null) return null;
            if (r.id == RecipeId) return Unlocked;
            if (r.id == "turret" && On) return false;
            return null;
        }

        // the one loud line when the recipe opens (Ring1Visits.Come calls this after counting a visit)
        public static int OpenedLines; // tests
        public static void OnVisit()
        {
            if (!On || Ring1Visits.Visits != UnlockRaids) return;
            OpenedLines++;
            Telemetry.Log("turret_unlocked", "visits", Ring1Visits.Visits);
            Unlocks.Opened?.Invoke("NEW RECIPE", "Turret");
            if (Application.isPlaying) Sfx.Klink(1.5f, true);
        }

        // the wreck's rebuild price: the share of the turret_r1 amounts (24 bars + 12 scrap -> 12 + 6), rounded up
        public static bool IsTurretRuin(Ruin r) => On && r != null && r.stove == null && r.kind == BKind.Turret;
        public static void RebuildCost(out int bars, out int scrap)
        {
            bars = scrap = 0;
            Craft.Recipe rec = null; foreach (var x in Craft.Builds) if (x.id == RecipeId) { rec = x; break; }
            float share = Mathf.Max(0f, Knobs.Get("ring1_turret_rebuild_share", 0.5f));
            if (rec == null || rec.ins == null) return;
            int b = 0, s = 0; foreach (var o in rec.ins) { if (o == OreType.IronBar) b++; else if (o == OreType.Scrap) s++; }
            bars = Mathf.CeilToInt(b * share - 1e-4f); scrap = Mathf.CeilToInt(s * share - 1e-4f);
        }
    }
}
