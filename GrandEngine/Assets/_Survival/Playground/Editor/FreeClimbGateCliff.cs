using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>
    /// CLIFF-PG-1: the bot at the cliff wall, bare hands. -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Cliff
    /// env CLIFF_ONLY = holes,search,climb,upper,notch,push,banks,fall,caps,pics,backs,bend (empty = all). Writes reports/climb/cliffpg1/.
    /// </summary>
    public static partial class FreeClimbGate
    {
        static string COut => Path.GetFullPath(Application.dataPath + "/../../reports/climb/cliffpg1/");
        static string cliffOnly = "";
        static bool CWant(string p) => cliffOnly == "" || cliffOnly.Split(',').Contains(p);
        static PlaygroundCliff Yard;
        static CliffLine Main => CliffGround.Main;
        // ART-CLIFF-1f: the notch's floor is at 20 m; Art's own test counts the top from 19.4 m
        const float NotchM = 19.4f;

        public static void Cliff()
        {
            cliffOnly = System.Environment.GetEnvironmentVariable("CLIFF_ONLY") ?? "";
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "cliff";
            Directory.CreateDirectory(Out);
            Directory.CreateDirectory(COut);
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear();
            jobs.Push(CliffRun());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator CliffRun()
        {
            while (true)
            {
                H = Object.FindAnyObjectByType<PlaygroundHost>();
                if (H && H.Ready && Time.frameCount > 60)
                {
                    F = H.GetComponent<FreeClimber>();
                    Yard = H.GetComponent<PlaygroundCliff>();
                    if (F && H.Body && Yard && Yard.Wall) break;
                }
                yield return null;
            }
            Time.captureFramerate = 60;
            bare = true;
            H.ShowReadout = false;
            bones = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(H.Mix.Anim.GetBoneTransform).ToArray();
            hips = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Hips);
            head = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Head);
            Log($"the wall: {Yard.Wall.Parts.Count} pieces, missing {Yard.Wall.Missing.Count}; the bend: {Yard.Bend.Parts.Count}, missing {Yard.Bend.Missing.Count}; reach of his hands {H.Climber.S.ledge.maxHeight:0.0} m; gear off");
            if (CWant("pics")) yield return CliffPics();
            if (CWant("backs")) yield return CliffBacks();
            if (CWant("bend")) yield return CliffBend();
            if (CWant("holes")) CliffHoles();
            if (CWant("search")) CliffSearch();
            if (CWant("climb")) foreach (var h in Main.Hands)
                {
                    notches = 0;
                    const int tries = 3;
                    for (int i = 1; i <= tries; i++) yield return CliffClimb(h, i);
                    Log($"way {(h.A ? "A" : "B")}: up in the notch in {notches} of {tries} tries");
                    if (notches == 0) Fail($"way {(h.A ? "A" : "B")} not climbed");
                }
            // the upper half on its own: he is put on the first hold over 12.5 m of the way the finder knows
            if (cliffOnly.Split(',').Contains("upper")) foreach (var h in Main.Hands)
                {
                    float foot = Yard.Wall.transform.position.y;
                    var all = Flood(Round(PlaygroundCliff.Foot(h, 5f)), h.U - 5f, h.U + 5f, NotchM, out _, 0.2f);
                    // not every place the finder names holds him: the first where he still stands after a second
                    Vector3? held = null;
                    int tried = 0;
                    foreach (var n in all.Values.Where(n => n.P.y - foot > 13.5f && n.P.y - foot < 18.6f).OrderBy(n => n.P.y).Where((n, i) => i % 5 == 0))
                    {
                        yield return Put(PlaygroundCliff.Foot(h, 12f), Vector3.forward, false);
                        rec = null;
                        H.Player.Teleport(n.P + Vector3.up * 0.03f, 0f);
                        string went = "";
                        for (int i = 0; i < 40; i++)
                        {
                            yield return null;
                            var q = H.Player.transform.position - n.P;
                            if (i < 3 || i % 10 == 9) went += $" ({q.x:0.00} {q.y:0.00} {q.z:0.00}{(H.Player.Grounded ? " g" : "")}{(H.Body.Sliding ? " slides" : "")}{(H.Body.Refused ? " refused" : "")})";
                        }
                        if (tried++ < 12) Log($"   put at {n.P.y - foot:0.0} m, {n.P.z - Yard.Wall.transform.position.z:0.0} behind, u {n.P.x - Yard.Wall.transform.position.x - h.U:0.0}, land reads {H.Body.SlopeDeg:0} deg:{went}");
                        if (!H.Player.Grounded || (H.Player.transform.position - n.P).magnitude > 0.5f) continue;
                        held = H.Player.transform.position;
                        break;
                    }
                    if (held == null)
                    {
                        Fail($"upper: none of the {all.Count} places holds him");
                        continue;
                    }
                    notches = 0;
                    for (int i = 1; i <= 3; i++) yield return CliffClimb(h, i, held.Value);
                    Log($"way {(h.A ? "A" : "B")}, begun at {held.Value.y - foot:0.0} m: up in the notch in {notches} of 3 tries");
                }
            if (CWant("notch")) yield return CliffNotch();
            if (CWant("push")) yield return CliffPush();
            if (CWant("banks")) yield return CliffBanks();
            if (CWant("fall")) yield return CliffFall();
            if (CWant("caps")) yield return CliffCaps();
            File.WriteAllText(COut + "gate" + (cliffOnly == "" ? "" : "_" + cliffOnly.Replace(',', '_')) + ".txt", log.ToString() + string.Join("\n", fails.Select(f => "FAIL " + f)) + "\n");
        }

        // ---------------- pictures of the bare wall, no player's camera ----------------
        static IEnumerator CliffPics()
        {
            Yard.Wall.swapAt = 0f;
            Yard.Bend.swapAt = 0f;
            var fog = RenderSettings.fog;
            yield return Frames(5);
            var from = new (string n, Vector3 at, Vector3 to)[]
            {
                ("front", new Vector3(0f, 14f, -75f), new Vector3(0f, 12f, 0f)),
                ("left", new Vector3(-75f, 16f, -45f), new Vector3(-30f, 10f, 0f)),
                ("right", new Vector3(75f, 16f, -45f), new Vector3(30f, 10f, 0f)),
                ("top", new Vector3(-28f, 52f, 30f), new Vector3(-28f, 20f, 6f)),
                ("wayA", new Vector3(-34f, 7f, -26f), new Vector3(-36f, 10f, 0f)),
                ("wayB", new Vector3(24f, 7f, -26f), new Vector3(28f, 10f, 0f)),
            };
            foreach (var f in from)
            {
                var o = Yard.Wall.transform.position;
                CliffShot("bare_" + f.n, o + f.at, o + f.to, 1600, 900, 60f, true);
                yield return Frames(3);
            }
            BendPics();
            RenderSettings.fog = fog;
        }
        static void CliffShot(string name, Vector3 at, Vector3 to, int w, int h, float fov, bool noFog)
        {
            var go = new GameObject("cliff shot");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(H.Camera.Cam);
            cam.fieldOfView = fov;
            cam.farClipPlane = 2000f;
            cam.transform.position = at;
            cam.transform.LookAt(to);
            bool fog = RenderSettings.fog;
            if (noFog) RenderSettings.fog = false;
            var rt = RenderTexture.GetTemporary(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(COut + name + ".png", t.EncodeToPNG());
            RenderSettings.fog = fog;
            Object.Destroy(t);
            Object.Destroy(go);
        }

        // ---------------- holes, and the solid shape against the drawn one ----------------
        static void CliffHoles()
        {
            var o = Yard.Wall.transform.position;
            var bad = new SortedDictionary<int, int>();
            int n = 0;
            float half = Main.Columns * 4f;
            for (float u = -half + 0.1f; u < half; u += 0.2f)
                for (float y = 0.4f; y < 23f; y += 0.2f)
                {
                    n++;
                    if (!Physics.Raycast(o + new Vector3(u, y, -3f), Vector3.forward, out var hit, 30f) || LedgeFind.IsTerrain(hit.collider))
                    {
                        // a notch is open on purpose
                        bool notch = y > 19.3f && Main.Hands.Any(h => Mathf.Abs(u - h.Dip) < 3.8f);
                        if (notch) continue;
                        int col = Mathf.FloorToInt((u + half) / 8f) + 1;
                        bad[col] = bad.TryGetValue(col, out int k) ? k + 1 : 1;
                    }
                }
            Log($"holes: {n} straight looks at the wall, 0.2 m apart; through it to the hill or the sky: {bad.Values.Sum()}{(bad.Count > 0 ? " (column: looks) " + string.Join(", ", bad.Select(b => b.Key + ": " + b.Value)) : "")}");
            if (bad.Count > 0) Fail("holes in the wall");
            // the top, looked at from above: snow or land under every point, and how deep a step between neighbours
            int deep = 0;
            float worst = 0f;
            Vector3 at = Vector3.zero;
            for (float u = -half; u < half; u += 0.25f)
            {
                float was = float.NaN;
                for (float y = 7f; y < 14f; y += 0.25f)
                {
                    if (!Physics.Raycast(o + new Vector3(u, 40f, y), Vector3.down, out var hit, 60f)) continue;
                    if (!float.IsNaN(was) && Mathf.Abs(hit.point.y - was) > 0.6f)
                    {
                        deep++;
                        if (Mathf.Abs(hit.point.y - was) > worst)
                        {
                            worst = Mathf.Abs(hit.point.y - was);
                            at = hit.point - o;
                        }
                    }
                    was = hit.point.y;
                }
            }
            Log($"the top from above, 7 to 14 m behind the front: {deep} steps over 0.6 m in 0.25 m, the worst {worst:0.0} m at u {at.x:0.0}, {at.z:0.0} m behind");
            var worstBy = new Dictionary<string, (float over, float mean, int k)>();
            foreach (var p in Yard.Wall.Parts.GroupBy(p => p.Name).Select(g => g.First()))
            {
                var go = new GameObject("drawn " + p.Name);
                go.transform.SetPositionAndRotation(p.At.position + Vector3.up * 500f, p.At.rotation);
                var drawn = go.AddComponent<MeshCollider>();
                drawn.sharedMesh = p.Near.GetComponent<MeshFilter>().sharedMesh;
                var solid = new GameObject("solid").AddComponent<MeshCollider>();
                solid.transform.SetPositionAndRotation(go.transform.position, go.transform.rotation);
                solid.sharedMesh = p.Solid.sharedMesh;
                Physics.SyncTransforms();
                var b = drawn.bounds;
                bool snow = p.Name.Contains("Snow") || p.Name.Contains("Cone");
                float w = 0f, sum = 0f;
                int k = 0;
                for (float u = b.min.x + 0.1f; u < b.max.x; u += 0.2f)
                    for (float v = 0.1f; v < (snow ? b.size.z : b.size.y); v += 0.2f)
                    {
                        var ray = snow ? new Ray(new Vector3(u, b.max.y + 1f, b.min.z + v), Vector3.down) : new Ray(new Vector3(u, b.min.y + v, b.min.z - 1f), Vector3.forward);
                        if (!drawn.Raycast(ray, out var a, 40f) || !solid.Raycast(ray, out var c, 40f)) continue;
                        float d = Mathf.Abs(a.distance - c.distance);
                        // one of the two went past an edge: not the same face
                        if (d > 0.6f) continue;
                        w = Mathf.Max(w, d);
                        sum += d;
                        k++;
                    }
                worstBy[p.Name] = (w, sum / Mathf.Max(1, k), k);
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(solid.gameObject);
            }
            Log("solid shape against the drawn one, cm (worst / mean): " + string.Join("; ", worstBy.OrderByDescending(x => x.Value.over).Take(12).Select(x => $"{x.Key} {x.Value.over * 100f:0}/{x.Value.mean * 100f:0.0}")));
        }

        // ---------------- where the game's own ledge finder lets him go ----------------
        // the bank runs: bare hands come up to 42 to 44 degrees, no steeper
        const float WalkDeg = 44f;
        sealed class Node
        {
            public Vector3 P;
            public Node From;
            public bool Climb;
            public Vector3 Into;
            public float Up;
            public float Cost;
        }
        static readonly Collider[] nodeCols = new Collider[16];
        // his real width, the skin with it (0.78 m; it was 0.48 m until CLIMB-SPEED-1), from a step's height up
        static bool RoomAt(Vector3 p)
        {
            var c = H.Player.Controller;
            float r = c.radius + c.skinWidth;
            int k = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (c.stepOffset + r), p + Vector3.up * (c.height - c.radius), r, nodeCols, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++) if (!nodeCols[i].transform.IsChildOf(H.Player.transform)) return false;
            return true;
        }
        static (int, int, int) KeyOf(Vector3 p, float g) => (Mathf.RoundToInt(p.x / g), Mathf.RoundToInt(p.y / 0.5f), Mathf.RoundToInt(p.z / g));
        /// <summary>Every place he can come to from the starts: a walk of 0.4 m steps (up to WalkDeg, a step up to 0.35 m, a drop to 3 m) and the game's own ledge finder in 12 directions. Not in it: a running jump.</summary>
        static Dictionary<(int, int, int), Node> Flood(IEnumerable<Vector3> starts, float uMin, float uMax, float stopY, out Node top, float grid = 0.4f, bool careful = false, bool quick = false)
        {
            var o = Yard.Wall.transform.position;
            var q = H.Climber.Query();
            var seen = new Dictionary<(int, int, int), Node>();
            // cheapest first: a climb of 1.9 to 2.6 m goes by a jump and a catch, the least sure one
            var open = new SortedDictionary<int, Queue<Node>>();
            int left = 0;
            top = null;
            void Put1(Node n)
            {
                if (n.From != null && floodBar != null && floodBar(n.P)) return;
                if (seen.TryGetValue(KeyOf(n.P, grid), out var had) && had.Cost <= n.Cost) return;
                seen[KeyOf(n.P, grid)] = n;
                int k = Mathf.RoundToInt(n.Cost * 20f);
                if (!open.TryGetValue(k, out var l)) open[k] = l = new Queue<Node>();
                l.Enqueue(n);
                left++;
            }
            foreach (var s in starts) Put1(new Node { P = s });
            bool Edge(Vector3 p)
            {
                for (int i = 0; i < 8; i++)
                    if (!LedgeFind.Down(q, p + Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward * 0.45f + Vector3.up * 1f, 2.2f, out _, out _, out _)) return true;
                return false;
            }
            while (left > 0)
            {
                var first = open.First();
                var n = first.Value.Dequeue();
                if (first.Value.Count == 0) open.Remove(first.Key);
                left--;
                if (seen[KeyOf(n.P, grid)] != n) continue;
                if (floodGoal != null ? floodGoal(n.P) : n.P.y - o.y >= stopY)
                {
                    top ??= n;
                    // the cheapest way up is all the climber asks
                    if (quick) break;
                    continue;
                }
                for (int i = 0; i < 8; i++)
                {
                    var d = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
                    var x = n.P + d * grid;
                    if (floodIn.HasValue ? !floodIn.Value.Contains(new Vector2(x.x, x.z)) : x.x < o.x + uMin || x.x > o.x + uMax || x.z < o.z - 7f || x.z > o.z + 16f) continue;
                    if (!LedgeFind.Down(q, x + Vector3.up * 1f, 4f, out var p, out var nn, out _)) continue;
                    float rise = p.y - n.P.y;
                    if (Vector3.Angle(nn, Vector3.up) > WalkDeg || rise > grid * Mathf.Tan(WalkDeg * Mathf.Deg2Rad) + 0.1f || !RoomAt(p)) continue;
                    if (Physics.Raycast(n.P + Vector3.up * 0.9f, d, grid, ~(1 << H.Player.gameObject.layer))) continue;
                    if (careful && Edge(p)) continue;
                    if (walkBan.Any(b => Flat(b.at - n.P).sqrMagnitude < 0.0625f && Flat(b.to - p).sqrMagnitude < 0.0625f)) continue;
                    Put1(new Node { P = p, From = n, Cost = n.Cost + grid * 0.25f });
                }
                // the finder only where rock is near
                for (int i = 0; i < 12; i++)
                {
                    var d = Quaternion.Euler(0f, 30f * i, 0f) * Vector3.forward;
                    var l = LedgeFind.Find(q, n.P, d);
                    if (!l.Ok) continue;
                    if (banned.Any(b => (b.at - n.P).sqrMagnitude < 0.04f && Vector3.Angle(b.into, l.Into) < 25f)) continue;
                    Put1(new Node { P = l.Stand, From = n, Climb = true, Into = l.Into, Up = l.Height, Cost = n.Cost + (l.Height < 1.9f ? 1f : l.Height < 2.62f ? 4f : 1.5f) });
                }
            }
            return seen;
        }
        static List<Vector3> FootOf(float u0, float u1)
        {
            var o = Yard.Wall.transform.position;
            var l = new List<Vector3>();
            for (float u = u0; u <= u1; u += 0.4f)
                if (LedgeFind.Down(H.Climber.Query(), o + new Vector3(u, 6f, -5f), 8f, out var p, out _, out _)) l.Add(p);
            return l;
        }
        // where he stands and the free spots half a step round him
        static List<Vector3> Round(Vector3 at)
        {
            var l = new List<Vector3> { at };
            foreach (float r in new[] { 0.3f, 0.6f })
                for (int i = 0; i < 8; i++)
                {
                    var d = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
                    if (Physics.Raycast(at + Vector3.up * 0.9f, d, r, ~(1 << H.Player.gameObject.layer))) continue;
                    if (LedgeFind.Down(H.Climber.Query(), at + d * r + Vector3.up * 0.8f, 1.3f, out var p, out var n, out _) && Vector3.Angle(n, Vector3.up) <= WalkDeg && RoomAt(p)) l.Add(p);
                }
            return l;
        }
        static List<Node> Way(Node n)
        {
            var l = new List<Node>();
            for (; n != null; n = n.From) l.Add(n);
            l.Reverse();
            return l;
        }
        static void CliffSearch()
        {
            var o = Yard.Wall.transform.position;
            float half = Main.Columns * 4f;
            H.Player.Place(o + new Vector3(0f, 0f, -60f), 0f);
            Physics.SyncTransforms();
            var row = Main.Rows[0];
            var seen = Flood(FootOf(-half + 1f, half - 1f), -half, half, 21f, out _);
            Log($"search, every place he can come to from the foot by walking and by the game's ledge finder ({seen.Count} places); by column, the highest place, m over the foot:");
            var sb = new StringBuilder("   ");
            for (int c = 0; c < Main.Columns; c++)
            {
                float u = Main.Col(c);
                var here = seen.Values.Where(n => Mathf.Abs(n.P.x - o.x - u) <= 4f).ToList();
                float up = here.Count > 0 ? here.Max(n => n.P.y) - o.y : 0f;
                sb.Append($"{c + 1} {row[c]} {up:0.0}; ");
                bool handHere = row[c][0] == 'H';
                bool next = c > 0 && row[c - 1][0] == 'H' || c + 1 < row.Length && row[c + 1][0] == 'H';
                if (!handHere && !next && up > 6f) Fail($"search: he comes to {up:0.0} m in column {c + 1} ({row[c]})");
                if (handHere && up < NotchM) Fail($"search: he comes only to {up:0.0} m on way {row[c]}");
            }
            Log(sb.ToString());
            foreach (var h in Main.Hands)
            {
                Flood(FootOf(h.U - 6f, h.U + 6f), h.U - 7f, h.U + 7f, 21f, out var top, 0.2f);
                if (top == null)
                {
                    CliffWhy(h);
                    Log($"   way {(h.A ? "A" : "B")}: the finder has no way to the top");
                    continue;
                }
                var way = Way(top);
                Log($"   way {(h.A ? "A" : "B")}: {way.Count(n => n.Climb)} climbs: " + string.Join(", ", way.Where(n => n.Climb).Select(n => $"{n.Up:0.0} m to {n.P.y - o.y:0.0}")));
                // the walls beside it, reached from its rests
                var all = Flood(FootOf(h.U - 6f, h.U + 6f), h.U - 20f, h.U + 20f, 99f, out _);
                var off = all.Values.Where(n => Mathf.Abs(n.P.x - o.x - h.U) > 4f && n.P.y - o.y > 4f && n.P.y - o.y < 19f && n.P.z - o.z < 8f).ToList();
                Log($"   way {(h.A ? "A" : "B")}: places beside it, off its own 8 m, 4 to 22 m up: {off.Count}{(off.Count > 0 ? $", farthest {off.Max(n => Mathf.Abs(n.P.x - o.x - h.U)):0.0} m from its middle" : "")}");
            }
        }

        // why the finder stops: every verdict round the highest rest
        static void CliffWhy(CliffLine.Hand h)
        {
            var o = Yard.Wall.transform.position;
            var all = Flood(FootOf(h.U - 6f, h.U + 6f), h.U - 7f, h.U + 7f, 99f, out _, 0.2f);
            float hi = all.Values.Max(n => n.P.y);
            var rest = all.Values.Where(n => n.P.y > hi - 1f).ToList();
            Log($"      stops at {hi - o.y:0.0} m; {rest.Count} places on that rest, u {rest.Min(n => n.P.x) - o.x - h.U:0.0} to {rest.Max(n => n.P.x) - o.x - h.U:0.0} of the column, {rest.Min(n => n.P.z) - o.z:0.0} to {rest.Max(n => n.P.z) - o.z:0.0} m behind");
            var says = new Dictionary<string, (int n, float lo, Vector3 at)>();
            foreach (var n in rest)
                for (int i = 0; i < 24; i++)
                {
                    var l = LedgeFind.Find(H.Climber.Query(), n.P, Quaternion.Euler(0f, 15f * i, 0f) * Vector3.forward);
                    if (l.Verdict == "nothing") continue;
                    float up = l.Crest.y > 0f ? l.Crest.y - o.y : l.Height + n.P.y - o.y;
                    string k = l.Verdict + (up > hi - o.y + 0.5f ? " (higher)" : "");
                    if (!says.TryGetValue(k, out var v) || l.Height < v.lo) v = (v.n, l.Height, l.Feet - o);
                    says[k] = (v.n + 1, v.lo, v.at);
                }
            foreach (var s in says) Log($"      {s.Key}: {s.Value.n} times, the lowest {s.Value.lo:0.00} m over his feet, from {s.Value.at}");
        }

        // ---------------- the bot with real keys ----------------
        static bool Busy => H.Mix.Climbing || H.Mix.ClimbExiting || F.OnWall || F.IsDown || F.DownShown > 0f;
        static void Face(Vector3 d)
        {
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            H.Camera.Yaw = yaw;
            H.Player.Yaw = yaw;
        }
        static IEnumerator WalkTo(Vector3 to, float near, float limitS)
        {
            float t = 0f;
            while (t < limitS && !Busy)
            {
                var d = Flat(to - H.Player.transform.position);
                if (d.magnitude < near) break;
                Face(d);
                Mv(0f, 1f);
                yield return null;
                t += Time.deltaTime;
            }
            Mv(0f, 0f);
            yield return null;
        }
        static IEnumerator Rested(float limitS)
        {
            float t = 0f;
            while (t < limitS && (Busy || !H.Player.Grounded))
            {
                yield return null;
                t += Time.deltaTime;
            }
        }
        // the way out: the solid snow and rock along the middle of the dip, as the walker meets it
        static void CliffDip(CliffLine.Hand h)
        {
            var o = Yard.Wall.transform.position;
            for (float side = -0.8f; side <= 0.81f; side += 0.8f)
            {
                var sb = new StringBuilder($"      the dip, {side:0.0} m off its middle, height by m behind the front (slope): ");
                for (float z = 5f; z <= 14f; z += 0.5f)
                {
                    if (!LedgeFind.Down(H.Climber.Query(), o + new Vector3(h.Dip + side, 30f, z), 40f, out var p, out var n, out _)) continue;
                    sb.Append($"{z:0.0}: {p.y - o.y:0.0} ({Vector3.Angle(n, Vector3.up):0})  ");
                }
                Log(sb.ToString());
            }
        }
        static readonly List<(Vector3 at, Vector3 into)> banned = new List<(Vector3, Vector3)>();
        static int notches;
        // the free room over his head where he stands and nearer to the wall: rock over him stops a jump
        static string Overhead(Vector3 feet, Vector3 into)
        {
            var all = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                var from = feet + into * (0.2f * i) + Vector3.up * 1.4f;
                bool hit = Physics.SphereCast(from, 0.25f, Vector3.up, out var h, 3f, ~0, QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(H.Player.transform);
                all.Add($"{0.2f * i:0.0} m on: {(hit ? (h.distance + 0.25f - 0.4f).ToString("0.00") + " m (" + h.collider.name + ")" : "free")}");
            }
            return string.Join(", ", all);
        }

        static IEnumerator CliffClimb(CliffLine.Hand h, int round, Vector3? from0 = null)
        {
            string name = "way " + (h.A ? "A" : "B") + (from0.HasValue ? $", from {from0.Value.y - Yard.Wall.transform.position.y:0.0} m" : "") + ", try " + round;
            var o = Yard.Wall.transform.position;
            if (round == 1) CliffDip(h);
            bool notch = false;
            yield return Put(PlaygroundCliff.Foot(h, 12f), Vector3.forward, false);
            // Place would put him on the land's height, inside the rock
            if (from0.HasValue) H.Player.Teleport(from0.Value + Vector3.up * 0.03f, 0f);
            rec = null;
            banned.Clear();
            (Vector3, Vector3)? led = null;
            int traced = 0;
            float started = Time.time, least = 100f;
            int climbs = 0, misses = 0, falls = 0, spots = 0, again = 0;
            var steps = new List<string>();
            var took = System.Diagnostics.Stopwatch.StartNew();
            shots = new List<Texture2D>();
            shotW = 640;
            shotEvery = 999f;
            bool done = false;
            string stop = "";
            if (!from0.HasValue) yield return WalkTo(PlaygroundCliff.Foot(h, 5f) + Vector3.right * (0.6f * (round - 2)), 0.3f, 8f);
            for (int turn = 0; turn < 70 && !done && stop == ""; turn++)
            {
                yield return Rested(10f);
                if (took.Elapsed.TotalSeconds > 200)
                {
                    stop = "the test's time is up";
                    break;
                }
                var at = H.Player.transform.position;
                if (at.z - o.z > 14f && at.y - o.y > NotchM)
                {
                    done = true;
                    break;
                }
                if (at.y - o.y > NotchM && turn < 68)
                {
                    // up in the notch: straight out through the dip
                    notch = true;
                    var was = at;
                    yield return WalkTo(new Vector3(o.x + h.Dip, 0f, o.z + 20f), 1f, 12f);
                    var now = H.Player.transform.position;
                    steps.Add($"in the notch: walks from {was.y - o.y:0.0} m, {was.z - o.z:0.0} behind, to {now.y - o.y:0.0} m, {now.z - o.z:0.0} behind; ground under him {H.Body.SlopeDeg:0} degrees");
                    if (now.z - o.z > 14f) continue;
                    Tap(Key.Space);
                    Mv(0f, 1f);
                    yield return Frames(10);
                    steps.Add("      Space there: " + H.Climber.WorldNote);
                    yield return Rested(8f);
                    Mv(0f, 0f);
                    if (H.Player.transform.position.z < now.z + 0.3f && H.Player.transform.position.y < now.y + 0.3f) stop = "stuck in the notch";
                    if (stop == "") continue;
                    // the proof: the same walk with the walk rules (which read the land's height, not what he stands on) off
                    var here = H.Player.transform.position;
                    float landAt = H.Course.Data.SurfaceHeight(here.x, here.z);
                    float landOn = H.Course.Data.SurfaceHeight(here.x, here.z + 1f);
                    steps.Add($"      he stands at {here.y - o.y:0.0} m; the land in the rock under him is at {landAt - o.y:0.0} m, 1 m on at {landOn - o.y:0.0} m; the rules read {H.Body.SlopeDeg:0} degrees, refused {H.Body.Refused}, sliding {H.Body.Sliding}");
                    var rules = H.Player.Rules;
                    H.Player.Rules = null;
                    yield return WalkTo(new Vector3(o.x + h.Dip, 0f, o.z + 20f), 1f, 12f);
                    H.Player.Rules = rules;
                    var free = H.Player.transform.position;
                    steps.Add($"      the same walk with the walk rules off (test only): to {free.y - o.y:0.0} m, {free.z - o.z:0.0} behind");
                    break;
                }
                Flood(Round(at), h.U - 5f, h.U + 5f, NotchM, out var top, 0.2f, true, true);
                if (top == null) Flood(Round(at), h.U - 5f, h.U + 5f, NotchM, out top, 0.2f, false, true);
                if (top == null && falls < 3 && (at.y - o.y < 1f || banned.Count == 0 || again >= 5))
                {
                    falls++;
                    steps.Add($"no way on from {at.y - o.y:0.0} m (u {at.x - o.x - h.U:0.0}, {at.z - o.z:0.0} behind): begins once more at the foot");
                    again = 0;
                    // the spots that failed stay barred, so that he comes another way
                    if (at.y - o.y < 1f) banned.Clear();
                    else if (led.HasValue) banned.Add(led.Value);
                    led = null;
                    yield return Put(PlaygroundCliff.Foot(h, 5f), Vector3.forward, false);
                    if (from0.HasValue) H.Player.Teleport(from0.Value + Vector3.up * 0.03f, 0f);
                    rec = null;
                    continue;
                }
                if (top == null && banned.Count > 0 && again < 5)
                {
                    // every spot tried once: he tries them again
                    again++;
                    banned.Clear();
                    continue;
                }
                if (top == null)
                {
                    stop = $"no way on from {at.y - o.y:0.0} m (u {at.x - o.x - h.U:0.0}, {at.z - o.z:0.0} behind)";
                    break;
                }
                foreach (var n in Way(top))
                {
                    if (!n.Climb)
                    {
                        yield return WalkTo(n.P, 0.1f, 3f);
                        if (Busy) break;
                        continue;
                    }
                    var before = H.Player.transform.position;
                    // where he really stands now: the finder's best way up within 30 degrees
                    var into = n.Into;
                    float bestUp = -1f;
                    for (int i = -6; i <= 6; i++)
                    {
                        var d = Quaternion.Euler(0f, 5f * i, 0f) * n.Into;
                        var l = LedgeFind.Find(H.Climber.Query(), before, d);
                        if (!l.Ok || l.Height < bestUp + 0.05f) continue;
                        bestUp = l.Height;
                        into = d;
                    }
                    // as a player does it: W till he looks at the wall, then Space
                    for (int i = 0; i < 20; i++)
                    {
                        Face(into);
                        Mv(0f, 1f);
                        yield return null;
                        if (Vector3.Angle(H.Player.transform.forward, into) < 15f) break;
                    }
                    var here2 = LedgeFind.Find(H.Climber.Query(), H.Player.transform.position, into);
                    if (!here2.Ok)
                    {
                        // not from this very spot: he does not press, and looks for another
                        Mv(0f, 0f);
                        banned.Add(((n.From ?? n).P, n.Into));
                        spots++;
                        break;
                    }
                    string head = Overhead(H.Player.transform.position, into);
                    var line = new System.Text.StringBuilder();
                    Tap(Key.Space);
                    yield return Frames(6);
                    string note = H.Climber.WorldNote;
                    // a turn to the wall or a jump comes before some climbs
                    float high = before.y;
                    string atTop = "";
                    for (int i = 0; i < 50; i++)
                    {
                        yield return null;
                        var p = H.Player.transform.position;
                        if (i < 40 && i % 2 == 0) line.Append($" {p.y - before.y:0.00}/{Vector3.Dot(p - before, into):0.00}{(H.Player.Grounded ? "g" : "")}{(H.Climber.CatchPending ? "c" : "")}");
                        if (p.y <= high || H.Climber.Mix.Climbing) continue;
                        high = p.y;
                        var l = LedgeFind.Find(H.Climber.Query(), p, into);
                        atTop = $"; at the top of the jump {p.y - before.y:0.00} m up, the finder: {l.Verdict}, {l.Height:0.00} m over his feet, {Vector3.Angle(H.Climber.Mix.transform.forward, l.Into):0} degrees off his body, {new Vector2(p.x - before.x, p.z - before.z).magnitude:0.00} m from where he stood; game: {H.Climber.WorldNote}";
                    }
                    yield return Rested(8f);
                    Mv(0f, 0f);
                    yield return Frames(12);
                    var now = H.Player.transform.position;
                    least = Mathf.Min(least, H.Body.Stamina);
                    if (now.y > before.y + 0.5f * n.Up)
                    {
                        climbs++;
                        led = ((n.From ?? n).P, n.Into);
                        steps.Add($"{before.y - o.y:0.0} to {now.y - o.y:0.0} m ({now.y - before.y:0.0})");
                        shots.Add(Shot());
                    }
                    else
                    {
                        misses++;
                        banned.Add(((n.From ?? n).P, n.Into));
                        steps.Add($"missed at {before.y - o.y:0.0} m: {note}{(note.Contains("the catch") ? atTop : "")}");
                        if (note.Contains("the catch") && traced++ < 3) steps.Add($"         free over his head {head}; up/forward each 2nd frame (g = stands, c = waits for the catch):{line}");
                    }
                    break;
                }
            }
            var end = H.Player.transform.position;
            shots.Add(Shot());
            Sheet("cliff_" + (h.A ? "A" : "B"), 4, 12);
            string from = Out + "cliff_" + (h.A ? "A" : "B") + ".png";
            if (File.Exists(from))
            {
                if (notch) File.Copy(from, COut + "climb_" + (h.A ? "A" : "B") + (from0.HasValue ? "_upper" : "") + ".png", true);
                File.Delete(from);
            }
            Log($"{name}, real keys, bare hands: {(done ? "ON TOP and out of the dip" : "NOT UP: " + stop)}, ends {end.y - o.y:0.0} m up, {end.z - o.z:0.0} m behind the front; {climbs} climbs, {misses} misses, {spots} spots left for a better one, {falls} new starts, {Time.time - started:0} s, stamina never under {least:0}");
            foreach (var s in steps) Log("      " + s);
            if (notch) notches++;
        }

        // he runs at the wall and presses Space all the time, every 1 m along it
        static IEnumerator CliffPush()
        {
            var o = Yard.Wall.transform.position;
            float half = Main.Columns * 4f;
            var best = new SortedDictionary<int, (float up, float u)>();
            var held = new SortedDictionary<int, float>();
            int runs = 0;
            for (float u = -half + 0.5f; u < half; u += 1f)
            {
                int col = Mathf.FloorToInt((u + half) / 8f);
                if (Main.Rows[0][col][0] == 'H') continue;
                runs++;
                yield return Put(o + new Vector3(u, 0f, -5f), Vector3.forward, false);
                rec = null;
                float t = 0f, up = 0f, hold = 0f, nextTap = 0.9f;
                while (t < 6f)
                {
                    Face(Quaternion.Euler(0f, 25f * Mathf.Sin(t * 2f), 0f) * Vector3.forward);
                    Mv(0f, 1f);
                    if (t > nextTap)
                    {
                        Tap(Key.Space);
                        nextTap = t + 0.7f;
                    }
                    yield return null;
                    t += Time.deltaTime;
                    float y = H.Player.transform.position.y - o.y;
                    up = Mathf.Max(up, y);
                    if (H.Player.Grounded) hold = Mathf.Max(hold, y);
                }
                Mv(0f, 0f);
                if (!best.TryGetValue(col, out var b) || up > b.up) best[col] = (up, u);
                held[col] = Mathf.Max(held.TryGetValue(col, out float hh) ? hh : 0f, hold);
            }
            var row = Main.Rows[0];
            Log($"push: {runs} runs at the plain wall, 1 m apart, 6 s each, Space all the time; by column, highest in the air / highest he stood, m:");
            Log("   " + string.Join("; ", best.Select(b => $"{b.Key + 1} {row[b.Key]} {b.Value.up:0.0}/{held[b.Key]:0.0}")));
            foreach (var b in held) if (b.Value > 3.3f) Fail($"push: he stood {b.Value:0.0} m up in column {b.Key + 1} ({row[b.Key]})");
        }

        // the end banks (46 degrees): he runs and crawls straight up them, from the front and from the side
        static IEnumerator CliffBanks()
        {
            var o = Yard.Wall.transform.position;
            foreach (float side in new[] { -1f, 1f })
                foreach (var (au, z, dir) in new[] { (80f, -40f, Vector3.forward), (86f, -40f, Vector3.forward), (50f, -8f, new Vector3(side, 0f, 0f)), (115f, 5f, new Vector3(-side, 0f, 0f)), (110f, 25f, new Vector3(-side, 0f, 0f)), (61f, -5f, Vector3.forward), (63f, -5f, new Vector3(side * 0.5f, 0f, 1f)), (58f, -4f, new Vector3(side, 0f, 0.4f)) })
                {
                    var at = o + new Vector3(side * au, 0f, z);
                    at.y = H.Course.Data.SurfaceHeight(at.x, at.z);
                    yield return Put(at, dir, false);
                    rec = null;
                    float t = 0f, up = 0f, nextTap = 1f, steep = 0f;
                    while (t < 45f && up < 23f)
                    {
                        Face(dir);
                        Mv(0f, 1f);
                        if (t > nextTap)
                        {
                            Tap(Key.Space);
                            nextTap = t + 0.8f;
                        }
                        yield return null;
                        t += Time.deltaTime;
                        up = Mathf.Max(up, H.Player.transform.position.y - o.y);
                        steep = Mathf.Max(steep, H.Body.SlopeDeg);
                    }
                    Mv(0f, 0f);
                    var e = H.Player.transform.position - o;
                    Log($"bank {(side < 0f ? "left" : "right")}, from u {side * au:0}, {z:0} m, going {dir}: highest {up:0.0} m in {t:0} s, ends at {e}, steepest ground under him {steep:0} degrees");
                    if (up > 20f) Fail($"bank: he gets up the {(side < 0f ? "left" : "right")} bank to {up:0.0} m with bare hands");
                }
        }

        static IEnumerator CliffFall()
        {
            var o = Yard.Wall.transform.position;
            var pg = H.GetComponent<PlaygroundFreeClimb>();
            var row1 = Main.Rows[0];
            Log("fall: over the top edge; where he comes to rest");
            var cols = new[] { 1, 6, 7, 8, 9, 10, 13 };
            foreach (int c in cols)
                foreach (bool run in new[] { false, true })
                {
                    float u = Main.Col(c) + 1f;
                    yield return Put(o + new Vector3(u, 26f, run ? 13f : 9f), Vector3.back, false);
                    rec = null;
                    pg.AddHealth(100f);
                    var life = pg.Health;
                    float t = 0f, topY = H.Player.transform.position.y - o.y;
                    float firstStop = float.NaN;
                    FreeClimbKeys.Hold(Key.LeftShift, run);
                    bool off = false;
                    var note = "";
                    while (t < 14f)
                    {
                        float y = H.Player.transform.position.y - o.y;
                        Face(Vector3.back);
                        // the key is let go once he is over the edge
                        Mv(0f, off ? 0f : 1f);
                        yield return null;
                        t += Time.deltaTime;
                        if (y < topY - 2.5f) off = true;
                        if (H.Climber.WorldNote != "" && note == "") note = H.Climber.WorldNote;
                        if (off && H.Player.Grounded && !Busy && float.IsNaN(firstStop) && y < topY - 2.5f)
                        {
                            firstStop = y;
                            break;
                        }
                    }
                    FreeClimbKeys.Hold(Key.LeftShift, false);
                    Mv(0f, 0f);
                    yield return Rested(8f);
                    yield return Frames(180);
                    var e = H.Player.transform.position - o;
                    string[] r2 = Main.Rows[1];
                    Log($"   column {c + 1} (row 1 {row1[c]}, row 2 {r2[c + 1]}), {(run ? "running" : "walking")}: from {topY:0.0} m; {(off ? $"first on his feet at {firstStop:0.0} m, rests at {e.y:0.0} m, {e.z:0.0} m behind the front, life {life:0} to {pg.Health:0}" : $"did not go over ({note})")}");
                    if (off && e.y > 4f)
                    {
                        // is he shut in up there? the finder from that rest, and a walk outwards
                        var all = Flood(Round(H.Player.transform.position), u - 12f, u + 12f, 99f, out _, 0.2f);
                        float hi = all.Values.Max(n => n.P.y) - o.y;
                        yield return WalkTo(H.Player.transform.position + Vector3.back * 6f, 0.5f, 4f);
                        yield return Rested(8f);
                        Log($"      from there the finder leads up to {hi:0.0} m; walking outwards he comes down to {H.Player.transform.position.y - o.y:0.0} m");
                    }
                    if (off && e.y < -0.5f) Fail("fell through the ground");
                    H.Body.ResetStamina();
                    yield return Frames(3);
                }
        }

        // on the top: 7 m along the snow caps from every column, with the walk rules and (test only) without them
        static IEnumerator CliffCaps()
        {
            var o = Yard.Wall.transform.position;
            foreach (float back in new[] { 6.4f, 7.2f, 8f, 9f, 10.5f })
                foreach (bool rulesOn in new[] { true, false })
                {
                    int runs = 0, fell = 0, stuck = 0, slid = 0;
                    float worst = 0f, steep = 0f;
                    string where = "";
                    var rules = H.Player.Rules;
                    for (int c = 1; c < Main.Columns; c++)
                    {
                        // the 4 m deep notch is no place for a walk along the edge
                        if (Main.Rows[0][c][0] == 'H') continue;
                        float u = Main.Col(c) - 3.5f;
                        yield return Put(o + new Vector3(u, 24f, back), Vector3.right, false);
                        rec = null;
                        if (!LedgeFind.Down(H.Climber.Query(), o + new Vector3(u, 30f, back), 10f, out var top, out _, out _)) continue;
                        H.Player.Place(top + Vector3.up * 0.03f, 90f);
                        if (!rulesOn) H.Player.Rules = null;
                        runs++;
                        bool slide = false;
                        float t = 0f;
                        while (t < 8f && H.Player.transform.position.x - o.x < u + 7f)
                        {
                            var p = H.Player.transform.position;
                            Face(new Vector3(1f, 0f, Mathf.Clamp((o.z + back - p.z) * 0.6f, -0.6f, 0.6f)));
                            Mv(0f, 1f);
                            yield return null;
                            t += Time.deltaTime;
                            p = H.Player.transform.position;
                            if (rulesOn && H.Body.Sliding && p.y - o.y > 20f)
                            {
                                slide = true;
                                steep = Mathf.Max(steep, H.Body.FallDeg);
                            }
                            if (p.y - o.y < 19f) break;
                            if (H.Player.Grounded && Physics.Raycast(p + Vector3.up * 1f, Vector3.down, out var hit, 3f, ~(1 << H.Player.gameObject.layer)))
                                worst = Mathf.Max(worst, Mathf.Abs(hit.point.y - p.y));
                        }
                        Mv(0f, 0f);
                        H.Player.Rules = rules;
                        var e = H.Player.transform.position - o;
                        if (slide) slid++;
                        if (e.y < 19f) fell++;
                        else if (e.x < u + 6.9f)
                        {
                            stuck++;
                            where += $" ({e.x:0},{e.y:0.0},{e.z:0.0})";
                        }
                        yield return Rested(6f);
                    }
                    Log($"caps, {back:0.0} m behind the front, walk rules {(rulesOn ? "on" : "off (test only)")}: {runs} walks of 7 m: {fell} times off the edge and down, {stuck} times stopped{where}, {slid} times told to slide by land in the rock (up to {steep:0} degrees); feet off the solid snow {worst * 100f:0} cm at most");
                    if (rulesOn && fell + stuck > 0) Fail($"caps {back:0.0}: {fell} falls, {stuck} stops of {runs}");
                }
        }
    }
}
