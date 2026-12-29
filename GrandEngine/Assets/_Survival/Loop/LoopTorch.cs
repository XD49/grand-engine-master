using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Hold;
using GE.Survival.One;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.TorchSheetRows))]

namespace GE.Survival.Loop
{
    // TORCH-1 (the director, 12-29): "it turns into a torch, and it slowly burns down that, and if it reaches our hand, it's burn
    // our hand and we have to let go". A burning stick in the hands burns from its far end toward the hand.
    // The one number is how much of the stick is left. It is not kept here: it is read from the stick's own parts every step
    // (wood left over wood at the start) and written back, filled from the hand's end. So the stick always weighs what it is,
    // and dropped, thrown, saved or laid in a fire it needs no rule of its own.
    // What is kept here is only the look (the length drawn) and the hand.
    // Behind fire.torch, off: the three hooks in the fire are empty.
    [Serializable]
    public sealed class TorchSettings
    {
        public float burnGs = 0.375f;
        public float fadeS = 3f;
        public float flameM = 0.12f;
        public float handM = 0.06f;
        public float warnM = 0.08f;
        public float hurt = 2f;
        public float pullM = 0.12f;
    }

    static class TorchSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<TorchSettings>(() => new[] { LoopTorch.S });
            SheetRows.H<TorchSettings>("fire.torch_burn_g_s", s => s.burnGs, (s, v) => s.burnGs = v);
            SheetRows.H<TorchSettings>("fire.torch_fade_s", s => s.fadeS, (s, v) => s.fadeS = v);
            SheetRows.H<TorchSettings>("fire.torch_flame_m", s => s.flameM, (s, v) => s.flameM = v);
            SheetRows.H<TorchSettings>("fire.torch_hand_m", s => s.handM, (s, v) => s.handM = v);
            SheetRows.H<TorchSettings>("fire.torch_warn_m", s => s.warnM, (s, v) => s.warnM = v);
            SheetRows.H<TorchSettings>("fire.torch_hurt", s => s.hurt, (s, v) => s.hurt = v);
            SheetRows.H<TorchSettings>("fire.torch_pull_m", s => s.pullM, (s, v) => s.pullM = v);
            SheetRows.SwStatic("fire.torch", () => LoopTorch.On, v => LoopTorch.On = v);
        }
    }

    // the burn front as numbers, no scene in it (tested alone)
    public static class TorchRule
    {
        // the part j places from the hand's end
        public static int Part(WoodPiece p, bool handAtA, int j) => handAtA ? j : p.S.Length - 1 - j;

        // the share of the stick's wood that is left, 0 .. 1: the burn front, from the hand's end
        public static float Left(WoodPiece p)
        {
            float kg = 0f;
            float kg0 = 0f;
            foreach (var s in p.S)
            {
                kg += s.Kg;
                kg0 += s.Kg0;
            }
            return kg0 > 0f ? Mathf.Clamp01(kg / kg0) : 0f;
        }

        // the part the front stands in, counted from the hand's end
        public static int Front(WoodPiece p, float left) => Mathf.Clamp(Mathf.CeilToInt(left * p.S.Length - 1e-4f) - 1, 0, p.S.Length - 1);

        // the wood that is left lies from the hand's end up to the front: a part the front has passed is ash
        public static void Write(WoodPiece p, bool handAtA, float left, float cool)
        {
            int n = p.S.Length;
            int front = Front(p, left);
            for (int j = 0; j < n; j++)
            {
                int i = Part(p, handAtA, j);
                var g = p.S[i];
                float wet = g.Wet;
                g.Kg = g.Kg0 * Mathf.Clamp01(left * n - j);
                g.Q = 0f;
                if (j > front)
                {
                    g.S = SegState.Ash;
                    g.Kg = 0f;
                    g.Water = 0f;
                    g.SnowKg = 0f;
                    g.Kw = 0f;
                    g.Heat = 0f;
                }
                else if (j == front)
                {
                    g.S = SegState.Burning;
                    g.Heat = 1f;
                    g.Charred = true;
                    g.Water = 0f;
                }
                else
                {
                    if (g.S != SegState.Cold) g.Charred = true;
                    g.S = SegState.Cold;
                    g.Kw = 0f;
                    g.Water = wet * g.Kg;
                    g.Heat = Mathf.Max(0f, g.Heat - cool);
                }
                p.S[i] = g;
            }
        }

        // How long the stick is drawn and which end is the hand's, kept in the parts themselves, so it comes back with a page or a save.
        // It stands as a number under 0 in P of the parts that do not burn: the fire writes P (0 and up) in hot parts only, and the save keeps it
        public static void Mark(WoodPiece p, bool handAtA, float drawn)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                if (p.S[i].S != SegState.Cold && p.S[i].S != SegState.Ash) continue;
                p.S[i].P = -(handAtA ? drawn : drawn + 2f);
            }
        }

        public static bool Marked(WoodPiece p, out bool handAtA, out float drawn)
        {
            handAtA = true;
            drawn = 1f;
            foreach (var s in p.S)
            {
                if (s.P >= 0f) continue;
                handAtA = s.P > -2f;
                drawn = Mathf.Clamp01(handAtA ? -s.P : -s.P - 2f);
                return true;
            }
            return false;
        }

        // what the flame of a whole part gives, burning alone, as today's held stick
        public static float FlameKw(WoodFire w, WoodPiece p, int i) => w.Set.kjPerKg * 2f * p.S[i].Kg0 / w.LifeS(p.FireCm) * w.Set.aloneBurn;

        // the light and warmth of a held stick that burns all along, as today: the torch gives it all from its front
        public static float WholeKw(WoodFire w, WoodPiece p)
        {
            float kw = 0f;
            for (int i = 0; i < p.S.Length; i++) kw += FlameKw(w, p, i);
            return kw;
        }

        // The flame stands on the last bit of the stick. When less than that bit is free of the hand, the flame, its light and its
        // warmth get smaller (shorter and lower, so by the square): whole until then, nothing when the torch is spent. The burning is not slower for it
        public static float FlameShare(float freeM, float flameM, float handM)
        {
            float k = Mathf.Clamp01((freeM + handM) / Mathf.Max(0.01f, flameM + handM));
            return k * k;
        }

        // a small fire's own rule: the flame keeps if its own heat and its neighbours' cover the need, which grows with the wind
        public static bool Keeps(WoodFire w, WoodPiece p, int i, float windMs)
        {
            return p.S[i].QOther + OwnKw(w, p, i) >= w.KeepNeed(p.Cm) * (1f + w.Set.windKeep * windMs);
        }

        // the wind that blows it out, m/s
        public static float OutAtMs(WoodFire w, WoodPiece p)
        {
            return (OwnKw(w, p, 0) / Mathf.Max(1e-6f, w.KeepNeed(p.Cm)) - 1f) / Mathf.Max(1e-6f, w.Set.windKeep);
        }

        // the heat the flame gives back to its own wood. Judged at the stick's own thickness, without fire.fat_sticks:
        // the thicker the wood counts, the more heat it asks to stay alight, and a fat torch went out in the light wind of any night
        static float OwnKw(WoodFire w, WoodPiece p, int i)
        {
            float thin = p.Cm / Mathf.Max(0.1f, p.FireCm);
            return w.Set.selfShare * w.Set.kjPerKg * 2f * p.S[i].Kg0 * thin * thin / w.LifeS(p.Cm);
        }
    }

    public sealed class LoopTorch : MonoBehaviour
    {
        public sealed class Torch
        {
            public bool HandAtA;
            public bool Alight;
            public float Drawn = 1f;
            public float FadeS;
            public float Kw0;
            public float KgAtDrop;
            public float FlameFrom;
            public float Thin = 1f;
            public Color Wood;
            public bool HasWood;
        }

        public static readonly TorchSettings S = new TorchSettings();
        public static LoopTorch I { get; private set; }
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

        public readonly Dictionary<WoodPiece, Torch> Torches = new Dictionary<WoodPiece, Torch>();
        public int Warnings { get; private set; }
        public int Hurts { get; private set; }
        public int BlownOut { get; private set; }
        public int Spent { get; private set; }
        WoodFireRig rig;
        ColdBody cold;
        OneRig one;
        WoodPiece warned;
        float nextHurt;
        float jerkT = -9f;
        float jerkK;
        float nextTidy;
        readonly List<WoodPiece> gone = new List<WoodPiece>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Torch", typeof(LoopTorch)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            TorchHook.Step = Step;
            TorchHook.Foot = Foot;
            TorchHook.Look = Look;
        }

        void OnDestroy()
        {
            TorchHook.Step = null;
            TorchHook.Foot = null;
            TorchHook.Look = null;
            HoldRig.HandPull = 0f;
            if (I == this) I = null;
        }

        bool Ready(WoodFire w)
        {
            if (!rig) rig = FindAnyObjectByType<WoodFireRig>();
            return rig && rig.W == w;
        }

        // how far along the stick the hand holds it, from the hand's end, m (-1: it is not in the hand itself)
        float GripM(WoodPiece p, Torch t)
        {
            if (p != rig.Live || rig.Hold == null || rig.Hold.Mover == null) return -1f;
            return Vector3.Distance(rig.Hold.Mover.GripPoint, t.HandAtA ? p.A : p.B);
        }

        // ---------------- the burning, in the fire's own step ----------------
        bool Step(WoodFire w, WoodPiece p, float dt, float windMs)
        {
            if (p.Kind != "stick" || !Ready(w)) return false;
            bool known = Known(p, out var t);
            if (!known && !p.Held) return false;
            if (!p.Held || !rig.Hands.Contains(p))
            {
                if (known && t.Alight) LetGo(p, t);
                return false;
            }
            if (!Array.Exists(p.S, s => s.S == SegState.Burning))
            {
                if (known) t.Alight = false;
                return false;
            }
            if (!known) Torches[p] = t = new Torch();
            if (!t.Alight) Take(p, t, known);
            float left = Mathf.Max(0f, TorchRule.Left(p) - S.burnGs * 0.001f * dt / Mathf.Max(1e-4f, FullKg(p)));
            float cool = dt / Mathf.Max(0.05f, S.fadeS);
            t.FadeS += dt;
            float fade = Mathf.Clamp01(t.FadeS / Mathf.Max(0.05f, S.fadeS));
            TorchRule.Write(p, t.HandAtA, left, cool);
            int i = TorchRule.Part(p, t.HandAtA, TorchRule.Front(p, left));
            var g = p.S[i];
            g.Rate = w.Set.aloneBurn;
            float grip = GripM(p, t);
            float share = grip >= 0f ? TorchRule.FlameShare(left * p.Len - grip, S.flameM, S.handM) : 1f;
            g.Kw = Mathf.Lerp(t.Kw0, TorchRule.WholeKw(w, p), fade) * share;
            g.At = Along(p, t, Mathf.Max(0f, Mathf.Min(t.Drawn, 1f) - S.flameM * 0.5f / p.Len));
            bool keeps = TorchRule.Keeps(w, p, i, windMs);
            bool spent = grip >= 0f ? left * p.Len <= Mathf.Max(0.02f, grip - S.handM) : left * p.Len <= 0.02f;
            if (!keeps)
            {
                g.S = SegState.Ember;
                BlownOut++;
            }
            if (spent)
            {
                // the end of the torch: a charred stub in the hand
                g.S = SegState.Cold;
                g.Heat = 0f;
                g.Kw = 0f;
                g.CanCatch = false;
                Spent++;
            }
            p.S[i] = g;
            if (!keeps || spent)
            {
                t.Alight = false;
                t.KgAtDrop = p.Kg;
            }
            return true;
        }

        static float FullKg(WoodPiece p)
        {
            float kg = 0f;
            foreach (var s in p.S) kg += s.Kg0;
            return kg;
        }

        // a burning stick has come into the hand: which end is the hand's, and what it looks like now
        void Take(WoodPiece p, Torch t, bool known)
        {
            int n = p.S.Length;
            var grip = p == rig.Live ? rig.Hold.Mover.GripPoint : p.A;
            bool atA = (grip - p.A).sqrMagnitude <= (grip - p.B).sqrMagnitude;
            // held near its middle: the end that burns less is the hand's
            float off = Vector3.Distance(grip, p.Mid) / Mathf.Max(0.01f, p.Len);
            if (off < 0.35f) atA = Hot(p.S[0]) == Hot(p.S[n - 1]) ? atA : Hot(p.S[0]) < Hot(p.S[n - 1]);
            if (!known || t.HandAtA != atA)
            {
                int last = n;
                while (last > 1 && p.S[TorchRule.Part(p, atA, last - 1)].S == SegState.Ash) last--;
                t.Drawn = last / (float)n;
            }
            t.HandAtA = atA;
            t.Alight = true;
            t.FadeS = 0f;
            t.HasWood = false;
            t.Kw0 = 0f;
            t.FlameFrom = 1f;
            for (int j = n - 1; j >= 0; j--)
            {
                var s = p.S[TorchRule.Part(p, atA, j)];
                if (s.S != SegState.Burning) continue;
                t.Kw0 += s.Kw;
                t.FlameFrom = j / (float)n;
            }
            t.Thin = Mathf.Sqrt(Mathf.Clamp(TorchRule.Left(p) / Mathf.Max(0.05f, t.Drawn), 0.2f, 1f));
        }

        static float Hot(in WoodSeg s) => s.S == SegState.Burning ? 2f : s.S == SegState.Ember ? 1.5f : s.S == SegState.Ash ? 3f : s.Heat;

        // out of the hand: from here the usual rules. A front that has nearly eaten its part has the next one alight too,
        // or the usual rules would call that part burnt down and put the flame out as it leaves the hand
        void LetGo(WoodPiece p, Torch t)
        {
            t.Alight = false;
            t.KgAtDrop = p.Kg;
            int f = TorchRule.Front(p, TorchRule.Left(p));
            var g = p.S[TorchRule.Part(p, t.HandAtA, f)];
            if (f == 0 || g.S != SegState.Burning || g.Kg > 2f * rig.W.Set.emberShare * g.Kg0) return;
            int i = TorchRule.Part(p, t.HandAtA, f - 1);
            p.S[i].S = SegState.Burning;
            p.S[i].Heat = 1f;
            p.S[i].Charred = true;
        }

        // ---------------- the look ----------------
        static Vector3 Along(WoodPiece p, Torch t, float share) => t.HandAtA ? Vector3.Lerp(p.A, p.B, share) : Vector3.Lerp(p.B, p.A, share);

        static int FrontNow(WoodPiece p, Torch t)
        {
            for (int j = p.S.Length - 1; j > 0; j--) if (p.S[TorchRule.Part(p, t.HandAtA, j)].S != SegState.Ash) return j;
            return 0;
        }

        // a torch of before: known still, or come back with a page or a save and read from its parts
        bool Known(WoodPiece p, out Torch t)
        {
            if (Torches.TryGetValue(p, out t)) return true;
            if (p.Kind != "stick" || !TorchRule.Marked(p, out bool handAtA, out float drawn)) return false;
            t = new Torch();
            t.HandAtA = handAtA;
            t.Drawn = drawn;
            t.KgAtDrop = Mathf.Max(p.Kg, drawn * FullKg(p));
            Torches[p] = t;
            return true;
        }

        void Foot(WoodPiece p, int part, ref Vector3 at, ref float len)
        {
            len = p.Len / p.S.Length;
            if (!Known(p, out var t)) return;
            int front = FrontNow(p, t);
            if (part != TorchRule.Part(p, t.HandAtA, front)) return;
            float tip = t.Drawn;
            float from = Mathf.Max(0f, tip - S.flameM / p.Len);
            // the flame leaves the hand's end first and draws together at the far end
            if (t.Alight) from = Mathf.Min(from, Mathf.Lerp(t.FlameFrom, from, Mathf.Clamp01(t.FadeS / Mathf.Max(0.05f, S.fadeS))));
            at = Along(p, t, (from + tip) * 0.5f);
            len = (tip - from) * p.Len;
        }

        void Look(WoodPiece p, int part, ref Vector3 at, ref Vector3 scale, ref Color col, ref Color glow)
        {
            if (!Known(p, out var t)) return;
            int n = p.S.Length;
            int front = FrontNow(p, t);
            int j = TorchRule.Part(p, t.HandAtA, part);
            var s = p.S[part];
            // the thickness of the whole stick: the front eats its length, not its girth
            float whole = scale.x / Mathf.Sqrt(Mathf.Clamp(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f, 0.2f, 1f));
            float r = whole * (t.Alight ? Mathf.Lerp(t.Thin, 1f, Mathf.Clamp01(t.FadeS / Mathf.Max(0.05f, S.fadeS))) : Mathf.Sqrt(Mathf.Clamp(p.Kg / Mathf.Max(1e-5f, t.KgAtDrop), 0.2f, 1f)));
            float tipFrom = Mathf.Max(0f, t.Drawn - S.flameM / p.Len);
            // one colour from the hand to the front: each part of burnt wood has its own shade of crust otherwise
            if (j == 0 && front > 0 && s.S == SegState.Cold)
            {
                t.Wood = col;
                t.HasWood = true;
            }
            else if (t.HasWood && j < front && s.S == SegState.Cold) col = t.Wood;
            if (n == 1 || j == front)
            {
                Set(p, t, tipFrom, t.Drawn, r * 0.96f, ref at, ref scale);
                return;
            }
            int body = front > 0 ? front - 1 : 1;
            if (j == body)
            {
                if (front == 0)
                {
                    col = t.HasWood ? t.Wood : new Color(0.12f, 0.1f, 0.09f);
                    glow = Color.black;
                }
                Set(p, t, front > 0 ? Mathf.Min(j / (float)n, tipFrom) : 0f, tipFrom, r, ref at, ref scale);
                return;
            }
            if (j > front)
            {
                scale = Vector3.zero;
                return;
            }
            Set(p, t, j / (float)n, Mathf.Min((j + 1) / (float)n, tipFrom), r, ref at, ref scale);
        }

        static void Set(WoodPiece p, Torch t, float from, float to, float wide, ref Vector3 at, ref Vector3 scale)
        {
            at = Along(p, t, (from + to) * 0.5f);
            float half = (to - from) * p.Len * 0.5f;
            // a disc of no thickness has no normals and glares white: a part with no length is not drawn at all
            scale = half < 0.002f ? Vector3.zero : new Vector3(wide, half, wide);
        }

        // ---------------- the hand ----------------
        void Update()
        {
            if (!rig) return;
            float dt = Time.deltaTime;
            foreach (var kv in Torches)
            {
                if (!kv.Value.Alight)
                {
                    // back under the usual rules: it never looks longer than the parts it has left
                    kv.Value.Drawn = Mathf.Min(kv.Value.Drawn, (FrontNow(kv.Key, kv.Value) + 1f) / kv.Key.S.Length);
                    TorchRule.Mark(kv.Key, kv.Value.HandAtA, kv.Value.Drawn);
                    continue;
                }
                float left = TorchRule.Left(kv.Key);
                kv.Value.Drawn = Mathf.MoveTowards(kv.Value.Drawn, left, dt / Mathf.Max(0.05f, S.fadeS));
            }
            Hand();
            HoldRig.HandPull = S.pullM * jerkK * Mathf.Clamp01(1f - (Time.time - jerkT) / 0.6f);
            if (Time.time < nextTidy) return;
            nextTidy = Time.time + 5f;
            gone.Clear();
            // one that left with its page comes back as the same piece: it is kept, unless there are very many
            foreach (var kv in Torches)
            {
                bool away = !rig.W.Pieces.Contains(kv.Key);
                if (kv.Key.AllAsh || away && (kv.Value.Alight || Torches.Count > 64)) gone.Add(kv.Key);
            }
            foreach (var p in gone) Torches.Remove(p);
        }

        // first the warning, then a small hurt each second for as long as he keeps holding it. It never leaves the hand by itself
        void Hand()
        {
            var p = rig.Live;
            if (p == null || !Torches.TryGetValue(p, out var t) || !t.Alight)
            {
                warned = null;
                return;
            }
            float near = TorchRule.Left(p) * p.Len - GripM(p, t) - S.handM;
            if (near > S.warnM) return;
            if (warned != p)
            {
                warned = p;
                nextHurt = Time.time + 1f;
                Warnings++;
                Jerk(1f, "effort_breath_01");
            }
            if (near > 0f || Time.time < nextHurt) return;
            nextHurt = Time.time + 1f;
            Hurts++;
            Jerk(0.6f, Hurts % 2 == 1 ? "fall_grunt_hurt_light_01" : "fall_grunt_hurt_light_02");
            if (!cold) cold = FindAnyObjectByType<ColdBody>();
            if (!cold || !cold.Cold.healthOn) return;
            cold.Health = Mathf.Max(0f, cold.Health - S.hurt);
            if (cold.Health <= 0f) cold.Kill("the torch burned you");
        }

        void Jerk(float k, string sound)
        {
            jerkT = Time.time;
            jerkK = k;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (one && one.Valley != null && one.Valley.Player) Sfx.Play(sound, one.Valley.Player.transform.position + Vector3.up * 1.5f, 0.8f, 1f);
        }
    }
}
