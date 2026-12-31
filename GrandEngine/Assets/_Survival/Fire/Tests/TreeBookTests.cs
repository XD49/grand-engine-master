using System.IO;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // TREE-HARM: what the save keeps of the harmed trees and the stumps
    public class TreeBookTests
    {
        static byte[] Bytes(TreeBook b) { var m = new MemoryStream(); using (var w = new BinaryWriter(m)) b.Write(w); return m.ToArray(); }
        static TreeBook From(byte[] d) { using (var r = new BinaryReader(new MemoryStream(d))) { var b = TreeBook.Read(r); Assert.AreEqual(d.Length, r.BaseStream.Position, "it reads its block to the end"); return b; } }
        static readonly Vector2Int A = new Vector2Int(-7, 12), B = new Vector2Int(3, -4), C = new Vector2Int(0, 0), D = new Vector2Int(1700, -1700);
        static TreeBook Some() { var b = new TreeBook(); b.Set(A, 0.375f); b.Set(B, 1f / 3f); b.Fell(B, true); b.HarmStump(B, 0.5f); b.Fell(C, true); b.HarmStump(C, 1f); b.Fell(D, false); return b; }

        [Test] public void ASaveAndALoadGiveTheSameBook()
        {
            var o = From(Bytes(Some())); Assert.AreEqual(0.375f, o.Gone(A)); Assert.AreEqual(0f, o.Gone(B)); Assert.IsTrue(o.StumpIn(B, out float g)); Assert.AreEqual(0.5f, g);
            Assert.IsFalse(o.StumpIn(C, out _), "a stump he took out does not come back"); Assert.IsFalse(o.StumpIn(D, out _), "felled without a stump: none"); Assert.AreEqual(1, o.Harmed); Assert.AreEqual(2, o.Stumps); CollectionAssert.AreEqual(Bytes(Some()), Bytes(o));
        }
        [Test] public void TheOrderOfTheHitsDoesNotChangeTheBytes() { var a = new TreeBook(); a.Set(A, 0.5f); a.Set(D, 0.25f); var b = new TreeBook(); b.Set(D, 0.25f); b.Set(A, 0.5f); CollectionAssert.AreEqual(Bytes(a), Bytes(b)); }
        [Test] public void AWholeTreeHasNoLine() { var b = new TreeBook(); b.Set(A, 0f); b.Set(B, 0.2f); b.Set(B, 0f); Assert.AreEqual(0, b.Harmed); Assert.AreEqual(12, Bytes(b).Length); }
        [Test] public void AFelledTreeIsNoLongerAHarmedOne() { var b = Some(); b.Set(B, 0.1f); Assert.AreEqual(0f, b.Gone(B)); b.Fell(C, true); Assert.IsFalse(b.StumpIn(C, out _), "felled told twice does not put the stump back"); Assert.IsFalse(b.HarmStump(C, 1f), "it is taken out once"); Assert.IsFalse(b.HarmStump(A, 1f), "no stump there"); }
        [Test] public void ABlockItCannotTrustIsRefused()
        {
            var d = Bytes(Some()); void Bad(byte[] x) => Assert.Catch<System.Exception>(() => From(x));
            var v = (byte[])d.Clone(); v[0] = 9; Bad(v); var n = (byte[])d.Clone(); n[7] = 0x80; Bad(n); var s = (byte[])d.Clone(); System.BitConverter.GetBytes(float.NaN).CopyTo(s, 16); Bad(s); var cut = new byte[d.Length - 1]; System.Array.Copy(d, cut, cut.Length); Bad(cut);
        }
    }
}
