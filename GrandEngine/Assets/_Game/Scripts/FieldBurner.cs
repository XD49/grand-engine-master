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
    public class FieldBurner : Stove
    {
        public static readonly List<FieldBurner> Burners = new List<FieldBurner>();
        public static float WarmM => Knobs.Get("ring1_burner_warm_m", 8f);
        public static float ReachM => Knobs.Get("ring1_burner_reach_m", 2.5f);
        public static float BurnS => Mathf.Max(1f, Knobs.Get("ring1_burner_burn_s", 120f));
        public static int FuelCap => Mathf.Max(1, Knobs.GetI("ring1_burner_fuel_cap", 5));
        public const string PointNameC = "burner";
        public override string PointName => PointNameC;
        public override float StoveWarmM => WarmM;
        public override float StoveBurnS => BurnS;
        public override int StoveCap => FuelCap;
        public override float StoveReachM => ReachM;

        public static FieldBurner Make(Vector2Int tile)
        {
            var b = new FieldBurner { kind = BKind.Chest, origin = tile, dir = 0, heat = Knobs.Get("ring1_burner_heat", 10f) };
            Grid.Register(b);
            All.Add(b); Burners.Add(b);
            b.Setup(0);
            Views.Spawn<FieldBurnerView>(b, "FieldBurner", Grid.ToWorld(tile));
            Telemetry.Log("burner_place", "x", tile.x, "z", tile.y);
            return b;
        }
        protected internal override void Removed() { Burners.Remove(this); base.Removed(); }

        public override bool AltInfo(out string name, out int n, out int cap) { name = "field burner"; n = Coal; cap = Limit; return true; }

        // N pressed: next to a burner it switches it; else a burner item in the pockets is set down on `tile`
        public static FieldBurner Press(Engineer en, Vector2Int tile)
        {
            if (!Ring1.On || !en || en.Dead) return null;
            var near = Nearest(en.transform.position);
            if (near != null) { near.Switch(!near.on); return near; }
            if (SetDown.On) return null; // PLAY-2 item 2: N is the switch only; it goes down through the Builder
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

        public static void SyncHeat() => SyncHeat(PointNameC);
        public static void Reset() { Burners.Clear(); Stoves.Clear(); }

        // R11: the hint for whichever stove you stand by (the field burner or the home heat source)
        public static string HintFor(Engineer en)
        {
            if (!Ring1.On || !en) return null;
            var s = NearestStove(en.transform.position);
            if (s != null)
            {
                s.AltInfo(out var name, out _, out _);
                if (HudLean.On) // START-1b: short under the lean HUD, and never "0/20" while it burns (that read as empty)
                {
                    string nm = s is HomeHeat ? "Stove" : s is Campfire ? "Fire" : char.ToUpper(name[0]) + name.Substring(1);
                    return s.Lit ? nm + ": burning" : s.on ? $"{nm}: no {(s.FuelItem == OreType.Wood ? "wood" : "coal")}" : nm + ": off";
                }
                string state = s.Lit ? "burning" : s.on ? "no coal" : "off";
                string key = s is FieldBurner ? $"   N: switch {(s.on ? "off" : "on")}" : "";
                return $"{char.ToUpper(name[0])}{name.Substring(1)}: {state}, {s.Coal}/{s.Limit} {(s.FuelItem == OreType.Wood ? "wood" : "coal")}{key}";
            }
            if (SetDown.On) return null; // PLAY-2 item 2: the build bar shows it; in hand, its ghost talks
            return en.CountOf(OreType.FieldBurner) > 0 ? "N: set down the field burner" : en.CountOf(OreType.FieldMast) > 0 ? "N: set down the field mast" : null; // R13
        }
    }

    // grey box: a squat iron drum on legs, an ember on top while lit, a fuel needle on a small dial at the front
    public class FieldBurnerView : View
    {
        FieldBurner F => (FieldBurner)b;
        GameObject ember; Transform needle; Light glow;
        GameObject art; ParticleSystem artFlame; // IMPORT-1: Art's burner; lit = a flame + light at BURN_Fire, out = none (no dial on the model)
        protected override void Build()
        {
            art = PropArt.Make(PropArt.Burner, "FieldBurnerA", transform);
            if (art)
            {
                PropArt.Face(art, "BURN_Feed", -1f); PropArt.Blocker(art);
                var fi = BaseArt.Node(art.transform, "BURN_Fire"); var at = fi ? transform.InverseTransformPoint(fi.position) : new Vector3(0f, 0.3f, 0f);
                ember = Prim.Box("Ember", transform, new Vector3(0.3f, 0.06f, 0.3f), at - Vector3.up * 0.12f, new Color(1f, 0.45f, 0.1f), false);
                var er = ember.GetComponent<Renderer>();
                if (er && Application.isPlaying) { er.material.EnableKeyword("_EMISSION"); er.material.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); }
                artFlame = PropArt.Flame(transform, at, 0.22f);
                glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = at + Vector3.up * 0.9f;
                glow.type = LightType.Point; glow.color = new Color(1f, 0.6f, 0.3f); glow.range = FieldBurner.WarmM * 1.2f; glow.intensity = 1.5f;
                return;
            }
            var iron = new Color(0.3f, 0.3f, 0.32f);
            Prim.Box("Drum", transform, new Vector3(0.8f, 0.7f, 0.8f), new Vector3(0f, 0.5f, 0f), iron);
            for (int i = 0; i < 4; i++) Prim.Box("Leg", transform, new Vector3(0.08f, 0.2f, 0.08f), new Vector3(i % 2 == 0 ? -0.3f : 0.3f, 0.1f, i < 2 ? -0.3f : 0.3f), iron, false);
            ember = Prim.Box("Ember", transform, new Vector3(0.5f, 0.08f, 0.5f), new Vector3(0f, 0.88f, 0f), new Color(1f, 0.45f, 0.1f), false);
            var r = ember.GetComponent<Renderer>();
            if (r && Application.isPlaying) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(3f, 1.2f, 0.25f)); }
            needle = Stove.MakeNeedle(transform, new Vector3(0f, 0.45f, -0.44f));
            glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = Vector3.up * 1.5f;
            glow.type = LightType.Point; glow.color = new Color(1f, 0.6f, 0.3f); glow.range = FieldBurner.WarmM * 1.2f; glow.intensity = 1.5f;
        }
        protected override void Draw(float dt)
        {
            bool lit = F.Lit;
            if (ember.activeSelf != lit) ember.SetActive(lit);
            glow.enabled = lit;
            if (art) { if (lit != artFlame.isEmitting) { if (lit) artFlame.Play(); else artFlame.Stop(true, ParticleSystemStopBehavior.StopEmitting); } return; }
            Stove.DrawNeedle(needle, F.FuelK); // left = empty, right = full
        }
    }

    // the N key: set down a burner in front of you, or switch the one you stand by (read in the view, like the sledge's L)
    public class FieldBurnerKey : MonoBehaviour
    {
        public static FieldBurnerKey Make(Transform parent)
        {
            var g = new GameObject("FieldBurnerKey"); g.transform.SetParent(parent, false);
            Stove.Fed = () => Sfx.Klink(0.75f, false);
            return g.AddComponent<FieldBurnerKey>();
        }
        void Update()
        {
            var en = Engineer.I;
            if (!Ring1.On || !en || en.Dead || !In.Down(K.Burner)) return;
            float yaw = IsoCamera.I ? IsoCamera.I.Yaw : 0f;
            var tile = Grid.ToTile(en.transform.position + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 2f);
            if (FieldBurner.Press(en, tile) != null || FieldMast.Press(en, tile) != null) Sfx.Klink(0.9f, false); // R13: else a mast
        }
    }
}
