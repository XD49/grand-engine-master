using System.Collections.Generic;
using GE.Survival.Items;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // FOREST-ROCKS-1 (director 12-30: "i cant find any rocks"): -l12kRocks beside the start's own switches. After the start, where he wakes:
    // the hand rocks (cobbles) the land's rule gives within 30, 60 and 120 m, every rejected spot near there by its rule, what the rig made of them
    // (made, on the ground, not in a tree, active), and one taken into his bag the way his hand takes it. Lines "L12S ROCKS".
    public static partial class Land12kStart
    {
        static readonly bool rocks = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kRocks") >= 0;
        static readonly float[] RocksR = { 30f, 60f, 120f };
        static int rocksStep; static float rocksAt;

        static string Three(Vector2 me, List<Vector2> at) { var n = new int[3]; foreach (var a in at) { float d = (a - me).magnitude; for (int i = 0; i < 3; i++) if (d <= RocksR[i]) n[i]++; } return $"{n[0]} / {n[1]} / {n[2]}"; }

        // FOREST-ROCKS-1: the capped litter over the whole forest (the trees worked out, not the placed tiles), dry and outside every trunk, as the game's
        static GE.Survival.Camp.LitterField ToolField(DeadForest df, TerrainOne t)
        {
            var near = new List<ForestTree>(); float search = ItemPlacer.TrunkSearchM(df.K);
            return new GE.Survival.Camp.LitterField(df.K, (x, z, r, l) => { df.Near(x, z, r, l); return true; }, at => t.Gen.Valley.Wind(at.x, at.y, out _), at =>
            {
                if (t.Gen.Valley.WaterWithin(at.x, at.y, 0.3f)) return true; near.Clear(); df.Near(at.x, at.y, search, near);
                foreach (var tr in near) if (ItemPlacer.OutsideTrunkM(df.K, tr, at) < 0.15f) return true; return false;
            });
        }

        static void RocksStep(TerrainOne t, float now)
        {
            var rig = Object.FindAnyObjectByType<ItemsRig>();
            if (rocksStep == 0)
            {
                if (!rig) { Check(false, "ROCKS no items rig in the scene"); step = 5; liftAt -= 100f; return; }
                rocksStep = 1; rocksAt = now; return;
            }
            if (rocksStep == 1 && !(rig.Settled && now - rocksAt > 4f) && now - rocksAt < 60f) return;
            var me = woke; var table = rig.Table; int rc = table.rows.FindIndex(r => r.id == "cobble"); var row = table.rows[rc];
            var land = new ValleyLandFacts(t.Gen); var placer = new ItemPlacer(table, land, t.Seed) { Hidden = new HashSet<string>(rig.Hidden) };
            Say($"ROCKS {tag}: he woke at {me.x:0.0},{me.y:0.0}; the cobble row: place {row.place}, {row.perBankM} a metre of bank, band {row.minM}-{row.maxM} m, slope <= {row.maxSlopeDeg}, open ground {row.openPerHa} a hectare today, {row.openPerHa12k} on the 12 km land, this land reads {placer.OpenPerHa(row)} (tree {row.openTreeM} m), spacing {row.spacingM} m; hidden rows: {string.Join(",", rig.Hidden)}");

            // 1. what the rule gives (the placer, the same draws the rig uses)
            var swA = System.Diagnostics.Stopwatch.StartNew(); var placed = placer.Area(new Rect(me.x - 125f, me.y - 125f, 250f, 250f)); swA.Stop(); Say($"ROCKS {tag}: the land's rule for the 250 m square around him took {swA.Elapsed.TotalMilliseconds:0} ms (all rows; the rig makes it a page at a time)"); var cob = new List<Vector2>(); var other = new Dictionary<string, List<Vector2>>();
            foreach (var it in placed) { var p = new Vector2(it.At.x, it.At.z); if (it.Id == "cobble") cob.Add(p); else { if (!other.TryGetValue(it.Id, out var l)) other[it.Id] = l = new List<Vector2>(); l.Add(p); } }
            Say($"ROCKS {tag}: cobbles by the land's rule within 30 / 60 / 120 m: {Three(me, cob)}");
            { var bank = new List<Vector2>(); var foot = new List<Vector2>(); var brk = new List<Vector2>(); var open = new List<Vector2>();
              foreach (var it in placed) { if (it.Id != "cobble") continue; var p = new Vector2(it.At.x, it.At.z); (ItemPlacer.IsBreak(it.K) ? brk : ItemPlacer.IsFoot(it.K) ? foot : it.K >= (1 << 20) ? open : bank).Add(p); }
              Say($"ROCKS {tag}:   by cause, within 30 / 60 / 120 m: on banks (gravel bars) {Three(me, bank)}; at a dead tree's foot {Three(me, foot)}; at the foot of a steep break {Three(me, brk)}; open ground {Three(me, open)}"); }
            { uint h = 2166136261u; void Mx(int v) { unchecked { h = (h ^ (uint)v) * 16777619u; } } foreach (var it in placed) { foreach (var ch in it.Id) Mx(ch); Mx(it.Cx); Mx(it.Cz); Mx(it.K); Mx(it.Member); Mx(Mathf.RoundToInt(it.At.x * 1000f)); Mx(Mathf.RoundToInt(it.At.z * 1000f)); }
              Say($"ROCKS {tag}: every placed thing within 125 m: {placed.Count}, their ids, keys and places hash {h:x8}"); }
            foreach (var kv in other) Say($"ROCKS {tag}:   {kv.Key} within 30 / 60 / 120 m: {Three(me, kv.Value)}");

            // 2. the ground near him by the rule's own tests, 1 m apart within 120 m (the bank rule) and the open rule as if it were on
            int pts = 0, water = 0, sub = 0, slope = 0, noRun = 0, still = 0, notInside = 0, band = 0, fits = 0, oTree = 0, oSlope = 0, oWater = 0, oFits = 0; float nearRun = float.MaxValue;
            var df = t.Gen.Valley.Forest; var near = new List<ForestTree>();
            for (float dz = -120f; dz <= 120f; dz += 1f)
                for (float dx = -120f; dx <= 120f; dx += 1f)
                {
                    if (dx * dx + dz * dz > 120f * 120f) continue; float x = me.x + dx, z = me.y + dz; pts++;
                    if (land.IsWater(x, z)) { water++; continue; }
                    bool odd = ((int)(dx + 200f) & 1) == 0 && ((int)(dz + 200f) & 1) == 0; // the open rule every 2 m
                    if (odd) { if (land.NearestTree(x, z, row.openTreeM, out _) || (df != null && df.Near(x, z, row.openTreeM, near).Count > 0)) oTree++; else if (land.SlopeDeg(x, z) > row.maxSlopeDeg) oSlope++; else if (land.WaterWithin(x, z, 4f)) oWater++; else oFits++; near.Clear(); }
                    if (!land.WaterWithin(x, z, row.maxM + 2f)) continue; // the bank rule only looks by water
                    if (!row.InSub(land.Sub(x, z))) { sub++; continue; }
                    if (land.SlopeDeg(x, z) > row.maxSlopeDeg) { slope++; continue; }
                    var w = land.Water(x, z, row.maxM + 2f);
                    if (w.Kind == WaterKind.Running) nearRun = Mathf.Min(nearRun, new Vector2(dx, dz).magnitude);
                    if (w.Kind == WaterKind.None) { noRun++; continue; }
                    if (w.Kind == WaterKind.Still) { still++; continue; }
                    if (w.Bend >= 0) { notInside++; continue; }
                    if (w.Edge < row.minM || w.Edge > row.maxM) { band++; continue; }
                    fits++;
                }
            Say($"ROCKS {tag}: the ground within 120 m, 1 m apart: {pts} spots, {water} water; by water the bank rule says: sub-biome {sub}, slope {slope}, no water in reach {noRun}, still water {still}, not the inside of a bend {notInside}, outside the 0-3 m band {band}, fits {fits}; running water nearest {(nearRun < 1e6f ? $"{nearRun:0} m" : "none within 120 m")}");
            Say($"ROCKS {tag}: the open-ground rule (off today, {row.openPerHa}/ha) at 2 m apart would say: tree within {row.openTreeM} m {oTree} (the dead forest's trees counted too: {(df != null ? "yes" : "no forest")}), slope {oSlope}, water within 4 m {oWater}, fits {oFits} ({oFits * 4f / 10000f:0.00} ha)");

            // 3. what the rig made: each placed cobble within 120 m has a thing, active, on the ground, not in a dead tree
            var things = Object.FindObjectsByType<ItemThing>(FindObjectsInactive.Include, FindObjectsSortMode.None); int made = 0, live = 0, onGround = 0, inTree = 0, missing = 0; ItemThing nearest = null; float best = float.MaxValue;
            var byAt = new Dictionary<Vector2Int, ItemThing>(); foreach (var th in things) if (th && th.Id == "cobble") byAt[Vector2Int.RoundToInt(th.At * 10f)] = th;
            foreach (var p in cob)
            {
                if ((p - me).magnitude > 120f) continue;
                if (!byAt.TryGetValue(Vector2Int.RoundToInt(p * 10f), out var th)) { missing++; continue; }
                made++; if (th.gameObject.activeInHierarchy) live++;
                var tp = th.transform.position; float g = t.Ground.SurfaceHeight(tp.x, tp.z); if (tp.y > g - 0.1f && tp.y < g + 0.5f) onGround++;
                if (df != null) { float hs = ItemPlacer.StoneHalfM(row); df.Near(tp.x, tp.z, ItemPlacer.TrunkSearchM(df.K), near); foreach (var tr in near) if (ItemPlacer.OutsideTrunkM(df.K, tr, new Vector2(tp.x, tp.z)) < hs) { inTree++; break; } } near.Clear();
                float d = (p - me).magnitude; if (th.gameObject.activeInHierarchy && d < best) { best = d; nearest = th; }
            }
            Say($"ROCKS {tag}: of those within 120 m the rig made {made}, not made {missing} (pages further than {rig.radiusM} m are not made), active {live}, on the ground (0.1 m under to 0.5 m over) {onGround}, inside a dead tree (its middle within a trunk's drawn radius, the foot's flare and a fallen tree's length counted, plus the stone's half size) {inTree}; hidden in rock {rig.HiddenInRock}");
            int byHand = 0; foreach (var th in rig.ByHand) if (th && th.Id == "cobble" && (th.At - me).magnitude <= 120f) byHand++;
            Say($"ROCKS {tag}: cobbles laid by hand (not the rule) within 120 m: {byHand}");

            // 3b. the axe's other need (a stick) and what a fire needs: loose wood pieces by kind within 30 / 60 / 120 m, and his bag at the start
            { var wr = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); var kinds = new SortedDictionary<string, List<Vector2>>();
              if (wr && wr.W != null) foreach (var p in wr.W.Pieces) { if (p.Stone) { if (!kinds.TryGetValue("stone " + p.Kind, out var sl)) kinds["stone " + p.Kind] = sl = new List<Vector2>(); sl.Add(new Vector2(p.A.x + p.B.x, p.A.z + p.B.z) * 0.5f); continue; }
                  bool hot = false; foreach (var sg in p.S) if (sg.S == GE.Survival.Fire.SegState.Burning) hot = true; if (hot) continue;
                  if (!kinds.TryGetValue(p.Kind, out var l)) kinds[p.Kind] = l = new List<Vector2>(); l.Add(new Vector2(p.A.x + p.B.x, p.A.z + p.B.z) * 0.5f); }
              foreach (var kv in kinds) Say($"ROCKS {tag}:   loose {kv.Key} (not burning) within 30 / 60 / 120 m: {Three(me, kv.Value)}");
              var bag = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); if (bag && bag.Inv != null) { var b = ""; for (int i = 0; i < bag.Inv.Slots.Length; i++) { var sl = bag.Inv.Slots[i]; if (sl != null && !string.IsNullOrEmpty(sl.Id)) b += $" {sl.Id}"; } Say($"ROCKS {tag}: his bag at the start:{(b.Length > 0 ? b : " empty")}"); } }
            // 4. one taken into his bag the way the hand takes it
            var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
            if (nearest && inv && inv.Inv != null)
            {
                int was = inv.Inv.CountOf("cobble"); var m = typeof(GE.Survival.Loop.LoopInventory).GetMethod("StoreItem", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                bool took = m != null && (bool)m.Invoke(inv, new object[] { nearest, true });
                Check(took && inv.Inv.CountOf("cobble") == was + 1, $"ROCKS {tag}: the nearest made cobble ({best:0} m from where he woke) goes into his bag: cobbles {was} to {inv.Inv.CountOf("cobble")}");
            }
            else Say($"ROCKS {tag}: no made cobble within 120 m to take");

            // 4b. the ring rocks laid by hand at the hull fire: does the hand take one, and does it count for the axe (Lead 12-30)
            if (inv && inv.Inv != null)
            {
                ItemThing ring = null; float rb = float.MaxValue; foreach (var th in rig.ByHand) if (th && th.Id == "cobble") { float d = (th.At - me).magnitude; if (d < rb) { rb = d; ring = th; } }
                if (ring)
                {
                    int was = inv.Inv.CountOf("cobble"); var m = typeof(GE.Survival.Loop.LoopInventory).GetMethod("StoreItem", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    bool took = m != null && (bool)m.Invoke(inv, new object[] { ring, true });
                    Check(took && inv.Inv.CountOf("cobble") == was + 1, $"ROCKS {tag}: a ring rock laid by hand ({rb:0} m from where he woke) goes into his bag the hand's way: cobbles {was} to {inv.Inv.CountOf("cobble")}");
                }
                else Say($"ROCKS {tag}: no ring rock laid by hand to take");
                // 4c. the axe: a loose stick into the bag the hand's way, then the axe made from the bag
                var wr = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); GE.Survival.Fire.WoodPiece stick = null; float sb = float.MaxValue;
                if (wr && wr.W != null) foreach (var p in wr.W.Pieces) { if (p.Stone || p.Held || p.Carried || p.Kind != "stick" || p.AnyHot) continue; float d = (new Vector2(p.Mid.x, p.Mid.z) - me).magnitude; if (d < sb) { sb = d; stick = p; } }
                bool stored = stick != null && inv.Store(stick); var craft = Object.FindAnyObjectByType<GE.Survival.Loop.LoopCraft>();
                Say($"ROCKS {tag}: a loose stick ({(stick != null ? sb.ToString("0") : "none")} m from where he woke) into his bag: {(stored ? "yes" : "no")}; his bag now: {inv.Inv.CountOf("stick")} stick, {inv.Inv.CountOf("cobble")} cobble; the axe can be made: {(craft && craft.CanAxe ? "yes" : "no")}");
                if (inv.Inv.CountOf("cobble") > 0) Check(craft && craft.MakeAxe() && inv.Inv.CountOf("axe") > 0, $"ROCKS {tag}: the axe made from his bag (a stick and a cobble he took): axes {(craft ? craft.AxesMade : 0)}");
            }

            // 5. how EASY (Lead 12-30, "find easy as stick"): metres to the nearest and the third rock and stick, from the wake place and from 20 forest spots
            {
                var sticks = new List<Vector2>(); var lit = new List<GE.Survival.Camp.ForestLitter.Bit>(); var trees = new List<ForestTree>();
                GE.Survival.Camp.LitterField fld = df != null && GE.Survival.Camp.LitterField.On(df.K) ? ToolField(df, t) : null; var swF = System.Diagnostics.Stopwatch.StartNew(); // FOREST-ROCKS-1: the sticks as the game lays them (capped when the forest's row says so)
                if (df != null) { df.Near(me.x, me.y, 125f, trees); foreach (var tr in trees) { if (fld != null) fld.Final(tr, lit); else GE.Survival.Camp.ForestLitter.Under(df.K, tr, t.Gen.Valley.Wind(tr.Pos.x, tr.Pos.y, out _), lit); foreach (var b in lit) if (b.Kind == "stick") sticks.Add(b.At); } }
                else { var wr = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); if (wr && wr.W != null) foreach (var p in wr.W.Pieces) if (!p.Stone && p.Kind == "stick") sticks.Add(new Vector2(p.Mid.x, p.Mid.z)); }
                swF.Stop();
                const float Far = 35f; float Nth(List<Vector2> at, Vector2 c, int n) { var d = new List<float>(); foreach (var a in at) { float m = (a - c).magnitude; if (m <= Far) d.Add(m); } d.Sort(); return d.Count >= n ? d[n - 1] : float.PositiveInfinity; }
                string M(float v) => float.IsInfinity(v) ? $">{Far:0}" : v.ToString("0.0");
                var spots = new List<Vector2>(); var rnd = new System.Random(t.Seed * 7919 + 17); var tn = new List<ForestTree>();
                for (int tries = 0; tries < 4000 && spots.Count < 20; tries++)
                {
                    float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 90f * Mathf.Sqrt((float)rnd.NextDouble()); var c = me + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                    if (land.IsWater(c.x, c.y)) continue; if (df != null) { tn.Clear(); if (df.Near(c.x, c.y, 4f, tn).Count == 0) continue; } spots.Add(c);
                }
                string Row(List<Vector2> at, string what)
                {
                    var n1 = new List<float>(); var n3 = new List<float>(); int over = 0; foreach (var c in spots) { float a = Nth(at, c, 1), b = Nth(at, c, 3); n1.Add(a); n3.Add(b); if (a > 25f) over++; }
                    n1.Sort(); n3.Sort(); int k = n1.Count;
                    return $"{what}: from the wake place nearest {M(Nth(at, me, 1))} m, third {M(Nth(at, me, 3))} m; at {k} {(df != null ? "forest" : "land")} spots nearest median {(k > 0 ? M(n1[k / 2]) : "-")} m, worst {(k > 0 ? M(n1[k - 1]) : "-")} m; third median {(k > 0 ? M(n3[k / 2]) : "-")} m, worst {(k > 0 ? M(n3[k - 1]) : "-")} m; spots with no {what} within 25 m: {over}";
                }
                Say($"ROCKS {tag}: EASY rocks (the land's rule, not by hand) {Row(cob, "rock")}; within 30 m of the wake: {Three(me, cob).Split('/')[0].Trim()}");
                if (df != null)
                {   // the stick cut by the forest's own rule (the loose pieces above are laid a few a tick near him, so they count time, not the rule)
                    var fi = typeof(ForestRow).GetField("LitterStickRate"); float rate = df.K.LitterStickRate; var all = new List<Vector2>();
                    fi.SetValue(df.K, 1f); foreach (var tr in trees) { GE.Survival.Camp.ForestLitter.Under(df.K, tr, t.Gen.Valley.Wind(tr.Pos.x, tr.Pos.y, out _), lit); foreach (var b in lit) if (b.Kind == "stick") all.Add(b.At); } fi.SetValue(df.K, rate);
                    int a30 = 0, c30 = 0, a120 = 0, c120 = 0; foreach (var a in all) { float d = (a - me).magnitude; if (d <= 30f) a30++; if (d <= 120f) a120++; } foreach (var a in sticks) { float d = (a - me).magnitude; if (d <= 30f) c30++; if (d <= 120f) c120++; }
                    Say($"ROCKS {tag}: STICKS by the forest's rule within 30 / 120 m: without the cut {a30} / {a120}, with litter_stick_rate {rate} {c30} / {c120} (share {(a120 > 0 ? (float)c120 / a120 : 0f):0.00})");
                }
                {   // Lead 12-30: at the wake the nearest rock no farther than the nearest stick; at a spot a rock no more than about twice a stick's way; a far spot named by its kind
                    float rw = Nth(cob, me, 1), sw = Nth(sticks, me, 1); int twice = 0; var far = new List<string>(); var tk = new List<ForestTree>();
                    foreach (var c in spots)
                    {
                        float r1 = Nth(cob, c, 1), s1 = Nth(sticks, c, 1); if (r1 <= 2f * Mathf.Max(s1, 2f)) { twice++; continue; }
                        tk.Clear(); int tr10 = df != null ? df.Near(c.x, c.y, 10f, tk).Count : 0; float steep = 0f; for (int i = 0; i < 16; i++) { float an = i * Mathf.PI / 8f; for (float rr = 2f; rr <= 10f; rr += 2f) steep = Mathf.Max(steep, land.SlopeDeg(c.x + Mathf.Cos(an) * rr, c.y + Mathf.Sin(an) * rr)); }
                        far.Add($"rock {M(r1)} m, stick {M(s1)} m; dead trees within 10 m {tr10}, steepest within 10 m {steep:0} deg{(land.WaterWithin(c.x, c.y, 10f) ? ", water within 10 m" : "")}");
                    }
                    Say($"ROCKS {tag}: FIND at the wake place the nearest rock {M(rw)} m against the nearest stick {M(sw)} m: {(rw <= sw ? "no farther" : "farther")}; at {spots.Count} spots a rock within twice a stick's way (at least 4 m): {twice}");
                    foreach (var f in far) Say($"ROCKS {tag}:   a far spot: {f}");
                }
                if (df != null && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kSweep") >= 0)
                {   // Lead 12-30, close the gaps: the same placer with other values of the cobble row, on this seed's own trees; the time each takes
                    var combos = new (float s, float g)[] { (row.footShare12k, row.gap12kM), (0.25f, 0f), (0.10f, 5f), (0.10f, 6f), (0.10f, 8f), (0.15f, 5f), (0.15f, 8f), (0.20f, 5f), (0.20f, 6f), (0.20f, 8f) };
                    foreach (var cb in combos)
                    {
                        var tb = Object.Instantiate(table); tb.rows[rc].footShare12k = cb.s; tb.rows[rc].gap12kM = cb.g; var pz = new ItemPlacer(tb, land, t.Seed) { Hidden = new HashSet<string>(rig.Hidden) };
                        var sw = System.Diagnostics.Stopwatch.StartNew(); var pl = pz.Area(new Rect(me.x - 125f, me.y - 125f, 250f, 250f)); sw.Stop(); Object.DestroyImmediate(tb);
                        var cl = new List<Vector2>(); foreach (var it in pl) if (it.Id == "cobble") cl.Add(new Vector2(it.At.x, it.At.z));
                        int twice = 0, over = 0; float worst = 0f; foreach (var c in spots) { float r1 = Nth(cl, c, 1), s1 = Nth(sticks, c, 1); if (r1 <= 2f * Mathf.Max(s1, 2f)) twice++; if (r1 > 25f) over++; worst = Mathf.Max(worst, r1); }
                        Say($"ROCKS {tag}: SWEEP foot {cb.s:0.00} gap {cb.g:0} m: rocks within 30 / 60 / 120 m {Three(me, cl)}; wake rock {M(Nth(cl, me, 1))} m (stick {M(Nth(sticks, me, 1))} m); spots with a rock within twice a stick's way {twice} of {spots.Count}; past 25 m {over}; worst {M(worst)} m; {sw.Elapsed.TotalMilliseconds:0} ms");
                    }
                }
                Say($"ROCKS {tag}: EASY sticks ({(df != null ? "the forest's ground rule" : "loose pieces")}) {Row(sticks, "stick")}");
                if (df != null)
                {   // FOREST-ROCKS-1 (director 12-30, "someplace have like 20 sticks under 1 tree"): heaps before and after, sticks, twigs and rocks; where the biggest comes from
                    var K = df.K; var trk = new List<int>(); for (int k = 0; k < trees.Count; k++) if ((trees[k].Pos - me).magnitude <= 120f) trk.Add(k);
                    List<(Vector2 at, int tree)> Lay(GE.Survival.Camp.LitterField f, string kind)
                    {
                        var l = new List<(Vector2, int)>(); for (int k = 0; k < trees.Count; k++) { var tr = trees[k]; if (f != null) f.Final(tr, lit); else GE.Survival.Camp.ForestLitter.Under(K, tr, t.Gen.Valley.Wind(tr.Pos.x, tr.Pos.y, out _), lit); foreach (var b in lit) if (b.Kind == kind && (b.At - me).magnitude <= 120f) l.Add((b.At, k)); }
                        return l;
                    }
                    string Heaps(List<(Vector2 at, int tree)> pts, bool who)
                    {
                        const float A = 1.5f; var grid = new Dictionary<Vector2Int, List<int>>(); Vector2Int Key(Vector2 p) => new Vector2Int(Mathf.FloorToInt(p.x / A), Mathf.FloorToInt(p.y / A));
                        for (int i = 0; i < pts.Count; i++) { var k = Key(pts[i].at); if (!grid.TryGetValue(k, out var l)) grid[k] = l = new List<int>(); l.Add(i); }
                        List<int> In(Vector2 c, float r) { var o = new List<int>(); var k = Key(c); for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) if (grid.TryGetValue(new Vector2Int(k.x + i, k.y + j), out var l)) foreach (var x in l) if ((pts[x].at - c).sqrMagnitude <= r * r) o.Add(x); return o; }
                        // under one tree: within 1.5 m of a standing trunk's bark (a fallen one: of its whole length)
                        int tMax = 0, tOwn = 0; foreach (var ti in trk)
                        {
                            var tr = trees[ti]; float r0 = tr.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood; int n = 0, own = 0;
                            if (tr.Kind == ForestTreeKind.Fallen) { foreach (var x in pts) if (ItemPlacer.OutsideTrunkM(K, tr, x.at) + ItemPlacer.TrunkReachM(K, tr) - r0 <= A) { n++; if (x.tree == ti) own++; } }
                            else foreach (var x in In(tr.Pos, A + r0)) if ((pts[x].at - tr.Pos).magnitude - r0 <= A) { n++; if (pts[x].tree == ti) own++; }
                            if (n > tMax) { tMax = n; tOwn = own; }
                        }
                        // in any 1.5 m circle: centres on a 0.5 m grid near every piece; then places by the biggest first, each piece in one place only
                        var cs = new HashSet<Vector2Int>(); foreach (var x in pts) { var g = new Vector2Int(Mathf.RoundToInt(x.at.x * 2f), Mathf.RoundToInt(x.at.y * 2f)); for (int j = -3; j <= 3; j++) for (int i = -3; i <= 3; i++) cs.Add(new Vector2Int(g.x + i, g.y + j)); }
                        var cl = new List<(int n, Vector2 c)>(); foreach (var g in cs) { var c = new Vector2(g.x * 0.5f, g.y * 0.5f); int n = In(c, A).Count; if (n > 1) cl.Add((n, c)); }
                        cl.Sort((a, b) => b.n.CompareTo(a.n)); int cMax = cl.Count > 0 ? cl[0].n : (pts.Count > 0 ? 1 : 0); var used = new bool[pts.Count]; int o3 = 0, o5 = 0, o10 = 0; string from = "";
                        foreach (var e in cl)
                        {
                            var l = In(e.c, A); int n = 0; foreach (var x in l) if (!used[x]) n++; if (n <= 3) continue; foreach (var x in l) used[x] = true; o3++; if (n > 5) o5++; if (n > 10) o10++;
                            if (who && from == "") { var by = new Dictionary<int, int>(); bool fall = false; foreach (var x in l) { by.TryGetValue(pts[x].tree, out int v); by[pts[x].tree] = v + 1; if (trees[pts[x].tree].Kind == ForestTreeKind.Fallen) fall = true; } int big = 0; foreach (var v in by.Values) big = Mathf.Max(big, v); from = $"; the biggest place ({n}): from {by.Count} trees, the most from one {big}{(fall ? ", a fallen tree's among them" : "")}"; }
                        }
                        return $"{pts.Count} within 120 m; most under one tree {tMax} (its own litter {tOwn}); most in a 1.5 m circle {cMax}; places with more than 3 / 5 / 10: {o3} / {o5} / {o10}{from}";
                    }
                    float rate = K.LitterCapArea, rtree = K.LitterCapTree, rtwig = K.LitterTwigCap;
                    K.LitterCapArea = 0f; K.LitterTwigCap = 0f; var s0 = Lay(null, "stick"); var w0 = Lay(null, "twig"); K.LitterCapArea = rate; K.LitterTwigCap = rtwig;
                    Say($"ROCKS {tag}: HEAPS sticks before (no cap): {Heaps(s0, true)}");
                    Say($"ROCKS {tag}: HEAPS twigs before (no cap): {Heaps(w0, true)}");
                    if (fld != null) { var s1 = Lay(fld, "stick"); Say($"ROCKS {tag}: HEAPS sticks after (cap {rate:0} a 1.5 m circle, {rtree:0} a tree, the game's own): {Heaps(s1, true)}; moved {fld.Moved} of {fld.Pieces} pieces, forced {fld.Forced}; laying {trees.Count} trees took {swF.Elapsed.TotalMilliseconds:0} ms ({swF.Elapsed.TotalMilliseconds / Mathf.Max(1, trees.Count):0.00} ms a tree)"); }
                    var w1 = rtwig > 0f && fld != null ? Lay(fld, "twig") : null; if (w1 != null) Say($"ROCKS {tag}: HEAPS twigs after (cap {rtwig:0}): {Heaps(w1, false)}");
                    // other caps, the same trees (to pick from)
                    var before = new List<Vector2>(); foreach (var x in s0) before.Add(x.at);
                    foreach (var cap in new[] { 2f, 3f, 4f, 5f })
                    {
                        K.LitterCapArea = cap; K.LitterCapTree = cap; K.LitterTwigCap = cap; var f = ToolField(df, t); var sw = System.Diagnostics.Stopwatch.StartNew(); var sc = Lay(f, "stick"); sw.Stop(); var wc = Lay(f, "twig");
                        var sl = new List<Vector2>(); foreach (var x in sc) sl.Add(x.at);
                        Say($"ROCKS {tag}: HEAPS cap {cap:0}: sticks {Heaps(sc, false)}; moved {f.Moved}, forced {f.Forced}, {sw.Elapsed.TotalMilliseconds:0} ms | twigs {Heaps(wc, false)} | {Row(sl, "stick")}");
                    }
                    K.LitterCapArea = rate; K.LitterCapTree = rtree; K.LitterTwigCap = rtwig;
                    Say($"ROCKS {tag}: WAY to a stick before the cap: {Row(before, "stick")}");
                    // rocks: the groups before (0.6 m, patchR) and as now
                    var tb = Object.Instantiate(table); tb.rows[rc].member12kR = 0.6f; tb.rows[rc].bank12kR = 0f; var pz = new ItemPlacer(tb, land, t.Seed) { Hidden = new HashSet<string>(rig.Hidden) };
                    var pl = pz.Area(new Rect(me.x - 125f, me.y - 125f, 250f, 250f)); Object.DestroyImmediate(tb);
                    var r0l = new List<(Vector2, int)>(); var rb = new List<Vector2>(); foreach (var it in pl) if (it.Id == "cobble") { var p2 = new Vector2(it.At.x, it.At.z); rb.Add(p2); if ((p2 - me).magnitude <= 120f) r0l.Add((p2, -1)); }
                    var r1l = new List<(Vector2, int)>(); foreach (var p2 in cob) if ((p2 - me).magnitude <= 120f) r1l.Add((p2, -1));
                    Say($"ROCKS {tag}: HEAPS rocks before (groups 0.6 m, banks {row.patchR} m): {Heaps(r0l, false)}");
                    Say($"ROCKS {tag}: HEAPS rocks after (groups {row.member12kR} m, banks {(row.bank12kR > 0f ? row.bank12kR : row.patchR)} m): {Heaps(r1l, false)}");
                    Say($"ROCKS {tag}: WAY to a rock before the wider groups: {Row(rb, "rock")}");
                    float worst = 0f; foreach (var c in spots) worst = Mathf.Max(worst, Nth(cob, c, 1)); var was = new Dictionary<string, float> { { "12km_forest_seed1", 5.5f }, { "12km_forest_seed2", 7.5f }, { "12km_forest_seed4", 5.6f }, { "12km_forest_seed19", 5.7f } };
                    Say($"ROCKS {tag}: BAR by metres: the worst spot's nearest rock {M(worst)} m{(was.TryGetValue(tag, out var w) ? $" (afc983793: {w:0.0} m): {(worst <= w + 0.05f ? "no worse" : "WORSE")}" : "")}");
                }
            }
            step = 5; liftAt -= 100f;
        }
    }
}
