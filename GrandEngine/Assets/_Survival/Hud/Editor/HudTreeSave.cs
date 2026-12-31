using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>JOINT-16 (the Lead 1 Jan): a forest tree he felled stays felled after a load in a new start.
    /// Run 1 (TreeSaveWrite): he fells the nearest dead forest tree with the axe, sets a stone block on its square, and saves twice: today's
    /// file (save.carried off for that one save: the felled list is not in it) and the file with the felled list.
    /// Run 2 (TreeSaveRead), a new start of the editor, so nothing of run 1 is in memory: today's file first (does the tree stand again?
    /// the proof of the fault, and an old save loads as today), then the file with the list (the tree must not stand, the block does).</summary>
    public static partial class HudGate
    {
        public static void TreeSaveWrite() => TreeSaveBegin("tree_save_write.txt", TsRun(true));
        public static void TreeSaveRead() => TreeSaveBegin("tree_save_read.txt", TsRun(false));
        static void TreeSaveBegin(string file, IEnumerator run)
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin(file, run);
        }
        static string TsDir => Path.Combine(Application.temporaryCachePath, "tree_save_gate");

        // what stands on the cell: the axe's own tree planted there (within 0.4 m of the drawn tree's foot)
        static WoodAxe.Standing TsStanding(Vector2 pos)
        {
            if (!ForestWood.I) return null;
            foreach (var s in ForestWood.I.Standing) if (s != null && s.Go && !s.Falling && new Vector2(s.At.x - pos.x, s.At.z - pos.y).magnitude < 0.4f) return s;
            return null;
        }
        static bool TsBlockAt(Vector2 pos)
        {
            var g = GridBuild.Live; if (!g) return false;
            foreach (var s in g.Slabs) if (s != null && s.Found) foreach (var kv in s.Cells) if (kv.Value.Block && new Vector2(kv.Value.Block.position.x - pos.x, kv.Value.Block.position.z - pos.y).magnitude < 1.6f) return true;
            return false;
        }

        static IEnumerator TsRun(bool write)
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            Say(SaveParts.On && GridBuild.FoundOn, $"the rows are read: save.carried {SaveParts.On}, grid.foundation {GridBuild.FoundOn}");
            bool win = O.Valley is GE.Survival.Core.IWindowSave ws && ws.Windowed; Say(win, "the ground is the seeded world: the save is the game's own (ALT+F5 and ALT+F9)");
            if (!SaveParts.On || !win) yield break;
            yield return ForestCalm();
            var view = DeadForestView.I; var axe = Object.FindAnyObjectByType<WoodAxe>(); var bag = Object.FindAnyObjectByType<LoopInventory>();
            Say(view && axe && bag && ForestWood.I, "the forest, the axe and his pack are in the world");
            if (!view || !axe || !bag || !ForestWood.I) yield break;
            Directory.CreateDirectory(TsDir);
            string treeSav = Path.Combine(TsDir, "tree.sav"), offSav = Path.Combine(TsDir, "today.sav"), cellF = Path.Combine(TsDir, "tree.txt");

            if (write)
            {
                // the nearest standing dead tree (no stump, no lying trunk, no burnt one) on loaded ground
                var he = O.Valley.Player.transform.position; var near = new List<ForestTree>(); view.Near(he.x, he.z, 150f, near);
                ForestTree t = default; bool found = false; float best = 1e9f;
                foreach (var x in near) { if (x.Kind == ForestTreeKind.Stump || x.Kind == ForestTreeKind.Fallen || x.Burnt || x.Broken || x.ButtCm < 8f) continue; float d = (x.Pos - new Vector2(he.x, he.z)).sqrMagnitude; if (d < best) { best = d; t = x; found = true; } }
                Say(found, found ? $"a dead tree {Mathf.Sqrt(best):0} m from him: cell {t.Cell}, {t.ButtCm:0} cm, {t.HeightM:0.0} m" : "no standing dead tree within 150 m");
                if (!found) yield break;
                var foot = new Vector3(t.Pos.x, view.GroundY(t.Pos.x, t.Pos.y), t.Pos.y);
                O.Move.Place(Ground(foot + new Vector3(-1.4f, 0f, 0f)), 90f); yield return Kept(2);
                var s = TsStanding(t.Pos);
                Say(s != null, "it stands as the axe's own tree near him");
                if (s == null) yield break;
                var inv = bag.Inv; if (inv.CountOf("axe") == 0) inv.AddToBar("axe", new Worn("axe", 999));
                int ax = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == "axe");
                if (ax >= inv.BarSlots) { inv.Swap(ax, inv.BarSlots - 1); ax = inv.BarSlots - 1; Log("   FORCED: the axe moved to the bar"); }
                yield return GateInput.Tap(GateInput.Digit(ax)); yield return Kept(1);
                int felled0 = ForestWood.I.Felled, hits = 0; axe.GateTree = s;
                while (s.Go && !s.Falling && hits < 80) { axe.Hit(s.At + Vector3.up); hits++; yield return Wait(0.2f); }
                axe.GateTree = null; yield return Kept(6);
                Say(TsStanding(t.Pos) == null && ForestWood.I.Felled > felled0, $"he felled it with the axe ({hits} strikes): the forest counts {ForestWood.I.Felled} felled (was {felled0})");

                // a stone block on its square
                var g = fdG = GridBuild.Live; fdBag = bag; fdForced = fdReal = fdMoved = 0; fdWords.Clear();
                if (inv.CountOf(GridBuild.HammerId) == 0) inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
                int hs = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
                if (hs >= inv.BarSlots) { inv.Swap(hs, inv.BarSlots - 2); hs = inv.BarSlots - 2; Log("   FORCED: the hammer moved to the bar"); }
                yield return GateInput.Tap(GateInput.Digit(hs)); yield return Frames(4);
                for (int i = 0; i < 4; i++) inv.Add("cobble", "cobble");
                var top = new Vector3(foot.x, 0f, foot.z); top = Ground(top);
                O.Move.Place(Ground(top - new Vector3(2.6f, 0f, 0f)), 90f); yield return Kept(1);
                yield return FdHold(GridBuild.Piece.Slab);
                int n0 = g.Slabs.Count; yield return FdClick(null, default, top);
                Say(g.Slabs.Count > n0 && TsBlockAt(t.Pos), $"a stone block set on the tree's square; he read '{g.LastLine}'");
                yield return Kept(1);
                SaveParts.On = false; string saidOff = O.SaveDebug(offSav); SaveParts.On = true;
                string said = O.SaveDebug(treeSav);
                File.WriteAllText(cellF, $"{t.Cell.x} {t.Cell.y} {t.Pos.x.ToString(System.Globalization.CultureInfo.InvariantCulture)} {t.Pos.y.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                Say(File.Exists(offSav) && File.Exists(treeSav) && SaveParts.Failed == 0, $"saved: today's file \"{saidOff}\", with the felled list \"{said}\"");
            }
            else
            {
                Say(File.Exists(treeSav) && File.Exists(offSav) && File.Exists(cellF), "run 1's two saves are there");
                if (!File.Exists(cellF)) yield break;
                var w = File.ReadAllText(cellF).Split(' '); var ic = System.Globalization.CultureInfo.InvariantCulture;
                var cell = new Vector2Int(int.Parse(w[0]), int.Parse(w[1])); var pos = new Vector2(float.Parse(w[2], ic), float.Parse(w[3], ic));
                Say(ForestWood.I.Felled == 0, $"a new start: the forest knows no felled tree ({ForestWood.I.Felled})");

                // today's file: no felled list in it
                int f0 = SaveParts.Failed; string l1 = O.LoadDebug(offSav); yield return Kept(4);
                var s1 = TsStanding(pos); bool block1 = TsBlockAt(pos);
                Log($"   == THE PROOF (today's save, no felled list): the felled tree at cell {cell} {(s1 != null ? "STANDS AGAIN" : "does not stand")}; the stone block {(block1 ? "is on its square" : "is not there")} ('{l1}')");
                Say(l1.StartsWith("loaded") && SaveParts.Failed == f0, $"an old save without the list loads as today ('{l1}')");

                // the file with the list
                string l2 = O.LoadDebug(treeSav); yield return Kept(4);
                var s2 = TsStanding(pos); bool block2 = TsBlockAt(pos);
                Say(l2.StartsWith("loaded") && s2 == null && ForestWood.I.Felled > 0, $"the save with the felled list: the tree at cell {cell} {(s2 != null ? "STANDS AGAIN" : "stays felled")}; the forest counts {ForestWood.I.Felled} felled ('{l2}')");
                Say(block2, $"the stone block is on its square after the load ({block2})");
                O.Move.Place(Ground(new Vector3(pos.x - 1.4f, 0f, pos.y)), 90f); yield return Kept(3);
                Say(TsStanding(pos) == null, "standing at the square 3 s later: still no tree on it");
            }
            Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
        }
    }
}
