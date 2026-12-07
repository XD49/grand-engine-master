using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 C1-3 part 1: the stress map, one copy for the player run (StressRun, "-stress") and the bot check (tools/bot/stress.cs).
    // Size is a knob, stress_size (or "-stressSize N" on a player's command line): 1 = one block = the old map (1,000 belts, 200
    // machines, 100 chests), 20 = twenty blocks (20,000 belts, 4,000 machines). Blocks sit in a grid round the Engine, nearest
    // first, skipping any slot that overlaps the Engine or a building. A block is 25 ore chains and 25 fed belt lanes:
    //   ore chain: burner drill on iron (one long patch down the block) -> inserter -> 19 belts -> inserter -> stone smelter ->
    //              belt -> inserter -> chest
    //   belt lane: 19 belts fed iron at the start, a drain belt at the end, 3 inserters pulling into chests
    // FeedDrain (call it every frame or step) tops every lane up, empties the drains and keeps every smelter and drill in coal,
    // so the new smelters work. It hands out no memory.
    // M1 v2 C1-4: and 100 Ground Shafts a block (2,000 at size 20), in the two free rows along its top: they link into one
    // network per row of blocks. The map's arms are set to need no heat (heat_need_arm 0 while it runs): this map measures the
    // cost of the Shafts sitting there, not a heat balance, and its flow stays the one C1-3 measured.
    public sealed class StressMap
    {
        public const int ROWS = 25, LANE = 20, W = 62, H = ROWS * 3 + 2, GapX = 4, GapY = 4;
        public readonly List<BeltTile> belts = new List<BeltTile>(), feeds = new List<BeltTile>(), drains = new List<BeltTile>();
        public readonly List<Smelter> smelters = new List<Smelter>();
        public readonly List<BurnerDrill> drills = new List<BurnerDrill>();
        public readonly List<GroundShaft> shafts = new List<GroundShaft>();
        public const int ShaftsPerBlock = 100;
        public readonly List<Vector2Int> blocks = new List<Vector2Int>(); // each block's corner
        public int machines, chests, filled;
        public float size;
        float armNeedWas = -1f;
        // C1-4 review: the stress run is over: the arms' heat need goes back to what it was
        public void End() { if (armNeedWas >= 0f) { Knobs.Set("heat_need_arm", armNeedWas); armNeedWas = -1f; } }

        // the size: "-stressSize N" on the command line, else the knob
        public static float Size()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-stressSize");
            if (i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s)) return s;
            return Knobs.Get("stress_size", 1f);
        }

        public static StressMap Build(float size)
        {
            var m = new StressMap { size = size };
            m.armNeedWas = Knobs.Get("heat_need_arm", 1.3f);
            Knobs.Set("heat_need_arm", 0f); // C1-4: see the note at the top; End() puts it back
            int n = Mathf.Max(1, Mathf.RoundToInt(size));
            // slots in a grid round the Engine, nearest first
            var slots = new List<Vector2Int>();
            int k = Mathf.CeilToInt(Mathf.Sqrt(n)) + 2;
            for (int i = -k; i <= k; i++) for (int j = -k; j <= k; j++) slots.Add(new Vector2Int(i * (W + GapX) - W / 2, j * (H + GapY) - H / 2));
            slots.Sort((a, b) => (a + new Vector2Int(W / 2, H / 2)).sqrMagnitude.CompareTo((b + new Vector2Int(W / 2, H / 2)).sqrMagnitude));
            var parent = new GameObject("StressMap").transform;
            float body = EngineCore.Half + 2f;
            foreach (var o in slots)
            {
                if (m.blocks.Count >= n) break;
                if (o.x + W >= -body && o.x - 1 <= body && o.y + H >= -body && o.y - 1 <= body) continue; // the Engine
                if (!Free(o)) continue;
                m.Block(o, parent);
            }
            Belts.Ensure();
            for (int pass = 0; pass < 8; pass++)
                foreach (var bt in m.belts) { var from = bt.origin - Grid.Dirs[bt.dir]; while (bt.CanTake(OreType.Iron, from)) { bt.Take(OreType.Iron, from); m.filled++; } }
            m.FeedDrain();
            return m;
        }

        static bool Free(Vector2Int o)
        {
            for (int i = -1; i <= W; i++) for (int j = -1; j <= H; j++) if (!Grid.Free(o + new Vector2Int(i, j))) return false;
            return true;
        }

        void Block(Vector2Int o, Transform parent)
        {
            blocks.Add(o);
            // one iron patch under the block's drill column (2 tiles wide), deep enough never to run out in a run
            var p = new OrePatch(OreType.Iron, o.x, o.y, 2, H, 1000000);
            for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 1000000;
            OrePatches.All.Add(p);
            for (int col = 0; col < 2; col++)
                for (int r = 0; r < ROWS; r++)
                {
                    int bx = col * 31, y = r * 3;
                    Vector2Int T(int x, int yy) => o + new Vector2Int(x, yy);
                    if (col == 0)
                    {
                        drills.Add(BurnerDrill.Make(T(bx, y), 1)); machines++; // out tile (bx+2, y+1); the inserter at (bx+2, y) takes from its back
                        Inserter.Make(T(bx + 2, y), 1); machines++;
                        for (int i = 0; i < LANE - 1; i++) belts.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        Inserter.Make(T(bx + 2 + LANE, y), 1); machines++;
                        smelters.Add(Smelter.Make(T(bx + 3 + LANE, y - 1), 1)); machines++; // PF-4: 2 x 2, its mouth is (bx+5+LANE, y)
                        belts.Add(BeltTile.Make(T(bx + 5 + LANE, y), 1)); // the smelter pushes onto a belt only
                        Inserter.Make(T(bx + 6 + LANE, y), 1); machines++;
                        Chest.Make(T(bx + 7 + LANE, y)); chests++;
                    }
                    else
                    {
                        int first = belts.Count;
                        for (int i = 0; i < LANE - 1; i++) belts.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        var dr = BeltTile.Make(T(bx + 2 + LANE, y), 1);
                        belts.Add(dr); feeds.Add(belts[first]); drains.Add(dr);
                        for (int q = 0; q < 3; q++) { int x = bx + 7 + q * 5; Inserter.Make(T(x, y + 1), 0); machines++; Chest.Make(T(x, y + 2)); chests++; }
                    }
                }
            // C1-4: the Ground Shafts, rows H - 2 and H - 1 (free: the chains end at row ROWS * 3 - 1)
            for (int i = 0; i < ShaftsPerBlock; i++) shafts.Add(GroundShaft.Make(o + new Vector2Int(i % W, H - 2 + i / W)));
        }

        // every frame or step: iron into the lanes, the drains emptied, coal topped up (no memory handed out)
        public void FeedDrain()
        {
            for (int i = 0; i < feeds.Count; i++) { var bt = feeds[i]; var from = bt.origin - Grid.Dirs[bt.dir]; if (bt.CanTake(OreType.Iron, from)) bt.Take(OreType.Iron, from); }
            for (int i = 0; i < drains.Count; i++) { var bt = drains[i]; while (bt.Count > 0) bt.TakeFront(); }
            for (int i = 0; i < smelters.Count; i++) { var s = smelters[i]; var from = s.origin + Vector2Int.up - Grid.Dirs[s.dir]; while (s.CanTake(OreType.Coal, from)) s.Take(OreType.Coal, from); }
            for (int i = 0; i < drills.Count; i++) { var d = drills[i]; var from = d.origin + Vector2Int.down; while (d.CanTake(OreType.Coal, from)) d.Take(OreType.Coal, from); }
        }

        public Vector3 Middle => blocks.Count > 0 ? Grid.ToWorld(blocks[0] + new Vector2Int(W / 2, H / 2)) : Vector3.zero;
        public string Head => $"STRESS size {size}: {blocks.Count} blocks, {belts.Count} belts, {machines} machines ({drills.Count} burner drills, {smelters.Count} smelters, {machines - drills.Count - smelters.Count} inserters), {chests} chests, {shafts.Count} Ground Shafts; {Grid.all.Count} buildings; {filled} items put on the belts";
    }
}
