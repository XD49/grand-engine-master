using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-WORDS-1 (Lead 12-26): why do logs travel 20 to 70 cm while the sticks under them burn? The bodies alone on flat snow, no wind.
    // 1. a log that lies still is woken again and again with nothing changed: it must stay where it lies, whichever way it points
    // 2. two logs on six burning sticks, as in the two-log gate, pointed three ways: how far each log goes, and when
    public class WoodRollTests
    {
        Scene scene; WoodFire w; WoodBodies bodies;
        [SetUp]
        public void Make()
        {
            WoodBodies.LogTurnOn = true; // TRUNK-MERGE-1: these test LOG-SIDE-1, behind fire.log_turn (off in the game)
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null);
        }
        [TearDown]
        public void End() { Drop(); WoodBodies.LogTurnOn = false; } // TRUNK-MERGE-1: fire.log_turn back off after the test (not in Drop: a test calls Drop to make its bodies new)
        public void Drop() { WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }

        WoodPiece Put(float cm, float len, Vector3 at, Vector3 dir)
        {
            var p = w.MakeOf(WoodFire.KindOf(cm), cm, len, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, true); return p;
        }
        void Settle(float maxS = 10f)
        {
            for (float t = 0f; t < maxS; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) return; }
        }
        static Vector3 Dir(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        static float Flat(Vector3 d) { d.y = 0f; return d.magnitude; }
        // how far the wood's eight-sided body is turned from lying on one of its flats: 0 on a flat, 22.5 on an edge
        static float OffFlat(WoodBody b)
        {
            var down = Quaternion.Inverse(b.Rb.rotation) * Vector3.down; float a = Mathf.Atan2(down.z, down.x) * Mathf.Rad2Deg; a = Mathf.Repeat(a, 45f); return Mathf.Min(a, 45f - a);
        }

        [Test]
        public void ALogWokenWhereItLiesStaysThere([Values(0f, 5.625f, 11.25f, 16.875f, 22.5f, 28.125f, 33.75f, 45f)] float yaw)
        {
            float r = 0.1f; var p = Put(20f, 1f, new Vector3(0f, r + WoodBodies.DropM, 0f), Dir(yaw)); Settle(); var b = bodies.Of(p); var was = p.Mid; float tip = -1f; var o = new System.Text.StringBuilder($"lay {OffFlat(b):0.0} deg off a flat;");
            for (int k = 0; k < 10; k++) { bodies.Rest.Wake(b, "test"); float at = OffFlat(b); Settle(); if (at > 20f && OffFlat(b) < 1f && tip < 0f) { tip = Flat(p.Mid - was); was = p.Mid; } /* laid balanced on an edge (22.5 deg): it may fall over onto a flat once; from there it stays */ o.Append($" {at:0.0}>{OffFlat(b):0.0} deg {Flat(p.Mid - was) * 100f:0.0} cm;"); }
            Debug.Log($"WOODROLL still yaw {yaw}: {o}");
            Assert.That(Flat(p.Mid - was), Is.LessThan(0.02f), $"a log that lay still went off by itself: {o}"); Assert.That(tip, Is.LessThan(0.05f), $"the one fall onto a flat: {o}");
        }

        // the Checker 12-26: a load, or a page of the world that comes back, makes the body anew, and the new one does not know the side the log lay on
        [Test]
        public void ALogWhoseBodyIsMadeNewStaysWhereItLies([Values(0f, 5.625f, 11.25f, 16.875f, 22.5f, 28.125f, 33.75f, 45f)] float yaw)
        {
            var p = Put(20f, 1f, new Vector3(0f, 0.1f + WoodBodies.DropM, 0f), Dir(yaw)); Settle(); bodies.Rest.Wake(bodies.Of(p), "test"); Settle(); var was = p.Mid; var o = new System.Text.StringBuilder($"lay {OffFlat(bodies.Of(p)):0.0} deg off a flat;");
            for (int k = 0; k < 5; k++) { bodies.Drop(p); bodies.Sync(); var b = bodies.Of(p); float at = OffFlat(b); bodies.Rest.Wake(b, "test"); Settle(); o.Append($" made new {at:0.0}>{OffFlat(b):0.0} deg {Flat(p.Mid - was) * 100f:0.0} cm;"); }
            Debug.Log($"WOODROLL new yaw {yaw}: {o}"); Assert.That(Flat(p.Mid - was), Is.LessThan(0.02f), $"a log that lay still went off when its body was made new: {o}");
        }

        // and on a slope it can lie on (it slides from 20 deg): "flat" is by the level there, so each new body may begin off the side the log lay on (the Checker 12-27)
        [Test]
        public void OnASlopeALogWhoseBodyIsMadeNewStaysWhereItLies([Values(5f, 10f)] float deg, [Values(0f, 11.25f, 22.5f, 33.75f)] float yaw)
        {
            float k = Mathf.Tan(deg * Mathf.Deg2Rad); var down = Dir(yaw + 90f); Drop(); WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; }; w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => -k * (x * down.x + z * down.z), () => null);
            var p = Put(20f, 1f, Vector3.up * (0.1f / Mathf.Cos(deg * Mathf.Deg2Rad) + WoodBodies.DropM), Dir(yaw)); Settle(); for (int i = 0; i < 3; i++) { bodies.Rest.Wake(bodies.Of(p), "test"); Settle(); } var was = p.Mid; bodies.Rest.Wake(bodies.Of(p), "test"); Settle(); float woke = Flat(p.Mid - was); was = p.Mid; var o = new System.Text.StringBuilder($"only woken {woke * 100f:0.0} cm;");
            for (int i = 0; i < 5; i++) { bodies.Drop(p); bodies.Sync(); var b = bodies.Of(p); bodies.Rest.Wake(b, "test"); Settle(); o.Append($" made new {Flat(p.Mid - was) * 100f:0.0} cm;"); }
            Debug.Log($"WOODROLL slope {deg} yaw {yaw}: {o}"); Assert.That(Flat(p.Mid - was), Is.LessThan(0.02f), $"a log that lay still on {deg} deg went off when its body was made new: {o}");
        }

        [Test]
        public void TwoLogsStayWhereTheyLieWhileTheirSticksBurn([Values(0f, 11.25f, 22.5f, 33.75f)] float yaw)
        {
            w.Set.fuelLastsMul = 3f; var up = Dir(yaw); var across = Dir(yaw + 90f); var sticks = new List<WoodPiece>();
            for (int k = 0; k < 6; k++) sticks.Add(Put(2.5f, 1f, up * (-0.35f + 0.14f * k) + Vector3.up * 0.04f, across)); Settle();
            var l1 = Put(20f, 1f, across * -0.125f + Vector3.up * 0.16f, up); var l2 = Put(20f, 1f, across * 0.125f + Vector3.up * 0.16f, up); Settle();
            foreach (var p in sticks) foreach (var s in p.S) w.Light(p, s.At, false);
            var a0 = l1.Mid; var b0 = l2.Mid; var pa = a0; var pb = b0; float gap0 = Gap(l1, l2), t = 0f, run1 = 0f, run2 = 0f; int woke = 0; bodies.Rest.OnWakeWhy = (x, y) => { if (x.P == l1 || x.P == l2) woke++; }; var o = new System.Text.StringBuilder();
            for (int k = 0; k < 4200; k++)
            {
                w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync(); for (int f = 0; f < 5; f++) bodies.Fixed(0.02f); t += 0.1f;
                if (k % 10 != 9) continue; float d1 = Flat(l1.Mid - pa), d2 = Flat(l2.Mid - pb); run1 += d1; run2 += d2; if (d1 > 0.02f || d2 > 0.02f) o.Append($" {t:0}s {d1 * 100f:0}/{d2 * 100f:0}"); pa = l1.Mid; pb = l2.Mid;
            }
            float m = Mathf.Max(Flat(l1.Mid - a0), Flat(l2.Mid - b0));
            string say = $"yaw {yaw}: the logs went {Flat(l1.Mid - a0) * 100f:0} and {Flat(l2.Mid - b0) * 100f:0} cm (whole way {run1 * 100f:0}, {run2 * 100f:0}), fell {(a0.y - l1.Mid.y) * 100f:0.0}, {(b0.y - l2.Mid.y) * 100f:0.0}; the gap {gap0 * 100f:0.0} -> {Gap(l1, l2) * 100f:0.0} cm; woken {woke} times; moves (s, cm of each log):{o}";
            Debug.Log("WOODROLL fire " + say); Assert.That(m, Is.LessThan(0.1f), say);
        }
        // it is not glued: on a slope, pushed, dropped, and when what holds it up is taken away, it still moves. The numbers are read beside the old code's
        [Test]
        public void ALogStillMovesWhereItShould([Values(0f, 11.25f, 22.5f, 33.75f)] float yaw)
        {
            var o = new System.Text.StringBuilder(); float steep = 0f;
            foreach (float deg in new[] { 10f, 20f, 30f, 45f })
            {
                float k = Mathf.Tan(deg * Mathf.Deg2Rad); var down = Dir(yaw + 90f); System.Func<float, float, float> hill = (x, z) => -k * (x * down.x + z * down.z);
                Drop(); WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; }; w = new WoodFire(null); bodies = new WoodBodies(w, hill, () => null);
                var p = Put(20f, 1f, Vector3.up * (0.1f / Mathf.Cos(deg * Mathf.Deg2Rad) + WoodBodies.DropM), Dir(yaw)); var was = p.Mid; Settle(5f); steep = Flat(p.Mid - was); o.Append($" slope {deg:0} deg {steep * 100f:0} cm;");
            }
            Drop(); Make(); var q = Put(20f, 1f, Vector3.up * (0.1f + WoodBodies.DropM), Dir(yaw)); Settle(); var at = q.Mid; var b = bodies.Of(q); bodies.Rest.Wake(b, "test"); b.Rb.linearVelocity = Dir(yaw + 90f) * 2f; Settle(); float push = Flat(q.Mid - at); o.Append($" pushed at 2 m/s {push * 100f:0} cm;");
            Drop(); Make(); q = Put(20f, 1f, Vector3.up * 1.2f, (Dir(yaw) + Vector3.up * 0.5f).normalized); at = q.Mid; Settle(); o.Append($" dropped from 1.2 m aslant: rests {q.Mid.y * 100f:0} cm up, {Flat(q.Mid - at) * 100f:0} cm away;"); float low = q.Mid.y;
            Drop(); Make(); var up = Dir(yaw); var across = Dir(yaw + 90f); var l = Put(20f, 1f, up * -0.35f + Vector3.up * (0.1f + WoodBodies.DropM), across); var r = Put(20f, 1f, up * 0.35f + Vector3.up * (0.1f + WoodBodies.DropM), across); Settle(); var top = Put(20f, 1f, Vector3.up * (0.3f + WoodBodies.DropM), up); Settle(); float y0 = top.Mid.y;
            w.Pieces.Remove(l); bodies.Sync(); bodies.Rest.Wake(bodies.Of(top), "test"); Settle(); float fell = y0 - top.Mid.y; o.Append($" one of the two logs under it gone: it fell {fell * 100f:0} cm");
            Debug.Log($"WOODROLL moves yaw {yaw}: {o}"); Assert.That(steep, Is.GreaterThan(0.5f), "on 45 deg: " + o); Assert.That(push, Is.GreaterThan(0.05f), "pushed: " + o); Assert.That(low, Is.LessThan(0.15f), "dropped: " + o); Assert.That(fell, Is.GreaterThan(0.05f), "its rest gone: " + o);
        }
        static float Gap(WoodPiece a, WoodPiece b) { WoodFire.Closest(a.A, a.B, b.A, b.B, out var x, out var y); return Vector3.Distance(x, y) - a.R - b.R; }
    }
}
