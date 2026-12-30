using UnityEngine;

namespace GE.Survival.Fire
{
    // HEAT-1 step 1 (approved 12-29, narrow scope): the rule a thing's temperature follows, for any material, from its row in
    // Tables/materials.csv. Pure numbers, no scene: nothing in the game calls it yet (step 2 hooks the stones by the fire, behind a switch).
    //   holds_heat  J per kg per degree (specific heat): how much heat a kilo holds for each degree
    //   takes_heat  W per m2 per degree from a flame touching it: how fast it takes heat in the fire
    //   loses_heat  W per m2 per degree to still air: how fast it gives it back
    //   at          what happens at which temperature; the fuel rows also hold fire_low and fire_high, the C a fire of it burns at
    // The surface is the lump's as a ball of its weight and density (the same weight the fire and the haul read). A thing touching the
    // fire's flames takes heat at the full rate; farther off, at (edge / distance) squared of it, the share of the fire it sees.
    // A fire's temperature: low + (high - low) x clamp01(kW / kwAtHigh), times what is round it (enclosure) and the air fed, both 1
    // today and not built. No cap in the code: the row holds the range, the fire's output moves it within.
    public struct MaterialHeat
    {
        public float HoldsJkgK, TakesWm2K, LosesWm2K, KgM3;
        public bool Known => HoldsJkgK > 0f && KgM3 > 0f && (TakesWm2K > 0f || LosesWm2K > 0f);
    }

    public static class HeatRule
    {
        /// <summary>A material's heat columns from its row; unset cells stay 0 and Known says no</summary>
        public static MaterialHeat Of(string material)
        {
            var m = new MaterialHeat();
            GE.Survival.Core.TableRow r = null;
            try { r = GE.Survival.Core.TableReader.Get("materials")[material]; }
            catch (System.Collections.Generic.KeyNotFoundException) { }
            if (r == null) return m;
            if (r.Has("holds_heat")) m.HoldsJkgK = r.Number("holds_heat");
            if (r.Has("takes_heat")) m.TakesWm2K = r.Number("takes_heat");
            if (r.Has("loses_heat")) m.LosesWm2K = r.Number("loses_heat");
            if (r.Has("density")) m.KgM3 = r.Number("density");
            return m;
        }

        /// <summary>One "at" temperature of a material (e.g. fire_low), or the given number when it is not in the row</summary>
        public static float At(string material, string what, float otherwise)
        {
            GE.Survival.Core.TableRow r = null;
            try { r = GE.Survival.Core.TableReader.Get("materials")[material]; }
            catch (System.Collections.Generic.KeyNotFoundException) { }
            if (r == null || !r.Has("at")) return otherwise;
            foreach (var kv in r.Pairs("at")) if (kv.Key == what) return kv.Value;
            return otherwise;
        }

        /// <summary>A fire's temperature, C: its fuel's range moved by its output. enclosure and air: 1 today</summary>
        public static float FireC(float kw, float lowC, float highC, float kwAtHigh, float enclosure = 1f, float air = 1f)
        {
            if (kw <= 0f) return 0f;
            return (lowC + (highC - lowC) * Mathf.Clamp01(kw / Mathf.Max(1e-3f, kwAtHigh))) * enclosure * air;
        }

        /// <summary>The surface of a lump of this weight, m2, as a ball</summary>
        public static float AreaM2(float kg, float kgM3)
        {
            if (kg <= 0f || kgM3 <= 0f) return 0f;
            float r = Mathf.Pow(3f * (kg / kgM3) / (4f * Mathf.PI), 1f / 3f);
            return 4f * Mathf.PI * r * r;
        }

        /// <summary>The share of a fire's heat a thing d m from its middle takes: 1 touching (within edge), (edge/d)^2 past it.
        /// The one rule for "heat given to something X m away or touching"</summary>
        public static float Exposure(float dM, float edgeM)
        {
            if (edgeM <= 0f) return 0f;
            if (dM <= edgeM) return 1f;
            float k = edgeM / dM; return k * k;
        }

        /// <summary>The temperature it heads for: where taking from the source and losing to the air balance</summary>
        public static float Settles(MaterialHeat m, float sourceC, float exposure, float airC)
        {
            float take = m.TakesWm2K * Mathf.Max(0f, exposure), lose = m.LosesWm2K;
            if (take + lose <= 0f) return airC;
            return (take * sourceC + lose * airC) / (take + lose);
        }

        /// <summary>The seconds it takes to get 63 % of the way there (one time constant)</summary>
        public static float TimeS(MaterialHeat m, float kg, float exposure)
        {
            float k = (m.TakesWm2K * Mathf.Max(0f, exposure) + m.LosesWm2K) * AreaM2(kg, m.KgM3);
            return k <= 0f ? float.PositiveInfinity : m.HoldsJkgK * kg / k;
        }

        /// <summary>One step of any length, exact: a source at sourceC seen at exposure, the air at airC. A source of 0 exposure: it only cools</summary>
        public static float Step(float c, MaterialHeat m, float kg, float sourceC, float exposure, float airC, float dt)
        {
            if (!m.Known || kg <= 0f || dt <= 0f) return c;
            float to = Settles(m, sourceC, exposure, airC), tau = TimeS(m, kg, exposure);
            if (float.IsInfinity(tau)) return c;
            return to + (c - to) * Mathf.Exp(-dt / tau);
        }

        /// <summary>FIRE-AWAY: a thing by a fire he has left: it takes heat for chargeS (until the fire died), then cools for the rest</summary>
        public static float Away(float c, MaterialHeat m, float kg, float sourceC, float exposure, float airC, float chargeS, float awayS)
        {
            float on = Mathf.Clamp(chargeS, 0f, awayS);
            c = Step(c, m, kg, sourceC, exposure, airC, on);
            return Step(c, m, kg, 0f, 0f, airC, awayS - on);
        }

        // HEAT-1 (home 12-30, way A): the second kind of step, for a thing that heats until it catches. Wood uses it today; cloth and oil
        // may later. Its heat is not degrees: 0 cold .. 1 it catches. One forward step of dt: what comes in, less what it loses (in
        // proportion to its heat) and anything else taken off, over what it takes to catch; never below 0. The numbers are the thing's
        // own (wood's are WoodFireSettings'); its materials row feeds nothing here yet.
        /// <summary>A thing heating until it catches: heat 0..1 after dt, from inKw coming in, coolKw x heat lost, capKj to catch</summary>
        // The sum is worked in double and rounded once, as Unity's runtime works a one-line float sum (the AFTER run of 201e4804e: done in
        // float through a call, it drifted by a last bit). The values come in raw, none added before the call, for the same reason.
        public static float Catching(float heat, float inKw, float coolKw, float capKj, float dt) => Mathf.Max(0f, (float)((double)heat + ((double)inKw - (double)coolKw * heat) * dt / capKj));

        /// <summary>The same for wood's embers: their own heat on top, and the snow on them (snowKw x snowShare) and lying round them taken off after the cooling</summary>
        public static float Catching(float heat, float inKw, float selfKw, float coolKw, float capKj, float dt, float snowKw, float snowShare, float coverKw) =>
            Mathf.Max(0f, (float)((double)heat + ((double)inKw + selfKw - (double)coolKw * heat - (double)snowKw * snowShare - coverKw) * dt / capKj));
    }
}
