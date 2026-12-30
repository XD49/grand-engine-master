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
            var placed = placer.Area(new Rect(me.x - 125f, me.y - 125f, 250f, 250f)); var cob = new List<Vector2>(); var other = new Dictionary<string, List<Vector2>>();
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
                if (df != null && df.Near(tp.x, tp.z, 0.4f, near).Count > 0) inTree++; near.Clear();
                float d = (p - me).magnitude; if (th.gameObject.activeInHierarchy && d < best) { best = d; nearest = th; }
            }
            Say($"ROCKS {tag}: of those within 120 m the rig made {made}, not made {missing} (pages further than {rig.radiusM} m are not made), active {live}, on the ground (0.1 m under to 0.5 m over) {onGround}, inside a dead tree's trunk {inTree}; hidden in rock {rig.HiddenInRock}");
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
            step = 5; liftAt -= 100f;
        }
    }
}
