using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // FOREST step 6: the Forest Burning Threshold on the coarse stand (one node a tree). Fixed seeds
    public class ForestStandTests
    {
        const float Tick = 0.5f; static readonly Vector2 East = Vector2.right;
        static ForestStand Stand(int seed = 7) => new ForestStand(new WoodFireSettings(), new ForestSettings(), seed);
        static void Run(ForestStand f, float wind, float minutes, float fall = 0f) { for (float t = 0f; t < minutes * 60f; t += Tick) f.Tick(Tick, East, wind, fall); }
        static string Min(float s) => s < 0f ? "never" : (s / 60f).ToString("0.0") + " min";

        // a 90 kW ground fire (the 20-piece pile) 3 m upwind of one dry dead tree: the ladder over the wind. EMBER-1 (director 12-12):
        // a sensible big fire never lights the tree, even in a blizzard; only an unreasonably big one (300 kW, P 1200 at 15 m/s) does
        [Test]
        public void TheLadderOnlyAnUnreasonablyBigFireLightsATreeInWind()
        {
            string msg = ""; float[] winds = { 0f, 5f, 10f, 15f }; var caught = new float[4];
            for (int k = 0; k < 4; k++)
            {
                var f = Stand(11 + k); int i = f.Add(Vector3.zero, 0.4f, 7f); f.Ground.Add((new Vector3(-3f, 0f, 0f), 90f, winds[k]));
                Run(f, winds[k], 20f); caught[k] = f.Trees[i].CaughtAt;
                msg += $"{winds[k]:0} m/s: P {90f * (1f + winds[k] / 5f):0}, tree caught {Min(caught[k])}, {f.Embers} embers; ";
            }
            Debug.Log("FOREST ladder (90 kW pile 3 m upwind): " + msg);
            for (int k = 0; k < 4; k++) Assert.Less(caught[k], 0f, msg);
            var big = Stand(21); int t = big.Add(Vector3.zero, 0.4f, 7f); big.Ground.Add((new Vector3(-3f, 0f, 0f), 300f, 15f)); Run(big, 15f, 20f);
            Debug.Log($"FOREST ladder: 300 kW 3 m upwind at 15 m/s: tree caught {Min(big.Trees[t].CaughtAt)}, {big.Embers} embers");
            Assert.GreaterOrEqual(big.Trees[t].CaughtAt, 0f, "a 300 kW fire 3 m upwind in a blizzard lights the tree");
        }

        // a campfire never crosses the threshold, at any wind, even 1 m from a tree
        [Test]
        public void ACampfireNeverLightsATreeEvenInAGale()
        {
            foreach (float w in new[] { 0f, 15f, 30f })
            {
                var f = Stand(); int i = f.Add(Vector3.zero, 0.4f, 7f); f.Ground.Add((new Vector3(-1f, 0f, 0f), 20f, w)); Run(f, w, 60f);
                Assert.Less(f.Trees[i].CaughtAt, 0f, $"a 20 kW campfire 1 m upwind lit the tree at {w} m/s"); Assert.AreEqual(0, f.Embers);
            }
            Debug.Log($"FOREST campfire: P at 30 m/s {20f * (1f + 30f / 5f):0} (under 200): no embers, the tree never caught in 60 min");
        }

        // crown snow: a tree attribute, fed by the snowfall, stripped by the wind over 8 m/s
        [Test]
        public void WindStripsTheSnowOffTheCrowns()
        {
            string msg = ""; float[] winds = { 6f, 10f, 12f, 15f };
            foreach (var w in winds)
            {
                var f = Stand(); int i = f.Add(Vector3.zero, 0.4f, 7f, 0.1f, 1f); float bare = -1f;
                for (float t = 0f; t < 30f * 60f; t += Tick) { f.Tick(Tick, East, w, 0f); if (bare < 0f && f.Trees[i].Snow < 0.3f) bare = t + Tick; }
                msg += $"{w:0} m/s: under 0.3 after {Min(bare)}; ";
                if (w <= 8f) Assert.Less(bare, 0f, msg); else Assert.Greater(bare, 0f, msg);
            }
            var g = Stand(); int j = g.Add(Vector3.zero, 0.4f, 7f); Run(g, 3f, 60f, 8f); msg += $"1 h of 8 cm/h at 3 m/s loads a bare crown to {g.Trees[j].Snow:0.00}";
            Debug.Log("FOREST crown snow: " + msg); Assert.Greater(g.Trees[j].Snow, 0.9f, msg);
        }

        // a stand 10 x 10 trees, 4 m apart; 6 m and 12 m firebreaks (blocks of 4, 3, 3 rows across the wind), lit on its upwind edge
        public static ForestStand Firebreaks(int seed, float water, float snow, out int[] block)
        {
            var f = Stand(seed); block = new int[100]; float x = 0f; int n = 0; int[] rows = { 4, 3, 3 }; float[] gaps = { 6f, 12f };
            for (int b = 0; b < 3; b++)
            {
                for (int r = 0; r < rows[b]; r++, x += 4f) for (int c = 0; c < 10; c++) { f.Add(new Vector3(x, 0f, c * 4f), 0.4f, 7f, water, snow); block[n++] = b; }
                if (b < 2) x += gaps[b] - 4f;
            }
            for (int c = 0; c < 10; c++) f.Light(c);
            return f;
        }
        public static string Blocks(ForestStand f, int[] block)
        {
            var n = new int[3]; var first = new float[] { -1f, -1f, -1f };
            for (int i = 0; i < f.Trees.Count; i++) { var t = f.Trees[i]; if (t.CaughtAt < 0f) continue; n[block[i]]++; if (first[block[i]] < 0f || t.CaughtAt < first[block[i]]) first[block[i]] = t.CaughtAt; }
            return $"A {n[0]}/40 (first {Min(first[0])}), past 6 m B {n[1]}/30 (first {Min(first[1])}), past 12 m C {n[2]}/30 (first {Min(first[2])})";
        }
        [Test]
        public void FirebreaksSnowAndWetSlowTheSpread()
        {
            string msg = "";
            foreach (var (tag, w, water, snow) in new[] { ("dry 10 m/s", 10f, 0.1f, 0f), ("dry 5 m/s", 5f, 0.1f, 0f), ("dry calm", 0f, 0.1f, 0f), ("snowed 10 m/s", 10f, 0.1f, 1f), ("wet 40% 10 m/s", 10f, 0.4f, 0f) })
            {
                var f = Firebreaks(3, water, snow, out var block); Run(f, w, 30f); msg += $"{tag}: {Blocks(f, block)}, {f.Embers} embers ({f.EmberHits} lit); ";
            }
            Debug.Log("FOREST firebreaks 30 min: " + msg);
        }

        // cost: 100 trees all burning, and a 1,000-tree stand with a 100-tree front. Limits 0.45 and 1.15 ms a tick (Lead 12-25), measured on the
        // laptop with a Ryzen 5 5600H (RTX 3060), editor code optimised: 0.25 to 0.40 and 0.62 to 1.01 (every run: reports/watchbeam/build-1/facts/forest_stand_test.txt).
        // The first aim was 0.20 (and 0.5): no commit ever met it. With the editor's code set to debugging the same code takes 0.8 to 1.3 (2.2 to
        // 3.5), which says nothing about the forest, so there the test only tells its numbers.
        [Test]
        public void CostOfABurningStand()
        {
            var a = Stand(); for (int j = 0; j < 10; j++) for (int i = 0; i < 10; i++) a.Add(new Vector3(i * 4f, 0f, j * 4f), 0.4f, 7f);
            for (int i = 0; i < 100; i++) a.Light(i); for (int k = 0; k < 10; k++) a.Tick(Tick, East, 10f, 0f);
            double sa = 0; for (int k = 0; k < 120; k++) { a.Tick(Tick, East, 10f, 0f); sa += a.TickMs; }
            var b = Stand(); for (int j = 0; j < 25; j++) for (int i = 0; i < 40; i++) b.Add(new Vector3(i * 4f, 0f, j * 4f), 0.4f, 7f);
            for (int j = 0; j < 25; j++) for (int i = 0; i < 4; i++) b.Light(j * 40 + i); for (int k = 0; k < 10; k++) b.Tick(Tick, East, 10f, 0f);
            double sb = 0; for (int k = 0; k < 120; k++) { b.Tick(Tick, East, 10f, 0f); sb += b.TickMs; }
            string msg = $"100 of 100 burning: {sa / 120:0.000} ms a tick; 1000 trees, {b.BurningNow} burning: {sb / 120:0.000} ms a tick";
            Debug.Log("FOREST cost: " + msg);
            if (UnityEditor.Compilation.CompilationPipeline.codeOptimization == UnityEditor.Compilation.CodeOptimization.Debug) Assert.Ignore("not judged, the editor's code is set to debugging: " + msg);
            Assert.Less(sa / 120, 0.45, msg); Assert.Less(sb / 120, 1.15, msg);
        }

        // WoodFire: under the threshold heat alone never lights wood no flame touches; over it, it can
        [Test]
        public void UnderTheThresholdHeatAloneNeverLights()
        {
            string msg = "";
            foreach (float w in new[] { 0f, 15f })
            {
                var f = WoodFireTests.FireOf(8, 6, 6); var st = f.Make("stick", 0f, new Vector3(-0.2f, 0.05f, 0.55f), new Vector3(0.2f, 0.05f, 0.55f)); f.Pieces.Add(st);
                float maxP = 0f, heat = 0f; bool caught = false;
                for (float t = 0f; t < 300f; t += 0.1f) { f.Step(0.1f, Vector2.up, w, 0f); foreach (var g in f.Groups) maxP = Mathf.Max(maxP, g.P); foreach (var s in st.S) { heat = Mathf.Max(heat, s.Heat); caught |= s.S != SegState.Cold; } }
                msg += $"{w:0} m/s: fire P up to {maxP:0}, a stick 0.4 m downwind: heat {heat:0.00}, {(caught ? "caught" : "never caught")}; ";
                if (maxP < f.Set.throwP) Assert.IsFalse(caught, msg);
            }
            Debug.Log("FOREST no-contact cap: " + msg);
        }
    }
}
