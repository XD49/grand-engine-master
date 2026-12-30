using System;
using System.Text;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // HEAT-1 wood: wood takes its heat through HeatRule's shared step and keeps every one of its own rules, bit for bit. One standard fire
    // (three kindling, three sticks, two split logs, a match), stepped 0.1 s for 40 minutes in two weathers: each piece's catch time, when the
    // fire is out, the felt warmth at 1 m, and a running hash of every segment's heat and wood. The fingerprints were taken on the code before
    // the change (survival/trunk-next 923c1fb4a's WoodFire) and must stay exactly the same.
    public class WoodHeatSameTests
    {
        const float Dt = 0.1f;

        static string Run(float windMs, float fallCmH)
        {
            var f = new WoodFire(new WoodFireSettings());
            WoodPiece Lay(string kind, Vector3 a, Vector3 b) { var p = f.Make(kind, 0.1f, a, b); f.Pieces.Add(p); return p; }
            WoodPiece first = null;
            for (int k = 0; k < 3; k++) { var p = Lay("twig", new Vector3(-0.2f, 0.01f + 0.01f * k, -0.1f + 0.1f * k), new Vector3(0.2f, 0.01f + 0.01f * k, 0.1f - 0.1f * k)); first ??= p; }
            for (int k = 0; k < 3; k++) Lay("stick", new Vector3(-0.3f + 0.3f * k, 0.04f, -0.3f), new Vector3(0.3f - 0.3f * k, 0.04f, 0.3f));
            Lay("log", new Vector3(-0.22f, 0.1f, 0.05f), new Vector3(0.22f, 0.1f, 0.05f));
            Lay("log", new Vector3(0.05f, 0.16f, -0.22f), new Vector3(0.05f, 0.16f, 0.22f));
            var lit = f.Light(first, first.Mid, true);
            // the eight laid pieces are kept here: a piece burnt to ash leaves f.Pieces, and its last state still counts
            var ps = f.Pieces.ToArray(); int n = ps.Length; var caught = new float[n]; for (int i = 0; i < n; i++) caught[i] = -1f;
            uint hash = 2166136261u; float outAt = -1f; var felt = new StringBuilder();
            int steps = (int)(40f * 60f / Dt);
            for (int t = 1; t <= steps; t++)
            {
                f.Step(Dt, Vector2.right, windMs, fallCmH);
                float now = t * Dt; bool hot = false;
                for (int i = 0; i < n; i++)
                    foreach (var s in ps[i].S)
                    {
                        if (s.S == SegState.Burning && caught[i] < 0f) caught[i] = now;
                        if (s.S == SegState.Burning || s.S == SegState.Ember) hot = true;
                    }
                if (!hot && outAt < 0f && t > 10) outAt = now;
                if (t % 100 == 0)
                {
                    hash = (hash ^ (uint)f.Pieces.Count) * 16777619u;
                    foreach (var p in ps) foreach (var s in p.S)
                    {
                        hash = (hash ^ (uint)BitConverter.SingleToInt32Bits(s.Heat)) * 16777619u;
                        hash = (hash ^ (uint)BitConverter.SingleToInt32Bits(s.Kg)) * 16777619u;
                    }
                }
                if (t % 3000 == 0) felt.Append(f.FeltC(new Vector3(1f, 1f, 0f)).ToString("R")).Append(' ');
            }
            var o = new StringBuilder($"lit {lit}; caught");
            foreach (var c in caught) o.Append(' ').Append(c.ToString("R"));
            o.Append($"; out {outAt:R}; felt {felt}; hash {hash:x8}");
            return o.ToString();
        }

        // taken on the code before the change: run of 9e4f0ccf1 (30 Dec 14:03, gate folder's WoodFire.cs and HeatRule.cs = the commit's blobs). The fire is not out at 40 min (embers): out -1
        const string LightWind = "lit Lit; caught 0.1 6 6 8.3 8.3 8.3 17 17; out -1; felt 52.4692154 44.72752 24.6512413 24.6512413 24.6512413 21.1449413 11.0410118 5.51810837 ; hash a05d9652";
        const string WindAndSnow = "lit Lit; caught 0.1 6.9 6.9 9.3 9.400001 9.400001 16.6 16.6; out -1; felt 32.9025764 32.9025764 32.9025764 32.9025764 32.9025764 32.9025764 13.9680338 4.48364735 ; hash e36c4469";

        [Test]
        public void AStandardFireInALightWindIsTheSameToTheLastBit() => Check(Run(2f, 0f), LightWind, "light wind 2 m/s");

        [Test]
        public void AStandardFireInWindAndFallingSnowIsTheSameToTheLastBit() => Check(Run(6f, 2f), WindAndSnow, "wind and snow");

        [Test]
        public void TheStandardFireIsStableRunToRun()
        {
            Assert.AreEqual(Run(2f, 0f), Run(2f, 0f), "two runs of the same code, light wind 2 m/s");
            Assert.AreEqual(Run(6f, 2f), Run(6f, 2f), "two runs of the same code, wind and snow");
        }

        static void Check(string got, string want, string what)
        {
            Debug.Log($"WOODHEAT {what}: {got}");
            if (want.Length == 0) return; // the BEFORE run: it only prints
            Assert.AreEqual(want, got, what);
        }
    }
}
