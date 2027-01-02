using System;
using System.Collections.Generic;
using System.Diagnostics;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.Grid.PressSheetRows))]

namespace GE.Survival.Loop.Grid
{
    // GROUND-PRESS-1 (the director 1 Jan: step three of the foundation, "Yes to all 9"; 2 Jan: home may build it): a stone block SHAPES
    // the land. Switch grid.press, OFF by default; it needs grid.foundation and grid.frame.
    //   - Uphill the land is cut, 1 m at most, downhill it is raised, 1.1 m at most; flat 0.5 m round the block, eased out over 2 m (4 m where it cuts deeper than that metre). The rule: LandPress.
    //   - Past that metre the next block steps a whole metre up, unless three of its four sides are foundation of the floor's level already:
    //     then it goes in on that level and cuts up to 2 m. Its level is read from the SEED's land and the blocks at its sides, once, as it is set.
    //     It keeps that level when a neighbour is taken up.
    //   - The change belongs to the blocks: one taken up gives its land back, one missing from the middle stays flat by its neighbours.
    //   - The land is worked out from the standing blocks and never saved. The save only marks a build as one that presses (build flag 3).
    //     A build of an older save does not press, so nobody's old base moves.
    //   - What lies or stands on the land rides with it: GridPressRide.cs.
    // A LOAD: the blocks are read from the land page itself the moment it comes in (OnPageIn), before the wood, the things and the player
    // are put on the land. The builds themselves come a frame later and find the land as they left it.
    // Co-op: world state. Every PC has the same blocks, so it works out the same land; nothing else is sent. Who sets a block is FoundSet's argument.
    public sealed class PressSettings
    {
        public static readonly PressSettings Live = new PressSettings();
        public bool on;
        public float upM = 1.1f;
        public float downM = 1f;
        public float deepM = 2f;
        public float deepSides = 3f;
        public float flatM = 0.5f;
        public float blendM = 2f;
        public float blendDeepM = 4f;
        public float lipM = 0.08f;

        public LandPress.Rule Rule => new LandPress.Rule
        {
            Up = Mathf.Max(0f, upM),
            Down = Mathf.Max(0f, downM),
            Deep = Mathf.Max(0f, downM, deepM),
            Flat = Mathf.Max(0f, flatM),
            Blend = Mathf.Max(0f, blendM),
            BlendDeep = Mathf.Max(0f, blendM, blendDeepM),
            Lip = Mathf.Max(0f, lipM),
        };
    }

    static class PressSheetRows
    {
        static void Rows()
        {
            SwStatic("grid.press", () => PressSettings.Live.on, v => PressSettings.Live.on = v);
            Where<PressSettings>(Live);
            H<PressSettings>("grid.press_up_m", s => s.upM, (s, v) => s.upM = v);
            H<PressSettings>("grid.press_down_m", s => s.downM, (s, v) => s.downM = v);
            H<PressSettings>("grid.press_down_deep_m", s => s.deepM, (s, v) => s.deepM = v);
            H<PressSettings>("grid.press_deep_sides", s => s.deepSides, (s, v) => s.deepSides = v);
            H<PressSettings>("grid.press_flat_m", s => s.flatM, (s, v) => s.flatM = v);
            H<PressSettings>("grid.press_blend_m", s => s.blendM, (s, v) => s.blendM = v);
            H<PressSettings>("grid.press_blend_deep_m", s => s.blendDeepM, (s, v) => s.blendDeepM = v);
            H<PressSettings>("grid.press_lip_m", s => s.lipM, (s, v) => s.lipM = v);
        }

        static IEnumerable<PressSettings> Live()
        {
            yield return PressSettings.Live;
        }
    }

