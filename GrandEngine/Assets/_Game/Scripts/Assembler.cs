using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Factorio-style assembler: click it to pick a recipe. Ingredients come in from any side but the front,
    // and the product goes out of the front. It only accepts its recipe's ingredients (up to two crafts' worth),
    // so a wrong ratio shows up as a halted belt.
    public class Assembler : Machine
    {
        public struct Recipe { public string name; public OreType outT; public OreType[] ins; public float time; }

        public static readonly Recipe[] Recipes =
        {
            // v6.4: every recipe takes 3-4 items of 2-3 kinds, and takes its time
            // smelter phase 2 (Systems keys note, LOCKED): bars only; the assembler runs at half hand speed (Factorio's assembler 1)
            new Recipe { name = "Gear", outT = OreType.Gear, ins = new[] { OreType.IronBar, OreType.IronBar }, time = 1f },
            new Recipe { name = "Circuit", outT = OreType.Circuit, ins = new[] { OreType.IronBar, OreType.CopperBar, OreType.CopperBar }, time = 1f },
            new Recipe { name = "Lens", outT = OreType.Lens, ins = new[] { OreType.Circuit, OreType.AuriteCut, OreType.AuriteCut, OreType.Gear }, time = Tune.LensTime },
            new Recipe { name = "Plug", outT = OreType.Plug, ins = new[] { OreType.Gear, OreType.IronBar }, time = 10f },
            new Recipe { name = "Clip", outT = OreType.Clip, ins = new[] { OreType.IronBar }, time = 2f },
            new Recipe { name = "Cam", outT = OreType.Cam, ins = new[] { OreType.Gear, OreType.Gear, OreType.IronBar, OreType.CopperBar }, time = 12f },
        };

        public int recipe;
        readonly List<OreType> held = new List<OreType>();
        OreType? output;
        float t;
        public float busy; // smoothed 0..1, for the bottleneck readout

        public Recipe R => Recipes[recipe];
        public override bool AltInfo(out string name, out int n, out int cap) { name = R.name.ToLower(); n = held.Count; cap = R.ins.Length; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : held.Count == 0 ? 4 : 0; } }

        public static Assembler Make(Vector2Int tile, int dir)
        {
            var a = new Assembler { kind = BKind.Assembler, origin = tile, dir = dir };
            Grid.Register(a);
            Views.Spawn<AssemblerView>(a, "Assembler", Grid.ToWorld(tile), Grid.Rot(dir)); // rebuild day 3: the view draws the body and the recipe flag
            return a;
        }

        int Need(OreType o) { int n = 0; foreach (var i in R.ins) if (i == o) n++; return n; }
        int Have(OreType o) { int n = 0; foreach (var i in held) if (i == o) n++; return n; }
        bool Ready { get { foreach (var i in R.ins) if (Have(i) < Need(i)) return false; return true; } }

        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == Front;
        public override bool CanTake(OreType o, Vector2Int from) => from != Front && Need(o) > 0 && Have(o) < 2 * Need(o);
        public override void Take(OreType o, Vector2Int from) { held.Add(o); Touch(); }

        public override void Tick(float dt)
        {
            if (output != null && PushBelt(output.Value, origin, Front)) output = null;
            bool working = output == null && Ready;
            if (working)
            {
                t += dt;
                if (t >= R.time)
                {
                    t = 0;
                    foreach (var i in R.ins) held.Remove(i);
                    output = R.outT;
                    Touch();
                }
            }
            busy = Mathf.MoveTowards(busy, working ? 1f : 0f, dt / 10f);
            Running = working;
            if (!working && busy <= 0f) Sleep(); // day 8: after the busy readout has run down
        }

        // v6.4: clicking opens the recipe book. Changing recipe hands back whatever it held.
        public override void Click() => Hud.OpenBook(this);

        public void SetRecipe(int i)
        {
            if (i == recipe || i < 0 || i >= Recipes.Length || !Tech.RecipeOn[i]) return;
            var en = Engineer.I;
            foreach (var o in Drain()) en?.Add(o);
            recipe = i;
            t = 0;
            Touch();
            Telemetry.Log("recipe_set", "recipe", Recipes[i].name, "x", origin.x, "y", origin.y);
        }

        public float Progress => t / R.time;


        public string Info
        {
            get
            {
                var s = new System.Text.StringBuilder();
                s.Append("Assembler: ").Append(R.name).Append(" (value ").Append(Ore.Value(R.outT)).Append(")   needs ");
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
            if (output != null) { l.Add(output.Value); output = null; }
            return l;
        }

        public override void OnWreck() { held.Clear(); output = null; }
    }
}
