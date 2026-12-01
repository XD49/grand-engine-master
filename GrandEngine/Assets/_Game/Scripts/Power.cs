using UnityEngine;

namespace GrandEngine
{
    // v7: the engine powers the factory. Machines inside the power field run (no fuel of their own);
    // outside it they stand still. A burn surges the field (the multiplier is the power level),
    // a ship leaves a surge that fades, a meltdown blacks the factory out. Belts, splitters, racks and chests need no power.
    // v7.1: the field is a zone in front of each open engine side (the engine is 31 tiles wide).
    // It reaches Reach metres out from the wall and runs a little past the engine's corners. Each stage reaches further.
    public static class Power
    {
        public const float BaseReachOld = 24f, ReachPerStage = 8f, Overhang = 6f, SurgeTime = 40f, BlackoutTime = 25f, BurnReach = 0.06f;
        public static float Surge, SurgeMult = 1f, Blackout;
        static readonly LineRenderer[] rings = new LineRenderer[4];
        static float shownR = -1f; static int shownMode = -1, shownSides = -1;

        public static int Stage => Shift.I ? Shift.I.index : 0;
        public static float Level
        {
            get
            {
                if (Blackout > 0) return 0f;
                var e = EngineCore.I;
                if (e && e.Running) return e.Multiplier;
                if (e && e.Cold) return EngineCore.ColdPower; // v8.1: a cold engine runs the factory at half speed
                if (Surge > 0) return Mathf.Lerp(1f, SurgeMult, Surge / SurgeTime);
                return 1f;
            }
        }
        // how far out from the engine wall the field reaches (shown as "field N m")
        public static float BaseReach => Layout.FieldBase; // layout test bed: field_base_m (24 on today's map)
        public static float Radius => (BaseReach + ReachPerStage * Stage) * (1f + BurnReach * Mathf.Max(0, Level - 1f));
        public static float HalfWidth => EngineCore.Half + Overhang;

