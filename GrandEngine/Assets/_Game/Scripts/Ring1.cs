using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R1 (Lead - Ring 1 briefs, pass 1). Knob ring1_on: the small warm base and the one ore field.
    //   The base sits at the pod (Engineer.PodPos): the bunk's warm spot (placeholder; R14 makes it undrainable), the home heat
    //   source (a point in the ONE shared heat field, Heat.Points, ring1_home_warm_m round it; R11 makes it burn coal) and the
    //   scrap pile inside its warmth (R12 opens the making menu from it). No ore inside.
    //   One ore field, centre ring1_field_m out from the base at bearing ring1_field_deg, ring1_field_size tiles (room for 4 to 6
    //   drills), with a coal seam ring1_coal_size tiles beside it (ring1_coal_gap_m off its edge). The old four patches are off.
    // Grey boxes only. Every number is a knob (Resources/Data/knobs.csv).
    public static class Ring1
    {
        static readonly KnobF kOn = new KnobF("ring1_on", 0);
        public static int OnForTest = -1; // tests: 1 = on, 0 = off, -1 = the knob
        public static bool On => OnForTest >= 0 ? OnForTest == 1 : kOn.I == 1;
        // BASE-0 (ring1_start_plain 1, ships 0): ring 1 starts on plain snow. No engine building, deck or stairs, no footing round it,
        // no pod: the first heat source (the home stove below, lit with ring1_start_fuel_s of fuel) and the bunk beside it are all there is.
        // The engine's logic object is still made (half the game reads EngineCore.I) but it is switched off: not drawn, not solid, silent,
        // and it holds no tiles. Nothing is deleted.
        static readonly KnobF kPlain = new KnobF("ring1_start_plain", 0);
        public static int PlainForTest = -1; // the stills tool: 1 = plain, 0 = not, -1 = the knob (a new world reloads the knobs)
        public static bool Plain => On && (PlainForTest >= 0 ? PlainForTest == 1 : kPlain.I == 1);
        public static float StartFuelS => Mathf.Max(0f, Knobs.Get("ring1_start_fuel_s", 300f));

        // ---- where things are (sim data; the view below only draws them) ----
        public static Vector3 Base => Engineer.PodPos;
        public static Vector3 HomeHeatPos => Base + new Vector3(Knobs.Get("ring1_home_dx_m", 4f), 0f, Knobs.Get("ring1_home_dz_m", -3f));
        public static Vector3 ScrapPos => Base + new Vector3(Knobs.Get("ring1_scrap_dx_m", -4f), 0f, Knobs.Get("ring1_scrap_dz_m", -3f));
        public static Vector3 BunkPos => Base + new Vector3(Knobs.Get("ring1_bunk_dx_m", 2.5f), 0f, Knobs.Get("ring1_bunk_dz_m", 0f));
        public static float HomeWarmM => Knobs.Get("ring1_home_warm_m", 10f);
        // W2 F6: you wake beside the bunk (its box is 1 m wide), not inside its collider; still in its warm spot
        public static Vector3 WakePos => BunkPos + new Vector3(Knobs.Get("ring1_wake_dx_m", 1.2f), 0f, 0f);
        public static float BunkWarmM => Knobs.Get("ring1_bunk_warm_m", 2.5f);

        // the field's centre (a tile): ring1_field_m from the base, bearing ring1_field_deg (-90 = south, the pod's side)
        public static Vector2Int FieldCentre
        {
            get
            {
                float a = Knobs.Get("ring1_field_deg", -90f) * Mathf.Deg2Rad, d = Knobs.Get("ring1_field_m", 80f);
                var b = Base;
                return new Vector2Int(Mathf.RoundToInt(b.x + Mathf.Cos(a) * d), Mathf.RoundToInt(b.z + Mathf.Sin(a) * d));
            }
        }

        // R1's heat points in the shared field. Called when a world is built (before anything reads warmth).
        public static void SetHeat()
        {
            Heat.Points.Clear();
            if (!On) return;
            Heat.Points.Add(new Heat.Point { pos = HomeHeatPos, r = HomeWarmM, heat = Knobs.Get("ring1_home_heat", 10f), name = "home" });
            Heat.Points.Add(new Heat.Point { pos = BunkPos, r = BunkWarmM, heat = 0f, name = "bunk" }); // warm, but no heat number (calls no visit)
        }

        // the ring 1 ore map: one iron field and a coal seam beside it (seeded edge, same Shape as the old patches)
        public static System.Collections.Generic.List<OrePatch> Patches(int seed)
        {
            var rng = new System.Random(seed);
            var list = new System.Collections.Generic.List<OrePatch>();
            int amount = Mathf.Max(1, Knobs.GetI("ore_tile_amount", 300)), size = Mathf.Max(4, Knobs.GetI("ring1_field_size", 16));
            int coal = Mathf.Max(2, Knobs.GetI("ring1_coal_size", 6));
            float ragged = Mathf.Clamp(Knobs.Get("ore_patch_ragged", 0.18f), 0f, 0.45f);
            var c = FieldCentre;
            list.Add(OrePatches.Shape(OreType.Iron, c, size, amount, ragged, rng));
            // the seam: beside the field, on the side square to the way out (so the walk out meets the field first)
            float a = (Knobs.Get("ring1_field_deg", -90f) + Knobs.Get("ring1_coal_side_deg", 90f)) * Mathf.Deg2Rad;
            float off = size * 0.5f + Knobs.Get("ring1_coal_gap_m", 2f) + coal * 0.5f;
            var cc = new Vector2Int(c.x + Mathf.RoundToInt(Mathf.Cos(a) * off), c.y + Mathf.RoundToInt(Mathf.Sin(a) * off));
            list.Add(OrePatches.Shape(OreType.Coal, cc, coal, amount, 0f, rng));
            return list;
        }

        // ---- the view: grey boxes at the base ----
        public static void Build(Transform world)
        {
            SetHeat(); Sack.Reset(); Ring1Make.Reset(); Hopper.I = null; Sledge.Reset(); FieldBurner.Reset(); FieldMast.Reset(); Ring1Visits.Reset(); Ring1End.Reset();
            if (!On) return;
            SackView.Make(world); // R3
            SledgeView.Make(world); // R4
            FieldBurnerKey.Make(world); // R5
            BuildCircleView.Make(world); // R13
            Ring1EndCard.Make(world); // R8
            if (Grid.At(Hopper.Tile) == null) Hopper.Make(Hopper.Tile, Knobs.GetI("ring1_hopper_dir", 0)); // R10: the way in for ore
            if (Grid.At(HomeHeat.Tile) == null) HomeHeat.Make(HomeHeat.Tile); // R6a: a building the enemy can destroy
            Stove.SyncHeat(HomeHeat.PointNameC); // R11: the home point is there only while it burns
            var root = new GameObject("Ring1Base").transform; root.SetParent(world, false);
            var grey = new Color(0.32f, 0.31f, 0.3f);
            // bunk: a low cot
            Prim.Box("Bunk", root, new Vector3(1f, 0.45f, 2.1f), BunkPos, new Color(0.3f, 0.24f, 0.18f));
            // the home heat source draws itself (HomeHeatView, R11: ember and light while lit, a fuel needle)
            // scrap pile: a heap of rusty plates
            var rust = new Color(0.36f, 0.2f, 0.12f);
            Prim.Shape(PrimitiveType.Sphere, "ScrapPile", root, new Vector3(2.2f, 0.9f, 2f), ScrapPos, new Color(0.22f, 0.18f, 0.16f), true);
            for (int i = 0; i < 5; i++)
            {
                float t = i * 1.26f;
                var p = Prim.Box("ScrapPlate", root, new Vector3(0.9f, 0.08f, 0.5f), ScrapPos + new Vector3(Mathf.Cos(t) * 0.6f, 0.45f + 0.08f * i, Mathf.Sin(t) * 0.5f), i % 2 == 0 ? rust : grey, false);
                p.transform.rotation = Quaternion.Euler(10f * (i - 2), i * 37f, 0f);
            }
            Telemetry.Log("ring1_base", "field_x", FieldCentre.x, "field_z", FieldCentre.y);
        }
    }

    // R6a: the home heat source is a building (our side, toughness ring1_home_break_s 20 s). Destroyed = its point leaves the shared
    // heat field (the base goes cold; the bunk's own warm spot stays, R14 makes it undrainable).
    // R11, fuel as the clock: it burns coal through the one Stove path (the field burner's). One coal per ring1_home_burn_s (120),
    // holds ring1_home_fuel_cap (20), starts with ring1_home_fuel_start (10, about 10 minutes). Fed from the sack by standing
    // within ring1_home_reach_m, or by belt. Empty = its point leaves the field (cold, no heat number); a coal relights it.
    public class HomeHeat : Stove
    {
        public static HomeHeat I;
        public static Vector2Int Tile => Grid.ToTile(Ring1.HomeHeatPos);
        public const string PointNameC = "home";
        public override string PointName => PointNameC;
        public override float StoveWarmM => Ring1.HomeWarmM;
        public override float StoveBurnS => Mathf.Max(1f, Knobs.Get("ring1_home_burn_s", 120f));
        public override int StoveCap => Mathf.Max(1, Knobs.GetI("ring1_home_fuel_cap", 20));
        public override float StoveReachM => Knobs.Get("ring1_home_reach_m", 3f);
        public override Vector3 HeatPos => origin == Tile ? Ring1.HomeHeatPos : Centre; // at the base: where R1 put the warmth
        public static HomeHeat Make(Vector2Int t)
        {
            var b = new HomeHeat { kind = BKind.Chest, origin = t, hpMax = Knobs.Get("ring1_home_break_s", 20f), heat = Knobs.Get("ring1_home_heat", 10f) };
            Grid.Register(b); I = b;
            b.Setup(Knobs.GetI("ring1_home_fuel_start", 10));
            if (Ring1.Plain && t == Tile) b.SetFuelS(Ring1.StartFuelS); // BASE-0: the first heat source starts lit with seconds, not coals
            Views.Spawn<HomeHeatView>(b, "HomeHeat", t == Tile ? Ring1.HomeHeatPos : b.Centre);
            return b;
        }
        protected internal override void Removed() { if (I == this) I = null; base.Removed(); }
        public override bool AltInfo(out string name, out int n, out int cap) { name = "home heat source"; n = Coal; cap = Limit; return true; }
    }

    // grey box: a squat stove, an ember and a light on top while it burns, a fuel needle on a dial at the front
    public class HomeHeatView : View
    {
        HomeHeat H => (HomeHeat)b;
        GameObject ember; Light lamp; Transform needle;
        protected override void Build()
        {
            Prim.Box("HomeHeat", transform, new Vector3(1.6f, 1.2f, 1.6f), Vector3.zero, new Color(0.32f, 0.31f, 0.3f));
            ember = Prim.Box("HomeHeatEmber", transform, new Vector3(0.7f, 0.15f, 0.7f), Vector3.up * 1.2f, new Color(1f, 0.45f, 0.1f), false);
            var r = ember.GetComponent<Renderer>();
            if (r && Application.isPlaying) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); }
            lamp = new GameObject("HomeHeatLight").AddComponent<Light>();
            lamp.transform.SetParent(transform, false); lamp.transform.localPosition = Vector3.up * 2f;
            lamp.type = LightType.Point; lamp.color = new Color(1f, 0.6f, 0.3f); lamp.range = Ring1.HomeWarmM * 1.5f; lamp.intensity = 2f;
            needle = Stove.MakeNeedle(transform, new Vector3(0f, 0.75f, -0.83f), 1.5f);
        }
        protected override void Draw(float dt)
        {
            bool lit = H.Lit;
            if (ember.activeSelf != lit) ember.SetActive(lit);
            lamp.enabled = lit;
            Stove.DrawNeedle(needle, H.FuelK);
        }
    }
}
