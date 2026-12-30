using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.CharcoalSheetRows))]

namespace GE.Survival.Loop
{
    // CHARCOAL-1 (the director 30 Dec, "easier method"): the charred wood left in a dead fire turns to charcoal.
    // A fire that burnt everything leaves none. No key, no kiln: the lumps lie where the wood lay and are taken like any piece.
    // A lump is a WoodPiece of the kind "charcoal", so the fire, the hands, the pack and the save need no rule of their own.
    // All weights here are the fire's own (the fire counts wood at half its drawn thickness).
    // Behind fire.charcoal, off: this object does not exist.
    [Serializable]
    public sealed class CharcoalSettings
    {
        public float yield = 0.25f;
        public float waitS = 60f;
        public float heatX = 2.3f;
        public float burnCm = 12f;
        public float lumpCm = 6f;
        public float lumpM = 0.2f;
        public float nearM = 1.5f;
    }

    static class CharcoalSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<CharcoalSettings>(() => new[] { LoopCharcoal.S });
            SheetRows.H<CharcoalSettings>("fire.charcoal_yield", s => s.yield, (s, v) => s.yield = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_wait_s", s => s.waitS, (s, v) => s.waitS = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_heat_x", s => s.heatX, (s, v) => s.heatX = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_burn_cm", s => s.burnCm, (s, v) => s.burnCm = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_lump_cm", s => s.lumpCm, (s, v) => s.lumpCm = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_lump_m", s => s.lumpM, (s, v) => s.lumpM = v);
            SheetRows.H<CharcoalSettings>("fire.charcoal_near_m", s => s.nearM, (s, v) => s.nearM = v);
            SheetRows.SwStatic("fire.charcoal", () => LoopCharcoal.On, v => LoopCharcoal.On = v);
        }
    }

    // the rule, no scene in it (tested alone)
    public sealed class CharcoalRule
    {
        public const string Kind = "charcoal";

        readonly CharcoalSettings set;
        readonly List<Vector3> hot = new List<Vector3>();
        readonly List<WoodPiece> ripe = new List<WoodPiece>();
        readonly List<WoodPiece> pile = new List<WoodPiece>();
        // the charred pieces of a fire, and since when nothing near them glows
        Dictionary<int, float> quiet = new Dictionary<int, float>();
        Dictionary<int, float> next = new Dictionary<int, float>();

        public CharcoalRule(CharcoalSettings set)
        {
            this.set = set;
        }

        public void Clear() => quiet.Clear();

        // its fire died this long ago while he was away
        public void Dead(WoodPiece p, float since) => quiet[p.Id] = since;

        static bool Coal(in WoodSeg g) => g.S == SegState.Cold && g.Charred && g.Kg > 0f;

        static bool Free(WoodPiece p, WoodPiece dragged) => !p.Held && !p.Carried && !p.Fixed && !p.Stone && p != dragged && p.Kind != Kind;

        static float CoalKg(WoodPiece p)
        {
            float kg = 0f;
            foreach (var g in p.S) if (Coal(g)) kg += g.Kg;
            return kg;
        }

        bool ByHeat(WoodPiece p)
        {
            foreach (var g in p.S)
            {
                foreach (var h in hot) if ((h - g.At).sqrMagnitude <= set.nearM * set.nearM) return true;
            }
            return false;
        }

        // lay: a lump of this many kg at a point, lying this way. Returns how many it laid
        public int Look(WoodFire w, float now, WoodPiece dragged, Action<Vector3, Vector3, float> lay)
        {
            hot.Clear();
            ripe.Clear();
            next.Clear();
            foreach (var p in w.Pieces)
            {
                if (p.Held || !p.AnyHot) continue;
                foreach (var g in p.S) if (g.S == SegState.Burning || g.S == SegState.Ember) hot.Add(g.At);
            }
            foreach (var p in w.Pieces)
            {
                // taken up and laid somewhere else, it is a charred stick again and no fire's
                if (!Free(p, dragged)) continue;
                bool known = quiet.TryGetValue(p.Id, out float since);
                if (hot.Count > 0 && ByHeat(p))
                {
                    next[p.Id] = now;
                    continue;
                }
                if (!known) continue;
                next[p.Id] = since;
                if (now - since >= set.waitS && CoalKg(p) > 0f) ripe.Add(p);
            }
            (quiet, next) = (next, quiet);
            int laid = 0;
            while (ripe.Count > 0) laid += Turn(w, lay);
            return laid;
        }

        // the wood of one dead fire: what lies within reach of the first piece
        int Turn(WoodFire w, Action<Vector3, Vector3, float> lay)
        {
            var mid = ripe[0].Mid;
            pile.Clear();
            for (int k = ripe.Count - 1; k >= 0; k--)
            {
                if ((ripe[k].Mid - mid).magnitude > set.nearM) continue;
                pile.Add(ripe[k]);
                ripe.RemoveAt(k);
            }
            float kg = 0f;
            foreach (var p in pile) kg += CoalKg(p);
            float lump = LumpKg(set);
            int n = Mathf.FloorToInt(kg * set.yield / lump + 0.5f);
            // too little for one lump (a lone stick's end): it stays the charred wood it is
            if (n == 0) return 0;
            for (int k = 0; k < n; k++)
            {
                float yaw = k * 137.5f * Mathf.Deg2Rad;
                lay(AtShare((k + 0.5f) / n * kg), new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), lump);
            }
            foreach (var p in pile) Used(w, p);
            return n;
        }

        // the point where this much of the pile's charred wood is counted: the lumps lie where the wood lay
        Vector3 AtShare(float kg)
        {
            foreach (var p in pile)
            {
                foreach (var g in p.S)
                {
                    if (!Coal(g)) continue;
                    kg -= g.Kg;
                    if (kg <= 0f) return g.At;
                }
            }
            return pile[0].Mid;
        }

        // the charred parts are gone, as if burnt; a piece with fresh wood left keeps it
        void Used(WoodFire w, WoodPiece p)
        {
            quiet.Remove(p.Id);
            for (int i = 0; i < p.S.Length; i++)
            {
                if (!Coal(p.S[i])) continue;
                p.S[i].S = SegState.Ash;
                p.S[i].Kg = 0f;
                p.S[i].Water = 0f;
                p.S[i].SnowKg = 0f;
                p.S[i].Heat = 0f;
                p.S[i].Kw = 0f;
            }
            if (p.AllAsh) w.Pieces.Remove(p);
            else w.Moved(p);
        }

        // the weight a lump of this size has: the density is Tables/materials.csv
        public static float LumpKg(CharcoalSettings s)
        {
            float r = s.lumpCm / 200f;
            return Mathf.PI * r * r * s.lumpM * Materials.KgM3(Kind, 250f);
        }

        // charred from the start: a match does not take, a fire lights it
        public static WoodPiece Lump(WoodFire w, CharcoalSettings s, Vector3 at, Vector3 dir, float kg)
        {
            var half = dir * (s.lumpM * 0.5f);
            var p = w.MakeOf(Kind, s.lumpCm, s.lumpM, 0f, at - half, at + half);
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].Kg = kg / p.S.Length;
                p.S[i].Kg0 = kg / p.S.Length;
                p.S[i].Charred = true;
            }
            return p;
        }
    }

    public sealed class LoopCharcoal : MonoBehaviour
    {
        const float LookEveryS = 2f;

        public static readonly CharcoalSettings S = new CharcoalSettings();
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                if (Application.isPlaying) Match();
            }
        }
        public static LoopCharcoal I { get; private set; }
        public int Laid { get; private set; }

        CharcoalRule rule;
        WoodFireRig rig;
        WoodFire fire;
        float nextLook;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Charcoal", typeof(LoopCharcoal)));
            if (!on && I) Destroy(I.gameObject);
        }

        static float Heat(string kind) => kind == CharcoalRule.Kind ? S.heatX : 1f;
        static float Thick(string kind) => kind == CharcoalRule.Kind ? S.burnCm / S.lumpCm : 1f;

        void Awake()
        {
            I = this;
            rule = new CharcoalRule(S);
            FuelHeat.Of = Heat;
            FuelHeat.Thick = Thick;
        }

        void OnDestroy()
        {
            if (FuelHeat.Of == Heat) FuelHeat.Of = null;
            if (FuelHeat.Thick == Thick) FuelHeat.Thick = null;
            if (rig) rig.PageBack -= OnBack;
            if (I == this) I = null;
        }

        void Update()
        {
            if (!rig)
            {
                rig = FindAnyObjectByType<WoodFireRig>();
                if (rig) rig.PageBack += OnBack;
            }
            if (!rig || rig.W == null) return;
            if (rig.W != fire)
            {
                fire = rig.W;
                rule.Clear();
                nextLook = 0f;
            }
            if (rig.SceneS < nextLook) return;
            nextLook = rig.SceneS + LookEveryS;
            int n = rule.Look(fire, rig.SceneS, rig.Dragged, Lay);
            if (n == 0) return;
            Laid += n;
            Debug.Log($"CHARCOAL: a dead fire left {n} lumps");
        }

        void Lay(Vector3 at, Vector3 dir, float kg)
        {
            var p = CharcoalRule.Lump(fire, S, at, dir, kg);
            fire.Pieces.Add(p);
            rig.PlaceAt(p, at, dir);
        }

        // a fire that died while he was away has lain cold since then
        void OnBack(WoodFireRig.FrozenPage page, Vector3 corner)
        {
            if (page.Fires.Count == 0) return;
            foreach (var p in page.Pieces)
            {
                foreach (var f in page.Fires)
                {
                    if (f.Kw > 0f || (p.Mid - f.At - corner).magnitude > S.nearM) continue;
                    rule.Dead(p, rig.SceneS - S.waitS);
                    break;
                }
            }
        }
    }
}
