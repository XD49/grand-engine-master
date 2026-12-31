using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Kept;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Camp.Tests
{
    // TREE-HARM-1 part 1: a tree's row through a save, and what may never happen to it
    public class KeptTreesTests
    {
        const float CellM = 3.4f; // DeadForest.CellM
        static Vector2 At(Vector2Int c) => new Vector2((c.x + 0.31f) * CellM, (c.y + 0.77f) * CellM);
        static KeptStore Again(KeptStore s) { var m = new MemoryStream(); using (var w = new BinaryWriter(m, System.Text.Encoding.UTF8, true)) KeptSave.Write(w, s); m.Position = 0; var o = new KeptStore(); using (var r = new BinaryReader(m)) Assert.IsTrue(KeptSave.Read(r, o, out var why), why); return o; }
        static HashSet<Vector2Int> Felled(KeptStore s) { var h = new HashSet<Vector2Int>(); KeptTrees.Felled(s, CellM, h); return h; }

        [Test] public void FelledAndNotchedComeBackFromASave()
        {
            var s = new KeptStore(); var a = new Vector2Int(-12, 401); var b = new Vector2Int(0, -1); var c = new Vector2Int(1500, -1500);
            KeptTrees.Fell(s, a, At(a), 10.0); KeptTrees.Fell(s, c, At(c), 11.0); KeptTrees.Strokes(s, b, At(b), 5, -73.25f, 12.0);
            var o = Again(Again(s)); CollectionAssert.AreEquivalent(new[] { a, c }, Felled(o)); Assert.IsTrue(KeptTrees.IsFelled(o, a)); Assert.IsFalse(KeptTrees.IsFelled(o, b));
            Assert.AreEqual(5, KeptTrees.StrokesIn(o, b, At(b), out float deg)); Assert.AreEqual(-73.25f, deg); Assert.AreEqual(3, o.Count);
        }
        [Test] public void StrokesAddUpInOneRow()
        {
            var s = new KeptStore(); var b = new Vector2Int(7, 9); for (int k = 1; k <= 4; k++) KeptTrees.Strokes(s, b, At(b), k, 10f, k); Assert.AreEqual(1, s.Count); Assert.AreEqual(4, KeptTrees.StrokesIn(s, b, At(b), out _));
            var o = Again(s); KeptTrees.Strokes(o, b, At(b), 5, 10f, 6); Assert.AreEqual(1, o.Count, "a stroke after a load goes into the same row"); Assert.AreEqual(5, KeptTrees.StrokesIn(o, b, At(b), out _));
        }
        [Test] public void AFelledTreeNeverStandsAgain()
        {
            var s = new KeptStore(); var b = new Vector2Int(7, 9); KeptTrees.Strokes(s, b, At(b), 3, 0f, 1); KeptTrees.Fell(s, b, At(b), 2); KeptTrees.Strokes(s, b, At(b), 1, 0f, 3);
            Assert.IsTrue(KeptTrees.IsFelled(s, b)); Assert.AreEqual(0, KeptTrees.StrokesIn(s, b, At(b), out _)); Assert.AreEqual(1, s.Count);
        }
        [Test] public void AnUntouchedTreeHasNoRow()
        {
            var s = new KeptStore(); var b = new Vector2Int(7, 9); KeptTrees.Strokes(s, b, At(b), 0, 0f, 1); Assert.AreEqual(0, s.Count); Assert.AreEqual(0, KeptTrees.StrokesIn(s, b, At(b), out _));
            KeptTrees.Fell(s, b, At(b), 1); KeptTrees.Forget(s, b); Assert.AreEqual(0, s.Count, "a fallen trunk he left alone goes back to the forest");
        }
        [Test] public void AnotherTreeInTheSameCellIsWhole()
        {
            var s = new KeptStore(); var b = new Vector2Int(7, 9); KeptTrees.Strokes(s, b, At(b), 3, 0f, 1); Assert.AreEqual(0, KeptTrees.StrokesIn(Again(s), b, At(b) + new Vector2(0.4f, 0f), out _));
        }
        [Test] public void ANewGameForgetsTheTreesAndNothingElse()
        {
            var s = new KeptStore(); var b = new Vector2Int(7, 9); KeptTrees.Fell(s, b, At(b), 1); uint other = KeptId.Name("another layer"); s.MarkGone(KeptId.Grown(other, 5, 1, 2, 0), other, 5, 1f, 0f, 2f, 1);
            Assert.AreEqual(1, KeptTrees.NewGame(s)); Assert.AreEqual(1, s.Count); Assert.IsFalse(KeptTrees.IsFelled(s, b));
        }
        [Test] public void NoTwoCellsShareAnId()
        {
            var ids = new HashSet<ulong>(); for (int x = -400; x < 400; x++) for (int z = -400; z < 400; z++) Assert.IsTrue(ids.Add(KeptTrees.Id(new Vector2Int(x, z))));
        }
    }
}
