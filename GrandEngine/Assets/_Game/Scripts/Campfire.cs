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
        public override float StoveWarmM => WarmM;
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
        protected override void Build()
        {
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
        protected override void Draw(float dt)
        {
            bool lit = F.Lit;
            if (flame.activeSelf != lit) flame.SetActive(lit);
            if (logs.activeSelf != (lit || F.Coal > 0)) logs.SetActive(lit || F.Coal > 0);
            glow.enabled = lit;
            if (lit) { float k = 1f + 0.15f * Mathf.Sin(Time.time * 11f) + 0.1f * Mathf.Sin(Time.time * 23f); glow.intensity = 1.8f * k; flame.transform.localScale = new Vector3(0.25f, 0.35f * k, 0.25f); }
        }
    }
}
