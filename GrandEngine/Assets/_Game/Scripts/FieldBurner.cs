using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R5: the field burner (mechanics sheet section 6, Valheim campfire). Behind ring1_on.
    //   A building the player sets down (N with an OreType.FieldBurner item) in the open. While it is on and has fuel it is a point
    //   in the ONE shared heat field (Heat.Points, radius ring1_burner_warm_m 8, heat number `heat` = ring1_burner_heat 10), so
    //   the warmth meter refills by it with no new code and the visits (R6) read its heat off the field, not off its kind.
    //   Fuel: coal. Standing within ring1_burner_reach_m feeds it one sack coal every ring1_burner_feed_s, up to
    //   ring1_burner_fuel_cap. A belt can feed it coal too (it is a Chest that takes coal only). It burns one coal every
    //   ring1_burner_burn_s (120). N next to it switches it on and off. Off or empty = no heat.
    public class FieldBurner : Chest
    {
        public static readonly List<FieldBurner> Burners = new List<FieldBurner>();
        public static float WarmM => Knobs.Get("ring1_burner_warm_m", 8f);
        public static float ReachM => Knobs.Get("ring1_burner_reach_m", 2.5f);
        public static float BurnS => Mathf.Max(1f, Knobs.Get("ring1_burner_burn_s", 120f));
        public static int FuelCap => Mathf.Max(1, Knobs.GetI("ring1_burner_fuel_cap", 5));

        public bool on = true;
        public float burnLeft;   // seconds left on the coal that is burning now
        public float heat;       // the heat number it gives off while lit (R6 reads it off Heat.Points)
        float feedT;

        public bool Lit => on && !wrecked && burnLeft > 0f;
        public int Coal => items.Count;
        public float FuelK => Mathf.Clamp01((Coal * BurnS + burnLeft) / ((FuelCap + 1) * BurnS)); // the needle

        public static FieldBurner Make(Vector2Int tile)
        {
            var b = new FieldBurner { kind = BKind.Chest, origin = tile, dir = 0, heat = Knobs.Get("ring1_burner_heat", 10f) };
            b.Limit = FuelCap;
            Grid.Register(b);
            All.Add(b); Burners.Add(b);
            Views.Spawn<FieldBurnerView>(b, "FieldBurner", Grid.ToWorld(tile));
            Telemetry.Log("burner_place", "x", tile.x, "z", tile.y);
            return b;
        }
        protected internal override void Removed() { base.Removed(); Burners.Remove(this); SyncHeat(); }
        public override void OnWreck() { SyncHeat(); }

        public override bool AltInfo(out string name, out int n, out int cap) { name = "field burner"; n = Coal; cap = Limit; return true; }
        public override bool CanTake(OreType t, Vector2Int from) => t == OreType.Coal && base.CanTake(t, from);

        // N pressed: next to a burner it switches it; else a burner item in the pockets is set down on `tile`
        public static FieldBurner Press(Engineer en, Vector2Int tile)
        {
            if (!Ring1.On || !en || en.Dead) return null;
            var near = Nearest(en.transform.position);
            if (near != null) { near.Switch(!near.on); return near; }
            int i = en.carry.LastIndexOf(OreType.FieldBurner);
            if (i < 0 || Grid.At(tile) != null) return null;
            en.RemoveAt(i);
            return Make(tile);
        }

        public static FieldBurner Nearest(Vector3 p)
        {
            FieldBurner best = null; float bd = ReachM * ReachM;
            foreach (var b in Burners) { var v = b.Centre - p; v.y = 0f; if (!b.wrecked && v.sqrMagnitude <= bd) { bd = v.sqrMagnitude; best = b; } }
            return best;
        }

        public void Switch(bool to)
        {
            on = to; Touch(); SyncHeat();
            Telemetry.Log("burner_switch", "on", on ? 1 : 0, "coal", Coal);
        }

        bool shownLit; // what the heat field last heard
        public override void Tick(float dt)
        {
            if (!wrecked && on)
            {
                if (burnLeft <= 0f && Coal > 0) { TakeAt(Coal - 1); burnLeft = BurnS; }
                if (burnLeft > 0f) { burnLeft -= dt; if (burnLeft <= 0f && Coal > 0) { TakeAt(Coal - 1); burnLeft += BurnS; } }
            }
            if (shownLit != Lit) { shownLit = Lit; SyncHeat(); }
            if (!Lit) Sleep(); // off, wrecked or empty: cold, asleep until coal, a switch or a repair wakes it
        }

        // the burners' points in the shared heat field: dropped and re-added whenever one is lit or goes out
        public const string PointName = "burner";
        public static void SyncHeat()
        {
            Heat.Points.RemoveAll(p => p.name == PointName);
            foreach (var b in Burners)
                if (b.Lit && b.Alive) Heat.Points.Add(new Heat.Point { pos = b.Centre, r = WarmM, heat = b.heat, name = PointName });
        }
        public static void Reset() { Burners.Clear(); }

        // standing by a burner feeds it coal from the sack (Sack.Step calls this)
        public static void StepSack(Engineer en, float dt)
        {
            var b = Nearest(en.transform.position);
            if (b == null) return;
            if (b.Coal >= b.Limit || en.CountOf(OreType.Coal) == 0) { b.feedT = 0f; return; }
            b.feedT += dt;
            if (b.feedT < Knobs.Get("ring1_burner_feed_s", 0.5f)) return;
            b.feedT = 0f;
            en.RemoveAt(en.carry.LastIndexOf(OreType.Coal));
            b.Take(OreType.Coal, b.origin);
            Fed?.Invoke();
        }
        public static System.Action Fed; // the view: a sound

        public static string HintFor(Engineer en)
        {
            if (!Ring1.On || !en) return null;
            var b = Nearest(en.transform.position);
            if (b != null) return $"Field burner: {(b.Lit ? "burning" : b.on ? "no coal" : "off")}, {b.Coal}/{b.Limit} coal   N: switch {(b.on ? "off" : "on")}";
            return en.CountOf(OreType.FieldBurner) > 0 ? "N: set down the field burner" : null;
        }
    }

    // grey box: a squat iron drum on legs, an ember on top while lit, a fuel needle on a small dial at the front
    public class FieldBurnerView : View
    {
        FieldBurner F => (FieldBurner)b;
        GameObject ember; Transform needle; Light glow;
        protected override void Build()
        {
            var iron = new Color(0.3f, 0.3f, 0.32f);
            Prim.Box("Drum", transform, new Vector3(0.8f, 0.7f, 0.8f), new Vector3(0f, 0.5f, 0f), iron);
            for (int i = 0; i < 4; i++) Prim.Box("Leg", transform, new Vector3(0.08f, 0.2f, 0.08f), new Vector3(i % 2 == 0 ? -0.3f : 0.3f, 0.1f, i < 2 ? -0.3f : 0.3f), iron, false);
            ember = Prim.Box("Ember", transform, new Vector3(0.5f, 0.08f, 0.5f), new Vector3(0f, 0.88f, 0f), new Color(1f, 0.45f, 0.1f), false);
            var r = ember.GetComponent<Renderer>();
            if (r && Application.isPlaying) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); }
            Prim.Box("Dial", transform, new Vector3(0.4f, 0.25f, 0.03f), new Vector3(0f, 0.55f, -0.42f), new Color(0.85f, 0.82f, 0.7f), false);
            var pivot = new GameObject("NeedlePivot").transform; pivot.SetParent(transform, false); pivot.localPosition = new Vector3(0f, 0.45f, -0.44f);
            Prim.Box("Needle", pivot, new Vector3(0.025f, 0.18f, 0.02f), new Vector3(0f, 0.09f, 0f), new Color(0.8f, 0.1f, 0.05f), false);
            needle = pivot;
            glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = Vector3.up * 1.5f;
            glow.type = LightType.Point; glow.color = new Color(1f, 0.6f, 0.3f); glow.range = FieldBurner.WarmM * 1.2f; glow.intensity = 1.5f;
        }
        protected override void Draw(float dt)
        {
            bool lit = F.Lit;
            if (ember.activeSelf != lit) ember.SetActive(lit);
            glow.enabled = lit;
            needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(80f, -80f, F.FuelK)); // left = empty, right = full
        }
    }

    // the N key: set down a burner in front of you, or switch the one you stand by (read in the view, like the sledge's L)
    public class FieldBurnerKey : MonoBehaviour
    {
        public static FieldBurnerKey Make(Transform parent)
        {
            var g = new GameObject("FieldBurnerKey"); g.transform.SetParent(parent, false);
            FieldBurner.Fed = () => Sfx.Klink(0.75f, false);
            return g.AddComponent<FieldBurnerKey>();
        }
        void Update()
        {
            var en = Engineer.I;
            if (!Ring1.On || !en || en.Dead || !In.Down(K.Burner)) return;
            float yaw = IsoCamera.I ? IsoCamera.I.Yaw : 0f;
            var tile = Grid.ToTile(en.transform.position + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 2f);
            if (FieldBurner.Press(en, tile) != null) Sfx.Klink(0.9f, false);
        }
    }
}
