using System;
using UnityEngine;

namespace GE.Survival.Fire
{
    // CUT-1 (Lead 12-12, the cutting sketch with the director's numbers): the old Survival_Fire felling and cutting rules on WoodFire
    // pieces (density 500, WoodFire.MakeOf). Every count is axe swings (Dig2Rig tool 5), doubled from the sketch (swingScale 2): a thick
    // 40 cm dead tree is about 180 swings in all (fell + rounds + split), about 3 min; thin poles stay quick (1-2 swings a cut).
    // A standing tree tapers from the butt to the top. Felled, the part of it 15 cm and thicker lies as one stem (a "trunk" piece, its
    // butt at the A end), the thinner top drops as one pole, the dead lower branches as branches, sticks and twigs. The axe takes the
    // NEXT round off the butt end (0.33 m); a stem thinner than 15 cm is cut into 0.7 m lengths instead. A round 20 cm and thicker
    // splits into 6 logs; a thinner one is already log-sized and burns as it is.
    [Serializable]
    public sealed class WoodCutSettings
    {
        [Tooltip("CUT-1 Lead: every swing count below is this x the sketch's (2 = doubled)")] public float swingScale = 2f;
        [Tooltip("CUT-1b director 12-12: every cut needed (fell, cut, split) x this on top, thin one-swing cuts too; change it live")] public float workMul = 2f;
        [Tooltip("CUT-1c director 12-13: a cross cut through a stem oneSwingDiaM or thicker (bucking a felled tree) x this on top of workMul; thin cuts and felling keep workMul alone")] public float buckMul = 0.6f;
        [Tooltip("CUT-1c director 12-13: splitting a round x this on top of workMul (the same share as buckMul)")] public float splitMul = 0.6f;
        [Tooltip("Swings to fell a tree fullDiaM thick (by its cross-section: (dia / fullDiaM)^2), before swingScale")] public float fellSwings = 6f;
        [Tooltip("Never fewer than this to fell (a thin pole), swings")] [Min(1)] public int fellMin = 2;
        [Tooltip("Swings per cut through fullDiaM or thicker, before swingScale (between oneSwingDiaM and this: scaled from 1)")] public float cutSwings = 4f;
        [Tooltip("A cut through a stem thinner than this is one swing (thin poles stay quick), m")] public float oneSwingDiaM = 0.15f;
        [Tooltip("From this thickness a cut takes cutSwings, m")] public float fullDiaM = 0.4f;
        [Tooltip("Swings to split a round splitMinDiaM thick, before swingScale")] public float splitSwingsThin = 2f;
        [Tooltip("... and a round fullDiaM thick")] public float splitSwingsFull = 4.5f;
        [Tooltip("A round thinner than this is not split (it is log-sized already), m")] public float splitMinDiaM = 0.2f;
        [Tooltip("A split round falls into this many logs (the director's 6)")] [Min(2)] public int logsPerSplit = 6;
        [Tooltip("One round off the butt end, m (a stove length)")] public float roundM = 0.33f;
        [Tooltip("A stem thinner than oneSwingDiaM is cut into lengths this long, m")] public float poleCutM = 0.7f;
        [Tooltip("A rest shorter than this goes with the last piece (no cut), m")] public float minRestM = 0.25f;
        [Tooltip("Felled, the top thinner than this drops as one pole (no notches on it), m")] public float topPoleDiaM = 0.15f;
        [Tooltip("Dead lower branches that snap off a fullDiaM tree on the fall: branches, sticks, twigs (scaled by dia / fullDiaM)")] public Vector3Int crown = new Vector3Int(4, 6, 6);
        [Tooltip("Wood density, kg/m3 (WoodFire's: Lead call, stays 500)")] public float density = 500f;
    }

    // a lying stem's taper, from the butt (the piece's A end) to its top (B end)
    public struct Stem { public float ButtCm, TopCm, Len; }

    public struct TreeTotals
    {
        public int Fell, Cuts, CutSwings, Splits, SplitSwings, Rounds, Logs, Small; public float StemKg, TopKg, CrownKg;
        public int All => Fell + CutSwings + SplitSwings;
    }

