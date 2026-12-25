using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>
    /// CLIMB-ROCK-1: the bot at Art's crag, bare hands, real keys. -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Crag
    /// env CRAG_ONLY = search,front,left,lumps,pics (empty = all), or catch alone. Writes reports/climb/rock1/.
    /// </summary>
    public static partial class FreeClimbGate
    {
        static string ROut => Path.GetFullPath(Application.dataPath + "/../../reports/climb/rock1/");
        const int CragTries = 6;
        static string cragOnly = "";
        static bool RWant(string p) => cragOnly == "" || cragOnly.Split(',').Contains(p);

        // the search's own goal, and the places it may not use: the hill beside and behind the rock (he comes up on the rock, not round it)
        static System.Func<Vector3, bool> floodGoal, floodBar;
        // steps on foot he tried and did not get over: the next way goes round them
        static readonly List<(Vector3 at, Vector3 to)> walkBan = new List<(Vector3, Vector3)>();

        public static void Crag()
        {
            cragOnly = System.Environment.GetEnvironmentVariable("CRAG_ONLY") ?? "";
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "crag";
            Directory.CreateDirectory(Out);
            Directory.CreateDirectory(ROut);
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear();
            jobs.Push(CragRun());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static Vector2 zero;
        static Vector3 InCrag(Vector3 p) => new Vector3(p.x - zero.x, p.y - PlaygroundCrag.SnowM, p.z - zero.y);
        static string Say(Vector3 p)
        {
            var c = InCrag(p);
            return $"{c.y:0.0} m (x {c.x:0.0}, {c.z:0.0} in)";
        }
        static bool OnHill(Vector3 p) => p.y < H.Course.Data.SurfaceHeight(p.x, p.z) + 0.12f;

        static IEnumerator CragRun()
        {
            PlaygroundCrag crag = null;
            while (true)
            {
                H = Object.FindAnyObjectByType<PlaygroundHost>();
                if (H && H.Ready && Time.frameCount > 60)
                {
                    F = H.GetComponent<FreeClimber>();
                    Yard = H.GetComponent<PlaygroundCliff>();
                    crag = H.GetComponent<PlaygroundCrag>();
                    if (F && H.Body && Yard && Yard.Wall && crag && crag.Built) break;
                }
                yield return null;
            }
            Time.captureFramerate = 60;
            bare = true;
            H.ShowReadout = false;
            bones = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(H.Mix.Anim.GetBoneTransform).ToArray();
            hips = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Hips);
            head = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Head);
            Log($"the crag: {crag.Solid.Count} solid meshes; reach of his hands {H.Climber.S.ledge.maxHeight:0.0} m; gear off");
            zero = PlaygroundCrag.Whole;
            floodBar = p => InCrag(p).z > 2f && OnHill(p);
            if (RWant("pics")) yield return CragPics();
            if (cragOnly == "catch")
            {
                // the same grid twice: as it was, then with the ledge kept from the ground
                bool keep = H.Climber.S.ledge.catchKeep;
                H.Climber.S.ledge.catchKeep = false;
                yield return CragCatch();
                H.Climber.S.ledge.catchKeep = true;
                yield return CragCatch();
                yield return CragCatch(true);
                H.Climber.S.ledge.catchKeep = keep;
            }
            if (RWant("search")) CragSearch("the whole crag", 10f);
            bool AtFind(Vector3 p)
            {
                var c = InCrag(p) - PlaygroundCrag.Find;
                return Mathf.Abs(c.y) < 0.6f && new Vector2(c.x, c.z).magnitude < 0.9f;
            }
            // the top: Art's two top floors lie over 12.6 m
            bool AtTop(Vector3 p) => InCrag(p).y > 12.6f && !OnHill(p);
            foreach (var side in new[] { "front", "left" })
            {
                if (!RWant(side)) continue;
                int finds = 0, tops = 0;
                for (int i = 0; i < CragTries; i++)
                {
                    // front: straight under the find; left: at the left buttress
                    float x = side == "front" ? 1.8f + 0.8f * (i - 2.5f) : -11.5f + 1f * (i - 2.5f);
                    yield return CragClimb($"{side}, try {i + 1}", new Vector2(x, side == "front" ? -7f : -4.5f), AtFind, AtTop);
                    if (cragFind) finds++;
                    if (cragTop) tops++;
                }
                Log($"FROM THE {side.ToUpper()}: the find's ledge in {finds} of {CragTries} tries, the top in {tops} of {CragTries}");
                if (finds == 0) Fail($"crag: the find is not reached from the {side}");
                if (tops == 0) Fail($"crag: the top is not reached from the {side}");
            }
            if (RWant("lumps"))
            {
                zero = PlaygroundCrag.Lumps;
                CragSearch("the lumps", 6f);
                float high = searchHigh;
                int tops = 0;
                for (int i = 0; i < CragTries; i++)
                {
                    yield return CragClimb($"lumps, try {i + 1}", new Vector2(-12f + 4.5f * i, -8f), null, p => InCrag(p).y > high - 1f && !OnHill(p));
                    if (cragTop) tops++;
                }
                Log($"THE LUMPS: within 1 m of the highest place the finder knows ({high:0.0} m) in {tops} of {CragTries} tries");
            }
            floodBar = null;
            File.WriteAllText(ROut + "gate" + (cragOnly == "" ? "" : "_" + cragOnly.Replace(',', '_')) + ".txt", log.ToString() + string.Join("\n", fails.Select(f => "FAIL " + f)) + "\n");
        }

        static Rect CragRect => Rect.MinMaxRect(zero.x - 19f, zero.y - 9f, zero.x + 19f, zero.y + 14f);
        static List<Vector3> CragFoot(float x0, float x1)
        {
            var l = new List<Vector3>();
            for (float x = x0; x <= x1; x += 0.5f)
                if (LedgeFind.Down(H.Climber.Query(), PlaygroundCrag.World(zero, x, 8f, -7f), 16f, out var p, out _, out _)) l.Add(p);
            return l;
        }

        static float searchHigh;
        /// <summary>Every place the game's own rules let him come to from the snow in front, against Art's list of ledges</summary>
        static void CragSearch(string name, float tallM)
        {
            H.Player.Place(PlaygroundCrag.World(zero, 0f, 0f, -30f), 0f);
            Physics.SyncTransforms();
            floodIn = CragRect;
            var all = Flood(CragFoot(-15f, 15f), 0f, 0f, 99f, out _, 0.2f);
            floodIn = null;
            var rock = all.Values.Where(n => !OnHill(n.P)).ToList();
            searchHigh = rock.Count > 0 ? rock.Max(n => InCrag(n.P).y) : 0f;
            Log($"search, {name}: {all.Count} places, {rock.Count} on the rock, the highest at {searchHigh:0.0} m");
            if (searchHigh < tallM) Fail($"crag search, {name}: he comes only to {searchHigh:0.0} m");
            if (zero != PlaygroundCrag.Whole) return;
            var ledges = JsonUtility.FromJson<Ledges>("{\"all\":" + File.ReadAllText(Path.GetFullPath(Application.dataPath + "/_Survival/Playground/Crag/ledges.json")) + "}").all;
            int art = 0, both = 0, more = 0;
            var lost = new List<string>();
            var whys = new List<string>();
            var won = new List<string>();
            foreach (var l in ledges)
            {
                var m = PlaygroundCrag.World(zero, l.mid[0], l.mid[2], l.mid[1]);
                float r = Mathf.Sqrt(l.area / Mathf.PI) + 0.4f;
                bool on = rock.Any(n => Mathf.Abs(n.P.y - m.y) < 0.7f && Flat(n.P - m).magnitude < r);
                string at = $"{l.mid[2]:0.0} m (x {l.mid[0]:0.0}, {l.mid[1]:0.0} in, {l.area:0.0} m2)";
                if (l.hand) art++;
                if (l.hand && on) both++;
                if (l.hand && !on) lost.Add(at);
                if (l.hand && !on) whys.Add("      " + at + ": " + WhyNot(m, r, rock));
                if (!l.hand && on)
                {
                    more++;
                    won.Add(at);
                }
            }
            Log($"   Art's {ledges.Length} ledges: Art's test reaches {art}; the game's finder reaches {both} of those and {more} more");
            Log("   not in the game: " + (lost.Count > 0 ? string.Join(", ", lost) : "none"));
            foreach (var w in whys) Log(w);
            Log("   only in the game: " + (won.Count > 0 ? string.Join(", ", won) : "none"));
        }
        // why a ledge is not come to: from the places he does come to, near it and under it, what the finder says towards it; and whether one could stand on it at all
        static string WhyNot(Vector3 m, float r, List<Node> rock)
        {
            var q = H.Climber.Query();
            string stand = "";
            if (!LedgeFind.Down(q, m + Vector3.up * 0.6f, 1.4f, out var g, out var gn, out _)) stand = "no floor at its middle; ";
            else if (Vector3.Angle(gn, Vector3.up) > WalkDeg) stand = $"its middle leans {Vector3.Angle(gn, Vector3.up):0} deg; ";
            else if (!RoomAt(g)) stand = "no room to stand at its middle; ";
            var near = rock.Where(n => n.P.y < m.y + 0.3f && Flat(n.P - m).magnitude < r + 2f).ToList();
            if (near.Count == 0)
            {
                var c = rock.OrderBy(n => (n.P - m).sqrMagnitude).First();
                return stand + $"no place of his within 2 m of its rim; the nearest is {Say(c.P)}, {Flat(c.P - m).magnitude:0.0} m to the side and {m.y - c.P.y:0.0} m under";
            }
            var says = new Dictionary<string, int>();
            foreach (var n in near)
            {
                var d = Flat(m - n.P);
                if (d.magnitude < 0.05f) continue;
                for (int i = -2; i <= 2; i++)
                {
                    var l = LedgeFind.Find(q, n.P, Quaternion.Euler(0f, 20f * i, 0f) * d.normalized);
                    string v = l.Ok ? $"a hold {l.Height:0.0} m up, not on it" : l.Verdict;
                    says.TryGetValue(v, out int k);
                    says[v] = k + 1;
                }
            }
            var best = near.OrderByDescending(n => n.P.y).First();
            return stand + $"{near.Count} places near and under, the highest {m.y - best.P.y:0.0} m under it; the finder says " + string.Join(", ", says.OrderByDescending(x => x.Value).Take(4).Select(x => $"'{x.Key}' x{x.Value}"));
        }
        [System.Serializable]
        sealed class Ledges
        {
            public Shelf[] all;
        }
        [System.Serializable]
        sealed class Shelf
        {
            public float area;
            public float[] mid;
            public bool hand;
        }

        static bool cragFind, cragTop;
        static readonly List<string> stuckAt = new List<string>();

        /// <summary>Up to the find (when there is one), then to the top; a new start at the foot at most twice</summary>
        static IEnumerator CragClimb(string name, Vector2 from, System.Func<Vector3, bool> find, System.Func<Vector3, bool> top)
        {
            cragFind = cragTop = false;
            var start = PlaygroundCrag.World(zero, from.x, 0f, from.y);
            yield return Put(start, Vector3.forward, false);
            rec = null;
            banned.Clear();
            walkBan.Clear();
            float began = Time.time, least = 100f, leastAt = 0f, walkedOut = 0f;
            int climbs = 0, misses = 0, starts = 0, again = 0, held = 0, hops = 0;
            (Vector3, Vector3)? led = null;
            var steps = new List<string>();
            var took = System.Diagnostics.Stopwatch.StartNew();
            shots = new List<Texture2D>();
            shotW = 640;
            shotEvery = 999f;
            string stop = "";
            var goal = find ?? top;
            for (int turn = 0; turn < 90 && stop == ""; turn++)
            {
                yield return Rested(10f);
                if (took.Elapsed.TotalSeconds > 400)
                {
                    stop = "the test's time is up";
                    break;
                }
                var at = H.Player.transform.position;
                if (find != null && !cragFind && find(at))
                {
                    cragFind = true;
                    steps.Add($"AT THE FIND after {Time.time - began:0} s, stamina {H.Body.Stamina:0}");
                    shots.Add(Shot());
                    banned.Clear();
                    goal = top;
                }
                if (goal == top && top(at))
                {
                    cragTop = true;
                    shots.Add(Shot());
                    break;
                }
                Node to = null;
                for (int pass = 0; pass < 4 && to == null; pass++)
                {
                    floodGoal = goal;
                    floodIn = CragRect;
                    Flood(Round(at), 0f, 0f, 0f, out to, pass < 2 ? 0.2f : pass == 2 ? 0.15f : 0.25f, pass == 0, true);
                    floodGoal = null;
                    floodIn = null;
                }
                if (to == null && banned.Count + walkBan.Count > 0 && again < 4)
                {
                    // every spot tried once: he tries them again
                    again++;
                    banned.Clear();
                    walkBan.Clear();
                    continue;
                }
                if (to == null)
                {
                    string here = $"no way on from {Say(at)}";
                    steps.Add(here);
                    stuckAt.Add(name + ": " + here);
                    if (starts++ >= 2)
                    {
                        stop = here;
                        break;
                    }
                    again = 0;
                    if (led.HasValue) banned.Add(led.Value);
                    led = null;
                    yield return Put(start, Vector3.forward, false);
                    rec = null;
                    continue;
                }
                foreach (var n in Way(to))
                {
                    if (!n.Climb)
                    {
                        var p0 = H.Player.transform.position;
                        yield return WalkTo(n.P, 0.1f, 3f);
                        if (Busy) break;
                        var off = Flat(n.P - H.Player.transform.position).magnitude;
                        if (off < 0.35f) continue;
                        // W alone does not bring him there: W and Space, as a player would
                        var stood = H.Player.transform.position;
                        Face(Flat(n.P - stood));
                        Mv(0f, 1f);
                        yield return Frames(3);
                        Tap(Key.Space);
                        for (int i = 0; i < 240 && (i < 30 || Busy || !H.Player.Grounded); i++)
                        {
                            if (i == 45) Mv(0f, 0f);
                            yield return null;
                        }
                        Mv(0f, 0f);
                        yield return Frames(6);
                        float left = Flat(n.P - H.Player.transform.position).magnitude;
                        if (left < 0.6f && Mathf.Abs(H.Player.transform.position.y - n.P.y) < 0.4f && (H.Player.transform.position - stood).magnitude > 0.2f)
                        {
                            hops++;
                            steps.Add($"W did not do it, W + Space did: {Say(p0)} to {Say(H.Player.transform.position)}");
                            break;
                        }
                        walkBan.Add((n.From != null ? n.From.P : p0, n.P));
                        walkBan.Add((stood, n.P));
                        held++;
                        walkedOut += off;
                        steps.Add($"W does not bring him from {Say(p0)} to {Say(n.P)}: nor does Space: he stood {off:0.0} m from it, now at {Say(H.Player.transform.position)}; the walk rules read {H.Body.SlopeDeg:0} degrees{(H.Body.Refused ? ", refused" : "")}{(H.Body.Sliding ? ", sliding" : "")}, the land under him is {H.Player.transform.position.y - H.Course.Data.SurfaceHeight(H.Player.transform.position.x, H.Player.transform.position.z):0.0} m down");
                        if (held > 40) stop = $"held by the walk at {Say(H.Player.transform.position)}";
                        break;
                    }
                    var before = H.Player.transform.position;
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
                    for (int i = 0; i < 20; i++)
                    {
                        Face(into);
                        Mv(0f, 1f);
                        yield return null;
                        if (Vector3.Angle(H.Player.transform.forward, into) < 15f) break;
                    }
                    if (!LedgeFind.Find(H.Climber.Query(), H.Player.transform.position, into).Ok)
                    {
                        Mv(0f, 0f);
                        banned.Add(((n.From ?? n).P, n.Into));
                        break;
                    }
                    float had = H.Body.Stamina;
                    float low = had;
                    Tap(Key.Space);
                    yield return Frames(6);
                    string note = H.Climber.WorldNote;
                    bool wall = false;
                    for (int i = 0; i < 480 && (i < 50 || Busy || !H.Player.Grounded); i++)
                    {
                        low = Mathf.Min(low, H.Body.Stamina);
                        wall |= F.OnWall;
                        if (i == 30) shots.Add(Shot());
                        yield return null;
                    }
                    Mv(0f, 0f);
                    yield return Frames(12);
                    var now = H.Player.transform.position;
                    if (low < least)
                    {
                        least = low;
                        leastAt = InCrag(before).y;
                    }
                    string cost = $"stamina {had:0} to {low:0}{(wall ? ", on the wall by the free climb" : "")}";
                    if (now.y > before.y + 0.5f * n.Up)
                    {
                        climbs++;
                        led = ((n.From ?? n).P, n.Into);
                        steps.Add($"up {now.y - before.y:0.0} m, {Say(before)} to {Say(now)}; {cost}");
                    }
                    else
                    {
                        misses++;
                        banned.Add(((n.From ?? n).P, n.Into));
                        steps.Add($"MISSED a {n.Up:0.0} m step at {Say(before)}, now at {Say(now)}: {note}; {cost}");
                    }
                    break;
                }
            }
            Mv(0f, 0f);
            var end = H.Player.transform.position;
            shots.Add(Shot());
            string file = "crag_" + name.Replace(", try ", "_");
            Sheet(file, 4, 12);
            if (File.Exists(Out + file + ".png"))
            {
                File.Copy(Out + file + ".png", ROut + file + ".png", true);
                File.Delete(Out + file + ".png");
            }
            Log($"{name}: {(find != null ? "find " + (cragFind ? "YES" : "NO") + ", " : "")}top {(cragTop ? "YES" : "NO" + (stop != "" ? " (" + stop + ")" : ""))}; ends at {Say(end)}; {climbs} climbs, {misses} misses, {held} times held by the walk, {hops} small steps by Space, {starts} new starts, {Time.time - began:0} s, stamina never under {least:0} (at {leastAt:0.0} m)");
            foreach (var s in steps) Log("      " + s);
        }

        /// <summary>The lumps' jump and catch at 3.3 m, from a grid of places: what refuses it in the air (CRAG_ONLY=catch)</summary>
        static IEnumerator CragCatch(bool block = false)
        {
            zero = PlaygroundCrag.Lumps;
            int hits = 0, asked = 0, promised = 0, caught = 0, keptUp = 0, shown = 0;
            string sw = H.Climber.S.ledge.catchKeep ? "kept ON" : "kept OFF";
            if (block) sw += ", a block put on the ledge while he is in the air";
            Log($"---- {sw}: the ledge the ground's look found {(H.Climber.S.ledge.catchKeep ? "is kept for the catch" : "is forgotten, as before")} ----");
            // Put gives him the keys, as every try does
            yield return Put(PlaygroundCrag.World(zero, -1f, 0f, -7f), Vector3.forward, false);
            for (float x = -1.6f; x <= -0.55f; x += 0.15f)
                for (float z = 2.9f; z <= 3.65f; z += 0.15f)
                {
                    if (!LedgeFind.Down(H.Climber.Query(), PlaygroundCrag.World(zero, x, 4.6f, z), 2f, out var p, out _, out _)) continue;
                    if (Mathf.Abs(InCrag(p).y - 3.3f) > 0.4f) continue;
                    H.Player.Teleport(p + Vector3.up * 0.05f, 0f);
                    Mv(0f, 0f);
                    yield return Frames(40);
                    var before = H.Player.transform.position;
                    float bestUp = -1f;
                    var into = Vector3.forward;
                    for (int i = -12; i <= 12; i++)
                    {
                        var d = Quaternion.Euler(0f, 5f * i, 0f) * Vector3.forward;
                        var l = LedgeFind.Find(H.Climber.Query(), before, d);
                        if (!l.Ok || l.Height < bestUp + 0.05f) continue;
                        bestUp = l.Height;
                        into = d;
                    }
                    if (bestUp < 2f)
                    {
                        Log($"catch from {Say(before)}: no 2 m ledge read from here (best {bestUp:0.0} m)");
                        continue;
                    }
                    for (int i = 0; i < 20; i++)
                    {
                        Face(into);
                        Mv(0f, 1f);
                        yield return null;
                        if (Vector3.Angle(H.Player.transform.forward, into) < 15f) break;
                    }
                    var ground = LedgeFind.Find(H.Climber.Query(), H.Player.transform.position, into);
                    asked++;
                    Tap(Key.Space);
                    string last = "", story = "";
                    float topY = -9f;
                    int catches = H.Climber.JumpCatches;
                    int keptWas = H.Climber.KeptCatches;
                    int since = -1;
                    int keptAll = H.Climber.KeptCatches;
                    GameObject box = null;
                    for (int i = 0; i < 240 && (i < 50 || (since >= 0 && i - since <= 100) || Busy || !H.Player.Grounded); i++)
                    {
                        yield return null;
                        if (block && !box && ground.Ok && !H.Player.Grounded)
                        {
                            box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            box.transform.position = ground.Stand + Vector3.up * 0.9f;
                            box.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);
                        }
                        var ft = H.Player.transform.position;
                        topY = Mathf.Max(topY, ft.y - before.y);
                        string say = H.Climber.WorldNote;
                        if (H.Climber.KeptCatches > keptWas && since < 0) since = i;
                        if (since >= 0 && shown < 3 && (i - since == 20 || i - since == 45 || i - since == 100))
                        {
                            // from his left, level with the edge
                            var side = Vector3.Cross(Vector3.up, into);
                            var mid = before + Vector3.up * 1.9f + into * 0.4f;
                            CliffShot($"../rock1/catch_{shown + 1}_{(i - since == 20 ? "a" : i - since == 45 ? "b" : "c")}", mid - side * 3.2f - into * 1.6f + Vector3.up * 0.5f, mid, 960, 720, 50f, false);
                            if (i - since == 100) shown++;
                        }
                        if (say == last || Busy) continue;
                        last = say;
                        story += $" | {i} f, feet +{ft.y - before.y:0.00} m, {InCrag(ft).z - InCrag(before).z:0.00} m in, {InCrag(ft).x - InCrag(before).x:0.00} aside: {say}";
                    }
                    Mv(0f, 0f);
                    yield return Frames(12);
                    bool up = H.Player.transform.position.y > before.y + 1.2f;
                    if (up) hits++;
                    int got = H.Climber.JumpCatches - catches;
                    if (box)
                    {
                        if (H.Climber.KeptCatches > keptAll) Fail($"catch from {Say(before)}: he took the kept ledge with a block standing on it");
                        Object.Destroy(box);
                    }
                    if (ground.Ok && ground.Height >= H.Climber.S.ledge.topTo)
                    {
                        promised++;
                        if (up) keptUp++;
                        if (got > 0) caught++;
                    }
                    Log($"catch from {Say(before)}: {(up ? "UP" : "MISSED")}; from the ground: {ground.Verdict} {ground.Height:0.00} m, wall {Vector3.SignedAngle(Vector3.forward, ground.Into, Vector3.up):0} deg; key {Vector3.SignedAngle(Vector3.forward, into, Vector3.up):0} deg; feet rose {topY:0.00} m; caught in the air {H.Climber.JumpCatches - catches}{story}");
                }
            Log($"CATCH, {sw}: up {hits} of {asked} tries; the ground promised the ledge {promised} times: up {keptUp}, by the jump's own catch {caught}");
        }

        static IEnumerator CragPics()
        {
            yield return Frames(5);
            foreach (var z in new[] { PlaygroundCrag.Whole, PlaygroundCrag.Lumps })
            {
                zero = z;
                string n = z == PlaygroundCrag.Whole ? "whole" : "lumps";
                H.Player.Place(PlaygroundCrag.World(zero, 1.8f, 0f, -9f), 0f);
                yield return Frames(60);
                foreach (var v in new (string n, Vector3 at, Vector3 to)[] { ("front25", new Vector3(1.8f, 1.7f, -25f), new Vector3(0f, 6f, 0f)), ("left25", new Vector3(-20f, 1.7f, -17f), new Vector3(-2f, 6f, 0f)), ("above", new Vector3(-22f, 24f, -18f), new Vector3(0f, 6f, 3f)) })
                {
                    var eye = PlaygroundCrag.World(zero, v.at.x, 0f, v.at.z);
                    eye.y = H.Course.Data.SurfaceHeight(eye.x, eye.z) + v.at.y;
                    CliffShot("../rock1/pic_" + n + "_" + v.n, eye, PlaygroundCrag.World(zero, v.to.x, v.to.y, v.to.z), 1600, 900, 60f, false);
                    yield return Frames(3);
                }
            }
            zero = PlaygroundCrag.Whole;
            // he stands at the find's ledge
            H.Player.Teleport(PlaygroundCrag.World(zero, PlaygroundCrag.Find.x, PlaygroundCrag.Find.y + 0.3f, PlaygroundCrag.Find.z), 0f);
            yield return Frames(90);
            Log($"put on the find's ledge he stands at {Say(H.Player.transform.position)}");
            CliffShot("../rock1/pic_find", PlaygroundCrag.World(zero, -4f, 10.5f, -7f), PlaygroundCrag.World(zero, 1.8f, 9f, 0.8f), 1600, 900, 50f, false);
        }
    }
}
