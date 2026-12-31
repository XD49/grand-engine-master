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
    // Step 3 (away): when a burning fire's page leaves the window, the cobbles it was charging go on taking its heat, as it was then,
    // until the fire dies (WoodFireAway's DiesAt, game time), then cool; they are found again by their thing's key when the page is back.
    // Gaps named on the page: a cobble keeps its number only while it lies (in the pack it is a bare id, no state yet: taken, it cools);
    // a cobble whose page leaves without its fire's page (the fire across a page border) only cools.
    public sealed class HotStonesSettings
    {
        public float edgeM = 0.15f;      // past the wood group's own radius, a cobble this close touches its flames, m
        public float kwAtHigh = 30f;     // a wood fire of this kW burns at the row's fire_high (above his fires as measured 12-30: small 4.7 kW, big 26.1 kW)
        public float keepC = 0.5f;       // a cobble within this of the air forgets its number, C
        public float stoneKg = 2f;       // when the thing gives no weight, kg (things.csv cobble)
        public float fireSameM = 0.5f;   // a frozen fire this close to the group a cobble last took heat from is that fire, m
        // HOT-STONES-SPEED-1 (Coder 5's measure 31 Dec: about 3 ms a frame while he walks): the cobbles are stepped this often with the whole
        // time since (the step is exact for any length, so a stone heats and cools as before). A fire's heat reaches as far as it can warm a
        // cobble more than keepC over the air (ReachM: it follows edgeM, the rock row and keepC by itself); past it a cobble takes none
        public float stepS = 0.25f;      // s between steps
    }

    public static class HotStones
    {
        /// <summary>The switch fire.hot_stones (my-switches.csv), off by default</summary>
        public static bool On;
        public static readonly HotStonesSettings S = new HotStonesSettings();
        // C now and when (game s); its weight and place; the source it last took heat from (C, the share it saw, the group's middle);
        // Until: the game time its fire dies, set when the fire's page froze with it (NaN: no frozen fire charges it)
        struct Kept { public float C, Kg, Src, Exp; public double S, Until; public Vector3 At, FireAt; public object Obj; }
        static readonly Dictionary<object, Kept> kept = new Dictionary<object, Kept>();
        static readonly List<object> drop = new List<object>();
        static readonly HashSet<object> seen = new HashSet<object>();
        static readonly List<KeyValuePair<object, Kept>> redo = new List<KeyValuePair<object, Kept>>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Forget(); }
        /// <summary>Drops every kept number (a new world, a load, a test)</summary>
        public static void Forget() { kept.Clear(); drop.Clear(); seen.Clear(); redo.Clear(); lastStep = double.NaN; }
        static double lastStep = double.NaN;
        // wood's fire_low and fire_high, read from the materials table once per step and not once per cobble and group
        static float woodLo = 600f, woodHi = 900f;
        static void ReadWood() { woodLo = HeatRule.At("wood", "fire_low", 600f); woodHi = HeatRule.At("wood", "fire_high", 900f); }
        static float takesNow = 40f, losesNow = 10f, airNow = 0f; // the rock row and the air of this step

        /// <summary>How far a fire at fireC with this edge (its radius + edgeM) can warm a cobble more than keepC over the air, m: there its
        /// share e gives Settles - air = keepC, so e = keepC·loses / (takes·(fireC - air - keepC)) and d = edge / sqrt(e). Infinite when nothing cuts</summary>
        public static float ReachM(float fireC, float edgeM, float airC, float takes, float loses)
        {
            float rise = fireC - airC - S.keepC;
            if (rise <= 0f) return 0f;
            if (S.keepC <= 0f || loses <= 0f) return float.PositiveInfinity;
            return edgeM * Mathf.Sqrt(takes * rise / (S.keepC * loses));
        }

        // a cobble is known by its thing's key (the same cobble made again when its page comes back), else by the thing itself
        static object KeyOf(FireRocks.Stone s) => s.Key ?? s.Thing;
        // gone: taken into the pack, or made away with its page (ItemsRig answers whether a thing still lies)
        static bool Gone(object o) => o == null || (FireRocks.Lies != null ? !FireRocks.Lies(o) : o is Object u && !u);

        /// <summary>A cobble's temperature now, C (the air when it has no number)</summary>
        public static float C(object thing, float airC) => thing != null && kept.TryGetValue(thing, out var k) ? k.C : airC;
        public static int Warm => kept.Count;

        /// <summary>The fire's temperature for a wood group's kW: wood's row range, moved by its output</summary>
        public static float WoodFireC(float kw) => HeatRule.FireC(kw, HeatRule.At("wood", "fire_low", 600f), HeatRule.At("wood", "fire_high", 900f), S.kwAtHigh);

        /// <summary>The strongest heat a point takes from the fire: its source C and the share it sees</summary>
        public static void Source(WoodFire w, Vector3 at, out float sourceC, out float exposure) { ReadWood(); Source(w, at, out sourceC, out exposure, out _); }
        static void Source(WoodFire w, Vector3 at, out float sourceC, out float exposure, out Vector3 fireAt)
        {
            sourceC = 0f; exposure = 0f; fireAt = at; if (w == null) return; float best = 0f;
            foreach (var g in w.Groups)
            {
                float kw = Mathf.Max(0f, g.Kw - g.CarriedKw); if (kw <= 0f || g.Held) continue;
                float c = HeatRule.FireC(kw, woodLo, woodHi, S.kwAtHigh), edge = g.Radius + S.edgeM, reach = ReachM(c, edge, airNow, takesNow, losesNow);
                var d = at - g.At; float d2 = d.x * d.x + d.z * d.z; if (d2 > reach * reach) continue; // past its reach: none of this fire's heat
                float e = HeatRule.Exposure(Mathf.Sqrt(d2), edge);
                if (e * c > best) { best = e * c; sourceC = c; exposure = e; fireAt = g.At; }
            }
        }

        /// <summary>WoodFireFreeze, as a page with a burning fire leaves the window: the cobbles that fire was charging go on taking its
        /// heat (as it was then) until the fire dies at diesAt (game s; WoodFireAway's death time), then cool. Off: nothing</summary>
        public static void FireLeft(Vector3 fireAt, double diesAt)
        {
            if (!On || kept.Count == 0) return;
            redo.Clear();
            foreach (var kv in kept)
            {
                var k = kv.Value; if (k.Exp <= 0f || !double.IsNaN(k.Until)) continue;
                var d = k.FireAt - fireAt; if (d.x * d.x + d.z * d.z > S.fireSameM * S.fireSameM) continue;
                k.Until = diesAt; redo.Add(new KeyValuePair<object, Kept>(kv.Key, k));
            }
            foreach (var kv in redo) kept[kv.Key] = kv.Value;
        }

        /// <summary>WoodFireRig.Update: step every cobble near him from its last step to now (game s)</summary>
        public static void Tend(WoodFire w, IReadOnlyList<FireRocks.Stone> stones, float airC, double nowS)
        {
            if (!On || stones == null) return;
            if (!double.IsNaN(lastStep) && nowS >= lastStep && nowS - lastStep < S.stepS) return; // a few times a second, with the whole time since
            lastStep = nowS;
            var rock = HeatRule.Of("rock"); if (!rock.Known) return;
            ReadWood(); takesNow = rock.TakesWm2K; losesNow = rock.LosesWm2K; airNow = airC;
            seen.Clear();
            foreach (var s in stones)
            {
                var key = KeyOf(s); if (key == null) continue; if (!seen.Add(key)) { key = s.Thing; if (key == null || !seen.Add(key)) continue; } // two with one key: each by its thing
                float kg = s.Kg > 0f ? s.Kg : S.stoneKg;
                bool had = kept.TryGetValue(key, out var k);
                if (!had) k = new Kept { C = airC, S = nowS, Until = double.NaN };
                // back from away: it charged until its fire died, then cooled; from now on the fire it lies by (if any) is the live one
                float c = !double.IsNaN(k.Until) ? HeatRule.Away(k.C, rock, kg, k.Src, k.Exp, airC, (float)(k.Until - k.S), (float)(nowS - k.S)) : k.C;
                if (!double.IsNaN(k.Until)) { k.C = c; k.S = nowS; }
                Source(w, s.At, out float src, out float exp, out var fireAt);
                c = HeatRule.Step(k.C, rock, kg, src, exp, airC, (float)System.Math.Max(0.0, nowS - k.S));
                // forgotten when it is at the air and would never get more than keepC over it where it lies (before: only with no heat at all,
                // and the share never reaches 0, so nothing was forgotten while a fire burned)
                if (Mathf.Abs(c - airC) <= S.keepC && HeatRule.Settles(rock, src, exp, airC) - airC <= S.keepC) { if (had) kept.Remove(key); continue; }
                kept[key] = new Kept { C = c, S = nowS, Kg = kg, At = s.At, Src = src, Exp = exp, FireAt = fireAt, Until = double.NaN, Obj = s.Thing };
            }
            // a cobble no longer in the list: he walked off (it lies on, by a live fire: still charged by it), its page left with its
            // fire (charged until that fire died, FireLeft), or it was taken (its thing gone with no frozen fire: it only cools)
            drop.Clear(); redo.Clear();
            foreach (var kv in kept)
            {
                if (seen.Contains(kv.Key)) continue;
                var k = kv.Value; float dt = (float)System.Math.Max(0.0, nowS - k.S), c; bool charging;
                if (!double.IsNaN(k.Until)) { c = HeatRule.Away(k.C, rock, k.Kg, k.Src, k.Exp, airC, (float)(k.Until - k.S), dt); charging = nowS < k.Until; }
                else if (!Gone(k.Obj)) { Source(w, k.At, out float src, out float exp, out _); c = HeatRule.Step(k.C, rock, k.Kg, src, exp, airC, dt); k.Src = src; k.Exp = exp; charging = HeatRule.Settles(rock, src, exp, airC) - airC > S.keepC; }
                else { c = HeatRule.Step(k.C, rock, k.Kg, 0f, 0f, airC, dt); k.Exp = 0f; charging = false; }
                if (c - airC <= S.keepC && !charging) { drop.Add(kv.Key); continue; }
                if (!double.IsNaN(k.Until) && !charging) { k.Exp = 0f; k.Until = double.NaN; } // its fire died: from here it only cools
                k.C = c; k.S = nowS; redo.Add(new KeyValuePair<object, Kept>(kv.Key, k));
            }
            foreach (var t in drop) kept.Remove(t);
            foreach (var kv in redo) kept[kv.Key] = kv.Value;
        }

        /// <summary>FOREST-ITEMS-B (home's hot stone): he picks a cobble up. Its number is forgotten, so the empty place gives no more
        /// warmth; returns the C it had (airC when it had none). key: the stone's thing key, else the thing (as Tend knows it). Off: airC</summary>
        public static float Taken(object key, float airC)
        {
            if (!On || key == null || !kept.TryGetValue(key, out var k)) return airC;
            kept.Remove(key); return k.C;
        }

        /// <summary>FOREST-ITEMS-B: he sets a carried cobble down at c (C, what it held when it left his hands): it starts at that heat
        /// and Tend steps it from there by the one heat rule. thing: the laid object, if not the key itself (for whether it still lies).
        /// Off, or c not above the air by keepC: nothing</summary>
        public static void Put(object key, Vector3 at, float c, float kg, float airC, double nowS, object thing = null)
        {
            if (!On || key == null || c - airC <= S.keepC) return;
            kept[key] = new Kept { C = c, S = nowS, Kg = kg > 0f ? kg : S.stoneKg, At = at, Until = double.NaN, Obj = thing ?? key };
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