        public static bool Needs(Building b) => !(b is BeltTile || b is Splitter || b is Crossing || b is Rack || b is Chest || b is EngineCore || b is Wall);
        // ld-buildline A (Locked): field_shape 1 = the square ring lit by quarter; 0 = the old box in front of each open side
        public static int Shape => Knobs.GetI("field_shape", 1);
        static int FaceOf(float x, float z) => Mathf.Abs(z) >= Mathf.Abs(x) ? (z >= 0 ? 0 : 2) : (x >= 0 ? 1 : 3);
        public static bool Covers(Vector3 p)
        {
            if (Shape == 1)
            {
                float m = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z));
                if (m < EngineCore.Half - 0.5f || m > EngineCore.Half + Radius) return false;
                if (Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.z)) < 0.01f) // on the diagonal: either face
                    return EngineCore.SideOpen(p.z >= 0 ? 0 : 2) || EngineCore.SideOpen(p.x >= 0 ? 1 : 3);
                return EngineCore.SideOpen(FaceOf(p.x, p.z));
            }
            float reach = Radius;
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                var d = Grid.Dirs[s];
                float outward = p.x * d.x + p.z * d.y;
                float across = Mathf.Abs(p.x * d.y - p.z * d.x);
                if (outward >= EngineCore.Half - 0.5f && outward <= EngineCore.Half + reach && across <= HalfWidth) return true;
            }
            return false;
        }
        public static float At(Building b) => !Needs(b) ? 1f : Covers(b.Centre) ? Level : 0f;

        public static void OnShip(float mult) { SurgeMult = Mathf.Max(1f, mult); Surge = SurgeTime; }
        public static void OnMeltdown() { Blackout = BlackoutTime; Surge = 0; }
        public static void Reset() { Surge = 0; SurgeMult = 1f; Blackout = 0; shownR = -1f; shownMode = -1; shownSides = -1; dashR = -1f; }

        public static void Make()
        {
            var root = new GameObject("PowerField");
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject("Field_" + "NESW"[i]);
                go.transform.SetParent(root.transform, false);
                var r = go.AddComponent<LineRenderer>();
                r.loop = false; r.positionCount = 4; r.useWorldSpace = true;
                r.widthMultiplier = 0.22f;
                r.sharedMaterial = Prim.Emissive(new Color(0.3f, 0.75f, 1f));
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                rings[i] = r;
                // sealed quarter: a dim dashed line (a cut-out dash texture tiled along the line)
                var dgo = new GameObject("FieldSealed_" + "NESW"[i]);
                dgo.transform.SetParent(root.transform, false);
                var dl = dgo.AddComponent<LineRenderer>();
                dl.loop = false; dl.positionCount = 4; dl.useWorldSpace = true; dl.widthMultiplier = 0.12f;
                dl.textureMode = LineTextureMode.Tile; dl.sharedMaterial = DashMat();
                dl.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                dashes[i] = dl;
                // open quarter: a faint fill on the ground
                var fgo = new GameObject("FieldFill_" + "NESW"[i]);
                fgo.transform.SetParent(root.transform, false);
                fills[i] = fgo.AddComponent<MeshFilter>();
                var mr = fgo.AddComponent<MeshRenderer>(); mr.sharedMaterial = FillMat(); mr.enabled = mr.sharedMaterial != null; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                fills[i].sharedMesh = new Mesh();
            }
        }
        static readonly LineRenderer[] dashes = new LineRenderer[4];
        static readonly MeshFilter[] fills = new MeshFilter[4];
        static float dashR = -1f;
        static Material DashMat()
        {
            var tex = new Texture2D(2, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels(new[] { Color.white, new Color(1, 1, 1, 0) }); tex.Apply();
            var m = new Material(Prim.Lit) { color = new Color(0.36f, 0.45f, 0.55f) };
            m.SetTexture("_BaseMap", tex); m.mainTextureScale = new Vector2(0.5f, 1f); // 1 m dash, 1 m gap
            m.SetFloat("_AlphaClip", 1f); m.SetFloat("_Cutoff", 0.5f); m.EnableKeyword("_ALPHATEST_ON");
            return m;
        }
        static Material FillMat()
        {
            // a Lit material switched to transparent at runtime blew out the post effects (black/white frame), so: the plain
            // alpha-blended sprite shader, unlit. Without it (or field_fill_alpha 0) there is no fill.
            float al = Knobs.Get("field_fill_alpha", 0.025f); var sh = Shader.Find("Sprites/Default");
            if (al <= 0f || sh == null) return null;
            return new Material(sh) { color = new Color(0.3f, 0.75f, 1f, al), renderQueue = 3000 };
        }
        // one quarter's outline: the diagonal from the +a engine corner, the outer edge, the diagonal back; a diagonal shared
        // with an open neighbour is dropped (only for an open face) so open quarters merge into one outline
        static Vector3[] Quarter(int s, float h, float F, bool merge)
        {
            var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x); var up = Vector3.up * 0.12f;
            var pts = new System.Collections.Generic.List<Vector3>();
            if (!(merge && EngineCore.SideOpen((s + 3) % 4))) pts.Add(o * h + a * h + up);
            pts.Add(o * F + a * F + up); pts.Add(o * F - a * F + up);
            if (!(merge && EngineCore.SideOpen((s + 1) % 4))) pts.Add(o * h - a * h + up);
            return pts.ToArray();
        }
        static void FillMesh(Mesh mesh, int s, float h, float F)
        {
            var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x); var up = Vector3.up * 0.04f;
            mesh.Clear();
            mesh.vertices = new[] { o * h + a * h + up, o * F + a * F + up, o * F - a * F + up, o * h - a * h + up };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }; // both sides
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        public static void Tick(float dt)
        {
            Surge = Mathf.Max(0, Surge - dt);
            Blackout = Mathf.Max(0, Blackout - dt);
            Gasket.Tick();
            if (!rings[0]) return;
            float r = Radius;
            int mode = Blackout > 0 ? 2 : Level > 1.01f ? 1 : 0;
            int sides = EngineCore.SidesOpen;
            if (Shape == 1)
            {
                if (Mathf.Abs(r - shownR) > 0.05f || sides != shownSides)
                {
                    bool sidesChanged = sides != shownSides;
                    shownR = r; shownSides = sides;
                    float h = EngineCore.Half, F = h + r;
                    for (int s = 0; s < 4; s++)
                    {
                        bool open = EngineCore.SideOpen(s);
                        rings[s].enabled = open; fills[s].gameObject.SetActive(open); dashes[s].enabled = !open;
                        if (open) { var p = Quarter(s, h, F, true); rings[s].positionCount = p.Length; rings[s].SetPositions(p); FillMesh(fills[s].sharedMesh, s, h, F); }
                    }
                    if (sidesChanged || Mathf.Abs(r - dashR) > 1f) // the dashes only follow the stage reach, not every burn wobble
                    {
                        dashR = r;
                        for (int s = 0; s < 4; s++) { var p = Quarter(s, h, F, false); dashes[s].positionCount = p.Length; dashes[s].SetPositions(p); }
                    }
                }
            }
            else if (Mathf.Abs(r - shownR) > 0.05f || sides != shownSides)
            {
                shownR = r; shownSides = sides;
                for (int s = 0; s < 4; s++) { dashes[s].enabled = false; fills[s].gameObject.SetActive(false); rings[s].positionCount = 4; }
                float h = EngineCore.Half, w = HalfWidth;
                for (int s = 0; s < 4; s++)
                {
                    rings[s].enabled = EngineCore.SideOpen(s);
                    var d = Grid.Dirs[s];
                    var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x);
                    var up = Vector3.up * 0.12f;
                    rings[s].SetPosition(0, o * h + a * w + up);
                    rings[s].SetPosition(1, o * (h + r) + a * w + up);
                    rings[s].SetPosition(2, o * (h + r) - a * w + up);
                    rings[s].SetPosition(3, o * h - a * w + up);
                }
            }
            if (mode != shownMode)
            {
                shownMode = mode;
                var c = mode == 2 ? new Color(1f, 0.25f, 0.2f) : mode == 1 ? new Color(1f, 0.75f, 0.3f) : new Color(0.3f, 0.75f, 1f);
                var m = Prim.Emissive(c); m.SetColor("_EmissionColor", c * 1.6f);
                foreach (var ring in rings) ring.sharedMaterial = m;
            }
        }
    }
}
