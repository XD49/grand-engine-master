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
        public static float Stored;        // warmth the Sump has soaked up and not spent
        public static int Waiting;         // Siphons bought, waiting at the Sump for their group
        public static int Sent, Raids;     // Siphons sent and raids started (tests, overlay)
        public static float Added, Soaked, Absorbed; // totals: added by buildings, soaked by cells, absorbed by the Sump

        static string[] rateKey; static float[] rate;

        public static void Reset()
        {
            for (int i = 0; i < liveN; i++) { w[live[i]] = 0f; dw[live[i]] = 0f; }
            liveN = 0; used = 0; free.Clear(); slotOf.Clear();
            Working = DefaultWorking;
            SumpPlaced = false; Stored = 0f; Waiting = Sent = Raids = 0; Added = Soaked = Absorbed = 0f;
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
        static void Grow()
        {
            int n = w.Length * 2;
            System.Array.Resize(ref w, n); System.Array.Resize(ref dw, n); System.Array.Resize(ref cx, n); System.Array.Resize(ref cz, n);
        }

        public static void Add(Vector3 p, float v) { if (v <= 0f) return; CellOf(p, out int x, out int z); int s = Slot(x, z); w[s] += v; Added += v; }

        public static void PlaceSump()
        {
            var e = EngineCore.I ? EngineCore.I.transform.position : Vector3.zero; e.y = 0f;
            float deg = Knobs.Get("warmth_sump_bearing_deg", 0f);
            SumpPos = e + Quaternion.Euler(0f, deg, 0f) * Vector3.forward * Knobs.Get("warmth_sump_m", 100f);
            float lim = Mathf.Max(0f, Layout.MapHalf - Knobs.Get("warmth_sump_edge_m", 10f)); // always on the map (Layout.MapHalf, never a typed number)
            SumpPos.x = Mathf.Clamp(SumpPos.x, -lim, lim); SumpPos.z = Mathf.Clamp(SumpPos.z, -lim, lim);
            CellOf(SumpPos, out SumpCx, out SumpCz);
            SumpPlaced = true;
            Telemetry.Log("sump_placed", "x", SumpPos.x, "z", SumpPos.z);
        }

        // building kind -> warmth a minute (warmth_rate_<kind name in lower case>); the keys are built once, the values re-read each step
        static void ReadRates()
        {
            if (rateKey == null)
            {
                var names = System.Enum.GetNames(typeof(BKind));
                rateKey = new string[names.Length]; rate = new float[names.Length];
                for (int i = 0; i < names.Length; i++) rateKey[i] = "warmth_rate_" + names[i].ToLowerInvariant();
            }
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
            if (!SumpPlaced) PlaceSump();
            // 1) working buildings give off warmth into their cell
            ReadRates();
            foreach (var b in Grid.all)
            {
                if (b == null || !Working(b)) continue;
                float r = RateOf(b);
                if (r > 0f) Add(b.Centre, r / 60f * dt);
            }
            // 2) spread: a share of each cell above the floor goes to its four neighbours (moves warmth, never makes it)
            float share = Mathf.Clamp01(Knobs.Get("warmth_spread_per_s", 0.02f) * dt), floor = Knobs.Get("warmth_spread_min", 0.15f);
            int n = liveN; // cells made this step get their share next step
            for (int i = 0; i < n; i++)
            {
                int s = live[i]; float v = w[s];
                if (v <= floor) continue;
                int x = cx[s], z = cz[s];
                if (x == SumpCx && z == SumpCz) continue; // the Sump drinks its cell; it passes nothing on
                float out4 = v * share * 0.25f;
                // the slot first: Slot may grow the arrays, and dw[Slot(..)] would write into the old one
                int a = Slot(x + 1, z), b = Slot(x - 1, z), c = Slot(x, z + 1), d = Slot(x, z - 1);
                dw[s] -= out4 * 4f; dw[a] += out4; dw[b] += out4; dw[c] += out4; dw[d] += out4;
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
            // 4) the Sump spends: a Siphon for each sump_cost_siphon; a group of sump_group leaves as a raid
            float cost = Mathf.Max(0.01f, Knobs.Get("sump_cost_siphon", 4f));
            int cap = Knobs.GetI("sump_wait_max", 40);
            while (Stored >= cost && Waiting < cap) { Stored -= cost; Waiting++; Telemetry.Log("sump_buy", "waiting", Waiting); }
            int group = Mathf.Max(1, Knobs.GetI("sump_group", 6));
            if (Waiting >= group)
            {
                int go = Waiting; Waiting = 0; Sent += go; Raids++;
                Fight.SumpRaid(go, SumpPos);
            }
        }
    }
}
