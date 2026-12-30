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
        // the end of the torch shows itself: this much of the stick before the hand the flame starts to sink
        public float lowM = 0.2f;
        // what is left of the flame at the hand, and of its light's reach
        public float lowKw = 0.2f;
        public float lowReach = 0.45f;
        public float lowLight = 0.4f;
        // a throw that comes down this near to hot wood lies down on it
        public float pileM = 0.3f;
        // the words of a fire going down are for one he stands at
        public float wordM = 8f;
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
            SheetRows.H<TorchSettings>("fire.torch_low_m", s => s.lowM, (s, v) => s.lowM = v);
            SheetRows.H<TorchSettings>("fire.torch_low_kw", s => s.lowKw, (s, v) => s.lowKw = v);
            SheetRows.H<TorchSettings>("fire.torch_low_reach", s => s.lowReach, (s, v) => s.lowReach = v);
            SheetRows.H<TorchSettings>("fire.torch_low_light", s => s.lowLight, (s, v) => s.lowLight = v);
            SheetRows.H<TorchSettings>("fire.torch_pile_m", s => s.pileM, (s, v) => s.pileM = v);
            SheetRows.H<TorchSettings>("fire.torch_word_m", s => s.wordM, (s, v) => s.wordM = v);
            SheetRows.SwStatic("fire.torch", () => LoopTorch.On, v => LoopTorch.On = v);
            SheetRows.SwStatic("fire.torch_two_logs", () => LoopTorch.TwoLogs, v => LoopTorch.TwoLogs = v);
        }
    }

    // the burn front as numbers, no scene in it (tested alone)
    public static class TorchRule
    {
        // a flame at arm's length, the nearest the fire's own heat rule counts (0.5 m), against that rule's most for a held one
        public static float WarmShare(WoodFireSettings s, float kw) => Mathf.Clamp01(s.feltCPerKw / 0.25f * kw / Mathf.Max(0.01f, s.handsFeltMaxC));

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

        // The end of the torch must be seen coming. nearM is the stick left before the flame burns the hand. Over the last lowM of it the
        // flame, its light and its warmth sink to the share atHand, and from there to nothing when the torch is spent (handM on each side
        // of the grip). The burning is not slower for it
        public static float FlameShare(float nearM, float lowM, float handM, float atHand)
        {
            if (nearM >= 0f) return Mathf.Lerp(atHand, 1f, nearM / Mathf.Max(0.01f, lowM));
            return atHand * Mathf.Clamp01(1f + nearM / Mathf.Max(0.01f, 2f * handM));
        }

        // a stick laid over a pile: the middle of the wood it has left over the place, level, across the piece on top (over), the way it
        // came as far as that allows. a: the hand's end, b: the far end
        public static void Across(Vector3 at, Vector3 over, Vector3 now, float len, float left, out Vector3 a, out Vector3 b)
        {
            over.y = 0f;
            now.y = 0f;
            var dir = over.sqrMagnitude > 1e-6f ? Vector3.Cross(Vector3.up, over.normalized) : now.normalized;
            if (dir.sqrMagnitude < 1e-6f) dir = Vector3.forward;
            if (Vector3.Dot(dir, now) < 0f) dir = -dir;
            a = at - dir * (left * len * 0.5f);
            b = a + dir * len;
        }

        // a small fire's own rule: the flame keeps if its own heat and its neighbours' cover the need, which grows with the wind
        public static bool Keeps(WoodFire w, WoodPiece p, int i, float windMs)
        {
            return p.S[i].QOther + OwnKw(w, p, i) >= w.KeepNeed(WindCm(p)) * (1f + w.Set.windKeep * windMs);
        }

        // the wind that blows it out, m/s
        public static float OutAtMs(WoodFire w, WoodPiece p)
        {
            return (OwnKw(w, p, 0) / Mathf.Max(1e-6f, w.KeepNeed(WindCm(p))) - 1f) / Mathf.Max(1e-6f, w.Set.windKeep);
        }

        // the heat the flame gives back to its own wood. Judged at the stick's own thickness, without fire.fat_sticks:
        // the thicker the wood counts, the more heat it asks to stay alight, and a fat torch went out in the light wind of any night
        static float OwnKw(WoodFire w, WoodPiece p, int i)
        {
            float cm = WindCm(p);
            float thin = cm / Mathf.Max(0.1f, p.FireCm);
            float kg = p.S[i].Kg0 * thin * thin;
            // a thicker stick is judged as the found one: that one's part length too
            if (cm < p.Cm) kg *= FoundPartM * p.S.Length / Mathf.Max(0.01f, p.Len);
            return w.Set.selfShare * w.Set.kjPerKg * 2f * kg / w.LifeS(cm);
        }

        // the wind sees no stick as thicker than a found one: a split stick (2.5 cm) stands the same wind (the Lead 12-30, a stand-in)
        static float WindCm(WoodPiece p) => p.Kind == "stick" ? Mathf.Min(p.Cm, Found.cm) : p.Cm;

        static readonly (string kind, float cm, float len) Found = System.Array.Find(WoodFire.Kinds, k => k.kind == "stick");
        // the length of one of its parts, as the fire cuts a stick into parts
        static readonly float FoundPartM = Found.len / Mathf.Max(1, Mathf.CeilToInt(Found.len / 0.35f - 0.01f));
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
            // the share of the stick up to the hand and just past it: what the fist holds is always there to see
            public float Fist;
            // stick left before the flame burns the hand, m
            public float NearM = 9f;
            public int TossN;
            public bool Laid;
            // MODES-1: laid at his feet to draw a weapon: it burns on by the torch's own rule, not by a loose stick's
            public bool KeepLit;
        }

        public static readonly TorchSettings S = new TorchSettings();
        public static LoopTorch I { get; private set; }
        // on: a thrown one is laid where two logs hold its weight (TorchRest). Off: over the top log at the middle of the hot wood, as before.
        // Off since 30 Dec: of five throws on the laptop it kept three, the old way four (the fifth was the gate's own fault in both)
        public static bool TwoLogs = false;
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
        FireView[] views = new FireView[0];
        float nextViews;
        float nextCrack;
        // the light as it left here last, for the gate: reach in m and strength
        public float LampReachM { get; private set; }
        public float LampK { get; private set; }
        public int Laids { get; private set; }
        public int Cracks { get; private set; }
        public FireView HeldFire { get; private set; }
        // why the last word of a fire was held back ("" : it was not)
        public static string Quiet { get; private set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Torch", typeof(LoopTorch), typeof(LoopTorchLight)));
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

        // What the torch in his hand warms him in still air, a share of the most a held flame can (WoodFireSettings.handsFeltMaxC), 0..1.
        // The heat he feels cannot say it: a held flame stops at 5 C, the very line of the "heated" sign, so any wind put the sign out
        public float WarmShare
        {
            get
            {
                if (!rig || rig.W == null) return 0f;
                float kw = 0f;
                foreach (var t in Torches)
                {
                    if (!t.Key.Held || !t.Value.Alight) continue;
                    foreach (var s in t.Key.S) if (s.S == SegState.Burning) kw += s.Kw;
                }
                return TorchRule.WarmShare(rig.W.Set, kw);
            }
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
                if (known && t.KeepLit)
                {
                    if (t.Alight && !UnderSnow(w, p))
                    {
                        Count(Burn(w, p, t, dt, windMs, -1f));
                        return true;
                    }
                    t.KeepLit = false;
                }
                if (known && t.Alight) LetGo(p, t);
                return false;
            }
            if (known && t.KeepLit)
            {
                // picked up again: the hand may have it by the other end now
                t.KeepLit = false;
                t.Alight = false;
            }
            if (!Array.Exists(p.S, s => s.S == SegState.Burning))
            {
                if (known) t.Alight = false;
                return false;
            }
            if (!known) Torches[p] = t = new Torch();
            if (!t.Alight) Take(p, t, known);
            Count(Burn(w, p, t, dt, windMs, GripM(p, t)));
            return true;
        }

        /// <summary>A burning stick that leaves his hand now goes on as a torch where it lies, and keeps its flame in the wind a torch
        /// keeps it in. Snow over it, or a new hand on it, ends that</summary>
        public void KeepLit(WoodPiece p)
        {
            if (p != null && Torches.TryGetValue(p, out var t) && t.Alight) t.KeepLit = true;
        }

        void Count(Went went)
        {
            if (went == Went.BlownOut) BlownOut++;
            if (went == Went.Spent) Spent++;
        }

        public static bool UnderSnow(WoodFire w, WoodPiece p)
        {
            foreach (var s in p.S) if (s.S == SegState.Burning && (s.Buried || s.Cover >= w.Set.coverOutShare)) return true;
            return false;
        }

        public enum Went { On, BlownOut, Spent }

        // one step of a torch. grip: how far the hand is from the hand's end, m; -1: no hand on it
        public static Went Burn(WoodFire w, WoodPiece p, Torch t, float dt, float windMs, float grip)
        {
            float left = Mathf.Max(0f, TorchRule.Left(p) - S.burnGs * 0.001f * dt / Mathf.Max(1e-4f, FullKg(p)));
            float cool = dt / Mathf.Max(0.05f, S.fadeS);
            t.FadeS += dt;
            float fade = Mathf.Clamp01(t.FadeS / Mathf.Max(0.05f, S.fadeS));
            TorchRule.Write(p, t.HandAtA, left, cool);
            int i = TorchRule.Part(p, t.HandAtA, TorchRule.Front(p, left));
            var g = p.S[i];
            g.Rate = w.Set.aloneBurn;
            t.NearM = grip >= 0f ? left * p.Len - grip - S.handM : 9f;
            t.Fist = grip >= 0f ? Mathf.Clamp01((grip + S.handM) / p.Len) : 0f;
            float share = TorchRule.FlameShare(t.NearM, S.lowM, S.handM, S.lowKw);
            g.Kw = Mathf.Lerp(t.Kw0, TorchRule.WholeKw(w, p), fade) * share;
            g.At = Along(p, t, Mathf.Max(0f, Mathf.Min(t.Drawn, 1f) - S.flameM * 0.5f / p.Len));
            bool keeps = TorchRule.Keeps(w, p, i, windMs);
            bool spent = grip >= 0f ? left * p.Len <= Mathf.Max(0.02f, grip - S.handM) : left * p.Len <= 0.02f;
            if (!keeps)
            {
                g.S = SegState.Ember;
            }
            if (spent)
            {
                // the end of the torch: a charred stub in the hand
                g.S = SegState.Cold;
                g.Heat = 0f;
                g.Kw = 0f;
                g.CanCatch = false;
            }
            p.S[i] = g;
            if (!keeps || spent)
            {
                t.Alight = false;
                t.KgAtDrop = p.Kg;
            }
            return spent ? Went.Spent : keeps ? Went.On : Went.BlownOut;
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
            float from = GlowFrom(p, t);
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
            float tipFrom = GlowFrom(p, t);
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

        // where the alight end begins, as a share of the stick: the wood inside the fist never glows
        static float GlowFrom(WoodPiece p, Torch t)
        {
            float from = Mathf.Max(0f, t.Drawn - S.flameM / p.Len);
            if (t.Fist <= 0f) return from;
            return Mathf.Max(from, Mathf.Min(t.Fist - 0.02f / p.Len, t.Drawn - 0.02f / p.Len));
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
                Thrown(kv.Key, kv.Value);
                if (!kv.Value.Alight)
                {
                    // back under the usual rules: it never looks longer than the parts it has left
                    kv.Value.Drawn = Mathf.Min(kv.Value.Drawn, (FrontNow(kv.Key, kv.Value) + 1f) / kv.Key.S.Length);
                    TorchRule.Mark(kv.Key, kv.Value.HandAtA, kv.Value.Drawn);
                    continue;
                }
                // the front may eat up to the fist, but the stick is never seen to end short of it: a gap showed under the hand
                float left = Mathf.Max(TorchRule.Left(kv.Key), Mathf.Min(kv.Value.Drawn, kv.Value.Fist));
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
            float near = t.NearM;
            Crackle(p, t);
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

        // 0: a good torch, 1: the flame is at the hand
        static float Low(Torch t) => t.Alight ? 1f - Mathf.Clamp01(t.NearM / Mathf.Max(0.01f, S.lowM)) : 0f;

        // the dying torch is heard too: small cracks from the flame, more often the nearer it is (the stick's own crack, quiet and high: a stand-in)
        void Crackle(WoodPiece p, Torch t)
        {
            float low = Low(t);
            if (low <= 0f || Time.time < nextCrack) return;
            nextCrack = Time.time + Mathf.Lerp(5f, 0.8f, low) * UnityEngine.Random.Range(0.7f, 1.3f);
            Cracks++;
            Sfx.Play("wood_crack_01", Along(p, t, t.Drawn), Mathf.Lerp(0.12f, 0.35f, low), UnityEngine.Random.Range(1.5f, 1.9f));
        }

        // The light, when all else has set it for this frame: near the end its pool on the snow draws in and it gutters.
        // Called by LoopTorchLight: the night look (LookTest, 6200) gives a held flame at least 9 m and 3 of strength whatever it burns
        internal void Light()
        {
            HeldFire = null;
            LampReachM = 0f;
            LampK = 0f;
            if (!rig || rig.Live == null || !Torches.TryGetValue(rig.Live, out var t) || !t.Alight) return;
            var v = HeldView(Along(rig.Live, t, t.Drawn));
            if (!v) return;
            HeldFire = v;
            float low = Low(t);
            if (low > 0f)
            {
                float dip = Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 6f, 3.7f) * 2f - 0.9f);
                v.Lamp.range *= Mathf.Lerp(1f, S.lowReach, low);
                v.Lamp.intensity *= Mathf.Lerp(1f, S.lowLight, low) * (1f - 0.7f * low * dip);
            }
            LampReachM = v.Lamp.range;
            LampK = v.Lamp.intensity;
        }

        FireView HeldView(Vector3 tip)
        {
            for (int go = 0; go < 2; go++)
            {
                foreach (var v in views) if (v && v.Held && v.isActiveAndEnabled && v.Lamp && (v.transform.position - tip).sqrMagnitude < 1.5f) return v;
                if (Time.time < nextViews) return null;
                nextViews = Time.time + 0.5f;
                views = FindObjectsByType<FireView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            }
            return null;
        }

        // ---------------- thrown at a fire ----------------
        // A thrown stick flew against the logs and lay down at their foot. One that comes down at the hot wood he threw it at now lies
        // down across the pile; from there it is the fire's wood and the fire's own physics
        void Thrown(WoodPiece p, Torch t)
        {
            if (rig.Hands.Contains(p) || !p.Held)
            {
                t.TossN = rig.Hold.Tosses;
                t.Laid = false;
                return;
            }
            var twin = rig.TwinOf(p);
            if (t.Laid || !twin || rig.Hold.Tosses == t.TossN || rig.Hold.IsGliding(twin)) return;
            if (!twin.Frozen && twin.Body.linearVelocity.y > 0f) return;
            if (!Pile(p, p.Mid, S.pileM + p.Len * 0.5f, out var at, out var top) || rig.HotGap(p) > S.pileM) return;
            // aimed past the fire, it only flies over it
            if (Flat(rig.Hold.TossLand - at).magnitude > 0.8f) return;
            Vector3 a;
            Vector3 b;
            if (TwoLogs && Rest(p, t, at, out var lie))
            {
                a = lie.A + Vector3.up * TouchDownM;
                b = lie.B + Vector3.up * TouchDownM;
                LastLie = $"on {lie.Logs} logs, the nearer {lie.MarginM * 100f:0} cm from where its weight hangs, tilted {lie.Slope * 100f:0} in 100";
            }
            else
            {
                // no place on this wood would hold it: over the top log, and it falls as it falls
                TorchRule.Across(at, top.B - top.A, Along(p, t, 1f) - Along(p, t, 0f), p.Len, t.Drawn, out a, out b);
                a.y = rig.RestY(a, Vector3.Lerp(a, b, t.Drawn), WoodFireRig.VisR(p), p) + WoodBodies.DropM;
                b.y = a.y;
                LastLie = TwoLogs ? "no place on the pile would hold it: laid over its top log" : "fire.torch_two_logs is off: laid over the top log";
            }
            if (p.Mid.y > (a.y + b.y) * 0.5f + 0.25f) return;
            t.Laid = true;
            Laids++;
            twin.Thaw();
            rig.Hold.PlaceInto(twin, (a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, t.HandAtA ? b - a : a - b));
        }

        // it is let go this little over the wood that holds it
        const float TouchDownM = 0.01f;
        // how the last thrown stick was laid (for the gate)
        public string LastLie { get; private set; } = "";
        readonly List<TorchRest.Log> logs = new List<TorchRest.Log>();

        bool Rest(WoodPiece p, Torch t, Vector3 at, out TorchRest.Lie lie)
        {
            lie = default;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley == null || one.Valley.Ground == null) return false;
            logs.Clear();
            foreach (var q in rig.W.Pieces)
            {
                if (q == p || q.Held || q.Stone || Flat(q.Mid - at).magnitude > (q.Len + p.Len) * 0.5f + 0.3f) continue;
                for (int i = 0; i < q.S.Length; i++)
                {
                    if (q.S[i].S == SegState.Ash) continue;
                    WoodFire.SegEnds(q, i, out var from, out var to);
                    bool hot = q.S[i].S == SegState.Burning || q.S[i].S == SegState.Ember;
                    logs.Add(new TorchRest.Log { A = from, B = to, R = WoodFireRig.VisR(q, i), Hot = hot });
                }
            }
            int front = FrontNow(p, t);
            float body = (front + 1f) / p.S.Length * p.Len;
            float hang = TorchRest.BalanceM(p, t.HandAtA);
            float later = front > 0 ? TorchRest.BalanceM(p, t.HandAtA, 1) : hang;
            return TorchRest.Find(logs, at, Along(p, t, 1f) - Along(p, t, 0f), p.Len, body, WoodFireRig.VisR(p), hang, later, one.Valley.Ground.SurfaceHeight, out lie);
        }

        // the middle of the hot wood within reach of a place, and the piece that lies on top there
        bool Pile(WoodPiece self, Vector3 from, float reachM, out Vector3 at, out WoodPiece top)
        {
            at = Vector3.zero;
            top = null;
            int n = 0;
            foreach (var q in rig.W.Pieces)
            {
                if (q == self || q.Held || q.Stone || !q.AnyHot) continue;
                bool here = false;
                foreach (var s in q.S)
                {
                    if (s.S != SegState.Burning && s.S != SegState.Ember) continue;
                    if (Flat(s.At - from).magnitude > reachM) continue;
                    at += s.At;
                    n++;
                    here = true;
                }
                if (here && (top == null || q.Mid.y > top.Mid.y)) top = q;
            }
            if (n > 0) at /= n;
            return n > 0;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // ---------------- the words of a fire ----------------
        static bool torchFire;
        static readonly RaycastHit[] seen = new RaycastHit[32];

        // The words of a fire (it catches, it is down to embers, it is dead) are for one he stands at, or one near that he sees,
        // and never for a stick he carried.
        // Asked every frame: a dead fire has no wood left to tell what it was. With fire.torch off the words come as before
        public static bool Tells(WoodFireRig r, Vector2 fire, int state)
        {
            Quiet = Why(r, fire, state);
            return Quiet == "";
        }

        // at arm's length he knows his fire without looking at it
        const float AtItM = 3f;

        static string Why(WoodFireRig r, Vector2 fire, int state)
        {
            if (!on || !I) return "";
            bool stick = false;
            bool wood = false;
            if (state > 0)
            {
                foreach (var p in r.W.Pieces)
                {
                    if (p.Held || !p.AnyHot || Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), fire) > p.Len * 0.5f + 1.6f) continue;
                    if (I.Torches.ContainsKey(p) || p.Kind == "stick" && TorchRule.Marked(p, out _, out _)) stick = true;
                    else wood = true;
                }
                torchFire = stick && !wood;
            }
            if (torchFire) return "it is only a torch he put down";
            if (!I.one) I.one = FindAnyObjectByType<OneRig>();
            if (!I.one || I.one.Valley == null || !I.one.Valley.Player || !I.one.Valley.Camera) return "";
            var me = I.one.Valley.Player.transform;
            float d = Vector2.Distance(new Vector2(me.position.x, me.position.z), fire);
            if (d <= Mathf.Min(AtItM, S.wordM)) return "";
            if (d > S.wordM) return $"it is {d:0.0} m away";
            var at = new Vector3(fire.x, I.one.Valley.Ground.SurfaceHeight(fire.x, fire.y) + 0.4f, fire.y);
            var cam = I.one.Valley.Camera.Cam;
            var on2 = cam.WorldToViewportPoint(at);
            if (on2.z <= 0f || on2.x < 0f || on2.x > 1f || on2.y < 0f || on2.y > 1f) return "it is outside his view";
            // his own eyes or the camera's: one of them is enough
            string first = Behind(r, me, cam.transform.position, at);
            return first == "" || Behind(r, me, me.position + Vector3.up * 1.6f, at) == "" ? "" : "it is behind " + first;
        }

        static string Behind(WoodFireRig r, Transform me, Vector3 eye, Vector3 at)
        {
            var to = at - eye;
            int n = Physics.RaycastNonAlloc(eye, to.normalized, seen, to.magnitude - 0.3f, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
            {
                var h = seen[k].collider;
                if (!h.GetComponentInParent<HoldPiece>() && !h.transform.IsChildOf(me) && h != r.Hold.KeepOut) return h.name;
            }
            return "";
        }

        void Jerk(float k, string sound)
        {
            jerkT = Time.time;
            jerkK = k;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (one && one.Valley != null && one.Valley.Player) Sfx.Play(sound, one.Valley.Player.transform.position + Vector3.up * 1.5f, 0.8f, 1f);
        }
    }

    // after LookTest (6200), which sets every fire lamp again at night, the held one too
    [DefaultExecutionOrder(6300)]
    public sealed class LoopTorchLight : MonoBehaviour
    {
        void LateUpdate()
        {
            if (LoopTorch.I) LoopTorch.I.Light();
        }
    }
}
