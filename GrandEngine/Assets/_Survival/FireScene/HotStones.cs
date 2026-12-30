using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // HEAT-1 step 2: the cobbles round a fire take its heat, keep it, and give it back (switch fire.hot_stones, off; it needs fire.rocks
    // on, which finds the cobbles). Each cobble's temperature follows HeatRule from the rock row of Tables/materials.csv: it takes heat
    // from the strongest wood group by (edge / distance)^2 of the group's own temperature (wood's fire_low..fire_high moved by its kW),
    // and loses it to the air. It gives back what it loses as felt warmth by the wood's own law (feltCPerKw / d^2 per kW, 1/d^2 past 0.5 m).
    // Kept sparse: only a cobble warmer than the air by more than keepC has a number. Off: nothing here runs, the warmth is the wood's alone.
    // Gaps named on the page: a cobble keeps its number only while it lies (in the pack it is a bare id, no state yet); a fire he has
    // left does not charge its cobbles (step 3, from WoodFireAway's DiesAt).
    public sealed class HotStonesSettings
    {
        public float edgeM = 0.15f;      // past the wood group's own radius, a cobble this close touches its flames, m
        public float kwAtHigh = 30f;     // a wood fire of this kW burns at the row's fire_high (stand-in: well above his normal fire, to be measured)
        public float keepC = 0.5f;       // a cobble within this of the air forgets its number, C
        public float stoneKg = 2f;       // when the thing gives no weight, kg (things.csv cobble)
    }

    public static class HotStones
    {
        /// <summary>The switch fire.hot_stones (my-switches.csv), off by default</summary>
        public static bool On;
        public static readonly HotStonesSettings S = new HotStonesSettings();
        struct Kept { public float C, S, Kg; public Vector3 At; }
        static readonly Dictionary<object, Kept> kept = new Dictionary<object, Kept>();
        static readonly List<object> drop = new List<object>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Forget(); }
        /// <summary>Drops every kept number (a new world, a load, a test)</summary>
        public static void Forget() { kept.Clear(); drop.Clear(); }

        /// <summary>A cobble's temperature now, C (the air when it has no number)</summary>
        public static float C(object thing, float airC) => thing != null && kept.TryGetValue(thing, out var k) ? k.C : airC;
        public static int Warm => kept.Count;

        /// <summary>The fire's temperature for a wood group's kW: wood's row range, moved by its output</summary>
        public static float WoodFireC(float kw) => HeatRule.FireC(kw, HeatRule.At("wood", "fire_low", 600f), HeatRule.At("wood", "fire_high", 900f), S.kwAtHigh);

        /// <summary>The strongest heat a point takes from the fire: its source C and the share it sees</summary>
        public static void Source(WoodFire w, Vector3 at, out float sourceC, out float exposure)
        {
            sourceC = 0f; exposure = 0f; if (w == null) return; float best = 0f;
            foreach (var g in w.Groups)
            {
                float kw = Mathf.Max(0f, g.Kw - g.CarriedKw); if (kw <= 0f || g.Held) continue;
                var d = at - g.At; float e = HeatRule.Exposure(new Vector2(d.x, d.z).magnitude, g.Radius + S.edgeM), c = WoodFireC(kw);
                if (e * c > best) { best = e * c; sourceC = c; exposure = e; }
            }
        }

        /// <summary>WoodFireRig.Update: step every cobble near him from its last step to now</summary>
        public static void Tend(WoodFire w, IReadOnlyList<FireRocks.Stone> stones, float airC, float nowS)
        {
            if (!On || stones == null) return;
            var rock = HeatRule.Of("rock"); if (!rock.Known) return;
            foreach (var s in stones)
            {
                if (s.Thing == null) continue;
                float kg = s.Kg > 0f ? s.Kg : S.stoneKg;
                bool had = kept.TryGetValue(s.Thing, out var k);
                if (!had) k = new Kept { C = airC, S = nowS };
                Source(w, s.At, out float src, out float exp);
                float c = HeatRule.Step(k.C, rock, kg, src, exp, airC, Mathf.Max(0f, nowS - k.S));
                if (Mathf.Abs(c - airC) <= S.keepC && exp <= 0f) { if (had) kept.Remove(s.Thing); continue; }
                kept[s.Thing] = new Kept { C = c, S = nowS, Kg = kg, At = s.At };
            }
            // a cobble no longer near (taken, or he walked off): it is forgotten when it has cooled; one taken into the pack loses its number
            drop.Clear();
            foreach (var kv in kept)
            {
                bool near = false; foreach (var s in stones) if (ReferenceEquals(s.Thing, kv.Key)) { near = true; break; }
                if (near) continue;
                var k = kv.Value; float c = HeatRule.Step(k.C, rock, k.Kg, 0f, 0f, airC, Mathf.Max(0f, nowS - k.S));
                if (c - airC <= S.keepC || kv.Key is Object o && !o) drop.Add(kv.Key);
            }
            foreach (var t in drop) kept.Remove(t);
        }

        /// <summary>The warmth the warm cobbles give at a point, C added to what the body feels: what each loses to the air, as heat by the
        /// wood's own law. Off: 0</summary>
        public static float FeltC(Vector3 at, float airC, float feltCPerKw)
        {
            if (!On || kept.Count == 0) return 0f;
            var rock = HeatRule.Of("rock"); if (!rock.Known) return 0f;
            float h = 0f;
            foreach (var k in kept.Values)
            {
                float kw = Mathf.Max(0f, k.C - airC) * rock.LosesWm2K * HeatRule.AreaM2(k.Kg, rock.KgM3) * 0.001f;
                float d = Mathf.Max(0.5f, Vector3.Distance(at, k.At));
                h += feltCPerKw * kw / (d * d);
            }
            return h;
        }
    }
}
