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
        // BASE-0b: a saved world carries its own answer (Ring1Save.PeekPlain, read before the world is built): 1 / 0, -1 = no save
        public static int SavedPlain = -1;
        public static bool Plain => On && (Start1.On || (SavedPlain >= 0 ? SavedPlain == 1 : PlainForTest >= 0 ? PlainForTest == 1 : kPlain.I == 1));
        public static float StartFuelS => Mathf.Max(0f, Knobs.Get("ring1_start_fuel_s", 90f));
        public static float PlainBurnS => Mathf.Max(1f, Knobs.Get("ring1_plain_burn_s", 40f)); // a coal burns faster on a plain start
        // BASE-0b: a new plain world starts you beside the fire, facing it (a wake is still at the bunk)
        public static Vector3 PlainStartPos => HomeHeatPos + new Vector3(0f, 0f, Knobs.Get("ring1_plain_start_m", 2.4f));
        public const float PlainStartYaw = 180f;
        // BASE-0b the fire's light: full while it has more than ring1_fire_light_low_s of fuel, then down to ring1_fire_light_low_share; out = 0
        public static float FireK(float fuelS) => fuelS <= 0f ? 0f : Mathf.Lerp(Mathf.Clamp01(Knobs.Get("ring1_fire_light_low_share", 0.3f)), 1f, Mathf.Clamp01(fuelS / Mathf.Max(1f, Knobs.Get("ring1_fire_light_low_s", 45f))));

        // ---- where things are (sim data; the view below only draws them) ----
        public static Vector3 Base => Engineer.PodPos;
        public static Vector3 HomeHeatPos => Base + new Vector3(Knobs.Get("ring1_home_dx_m", 4f), 0f, Knobs.Get("ring1_home_dz_m", -3f));
        public static Vector3 ScrapPos => Base + new Vector3(Knobs.Get("ring1_scrap_dx_m", -4f), 0f, Knobs.Get("ring1_scrap_dz_m", -3f));
        public static Vector3? BunkAt; // PLAY3-4: set where the player stood (the one rule)
        public static Vector3 BunkPos => BunkAt.HasValue ? BunkAt.Value : Base + new Vector3(Knobs.Get("ring1_bunk_dx_m", 2.5f), 0f, Knobs.Get("ring1_bunk_dz_m", 0f));
        public static float HomeWarmM => Knobs.Get("ring1_home_warm_m", 10f);
        // W2 F6: you wake beside the bunk (its box is 1 m wide), not inside its collider; still in its warm spot
        public static Vector3 WakePos => !Start1.HasBunk ? PlainStartPos : BunkUse ? new Vector3(BunkUse.position.x, BunkPos.y, BunkUse.position.z) : BunkPos + new Vector3(Knobs.Get("ring1_wake_dx_m", 1.2f), 0f, 0f);
        // ART-IN-1: Art's anchors when the bunk / scrap pile models are on (null = the grey boxes): you wake standing at BUNK_Use;
        // what you take from the pile pops up at SCR_Make (the reach is still measured from ScrapPos)
        public static Transform BunkUse, ScrapMake, BunkArt, ScrapArt;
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
            if (Start1.HasBunk) Heat.Points.Add(new Heat.Point { pos = BunkPos, r = BunkWarmM, heat = 0f, name = "bunk" }); // START-1: no bunk until it is made // warm, but no heat number (calls no visit)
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
            Start1.Reset(); BaseRoot = null; SetHeat(); Sack.Reset(); Ring1Make.Reset(); Hopper.I = null; Sledge.Reset(); FieldBurner.Reset(); Campfire.Reset(); FieldMast.Reset(); Bench.Reset(); Ring1Pace.Reset(); Ring1Visits.Reset(); Ring1End.Reset();
            if (!On) return;
            SackView.Make(world); // R3
            SledgeView.Make(world); // R4
            FieldBurnerKey.Make(world); // R5
            WarmRingView.Make(world); // PLAY-2 item 5
            SleepFade.Make(world); // PLAY-2 item 1
            BuildCircleView.Make(world); // R13
            Ring1EndCard.Make(world); // R8
            bool zero = Start1.On; // START-1: plain snow and a dying fire; no stove, bunk, scrap pile or hopper (ring1_zero_hopper 1 keeps it)
            if ((!zero || Start1.Hopper) && Grid.At(Hopper.Tile) == null) Hopper.Make(Hopper.Tile, Knobs.GetI("ring1_hopper_dir", 0)); // R10: the way in for ore
            if (!zero && Grid.At(HomeHeat.Tile) == null) HomeHeat.Make(HomeHeat.Tile); // R6a: a building the enemy can destroy
            Stove.SyncHeat(HomeHeat.PointNameC); // R11: the home point is there only while it burns
            Start1.Build(); // START-1: the dying fire (before the scatter, which keeps out of its warm circle)
            Gather.Reset(); GatherView.Make(world); OreRockView.Make(world); // GATHER-1; IMPORT-1: ore rocks on the patch rims (ring1_art_props): the scatter (outside the home's warm circle, so after its heat point)
            var root = new GameObject("Ring1Base").transform; root.SetParent(world, false); BaseRoot = root;
            var grey = new Color(0.32f, 0.31f, 0.3f);
            BunkUse = ScrapMake = BunkArt = ScrapArt = null;
            if (Start1.HasBunk) MakeBunkView(root);
            if (zero) { Telemetry.Log("ring1_base", "field_x", FieldCentre.x, "field_z", FieldCentre.y); return; } // START-1: no scrap pile
            // the home heat source draws itself (HomeHeatView, R11: ember and light while lit, a fuel needle)
            // scrap pile: a heap of rusty plates
            var rust = new Color(0.36f, 0.2f, 0.12f);
            var pile = BaseArt.Make(BaseArt.Scrap, BaseArt.ScrapRes, "atlas_256", root); // ART-IN-1
            if (pile)
            {
                pile.transform.localPosition = ScrapPos; ScrapArt = pile.transform; ScrapMake = BaseArt.Node(pile.transform, "SCR_Make");
                BaseArt.Blocker("ScrapPileBlock", root, PrimitiveType.Sphere, new Vector3(2.2f, 0.9f, 2f), ScrapPos); // the grey sphere's collider, kept
            }
            else Prim.Shape(PrimitiveType.Sphere, "ScrapPile", root, new Vector3(2.2f, 0.9f, 2f), ScrapPos, new Color(0.22f, 0.18f, 0.16f), true);
            for (int i = 0; i < 5 && !pile; i++)
            {
                float t = i * 1.26f;
                var p = Prim.Box("ScrapPlate", root, new Vector3(0.9f, 0.08f, 0.5f), ScrapPos + new Vector3(Mathf.Cos(t) * 0.6f, 0.45f + 0.08f * i, Mathf.Sin(t) * 0.5f), i % 2 == 0 ? rust : grey, false);
                p.transform.rotation = Quaternion.Euler(10f * (i - 2), i * 37f, 0f);
            }
            Telemetry.Log("ring1_base", "field_x", FieldCentre.x, "field_z", FieldCentre.y);
        }

        public static Transform BaseRoot; // START-1: where a bunk made later is drawn
        // bunk: a low cot
        public static void MakeBunkView(Transform root)
        {
            var bunk = BaseArt.Make(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", root); // ART-IN-1
            if (bunk)
            {
                // turned half round so BUNK_Use (the model's -X side) is on +X, where you woke before (ring1_wake_dx_m)
                bunk.transform.localPosition = BunkPos; bunk.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * bunk.transform.localRotation;
                BunkArt = bunk.transform; BunkUse = BaseArt.Node(bunk.transform, "BUNK_Use");
                BaseArt.Blocker("BunkBlock", root, PrimitiveType.Cube, new Vector3(1f, 0.45f, 2.1f), BunkPos); // the grey box's collider, kept
            }
            else Prim.Box("Bunk", root, new Vector3(1f, 0.45f, 2.1f), BunkPos, new Color(0.3f, 0.24f, 0.18f));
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
        public override float StoveBurnS => Start1.On ? Start1.StoveBurnS : Ring1.Plain ? Ring1.PlainBurnS : Mathf.Max(1f, Knobs.Get("ring1_home_burn_s", 120f)); // BASE-0b
        public override int StoveCap => Mathf.Max(1, Knobs.GetI("ring1_home_fuel_cap", 20));
        public override float StoveReachM => Knobs.Get("ring1_home_reach_m", 3f);
        public override Vector3 HeatPos => origin == Tile ? Ring1.HomeHeatPos : Centre; // at the base: where R1 put the warmth
        public static HomeHeat Make(Vector2Int t)
        {
            var b = new HomeHeat { kind = BKind.Chest, origin = t, hpMax = Knobs.Get("ring1_home_break_s", 20f), heat = Knobs.Get("ring1_home_heat", 10f) };
            Grid.Register(b); I = b;
            b.Setup(Start1.On ? 0 : Knobs.GetI("ring1_home_fuel_start", 10)); // START-1: a made stove starts cold (feed it coal)
            if (Ring1.Plain && !Start1.On && t == Tile) b.SetFuelS(Ring1.StartFuelS); // BASE-0: the first heat source starts lit with seconds, not coals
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
        GameObject ember; Light lamp; Transform needle, glow, pool; Material glowMat, poolMat, emberMat; bool fire;
        static float K(string n, float d) => Knobs.Get("ring1_fire_light_" + n, d);
        // ART-IN-1: Art's model when ring1_art_base (and ring1_art_homeheat) is 1; else the grey box exactly as before
        public GameObject Art; Renderer[] artR; Material matLit, matOut; Quaternion needle0; bool shownLit;
        // the fuel read: whichever of Art's nodes the model has (the dial is going; v01c brings slots or a coal pile)
        public Transform[] Slots; public Transform Coal, CoalEmpty, CoalFull; Renderer[] slotR; Material slotOn, slotOff; Vector3 coal0, coalP0; MaterialPropertyBlock slotMpb;
        public static int SlotsLit(float fuelK, int n) => fuelK <= 0f ? 0 : Mathf.Clamp(Mathf.CeilToInt(fuelK * n - 1e-4f), 1, n);
        public ChimneySmoke Smoke; // ART-IN-2: the model's chimney column (null for the grey box)
        public FireGlow Glow; // WX-2: the halo seen through the fog (wx_fire_cue_on); model and grey box alike
        public Vector3 SmokeOff = Vector3.up * 1.4f; // where WeatherLights puffs the chimney smoke, in this view's space
        public Transform Needle => needle;
        protected override void Build()
        {
            Art = BaseArt.Make(BaseArt.HomeHeat, BaseArt.HomeHeatRes, "atlas_512", transform);
            if (Art) { BuildArt(); return; }
            Prim.Box("HomeHeat", transform, new Vector3(1.6f, 1.2f, 1.6f), Vector3.zero, new Color(0.32f, 0.31f, 0.3f));
            ember = Prim.Box("HomeHeatEmber", transform, new Vector3(0.7f, 0.15f, 0.7f), Vector3.up * 1.2f, new Color(1f, 0.45f, 0.1f), false);
            var r = ember.GetComponent<Renderer>();
            if (r && Application.isPlaying) { emberMat = r.material; emberMat.EnableKeyword("_EMISSION"); emberMat.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); }
            lamp = new GameObject("HomeHeatLight").AddComponent<Light>();
            lamp.transform.SetParent(transform, false); lamp.transform.localPosition = Vector3.up * 2f;
            lamp.type = LightType.Point; lamp.color = new Color(1f, 0.6f, 0.3f); lamp.range = Ring1.HomeWarmM * 1.5f; lamp.intensity = 2f;
            needle = Stove.MakeNeedle(transform, new Vector3(0f, 0.75f, -0.83f), 1.5f);
            Glow = FireGlow.Make(transform, transform.position + Vector3.up * 1.3f, () => H != null && H.Lit, () => H != null ? H.FuelK : 0f); // WX-2
            // BASE-0b (plain start only): the fire is the one warm thing in the dusk. A low warm point light that pools on the snow
            // (ring1_fire_light_m), flickers, dims as the fuel runs low and goes out with it; and a glow that reads from far off.
            fire = Ring1.Plain;
            if (!fire) return;
            lamp.transform.localPosition = Vector3.up * K("up_m", 1.5f); lamp.range = K("m", 8f); lamp.shadows = LightShadows.None;
            lamp.color = new Color(K("r", 1f), K("g", 0.55f), K("b", 0.22f));
            if (!Application.isPlaying) return;
            var sh = Resources.Load<Shader>("Ring1/Ring1FireGlow"); if (!sh) sh = Shader.Find("GrandEngine/FireGlow"); if (!sh) return; // under Resources, so a build has it
            glow = Spot("HomeHeatGlow", glowMat = new Material(sh));
            // the snow's own shader (Art's frost ground) takes the sun only, so no real light can pool on it: the pool is drawn, a soft
            // warm round on the snow as wide as the light reaches, in step with the light
            pool = Spot("HomeHeatPool", poolMat = new Material(sh));
            pool.localPosition = Vector3.up * 0.04f; pool.localRotation = Quaternion.Euler(90f, 0f, 0f); pool.localScale = Vector3.one * (2f * lamp.range);
        }
        void BuildArt()
        {
            string res = BaseArt.HomeHeatRes;
            matLit = BaseArt.Mat("homeheat_lit", res + "_atlas_512", res + "_emit_512", new Color(3f, 3f, 3f));
            matOut = BaseArt.Mat("homeheat_out", res + "_atlas_512_out", null);
            // the lit/out swap is for the body; the vent plate keeps its parts texture, the slots their own on/off
            artR = System.Array.FindAll(Art.GetComponentsInChildren<Renderer>(true), r => !(r is ParticleSystemRenderer) && !r.name.StartsWith("HH_Fuel_") && r.name != "HH_VentPlate");
            var plate = BaseArt.Node(Art.transform, "HH_VentPlate"); var matParts = BaseArt.Mat("homeheat_parts", res + "_parts_128", null);
            if (plate && matParts && plate.GetComponent<Renderer>()) plate.GetComponent<Renderer>().sharedMaterial = matParts;
            // the lit flag WeatherLights reads (an empty marker now: the glow is the model's emission mask)
            ember = new GameObject("HomeHeatEmber"); ember.transform.SetParent(transform, false);
            var em = BaseArt.Node(Art.transform, "HH_Ember"); if (em) ember.transform.position = em.position;
            var mouth = BaseArt.Node(Art.transform, "HH_FireMouth");
            lamp = new GameObject("HomeHeatLight").AddComponent<Light>();
            lamp.transform.SetParent(mouth ? mouth : transform, false);
            lamp.transform.position = mouth ? mouth.position + (mouth.position - new Vector3(transform.position.x, mouth.position.y, transform.position.z)).normalized * 0.3f : transform.position + Vector3.up * 2f;
            lamp.type = LightType.Point; lamp.color = new Color(1f, 0.6f, 0.3f); lamp.range = Ring1.HomeWarmM * 1.5f; lamp.intensity = 2f;
            var smoke = BaseArt.Node(Art.transform, "HH_Smoke"); if (smoke) SmokeOff = transform.InverseTransformPoint(smoke.position);
            if (smoke) Smoke = ChimneySmoke.Make(smoke, () => H != null && H.Lit, () => H != null ? H.FuelK : 0f); // ART-IN-2: always, weather or not
            Glow = FireGlow.Make(transform, mouth ? mouth.position : ember.transform.position, () => H != null && H.Lit, () => H != null ? H.FuelK : 0f); // WX-2: at the fire mouth
            FindFuel();
            shownLit = !H.Lit; // forces the first material set
        }
        // finds the fuel read on the model (called again by tests that add nodes): needle, HH_Fuel_1.., HH_Coal (+ anchors); none = no read
        public void FindFuel()
        {
            Slots = null; Coal = null;
            needle = BaseArt.Node(Art.transform, "HH_FuelNeedle"); if (needle) needle0 = needle.localRotation;
            var sl = new System.Collections.Generic.List<Transform>();
            for (int i = 1; ; i++) { var t = BaseArt.Node(Art.transform, "HH_Fuel_" + i); if (!t) break; sl.Add(t); }
            if (sl.Count > 0)
            {
                Slots = sl.ToArray(); slotR = new Renderer[Slots.Length]; slotMpb = new MaterialPropertyBlock();
                for (int i = 0; i < Slots.Length; i++) slotR[i] = Slots[i].GetComponent<Renderer>();
                                // v01c (Art): on = HH_Glow, off = HH_GlowOff; plain colours, no texture (the slot faces carry no atlas UVs we rely on)
                var sh = Shader.Find("Universal Render Pipeline/Lit");
                if (sh)
                {
                    slotOn = new Material(sh) { name = "ART1_HomeHeat_slot" }; slotOn.SetColor("_BaseColor", new Color(1f, 0.45f, 0.12f));
                    slotOn.EnableKeyword("_EMISSION"); slotOn.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); slotOn.SetFloat("_Metallic", 0f); slotOn.SetFloat("_Smoothness", 0.2f);
                    slotOff = new Material(sh) { name = "ART1_HomeHeat_slot_off" }; slotOff.SetColor("_BaseColor", new Color(0.07f, 0.06f, 0.055f)); slotOff.SetFloat("_Metallic", 0f); slotOff.SetFloat("_Smoothness", 0.2f);
                }
            }
            Coal = BaseArt.Node(Art.transform, "HH_Coal"); CoalEmpty = BaseArt.Node(Art.transform, "HH_CoalEmpty"); CoalFull = BaseArt.Node(Art.transform, "HH_CoalFull");
            if (Coal) { coal0 = Coal.localScale; coalP0 = Coal.localPosition; }
        }
        Transform Spot(string name, Material m)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = name; var col = q.GetComponent<Collider>(); if (col) Destroy(col);
            q.transform.SetParent(transform, false);
            var qr = q.GetComponent<Renderer>(); qr.sharedMaterial = m; qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; qr.receiveShadows = false;
            return q.transform;
        }
        void OnDestroy() { if (glowMat) Destroy(glowMat); if (poolMat) Destroy(poolMat); }
        protected override void Draw(float dt)
        {
            bool lit = H.Lit;
            if (ember.activeSelf != lit) ember.SetActive(lit);
            lamp.enabled = lit;
            if (Art)
            {
            // the needle turns about the dial's face (the model is Z-up inside: the face normal, world forward, is its -Y)
            float fk = H.FuelK;
            if (needle) needle.localRotation = needle0 * Quaternion.AngleAxis(Mathf.Lerp(80f, -80f, fk), Vector3.down);
            if (lit != shownLit && matLit && matOut) { shownLit = lit; var m = lit ? matLit : matOut; foreach (var r in artR) if (r) r.sharedMaterial = m; }
            if (Coal) BaseArt.Amount(Coal, coal0, coalP0, CoalEmpty, CoalFull, fk);
            if (Slots != null && slotOn)
            {
                // slots light bottom-up by the fuel share (HH_Fuel_1 = bottom); the last one pulses when it is the only one left
                int on = lit ? SlotsLit(fk, Slots.Length) : 0; // all dark when the fire is out
                for (int i = 0; i < Slots.Length; i++)
                {
                    var r = slotR[i]; if (!r) continue;
                    var m = i < on ? slotOn : slotOff; if (m && r.sharedMaterial != m) r.sharedMaterial = m;
                    if (i == 0 && on == 1)
                    {
                        float pulse = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(Time.realtimeSinceStartup * Knobs.Get("ring1_art_fuel_pulse_hz", 1.5f) * 2f * Mathf.PI));
                        r.GetPropertyBlock(slotMpb); slotMpb.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f) * pulse); r.SetPropertyBlock(slotMpb);
                    }
                    else if (r.HasPropertyBlock()) r.SetPropertyBlock(null);
                }
            }
                return;
            }
            Stove.DrawNeedle(needle, H.FuelK);
            if (!fire) return;
            float k = lit ? Ring1.FireK(H.FuelS) : 0f;
            float fl = 1f + (Mathf.PerlinNoise(Time.time * K("flicker_hz", 7f), 3.7f) - 0.5f) * 2f * K("flicker", 0.25f);
            lamp.intensity = K("power", 6f) * k * fl;
            if (emberMat) emberMat.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f) * (0.25f + 0.75f * k) * fl);
            if (!glow) return;
            var cam = Camera.main; bool show = lit && cam;
            if (glow.gameObject.activeSelf != show) { glow.gameObject.SetActive(show); pool.gameObject.SetActive(show); }
            if (!show) return;
            poolMat.SetColor("_Color", new Color(lamp.color.r, lamp.color.g, lamp.color.b, K("pool", 0.45f) * k * fl * Mathf.Clamp01((K("pool_far_m", 60f) - (cam.transform.position - transform.position).magnitude) / 15f)));
            // it faces the camera, a little toward it (so the stove's own box does not cut it); past ring1_fire_light_glow_grow_m it
            // grows with the distance (a steady dot on the screen) and it is gone by ring1_fire_light_glow_far_m
            var mid = transform.position + Vector3.up * 1.3f; var to = cam.transform.position - mid; float d = to.magnitude;
            if (d < 0.01f) return;
            float far = Mathf.Max(1f, K("glow_far_m", 90f)), grow = Mathf.Max(1f, K("glow_grow_m", 20f));
            glow.position = mid + to / d * Mathf.Min(1.3f, d * 0.5f); glow.rotation = Quaternion.LookRotation(-to, Vector3.up);
            glow.localScale = Vector3.one * (K("glow_m", 3f) * Mathf.Max(1f, d / grow) * (0.7f + 0.3f * k));
            float a = K("glow", 0.9f) * k * fl * Mathf.Lerp(K("glow_near", 0.35f), 1f, Mathf.Clamp01(d / grow)) * Mathf.Clamp01((far - d) / (far * 0.25f));
            glowMat.SetColor("_Color", new Color(lamp.color.r, lamp.color.g, lamp.color.b, a));
        }
    }
}
