using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Fitter (building kind Assembler; Factorio's assembling machine 1). M1 v2 C1-5, PF-6 A0: it makes EVERY recipe the hand can
    // make that is unlocked (parts and buildings, all of recipes.csv), at fitter_speed (0.5) of hand speed, times the heat share.
    // A recipe that eats a building (the `eats` column) takes it as an ingredient (a building item). It starts with no recipe; its
    // window picks one. Each ingredient has a slot (fitter_in_cap, at least two crafts), the product waits in the output slot
    // (fitter_out_cap): PF-6 item 2, nothing leaves by itself, an arm takes it out (or a click in the window).
    public class Assembler : Machine
    {
        public struct Recipe { public string name; public OreType outT; public OreType[] ins; public float time; public int amount; public Craft.Recipe row; }

        static Recipe[] recipes;
        public static Recipe[] Recipes => recipes ?? (recipes = Load());
        public static void Reload() => recipes = null;
        static Recipe[] Load()
        {
            var l = new List<Recipe>();
            foreach (var r in Craft.Parts) l.Add(Row(r, r.item));
            foreach (var r in Craft.Builds) if (r.unlock != "ring1") l.Add(Row(r, Ore.OfKind(r.kind))); // W2 F5: the ring 1 hand rows are not assembler rows
            return l.ToArray();
        }
        static Recipe Row(Craft.Recipe r, OreType outT)
        {
            var ins = new List<OreType>(r.ins);
            if (r.bins != null) foreach (var k in r.bins) ins.Add(Ore.OfKind(k)); // PF-6 A0: an eaten building is an ingredient
            return new Recipe { name = r.name.Replace(" x2", ""), outT = outT, ins = ins.ToArray(), time = r.time, amount = Mathf.Max(1, r.amount), row = r };
        }
        public static bool On(int i) => i >= 0 && i < Recipes.Length && Recipes[i].row.On;
        public static int IndexOf(OreType t) { for (int i = 0; i < Recipes.Length; i++) if (Recipes[i].outT == t) return i; return -1; }
        static readonly KnobF kSpeed = new KnobF("fitter_speed", 0.5f), kInCap = new KnobF("fitter_in_cap", 50), kOutCap = new KnobF("fitter_out_cap", 100);
        public static float TimeOf(Recipe r) => r.time / Mathf.Max(0.05f, kSpeed.V);

        public int recipe = -1; // PF-6 A0: none until the window sets one (Factorio)
        readonly int[] have = new int[Ore.All.Length];
        public int outN; // the output slot (of R.outT)
        float t;
        public float busy; // smoothed 0..1, for the bottleneck readout

        public bool HasRecipe => recipe >= 0 && recipe < Recipes.Length;
        public Recipe R => Recipes[Mathf.Clamp(recipe, 0, Recipes.Length - 1)];
        public override bool AltInfo(out string name, out int n, out int cap) { name = HasRecipe ? R.name.ToLower() : "no recipe"; n = outN; cap = OutCap; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : Running ? 0 : 4; } }

        public static Assembler Make(Vector2Int tile, int dir)
        {
            var a = new Assembler { kind = BKind.Assembler, origin = tile, dir = dir, size = Grid.SizeV(BKind.Assembler) };
            Grid.Register(a);
            Views.Spawn<AssemblerView>(a, "Assembler", a.Centre, Grid.Rot(dir)); // the view draws the body and the recipe flag (what it makes)
            return a;
        }

        public int Need(OreType o) { if (!HasRecipe) return 0; int n = 0; foreach (var i in R.ins) if (i == o) n++; return n; }
        public int Have(OreType o) => have[(int)o];
        public int InCap(OreType o) => Mathf.Max(kInCap.I, 2 * Need(o)); // PF-6 item 1: arms fill it to the cap
        public int OutCap => HasRecipe ? Mathf.Max(kOutCap.I, R.amount) : kOutCap.I;
        public OreType[] Kinds { get { var l = new List<OreType>(); if (HasRecipe) foreach (var i in R.ins) if (!l.Contains(i)) l.Add(i); return l.ToArray(); } }
        bool Ready { get { if (!HasRecipe) return false; foreach (var i in R.ins) if (have[(int)i] < Need(i)) return false; return true; } }
        bool OutFull => HasRecipe && outN + R.amount > OutCap;
        // C1-5: it works at the heat share (a half-fed network makes it half as fast); without the heat rules, full
        float Share => TestShare >= 0f ? TestShare : Heat.On ? Mathf.Clamp01(PowerNow) : 1f;
        [System.NonSerialized] public float TestShare = -1f; // UnlockTests: the heat share without a network

        // PF-6 A0: why it stands still (null = it works)
        public string Why
        {
            get
            {
                if (!HasRecipe) return "No recipe: pick one above";
                if (OutFull) return "Output full: take it out (an arm or a click)";
                foreach (var i in Kinds) if (have[(int)i] < Need(i)) return $"Missing {Ore.Name(i).ToLower()} ({have[(int)i]}/{Need(i)})";
                if (Share <= 0f) return "No heat: a Ground Shaft or the Engine's ring must reach it";
                return null;
            }
        }

        public override bool OutputsTo(Vector2Int to) => false; // PF-6 item 2: only drills have an out mouth
        public override bool CanTake(OreType o, Vector2Int from) => Accepts(o);
        public bool Accepts(OreType o) => Need(o) > 0 && have[(int)o] < InCap(o);
        public override void Take(OreType o, Vector2Int from) { have[(int)o]++; Touch(); }
        // the output slot, one at a time (arms, the window)
        public bool TakeOut(out OreType o) { o = R.outT; if (!HasRecipe || outN <= 0) return false; outN--; Touch(); return true; }
        public OreType? Product => HasRecipe && outN > 0 ? R.outT : (OreType?)null;
        // an ingredient slot, one at a time (the window)
        public bool TakeIn(OreType o) { if (have[(int)o] <= 0) return false; have[(int)o]--; Touch(); return true; }

        public override void Tick(float dt)
        {
            bool ready = Ready && !OutFull; float sh = Share;
            bool working = ready && sh > 0f;
            if (working)
            {
                t += dt * sh;
                if (t >= TimeOf(R))
                {
                    t = 0;
                    foreach (var i in R.ins) have[(int)i]--;
                    outN += R.amount;
                    Touch();
                }
            }
            busy = Mathf.MoveTowards(busy, working ? 1f : 0f, dt / 10f);
            Running = working;
            if (!working && !ready && busy <= 0f) Sleep(); // day 8: after the busy readout has run down; waiting for heat it stays awake
        }

        // PF-6 A0: clicking opens its window (recipe picker, slots, progress, why it stands still)
        public override void Click() => Hud.OpenWindow(this);

        public void SetRecipe(int i)
        {
            if (i == recipe || !On(i)) return;
            var en = Engineer.I;
            if (en != null) foreach (var o in Drain()) en.Add(o);
            else if (HasRecipe) { have[(int)R.outT] += outN; outN = 0; } // PF-6 review: nobody to hand them to: everything stays in its slots (Drain gives it back on pick-up)
            recipe = i;
            t = 0;
            Touch();
            Telemetry.Log("recipe_set", "recipe", Recipes[i].name, "x", origin.x, "y", origin.y);
        }

        public float Progress => HasRecipe ? t / TimeOf(R) : 0f;

        public string Info
        {
            get
            {
                if (!HasRecipe) return "Fitter: no recipe   (E / click: its window)";
                var s = new System.Text.StringBuilder();
                s.Append("Fitter: ").Append(R.name).Append(" x").Append(R.amount).Append("   needs ");
                foreach (var i in Kinds) s.Append(Need(i)).Append(' ').Append(Ore.Name(i)).Append(" [").Append(have[(int)i]).Append("]  ");
                s.Append("  out ").Append(outN).Append("   ").Append(Why ?? $"busy {Mathf.RoundToInt(busy * 100)}%");
                return s.ToString();
            }
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>();
            for (int i = 0; i < have.Length; i++) for (int k = 0; k < have[i]; k++) l.Add((OreType)i);
            System.Array.Clear(have, 0, have.Length);
            if (HasRecipe) for (int k = 0; k < outN; k++) l.Add(R.outT);
            outN = 0;
            return l;
        }

        public override void OnWreck() { System.Array.Clear(have, 0, have.Length); outN = 0; }
    }
}
