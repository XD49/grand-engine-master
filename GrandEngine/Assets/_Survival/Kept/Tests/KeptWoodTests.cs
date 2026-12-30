using System;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.Kept.Wood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GE.Survival.Kept.Tests
{
    // KEPT-2: made things. The wood's rows (Kept/Wood/KeptWood.cs) against a fire made here; more than one maker; the switch.
    public class KeptWoodTests
    {
        bool wasOn, wasMade;
        [SetUp] public void Up() { wasOn = KeptWorld.On; wasMade = KeptWorld.Made; KeptWorld.On = true; KeptWorld.Made = true; KeptWorld.Reset(); KeptWood.Unhook(); KeptWood.Hook(); }
        [TearDown] public void Down() { KeptWood.Unhook(); KeptWorld.On = wasOn; KeptWorld.Made = wasMade; KeptWorld.Reset(); WoodFire.MadeHook = null; }

        static WoodFire Fire() => new WoodFire(new WoodFireSettings());
        static WoodPiece Lay(WoodFire f, string kind, float x, float z = 0f) { var p = f.Make(kind, 0.2f, new Vector3(x, 0f, z), new Vector3(x + 0.5f, 0f, z)); f.Pieces.Add(p); return p; }
        static readonly List<WoodPiece> None = new List<WoodPiece>();
        static int WoodRows(KeptStore s) { int n = 0; foreach (var r in s.Rows) if (r.Has(KeptRow.PartWood)) n++; return n; }

        [Test]
        public void A_piece_gets_a_made_id_the_moment_it_is_made()
        {
            var f = Fire(); var a = Lay(f, "log", 1f); var b = Lay(f, "stick", 2f); var s = KeptWorld.Store;
            ulong ia = KeptWood.IdOf(a), ib = KeptWood.IdOf(b);
            Assert.IsTrue(KeptId.IsMade(ia) && KeptId.IsMade(ib)); Assert.AreNotEqual(ia, ib); Assert.AreEqual(0, KeptId.Maker(ia), "the world made it");
            Assert.AreEqual(2, WoodRows(s)); Assert.AreEqual(KeptId.Name("log"), s.Get(ia).Kind); Assert.AreEqual(a.Id, s.Get(ia).PartInt(KeptRow.PartWood), "the row holds today's number");
            var d = KeptWood.Look(s, f.Pieces, None, 1.0);
            Assert.AreEqual(2, d.Pieces); Assert.AreEqual(2, d.Same); Assert.AreEqual(0, d.LateId + d.ByNumber + d.Ended + d.Lost + d.NumberTwice, d.ToString());
        }

        [Test]
        public void Each_maker_counts_for_itself_and_no_two_ids_clash()
        {
            var f = Fire(); var s = KeptWorld.Store; var seen = new HashSet<ulong>(); var per = new Dictionary<int, int>();
            for (int k = 0; k < 300; k++)
            {
                int maker = k % 3; KeptWorld.MakerNow = maker; var p = Lay(f, k % 2 == 0 ? "log" : "stick", k);
                ulong id = KeptWood.IdOf(p); Assert.IsTrue(seen.Add(id), "an id came twice"); Assert.AreEqual(maker, KeptId.Maker(id));
                per[maker] = per.TryGetValue(maker, out int c) ? c + 1 : 1; Assert.AreEqual((ulong)per[maker], KeptId.Counter(id), "each maker's own counter, in order");
            }
            KeptWorld.MakerNow = 0;
            // the counters are in the save: after a load no maker gives an id out again
            var ms = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms), s); ms.Position = 0;
            var s2 = new KeptStore(); Assert.IsTrue(KeptSave.Read(new BinaryReader(ms), s2, out _));
            for (int maker = 0; maker < 3; maker++) Assert.IsFalse(seen.Contains(s2.NewId(maker)), "maker " + maker);
        }

        [Test]
        public void A_split_ends_the_old_row_and_the_parts_get_new_ids()
        {
            var f = Fire(); var log = Lay(f, "log", 1f); var s = KeptWorld.Store; ulong old = KeptWood.IdOf(log);
            f.Pieces.Remove(log); var h1 = Lay(f, "log", 1f); var h2 = Lay(f, "log", 1.3f); // the axe: the log is gone, two halves are made
            var d = KeptWood.Look(s, f.Pieces, None, 2.0);
            Assert.AreEqual(1, d.Ended); Assert.IsFalse(s.TryGet(old, out _), "the old id has ended"); Assert.AreEqual(2, WoodRows(s));
            Assert.AreNotEqual(old, KeptWood.IdOf(h1)); Assert.AreNotEqual(old, KeptWood.IdOf(h2)); Assert.AreNotEqual(KeptWood.IdOf(h1), KeptWood.IdOf(h2));
        }

        [Test]
        public void A_piece_that_burns_away_ends_its_row_and_its_number_given_out_again_is_a_new_id()
        {
            var f = Fire(); var a = Lay(f, "stick", 1f); var s = KeptWorld.Store; ulong ia = KeptWood.IdOf(a); int number = a.Id;
            f.Pieces.Remove(a); var d = KeptWood.Look(s, f.Pieces, None, 2.0); // ash
            Assert.AreEqual(1, d.Ended); Assert.AreEqual(0, WoodRows(s));
            // today's counter after a load starts from the highest number still seen: a new fire gives the same number again
            var f2 = Fire(); var b = Lay(f2, "stick", 1f); Assert.AreEqual(number, b.Id, "the same number of today");
            Assert.AreNotEqual(ia, KeptWood.IdOf(b), "but never the same id"); Assert.Greater(KeptId.Counter(KeptWood.IdOf(b)), KeptId.Counter(ia));
        }

        [Test]
        public void A_piece_that_chars_or_moves_keeps_its_id()
        {
            var f = Fire(); var a = Lay(f, "log", 1f); var s = KeptWorld.Store; ulong ia = KeptWood.IdOf(a);
            for (int k = 0; k < a.S.Length; k++) { var g = a.S[k]; g.Charred = true; g.Kg *= 0.4f; a.S[k] = g; }
            a.A += new Vector3(40f, 0f, 3f); a.B += new Vector3(40f, 0f, 3f);
            var d = KeptWood.Look(s, f.Pieces, None, 3.0);
            Assert.AreEqual(ia, KeptWood.IdOf(a)); Assert.AreEqual(1, d.Same); Assert.AreEqual(1, d.Moved); Assert.AreEqual(0, d.Ended);
            var row = s.Get(ia); Assert.AreEqual(a.Mid.x, row.X, 1e-4f); Assert.AreEqual(a.Mid.z, row.Z, 1e-4f); Assert.AreEqual(3.0, row.AsOf);
            // on a frozen page (it lies relative to the page's corner): the same id, the row's place stays
            f.Pieces.Remove(a); a.A -= new Vector3(32f, 0f, 0f); a.B -= new Vector3(32f, 0f, 0f); float x = row.X;
            d = KeptWood.Look(s, f.Pieces, new List<WoodPiece> { a }, 4.0);
            Assert.AreEqual(1, d.Same); Assert.AreEqual(0, d.Moved + d.Ended); Assert.AreEqual(x, s.Get(ia).X);
        }

        [Test]
        public void After_a_save_and_a_load_every_piece_finds_its_row_by_its_number()
        {
            var f = Fire(); var s = KeptWorld.Store; var was = new Dictionary<int, ulong>();
            for (int k = 0; k < 40; k++) { var p = Lay(f, k % 3 == 0 ? "log" : "stick", k); was[p.Id] = KeptWood.IdOf(p); }
            KeptWood.Look(s, f.Pieces, None, 1.0);
            var ms = new MemoryStream(); var w = new BinaryWriter(ms); KeptSave.WriteTail(w); var bytes = ms.ToArray();
            // the load: the wood is read from the pages as NEW pieces with their numbers (FireScene/WoodFireFreeze.cs Decode makes them
            // without MakeOf), then the section replaces the rows
            var f2 = Fire(); foreach (var p in f.Pieces) { var q = new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id }; f2.SeenId(q.Id); f2.Pieces.Add(q); }
            LogAssert.Expect(LogType.Log, new System.Text.RegularExpressions.Regex("KEPT: the save's things section is read"));
            Assert.IsTrue(KeptSave.ReadTail(new BinaryReader(new MemoryStream(bytes))));
            var d = KeptWood.Look(s, f2.Pieces, None, 2.0);
            Assert.AreEqual(40, d.Pieces); Assert.AreEqual(40, d.ByNumber, d.ToString()); Assert.AreEqual(0, d.LateId + d.Ended + d.Lost);
            foreach (var q in f2.Pieces) Assert.AreEqual(was[q.Id], KeptWood.IdOf(q), "the same id as before the save");
            // and the save after it is the same bytes
            var ms2 = new MemoryStream(); KeptSave.WriteTail(new BinaryWriter(ms2)); CollectionAssert.AreEqual(bytes, ms2.ToArray());
            // a new piece after the load: a new number from today's counter, a new id past every old one
            var n = Lay(f2, "stick", 99f); foreach (var id in was.Values) Assert.AreNotEqual(id, KeptWood.IdOf(n));
        }

        [Test]
        public void Wood_made_before_the_land_is_named_keeps_its_rows_and_another_land_forgets_the_ids()
        {
            // the fire makes its wood before the items name the land (KeptWorld.For): the store takes the name and keeps the rows
            var f = Fire(); var a = Lay(f, "stick", 1f); var b = Lay(f, "log", 2f); ulong ia = KeptWood.IdOf(a), ib = KeptWood.IdOf(b);
            var s = KeptWorld.For("seed 7");
            Assert.AreSame(KeptWorld.Store, s); Assert.IsTrue(s.TryGet(ia, out _) && s.TryGet(ib, out _), "the rows made before the name stay");
            ulong laid = s.Make(0, KeptId.Name("cobble"), 5f, 0f, 5f, 0f, 1, 0).Id; Assert.AreNotEqual(ia, laid); Assert.AreNotEqual(ib, laid);
            var d = KeptWood.Look(s, f.Pieces, None, 1.0); Assert.AreEqual(2, d.Same); Assert.AreEqual(0, d.Lost); Assert.AreEqual(0, d.LateId);
            // another land: an empty store, the wood's ids are forgotten, and no piece takes or moves another thing's row
            var s2 = KeptWorld.For("seed 8"); Assert.AreNotSame(s, s2); Assert.AreEqual(0UL, KeptWood.IdOf(a));
            var other = s2.Make(0, KeptId.Name("cobble"), 5f, 0f, 5f, 0f, 1, 0); float x = other.X;
            d = KeptWood.Look(s2, f.Pieces, None, 2.0);
            Assert.AreEqual(0, d.Same); Assert.AreEqual(0, d.Lost); Assert.AreEqual(2, d.LateId); Assert.AreEqual(x, other.X, "the other thing's row did not move"); Assert.AreEqual(2, WoodRows(s2));
        }

        [Test]
        public void An_error_in_the_hook_never_reaches_the_fire()
        {
            KeptWood.Unhook(); WoodFire.MadeHook = (w, p) => throw new InvalidOperationException("a broken hook");
            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("a broken hook"));
            var f = Fire(); var a = Lay(f, "log", 1f);
            Assert.IsNotNull(a); Assert.AreEqual(1, a.Id); Assert.AreEqual(1, f.Pieces.Count);
        }

        // the wood itself, number for number, with the hook empty and with the hook set
        static string Print(WoodFire f)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var p in f.Pieces)
            {
                sb.Append(p.Kind).Append(p.Id).Append(BitConverter.SingleToInt32Bits(p.Cm)).Append(BitConverter.SingleToInt32Bits(p.Len)).Append(p.A).Append(p.B).Append(p.S.Length);
                foreach (var g in p.S) sb.Append(BitConverter.SingleToInt32Bits(g.Kg)).Append(BitConverter.SingleToInt32Bits(g.Kg0)).Append(BitConverter.SingleToInt32Bits(g.Water)).Append(BitConverter.SingleToInt32Bits(g.Heat)).Append((int)g.S).Append(g.Charred);
            }
            return sb.ToString();
        }
        static WoodFire Pile() { var f = Fire(); string[] kinds = { "log", "stick", "twig", "log" }; for (int k = 0; k < 24; k++) Lay(f, kinds[k % 4], k * 0.3f, k % 5); return f; }
        [Test]
        public void The_wood_is_the_same_to_the_bit_with_the_hook_empty_and_with_it_set()
        {
            var with = Print(Pile()); Assert.AreEqual(24, WoodRows(KeptWorld.Store));
            KeptWood.Unhook(); Assert.IsNull(WoodFire.MadeHook, "unhooked: the fire's hook is empty");
            var without = Print(Pile());
            Assert.AreEqual(without, with);
        }

        // the fire's own fingerprint (Fire/Tests/WoodHeatSameTests.cs, HEAT-1) with the hook SET: every test of it runs here once more
        // while each piece made gets its row. That file comes with office/heat-1: where it is not in the tree, this test is skipped
        [Test]
        public void The_fires_own_fingerprint_holds_with_the_hook_set()
        {
            var t = Type.GetType("GE.Survival.Fire.Tests.WoodHeatSameTests, GE.Survival.Fire.Tests");
            if (t == null) Assert.Ignore("Fire/Tests/WoodHeatSameTests.cs (office/heat-1) is not in this tree");
            Assert.IsTrue(KeptWood.Hooked); Assert.IsNotNull(WoodFire.MadeHook); int calls = KeptWood.HookCalls, ran = 0; var o = Activator.CreateInstance(t);
            foreach (var m in t.GetMethods())
            {
                if (m.GetCustomAttributes(typeof(TestAttribute), false).Length == 0 || m.GetParameters().Length > 0) continue;
                try { m.Invoke(o, null); } catch (System.Reflection.TargetInvocationException e) { Assert.Fail(m.Name + " with the hook set: " + e.InnerException?.Message); }
                ran++;
            }
            Assert.Greater(ran, 0, "no test found in WoodHeatSameTests"); Assert.GreaterOrEqual(KeptWood.HookCalls - calls, 8 * ran, "the hook ran for every piece laid");
            Assert.GreaterOrEqual(WoodRows(KeptWorld.Store), 8, "and the pieces have their rows");
            TestContext.WriteLine($"{ran} fingerprint tests with the hook set, the hook ran {KeptWood.HookCalls - calls} times");
        }

        [Test]
        public void Switch_off_the_hook_is_empty_and_no_row_is_made()
        {
            KeptWood.Unhook(); KeptWorld.Made = false; KeptWorld.Reset();
            typeof(KeptWood).GetMethod("Start", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, null); // what Play's start does
            Assert.IsNull(WoodFire.MadeHook, "kept.made off: nothing hangs on the fire"); Assert.IsFalse(KeptWood.Hooked);
            var f = Pile(); Assert.AreEqual(0, KeptWood.HookCalls); Assert.AreEqual(0, KeptWorld.IdsMade); Assert.AreEqual(0UL, KeptWood.IdOf(f.Pieces[0]));
            // the save: kept.store alone writes the section of KEPT-1 with no wood in it, and no look runs
            var ms = new MemoryStream(); KeptSave.WriteTail(new BinaryWriter(ms)); Assert.AreEqual(0, KeptWood.Looks);
            // both off: Play's start leaves the hook empty and not one byte is written
            KeptWorld.On = false; KeptWorld.Made = true; KeptWorld.Reset();
            typeof(KeptWood).GetMethod("Start", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, null);
            Assert.IsNull(WoodFire.MadeHook, "kept.made on without kept.store: still nothing"); Pile();
            var ms2 = new MemoryStream(); KeptSave.WriteTail(new BinaryWriter(ms2)); Assert.AreEqual(0, ms2.Length); Assert.IsFalse(KeptWorld.Exists);
        }

        [Test]
        public void A_laid_things_row_and_a_wood_row_say_whose_they_are_and_come_back_from_the_save()
        {
            var s = KeptWorld.Store; KeptWorld.MakerNow = 2;
            var laid = s.Make(KeptWorld.MakerNow, KeptId.Name("cobble"), 3f, 0f, 4f, 90f, 1, 1.0); laid.SetPart(KeptRow.PartLaid, 300007);
            KeptWorld.MakerNow = 0; var f = Fire(); var p = Lay(f, "log", 1f);
            var ms = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms), s); ms.Position = 0;
            var s2 = new KeptStore(); Assert.IsTrue(KeptSave.Read(new BinaryReader(ms), s2, out _));
            var l2 = s2.Get(laid.Id); Assert.IsNotNull(l2); Assert.IsTrue(l2.Has(KeptRow.PartLaid)); Assert.IsFalse(l2.Has(KeptRow.PartWood)); Assert.AreEqual(300007, l2.PartInt(KeptRow.PartLaid)); Assert.AreEqual(2, KeptId.Maker(l2.Id));
            var w2 = s2.Get(KeptWood.IdOf(p)); Assert.IsNotNull(w2); Assert.IsTrue(w2.Has(KeptRow.PartWood)); Assert.AreEqual(p.Id, w2.PartInt(KeptRow.PartWood));
        }
    }
}
