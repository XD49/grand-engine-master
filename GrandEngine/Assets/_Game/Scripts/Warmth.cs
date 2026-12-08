using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 job C2-A "Warmth brings them" (Direction v2; Lead - Numbers v01 §5; Factorio's pollution on our names).
    // Plain data on the fixed step (Raider.StepAll calls Step). The map is cut into square cells of warmth_cell_m. Every working
    // building adds warmth_rate_<kind> a minute to its cell. Each second a cell above warmth_spread_min passes warmth_spread_per_s
    // of what it holds to its four neighbours (split equally) and soaks up warmth_soak_per_min. The Sump, warmth_sump_m from the
    // Engine, soaks up all the warmth that reaches its cell; it buys a Siphon for every sump_cost_siphon it holds, and the
    // bought Siphons leave as a raid once sump_group of them wait. No warmth, no raid. There is no timer anywhere.
    // Scale (director 12-07): the cost is by cells that hold warmth (sparse, a hash of live cells), not by map size, and a step
    // allocates nothing (arrays and the hash grow only when the live set outgrows them, then are reused).
    public static class Warmth
    {
        // a building gives off warmth while it works: alive, not wrecked, a machine, awake, and not stopped for power, fuel, input or a full
        // output (damaged is fine). Coder 1 is replacing power with heat as an amount: swap this one rule when that lands. Tests may set it.
        public static System.Func<Building, bool> Working = DefaultWorking;
        public static bool DefaultWorking(Building b) { if (!Building.Live(b) || b.wrecked || !Power.Needs(b) || b.asleep) return false; int st = b.RawState; return st == 0 || st == 1; }
        public static bool Source => Knobs.GetI("raid_source", 1) == 1; // 1 = warmth (M1 v2), 0 = noise (the old Director)

        // ---- the live cells: slot arrays + key -> slot hash + the live slot list ----
        static float[] w = new float[256], dw = new float[256];
        static int[] cx = new int[256], cz = new int[256];
        static int[] live = new int[256]; static int liveN;
        static readonly Stack<int> free = new Stack<int>(256);
        static int used;
        static readonly Dictionary<long, int> slotOf = new Dictionary<long, int>(256);

        // ---- the Sump ----
        public static bool SumpPlaced; public static Vector3 SumpPos; public static int SumpCx, SumpCz;
        static EngineCore sumpEngine; // the Engine the Sump was placed from: a new world (new Engine) places it again
        public static float Stored;        // warmth the Sump has soaked up and not spent
        public static int Waiting;         // Siphons bought, waiting at the Sump for their group
        public static int Sent, Raids;     // Siphons sent and raids started (tests, overlay)
        public static float Added, Soaked, Absorbed, Lost; // Lost: over the Sump's store cap // totals: added by buildings, soaked by cells, absorbed by the Sump

        static string[] rateKey; static float[] rate; static int rateVer = -1;

        public static void Reset()
        {
            for (int i = 0; i < liveN; i++) { w[live[i]] = 0f; dw[live[i]] = 0f; }
            liveN = 0; used = 0; free.Clear(); slotOf.Clear();
            Working = DefaultWorking;
            SumpPlaced = false; sumpEngine = null; Stored = 0f; Waiting = Sent = Raids = 0; Added = Soaked = Absorbed = Lost = 0f;
        }

        public static float Cell => Mathf.Max(1f, Knobs.Get("warmth_cell_m", 16f));
        public static int LiveCells => liveN;
        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;
        public static void CellOf(Vector3 p, out int x, out int z) { float c = Cell; x = Mathf.FloorToInt(p.x / c); z = Mathf.FloorToInt(p.z / c); }
        public static Vector3 CellCentre(int x, int z) { float c = Cell; return new Vector3((x + 0.5f) * c, 0f, (z + 0.5f) * c); }
        public static float At(Vector3 p) { CellOf(p, out int x, out int z); return slotOf.TryGetValue(Key(x, z), out int s) ? w[s] : 0f; }
        public static float AtCell(int x, int z) => slotOf.TryGetValue(Key(x, z), out int s) ? w[s] : 0f;
        public static void Live(int i, out int x, out int z, out float v) { int s = live[i]; x = cx[s]; z = cz[s]; v = w[s]; } // the overlay
        public static float Total { get { float t = 0f; for (int i = 0; i < liveN; i++) t += w[live[i]]; return t; } }

        static int Slot(int x, int z)
        {
            long k = Key(x, z);
            if (slotOf.TryGetValue(k, out int s)) return s;
            if (free.Count > 0) s = free.Pop();
            else
            {
                if (used == w.Length) Grow();
                s = used++;
            }
            w[s] = 0f; dw[s] = 0f; cx[s] = x; cz[s] = z;
            slotOf[k] = s;
            if (liveN == live.Length) System.Array.Resize(ref live, live.Length * 2);
            live[liveN++] = s;
            return s;
        }
        static int SlotFor(int x, int z, bool make) => make ? Slot(x, z) : slotOf.TryGetValue(Key(x, z), out int s) ? s : -1;
        static void Grow()
        {
            int n = w.Length * 2;
            System.Array.Resize(ref w, n); System.Array.Resize(ref dw, n); System.Array.Resize(ref cx, n); System.Array.Resize(ref cz, n);
        }

        public static void Add(Vector3 p, float v) { if (v <= 0f) return; CellOf(p, out int x, out int z); int s = Slot(x, z); w[s] += v; Added += v; }

        // The Sump stands warmth_sump_m from the Engine on warmth_sump_bearing_deg, at least warmth_sump_ring_gap_m outside the raid
        // spawn ring (Fight.EdgeFar), inside the map (Layout.MapHalf - warmth_sump_edge_m) when the map leaves room for both, and
        // off ore and buildings: it steps outward until its warmth_sump_clear_m square is free. Placed once the Engine exists.
        public static float SumpBearing; // the bearing the last PlaceSump used
        public static void PlaceSump()
        {
            var eng = EngineCore.I;
            var e = eng ? eng.transform.position : Vector3.zero; e.y = 0f;
            float deg = Knobs.Get("warmth_sump_bearing_deg", -1f); // PF-7 item 7: -1 = a random bearing each new game
            if (deg < 0f) deg = UnityEngine.Random.Range(0f, 360f);
            SumpBearing = deg;
            var dir = Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
            float ring = Fight.EdgeFar + Knobs.Get("warmth_sump_ring_gap_m", 10f);
            float lim = Mathf.Max(0f, Layout.MapHalf - Knobs.Get("warmth_sump_edge_m", 10f)); // never a typed map size
            float rMap = lim / Mathf.Max(Mathf.Abs(dir.x), Mathf.Abs(dir.z), 1e-3f); // how far along the bearing the map allows (from the Engine)
            float r = Mathf.Max(Knobs.Get("warmth_sump_m", 100f), ring);
            if (r > rMap && rMap >= ring) r = rMap; // the map wins only if the Sump still stays outside the ring
            float step = 2f, rTop = Mathf.Max(r, rMap) + 40f; // past the map edge only if nothing inside is free
            float start = r;
            while (r <= rTop && !Clear(e + dir * r)) r += step;
            if (r > rTop) r = start; // nowhere free: keep the first spot (logged)
            SumpPos = e + dir * r;
            CellOf(SumpPos, out SumpCx, out SumpCz);
            SumpPlaced = true; sumpEngine = eng;
            Telemetry.Log("sump_placed", "x", SumpPos.x, "z", SumpPos.z, "r", r, "ring", ring, "map", lim, "moved", r - start);
        }
        static bool Clear(Vector3 p)
        {
            int h = Mathf.CeilToInt(Knobs.Get("warmth_sump_clear_m", 5f)), px = Mathf.RoundToInt(p.x), pz = Mathf.RoundToInt(p.z);
            for (int x = px - h; x <= px + h; x++)
                for (int z = pz - h; z <= pz + h; z++)
                {
                    var t = new Vector2Int(x, z);
                    if (Grid.map.ContainsKey(t) || Grid.deposits.ContainsKey(t)) return false;
                }
            return true;
        }

        // building kind -> warmth a minute (warmth_rate_<kind name in lower case>); the keys are built once, the values re-read on a knob change
        static void ReadRates()
        {
            if (rateKey == null)
            {
                var names = System.Enum.GetNames(typeof(BKind));
                rateKey = new string[names.Length]; rate = new float[names.Length];
                for (int i = 0; i < names.Length; i++) rateKey[i] = "warmth_rate_" + names[i].ToLowerInvariant();
            }
            if (rateVer == Knobs.Version) return; // re-read only when a knob changed (Knobs.Version)
            rateVer = Knobs.Version;
            for (int i = 0; i < rate.Length; i++) rate[i] = Knobs.Get(rateKey[i], 0f);
        }
        static float RateOf(Building b)
        {
            int k = (int)b.kind;
            return k >= 0 && k < rate.Length ? rate[k] : 0f;
        }

        // the fixed step
        public static void Step(float dt)
        {
            if (dt <= 0f || !Source) return;
            if (EngineCore.I && (!SumpPlaced || sumpEngine != EngineCore.I)) PlaceSump(); // when the Engine exists; again on a new world
            // 1) working buildings give off warmth into their cell
            ReadRates();
            foreach (var b in Grid.all)
            {
                if (b == null || !Working(b)) continue;
                float r = RateOf(b);
                if (r > 0f) Add(b.Centre, r / 60f * dt);
            }
            // 2) spread: a share of each cell above the floor goes to its four neighbours (moves warmth, never makes it)
            float share = Mathf.Clamp01(Knobs.Get("warmth_spread_per_s", 0.1f) * dt), floor = Knobs.Get("warmth_spread_min", 0.15f), newMin = Knobs.Get("warmth_new_cell_min", 0.0002f);
            int n = liveN; // cells made this step get their share next step
            for (int i = 0; i < n; i++)
            {
                int s = live[i]; float v = w[s];
                if (v <= floor) continue;
                int x = cx[s], z = cz[s];
                if (x == SumpCx && z == SumpCz) continue; // the Sump drinks its cell; it passes nothing on
                float out4 = v * share * 0.25f;
                bool make = out4 >= newMin; // a share under warmth_new_cell_min (per step) goes only to a neighbour that already holds warmth: no new cell for dust
                // the slot first: Slot may grow the arrays, and dw[Slot(..)] would write into the old one
                int a = SlotFor(x + 1, z, make), b = SlotFor(x - 1, z, make), c = SlotFor(x, z + 1, make), d = SlotFor(x, z - 1, make);
                int sent = 0;
                if (a >= 0) { dw[a] += out4; sent++; } if (b >= 0) { dw[b] += out4; sent++; }
                if (c >= 0) { dw[c] += out4; sent++; } if (d >= 0) { dw[d] += out4; sent++; }
                dw[s] -= out4 * sent;
            }
            // 3) apply, soak, the Sump drinks its cell; dead cells go back to the pool
            float soak = Knobs.Get("warmth_soak_per_min", 0.1f) / 60f * dt, eps = 1e-4f;
            for (int i = liveN - 1; i >= 0; i--)
            {
                int s = live[i];
                float v = w[s] + dw[s]; dw[s] = 0f;
                float sk = Mathf.Min(v, soak); v -= sk; Soaked += sk;
                if (cx[s] == SumpCx && cz[s] == SumpCz && v > 0f) { Stored += v; Absorbed += v; v = 0f; }
                w[s] = v;
                if (v <= eps)
                {
                    Soaked += Mathf.Max(0f, v); w[s] = 0f;
                    slotOf.Remove(Key(cx[s], cz[s])); free.Push(s);
                    live[i] = live[--liveN];
                }
            }
            if (Ring1.On) return; // R6a: the Siphon (Sump) raid is off in ring 1
            // 4) the Sump spends. Stored is capped (sump_store_max; over it the warmth is lost). It buys Siphons up to one group; a raid
            // is exactly sump_group Siphons and cannot leave while a Siphon of the last Sump raid waits to spawn or is alive (state only).
            float cost = Mathf.Max(0.01f, Knobs.Get("sump_cost_siphon", 4f));
            int group = Mathf.Max(1, Knobs.GetI("sump_group", 6));
            float cap = Knobs.Get("sump_store_max", cost * group * 2f);
            if (Stored > cap) { Lost += Stored - cap; Stored = cap; }
            while (Stored >= cost && Waiting < group) { Stored -= cost; Waiting++; Telemetry.Log("sump_buy", "waiting", Waiting); }
            if (Waiting >= group && !Fight.SumpRaidLive)
            {
                Waiting -= group; Sent += group; Raids++;
                Fight.SumpRaid(group, SumpPos);
            }
        }
    }
}
