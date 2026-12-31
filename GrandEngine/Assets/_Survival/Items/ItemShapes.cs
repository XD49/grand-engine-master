using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Items
{
    // ITEMS-1 step 3: the grey shapes (one look per GreyShape, sized by the row's size, grey by its tone). Rocks and the log jam are
    // real objects: a collider and a kinematic Rigidbody with a mass from their volume (a later mob may lift them; Disturb wakes them).
    // The fixed machine gets a collider only. Small things (cobble, twigs, bark, reeds, grass, boughs) have no collider yet (step 4).
    public static class ItemShapes
    {
        public static float RockKgM3 => GE.Survival.Fire.Materials.KgM3("rock", 2600f); // granite-ish (Lead 12-15: ~2600); ONE-WEIGHT-1: Tables/materials.csv
        public static float FrozenLogKgM3 => GE.Survival.Fire.Materials.KgM3("wood_frozen", 700f); // a guess: wet, frozen spruce; ONE-WEIGHT remainder: Tables/materials.csv
        public const float TrunkRadiusM = 0.14f;      // TerrainTrees' stand trees: 24-40 cm at the butt (radius 0.12-0.2), cones
        // SIZE-C (Lead 12-17): edge rocks and boulders drawn and collided x SizeLook.Rock (the root scaled: its parts and its box
        // with it). Their spots, spacing and keys stay; a thing whose spot falls inside a scaled rock is not drawn (ItemsRig)
        public static readonly string[] RockIds = { "edge_rock", "boulder" };
        public static bool IsRock(string id) => System.Array.IndexOf(RockIds, id) >= 0;
        public static float SizeOf(ItemRule row) => row != null && IsRock(row.id) ? GE.Survival.Core.SizeLook.Rock : 1f;
        // the rock's footprint at k: the ellipse of its size's x and z (turned by its yaw), world xz
        public static bool InsideRock(ItemRule rockRow, Vector3 rockAt, float rockYaw, float k, Vector3 p)
        {
            var d = Quaternion.Euler(0f, -rockYaw, 0f) * new Vector3(p.x - rockAt.x, 0f, p.z - rockAt.z);
            float ax = Mathf.Max(0.05f, rockRow.Size.x * 0.5f * k), az = Mathf.Max(0.05f, rockRow.Size.z * 0.5f * k);
            return (d.x / ax) * (d.x / ax) + (d.z / az) * (d.z / az) < 1f;
        }
        static Mesh sphere, cylinder, cube; static readonly Dictionary<int, Material> mats = new Dictionary<int, Material>();

        static Mesh Prim(ref Mesh m, PrimitiveType t)
        {
            if (m) return m; var go = GameObject.CreatePrimitive(t); m = go.GetComponent<MeshFilter>().sharedMesh;
            if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go);
            return m;
        }
        static Material Grey(float g)
        {
            int k = Mathf.RoundToInt(g * 100f); if (mats.TryGetValue(k, out var m) && m) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = $"Item grey {k}", enableInstancing = true };
            m.SetColor("_BaseColor", new Color(g, g, g)); m.SetFloat("_Smoothness", 0.08f); mats[k] = m; return m;
        }

        // LOOT-1: a row with a rarity is drawn in that rarity's colour, every other row in its grey as before
        static readonly Dictionary<Color32, Material> tints = new Dictionary<Color32, Material>();
        static Material Look(ItemRule row)
        {
            if (!Rarities.Colour(row.rarity, out var c)) return Grey(row.grey);
            Color32 k = c; if (tints.TryGetValue(k, out var m) && m) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = $"Item colour {row.rarity}", enableInstancing = true };
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.08f); tints[k] = m; return m;
        }

        // the meshes and every row's material, made once when a land is bound (not while walking: the first material of a kind
        // costs a few ms)
        public static void Warm(ItemTable t)
        {
            Prim(ref sphere, PrimitiveType.Sphere); Prim(ref cylinder, PrimitiveType.Cylinder); Prim(ref cube, PrimitiveType.Cube);
            foreach (var r in t.rows) { Look(r); if (r.shape == GreyShape.Mound) Grey(r.grey * 0.6f); }
            // the first Rigidbody + collider made costs ~6 ms (the physics' first use): pay it here, on the land's own (re)make frame,
            // one of each thing, far below the land
            for (int i = 0; i < t.rows.Count; i++)
            {
                var r = t.rows[i]; if (r.place == Place.TreeItself) continue;
                var go = Make(r, new PlacedItem { Row = i, Id = r.id, Tree = Vector2.zero, HasTree = r.TreeRow }, -10000f, new Vector3(0f, -10000f, 0f));
                if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go);
            }
        }

        // the mass of a thing that is a real object (0 = not one)
        public static float MassKg(ItemRule row)
        {
            var s = row.Size;
            switch (row.shape)
            {
                case GreyShape.Boulder: case GreyShape.HalfSunkRock: return Mathf.PI / 6f * s.x * s.y * s.z * RockKgM3; // an ellipsoid of the size
                case GreyShape.LogPile: { float d = s.y / 2.5f; return 4f * Mathf.PI * d * d * 0.25f * s.x * FrozenLogKgM3; } // the 4 logs drawn
                default: return 0f;
            }
        }

        // Lead 12-15 ruling 2: a thing is made in steps. With `later` given, Make makes only the empty root now and puts each part
        // and the physics in `later`, one step each, for the caller to run across frames within its budget (no single step is more
        // than one primitive or one collider + body). Without it, the whole thing is made at once.
        // a step to run later: one part, or a thing's collider + body (a struct, so steps make no garbage)
        public struct Step
        {
            public bool IsBody; public Transform Parent; public PrimitiveType Type; public Vector3 At, Scale; public Quaternion Rot; public Material Mat; public bool Shadows;
            public ItemRule Row; public ItemThing Thing;
        }
        public static void Run(in Step st)
        {
            if (!st.Parent) return; // the thing went (its cell was dropped) before its parts were made
            if (st.IsBody) Body(st.Row, st.Parent.gameObject, st.Thing); else PartNow(st.Parent, st.Type, st.At, st.Rot, st.Scale, st.Mat, st.Shadows);
        }
        [System.ThreadStatic] static List<Step> later;
        public static GameObject Make(ItemRule row, PlacedItem it, float surfaceY, Vector3 local, List<Step> steps)
        {
            later = steps; try { return Make(row, it, surfaceY, local); } finally { later = null; }
        }
        public static GameObject Make(ItemRule row, PlacedItem it, float surfaceY, Vector3 local)
        {
            var go = new GameObject(row.id); var tr = go.transform; tr.localPosition = local; tr.localRotation = Quaternion.Euler(0f, it.Yaw, 0f);
            // on a tree: drawn against its trunk, facing out (+z outward): boughs reach out from it, bark lies on it
            if (row.place == Place.OnTree && it.HasTree)
            {
                var d = new Vector2(it.At.x, it.At.z) - it.Tree; if (d.sqrMagnitude < 1e-6f) d = Vector2.up; d.Normalize();
                float outM = row.shape == GreyShape.BoughSpray ? row.Size.x * 0.5f + 0.08f : TrunkRadiusM * GE.Survival.Core.SizeLook.Wood + row.Size.z * 0.5f; // SIZE-C: out of the drawn bark
                var w = it.Tree + d * outM; tr.localPosition = local + new Vector3(w.x - it.At.x, 0f, w.y - it.At.z);
                tr.localRotation = Quaternion.LookRotation(new Vector3(d.x, 0f, d.y));
            }
            float rk = SizeOf(row); if (rk != 1f) tr.localScale = Vector3.one * rk; // SIZE-C
            if (DropLook.On && rk == 1f) tr.localScale = DropLook.Of(row); // SMALL-DROPS-LOOK-1
            var th = go.AddComponent<ItemThing>(); th.Key = it.Key; th.Id = row.id; th.Row = it.Row; th.Cx = it.Cx; th.Cz = it.Cz; th.K = it.K; th.Member = it.Member; th.At = new Vector2(it.At.x, it.At.z);
            var s = row.Size; var mat = Look(row); float f = Frac(it.Yaw * 7.31f); // a second number from the yaw (no new draws: keys stay)
            bool small = s.y < 0.2f && s.x < 0.6f;
            switch (row.shape)
            {
                case GreyShape.Pebble: Part(tr, PrimitiveType.Sphere, new Vector3(0f, s.y * 0.3f, 0f), Quaternion.Euler(f * 30f, 0f, 0f), s, mat, !small); break;
                case GreyShape.HalfSunkRock: Part(tr, PrimitiveType.Sphere, Vector3.zero, Quaternion.Euler(0f, 0f, f * 12f - 6f), new Vector3(s.x, s.y * 1.4f, s.z), mat, true); break;
                case GreyShape.Boulder: Part(tr, PrimitiveType.Sphere, new Vector3(0f, s.y * 0.17f, 0f), Quaternion.Euler(f * 14f - 7f, 0f, f * 10f - 5f), s, mat, true); break;
                case GreyShape.LogPile:
                {
                    float d = s.y / 2.5f;
                    for (int k = 0; k < 3; k++) Part(tr, PrimitiveType.Cylinder, new Vector3(0f, d * 0.5f, (k - 1) * s.z * 0.3f), Quaternion.Euler(0f, (k - 1) * 8f * f, 90f), new Vector3(d, s.x * 0.5f, d), mat, true);
                    Part(tr, PrimitiveType.Cylinder, new Vector3(0.3f, d * 1.35f, 0f), Quaternion.Euler(0f, 18f + 20f * f, 90f), new Vector3(d, s.x * 0.45f, d), mat, true);
                    break;
                }
                case GreyShape.ReedTuft: case GreyShape.GrassTuft:
                {
                    int n = row.shape == GreyShape.ReedTuft ? 4 : 5; float w = row.shape == GreyShape.ReedTuft ? 0.025f : 0.04f;
                    for (int k = 0; k < n; k++)
                    {
                        float a = k * Mathf.PI * 2f / n + f, o = s.x * 0.3f, h = s.y * (0.75f + 0.25f * Frac(f * 3.1f + k * 0.37f));
                        Part(tr, PrimitiveType.Cylinder, new Vector3(Mathf.Cos(a) * o, h * 0.5f, Mathf.Sin(a) * o), Quaternion.Euler(Mathf.Sin(a) * 10f, 0f, -Mathf.Cos(a) * 10f), new Vector3(w, h * 0.5f, w), mat, false);
                    }
                    if (row.shape == GreyShape.ReedTuft) Part(tr, PrimitiveType.Sphere, new Vector3(0f, s.y, 0f), Quaternion.identity, new Vector3(0.07f, 0.16f, 0.07f), mat, false);
                    break;
                }
                case GreyShape.TwigBundle:
                    for (int k = 0; k < 4; k++) Part(tr, PrimitiveType.Cylinder, new Vector3(0f, 0.02f + k * 0.01f, (k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 23f * (f - 0.5f), 90f), new Vector3(0.018f, s.x * 0.5f, 0.018f), mat, false);
                    break;
                case GreyShape.BoughSpray: Part(tr, PrimitiveType.Sphere, new Vector3(0f, 0.6f + 1.0f * f, 0f), Quaternion.Euler(12f, 0f, 0f), new Vector3(s.z, s.y, s.x), mat, true); break; // a low bough, out from the trunk, drooping
                case GreyShape.Box: Part(tr, PrimitiveType.Cube, new Vector3(0f, s.y * 0.5f, 0f), Quaternion.identity, s, mat, true); break;
                case GreyShape.BarkFlake: Part(tr, PrimitiveType.Cube, new Vector3(0f, 0.6f + 1.2f * f, 0f), Quaternion.Euler(-4f, 0f, 0f), new Vector3(s.x, s.y, s.z), mat, false); break; // flat on the trunk
                case GreyShape.Pole: Part(tr, PrimitiveType.Cylinder, new Vector3(0f, s.y * 0.5f, 0f), Quaternion.identity, new Vector3(s.x, s.y * 0.5f, s.z), mat, true); break;
                case GreyShape.Mound:
                    Part(tr, PrimitiveType.Sphere, Vector3.zero, Quaternion.identity, new Vector3(s.x, s.y * 2f, s.z), mat, true);
                    Part(tr, PrimitiveType.Cube, new Vector3(s.x * 0.2f, s.y * 0.9f, 0f), Quaternion.Euler(0f, 20f, 35f), new Vector3(0.25f, 1.1f, 0.25f), Grey(row.grey * 0.6f), true); // the part sticking out
                    break;
            }
            // real objects (the rocks, the jam, the machine) get a collider and a body; small things a trigger box (step 4: seen by a
            // ray, picked up, not walked into). Made after the parts (a step of its own when made across frames).
            {
                if (later != null) { later.Add(new Step { IsBody = true, Parent = go.transform, Row = row, Thing = th }); return go; }
                Body(row, go, th);
            }
            return go;
        }

        /// <summary>SMALL-DROPS-LOOK-1: a thing already made takes the fat look's scale (its pick-up box with it)</summary>
        public static void Fit(ItemThing t)
        {
            var rig = t.GetComponentInParent<ItemsRig>(true);
            if (!rig || rig.Table == null || t.Row < 0 || t.Row >= rig.Table.rows.Count) return;
            var row = rig.Table.rows[t.Row];
            if (SizeOf(row) == 1f) t.transform.localScale = DropLook.Of(row);
        }
        static void Body(ItemRule row, GameObject go, ItemThing th)
        {
            var s = row.Size;
            if (row.carry == Carry.Kindling || row.carry == Carry.Pack) { SmallBox(go); return; }
            {
                var box = go.AddComponent<BoxCollider>();
                switch (row.shape)
                {
                    case GreyShape.HalfSunkRock: box.center = new Vector3(0f, s.y * 0.2f, 0f); box.size = new Vector3(s.x * 0.8f, s.y * 0.8f, s.z * 0.8f); break;
                    case GreyShape.Mound: box.center = new Vector3(0f, s.y * 0.4f, 0f); box.size = new Vector3(s.x * 0.85f, s.y * 0.8f, s.z * 0.85f); break;
                    case GreyShape.Boulder: box.center = new Vector3(0f, s.y * 0.17f, 0f); box.size = s * 0.8f; break;
                    default: box.center = new Vector3(0f, s.y * 0.5f, 0f); box.size = s; break;
                }
                float kg = MassKg(row);
                if (kg > 0f) { var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.mass = kg; rb.interpolation = RigidbodyInterpolation.None; th.MassKg = kg; }
            }
        }

        // a trigger box round the drawn parts (in the thing's own frame: it only turns about y, so the parts' boxes are close)
        static void SmallBox(GameObject go)
        {
            var tr = go.transform; bool any = false; var b = new Bounds();
            foreach (Transform c in tr)
            {
                var cb = new Bounds(c.localPosition, Vector3.Scale(c.localScale, PrimSize(c)));
                if (!any) { b = cb; any = true; } else b.Encapsulate(cb);
            }
            if (!any) return;
            var box = go.AddComponent<BoxCollider>(); box.isTrigger = true; box.center = b.center;
            box.size = Vector3.Max(b.size, new Vector3(0.12f, 0.08f, 0.12f)); // small things stay findable
        }
        // the unit primitives' extents: a cylinder is 2 high; spheres and cubes 1 (rotated parts: their largest side, to be safe)
        static Vector3 PrimSize(Transform c)
        {
            var mf = c.GetComponent<MeshFilter>(); bool cyl = mf && mf.sharedMesh == cylinder;
            var v = cyl ? new Vector3(1f, 2f, 1f) : Vector3.one; if (c.localRotation != Quaternion.identity) { float m = Mathf.Max(v.x, v.y, v.z); v = new Vector3(m, m, m); }
            return v;
        }

        static void Part(Transform parent, PrimitiveType t, Vector3 at, Quaternion rot, Vector3 scale, Material mat, bool shadows)
        {
            if (later != null) { later.Add(new Step { Parent = parent, Type = t, At = at, Rot = rot, Scale = scale, Mat = mat, Shadows = shadows }); return; }
            PartNow(parent, t, at, rot, scale, mat, shadows);
        }
        static void PartNow(Transform parent, PrimitiveType t, Vector3 at, Quaternion rot, Vector3 scale, Material mat, bool shadows)
        {
            Mesh mesh = t == PrimitiveType.Sphere ? Prim(ref sphere, t) : t == PrimitiveType.Cylinder ? Prim(ref cylinder, t) : Prim(ref cube, t);
            var go = new GameObject("shape"); var tr = go.transform; tr.SetParent(parent, false); tr.localPosition = at; tr.localRotation = rot; tr.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
        static float Frac(float v) => v - Mathf.Floor(v);
    }
}
