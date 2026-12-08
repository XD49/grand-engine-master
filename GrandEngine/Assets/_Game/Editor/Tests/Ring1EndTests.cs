using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R8: the key part. Heater III needs a nameless part nothing in ring 1 gives; trying it ends the slice.
    public class Ring1EndTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en; int[] stock;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Ring1.OnForTest = 1; Craft.Reload(); Ring1Make.Reset(); Sack.Reset(); Ring1End.Reset(); Cmds.Reset(); Craft.Queue.Clear();
            stock = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); // 8 pockets: other tests leave stock
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = new Vector3(0, 0, -100);
        }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null; System.Array.Copy(stock, GameState.Stock, stock.Length);
            Ring1Make.Reset(); Sack.Reset(); Ring1End.Reset(); Cmds.Reset(); Craft.Queue.Clear(); FreshStatics.End(); Craft.Reload();
        }
        static int Index(string id) { for (int i = 0; i < Craft.Parts.Length; i++) if (Craft.Parts[i].id == id) return i; Assert.Fail("no recipe " + id); return -1; }
        static CmdResult Try(int i) => Cmds.Apply(new Cmd { kind = CmdKind.Craft, a = 0, b = i, dir = 1 });

        [Test]
        public void R8_TryingHeaterIII_WithEverythingElseInHand_EndsTheSlice()
        {
            int i = Index("heater_iii"); var r = Craft.Parts[i];
            Assert.IsTrue(Ring1End.NeedsKey(r), "heater III needs the key part");
            Assert.AreEqual("???", Ore.Name(OreType.KeyPart), "the part has no name");
            en.Add(OreType.HeaterII); for (int k = 0; k < 9; k++) en.Add(OreType.IronBar);
            Assert.IsTrue(r.On, "it shows in the FIELD tab once a material was held");
            Assert.IsFalse(Try(i).Ok); Assert.IsFalse(Ring1End.Reached, "9 of 10 iron bars: not yet");
            en.Add(OreType.IronBar);
            var res = Try(i);
            Assert.IsFalse(res.Ok, "it is still not made"); StringAssert.Contains("never seen", res.why);
            Assert.IsTrue(Ring1End.Reached, "everything else in hand: the slice ends"); Assert.IsTrue(Ring1End.CardOpen, "the end card is up");
            Assert.AreEqual(1, en.CountOf(OreType.HeaterII), "nothing taken"); Assert.AreEqual(10, en.CountOf(OreType.IronBar));
        }

        [Test]
        public void R8_TheKeyPart_CannotBeHadInRing1()
        {
            Assert.IsNull(Craft.ForItem(OreType.KeyPart), "no recipe makes it");
            foreach (var r in Craft.Builds) Assert.AreNotEqual(OreType.KeyPart, r.item);
            foreach (var p in OrePatches.All) Assert.AreNotEqual(OreType.KeyPart, p.type, "no field holds it");
            en.Add(OreType.HeaterII); for (int k = 0; k < 10; k++) en.Add(OreType.IronBar);
            Assert.IsFalse(Craft.Add(Craft.Parts[Index("heater_iii")]), "with everything else in hand it still cannot be made");
            Assert.AreEqual(0, en.CountOf(OreType.KeyPart));
        }
    }
}
