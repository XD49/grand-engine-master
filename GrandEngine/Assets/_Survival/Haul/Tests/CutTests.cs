using GE.Survival.Core;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Haul.Tests
{
    // CUT-1: the axe at a lying trunk's side cuts it in two at the point nearest the body; an end in reach still takes a round off.
    public class CutTests
    {
        static GroundData Flat()
        {
            int n = 81; var g = new GroundData(new Vector2(-20f, -20f), n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { g.SetGenerated(i, j, 0f, 0.2f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, 0.1f); }
            return g;
        }
        static Trunk Lay(TrunkSettings s, GroundData g, float len, float r = 0.2f, float wet = 0.12f)
        {
            var t = Trunk.Make(new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, -len), r, s, wet); TrunkRules.Settle(s, g, ref t); return t;
        }

        // TRUNK9 Lead: the stance sweep: along the trunk, within 0.6 m of an end = a round off it, elsewhere cut in two right there
        [Test]
        public void TheStanceAlongTheTrunkPicksARoundOrACutInTwo()
        {
            var s = new TrunkSettings(); var g = Flat();
            foreach (float len in new[] { 1.0f, 2.1f, 3.0f, 6.3f })
            {
                var t0 = Lay(s, g, len); float L = t0.Length;
                for (float along = -0.5f; along <= L + 0.5f; along += 0.05f)
                    foreach (float side in new[] { 0.6f, 1.0f, 2.0f })
                    {
                        if (Mathf.Abs(along - s.endZoneM) < 0.01f || Mathf.Abs(along - (L - s.endZoneM)) < 0.01f) continue; // on the zone's line
                        var body = new Vector3(side, 0f, -along); var k = TrunkRules.CutKind(s, TrunkRules.AlongM(t0, body), L);
                        string at = $"{len} m piece, {along:0.00} m along, {side} m off";
                        if (along < s.endZoneM || along > L - s.endZoneM) { Assert.AreEqual(TrunkRules.Cut.Round, k, at + ": a round off the end"); continue; }
                        Assert.AreEqual(TrunkRules.Cut.InTwo, k, at + ": cut in two");
                        var t = t0; var o = TrunkRules.CutInTwo(s, ref t, TrunkRules.CutPointM(s, t0, body));
                        Assert.AreEqual(along, t.Length, 0.02f, at + ": cut where he stands");
                        Assert.GreaterOrEqual(t.Length, s.minPieceM); Assert.GreaterOrEqual(o.Length, s.minPieceM);
                    }
                Assert.AreEqual(len <= 2f * s.endZoneM, TrunkRules.TooShortToCutInTwo(s, len), $"{len} m: rounds only = {len <= 1.2f}");
            }
            var mid = Lay(s, g, 2.1f);
            Assert.AreEqual(TrunkRules.Cut.InTwo, TrunkRules.CutKind(s, TrunkRules.AlongM(mid, new Vector3(1f, 0f, -1.05f)), mid.Length), "2.1 m: two lengths from its middle");
        }

        [Test]
        public void TheCutIsAtThePointNearestTheBodyAndNoPieceIsShorterThanHalfAMetre()
        {
            var s = new TrunkSettings(); var g = Flat(); var t = Lay(s, g, 7f);
            Assert.AreEqual(2.5f, TrunkRules.CutPointM(s, t, new Vector3(0.9f, 0f, -2.5f)), 1e-4f, "beside 2.5 m from the head");
            Assert.AreEqual(s.minPieceM, TrunkRules.CutPointM(s, t, new Vector3(1f, 0f, 0.8f)), 1e-4f, "past the head: kept 0.5 m in");
            Assert.AreEqual(7f - s.minPieceM, TrunkRules.CutPointM(s, t, new Vector3(1f, 0f, -7.3f)), 1e-4f, "past the tail: kept 0.5 m in");
        }

        [Test]
        public void MassIsConservedAndBothPiecesAreTrunks()
        {
            var s = new TrunkSettings(); var g = Flat(); var t = Lay(s, g, 7f, 0.2f, 0.3f); float kg = t.Kg, len = t.Length;
            var o = TrunkRules.CutInTwo(s, ref t, 2.1f);
            Assert.AreEqual(kg, t.Kg + o.Kg, 1e-3f, "mass kept");
            Assert.AreEqual(2.1f, t.Length, 1e-4f); Assert.AreEqual(len - 2.1f, o.Length, 1e-4f);
            Assert.AreEqual(t.Tail, o.Head, "they meet at the cut");
            Assert.AreEqual(Trunk.Mass(2.1f, 0.2f, s.dryKgM3, 0.3f), t.Kg, 0.05f, "each piece weighs what its size and wetness say");
            Assert.AreEqual(t.Wet, o.Wet); Assert.AreEqual(t.Radius, o.Radius);
            Assert.IsFalse(t.Held || o.Held, "both lie");
            // a piece cut again keeps the sum: three trunks from one
            var o2 = TrunkRules.CutInTwo(s, ref o, 2.4f);
            Assert.AreEqual(kg, t.Kg + o.Kg + o2.Kg, 1e-3f);
        }

        // gate run: a fresh-cut 1.7 m piece crept off in its own groove on a gentle slope; lying still it stays put
        [Test]
        public void AShortPieceLyingInItsGrooveStaysPut()
        {
            var s = new TrunkSettings(); int n = 81; var g = new GroundData(new Vector2(-20f, -20f), n, n, 0.5f); float tan = Mathf.Tan(5f * Mathf.Deg2Rad);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { g.SetGenerated(i, j, (-20f + i * 0.5f) * tan, 0.35f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, 0.05f); }
            var t = Trunk.Make(new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -6f), 0.2f, s, 0.12f); TrunkRules.Settle(s, g, ref t);
            var snow = new TrunkSnow(g); var ts = new TrunkSnowSettings(); snow.Groove(ts, t, true); TrunkRules.Settle(s, g, ref t);
            var o = TrunkRules.CutInTwo(s, ref t, 3.5f); var o2 = TrunkRules.CutInTwo(s, ref o, 1.7f);
            foreach (var piece in new[] { t, o, o2 })
            {
                var q = piece; TrunkRules.Settle(s, g, ref q); var h0 = q.Head;
                for (int k = 0; k < 50 * 20; k++) TrunkRules.Step(s, g, ref q, new Vector3(15f, 0f, 15f), 0.02f);
                Assert.Less(Vector3.Distance(h0, q.Head), 0.01f, $"a {q.Length:0.0} m piece lying still stays put");
            }
        }

        // gate run: a piece left with 0.01 m/s (under the moving speed) crept on the flat for ever; static friction holds it
        [Test]
        public void ALeftOverCreepOnTheFlatStops()
        {
            var s = new TrunkSettings(); var g = Flat(); var t = Lay(s, g, 1.5f); t.Vel = new Vector2(0f, -0.01f); var h0 = t.Head;
            var r = TrunkRules.Step(s, g, ref t, new Vector3(15f, 0f, 15f), 0.02f);
            Assert.AreEqual(TrunkState.Still, r.State); Assert.AreEqual(Vector2.zero, t.Vel);
            for (int k = 0; k < 500; k++) TrunkRules.Step(s, g, ref t, new Vector3(15f, 0f, 15f), 0.02f);
            Assert.AreEqual(h0, t.Head);
        }

        // a short piece cut on a rise steeper than its friction slides down it (as any trunk would): only a real slope moves it
        [Test]
        public void AShortPieceOnARiseSteeperThanItsFrictionSlides()
        {
            var s = new TrunkSettings(); int n = 81; var g = new GroundData(new Vector2(-20f, -20f), n, n, 0.5f); float tan = Mathf.Tan(12f * Mathf.Deg2Rad);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { g.SetGenerated(i, j, (-20f + i * 0.5f) * tan, 0.1f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, 0.1f); }
            var t = Trunk.Make(new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -0.7f), 0.2f, s, 0.12f); TrunkRules.Settle(s, g, ref t); var h0 = t.Head;
            for (int k = 0; k < 100; k++) TrunkRules.Step(s, g, ref t, new Vector3(15f, 0f, 15f), 0.02f);
            Assert.Less(t.Head.x, h0.x - 0.2f, "it went down the fall line (-x)");
        }

        // TRUNK9: the hands box warns "it will slide here" by the same test Step uses for a still trunk: what it says happens
        [Test]
        public void WouldSlideSaysWhatTheStepDoes()
        {
            var s = new TrunkSettings();
            foreach (float deg in new[] { 0f, 4f, 9f, 12f, 16f })
            {
                int n = 81; var g = new GroundData(new Vector2(-20f, -20f), n, n, 0.5f); float tan = Mathf.Tan(deg * Mathf.Deg2Rad);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { g.SetGenerated(i, j, (-20f + i * 0.5f) * tan, 0.1f, GroundKind.FrozenSoil); g.SetGeneratedPacked(i, j, 0.1f); }
                var t = Trunk.Make(new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -0.7f), 0.2f, s, 0.12f); TrunkRules.Settle(s, g, ref t);
                bool says = TrunkRules.WouldSlide(s, g, t); var h0 = t.Head;
                for (int k = 0; k < 100; k++) TrunkRules.Step(s, g, ref t, new Vector3(15f, 0f, 15f), 0.02f);
                Assert.AreEqual(says, Vector3.Distance(h0, t.Head) > 0.05f, $"{deg} deg: the warning and the slide agree");
                if (deg == 0f) Assert.IsFalse(says); if (deg >= 12f) Assert.IsTrue(says, "past packed snow's friction it slides");
            }
        }

        // TRUNK9: the lengths the HUD names are the lengths the cut makes, to 0.1 m (from the same place)
        [Test]
        public void TheHudLengthsAreTheCut()
        {
            var s = new TrunkSettings(); var g = Flat();
            foreach (float along in new[] { 0.2f, 1.3f, 2.7f, 4.05f, 6.8f })
            {
                var t = Lay(s, g, 7f); var body = new Vector3(1.1f, 0f, -along);
                float m = TrunkRules.CutPointM(s, t, body); var hud = new Vector2(m, t.Length - m);
                var o = TrunkRules.CutInTwo(s, ref t, TrunkRules.CutPointM(s, t, body));
                Assert.AreEqual(hud.x, t.Length, 0.1f); Assert.AreEqual(hud.y, o.Length, 0.1f);
            }
        }

        [Test]
        public void TwoPiecesShareTheShelterCellsWhereTheyMeet()
        {
            var s = new TrunkSettings(); var g = Flat(); var f = new SnowField(g, 2, 20f); f.SetFocus(Vector3.zero);
            var a = Lay(s, g, 7f, 0.3f); var b = TrunkRules.CutInTwo(s, ref a, 3f); var ts = new TrunkSnowSettings();
            var sa = new TrunkSnow(g, f.WallAt); var sb = new TrunkSnow(g, f.WallAt);
            int Set() { int n = 0; foreach (var v in f.Drift.ObstacleTop) if (!float.IsNaN(v)) n++; return n; }
            for (int k = 0; k < 3; k++) { sa.Shelter(ts, f, a); sb.Shelter(ts, f, b); } // every frame, in this order
            int both = Set(); Assert.Greater(sa.ShelterCells, 3); Assert.Greater(sb.ShelterCells, 3);
            for (int k = 0; k < 3; k++) { sb.Shelter(ts, f, b); sa.Shelter(ts, f, a); } // and the other order
            Assert.AreEqual(both, Set(), "neither wipes the other's cells");
            Assert.GreaterOrEqual(both, Mathf.Max(sa.ShelterCells, sb.ShelterCells) + 2, "the union of both");
            sa.ClearShelter(f); sb.Shelter(ts, f, b); Assert.AreEqual(sb.ShelterCells, Set(), "one taken away: the other's cells stay, the cut cell too");
            sb.ClearShelter(f); Assert.AreEqual(0, Set());
        }
    }
}
