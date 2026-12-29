using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // LOG-SIDE-1 (Lead 12-27): a log keeps the side it lies on when its body is made new (a load, a page that comes back).
    // 1. wood saved before this is still read, every piece of it (the Lead's first condition)
    // 2. a log lying in the groove between two others: how far it goes when the bodies are made new (the worse case, never measured before)
    public class LogSideTests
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

        // ---- the save ----
        // the writer and the reader as they were at 0416a8b41, copied and not to be changed: they stand for the saves and the builds that are out there
        static float[] OldEncode(WoodFireRig.FrozenPage f)
        {
            var a = new List<float> { 1, (float)f.FrozenAt, (float)(f.FrozenAt - (float)f.FrozenAt), f.ClockT, f.Pieces.Count, f.Fires.Count };
            foreach (var p in f.Pieces)
            {
                string k = p.Kind ?? ""; a.Add(k.Length); foreach (char ch in k) a.Add(ch);
                a.Add(p.Cm); a.Add(p.Len); a.Add(p.A.x); a.Add(p.A.y); a.Add(p.A.z); a.Add(p.B.x); a.Add(p.B.y); a.Add(p.B.z); a.Add(p.Id); a.Add(p.S.Length);
                foreach (var s in p.S)
                {
                    a.Add(s.Kg); a.Add(s.Kg0); a.Add(s.Water); a.Add(s.Heat); a.Add(s.Kw); a.Add(s.Q); a.Add(s.QOther); a.Add(s.DryKgS); a.Add(s.Rate);
                    a.Add((float)s.S); a.Add(s.Charred ? 1f : 0f); a.Add(s.Cover); a.Add(s.Buried ? 1f : 0f); a.Add(s.MeltKg); a.Add(s.P);
                    a.Add(s.CanCatch ? 1f : 0f); a.Add(s.SnowKg); a.Add(s.Roofed ? 1f : 0f); a.Add(s.Quench);
                }
            }
            foreach (var r in f.Fires) { a.Add(r.At.x); a.Add(r.At.y); a.Add(r.At.z); a.Add(r.Kw); a.Add(r.WoodKg); a.Add(r.Wet); }
            return a.ToArray();
        }
        static WoodFireRig.FrozenPage OldDecode(float[] a)
        {
            int i = 0; float N() => a[i++];
            if ((int)N() != 1) return new WoodFireRig.FrozenPage(); // all its wood left out
            var f = new WoodFireRig.FrozenPage(); float hi = N(), lo = N(); f.FrozenAt = (double)hi + lo; f.ClockT = N();
            int np = (int)N(), nf = (int)N();
            for (int k = 0; k < np; k++)
            {
                int kl = (int)N(); var ch = new char[kl]; for (int c = 0; c < kl; c++) ch[c] = (char)(int)N();
                var p = new WoodPiece { Kind = new string(ch), Cm = N(), Len = N() };
                p.A = new Vector3(N(), N(), N()); p.B = new Vector3(N(), N(), N()); p.Id = (int)N(); p.S = new WoodSeg[(int)N()];
                for (int s = 0; s < p.S.Length; s++)
                    p.S[s] = new WoodSeg { Kg = N(), Kg0 = N(), Water = N(), Heat = N(), Kw = N(), Q = N(), QOther = N(), DryKgS = N(), Rate = N(),
                        S = (SegState)(int)N(), Charred = N() > 0.5f, Cover = N(), Buried = N() > 0.5f, MeltKg = N(), P = N(),
                        CanCatch = N() > 0.5f, SnowKg = N(), Roofed = N() > 0.5f, Quench = N() };
                f.Pieces.Add(p);
            }
            for (int k = 0; k < nf; k++) f.Fires.Add(new WoodFireRig.FrozenFire { At = new Vector3(N(), N(), N()), Kw = N(), WoodKg = N(), Wet = N() });
            return f;
        }
        // four pieces of different kinds, one of them burning, and a fire
        WoodFireRig.FrozenPage Page()
        {
            var f = new WoodFireRig.FrozenPage { FrozenAt = 12345.678, ClockT = 410f };
            foreach (var (cm, len, x) in new[] { (20f, 1f, 1f), (2.5f, 1f, 2f), (0.6f, 0.8f, 3f), (12f, 0.5f, 4f) })
                f.Pieces.Add(w.MakeOf(WoodFire.KindOf(cm), cm, len, 0.15f, new Vector3(x, 0.1f, 1f), new Vector3(x, 0.12f, 1f + len)));
            for (int i = 0; i < f.Pieces[1].S.Length; i++) { f.Pieces[1].S[i].S = SegState.Burning; f.Pieces[1].S[i].Heat = 1f; f.Pieces[1].S[i].Rate = 1f; f.Pieces[1].S[i].Kw = 2f; }
            f.Fires.Add(new WoodFireRig.FrozenFire { At = new Vector3(2f, 0.1f, 1.5f), Kw = 4f, WoodKg = 0.4f, Wet = 0.1f });
            return f;
        }
        T WithRig<T>(System.Func<WoodFireRig, T> act)
        {
            var go = new GameObject("log side"); go.SetActive(false);
            try { var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); return act(rig); }
            finally { Object.DestroyImmediate(go); }
        }
        // every number of the old format the same (so the pieces, their segments and the fires are)
        static void Same(WoodFireRig.FrozenPage want, WoodFireRig.FrozenPage got, string what)
        {
            Assert.That(got.Pieces.Count, Is.EqualTo(want.Pieces.Count), what + ": pieces"); Assert.That(got.Fires.Count, Is.EqualTo(want.Fires.Count), what + ": fires");
            Assert.That(OldEncode(got), Is.EqualTo(OldEncode(want)), what + ": a number differs");
        }

        [Test]
        public void WoodSavedBeforeIsReadWhole()
        {
            var f = Page(); Same(f, WithRig(r => r.Decode(OldEncode(f))), "an old save");
        }

        // the director goes back and forth between builds on one computer: the older one must not throw away what the newer one saved
        [Test]
        public void AnOlderBuildStillReadsWhatIsSavedNow()
        {
            var f = Page(); Same(f, OldDecode(WoodFireRig.Encode(f)), "a new save in an older build");
        }

        [Test]
        public void TheSideGoesThroughASave()
        {
            var f = Page(); f.Pieces[0].Side = 0f; f.Pieces[1].Side = 7.25f; f.Pieces[3].Side = 359.5f;
            var got = WithRig(r => r.Decode(WoodFireRig.Encode(f))); Same(f, got, "a new save"); for (int k = 0; k < 4; k++) Assert.That(got.Pieces[k].Side, Is.EqualTo(f.Pieces[k].Side), "piece " + k);
            foreach (var p in WithRig(r => r.Decode(OldEncode(f))).Pieces) Assert.That(p.Side, Is.EqualTo(-1f), "an old save knows no side");
        }

        // wood of an old save: no side known, so it begins as before, on a level flat
        [Test]
        public void WoodWithNoSideBeginsOnALevelFlat([Values(0f, 11.25f, 33.75f)] float yaw)
        {
            var p = Put(20f, 1f, new Vector3(0f, 0.1f, 0f), (Dir(yaw) + Vector3.up * 0.1f).normalized); bodies.Drop(p); p.Side = -1f; bodies.Sync(); Assert.That(OffShape(Turn(bodies.Of(p)), 0f), Is.LessThan(0.1f));
            bodies.Drop(p); p.Side = 17f; bodies.Sync(); Assert.That(Mathf.Abs(Mathf.DeltaAngle(Turn(bodies.Of(p)), 17f)), Is.LessThan(0.1f), "and with one known, on that");
        }

        // ---- a log on two logs ----
        WoodPiece Put(float cm, float len, Vector3 at, Vector3 dir)
        {
            var p = w.MakeOf(WoodFire.KindOf(cm), cm, len, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, true); return p;
        }
        void Settle(float maxS = 10f)
        {
            for (float t = 0f; t < maxS; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) return; }
        }
        static Vector3 Dir(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        // which way the body is turned about its length: the angle in the wood of the direction that points down
        static float Turn(WoodBody b) { var d = Quaternion.Inverse(b.Rb.rotation) * Vector3.down; return Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg; }
        // the eight sides are alike: how far two turns differ as a shape, 0 to 22.5
        static float OffShape(float a, float b) { float d = Mathf.Repeat(a - b, 45f); return Mathf.Min(d, 45f - d); }

        // a log in the groove between two others, the right one thinner, so it lies turned; then five times: all three bodies new, the top one woken.
        // Beside it the same log only woken, no body new: what it moves anyway
        [Test]
        public void ALogOnTwoLogsStaysWhenTheBodiesAreMadeNew([Values(20f, 14f, 10f)] float thin, [Values(0f, 22.5f, 33.75f)] float yaw)
        {
            var up = Dir(yaw); var across = Dir(yaw + 90f);
            var l = Put(20f, 1f, across * -0.13f + Vector3.up * (0.1f + WoodBodies.DropM), up); var r = Put(thin, 1f, across * (0.03f + thin / 200f) + Vector3.up * (thin / 200f + WoodBodies.DropM), up); Settle();
            var top = Put(20f, 1f, Vector3.up * 0.32f, up); Settle(); for (int i = 0; i < 3; i++) { bodies.Rest.Wake(bodies.Of(top), "test"); Settle(); }
            float high = top.Mid.y; var was = top.Mid; for (int i = 0; i < 5; i++) { bodies.Rest.Wake(bodies.Of(top), "test"); Settle(); } float woke = Vector3.Distance(top.Mid, was);
            was = top.Mid; float worst = 0f, off = 0f; var o = new System.Text.StringBuilder($"top log {high * 100f:0} cm up; only woken 5 times {woke * 100f:0.0} cm;");
            for (int i = 0; i < 5; i++)
            {
                float t0 = Turn(bodies.Of(top)); bodies.Drop(top); bodies.Drop(l); bodies.Drop(r); bodies.Sync(); // the top one first: nothing is left to wake
                float d = OffShape(Turn(bodies.Of(top)), t0); off = Mathf.Max(off, d); bodies.Rest.Wake(bodies.Of(top), "test"); Settle();
                worst = Mathf.Max(worst, Vector3.Distance(top.Mid, was)); o.Append($" made new {d:0.0} deg off its side, {Vector3.Distance(top.Mid, was) * 100f:0.0} cm;");
            }
            Debug.Log($"LOGSIDE on two logs, right {thin} cm, yaw {yaw}: {o}");
            Assert.That(high, Is.GreaterThan(0.12f), "the top log does not lie on the others, so this measures nothing: " + o);
            Assert.That(off, Is.LessThan(1f), "the new body does not lie on the side the log lay on: " + o); Assert.That(worst, Is.LessThan(woke + 0.01f), "a log on two logs went off when the bodies were made new: " + o);
        }
    }
}
