using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace GrandEngine
{
    // v6.4 progression: a tech tree (T) is where the money goes. Research unlocks buildings, recipes and upgrades.
    public static class Tech
    {
        public class Node
        {
            public string id, name, desc;
            public long cost;
            public string[] req;
            public int col, row;
            public System.Action apply;
        }

        public static readonly HashSet<string> Done = new HashSet<string>();
        public static readonly bool[] Unlocked = new bool[GameState.Kinds];
        public static readonly bool[] RecipeOn = new bool[3];
        public static int SocketCap = 2;
        // v6.5: research costs 10x, takes time (one at a time) and deeper columns need Ember shards.
        static readonly int[] ColEmbers = { 0, 2, 4, 8, 15 };
        static readonly float[] ColTime = { 30f, 60f, 120f, 180f, 300f };
        public static long Cost(Node n) => n.cost * 10;
        public static int EmberCost(Node n) => ColEmbers[n.col];
        public static float ResearchTime(Node n) => ColTime[n.col];
        public static Node Active; public static float ActiveT;
        public static float ActiveProgress => Active == null ? 0 : ActiveT / ResearchTime(Active);
        public static bool Affordable(Node n) => GameState.Credits >= Cost(n) && GameState.Embers >= EmberCost(n);
        public static float BeltMult = 1f, InserterMult = 1f, ArmMult = 1f;

        static void U(BKind k) => Unlocked[(int)k] = true;

        public static readonly Node[] Nodes =
        {
            // column 0: the basics
            new Node { id = "smelting", name = "Smelting", desc = "Unlocks the smelter: ore in, bars out (bars pay 3x).", cost = 200, req = new string[0], col = 0, row = 0, apply = () => U(BKind.Smelter) },
            new Node { id = "logistics", name = "Logistics", desc = "Unlocks the splitter, with ore filters.", cost = 150, req = new string[0], col = 0, row = 1, apply = () => U(BKind.Splitter) },
            new Node { id = "capacity1", name = "Engine capacity I", desc = "The chamber holds 6 more.", cost = 300, req = new string[0], col = 0, row = 2, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            new Node { id = "carry1", name = "Carry stack I", desc = "Carry 4 more by hand.", cost = 150, req = new string[0], col = 0, row = 3, apply = () => GameState.Level[(int)Upg.Carry]++ },
            new Node { id = "pick1", name = "Better pick I", desc = "Hand mining is 20% faster.", cost = 120, req = new string[0], col = 0, row = 4, apply = () => GameState.Level[(int)Upg.Pick]++ },
            // column 1
            new Node { id = "automation", name = "Automation", desc = "Unlocks the assembler and the gear recipe (2 iron bar + 1 copper bar).", cost = 600, req = new[] { "smelting" }, col = 1, row = 0, apply = () => { U(BKind.Assembler); RecipeOn[0] = true; } },
            new Node { id = "fastbelts", name = "Fast belts", desc = "Belts and crossings run 30% faster.", cost = 900, req = new[] { "logistics" }, col = 1, row = 1, apply = () => BeltMult = 1.3f },
            new Node { id = "sockets2", name = "Charge sockets II", desc = "Socket 4 charges in one burn (was 2).", cost = 800, req = new[] { "capacity1" }, col = 1, row = 2, apply = () => SocketCap = 4 },
            new Node { id = "capacity2", name = "Engine capacity II", desc = "The chamber holds 6 more.", cost = 900, req = new[] { "capacity1" }, col = 1, row = 3, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            new Node { id = "deepdrill", name = "Deep drilling", desc = "Unlocks the big drill for big veins (3x speed).", cost = 1200, req = new[] { "smelting" }, col = 1, row = 4, apply = () => U(BKind.BigDrill) },
            // column 2
            new Node { id = "electronics", name = "Electronics", desc = "Circuit recipe: 1 gear + 2 copper bar + 1 iron bar.", cost = 1500, req = new[] { "automation" }, col = 2, row = 0, apply = () => RecipeOn[1] = true },
            new Node { id = "fasthands", name = "Fast hands", desc = "Inserters and the combo arm work 40% faster.", cost = 1200, req = new[] { "automation" }, col = 2, row = 1, apply = () => { InserterMult = 1.4f; ArmMult = 1.4f; } },
            new Node { id = "tolerance1", name = "Engine tolerance I", desc = "The red zone moves up 12 heat and its fuse lasts about 4 s longer.", cost = 1000, req = new[] { "capacity2" }, col = 2, row = 2, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
            new Node { id = "carry2", name = "Carry stack II", desc = "Carry 4 more by hand.", cost = 600, req = new[] { "carry1" }, col = 2, row = 3, apply = () => GameState.Level[(int)Upg.Carry]++ },
            new Node { id = "pick2", name = "Better pick II", desc = "Hand mining is 20% faster again.", cost = 500, req = new[] { "pick1" }, col = 2, row = 4, apply = () => GameState.Level[(int)Upg.Pick]++ },
            // column 3
            new Node { id = "optics", name = "Optics", desc = "Lens recipe: 1 circuit + 2 cut aurite + 1 gear.", cost = 4000, req = new[] { "electronics" }, col = 3, row = 0, apply = () => RecipeOn[2] = true },
            new Node { id = "capacity3", name = "Engine capacity III", desc = "The chamber holds 6 more.", cost = 2700, req = new[] { "capacity2" }, col = 3, row = 1, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            new Node { id = "sockets3", name = "Charge sockets III", desc = "Socket all 6 charges in one burn.", cost = 3500, req = new[] { "sockets2", "tolerance1" }, col = 3, row = 2, apply = () => SocketCap = 6 },
            new Node { id = "tolerance2", name = "Engine tolerance II", desc = "Red zone up 12 more, fuse about 4 s longer.", cost = 3000, req = new[] { "tolerance1" }, col = 3, row = 3, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
            // column 4
            new Node { id = "chargeforge", name = "Charge forge", desc = "Unlocks the forge: 1 lens + 2 cut aurite make one charge (slow).", cost = 6000, req = new[] { "optics" }, col = 4, row = 0, apply = () => U(BKind.Forge) },
            new Node { id = "tolerance3", name = "Engine tolerance III", desc = "Red zone up 12 more, fuse about 4 s longer.", cost = 8000, req = new[] { "tolerance2" }, col = 4, row = 3, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
        };

        public static Node Find(string id) { foreach (var n in Nodes) if (n.id == id) return n; return null; }
        public static bool Available(Node n) { if (Done.Contains(n.id) || Active == n) return false; foreach (var r in n.req) if (!Done.Contains(r)) return false; return true; }

        public static bool Research(Node n)
        {
            if (!Available(n)) return false;
            if (Active != null) { Telemetry.Log("research_denied", "id", n.id, "why", "busy", "busy_with", Active.id); return false; }
            if (!Affordable(n)) { Telemetry.Log("research_denied", "id", n.id, "cost", Cost(n), "short", Cost(n) - GameState.Credits, "embers_needed", EmberCost(n), "embers", GameState.Embers); return false; }
            GameState.Credits -= Cost(n);
            GameState.Embers -= EmberCost(n);
            Active = n; ActiveT = 0;
            Telemetry.Log("research_start", "id", n.id, "cost", Cost(n), "embers", EmberCost(n), "seconds", ResearchTime(n));
            return true;
        }

        // Returns the node that just finished, if any.
        public static Node Tick(float dt)
        {
            if (Active == null) return null;
            ActiveT += dt;
            if (ActiveT < ResearchTime(Active)) return null;
            var n = Active; Active = null; ActiveT = 0;
            Done.Add(n.id);
            n.apply();
            Telemetry.Log("research", "id", n.id, "cost", Cost(n), "embers", EmberCost(n), "researched", Done.Count);
            return n;
        }

        public static string UnlockedBy(BKind k)
        {
            foreach (var n in Nodes) if (n.desc.ToLower().Contains(GameState.BNames[(int)k].Replace(" x10", "").ToLower())) return n.name;
            return "the tech tree";
        }

        public static void Reset()
        {
            Done.Clear(); Active = null; ActiveT = 0;
            for (int i = 0; i < Unlocked.Length; i++) Unlocked[i] = false;
            for (int i = 0; i < RecipeOn.Length; i++) RecipeOn[i] = false;
            U(BKind.Belt); U(BKind.Drill); U(BKind.Rack); U(BKind.Arm); U(BKind.Inserter);
            SocketCap = 2; BeltMult = InserterMult = ArmMult = 1f;
        }
    }

    // Factorio-style hand crafting: costs credits and takes time; it runs in a queue while you play.
    public static class Craft
    {
        public static readonly List<BKind> Queue = new List<BKind>();
        public static float T;

        public static float Time(BKind k)
        {
            switch (k)
            {
                case BKind.Belt: case BKind.Inserter: return 1f;
                case BKind.Splitter: case BKind.Rack: return 2f;
                case BKind.Drill: case BKind.Smelter: return 3f;
                case BKind.Assembler: return 4f;
                case BKind.Arm: return 5f;
                default: return 6f;
            }
        }

        public static bool Add(BKind k)
        {
            if (!Tech.Unlocked[(int)k]) return false;
            long c = GameState.BuildCost(k);
            if (GameState.Credits < c) { Telemetry.Log("craft_denied", "kind", k.ToString(), "cost", c, "short", c - GameState.Credits); return false; }
            GameState.Credits -= c;
            GameState.Bought[(int)k]++;
            Queue.Add(k);
            Telemetry.Log("craft_queue", "kind", k.ToString(), "cost", c, "queue", Queue.Count);
            return true;
        }

        public static void Cancel(int i)
        {
            if (i < 0 || i >= Queue.Count) return;
            var k = Queue[i];
            GameState.Bought[(int)k] = Mathf.Max(0, GameState.Bought[(int)k] - 1);
            GameState.Credits += GameState.BuildCost(k);
            Queue.RemoveAt(i);
            if (i == 0) T = 0;
            Telemetry.Log("craft_cancel", "kind", k.ToString());
        }

        public static void Tick(float dt)
        {
            if (Queue.Count == 0) { T = 0; return; }
            T += dt;
            var k = Queue[0];
            if (T < Time(k)) return;
            T = 0;
            Queue.RemoveAt(0);
            GameState.Stock[(int)k] += k == BKind.Belt ? 10 : 1;
            Telemetry.Log("craft_done", "kind", k.ToString());
        }

        public static float Progress => Queue.Count == 0 ? 0 : T / Time(Queue[0]);
    }

    // The quickbar: 10 slots, each holds a building kind (or nothing). Hover an item in the inventory and press 1-0 to set it.
    public static class Quick
    {
        public static readonly int[] Slot = new int[10];

        public static void Reset()
        {
            BKind[] d = { BKind.Belt, BKind.Inserter, BKind.Splitter, BKind.Drill, BKind.BigDrill, BKind.Smelter, BKind.Assembler, BKind.Rack, BKind.Arm, BKind.Forge };
            for (int i = 0; i < 10; i++) Slot[i] = (int)d[i];
        }

        public static void Set(int i, BKind k)
        {
            for (int j = 0; j < 10; j++) if (Slot[j] == (int)k) Slot[j] = -1;
            Slot[i] = (int)k;
            Telemetry.Log("quickbar_set", "slot", (i + 1) % 10, "kind", k.ToString());
        }

        // "8" when the kind is on the bar, else "TAB" (pick it from the inventory)
        public static string KeyFor(BKind k)
        {
            for (int i = 0; i < 10; i++) if (Slot[i] == (int)k) return ((i + 1) % 10).ToString();
            return "TAB";
        }
    }

    // Playtest log: one JSON object per line, next to the game (PlaytestLogs/). F9 drops a feeling marker.
    public static class Telemetry
    {
        static StreamWriter w;
        public static string PathNow = "";
        static float started, snapT;
        static readonly int[] placed = new int[GameState.Kinds];
        public static int Lines, HandMined;

        public static void Begin()
        {
            if (w != null) return;
            started = UnityEngine.Time.realtimeSinceStartup;
            string name = "session_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture) + ".jsonl";
            try
            {
                string dir = System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "PlaytestLogs");
                Directory.CreateDirectory(dir);
                PathNow = System.IO.Path.Combine(dir, name);
                w = new StreamWriter(PathNow, true, new UTF8Encoding(false)) { AutoFlush = true };
            }
            catch
            {
                string dir = System.IO.Path.Combine(Application.persistentDataPath, "PlaytestLogs");
                Directory.CreateDirectory(dir);
                PathNow = System.IO.Path.Combine(dir, name);
                w = new StreamWriter(PathNow, true, new UTF8Encoding(false)) { AutoFlush = true };
            }
            Log("session_start", "version", Application.version, "build", "graybox-v6.5", "screen", Screen.width + "x" + Screen.height, "editor", Application.isEditor);
            Application.quitting += () => { Log("session_end", "minutes", (UnityEngine.Time.realtimeSinceStartup - started) / 60f, "runs", GameState.Runs, "meltdowns", GameState.Meltdowns, "researched", Tech.Done.Count); w?.Close(); w = null; };
        }

        public static void Placed(BKind k, Vector2Int t, bool add)
        {
            placed[(int)k] += add ? 1 : -1;
            Log(add ? "place" : "remove", "kind", k.ToString(), "x", t.x, "y", t.y);
        }

        public static void Log(string ev, params object[] kv)
        {
            if (w == null) return;
            var s = new StringBuilder(160);
            s.Append("{\"ev\":\"").Append(ev).Append('"');
            Field(s, "rt", UnityEngine.Time.realtimeSinceStartup - started);
            Field(s, "gt", UnityEngine.Time.time);
            Field(s, "shift", Shift.I ? Shift.I.index + 1 : 0);
            Field(s, "credits", GameState.Credits);
            for (int i = 0; i + 1 < kv.Length; i += 2) Field(s, kv[i].ToString(), kv[i + 1]);
            s.Append('}');
            try { w.WriteLine(s.ToString()); Lines++; } catch { }
        }

        static void Field(StringBuilder s, string k, object v)
        {
            s.Append(",\"").Append(k).Append("\":");
            switch (v)
            {
                case null: s.Append("null"); break;
                case bool b: s.Append(b ? "true" : "false"); break;
                case float f: s.Append(f.ToString("0.###", CultureInfo.InvariantCulture)); break;
                case double d: s.Append(d.ToString("0.###", CultureInfo.InvariantCulture)); break;
                case int _: case long _: s.Append(System.Convert.ToString(v, CultureInfo.InvariantCulture)); break;
                default:
                    s.Append('"').Append(v.ToString().Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ")).Append('"'); break;
            }
        }

        // Every 30 s: where the money, stock and factory stand. This is the progression curve.
        public static void Tick()
        {
            if (w == null) return;
            if (UnityEngine.Time.realtimeSinceStartup - snapT < 30f) return;
            snapT = UnityEngine.Time.realtimeSinceStartup;
            var st = new StringBuilder(); var pl = new StringBuilder();
            for (int i = 0; i < GameState.Kinds; i++)
            {
                if (GameState.Stock[i] > 0) st.Append((BKind)i).Append('=').Append(GameState.Stock[i]).Append(' ');
                if (placed[i] > 0) pl.Append((BKind)i).Append('=').Append(placed[i]).Append(' ');
            }
            var en = Engineer.I; var sh = Shift.I;
            Log("snapshot", "charges", GameState.Catalysts, "stock", st.ToString().Trim(), "placed", pl.ToString().Trim(),
                "carry", en ? en.carry.Count : 0, "value_per_min", GameState.ValuePerMinute, "best_vpm", GameState.BestPerMinute,
                "shift_left", sh ? sh.timeLeft : 0f, "quota", sh ? sh.quota : 0, "shipped", sh ? sh.shipped : 0,
                "researched", Tech.Done.Count, "researching", Tech.Active != null ? Tech.Active.id : "", "embers", GameState.Embers, "affordable_tech", AffordableTech(), "craft_queue", Craft.Queue.Count,
                "engine_count", EngineCore.I ? EngineCore.I.Count : 0, "runs", GameState.Runs, "hand_mined", HandMined);
        }

        static int AffordableTech() { int n = 0; foreach (var t in Tech.Nodes) if (Tech.Available(t) && Tech.Affordable(t)) n++; return n; }
    }
}
