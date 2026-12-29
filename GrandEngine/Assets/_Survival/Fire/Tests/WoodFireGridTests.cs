using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // PERF-1: the grid heat pass and grid fire groups give the same burn as the old all-pairs passes (OldPass), and cost less
    public class WoodFireGridTests
    {
        const float Dt = 0.1f;
        static WoodPiece Lay(WoodFire f, string kind, float cm, float len, Vector3 mid, float yawDeg, float wet = 0.1f)
        {
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f); var p = f.MakeOf(kind, cm, len, wet, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static void Burn(WoodPiece p, int from, int to) { for (int i = from; i < Mathf.Min(to, p.S.Length); i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } }
        // a crib (4 layers of 4 logs), a 50-piece bonfire, 20 felled trunks lying close (some crossing) lit at one end; three spots apart
        static WoodFire Lays()
        {
            var f = new WoodFire(new WoodFireSettings()); var rng = new System.Random(7);
            float R() => (float)rng.NextDouble();
            for (int l = 0; l < 4; l++) for (int k = 0; k < 4; k++) { var p = Lay(f, "log", 11f, 0.45f, new Vector3((k - 1.5f) * 0.13f * (l % 2 == 0 ? 1f : 0f), 0.06f + 0.11f * l, (k - 1.5f) * 0.13f * (l % 2 == 0 ? 0f : 1f)), l % 2 == 0 ? 0f : 90f); if (l == 0 && k < 2) Burn(p, 0, 9); }
            var b = new Vector3(6f, 0f, 0f); string[] kinds = { "log", "branch", "stick", "round" }; int[] counts = { 20, 15, 10, 5 }; float[] cms = { 11f, 4f, 2f, 25f }, lens = { 0.45f, 1f, 0.7f, 0.4f };
            for (int k = 0; k < 4; k++) for (int n = 0; n < counts[k]; n++)
                { var p = Lay(f, kinds[k], cms[k], lens[k], b + new Vector3((R() - 0.5f) * 1.2f, 0.05f + R() * 0.6f, (R() - 0.5f) * 1.2f), R() * 360f, 0.08f + R() * 0.2f); if (n < 3) Burn(p, 0, 9); }
            var t = new Vector3(0f, 0f, 8f);
            for (int n = 0; n < 20; n++) { var p = Lay(f, "trunk", 40f, 7f, t + new Vector3((n % 5) * 1.1f, 0.2f + (n / 10) * 0.4f, (n / 5) * 0.9f), n < 10 ? 0f : 75f + n); if (n % 4 == 0) Burn(p, 0, 4); }
            return f;
        }
        static void Step(WoodFire f, int n, float windMs) { for (int k = 0; k < n; k++) f.Step(Dt, new Vector2(0.6f, 0.8f), windMs, 0f); }

        [TestCase(0f), TestCase(6f)]
        public void GridSameAsOld(float windMs)
        {
            var a = Lays(); var b = Lays(); a.OldPass = true; b.OldPass = false;
            int lit = 0;
            for (int step = 0; step < 600; step++)
            {
                Step(a, 1, windMs); Step(b, 1, windMs);
                if (step % 50 != 49) continue;
                Assert.AreEqual(a.Pieces.Count, b.Pieces.Count, $"pieces at step {step}");
                for (int k = 0; k < a.Pieces.Count; k++)
                {
                    var pa = a.Pieces[k]; var pb = b.Pieces[k];
                    for (int i = 0; i < pa.S.Length; i++)
                    {
                        var x = pa.S[i]; var y = pb.S[i]; string at = $"{pa.Kind} {k}/{i} step {step}";
                        Assert.AreEqual(x.S, y.S, "state " + at); Assert.AreEqual(x.CanCatch, y.CanCatch, "can catch " + at);
                        Assert.AreEqual(x.Heat, y.Heat, 1e-5f, "heat " + at); Assert.AreEqual(x.Kg, y.Kg, 1e-6f + 1e-5f * x.Kg0, "kg " + at);
                        Assert.AreEqual(x.Water, y.Water, 1e-6f + 1e-5f * x.Kg0, "water " + at); Assert.AreEqual(x.Q, y.Q, 1e-5f + 1e-5f * Mathf.Abs(x.Q), "heat in " + at);
                        if (x.S == SegState.Burning) lit++;
                    }
                }
                Assert.AreEqual(a.Groups.Count, b.Groups.Count, $"fires at step {step}");
                for (int g = 0; g < a.Groups.Count; g++) { Assert.AreEqual(a.Groups[g].Kw, b.Groups[g].Kw, 1e-3f, $"fire {g} kW at step {step}"); Assert.AreEqual(a.Groups[g].Segs, b.Groups[g].Segs, $"fire {g} segments"); }
            }
            Assert.Greater(lit, 100, "the lays must really burn (else the test proves nothing)");
        }

        // a piece moved far from any fire by the rig (not by the model) has its heat worked out on the next step
        [Test]
        public void MovedPieceWakes()
        {
            var f = new WoodFire(new WoodFireSettings()); var fire = Lay(f, "log", 11f, 0.45f, new Vector3(0f, 0.06f, 0f), 0f); Burn(fire, 0, 9);
            var far = Lay(f, "log", 11f, 0.45f, new Vector3(5f, 0.06f, 0f), 0f); Step(f, 3, 0f);
            far.A += new Vector3(-4.85f, 0f, 0f); far.B += new Vector3(-4.85f, 0f, 0f); f.Moved(far); Step(f, 1, 0f);
            Assert.Greater(far.S[0].Q, 0f, "beside the fire after the move, heat reaches it on the next step");
        }

        // timing (batch, explicit): ms per step, old vs grid, 100 and 500 felled 40 cm x 7 m trunks on a 4 m grid, all lit / all cold
        [Test, Explicit("timing, run on its own")]
        public void StepCost()
        {
            var lines = new List<string>();
            foreach (int n in new[] { 100, 500 })
                foreach (bool litAll in new[] { false, true })
                    foreach (bool old in new[] { true, false })
                    {
                        var f = new WoodFire(new WoodFireSettings()) { OldPass = old }; int nx = n == 100 ? 10 : 25;
                        for (int k = 0; k < n; k++) { var p = Lay(f, "trunk", 40f, 7f, new Vector3((k % nx) * 4f, 0.2f, (k / nx) * 4f), 45f); if (litAll) Burn(p, 0, 99); }
                        int steps = old && litAll && n == 500 ? 2 : 6; var w = new System.Diagnostics.Stopwatch();
                        f.Step(Dt, Vector2.right, 1f); w.Start(); for (int k = 0; k < steps; k++) f.Step(Dt, Vector2.right, 1f); w.Stop();
                        lines.Add($"STEPCOST {n} trunks {(litAll ? "lit " : "cold")} {(old ? "old " : "grid")}: {w.Elapsed.TotalMilliseconds / steps:0.00} ms a step (heat {f.PartMs[1]:0.00}, fires {f.PartMs[3]:0.00}), {f.Groups.Count} fires");
                    }
            Debug.Log(string.Join("\n", lines));
        }

        // PERF S2: the ground-plane neighbour grid finds every piece that comes within r of a stick (xz), like the all-pairs loop
        [Test]
        public void PiecesNearFindsEveryCloseOne()
        {
            var w = new WoodFire(new WoodFireSettings()); var rng = new System.Random(3);
            for (int k = 0; k < 300; k++)
            {
                var at = new Vector3((float)rng.NextDouble() * 60f, (float)rng.NextDouble(), (float)rng.NextDouble() * 60f);
                var dir = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward; float len = 0.3f + (float)rng.NextDouble() * 7f;
                w.Pieces.Add(w.MakeOf("trunk", 5f + (float)rng.NextDouble() * 40f, len, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f));
            }
            w.BuildNear(); var near = new List<WoodPiece>(); float maxR = 0f; foreach (var p in w.Pieces) maxR = Mathf.Max(maxR, p.R);
            foreach (var p in w.Pieces)
            {
                float r = p.R + maxR; w.PiecesNear(p.A, p.B, r, near);
                var fa = new Vector3(p.A.x, 0f, p.A.z); var fb = new Vector3(p.B.x, 0f, p.B.z);
                foreach (var o in w.Pieces)
                {
                    WoodFire.Closest(fa, fb, new Vector3(o.A.x, 0f, o.A.z), new Vector3(o.B.x, 0f, o.B.z), out var c1, out var c2);
                    if (Vector3.Distance(c1, c2) < p.R + o.R) Assert.IsTrue(near.Contains(o), $"piece {o.Id} touches {p.Id} but was not found");
                }
                Assert.AreEqual(near.Count, new HashSet<WoodPiece>(near).Count, "a piece came twice");
            }
        }

        // PERF S2: the cold fast path in the burn pass gives the same wood, bit for bit, as the full path: lays burning, cold wood
        // around them, falling snow, a roof over part of the bonfire, calm and wind, wet and dry
        [TestCase(0f), TestCase(6f)]
        public void FastPathSameAsFull(float windMs)
        {
            WoodFire Make(bool full)
            {
                var f = Lays(); f.NoFastPath = full; f.Set.coldWoodSleeps = false; /* the fast path alone; sleeping wood has its own tests */ f.Roofs.Add(new Bounds(new Vector3(6f, 1f, 0f), new Vector3(1.2f, 2f, 1.2f)));
                var rng = new System.Random(11); for (int k = 0; k < 40; k++) Lay(f, "log", 11f, 0.45f, new Vector3(-6f + (float)rng.NextDouble() * 20f, 0.06f, -4f + (float)rng.NextDouble() * 16f), k * 37f, 0.05f + 0.4f * (float)rng.NextDouble());
                return f;
            }
            var a = Make(true); var b = Make(false); int fast = 0, lit = 0;
            for (int step = 0; step < 600; step++)
            {
                float fall = step < 300 ? 4f : 0f;
                a.Step(Dt, new Vector2(0.6f, 0.8f), windMs, fall); b.Step(Dt, new Vector2(0.6f, 0.8f), windMs, fall);
                Assert.AreEqual(a.Pieces.Count, b.Pieces.Count, $"pieces at step {step}");
                for (int k = 0; k < a.Pieces.Count; k++)
                    for (int i = 0; i < a.Pieces[k].S.Length; i++)
                    {
                        var x = a.Pieces[k].S[i]; var y = b.Pieces[k].S[i];
                        Assert.IsTrue(x.Equals(y), $"{a.Pieces[k].Kind} {k}/{i} step {step}: full {x.S} heat {x.Heat} water {x.Water} snow {x.SnowKg} / fast {y.S} heat {y.Heat} water {y.Water} snow {y.SnowKg}");
                        if (x.S == SegState.Cold && x.Heat <= 0f && x.Q == 0f) fast++; if (x.S == SegState.Burning) lit++;
                    }
                for (int g = 0; g < a.Groups.Count; g++) Assert.AreEqual(a.Groups[g].Kw, b.Groups[g].Kw, $"fire {g} kW at step {step}");
            }
            Assert.Greater(fast, 10000, "much of the wood must take the fast path (else the test proves nothing)");
            Assert.Greater(lit, 100, "the lays must really burn");
        }

        // LAG-1 B: a wind that differs from place to place and turns; no memory of its answers, so any piece given a wrong wind shows
        sealed class Lee : IWoodSnow
        {
            public float T; public int Asked; public float SurfaceAt(Vector2 p) => 0f; public float Melt(Vector2 p, float r, float m) => 0f;
            public float ShelterAt(Vector2 p) { Asked++; return Mathf.Clamp01(0.5f + 0.5f * Mathf.Sin(p.x * 1.7f + p.y * 0.9f + T * 0.05f)); }
        }
        [TestCase(2f), TestCase(6f), TestCase(12f)]
        public void WindNearHeatSameAsEverywhere(float windMs)
        {
            WoodFire Make(bool near)
            {
                var f = Lays(); f.Set.coldWoodSleeps = false; f.Set.windNearHeat = near; f.Snow = new Lee(); var rng = new System.Random(5);
                for (int k = 0; k < 300; k++) Lay(f, k % 2 == 0 ? "stick" : "twig", k % 2 == 0 ? 3f : 1f, 0.5f, new Vector3(-20f + (float)rng.NextDouble() * 60f, 0.03f, -20f + (float)rng.NextDouble() * 60f), k * 31f);
                return f;
            }
            var a = Make(false); var b = Make(true); int lit = 0, caught = 0;
            for (int step = 0; step < 1500; step++)
            {
                float t = step * Dt; ((Lee)a.Snow).T = ((Lee)b.Snow).T = t; float fall = step < 500 ? 4f : 0f; var to = new Vector2(Mathf.Cos(t * 0.02f), Mathf.Sin(t * 0.02f));
                if (step % 100 == 50) foreach (var f in new[] { a, b }) { var p = f.Pieces.Find(x => x.Kind == "stick" && x.Id == f.Pieces[f.Pieces.Count - 1 - step / 100].Id) ?? f.Pieces[f.Pieces.Count - 1 - step / 100]; var d = new Vector3(6f + (step % 300) * 0.002f, 0.5f, 0f) - p.Mid; p.A += d; p.B += d; } // cold wood is laid onto the fire
                a.Step(Dt, to, windMs, fall); b.Step(Dt, to, windMs, fall); Assert.AreEqual(a.Pieces.Count, b.Pieces.Count, $"pieces at step {step}");
                for (int k = 0; k < a.Pieces.Count; k++) for (int i = 0; i < a.Pieces[k].S.Length; i++)
                {
                    var x = a.Pieces[k].S[i]; var y = b.Pieces[k].S[i]; if (!x.Equals(y)) Assert.Fail($"{a.Pieces[k].Kind} {k}/{i} step {step}: everywhere {x.S} heat {x.Heat} Q {x.Q} / near heat {y.S} heat {y.Heat} Q {y.Q}");
                    if (x.S == SegState.Burning) lit++; if (x.Charred) caught++;
                }
            }
            int na = ((Lee)a.Snow).Asked, nb = ((Lee)b.Snow).Asked; Assert.Greater(lit, 1000); Assert.Less(nb, na * 0.7f, "the switch must really leave wood out"); Debug.Log($"WINDNEAR {windMs} m/s: asked {na} everywhere, {nb} near heat; {lit} burning and {caught} charred parts over the steps, no difference");
        }
        // the drawn wood and the snow on it: what is taken away from the picture, by the set and by the list, piece for piece and in the same order
        [Test]
        public void NotThereSameBySetAndList()
        {
            var f = Lays(); var d = new Dictionary<WoodPiece, int>(); var a = new List<WoodPiece>(); var b = new List<WoodPiece>(); var rng = new System.Random(3); int taken = 0;
            for (int step = 0; step < 200; step++)
            {
                foreach (var p in f.Pieces) d[p] = step;
                for (int k = rng.Next(4); k > 0 && f.Pieces.Count > 0; k--) f.Pieces.RemoveAt(rng.Next(f.Pieces.Count));
                for (int k = rng.Next(4); k > 0; k--) Lay(f, "stick", 3f, 0.5f, new Vector3(rng.Next(9), 0f, rng.Next(9)), rng.Next(360));
                f.Set.quickLookup = false; f.NotThere(d, a); f.Set.quickLookup = true; f.NotThere(d, b); CollectionAssert.AreEqual(a, b, $"step {step}"); taken += a.Count; foreach (var p in b) d.Remove(p);
                Assert.AreEqual(f.Pieces.FindAll(p => d.ContainsKey(p)).Count, d.Count);
            }
            Assert.Greater(taken, 100); Debug.Log($"NOTTHERE {taken} pieces taken away over 200 rounds, the same by set and by list");
        }
        [Test]
        public void PieceSetIsTheList()
        {
            var f = Lays(); var gone = f.Pieces[3]; f.Pieces.RemoveAt(3); var s = f.PieceSet(); Assert.AreEqual(f.Pieces.Count, s.Count); foreach (var p in f.Pieces) Assert.IsTrue(s.Contains(p)); Assert.IsFalse(s.Contains(gone));
        }

        // ---------------- LAG-MEND-A: cold wood with no heat in reach sleeps ----------------
        // the same fires, the same cold wood round them, some of it laid onto the fire as it burns: every part in the same state at every step
        [Timeout(900000), TestCase(2f), TestCase(6f), TestCase(12f)]
        public void SleepingWoodSameAsAwake(float windMs)
        {
            WoodFire Make(bool sleep)
            {
                var f = Lays(); f.Set.coldWoodSleeps = sleep; f.Snow = new Lee(); var rng = new System.Random(5);
                for (int k = 0; k < 300; k++) Lay(f, k % 2 == 0 ? "stick" : "twig", k % 2 == 0 ? 3f : 1f, 0.5f, new Vector3(-20f + (float)rng.NextDouble() * 60f, 0.03f, -20f + (float)rng.NextDouble() * 60f), k * 31f);
                return f;
            }
            var a = Make(false); var b = Make(true); int lit = 0, asleepMax = 0; float dSnow = 0f, dHeat = 0f;
            for (int step = 0; step < 3000; step++)
            {
                float t = step * Dt; ((Lee)a.Snow).T = ((Lee)b.Snow).T = t; float fall = step % 1000 < 500 ? 4f : 0f; var to = new Vector2(Mathf.Cos(t * 0.02f), Mathf.Sin(t * 0.02f));
                if (step % 100 == 50) { int k = a.Pieces.Count - 1 - step / 100; foreach (var f in new[] { a, b }) { var p = f.Pieces[k]; var d = new Vector3(6f + (step % 300) * 0.002f, 0.5f, 0f) - p.Mid; p.A += d; p.B += d; } }
                a.Step(Dt, to, windMs, fall); b.Step(Dt, to, windMs, fall); Assert.AreEqual(a.Pieces.Count, b.Pieces.Count, $"pieces at step {step}"); asleepMax = Mathf.Max(asleepMax, b.Sleepers);
                for (int k = 0; k < a.Pieces.Count; k++) for (int i = 0; i < a.Pieces[k].S.Length; i++)
                {
                    var x = a.Pieces[k].S[i]; var y = b.Pieces[k].S[i]; if (x.S == SegState.Burning) lit++;
                    dHeat = Mathf.Max(dHeat, Mathf.Abs(x.Heat - y.Heat)); if (!b.Pieces[k].Resting) dSnow = Mathf.Max(dSnow, Mathf.Abs(x.SnowKg - y.SnowKg));
                    if (x.S != y.S || Mathf.Abs(x.Heat - y.Heat) > 1e-3f || Mathf.Abs(x.Kg - y.Kg) > 1e-5f || Mathf.Abs(x.Q - y.Q) > 1e-3f) Assert.Fail($"{a.Pieces[k].Kind} {k}/{i} step {step}: awake {x.S} heat {x.Heat} kg {x.Kg} Q {x.Q} / sleeping {y.S} heat {y.Heat} kg {y.Kg} Q {y.Q}");
                }
            }
            Assert.Greater(lit, 1000); Assert.Greater(asleepMax, 200, "the switch must really put wood to sleep");
            Debug.Log($"SLEEP {windMs} m/s: {a.Pieces.Count} pieces left in both, up to {asleepMax} asleep, {lit} burning parts over the steps, all in the same state; heat apart at most {dHeat:0.0000000}, snow on woken wood {dSnow:0.0000000} kg");
        }
        // worst case 1: a cold stick, long asleep, laid against a burning fire (and a fire lit beside a sleeping stick) catches no later
        [TestCase(false), TestCase(true)]
        public void ASleepingStickOnAFireCatchesNoLater(bool fireComes)
        {
            int Caught(bool sleep)
            {
                var f = new WoodFire(new WoodFireSettings { coldWoodSleeps = sleep }) { Snow = new Lee() };
                for (int k = 0; k < 6; k++) Lay(f, "log", 11f, 0.45f, new Vector3(k % 3 * 0.12f, 0.055f + k / 3 * 0.11f, 0f), 0f);
                var stick = f.Make("stick", 0.1f, new Vector3(30f, 0.02f, 0f), new Vector3(30f, 0.02f, 0.6f)); f.Pieces.Add(stick);
                if (!fireComes) for (int k = 0; k < 6; k++) Burn(f.Pieces[k], 0, 9);
                Step(f, 200, 3f); Assert.AreEqual(sleep, stick.Resting, "asleep before the test");
                if (fireComes) for (int k = 0; k < 6; k++) { var p = f.Pieces[k]; p.A += new Vector3(30f, 0f, 0.3f); p.B += new Vector3(30f, 0f, 0.3f); Burn(p, 0, 9); }
                else { stick.A = new Vector3(0.12f, 0.24f, -0.3f); stick.B = new Vector3(0.12f, 0.24f, 0.3f); }
                for (int s = 1; s < 1200; s++) { Step(f, 1, 3f); if (stick.AnyBurning) return s; }
                return -1;
            }
            int off = Caught(false), on = Caught(true); Debug.Log($"SLEEP CATCH, {(fireComes ? "a fire lit beside it" : "laid on a fire")}: caught after {off * Dt:0.0} s awake, {on * Dt:0.0} s from sleep");
            Assert.Greater(off, 0); Assert.AreEqual(off, on);
        }
        // TRUNK-MERGE-1 (office): the crash world lights wood from outside the fire's step (CrashWatchRig's fires: Heat 1, Charred, Burning written onto
        // the pieces). A sleeping stick lit that way is awake after the next step and burns as an awake one does
        [Test]
        public void ASleepingStickLitFromOutsideWakes()
        {
            float Left(bool sleep, out bool slept, out bool woke)
            {
                var f = new WoodFire(new WoodFireSettings { coldWoodSleeps = sleep }) { Snow = new Lee() };
                var stick = f.Make("stick", 0.1f, new Vector3(30f, 0.02f, 0f), new Vector3(30f, 0.02f, 0.6f)); f.Pieces.Add(stick);
                Step(f, 200, 3f); slept = stick.Resting;
                for (int i = 0; i < stick.S.Length; i++) { var g = stick.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; stick.S[i] = g; }
                Step(f, 1, 3f); woke = !stick.Resting; Step(f, 100, 3f);
                float kg = 0f; foreach (var s in stick.S) kg += s.Kg; return kg;
            }
            float off = Left(false, out bool s0, out _), on = Left(true, out bool slept, out bool woke);
            Debug.Log($"SLEEP LIT FROM OUTSIDE: asleep before {slept}, awake after one step {woke}; wood left after 10 s {off:0.00000} kg awake, {on:0.00000} kg from sleep");
            Assert.IsFalse(s0, "off: never asleep"); Assert.IsTrue(slept, "asleep before it was lit"); Assert.IsTrue(woke, "awake after one step"); Assert.AreEqual(off, on, 1e-5f);
        }
        // worst case 2: wood lying in falling snow, the snow rising round it: as much on it as before, in small even shares, never all at once
        sealed class Rising : IWoodSnow { public float Top; public float SurfaceAt(Vector2 p) => Top; public float Melt(Vector2 p, float r, float m) => 0f; public float ShelterAt(Vector2 p) => 0f; }
        [TestCase(0f), TestCase(0.04f)]
        public void SleepingWoodGathersItsSnow(float riseM)
        {
            var got = new float[2, 40]; float maxAdd = 0f, end = 0f, maxCover = 0f; int most = 0; var f = new WoodFire[2];
            for (int w = 0; w < 2; w++) { f[w] = new WoodFire(new WoodFireSettings { coldWoodSleeps = w == 1 }) { Snow = new Rising() }; for (int k = 0; k < 40; k++) Lay(f[w], "stick", 4f, 0.7f, new Vector3(k * 2f, 0.02f, 0f), k * 20f); }
            const int N = 3000; float worst = 0f;
            for (int step = 0; step < N; step++)
            {
                int turned = 0;
                for (int w = 0; w < 2; w++) { ((Rising)f[w].Snow).Top = riseM * step / N; f[w].Step(Dt, new Vector2(1f, 0f), 2f, 6f); for (int k = 0; k < 40; k++) { float kg = f[w].Pieces[k].SnowKg; if (w == 1) { maxAdd = Mathf.Max(maxAdd, kg - got[1, k]); if (kg != got[1, k]) turned++; } got[w, k] = kg; } }
                if (step > 20) most = Mathf.Max(most, turned);
                for (int k = 0; k < 40; k++) { worst = Mathf.Max(worst, Mathf.Abs(got[0, k] - got[1, k])); maxCover = Mathf.Max(maxCover, Mathf.Abs(f[0].Pieces[k].S[0].Cover - f[1].Pieces[k].S[0].Cover)); }
            }
            for (int k = 0; k < 40; k++) end = Mathf.Max(end, Mathf.Abs(got[0, k] - got[1, k]));
            Debug.Log($"SLEEP SNOW, snow rising {riseM * 100f:0} cm: {got[0, 0]:0.0000} kg awake, {got[1, 0]:0.0000} kg asleep on a stick after {N * Dt:0} s; apart at most {worst:0.00000} kg on the way, {end:0.00000} at the end; one share {maxAdd:0.00000} kg; {most} of 40 pieces at most in one step; cover apart at most {maxCover:0.000}");
            Assert.Greater(f[1].Sleepers, 35); Assert.Less(worst, 0.02f * got[0, 0] + 1e-4f); Assert.LessOrEqual(most, 6);
        }
    }
}
