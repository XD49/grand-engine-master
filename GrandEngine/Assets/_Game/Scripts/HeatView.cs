using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // PF-4 item 14: heat you can see, as Factorio's electricity view. Draw only (no sim state).
    //   Shown while a Tap or a Ground Shaft is in hand (either view), and toggled by K.HeatView (V) in the build view.
    //   Tiles with heat are tinted warm: the Engine's free ring and every Shaft area on a network that makes heat.
    //   A Shaft area on a network with no heat (no coal in its Taps) is tinted cold.
    //   Each Shaft shows its area's edge; each Tap shows its link reach (a Tap warms no ground itself: a Shaft inside
    //   that circle joins it). Shafts and Taps on one network are joined by lines; a Shaft in the ring links to the body.
    // Cheap: one mesh, rebuilt only when Heat.Version moves (a node joins, leaves, is wrecked or mended, a network's
    // heat starts or stops, a heat knob moves), never per frame.
    // PF-5 item 2: a Tap's or Shaft's ghost shows what it would give before it is placed: its own cover at the ghost's tile
    // (a Shaft's 5 x 5 area, a Tap's tile and link reach), warm if it would have heat there (Heat.WouldHeat), cold if not.
    // A second small mesh, rebuilt only when the ghost moves to another tile or Heat.Version moves.
    public class HeatView : MonoBehaviour
    {
        public static HeatView I;
        public static bool Toggled;                 // V in the build view
        public static bool Showing { get; private set; }
        public static int Builds;                   // proof: how often the layer was rebuilt
        public static int WarmTiles, ColdTiles, Areas, Reaches, Lines; // what the last build drew (tests)
        // PF-5 item 2: the ghost's cover (tests)
        public static bool GhostShowing { get; private set; }
        public static bool GhostWarm { get; private set; }
        public static int GhostBuilds, GhostTiles;
        public static Vector2Int GhostAt { get; private set; }

        // one flat mesh on the ground
        sealed class Layer
        {
            public MeshRenderer mr; public Mesh mesh;
            public readonly List<Vector3> v = new List<Vector3>(4096);
            public readonly List<Color32> c = new List<Color32>(4096);
            public readonly List<int> tri = new List<int>(6144);
            public Layer(GameObject g, string name, int queue)
            {
                var mf = g.AddComponent<MeshFilter>(); mr = g.AddComponent<MeshRenderer>();
                mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                mesh.MarkDynamic(); mf.sharedMesh = mesh;
                var sh = Shader.Find("Sprites/Default");
                mr.sharedMaterial = sh ? new Material(sh) : Prim.Mat(Color.white);
                mr.sharedMaterial.renderQueue = queue;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                mr.enabled = false;
            }
            public void Begin() { v.Clear(); c.Clear(); tri.Clear(); }
            public void End()
            {
                mesh.Clear();
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // PF-4 review: set again after Clear (the ring alone passes 65k vertices)
                mesh.SetVertices(v); mesh.SetColors(c); mesh.SetTriangles(tri, 0);
                mesh.RecalculateBounds();
            }
            public void Kill() { HeatView.Kill(mesh); if (mr != null && mr.sharedMaterial != null) HeatView.Kill(mr.sharedMaterial); }

            void Quad(Vector3 a, Vector3 b, Vector3 cc, Vector3 d, Color32 col)
            {
                int k = v.Count;
                v.Add(a); v.Add(b); v.Add(cc); v.Add(d);
                c.Add(col); c.Add(col); c.Add(col); c.Add(col);
                tri.Add(k); tri.Add(k + 1); tri.Add(k + 2); tri.Add(k); tri.Add(k + 2); tri.Add(k + 3);
            }
            public void Tile(Vector2Int t, Color32 col, float y = TileY)
            {
                var p = Grid.ToWorld(t); const float s = 0.5f;
                Quad(new Vector3(p.x - s, y, p.z - s), new Vector3(p.x - s, y, p.z + s), new Vector3(p.x + s, y, p.z + s), new Vector3(p.x + s, y, p.z - s), col);
            }
            // a flat band on the ground from a to b
            public void Seg(Vector3 a, Vector3 b, float w, float y, Color32 col)
            {
                var d = b - a; d.y = 0f; float len = d.magnitude; if (len < 1e-3f) return;
                d /= len; var n = new Vector3(-d.z, 0f, d.x) * (w * 0.5f);
                a.y = b.y = y;
                Quad(a - n, a + n, b + n, b - n, col);
            }
            public void Box(float x0, float z0, float x1, float z1, float w, Color32 col, float y = EdgeY)
            {
                Seg(new Vector3(x0, 0, z0), new Vector3(x1, 0, z0), w, y, col);
                Seg(new Vector3(x1, 0, z0), new Vector3(x1, 0, z1), w, y, col);
                Seg(new Vector3(x1, 0, z1), new Vector3(x0, 0, z1), w, y, col);
                Seg(new Vector3(x0, 0, z1), new Vector3(x0, 0, z0), w, y, col);
            }
            public void Circle(Vector3 p, float rad, float w, Color32 col, float y = EdgeY)
            {
                const int N = 40;
                for (int i = 0; i < N; i++)
                {
                    float a0 = i * Mathf.PI * 2f / N, a1 = (i + 1) * Mathf.PI * 2f / N;
                    Seg(p + new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)) * rad, p + new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1)) * rad, w, y, col);
                }
            }
        }

        Layer main, ghostL; int builtV = -1, builtR = -1;
        int ghostV = -1, ghostR = -1; Vector2Int ghostTile; BKind ghostKind; bool ghostBuilt;
        static readonly HashSet<Vector2Int> warm = new HashSet<Vector2Int>(), cold = new HashSet<Vector2Int>();

        static readonly Color32 WarmTile = new Color32(255, 115, 25, 115), ColdTile = new Color32(120, 145, 180, 105);
        static readonly Color32 HotLine = new Color32(255, 160, 50, 255), ColdLine = new Color32(150, 170, 200, 240);
        // the ghost's cover: a little stronger than the built layer so it reads over it
        static readonly Color32 GhostWarmTile = new Color32(255, 135, 40, 150), GhostColdTile = new Color32(110, 150, 205, 150);
        const float TileY = 0.4f, EdgeY = 0.43f, LineY = 0.46f; // over the frost crust outside the heat (up to 0.32 m) and the ore tiles
        const float GhostTileY = 0.41f, GhostEdgeY = 0.44f;

        public static HeatView Make()
        {
            if (I) return I;
            var g = new GameObject("HeatView");
            I = g.AddComponent<HeatView>();
            return I;
        }

        void Awake() => Init();
        void Init() // Awake does not run in edit mode (tests): every entry point makes sure
        {
            if (main != null) return;
            main = new Layer(gameObject, "HeatLayer", 3100); // after the frost ground (transparent) so the tint shows on snow too
            var g = new GameObject("HeatGhost"); g.transform.SetParent(transform, false);
            ghostL = new Layer(g, "HeatGhostLayer", 3101);
        }
        void OnDestroy() // PF-4 review: the meshes and materials are ours
        {
            if (I == this) I = null;
            main?.Kill(); ghostL?.Kill();
        }
        static void Kill(Object o) { if (o == null) return; if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        // a Tap or Shaft in hand (either view; the pack's cursor too), or V on in the build view
        public static bool Wanted()
        {
            if (!Heat.On) return false;
            var b = Builder.I;
            var h = b != null ? b.Held : null;
            bool hold = h == BKind.Tap || h == BKind.Shaft;
            return hold || (Toggled && IsoCamera.Mode == ViewMode.Build);
        }
        // PF-5 item 2: a Tap's or Shaft's ghost is showing
        public static bool GhostWanted(out BKind k, out Vector2Int at)
        {
            var b = Builder.I; k = default; at = default;
            if (!Heat.On || b == null || !b.GhostShown || b.Held == null) return false;
            k = b.GhostKind; at = b.GhostOrigin;
            return (k == BKind.Tap || k == BKind.Shaft) && b.Held == k;
        }

        void LateUpdate()
        {
            if (IsoCamera.Mode == ViewMode.Build && !Hud.Typing && In.Down(K.HeatView)) Toggled = !Toggled; // PF-4 review: not while typing
            Init();
            bool want = Wanted();
            Showing = want;
            if (main.mr.enabled != want) main.mr.enabled = want;
            if (want) Refresh();
            bool g = GhostWanted(out var k, out var at);
            GhostShowing = g;
            if (ghostL.mr.enabled != g) ghostL.mr.enabled = g;
            if (g) RefreshGhost(k, at);
        }

        // rebuilds only when the heat data changed since the last build; true = it rebuilt
        public bool Refresh()
        {
            Heat.Ensure();
            if (builtV == Heat.Version && builtR == EngineCore.R) return false;
            Rebuild();
            return true;
        }

        public void Rebuild()
        {
            Init();
            builtV = Heat.Version; builtR = EngineCore.R; Builds++;
            main.Begin(); warm.Clear(); cold.Clear();
            Areas = Reaches = Lines = 0;
            // the Engine's free ring: tiles outside the body within heat_ring_m of it
            if (Heat.RingHeat > 0f)
            {
                float h = EngineCore.Half; int e = Mathf.CeilToInt(h + Heat.RingM) + 1;
                for (int x = -e; x <= e; x++)
                    for (int y = -e; y <= e; y++)
                    {
                        if (Mathf.Abs(x) < h && Mathf.Abs(y) < h) continue; // the body itself
                        var t = new Vector2Int(x, y);
                        if (Heat.BodyDist(t, t) <= Heat.RingM) warm.Add(t);
                    }
            }
            int r = Heat.AreaHalf;
            var nets = Heat.Nets;
            for (int i = 0; i < nets.Count; i++)
            {
                var n = nets[i]; var set = n.made > 0f ? warm : cold;
                foreach (var b in n.nodes)
                {
                    if (!(b is GroundShaft) || b.wrecked) continue;
                    for (int x = -r; x <= r; x++) for (int y = -r; y <= r; y++) set.Add(b.origin + new Vector2Int(x, y));
                }
            }
            cold.ExceptWith(warm);
            foreach (var t in warm) main.Tile(t, WarmTile);
            foreach (var t in cold) main.Tile(t, ColdTile);
            WarmTiles = warm.Count; ColdTiles = cold.Count;
            // edges, reaches and links
            for (int i = 0; i < nets.Count; i++)
            {
                var n = nets[i]; var col = n.made > 0f ? HotLine : ColdLine;
                foreach (var b in n.nodes)
                {
                    if (b.wrecked) continue;
                    var p = Grid.ToWorld(b.origin);
                    if (b is GroundShaft)
                    {
                        float a = r + 0.5f;
                        main.Box(p.x - a, p.z - a, p.x + a, p.z + a, 0.14f, col); Areas++;
                        if (b.heatRing) // linked to the Engine's body: the nearest point of its face
                        {
                            float h = EngineCore.Half;
                            main.Seg(p, new Vector3(Mathf.Clamp(p.x, -h, h), 0f, Mathf.Clamp(p.z, -h, h)), 0.22f, LineY, col); Lines++;
                        }
                    }
                    else if (b is Tap) { main.Circle(p, Heat.LinkM, 0.14f, col); Reaches++; }
                    if (b.heatLinks == null) continue;
                    foreach (var o in b.heatLinks)
                        if (o != null && o.heatNet == n && !o.wrecked && b.id < o.id) { main.Seg(p, Grid.ToWorld(o.origin), 0.22f, LineY, col); Lines++; }
                }
            }
            main.End();
        }

        // PF-5 item 2: the ghost's cover, rebuilt only when it moves to another tile, changes kind, or the heat data moves; true = rebuilt
        public bool RefreshGhost(BKind k, Vector2Int at)
        {
            Init();
            Heat.Ensure();
            if (ghostBuilt && ghostTile == at && ghostKind == k && ghostV == Heat.Version && ghostR == EngineCore.R) return false;
            ghostBuilt = true; ghostTile = at; ghostKind = k; ghostV = Heat.Version; ghostR = EngineCore.R; GhostBuilds++;
            bool hot = Heat.WouldHeat(k, at);
            GhostWarm = hot; GhostAt = at;
            var tile = hot ? GhostWarmTile : GhostColdTile; var line = hot ? HotLine : ColdLine;
            ghostL.Begin(); GhostTiles = 0;
            var p = Grid.ToWorld(at);
            if (k == BKind.Shaft)
            {
                int r = Heat.AreaHalf;
                for (int x = -r; x <= r; x++) for (int y = -r; y <= r; y++) { ghostL.Tile(at + new Vector2Int(x, y), tile, GhostTileY); GhostTiles++; }
                float a = r + 0.5f;
                ghostL.Box(p.x - a, p.z - a, p.x + a, p.z + a, 0.16f, line, GhostEdgeY);
            }
            else // a Tap warms no ground itself: its tile, and its link reach (a Shaft inside it joins)
            {
                ghostL.Tile(at, tile, GhostTileY); GhostTiles++;
                ghostL.Circle(p, Heat.LinkM, 0.16f, line, GhostEdgeY);
            }
            ghostL.End();
            return true;
        }
    }
}
