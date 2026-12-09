using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // GATHER-1 (director 12-09): the campfire, behind ring1_campfire_on (0). A HAND recipe (3 wood, recipes.csv "campfire").
    //   A pocket building like the field burner: placed through the Builder anywhere outside, no mast and no build circle needed,
    //   and it gives NO build circle. Burns wood only: holds ring1_campfire_cap (4), ring1_campfire_burn_s (90) a wood,
    //   ring1_campfire_storm_k (2) times as fast in a blizzard. At 0 it goes out and leaves a cold ash ring; adding wood (stand by
    //   it with wood in the sack, or drop it in) lights it again, no hold. While lit it is a point in the one heat field with a
    //   ring1_campfire_warm_m (4) warm circle (shown by the warm ring). A tinned ration can be eaten at it (Gather.Eat).
    public class Campfire : Stove
    {
        public static readonly List<Campfire> Fires = new List<Campfire>();
        public static bool On => Ring1.On && (Knobs.GetI("ring1_campfire_on", 0) == 1 || Start1.On); // START-1 implies it
        public static float WarmM => Mathf.Max(0.5f, Knobs.Get("ring1_campfire_warm_m", 4f));
        public static float BurnS => Mathf.Max(1f, Knobs.Get("ring1_campfire_burn_s", 90f));
        public static int Cap => Mathf.Max(1, Knobs.GetI("ring1_campfire_cap", 4));
        public static float StormK => Mathf.Max(1f, Knobs.Get("ring1_campfire_storm_k", 2f));
        public const string PointNameC = "campfire";
        public override string PointName => PointNameC;
        public override float StoveWarmM => WarmM * ShowK(FuelK); // ZERO-1 polish 1: the warm circle shrinks as it burns down (ring1_fire_shrink)
        // ZERO-1 polish 1 (ring1_fire_shrink, ships 0, on under ring1_fire_only): the fire shows its time by itself: warmth reach, light, flame and
        // ember follow the fuel share (sqrt, so it holds up long and falls fast at the end); ring1_fire_shrink_min is the share left at the last ember
        static readonly KnobF kShrink = new KnobF("ring1_fire_shrink", 0f), kShrinkMin = new KnobF("ring1_fire_shrink_min", 0.35f);
        public static bool Shrinks => kShrink.I == 1;
        public static float ShowK(float fuelK) => !Shrinks ? 1f : Mathf.Lerp(Mathf.Clamp01(kShrinkMin.V), 1f, Mathf.Sqrt(Mathf.Clamp01(fuelK)));
        public override float StoveBurnS => BurnS;
        public override int StoveCap => Cap;
        public override float StoveReachM => FieldBurner.ReachM;
        public override OreType FuelItem => OreType.Wood;
        public override bool Burns(OreType t) => t == OreType.Wood;
        protected override float FuelRate => Weather.FuelMult > 1.001f ? StormK : 1f; // a blizzard eats it twice as fast
        protected override bool StaysOut => false; // new wood lights it again

        public static Campfire Make(Vector2Int tile)
        {
            var b = new Campfire { kind = BKind.Chest, origin = tile, dir = 0, heat = Knobs.Get("ring1_campfire_heat", 6f) };
            Grid.Register(b);
            All.Add(b); Fires.Add(b);
            b.Setup(0);
            Views.Spawn<CampfireView>(b, "Campfire", Grid.ToWorld(tile));
            Telemetry.Log("campfire_place", "x", tile.x, "z", tile.y);
            return b;
        }
        protected internal override void Removed() { Fires.Remove(this); base.Removed(); }
        public override bool AltInfo(out string name, out int n, out int cap) { name = "campfire"; n = Coal; cap = Limit; return true; }
        public static void Reset() => Fires.Clear();

        // START-1b: what aiming at a campfire says (feeding it is the E line, Ring1Take: "E: Feed"; no window, it is not a chest)
        public const string OutText = "Fire out. Feed it wood", BurningText = "Fire: burning";
        public static string AimHint(Campfire f) => f.Lit ? BurningText : OutText;

        public static Campfire Nearest(Vector3 p, float slack = 0f)
        {
            Campfire best = null; float bd = (FieldBurner.ReachM + slack) * (FieldBurner.ReachM + slack);
            foreach (var b in Fires) { var v = b.Centre - p; v.y = 0f; if (!b.wrecked && v.sqrMagnitude <= bd) { bd = v.sqrMagnitude; best = b; } }
            return best;
        }
    }

    // grey box: a ring of stones, a few logs, a flame and its light while lit; a dark ash disc that stays when it is out
    public class CampfireView : View
    {
        Campfire F => (Campfire)b;
        GameObject flame, logs; Light glow;
        // IMPORT-1: Art's campfire (ring1_art_props): lit = flame + ember emission ring1_prop_ember_lit (3); low (lit, fuel share under
        // ring1_prop_fire_low_k) = no flame, ember ring1_prop_ember_low (1); out = ember 0, the charred logs stay
        GameObject art; ParticleSystem artFlame; Renderer ember; MaterialPropertyBlock mpb; int artState = -1;
        protected override void Build()
        {
            art = PropArt.Make(PropArt.Campfire, "CampfireA", transform);
            if (art) { BuildArt(); return; }
            var stone = new Color(0.36f, 0.35f, 0.34f);
            Prim.Shape(PrimitiveType.Cylinder, "Ash", transform, new Vector3(0.9f, 0.01f, 0.9f), new Vector3(0f, 0.02f, 0f), new Color(0.12f, 0.11f, 0.1f), false);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                Prim.Box("Stone", transform, new Vector3(0.18f, 0.14f, 0.16f), new Vector3(Mathf.Cos(a) * 0.48f, 0.07f, Mathf.Sin(a) * 0.48f), stone, false);
            }
            logs = new GameObject("Logs"); logs.transform.SetParent(transform, false);
            for (int i = 0; i < 3; i++)
            {
                var l = Prim.Box("Log", logs.transform, new Vector3(0.55f, 0.08f, 0.08f), new Vector3(0f, 0.08f + 0.03f * i, 0f), new Color(0.25f, 0.17f, 0.1f), false);
                l.transform.localRotation = Quaternion.Euler(0f, i * 60f, 0f);
            }
            flame = Prim.Box("Flame", transform, new Vector3(0.25f, 0.35f, 0.25f), new Vector3(0f, 0.3f, 0f), new Color(1f, 0.5f, 0.15f), false);
            var r = flame.GetComponent<Renderer>();
            if (r && Application.isPlaying) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(4f, 1.6f, 0.3f)); }
            glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = Vector3.up * 1.2f;
            glow.type = LightType.Point; glow.color = new Color(1f, 0.55f, 0.25f); glow.range = Campfire.WarmM * 1.5f; glow.intensity = 1.8f;
            FireGlow.Make(transform, transform.position + Vector3.up * 0.5f, () => F != null && F.Lit, () => F != null ? F.FuelK : 0f); // WX-2 (Coder 3): the halo through the fog, behind wx_fire_cue_on
        }
        void BuildArt()
        {
            PropArt.Face(art, "CAMP_Feed", -1f);
            var fl = BaseArt.Node(art.transform, "CAMP_Flame"); var at = fl ? transform.InverseTransformPoint(fl.position) : new Vector3(0f, 0.22f, 0f);
            artFlame = PropArt.Flame(transform, at, 0.32f);
            var e = BaseArt.Node(art.transform, "CAMP_Ember"); ember = e ? e.GetComponent<Renderer>() : null;
            if (ember)
            {
                var m = BaseArt.Mat("Props/CampfireA/CAMP_Ember", "Props/CampfireA/CAMP_Ember_albedo_64", "Props/CampfireA/CAMP_Ember_emit_64", new Color(1f, 0.45f, 0.15f));
                if (m) ember.sharedMaterial = m; mpb = new MaterialPropertyBlock();
            }
            glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = at + Vector3.up * 1f;
            glow.type = LightType.Point; glow.color = new Color(1f, 0.55f, 0.25f); glow.range = Campfire.WarmM * 1.5f; glow.intensity = 1.8f;
            FireGlow.Make(transform, transform.position + Vector3.up * 0.5f, () => F != null && F.Lit, () => F != null ? F.FuelK : 0f);
        }
        void DrawArt()
        {
            bool lit = F.Lit; int st = !lit ? 0 : F.FuelK < Knobs.Get("ring1_prop_fire_low_k", 0.2f) ? 1 : 2; // out, low, lit
            if (st != artState)
            {
                artState = st;
                if (st == 2) artFlame.Play(); else artFlame.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                if (ember && mpb != null)
                {
                    float k = st == 2 ? Knobs.Get("ring1_prop_ember_lit", 3f) : st == 1 ? Knobs.Get("ring1_prop_ember_low", 1f) : 0f;
                    ember.GetPropertyBlock(mpb); mpb.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.15f) * k); ember.SetPropertyBlock(mpb);
                }
            }
            glow.enabled = lit;
            if (lit) { float k = 1f + 0.15f * Mathf.Sin(Time.time * 11f) + 0.1f * Mathf.Sin(Time.time * 23f); glow.intensity = (st == 2 ? 1.8f : 0.7f) * k; }
            if (Campfire.Shrinks) ShowTime(lit); // ZERO-1 polish 1
        }
        protected override void Draw(float dt)
        {
            if (art) { DrawArt(); return; }
            bool lit = F.Lit;
            if (flame.activeSelf != lit) flame.SetActive(lit);
            if (logs.activeSelf != (lit || F.Coal > 0)) logs.SetActive(lit || F.Coal > 0);
            glow.enabled = lit;
            if (lit) { float k = 1f + 0.15f * Mathf.Sin(Time.time * 11f) + 0.1f * Mathf.Sin(Time.time * 23f); glow.intensity = 1.8f * k; flame.transform.localScale = new Vector3(0.25f, 0.35f * k, 0.25f); }
            if (Campfire.Shrinks) ShowTime(lit); // ZERO-1 polish 1
        }
        // ZERO-1 polish 1: no meter: the light's reach and strength, the flame's size and the ember's glow all follow the fuel left
        void ShowTime(bool lit)
        {
            float sk = Campfire.ShowK(F.FuelK); // 1 = full .. shrink_min at the last ember
            glow.range = F.StoveWarmM * 1.5f; if (lit) glow.intensity *= sk;
            if (flame) flame.transform.localScale = Vector3.Scale(flame.transform.localScale, new Vector3(sk, sk, sk));
            if (artFlame) { var m = artFlame.main; m.startSizeMultiplier = 0.32f * sk; var em = artFlame.emission; em.rateOverTimeMultiplier = Knobs.Get("ring1_prop_flame_rate", 28f) * sk * sk; }
            if (ember && mpb != null && lit) { ember.GetPropertyBlock(mpb); mpb.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.15f) * Knobs.Get("ring1_prop_ember_lit", 3f) * Mathf.Max(0.3f, sk)); ember.SetPropertyBlock(mpb); }
        }
    }
}
