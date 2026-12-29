using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // ASH-1: the piles as numbers, and the fire's one line to them
    public class AshPilesTests
    {
        [TearDown] public void Off() => AshOut.Hook = null;

        [Test]
        public void TwoFires80CmApartLeaveOnePileAndTwoFar_LeaveTwo()
        {
            foreach (var (gap, want) in new[] { (0.8f, 1), (3.5f, 2) })
            {
                var b = new AshBook();
                foreach (float x in new[] { 0f, gap })
                    for (int k = 0; k < 12; k++)
                        b.Add(new Vector2(x + Mathf.Sin(k * 2.4f) * 0.4f, Mathf.Cos(k * 2.4f) * 0.4f), 0.3f, 1f);
                Assert.AreEqual(want, b.Piles.Count, $"fires {gap} m apart");
                float kg = 0f;
                foreach (var p in b.Piles) kg += p.Kg;
                Assert.AreEqual(7.2f, kg, 1e-3f, "no ash lost in joining");
            }
        }

        [Test]
        public void ItGrowsWithTheWoodAndStops()
        {
            var s = new AshSettings();
            Assert.Less(AshBook.RadiusM(0.1f, s), AshBook.RadiusM(3f, s));
            Assert.Less(AshBook.RadiusM(3f, s), AshBook.RadiusM(12f, s));
            Assert.AreEqual(s.mostM, AshBook.RadiusM(500f, s), 1e-5f);
        }

        [Test]
        public void APageKeepsItsPilesAndOnlyIts()
        {
            var b = new AshBook();
            b.Add(new Vector2(5010f, -4990f), 2f, 1f);
            b.Add(new Vector2(5200f, -4990f), 3f, 1f);
            var page = new Rect(5000f, -5000f, 64f, 64f);
            var copy = b.Encode(page, false);
            Assert.AreEqual(2, b.Piles.Count, "a save copies");
            CollectionAssert.AreEqual(copy, b.Encode(page, true));
            Assert.AreEqual(1, b.Piles.Count, "a page that leaves takes its pile");
            b.Decode(copy, page.min);
            Assert.AreEqual(2, b.Piles.Count);
            Assert.AreEqual(new Vector2(5010f, -4990f), b.Piles[1].At);
            Assert.AreEqual(2f, b.Piles[1].Kg);
        }

        // the same fire with and without a listener: every number the same, bit for bit
        [Test]
        public void ListeningChangesNothingInTheFire()
        {
            float told = 0f;
            var a = Burn(null, out int sa);
            var b = Burn((w, p, g) => told += g.Kg, out int sb);
            Assert.AreEqual(a, b);
            Assert.AreEqual(sa, sb);
            Assert.Greater(told, 0f, "the weight is read before it is set to 0");
        }

        static string Burn(System.Action<WoodFire, WoodPiece, WoodSeg> hook, out int steps)
        {
            AshOut.Hook = hook;
            var w = new WoodFire(new WoodFireSettings { throwP = 0f });
            for (int k = 0; k < 5; k++)
            {
                var at = new Vector3(0f, 0.03f + 0.025f * (k / 3), 0.03f * (k % 3));
                var p = w.MakeOf("stick", 2f, 0.7f, 0f, at, at + Vector3.right * 0.7f);
                for (int i = 0; i < p.S.Length; i++)
                {
                    p.S[i].S = SegState.Burning;
                    p.S[i].Heat = 1f;
                }
                if (!w.Pieces.Contains(p)) w.Pieces.Add(p);
            }
            var o = new System.Text.StringBuilder();
            for (steps = 0; steps < 60000 && w.Pieces.Count > 0; steps++)
            {
                w.Step(0.1f, Vector2.right, 0f);
                if (steps % 50 != 0) continue;
                foreach (var p in w.Pieces)
                    foreach (var g in p.S) o.Append((int)g.S).Append(g.Kg.ToString("R")).Append(g.Heat.ToString("R")).Append(' ');
            }
            return o.ToString();
        }
    }
}