    public static class WoodCut
    {
        static float Work(WoodCutSettings s) => Mathf.Max(0.01f, s.workMul);
        static int Scaled(WoodCutSettings s, float n, float extra = 1f) => Mathf.Max(1, Mathf.RoundToInt(n * s.swingScale * Work(s) * Mathf.Max(0.01f, extra)));
        public static int FellSwings(WoodCutSettings s, float diaM) { float k = diaM / s.fullDiaM; return Mathf.Max(Mathf.Max(1, Mathf.RoundToInt(s.fellMin * Work(s))), Mathf.RoundToInt(s.swingScale * s.fellSwings * k * k * Work(s))); }
        public static int CutSwings(WoodCutSettings s, float diaM)
        {
            if (diaM < s.oneSwingDiaM) return Mathf.Max(1, Mathf.RoundToInt(Work(s)));
            if (diaM >= s.fullDiaM) return Scaled(s, s.cutSwings, s.buckMul);
            return Scaled(s, Mathf.Lerp(1f, s.cutSwings, (diaM - s.oneSwingDiaM) / Mathf.Max(1e-4f, s.fullDiaM - s.oneSwingDiaM)), s.buckMul);
        }
        // 0 = this round is not split
        public static int SplitSwings(WoodCutSettings s, float diaM)
        {
            if (diaM < s.splitMinDiaM) return 0;
            return Scaled(s, Mathf.Lerp(s.splitSwingsThin, s.splitSwingsFull, (diaM - s.splitMinDiaM) / Mathf.Max(1e-4f, s.fullDiaM - s.splitMinDiaM)), s.splitMul);
        }
        public static bool CanSplit(WoodCutSettings s, float diaM) => diaM >= s.splitMinDiaM;
        public static float DiaCmAt(in Stem st, float m) => Mathf.Lerp(st.ButtCm, st.TopCm, st.Len > 1e-4f ? Mathf.Clamp01(m / st.Len) : 0f);
        // the next cut, metres from the butt: a round on a thick stem, a length on a thin one; -1 = nothing left to cut (the rest is one piece)
        public static float NextCutM(WoodCutSettings s, in Stem st)
        {
            float m = st.ButtCm >= s.oneSwingDiaM * 100f ? s.roundM : s.poleCutM;
            return st.Len - m < s.minRestM ? -1f : m;
        }
        public static float FrustumKg(WoodCutSettings s, float aCm, float bCm, float len) { float r1 = aCm / 200f, r2 = bCm / 200f; return s.density * Mathf.PI / 3f * len * (r1 * r1 + r1 * r2 + r2 * r2); }
        // the cylinder thickness that holds kg over len (WoodFire pieces are cylinders), cm
        public static float EqCm(WoodCutSettings s, float kg, float len) => 200f * Mathf.Sqrt(Mathf.Max(0f, kg) / (s.density * Mathf.PI * Mathf.Max(1e-4f, len)));
        // where a standing tree (butt -> top over height) is still topPoleDiaM thick, m from the butt (the stem's length)
        public static float StemLenM(WoodCutSettings s, float buttCm, float topCm, float heightM)
        {
            float t = topCm * 0.01f >= s.topPoleDiaM || buttCm * 0.01f < s.topPoleDiaM ? 1f : Mathf.InverseLerp(buttCm, topCm, s.topPoleDiaM * 100f);
            return heightM * t;
        }
        public static Vector3Int CrownOf(WoodCutSettings s, float diaM)
        {
            float k = diaM / s.fullDiaM;
            return new Vector3Int(Mathf.RoundToInt(s.crown.x * k), Mathf.RoundToInt(s.crown.y * k), Mathf.Max(1, Mathf.RoundToInt(s.crown.z * k)));
        }
        // what one tree gives and costs, every swing counted (the gate, the tests and the tuning read it)
        public static TreeTotals Totals(WoodCutSettings s, float buttCm, float topCm, float heightM)
        {
            var t = new TreeTotals { Fell = FellSwings(s, buttCm * 0.01f) };
            float stemLen = StemLenM(s, buttCm, topCm, heightM);
            var st = new Stem { ButtCm = buttCm, TopCm = Mathf.Lerp(buttCm, topCm, stemLen / Mathf.Max(1e-4f, heightM)), Len = stemLen };
            t.StemKg = FrustumKg(s, st.ButtCm, st.TopCm, st.Len); t.TopKg = FrustumKg(s, st.TopCm, topCm, heightM - stemLen);
            for (int guard = 0; guard < 200; guard++)
            {
                float m = NextCutM(s, st);
                float pieceLen = m < 0f ? st.Len : m, midCm = DiaCmAt(st, pieceLen * 0.5f);
                if (m >= 0f) { t.Cuts++; t.CutSwings += CutSwings(s, DiaCmAt(st, m) * 0.01f); }
                if (st.ButtCm >= s.oneSwingDiaM * 100f)
                {
                    t.Rounds++; int sp = SplitSwings(s, midCm * 0.01f);
                    if (sp > 0) { t.Splits++; t.SplitSwings += sp; t.Logs += s.logsPerSplit; } else t.Small++;
                }
                if (m < 0f) break;
                float nb = DiaCmAt(st, m); st = new Stem { ButtCm = nb, TopCm = st.TopCm, Len = st.Len - m };
            }
            return t;
        }
    }
}
