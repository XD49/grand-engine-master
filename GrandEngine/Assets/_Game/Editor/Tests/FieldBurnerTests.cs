using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R5: the field burner (mechanics sheet section 6).
    public class FieldBurnerTests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(40, -90);

        [SetUp] public void Up() { Grid.Clear(); FreshStatics.Begin(); Ring1.OnForTest = 1; Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Grid.Clear(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Knobs.Reload(); FreshStatics.End();
        }
        static void Run(FieldBurner b, float secs, float dt = 0.5f) { int n = Mathf.RoundToInt(secs / dt); for (int i = 0; i < n; i++) if (!b.asleep) b.Tick(dt); }
        static Vector3 W(Vector2Int t, float dx) => Grid.ToWorld(t) + new Vector3(dx, 0f, 0f);

        [Test]
        public void R5_SetDownFeedCoal_WarmsEightMetresInTheSharedField_HeatNumberOnThePoint()
        {
            Knobs.Set("ring1_place_as_building", 0); // PLAY-2: this checks the old N set-down (knob 0)
            en = Engineer.Make(W(T, 6f)); Engineer.I = en;
            Assert.IsNull(FieldBurner.Press(en, T), "no burner item: nothing");
            en.Add(OreType.FieldBurner);
            var b = FieldBurner.Press(en, T);
            Assert.IsNotNull(b); Assert.AreSame(b, Grid.At(T), "it is a building on the grid"); Assert.AreEqual(0, en.CountOf(OreType.FieldBurner));
            Run(b, 1f);
            Assert.IsFalse(b.Lit); Assert.IsFalse(Heat.WarmAt(W(T, 3f)), "no coal: no heat");

            for (int i = 0; i < 8; i++) en.Add(OreType.Coal);
            FieldBurner.StepSack(en, 1f); Assert.AreEqual(0, b.Coal, "too far to feed");
            en.transform.position = W(T, 1.5f);
            for (int i = 0; i < 20; i++) FieldBurner.StepSack(en, 0.5f);
            Assert.AreEqual(FieldBurner.FuelCap, b.Coal + 0, "fed up to the cap"); Assert.AreEqual(8 - FieldBurner.FuelCap, en.CountOf(OreType.Coal), "the rest stays in the sack");
            Assert.IsFalse(b.CanTake(OreType.Iron, T + Vector2Int.up), "coal only");

            b.Wake(); Run(b, 1f);
            Assert.IsTrue(b.Lit);
            Assert.IsTrue(Heat.WarmAt(W(T, 7.5f)), "warm 7.5 m out"); Assert.IsFalse(Heat.WarmAt(W(T, 9f)), "cold 9 m out");
            var p = Heat.Points.Find(x => x.name == FieldBurner.PointNameC);
            Assert.AreEqual(Knobs.Get("ring1_burner_heat", 10f), p.heat, "the heat number sits on the point in the field");
            Assert.AreEqual(1, Heat.Points.FindAll(x => x.name == FieldBurner.PointNameC).Count, "one point, not one per tick");
        }

        [Test]
        public void R5_OneCoalPerTwoMinutes_SwitchOff_EmptyGoesCold()
        {
            en = Engineer.Make(W(T, 1.5f)); Engineer.I = en;
            var b = FieldBurner.Make(T);
            b.Take(OreType.Coal, T); b.Take(OreType.Coal, T);
            Run(b, 1f); Assert.IsTrue(b.Lit); Assert.AreEqual(1, b.Coal, "one coal burning, one waiting");
            Run(b, 118f); Assert.AreEqual(1, b.Coal, "under 2 min: still the first coal");
            Run(b, 2f); Assert.AreEqual(0, b.Coal, "2 min: the second coal goes in");

            Assert.AreSame(b, FieldBurner.Press(en, T + Vector2Int.right * 5), "N next to it switches it");
            Assert.IsFalse(b.on); Run(b, 1f); Assert.IsFalse(b.Lit); Assert.IsFalse(Heat.WarmAt(W(T, 3f)), "off: no heat");
            float left = b.burnLeft; Run(b, 30f); Assert.AreEqual(left, b.burnLeft, 1e-3f, "off: it burns nothing");
            FieldBurner.Press(en, T); Run(b, 1f); Assert.IsTrue(b.Lit, "on again");

            Run(b, 125f); Assert.IsFalse(b.Lit, "empty"); Assert.IsFalse(Heat.WarmAt(W(T, 3f)), "empty: no heat");
            b.Take(OreType.Coal, T); b.Wake(); Run(b, 1f); Assert.IsFalse(b.Lit, "R14: a coal alone does not relight a burnt-out burner");
            Cmds.Send(new Cmd { kind = CmdKind.Relight, id = b.id }); Cmds.ApplyAll(); Assert.IsTrue(b.Lit, "R14: the held E (Relight) lights it again");
            b.Wreck(); Assert.IsFalse(Heat.WarmAt(W(T, 3f)), "wrecked: no heat");
        }
    }
}