    // who listens to the pressed land. It is the world's and knows no player
    public sealed class PressLinks
    {
        /// <summary>The machines' side (Hud/World/PressMachines): the land in this box has moved, read your map of it again</summary>
        public Action<Vector2, Vector2> Moved;
        /// <summary>The crash's side: what it owns and the builder does not know (the work bench, things frozen in ice) goes with the land. The last one: does this place stand on a build</summary>
        public Action<LandPress.Change, Func<Vector3, float, bool>> Rides;
        /// <summary>The machines' side: may the land move within so many metres of a point; "" = yes, else the words of the refusal</summary>
        public Func<Vector3, float, string> Bar;
        /// <summary>A check listens: what happened, in order</summary>
        public Action<string> Told;
    }

    public sealed partial class GridBuild
    {
        public static readonly PressLinks Press = new PressLinks();
        public static bool PressOn => PressSettings.Live.on && FoundOn;

        // one build's blocks, as the land knows them. It is there before its build stands (a load) and after it has left with its page
        sealed class Pressed
        {
            public Slab S;
            public GroundData.Page Page;
            public Vector3 At;
            public readonly List<LandPress.Block> Blocks = new List<LandPress.Block>();
        }

        readonly List<Pressed> pressed = new List<Pressed>();
        readonly List<LandPress.Block> pressBlocks = new List<LandPress.Block>();
        IGroundHost pressHost;
        LandPress.Rule pressRule;

        // what the checks and the cost read
        public int PressWrites { get; private set; }
        public int PressPoints { get; private set; }
        public float PressMsLast { get; private set; }
        public float PressMsMost { get; set; }
        public int PressBuilds => pressed.Count;

        GroundData PressLand => one && one.Valley != null ? one.Valley.Ground : null;

        static bool SameRule(in LandPress.Rule a, in LandPress.Rule b) => a.Up == b.Up && a.Down == b.Down && a.Deep == b.Deep && a.Flat == b.Flat && a.Blend == b.Blend && a.BlendDeep == b.BlendDeep && a.Lip == b.Lip;

        // ---- where the land cannot move ----
        // the beds the wreck's pieces and its fires lie on are stamps of the seed (LandStamps, mode Level), so a load knows them before the wreck stands
        float PressFree(float x, float z)
        {
            var t = one.Valley as TerrainOne;
            var stamps = t && t.Gen != null ? t.Gen.Stamps : null;
            if (stamps == null || !stamps.Covers(x, z))
                return 1f;
            float free = 1f;
            foreach (var s in stamps.List)
                if (s.Mode == LandStampMode.Level)
                    free *= 1f - s.Weight(x, z, out _);
            return free;
        }

        static readonly Vector2Int[] FourSides = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
        readonly List<int> pressSides = new List<int>();

        /// <summary>The level a block of a build that presses takes on this square. deepest: how far its top lies over the pressed land at most</summary>
        public int PressFoot(Slab s, Vector2Int k, out float deepest)
        {
            pressSides.Clear();
            foreach (var d in FourSides)
                if (s.Cells.TryGetValue(k + d, out var c) && c.Block)
                    pressSides.Add(c.BlockLv);
            int need = Mathf.Clamp(Mathf.RoundToInt(PressSettings.Live.deepSides), 1, 4);
            var rule = PressSettings.Live.Rule;
            var mid = CellWorld(s, k);
            int lv = LandPress.LevelBySides(PressLand, mid, s.Yaw, cellM, s.Level0, flatSpreadM, PressFree, rule, pressSides, need, out deepest);
            if (pressSides.Count < need || Press.Bar == null)
                return lv;
            // a deep cut moves more land. Where a sleeper lies within that it is no deep cut: the block steps up, as it would without its sides
            int alone = LandPress.Level(PressLand, mid, s.Yaw, cellM, s.Level0, flatSpreadM, PressFree, rule, out float deepestAlone);
            if (alone <= lv || string.IsNullOrEmpty(Press.Bar(mid, 0.5f * cellM + rule.ReachDeep)))
                return lv;
            deepest = deepestAlone;
            return alone;
        }

