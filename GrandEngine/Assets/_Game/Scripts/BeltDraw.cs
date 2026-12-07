using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 C1-3 part 3: what the camera sees this frame, for the one central view pass (Views.DrawAll), the belt tiles
    // (BeltDraw) and the belt items (ItemDraw). Off (the tests, no camera): everything is seen and near.
    // Far = the fog's end round the player (fog_far_m in third person, fog_far_build_m in the build view: IsoCamera sets the
    // render fog from the same numbers), so whatever the fog hides is neither drawn nor followed.
    public static class ViewCull
    {
        public static bool On { get; private set; }
        public static Vector3 Focus { get; private set; }
        public static float Far { get; private set; } = float.MaxValue;
        static readonly Plane[] planes = new Plane[6];
        static bool havePlanes;

        // each frame, before the views draw
        public static void Begin(Camera cam, Vector3 focus, float far)
        {
            On = true; Focus = focus; Far = far > 0f ? far : float.MaxValue;
            havePlanes = cam != null;
            if (havePlanes) GeometryUtility.CalculateFrustumPlanes(cam, planes);
        }
        // tests: a view with no camera (no frustum, only the distance), or off again
        public static void SetForTest(Vector3 focus, float far) { On = true; Focus = focus; Far = far; havePlanes = false; }
        public static void Off() { On = false; havePlanes = false; Far = float.MaxValue; }

        // flat distance from the player (the fog is round the player, not the camera)
        public static float Dist(Vector3 p) { float dx = p.x - Focus.x, dz = p.z - Focus.z; return Mathf.Sqrt(dx * dx + dz * dz); }
        // a sphere: inside the fog and the frustum (the frustum is a frame old when the camera moves after us: a 2 m margin)
        public static bool Sees(Vector3 c, float r)
        {
            if (!On) return true;
            if (Dist(c) - r > Far) return false;
            if (!havePlanes) return true;
            r += 2f;
            for (int i = 0; i < 6; i++) if (planes[i].GetDistanceToPoint(c) < -r) return false;
            return true;
        }
        // a box on the ground (min/max tiles), any height up to `h`
        public static bool SeesBox(Vector2 lo, Vector2 hi, float h)
        {
            if (!On) return true;
            float cx = Mathf.Clamp(Focus.x, lo.x, hi.x), cz = Mathf.Clamp(Focus.z, lo.y, hi.y);
            float dx = Focus.x - cx, dz = Focus.z - cz;
            if (dx * dx + dz * dz > Far * Far) return false;
            if (!havePlanes) return true;
            var b = new Bounds(new Vector3((lo.x + hi.x) * 0.5f, h * 0.5f, (lo.y + hi.y) * 0.5f), new Vector3(hi.x - lo.x + 3f, h + 2f, hi.y - lo.y + 3f));
            return GeometryUtility.TestPlanesAABB(planes, b);
        }
    }

    // M1 v2 C1-3 part 3: plain belt tiles have no view object any more. They draw in instanced batches, one list per part per
    // 16 x 16 tile chunk, rebuilt only when a belt in or next to the chunk changes (Belts.Dirty marks it); a chunk outside the
    // view or the fog is skipped. Same look as BeltView drew: the track, two chevrons, the corner piece on a curve; a wreck is
    // the track squashed and charred. Underground belts, splitters and crossings keep their own views.
    public static class BeltDraw
    {
        public const int Size = 16;
        const int Parts = 4; // track, chevron, corner, wreck
        sealed class Chunk { public readonly List<Matrix4x4>[] parts = { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() }; public bool dirty = true; public int count; }
        static readonly Dictionary<Vector2Int, Chunk> chunks = new Dictionary<Vector2Int, Chunk>();
        static readonly List<Vector2Int> marked = new List<Vector2Int>();
        static bool all = true;
        static Mesh cube;
        static readonly Material[] mats = new Material[Parts];
        public static int LastDraws { get; private set; }
        public static int LastChunks { get; private set; }   // drawn this frame
        public static int LastSkipped { get; private set; }  // outside the view or the fog
        public static int Rebuilt { get; private set; }      // chunk rebuilds since the start (tests: a change rebuilds 1 or 2, not all)

        static Vector2Int ChunkOf(Vector2Int t) => new Vector2Int(Mathf.FloorToInt(t.x / (float)Size), Mathf.FloorToInt(t.y / (float)Size));
        public static void MarkAll() { all = true; }
        // b changed: its chunk and its neighbours' (a curve next to it may change), as tiles
        public static void Mark(Building b)
        {
            if (b == null || all) return;
            foreach (var t in b.Tiles()) for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++) Mark(t + new Vector2Int(dx, dy));
        }
        public static void Mark(Vector2Int t) { if (!all) marked.Add(ChunkOf(t)); }

        // only the plain belt kind (an underground piece or a splitter draws itself)
        static bool Plain(Building b) => b != null && b.GetType() == typeof(BeltTile);
        // PF-3 review: a plain belt has no view, so the pick asks here: the track (0.12 thick) and its chevrons, with room for the items on it
        public const float Top = 0.2f;
        public static bool Draws(Building b) => Plain(b);

        // the dirty chunks' lists, from the grid
        static readonly List<Vector2Int> keys = new List<Vector2Int>();
        public static void Refresh()
        {
            Belts.Ensure(); // the lines (and every belt's curve) first
            if (all)
            {
                all = false; marked.Clear();
                foreach (var c in chunks.Values) { c.dirty = true; }
                foreach (var b in Grid.all) if (Plain(b)) Need(ChunkOf(b.origin));
            }
            for (int i = 0; i < marked.Count; i++) { var k = marked[i]; if (chunks.TryGetValue(k, out var c)) c.dirty = true; else if (AnyBelt(k)) Need(k); }
            marked.Clear();
            keys.Clear();
            foreach (var kv in chunks) if (kv.Value.dirty) keys.Add(kv.Key);
            foreach (var k in keys) Fill(k, chunks[k]); // an emptied chunk goes (not while walking the dictionary)
        }
        static void Need(Vector2Int k) { if (!chunks.ContainsKey(k)) chunks[k] = new Chunk(); }
        static bool AnyBelt(Vector2Int k)
        {
            for (int x = 0; x < Size; x++) for (int y = 0; y < Size; y++) if (Plain(Grid.At(new Vector2Int(k.x * Size + x, k.y * Size + y)))) return true;
            return false;
        }

        public static float TrackTop => TrackS.y * 0.5f; // the track is centred on the ground (PF-5: the ore tiles stay under it)
        static readonly Vector3 TrackS = new Vector3(0.92f, 0.12f, 1f), ChevS = new Vector3(0.06f, 0.03f, 0.45f), CornerS = new Vector3(0.5f, 0.13f, 0.4f);
        static void Fill(Vector2Int k, Chunk c)
        {
            c.dirty = false; Rebuilt++; c.count = 0;
            foreach (var l in c.parts) l.Clear();
            for (int x = 0; x < Size; x++)
                for (int y = 0; y < Size; y++)
                {
                    var t = new Vector2Int(k.x * Size + x, k.y * Size + y);
                    var b = Grid.At(t);
                    if (!Plain(b) || b.origin != t) continue;
                    c.count++;
                    var pos = Grid.ToWorld(t); var rot = Grid.Rot(b.dir);
                    if (b.wrecked)
                    {
                        // as View.Pose drew a wreck: squashed, charred, tilted a little (by its id)
                        var tilt = Quaternion.Euler(b.id * 37 % 13 - 6, 0, b.id * 53 % 13 - 6);
                        c.parts[3].Add(Matrix4x4.TRS(pos, rot * tilt, new Vector3(TrackS.x, TrackS.y * 0.35f, TrackS.z)));
                        continue;
                    }
                    c.parts[0].Add(Matrix4x4.TRS(pos, rot, TrackS));
                    c.parts[1].Add(Matrix4x4.TRS(pos + rot * new Vector3(-0.15f, 0.12f, 0.1f), rot * Quaternion.Euler(0, 45, 0), ChevS));
                    c.parts[1].Add(Matrix4x4.TRS(pos + rot * new Vector3(0.15f, 0.12f, 0.1f), rot * Quaternion.Euler(0, -45, 0), ChevS));
                    int cs = ((BeltTile)b).curve;
                    if (cs > 0) c.parts[2].Add(Matrix4x4.TRS(pos + rot * new Vector3(cs == 1 ? 0.3f : -0.3f, 0, 0), rot, CornerS));
                }
            if (c.count == 0) chunks.Remove(k);
        }
        // the lists a chunk draws (tests)
        public static int CountIn(Vector2Int tile, int part) => chunks.TryGetValue(ChunkOf(tile), out var c) ? c.parts[part].Count : 0;
        public static int Chunks => chunks.Count;
        public static void Clear() { chunks.Clear(); marked.Clear(); all = true; }

        static Material Mat(int part)
        {
            if (mats[part]) return mats[part];
            var col = part == 0 || part == 2 ? new Color(0.2f, 0.42f, 0.46f) : part == 1 ? new Color(1f, 0.85f, 0.3f) : new Color(0.09f, 0.08f, 0.08f);
            var m = new Material(Prim.Lit) { color = col, enableInstancing = true, name = "BeltPart" + part };
            m.SetFloat("_Smoothness", part == 3 ? 0.05f : 0.3f);
            return mats[part] = m;
        }

        // every frame (Factory.LateUpdate), after ViewCull.Begin
        public static void DrawAll()
        {
            Refresh();
            if (!cube) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = g.GetComponent<MeshFilter>().sharedMesh; Prim.Kill(g); }
            int draws = 0, drawn = 0, skipped = 0;
            foreach (var kv in chunks)
            {
                var k = kv.Key; var c = kv.Value;
                var lo = new Vector2(k.x * Size, k.y * Size); var hi = lo + new Vector2(Size - 1, Size - 1);
                if (!ViewCull.SeesBox(lo, hi, 1f)) { skipped++; continue; }
                drawn++;
                var bb = new Bounds(new Vector3(lo.x + (Size - 1) * 0.5f, 0.1f, lo.y + (Size - 1) * 0.5f), new Vector3(Size + 1f, 1f, Size + 1f));
                for (int p = 0; p < Parts; p++)
                {
                    var l = c.parts[p];
                    if (l.Count == 0) continue;
                    var rp = new RenderParams(Mat(p))
                    {
                        shadowCastingMode = p == 1 ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On, // the chevrons are too thin for a shadow
                        receiveShadows = true, worldBounds = bb,
                    };
                    for (int s = 0; s < l.Count; s += 1023) { Graphics.RenderMeshInstanced(rp, cube, 0, l, Mathf.Min(1023, l.Count - s), s); draws++; }
                }
            }
            LastDraws = draws; LastChunks = drawn; LastSkipped = skipped;
        }
    }
}
