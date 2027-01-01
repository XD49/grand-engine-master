using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace GE.Survival.Core.Tests
{
    // GROUND-GARBAGE-1: the nine readers between the points give the same number as before, to the last bit, and make no garbage.
    // The old form lives here only: one shared method that is handed the point's reader.
    public class GroundReadersSameTests
    {
        static float Old(GroundData d, float x, float z, Func<int, int, float> at)
        {
            float fx = Mathf.Clamp((x - d.Origin.x) / d.Cell, 0f, d.Nx - 1.0001f), fz = Mathf.Clamp((z - d.Origin.y) / d.Cell, 0f, d.Nz - 1.0001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(at(i, j), at(i + 1, j), u), Mathf.Lerp(at(i, j + 1), at(i + 1, j + 1), u), v);
        }

        // a rough land: slopes, snow with a packed base, a lake with thick ice, thin ice and open water
        static GroundData Land(Vector2 origin, int nx, int nz, float cell, int seed)
        {
            var r = new System.Random(seed);
            float F() => (float)r.NextDouble();
            var d = new GroundData(origin, nx, nz, cell);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float g = 100f + Mathf.Sin(i * 0.37f) * 3f + Mathf.Cos(j * 0.23f) * 2f + F() * 0.7f, snow = F() < 0.1f ? 0f : F() * 1.3f;
                bool lake = (i - nx / 3) * (i - nx / 3) + (j - nz / 2) * (j - nz / 2) < 30;
                d.SetGenerated(i, j, lake ? g - 2f : g, snow, GroundKind.FrozenSoil, lake ? (F() < 0.4f ? 0f : F() * 0.5f) : 0f);
                d.SetGeneratedPacked(i, j, snow * F());
                if (lake) d.SetWater(i, j, g - 0.5f);
            }
            return d;
        }
        // dug, filled, ice broken and grown, snow cleared, trodden and pressed
        static void Dig(GroundData d, int seed)
        {
            var r = new System.Random(seed);
            float F() => (float)r.NextDouble();
            for (int k = 0; k < d.Nx * d.Nz / 3; k++)
            {
                int i = r.Next(d.Nx), j = r.Next(d.Nz);
                if (k % 4 == 0) d.SetSnow(i, j, F() * 0.8f, F() * 0.6f);
                else d.SetEdit(i, j, new CellEdit { Ground = F() * 3f - 2f, Snow = F() * 1.6f - 0.8f, Ice = F() * 0.6f - 0.3f, Packed = F() * 0.5f });
            }
        }
        static int Same(GroundData d, string what, int seed, int places)
        {
            var r = new System.Random(seed);
            var names = new[] { "GroundHeight", "SurfaceHeight", "SnowDepth", "IceThickness", "FirmHeight", "LooseDepth", "WaterDepth", "PackedDepth", "PressedDepth" };
            var now = new Func<float, float, float>[] { d.GroundHeight, d.SurfaceHeight, d.SnowDepth, d.IceThickness, d.FirmHeight, d.LooseDepth, d.WaterDepth, d.PackedDepth, d.PressedDepth };
            var at = new Func<int, int, float>[] { d.GroundAt, d.SurfaceAt, d.SnowAt, d.IceAt, d.FirmAt, d.LooseAt, d.WaterDepthAt, d.PackedAt, d.PressedAt };
            float x0 = d.Origin.x, z0 = d.Origin.y, sx = d.SizeX, sz = d.SizeZ; int asked = 0;
            void One(float x, float z)
            {
                for (int k = 0; k < 9; k++)
                {
                    float a = now[k](x, z), b = Old(d, x, z, at[k]);
                    if (BitConverter.SingleToInt32Bits(a) != BitConverter.SingleToInt32Bits(b)) Assert.Fail($"{what}: {names[k]}({x:R}, {z:R}) is {a:R}, the old form gives {b:R}");
                    asked++;
                }
            }
            // anywhere on the map and up to a third of it outside
            for (int n = 0; n < places; n++) One(x0 + ((float)r.NextDouble() * 1.66f - 0.33f) * sx, z0 + ((float)r.NextDouble() * 1.66f - 0.33f) * sz);
            // on the points themselves, on the four edges, at and just past the corners, and far outside
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) One(x0 + i * d.Cell, z0 + j * d.Cell);
            float e = d.Cell * 1e-4f;
            foreach (float x in new[] { x0 - 1e6f, x0 - d.Cell, x0 - e, x0, x0 + e, x0 + sx * 0.5f, x0 + sx - d.Cell, x0 + sx - e, x0 + sx, x0 + sx + e, x0 + sx + d.Cell, x0 + 1e6f })
                foreach (float z in new[] { z0 - 1e6f, z0 - d.Cell, z0 - e, z0, z0 + e, z0 + sz * 0.5f, z0 + sz - d.Cell, z0 + sz - e, z0 + sz, z0 + sz + e, z0 + sz + d.Cell, z0 + 1e6f })
                    One(x, z);
            return asked;
        }

        [Test]
        public void TheNineReadersGiveTheOldNumberToTheLastBit_Undug()
        {
            int asked = Same(Land(new Vector2(-37.5f, 412.25f), 41, 33, 0.5f, 7), "undug, 0.5 m cells", 11, 4000)
                      + Same(Land(new Vector2(1536f, -2048f), 17, 29, 2f, 8), "undug, 2 m cells", 12, 2000)
                      + Same(Land(Vector2.zero, 2, 2, 1f, 9), "the smallest ground, 2 by 2", 13, 300);
            Assert.Greater(asked, 60000, "places asked (each with nine readers)");
        }

        [Test]
        public void TheNineReadersGiveTheOldNumberToTheLastBit_Dug()
        {
            var a = Land(new Vector2(-37.5f, 412.25f), 41, 33, 0.5f, 7); Dig(a, 21);
            var b = Land(new Vector2(1536f, -2048f), 17, 29, 2f, 8); Dig(b, 22);
            int asked = Same(a, "dug, 0.5 m cells", 31, 4000) + Same(b, "dug, 2 m cells", 32, 2000);
            // and the same ground once more after more digging: nothing is kept from the first asking
            Dig(a, 23); asked += Same(a, "dug twice, 0.5 m cells", 33, 2000);
            Assert.Greater(asked, 80000, "places asked (each with nine readers)");
        }

        [Test]
        public void TheNineReadersMakeNoGarbage()
        {
            var d = Land(new Vector2(-37.5f, 412.25f), 41, 33, 0.5f, 7); Dig(d, 21);
            float sum = 0f;
            Action ask = () =>
            {
                for (int n = 0; n < 500; n++)
                {
                    float x = -40f + n * 0.05f, z = 410f + n * 0.04f;
                    sum += d.GroundHeight(x, z) + d.SurfaceHeight(x, z) + d.SnowDepth(x, z) + d.IceThickness(x, z) + d.FirmHeight(x, z) + d.LooseDepth(x, z) + d.WaterDepth(x, z) + d.PackedDepth(x, z) + d.PressedDepth(x, z);
                }
            };
            ask(); // the first asking may still compile
            Assert.That(() => ask(), Is.Not.AllocatingGCMemory());
            Assert.IsFalse(float.IsNaN(sum));
        }
    }
}