        /// <summary>The extra questions for a first block when blocks press. fall: how far the ground falls on its square</summary>
        bool PressFirst(Vector3 at, float yaw, float fall, out string why)
        {
            if (!PressMay(at, yaw, out why))
                return false;
            float most = FS.reachM + PressSettings.Live.Rule.Up;
            if (fall <= most)
                return true;
            why = $"too steep for a first block: its square falls {fall:0.0} m, {most:0.#} m at most";
            return false;
        }

        /// <summary>The extra questions for a further block of a build that presses, and its level</summary>
        bool PressBlock(Slab s, Vector2Int k, out int lv, out string why)
        {
            lv = PressFoot(s, k, out float deepest);
            if (!PressMay(CellWorld(s, k), s.Yaw, out why))
                return false;
            if (deepest <= FS.reachM)
                return true;
            why = $"the ground lies {deepest:0.0} m under the build's level here, also when it is raised: a block reaches down {FS.reachM:0.#} m at most";
            return false;
        }

        // ---- a block came or went ----
        Pressed PressOf(Slab s)
        {
            foreach (var p in pressed)
                if (p.S == s)
                    return p;
            return null;
        }

        static Pressed PressRead(Pressed p, GridBuild g, Slab s)
        {
            p.S = s;
            p.Page = null;
            p.At = s.At;
            p.Blocks.Clear();
            foreach (var c in s.Cells.Values)
                if (c.Block)
                    p.Blocks.Add(new LandPress.Block(g.CellWorld(s, c.K), s.Yaw, g.cellM, g.BaseY(s, c.K, c.BlockLv)));
            return p;
        }

        /// <summary>A block was set on this square or taken from it: the land round it is worked out anew, and what is on it rides</summary>
        public void PressSquare(Slab s, Vector2Int k)
        {
            if (s == null || !s.Press)
                return;
            var p = PressOf(s);
            if (p == null)
                pressed.Add(p = new Pressed());
            PressRead(p, this, s);
            if (p.Blocks.Count == 0)
                pressed.Remove(p);
            PressListen();
            bool stands = BlockOn(s, k);
            var rule = PressSettings.Live.Rule;
            PressWrite(PressBlockOf(s, k).Box(PressDeep(s, k) ? rule.ReachDeep : rule.Reach), true, stands ? s : null, k);
        }

        LandPress.Block PressBlockOf(Slab s, Vector2Int k) => new LandPress.Block(CellWorld(s, k), s.Yaw, cellM, s.Cells.TryGetValue(k, out var c) ? BaseY(s, k, c.BlockLv) : s.Level0);

        /// <summary>Does the block of this square (also one just taken up) cut the land deeper than a block may by itself</summary>
        public bool PressDeep(Slab s, Vector2Int k) => PressLand != null && LandPress.StandsDeep(PressLand, PressBlockOf(s, k), PressFree, PressSettings.Live.Rule);

        /// <summary>Does a deep block beside this one still need it as a side; "" = no, else the words of the refusal. Always "" with the switch off</summary>
        public string PressNeeds(Slab s, Vector2Int k)
        {
            if (!PressOn || s == null || !s.Press || PressLand == null || !BlockOn(s, k))
                return "";
            var rule = PressSettings.Live.Rule;
            int need = Mathf.Clamp(Mathf.RoundToInt(PressSettings.Live.deepSides), 1, 4);
            int? LevelOf(Vector2Int q) => s.Cells.TryGetValue(q, out var c) && c.Block ? c.BlockLv : (int?)null;
            // the first block got its level from nobody's sides, and it can only be taken up last: it never holds a side
            bool Deep(Vector2Int q) => q != Vector2Int.zero && LandPress.Level(PressLand, CellWorld(s, q), s.Yaw, cellM, s.Level0, flatSpreadM, PressFree, rule, out _) > LevelOf(q);
            return LandPress.SideNeeded(k, LevelOf, Deep, need) ? "the block beside it is cut deep into the hill and needs this side: take that one up first" : "";
        }

