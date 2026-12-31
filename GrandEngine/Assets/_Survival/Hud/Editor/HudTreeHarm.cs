using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.Terrain;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>TREE-HARM in the game. Run 1 (TreeHarmWrite): with tree.harm OFF the axe, the fists and the big tree take the strokes of today;
    /// with it ON the same trees take the same; axe and fists count on one health; a harmed tree keeps it when he walks away and in a save; the bar.
    /// Run 2 (TreeHarmRead), a new start: the save gives the harmed tree its health back; a file saved with the switch off loads as today.</summary>
    public static partial class HudGate
    {
        public static void TreeHarmWrite() { TreeSaveBegin("tree_harm_write.txt", ThRun(true)); }
        public static void TreeHarmRead() { TreeSaveBegin("tree_harm_read.txt", ThRun(false)); }
        static string ThDir => Path.Combine(Application.temporaryCachePath, "tree_harm_gate");
        static readonly HashSet<Vector2Int> thUsed = new HashSet<Vector2Int>();
        static WoodAxe thAxe; static LoopRig thLoop; static LoopInventory thBag; static MoveBody thBody;
        static WoodAxe.Standing thS; static ForestTree thT; static int thN;

        // the nearest dead tree nobody used, of this thickness; he stands beside it and it is the axe's own tree
        static IEnumerator ThTree(float fromCm, float toCm)
        {
            thS = null; var he = O.Valley.Player.transform.position; var near = new List<ForestTree>(); DeadForestView.I.Near(he.x, he.z, 200f, near); float best = 1e9f; bool found = false;
            foreach (var x in near)
            {
                if (x.Kind == ForestTreeKind.Stump || x.Kind == ForestTreeKind.Fallen || x.Burnt || x.Broken || x.ButtCm < fromCm || x.ButtCm > toCm || thUsed.Contains(x.Cell)) continue;
                float d = (x.Pos - new Vector2(he.x, he.z)).sqrMagnitude; if (d < best) { best = d; thT = x; found = true; }
            }
            if (!found) { Say(false, $"no dead tree of {fromCm:0} to {toCm:0} cm within 200 m"); yield break; }
            thUsed.Add(thT.Cell); yield return ThBeside(thT.Pos); thS = TsStanding(thT.Pos);
            Say(thS != null, $"a dead tree of {thT.ButtCm:0.0} cm, cell {thT.Cell}, stands beside him as the axe's own");
        }
        static IEnumerator ThBeside(Vector2 pos) { O.Move.Place(Ground(new Vector3(pos.x - 1.2f, 0f, pos.y)), 90f); yield return Kept(2); }
        static IEnumerator ThHand(string id)
        {
            var inv = thBag.Inv; int i = id == null ? System.Array.FindIndex(inv.Slots, x => x.Empty) : System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == id);
            if (i < 0 || i >= inv.BarSlots) { Say(false, $"no {id ?? "empty"} slot on the bar"); yield break; }
            yield return GateInput.Tap(GateInput.Digit(i)); yield return Kept(1);
        }
        // the axe's strokes, one each few frames, until it falls or `most` are done; thN = how many
        static IEnumerator ThAxe(WoodAxe.Standing s, int most)
        {
            thN = 0; thAxe.GateTree = s; while (s.Go && !s.Falling && thN < most) { thAxe.Hit(s.At + Vector3.up); thN++; yield return Frames(3); }
            thAxe.GateTree = null;
        }
        // real fists: the hold goes on until it falls or `most` blows are done
        static IEnumerator ThFists(WoodAxe.Standing s, int most)
        {
            int n0 = thLoop.StrikesAll; double t = NowS; thLoop.GateTree = s; thLoop.GateHold = true;
            while (s.Go && !s.Falling && thLoop.StrikesAll - n0 < most && NowS - t < 180) { thBody.Stamina = 100f; thBody.Exhausted = false; yield return null; }
            thLoop.GateHold = false; thLoop.GateTree = null; thN = thLoop.StrikesAll - n0; yield return Frames(3);
        }
        static IEnumerator ThCounts(string w, float fistCm, bool on)
        {
            yield return ThHand("axe"); yield return ThTree(fistCm + 3f, 60f); if (thS == null) yield break;
            int need = thS.Need; yield return ThAxe(thS, 200); Say(thS.Falling && thN == need, $"{w}: the axe fells it in {thN} strokes; today's count is {need}"); yield return Kept(3);
            Say(!thAxe.Trees.Contains(thS) && ForestWood.I.Harm.Gone(thT.Cell) == 0f, $"{w}: it is down and off the list");
            yield return ThHand(null); yield return ThTree(5f, fistCm); if (thS == null) yield break;
            int blows = thLoop.FistStrikes(thS); yield return ThFists(thS, 500); Say(thS.Falling && thN == blows, $"{w}: the fists fell it in {thN} blows; today's count is {blows}"); yield return Kept(3);
            var haul = Object.FindAnyObjectByType<LoopHaul>(); if (!haul || !haul.settings) { Log("   (no hauling rig in this scene: no big tree to count)"); yield break; }
            yield return ThHand("axe"); var p = O.Valley.Player.transform.position; var far = p; // away from the wreck: its own ground takes a planted tree out
            var cw = GE.Survival.CrashWatch.CrashWatchRig.I; for (int i = 1; i < 12 && cw && cw.ZoneDist(far) < 120f; i++) far = p + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * (60f * i);
            O.Move.Place(Ground(far), 90f); yield return Kept(2); var big = thAxe.PlantAt(Ground(new Vector3(far.x + 1.2f, 0f, far.z)), 40f, 20f, 9f, "big tree"); if (!haul.Big.Contains(big)) haul.Big.Add(big); yield return Kept(1);
            int n = haul.settings.bigFellStrikes; yield return ThAxe(big, 300); yield return Kept(3);
            Say(thN == n && haul.StrikesOn(big) >= n, $"{w}: the big tree falls in {thN} strokes; the haul's count is {n}, it wrote {haul.StrikesOn(big)}"); O.Move.Place(Ground(p), 90f); yield return Kept(2);
        }

        // the gun's own code, called as the shot calls it: n rifle rounds into the trunk, or one shell's blast at its foot
        static readonly System.Reflection.BindingFlags thF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        static void ThRound(LoopGun g, WoodAxe.Standing s) { var to = s.At + Vector3.up * 1f; var o = to + (O.Valley.Player.transform.position - s.At).normalized * 0.9f; typeof(LoopGun).GetMethod("Pellet", thF).Invoke(g, new object[] { o, (to - o).normalized, g.rifleDamage }); }
        static void ThBlast(LoopGun g, Vector3 p) => typeof(LoopGun).GetMethod("Blow", thF).Invoke(g, new object[] { p, g.blastR, g.blastDmg, false, 1f, null, -1 });
        static IEnumerator ThShots()
        {
            var g = Object.FindAnyObjectByType<LoopGun>(); if (!g) { Say(false, "no gun in the scene"); yield break; }
            yield return ThTree(18f, 30f); if (thS == null) yield break; var s = thS; int need = s.Need;
            TreeHarm.On = false; int w0 = g.MissWood, b0 = g.Blasts, n0 = thAxe.Trees.Count; for (int i = 0; i < 20; i++) ThRound(g, s); ThBlast(g, s.At + new Vector3(0.6f, 0.3f, 0f)); yield return Frames(3);
            Say(g.MissWood == w0 + 20 && g.Blasts == b0 + 1 && s.Gone == 0f && s.Swings == 0 && !s.Falling && thAxe.Trees.Count == n0, $"OFF: 20 rounds and a blast leave the tree as today ({g.MissWood - w0} hit wood, {s.Gone:0.000} gone)");
            TreeHarm.On = true; int m0 = g.MissWood; ThRound(g, s); float one = s.Gone; Say(one > 0f && g.MissWood == m0 + 1, $"ON: a round takes {one:0.0000} of a {s.ButtCm:0} cm tree and still sounds and chips as wood");
            int shots = 1; while (s.Go && !s.Falling && shots < 20000) { ThRound(g, s); shots++; } float want = need * TreeHarm.StrokeHarm / (g.rifleDamage * GE.Survival.Items.Harm.Share(TreeShot.Row, "bullet"));
            Say(s.Falling && Mathf.Abs(shots - want) <= 1.5f, $"ON: {shots} rounds fell it = {shots / (float)g.rifleMag:0.0} magazines (the axe: {need} strokes)"); yield return Kept(3); Say(!thAxe.Trees.Contains(s), "it is down");
            yield return ThTree(18f, 30f); if (thS == null) yield break; s = thS; need = s.Need; int bl = 0; while (s.Go && !s.Falling && bl < 200) { ThBlast(g, s.At + new Vector3(0.6f, 0.3f, 0f)); bl++; } Say(s.Falling, $"ON: {bl} shell blasts fell a {s.ButtCm:0} cm tree (the axe: {need} strokes)"); yield return Kept(3);
        }

        static void ThSheet() { var i = GE.Survival.CrashWatch.CrashWatchSheet.I; Say(i && i.Data != null && !i.Data.Refused, "the balance file is in use" + (i && i.Data != null && i.Data.Refused ? ": " + string.Join("; ", i.Data.Faults) : "")); }
        static IEnumerator ThRun(bool write)
        {
            yield return Play(true); yield return ForestBegin(); int err0 = errors.Count;
            Say(!TreeHarm.On && !LookHealth.On, $"both switches start off (tree.harm {TreeHarm.On}, look.health_bar {LookHealth.On})");
            ThSheet(); TreeHarm.On = LookHealth.On = false; yield return ForestCalm();
            thAxe = Object.FindAnyObjectByType<WoodAxe>(); thLoop = Object.FindAnyObjectByType<LoopRig>(); thBag = Object.FindAnyObjectByType<LoopInventory>(); thBody = O.Move ? Object.FindAnyObjectByType<MoveBody>() : null; thUsed.Clear();
            Say(DeadForestView.I && thAxe && thLoop && thBag && thBody && ForestWood.I && SaveParts.On, "the forest, the axe, the fists, his pack and the save's parts are in the world");
            if (!DeadForestView.I || !thAxe || !thLoop || !thBag || !thBody || !ForestWood.I) yield break;
            Directory.CreateDirectory(ThDir); string onSav = Path.Combine(ThDir, "on.sav"), offSav = Path.Combine(ThDir, "off.sav"), cellF = Path.Combine(ThDir, "tree.txt"); var ic = System.Globalization.CultureInfo.InvariantCulture;
            if (!write) { yield return ThReadBack(onSav, offSav, cellF); Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}"); yield break; }

            if (thBag.Inv.CountOf("axe") == 0) thBag.Inv.AddToBar("axe", new Worn("axe", 999)); float fistCm = thLoop.settings.fistMaxButtCm;
            yield return ThCounts("OFF", fistCm, false);
            Say(!SaveParts.Has(TreeBook.Key) && ForestWood.I.Harm.Harmed == 0 && thAxe.Trees.All(t => t.Gone == 0f && t.Cuts == 0 && t.Full == 0), "OFF: nothing of the new rule was written: no share, no block in the save");
            TreeHarm.On = true; yield return Kept(1);
            yield return ThCounts("ON", fistCm, true);

            yield return ThShots();

            // one health: half with the axe, the rest with the fists
            yield return ThHand("axe"); yield return ThTree(6f, fistCm); if (thS == null) yield break;
            int need = thS.Need, all = thLoop.FistStrikes(thS), half = Mathf.Max(1, need / 2); if (need > 1) { yield return ThAxe(thS, half); float g = thS.Gone; yield return ThHand(null); yield return ThFists(thS, 500); int want = Mathf.CeilToInt((1f - g) * all - 0.01f); Say(thS.Falling && Mathf.Abs(thN - want) <= 1, $"one health: {half} of {need} strokes with the axe, then {thN} blows of the fists fell it (a whole tree takes {all}, the rest is {want})"); yield return Kept(3); }

            // the bar and the words, with the fists
            yield return ThHand(null); yield return ThTree(8f, fistCm); if (thS == null) yield break; LookHealth.On = true; thLoop.GateTree = thS; yield return Frames(4); Say(!LookHealth.Now(out _, out _), "a tree nobody touched has no bar");
            int blows = thLoop.FistStrikes(thS); yield return ThFists(thS, Mathf.Max(1, blows * 2 / 5)); thLoop.GateTree = thS; bool bar = false; float left = 0f; for (int i = 0; i < 6; i++) { yield return null; if (LookHealth.Now(out _, out float l)) { bar = true; left = l; } }
            Say(bar && Mathf.Abs(left - (1f - thS.Gone)) < 1e-3f, $"after {thN} of {blows} blows the bar shows {left:0.00} left; the tree has {1f - thS.Gone:0.00}"); Say(!thLoop.HandHint.Contains("/"), $"no numbers beside it ('{thLoop.HandHint}')");
            var cam = O.Valley.Camera; var to = thS.At - O.Valley.Player.transform.position; cam.Yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; cam.Pitch = 12f; yield return Frames(20); yield return Shot(); Save(shot, "tree_harm_bar"); thLoop.GateTree = null;

            // he walks off 60 m and back; then the save
            float gone = thS.Gone; var cell = thT.Cell; var pos = thT.Pos; O.Move.Place(Ground(new Vector3(pos.x + 60f, 0f, pos.y)), 90f); yield return Kept(3); yield return ThBeside(pos); var s = TsStanding(pos);
            Say(s != null && Mathf.Abs(s.Gone - gone) < 1e-4f && s.Swings > 0 == s.Need > 1, $"60 m away and back: {(s == null ? "no tree" : $"{s.Gone:0.000}")} of its health is gone (was {gone:0.000})");
            string a = O.SaveDebug(onSav); TreeHarm.On = false; SaveParts.Remove(TreeBook.Key); string b = O.SaveDebug(offSav); TreeHarm.On = true; File.WriteAllText(cellF, string.Format(ic, "{0} {1} {2} {3} {4}", cell.x, cell.y, pos.x, pos.y, gone));
            long onB = File.Exists(onSav) ? new FileInfo(onSav).Length : 0, offB = File.Exists(offSav) ? new FileInfo(offSav).Length : 0; // parts whose switch is off are not in this world and say so (heater, lamp, shoes, thaw): not the trees'
            Say(offB > 0 && onB > offB, $"the block of the harmed trees is in the save, {onB - offB} bytes: with the harmed trees ('{a}') and without them ('{b}')");
            Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
        }
        static IEnumerator ThReadBack(string onSav, string offSav, string cellF)
        {
            Say(File.Exists(onSav) && File.Exists(offSav) && File.Exists(cellF), "run 1's two saves are there"); if (!File.Exists(cellF)) yield break;
            var ic = System.Globalization.CultureInfo.InvariantCulture; var w = File.ReadAllText(cellF).Split(' '); var cell = new Vector2Int(int.Parse(w[0]), int.Parse(w[1])); var pos = new Vector2(float.Parse(w[2], ic), float.Parse(w[3], ic)); float gone = float.Parse(w[4], ic);
            int f0 = SaveParts.Failed; string l0 = O.LoadDebug(onSav); yield return Kept(3); yield return ThBeside(pos); var s = TsStanding(pos); Say(l0.StartsWith("loaded") && SaveParts.Failed == f0 && s != null && s.Gone == 0f, $"OFF: a save with harmed trees loads, the tree is whole as today ('{l0}')");
            TreeHarm.On = true; yield return Kept(1); string l1 = O.LoadDebug(offSav); yield return Kept(3); yield return ThBeside(pos); s = TsStanding(pos); Say(l1.StartsWith("loaded") && SaveParts.Failed == f0 && s != null && s.Gone == 0f, $"ON: a save without the block loads; the tree is whole ('{l1}')");
            string l2 = O.LoadDebug(onSav); yield return Kept(3); yield return ThBeside(pos); s = TsStanding(pos); Say(l2.StartsWith("loaded") && SaveParts.Failed == f0 && s != null && Mathf.Abs(s.Gone - gone) < 1e-4f, $"ON: the save gives the tree at {cell} its health back: {(s == null ? "no tree" : $"{s.Gone:0.000}")} gone (saved {gone:0.000})");
            if (s == null) yield break; int all = thLoop.FistStrikes(s), want = Mathf.CeilToInt((1f - s.Gone) * all - 0.01f); yield return ThHand(null); yield return ThFists(s, 500); Say(s.Falling && Mathf.Abs(thN - want) <= 1, $"and the rest of it falls to {thN} blows (left {want} of {all})");
        }
    }
}
