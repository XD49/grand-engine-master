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
            // a trial, in this test only (CLIMB-SPEED-1): the controller without its own push out of the rock
            if (System.Environment.GetEnvironmentVariable("CRAG_RECOVER") == "off")
            {
                H.Player.Controller.enableOverlapRecovery = false;
                Log("TRIAL: the controller's overlap recovery is OFF in this run (the game has it on)");
            }
            zero = PlaygroundCrag.Whole;
            floodBar = p => InCrag(p).z > 2f && OnHill(p);
            if (RWant("pics")) yield return CragPics();
            if (cragOnly == "stick")
            {
                yield return CragStick();
                File.WriteAllText(ROut + "gate_stick.txt", log.ToString());
                yield break;
            }
            if (cragOnly == "press")
            {
                yield return CragPress();
                File.WriteAllText(ROut + "gate_press.txt", log.ToString());
                yield break;
            }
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

        // where the tries of gate.txt were held by the walk: from, to (in the crag's own numbers: x, up, in), whole crag or lumps
        static readonly (string name, bool lumps, Vector3 from, Vector3 to)[] Sticks =
        {
            ("A foot, 0.3 m up", false, new Vector3(1.9f, 0.3f, -2.3f), new Vector3(1.9f, 0.1f, -1.7f)),
            ("B 0.8 m up", false, new Vector3(0.7f, 0.8f, 0.1f), new Vector3(0.3f, 0.9f, 0.6f)),
            ("C 0.9 m up", false, new Vector3(0.8f, 0.9f, 0.4f), new Vector3(0.3f, 1.1f, 0.8f)),
            ("D 1.7 m up, down to the right", false, new Vector3(0.7f, 1.7f, 0.1f), new Vector3(1.0f, 0.9f, 0.4f)),
            ("E 1.7 m up, down to the front", false, new Vector3(0.7f, 1.7f, 0.1f), new Vector3(0.5f, 0.5f, -0.2f)),
            ("F lumps, 7.1 m up", true, new Vector3(-1.2f, 7.1f, 5.8f), new Vector3(-1.7f, 7.6f, 5.4f)),
            // the two that hold him with the controller's overlap recovery off
            ("G 1.0 m up", false, new Vector3(0.6f, 1.0f, 0.5f), new Vector3(0.0f, 0.9f, 0.5f)),
            ("H 7.5 m up", false, new Vector3(1.6f, 7.5f, 0.1f), new Vector3(1.6f, 8.3f, 0.7f)),
        };
        /// <summary>What holds him at the small steps (CRAG_ONLY=stick): W at each place, every solid thing that touches him, the gap there against his width, and the way out on every side</summary>
        static IEnumerator CragStick()
        {
            var touch = H.Player.gameObject.AddComponent<TouchLog>();
            var cc = H.Player.Controller;
            foreach (var s in Sticks)
            {
                zero = s.lumps ? PlaygroundCrag.Lumps : PlaygroundCrag.Whole;
                var from = PlaygroundCrag.World(zero, s.from.x, s.from.y, s.from.z);
                var to = PlaygroundCrag.World(zero, s.to.x, s.to.y, s.to.z);
                yield return Put(PlaygroundCrag.World(zero, 0f, 0f, -7f), Vector3.forward, false);
                H.Player.Teleport(from + Vector3.up * 0.12f, 0f);
                yield return Frames(60);
                var stood = H.Player.transform.position;
                Log($"STICK {s.name}: put at {Say(from)}, he stands at {Say(stood)}, grounded {H.Player.Grounded}; his width {cc.radius * 2f + cc.skinWidth * 2f:0.00} m, steps up to {cc.stepOffset:0.00} m, slope limit {cc.slopeLimit:0}; the search asks only for {0.48f:0.00} m of width, from 0.51 m up");
                touch.Seen.Clear();
                touch.Deep = 0f;
                touch.DeepIn = "";
                yield return WalkTo(to, 0.1f, 3f);
                var got = H.Player.transform.position;
                Log($"      W for 3 s: from {Flat(to - stood).magnitude:0.00} m away to {Flat(to - got).magnitude:0.00} m, went {(got - stood).magnitude:0.00} m; the walk asked for {H.Player.FlatVelocity.magnitude:0.00} m/s, rules {H.Body.SlopeDeg:0} deg, refused {H.Body.Refused}, sliding {H.Body.Sliding}, hands {H.Body.Hands}");
                foreach (var t in touch.Seen.OrderByDescending(x => x.Value.n).Take(6))
                    Log($"      touched {t.Value.n} times: {t.Key}, {t.Value.at.y - got.y:0.00} m over his feet at the most, face {Vector3.Angle(t.Value.normal, Vector3.up):0} deg, {(Vector3.Dot(Flat(t.Value.normal), Flat(to - got)) < 0f ? "against his way" : "not against it")}");
                Log($"      the most he lay in the rock: {touch.Deep * 100f:0.0} cm ({touch.DeepIn}); at the end {DeepNow(out string endIn) * 100f:0.0} cm ({endIn})");
                StickBare(got);
                yield return null;
                // the way round him: how far a body of his width goes, and one as wide as the search asks for; what the ledge finder says
                var row = new List<string>();
                for (int i = 0; i < 12; i++)
                {
                    var d = Quaternion.Euler(0f, 30f * i, 0f) * Vector3.forward;
                    float wide = Free1(got, d, cc.radius, 0.35f);
                    float thin = Free1(got, d, 0.24f, 0.51f);
                    var l = LedgeFind.Find(H.Climber.Query(), got, d);
                    row.Add($"{30 * i}: {wide:0.00}/{thin:0.00} {(l.Ok ? $"hold {l.Height:0.00}" : l.Verdict)}");
                }
                Log("      free way by side (his width from 0.35 m up / the search's width), and the ledge finder: " + string.Join("; ", row));
                // the rock along his way, height over his feet every 5 cm
                var way = Flat(to - got).normalized;
                var hs = new List<string>();
                for (float r = 0f; r <= 0.9f; r += 0.05f)
                    hs.Add(LedgeFind.Down(H.Climber.Query(), got + way * r + Vector3.up * 1.4f, 4f, out var p, out var pn, out _) ? $"{p.y - got.y:0.00} ({Vector3.Angle(pn, Vector3.up):0})" : "none");
                Log("      the rock along his way, every 5 cm, m over his feet (deg): " + string.Join(" ", hs));
                // W and W + Space on every side
                var outs = new List<string>();
                for (int i = 0; i < 8; i++)
                {
                    float far = 0f, jump = 0f;
                    for (int k = 0; k < 2; k++)
                    {
                        H.Player.Teleport(got + Vector3.up * 0.03f, 0f);
                        yield return Frames(15);
                        var a = H.Player.transform.position;
                        var d = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
                        Face(d);
                        Mv(0f, 1f);
                        yield return Frames(3);
                        if (k == 1) Tap(Key.Space);
                        for (int f = 0; f < 240 && (f < 90 || Busy || !H.Player.Grounded); f++)
                        {
                            if (f == 60) Mv(0f, 0f);
                            yield return null;
                        }
                        Mv(0f, 0f);
                        float went = (H.Player.transform.position - a).magnitude;
                        if (k == 0) far = went;
                        else jump = went;
                    }
                    outs.Add($"{45 * i}: {far:0.00} / {jump:0.00}");
                }
                Log("      how far he gets by side, W / W and Space, m: " + string.Join("; ", outs));
                shotEvery = 999f;
            }
            Object.Destroy(touch);
        }
        /// <summary>The way out against the rock (CRAG_ONLY=press): W into it from places on and round it, 8 sides, the switch off and on. It may free him, never let him in</summary>
        static int rows0(List<Vector3> spots) => spots.Count * 8;
        static IEnumerator CragPress()
        {
            var w = H.Player;
            var spots = new List<Vector3>();
            foreach (var at in new[] { PlaygroundCrag.Whole, PlaygroundCrag.Lumps })
            {
                zero = at;
                var found = new List<Vector3>();
                for (float x = -13f; x <= 13f; x += 1.1f)
                    for (float z = -6f; z <= 8f; z += 1.1f)
                        for (float y = 13f; y > 0f; y -= 1.6f)
                        {
                            var top = PlaygroundCrag.World(zero, x, y, z);
                            if (!Physics.Raycast(top, Vector3.down, out var h, 1.6f, ~0, QueryTriggerInteraction.Ignore)) continue;
                            if (h.normal.y < 0.74f || !RoomAt(h.point)) continue;
                            if (Physics.OverlapCapsule(h.point + Vector3.up * 0.4f, h.point + Vector3.up * 1.5f, 0.8f, ~0, QueryTriggerInteraction.Ignore).Length < 2) continue;
                            found.Add(h.point);
                        }
                int n = Mathf.Min(30, found.Count);
                Log($"PRESS {(at == PlaygroundCrag.Whole ? "the crag" : "the lumps")}: {found.Count} places to stand beside rock, {n} tried");
                for (int i = 0; i < n; i++) spots.Add(found[i * found.Count / n]);
            }
            foreach (var s in Sticks) spots.Add(PlaygroundCrag.World(s.lumps ? PlaygroundCrag.Lumps : PlaygroundCrag.Whole, s.from.x, s.from.y, s.from.z));
            // PRESS_FEW=1: only the places where he lay in the rock in the first whole run
            if (System.Environment.GetEnvironmentVariable("PRESS_FEW") == "1")
                spots = spots.Where((q, i) => i >= 60 || Say(q).StartsWith("0.1 m (x 2.4")).ToList();
            var first = new string[3, rows0(spots)];
            var deepFrames = new int[3, rows0(spots)];
            var deepEnd = new float[3, rows0(spots)];
            var byIt = new float[3, rows0(spots)];
            int rows = spots.Count * 8;
            var deep = new float[3, rows];
            var went = new float[3, rows];
            var freed = new int[3, rows];
            var inIt = new string[3, rows];
            // off, off again (what the test itself scatters), on
            for (int k = 0; k < 3; k++)
            {
                GE.Survival.Core.Walker.WayOutForced = k == 2;
                for (int r = 0; r < rows; r++)
                {
                    var d = Quaternion.Euler(0f, 45f * (r % 8), 0f) * Vector3.forward;
                    if (r % 8 == 0 || Busy) yield return Put(spots[r / 8], d, false);
                    w.Teleport(spots[r / 8] + Vector3.up * 0.05f, 0f);
                    yield return Frames(15);
                    Face(d);
                    var from = w.transform.position;
                    int was = w.WayOutFrames;
                    Mv(0f, 1f);
                    for (int f = 0; f < 60; f++)
                    {
                        var before = w.transform.position;
                        int waysBefore = w.WayOutFrames;
                        yield return null;
                        // the climb lays him in the rock on purpose
                        if (Busy) continue;
                        float now = w.Deep(w.transform.position, out string name);
                        deepEnd[k, r] = now;
                        // a frame in which the switch itself moved him, and he lies deeper after it than before
                        if (w.WayOutFrames > waysBefore && now > GE.Survival.Core.Walker.WayOutDeep) byIt[k, r] = Mathf.Max(byIt[k, r], now - w.Deep(before, out _));
                        if (now > 0.005f)
                        {
                            deepFrames[k, r]++;
                            if (first[k, r] == null)
                                first[k, r] = $"frame {f}: {now * 100f:0.0} cm in {name}, the switch {(w.WayOutFrames > waysBefore ? "MOVED him in this frame" : $"did not move him in this frame ({w.WayOutFrames - was} before it)")}; from {before:0.000} to {w.transform.position:0.000} ({(w.transform.position - before).magnitude * 100f:0.0} cm), {(w.Grounded ? "standing" : "in the air")}, deep before it {w.Deep(before, out _) * 100f:0.0} cm";
                        }
                        if (now <= deep[k, r]) continue;
                        deep[k, r] = now;
                        inIt[k, r] = name;
                    }
                    Mv(0f, 0f);
                    went[k, r] = Flat(w.transform.position - from).magnitude;
                    freed[k, r] = w.WayOutFrames - was;
                    yield return Frames(3);
                }
            }
            GE.Survival.Core.Walker.WayOutForced = false;
            var a = Enumerable.Range(0, rows).ToList();
            for (int k = 0; k < 3; k++)
                Log($"PRESS switch {(k == 2 ? "ON" : k == 1 ? "off again" : "off")}: held (under 5 cm in 1 s) in {a.Count(r => went[k, r] < 0.05f)} of {rows}; the deepest in the rock {a.Max(r => deep[k, r]) * 100f:0.0} cm; over 0.5 cm in {a.Count(r => deep[k, r] > 0.005f)}; the switch moved him in {a.Count(r => freed[k, r] > 0)} tries");
            // does every side ask for its own way? (a test that only ever pushes one way proves nothing)
            Log($"PRESS all 8 sides of a place went the same distance, to 1 cm: {Enumerable.Range(0, spots.Count).Count(i => Enumerable.Range(0, 8).All(q => Mathf.Abs(went[0, i * 8 + q] - went[0, i * 8]) < 0.01f))} of {spots.Count} places");
            Log($"PRESS over 10 cm apart: off against off again in {a.Count(r => Mathf.Abs(went[0, r] - went[1, r]) > 0.1f)}, off against on in {a.Count(r => Mathf.Abs(went[0, r] - went[2, r]) > 0.1f)} of {rows}");
            Log($"PRESS he got less far with the switch than in both runs without it, by over 10 cm: {a.Count(r => went[2, r] < Mathf.Min(went[0, r], went[1, r]) - 0.1f)}; where the switch moved him: {a.Count(r => freed[2, r] > 0 && went[2, r] < Mathf.Min(went[0, r], went[1, r]) - 0.1f)}");
            Log($"PRESS held in both runs without it: {a.Count(r => Mathf.Max(went[0, r], went[1, r]) < 0.05f)}; of those he gets over 0.3 m with it: {a.Count(r => Mathf.Max(went[0, r], went[1, r]) < 0.05f && went[2, r] > 0.3f)}");
            int bad = 0;
            foreach (int r in a)
            {
                bool worse = deep[2, r] > Mathf.Max(deep[0, r], deep[1, r], GE.Survival.Core.Walker.WayOutDeep) + 0.001f;
                if (worse && freed[2, r] > 0) bad++;
                if (freed[2, r] == 0 && !worse) continue;
                Log($"      {Say(spots[r / 8])}, {45 * (r % 8)} deg: went {went[0, r]:0.00} off, {went[1, r]:0.00} off again, {went[2, r]:0.00} on; moved him in {freed[2, r]} frames; deep {deep[0, r] * 100f:0.0} / {deep[1, r] * 100f:0.0} / {deep[2, r] * 100f:0.0} cm {inIt[2, r]}{(worse ? " DEEPER" : "")}");
            }
            foreach (int r in a)
                for (int k = 0; k < 3; k++)
                    if (first[k, r] != null)
                        Log($"PRESS in the rock: {Say(spots[r / 8])}, {45 * (r % 8)} deg, switch {(k == 2 ? "ON" : "off")}: {deepFrames[k, r]} frames, {deepEnd[k, r] * 100f:0.0} cm at the end; first {first[k, r]}");
            Log($"PRESS the way out: it moved him in {a.Count(r => freed[2, r] > 0)} tries, {bad} of them deeper in the rock at some later moment than without it");
            int own = a.Count(r => byIt[2, r] > 0.001f);
            Log($"PRESS the switch's own step laid him deeper in the rock in {own} tries");
            if (own > 0) Fail($"the way out's own step let him into the rock in {own} tries");
        }
        // how deep his body lies in something that is solid to him, m
        static float DeepNow(out string name)
        {
            var cc = H.Player.Controller;
            var at = H.Player.transform.position;
            float most = 0f;
            name = "nothing";
            foreach (var c in Physics.OverlapCapsule(at + Vector3.up * cc.radius, at + Vector3.up * (cc.height - cc.radius), cc.radius, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c.transform.IsChildOf(H.Player.transform) || Physics.GetIgnoreCollision(c, cc)) continue;
                if (!Physics.ComputePenetration(cc, at, H.Player.transform.rotation, c, c.transform.position, c.transform.rotation, out _, out float far)) continue;
                if (far <= most) continue;
                most = far;
                name = c.name;
            }
            return most;
        }
        // the controller alone, all in one frame, so that nothing else can move him: 20 steps of 3 cm to each side, with one of its numbers changed at a time
        static void StickBare(Vector3 at)
        {
            var cc = H.Player.Controller;
            float step = cc.stepOffset, slope = cc.slopeLimit, skin = cc.skinWidth;
            float radius = cc.radius;
            bool recover = cc.enableOverlapRecovery;
            void Back()
            {
                cc.enabled = false;
                H.Player.transform.position = at;
                Physics.SyncTransforms();
                cc.enabled = true;
            }
            foreach (string what in new[] { "as it is, with the push down (4 m/s)", "no push down", "steps up to 0", "slope limit 90", "skin 0.01", "no overlap recovery", "a push down of 1 m/s", "no overlap recovery, 0.48 m wide", "0.48 m wide" })
            {
                cc.stepOffset = what == "steps up to 0" ? 0f : step;
                cc.slopeLimit = what == "slope limit 90" ? 90f : slope;
                cc.skinWidth = what == "skin 0.01" ? 0.01f : skin;
                cc.enableOverlapRecovery = !what.StartsWith("no overlap recovery") && recover;
                cc.radius = what.EndsWith("0.48 m wide") ? 0.24f - cc.skinWidth : radius;
                float down = what == "no push down" ? 0f : what.StartsWith("a push") ? 1f / 60f : 4f / 60f;
                var outs = new List<string>();
                for (int i = 0; i < 8; i++)
                {
                    Back();
                    var d = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
                    var flags = CollisionFlags.None;
                    for (int k = 0; k < 20; k++) flags |= cc.Move(d * 0.03f + Vector3.down * down);
                    var went = H.Player.transform.position - at;
                    outs.Add($"{45 * i}: {Flat(went).magnitude:0.00} ({went.y:+0.00;-0.00}) {flags}");
                }
                Log($"      the controller alone, {what}: " + string.Join("; ", outs));
            }
            cc.stepOffset = step;
            cc.slopeLimit = slope;
            cc.skinWidth = skin;
            cc.radius = radius;
            cc.enableOverlapRecovery = recover;
            Back();
            // what his body lies in, as physics sees it: at his own width, and with the skin
            foreach (float more in new[] { 0f, cc.skinWidth })
            {
                float r = cc.radius + more;
                var inside = new List<string>();
                foreach (var c in Physics.OverlapCapsule(at + Vector3.up * cc.radius, at + Vector3.up * (cc.height - cc.radius), r, ~0, QueryTriggerInteraction.Collide))
                {
                    if (c.transform.IsChildOf(H.Player.transform)) continue;
                    bool deep = Physics.ComputePenetration(cc, at, Quaternion.identity, c, c.transform.position, c.transform.rotation, out var dir, out float far);
                    inside.Add($"{c.name}{(c.isTrigger ? " (trigger)" : "")}{(Physics.GetIgnoreCollision(c, cc) ? " (let through)" : "")} {(deep ? $"{far * 100f:0.0} cm deep, out {dir:0.0}" : "touching")}");
                }
                Log($"      his body {(more > 0f ? "with the skin" : "alone")} lies in: {(inside.Count > 0 ? string.Join(", ", inside) : "nothing")}");
            }
        }
        // how far a standing body of this radius goes to a side before rock stops it, m (at most 0.8)
        static float Free1(Vector3 feet, Vector3 d, float radius, float from)
        {
            var a = feet + Vector3.up * (from + radius);
            var b = feet + Vector3.up * (1.8f - radius);
            float best = 0.8f;
            foreach (var h in Physics.CapsuleCastAll(a, b, radius, d, 0.8f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.transform.IsChildOf(H.Player.transform)) best = Mathf.Min(best, h.distance);
            return best;
        }
        sealed class TouchLog : MonoBehaviour
        {
            public float Deep;
            public string DeepIn = "";
            void LateUpdate()
            {
                float d = DeepNow(out string n);
                if (d <= Deep) return;
                Deep = d;
                DeepIn = n;
            }
            public readonly Dictionary<string, (int n, Vector3 at, Vector3 normal)> Seen = new Dictionary<string, (int, Vector3, Vector3)>();
            void OnControllerColliderHit(ControllerColliderHit h)
            {
                string k = $"{h.collider.name} {Mathf.RoundToInt(Vector3.Angle(h.normal, Vector3.up) / 10f) * 10} deg, facing {Mathf.RoundToInt(Mathf.Atan2(h.normal.x, h.normal.z) * Mathf.Rad2Deg / 30f) * 30}";
                Seen.TryGetValue(k, out var was);
                bool higher = was.n == 0 || h.point.y > was.at.y;
                Seen[k] = (was.n + 1, higher ? h.point : was.at, higher ? h.normal : was.normal);
            }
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