        // builds leave the scene with their page: their blocks still press whatever of their land is in the window
        void PressAway(GroundData.Page page, Predicate<Slab> which)
        {
            foreach (var p in pressed)
                if (p.S != null && which(p.S))
                {
                    p.S = null;
                    p.Page = page;
                }
        }

        // a page came in with builds in it: the land is pressed now, before anything is put on it
        void PressIn(GroundData.Page page, float[] a, int i0, int j0)
        {
            if (a == null || a.Length < HeadN || Mathf.RoundToInt(a[0]) != SaveVersion || Mathf.Abs(a[1] - cellM) > 1e-4f)
                return;
            pressed.RemoveAll(p => p.Page == page);
            var corner = Corner(saveData, i0, j0);
            int builds = Mathf.RoundToInt(a[2]);
            int at = HeadN;
            bool any = false;
            for (int n = 0; n < builds && at + BuildN <= a.Length; n++)
            {
                int pieces = Mathf.RoundToInt(a[at + 7]);
                int first = at + BuildN;
                int end = first + pieces * PieceN;
                if (end > a.Length)
                    break;
                if (a[at] > 2.5f)
                {
                    var p = new Pressed { Page = page, At = new Vector3(a[at + 1] + corner.x, a[at + 2], a[at + 3] + corner.z) };
                    float yaw = a[at + 4];
                    var turn = Quaternion.Euler(0f, yaw, 0f);
                    for (int q = first; q < end; q += PieceN)
                        if (Mathf.RoundToInt(a[q]) == KBlock)
                            p.Blocks.Add(new LandPress.Block(p.At + turn * new Vector3(a[q + 1] * cellM, 0f, a[q + 2] * cellM), yaw, cellM, a[at + 6] + a[q + 3] * StepM));
                    if (p.Blocks.Count > 0)
                    {
                        pressed.Add(p);
                        any = true;
                    }
                }
                at = end;
            }
            if (!any)
                return;
            PressListen();
            foreach (var p in pressed)
                if (p.Page == page)
                    PressWrite(PressBox(p), false, null, default);
            Press.Told?.Invoke($"land pressed from page {i0},{j0}");
        }

        // a build of a save stands again: it takes over its blocks' entry (a page's), or is a new one (fixed ground has no pages)
        void PressLoaded(Slab s)
        {
            foreach (var p in pressed)
                if (p.S == null && (Flat(p.At) - Flat(s.At)).sqrMagnitude < 4e-4f)
                {
                    PressRead(p, this, s);
                    Press.Told?.Invoke("a build stands on land that was pressed already");
                    return;
                }
            var fresh = PressRead(new Pressed(), this, s);
            if (fresh.Blocks.Count == 0)
                return;
            pressed.Add(fresh);
            PressListen();
            PressWrite(PressBox(fresh), false, null, default);
            Press.Told?.Invoke("a build stands, its land pressed after it");
        }

        // every build goes (a load is about to set the saved ones): their land lies as the seed laid it, and the trees that stay go with it.
        // The wood and the player do not ride: a load has put them, or will, where they were saved
        void PressClear()
        {
            if (pressed.Count == 0)
                return;
            var were = pressed.ToArray();
            pressed.Clear();
            rideLate.Clear();
            foreach (var p in were)
                PressWrite(PressBox(p), false, null, default);
        }

        // ---- the land ----
        static Rect PressBox(Pressed p)
        {
            float reach = PressSettings.Live.Rule.ReachDeep; // which of them stand deep is not asked here
            var box = p.Blocks[0].Box(reach);
            foreach (var b in p.Blocks)
            {
                var o = b.Box(reach);
                box = Rect.MinMaxRect(Mathf.Min(box.xMin, o.xMin), Mathf.Min(box.yMin, o.yMin), Mathf.Max(box.xMax, o.xMax), Mathf.Max(box.yMax, o.yMax));
            }
            return box;
        }

