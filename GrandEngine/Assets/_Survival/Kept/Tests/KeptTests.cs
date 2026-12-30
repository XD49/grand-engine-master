using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace GE.Survival.Kept.Tests
{
    // KEPT-1: the proof list of the design page (section 6), the part that needs no land. The same checks on the real land of seeds
    // 1 to 8 are Kept/Editor/KeptCheck.cs.
    public class KeptTests
    {
        static readonly uint Layer = KeptId.Name("test");

        // a placing rule that stands in for the land: things of three kinds scattered over 240 m, with crowded spots where several
        // equal things are born in one 0.25 m cell (never closer than 2 cm: closer than that nothing can tell them apart after a nudge)
        static List<GrownThing> World(int seed, int n = 6000)
        {
            var rng = new Random(seed); var l = new List<GrownThing>();
            var kinds = new[] { KeptId.Name("cobble"), KeptId.Name("twigs"), KeptId.Name("reeds") };
            while (l.Count < n)
            {
                float x = (float)(rng.NextDouble() * 240 - 120), z = (float)(rng.NextDouble() * 240 - 120); uint kind = kinds[rng.Next(3)];
                int crowd = rng.Next(10) == 0 ? 2 + rng.Next(4) : 1;
                for (int k = 0; k < crowd; k++) l.Add(new GrownThing { Kind = kind, X = x + k * 0.03f, Y = (float)rng.NextDouble(), Z = z + (k % 2) * 0.025f });
            }
            KeptPair.Ids(Layer, l); return l;
        }
        static void Shuffle<T>(IList<T> l, int seed) { var rng = new Random(seed); for (int k = l.Count - 1; k > 0; k--) { int j = rng.Next(k + 1); (l[k], l[j]) = (l[j], l[k]); } }
        static (uint, float, float, float) Key(GrownThing t) => (t.Kind, t.X, t.Y, t.Z);
        static KeptStore Reload(KeptStore s)
        {
            var ms = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms), s); ms.Position = 0;
            var back = new KeptStore(); Assert.IsTrue(KeptSave.Read(new BinaryReader(ms), back, out string why), why); return back;
        }
        static byte[] Bytes(KeptStore s) { var ms = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms), s); return ms.ToArray(); }

        // ---- ids ----
        [Test]
        public void A_million_made_ids_from_four_makers_never_clash()
        {
            var s = new KeptStore(); var seen = new HashSet<ulong>(); var makers = new[] { KeptId.WorldMaker, 1, 2, 3 };
            for (int k = 0; k < 250000; k++) foreach (int m in makers)
            {
                ulong id = s.NewId(m); Assert.IsTrue(seen.Add(id), "an id came twice");
                if (k % 50000 == 0) { Assert.IsTrue(KeptId.IsMade(id)); Assert.AreEqual(m, KeptId.Maker(id)); Assert.AreEqual((ulong)k + 1, KeptId.Counter(id)); }
            }
            Assert.AreEqual(1000000, seen.Count); Assert.AreEqual(1000000, s.IdsMade);
            // the counters are saved and only go up: after a load no id comes again
            var back = Reload(s);
            foreach (int m in makers) { Assert.AreEqual(250000UL, back.CounterOf(m)); Assert.IsTrue(seen.Add(back.NewId(m))); }
            back.RaiseCounter(1, 10); Assert.AreEqual(250001UL, back.CounterOf(1), "a counter never goes back");
        }

        [Test]
        public void A_grown_id_never_looks_like_a_made_one_and_every_part_counts()
        {
            ulong a = KeptId.Grown(Layer, 7, 10, -3, 0);
            Assert.IsFalse(KeptId.IsMade(a)); Assert.AreNotEqual(0UL, a);
            Assert.AreEqual(a, KeptId.Grown(Layer, 7, 10, -3, 0));
            Assert.AreNotEqual(a, KeptId.Grown(Layer + 1, 7, 10, -3, 0)); Assert.AreNotEqual(a, KeptId.Grown(Layer, 8, 10, -3, 0));
            Assert.AreNotEqual(a, KeptId.Grown(Layer, 7, 11, -3, 0)); Assert.AreNotEqual(a, KeptId.Grown(Layer, 7, 10, -2, 0));
            Assert.AreNotEqual(a, KeptId.Grown(Layer, 7, 10, -3, 1)); Assert.AreNotEqual(a, KeptId.Grown(Layer, 7, -3, 10, 0));
            Assert.AreEqual(-1, KeptId.CellOf(-0.01f)); Assert.AreEqual(0, KeptId.CellOf(0.2499f)); Assert.AreEqual(1, KeptId.CellOf(0.25f));
        }

        [Test]
        public void Grown_ids_are_the_same_on_two_runs_and_in_any_order()
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var a = World(seed); var b = World(seed);
                for (int k = 0; k < a.Count; k++) Assert.AreEqual(a[k].Id, b[k].Id, "two runs of one seed");
                var by = new Dictionary<(uint, float, float, float), ulong>(); foreach (var t in a) by[Key(t)] = t.Id;
                Shuffle(b, seed * 31); for (int k = 0; k < b.Count; k++) { var t = b[k]; t.Id = 0; b[k] = t; }
                KeptPair.Ids(Layer, b);
                foreach (var t in b) Assert.AreEqual(by[Key(t)], t.Id, "the rule's order shuffled");
            }
        }

        [Test]
        public void Every_grown_id_of_a_world_is_its_own()
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var w = World(seed); var seen = new HashSet<ulong>(); var cells = new Dictionary<(uint, int, int), int>(); int fullest = 0;
                foreach (var t in w)
                {
                    Assert.IsTrue(seen.Add(t.Id), $"seed {seed}: an id came twice");
                    var c = (t.Kind, KeptId.CellOf(t.X), KeptId.CellOf(t.Z)); cells.TryGetValue(c, out int n); cells[c] = ++n; if (n > fullest) fullest = n;
                }
                Assert.Greater(fullest, 1, "the stand-in world has equal things in one cell (or the rank is not tested)");
            }
        }

        // ---- pairing ----
        [Test]
        public void With_every_birth_place_nudged_1_mm_the_rows_pair_as_before()
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var w = World(seed); var s = new KeptStore(); var mine = new Dictionary<int, KeptRow>();
                for (int k = 0; k < w.Count; k += 3) mine[k] = s.MarkGone(w[k].Id, Layer, w[k].Kind, w[k].X, w[k].Y, w[k].Z, 5.0);
                s = Reload(s);
                var rng = new Random(seed + 100); var moved = new List<GrownThing>(w);
                for (int k = 0; k < moved.Count; k++)
                {
                    var t = moved[k]; double a = rng.NextDouble() * Math.PI * 2; t.X += (float)(Math.Cos(a) * 0.001); t.Z += (float)(Math.Sin(a) * 0.001); t.Y += 0.0005f; t.Id = 0; moved[k] = t;
                }
                KeptPair.Ids(Layer, moved);
                int changed = 0; for (int k = 0; k < w.Count; k++) if (w[k].Id != moved[k].Id) changed++;
                var res = KeptPair.Pair(s, Layer, -200f, -200f, 200f, 200f, moved);
                Assert.AreEqual(mine.Count, res.Paired, $"seed {seed}"); Assert.AreEqual(0, res.Dropped); Assert.AreEqual(0, res.CutLoose);
                Assert.Greater(changed, 0, "some things crossed a cell line (or the test nudges nothing)");
                foreach (var kv in mine)
                {
                    Assert.IsTrue(s.TryGet(moved[kv.Key].Id, out var row), $"seed {seed}: thing {kv.Key} lost its row");
                    Assert.IsTrue(row.Paired && row.Is(KeptState.Gone));
                    Assert.AreEqual(w[kv.Key].X, row.BornX, "the row is the one made for this thing"); Assert.AreEqual(w[kv.Key].Z, row.BornZ);
                }
                Assert.AreEqual(mine.Count, s.Count, "no row more, no row less");
            }
        }

        [Test]
        public void An_equal_thing_added_to_a_cell_leaves_the_taken_one_taken_and_is_there_itself()
        {
            uint kind = KeptId.Name("cobble");
            var before = new List<GrownThing> { new GrownThing { Kind = kind, X = 10.10f, Y = 1f, Z = 4.10f } };
            KeptPair.Ids(Layer, before);
            var s = new KeptStore(); s.MarkGone(before[0].Id, Layer, kind, 10.10f, 1f, 4.10f, 1.0);
            s = Reload(s);
            // an update lays one more of the same kind in the same 0.25 m cell, and it sorts FIRST: it takes the old one's rank and id
            var after = new List<GrownThing> { new GrownThing { Kind = kind, X = 10.02f, Y = 1f, Z = 4.05f }, before[0] };
            var one = after[1]; one.Id = 0; after[1] = one; KeptPair.Ids(Layer, after);
            Assert.AreEqual(before[0].Id, after[0].Id, "the added thing holds the id the taken one had");
            var res = KeptPair.Pair(s, Layer, 0f, 0f, 64f, 64f, after);
            Assert.AreEqual(1, res.Paired); Assert.AreEqual(1, res.NewId);
            Assert.IsTrue(s.TryGet(after[1].Id, out var row) && row.Is(KeptState.Gone), "the taken one stays taken, under its new id");
            Assert.IsFalse(s.TryGet(after[0].Id, out _), "the added one has no row: it is there");
            Assert.AreEqual(1, s.Count);
        }

        [Test]
        public void Two_rows_that_swap_ids_both_keep_their_things()
        {
            uint kind = KeptId.Name("cobble");
            var w = new List<GrownThing> { new GrownThing { Kind = kind, X = 1.02f, Z = 1.02f }, new GrownThing { Kind = kind, X = 1.10f, Z = 1.02f } };
            KeptPair.Ids(Layer, w);
            // a save from a PC whose rounding put them the other way round: each row holds the other's id
            var s = new KeptStore();
            s.Add(new KeptRow { Id = w[1].Id, Layer = Layer, Kind = kind, State = KeptState.Born | KeptState.Gone, X = 1.02f, Z = 1.02f, BornX = 1.02f, BornZ = 1.02f, Count = 0 });
            s.Add(new KeptRow { Id = w[0].Id, Layer = Layer, Kind = kind, State = KeptState.Born | KeptState.Felled, X = 1.10f, Z = 1.02f, BornX = 1.10f, BornZ = 1.02f });
            var res = KeptPair.Pair(s, Layer, 0f, 0f, 64f, 64f, w);
            Assert.AreEqual(2, res.Paired); Assert.AreEqual(2, res.NewId);
            Assert.IsTrue(s.Get(w[0].Id).Is(KeptState.Gone)); Assert.IsTrue(s.Get(w[1].Id).Is(KeptState.Felled));
        }

        [Test]
        public void A_row_whose_thing_no_longer_grows_is_dropped_if_taken_and_stands_alone_if_changed()
        {
            uint kind = KeptId.Name("twigs"); var s = new KeptStore();
            s.MarkGone(KeptId.Grown(Layer, kind, 4, 4, 0), Layer, kind, 1.1f, 0f, 1.1f, 1.0);
            var felled = s.Touch(KeptId.Grown(Layer, kind, 40, 40, 0), Layer, kind, 10.1f, 0f, 10.1f, 1, 1.0); felled.State |= KeptState.Felled;
            var far = s.MarkGone(KeptId.Grown(Layer, kind, 400, 400, 0), Layer, kind, 100.1f, 0f, 100.1f, 1.0); // outside the rectangle: not looked at
            var other = s.MarkGone(KeptId.Grown(Layer + 1, kind, 8, 8, 0), Layer + 1, kind, 2.1f, 0f, 2.1f, 1.0); // another layer
            s = Reload(s); var dropped = new List<KeptRow>();
            var res = KeptPair.Pair(s, Layer, 0f, 0f, 64f, 64f, new List<GrownThing>(), null, dropped);
            Assert.AreEqual(1, res.Dropped); Assert.AreEqual(1, res.CutLoose); Assert.AreEqual(1, dropped.Count); Assert.AreEqual(1.1f, dropped[0].BornX);
            Assert.AreEqual(3, s.Count); Assert.IsTrue(s.TryGet(far.Id, out _)); Assert.IsTrue(s.TryGet(other.Id, out _));
            KeptRow alone = null; foreach (var r in s.Rows) if (KeptId.IsMade(r.Id)) alone = r;
            Assert.IsNotNull(alone, "the changed row is made from the row, under a made id");
            Assert.IsFalse(alone.Grown); Assert.IsTrue(alone.Is(KeptState.Felled)); Assert.AreEqual(10.1f, alone.X); Assert.AreEqual(KeptId.WorldMaker, KeptId.Maker(alone.Id));
            // a kind the scene hides right now waits instead
            var s2 = new KeptStore(); s2.MarkGone(KeptId.Grown(Layer, kind, 4, 4, 0), Layer, kind, 1.1f, 0f, 1.1f, 1.0); s2 = Reload(s2);
            res = KeptPair.Pair(s2, Layer, 0f, 0f, 64f, 64f, new List<GrownThing>(), k => k == kind);
            Assert.AreEqual(0, res.Rows); Assert.AreEqual(1, s2.Count);
        }

        [Test]
        public void A_row_known_by_kind_and_place_only_gets_its_id_from_its_pair()
        {
            var w = World(3, 400); var s = new KeptStore();
            for (int k = 0; k < w.Count; k += 4) s.AddWaiting(Layer, w[k].Kind, KeptState.Gone, w[k].X, float.NaN, w[k].Z, 2.0); // an old list has no height
            var res = KeptPair.Pair(s, Layer, -200f, -200f, 200f, 200f, w);
            Assert.AreEqual(s.Count, res.Paired); Assert.AreEqual(0, res.Dropped);
            for (int k = 0; k < w.Count; k += 4) { Assert.IsTrue(s.TryGet(w[k].Id, out var row)); Assert.AreEqual(w[k].Y, row.BornY, "the pair gives the height"); }
            // a second pairing finds nothing left to do
            res = KeptPair.Pair(s, Layer, -200f, -200f, 200f, 200f, w); Assert.AreEqual(0, res.Rows);
        }

        // ---- split, join, becomes, move (section 2) ----
        [Test]
        public void Split_leaves_the_id_with_the_part_left_and_the_part_taken_gets_a_new_made_id()
        {
            var s = new KeptStore(); var pile = s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 0f, 10, 1.0);
            var taken = s.Split(pile.Id, 4, 2, 2.0);
            Assert.AreEqual(6, s.Get(pile.Id).Count); Assert.AreEqual(4, taken.Count);
            Assert.AreNotEqual(pile.Id, taken.Id); Assert.IsTrue(KeptId.IsMade(taken.Id)); Assert.AreEqual(2, KeptId.Maker(taken.Id));
            Assert.Throws<ArgumentOutOfRangeException>(() => s.Split(pile.Id, 6, 2, 3.0)); Assert.Throws<ArgumentOutOfRangeException>(() => s.Split(pile.Id, 0, 2, 3.0));
            // a grown pile: the part left stays the grown thing, the part taken is a made thing
            uint kind = KeptId.Name("cobble"); var grown = s.Touch(KeptId.Grown(Layer, kind, 1, 1, 0), Layer, kind, 0.3f, 0f, 0.3f, 5, 1.0);
            var part = s.Split(grown.Id, 2, 1, 2.0);
            Assert.IsTrue(grown.Grown); Assert.AreEqual(3, grown.Count); Assert.IsFalse(part.Grown); Assert.IsTrue(KeptId.IsMade(part.Id));
        }

        [Test]
        public void Join_keeps_the_id_joined_into_and_ends_the_other_row()
        {
            var s = new KeptStore(); uint wood = KeptId.Name("wood");
            var a = s.Make(1, wood, 0f, 0f, 0f, 0f, 3, 1.0); var b = s.Make(1, wood, 1f, 0f, 0f, 0f, 4, 1.0);
            s.Join(a.Id, b.Id, 2.0);
            Assert.AreEqual(7, s.Get(a.Id).Count); Assert.IsFalse(s.TryGet(b.Id, out _)); Assert.AreEqual(1, s.Count);
            var c = s.Make(1, KeptId.Name("stone"), 0f, 0f, 0f, 0f, 1, 1.0);
            Assert.Throws<InvalidOperationException>(() => s.Join(a.Id, c.Id, 3.0));
            // a grown thing joined away keeps a "gone" row, or the seed would lay it again
            uint kind = KeptId.Name("cobble"); var g = s.Touch(KeptId.Grown(Layer, kind, 1, 1, 0), Layer, kind, 0.3f, 0f, 0.3f, 1, 1.0);
            var pile = s.Make(1, kind, 0f, 0f, 0f, 0f, 2, 1.0); s.Join(pile.Id, g.Id, 4.0);
            Assert.AreEqual(3, pile.Count); Assert.IsTrue(s.Get(g.Id).Is(KeptState.Gone));
        }

        [Test]
        public void A_thing_that_becomes_others_ends_and_the_new_things_get_made_ids()
        {
            var s = new KeptStore(); uint tree = KeptId.Name("tree"), trunk = KeptId.Name("trunk"), stump = KeptId.Name("stump");
            var t = s.Touch(KeptId.Grown(Layer, tree, 8, 8, 0), Layer, tree, 2.1f, 3f, 2.1f, 1, 1.0);
            var made = s.Become(t.Id, KeptId.WorldMaker, new[] { trunk, stump }, 5.0);
            Assert.IsTrue(s.Get(t.Id).Is(KeptState.Gone), "the grown tree keeps a gone row");
            Assert.AreEqual(2, made.Count); foreach (var m in made) { Assert.IsTrue(KeptId.IsMade(m.Id)); Assert.AreEqual(2.1f, m.X); }
            Assert.AreNotEqual(made[0].Id, made[1].Id);
            var log = s.Make(1, KeptId.Name("log"), 1f, 0f, 1f, 0f, 1, 1.0); ulong was = log.Id;
            var halves = s.Become(was, 1, new[] { KeptId.Name("half"), KeptId.Name("half") }, 6.0);
            Assert.IsFalse(s.TryGet(was, out _), "a made thing's row ends"); Assert.AreEqual(2, halves.Count);
        }

        [Test]
        public void A_move_never_changes_the_id_and_the_page_index_follows()
        {
            var s = new KeptStore(); var r = s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 0f, 1, 1.0); ulong id = r.Id; var got = new List<KeptRow>();
            s.InPage(0, 0, got); Assert.AreEqual(1, got.Count);
            s.Move(id, 100f, 2f, -40f, 90f, 2.0);
            got.Clear(); s.InPage(0, 0, got); Assert.AreEqual(0, got.Count);
            got.Clear(); s.InPage(3, -2, got); Assert.AreEqual(1, got.Count); Assert.AreEqual(id, got[0].Id);
            // into a pack: the place is the holder and the slot, and it is on no page
            s.Hold(id, 77UL, 3, 3.0);
            got.Clear(); s.InPage(3, -2, got); Assert.AreEqual(0, got.Count); Assert.AreEqual(77UL, s.Get(id).Holder); Assert.AreEqual(3, s.Get(id).Slot);
            s.Move(id, -1f, 0f, -1f, 0f, 4.0);
            got.Clear(); s.InPage(-1, -1, got); Assert.AreEqual(1, got.Count); Assert.AreEqual(id, got[0].Id); Assert.IsFalse(got[0].Is(KeptState.Held));
            got.Clear(); s.InRect(-2f, -2f, 0f, 0f, got); Assert.AreEqual(1, got.Count);
            // a grown thing that moved is still found by where it was born
            uint kind = KeptId.Name("cobble"); var g = s.Touch(KeptId.Grown(Layer, kind, 1, 1, 0), Layer, kind, 0.3f, 0f, 0.3f, 1, 1.0);
            s.Move(g.Id, 500f, 0f, 500f, 0f, 5.0);
            got.Clear(); s.BornInRect(0f, 0f, 1f, 1f, got); Assert.AreEqual(1, got.Count); Assert.AreEqual(g.Id, got[0].Id);
        }

        // ---- the save ----
        static KeptStore Mixed()
        {
            var s = new KeptStore(); var w = World(5, 300);
            for (int k = 0; k < w.Count; k += 3) s.MarkGone(w[k].Id, Layer, w[k].Kind, w[k].X, w[k].Y, w[k].Z, k * 0.5);
            for (int k = 1; k < w.Count; k += 50) s.AddWaiting(Layer, w[k].Kind, KeptState.Gone, w[k].X, float.NaN, w[k].Z, 9.0);
            var a = s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 30f, 10, 1.0); s.Split(a.Id, 4, 2, 2.0);
            var b = s.Make(3, KeptId.Name("axe"), 0f, 0f, 0f, 0f, 1, 1.0); s.Hold(b.Id, a.Id, 2, 3.0);
            b.Parts = new SortedDictionary<byte, byte[]> { [2] = new byte[] { 1, 2, 3 }, [1] = new byte[0] };
            var g = s.Touch(w[2].Id, Layer, w[2].Kind, w[2].X, w[2].Y, w[2].Z, 1, 1.0); g.State |= KeptState.Felled; s.Move(g.Id, 300f, 2f, 300f, 10f, 4.0);
            return s;
        }

        [Test]
        public void Save_load_save_gives_the_same_bytes()
        {
            var s = Mixed(); var first = Bytes(s); var back = Reload(s); var second = Bytes(back);
            CollectionAssert.AreEqual(first, second);
            Assert.AreEqual(s.Count, back.Count);
            foreach (var r in s.Rows)
            {
                if (KeptId.IsWaiting(r.Id)) continue;
                Assert.IsTrue(back.TryGet(r.Id, out var b)); Assert.AreEqual(r.Kind, b.Kind); Assert.AreEqual(r.State, b.State); Assert.AreEqual(r.Count, b.Count); Assert.AreEqual(r.AsOf, b.AsOf);
                if (r.Is(KeptState.Held)) { Assert.AreEqual(r.Holder, b.Holder); Assert.AreEqual(r.Slot, b.Slot); } else { Assert.AreEqual(r.X, b.X); Assert.AreEqual(r.Y, b.Y); Assert.AreEqual(r.Z, b.Z); }
                if (r.Grown) { Assert.AreEqual(r.BornX, b.BornX); Assert.AreEqual(r.Layer, b.Layer); Assert.IsFalse(b.Paired, "a loaded row is not paired until its thing is found"); }
                Assert.AreEqual(r.Parts?.Count ?? 0, b.Parts?.Count ?? 0);
            }
            // the same rows put in another order write the same bytes
            var rows = new List<KeptRow>(s.Rows); Shuffle(rows, 9); var other = new KeptStore();
            foreach (var c in s.Counters) other.RaiseCounter(c.Key, c.Value);
            foreach (var r in rows) { var c = r.Clone(); if (KeptId.IsWaiting(c.Id)) other.AddWaiting(c); else other.Add(c); }
            CollectionAssert.AreEqual(first, Bytes(other));
        }

        [Test]
        public void A_cut_or_foreign_section_changes_nothing()
        {
            var s = Mixed(); var bytes = Bytes(s); var into = new KeptStore(); var keep = into.Make(1, 1, 0f, 0f, 0f, 0f, 1, 1.0);
            var cut = new byte[bytes.Length - 20]; Array.Copy(bytes, cut, cut.Length);
            Assert.IsFalse(KeptSave.Read(new BinaryReader(new MemoryStream(cut)), into, out string why)); Assert.IsNotNull(why);
            Assert.IsFalse(KeptSave.Read(new BinaryReader(new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 })), into, out why)); Assert.IsNull(why);
            Assert.AreEqual(1, into.Count); Assert.IsTrue(into.TryGet(keep.Id, out _));
        }

        // ---- the switch ----
        [Test]
        public void Switch_off_there_is_no_store_no_id_and_no_byte()
        {
            bool was = KeptWorld.On;
            try
            {
                KeptWorld.On = false; KeptWorld.Reset();
                Assert.IsNull(KeptWorld.Store); Assert.IsNull(KeptWorld.For("seed 1")); Assert.IsFalse(KeptWorld.Exists);
                var ms = new MemoryStream(); var w = new BinaryWriter(ms); w.Write(123); long before = ms.Length;
                KeptSave.WriteTail(w); w.Flush();
                Assert.AreEqual(before, ms.Length, "not one byte"); Assert.AreEqual(0, KeptWorld.BytesWritten); Assert.AreEqual(0, KeptWorld.IdsMade); Assert.AreEqual(0, KeptWorld.Worlds);
                ms.Position = 0; Assert.IsFalse(KeptSave.ReadTail(new BinaryReader(ms))); Assert.AreEqual(0, ms.Position, "nothing read"); Assert.IsFalse(KeptWorld.Exists); Assert.AreEqual(0, KeptWorld.TailsRead);
            }
            finally { KeptWorld.On = was; KeptWorld.Reset(); }
        }

        [Test]
        public void Switch_on_the_section_follows_todays_bytes_and_an_older_save_still_loads()
        {
            bool was = KeptWorld.On;
            try
            {
                KeptWorld.On = true; KeptWorld.Reset();
                var s = KeptWorld.For("seed 1"); Assert.IsNotNull(s); Assert.AreSame(s, KeptWorld.For("seed 1")); Assert.AreSame(s, KeptWorld.Store);
                var a = s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 0f, 2, 1.0);
                var ms = new MemoryStream(); var w = new BinaryWriter(ms); w.Write(0x31574F53); w.Write(77); long head = ms.Length;
                KeptSave.WriteTail(w); Assert.AreEqual(ms.Length - head, KeptWorld.BytesWritten); Assert.Greater(KeptWorld.BytesWritten, 0);
                // a load into a store that has since changed: the file's rows come back
                s.Remove(a.Id); s.Make(1, KeptId.Name("stone"), 0f, 0f, 0f, 0f, 1, 2.0); int loaded = 0; KeptWorld.Loaded += () => loaded++;
                ms.Position = 0; var r = new BinaryReader(ms); r.ReadInt32(); r.ReadInt32();
                Assert.IsTrue(KeptSave.ReadTail(r)); Assert.AreEqual(1, loaded); Assert.AreEqual(1, s.Count); Assert.IsTrue(s.TryGet(a.Id, out var back)); Assert.AreEqual(2, back.Count);
                Assert.AreEqual(2UL, s.CounterOf(1), "the counter does not go back to the file's");
                // a save of today's build ends where the section would begin: nothing to read, nothing changed
                var old = new MemoryStream(); new BinaryWriter(old).Write(0x31574F53); old.Position = 4;
                Assert.IsFalse(KeptSave.ReadTail(new BinaryReader(old))); Assert.AreEqual(1, s.Count); Assert.AreEqual(1, loaded);
                // another land: an empty store
                var other = KeptWorld.For("seed 2"); Assert.AreNotSame(s, other); Assert.AreEqual(0, other.Count);
            }
            finally { KeptWorld.On = was; KeptWorld.Reset(); }
        }

        // ---- the world save (One/OneSave.cs) with the section's two calls in it ----
        // a host that stands still: the same pages and the same place every time it is asked (no clock, no falling snow)
        sealed class FrozenHost : GE.Survival.Core.IWindowSave
        {
            public bool Refuse;
            public bool Windowed => true; public bool SaveKeysTaken { get; set; }
            public UnityEngine.Vector3 WorldPos(UnityEngine.Vector3 l) => l; public UnityEngine.Vector3 LocalPos(UnityEngine.Vector3 w) => w;
            static float Page(int k) { float f = k * 0.37f; return f; } // through a float variable: the same 32 bits written and compared
            public int WriteWindow(BinaryWriter w) { w.Write(0x57494E44); for (int k = 0; k < 500; k++) w.Write(Page(k)); return 3; }
            public bool ReadWindow(BinaryReader r, out string why)
            {
                why = ""; if (Refuse) { why = "refused"; return false; }
                if (r.ReadInt32() != 0x57494E44) { why = "not this host's window"; return false; }
                for (int k = 0; k < 500; k++) if (BitConverter.SingleToInt32Bits(r.ReadSingle()) != BitConverter.SingleToInt32Bits(Page(k))) { why = "a page differs"; return false; }
                return true;
            }
        }
        static GE.Survival.One.OneSave.Rest SomeRest() => new GE.Survival.One.OneSave.Rest
        { Player = new UnityEngine.Vector3(1.5f, 2.5f, -3.5f), Yaw = 77f, Weather = 2, WindDeg = 190f, TimeScale = 1.5f, FireLit = true, FirePos = new UnityEngine.Vector3(4f, 5f, 6f), ClockT = 0.31f, ClockPaused = true };
        // TODAY'S writer and reader, copied from the trunk's One/OneSave.cs at 923c1fb4a (before the two calls went in): the file a
        // build without the store writes, and the way it reads
        static byte[] TodaysWrite(FrozenHost host, GE.Survival.One.OneSave.Rest r)
        {
            var ms = new MemoryStream(); var w = new BinaryWriter(ms);
            w.Write(0x31574F53); w.Write(1); host.WriteWindow(w);
            w.Write(r.Player.x); w.Write(r.Player.y); w.Write(r.Player.z); w.Write(r.Yaw); w.Write(r.Weather); w.Write(r.WindDeg); w.Write(r.TimeScale);
            w.Write(r.FireLit); w.Write(r.FirePos.x); w.Write(r.FirePos.y); w.Write(r.FirePos.z); w.Write(r.ClockT); w.Write(r.ClockPaused);
            w.Flush(); return ms.ToArray();
        }
        static GE.Survival.One.OneSave.Rest TodaysRead(byte[] bytes, FrozenHost host)
        {
            var rd = new BinaryReader(new MemoryStream(bytes));
            if (rd.ReadInt32() != 0x31574F53 || rd.ReadInt32() != 1) return null;
            if (!host.ReadWindow(rd, out _)) return null;
            var r = new GE.Survival.One.OneSave.Rest();
            r.Player = new UnityEngine.Vector3(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle()); r.Yaw = rd.ReadSingle(); r.Weather = rd.ReadInt32(); r.WindDeg = rd.ReadSingle(); r.TimeScale = rd.ReadSingle();
            r.FireLit = rd.ReadBoolean(); r.FirePos = new UnityEngine.Vector3(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle()); r.ClockT = rd.ReadSingle(); r.ClockPaused = rd.ReadBoolean();
            return r;
        }
        static void SameRest(GE.Survival.One.OneSave.Rest a, GE.Survival.One.OneSave.Rest b, string when)
        {
            Assert.IsNotNull(b, when + ": the world did not load");
            Assert.AreEqual(a.Player, b.Player, when); Assert.AreEqual(a.Yaw, b.Yaw, when); Assert.AreEqual(a.Weather, b.Weather, when); Assert.AreEqual(a.WindDeg, b.WindDeg, when); Assert.AreEqual(a.TimeScale, b.TimeScale, when);
            Assert.AreEqual(a.FireLit, b.FireLit, when); Assert.AreEqual(a.FirePos, b.FirePos, when); Assert.AreEqual(a.ClockT, b.ClockT, when); Assert.AreEqual(a.ClockPaused, b.ClockPaused, when);
        }
        static byte[] WorldSave(FrozenHost host, GE.Survival.One.OneSave.Rest r, out int pages) { var ms = new MemoryStream(); pages = GE.Survival.One.OneSave.WriteWorld(ms, host, r); return ms.ToArray(); }
        static GE.Survival.One.OneSave.Rest WorldLoad(byte[] bytes, FrozenHost host, out string why) => GE.Survival.One.OneSave.ReadWorld(new MemoryStream(bytes), host, out why);

        [Test]
        public void Switch_off_the_world_save_is_todays_file_to_the_byte()
        {
            bool was = KeptWorld.On;
            try
            {
                KeptWorld.On = false; KeptWorld.Reset(); var host = new FrozenHost(); var rest = SomeRest();
                var today = TodaysWrite(host, rest); var off = WorldSave(host, rest, out int pages);
                CollectionAssert.AreEqual(today, off, "switch off: today's file, byte for byte"); Assert.AreEqual(3, pages);
                Assert.AreEqual(0, KeptWorld.BytesWritten); Assert.IsFalse(KeptWorld.Exists); Assert.AreEqual(0, KeptWorld.IdsMade);
                // and it reads as today, with nothing said and no store made
                var logs = new List<string>(); UnityEngine.Application.LogCallback on = (m, st, t) => { if (m.StartsWith("KEPT")) logs.Add(m); }; UnityEngine.Application.logMessageReceived += on;
                try { SameRest(rest, WorldLoad(off, host, out _), "switch off"); } finally { UnityEngine.Application.logMessageReceived -= on; }
                Assert.AreEqual(0, logs.Count); Assert.IsFalse(KeptWorld.Exists);
                // switch on: the same file first, then the section and nothing else
                KeptWorld.On = true; var s = KeptWorld.For("seed 1"); s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 0f, 2, 1.0);
                var withSection = WorldSave(host, rest, out pages);
                Assert.Greater(withSection.Length, today.Length); for (int k = 0; k < today.Length; k++) if (withSection[k] != today[k]) Assert.Fail($"switch on: byte {k} of today's part differs");
                var section = Bytes(s); Assert.AreEqual(today.Length + section.Length, withSection.Length);
                for (int k = 0; k < section.Length; k++) if (withSection[today.Length + k] != section[k]) Assert.Fail($"the section's byte {k} differs");
                Assert.AreEqual(section.Length, KeptWorld.BytesWritten);
            }
            finally { KeptWorld.On = was; KeptWorld.Reset(); }
        }

        [Test]
        public void A_save_made_with_the_switch_on_loads_on_todays_reader()
        {
            bool was = KeptWorld.On;
            try
            {
                KeptWorld.On = true; KeptWorld.Reset(); var host = new FrozenHost(); var rest = SomeRest();
                var s = KeptWorld.For("seed 1"); var w = World(4, 200); for (int k = 0; k < w.Count; k += 2) s.MarkGone(w[k].Id, Layer, w[k].Kind, w[k].X, w[k].Y, w[k].Z, 1.0);
                var withSection = WorldSave(host, rest, out _);
                SameRest(rest, TodaysRead(withSection, host), "today's reader, a save with the section"); // it stops before the section and never looks at it
                // and the build with the store, switch off, reads it as today's too: no store, nothing said
                KeptWorld.On = false; KeptWorld.Reset();
                SameRest(rest, WorldLoad(withSection, host, out _), "switch off, a save with the section"); Assert.IsFalse(KeptWorld.Exists);
            }
            finally { KeptWorld.On = was; KeptWorld.Reset(); }
        }

        [Test]
        public void An_old_a_cut_or_a_newer_section_never_blocks_a_load()
        {
            bool was = KeptWorld.On;
            try
            {
                KeptWorld.On = true; KeptWorld.Reset(); var host = new FrozenHost(); var rest = SomeRest();
                var s = KeptWorld.For("seed 1"); var w = World(4, 60); for (int k = 0; k < w.Count; k += 2) s.MarkGone(w[k].Id, Layer, w[k].Kind, w[k].X, w[k].Y, w[k].Z, 1.0);
                s.Make(1, KeptId.Name("wood"), 5f, 1f, 5f, 0f, 2, 1.0);
                var full = WorldSave(host, rest, out _); int head = TodaysWrite(host, rest).Length; int rowsInFile = s.Count;
                var logs = new List<string>(); UnityEngine.Application.LogCallback on = (m, st, t) => { if (m.StartsWith("KEPT")) logs.Add(m); }; UnityEngine.Application.logMessageReceived += on;
                try
                {
                    // what the pages' own lists gave the store during the load stands in here as one row put in before each read
                    KeptRow Pages() { s.Clear(); return s.AddWaiting(Layer, KeptId.Name("cobble"), KeptState.Gone, 9f, float.NaN, 9f, 3.0); }
                    void Load(byte[] bytes, bool sectionRead, string when)
                    {
                        var fromPages = Pages(); logs.Clear(); int reads = KeptWorld.TailsRead; GE.Survival.One.OneSave.Rest got = null;
                        Assert.DoesNotThrow(() => got = WorldLoad(bytes, host, out _), when);
                        SameRest(rest, got, when);
                        Assert.AreEqual(1, logs.Count, when + ": one line in the log, got: " + string.Join(" | ", logs));
                        Assert.AreEqual(sectionRead ? 1 : 0, KeptWorld.TailsRead - reads, when);
                        if (sectionRead) Assert.AreEqual(rowsInFile, s.Count, when);
                        else { Assert.AreEqual(1, s.Count, when + ": the store keeps what the pages gave"); Assert.IsTrue(s.TryGet(fromPages.Id, out _), when); }
                    }
                    Load(full, true, "the whole save");
                    var old = new byte[head]; Array.Copy(full, old, head); Load(old, false, "today's save, no section");
                    // cut at EVERY byte of the section
                    for (int n = head + 1; n < full.Length; n++) { var cut = new byte[n]; Array.Copy(full, cut, n); Load(cut, false, $"cut after {n - head} of {full.Length - head} section bytes"); }
                    // a newer version of the section
                    var newer = (byte[])full.Clone(); newer[head + 4] = 2; Load(newer, false, "a newer section version");
                    // not a section at all, a wrong length, damaged rows (an id twice, a count that lies)
                    var junk = (byte[])full.Clone(); junk[head] ^= 0x55; Load(junk, false, "other bytes after the world");
                    var badLen = (byte[])full.Clone(); badLen[head + 11] = 0x80; Load(badLen, false, "a negative length");
                    var twice = new KeptStore(); twice.Make(1, 5, 0f, 0f, 0f, 0f, 1, 1.0); var one = Bytes(twice); // one row, then the same row again
                    int rowAt = 12 + 4 + 12 + 4, rowLen = one.Length - rowAt; var dbl = new byte[one.Length + rowLen]; Array.Copy(one, dbl, one.Length); Array.Copy(one, rowAt, dbl, one.Length, rowLen);
                    BitConverter.GetBytes(dbl.Length - 12).CopyTo(dbl, 8); BitConverter.GetBytes(2).CopyTo(dbl, rowAt - 4);
                    var sameIdTwice = new byte[head + dbl.Length]; Array.Copy(full, sameIdTwice, head); Array.Copy(dbl, 0, sameIdTwice, head, dbl.Length); Load(sameIdTwice, false, "an id twice");
                    var lie = (byte[])full.Clone(); BitConverter.GetBytes(int.MaxValue).CopyTo(lie, head + 12); Load(lie, false, "a counter count that lies");
                    // a refused window (another land) is today's refusal, and the section is not looked at
                    host.Refuse = true; logs.Clear(); Pages();
                    Assert.IsNull(WorldLoad(full, host, out string why)); Assert.AreEqual("refused", why); Assert.AreEqual(0, logs.Count); Assert.AreEqual(1, s.Count);
                }
                finally { UnityEngine.Application.logMessageReceived -= on; }
            }
            finally { KeptWorld.On = was; KeptWorld.Reset(); }
        }
    }
}
