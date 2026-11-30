using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v7.5-night: the engine grows with you.
    //   Run tree: every smelted bar gives the engine XP. Each level gives 1 engine point to spend
    //   on Forge / Furnace / Heart nodes (press G). It all resets when the run ends.
    //   Relics: when a run ends, the engine leaves Cores (= the level it reached). Cores are kept
    //   between runs (saved on disk) and buy small permanent relics. Cores = half the level reached.
    public static class EngineTree
    {
        public class Node { public string id, name, desc, req; public int col, row, cost = 1; public bool relicLock; }

        public static readonly Node[] Nodes =
        {
            // Forge: more bars
            new Node { id = "f_queue", name = "Deep hopper", desc = "The smelting queue holds 1 more batch.", col = 0, row = 0 },
            new Node { id = "f_smelt", name = "Quick crucible", desc = "Bars smelt 25% faster.", col = 0, row = 1, req = "f_queue" },
            new Node { id = "f_hot", name = "Banked coals", desc = "The HOT bonus for chaining batches is 30% stronger.", col = 0, row = 2, req = "f_smelt" },
            new Node { id = "f_white", name = "White heat", desc = "A 4th fire tier: 8 perfect shifts in a row give +90% bars and 75% faster smelting.", col = 0, row = 3, req = "f_hot", relicLock = true },
            // Furnace: the shift skill
            new Node { id = "u_window", name = "Wide throat", desc = "The perfect zone in the shift window is half again as wide.", col = 1, row = 0 },
            new Node { id = "u_forgive", name = "Second wind", desc = "Once per burn, a short shift does not break your perfect streak.", col = 1, row = 1, req = "u_window" },
            new Node { id = "u_embers", name = "Ember trap", desc = "Perfect shifts in the red give +1 more ember.", col = 1, row = 2, req = "u_forgive" },
            // Heart: survive the push
            new Node { id = "h_integ", name = "Thick walls", desc = "+25 max integrity, and mends 25 now.", col = 2, row = 0 },
            new Node { id = "h_blast", name = "Blast baffles", desc = "Meltdown blasts are 30% smaller.", col = 2, row = 1, req = "h_integ" },
            new Node { id = "h_grace", name = "Cool head", desc = "+4 heat of red grace before a meltdown can happen.", col = 2, row = 2, req = "h_blast" },
        };
        public static readonly string[] Branches = { "FORGE  (more bars)", "FURNACE  (the shift)", "HEART  (survive the push)" };

        public class Relic { public string id, name, desc; public int cost; }
        public static readonly Relic[] Relics =
        {
            new Relic { id = "r_point", name = "Pilot flame", desc = "Start every run with 1 free engine point.", cost = 2 },
            new Relic { id = "r_xp", name = "Old bearings", desc = "The engine gains 25% more XP.", cost = 3 },
            new Relic { id = "r_score", name = "Maker's mark", desc = "Every bar scores 10% more.", cost = 4 },
            new Relic { id = "r_white", name = "White core", desc = "Unlocks the White heat node in the run tree.", cost = 5 },
        };

        // ---- run state
        public static int Xp, Level, Spent;
        public static readonly HashSet<string> Taken = new HashSet<string>();
        static bool forgaveThisBurn;
        public static int Points => Level + (HasRelic("r_point") ? 1 : 0) - Spent;
        public static int XpNeed => Mathf.RoundToInt(25f * Mathf.Pow(1.35f, Level)); // 25, 34, 46, 62 ... about level 11 after 2000 bars
        public static System.Action<int> OnLevel;

        public static bool Has(string id) => Taken.Contains(id);

        // ---- effects read by the engine
        public static int QueueBonus => Has("f_queue") ? 1 : 0;
        public static float SmeltMult => Has("f_smelt") ? 1.25f : 1f;
        public static float HotStep => Tune.HotStep * (Has("f_hot") ? 1.3f : 1f);
        public static bool WhiteHeat => Has("f_white");
        public static float PerfectFrac => Has("u_window") ? 0.345f : 0.23f; // Engine Draft 1: perfect is 23% of the window; Wide throat keeps "half again as wide" (was 1/3 and 0.5)
        public static int PerfectEmberBonus => Has("u_embers") ? 1 : 0;
        public static float IntegrityCap => Tune.IntegrityMax + (Has("h_integ") ? 25f : 0f);
        public static float BlastMult => Has("h_blast") ? 0.7f : 1f;
        public static float GraceBonus => Has("h_grace") ? 4f : 0f;
        public static float ScoreMult => HasRelic("r_score") ? 1.1f : 1f;

        public static void BurnStarted() => forgaveThisBurn = false;
        // a short shift: true if Second wind saves the streak this time
        public static bool Forgive()
        {
            if (!Has("u_forgive") || forgaveThisBurn) return false;
            forgaveThisBurn = true; return true;
        }

        public static void AddXp(int n)
        {
            if (n <= 0) return;
            float f = HasRelic("r_xp") ? 1.25f : 1f;
            xpFrac += n * f; int add = Mathf.FloorToInt(xpFrac); xpFrac -= add; Xp += add;
            while (Xp >= XpNeed)
            {
                Xp -= XpNeed; Level++;
                Telemetry.Log("engine_level", "level", Level, "bars", GameState.BarsMade);
                OnLevel?.Invoke(Level);
            }
        }
        static float xpFrac;

        public static Node Find(string id) { foreach (var n in Nodes) if (n.id == id) return n; return null; }
        public static bool Locked(Node n) => n.relicLock && !HasRelic("r_white");
        public static bool CanTake(Node n) => !Has(n.id) && !Locked(n) && Points >= n.cost && (n.req == null || Has(n.req));

        public static bool Take(Node n)
        {
            if (!CanTake(n)) return false;
            Taken.Add(n.id); Spent += n.cost;
            if (n.id == "h_integ") GameState.Integrity = Mathf.Min(IntegrityCap, GameState.Integrity + 25f);
            Telemetry.Log("engine_node", "id", n.id, "level", Level);
            return true;
        }

        public static void Reset()
        {
            Xp = Level = Spent = 0; xpFrac = 0; Taken.Clear(); forgaveThisBurn = false; coresGiven = false;
        }

        // ---- relics (kept between runs, PlayerPrefs)
        const string CoresKey = "ge_cores", RelicKey = "ge_relics";
        static HashSet<string> relics;
        static bool coresGiven;
        public static int Cores { get => PlayerPrefs.GetInt(CoresKey, 0); private set { PlayerPrefs.SetInt(CoresKey, value); PlayerPrefs.Save(); } }
        static HashSet<string> RelicSet
        {
            get
            {
                if (relics == null) { relics = new HashSet<string>(); foreach (var r in PlayerPrefs.GetString(RelicKey, "").Split(',')) if (r.Length > 0) relics.Add(r); }
                return relics;
            }
        }
        public static bool HasRelic(string id) => RelicSet.Contains(id);
        public static int CoresThisRun => Level / 2;

        // called once when a run ends (the engine goes dark, or you restart)
        public static int GiveCores()
        {
            if (coresGiven) return 0;
            coresGiven = true;
            int n = CoresThisRun;
            if (n > 0) Cores += n;
            Telemetry.Log("cores", "earned", n, "bank", Cores);
            return n;
        }

        public static bool BuyRelic(Relic r)
        {
            if (HasRelic(r.id) || Cores < r.cost) return false;
            Cores -= r.cost; RelicSet.Add(r.id);
            PlayerPrefs.SetString(RelicKey, string.Join(",", RelicSet)); PlayerPrefs.Save();
            Telemetry.Log("relic", "id", r.id, "bank", Cores);
            return true;
        }

        // for tests only
        public static void WipeRelics() { PlayerPrefs.DeleteKey(CoresKey); PlayerPrefs.DeleteKey(RelicKey); relics = null; }
    }
}
