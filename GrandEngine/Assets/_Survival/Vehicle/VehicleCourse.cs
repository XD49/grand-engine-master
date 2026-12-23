using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: the driving ground, one grid of the game's own kind (GroundData, 0.5 m). Lanes run north (+z) from z = 0, side by side along x:
    //   300 m straights 12 m wide: packed, 0.3 m loose, 0.6 m loose, rock, ice
    //   slopes of 30 m at 15, 25, 35 degrees, each packed and with 0.3 m loose, then the sled's two limits from SYS-VEHICLE-1 (21 packed, 16 loose); a flat top, then an easy way down behind
    //   a bump field and a slalom, both on packed snow; a 200 m square of the game's generated land to the east
    // The grid cannot hold a bump under about 1 m, so ridges, rocks and posts are solid objects.
    public sealed class VehicleCourse
    {
        public sealed class Lane
        {
            public string Name;
            public GroundKind Kind = GroundKind.FrozenSoil;
            public float X, Half = 6f, End = 300f, Loose, SlopeDeg;
            public bool Land;
            public float Rise => SlopeM * Mathf.Sin(SlopeDeg * Mathf.Deg2Rad);
            public float Foot => FootZ;
            public float TopZ => FootZ + SlopeM * Mathf.Cos(SlopeDeg * Mathf.Deg2Rad);
        }
        public const float Cell = 0.5f, Pitch = 14f, FootZ = 25f, SlopeM = 30f, TopM = 16f, DownDeg = 12f, PackedM = 0.3f, LooseBedM = 0.1f;
        public const float X0 = -12f, Z0 = -26f, Z1 = 326f, LandX = 234f, LandZ = 10f;

        public readonly List<Lane> Lanes = new List<Lane>();
        public VehicleLand Land;
        public GroundData Data { get; private set; }
        public float X1 => LandX + (Land ? Land.Size : 0f) + 12f;
        public Lane Bumps, Slalom, Square;
        public readonly List<Vector3> Posts = new List<Vector3>();
        /// <summary>The boulder at the end of the bump field: something to crash into</summary>
        public Vector3 Boulder;

        public VehicleCourse(VehicleLand land)
        {
            Land = land;
            Lane Add(string n, float x) { var l = new Lane { Name = n, X = x }; Lanes.Add(l); return l; }
            float at = 0f;
            Lane Next(string n) { var l = Add(n, at); at += Pitch; return l; }
            Next("packed");
            Next("30 cm loose").Loose = 0.3f;
            Next("60 cm loose").Loose = 0.6f;
            Next("rock").Kind = GroundKind.Rock;
            Next("ice").Kind = GroundKind.Ice;
            foreach (var (d, loose) in new[] { (15f, 0f), (15f, 0.3f), (25f, 0f), (25f, 0.3f), (35f, 0f), (35f, 0.3f), (21f, 0f), (16f, 0.3f) })
            {
                var l = Next($"{d:0} deg {(loose > 0f ? "loose" : "packed")}");
                l.SlopeDeg = d;
                l.Loose = loose;
                l.End = l.TopZ + TopM;
            }
            Bumps = Add("bumps", 188f);
            Bumps.Half = 8f;
            Bumps.End = 110f;
            Slalom = Add("slalom", 212f);
            Slalom.Half = 9f;
            Slalom.End = 190f;
            if (!land) return;
            Square = Add("the game's land", LandX + land.Size * 0.5f);
            Square.Land = true;
            Square.Half = land.Size * 0.5f;
            Square.End = LandZ + land.Size;
        }

        Lane At(float x, float z)
        {
            foreach (var l in Lanes) if (!l.Land && Mathf.Abs(x - l.X) <= l.Half + 0.01f) return l;
            return null;
        }
        static float Slope(Lane l, float z)
        {
            if (l == null || l.SlopeDeg <= 0f || z <= FootZ) return 0f;
            if (z <= l.TopZ) return (z - FootZ) * Mathf.Tan(l.SlopeDeg * Mathf.Deg2Rad);
            return Mathf.Max(0f, l.Rise - Mathf.Max(0f, z - l.TopZ - TopM) * Mathf.Tan(DownDeg * Mathf.Deg2Rad));
        }
        public float LandGround(float x, float z)
        {
            if (!Land) return 0f;
            float u = x - LandX, v = z - LandZ, s = Land.Size;
            if (u < 0f || v < 0f || u > s || v > s) return 0f;
            return Land.Sample(u, v) * Mathf.SmoothStep(0f, 1f, Mathf.Min(Mathf.Min(u, s - u), Mathf.Min(v, s - v)) / 25f);
        }

        public GroundData Build()
        {
            int nx = Mathf.CeilToInt((X1 - X0) / Cell) + 1, nz = Mathf.CeilToInt((Z1 - Z0) / Cell) + 1;
            var d = new GroundData(new Vector2(X0, Z0), nx, nz, Cell);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = X0 + i * Cell, z = Z0 + j * Cell;
                if (Land && x >= LandX)
                {
                    float g = LandGround(x, z);
                    float dx = LandGround(x + 1f, z) - LandGround(x - 1f, z), dz = LandGround(x, z + 1f) - LandGround(x, z - 1f);
                    float deg = Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) * 0.5f) * Mathf.Rad2Deg;
                    // the game's born snow (0.2 loose on 0.15 packed), thinner on steep ground, none on rock
                    if (deg > 42f) d.SetGenerated(i, j, g, 0f, GroundKind.Rock);
                    else Snow(d, i, j, g, deg > 30f ? 0.05f : 0.2f, 0.15f);
                    continue;
                }
                var l = At(x, z);
                if (l == null || z < 0f || z > 300f) { Snow(d, i, j, 0f, 0f, PackedM); continue; }
                float h = Slope(l, z);
                if (l.Kind != GroundKind.FrozenSoil) d.SetGenerated(i, j, h, 0f, l.Kind);
                else Snow(d, i, j, h, l.Loose, l.Loose > 0f ? LooseBedM : PackedM);
            }
            return Data = d;
        }
        static void Snow(GroundData d, int i, int j, float ground, float loose, float packed)
        {
            d.SetGenerated(i, j, ground, loose + packed, GroundKind.FrozenSoil);
            d.SetGeneratedPacked(i, j, packed);
        }

        public Vector3 Start(Lane l) => l.Land ? new Vector3(LandX - 8f, 0f, LandZ + Land.Size * 0.5f) : new Vector3(l.X, 0f, -8f);
        public float StartYaw(Lane l) => l.Land ? 90f : 0f;

        // the solid things: made here, as the climb yard's test blocks are (test shapes, not the game's rocks)
        public void Solids(Transform root, Material rock, Material post)
        {
            var parent = new GameObject("Solids (test shapes)").transform;
            parent.SetParent(root, false);
            GameObject Make(PrimitiveType t, string n, Vector3 at, Quaternion rot, Vector3 size, Material m)
            {
                var g = GameObject.CreatePrimitive(t);
                g.name = n;
                g.transform.SetParent(parent, false);
                g.transform.SetPositionAndRotation(at, rot);
                g.transform.localScale = size;
                g.GetComponent<Renderer>().sharedMaterial = m;
                return g;
            }
            float Floor(float x, float z) => Data.SurfaceHeight(x, z);
            // ridges right across, higher and higher
            float[] high = { 0.06f, 0.1f, 0.15f, 0.2f, 0.25f, 0.3f };
            for (int k = 0; k < high.Length; k++)
            {
                const float r = 0.6f;
                float z = 12f + k * 6f;
                Make(PrimitiveType.Cylinder, $"Ridge {high[k] * 100f:0} cm", new Vector3(Bumps.X, Floor(Bumps.X, z) + high[k] - r, z), Quaternion.Euler(0f, 0f, 90f), new Vector3(r * 2f, Bumps.Half * 0.9f, r * 2f), rock);
            }
            // loose rocks to pick a way through; always the same ones
            var rnd = new System.Random(7);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            for (int k = 0; k < 46; k++)
            {
                float x = Bumps.X + R(-7f, 7f), z = R(50f, 95f), wide = R(0.5f, 1.6f), up = R(0.08f, 0.45f);
                var g = Make(PrimitiveType.Sphere, $"Rock {up * 100f:0} cm", new Vector3(x, Floor(x, z), z), Quaternion.Euler(0f, R(0f, 360f), 0f), new Vector3(wide, up * 2f, wide * R(0.7f, 1.2f)), rock);
                // a flattened sphere's own collider stays round (it takes the widest side): its mesh is the true shape
                Object.DestroyImmediate(g.GetComponent<Collider>());
                g.AddComponent<MeshCollider>().convex = true;
            }
            Boulder = new Vector3(Bumps.X, Floor(Bumps.X, 116f), 116f);
            var b = Make(PrimitiveType.Sphere, "Boulder", Boulder, Quaternion.identity, new Vector3(5f, 4.4f, 4f), rock);
            Object.DestroyImmediate(b.GetComponent<Collider>());
            b.AddComponent<MeshCollider>().convex = true;
            for (int k = 0; k < 12; k++)
            {
                var p = new Vector3(Slalom.X, 0f, 20f + k * 14f);
                p.y = Floor(p.x, p.z);
                Posts.Add(p);
                Make(PrimitiveType.Cylinder, "Post", p + Vector3.up * 1.2f, Quaternion.identity, new Vector3(0.3f, 1.2f, 0.3f), post);
            }
        }
    }
}
