using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 C1-3 part 2: the underground belt (Factorio's). Pieces work in pairs: a new piece is the EXIT of an entry facing the
    // same way behind it (the first underground piece that way, within belt_under_gap = 4 tiles of ground between them);
    // otherwise it is an ENTRY. Both lanes run on under the ground: in the belt line the entry's lanes are its own tile plus the
    // hidden tiles up to its exit, so anything may stand on the ground between. An entry takes items from behind only; an exit
    // takes none (its items come up from its entry). An entry with no exit holds its items.
    // Recipe: 10 iron bars + 5 belts make 2. The research gate comes with C1-5; until then it is open from the start.
    public class UndergroundBelt : BeltTile
    {
        public bool exit;
        [System.NonSerialized] public UndergroundBelt pair; // set when the lines are built (Belts.Rebuild)
        static readonly KnobF kGap = new KnobF("belt_under_gap", 4f);
        public static int MaxGap => Mathf.Max(0, kGap.I); // tiles of ground between an entry and its exit

        // a new piece: the exit of the entry behind it, else an entry
        public static UndergroundBelt Place(Vector2Int t, int dir) => Make(t, dir, EntryBehind(t, dir) != null);

        public static UndergroundBelt Make(Vector2Int t, int dir, bool exit)
        {
            var b = new UndergroundBelt { kind = BKind.Underground, origin = t, dir = dir, exit = exit };
            Grid.Register(b);
            Views.Spawn<UndergroundView>(b, exit ? "UndergroundExit" : "UndergroundEntry", Grid.ToWorld(t), Grid.Rot(dir));
            return b;
        }

        // the first underground piece facing `dir` behind tile `t`, within reach, if it is an entry
        public static UndergroundBelt EntryBehind(Vector2Int t, int dir)
        {
            for (int k = 1; k <= MaxGap + 1; k++)
                if (Grid.At(t - Grid.Dirs[dir] * k) is UndergroundBelt u && !u.wrecked && u.dir == dir) return u.exit ? null : u;
            return null;
        }

        // every entry finds its exit: the first underground piece facing its way in front of it, within reach, if that is an exit
        public static void PairAll(List<BeltTile> all)
        {
            foreach (var b in all) if (b is UndergroundBelt u) u.pair = null;
            foreach (var b in all)
            {
                if (!(b is UndergroundBelt u) || u.exit) continue;
                for (int k = 1; k <= MaxGap + 1; k++)
                    if (Grid.At(u.origin + Grid.Dirs[u.dir] * k) is UndergroundBelt v && !v.wrecked && v.dir == u.dir)
                    {
                        if (v.exit && v.pair == null) { u.pair = v; v.pair = u; }
                        break;
                    }
            }
        }

        int Run => pair == null ? 1 : Mathf.Abs(pair.origin.x - origin.x) + Mathf.Abs(pair.origin.y - origin.y); // entry to exit, tiles
        public override float LaneLen(int side) => exit ? 1f : Run; // an entry's lanes run on under the ground to its exit
        public override bool HandsOn => exit;                       // an entry's line goes on to its exit, never out of its front
        public override bool OutputsTo(Vector2Int t) => exit && t == Front;
        public override bool CanTake(OreType t, Vector2Int from) => !exit && from == Back && base.CanTake(t, from);
        // C1-3 review: the part under the ground is out of reach (as Where draws it)
        public override bool Hides => exit || pair != null;
        public override bool OpenAt(float local) => exit ? local >= 0.5f : local <= 0.5f;

        // C1-3 review: an exit that goes (by hand: into the pack; wrecked: lost) takes the items under the ground with it, so its
        // entry, now one tile long, never holds more than fits
        public override List<OreType> Drain()
        {
            var r = base.Drain();
            var u = pair;
            if (exit && u != null && Building.Live(u) && !u.wrecked && u.line != null)
                foreach (var ln in u.line.lanes)
                {
                    ln.Range(u.index, out int a, out _); u.Span(ln, out int na, out _);
                    for (int k = na - 1; k >= a; k--) r.Add(ln.RemoveAt(k)); // the hidden ones are the furthest along on its tile
                }
            return r;
        }

        // drawn on the open half of the tile only: an entry's front half and on, an exit's back half are under the ground
        public override bool Where(float pos, int side, out Vector3 at)
        {
            at = default;
            if (exit) { if (pos < 0.5f) return false; at = ItemPos(pos, side); return true; }
            if (pair == null) { at = ItemPos(pos, side); return true; }
            float local = pos * Run;
            if (local > 0.5f) return false;
            at = ItemPos(local, side);
            return true;
        }
    }

    public class UndergroundView : View
    {
        protected override void Build()
        {
            var u = (UndergroundBelt)b;
            float z = u.exit ? -0.25f : 0.25f; // the hood over the half that goes under the ground
            Prim.Box("Track", transform, new Vector3(0.92f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("Hood", transform, new Vector3(0.96f, 0.5f, 0.5f), new Vector3(0, 0.25f, z), new Color(0.45f, 0.4f, 0.3f));
            Prim.Box("Mark", transform, new Vector3(0.3f, 0.06f, 0.12f), new Vector3(0, 0.52f, z), u.exit ? new Color(0.3f, 1f, 0.45f) : new Color(1f, 0.85f, 0.3f), false);
        }
        protected override void Draw(float dt) { }
    }
}
