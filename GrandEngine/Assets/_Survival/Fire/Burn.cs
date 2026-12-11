using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    public enum FireSize : byte { Dead = 0, Ember = 1, Small = 2, Steady = 3, Big = 4 }

    // What the fire is losing to most right now (debug readout only; the player reads it from the fire's looks)
    public enum Fading : byte { None = 0, NoFuel = 1, Wet = 2, Wind = 3, Drowning = 4 }

    // One burnable thing: a twig, a branch, a log. Wetness = Water / Kg (kg of water per kg of dry wood).
    public struct FuelPiece
    {
        public float Kg, Water, Cm, OilL; public bool Lit;
        public float Warm, LitS; // burn-seconds a thick piece has sat in a fire hot enough to catch it slowly; burn-seconds since it caught
        public bool Charred;     // FIRE-PLAY-1: it has burned (lit once); shows dark when it lies out of a fire
        public int Tag;          // FIRE-PLAY-2: the world's mark on a piece (the part of a lying trunk inside a fire); the rules never read it
        public float Wet => Kg > 0f ? Water / Kg : 0f;
        public static FuelPiece Wood(float kg, float cm, float wet) => new FuelPiece { Kg = kg, Cm = cm, Water = kg * wet };
    }

    // Weather at the fire, from the world: the open wind, how sheltered the spot is (wall, lee of a drift), snowfall.
    public struct FireWeather
    {
        public float WindMs, Shelter, SnowfallKgPerM2S;
        public FireWeather(float windMs, float shelter = 0f, float snowfallKgPerM2S = 0f) { WindMs = windMs; Shelter = shelter; SnowfallKgPerM2S = snowfallKgPerM2S; }
        // snowfall in mm of water an hour, the way weather is usually given
        public static float SnowfallFromMmPerHour(float mm) => mm / 3600f;
    }

    // The snow grid, seen from a fire. Written as an interface because the one snow grid is still being merged
    // (Coder 4, survival/snowmerge); stage 2 puts the real grid behind it.
    public interface IFireSnow
    {
        float DepthAt(Vector2 xz);                          // snow depth over the ground, m
        float Melt(Vector2 xz, float radius, float metres); // melt up to this much depth in the circle; returns the depth actually melted at the centre
    }

    // S0-FIRE rules 1-5 and 8 for one fire. Pure: no scene, no MonoBehaviour. Step it with game seconds.
    public sealed class Burn
    {
        public Vector2 At;
        public readonly List<FuelPiece> Pieces = new List<FuelPiece>();
        public float Kw, CoalsKg, PoolKg, SinkM; // output, glowing coals, meltwater at the base, how far it has sunk into the snow
        public float NearKw; // FIRE-PLAY-1b: the heat that holds here from the fires near by (Spread.HeldKw), set by the world each step
        public bool HasBase;                     // stones or green logs under it: keeps it out of the meltwater
        public float BurnedKg, OilBurnedL, MeltedM;
        public float SnowOnKg;                   // thrown snow lying on the fire, still to boil off

        // what the last step did (for looks, tests and the debug key)
        public float GrossKw, WindLossKw, DryKw, SnowKw, PoolLossKw, WindAtFire;
        public FireSize Size { get; private set; }
        public Fading Fading { get; private set; }

        public Burn(Vector2 at, bool hasBase = false) { At = at; HasBase = hasBase; }

        public bool Alive => Size != FireSize.Dead;
        public float WoodKg { get { float k = 0f; foreach (var p in Pieces) k += p.Kg; return k; } }
        public float WaterKg { get { float k = 0f; foreach (var p in Pieces) k += p.Water; return k; } }
        public int LitCount { get { int n = 0; foreach (var p in Pieces) if (p.Lit) n++; return n; } }

        public void Add(FuelPiece p) { p.Lit = false; Pieces.Add(p); }
        // FIRE-PLAY-1: a piece that may be burning (a brand from the hands, a side fire joining): it keeps its flame, gets one output
        // lag in this fire before the keep test (LitS from 0), and a lit one gives at least a match's output
        public void AddKeepLit(BurnSettings s, FuelPiece p) { p.LitS = 0f; Pieces.Add(p); if (p.Lit) { Kw = Mathf.Max(Kw, s.matchKw); if (Size == FireSize.Dead) Size = FireSize.Ember; } }

        // the size now: a fire with a lit piece is never Dead (it shows at least Ember)
        FireSize SizeNow(BurnSettings s) { var z = SizeOf(s, Kw, CoalsKg); return z == FireSize.Dead && LitCount > 0 ? FireSize.Ember : z; }

        public static FireSize SizeOf(BurnSettings s, float kw, float coalsKg)
        {
            if (kw >= s.bigKw) return FireSize.Big;
            if (kw >= s.steadyKw) return FireSize.Steady;
            if (kw >= s.smallKw) return FireSize.Small;
            if (kw >= s.deadKw || coalsKg > s.deadCoalsKg) return FireSize.Ember;
            return FireSize.Dead;
        }

        // ---------------- lighting: a counted match ----------------
        public enum LightResult : byte { Lit, NoMatches, NoDryTinder, BlownOut, AlreadyBurning }

        // Strikes one match (it is used up whatever happens). Lights the thinnest dry tinder in the fire if the wind at the fire allows.
        public LightResult Strike(BurnSettings s, ref int matches, FireWeather w)
        {
            if (Kw >= s.smallKw) return LightResult.AlreadyBurning;
            if (matches <= 0) return LightResult.NoMatches;
            matches--;
            if (WindAt(s, w) > s.matchWindMs) return LightResult.BlownOut;
            int best = -1;
            for (int i = 0; i < Pieces.Count; i++)
            {
                var p = Pieces[i];
                if (p.Lit || p.Cm > s.tinderMaxCm || (p.Wet > s.burnWet && p.OilL <= 0f)) continue;
                if (best < 0 || p.Cm < Pieces[best].Cm) best = i;
            }
            if (best < 0) return LightResult.NoDryTinder;
            var t = Pieces[best]; t.Lit = true; Pieces[best] = t;
            Kw = Mathf.Max(Kw, s.matchKw); Size = SizeOf(s, Kw, CoalsKg);
            return LightResult.Lit;
        }

        // Snow thrown on the fire: part boils off at once (heat taken now), the rest soaks the fuel.
        public void ThrowSnow(BurnSettings s, float kg)
        {
            if (kg <= 0f) return;
            SnowOnKg += kg * (1f - s.thrownSoak); // it lies on the fire: the output boils it off over the next minutes (One), not all at once
            CoalsKg *= Mathf.Clamp01(1f - kg / Mathf.Max(0.5f, kg + 2f * CoalsKg + 1f));
            WetPieces(kg * s.thrownSoak);
            Size = SizeNow(s);
        }

        // Oil poured on the fire or its wood: it coats the pieces (lit or not) and burns off first, wet or not.
        public void PourOil(float litres)
        {
            if (Pieces.Count == 0 || litres <= 0f) return;
            float total = WoodKg; if (total <= 0f) return;
            for (int i = 0; i < Pieces.Count; i++) { var p = Pieces[i]; p.OilL += litres * p.Kg / total; Pieces[i] = p; }
        }

        void WetPieces(float waterKg)
        {
            float total = WoodKg; if (total <= 0f || waterKg <= 0f) return;
            for (int i = 0; i < Pieces.Count; i++) { var p = Pieces[i]; p.Water += waterKg * p.Kg / total; Pieces[i] = p; }
        }

        public float WindAt(BurnSettings s, FireWeather w)
        {
            float pit = Mathf.Clamp01(SinkM / Mathf.Max(0.01f, s.pitFullM)) * s.pitShelter;
            float shelter = 1f - (1f - Mathf.Clamp01(w.Shelter)) * (1f - pit);
            return Mathf.Max(0f, w.WindMs) * (1f - shelter);
        }

        // ---------------- the step ----------------
        public void Step(BurnSettings s, float dt, FireWeather w, IFireSnow snow = null)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(dt / Mathf.Max(0.02f, s.maxStepS / Mathf.Max(1f, s.Clock)))); // the burn clock shortens the inner step with it
            float h = dt / n;
            for (int k = 0; k < n; k++) One(s, h, w, snow);
        }

        void One(BurnSettings s, float dt, FireWeather w, IFireSnow snow)
        {
            float windAt = WindAt(s, w); WindAtFire = windAt;
            float fed = Mathf.Clamp01((Kw - s.feedFromKw) / Mathf.Max(0.01f, s.feedFullKw - s.feedFromKw));
            float windFeed = Mathf.Max(1f + s.windFeedPerMs * windAt * fed, DrawOf(s));   // PILE-2: the air the fire gets: wind or its own draw, the larger (no double count); NearKw (heat from fires near by) stays in heatFactor, apart: the two multiply
            float heatFactor = s.burnFloor + (1f - s.burnFloor) * Mathf.Clamp01((Kw + NearKw) / Mathf.Max(0.01f, s.refKw)); // a hotter fire burns its wood faster, up to the reference output (FIRE-PLAY-1b: the heat held from fires near by counts)
            float pool = Mathf.Clamp01(PoolKg / Mathf.Max(0.01f, s.poolFullKg));

            // drying: up to dryShare of the output goes into the wet wood in the fire, shared by mass
            float wetKg = 0f; foreach (var p in Pieces) if (p.Water > 0f && p.OilL <= 0f) wetKg += p.Kg;
            float dryBudgetKj = Kw * s.dryShare * dt, dryKj = 0f;

            float grossKj = 0f, clock = Mathf.Max(0.01f, s.Clock); bool anyLit = false;
            for (int i = Pieces.Count - 1; i >= 0; i--)
            {
                var p = Pieces[i];
                if (p.Water > 0f && p.OilL <= 0f && wetKg > 0f)
                {
                    float evap = Mathf.Min(p.Water, dryBudgetKj * clock * (p.Kg / wetKg) / s.dryKjPerKg); // the fire drying its own wood is part of the burn: on the burn clock, its heat (kW) as before
                    p.Water -= evap; dryKj += evap / clock * s.dryKjPerKg;
                }
                if (pool > 0f && !HasBase) p.Water += s.poolWetPerS * pool * p.Kg * dt; // the meltwater soaks it from below

                float have = Kw + CoalKw(s, windAt) + NearKw, full = s.igniteKwPerCm * Mathf.Max(0.05f, p.Cm) * (p.OilL > 0f ? 0.25f : 1f), need = Need(s, p);
                if (!p.Lit && (p.Wet <= s.burnWet || p.OilL > 0f))
                {
                    if (have >= full) p.Lit = true;
                    else if (CanCatch(s, p, have)) { p.Warm += dt * clock; if (p.Warm >= s.thickCatchS) p.Lit = true; } // a thick piece on an established fire: it catches, slowly
                    else p.Warm = 0f;
                }
                // a lit piece goes out when the fire can no longer keep it (after one output lag, so fresh kindling is not put out): a charred piece, it can be lit again
                if (p.Lit && p.OilL <= 0f && p.LitS > s.lagS && have < s.keepShare * need) { p.Lit = false; p.Warm = 0f; }
                if (p.Lit && p.Wet >= s.smotherWet && p.OilL <= 0f) p.Lit = false; // smothered
                if (p.Lit && p.Wet > s.burnWet && p.OilL <= 0f && have < s.deadKw) p.Lit = false; // a damp piece goes out in a fire too cold to keep it

                if (p.Lit) { p.LitS += dt * clock; p.Charred = true; } else p.LitS = 0f;
                if (p.Lit)
                {
                    anyLit = true;
                    if (p.OilL > 0f) { float l = Mathf.Min(p.OilL, s.oilOnWoodLps * dt); p.OilL -= l; OilBurnedL += l; grossKj += l * s.oilKjPerL; }
                    float wetF = Mathf.Clamp01(1f - Mathf.Max(0f, p.Wet - s.burnWet) / Mathf.Max(0.01f, s.smotherWet - s.burnWet));
                    // burn clock: the mass goes clock times faster; the heat is that of the real-rate burn (the kW stay as they were)
                    float kg = Mathf.Min(p.Kg, p.Kg * s.burnPerS / Mathf.Max(0.05f, p.Cm) * heatFactor * windFeed * wetF * dt * clock);
                    p.Kg -= kg; BurnedKg += kg; CoalsKg += kg * s.charShare; grossKj += kg / clock * (1f - s.charShare) * s.woodKjPerKg;
                    p.Water = Mathf.Min(p.Water, p.Kg * s.smotherWet * 2f);
                }
                if (p.Kg < s.goneKg) { CoalsKg += p.Kg; BurnedKg += p.Kg; Pieces.RemoveAt(i); continue; }
                Pieces[i] = p;
            }

            // coals: burn with air (wind fans them); with no flame they cool to ash, faster in wind; a pool quenches them
            float coalBurn = Mathf.Min(CoalsKg, CoalsKg * s.coalBurnPerS * (1f + s.coalAirPerMs * windAt) * dt * clock); // coals are fuel: on the burn clock too
            CoalsKg -= coalBurn; grossKj += coalBurn / clock * s.coalKjPerKg;
            if (!anyLit) CoalsKg -= CoalsKg * Mathf.Min(1f, (s.coalCoolPerS * (1f + s.coalWindCool * windAt)) * dt);
            if (!HasBase && pool > 0f) CoalsKg -= CoalsKg * Mathf.Min(1f, s.poolQuenchPerS * pool * dt);
            if (CoalsKg < s.deadCoalsKg && !anyLit) CoalsKg = 0f;

            // snow under the fire: melts into a pit; without a base the fire sinks and the meltwater pools at it
            float area = Mathf.PI * s.baseRadius * s.baseRadius;
            float depth = snow != null ? snow.DepthAt(At) : 0f;
            MeltSnow(s, dt, snow, area, depth);
            float drain = depth > s.bareM ? s.drainPerS : s.drainGroundPerS;
            PoolKg -= PoolKg * Mathf.Min(1f, drain * dt);

            // snowfall onto the fire: as much as the heat can boil off is lost heat, the rest wets the fuel
            float fallKg = Mathf.Max(0f, w.SnowfallKgPerM2S) * area * (1f - Mathf.Clamp01(w.Shelter) * 0.5f) * dt;
            float boilKg = Mathf.Min(fallKg, Kw * 0.5f * dt / s.snowOffKjPerKg);
            WetPieces(fallKg - boilKg);
            // thrown snow lying on it: boiled off by up to thrownBoilShare of the output; on a fire with nothing lit it melts into the wood
            if (SnowOnKg > 0f)
            {
                if (!anyLit) { WetPieces(SnowOnKg); SnowOnKg = 0f; }
                else { float b = Mathf.Min(SnowOnKg, Kw * s.thrownBoilShare * dt / s.snowOffKjPerKg); SnowOnKg -= b; boilKg += b; }
            }

            GrossKw = grossKj / dt; DryKw = dryKj / dt; SnowKw = boilKg * s.snowOffKjPerKg / dt;
            WindLossKw = s.windLossKwPerMs * windAt * (GrossKw > 0f ? 1f : 0f);
            PoolLossKw = HasBase ? 0f : s.poolKwPerKg * PoolKg;
            float target = Mathf.Max(0f, GrossKw - DryKw - SnowKw - WindLossKw - PoolLossKw);
            Kw += (target - Kw) * (1f - Mathf.Exp(-dt * clock / Mathf.Max(0.01f, s.lagS))); // the output follows the burning on the burn clock too, or kindling is gone before it can light the next piece
            if (!anyLit && CoalsKg <= 0f && Kw < s.deadKw) Kw = 0f;

            Size = SizeNow(s);
            Fading = WhyFading(s, target);
        }

        // the output a piece needs to catch: grows with thickness, but stops at an established fire (a round on a good bed of coals catches, slowly)
        public static float Need(BurnSettings s, FuelPiece p) =>
            p.OilL > 0f ? s.igniteKwPerCm * Mathf.Max(0.05f, p.Cm) * 0.25f : Mathf.Min(s.igniteKwPerCm * Mathf.Max(0.05f, p.Cm), s.thickCatchKw);
        // FEED-HINT (Lead 12-11): the catch test itself, shared with the HUD: a dry piece catches (now or slowly) when the fire gives its Need
        public static bool CanCatch(BurnSettings s, FuelPiece p, float haveKw) => (p.Wet <= s.burnWet || p.OilL > 0f) && haveKw >= Need(s, p);
        // dry enough, but the fire is too low for it: it will lie there and not catch
        public static bool TooLow(BurnSettings s, FuelPiece p, float haveKw) => (p.Wet <= s.burnWet || p.OilL > 0f) && !CanCatch(s, p, haveKw);
        // what the fire offers a piece now: its output and its coals at the last step's wind
        public float CatchKw(BurnSettings s) => Kw + CoalKw(s, WindAtFire);
        float CoalKw(BurnSettings s, float windAt) => CoalsKg * s.coalBurnPerS * (1f + s.coalAirPerMs * windAt) * s.coalKjPerKg;

        void MeltSnow(BurnSettings s, float dt, IFireSnow snow, float area, float depth)
        {
            if (snow == null || depth <= 0f || Kw <= 0f) return;
            float share = HasBase ? s.baseGroundShare : s.groundShare;
            float kg = Kw * share * dt / s.meltKjPerKg;
            float metres = kg / (s.snowDensity * area);
            float got = snow.Melt(At, s.baseRadius, metres);
            MeltedM += got;
            if (!HasBase) { SinkM += got; PoolKg += got * area * s.snowDensity; }
        }

        Fading WhyFading(BurnSettings s, float target)
        {
            if (Size == FireSize.Dead || target >= Kw * 0.98f) return Fading.None;
            if (!HasBase && PoolKg > 0.15f * s.poolFullKg) return Fading.Drowning;
            float wood = 0f, wetWood = 0f;
            foreach (var p in Pieces) { wood += p.Kg; if (p.Wet > s.burnWet && p.OilL <= 0f) wetWood += p.Kg; }
            float gross = Mathf.Max(GrossKw, 0.01f), wetLoss = DryKw + SnowKw;
            if (WindLossKw >= wetLoss && WindLossKw > 0.25f * gross) return Fading.Wind;
            if (wetLoss > 0.25f * gross || (wood > s.goneKg * 2f && wetWood > 0.5f * wood)) return Fading.Wet;
            return Fading.NoFuel;
        }

        // ---------------- what it gives off ----------------
        // The one heat-field number: deg C felt at 1 m (Snow's Felt.FireHeat unit)
        public float HeatC(BurnSettings s) => Mathf.Min(s.heatMaxC, Kw * s.heatCPerKw);
        public float Reach(BurnSettings s) => s.reachPerSqrtKw * Mathf.Sqrt(Mathf.Max(0f, Kw));

        // Felt heat at a point: falls to 0 at the reach; more on the lee side, less upwind; a wall behind you reflects some back.
        // blockedShare: 1 = open line to the fire, lower when rock or a wall stands between.
        public float HeatAt(BurnSettings s, Vector2 point, Vector2 windToward, float windMs, float wallBehind = 0f, float blockedShare = 1f)
        {
            float d = Vector2.Distance(point, At), reach = Reach(s);
            if (d >= reach || reach <= 0f) return 0f;
            float h1 = HeatC(s), fall;
            if (d <= 1f) fall = 1f + 0.4f * (1f - d);
            else { float t = 1f - (d - 1f) / Mathf.Max(0.01f, reach - 1f); fall = t * t; }
            float side = 0f;
            if (d > 0.01f && windToward.sqrMagnitude > 0f) side = Vector2.Dot((point - At) / d, windToward.normalized) * Mathf.Clamp01(windMs / Mathf.Max(0.01f, s.leeFullMs));
            float lee = side >= 0f ? 1f + s.leeBoost * side : 1f + s.windwardCut * side;
            return h1 * fall * lee * (1f + s.wallReflect * Mathf.Clamp01(wallBehind)) * Mathf.Clamp01(blockedShare);
        }

        // Rule 8: standing in the flame hurts (first test: damage only)
        // the hurt follows the heat, not the flame state: a bed of glowing embers still burns a boot or a hand put in it (Lead 12-11),
        // less than open flame because it gives less heat. A dead fire does not hurt.
        public float HurtPerS(BurnSettings s, float distance) => Size > FireSize.Dead && distance <= HurtRadius(s) ? s.hurtPerKw * Kw : 0f;
        public float HurtRadius(BurnSettings s) => Mathf.Max(FlameRadius(s), CoalsKg > 0f || LitCount > 0 ? s.emberBedR : 0f);
        public float FlameRadius(BurnSettings s) => s.flameRPerSqrtKw * Mathf.Sqrt(Mathf.Max(0f, Kw));

        // Looks: everything the scene needs to show the fire's state with the fire itself
        public struct Look { public float FlameM, Glow, Smoke, Steam, Soot, Draw; public FireSize Size; }

        // PILE-2 DRAW (director 12-12: "more air means bigger fire"): an upright open pile draws air through it and burns bigger than
        // a flat heap. Standing pieces (thinner than a round: they stand in a teepee) are the open part; the draw rises with how
        // many lit ones stand (one stick is no chimney, five are). Never under 1: a heap burns as
        // before, nothing is punished. Rounds lying flat and twigs (kindling, gone in seconds) add mass but no draw.
        public float DrawOf(BurnSettings s)
        {
            if (s.drawMax <= 1f) return 1f;
            float all = 0f, up = 0f; int n = 0;
            foreach (var p in Pieces) { if (!p.Lit || p.OilL > 0f) continue; all += p.Kg; if (p.Cm < s.drawStandBelowCm && p.Cm >= 1f) { up += p.Kg; n++; } }
            if (all <= 0f || n < 2) return 1f;
            float hot = Mathf.Clamp01((Kw - s.feedFromKw) / Mathf.Max(0.01f, s.feedFullKw - s.feedFromKw));   // a chimney needs heat: from 8 kW, full at 22 (as the wind's feed)
            return 1f + (s.drawMax - 1f) * Mathf.Clamp01((n - 1) / 4f) * hot;   // by count: rounds under a teepee do not shut its draw (the probe: weighting by mass left a 30-piece teepee at 1.02)
        }
        public Look Looks(BurnSettings s)
        {
            float flame = LitCount > 0 ? s.flameHPerSqrtKw * Mathf.Sqrt(Kw) : 0f;
            float oil = 0f; foreach (var p in Pieces) if (p.Lit && p.OilL > 0f) oil += p.OilL;
            float wetLoss = DryKw + SnowKw + PoolLossKw;
            return new Look
            {
                Size = Size, FlameM = flame,
                Glow = Mathf.Clamp01(CoalsKg / 0.5f),
                Steam = Mathf.Clamp01(wetLoss / Mathf.Max(1f, GrossKw)),
                Smoke = Mathf.Clamp01(0.15f + DryKw / Mathf.Max(1f, GrossKw)) * (Size == FireSize.Dead ? 0f : 1f),
                Soot = Mathf.Clamp01(oil * 4f),
                Draw = DrawOf(s),
            };
        }

        // Rule 1, beside the fire: wood laid near it dries by the felt heat at its spot (it does not cost the fire)
        public static void DryBeside(BurnSettings s, ref FuelPiece p, float feltHeatC, float dt)
        {
            if (feltHeatC <= 0f || p.Water <= 0f) return;
            p.Water = Mathf.Max(0f, p.Water - s.besideDryPerC * feltHeatC * p.Kg * dt / Mathf.Max(0.3f, p.Cm * 0.3f));
        }
    }
}