        void PressWrite(Rect box, bool live, Slab fresh, Vector2Int freshK)
        {
            var g = PressLand;
            if (g == null)
                return;
            long t0 = Stopwatch.GetTimestamp();
            pressRule = PressSettings.Live.Rule;
            pressBlocks.Clear();
            foreach (var p in pressed)
                pressBlocks.AddRange(p.Blocks);
            var c = LandPress.Write(g, pressBlocks, box, PressFree, pressRule);
            if (c != null)
            {
                PressWrites++;
                PressPoints += c.Points;
                PressRide(c, live, fresh, freshK);
                PressMeasure(c.Box);
                Press.Moved?.Invoke(c.Box.min, c.Box.max);
            }
            PressMsLast = (Stopwatch.GetTimestamp() - t0) * 1000f / Stopwatch.Frequency;
            PressMsMost = Mathf.Max(PressMsMost, PressMsLast);
        }

        // the window moved over the world: land that came in new lies as the seed laid it, so every build in it presses again
        void PressWindow()
        {
            if (!this)
            {
                PressDeaf();
                return;
            }
            foreach (var p in pressed)
                PressWrite(PressBox(p), false, null, default);
            Press.Told?.Invoke("the window moved: the land is pressed");
        }

        void PressListen()
        {
            var h = one ? one.Valley as IGroundHost : null;
            if (h == pressHost)
                return;
            PressDeaf();
            pressHost = h;
            if (h != null)
            {
                h.WindowMoved += PressWindow;
                DeadForestView.FeetAt.Reach = PressFootReach;
            }
        }

        void PressDeaf()
        {
            if (pressHost != null)
                pressHost.WindowMoved -= PressWindow;
            pressHost = null;
            DeadForestView.FeetAt.Reach = null;
        }

        // the snow at a tree's foot ends at a block's edge, it does not lie over the block
        float PressFootReach(Vector2 from, Vector2 dir, float want)
        {
            foreach (var p in pressed)
                foreach (var b in p.Blocks)
                    if (Mathf.Abs(b.X - from.x) < want + 1f && Mathf.Abs(b.Z - from.y) < want + 1f)
                        want = b.Enter(from, dir, want);
            return want;
        }

        // a number of the sheet was turned while blocks stand
        void PressTick()
        {
            if (pressed.Count == 0)
                return;
            var now = PressSettings.Live.Rule;
            if (SameRule(now, pressRule))
                return;
            float wider = Mathf.Max(0f, pressRule.ReachDeep - now.ReachDeep);
            foreach (var p in pressed.ToArray())
            {
                var box = PressBox(p);
                PressWrite(Rect.MinMaxRect(box.xMin - wider, box.yMin - wider, box.xMax + wider, box.yMax + wider), true, null, default);
            }
        }

        // the blocks and the walls that reach down in this box are measured again to the earth as it lies now
        void PressMeasure(Rect box)
        {
            foreach (var s in Slabs)
            {
                if (!s.Found)
                    continue;
                bool any = false;
                foreach (var c in s.Cells.Values)
                {
                    var m = CellWorld(s, c.K);
                    if (!Near(box, m))
                        continue;
                    any = true;
                    var body = c.Block ? c.Block.Find("body") : null;
                    if (!body)
                        continue;
                    Heights(m, s.Yaw, out _, out _, out float earth);
                    float h = Mathf.Max(0.12f, BaseY(s, c.K, c.BlockLv) - earth + 0.1f);
                    body.localPosition = new Vector3(0f, -h * 0.5f, 0f);
                    body.localScale = new Vector3(cellM, h, cellM);
                }
                if (!any)
                    continue;
                s.Dirty = true;
                foreach (var w in s.Walls)
                {
                    if (!w || w.Column || !w.Grounded || !Near(box, w.transform.position))
                        continue;
                    FoundReach(s, w);
                    Reshape(s, w.K, w.Level);
                }
            }
        }

        bool Near(Rect box, Vector3 p) => p.x > box.xMin - cellM && p.x < box.xMax + cellM && p.z > box.yMin - cellM && p.z < box.yMax + cellM;
    }
}
