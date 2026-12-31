using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // SLEEPER-1 (Lead 12-24, the director's sleeper road): the first sleepers of the crash world. Three per world, 300-600 m from the crash
    // in three directions, no marker. The places are the Level Designer's (LD-SLEEPER-1 v3.1, Resources/CrashWatch/first_sleepers.txt, as
    // offsets from the crash); each is checked on the game's own ground (36 rays to 25 m, nothing over 20 degrees) and moved up to 20 m if
    // it fails. Place() is one call (seed, places to avoid): a sleeper that comes back at a new place is later the same call. Coming back
    // is NOT built. Each sleeper is the raider coder's SwarmSleeper, untouched: its own thaw, core and fire. The raid keeps the 20 Dec
    // first-raid numbers (Swarm/FirstRaid's start values, which that file applies only in the siege scene).
    public static class CrashWatchSleepers
    {
        public struct Spot { public Vector3 At; public float FaceDeg, WayDeg, IceM, MovedM, SteepDeg; public bool Easy, FromList, Ok; public string Note; }
        public static readonly List<Spot> Spots = new List<Spot>();
        public static readonly List<SwarmSleeper> Made = new List<SwarmSleeper>();
        public static string Note = "";
        public static bool Picked { get; private set; }
        public static int Seated;
        static Transform pickedFor, madeFor; static bool firstRaidSet;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Spots.Clear(); Made.Clear(); Note = ""; Picked = false; pickedFor = madeFor = null; firstRaidSet = false; table = null; Seated = 0; trees.Clear(); treeT = 0f; TreesReal = 0; DrawnHidden = 0; axe = null; drawn = null; }

        // seed -> (crash x z, then per place: dx dz faces easy wayDeg iceM)
        static Dictionary<int, float[]> table;
        static void Load()
        {
            table = new Dictionary<int, float[]>(); var ta = Resources.Load<TextAsset>("CrashWatch/first_sleepers"); if (!ta) { Debug.LogError("SLEEPER-1: first_sleepers.txt missing"); return; }
            foreach (var line in ta.text.Split('\n'))
            {
                var l = line.Trim(); if (l.Length == 0 || l[0] == '#') continue; var p = l.Split(' '); if (p.Length < 3) continue;
                var v = new float[p.Length - 1]; for (int i = 1; i < p.Length; i++) v[i - 1] = float.Parse(p[i], CultureInfo.InvariantCulture);
                table[int.Parse(p[0], CultureInfo.InvariantCulture)] = v;
            }
        }

        // the steepest step along 36 rays out to rayM, on the game's own ground, 1 m steps; water within waterM fails it too
        public static float Steepest(CrashWatchRig r, float x, float z, float rayM = 25f) => Steepest(r.T.Gen, x, z, rayM);
        // stopOver: a caller that only asks "over this?" gets the first value over it and the rest is not read
        public static float Steepest(TerrainGen g, float x, float z, float rayM, float stopOver = float.PositiveInfinity)
        {
            float worst = 0f;
            for (int a = 0; a < 36; a++)
            {
                float rad = a * 10f * Mathf.Deg2Rad, sx = Mathf.Sin(rad), sz = Mathf.Cos(rad), h0 = g.Height(x, z);
                for (float d = 1f; d <= rayM; d += 1f) { float h = g.Height(x + sx * d, z + sz * d); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0)) * Mathf.Rad2Deg); h0 = h; if (worst > stopOver) return worst; }
            }
            return worst;
        }
        // the straight way from a to b on the game's ground: the steepest 2 m step, degrees; metres of it within 3 m of water
        public static float Way(CrashWatchRig r, Vector3 a, Vector3 b, out float waterM) => Way(r.T.Gen, a, b, out waterM);
        public static float Way(TerrainGen g, Vector3 a, Vector3 b, out float waterM)
        {
            float len = new Vector2(b.x - a.x, b.z - a.z).magnitude, worst = 0f; waterM = 0f; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f)); float h0 = g.Height(a.x, a.z);
            for (int i = 1; i <= n; i++) { float x = Mathf.Lerp(a.x, b.x, i / (float)n), z = Mathf.Lerp(a.z, b.z, i / (float)n), h = g.Height(x, z); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0) / (len / n)) * Mathf.Rad2Deg); h0 = h; if (i % 5 == 0 && g.Info(x, z, 8f).WaterDist < 3f) waterM += 10f; }
            return worst;
        }
        // the bearing down the slope, degrees from +z towards +x (the sleeper's face and fire place look that way)
        static float Downhill(TerrainGen g, float x, float z) { float dx = g.Height(x + 6f, z) - g.Height(x - 6f, z), dz = g.Height(x, z + 6f) - g.Height(x, z - 6f); return Mathf.Atan2(-dx, -dz) * Mathf.Rad2Deg; }
        static bool Dry(TerrainGen g, float x, float z, float m) => g.Info(x, z, m + 4f).WaterDist > m;

        // ONE CALL: a place for a sleeper in this world, away from the given places. The list's places first (the easy ones first), each
        // checked on the game's ground and moved up to moveM if a bank shows; if the list has none left, flat dry ground 300-600 m out.
        public static Spot Place(CrashWatchRig r, int seed, List<Vector3> avoid, Reads reads = null)
        {
            var s = Place(r.S, r.T.Gen, r.SpawnAt, r.EyeAt, r.S.sleeperUseList && !r.T.Land12kOn /* the list was counted on today's land */, seed, avoid, reads); s.At.y = r.GroundY(s.At.x, s.At.z); return s;
        }
        // FAST-START-1: what the land alone says of each spot of the search (water, steepness, sight, way). It is the same for every sleeper of one
        // pick, so one pick keeps it: a spot is read once, many at a time (the land's reads are safe on many threads). The choice itself stays in its old order
        public sealed class Reads { internal Read[] At; public double Ms; public int Spots; }
        internal struct Read { public bool Done, Ok; public float Steep, Way, Ice; }
        // the rule without the rig: the land, the crash's place, the Watcher's eye. The place's height is the caller's to set
        public static Spot Place(CrashWatchSettings S, TerrainGen g, Vector3 crash, Vector3 eye, bool useList, int seed, List<Vector3> avoid, Reads reads = null, float farM = 0f)
        {
            if (table == null) Load(); if (reads == null) reads = new Reads();
            bool Far(Vector3 p) { if (avoid != null) foreach (var a in avoid) if (new Vector2(p.x - a.x, p.z - a.z).magnitude < S.sleeperApartM) return false; return true; }
            bool Good(float x, float z, out float steep) { steep = Steepest(g, x, z, S.sleeperRayM); return steep <= S.sleeperRayDeg && Dry(g, x, z, S.sleeperWaterM); }
            if (useList && table != null && table.TryGetValue(seed, out var v))
            {
                int n = (v.Length - 2) / 6;
                for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++)
                {
                    int o = 2 + i * 6; bool easy = v[o + 3] > 0.5f; if (easy != (pass == 0)) continue;
                    var at = new Vector3(crash.x + v[o], 0f, crash.z + v[o + 1]); if (!Far(at)) continue;
                    var s = new Spot { FaceDeg = v[o + 2], Easy = easy, WayDeg = v[o + 4], IceM = v[o + 5], FromList = true };
                    if (Good(at.x, at.z, out float st)) { s.At = at; s.SteepDeg = st; s.Ok = true; s.Note = "as listed"; }
                    else
                    {
                        float first = st; bool found = false;
                        for (float m = 5f; m <= S.sleeperMoveM + 0.01f && !found; m += 5f) for (int a = 0; a < 8 && !found; a++)
                        {
                            float rad = a * 45f * Mathf.Deg2Rad; var q = new Vector3(at.x + Mathf.Sin(rad) * m, 0f, at.z + Mathf.Cos(rad) * m);
                            if (Far(q) && Good(q.x, q.z, out float st2)) { s.At = q; s.SteepDeg = st2; s.MovedM = m; s.Ok = true; found = true; s.Note = $"MOVED {m:0} m towards {a * 45} degrees: the listed place had {first:0.0} degrees within {S.sleeperRayM:0} m or water within {S.sleeperWaterM:0} m"; }
                        }
                        if (!found) { s.At = at; s.SteepDeg = first; s.Ok = false; s.Note = $"FAILS the ray check ({first:0.0} degrees) and no place within {S.sleeperMoveM:0} m passes: left where listed"; }
                    }
                    return s;
                }
            }
            // the rule on the game's own ground (Lead 12-24: the list was counted on another land): flat, dry, 300-600 m out, away from the
            // others and in another direction, seen by the Watcher (else its beat cannot bring the raid), and a straight way from the crash
            // with nothing over sleeperWayDeg and no water. The flattest such place nearest 400 m wins
            float bestS = float.MaxValue; Spot best = new Spot { Ok = false, Note = "NO PLACE FOUND" };
            bool Turned(Vector3 q) => TurnedFrom(S, crash, avoid, q);
            var ring = Ring(S, farM); int n1 = ring.Count; Vector3 Q(int k) => SpotAt(crash, ring, seed, k);
            if (reads.At == null) reads.At = new Read[72 * n1]; var at1 = reads.At; var ask = new List<int>(); var may = new bool[at1.Length];
            for (int k = 0; k < at1.Length; k++) { var q = Q(k); may[k] = Far(q) && Turned(q); if (may[k] && !at1[k].Done) ask.Add(k); }
            var sw = System.Diagnostics.Stopwatch.StartNew(); float rayM = S.sleeperRayM, rayDeg = S.sleeperRayDeg, waterM = S.sleeperWaterM;
            Parallel.For(0, ask.Count, n =>
            {
                var q = Q(ask[n]); var c = new Read { Done = true };
                if (Dry(g, q.x, q.z, waterM) && (c.Steep = Steepest(g, q.x, q.z, rayM, rayDeg)) <= rayDeg && CrashWatchRocks.LandSeen(g, eye, q.x, q.z)) { c.Ok = true; c.Way = Way(g, crash, q, out c.Ice); }
                at1[ask[n]] = c;
            });
            reads.Ms += sw.Elapsed.TotalMilliseconds; reads.Spots += ask.Count;
            for (int k = 0; k < at1.Length; k++)
            {
                if (!may[k] || !at1[k].Ok) continue; float sc = Score(at1[k], ring[k % n1]); if (sc < bestS) { bestS = sc; best = Made1(g, Q(k), at1[k], "placed by the rule on the game's ground"); }
            }
            return best;
        }
        static List<float> Ring(CrashWatchSettings S, float farM = 0f) { var ring = new List<float>(); for (float m = S.sleeperRingM.x; m <= Mathf.Max(S.sleeperRingM.y, farM); m += 20f) ring.Add(m); return ring; }
        static Vector3 SpotAt(Vector3 crash, List<float> ring, int seed, int k) { int n1 = ring.Count; float rad = (k / n1 * 5f + seed * 37f) * Mathf.Deg2Rad, m = ring[k % n1]; return new Vector3(crash.x + Mathf.Sin(rad) * m, 0f, crash.z + Mathf.Cos(rad) * m); }
        // low = good. He walks round a bank: the straight way only ranks the places (Lead 12-24)
        static float Score(in Read o, float m) => o.Steep + Mathf.Min(o.Way, 45f) * 0.3f + (o.Ice > 0f ? 5f : 0f) + Mathf.Abs(m - 400f) * 0.02f;
        static Spot Made1(TerrainGen g, Vector3 q, in Read o, string note) => new Spot { At = q, SteepDeg = o.Steep, WayDeg = o.Way, IceM = o.Ice, Ok = true, Easy = o.Way <= 15f && o.Ice <= 0f, FromList = false, FaceDeg = Downhill(g, q.x, q.z), Note = note };
        static bool TurnedFrom(CrashWatchSettings S, Vector3 crash, List<Vector3> avoid, Vector3 q) { if (avoid != null) foreach (var a in avoid) { var da = a - crash; if (new Vector2(da.x, da.z).magnitude < 50f) continue; if (Vector3.Angle(new Vector3(da.x, 0f, da.z), new Vector3(q.x - crash.x, 0f, q.z - crash.z)) < S.sleeperTurnDeg) return false; } return true; }

        // the pick when the best places left a sleeper none: first all together within sleeperRingM, and only when that fails all together out to
        // sleeperFarM (stand-in, Lead 12-31). One rule for every seed; reads: of the pick that failed. farM: how far it had to look
        public static bool Together(CrashWatchSettings S, TerrainGen g, Vector3 crash, Vector3 eye, int seed, int n, Reads reads, List<Spot> into, out float farM)
        {
            farM = S.sleeperRingM.y; if (StepBack(S, g, crash, seed, n, crash, reads, into)) return true; if (S.sleeperFarM <= farM) return false;
            farM = S.sleeperFarM; var wide = new Reads(); Place(S, g, crash, eye, false, seed, new List<Vector3> { crash }, wide, farM); // this pick reads every spot; its answer is not used
            bool ok = StepBack(S, g, crash, seed, n, crash, wide, into, farM); reads.Ms += wide.Ms; reads.Spots += wide.Spots; return ok;
        }

        // SLEEPER-BACK-1: the best place first can leave the last sleeper none, all good ground lying within sleeperTurnDeg of the first two (12 km land,
        // seeds 7 and 10). Then, and only then, the choice steps back: the next best place for the one before, until all of them stand. The rule is the
        // same for each place. n places by the rule alone, best first; false = this land has no such n. reads: of the pick that failed, nothing is read again
        public static bool StepBack(CrashWatchSettings S, TerrainGen g, Vector3 crash, int seed, int n, Vector3 keepOff, Reads reads, List<Spot> into, float farM = 0f)
        {
            into.Clear(); var at = reads?.At; if (at == null) return false; var ring = Ring(S, farM); int n1 = ring.Count; var ok = new List<(Vector3 q, float sc, int k)>(); var av = new List<Vector3> { keepOff };
            bool Far(Vector3 q) { foreach (var a in av) if (new Vector2(q.x - a.x, q.z - a.z).magnitude < S.sleeperApartM) return false; return true; }
            for (int k = 0; k < at.Length; k++) if (at[k].Ok) { var q = SpotAt(crash, ring, seed, k); if (Far(q)) ok.Add((q, Score(at[k], ring[k % n1]), k)); }
            ok.Sort((a, b) => a.sc != b.sc ? a.sc.CompareTo(b.sc) : a.k.CompareTo(b.k)); // as Place picks: the first of equals
            var pick = new List<int>();
            bool Try() { if (pick.Count == n) return true; foreach (var o in ok) { if (!Far(o.q) || !TurnedFrom(S, crash, av, o.q)) continue; av.Add(o.q); pick.Add(o.k); if (Try()) return true; av.RemoveAt(av.Count - 1); pick.RemoveAt(pick.Count - 1); } return false; }
            if (!Try()) return false; foreach (int k in pick) into.Add(Made1(g, SpotAt(crash, ring, seed, k), at[k], "placed by the rule on the game's ground, all of them chosen together")); return true;
        }

        // places first (the rocks keep clear of them), bodies once the swarm can be made
        public static void Tick(CrashWatchRig r)
        {
            var S = r.S; if (!S.sleepersOn || !r.CrashLaid || !r.CrashRoot) return; if (pickedFor != r.CrashRoot && r.T.Land12kOn && S.watcherOn && !r.Built) return; /* LAND-12K-1: the rule asks what the Watcher sees, so it waits for the Watcher's eye (today's list does not ask) */
            if (pickedFor != r.CrashRoot)
            {
                pickedFor = r.CrashRoot; Spots.Clear(); Made.Clear(); Picked = true; firstRaidSet = false; if (table == null) Load();
                var avoid = new List<Vector3> { r.SpawnAt }; float keep = S.sleeperApartM; // the crash itself counts as a place to keep off
                string crashNote = "the seed is not on the list";
                if (!S.sleeperUseList || r.T.Land12kOn) crashNote = "placed by the rule on the game's own ground (the Level Designer's list is off, or is of another land)"; else if (table != null && table.TryGetValue(r.T.Seed, out var v)) crashNote = $"the list's crash is at ({v[0]:0}, {v[1]:0}), the game's at ({r.SpawnAt.x:0}, {r.SpawnAt.z:0}): {new Vector2(v[0] - r.SpawnAt.x, v[1] - r.SpawnAt.z).magnitude:0} m apart";
                var reads = new Reads(); for (int i = 0; i < Mathf.Max(0, S.sleeperN); i++) { var s = Place(r, r.T.Seed, avoid, reads); if (!s.Ok)
                    {
                        var all = new List<Spot>(); if (!Spots.Exists(x => x.FromList) && Together(S, r.T.Gen, r.SpawnAt, r.EyeAt, r.T.Seed, S.sleeperN, reads, all, out float farM)) { for (int k = 0; k < all.Count; k++) { var o = all[k]; o.At.y = r.GroundY(o.At.x, o.At.z); all[k] = o; } Spots.Clear(); Spots.AddRange(all); Debug.Log($"SLEEPER-1 seed {r.T.Seed}: the best places left none for sleeper {i + 1}: all {S.sleeperN} chosen together, looking out to {farM:0} m"); }
                        else Debug.LogError($"SLEEPER-1 seed {r.T.Seed}: no place found for sleeper {i + 1}"); break;
                    }
                    Spots.Add(s); avoid.Add(s.At); }
                var sb = new System.Text.StringBuilder($"SLEEPER-1 seed {r.T.Seed}: {Spots.Count} places; {crashNote}");
                for (int i = 0; i < Spots.Count; i++) { var s = Spots[i]; var d = s.At - r.SpawnAt; sb.Append($"\n  place {i + 1}: {new Vector2(d.x, d.z).magnitude:0} m from the crash ({d.x:0} east, {d.z:0} north), {s.At.y - r.SpawnAt.y:+0;-0} m in height; {(s.Easy ? "easy" : "NOT easy")}; steepest within {S.sleeperRayM:0} m on the game's ground {s.SteepDeg:0.0} degrees; the straight way there: {s.WayDeg:0.0} degrees at its steepest{(s.WayDeg > 25f ? " (OVER 25)" : "")}, lake ice {s.IceM:0} m{(s.IceM > 0f ? " (CROSSES ICE)" : "")}; {s.Note}"); }
                Note = sb.ToString(); Debug.Log(Note); if (reads.Spots > 0) Debug.Log($"SLEEPER-1 search: {reads.Spots} spots read in {reads.Ms:0} ms");
            }
            if (madeFor == r.CrashRoot)
            {
                // the fine ground (snow surface, wood physics) reaches only round him: a sleeper is set on the snow and its fire laid when he is near
                var g = r.T.Ground; if (g == null) return; TreeTick(r); CoreTick();
                for (int i = 0; i < Made.Count; i++)
                {
                    var sl = Made[i]; if (!sl || sl.layFire) continue; var q = sl.transform.position; const float m = 30f;
                    if (!g.Contains(q.x - m, q.z - m) || !g.Contains(q.x + m, q.z + m)) continue;
                    q.y = g.SurfaceHeight(q.x, q.z) - 0.1f; sl.transform.position = q; sl.layFire = true; Seated++;
                    Trees(r, q);
                    Debug.Log($"SLEEPER-1: sleeper {i + 1} is set on the snow and its fire laid (he is {new Vector2(q.x - r.T.Player.transform.position.x, q.z - r.T.Player.transform.position.z).magnitude:0} m away)");
                }
                return;
            }
            if (Spots.Count == 0) return;
            var p = CrashWatchPatrol.I; if (!p || !p.EnsureSwarm()) return; // one swarm rig in the crash world: the patrol's, made before a sleeper can call
            madeFor = r.CrashRoot;
            for (int i = 0; i < Spots.Count; i++)
            {
                var s = Spots[i]; var go = new GameObject($"Sleeper {i + 1} (crash world)"); go.transform.SetParent(r.CrashRoot.parent, true);
                go.transform.SetPositionAndRotation(s.At, Quaternion.Euler(0f, s.FaceDeg, 0f));
                var sl = go.AddComponent<SwarmSleeper>(); var st = sl.settings; sl.layFire = false; // its fire is laid when the fine ground is there (below)
                Numbers(st, S); CrashWatchSheet.Made(st);
                Made.Add(sl);
            }
            Debug.Log($"SLEEPER-1: {Made.Count} sleepers stand (thaw {S.sleeperThawS:0} s, at most {S.sleeperMaxAlive} alive, {S.sleeperBreakersMax} breaker from {S.sleeperBreakerFrom:0.00})");
        }
        public static void Numbers(SleeperSettings st, CrashWatchSettings S) { st.thawS = S.sleeperThawS; st.breakerFrom = S.sleeperBreakerFrom; st.maxAlive = S.sleeperMaxAlive; st.breakersMax = S.sleeperBreakersMax; } // the 20 Dec first raid
        // a raid is on: a sleeper's fire burns, the raid clock runs, or machines it sent still live. The patrol steps aside meanwhile
        // ---- WOOD (Lead 12-24): the land's scatter trees are drawn only. Within sleeperTreesM of a sleeper each becomes a tree of the axe's
        // (the same place and size), planted when the fine ground reaches it; its drawn copy is hidden (and again when the land redraws its cell)
        struct Tree { public Vector3 At; public float Butt, Top, H; public bool Real; }
        static readonly List<Tree> trees = new List<Tree>(); static float treeT; static GE.Survival.FireScene.WoodAxe axe; static GE.Survival.Terrain.TerrainTrees drawn;
        public static int TreesReal { get; private set; } public static int TreesWaiting { get { int n = 0; foreach (var t in trees) if (!t.Real) n++; return n; } } public static int DrawnHidden { get; private set; }
        public static float NearestTree(Vector3 p) { float b = 1e9f; foreach (var t in trees) if (t.Real) b = Mathf.Min(b, new Vector2(t.At.x - p.x, t.At.z - p.z).magnitude); return b; }
        static void Trees(CrashWatchRig r, Vector3 at)
        {
            if (r.S.sleeperTreesM <= 0f) return; var w = r.T.WorldPos(at);
            foreach (var s in GE.Survival.Terrain.TerrainTrees.TreesNear(r.T.Gen, w.x, w.z, r.S.sleeperTreesM))
            {
                var p = r.T.LocalPos(new Vector3(s.Pos.x, 0f, s.Pos.y)); bool have = false; foreach (var t in trees) if ((t.At - p).sqrMagnitude < 0.01f) have = true; if (have) continue;
                if (r.ZoneDist(p) <= r.S.noTreeM) continue; // the crash's own no-tree zone stands
                trees.Add(new Tree { At = p, Butt = s.ButtCm, Top = s.TopCm, H = s.HeightM });
            }
        }
        static void TreeTick(CrashWatchRig r)
        {
            if (trees.Count == 0 || Time.time < treeT) return; treeT = Time.time + 0.5f; var g = r.T.Ground;
            if (!axe) axe = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>(); if (!drawn) drawn = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>(); if (!axe) return;
            for (int i = 0; i < trees.Count; i++)
            {
                var t = trees[i]; if (t.Real || !g.Contains(t.At.x - 4f, t.At.z - 4f) || !g.Contains(t.At.x + 4f, t.At.z + 4f)) continue;
                t.At.y = g.SurfaceHeight(t.At.x, t.At.z) - 0.05f; axe.PlantAt(t.At, t.Butt, t.Top, t.H, "dead tree"); t.Real = true; trees[i] = t; TreesReal++;
            }
            if (!drawn) return;
            foreach (Transform cell in drawn.transform) foreach (Transform d in cell)
            {
                if (!d.gameObject.activeSelf) continue; var p = d.position;
                foreach (var t in trees) if (t.Real && (p.x - t.At.x) * (p.x - t.At.x) + (p.z - t.At.z) * (p.z - t.At.z) < 0.09f) { d.gameObject.SetActive(false); DrawnHidden++; break; }
            }
        }
        // the core: into the pack when taken (hold F, only with the ice off: the sleeper's own rule), out of it when he dies carrying it.
        // One row for one core: the other sleepers' cores in the pack are not touched
        static GE.Survival.Loop.LoopInventory coreInv;
        static void CoreTick()
        {
            if (!coreInv) coreInv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); if (!coreInv || coreInv.Inv == null) return;
            foreach (var s in Made) { if (!s || s.GiveCore != null) continue; var inv = coreInv; s.GiveCore = () => inv && inv.Inv != null && inv.Inv.Add("core", "core") >= 0; s.LoseCore = () => { if (inv && inv.Inv != null && inv.Inv.CountOf("core") > 0) inv.TakeOne("core"); }; }
        }
        public static SwarmSleeper Lit() { foreach (var s in Made) if (s && s.FireLit && !s.Taken) return s; return null; }
        public static bool RaidBusy(SwarmRig rig)
        {
            foreach (var s in Made) if (s && ((s.FireLit && !s.Taken) || s.Dropped || (s.Taken && !s.Escaped && !SwarmSleeper.WatcherRaid))) return true; // lit, the core on the snow, or carried in the old chase
            if (RaidClock.I && RaidClock.I.Running) return true;
            if (rig) for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.FromRaid[k]) return true;
            return false;
        }
    }
}
