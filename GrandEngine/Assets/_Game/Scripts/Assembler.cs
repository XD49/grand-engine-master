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
            new Recipe { name = "Gear", outT = OreType.Gear, ins = new[] { OreType.IronBar, OreType.IronBar }, time = Tune.GearTime },
            new Recipe { name = "Circuit", outT = OreType.Circuit, ins = new[] { OreType.Gear, OreType.CopperBar, OreType.CopperBar }, time = Tune.CircuitTime },
            new Recipe { name = "Lens", outT = OreType.Lens, ins = new[] { OreType.AuriteCut, OreType.Circuit }, time = Tune.LensTime },
        };

        public int recipe;
        readonly List<OreType> held = new List<OreType>();
        OreType? output;
        float t;
        public float busy; // smoothed 0..1, for the bottleneck readout
        Renderer flag;

        public Recipe R => Recipes[recipe];

        public static Assembler Make(Vector2Int tile, int dir)
        {
            var root = new GameObject("Assembler");
            root.transform.position = Grid.ToWorld(tile);
            root.transform.rotation = Grid.Rot(dir);
            var a = root.AddComponent<Assembler>();
            a.kind = BKind.Assembler; a.origin = tile; a.dir = dir;
            a.Body("Assembler", new Color(0.28f, 0.34f, 0.42f), 0.9f);
            a.flag = Prim.Box("Recipe", root.transform, new Vector3(0.4f, 0.12f, 0.4f), new Vector3(0, 0.95f, 0), Color.white, false).GetComponent<Renderer>();
            a.Refresh();
            Grid.Register(a);
            return a;
        }

        int Need(OreType o) { int n = 0; foreach (var i in R.ins) if (i == o) n++; return n; }
        int Have(OreType o) { int n = 0; foreach (var i in held) if (i == o) n++; return n; }
        bool Ready { get { foreach (var i in R.ins) if (Have(i) < Need(i)) return false; return true; } }

        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == Front;
        public override bool CanTake(OreType o, Vector2Int from) => from != Front && Need(o) > 0 && Have(o) < 2 * Need(o);
        public override void Take(OreType o, Vector2Int from) => held.Add(o);

        public override void Tick(float dt)
        {
            if (output != null && Push(output.Value, origin, Front)) output = null;
            bool working = output == null && Ready;
            if (working)
            {
                t += dt;
                if (t >= R.time)
                {
                    t = 0;
                    foreach (var i in R.ins) held.Remove(i);
                    output = R.outT;
                }
            }
            busy = Mathf.MoveTowards(busy, working ? 1f : 0f, dt / 10f);
            Glow(working, new Color(0.4f, 0.9f, 1f));
        }

        // Changing recipe hands back whatever it held.
        public override void Click()
        {
            var en = Engineer.I;
            foreach (var o in Drain()) en?.Add(o);
            recipe = (recipe + 1) % Recipes.Length;
            t = 0;
            Refresh();
        }

        void Refresh() { if (flag) flag.sharedMaterial = Prim.Mat(Ore.Color(R.outT)); }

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
                s.Append("  busy ").Append(Mathf.RoundToInt(busy * 100)).Append("%   (click: change recipe)");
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
