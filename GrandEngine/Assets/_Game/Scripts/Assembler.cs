using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Fitter (building kind Assembler; Factorio's assembling machine 1). M1 v2 C1-5: it makes any PART you can make by hand
    // (the item rows of recipes.csv whose unlock is open), at fitter_speed (0.5) of hand speed, times the heat share. Click it to
    // pick a recipe. Ingredients come in from any side but the front, the product goes out of the front (all of it: wire makes 2).
    // It only accepts its recipe's ingredients (up to two crafts' worth), so a wrong ratio shows up as a halted belt.
    public class Assembler : Machine
    {
        public struct Recipe { public string name; public OreType outT; public OreType[] ins; public float time; public int amount; public Craft.Recipe row; }

        static Recipe[] recipes;
        public static Recipe[] Recipes => recipes ?? (recipes = Load());
        public static void Reload() => recipes = null;
        static Recipe[] Load()
        {
            var l = new List<Recipe>();
            foreach (var r in Craft.Parts) l.Add(new Recipe { name = r.name, outT = r.item, ins = r.ins, time = r.time, amount = Mathf.Max(1, r.amount), row = r });
            return l.ToArray();
        }
        public static bool On(int i) => i >= 0 && i < Recipes.Length && Recipes[i].row.On;
        public static int IndexOf(OreType t) { for (int i = 0; i < Recipes.Length; i++) if (Recipes[i].outT == t) return i; return -1; }
        static readonly KnobF kSpeed = new KnobF("fitter_speed", 0.5f);
        public static float TimeOf(Recipe r) => r.time / Mathf.Max(0.05f, kSpeed.V);

        public int recipe;
        readonly List<OreType> held = new List<OreType>();
        OreType? output; int outLeft;
        float t;
        public float busy; // smoothed 0..1, for the bottleneck readout

        public Recipe R => Recipes[Mathf.Clamp(recipe, 0, Recipes.Length - 1)];
        public override bool AltInfo(out string name, out int n, out int cap) { name = R.name.ToLower(); n = held.Count; cap = R.ins.Length; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : held.Count == 0 ? 4 : 0; } }

        public static Assembler Make(Vector2Int tile, int dir)
        {
            var a = new Assembler { kind = BKind.Assembler, origin = tile, dir = dir, size = Two }; // PF-4 item 13: 2 x 2
            Grid.Register(a);
            Views.Spawn<AssemblerView>(a, "Assembler", a.Centre, Grid.Rot(dir)); // the view draws the body and the recipe flag (what it makes)
            return a;
        }

        int Need(OreType o) { int n = 0; foreach (var i in R.ins) if (i == o) n++; return n; }
        int Have(OreType o) { int n = 0; foreach (var i in held) if (i == o) n++; return n; }
        bool Ready { get { foreach (var i in R.ins) if (Have(i) < Need(i)) return false; return true; } }
        // C1-5: it works at the heat share (a half-fed network makes it half as fast); without the heat rules, full
        float Share => TestShare >= 0f ? TestShare : Heat.On ? Mathf.Clamp01(PowerNow) : 1f;
        [System.NonSerialized] public float TestShare = -1f; // UnlockTests: the heat share without a network

        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == MouthTile;
        public override bool CanTake(OreType o, Vector2Int from) => from != MouthTile && Need(o) > 0 && Have(o) < 2 * Need(o);
        public override void Take(OreType o, Vector2Int from) { held.Add(o); Touch(); }

        public override void Tick(float dt)
        {
            while (output != null && PushBelt(output.Value, MouthFrom, MouthTile)) { if (--outLeft <= 0) output = null; }
            bool ready = output == null && Ready; float sh = Share;
            bool working = ready && sh > 0f;
            if (working)
            {
                t += dt * sh;
                if (t >= TimeOf(R))
                {
                    t = 0;
                    foreach (var i in R.ins) held.Remove(i);
                    output = R.outT; outLeft = R.amount;
                    Touch();
                }
            }
            busy = Mathf.MoveTowards(busy, working ? 1f : 0f, dt / 10f);
            Running = working;
            if (!working && !ready && busy <= 0f) Sleep(); // day 8: after the busy readout has run down; waiting for heat it stays awake
        }

        // v6.4: clicking opens the recipe book. Changing recipe hands back whatever it held.
        public override void Click() => Hud.OpenBook(this);

        public void SetRecipe(int i)
        {
            if (i == recipe || !On(i)) return;
            var en = Engineer.I;
            foreach (var o in Drain()) en?.Add(o);
            recipe = i;
            t = 0;
            Touch();
            Telemetry.Log("recipe_set", "recipe", Recipes[i].name, "x", origin.x, "y", origin.y);
        }

        public float Progress => t / TimeOf(R);

        public string Info
        {
            get
            {
                var s = new System.Text.StringBuilder();
                s.Append("Fitter: ").Append(R.name).Append(" x").Append(R.amount).Append("   needs ");
                var listed = new List<OreType>();
                foreach (var i in R.ins)
                {
                    if (listed.Contains(i)) continue;
                    listed.Add(i);
                    s.Append(Need(i)).Append(' ').Append(Ore.Name(i)).Append(" [").Append(Have(i)).Append("]  ");
                }
                s.Append("  busy ").Append(Mathf.RoundToInt(busy * 100)).Append("%   (click: recipe book)");
                return s.ToString();
            }
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>(held);
            held.Clear();
            if (output != null) for (int k = 0; k < outLeft; k++) l.Add(output.Value);
            output = null; outLeft = 0;
            return l;
        }

        public override void OnWreck() { held.Clear(); output = null; outLeft = 0; }
    }
}
