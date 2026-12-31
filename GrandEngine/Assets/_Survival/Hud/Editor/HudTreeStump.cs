using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.Terrain;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>The stump in the game (tree.stump). my-switches.csv must hold tree.harm,1 tree.stump,1 look.health_bar,1, as he would set them. Run 1 (TreeStumpWrite)
    /// fells, chops, digs and saves; run 2 (TreeStumpRead), a new start, reads the save.</summary>
    public static partial class HudGate
    {
        public static void TreeStumpWrite() { TreeSaveBegin("tree_stump_write.txt", TuRun(true)); }
        public static void TreeStumpRead() { TreeSaveBegin("tree_stump_read.txt", TuRun(false)); }
        static List<WoodAxe.Standing> TuBurnt() => thAxe.Trees.FindAll(t => t.Stump && t.Burnt && t.Go);
        static float TuKg() { float kg = 0f; foreach (var p in Object.FindAnyObjectByType<WoodFireRig>().W.Pieces) kg += WoodCut.FrustumKg(thAxe.Cut, p.Cm, p.Cm, (p.B - p.A).magnitude); return kg; }
        static IEnumerator TuFell(float a, float b) { yield return ThHand("axe"); yield return ThTree(a, b); if (thS == null) yield break; yield return ThAxe(thS, 200); double t = NowS; while (thAxe.Trees.Contains(thS) && NowS - t < 20) yield return null; yield return Kept(1); }

        static IEnumerator TuRun(bool write)
        {
            yield return Play(true); yield return ForestBegin(); int err0 = errors.Count; yield return ForestCalm();
            thAxe = Object.FindAnyObjectByType<WoodAxe>(); thLoop = Object.FindAnyObjectByType<LoopRig>(); thBag = Object.FindAnyObjectByType<LoopInventory>(); thBody = Object.FindAnyObjectByType<MoveBody>(); thUsed.Clear();
            ThSheet(); Say(TreeHarm.On && TreeHarm.StumpOn && LookHealth.On, $"his switches are read: tree.harm {TreeHarm.On}, tree.stump {TreeHarm.StumpOn}, look.health_bar {LookHealth.On}"); if (!TreeHarm.On || !TreeHarm.StumpOn) yield break;
            string dir = Path.Combine(Application.temporaryCachePath, "tree_stump_gate"), sav = Path.Combine(dir, "stump.sav"), facts = Path.Combine(dir, "facts.txt"); Directory.CreateDirectory(dir); var ic = System.Globalization.CultureInfo.InvariantCulture;
            int burnt0 = TuBurnt().Count; Say(burnt0 > 0 && TuBurnt().All(s => s.Full > 0), $"the wreck's burnt stumps are real: {burnt0} stand in the axe's list");
            if (!write)
            {
                if (!File.Exists(sav)) { Say(false, "run 1's save is not there"); yield break; }
                var w = File.ReadAllText(facts).Split(' '); Vector2Int C(int i) => new Vector2Int(int.Parse(w[i]), int.Parse(w[i + 1])); Vector2 Q2(int i) => new Vector2(float.Parse(w[i], ic), float.Parse(w[i + 1], ic));
                string l = O.LoadDebug(sav); yield return Kept(4); Say(l.StartsWith("loaded") && SaveParts.Failed == 0, $"the save loads ('{l}')");
                yield return ThBeside(Q2(2)); var s = ForestWood.I.StumpAt(C(0)); float g = float.Parse(w[4], ic); Say(s != null && s.Go && Mathf.Abs(s.Gone - g) < 1e-4f, $"the harmed stump stands with its harm: {(s == null ? "none" : s.Gone.ToString("0.000"))} (saved {g:0.000})"); Say(TsStanding(Q2(2)) == null, "no tree grew back on it");
                yield return ThBeside(Q2(7)); Say(ForestWood.I.StumpAt(C(5)) == null && TsStanding(Q2(7)) == null, "the stump he took out stays out, and no tree is back");
                yield return Kept(10); int b = TuBurnt().Count; Say(b == int.Parse(w[9]), $"the wreck's burnt stumps after the load: {b} (saved {w[9]}, a new game has {burnt0})");
                Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}"); yield break;
            }
            if (thBag.Inv.CountOf("axe") == 0) thBag.Inv.AddToBar("axe", new Worn("axe", 999));

            // 1. fell, look at it, chop it out
            yield return TuFell(16f, 40f); if (thS == null) yield break; int treeN = thS.Full > 0 ? thS.Full : thS.Need; var cell1 = thT.Cell; var pos1 = thT.Pos; yield return ThBeside(pos1); var st = ForestWood.I.StumpAt(cell1);
            Say(st != null && st.Go && st.Stump, $"the felled tree of {thT.ButtCm:0} cm left a stump"); if (st == null) yield break;
            var bd = new Bounds(st.At, Vector3.zero); foreach (var r in st.Go.GetComponentsInChildren<MeshRenderer>()) if (r.name == "stem") bd.Encapsulate(r.bounds); float up = bd.max.y - DeadForestView.I.GroundY(pos1.x, pos1.y); Say(up > 0.15f && up < 0.4f, $"it stands {up:0.00} m out of the snow (the row says {TreeHarm.S.stumpHighM:0.00})");
            var cam = O.Valley.Camera; IEnumerator Look() { var to = st.At - O.Valley.Player.transform.position; cam.Yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; cam.Pitch = 30f; yield return Frames(20); }
            yield return Look(); yield return Shot(); Save(shot, "tree_stump_whole"); thLoop.GateTree = null;
            int want = TreeHarm.StumpStrokes(treeN); if (want > 1) { yield return ThAxe(st, 1); thAxe.GateTree = st; bool bar = false; for (int i = 0; i < 6; i++) { yield return null; bar |= LookHealth.Now(out _, out _); } Say(bar, "struck once, it shows the bar"); yield return Shot(); Save(shot, "tree_stump_bar"); }
            float kg0 = TuKg(); int pc0 = Object.FindAnyObjectByType<WoodFireRig>().W.Pieces.Count; yield return ThAxe(st, 200); int n = thN + (want > 1 ? 1 : 0); float own = WoodCut.FrustumKg(thAxe.Cut, st.ButtCm, st.TopCm, st.H * SizeLook.Tall), got = TuKg() - kg0;
            Say(!st.Go && n == want, $"the axe takes it out in {n} strokes (half of the tree's {treeN} is {want})"); Say(Mathf.Abs(got - own) < 0.15f * own, $"it gives {Object.FindAnyObjectByType<WoodFireRig>().W.Pieces.Count - pc0} pieces, {got:0.0} kg; the stump weighed {own:0.0} kg"); yield return Kept(2); yield return Shot(); Save(shot, "tree_stump_out");
            O.Move.Place(Ground(new Vector3(pos1.x + 140f, 0f, pos1.y)), 90f); yield return Kept(4); yield return ThBeside(pos1); yield return Kept(1); Say(ForestWood.I.StumpAt(cell1) == null && TsStanding(pos1) == null, "140 m away and back: it stays out, and no tree is back");

            // 2. bare fists do nothing to one; the shovel digs one out
            yield return TuFell(12f, 40f); if (thS == null) yield break; yield return ThBeside(thT.Pos); st = ForestWood.I.StumpAt(thT.Cell); if (st == null) { Say(false, "the second tree left no stump"); yield break; }
            yield return ThHand(null); yield return Look(); thLoop.GateHold = true; yield return Seconds(4f); thLoop.GateHold = false; Say(st.Go && st.Gone == 0f, $"4 s of bare fists at it: {st.Gone:0.00} of it gone");
            var dig = O.Dig; var craft = Object.FindAnyObjectByType<LoopCraft>(); craft.enabled = false; bool ui = dig.UseInput, sw = dig.Stowed; dig.UseInput = false; dig.Stowed = false; dig.SelectTool(Dig2Tool.Shovel); int digs = 0; double t0 = NowS;
            while (st.Go && digs < 30 && NowS - t0 < 120) { yield return GateInput.LookAt(cam, st.At + (O.Valley.Player.transform.position - st.At).normalized * (WoodAxe.TrunkR(st) + 0.15f)); int d0 = dig.Swings; dig.Hold = true; double t1 = NowS; while (dig.Swings == d0 && NowS - t1 < 3) yield return null; dig.Hold = false; if (dig.Swings > d0) digs++; yield return Seconds(1.6f); thBody.Stamina = 100f; thBody.Exhausted = false; }
            Say(!st.Go && digs == Mathf.RoundToInt(TreeHarm.S.stumpDigs), $"the shovel takes one out in {digs} digs (the row says {TreeHarm.S.stumpDigs})"); dig.SelectTool(Dig2Tool.Axe); dig.UseInput = ui; dig.Stowed = sw; craft.enabled = true;

            // 3. a burnt stump at the wreck
            var bs = TuBurnt(); if (bs.Count > 0) { yield return ThHand("axe"); var b = bs[0]; O.Move.Place(Ground(b.At + new Vector3(-1.2f, 0f, 0f)), 90f); yield return Kept(2); int full = b.Full; st = b; yield return Look(); yield return Shot(); Save(shot, "tree_stump_burnt"); yield return ThAxe(b, 100); Say(!b.Go && thN == full, $"a burnt stump of the wreck is out in {thN} strokes (it has {full})"); }

            // a shell's blast takes one out
            yield return TuFell(12f, 60f); if (thS == null) yield break; st = ForestWood.I.StumpAt(thT.Cell); var gun = Object.FindAnyObjectByType<LoopGun>(); if (st == null || !gun) { Say(false, "no stump or no gun for the blast"); yield break; }
            int full5 = st.Full, bl = 0; while (st.Go && bl < 50) { ThBlast(gun, st.At + new Vector3(0.6f, 0.3f, 0f)); bl++; } Say(!st.Go, $"{bl} shell blasts take out a stump of {full5} strokes"); yield return Kept(2);

            // 4. one harmed, then the save
            yield return TuFell(20f, 60f); if (thS == null) yield break; var c4 = thT.Cell; var p4 = thT.Pos; yield return ThBeside(p4); st = ForestWood.I.StumpAt(c4); if (st == null) { Say(false, "the third tree left no stump"); yield break; } yield return ThAxe(st, 1); float g4 = st.Gone; yield return Kept(1);
            string a = O.SaveDebug(sav); int left = TuBurnt().Count; File.WriteAllText(facts, string.Format(ic, "{0} {1} {2} {3} {4} {5} {6} {7} {8} {9}", c4.x, c4.y, p4.x, p4.y, g4, cell1.x, cell1.y, pos1.x, pos1.y, left)); Say(g4 > 0f && g4 < 1f && File.Exists(sav), $"saved with a stump {g4:0.00} gone ('{a}')");
            Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
        }
    }
}
