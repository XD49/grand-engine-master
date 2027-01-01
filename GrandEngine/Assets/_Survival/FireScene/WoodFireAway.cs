using System;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-AWAY-1 (director 12-14: "the fire should derive in to a timer countdown on when the fire will die. And resume right when
    // we came back"). Nothing is simulated while a page is away. At the freeze each fire gets the game time it dies at (DiesAt); at
    // the thaw its hot segments are moved on to "now". Both run the same coarse pile step (AwayStepS game seconds a step, the model's own
    // rules, each step solved exactly with the heat from the rest of the pile held for that step):
    //   flaming: the root of the wood falls evenly, d(sqrt kg)/dt = -sqrt(kg0) / life * burnSpeed * rate, down to emberShare of kg0;
    //   it drops to embers when the heat from the other pieces plus its own falls under its keep need (the model's keep rule);
    //   embers: the glowing share burns away, dkg/dt = -min(kg, emberShare * kg0) / emberLife * burnSpeed * rate, until 2 % of kg0
    //   is left (ash); their heat dH/dt = (Q + self - cool * H) / cap with Q the pile's heat; under 0.3 out (cold charred wood);
    //   over its share with 1.2 x the need they flame again.
    // The heat a segment gets from the pile is its value at the freeze, scaled by the kW of the fire's other hot wood now against
    // then (the pile lies as it froze; Lead 12-14: the away formula must give what the live fire would show).
    // Left out while away: the snow that falls on it, the wind changing (the wind at the freeze holds), wetness and drying, new
    // pieces catching (a fire never spreads while away) and thrown embers.
    // fire.away_wind (home's ruling, 12-29; OFF = as before): the wind eats the wood away as it does near him, with the model's own
    // eat (WoodFire.WindEat, not a copy), at each piece's wind after its shelter (the walls, the drift, the cobble ring) kept at the freeze.
    public sealed partial class WoodFireRig
    {
        public int AwayPagesBack { get; private set; }
        public int AwayFiresOut { get; private set; }
        public int AwayFiresResumed { get; private set; }
        public double LastAwayS { get; private set; }
        /// <summary>The switch fire.away_wind (my-switches.csv), off by default</summary>
        public static bool AwayWind;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetAwayWind() { AwayWind = false; }

        const double AwayStepS = 2.0;         // game seconds a pile step
        const int MaxSteps = 7200;        // the death search stops here (4 game hours at AwayStepS): a fire that lasts longer dies "later"

        static bool IsHot(in WoodSeg g) => g.S == SegState.Burning || g.S == SegState.Ember;

        // the kW the model gives a segment at its state and rates (as in its step 1)
        float SegKw(in WoodSeg g, float lifeCm, float heat)
        {
            var s = W.Set; float life = W.LifeS(lifeCm), eLife = Mathf.Max(1f, life * s.emberLifeShare);
            if (g.S == SegState.Burning) return s.kjPerKg * 2f * Mathf.Sqrt(g.Kg0 * g.Kg) / life * g.Rate * heat; // CHARCOAL-1: heat = FuelHeat.HeatOf, 1 for all wood
            if (g.S == SegState.Ember) return s.kjPerKg * Mathf.Min(g.Kg, s.emberShare * g.Kg0) / eLife * Mathf.Clamp01(g.Heat) * g.Rate * heat;
            return 0f;
        }

        // one segment moved on by h game seconds with the heat reaching it held: q (all), qo (from other pieces)
        void SegStep(ref WoodSeg g, float cm, float lifeCm, float heat, float h, float q, float qo, float lasts = 1f, float eat = 1f)
        {
            var s = W.Set; float life = W.LifeS(lifeCm), eLife = Mathf.Max(1f, life * s.emberLifeShare), bs = Mathf.Max(1e-4f, s.burnSpeed / Mathf.Max(0.1f, s.fuelLastsMul) / Mathf.Max(1f, lasts));
            if (eat != 1f) bs *= eat; // fire.away_wind: the wind's eat, as near him (eat 1: as before, to the last bit) // WOOD-PLENTY-1: as the near fire; FIRE-ROCKS-1: lasts
            float k0 = Mathf.Max(1e-6f, g.Kg0), eKg = s.emberShare * k0, rate = Mathf.Max(1e-3f, g.Rate), was = g.Kg;
            float need = W.KeepNeed(cm) * (1f + s.windKeep * awayWindMs);
            if (g.S == SegState.Burning)
            {
                float r = Mathf.Sqrt(g.Kg) - Mathf.Sqrt(k0) / life * bs * rate * h;
                g.Kg = Mathf.Max(eKg, r > 0f ? r * r : 0f); if (was > 0f) g.Water *= g.Kg / was; g.Heat = 1f;
                float self = s.selfShare * SegKw(g, lifeCm, heat) / rate;
                if (g.Kg <= eKg || qo + self < need) g.S = SegState.Ember;
                return;
            }
            if (g.S != SegState.Ember) return;
            float lin = eKg / eLife * bs * rate, tau = eLife / (bs * rate);
            if (g.Kg > eKg) { float t1 = (g.Kg - eKg) / lin; g.Kg = h <= t1 ? g.Kg - lin * h : eKg * Mathf.Exp(-(h - t1) / tau); }
            else g.Kg *= Mathf.Exp(-h / tau);
            if (was > 0f) g.Water *= g.Kg / was;
            float cap = s.catchKjPerCm * Mathf.Min(cm, s.catchCapCm) * (1f + s.wetSlow * Mathf.Max(0f, g.Wet));
            float cool = s.coolKw * (1f + s.windCool * Mathf.Min(awayWindMs, s.windCoolMaxMs)) * Mathf.Pow(Mathf.Min(cm, s.catchCapCm), 0.6f);
            // self = selfShare x kW, and an ember's kW is linear in its heat (up to 1): dH/dt = F + kk H, solved exactly over h
            double a = s.selfShare * s.kjPerKg * Mathf.Min(g.Kg, eKg) / eLife * rate * heat / Math.Max(1e-4, cap), kk = a - cool / Math.Max(1e-4, cap), F = q / Math.Max(1e-4, cap);
            double e = Math.Exp(kk * h), H = Math.Abs(kk) < 1e-9 ? g.Heat + F * h : g.Heat * e + F / kk * (e - 1.0);
            g.Heat = (float)Math.Min(2.0, Math.Max(0.0, H));
            if (g.Kg <= 0.02f * k0) { g.S = SegState.Ash; g.Kg = 0f; g.Kw = 0f; g.Heat = 0f; }
            else if (g.Heat < 0.3f) { g.S = SegState.Cold; g.Heat = 0f; g.Kw = 0f; g.Charred = true; }
            else if (g.Kg > eKg && qo + s.selfShare * SegKw(g, lifeCm, heat) >= need * 1.2f && g.Wet < s.smotherWet) { g.S = SegState.Burning; g.Heat = 1f; }
        }

        // the frozen pile, stepped: segs[k][i] = piece k's segments (moved in place), fireOf[k][i] = its fire (-1: none)
        sealed class Pile
        {
            public WoodSeg[][] Segs; public int[][] FireOf; public float[] Fire0, Piece0; public double T;
            public readonly System.Collections.Generic.List<(int k, int i)> Hot = new System.Collections.Generic.List<(int, int)>(); // hot at the freeze: cold wood never catches while away
        }
        Pile MakePile(FrozenPage f, Vector3 corner)
        {
            var pl = new Pile { Segs = new WoodSeg[f.Pieces.Count][], FireOf = new int[f.Pieces.Count][], Fire0 = new float[f.Fires.Count], Piece0 = new float[f.Pieces.Count] };
            for (int k = 0; k < f.Pieces.Count; k++)
            {
                var p = f.Pieces[k]; pl.Segs[k] = (WoodSeg[])p.S.Clone(); pl.FireOf[k] = new int[p.S.Length];
                for (int i = 0; i < p.S.Length; i++)
                {
                    pl.FireOf[k][i] = NearestFire(f, p.S[i].At - corner);
                    float kw = SegKw(p.S[i], p.LifeCm, FuelHeat.HeatOf(p.Kind)); pl.Piece0[k] += kw; if (pl.FireOf[k][i] >= 0) pl.Fire0[pl.FireOf[k][i]] += kw;
                    if (IsHot(p.S[i])) pl.Hot.Add((k, i));
                }
            }
            return pl;
        }
        // moves the pile on by dt; returns, per fire, whether it still has hot wood
        float awayWindMs; // the open wind at the page being moved on: the world's one wind, or with wind.by_place the wind of that place
        bool[] Run(FrozenPage f, Pile pl, double dt, double[] lastHot = null)
        {
            awayWindMs = AwayWindOf(f);
            int nf = f.Fires.Count, n = Math.Max(1, (int)Math.Ceiling(dt / AwayStepS)); float h = (float)(dt / n);
            var fireN = new float[nf]; var pieceN = new float[pl.Segs.Length]; var alive = new bool[nf];
            var lasts = FireRocks.Away(f.Pieces); // FIRE-ROCKS-1: null with its switch off
            var eat = AwayEat(f); // fire.away_wind: null with its switch off
            for (int step = 0; step < n && dt > 0; step++)
            {
                Array.Clear(fireN, 0, nf); foreach (var (k, i) in pl.Hot) pieceN[k] = 0f;
                foreach (var (k, i) in pl.Hot) { float kw = SegKw(pl.Segs[k][i], f.Pieces[k].LifeCm, FuelHeat.HeatOf(f.Pieces[k].Kind)); pieceN[k] += kw; int fi = pl.FireOf[k][i]; if (fi >= 0) fireN[fi] += kw; }
                bool any = false;
                foreach (var (k, i) in pl.Hot)
                {
                    float cm = f.Pieces[k].FireCm, lifeCm = f.Pieces[k].LifeCm, heat = FuelHeat.HeatOf(f.Pieces[k].Kind);
                    {
                        var g = pl.Segs[k][i]; if (!IsHot(g)) continue; int fi = pl.FireOf[k][i]; float own = SegKw(g, lifeCm, heat);
                        float all0 = fi >= 0 ? pl.Fire0[fi] : 0f, allN = fi >= 0 ? fireN[fi] - own : 0f, oth0 = fi >= 0 ? pl.Fire0[fi] - pl.Piece0[k] : 0f, othN = fi >= 0 ? fireN[fi] - pieceN[k] : 0f;
                        float q = all0 > 1e-4f ? g.Q * Mathf.Clamp(allN / all0, 0f, 1.5f) : 0f, qo = oth0 > 1e-4f ? g.QOther * Mathf.Clamp(othN / oth0, 0f, 1.5f) : 0f;
                        SegStep(ref g, cm, lifeCm, heat, h, q, qo, lasts != null ? lasts[k] : 1f, eat != null ? eat[k] : 1f); pl.Segs[k][i] = g;
                        if (IsHot(g)) { any = true; if (fi >= 0 && lastHot != null) lastHot[fi] = pl.T + (step + 1) * (double)h; }
                    }
                }
                if (!any) break;
            }
            pl.T += dt;
            foreach (var (k, i) in pl.Hot) if (IsHot(pl.Segs[k][i]) && pl.FireOf[k][i] >= 0) alive[pl.FireOf[k][i]] = true;
            return alive;
        }

        // fire.away_wind: each piece's eat from the wind it had at the freeze (an older page or save without it: the open wind of the freeze)
        float AwayWindOf(FrozenPage f) => Core.PlaceWind.On && f.Pieces.Count > 0 ? WindMsAt(f.Pieces[0].Mid) : W.WindNow;
        float[] AwayEat(FrozenPage f)
        {
            if (!AwayWind || W.Set.windEatPerMs <= 0f) return null;
            var e = new float[f.Pieces.Count]; bool kept = f.WindMs != null && f.WindMs.Count == f.Pieces.Count;
            for (int k = 0; k < e.Length; k++) e[k] = W.WindEat(kept ? f.WindMs[k] : awayWindMs);
            return e;
        }

        // the fire each hot segment belongs to: the nearest of the page's fires (all relative to the page's corner)
        static int NearestFire(FrozenPage f, Vector3 at)
        {
            int best = -1; float bd = float.MaxValue;
            for (int i = 0; i < f.Fires.Count; i++) { var d = f.Fires[i].At - at; float m = d.x * d.x + d.z * d.z; if (m < bd) { bd = m; best = i; } }
            return best;
        }

        // at the freeze (and after a load): each fire's death time = the last step its pile still had hot wood
        void SetDeath(FrozenPage f)
        {
            foreach (var p in f.Pieces) p.Layout();
            var pl = MakePile(f, Vector3.zero); var last = new double[f.Fires.Count];
            Run(f, pl, AwayStepS * MaxSteps, last); double pageLeft = 0;
            for (int i = 0; i < f.Fires.Count; i++) { var r = f.Fires[i]; r.DiesAt = f.FrozenAt + last[i]; r.FrozeKw = r.Kw; r.FrozeKg = r.WoodKg; f.Fires[i] = r; pageLeft = Math.Max(pageLeft, last[i]); }
            f.DiesAt = f.FrozenAt + pageLeft;
        }

        // the hot wood (kg) the page's fires would have at game time t (gates: the prediction; the same pile step as the thaw)
        public float HotKgAt(FrozenPage f, double t)
        {
            var pl = MakePile(f, Vector3.zero); Run(f, pl, t - f.FrozenAt); float kg = 0f;
            foreach (var a in pl.Segs) foreach (var g in a) if (IsHot(g)) kg += g.Kg;
            return kg;
        }

        // at the thaw: every hot segment moved on to now; each fire's numbers made what they are now (out when no hot wood is left)
        void CatchUp(FrozenPage f, Vector3 corner, double frozenAt, double now)
        {
            double dt = now - frozenAt; LastAwayS = dt; AwayPagesBack++; if (dt <= 0) return;
            var kw = new float[f.Fires.Count]; var lost = new float[f.Fires.Count];
            var pl = MakePile(f, corner); var alive = Run(f, pl, dt);
            for (int kp = 0; kp < pl.Segs.Length; kp++)
            {
                var p = f.Pieces[kp];
                for (int i = 0; i < p.S.Length; i++)
                {
                    if (!IsHot(p.S[i])) continue;
                    var g = pl.Segs[kp][i]; float was = p.S[i].Kg; g.Kw = SegKw(g, p.LifeCm, FuelHeat.HeatOf(p.Kind)); AshOut.BurntAway(W, p, p.S[i], g); p.S[i] = g;
                    int k = pl.FireOf[kp][i]; if (k >= 0) { kw[k] += g.Kw; lost[k] += was - g.Kg; }
                }
            }
            for (int i = 0; i < f.Fires.Count; i++)
            {
                var r = f.Fires[i]; bool dead = !alive[i]; r.Kw = dead ? 0f : kw[i]; r.WoodKg = Mathf.Max(0f, r.WoodKg - lost[i]); f.Fires[i] = r;
                if (dead) AwayFiresOut++; else AwayFiresResumed++;
            }
        }
    }
}
