using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Camp
{
    // POST-WALL-1 (director's idea 12-17, the Lead's GO): building on a fixed 0.5 m grid, like a fence. B: wall mode on/off (a ghost post
    // at the aimed cell). E sets a post there (hold E: keeps setting them as the aim moves cell to cell). A post alone stands alone;
    // posts on neighbouring cells (4 ways, not diagonal) join into a SOLID wall panel of close-set poles that blocks the wind fully.
    // Each post stands on its own cell's ground (it follows the slope). Cost: a post = 1 branch (or a thin pole carried in the hands);
    // each join = 3 sticks from the pack. Refused (steep, water, nothing to build with): a word + the refused sound.
    // The wind: every straight run of joined cells is one box in SnowRig.ExtraWalls at share 1 (the shelter rays read it), so the
    // body's wind and the fire's wind strip drop behind a wall with no new cold code.
    // Fire: a post catches only when a burning group is close (catchBaseM + catchPerKwM x its kW past its edge, catchHoldS long); a
    // caught post becomes a real burning branch standing where it was, and its panels fall (their sticks drop, loose).
    // Grey box, made in code (the Lead: for this test only).
    [System.Serializable]
    public sealed class PostWallSettings
    {
        [Tooltip("Off: no wall mode (B does nothing). Off by default: the director is redesigning walls (Lead 12-18)")] public bool on = false;
        [Tooltip("The grid's cell, m (world-fixed)")] public float cellM = 0.5f;
        [Tooltip("A post's height over its ground, m (the wall's too: it shelters a standing body)")] public float postH = 1.55f;
        [Tooltip("Sunk into the ground, m")] public float sinkM = 0.2f;
        [Tooltip("A post's thickness, cm")] public float postCm = 9f;
        [Tooltip("Poles in one panel between two posts (close-set: no gap the wind goes through)")] public int panelPoles = 5;
        [Tooltip("The ghost goes this far from the body at most / at least, m")] public float placeMaxM = 4f, placeMinM = 0.9f;
        [Tooltip("No post on ground steeper than this, deg")] public float maxSlopeDeg = 35f;
        [Tooltip("Sticks from the pack for one join")] public int joinSticks = 3;
        [Tooltip("A post from the pack: this id")] public string postId = "branch";
        [Tooltip("A post from the hands: a piece this thick (cm, min..max) and at least this long (m)")] public Vector2 handCm = new Vector2(3f, 12f); public float handMinLenM = 0.9f;
        [Tooltip("Hold E this long, then posts keep going in as the aim moves, s")] public float holdS = 0.3f;
        [Tooltip("The wind a wall stops (SnowRig.ExtraShare; 1 = all)")] [Range(0f, 1f)] public float share = 1f;
        [Tooltip("A straight run's shelter box is cut every this many cells (a long run on a slope stays close to the wall)")] public int runCells = 8;
        [Tooltip("Fire: a post catches when burning wood is within catchBaseM + catchPerKwM x the kW of the fires within 3 m (8 kW: 0.7 m; 20 kW: 1.3 m), m")] public float catchBaseM = 0.3f, catchPerKwM = 0.05f;
        [Tooltip("... for this long, s")] public float catchHoldS = 15f;
        [Tooltip("Shelter heard: the wind loops x (1 - this x the body's shelter); seen: the streaks x (1 - streakQuiet x shelter)")] [Range(0f, 1f)] public float windQuiet = 0.75f, streakQuiet = 0.8f;
        [Tooltip("Grey of the wood")] public float grey = 0.36f;
    }

    [DefaultExecutionOrder(-60)]
    public sealed class PostWall : MonoBehaviour
    {
        public PostWallSettings settings = new PostWallSettings();
        public sealed class Post { public Vector2Int C; public Vector3 Foot; public Transform Go; public float Heat; public bool Gone; }
        public sealed class Join { public Vector2Int A, B; public Transform Go; }
        public readonly Dictionary<Vector2Int, Post> Posts = new Dictionary<Vector2Int, Post>();
        public readonly Dictionary<(Vector2Int, Vector2Int), Join> Joins = new Dictionary<(Vector2Int, Vector2Int), Join>();
        public bool Building { get; private set; }
        public int Placed, Joined, Refused, Caught; public string LastRefusal = "";
        public Vector2Int Aimed { get; private set; } public bool AimOk { get; private set; }
        public static float BodyShelter, Quiet; // the body's shelter now (0..1), for the wind sound and the streaks

        OneRig one; WoodFireRig rig; LoopInventory inv; TerrainOne T; Transform root, ghost; Material wood, ghostOk, ghostNo;
        readonly List<BoxCollider> runs = new List<BoxCollider>(); readonly List<(Transform t, Vector3 to, float t0, bool panel)> settling = new List<(Transform, Vector3, float, bool)>();
        float eDownAt = -1f; bool eHeld; Vector2Int lastSet = new Vector2Int(int.MinValue, 0); float fireT; int world = -1;

        public Vector2Int CellOf(Vector3 p) => new Vector2Int(Mathf.FloorToInt(p.x / settings.cellM), Mathf.FloorToInt(p.z / settings.cellM));
        public Vector3 Centre(Vector2Int c) { var p = new Vector3((c.x + 0.5f) * settings.cellM, 0f, (c.y + 0.5f) * settings.cellM); p.y = Ground(p.x, p.z); return p; }
        float Ground(float x, float z) => one != null && one.Valley != null && one.Valley.Ground != null ? one.Valley.Ground.SurfaceHeight(x, z) : 0f;

        void Update()
        {
            if (!settings.on) return;
            if (!rig) { rig = GetComponent<WoodFireRig>(); inv = GetComponent<LoopInventory>() ?? FindAnyObjectByType<LoopInventory>(); one = FindAnyObjectByType<OneRig>(); T = FindAnyObjectByType<TerrainOne>(); }
            if (!rig || !rig.Ready || one == null || one.Valley == null || one.Valley.Player == null || inv == null || inv.Inv == null) return;
            if (rig.W != null && world != rig.W.GetHashCode()) { if (world != -1) ClearAll(); world = rig.W.GetHashCode(); }
            if (!root) { root = new GameObject("Post walls (POST-WALL-1)").transform; Mats(); }
            var kb = Keyboard.current;
            if (kb != null && kb.bKey.wasPressedThisFrame && !inv.PackShown) { Building = !Building; rig.Say(Building ? "wall: E sets a post at the ghost, hold E to keep going; B to stop" : "wall: off", Building ? 6f : 2f); }
            if (Building) Aim(); if (ghost) ghost.gameObject.SetActive(Building);
            if (Building && kb != null)
            {
                if (kb.eKey.wasPressedThisFrame) { eDownAt = Time.time; eHeld = false; TrySet(Aimed, true); }
                if (kb.eKey.isPressed && eDownAt >= 0f && Time.time - eDownAt >= settings.holdS) eHeld = true;
                if (eHeld && kb.eKey.isPressed && Aimed != lastSet && AimOk && !Posts.ContainsKey(Aimed)) TrySet(Aimed, false);
                if (kb.eKey.wasReleasedThisFrame) { eDownAt = -1f; eHeld = false; }
            }
            Settle(); Fire();
            BodyShelter = one.Snow != null ? Mathf.Clamp01(one.Snow.Now.Shelter) : 0f;
            Quiet = settings.windQuiet * BodyShelter; LookTest.StreakHush = settings.streakQuiet * BodyShelter;
        }

        void Mats()
        {
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            wood = new Material(lit) { name = "post wall wood" }; wood.SetColor("_BaseColor", new Color(settings.grey, settings.grey * 0.93f, settings.grey * 0.86f)); wood.SetFloat("_Smoothness", 0.1f);
            Material Ghost(Color c) { var m = new Material(lit) { name = "post wall ghost" }; m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; m.SetColor("_BaseColor", c); return m; }
            ghostOk = Ghost(new Color(0.9f, 0.92f, 0.95f, 0.45f)); ghostNo = Ghost(new Color(0.95f, 0.25f, 0.2f, 0.45f));
            ghost = Pole(root, Vector3.zero, settings.postH + settings.sinkM, settings.postCm * 0.01f, ghostOk).transform; Destroy(ghost.GetComponent<Collider>()); ghost.name = "post ghost";
        }

        // the aimed cell: the camera's ray onto the ground, kept placeMinM..placeMaxM from the body
        void Aim()
        {
            var cam = Camera.main; var me = one.Valley.Player.transform.position; Vector3 hit = me + one.Valley.Player.transform.forward * 2f; bool found = false;
            if (cam)
            {
                var o = cam.transform.position; var d = cam.transform.forward;
                for (float s = 0.2f; s < 14f; s += 0.1f) { var q = o + d * s; if (q.y <= Ground(q.x, q.z)) { hit = q; found = true; break; } }
                if (!found) { var f = d; f.y = 0f; hit = me + f.normalized * settings.placeMaxM; }
            }
            var fl = hit - me; fl.y = 0f; float r = fl.magnitude; if (r < 1e-3f) fl = one.Valley.Player.transform.forward; fl.y = 0f;
            hit = me + fl.normalized * Mathf.Clamp(r, settings.placeMinM, settings.placeMaxM);
            Aimed = CellOf(hit); AimOk = Why(Aimed) == null;
            var c = Centre(Aimed); ghost.position = c - Vector3.up * settings.sinkM; ghost.GetComponent<MeshRenderer>().sharedMaterial = AimOk || Posts.ContainsKey(Aimed) ? ghostOk : ghostNo;
        }

        // null: a post may stand here; else the word
        string Why(Vector2Int c)
        {
            var p = Centre(c);
            if (T && T.Gen != null)
            {
                var w = T.WorldPos(p);
                if (T.Gen.SlopeDeg(w.x, w.z, 0.5f) > settings.maxSlopeDeg) return "too steep for a post here";
                if (T.Gen.WaterLevel(w.x, w.z) > p.y - 0.05f || (T.Gen.Valley != null && T.Gen.Valley.WaterWithin(w.x, w.z, 0.3f))) return "no post on water or ice";
            }
            var me = one.Valley.Player.transform.position; if ((new Vector2(p.x - me.x, p.z - me.z)).magnitude < 0.45f) return "you stand there";
            return null;
        }

        public bool TrySet(Vector2Int c, bool sayIt)
        {
            if (Posts.ContainsKey(c)) { int j = JoinAround(c, true); if (j == 0 && sayIt) Refuse("a post stands here"); return j > 0; }
            var why = Why(c); if (why != null) { if (sayIt) Refuse(why); return false; }
            if (!TakePost(out why)) { Refuse(why); eHeld = false; return false; }
            var foot = Centre(c); var go = Pole(root, foot - Vector3.up * settings.sinkM, settings.postH + settings.sinkM, settings.postCm * 0.01f, wood).transform; go.name = $"post {c.x},{c.y}";
            var post = new Post { C = c, Foot = foot, Go = go }; Posts[c] = post; Placed++; lastSet = c;
            settling.Add((go, go.position, Time.time, false)); go.position += Vector3.up * 0.35f;
            GE.Survival.Core.Sfx.Play("log_drop_snow", foot + Vector3.up * 0.5f, 0.9f, 0.85f);
            JoinAround(c, sayIt);
            Runs();
            return true;
        }

        bool TakePost(out string why)
        {
            why = null;
            WoodPiece p = rig.Live ?? (rig.Hands.Count > 0 ? rig.Hands[rig.Hands.Count - 1] : null);
            if (p != null && !p.AnyHot && !p.AllAsh && p.Cm >= settings.handCm.x && p.Cm <= settings.handCm.y && p.Len >= settings.handMinLenM)
            {
                if (p == rig.Live) rig.PutAway(p); else { rig.Hands.Remove(p); p.Held = false; }
                rig.W.Pieces.Remove(p); return true;
            }
            if (inv.Inv.CountOf(settings.postId) > 0) { inv.TakeOne(settings.postId); return true; }
            why = $"a post needs a {settings.postId} in the pack, or a thin pole ({settings.handCm.x:0}-{settings.handCm.y:0} cm, {settings.handMinLenM:0.0} m+) in the hands";
            return false;
        }

        static readonly Vector2Int[] Four = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
        static (Vector2Int, Vector2Int) Key(Vector2Int a, Vector2Int b) => (a.x < b.x || (a.x == b.x && a.y < b.y)) ? (a, b) : (b, a);
        int JoinAround(Vector2Int c, bool sayIt)
        {
            int made = 0;
            foreach (var d in Four)
            {
                var n = c + d; if (!Posts.ContainsKey(n) || Joins.ContainsKey(Key(c, n))) continue;
                int have = inv.Inv.CountOf("stick");
                if (have < settings.joinSticks) { if (sayIt || made == 0) Refuse($"the wall to the next post needs {settings.joinSticks} sticks (you have {have})"); continue; }
                for (int i = 0; i < settings.joinSticks; i++) inv.TakeOne("stick");
                MakeJoin(c, n); made++;
            }
            if (made > 0) Runs();
            return made;
        }

        void MakeJoin(Vector2Int a, Vector2Int b)
        {
            Post pa = Posts[a], pb = Posts[b]; var go = new GameObject($"wall {a.x},{a.y}-{b.x},{b.y}").transform; go.SetParent(root, false);
            var foot0 = (pa.Foot + pb.Foot) * 0.5f; foot0.y = Mathf.Min(pa.Foot.y, pb.Foot.y) - settings.sinkM; go.position = foot0; // the panel grows up from its foot
            int n = Mathf.Max(2, settings.panelPoles); float span = settings.cellM - settings.postCm * 0.01f, dia = span / n * 1.08f; // touching: no gap
            var combine = new List<CombineInstance>(); var tmp = Pole(null, Vector3.zero, 1f, 1f, wood); var mesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            for (int i = 0; i < n; i++)
            {
                float u = (i + 0.5f) / n; var at = Vector3.Lerp(pa.Foot, pb.Foot, Mathf.Lerp(0.5f - 0.5f * span / settings.cellM, 0.5f + 0.5f * span / settings.cellM, u));
                at.y = Ground(at.x, at.z) - settings.sinkM; float h = settings.postH * (0.96f + 0.04f * Mathf.PerlinNoise(at.x * 7f, at.z * 7f)) + settings.sinkM;
                combine.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(at - foot0 + Vector3.up * h * 0.5f, Quaternion.Euler(0f, i * 37f, 0f), new Vector3(dia, h * 0.5f, dia)) }); // the cylinder is centred: lift it by half
            }
            Destroy(tmp);
            var m = new Mesh { name = "wall panel" }; m.CombineMeshes(combine.ToArray(), true, true); m.RecalculateBounds();
            go.gameObject.AddComponent<MeshFilter>().sharedMesh = m; go.gameObject.AddComponent<MeshRenderer>().sharedMaterial = wood;
            // the body and the wood bump it: a thin box along the panel
            var mid = (pa.Foot + pb.Foot) * 0.5f; var col = new GameObject("panel collider").AddComponent<BoxCollider>(); col.transform.SetParent(go, false);
            col.transform.position = mid + Vector3.up * settings.postH * 0.5f; col.transform.rotation = Quaternion.LookRotation(new Vector3(pb.Foot.x - pa.Foot.x, 0f, pb.Foot.z - pa.Foot.z));
            col.size = new Vector3(dia, settings.postH, settings.cellM);
            Joins[Key(a, b)] = new Join { A = a, B = b, Go = go }; Joined++;
            settling.Add((go, Vector3.zero, Time.time, true)); go.localScale = new Vector3(1f, 0.2f, 1f);
            GE.Survival.Core.Sfx.Play("log_drop_snow", mid + Vector3.up * 0.5f, 0.6f, 1.15f);
        }

        // the shelter: each straight run of joined cells (cut every runCells) is one box at share 1
        void Runs()
        {
            var snow = one.Snow; if (snow == null) return;
            foreach (var b in runs) if (b) { snow.ExtraWalls.Remove(b); snow.ExtraShare.Remove(b); Destroy(b.gameObject); }
            runs.Clear();
            var seen = new HashSet<(Vector2Int, Vector2Int)>();
            foreach (var kv in Joins)
            {
                if (seen.Contains(kv.Key)) continue; var d = kv.Value.B - kv.Value.A; // +x or +z (the key's order)
                var s = kv.Value.A; while (Joins.ContainsKey(Key(s - d, s))) s -= d; // back to the run's start
                var e = s; int k = 0;
                while (Joins.ContainsKey(Key(e, e + d))) { seen.Add(Key(e, e + d)); e += d; k++; if (k >= settings.runCells) { Box(s, e); s = e; k = 0; } }
                if (k > 0) Box(s, e);
            }
            Physics.SyncTransforms();
        }
        void Box(Vector2Int a, Vector2Int b)
        {
            Post pa = Posts[a], pb = Posts[b]; float lo = Mathf.Min(pa.Foot.y, pb.Foot.y), hi = Mathf.Max(pa.Foot.y, pb.Foot.y) + settings.postH;
            var go = new GameObject($"wall shelter {a.x},{a.y}-{b.x},{b.y}"); go.transform.SetParent(root, false);
            var mid = (pa.Foot + pb.Foot) * 0.5f; mid.y = (lo + hi) * 0.5f; go.transform.position = mid;
            var bc = go.AddComponent<BoxCollider>(); bc.isTrigger = true; float len = (new Vector2(pb.Foot.x - pa.Foot.x, pb.Foot.z - pa.Foot.z)).magnitude + settings.postCm * 0.01f;
            bc.size = b.x != a.x ? new Vector3(len, hi - lo, 0.15f) : new Vector3(0.15f, hi - lo, len);
            one.Snow.ExtraWalls.Add(bc); one.Snow.ExtraShare[bc] = settings.share; runs.Add(bc);
        }

        void Settle()
        {
            for (int i = settling.Count - 1; i >= 0; i--)
            {
                var s = settling[i]; if (!s.t) { settling.RemoveAt(i); continue; } float u = (Time.time - s.t0) / 0.22f;
                if (s.panel) { float k = Mathf.Clamp01(u); s.t.localScale = new Vector3(1f, Mathf.Lerp(0.2f, 1f, 1f - (1f - k) * (1f - k)), 1f); }
                else { float k = Mathf.Clamp01(u); float drop = 0.35f * (1f - k * k), bounce = u > 1f && u < 1.5f ? -0.025f * Mathf.Sin((u - 1f) * Mathf.PI * 2f) : 0f; s.t.position = s.to + Vector3.up * (drop + bounce); }
                if (u >= 1.5f) { if (!s.panel) s.t.position = s.to; else s.t.localScale = Vector3.one; settling.RemoveAt(i); }
            }
        }

        // a post near a burning group warms; held there catchHoldS, it catches: a real branch burning where it stood, its panels down
        void Fire()
        {
            if (Time.time < fireT) return; float dt = 0.5f; fireT = Time.time + dt; if (rig.W == null || Posts.Count == 0) return;
            List<Post> caught = null; flames.Clear();
            foreach (var pc in rig.W.Pieces) { if (pc.Held) continue; foreach (var sg in pc.S) if (sg.S == SegState.Burning) flames.Add(sg.At); }
            foreach (var p in Posts.Values)
            {
                // the flames' reach: the burning wood nearest the post, against the warmth of the fires round it
                float kw = 0f; foreach (var g in rig.W.Groups) if (g.Burning > 0 && (new Vector2(g.At.x - p.Foot.x, g.At.z - p.Foot.z)).sqrMagnitude < 9f) kw += g.Kw;
                float near = 1e9f; foreach (var f in flames) near = Mathf.Min(near, (new Vector2(f.x - p.Foot.x, f.z - p.Foot.z)).sqrMagnitude);
                bool hot = kw >= 0.3f && Mathf.Sqrt(near) <= settings.catchBaseM + settings.catchPerKwM * kw;
                p.Heat = hot ? p.Heat + dt : Mathf.Max(0f, p.Heat - dt);
                if (p.Heat >= settings.catchHoldS) (caught ??= new List<Post>()).Add(p);
            }
            if (caught != null) foreach (var p in caught) Catch(p);
        }

        readonly List<Vector3> flames = new List<Vector3>();
        void Catch(Post p)
        {
            Caught++; Posts.Remove(p.C); if (p.Go) Destroy(p.Go.gameObject);
            var top = p.Foot + Vector3.up * settings.postH; var piece = rig.W.Make("branch", 0.1f, p.Foot + Vector3.up * 0.05f, top); rig.W.Pieces.Add(piece);
            for (int i = 0; i < piece.S.Length; i++) { var s = piece.S[i]; if (i == 0) { s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; } else s.Heat = Mathf.Max(s.Heat, 0.8f); piece.S[i] = s; }
            foreach (var d in Four) if (Joins.TryGetValue(Key(p.C, p.C + d), out var j)) Fall(j);
            Runs(); Debug.Log($"POST-WALL a post caught fire at {p.C.x},{p.C.y}");
        }
        void Fall(Join j)
        {
            Joins.Remove(Key(j.A, j.B)); var at = j.Go ? j.Go.position : Vector3.zero; if (j.Go) Destroy(j.Go.gameObject);
            Vector3 a = Posts.TryGetValue(j.A, out var pa) ? pa.Foot : Centre(j.A), b = Posts.TryGetValue(j.B, out var pb) ? pb.Foot : Centre(j.B);
            for (int i = 0; i < settings.joinSticks; i++) { var m = Vector3.Lerp(a, b, (i + 0.5f) / settings.joinSticks); var dir = Quaternion.Euler(0f, 40f * i + 20f, 0f) * Vector3.forward; var s = rig.W.Make("stick", 0.12f, m - dir * 0.3f, m + dir * 0.3f); rig.W.Pieces.Add(s); rig.PlaceAt(s, m, dir); }
        }

        void Refuse(string why) { Refused++; LastRefusal = why; rig.Say(why, 3f); LoopSound.Play(LoopSound.Refused, one.Valley.Player.transform.position); }

        static GameObject Pole(Transform parent, Vector3 foot, float h, float dia, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); if (parent) go.transform.SetParent(parent, false);
            go.transform.position = foot + Vector3.up * h * 0.5f; go.transform.localScale = new Vector3(dia, h * 0.5f, dia); go.GetComponent<MeshRenderer>().sharedMaterial = m; return go;
        }

        void ClearAll()
        {
            if (one != null && one.Snow != null) foreach (var b in runs) if (b) { one.Snow.ExtraWalls.Remove(b); one.Snow.ExtraShare.Remove(b); }
            runs.Clear(); Posts.Clear(); Joins.Clear(); settling.Clear(); if (root) { Destroy(root.gameObject); root = null; } ghost = null;
        }
        void OnDestroy() { ClearAll(); BodyShelter = 0f; Quiet = 0f; LookTest.StreakHush = 0f; }
    }
}
