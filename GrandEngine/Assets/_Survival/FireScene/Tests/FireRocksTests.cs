using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-ROCKS-1 (home's ORDER 8): the count at 0, 1, 8 and 9 cobbles and at the edge of the reach; the burn slowed by exactly the
    // count's share and by nothing with the switch off; a log going down a slope stops against a cobble in its way. fire.log_turn stays off.
    public class FireRocksTests
    {
        static readonly Vector3 CobbleSize = new Vector3(0.18f, 0.11f, 0.15f); // ItemTable 'cobble'
        Scene scene; WoodFire w; WoodBodies bodies;
        [SetUp] public void Make() { Assert.That(WoodBodies.LogTurnOn, Is.False, "fire.log_turn must stay off"); FireRocks.On = true; FireRocks.SetNear(new Vector3[0]); w = new WoodFire(null); }
        [TearDown] public void End() { FireRocks.On = false; FireRocks.SetNear(new Vector3[0]); WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }

        WoodPiece Log(Vector3 at, float cm = 10f, float len = 0.5f) { var d = Vector3.forward * len * 0.5f; var p = w.MakeOf("log", cm, len, 0.1f, at - d, at + d); w.Pieces.Add(p); return p; }
        static List<Vector3> Round(int n, float m) { var l = new List<Vector3>(); for (int i = 0; i < n; i++) l.Add(Quaternion.Euler(0f, 360f * i / Mathf.Max(1, n), 0f) * Vector3.forward * m); return l; }

        [Test]
        public void TheCountAt0_1_8And9Cobbles([Values(0, 1, 8, 9)] int n)
        {
            int c = FireRocks.Count(Vector3.zero, Round(n, 1.0f)); int want = Mathf.Min(n, 8);
            Assert.That(c, Is.EqualTo(want), $"{n} cobbles within reach");
            Assert.That(FireRocks.Lasts(c), Is.EqualTo(1f + 0.05f * want).Within(1e-6f), "+5 % burn time per cobble, at most 8");
        }

        [Test]
        public void JustInsideAndJustOutsideTheReach()
        {
            Assert.That(FireRocks.Count(Vector3.zero, new[] { Vector3.right * 1.49f }), Is.EqualTo(1), "1.49 m counts");
            Assert.That(FireRocks.Count(Vector3.zero, new[] { Vector3.right * 1.51f }), Is.EqualTo(0), "1.51 m does not");
            Assert.That(FireRocks.Count(Vector3.zero, new[] { new Vector3(1.2f, 0.8f, 0f) }), Is.EqualTo(1), "flat: a cobble lower or higher counts by its flat distance");
        }

        // one model step of a burning log with 4 cobbles round it: switch on, it burns away 1.2 times slower; switch off, bit for bit as with no hook
        float BurntInOneStep(bool hook, bool on)
        {
            w = new WoodFire(null); var log = Log(Vector3.up * 0.06f); FireRocks.SetNear(Round(4, 0.8f));
            for (int i = 0; i < log.S.Length; i++) { log.S[i].S = SegState.Burning; log.S[i].Heat = 1f; log.S[i].Charred = true; }
            if (hook) FireRocks.Hook(w); FireRocks.On = on;
            float kg0 = log.Kg; w.Step(0.1f, Vector2.zero, 0f); return kg0 - log.Kg;
        }
        [Test]
        public void TheBurnSlowsByTheCountAndNotAtAllWithTheSwitchOff()
        {
            float none = BurntInOneStep(false, false), off = BurntInOneStep(true, false), on = BurntInOneStep(true, true);
            Assert.That(none, Is.GreaterThan(0f), "the log burns");
            Assert.That(off, Is.EqualTo(none), "switch off: the same to the last bit");
            Assert.That(on, Is.EqualTo(none / 1.2f).Within(none * 0.01f), "4 cobbles: 1.2 times slower (within 1 %: float rounding only. One 0.1 s step burns about 0.08 g off a log of about 2 kg, so the kilos before minus after keep only 3 to 4 digits; the burn itself is divided by exactly 1.2)");
            var f = FireRocks.Away(w.Pieces); Assert.That(f[0], Is.EqualTo(1.2f).Within(1e-6f), "away: the piece keeps the count it last had");
            FireRocks.On = false; Assert.That(FireRocks.Away(w.Pieces), Is.Null, "switch off: nothing away either");
        }

        // a log laid across a slope goes down it; with a cobble below it in its way, it stops at the cobble
        float LogGoesDown(float deg, bool withCobble, out float cobbleX)
        {
            float k = Mathf.Tan(deg * Mathf.Deg2Rad); System.Func<float, float, float> hill = (x, z) => -k * x; // downhill is +x
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, hill, () => null);
            cobbleX = 0.45f; var stones = new List<FireRocks.Stone>();
            if (withCobble) stones.Add(new FireRocks.Stone { At = new Vector3(cobbleX, hill(cobbleX, 0f), 0f), Yaw = 0f, Size = CobbleSize });
            bodies.SetStones(stones);
            var d = Vector3.forward * 0.5f; var at = new Vector3(0f, 0.1f / Mathf.Cos(deg * Mathf.Deg2Rad) + WoodBodies.DropM, 0f);
            var log = w.MakeOf("log", 20f, 1f, 0.1f, at - d, at + d); w.Pieces.Add(log); bodies.Sync(); bodies.Put(log, true);
            float x0 = log.Mid.x;
            for (float t = 0f; t < 12f; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) break; }
            float gone = log.Mid.x - x0; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
            return gone;
        }
        // the log starts to roll between 20 and 22.5 degrees (swept 29 Dec: 4 cm at 20, 77 cm at 22.5, 96 cm at 25, 136 cm at 35); so the proof uses 25 and 35
        [Test]
        public void ALogGoingDownASlopeStopsAtACobble([Values(25f, 35f)] float deg)
        {
            float free = LogGoesDown(deg, false, out _), stopped = LogGoesDown(deg, true, out float cx);
            Debug.Log($"FIRE-ROCKS slope {deg} deg: the log went {free * 100f:0} cm alone, {stopped * 100f:0} cm with a cobble {cx * 100f:0} cm below");
            Assert.That(free, Is.GreaterThan(cx + 0.3f), "alone, the log goes on past where the cobble would be");
            Assert.That(stopped, Is.LessThan(cx), "with the cobble, it stops before the cobble's middle");
        }
        // at 20 degrees the log does not roll at all: it stays put alone and with the cobble, so the cobble changes nothing there
        [Test]
        public void At20DegreesTheLogStaysPutWithAndWithoutACobble()
        {
            float free = LogGoesDown(20f, false, out _), stopped = LogGoesDown(20f, true, out _);
            Debug.Log($"FIRE-ROCKS slope 20 deg: the log went {free * 100f:0} cm alone, {stopped * 100f:0} cm with a cobble");
            Assert.That(free, Is.LessThan(0.1f), "alone it settles where it lands (under 10 cm)");
            Assert.That(stopped, Is.LessThan(0.1f), "with the cobble too");
            Assert.That(stopped, Is.EqualTo(free).Within(0.02f), "the cobble 45 cm below does not touch it");
        }
    }
}
