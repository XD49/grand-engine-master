using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-ROCKS-2 rule 3, the wind shield (Lead 12-29): a cobble upwind of the wood keeps some wind off it, by the cosine of its
    // bearing off straight upwind; none from the side or downwind; the ring joins the other shelter by the larger (in a wall's lee it adds
    // nothing); with fire.rocks off, or the row at 0, the shelter is as given to the last bit. The wood's wind eat follows.
    public class FireRocksShieldTests
    {
        static readonly Vector2 East = Vector2.right; // the wind blows to +x, so upwind is -x
        [SetUp] public void On() { FireRocks.On = true; FireRocks.SetNear(new Vector3[0]); FireWind.Source = _ => (East, 6f); }
        [TearDown] public void Off() { FireRocks.On = false; FireRocks.SetNear(new Vector3[0]); FireWind.Source = null; FireWind.HomeSource = null; FireRocks.S.shieldEach = 0.1f; }

        static float At(params Vector3[] rocks) => FireRocks.RingShelter(Vector2.zero, East, rocks);
        static List<Vector3> Round(int n, float m) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) l.Add(Quaternion.Euler(0f, 360f * i / n, 0f) * Vector3.forward * m); return l; }

        [Test]
        public void UpwindShieldsSideAndDownwindDoNot()
        {
            Assert.That(At(new Vector3(-1f, 0f, 0f)), Is.EqualTo(0.1f).Within(1e-6f), "straight upwind: shieldEach");
            Assert.That(At(new Vector3(-0.7071f, 0f, 0.7071f)), Is.EqualTo(0.0707f).Within(1e-4f), "45 degrees off: x the cosine");
            Assert.That(At(new Vector3(0f, 0f, 1f)), Is.EqualTo(0f).Within(1e-6f), "from the side: nothing");
            Assert.That(At(new Vector3(1f, 0f, 0f)), Is.EqualTo(0f), "downwind: nothing");
            Assert.That(At(new Vector3(-1.49f, 0f, 0f)), Is.GreaterThan(0f), "1.49 m upwind counts");
            Assert.That(At(new Vector3(-1.51f, 0f, 0f)), Is.EqualTo(0f), "1.51 m does not (the ring's reach)");
            Assert.That(At(new Vector3(-1f, 0.6f, 0f)), Is.EqualTo(0.1f).Within(1e-6f), "flat: a cobble higher counts as level");
        }

        [Test]
        public void AFullRingOfEightGivesAbout2Point4Shares()
        {
            float r = FireRocks.RingShelter(Vector2.zero, East, Round(8, 1f));
            Assert.That(r, Is.EqualTo(0.1f * (1f + 2f * Mathf.Cos(45f * Mathf.Deg2Rad))).Within(1e-4f), "eight round the fire at 1 m: the upwind three");
            float c = 0.1f * (1f + 2f * (Mathf.Cos(22.5f * Mathf.Deg2Rad) + Mathf.Cos(45f * Mathf.Deg2Rad) + Mathf.Cos(67.5f * Mathf.Deg2Rad)));
            Assert.That(FireRocks.RingShelter(Vector2.zero, East, Round(16, 1f)), Is.EqualTo(c).Within(1e-4f), "sixteen: the upwind seven");
            var row = new List<Vector3>(); for (int i = 0; i < 12; i++) row.Add(new Vector3(-0.3f - 0.1f * i, 0f, 0f));
            Assert.That(FireRocks.RingShelter(Vector2.zero, East, row), Is.EqualTo(0.1f * FireRocks.Most).Within(1e-4f), "twelve straight upwind: at most Most counted");
            FireRocks.S.shieldEach = 0f; Assert.That(FireRocks.RingShelter(Vector2.zero, East, Round(8, 1f)), Is.EqualTo(0f), "row at 0: no shield");
        }

        [Test]
        public void TheRingJoinsByTheLargerAndNotAtAllWithTheSwitchOff()
        {
            FireRocks.SetNear(Round(8, 1f)); float ring = FireRocks.RingShelter(Vector2.zero, East, Round(8, 1f));
            Assert.That(FireRocks.WithRing(0f, Vector2.zero), Is.EqualTo(ring).Within(1e-6f), "in the open: the ring");
            Assert.That(FireRocks.WithRing(0.8f, Vector2.zero), Is.EqualTo(0.8f), "in a wall's lee: the ring adds nothing");
            Assert.That(FireRocks.WithRing(0.1f, Vector2.zero), Is.EqualTo(ring).Within(1e-6f), "a little shelter: the larger");
            FireRocks.On = false;
            foreach (var sh in new[] { 0f, 0.1f, 0.8f }) Assert.That(FireRocks.WithRing(sh, Vector2.zero), Is.EqualTo(sh), "switch off: as given");
        }

        // the wood's own shelter call (GridWoodSnow.ShelterAt asks FireRocks.WithRing the same way)
        sealed class Open : IWoodSnow { public float SurfaceAt(Vector2 p) => 0f; public float Melt(Vector2 p, float r, float m) => 0f; public float ShelterAt(Vector2 p) => FireRocks.WithRing(0f, p); }

        float BurntInWind(bool ring, bool on)
        {
            var s = new WoodFireSettings { windEatPerMs = 0.1f }; var w = new WoodFire(s) { Snow = new Open() };
            var d = Vector3.forward * 0.25f; var at = Vector3.up * 0.06f; var log = w.MakeOf("log", 10f, 0.5f, 0.1f, at - d, at + d); w.Pieces.Add(log);
            for (int i = 0; i < log.S.Length; i++) { log.S[i].S = SegState.Burning; log.S[i].Heat = 1f; log.S[i].Charred = true; }
            FireRocks.SetNear(ring ? new List<Vector3> { new Vector3(-0.8f, 0f, 0f), new Vector3(-0.6f, 0f, 0.6f), new Vector3(-0.6f, 0f, -0.6f) } : new List<Vector3>());
            FireRocks.On = on; float kg0 = log.Kg; w.Step(0.1f, East, 6f); return kg0 - log.Kg;
        }
        [Test]
        public void InAWindTheRingSlowsTheEatAndOffNothingChanges()
        {
            float open = BurntInWind(false, true), ringed = BurntInWind(true, true), offRing = BurntInWind(true, false), offNone = BurntInWind(false, false);
            Assert.That(open, Is.GreaterThan(0f), "the log burns");
            Assert.That(ringed, Is.LessThan(open), "three cobbles upwind: less wood eaten by the wind");
            Assert.That(offRing, Is.EqualTo(offNone), "switch off: the cobbles change nothing");
            Assert.That(offNone, Is.EqualTo(open), "with no cobble the switch changes nothing");
        }

        // WIND-1: the shield reads the wind's way through the one call, at the spot, now: a turn of the wind moves which cobble shields
        [Test]
        public void TheShieldFollowsTheWindTheOneCallGivesAtThePlace()
        {
            FireRocks.SetNear(new[] { new Vector3(-1f, 0f, 0f) }); // one cobble west of the spot
            FireWind.Source = _ => (East, 6f); Assert.That(FireRocks.WithRing(0f, Vector2.zero), Is.EqualTo(0.1f).Within(1e-6f), "wind to the east: the west cobble is upwind");
            FireWind.Source = _ => (-East, 6f); Assert.That(FireRocks.WithRing(0f, Vector2.zero), Is.EqualTo(0f), "the wind turned round: it is downwind now");
            FireWind.Source = q => (q.x < 50f ? East : -East, 6f); // a wind that differs by place
            Assert.That(FireRocks.WithRing(0f, Vector2.zero), Is.EqualTo(0.1f).Within(1e-6f), "here the wind blows east");
            Assert.That(FireRocks.WithRing(0.3f, Vector2.zero), Is.EqualTo(0.3f), "a turn never takes away what walls give (the larger counts)");
            FireWind.Source = null; FireWind.World = null; var w = FireWind.At(Vector3.zero);
            Assert.That(w.toward, Is.EqualTo(Vector2.right)); Assert.That(w.ms, Is.EqualTo(0f), "no wind given: calm, blowing east");
        }

        // WIND-1 (home 12-29): the home wind comes through the same call; unset it answers as the live wind. The fire's words take the
        // ring by the home way; the live shield keeps the live way
        [Test]
        public void TheHomeWindComesThroughTheSameCallAndUnsetIsTheLiveOne()
        {
            FireRocks.SetNear(new[] { new Vector3(-1f, 0f, 0f) });
            FireWind.Source = _ => (-East, 3f); // a short turn-round, live
            Assert.That(FireWind.At(Vector3.zero, home: true), Is.EqualTo(FireWind.At(Vector3.zero)), "no home wind set: the same as the live one");
            Assert.That(FireRocks.WithRing(0f, Vector2.zero, home: true), Is.EqualTo(0f), "unset: the words take the live way too");
            FireWind.HomeSource = _ => (East, 6f);
            Assert.That(FireWind.At(Vector3.zero, home: true).ms, Is.EqualTo(6f)); Assert.That(FireWind.At(Vector3.zero).ms, Is.EqualTo(3f), "the live call keeps the live wind");
            Assert.That(FireRocks.WithRing(0f, Vector2.zero, home: true), Is.EqualTo(0.1f).Within(1e-6f), "the words: the home way, the west cobble upwind");
            Assert.That(FireRocks.WithRing(0f, Vector2.zero), Is.EqualTo(0f), "the live shield: the live way, turned round");
        }
    }
}
