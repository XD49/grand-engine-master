using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // CRIB-1 (the Lead 12-26): the crib's rule must still go red on a real pop. First pieces moved by hand, one condition each; then logs set inside
    // each other in the game's own simulation.
    public class WoodRiseTests
    {
        WoodFire w; Scene scene;
        [SetUp] public void Make() { w = new WoodFire(null); }
        [TearDown] public void Drop() { WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }
        WoodPiece Log(float y, float x = 0f) { var p = w.Make("log", 0.1f, new Vector3(x, y, -0.25f), new Vector3(x, y, 0.25f)); p.Layout(); w.Pieces.Add(p); return p; }
        static void Up(WoodPiece p, float a, float b) { p.A.y += a; p.B.y += b; p.Layout(); }
        // one log goes up by 5 cm in upS while two others come down by downM; true = the rule fails it
        bool Moved(float upS, float downM, out string line, float endA = 1f)
        {
            var a = Log(0.4f); var o1 = Log(0.5f, 0.3f); var o2 = Log(0.5f, -0.3f); var rw = new WoodRise(); rw.Start(new[] { a, o1, o2 }); float t = 0f; int N = Mathf.RoundToInt(upS / 0.02f);
            for (int i = 0; i < 100; i++) rw.Step(t += 0.02f, w.Pieces.Contains);
            for (int i = 0; i < N; i++) { Up(o1, -downM / N, -downM / N); Up(o2, -downM / N, -downM / N); Up(a, 0.05f / N * endA, 0.05f / N * (2f - endA)); rw.Step(t += 0.02f, w.Pieces.Contains); }
            for (int i = 0; i < 100; i++) rw.Step(t += 0.02f, w.Pieces.Contains);
            line = rw.Line; Debug.Log("RISE " + line); return rw.Fail;
        }
        [Test] public void ARiseThePileDoesNotPayForIsAPop() { Assert.That(Moved(0.5f, 0f, out var s), Is.True, s); }
        [Test] public void ARisePaidByHalfIsAPop() { Assert.That(Moved(0.5f, 0.0125f, out var s), Is.True, s); }
        [Test] public void ARiseCarriedByAFallingPileIsNot() { Assert.That(Moved(0.5f, 0.05f, out var s), Is.False, s); }
        [Test] public void ACarriedRiseOverASecondIsAPop() { Assert.That(Moved(1.5f, 0.05f, out var s), Is.True, s); }
        [Test] public void ACarriedRiseFasterThanHalfAMetreASecondIsAPop() { Assert.That(Moved(0.06f, 0.05f, out var s), Is.True, s); }
        [Test] public void ALeverStillPasses() { Assert.That(Moved(0.5f, 0f, out var s, 0f), Is.False, s); }

        [Test]
        public void TheEndThatIsAshDoesNotCount()
        {
            // the B half is ash; the piece turns about the middle of what is left: only the ash end goes up
            var p = Log(0.4f); int n = p.S.Length; Assume.That(n, Is.GreaterThanOrEqualTo(2)); for (int i = n / 2; i < n; i++) p.S[i].S = SegState.Ash; float f = n / 2 / (float)n * 0.5f;
            var rw = new WoodRise(); rw.Start(new[] { p }); float t = 0f; for (int i = 0; i < 25; i++) { Up(p, -f * 0.01f, (1f - f) * 0.01f); rw.Step(t += 0.02f, w.Pieces.Contains); }
            Assert.That(p.Mid.y, Is.GreaterThan(0.45f), "the old middle did rise"); Assert.That(rw.Pops + rw.Tips, Is.EqualTo(0), rw.Line);
        }
        [Test]
        public void TurningToAshIsNotARise()
        {
            // a leaning log loses its low part: the middle of the wood left lies higher, but nothing moved
            var p = Log(0.4f); Up(p, -0.2f, 0.2f); var rw = new WoodRise(); rw.Start(new[] { p }); rw.Step(0.02f, w.Pieces.Contains); p.S[0].S = SegState.Ash; for (int i = 2; i < 60; i++) rw.Step(i * 0.02f, w.Pieces.Contains);
            Assert.That(rw.Pops + rw.Tips + rw.Falls, Is.EqualTo(0), rw.Line);
        }

        // the Lead 12-27: a rise is counted anew from where the piece first sits over 1 cm inside another. By hand: a clean tip (one end up 10 cm, the
        // middle 5), 2 s still, down by backM, then 2 cm inside another and pushed up by pushM over pushS. Both ways of counting; how much of the push it counts
        (bool fail, bool was, float counted) TipThenPushed(float pushM, float backM = 0f, float pushS = 0.5f, float tipM = 0.1f, float sinkM = 0f)
        {
            Make(); var a = Log(0.4f); float deep = 0.005f, t = 0f; var now = new WoodRise { Inside = _ => deep }; var old = new WoodRise { Inside = _ => deep, Anew = false }; now.Start(new[] { a }); old.Start(new[] { a });
            void Go(float s, float da, float db) { int N = Mathf.RoundToInt(s / 0.02f); for (int i = 0; i < N; i++) { Up(a, da / N, db / N); t += 0.02f; now.Step(t, w.Pieces.Contains); old.Step(t, w.Pieces.Contains); } }
            Go(1f, 0f, 0f); if (tipM > 0f) Go(1f, 0f, tipM); Go(2f, 0f, 0f); if (backM > 0f) Go(0.5f, 0f, -backM * 2f); deep = 0.02f; if (tipM > 0f) Go(0.2f, 0f, 0f); if (sinkM > 0f) Go(0.5f, -sinkM, -sinkM); Go(pushS, pushM, pushM); Go(1f, 0f, 0f);
            return (now.Fail, old.Fail, now.PopOf.TryGetValue(a, out float v) ? v : 0f);
        }
        [Test]
        public void TheWeakSideACleanTipThenAPushUnderThreeCentimetresPasses()
        {
            float caught = -1f; var o = new System.Text.StringBuilder(); for (int mm = 1; mm <= 60; mm++) { var r = TipThenPushed(mm * 0.001f); if (r.fail && caught < 0f) caught = mm * 0.001f; if (mm % 5 == 0 || mm == 1 || mm > 27 && mm < 34) o.Append($" {mm} mm: {(r.fail ? "caught" : "PASSES")} (before 12-27 {(r.was ? "caught" : "passes")});"); if (caught > 0f) Assert.IsTrue(r.fail, $"{mm} mm passes though {caught * 1000f:0} is caught"); }
            Debug.Log($"RISE WEAK a clean tip of 5 cm, then sunk in and pushed out: caught from {caught * 1000f:0} mm;{o}"); Assert.That(caught, Is.InRange(0.030f, 0.032f), "the least push that is caught:" + o);
        }
        // the Checker 12-27: one level lift without a pause, 0.5 cm inside at the start, 2 cm inside from beforeM on
        (bool now, bool old, float counted) OneLift(float beforeM, float afterM)
        {
            Make(); var a = Log(0.4f); float deep = 0.005f, t = 0f; var now = new WoodRise { Inside = _ => deep }; var old = new WoodRise { Inside = _ => deep, Anew = false }; now.Start(new[] { a }); old.Start(new[] { a });
            for (int i = 0; i < 50; i++) { t += 0.02f; now.Step(t, w.Pieces.Contains); old.Step(t, w.Pieces.Contains); }
            foreach (float part in new[] { beforeM, afterM }) { for (int i = 0; i < 100; i++) { Up(a, part / 100f, part / 100f); t += 0.02f; now.Step(t, w.Pieces.Contains); old.Step(t, w.Pieces.Contains); } deep = 0.02f; }
            return (now.Fail, old.Fail, now.PopOf.TryGetValue(a, out float v) ? v : 0f);
        }
        [Test]
        public void TheWeakSideOneLiftThatGetsInsideOnItsWayLosesThePartBefore()
        {
            foreach (float after in new[] { 0.010f, 0.020f, 0.029f, 0.032f, 0.040f }) { var r = OneLift(0.029f, after); Debug.Log($"RISE WEAK one lift, 29 mm before it is inside and {after * 1000f:0} after: counted {r.counted * 1000f:0.0} mm, {(r.now ? "caught" : "PASSES")} (before 12-27 {(r.old ? "caught" : "passes")})"); Assert.IsTrue(r.old, "the old way"); Assert.AreEqual(after > 0.03f, r.now, $"29 mm before, {after * 1000f:0} after"); }
        }
        [Test] public void ASlowPushOutIsStillCaught() { foreach (float s in new[] { 0.5f, 5f, 20f }) { var r = TipThenPushed(0.04f, 0f, s, 0f); Assert.IsTrue(r.was && r.fail, $"4 cm in {s} s, inside from the start"); Assert.AreEqual(0.04f, r.counted, 0.0005f); r = TipThenPushed(0.04f, 0f, s); Assert.IsTrue(r.fail, $"4 cm in {s} s after a tip"); } }
        [Test] public void APushAfterItSankBackIsCountedWhole() { var r = TipThenPushed(0.04f, 0.04f); Debug.Log($"RISE BACK tip 5 cm, back down 4, pushed 4: counted {r.counted:0.000} m, before 12-27 {(r.was ? "caught" : "HIDDEN")}"); Assert.IsTrue(r.fail); Assert.AreEqual(0.04f, r.counted, 0.001f); r = TipThenPushed(0.04f, 0f, 0.5f, 0.1f, 0.02f); Assert.IsTrue(r.fail, "it sank 2 cm further in, then was pushed 4"); Assert.AreEqual(0.04f, r.counted, 0.001f); }

        // A log set inside the one under it and let go: the simulation pushes it out. others: so many more logs fall beside it at the same time, from
        // drop above their rest. plain: the rule as the Lead granted it (no look at what it sits in); full: with it.
        (float up, bool plain, bool full, bool old, bool low, float popNow, float popLow, string line) PushedOut(float deep, int others, float drop, bool onIt = false)
        {
            Drop(); w = new WoodFire(null); WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; }; var bodies = new WoodBodies(w, (x, z) => 0f, () => null);
            WoodPiece Lay(float y, Vector3 at, Vector3 dir) { float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == "log") len = k.len; var p = w.Make("log", 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); p.A.y = p.B.y = y < 0f ? p.R + WoodBodies.DropM : y; p.Layout(); w.Pieces.Add(p); bodies.Sync(); return p; }
            var under = Lay(-1f, Vector3.zero, Vector3.forward); bodies.Put(under, false); bodies.Put(under, true); float t = 0f; for (; t < 2f; t += 0.02f) bodies.Fixed(0.02f);
            var a = Lay(under.Mid.y + under.R * 2f - deep, Vector3.zero, Vector3.right); var list = new List<WoodPiece> { under, a };
            // onIt: a small stack falls over it: they cross the pushed log itself and hit it, or slide off it onto the one below (the Checker 12-26: those that fall beside it never touch it)
            if (onIt) for (int i = 0; i < others; i++) list.Add(Lay(a.Mid.y + a.R * 2f + drop + 0.12f * (i / 2), new Vector3(i % 2 == 0 ? 0.16f : -0.2f, 0f, 0.05f * i), Quaternion.Euler(0f, 12f * i, 0f) * Vector3.forward));
            else for (int i = 0; i < others; i++) list.Add(Lay(under.R + drop, new Vector3(0f, 0f, (i % 2 == 0 ? 1.2f : -1.2f) * (1 + i / 2)), Vector3.right));
            for (int i = 1; i < list.Count; i++) bodies.Put(list[i], false); foreach (var p in list) bodies.Rest.Wake(bodies.Of(p), "test");
            float y0 = a.Mid.y, up = 0f; var r1 = new WoodRise(); r1.Start(list, t); var r2 = new WoodRise { Inside = bodies.InsideOf }; r2.Start(list, t); var r3 = new WoodRise { Inside = bodies.InsideOf, Anew = false }; r3.Start(list, t); /* r3: the full rule as it was before 12-27 */ var r0 = new RiseWatch(); r0.Start(list); int hits = 0; // r0: the rule before CRIB-1
            for (int i = 0; i < 100; i++) { bodies.Fixed(0.02f); t += 0.02f; r1.Step(t, w.Pieces.Contains); r2.Step(t, w.Pieces.Contains); r3.Step(t, w.Pieces.Contains); foreach (var p in list) r0.Check(p, t / 60f); for (int k = 2; k < list.Count; k++) { GE.Survival.Core.RestRule<WoodBody>.SegSeg(a.A, a.B, list[k].A, list[k].B, out var c0, out var c1); if ((c0 - c1).magnitude < a.R + list[k].R + 0.005f) { hits++; break; } } up = Mathf.Max(up, a.Mid.y - y0); }
            float P(WoodRise r) => r.PopOf.TryGetValue(a, out float v) ? v : 0f; return (up, r1.Fail, r2.Fail, r0.Fail, r3.Fail, P(r2), P(r3), $"the pushed log counted {P(r3):0.000} m the old way, {P(r2):0.000} the new; {deep * 100f:0.0} cm inside, {others} others falling {drop:0.00} m{(onIt ? " ON IT" : " beside it")}, touching it in {hits} of 100 steps: up {up:0.000} m; TOLD {string.Join(" ; ", r2.Told)}; {r2.Line}");
        }
        [Test] public void ALogReallyPushedOutOfAnotherIsAPop() { var o = PushedOut(0.06f, 0, 0f); Debug.Log("RISE PUSHED " + o.line); Assert.That(o.up, Is.GreaterThan(WoodRise.PopFailM), "it was not pushed out: the test proves nothing. " + o.line); Assert.That(o.full, Is.True, o.line); }
        // the weak case (the Lead and the Checker 12-26): other wood falls at the same moment and could pay for it
        [Test]
        public void APushOutIsAPopWhileOtherLogsFall([Values(false, true)] bool onIt)
        {
            int pushed = 0, lowHid = 0, less = 0; float mostLess = 0f; int plainHid = 0, fullHid = 0, oldHid = 0; var hid = new System.Text.StringBuilder();
            foreach (float deep in new[] { 0.045f, 0.06f, 0.08f }) foreach (int others in new[] { 1, 2, 4 }) foreach (float drop in new[] { 0.03f, 0.1f, 0.3f, 0.6f })
            {
                var o = PushedOut(deep, others, drop, onIt); if (o.up <= WoodRise.PopFailM) { Debug.Log("RISE PUSHED not over 3 cm, not counted: " + o.line); continue; }
                pushed++; if (!o.plain) plainHid++; if (!o.low) lowHid++; if (o.popLow - o.popNow > 0.0005f) { less++; mostLess = Mathf.Max(mostLess, o.popLow - o.popNow); } if (!o.old) oldHid++; if (!o.full) { fullHid++; hid.AppendLine(o.line); } Debug.Log($"RISE PUSHED {(o.old ? "seen" : "HIDDEN")} by the old rule, {(o.plain ? "seen" : "HIDDEN")} by the first rule, {(o.full ? "seen" : "HIDDEN")} by the full one: {o.line}");
            }
            Debug.Log($"RISE PUSHED ALL ({(onIt ? "the others land on it" : "the others land beside it")}): {pushed} logs pushed out over 3 cm while others fell; the rule before CRIB-1 hid {oldHid}, the rule without looking at what it sits in hid {plainHid}, the full rule hid {fullHid}; the full rule as before 12-27 hid {lowHid}; the pushed log counted less than before in {less}, by {mostLess:0.000} m at most");
            Assert.That(pushed, Is.GreaterThanOrEqualTo(12), "too few were pushed out"); Assert.That(fullHid, Is.EqualTo(0), hid.ToString());
        }
    }
}
