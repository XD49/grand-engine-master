using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // FIRE step 4: falling snow buries an untended fire (the grid's snowfall on its own clock; on the wood it counts x burnSpeed). A strong fire melts what lands on it; embers lose: the snow cools them,
    // wets the wood and covers it; buried wood is out and wet under the snow. The snow is a grid (here a stand-in for the one grid)
    public class WoodFireSnowTests
    {
        const float Dt = 0.1f;
        // flat ground at y 0, 0.25 m points, snow depth per point; falls evenly; the fire melts it in a disc
        sealed class FlatSnow : IWoodSnow
        {
            public const float Cell = 0.25f; public const int N = 33; public readonly float[] D = new float[N * N]; // centred on (0, 0)
            static int I(float x) => Mathf.Clamp(Mathf.RoundToInt(x / Cell) + N / 2, 0, N - 1);
            public float At(float x, float z) => D[I(z) * N + I(x)];
            public float SurfaceAt(Vector2 xz) => At(xz.x, xz.y);
            public float ShelterAt(Vector2 xz) => 0f;
            public void Fall(float m) { for (int k = 0; k < D.Length; k++) D[k] += m; }
            public float Melt(Vector2 xz, float r, float m)
            {
                float vol = 0f;
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    float dx = (i - N / 2) * Cell - xz.x, dz = (j - N / 2) * Cell - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > r) continue;
                    float w = Mathf.SmoothStep(0f, 1f, 1f - d / r), t = Mathf.Min(D[j * N + i], m * Mathf.Clamp01(w / 0.3f)); D[j * N + i] -= t; vol += t * Cell * Cell;
                }
                return vol;
            }
        }
        struct Out { public float OutS, SnowCm, Wet0, Wet, Buried, Kw; public bool Alive; }
        static Out Bury(WoodFire f, float cmPerHour, float minutes)
        {
            var snow = new FlatSnow(); f.Snow = snow; float fall = cmPerHour / 100f / 3600f;
            var o = new Out { OutS = -1f, Wet0 = Wet(f) };
            for (float t = 0f; t < minutes * 60f; t += Dt)
            {
                snow.Fall(fall * Dt); f.Step(Dt, Vector2.right, 0f, cmPerHour);
                if (o.OutS < 0f && !Hot(f)) o.OutS = t + Dt;
            }
            int n = 0, b = 0; foreach (var p in f.Pieces) foreach (var s in p.S) { if (s.S == SegState.Ash) continue; n++; if (s.Buried) b++; }
            o.SnowCm = snow.At(0f, 0f) * 100f; o.Wet = Wet(f); o.Buried = n > 0 ? (float)b / n : 0f; o.Alive = Hot(f); foreach (var g in f.Groups) o.Kw += g.Kw;
            return o;
        }
        // hot = something burning, or an ember still glowing
        static bool Hot(WoodFire f) { foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning || (s.S == SegState.Ember && s.Heat >= 0.3f)) return true; return false; }
        static float Wet(WoodFire f) { float w = 0f, k = 0f; foreach (var p in f.Pieces) foreach (var s in p.S) { w += s.Water; k += s.Kg; } return k > 0f ? w / k : 0f; }
        static void EmberAll(WoodFire f) { foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S != SegState.Ash) { s.S = SegState.Ember; s.Heat = 1f; s.Kg = Mathf.Min(s.Kg, 0.12f * s.Kg0); } p.S[i] = s; } }
        static string Say(string what, Out o) => $"{what}: out {(o.OutS < 0f ? "no" : (o.OutS / 60f).ToString("0.0") + " min")}, snow at the middle {o.SnowCm:0.0} cm, buried {o.Buried:P0}, wet {o.Wet0:P0} -> {o.Wet:P0}, {o.Kw:0.0} kW";

        // burnt-down embers rest lower (thinner); with no snow falling they must not read as covered (12-12: 26-34 % with no snowfall was the full radius measured)
        [Test]
        public void EmbersRestingThinAreNotCoveredWithNoSnowfall()
        {
            var f = WoodFireTests.FireOf(2, 2, 0); EmberAll(f); var snow = new FlatSnow(); f.Snow = snow; float y0 = 0.15f; for (int k = 0; k < snow.D.Length; k++) snow.D[k] = y0;
            foreach (var p in f.Pieces) { float rv = 0f; for (int i = 0; i < p.S.Length; i++) rv = Mathf.Max(rv, WoodFire.SegR(p, i)); p.A.y = p.B.y = y0 + rv; p.Layout(); }
            for (float t = 0f; t < 5f; t += Dt) f.Step(Dt, Vector2.right, 0f, 0f);
            float worst = 0f; foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S != SegState.Ash) worst = Mathf.Max(worst, s.Cover);
            Assert.Less(worst, 0.05f, $"an ember lying on the snow reads {worst:P0} covered");
        }

        // FIRE step 7: a shovel load thrown on a campfire is snow on the grid there (a 0.5 m dome, 0.6 m across): the cover rule puts the
        // flames out; left buried, they go out. SNOW-SMOTHER (director 12-13): buried, it is quenched in quenchS (10 s): dug off after
        // 3 s the embers breathe again; dug off after 30 s it is out for good and wet
        [Test]
        public void ShovelledSnowSmothersAndDiggingOutLetsItBreathe()
        {
            static void Dome(FlatSnow s, float h) { for (int j = 0; j < FlatSnow.N; j++) for (int i = 0; i < FlatSnow.N; i++) { float x = (i - FlatSnow.N / 2) * FlatSnow.Cell, z = (j - FlatSnow.N / 2) * FlatSnow.Cell, d = Mathf.Sqrt(x * x + z * z); if (d < 0.6f) s.D[j * FlatSnow.N + i] += h * (1f - d * d / 0.36f); } }
            static void Clear(FlatSnow s) { for (int k = 0; k < s.D.Length; k++) s.D[k] = 0f; }
            static int Flames(WoodFire f) { int n = 0; foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning) n++; return n; }
            var dug = WoodFireTests.FireOf(4, 3, 2); var left = WoodFireTests.FireOf(4, 3, 2); var late = WoodFireTests.FireOf(4, 3, 2); var sd = new FlatSnow(); var sl = new FlatSnow(); var sz = new FlatSnow(); dug.Snow = sd; left.Snow = sl; late.Snow = sz;
            for (float t = 0f; t < 60f; t += Dt) { dug.Step(Dt, Vector2.right, 0f, 0f); left.Step(Dt, Vector2.right, 0f, 0f); late.Step(Dt, Vector2.right, 0f, 0f); }
            int f0 = Flames(dug); Dome(sd, 0.5f); Dome(sl, 0.5f); Dome(sz, 0.5f);
            for (float t = 0f; t < 3f; t += Dt) { dug.Step(Dt, Vector2.right, 0f, 0f); left.Step(Dt, Vector2.right, 0f, 0f); late.Step(Dt, Vector2.right, 0f, 0f); }
            int fBuried = Flames(dug); bool hotBuried = Hot(dug); Clear(sd);
            for (float t = 0f; t < 27f; t += Dt) { left.Step(Dt, Vector2.right, 0f, 0f); late.Step(Dt, Vector2.right, 0f, 0f); }
            Clear(sz); for (float t = 0f; t < 60f; t += Dt) late.Step(Dt, Vector2.right, 0f, 0f);
            float lateWet = 0f, lateKg = 0f; foreach (var p in late.Pieces) foreach (var s in p.S) { lateWet += s.Water; lateKg += s.Kg; }
            for (float t = 0f; t < 60f; t += Dt) dug.Step(Dt, Vector2.right, 0f, 0f);
            for (float t = 0f; t < 10f * 60f; t += Dt) left.Step(Dt, Vector2.right, 0f, 0f);
            float heat = 0f; foreach (var p in dug.Pieces) foreach (var s in p.S) if (s.S == SegState.Ember) heat = Mathf.Max(heat, s.Heat);
            string msg = $"flames {f0} -> {fBuried} 3 s under a 0.5 m load ({(hotBuried ? "glowing under" : "out")}); dug off, 60 s later: flames {Flames(dug)}, ember heat {heat:0.00}, {(Hot(dug) ? "alight" : "out")}; dug off after 30 s: {(Hot(late) ? "alight" : "out")}, wet {lateWet / Mathf.Max(1e-4f, lateKg):P0}; left buried 10 min: {(Hot(left) ? "alight" : "out")}";
            Debug.Log("FIRE step 7 shovel: " + msg);
            Assert.Greater(f0, 0, msg); Assert.AreEqual(0, fBuried, msg); Assert.IsTrue(hotBuried, msg); Assert.IsTrue(Hot(dug), msg); Assert.IsFalse(Hot(left), msg);
            Assert.IsFalse(Hot(late), msg); Assert.GreaterOrEqual(lateWet / Mathf.Max(1e-4f, lateKg), 0.35f, msg);
        }

        [Test]
        public void AStrongFireMeltsTheSnowEmbersAreBuriedOutAndWet()
        {
            var camp = Bury(WoodFireTests.FireOf(4, 3, 2), 8f, 10f);
            var e = WoodFireTests.FireOf(2, 2, 0); EmberAll(e); var embers = Bury(e, 8f, 120f);
            var none = WoodFireTests.FireOf(2, 2, 0); EmberAll(none); none.Snow = new FlatSnow(); float noneOut = -1f; for (float t = 0f; t < 45f * 60f; t += Dt) { none.Step(Dt, Vector2.right, 0f, 0f); if (noneOut < 0f && !Hot(none)) noneOut = t + Dt; }
            string msg = Say("campfire 10 min in a blizzard's 8 cm/h", camp) + "; " + Say("embers 2 h in 8 cm/h", embers) + $"; embers with no snow: out after {noneOut / 60f:0.0} min";
            Debug.Log("FIRE step 4 snow: " + msg);
            Assert.IsTrue(camp.Alive, msg); Assert.Less(camp.SnowCm, 1f, msg);
            Assert.IsFalse(embers.Alive, msg); Assert.Less(embers.OutS, noneOut * 0.8f, msg); Assert.LessOrEqual(embers.Wet, 1.001f, msg); Assert.Greater(embers.Buried, 0.3f, msg); Assert.Greater(embers.Wet, embers.Wet0 + 0.05f, msg);
            Assert.Greater(embers.SnowCm, 10f, msg);
        }
    }
}
