using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // INV-1 (director 12-09, revision): the work bench. Made by hand (bench_r1), a pocket item (1 slot), set down like the field
    // mast (SetDown, Ring1SetDown.cs), at home or in the field. Bench recipes (everything in ring 1 not flagged hand in
    // inv1_items.csv) are made within inv1_bench_m of a standing bench, from the sack plus chests within inv1_bench_chest_m of it.
    // An enemy can break it like any building. Grey box only: a 1 x 1 block with an anvil on top; Art models it later.
    public class Bench : Building
    {
        public static readonly List<Bench> All = new List<Bench>();
        public const string PointNameC = "bench"; // the save knows it by this

        public static Bench Make(Vector2Int tile)
        {
            var b = new Bench { kind = BKind.Wall, origin = tile, dir = 0 }; // Wall: a plain solid building with nothing in it
            Grid.Register(b); All.Add(b);
            Views.Spawn<BenchView>(b, "Bench", Grid.ToWorld(tile));
            Telemetry.Log("bench_place", "x", tile.x, "z", tile.y);
            return b;
        }
        public override bool CanRotate => false;
        protected internal override void Removed() { All.Remove(this); base.Removed(); }
        public static void Reset() => All.Clear();

        // the standing bench nearest to p within m (null: none)
        public static Bench Near(Vector3 p, float m)
        {
            Bench best = null; float b2 = m * m;
            foreach (var x in All)
            {
                if (x == null || x.wrecked || !x.Alive) continue;
                var v = x.Centre - p; v.y = 0f; float d2 = v.sqrMagnitude;
                if (d2 <= b2) { b2 = d2; best = x; }
            }
            return best;
        }
    }

    // grey box: a low block with an anvil shape on top
    public class BenchView : View
    {
        protected override void Build()
        {
            var art = PropArt.Make(PropArt.Bench, "BenchA", transform); // IMPORT-1: Art's bench, an unseen collider round it (not the 0.9 m block)
            if (art) { PropArt.Blocker(art); return; }
            var wood = new Color(0.36f, 0.3f, 0.24f); var iron = new Color(0.32f, 0.32f, 0.34f);
            Prim.Box("Block", transform, new Vector3(0.9f, 0.55f, 0.9f), new Vector3(0f, 0.28f, 0f), wood);
            Prim.Box("AnvilFoot", transform, new Vector3(0.3f, 0.18f, 0.24f), new Vector3(0f, 0.64f, 0f), iron, false);
            Prim.Box("AnvilTop", transform, new Vector3(0.62f, 0.14f, 0.28f), new Vector3(0.04f, 0.8f, 0f), iron, false);
            Prim.Box("AnvilHorn", transform, new Vector3(0.18f, 0.08f, 0.14f), new Vector3(-0.34f, 0.82f, 0f), iron, false);
        }
        protected override void Draw(float dt) { }
    }
}
