using System.Collections.Generic;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.Playground
{
    // ANIM-2 (director 12-22: "I need to see how it works in real terrain"): the climb yard of the playground, south of the lanes' run-up. He walks it with the normal controls and camera.
    //   - a height ladder of plain blocks, 0.4 to 3.2 m every 0.2 m (where each climb begins and where it is refused)
    //   - the same ladder nine more times with the tops tilted 10 / 20 / 30 degrees toward him, away from him and sideways
    //   - real shapes that are in the project: the stair model, built wall and floor pieces, the crash site's hull, and a square of generated land (PlaygroundPatch, laid into the ground by the course)
    //   - three named empty slots for the Level Designer's rocks (a model put at Resources/Playground/<slot name> is stood there with its colliders; nothing is modelled in code)
    public static class PlaygroundYard
    {
        public const float Depth = 110f, ZMin = -PlaygroundCourse.RunUpM - 8f - Depth, Row0Z = ZMin + 11f, RowPitch = 8f, BlockX0 = 6f, BlockPitch = 3f, BlockW = 2f, BlockD = 3f;
        public const float PatchX = 58f, PatchZ = ZMin + 46f, ShapesX = 58f;
        public static readonly float[] Tilts = { 10f, 20f, 30f }; public static readonly string[] Dirs = { "toward you", "away from you", "sideways" };
        public static readonly string[] RockSlots = { "RockSlot_Waist", "RockSlot_1p6m", "RockSlot_Tall" };
        public static Vector3 Start => new Vector3(BlockX0 - 3f, 0f, ZMin + 4f);
        public struct Block { public string Name; public float X, ZFront, H, Tilt; public int Dir, Row; public Collider Col; } // Dir 0 level, 1 toward, 2 away, 3 sideways
        public struct Shape { public string Name; public Vector3 At, Face; public float H; } // a place to try a climb: stand at At, climb along Face
        public static readonly List<Block> Blocks = new List<Block>(); public static readonly List<Shape> Shapes = new List<Shape>(); public static readonly List<string> Missing = new List<string>();
        public static int Heights => Mathf.RoundToInt((3.2f - 0.4f) / 0.2f) + 1;
        public static float RowZ(int row) => Row0Z + RowPitch * row;

        // ANIM-3 (director 12-23: 'jump from one ground to another ledge and catch'): beside the lane Play begins on, to his left and a few steps back: a 2.2 m block to jump from (Space at its side takes him up), across 2.5 m
        // a block as high (ahead) and one 0.5 m higher (behind)
        public const float GapX = -3.5f, GapW = 2f, GapH = 2.2f, GapM = 2.5f, GapUpM = 0.5f; public static readonly Vector2 GapFromZ = new Vector2(-9.5f, -6.5f), GapLevelZ = new Vector2(-4f, -2f), GapUpZ = new Vector2(-14f, -12f);
        public static float GapAtX { get; private set; } public static float GapGroundY { get; private set; }
        public static void Gaps(Transform root, float laneX, System.Func<float, float, float> ground, System.Action<string, Vector3, Quaternion, float> sign)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "gap block" }; m.SetColor("_BaseColor", new Color(0.36f, 0.4f, 0.44f)); m.SetFloat("_Smoothness", 0.1f); float x = GapAtX = laneX + GapX, g = GapGroundY = ground(laneX - 1.5f, -8f);
            void Box(string n, Vector2 z, float h) { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = n; go.transform.SetParent(root, false); go.transform.localScale = new Vector3(GapW, h + 0.5f, z.y - z.x); go.transform.position = new Vector3(x, g + (h - 0.5f) * 0.5f, (z.x + z.y) * 0.5f); go.GetComponent<Renderer>().sharedMaterial = m; sign($"{h:0.0} m", new Vector3(x + GapW * 0.5f + 0.45f, g + 0.04f, (z.x + z.y) * 0.5f), Quaternion.Euler(90f, 0f, 0f), 0.45f); }
            Box("gap, jump from here", GapFromZ, GapH); Box("gap, far block level", GapLevelZ, GapH); Box("gap, far block higher", GapUpZ, GapH + GapUpM);
            foreach (float z in new[] { (GapFromZ.y + GapLevelZ.x) * 0.5f, (GapFromZ.x + GapUpZ.y) * 0.5f }) sign($"gap {GapM:0.0} m", new Vector3(x, g + 0.04f, z), Quaternion.Euler(90f, 0f, 0f), 0.4f);
        }

        public static void Build(Transform root, System.Action<string, Vector3, Quaternion, float> sign)
        {
            Blocks.Clear(); Shapes.Clear(); Missing.Clear();
            var yard = new GameObject("Climb yard (ANIM-2)").transform; yard.SetParent(root, false);
            Material Mat(string n, Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); return m; }
            var grey = Mat("yard block", new Color(0.42f, 0.44f, 0.47f)); var warm = Mat("yard block tilted", new Color(0.5f, 0.45f, 0.38f)); var wood = Mat("yard wood", new Color(0.45f, 0.33f, 0.2f)); var dark = Mat("yard dark", new Color(0.15f, 0.12f, 0.1f));
            for (int row = 0; row < 10; row++)
            {
                int dir = row == 0 ? 0 : (row - 1) / 3 + 1; float tilt = row == 0 ? 0f : Tilts[(row - 1) % 3]; float z = RowZ(row);
                sign(row == 0 ? "level tops" : $"top {tilt:0}° {Dirs[dir - 1]}", new Vector3(BlockX0 - 3.5f, 0.03f, z - 1.5f), Quaternion.Euler(90f, 0f, 0f), 0.7f);
                for (int k = 0; k < Heights; k++)
                {
                    float h = 0.4f + 0.2f * k, x = BlockX0 + BlockPitch * k; string name = row == 0 ? $"block {h:0.0} m" : $"block {h:0.0} m top {tilt:0} {Dirs[dir - 1]}";
                    var col = MakeBlock(yard, name, x, z, h, tilt, dir, row == 0 ? grey : warm);
                    Blocks.Add(new Block { Name = name, X = x, ZFront = z, H = h, Tilt = tilt, Dir = dir, Row = row, Col = col });
                    sign($"{h:0.0}", new Vector3(x, 0.03f, z - 1.2f), Quaternion.Euler(90f, 0f, 0f), 0.6f);
                }
            }
            // ---- real shapes ----
            float sz = Row0Z;
            var stair = Resources.Load<GameObject>(GridWall.StairModelPath);
            if (stair)
            {
                var s = Object.Instantiate(stair, yard); s.name = "Stair_v01 (the game's stair model)"; s.transform.position = new Vector3(ShapesX + 2f, 0f, sz + 1f); Solid(s);
                var b = Bounds(s); s.transform.position += Vector3.up * -b.min.y; b = Bounds(s);
                sign("stair model", new Vector3(b.center.x, 0.03f, b.min.z - 1.2f), Quaternion.Euler(90f, 0f, 0f), 0.6f);
                Shapes.Add(new Shape { Name = "stair model, from the front", At = new Vector3(b.center.x, 0f, b.min.z - 0.5f), Face = Vector3.forward, H = b.size.y });
                Shapes.Add(new Shape { Name = "stair model, from its side", At = new Vector3(b.min.x - 0.5f, 0f, b.center.z), Face = Vector3.right, H = b.size.y });
            }
            else Missing.Add("the stair model (Resources/" + GridWall.StairModelPath + ")");
            // built pieces: wall posts one, two and three levels high with floor units laid on them (the game's own GridWall / GridFloor makers)
            for (int lv = 1; lv <= 3; lv++)
            {
                float x0 = ShapesX + 10f + (lv - 1) * 6f, zf = sz + 0.5f, top = lv * GridWall.LevelH;
                for (int i = 0; i < 3; i++) for (int line = 0; line < 2; line++) for (int y = 0; y < lv; y++)
                {
                    var w = GridWall.Make(yard, new Vector3(x0 + i, y * GridWall.LevelH, zf + line * 2f), 0f, wood, dark, null);
                    w.Shape(new[] { i < 2, i > 0, false, false }, y < lv - 1);
                }
                for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) GridFloor.Make(yard, new Vector3(x0 + i, 0f, zf + 0.25f + j), top + GridFloor.Thick, 0f, 1f, wood);
                sign($"built wall + floor, {lv} high", new Vector3(x0 + 1f, 0.03f, zf - 1.6f), Quaternion.Euler(90f, 0f, 0f), 0.5f);
                Shapes.Add(new Shape { Name = $"built wall and floor, {lv} level{(lv > 1 ? "s" : "")}", At = new Vector3(x0 + 1f, 0f, zf - 0.85f), Face = Vector3.forward, H = top + GridFloor.Thick });
            }
            // the crash site's hull (the Level Designer's grey box the game uses), east of everything: it is big
            var crash = Resources.Load<GameObject>("CrashWatch/CrashSite_v02");
            if (crash)
            {
                var c = Object.Instantiate(crash, yard); c.name = "CrashSite_v02 (the game's crash site)"; c.transform.position = Vector3.zero; Solid(c);
                var b = Bounds(c); c.transform.position = new Vector3(PatchX + 62f + b.extents.x - b.center.x, -b.min.y, ZMin + 12f + b.extents.z - b.center.z); CrashBounds = Bounds(c);
                sign("crash site hull", new Vector3(CrashBounds.center.x, 0.03f, CrashBounds.min.z - 1.5f), Quaternion.Euler(90f, 0f, 0f), 0.9f);
            }
            else Missing.Add("the crash site model (Resources/CrashWatch/CrashSite_v02)");
            // the Level Designer's rocks: three named slots, empty until the models are in
            for (int i = 0; i < RockSlots.Length; i++)
            {
                var slot = new GameObject(RockSlots[i]).transform; slot.SetParent(yard, false); slot.position = new Vector3(ShapesX + 30f + 7f * i, 0f, sz + 2f);
                var model = Resources.Load<GameObject>("Playground/" + RockSlots[i]);
                if (model)
                {   // the rock's near-vertical face looks to -z (toward where he comes from); its sides lean 70-78 degrees; the tall one's back is a 45 degree slope
                    var r = Object.Instantiate(model, slot); r.name = model.name; r.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * r.transform.localRotation; Solid(r); var b = Bounds(r); // turned half round: as imported the near-vertical face looks to +z
                    Shapes.Add(new Shape { Name = RockSlots[i] + ", front", At = new Vector3(b.center.x, 0f, b.min.z - 0.5f), Face = Vector3.forward, H = b.size.y });
                    Shapes.Add(new Shape { Name = RockSlots[i] + ", left side", At = new Vector3(b.min.x - 0.5f, 0f, b.center.z), Face = Vector3.right, H = b.size.y });
                    Shapes.Add(new Shape { Name = RockSlots[i] + ", right side", At = new Vector3(b.max.x + 0.5f, 0f, b.center.z), Face = Vector3.left, H = b.size.y });
                    Shapes.Add(new Shape { Name = RockSlots[i] + ", back", At = new Vector3(b.center.x, 0f, b.max.z + 0.5f), Face = Vector3.back, H = b.size.y });
                }
                else Missing.Add(RockSlots[i] + " (a rock from the Level Designer; the slot is empty)");
                sign(model ? RockSlots[i] : RockSlots[i] + " (empty)", new Vector3(slot.position.x, 0.03f, slot.position.z - 2f), Quaternion.Euler(90f, 0f, 0f), 0.45f);
            }
            sign("generated land", new Vector3(PatchX + 4f, 0.03f, PatchZ - 1.5f), Quaternion.Euler(90f, 0f, 0f), 0.9f);
        }
        public static Bounds CrashBounds;
        static void Solid(GameObject g) { foreach (var mf in g.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh && !mf.GetComponent<Collider>()) mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh; }
        static Bounds Bounds(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.zero); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

        /// <summary>The top's height at a point of a block (x across, d = metres in from the front face)</summary>
        public static float TopAt(Block b, float x, float d) { float t = Mathf.Tan(b.Tilt * Mathf.Deg2Rad); return b.Dir == 1 ? b.H + d * t : b.Dir == 2 ? Mathf.Max(0.05f, b.H - d * t) : b.Dir == 3 ? b.H + (x - b.X) * t : b.H; }
        public static float DepthOf(float h, float tilt, int dir) => dir == 2 ? Mathf.Min(BlockD, (h - 0.05f) / Mathf.Tan(tilt * Mathf.Deg2Rad)) : BlockD;
        static Collider MakeBlock(Transform root, string name, float x, float zFront, float h, float tilt, int dir, Material m)
        {
            float t = Mathf.Tan(tilt * Mathf.Deg2Rad), w = BlockW * 0.5f, d = DepthOf(h, tilt, dir);
            float fl = h, fr = h, bl = h, br = h; if (dir == 1) { bl = br = h + d * t; } else if (dir == 2) { bl = br = h - d * t; } else if (dir == 3) { fl = bl = h - w * t; fr = br = h + w * t; }
            var go = new GameObject(name); go.transform.SetParent(root, false); go.transform.position = new Vector3(x, 0f, zFront);
            Vector3 a0 = new Vector3(-w, -0.3f, 0f), a1 = new Vector3(w, -0.3f, 0f), a2 = new Vector3(w, -0.3f, d), a3 = new Vector3(-w, -0.3f, d);
            Vector3 t0 = new Vector3(-w, fl, 0f), t1 = new Vector3(w, fr, 0f), t2 = new Vector3(w, br, d), t3 = new Vector3(-w, bl, d);
            var v = new List<Vector3>(); var tri = new List<int>();
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s) { int n = v.Count; v.Add(p); v.Add(q); v.Add(r); v.Add(s); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            Quad(t0, t3, t2, t1); Quad(a0, t0, t1, a1); Quad(a1, t1, t2, a2); Quad(a2, t2, t3, a3); Quad(a3, t3, t0, a0); Quad(a0, a1, a2, a3);
            var mesh = new Mesh { name = name }; mesh.SetVertices(v); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = m;
            var mc = go.AddComponent<MeshCollider>(); mc.convex = true; mc.sharedMesh = mesh; return mc;
        }
    }
}
