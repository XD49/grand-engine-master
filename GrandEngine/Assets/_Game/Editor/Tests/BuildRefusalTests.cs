using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 (PC1 shot of main 89750a12): a refused click showed no line 1 s later. A refusal is now its own message: Builder.Refuse
    // fires OnRefused with the reason, and RefusalLine (what the HUD draws, at the cursor or centre screen) holds it for at least 2 s.
    public class BuildRefusalTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Builder.RefusedAt = -9f; Builder.RefusedWhy = ""; }
        [TearDown] public void Down() { Grid.Clear(); Knobs.Reload(); Builder.RefusedAt = -9f; Builder.RefusedWhy = ""; FreshStatics.End(); }

        [Test]
        public void ATooFarClick_FiresTheReason_AndTheLineHoldsTwoSeconds()
        {
            // the real check: a belt 40 tiles from the player is refused with "Too far"
            var far = new Vector2Int(40, 0);
            int was = GameState.Stock[(int)BKind.Belt];
            GameState.Stock[(int)BKind.Belt] = 5;
            string why;
            try { why = Builder.Check(BKind.Belt, far, null, Vector3.zero, 0, null); }
            finally { GameState.Stock[(int)BKind.Belt] = was; }
            Assert.AreEqual(Tune.TooFar, why); // PF-3: the short line

            string heard = null; int n0 = Builder.RefusedN;
            System.Action<string> on = s => heard = s;
            Builder.OnRefused += on;
            try { Builder.Refuse(why); }
            finally { Builder.OnRefused -= on; }
            Assert.AreEqual(why, heard, "OnRefused fires with the reason");
            Assert.AreEqual(n0 + 1, Builder.RefusedN);

            float t0 = Builder.RefusedAt;
            Assert.GreaterOrEqual(Builder.RefusedShowS, 2f);
            Assert.AreEqual(why, Builder.RefusalLine(t0), "shown at once");
            Assert.AreEqual(why, Builder.RefusalLine(t0 + 1f), "still shown 1 s later (the PC1 shot)");
            Assert.AreEqual(why, Builder.RefusalLine(t0 + 1.99f), "still shown at 2 s");
            Assert.IsNull(Builder.RefusalLine(t0 + Builder.RefusedShowS + 0.01f), "gone after the hold");

            Knobs.Set("build_refused_show_s", 0.5f);
            Assert.AreEqual(why, Builder.RefusalLine(t0 + 1.9f), "the knob can not take it under 2 s");
        }
    }
}
