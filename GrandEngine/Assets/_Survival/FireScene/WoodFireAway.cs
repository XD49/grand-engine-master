using System;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-AWAY-1 (director 12-14: "the fire should derive in to a timer countdown on when the fire will die. And resume right when
    // we came back"). Nothing is simulated while a page is away. At the freeze each fire gets the game time it dies at (DiesAt), from
    // its own wood and burn rates; at the thaw every hot segment is moved on to "now" in one closed step of the model's own rule:
    //   flaming: the root of the wood falls evenly, d(sqrt kg)/dt = -sqrt(kg0) / life * burnSpeed * rate, down to emberShare of kg0;
    //   embers: the glowing share burns away, dkg/dt = -min(kg, emberShare * kg0) / emberLife * burnSpeed * rate (exponential once
    //   under it) until 2 % of kg0 is left: ash.
    // Past DiesAt the fire is out (its pieces ash or charred, as the model leaves them); before it, it resumes with the wood and kW
    // it would have now. The rates are those at the freeze (the wind it had then; embers away from the wind: rate 1).
    // Left out while away: the snow that falls on it, the wind changing, wetness and drying, the pile's own feed (a piece that would
    // drop to embers early because its neighbours went out flames on to its ember share), cooling of embers (their heat is kept), new
    // pieces catching (a fire never spreads while away) and thrown embers.
    public sealed partial class WoodFireRig
    {
        public int AwayPagesBack { get; private set; }
        public int AwayFiresOut { get; private set; }
        public int AwayFiresResumed { get; private set; }
        public double LastAwayS { get; private set; }

        // seconds (game) this hot segment has left, by the model's rule with its rates now; 0 if it is not hot
        public double SegLeftS(in WoodSeg g, float cm)
        {
            var s = W.Set; float life = W.LifeS(cm), eLife = Mathf.Max(1f, life * s.emberLifeShare), bs = Mathf.Max(1e-4f, s.burnSpeed);
            float k0 = Mathf.Max(1e-6f, g.Kg0), eKg = s.emberShare * k0, end = 0.02f * k0, kg = g.Kg, re;
            double t = 0;
            if (g.S == SegState.Burning)
            {
                float k = Mathf.Sqrt(k0) / life * bs * Mathf.Max(1e-3f, g.Rate);
                if (kg > eKg) { t += (Mathf.Sqrt(kg) - Mathf.Sqrt(eKg)) / k; kg = eKg; }
                re = 1f;
            }
            else if (g.S == SegState.Ember) re = Mathf.Max(1e-3f, g.Rate);
            else return 0;
            double lin = eKg / eLife * bs * re;
            if (kg > eKg) { t += (kg - eKg) / lin; kg = eKg; }
            if (kg > end) t += Math.Log(kg / end) * eLife / (bs * re);
            return t;
        }

        // the segment moved on by dt game seconds (closed form; flames -> embers -> ash)
        public void Advance(ref WoodSeg g, float cm, double dt)
        {
            if (dt <= 0 || (g.S != SegState.Burning && g.S != SegState.Ember)) return;
            var s = W.Set; float life = W.LifeS(cm), eLife = Mathf.Max(1f, life * s.emberLifeShare), bs = Mathf.Max(1e-4f, s.burnSpeed);
            float k0 = Mathf.Max(1e-6f, g.Kg0), eKg = s.emberShare * k0, end = 0.02f * k0;
            if (g.S == SegState.Burning)
            {
                float k = Mathf.Sqrt(k0) / life * bs * Mathf.Max(1e-3f, g.Rate), was = g.Kg;
                double tb = g.Kg > eKg ? (Mathf.Sqrt(g.Kg) - Mathf.Sqrt(eKg)) / k : 0;
                if (dt < tb) { float r = Mathf.Sqrt(g.Kg) - (float)(k * dt); g.Kg = r * r; if (was > 0f) g.Water *= g.Kg / was; return; }
                dt -= tb; g.Kg = Mathf.Min(g.Kg, eKg); if (was > 0f) g.Water *= g.Kg / was;
                g.S = SegState.Ember; g.Heat = 1f; g.Rate = 1f;
            }
            float re = Mathf.Max(1e-3f, g.Rate); double lin = eKg / eLife * bs * re;
            if (g.Kg > eKg)
            {
                double tl = (g.Kg - eKg) / lin;
                if (dt < tl) { g.Kg -= (float)(dt * lin); return; }
                dt -= tl; g.Kg = eKg;
            }
            g.Kg = (float)(g.Kg * Math.Exp(-dt * bs * re / eLife));
            if (g.Kg <= end) { g.S = SegState.Ash; g.Kg = 0f; g.Kw = 0f; g.Heat = 0f; }
        }

        // the kW the model gives a segment at its state and rates (as in its step 1)
        float SegKw(in WoodSeg g, float cm)
        {
            var s = W.Set; float life = W.LifeS(cm), eLife = Mathf.Max(1f, life * s.emberLifeShare);
            if (g.S == SegState.Burning) return s.kjPerKg * 2f * Mathf.Sqrt(g.Kg0 * g.Kg) / life * g.Rate;
            if (g.S == SegState.Ember) return s.kjPerKg * Mathf.Min(g.Kg, s.emberShare * g.Kg0) / eLife * Mathf.Clamp01(g.Heat) * g.Rate;
            return 0f;
        }

        // the fire each hot segment belongs to: the nearest of the page's fires (all relative to the page's corner)
        static int NearestFire(FrozenPage f, Vector3 at)
        {
            int best = -1; float bd = float.MaxValue;
            for (int i = 0; i < f.Fires.Count; i++) { var d = f.Fires[i].At - at; float m = d.x * d.x + d.z * d.z; if (m < bd) { bd = m; best = i; } }
            return best;
        }

        // at the freeze (and after a load): each fire's death time = its last hot segment's
        void SetDeath(FrozenPage f)
        {
            var left = new double[f.Fires.Count]; double pageLeft = 0;
            foreach (var p in f.Pieces)
            {
                p.Layout();
                for (int i = 0; i < p.S.Length; i++)
                {
                    double l = SegLeftS(p.S[i], p.Cm); if (l <= 0) continue; pageLeft = Math.Max(pageLeft, l);
                    int k = NearestFire(f, p.S[i].At); if (k >= 0) left[k] = Math.Max(left[k], l);
                }
            }
            for (int i = 0; i < f.Fires.Count; i++) { var r = f.Fires[i]; r.DiesAt = f.FrozenAt + left[i]; r.FrozeKw = r.Kw; r.FrozeKg = r.WoodKg; f.Fires[i] = r; }
            f.DiesAt = f.FrozenAt + pageLeft;
        }

        // the hot wood (kg) the page's fires would have at game time t (gates: the prediction)
        public float HotKgAt(FrozenPage f, double t)
        {
            float kg = 0f;
            foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; if (g.S != SegState.Burning && g.S != SegState.Ember) continue; Advance(ref g, p.Cm, t - f.FrozenAt); if (g.S != SegState.Ash) kg += g.Kg; }
            return kg;
        }

        // at the thaw: every hot segment moved on to now; each fire's numbers made what they are now (out past its death time)
        void CatchUp(FrozenPage f, Vector3 corner, double frozenAt, double now)
        {
            double dt = now - frozenAt; LastAwayS = dt; AwayPagesBack++; if (dt <= 0) return;
            var kw = new float[f.Fires.Count]; var lost = new float[f.Fires.Count];
            foreach (var p in f.Pieces)
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S != SegState.Burning && g.S != SegState.Ember) continue;
                    float was = g.Kg; Advance(ref g, p.Cm, dt); g.Kw = SegKw(g, p.Cm); p.S[i] = g;
                    int k = NearestFire(f, g.At - corner); if (k >= 0) { kw[k] += g.Kw; lost[k] += was - g.Kg; }
                }
            for (int i = 0; i < f.Fires.Count; i++)
            {
                var r = f.Fires[i]; bool dead = now >= r.DiesAt; r.Kw = dead ? 0f : kw[i]; r.WoodKg = Mathf.Max(0f, r.WoodKg - lost[i]); f.Fires[i] = r;
                if (dead) AwayFiresOut++; else AwayFiresResumed++;
            }
        }
    }
}
