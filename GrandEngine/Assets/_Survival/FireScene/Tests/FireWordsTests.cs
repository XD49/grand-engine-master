using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-WORDS-1 (Lead 12-26): the fire's words when he looks at the hottest wood of a low fire from the edge: as in the build walk of 12-26,
    // where the crosshair passed 0.26 m beside the hot wood, on the side away from the fire's middle, and the words went away and blinked. No scene: the wood fire
    // alone, flat ground, no wind, no snow, wood that does not move.
    public class FireWordsTests
    {
        const float Dt = 0.1f;
        // the crash's hull fire, about: two 1 m branches crossed near one end, so the heat's middle is not where the hottest wood is
        internal static WoodFire Fire()
        {
            var w = new WoodFire(null);
            for (int k = 0; k < 4; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.right * 0.15f; w.Pieces.Add(w.Make("twig", 0.1f, -d + Vector3.up * 0.02f, d + Vector3.up * 0.02f)); }
            w.Pieces.Add(w.Make("branch", 0.1f, new Vector3(-0.2f, 0.06f, -0.05f), new Vector3(0.8f, 0.06f, 0.1f)));
            w.Pieces.Add(w.Make("branch", 0.1f, new Vector3(-0.1f, 0.1f, -0.2f), new Vector3(0.3f, 0.1f, 0.7f)));
            w.Light(w.Pieces[0], w.Pieces[0].Mid, true); return w;
        }
        // a pile of this many branches, all of it alight: no cold wood that could catch later, and it only burns down
        internal static WoodFire AllAlight(int n)
        {
            var w = new WoodFire(null); for (int k = 0; k < n; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.right * 0.3f; w.Pieces.Add(w.Make("branch", 0.1f, Vector3.up * (0.02f + 0.04f * k) - d, Vector3.up * (0.02f + 0.04f * k) + d)); }
            foreach (var p in w.Pieces) for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Water = 0f; p.S[i].Charred = true; } w.Step(Dt, Vector2.zero, 0f); return w;
        }
        internal static WoodGroup Big(WoodFire w) { WoodGroup b = null; foreach (var g in w.Groups) if (!g.Held && (b == null || g.Kw > b.Kw)) b = g; return b; }
        static float Kw(WoodFire w) { float k = 0f; foreach (var g in w.Groups) k += g.Kw; return k; }
        // burnt until it has been over 2 kW and is down to this
        internal static void Down(WoodFire w, float kw)
        {
            float top = 0f; for (int i = 0; i < 60000; i++) { w.Step(Dt, Vector2.zero, 0f); top = Mathf.Max(top, Kw(w)); if (top > 2f && Kw(w) <= kw) return; }
            Assert.Fail($"the fire never came down to {kw} kW (most {top:0.0}, now {Kw(w):0.0})");
        }
        static Vector3 Hottest(WoodFire w)
        {
            float top = 0f; var at = Vector3.zero; foreach (var p in w.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].Kw > top) { top = p.S[i].Kw; WoodFire.SegEnds(p, i, out var a, out var b); at = (a + b) * 0.5f; }
            return at;
        }
        // the rule as it was: a point 15 cm over the middle
        static bool OldRule(WoodGroup g, FireLastSettings L, Vector3 eye, Vector3 fwd)
        {
            var to = g.At + Vector3.up * 0.15f - eye; return Vector3.Angle(fwd, to) <= Mathf.Max(L.lookDeg, Mathf.Atan2(g.Radius + 0.25f, to.magnitude) * Mathf.Rad2Deg);
        }

        [TestCase(1.15f)] [TestCase(1.0f)] [TestCase(0.6f)]
        public void LookingAtTheHottestWoodFromTheEdgeIsLookingAtTheFire(float kw)
        {
            var L = new FireLastSettings(); int looks = 0, oldMissed = 0, blinks = 0; float worst = 0f;
            for (int side = 0; side < 12; side++) foreach (float far in new[] { 1.6f, 2f, 2.6f })
            {
                var w = Fire(); Down(w, kw); var dir = Quaternion.Euler(0f, side * 30f, 0f) * Vector3.forward; bool looking = false; var was = Vector3.zero;
                for (int k = 0; k < 20; k++) // 2 s, the crosshair shaking by up to 1 deg round the hottest wood
                {
                    w.Step(Dt, Vector2.zero, 0f); 
                    var at = Hottest(w); var feet = new Vector3(at.x, 0f, at.z) - dir * Mathf.Max(0.8f, far - 0.8f); var eye = at - dir * far + Vector3.up * 1.4f;
                    // 0.27 m past the hottest wood, seen from here straight away from the point the old rule measured to
                    var line = (at - eye).normalized; var off = at - (Big(w).At + Vector3.up * 0.15f); off -= line * Vector3.Dot(off, line);
                    var fwd = Quaternion.Euler(Mathf.Sin(k * 1.7f), Mathf.Cos(k * 2.3f), 0f) * (at + off.normalized * 0.27f - eye).normalized;
                    var g = WoodFireRig.LastPick(w.Groups, L, eye, fwd, feet, looking, was); looks++; if (g == null) blinks++; else { worst = Mathf.Max(worst, WoodFireRig.LastLookOff(g, eye, fwd)); was = g.At; } looking = g != null;
                    if (!OldRule(Big(w), L, eye, fwd)) oldMissed++;
                }
            }
            Debug.Log($"FIREWORDS {kw} kW: {looks} looks, no fire {blinks} times, at most {worst:0.0} deg off its hot wood; the old rule had no fire {oldMissed} times");
            Assert.That(looks, Is.GreaterThan(300)); if (kw > 0.8f) Assert.That(oldMissed, Is.GreaterThan(0), "this look does not repeat the old fault"); Assert.AreEqual(0, blinks, "the words went away while he looked at the hottest wood");
        }

        // a crosshair resting on the edge itself, shaking by a degree: it goes away once at most, it does not blink
        [Test]
        public void AtTheEdgeTheWordsDoNotBlink()
        {
            var L = new FireLastSettings(); var w = Fire(); Down(w, 1f); var at = Hottest(w); var eye = at + new Vector3(0f, 1.4f, -2.5f); var feet = new Vector3(at.x, 0f, at.z - 1.6f);
            float lo = 0f, hi = 90f; for (int i = 0; i < 30; i++) { float m = (lo + hi) * 0.5f; if (WoodFireRig.LastLookOff(Big(w), eye, Quaternion.Euler(-m, 0f, 0f) * (at - eye).normalized) <= L.lookDeg) lo = m; else hi = m; }
            bool looking = false; var was = Vector3.zero; int turns = 0;
            for (int k = 0; k < 200; k++)
            {
                var fwd = Quaternion.Euler(-(lo + Mathf.Sin(k * 0.9f)), 0f, 0f) * (at - eye).normalized; var g = WoodFireRig.LastPick(w.Groups, L, eye, fwd, feet, looking, was);
                if (g != null != looking) turns++; looking = g != null; if (g != null) was = g.At;
            }
            Assert.That(turns, Is.LessThanOrEqualTo(1), "it blinked"); Assert.IsTrue(looking);
            Assert.IsNull(WoodFireRig.LastPick(w.Groups, L, eye, Quaternion.Euler(-(lo + 10f), 0f, 0f) * (at - eye).normalized, feet, true, was), "looking well past it is not looking at it");
        }

        // each fire keeps its own last words; one put out and lit again within a metre is the same fire; the oldest goes when there are too many
        [Test]
        public void EachFireKeepsItsLastWords()
        {
            var m = new WoodFireRig.LastMemory(); Assert.IsFalse(m.Find(Vector3.zero, out _));
            m.Keep(new WoodFireRig.LastMemory.Answer { At = Vector3.zero, Said = "a", Says = WoodFireRig.LastState.Yes }); m.Keep(new WoodFireRig.LastMemory.Answer { At = Vector3.right * 1.6f, Said = "b", Embers = true });
            Assert.IsTrue(m.Find(Vector3.right * 0.3f, out var x)); Assert.AreEqual("a", x.Said); Assert.IsTrue(x.Says == WoodFireRig.LastState.Yes);
            Assert.IsTrue(m.Find(Vector3.right * 0.95f, out x)); Assert.AreEqual("b", x.Said, "the nearer one"); Assert.IsFalse(m.Find(Vector3.right * 5f, out _));
            m.Keep(new WoodFireRig.LastMemory.Answer { At = Vector3.right * 0.1f, Said = "c" }); Assert.AreEqual(2, m.Count); m.Find(Vector3.zero, out x); Assert.AreEqual("c", x.Said);
            for (int i = 0; i < 40; i++) m.Keep(new WoodFireRig.LastMemory.Answer { At = Vector3.forward * (10f + 3f * i), Said = "n" }); Assert.AreEqual(WoodFireRig.LastMemory.Most, m.Count); Assert.IsFalse(m.Find(Vector3.zero, out _));
        }

        // old words stand only on a fire that looks the same: not out, not without its flame, not down by more than a third
        [TestCase(9f, 3, true)] [TestCase(12f, 5, true)] [TestCase(6.1f, 1, true)] [TestCase(5.9f, 3, false)] [TestCase(9f, 0, false)] [TestCase(0f, 0, false)]
        public void OldWordsStandOnlyOnTheSameFire(float kw, int flaming, bool stands) => Assert.AreEqual(stands, WoodFireRig.LastMemory.Stands(new WoodFireRig.LastMemory.Answer { Said = "a", Says = WoodFireRig.LastState.Yes, Kw = 9f, Burning = 3 }, kw, flaming));
        [Test] public void EmbersWordsGoOnceItFlames() => Assert.IsFalse(WoodFireRig.LastMemory.Stands(new WoodFireRig.LastMemory.Answer { Said = "a", Embers = true, Kw = 0.3f }, 2f, 1));

        // a fire over 0.5 kW with no flame: a branch laid on it that takes longer than 20 s to flame is still in the count
        [Test]
        public void SlowWoodOnAFlamelessFireOverHalfAKilowattCounts()
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Down(w, 1.2f); rig.Last.coldCounts = true; // the count's own patience with slow wood; as the game is set, cold wood waits for its flame
                foreach (var p in w.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].S == SegState.Burning) p.S[i].S = SegState.Ember; w.Step(Dt, Vector2.zero, 0f);
                var at = Hottest(w); w.Pieces.Add(w.Make("branch", 0.6f, at + new Vector3(-0.3f, 0.04f, 0f), at + new Vector3(0.7f, 0.04f, 0f))); w.Step(Dt, Vector2.zero, 0f);
                var g = Big(w); Assert.IsTrue(g.Burning == 0 && g.Kw >= rig.Last.fireKw, $"the test's own fire: {g.Kw:0.00} kW, {g.Burning} flaming"); float kw = g.Kw;
                var long_ = rig.LastWhole(g, 0f, 600f); rig.Last.emberWaitS = rig.Last.flameGoneS; var short_ = rig.LastWhole(g, 0f, 600f);
                float t = 0f; while (Big(w) != null && Big(w).Burning == 0 && t < 120f) { w.Step(Dt, Vector2.zero, 0f); t += Dt; } bool flames = Big(w) != null && Big(w).Burning > 0;
                Debug.Log($"FIREWORDS no flame, {kw:0.00} kW, a wet branch laid on: it {(flames ? "flamed" : "did not flame")} after {t:0.0} s; the count: last flame at {long_.FlameS:0} s; with the old 20 s: {short_.FlameS:0} s");
                Assert.IsTrue(flames && t > 20f, $"the test's own wood is not slow: {t:0.0} s"); Assert.That(long_.FlameS, Is.GreaterThan(0f), "the count never saw it burn"); Assert.AreEqual(0f, short_.FlameS, "20 s would have done: the test proves nothing");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // Lead 12-26: cold wood promises nothing. The same fire, a cold branch laid on it: the count is the count without it; once it has caught, it is longer
        [Test]
        public void AColdLogAddsNothingUntilItHasCaught()
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Down(w, 5f);
                Assert.IsTrue(Big(w).Burning > 0, "the test's own fire has no flame"); float alone = rig.LastWhole(Big(w), 0f, 3600f).FlameS;
                var at = Hottest(w); var p = w.Make("branch", 0.1f, at + new Vector3(-0.3f, 0.04f, 0f), at + new Vector3(0.7f, 0.04f, 0f)); w.Pieces.Add(p); var g = Big(w);
                float cold = rig.LastWhole(g, 0f, 3600f).FlameS; rig.Last.coldCounts = true; float asItWas = rig.LastWhole(g, 0f, 3600f).FlameS; rig.Last.coldCounts = false;
                float t = 0f; while (!p.AnyHot && t < 120f) { w.Step(Dt, Vector2.zero, 0f); t += Dt; } Assert.IsTrue(p.AnyHot, "the test's own branch never caught"); float caught = rig.LastWhole(Big(w), 0f, 3600f).FlameS;
                Debug.Log($"FIREWORDS cold wood: alone {alone:0} s, a cold branch on it {cold:0} s (as it was: {asItWas:0} s), after it caught ({t:0.0} s) {caught:0} s");
                Assert.AreEqual(alone, cold, 0.01f, "the cold branch counted"); Assert.Greater(asItWas, alone, "the branch would not have counted anyway: the test proves nothing"); Assert.Greater(caught, cold, "caught, it must count");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // Lead 12-26: how much too long is the count while a cold log on the fire draws heat (the count leaves that log out)? The real fire with the log against
        // the count: a thick dry log (if it catches the case proves nothing and is told), and one too wet to catch, which draws heat to the end
        [Test]
        public void AColdLogThatNeverCatchesDoesNotShortenTheFire([Values(10f, 7f, 5f)] float kw, [Values(false, true)] bool soaked)
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); float top = 0f; for (int i = 0; i < 60000 && (top < kw * 1.2f || Kw(w) > kw); i++) { w.Step(Dt, Vector2.zero, 0f); top = Mathf.Max(top, Kw(w)); }
                Assume.That(Big(w) != null && Big(w).Burning > 0, $"no such fire: most {top:0.0} kW"); var at = Hottest(w); float r = 0.1f;
                var p = w.MakeOf("round", 20f, 1f, 0.1f, at + new Vector3(-0.5f, r + 0.03f, 0f), at + new Vector3(0.5f, r + 0.03f, 0f)); w.Pieces.Add(p);
                void Wet() { if (soaked) for (int i = 0; i < p.S.Length; i++) p.S[i].Water = p.S[i].Kg * (w.Set.smotherWet + 0.5f); } Wet();
                float said = rig.LastWhole(Big(w), 0f, 7200f).FlameS, t = 0f, last = 0f; bool caught = false; while (t < last + 60f && t < 7200f) { w.Step(Dt, Vector2.zero, 0f); Wet(); t += Dt; caught |= p.AnyHot; if (w.Pieces.Exists(q => q.AnyBurning)) last = t; if (caught) break; }
                float heat = 0f; foreach (var s in p.S) heat = Mathf.Max(heat, s.Heat);
                Debug.Log($"FIREWORDS a cold {(soaked ? "soaked" : "dry")} 20 cm log on {kw} kW: the count without it {said:0} s; the fire {(caught ? $"lit the log after {t:0} s: no measure" : $"was out after {last:0} s, the count {said - last:+0;-0} s; the log's heat at the end {heat:0.00}")}");
                if (!caught) Assert.That(said - last, Is.LessThanOrEqualTo(2f * rig.Last.countStepS), "the count is too long while a cold log draws heat");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // Lead 12-26, the guard: while the sticks burn under two logs, 'lasts' needs the count with the logs 30 cm apart too; after that the plain count
        [Test]
        public void WhileSticksBurnUnderTwoLogsLastsNeedsTheWiderCountToo()
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = new WoodFire(null); w.Set.fuelLastsMul = 3f; typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); var sticks = new System.Collections.Generic.List<WoodPiece>();
                WoodPiece Lay(float cm, Vector3 mid, Vector3 dir) { var p = w.MakeOf(WoodFire.KindOf(cm), cm, 1f, 0.1f, mid - dir * 0.5f, mid + dir * 0.5f); w.Pieces.Add(p); return p; }
                for (int k = 0; k < 6; k++) sticks.Add(Lay(2.5f, new Vector3(0f, 0.015f, -0.35f + 0.14f * k), Vector3.right)); var a = Lay(20f, new Vector3(-0.115f, 0.13f, 0f), Vector3.forward); var b = Lay(20f, new Vector3(0.115f, 0.13f, 0f), Vector3.forward);
                foreach (var p in sticks) for (int i = 0; i < p.S.Length; i++) w.Light(p, p.S[i].At, false);
                float t = 0f; while (t < 120f && !(a.AnyBurning && b.AnyBurning)) { w.Step(Dt, Vector2.zero, 0f); t += Dt; } Assert.IsTrue(a.AnyBurning && b.AnyBurning, "the logs did not catch: the case proves nothing");
                var g = Big(w); var tonight = rig.LastAll(g, 0f, 370f); var far = rig.LastAll(g, 0f, 1200f); Assert.IsTrue(far.Loose); Assert.NotNull(far.Wide); Assert.Greater(far.SureT, 1200f + rig.Last.yesPastS, "the plain count says no by itself: the case proves nothing");
                Debug.Log($"FIREWORDS the guard: logs alight at {t:0} s; dawn in 370 s: plain {tonight.T:0} s, apart {(tonight.Wide != null ? tonight.Wide.T : -1f):0} s; dawn in 1200 s: plain {far.T:0} s, apart {far.Wide.T:0} s");
                Assert.IsTrue(WoodFireRig.LastReaches(tonight, rig.Last.yesPastS), "a night the sticks and the logs' outsides alone outlast"); Assert.IsFalse(WoodFireRig.LastReaches(far, rig.Last.yesPastS), "beyond that the logs apart do not");
                // Lead 12-27: then it is not a no, it cannot be judged yet; and a new yes out of that needs the whole margin
                const WoodFireRig.LastState No = WoodFireRig.LastState.No, Yes = WoodFireRig.LastState.Yes, Unsure = WoodFireRig.LastState.Unsure; float past = rig.Last.yesPastS;
                Assert.AreEqual(Yes, WoodFireRig.LastJudge(tonight, No, past)); foreach (var before in new[] { No, Yes, Unsure }) Assert.AreEqual(Unsure, WoodFireRig.LastJudge(far, before, past), $"only the guard falls short, before it said {before}");
                Assert.AreEqual(rig.Last.unsure, WoodFireRig.LastWordsOf(far, Unsure, rig.Last)); var never = rig.LastAll(g, 0f, 86400f); Assert.AreEqual(No, WoodFireRig.LastJudge(never, Unsure, past), "the plain count falls short: a no, sticks or not");
                WoodFireRig.LastSim Edge(float over, bool wide) => new WoodFireRig.LastSim { Horizon = 100f, T = 100f + over, Wide = wide ? new WoodFireRig.LastSim { Horizon = 100f, T = 50f } : null };
                Assert.AreEqual(No, WoodFireRig.LastJudge(Edge(5f, false), Unsure, past), "the sticks are out, 5 s past dawn: no new yes on less than the margin"); Assert.AreEqual(Yes, WoodFireRig.LastJudge(Edge(5f, false), Yes, past)); Assert.AreEqual(Yes, WoodFireRig.LastJudge(Edge(past, false), Unsure, past)); Assert.AreEqual(Unsure, WoodFireRig.LastJudge(Edge(5f, true), Unsure, past)); Assert.AreEqual(No, WoodFireRig.LastJudge(Edge(5f, true), No, past));
                var slow = rig.LastStart(g, 0f, 1200f); int frames = 0; while (!rig.LastDone(slow, 0.5f)) Assert.Less(++frames, 100000); Assert.AreEqual(far.T, slow.T, 0.01f); Assert.AreEqual(far.Wide.T, slow.Wide.T, 0.01f, "spread over frames it is the same answer");
                rig.Last.apartM = 0f; Assert.IsTrue(WoodFireRig.LastReaches(rig.LastAll(g, 0f, 1200f), rig.Last.yesPastS), "off: the plain count"); rig.Last.apartM = 0.3f;
                foreach (var p in sticks) w.Pieces.Remove(p); w.Step(Dt, Vector2.zero, 0f); var after = rig.LastAll(Big(w), 0f, 1200f); Assert.IsFalse(after.Loose); Assert.IsNull(after.Wide, "the sticks are gone: the plain count alone");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // Lead 12-26: the snow that falls now is in the count. A small fire in snowfall against its count, and the same under a roof
        [Test]
        public void FallingSnowIsInTheCountAndARoofKeepsItOut()
        {
            const float Fall = 9f; float most = 0f; // 3 cm/h x burnSpeed 3, as the fire's step has it over a snow ground
            foreach (int n in new[] { 1, 2, 3, 4, 6 })
            {
                var go = new GameObject("fire words"); go.SetActive(false);
                try
                {
                    var rig = go.AddComponent<WoodFireRig>(); var w = AllAlight(n); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Assert.IsNotNull(Big(w), $"{n} branches: no fire");
                    float dry = rig.LastWhole(Big(w), 0f, 7200f, Dt).FlameS; rig.TonightFallCmH = () => Fall; float snow = rig.LastWhole(Big(w), 0f, 7200f, Dt).FlameS;
                    w.Roofs.Add(new Bounds(Vector3.zero, Vector3.one * 6f)); float roofed = rig.LastWhole(Big(w), 0f, 7200f, Dt).FlameS; w.Roofs.Clear();
                    float t = 0f, last = 0f; while (t < last + 30f && t < 7200f) { w.Step(Dt, Vector2.zero, 0f, Fall); t += Dt; foreach (var p in w.Pieces) if (p.AnyBurning) { last = t; break; } }
                    Debug.Log($"FIREWORDS snowfall on {n} branches alight: the count dry {dry:0.0} s, in the snow {snow:0.0} s, under a roof {roofed:0.0} s; the fire in the snow {last:0.0} s"); most = Mathf.Max(most, dry - snow);
                    Assert.AreEqual(last, snow, 1f, $"{n} branches: the count in the snow against the fire"); Assert.AreEqual(dry, roofed, 0.01f, $"{n} branches: under a roof the snow must not count");
                }
                finally { Object.DestroyImmediate(go); }
            }
            Assert.Greater(most, 5f, "the snow makes no difference to any of them: the case proves nothing");
        }

        // Lead 12-26: a second fire close by, not linked to this one, burns longer: it does not lengthen this one's count
        [Test]
        public void ANeighbourFireDoesNotLengthenTheCount()
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Down(w, 3f); float alone = rig.LastWhole(Big(w), 0f, 7200f).FlameS; var here = Big(w).At;
                var add = new List<WoodPiece>(); for (int k = 0; k < 4; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.right * 0.3f; add.Add(w.Make("branch", 0.1f, here + new Vector3(-1.5f, 0.02f + 0.04f * k, 0f) - d, here + new Vector3(-1.5f, 0.02f + 0.04f * k, 0f) + d)); }
                foreach (var p in add) { w.Pieces.Add(p); for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Water = 0f; p.S[i].Charred = true; } } w.Step(Dt, Vector2.zero, 0f);
                WoodGroup mine = null; foreach (var g in w.Groups) if (!g.Held && (mine == null || (g.At - here).sqrMagnitude < (mine.At - here).sqrMagnitude)) mine = g; Assert.That(w.Groups.Count, Is.GreaterThan(1), "the test's fires are one fire");
                var sim = rig.LastWhole(mine, 0f, 7200f); float t = Dt, own = 0f; while (t < own + 30f && t < 7200f) { w.Step(Dt, Vector2.zero, 0f); t += Dt; foreach (var p in w.Pieces) if (p.AnyBurning && !add.Contains(p)) { own = t; break; } }
                float other = 0f; while (t < 7200f && w.Pieces.Exists(p => add.Contains(p) && p.AnyBurning)) { w.Step(Dt, Vector2.zero, 0f); t += Dt; other = t; }
                Debug.Log($"FIREWORDS two fires: this one alone {alone:0} s, with the neighbour the count says {sim.FlameS:0} s; it flamed {own:0} s, the neighbour {other:0} s; {(sim.Others != null ? sim.Others.Count : 0)} pieces in the copy are the neighbour's");
                Assert.IsTrue(sim.Others != null && sim.Others.Count == add.Count, "the neighbour is not in the copy: the case proves nothing"); Assert.Greater(other, own + 60f, "the neighbour does not burn longer"); Assert.AreEqual(own, sim.FlameS, 5f, "the count against this fire's own flames");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // the Checker 12-26: embers, and a cold branch on a burning neighbour fire. The neighbour lights it: that is not these embers catching
        [Test]
        public void AColdBranchOnANeighbourFireIsNotTheseEmbersCatching()
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Down(w, 0.3f); var here = Big(w).At; var there = here + new Vector3(-1.2f, 0f, 0f);
                for (int k = 0; k < 4; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.right * 0.3f; var p = w.Make("branch", 0.1f, there + Vector3.up * (0.02f + 0.04f * k) - d, there + Vector3.up * (0.02f + 0.04f * k) + d); for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Water = 0f; p.S[i].Charred = true; } w.Pieces.Add(p); }
                var cold = w.Make("branch", 0.1f, there + new Vector3(0f, 0.2f, -0.3f), there + new Vector3(0f, 0.2f, 0.3f)); w.Pieces.Add(cold); w.Step(1e-4f, Vector2.zero, 0f);
                WoodGroup mine = null; foreach (var g in w.Groups) if (!g.Held && (mine == null || (g.At - here).sqrMagnitude < (mine.At - here).sqrMagnitude)) mine = g;
                Assert.That(w.Groups.Count, Is.GreaterThan(1), "the test's fires are one fire"); Assert.IsTrue(WoodFireRig.LastEmbers(mine, rig.Last), "not embers: the case proves nothing"); var sim = rig.LastWhole(mine, 0f, 7200f); var twin = sim.F.Pieces.Find(p => p.Id == cold.Id);
                string says = WoodFireRig.LastWordsOf(sim, WoodFireRig.LastState.No, rig.Last); Debug.Log($"FIREWORDS embers beside a fire with a cold branch on it: it says '{says}'; the branch is in the copy {twin != null}, caught there {twin != null && twin.S[0].Charred}, told as the neighbour's {sim.Others != null && sim.Others.Contains(cold.Id)}");
                Assert.IsNotNull(twin, "the branch is not in the copy: the case proves nothing"); Assert.IsTrue(System.Array.Exists(twin.S, s => s.Charred), "the neighbour did not light it: the case proves nothing"); Assert.AreEqual(rig.Last.embers, says);
            }
            finally { Object.DestroyImmediate(go); }
        }

        // embers under 0.5 kW say so; a cold branch laid on them says "Catching." before it flames, and then it does flame
        [TestCase(0.4f)] [TestCase(0.2f)] [TestCase(0.15f)]
        public void EmbersSaySoAndFreshWoodOnThemIsCatching(float kw)
        {
            var go = new GameObject("fire words"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); var w = Fire(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); Down(w, kw); var L = rig.Last;
                string Say(out WoodFireRig.LastSim sim) { sim = rig.LastWhole(Big(w), 0f, 600f); return WoodFireRig.LastWordsOf(sim, WoodFireRig.LastState.No, L); }
                Assert.IsTrue(WoodFireRig.LastEmbers(Big(w), L), $"{Kw(w):0.00} kW, {Big(w).Burning} flaming"); Assert.AreEqual(L.embers, Say(out _), "embers alone");
                var at = Hottest(w); w.Pieces.Add(w.Make("branch", 0.1f, at + new Vector3(-0.3f, 0.04f, 0f), at + new Vector3(0.7f, 0.04f, 0f))); w.Step(Dt, Vector2.zero, 0f);
                string fed = Say(out var s1); float t = 0f; while (Big(w) != null && Big(w).Burning == 0 && t < 120f) { w.Step(Dt, Vector2.zero, 0f); t += Dt; }
                bool flames = Big(w) != null && Big(w).Burning > 0; Debug.Log($"FIREWORDS embers {kw} kW: fed, it says '{fed}' (the count: last flame at {s1.FlameS:0} s); it {(flames ? "flamed" : "did not flame")} after {t:0.0} s");
                Assert.AreEqual(flames ? L.catching : L.embers, fed, "the words against what the fire did");
                if (kw > 0.18f) Assert.IsTrue(flames, "a branch on these embers flames");
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
