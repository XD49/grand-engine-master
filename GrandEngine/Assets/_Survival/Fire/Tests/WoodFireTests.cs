using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // FIRE-WOOD-1: the fire lives on the wood (segments); catching takes real seconds and no wood; a campfire dries wood beside it
    public class WoodFireTests
    {
        const float Dt = 0.1f;
        static void Run(WoodFire f, float s, float wind = 0f, float snow = 0f) { for (float t = 0f; t < s; t += Dt) f.Step(Dt, Vector2.right, wind, snow); }
        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg, float wet = 0.1f)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f); var p = f.Make(kind, wet, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static void LightAll(WoodFire f) { foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } }
        // a crossed pile: logs and branches in layers, all burning, settled for 20 s
        public static WoodFire FireOf(int logs, int branches, int sticks)
        {
            var f = new WoodFire(new WoodFireSettings()); float y = 0.05f; int n = 0;
            for (int k = 0; k < logs; k++) { Lay(f, "log", new Vector3(((k % 2) - 0.5f) * 0.18f, y + 0.09f * (k / 2), 0f), (k / 2) % 2 == 0 ? 0f : 90f); n++; }
            for (int k = 0; k < branches; k++) Lay(f, "branch", new Vector3(0f, y + 0.1f + 0.04f * k, ((k % 2) - 0.5f) * 0.1f), 45f + 90f * k);
            for (int k = 0; k < sticks; k++) Lay(f, "stick", new Vector3(((k % 2) - 0.5f) * 0.06f, y + 0.12f + 0.02f * k, 0f), 30f * k);
            LightAll(f); Run(f, 20f); return f;
        }
        static float TotalKw(WoodFire f) { float k = 0f; foreach (var g in f.Groups) k += g.Kw; return k; }
        static float CatchS(WoodFire f, WoodPiece p, float maxS = 300f, float wind = 0f)
        {
            for (float t = 0f; t < maxS; t += Dt) { f.Step(Dt, Vector2.right, wind); foreach (var s in p.S) if (s.S == SegState.Burning) return t + Dt; }
            return -1f;
        }
        static void EmberAll(WoodFire f) { foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S != SegState.Ash) { s.S = SegState.Ember; s.Heat = 1f; s.Kg = Mathf.Min(s.Kg, 0.12f * s.Kg0); } p.S[i] = s; } }
        // HELD-CATCH (director 12-13): a dry stick held with its end 0.3 m into a ~15 kW fire catches about as fast as the same stick
        // lying in the same place; the fire takes no heat back from the held one
        static float CatchInFire(bool held, out float kw)
        {
            var f = FireOf(1, 2, 2); kw = TotalKw(f); WoodGroup big = null; foreach (var g in f.Groups) if (big == null || g.Kw > big.Kw) big = g;
            var dir = Vector3.right; var tip = big.At + dir * Mathf.Max(0f, big.Radius - 0.3f) + Vector3.up * 0.15f;
            var p = f.Make("stick", 0.12f, tip + dir * 0.7f, tip); p.Held = held; f.Pieces.Add(p);
            for (float t = 0f; t < 300f; t += Dt) { f.Step(Dt, Vector2.right, 0f); if (p.AnyBurning) return t + Dt; }
            return -1f;
        }
        [Test]
        public void AHeldStickCatchesInTheFireLikeALyingOne()
        {
            float held = CatchInFire(true, out float kw), lying = CatchInFire(false, out _);
            Debug.Log($"HELD-CATCH: fire {kw:0.0} kW; a dry stick 0.3 m in: held catches in {held:0.0} s, lying in {lying:0.0} s");
            Assert.Greater(lying, 0f, "the lying stick catches"); Assert.Greater(held, 0f, "the held stick catches");
            Assert.That(held / lying, Is.InRange(0.67f, 1.5f), "held and lying close");
        }

        static WoodFire SmallLay(out WoodPiece twig)
        {
            var f = new WoodFire(new WoodFireSettings());
            twig = Lay(f, "twig", new Vector3(0f, 0.01f, 0f), 0f); Lay(f, "twig", new Vector3(0f, 0.025f, 0f), 60f); Lay(f, "stick", new Vector3(0f, 0.04f, 0f), 120f); Lay(f, "stick", new Vector3(0f, 0.06f, 0f), 30f);
            f.Light(twig, twig.Mid, true); return f;
        }
        static float FlamingKw(WoodFire f) { float k = 0f; foreach (var g in f.Groups) k += g.Kw - g.EmberKw; return k; }

        [Test]
        public void ABiggerFireCatchesALogFasterEmbersAloneMayNotCatchARound()
        {
            float T(int lg, int br, int st, out float kw) { var f = FireOf(lg, br, st); kw = TotalKw(f); var p = Lay(f, "log", new Vector3(0f, 0.3f, 0f), 20f); return CatchS(f, p, 300f); }
            float big = T(4, 3, 2, out var kBig), mid = T(1, 2, 2, out var kMid), tiny = T(0, 0, 2, out var kTiny);
            string msg = $"log: {big:0.0} s in {kBig:0} kW, {mid:0.0} s in {kMid:0} kW, {tiny:0.0} s in {kTiny:0.0} kW";
            var e = FireOf(2, 2, 0); EmberAll(e); var round = Lay(e, "round", new Vector3(0f, 0.25f, 0f), 20f); float tr = CatchS(e, round, 300f);
            msg += $"; a round on embers alone: {(tr < 0f ? "never in 5 min" : tr.ToString("0") + " s")}";
            Debug.Log("FIRE-WOOD-1 catch by size: " + msg);
            Assert.Less(big, mid * 0.75f, msg); Assert.IsTrue(tiny < 0f || tiny > mid * 1.5f, msg);
            // SURE-CATCH (WORLD-CW-11, director 12-22): fresh wood on hot embers now always catches, only slower than on a flame (it was: never)
            Assert.Greater(tr, mid, msg); Assert.LessOrEqual(tr, new WoodFireSettings().sureCatchEmberS * 2f, msg);
        }

        // SURE-CATCH (WORLD-CW-11): a fresh piece laid on hot embers ends in flame; on a dead (cold, burnt) fire nothing happens;
        // burnt wood gets no sure catch (two dying pieces do not relight each other); in a gale the sure catch is off
        [Test]
        public void AFreshPieceOnHotEmbersAlwaysCatchesOnADeadFireNever()
        {
            var set = new WoodFireSettings();
            var e = FireOf(0, 2, 0); EmberAll(e); var st = Lay(e, "stick", new Vector3(0f, 0.08f, 0f), 20f); float onEmbers = CatchS(e, st, 300f);
            var d = FireOf(0, 2, 0); foreach (var p in d.Pieces) for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.S = SegState.Cold; g.Heat = 0f; g.Charred = true; p.S[i] = g; }
            var st2 = Lay(d, "stick", new Vector3(0f, 0.08f, 0f), 20f); float onDead = CatchS(d, st2, 120f);
            var c = FireOf(0, 2, 0); EmberAll(c); var st3 = Lay(c, "log", new Vector3(0f, 0.12f, 0f), 20f); for (int i = 0; i < st3.S.Length; i++) { var g = st3.S[i]; g.Charred = true; st3.S[i] = g; }
            c.Set.sureCatchS = 0f; var o = FireOf(0, 2, 0); o.Set.sureCatchS = 0f; EmberAll(o); var st4 = Lay(o, "log", new Vector3(0f, 0.12f, 0f), 20f);
            float burntLog = CatchS(c, st3, 120f), oldRuleLog = CatchS(o, st4, 120f);
            string msg = $"fresh stick on hot embers {onEmbers:0.0} s, on a dead fire {onDead:0.0}; a log on branch embers by the old rule {oldRuleLog:0.0}, burnt log {burntLog:0.0}";
            Debug.Log("SURE-CATCH: " + msg);
            Assert.Greater(onEmbers, 0f, msg); Assert.LessOrEqual(onEmbers, set.sureCatchEmberS + 2f, msg); Assert.Less(onDead, 0f, msg);
        }

        // EMBER-TIME (WORLD-CW-11): a fire of two thin wreck pieces (1.8 cm x 1.1 m, the world's fuelLastsMul 3): how long its embers stay
        // hot after the last flame, a fresh piece laid on them half way brings the flame back, and two fresh pieces laid on at once
        // (a quick double feed) both catch: the fire burns low for a while, it does not die
        static WoodPiece Lath(WoodFire f, float y, float yaw) { var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 0.55f; var m = new Vector3(0f, y, 0f); var p = f.MakeOf("branch", 1.8f, 1.1f, 0.1f, m - d, m + d); f.Pieces.Add(p); return p; }
        static WoodFire LathFire() { var f = new WoodFire(new WoodFireSettings { fuelLastsMul = 3f }); Lath(f, 0.009f, -12f); Lath(f, 0.027f, 12f); LightAll(f); return f; }
        static bool Any(WoodFire f, SegState st) { foreach (var p in f.Pieces) foreach (var g in p.S) if (g.S == st) return true; return false; }
        static float RunUntilNo(WoodFire f, SegState st, float wind, float maxS = 6000f) { float t = 0f; while (Any(f, st) && t < maxS) { f.Step(Dt, Vector2.right, wind); t += Dt; } return t; }
        [Test]
        public void EmbersStayHotAFreshPieceBringsTheFireBackADoubleFeedDoesNotKillIt()
        {
            string msg = "";
            foreach (float wind in new[] { 0f, 1.5f, 4f })
            {
                var f = LathFire(); float flameS = RunUntilNo(f, SegState.Burning, wind), emberS = RunUntilNo(f, SegState.Ember, wind);
                var h = LathFire(); RunUntilNo(h, SegState.Burning, wind); Run(h, emberS * 0.5f, wind); var fresh = Lath(h, 0.045f, 35f); float back = CatchS(h, fresh, 300f, wind);
                var l = LathFire(); RunUntilNo(l, SegState.Burning, wind); Run(l, emberS + 30f, wind); var late = Lath(l, 0.045f, 35f); float dead = CatchS(l, late, 120f, wind);
                msg += $"wind {wind:0.0} m/s: flames {flameS:0} s ({flameS / 50f:0.0} game h), embers hot {emberS:0} s more ({emberS / 50f:0.0} game h); a fresh piece half way catches in {back:0.0} s; after the embers are cold {dead:0.0} | ";
                Assert.Greater(emberS, 0f, msg); Assert.Greater(back, 0f, msg); Assert.Less(dead, 0f, msg);
            }
            // the double feed: the fire burnt down to half its heat, two fresh pieces on at once
            var d = LathFire(); Run(d, 2f); float kw0 = TotalKw(d); float t0 = 0f; while (TotalKw(d) > 0.5f * kw0 && t0 < 3000f) { d.Step(Dt, Vector2.right, 0f); t0 += Dt; }
            float before = TotalKw(d); var p1 = Lath(d, 0.045f, 35f); var p2 = Lath(d, 0.063f, -35f); float c1 = -1f, c2 = -1f, low = before, t = 0f;
            for (; t < 600f; t += Dt) { d.Step(Dt, Vector2.right, 0f); low = Mathf.Min(low, TotalKw(d)); if (c1 < 0f && p1.AnyBurning) c1 = t; if (c2 < 0f && p2.AnyBurning) c2 = t; if (c1 >= 0f && c2 >= 0f && t > c2 + 30f) break; }
            msg += $"double feed at {before:0.0} kW: the pieces catch after {c1:0.0} s and {c2:0.0} s, the fire's lowest {low:0.0} kW, then {TotalKw(d):0.0} kW";
            Debug.Log("EMBER-TIME: " + msg);
            Assert.GreaterOrEqual(c1, 0f, msg); Assert.GreaterOrEqual(c2, 0f, msg); Assert.Greater(TotalKw(d), before, msg);
        }

        // EMBER-HOLD (WORLD-CW-20): fresh wood laid on the last seconds of a glow still catches; with the rule off it does not (the old way);
        // soaked wood, burnt wood and a full gale hold nothing: the embers die at their own time
        [Test]
        public void TheLastEmbersHoldUntilFreshWoodOnThemCatches()
        {
            float whole; { var f = LathFire(); RunUntilNo(f, SegState.Burning, 0f); whole = RunUntilNo(f, SegState.Ember, 0f); }
            WoodFire Last(bool hold, float left, out WoodPiece p, System.Action<WoodPiece> how = null) { var f = LathFire(); f.Set.emberHolds = hold; RunUntilNo(f, SegState.Burning, 0f); Run(f, whole - left); Assert.IsTrue(Any(f, SegState.Ember), "it still glows"); p = Lath(f, 0.045f, 35f); how?.Invoke(p); return f; }
            string msg = $"the glow lasts {whole:0} s; ";
            foreach (float left in new[] { 7f, 2f, 0.5f })
            {
                var a = Last(true, left, out var pa); float now = CatchS(a, pa, 120f); var b = Last(false, left, out var pb); float old = CatchS(b, pb, 120f);
                msg += $"{left:0.0} s before its end: catches in {now:0.0} s (old rule {old:0.0}); "; Assert.Greater(now, 0f, msg); Assert.LessOrEqual(now, a.Set.sureCatchEmberS * 2f, msg); Assert.Less(old, 0f, msg);
            }
            void Each(WoodPiece p, bool soak) { for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; if (soak) g.Water = 1f * g.Kg; else g.Charred = true; p.S[i] = g; } }
            var w = Last(true, 7f, out _, p => Each(p, true)); float wet = RunUntilNo(w, SegState.Ember, 0f, 600f); var c = Last(true, 7f, out _, p => Each(p, false)); float burnt = RunUntilNo(c, SegState.Ember, 0f, 600f);
            var g0 = Last(true, 7f, out _); float gale = RunUntilNo(g0, SegState.Ember, g0.Set.windStripFullMs + 1f, 600f);
            msg += $"the glow under soaked wood ends after {wet:0.0} s, under burnt wood {burnt:0.0} s, in a gale {gale:0.0} s"; Debug.Log("EMBER-HOLD: " + msg);
            Assert.Less(wet, 60f, msg); Assert.Less(burnt, 60f, msg); Assert.Less(gale, 60f, msg);
        }

        [Test]
        public void ATorchBurnsAboutThreeMinutesTheWindPutsItOut()
        {
            float Torch(float wind)
            {
                var f = new WoodFire(new WoodFireSettings()); var p = Lay(f, "stick", new Vector3(0f, 1f, 0f), 0f); p.Held = true; LightAll(f);
                float t = 0f; while (p.AnyBurning && t < 900f) { f.Step(Dt, Vector2.right, wind); t += Dt; } return t;
            }
            // the game's way: a stick that has burned 20 s in a fire, taken out and held up 2 m away
            float FromFire(float wind)
            {
                var f = FireOf(4, 3, 2); Run(f, 20f); WoodPiece st = null; foreach (var q in f.Pieces) if (q.Kind == "stick" && q.AnyBurning) st = q; if (st == null) return -1f;
                var off = new Vector3(2f, 1f, 0f); st.A += off; st.B += off; st.Layout(); st.Held = true;
                float t = 0f; while (st.AnyBurning && t < 900f) { f.Step(Dt, Vector2.right, wind); t += Dt; } return t;
            }
            float calm = Torch(0f), breeze = Torch(4f), gale = Torch(8f), storm = Torch(15f), taken = FromFire(0f);
            string msg = $"a stick torch: calm {calm / 60f:0.0} min, 4 m/s {breeze / 60f:0.0} min, 8 m/s {gale / 60f:0.00} min, 15 m/s {storm:0} s; taken out of a fire after 20 s: {taken / 60f:0.0} min";
            Debug.Log("FIRE-WOOD-1 " + msg);
            Assert.That(calm / 60f, Is.InRange(2.3f, 4f), msg); Assert.Greater(taken / 60f, 1.1f, msg); // HELD-CATCH 12-13: a held torch now takes the fire's radiant heat 2 m off like a lying stick, it burns a little faster (1.16 min) Assert.Less(gale, calm * 0.6f, msg); Assert.Less(storm, 20f, msg);
        }

        [Test]
        public void WindFeedsABigFireAndStripsASmallOne()
        {
            var calm = FireOf(4, 3, 2); var windy = FireOf(4, 3, 2); Run(calm, 20f); Run(windy, 20f, 8f);
            float kc = FlamingKw(calm), kw = FlamingKw(windy), hc = 0f, hw = 0f; foreach (var g in calm.Groups) hc = Mathf.Max(hc, g.FlameM); foreach (var g in windy.Groups) hw = Mathf.Max(hw, g.FlameM);
            var a = SmallLay(out _); Run(a, 40f); int litCalm = 0; foreach (var p in a.Pieces) if (p.Kind == "stick" && p.S[0].Charred) litCalm++;
            int Lit(float wind) { var b = SmallLay(out _); Run(b, 40f, wind); int n = 0; foreach (var p in b.Pieces) if (p.Kind == "stick" && p.S[0].Charred) n++; return n; }
            int litWind = Lit(8f), litGale = Lit(12f);
            string msg = $"big fire calm {kc:0} kW / {hc:0.00} m, 8 m/s {kw:0} kW / {hw:0.00} m; a small lay's sticks caught: calm {litCalm}, 8 m/s {litWind}, 12 m/s {litGale}";
            Debug.Log("FIRE-WOOD-1 wind: " + msg);
            Assert.Greater(kw, kc * 1.25f, msg); Assert.AreEqual(2, litCalm, msg); Assert.AreEqual(2, litWind, msg); Assert.Less(litGale, 2, msg);
        }

        [Test]
        public void EmbersGlowInTheWindAndDieInABlizzard()
        {
            float Out(float wind, float snow, out float kw10)
            {
                var f = FireOf(3, 2, 0); EmberAll(f); Run(f, 10f, wind, snow); kw10 = TotalKw(f); float t = 10f;
                while (TotalKw(f) > 0.3f && t < 3600f) { f.Step(Dt, Vector2.right, wind, snow); t += Dt; } return t;
            }
            // the game's case: a big fire left to burn till its last flame, then calm or a blizzard on the embers (no shelter)
            float Left(float wind, float snow)
            {
                var f = FireOf(4, 3, 2); float t = 0f; while (FlamingKw(f) > 0f && t < 3600f) { f.Step(Dt, Vector2.right, 0f, 0f); t += Dt; }
                t = 0f; while (f.Groups.Count > 0 && t < 3600f) { f.Step(Dt, Vector2.right, wind, snow); t += Dt; } return t;
            }
            float calm = Out(0f, 0f, out var kc), windy = Out(8f, 0f, out var kw), bliz = Out(15f, 8f, out var kb), leftCalm = Left(0f, 0f), leftBliz = Left(15f, 8f);
            string msg = $"an ember bed: calm {kc:0.0} kW, out after {calm / 60f:0.0} min; 8 m/s {kw:0.0} kW, {windy / 60f:0.0} min; blizzard {kb:0.0} kW, {bliz / 60f:0.0} min; a burned-down fire's embers: calm {leftCalm / 60f:0.0} min, blizzard {leftBliz / 60f:0.0} min";
            Debug.Log("FIRE-WOOD-1 embers: " + msg);
            Assert.Greater(kw, kc * 1.2f, msg); Assert.Less(bliz, calm * 0.6f, msg); Assert.That(leftBliz / 60f, Is.InRange(2f, 3.5f), msg); Assert.Greater(leftCalm, leftBliz * 1.5f, msg);
        }

        [Test]
        public void ThickerCatchesSlowerAndInLeadsRangeInABigFire()
        {
            string msg = ""; float last = 0f;
            foreach (var (kind, lo, hi) in new[] { ("twig", 0.3f, 3f), ("stick", 0.8f, 7f), ("branch", 2f, 14f), ("log", 4f, 35f), ("round", 8f, 70f) })
            {
                var f = FireOf(4, 3, 2); float kw = TotalKw(f); var p = Lay(f, kind, new Vector3(0f, 0.32f, 0f), 20f);
                float t = CatchS(f, p); msg += $"{kind} {t:0.0} s in {kw:0} kW; ";
                Assert.That(t, Is.InRange(lo, hi), $"{kind} on a Big fire catches in real seconds ({msg})"); Assert.Greater(t, last, "thicker slower"); last = t;
            }
            Debug.Log("FIRE-WOOD-1 catch on Big: " + msg);
        }

        [Test]
        public void APieceLosesNoWoodBeforeItCatches()
        {
            var f = FireOf(4, 3, 2); var p = Lay(f, "log", new Vector3(0f, 0.32f, 0f), 20f); float kg0 = p.Kg;
            for (float t = 0f; t < 60f && !p.AnyBurning; t += Dt) { f.Step(Dt, Vector2.right, 0f); if (!p.AnyBurning) Assert.AreEqual(kg0, p.Kg, 1e-6f, "heating takes no wood"); }
            Assert.IsTrue(p.AnyBurning, "and then it burns");
        }

        [Test]
        public void WoodDryingBesideACampfireNeverCatches()
        {
            var f = FireOf(2, 2, 2); float kw = TotalKw(f); Assert.That(kw, Is.InRange(8f, 35f), $"a campfire ({kw:0} kW)");
            var p = Lay(f, "log", new Vector3(0.75f, 0.05f, 0f), 0f, 0.4f); float w0 = p.S[0].Water;
            var q = Lay(f, "log", new Vector3(-1.0f, 0.05f, 0f), 0f, 0.35f); var n = Lay(f, "log", new Vector3(0f, 0.05f, 0.6f), 90f, 0.35f);
            Run(f, 300f); Assert.IsFalse(p.AnyHot || q.AnyHot || n.AnyHot, "five minutes beside it: never caught"); Assert.Less(p.S[0].Water, w0, "but it dried");
            Debug.Log($"FIRE-WOOD-1 drying beside a {kw:0} kW campfire, 5 min: 35% wet log at 0.6 m -> {n.Wet * 100f:0}%, at 1.0 m -> {q.Wet * 100f:0}%");
            Assert.Less(n.Wet, 0.27f, "at 0.6 m it dries visibly"); Assert.Less(n.Wet, q.Wet, "nearer dries faster");
        }

        [Test]
        public void AMatchLightsATwigNotALogAndALayGrowsIntoAFire()
        {
            var f = new WoodFire(new WoodFireSettings());
            var log = Lay(f, "log", new Vector3(0.5f, 0.05f, 0f), 0f); Assert.AreEqual(WoodFire.LightResult.TooThick, f.Light(log, log.Mid, true));
            var t1 = Lay(f, "twig", new Vector3(0f, 0.01f, 0f), 0f); Lay(f, "twig", new Vector3(0f, 0.025f, 0f), 60f); Lay(f, "stick", new Vector3(0f, 0.04f, 0f), 120f); Lay(f, "stick", new Vector3(0f, 0.06f, 0f), 30f);
            Assert.AreEqual(WoodFire.LightResult.Lit, f.Light(t1, t1.Mid, true));
            Run(f, 20f); int lit = 0; foreach (var p in f.Pieces) if (p.AnyHot) lit++;
            Assert.GreaterOrEqual(lit, 3, "the twigs and sticks caught from one match");
        }

        [Test]
        public void AWetPieceSteamsAndCatchesLater()
        {
            var a = FireOf(4, 3, 2); var dry = Lay(a, "branch", new Vector3(0f, 0.32f, 0f), 20f, 0.1f); float td = CatchS(a, dry);
            var b = FireOf(4, 3, 2); var wet = Lay(b, "branch", new Vector3(0f, 0.32f, 0f), 20f, 0.5f); b.Step(Dt, Vector2.right, 0f);
            Assert.Greater(wet.S[0].DryKgS + wet.S[wet.S.Length - 1].DryKgS, 0f, "it steams"); float tw = CatchS(b, wet);
            Assert.Greater(tw, td * 1.5f, $"wet {tw:0.0} s vs dry {td:0.0} s");
        }

        [Test]
        public void ALogAloneGoesOutThreeTogetherKeepBurning()
        {
            var one = new WoodFire(new WoodFireSettings()); Lay(one, "log", Vector3.zero, 0f); LightAll(one); Run(one, 120f);
            Assert.IsFalse(one.Pieces.Count > 0 && one.Pieces[0].AnyBurning, "a lone log loses its flame");
            var three = FireOf(3, 0, 0); Run(three, 60f); int burning = 0; foreach (var p in three.Pieces) if (p.AnyBurning) burning++;
            Assert.GreaterOrEqual(burning, 2, "three logs keep each other going");
        }

        [Test]
        public void AFedFireLastsMinutesAndOneCampIsCheap()
        {
            var f = FireOf(4, 3, 2); float t = 0f; double worst = 0, sum = 0; int n = 0; float flamesTill = 0f;
            while (TotalKw(f) > 0.5f && t < 7200f)
            {
                f.Step(Dt, Vector2.right, 0f); t += Dt; if (t > 1f) { sum += f.StepMs; n++; if (f.StepMs > worst) worst = f.StepMs; }
                foreach (var p in f.Pieces) if (p.AnyBurning) { flamesTill = t; break; }
            }
            double avg = sum / Mathf.Max(1, n);
            Debug.Log($"FIRE-WOOD-1 a Big fire left alone: flames till {flamesTill / 60f:0.0} real min, embers out at {t / 60f:0.0} real min; step avg {avg:0.0000} ms, worst {worst:0.000} ms");
            Assert.That(t / 60f, Is.InRange(5f, 90f), "minutes of real time, not seconds");
            Assert.Less(avg, 0.1, "one camp steps in well under a tenth of a ms");
        }

        [Test]
        public void Readout()
        {
            var o = "";
            foreach (var (name, lg, br, st) in new[] { ("Small", 0, 1, 2), ("Steady", 2, 2, 2), ("Big", 4, 3, 2) })
                foreach (var kind in new[] { "twig", "branch", "log" })
                {
                    var f = FireOf(lg, br, st); var p = Lay(f, kind, new Vector3(0f, 0.3f, 0f), 20f); float t = 0f, caught = -1f; o += $"{name} +{kind}:";
                    foreach (var at in new[] { 0f, 3f, 10f, 30f, 120f })
                    {
                        while (t < at - 1e-4f) { f.Step(Dt, Vector2.right, 0f); t += Dt; if (caught < 0f && p.AnyBurning) caught = t; }
                        float kw = TotalKw(f), fl = 0f; foreach (var g in f.Groups) fl = Mathf.Max(fl, g.FlameM); o += $" {at:0}s {kw:0.0}kW/{fl:0.00}m";
                    }
                    o += $" (caught {caught:0.0}s)\n";
                }
            // the match lay, second by second
            var f2 = new WoodFire(new WoodFireSettings());
            var t1 = Lay(f2, "twig", new Vector3(0f, 0.01f, 0f), 0f); Lay(f2, "twig", new Vector3(0f, 0.025f, 0f), 60f); Lay(f2, "stick", new Vector3(0f, 0.04f, 0f), 120f); Lay(f2, "stick", new Vector3(0f, 0.06f, 0f), 30f);
            f2.Light(t1, t1.Mid, true); o += "lay:";
            for (int k = 0; k <= 20; k++)
            {
                if (k % 2 == 0) { o += $"\n {k}s"; foreach (var p in f2.Pieces) { o += $" {p.Kind}["; foreach (var g in p.S) o += $"{g.S.ToString()[0]}{g.Heat:0.00}/{g.Q:0.00}kW/w{g.Wet:0.00} "; o += "]"; } }
                for (int j = 0; j < 10; j++) f2.Step(Dt, Vector2.right, 0f);
            }
            foreach (var (name, lg, br, st) in new[] { ("Small", 0, 1, 2), ("Steady", 2, 2, 2), ("Big", 4, 3, 2) }) o += $"\n{name} {TotalKw(FireOf(lg, br, st)):0} kW";
            // the pieces: thickness, length, kg, real minutes of flame and to gone, lit inside a Steady fire and left in it
            o += "\npieces (in a Steady fire, left alone with it):";
            foreach (var k in WoodFire.Kinds)
            {
                var f = FireOf(2, 2, 2); var p = Lay(f, k.kind, new Vector3(0f, 0.3f, 0f), 20f); for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; p.S[i] = s; }
                float kg = p.Kg, t = 0f, fl = -1f; while (f.Pieces.Contains(p) && p.AnyHot && t < 7200f) { f.Step(Dt, Vector2.right, 0f); t += Dt; if (fl < 0f && !p.AnyBurning) fl = t; }
                bool gone = !f.Pieces.Contains(p); string left = gone ? "" : $", {p.Kg:0.00} kg charred left";
                o += $"\n {k.kind} {k.cm:0} cm x {k.len:0.00} m {kg:0.000} kg: flames {fl / 60f:0.0} min, {(gone ? "ash" : "out")} at {t / 60f:0.0} min{left}";
            }
            o += $"\nwood per kW: {3f * 60f / new WoodFireSettings().kjPerKg:0.000} kg a minute (x burnSpeed / kjPerKg)";
            Debug.Log("FIRE-WOOD-1 READOUT\n" + o);
        }

        // step 3: a trunk with one end in a campfire burns there; the burning creeps along it slowly (its own flame heats the next
        // part only weakly: thick wood); its far end stays cold (a hand can take it); pushing it in feeds the fire
        static WoodPiece TrunkInto(WoodFire f) { var p = f.Make("trunk", 0.12f, new Vector3(-0.2f, 0.1f, 0f), new Vector3(2.3f, 0.1f, 0f)); f.Pieces.Add(p); return p; }
        static int Front(WoodPiece p) { int k = -1; for (int i = 0; i < p.S.Length; i++) if (p.S[i].S != SegState.Cold || p.S[i].Charred) k = i; return k; }
        static void Push(WoodPiece p, float m) { p.A.x -= m; p.B.x -= m; p.Layout(); }
        [Test]
        public void ATrunkBurnsWhereItTouchesCreepsAlongAndPushingItInFeedsTheFire()
        {
            var f = FireOf(4, 3, 2); var t = TrunkInto(f); string msg = "trunk, one end in a campfire:"; float caught = -1f;
            for (int m = 1; m <= 20; m++)
            {
                for (float s = 0f; s < 60f; s += Dt) { f.Step(Dt, Vector2.right, 0f); if (caught < 0f && t.AnyBurning) caught = (m - 1) * 60f + s; }
                if (m <= 3 || m % 5 == 0) { msg += $" [{m}:"; foreach (var g in t.S) msg += $" {g.S.ToString()[0]}{g.Heat * 100f:0}/{g.Q:0.0}"; msg += "]"; }
                if (m % 5 == 0) msg += $" {m} min: front {(Front(t) + 1) * t.Len / t.S.Length:0.00} m, far end heat {t.S[t.S.Length - 1].Heat * 100f:0}%, {TotalKw(f):0} kW;";
            }
            int front20 = Front(t); float farHeat = t.S[t.S.Length - 1].Heat;
            // the same again, pushed 0.6 m in at 10 and 15 min (against left alone)
            float KwAt(bool push) { var g = FireOf(4, 3, 2); var q = TrunkInto(g); for (int m = 1; m <= 25; m++) { if (push && (m == 11 || m == 16 || m == 21)) Push(q, 0.6f); Run(g, 60f); } return TotalKw(g); }
            float left = KwAt(false), pushed = KwAt(true);
            msg += $" caught after {caught:0} s; at 25 min left alone {left:0.0} kW, pushed in 3 x 0.6 m {pushed:0.0} kW";
            Debug.Log("FIRE-WOOD-1 " + msg);
            Assert.GreaterOrEqual(caught, 0f, msg); Assert.Less(front20, t.S.Length - 2, msg); Assert.Less(farHeat, 0.4f, msg); Assert.Greater(pushed, left * 1.2f, msg);
        }
    }
}
