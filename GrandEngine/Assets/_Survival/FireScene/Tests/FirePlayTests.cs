using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-PLAY-1 (director's play on 74bda288): take pieces back out of side fires, side fires join, X is aimed, reach grows with the fire
    public class FirePlayTests
    {
        static FireSceneSettings S() => ScriptableObject.CreateInstance<FireSceneSettings>();

        // 1. take pieces back
        [Test]
        public void FTapTakesTheHeaviestPieceTheHandsCanTakeOutOfASideFire()
        {
            var s = S();
            var pieces = new List<FuelPiece> { FuelPiece.Wood(0.05f, 0.4f, 0f), FuelPiece.Wood(2f, 8f, 0f), FuelPiece.Wood(15f, 40f, 0f) };
            Assert.AreEqual(2, FireRig.SidePiece(s, pieces, 0, false), "empty hands: the big round");
            Assert.AreEqual(1, FireRig.SidePiece(s, pieces, 1, false), "a log in the hands: the big round needs empty hands, the log comes");
            Assert.AreEqual(-1, FireRig.SidePiece(s, pieces, s.handsHold, false), "hands full: nothing");
            Assert.AreEqual(-1, FireRig.SidePiece(s, pieces, 1, true), "a big round held: nothing");
            Assert.AreEqual("twig", FireRig.KindOf(s, pieces[0])); Assert.AreEqual("log", FireRig.KindOf(s, pieces[1])); Assert.AreEqual("round", FireRig.KindOf(s, pieces[2]));
            Assert.AreEqual("branch", FireRig.KindOf(s, FuelPiece.Wood(0.4f, 2.5f, 0f))); Assert.AreEqual("round", FireRig.KindOf(s, FuelPiece.Wood(1.1f, 11f, 0f)), "a pole round");
        }

        [Test]
        public void ABrandGoesIntoTheFireStillLitAndAPlainAddWouldPutItOut()
        {
            var s = new BurnSettings(); var calm = new FireWeather(0f);
            var brand = FuelPiece.Wood(0.05f, 0.4f, 0f); brand.Lit = true; brand.LitS = 100f; brand.Charred = true; // a twig burning for a while
            var dead = new Burn(Vector2.zero); dead.AddKeepLit(s, brand); dead.Add(FuelPiece.Wood(0.05f, 0.4f, 0f)); dead.Add(FuelPiece.Wood(0.05f, 0.4f, 0f));
            Assert.IsTrue(dead.Pieces[0].Lit, "still lit in the fire place"); Assert.GreaterOrEqual(dead.Kw, s.matchKw, "it gives at least a match's output");
            for (int k = 0; k < 20; k++) dead.Step(s, 0.1f, calm);
            Assert.IsTrue(dead.Alive, "a dead fire place with a brand and two twigs comes alive"); Assert.Greater(dead.BurnedKg, 0f);
            var plain = new Burn(Vector2.zero); plain.Add(brand); Assert.IsFalse(plain.Pieces[0].Lit, "Add (a piece from the ground) is unlit");
            var big = new Burn(Vector2.zero) { Kw = 12f }; var log = FuelPiece.Wood(2f, 8f, 0f); log.Lit = true; log.LitS = 300f; big.AddKeepLit(s, log);
            big.Step(s, 0.5f, calm); Assert.IsTrue(big.Pieces[0].Lit, "a burning log into a steady fire stays lit");
        }

        [Test]
        public void ABurnedOutSideFireLeavesItsPiecesUnlitAndCharred()
        {
            var b = new Burn(Vector2.zero); var p = FuelPiece.Wood(2f, 8f, 0f); p.Lit = true; p.Warm = 5f; b.Pieces.Add(p); b.Add(FuelPiece.Wood(0.4f, 2.5f, 0.5f));
            b.Step(new BurnSettings(), 0.01f, new FireWeather(0f));
            Assert.IsTrue(b.Pieces[0].Charred, "a piece that burned is charred");
            var left = FireRig.LeftOnGround(b);
            Assert.AreEqual(2, left.Count); Assert.AreEqual(0, b.Pieces.Count, "the fire keeps nothing (it goes, no plate)");
            foreach (var q in left) { Assert.IsFalse(q.Lit); Assert.AreEqual(0f, q.Warm); }
            Assert.IsTrue(left[0].Charred); Assert.IsFalse(left[1].Charred, "the damp branch never burned: not charred");
        }

        // 2. side fires join
        [Test]
        public void ASideFireJoinsWhenItsEdgeTouchesTheFirePlace()
        {
            var s = new BurnSettings();
            var side = new Burn(new Vector2(0.9f, 0f)) { Kw = 1f, CoalsKg = 0.02f }; var tw = FuelPiece.Wood(0.05f, 0.4f, 0f); tw.Lit = true; side.Pieces.Add(tw);
            var steady = new Burn(Vector2.zero) { Kw = 10f }; var bigF = new Burn(Vector2.zero) { Kw = 25f };
            Assert.IsFalse(FireRig.Touches(side.At, FireRig.EdgeR(s, side, false), steady.At, FireRig.EdgeR(s, steady, true)), "0.9 m off a steady fire (edges 0.15 + 0.5): apart");
            Assert.IsTrue(FireRig.Touches(side.At, FireRig.EdgeR(s, side, false), bigF.At, FireRig.EdgeR(s, bigF, true)), "the fire grows big (flame 0.75 m): they touch");
            float coals = bigF.CoalsKg + side.CoalsKg, kw = bigF.Kw + side.Kw;
            FireRig.Join(s, bigF, side);
            Assert.AreEqual(1, bigF.Pieces.Count); Assert.IsTrue(bigF.Pieces[0].Lit, "the burning twig moved over still burning");
            Assert.AreEqual(0, side.Pieces.Count); Assert.AreEqual(coals, bigF.CoalsKg, 1e-5f); Assert.AreEqual(kw, bigF.Kw, 1e-5f);
        }

        // 3. X is aimed
        static FireRig.FeedCand C(float dist, bool burning, float offDeg, float reach = 2f, float radiusDeg = 10f) => new FireRig.FeedCand(dist, reach, burning, offDeg, radiusDeg);

        [Test]
        public void XFeedsTheFireUnderTheCrosshairThenTheBurningOneThenTheNearest()
        {
            Assert.AreEqual(1, FireRig.PickFeed(new[] { C(0.8f, true, 60f), C(1.6f, false, 3f) }, out int n), "looked at: the unlit far one");
            Assert.AreEqual(2, n, "two in reach: the hands box names it");
            Assert.AreEqual(1, FireRig.PickFeed(new[] { C(0.8f, false, 60f), C(1.6f, true, 50f) }, out _), "none looked at: the burning one before a nearer unlit one");
            Assert.AreEqual(0, FireRig.PickFeed(new[] { C(0.8f, true, 60f), C(1.6f, true, 50f) }, out _), "both burning: the nearest");
            Assert.AreEqual(0, FireRig.PickFeed(new[] { C(1.5f, false, 60f), C(2.5f, true, 0f) }, out n), "the one looked at is out of reach: the one in reach"); Assert.AreEqual(1, n);
            Assert.AreEqual(-1, FireRig.PickFeed(new[] { C(3f, true, 0f) }, out n)); Assert.AreEqual(0, n);
            Assert.AreEqual(0, FireRig.PickFeed(new[] { C(1f, false, 12f), C(1.2f, true, 30f) }, out _), "within its edge + 4 deg slack counts as looked at");
        }

        // the real-keys run: back from a side fire with a brand, facing a Big fire 1.8 m off, X went into the ember side fire behind
        [Test]
        public void ABigFireInFrontIsLookedAtOnItsFlameAndEmbersBehindDoNotCountAsBurning()
        {
            var eye = new Vector3(0.4f, 2.2f, -3.2f); var fwd = Quaternion.Euler(12f, 0f, 0f) * Vector3.forward; // the default 12 deg pitch, the fire 1.8 m ahead of the body
            float onFlame = FireRig.OffFlameDeg(eye, fwd, Vector3.zero, 2f, out float d1), onBase = FireRig.OffFlameDeg(eye, fwd, Vector3.zero, 0f, out _);
            Assert.Less(onFlame, 8f, $"a 2 m flame: the crosshair is on it ({onFlame:0} deg off)"); Assert.Greater(onBase, onFlame, "embers only: lower, further off the crosshair");
            Assert.Less(onFlame, Mathf.Atan2(1f, d1) * Mathf.Rad2Deg + FireRig.OnTreeSlackDeg, "within its edge: looked at");
            var behind = FireRig.OffFlameDeg(eye, fwd, new Vector3(0f, 0f, -4.5f), 0f, out _); Assert.Greater(behind, 90f, "a side fire behind the body is not looked at");
            Assert.AreEqual(0, FireRig.PickFeed(new[] { C(1.8f, true, 30f), C(0.6f, false, 150f) }, out _), "none looked at: the Big fire, not the nearer bed of embers");
        }

        // the director 12-11: "I want that fire to go out in 30 seconds, and a burning round is too hot"
        [Test]
        public void ABrandGoesOutAfterThirtySecondsInTheHandsAndABurningRoundIsTooHotToTake()
        {
            var s = new BurnSettings(); var fs = S(); var msg = "";
            foreach (var (name, kg, cm) in new[] { ("twig", 0.05f, 0.4f), ("branch", 0.4f, 2.5f), ("log", 2f, 8f) })
            {
                foreach (var wind in new[] { 0f, 3f, 6f })
                {
                    var p = FuelPiece.Wood(kg, cm, 0.1f); p.Lit = true; p.Charred = true; var b = FireRig.NewBrand(s, p, Vector2.zero);
                    float held = 0f; int end = 0; float kg0 = b.Pieces[0].Kg;
                    while (end == 0 && held < 120f) end = FireRig.BrandStep(s, b, ref held, 0.1f, new FireWeather(wind, fs.brandShelter), fs.brandMaxS);
                    Assert.LessOrEqual(held, fs.brandMaxS + 0.11f, $"{name} wind {wind}: never longer than 30 s in the hands");
                    if (end == 1) { Assert.IsFalse(b.Pieces[0].Lit, "out"); Assert.IsTrue(b.Pieces[0].Charred, "a charred piece in the hands"); Assert.Less(b.Pieces[0].Kg, kg0, "it keeps the wood it lost"); }
                    msg += $"{name} wind {wind}: {(end == 1 ? "out" : "burned away")} at {held:0} s; ";
                    var p48 = FuelPiece.Wood(kg, cm, 0.1f); p48.Lit = true; var b48 = FireRig.NewBrand(new BurnSettings { burnClock = 48f }, p48, Vector2.zero); float h48 = 0f; int e48 = 0;
                    while (e48 == 0 && h48 < 120f) e48 = FireRig.BrandStep(new BurnSettings { burnClock = 48f }, b48, ref h48, 0.1f, new FireWeather(wind, fs.brandShelter), fs.brandMaxS);
                    if (e48 == 1) Assert.GreaterOrEqual(h48, fs.brandMaxS - 0.11f, $"FIRE-PLAY-3: a {name} in {wind} m/s on the game clock burns the full 30 s in the hands, not out at once");
                }
            }
            TestContext.WriteLine(msg); Debug.Log("BRAND " + msg);
            var round = FuelPiece.Wood(15f, 40f, 0f); round.Lit = true; var log = FuelPiece.Wood(2f, 8f, 0f);
            Assert.IsTrue(FireRig.TooHot(fs, round)); Assert.IsFalse(FireRig.TooHot(fs, log));
            Assert.AreEqual(1, FireRig.SidePiece(fs, new List<FuelPiece> { round, log }, 0, false), "F tap passes over the burning round");
            Assert.AreEqual(-1, FireRig.SidePiece(fs, new List<FuelPiece> { round }, 0, false), "a side fire with only a burning round: nothing to take");
        }

        // FIRE-PLAY-1b, the director's loop ("it burns, turns to charcoal, turns to a stick, and repeats"): a twig, a branch and a log
        // laid at 0.8, 1.5 and 2.5 m from a steady 45 kW fire, calm and in a 5 m/s wind, by the world's spread + side-fire rules:
        // each catches at most once and ends burned up, still burning, or as one charred piece
        [Test]
        public void APieceBesideTheFireCatchesAtMostOnceAndNeverFlipsBackAndForth()
        {
            var s = new BurnSettings(); const float mainKw = 45f, tick = 0.5f; var msg = "";
            foreach (var wind in new[] { 0f, 5f })
            foreach (var (name, kg, cm) in new[] { ("twig", 0.05f, 0.4f), ("branch", 0.4f, 2.5f), ("log", 2f, 8f) })
            foreach (var d in new[] { 0.8f, 1.5f, 2.5f })
            {
                var piece = FuelPiece.Wood(kg, cm, 0.05f); Burn side = null; bool intoMain = false; int catches = 0, changes = 0; string state = "ground";
                for (float t = 0f; t < 900f && !intoMain; t += tick)
                {
                    if (side == null)
                    {
                        float near = Spread.HeldKw(s, Spread.Reaching(s, mainKw, d), wind);
                        if (Spread.CatchesFrom(s, near, piece))
                        {
                            catches++; changes++;
                            if (d <= s.baseRadius + 0.3f) { intoMain = true; state = "into the fire"; break; }
                            side = new Burn(Vector2.right * d); side.Add(piece); var q = side.Pieces[0]; q.Lit = true; side.Pieces[0] = q; side.Kw = s.matchKw; state = "fire";
                        }
                    }
                    else
                    {
                        side.NearKw = Spread.HeldKw(s, Spread.Reaching(s, mainKw, d), wind); side.Step(s, tick, new FireWeather(wind));
                        if (!side.Alive)
                        {
                            changes++; var left = FireRig.LeftOnGround(side); side = null;
                            if (left.Count == 0) { state = "burned up"; break; }
                            Assert.AreEqual(1, left.Count); piece = left[0]; Assert.IsTrue(piece.Charred, "back on the ground: charred"); state = "charred";
                        }
                    }
                }
                Assert.LessOrEqual(catches, 1, $"{name} at {d} m, wind {wind}: caught {catches} times ({state})");
                Assert.LessOrEqual(changes, 2, $"{name} at {d} m, wind {wind}: {changes} changes");
                msg += $"{name} {d} m wind {wind}: {catches} catch, {state}{(side != null ? $" [{side.Pieces.Count} pcs {(side.Pieces.Count > 0 ? side.Pieces[0].Kg : 0f):0.000} kg lit {side.LitCount} kw {side.Kw:0.00} coals {side.CoalsKg:0.000} {side.Size}]" : "")}; ";
            }
            TestContext.WriteLine(msg); Debug.Log("LOOP " + msg);
        }

        // 4. reach grows with the fire, the hurt does not reach the feeder
        [Test]
        public void FeedReachGrowsWithTheFireAndStaysClearOfTheFlame()
        {
            var s = S(); var b = s.burn;
            float R(float kw) => FireRig.FeedReachM(s.fireReachM, s.feedReachPerSqrtKw, s.feedReachMaxM, b.smallKw, kw);
            Assert.AreEqual(s.fireReachM, R(0f), 1e-4f, "embers: the old reach"); Assert.AreEqual(s.fireReachM, R(b.smallKw), 1e-4f, "Small: the old reach");
            Assert.Greater(R(b.steadyKw), R(b.smallKw)); Assert.Greater(R(b.bigKw), R(b.steadyKw));
            Assert.That(R(b.bigKw), Is.InRange(3.5f, 4f), "a Big fire: about 3.5-4 m");
            Assert.AreEqual(s.feedReachMaxM, R(400f), 1e-4f, "never past the cap");
            foreach (var kw in new[] { 3f, 10f, 22f, 40f })
            {
                var f = new Burn(Vector2.zero) { Kw = kw, CoalsKg = 1f };
                Assert.Less(f.HurtRadius(b) + 1f, R(kw), $"{kw} kW: feeding from the reach is a metre clear of what burns (hurt radius {f.HurtRadius(b):0.00} m)");
            }
        }
    }
}
