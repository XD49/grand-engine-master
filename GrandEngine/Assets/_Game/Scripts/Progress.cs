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
            // from techs.csv (null/0 = the old per-column defaults)
            public OreType[] parts; public int embers; public float time;
        }

        public static readonly HashSet<string> Done = new HashSet<string>();
        public static readonly bool[] Unlocked = new bool[GameState.Kinds];
        public static readonly bool[] RecipeOn = new bool[6]; // the Assembler's recipes: gear, circuit, lens, plug, clip, cam
        public static bool CamOn; // phase 2: Logistics unlocks the Cam (hand and assembler)
        public static int SocketCap = 2;
        // v6.5: research costs 10x, takes time (one at a time) and deeper columns need Ember shards.
        static readonly int[] ColEmbers = { 0, 0, 2, 4, 8, 15 };
        static readonly float[] ColTime = { 15f, 25f, 45f, 90f, 150f, 240f }; // v7.4 A: faster
        public static long Cost(Node n) => 0; // v7: no money
        // v7: research is paid in parts, like Factorio's science packs (taken from what you carry)
        static readonly OreType[][] ColParts =
        {
            new[] { OreType.Gear, OreType.Gear, OreType.IronBar, OreType.IronBar, OreType.IronBar },
            // v7.4 A: columns 1-3 cost about half (the v7.2 bot waited 12 minutes for column 1)
            new[] { OreType.Gear, OreType.Gear, OreType.CopperBar, OreType.CopperBar, OreType.IronBar, OreType.IronBar },
            new[] { OreType.Gear, OreType.Gear, OreType.Gear, OreType.Gear, OreType.IronBar, OreType.IronBar, OreType.IronBar, OreType.IronBar },
            new[] { OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Gear, OreType.Gear, OreType.Gear, OreType.Gear },
            new[] { OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.AuriteCut, OreType.AuriteCut, OreType.AuriteCut, OreType.AuriteCut },
            new[] { OreType.Lens, OreType.Lens, OreType.Lens, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit, OreType.Circuit },
        };
        public static OreType[] PartsCost(Node n) => n.parts ?? ColParts[n.col];
        // ---- smelter phase 2 (Systems keys note, LOCKED): research is paid per unit, Factorio-style. A tech costing
        // "10 Plug" is 10 units; each unit eats its keys from a lab as it starts and takes UnitTime. With two key kinds of
        // different counts (75 Plug + 50 Cam) there are as many units as the bigger count, and the smaller kind is spread
        // evenly over them, so the totals come out exact. Keys only ever come from lab stock, never from your pockets.
        public static int KeyCount(Node n, OreType t) { int k = 0; foreach (var u in PartsCost(n)) if (u == t) k++; return k; }
        public static int Units(Node n) { int u = 0; foreach (var t in Lab.Packs) u = Mathf.Max(u, KeyCount(n, t)); return Mathf.Max(1, u); }
        public static int KeysForUnit(Node n, OreType t, int i)
        {
            int c = KeyCount(n, t), u = Units(n);
            return c * (i + 1) / u - c * i / u;
        }
        public static string CostText(Node n, bool have)
        {
            var sb = new StringBuilder();
            foreach (var t in Lab.Packs)
            {
                int k = KeyCount(n, t); if (k == 0) continue;
                if (sb.Length > 0) sb.Append(" + ");
                sb.Append($"{k} {Ore.Name(t).ToLower()}");
                if (have) sb.Append($" ({Lab.Stock(t)} in labs)");
            }
            if (EmberCost(n) > 0) sb.Append($" + {EmberCost(n)} ember");
            return sb.ToString();
        }
        public static bool AnyAffordable() { foreach (var n in Nodes) if (Available(n) && Affordable(n)) return true; return false; }
        public static int EmberCost(Node n) => n.parts != null ? n.embers : ColEmbers[n.col];
        // the time one unit takes in one lab (techs.csv research_s), and the whole tech in one lab
        public static float UnitTime(Node n) => Mathf.Max(0.1f, (n.time > 0 ? n.time : ColTime[n.col]) * Pacing.ResearchTime);
        public static float ResearchTime(Node n) => UnitTime(n) * Units(n);
        public static Node Active; public static int UnitsStarted, UnitsDone;
        public static float ActiveProgress
        {
            get
            {
                if (Active == null) return 0f;
                float part = 0f, ut = UnitTime(Active); foreach (var l in Lab.All) if (l != null) foreach (var u in l.units) part += Mathf.Clamp01(u / ut);
                return Mathf.Clamp01((UnitsDone + part) / Units(Active));
            }
        }
        // the seconds left with the labs working now (or one lab, if none works)
        public static float ActiveLeft => Active == null ? 0f : ResearchTime(Active) * (1f - ActiveProgress) / Mathf.Max(1, Mathf.Min(Knobs.GetI("lab_cap", 4), Lab.Working) * UnitsPerLab);
        // research can start without keys in place (the labs pause until fed); only embers are paid when it starts
        public static bool Affordable(Node n) => GameState.Embers >= EmberCost(n);
        // units a lab runs side by side (Lab speed I: 2). lab_cap labs count.
        public static int UnitsPerLab = 1;
        public static float Speed => Mathf.Min(Knobs.GetI("lab_cap", 4), Lab.Working) * UnitsPerLab;
        public static void UnitsLost(int n) { if (n > 0 && Active != null) UnitsStarted = Mathf.Max(UnitsDone, UnitsStarted - n); }
        public static float BeltMult = 1f, InserterMult = 1f, ArmMult = 1f, DrillMult = 1f;
        // v7.4: you start with crude belts, inserters and drills (half speed). Research makes them good.
        public const float Crude = 0.5f;

        static void U(BKind k) => Unlocked[(int)k] = true;

        // The effects live here; names, places, costs and times come from Resources/Data/techs.csv (see Pacing).
        static Node[] nodes;
        public static Node[] Nodes => nodes ?? (nodes = Pacing.LoadTechs(Builtin));
        public static void ReloadNodes() => nodes = null;
        static readonly Node[] Builtin =
        {
            // v6.6 column 0: you start with only your hands. These are the first things to research.
            new Node { id = "belts", name = "Better belts", desc = "Belts run at full speed (crude belts crawl at half).", cost = 40, req = new string[0], col = 0, row = 0, apply = () => BeltMult = Mathf.Max(BeltMult, 1f) },
            new Node { id = "inserters", name = "Better inserters", desc = "Inserters swing at full speed (crude ones are half speed).", cost = 60, req = new string[0], col = 0, row = 1, apply = () => InserterMult = Mathf.Max(InserterMult, 1f) },
            new Node { id = "drills", name = "Better drills", desc = "Drills mine at full speed (crude ones mine at half).", cost = 80, req = new string[0], col = 0, row = 2, apply = () => DrillMult = Mathf.Max(DrillMult, 1f) },
            new Node { id = "queue1", name = "Batch queue I", desc = "The engine queues 3 batches to smelt (was 2).", cost = 120, req = new string[0], col = 0, row = 3, apply = () => GameState.QueueCap = Mathf.Max(GameState.QueueCap, 3) },
            new Node { id = "smelt1", name = "Fast smelting I", desc = "The engine smelts bars 30% faster.", cost = 300, req = new[] { "queue1" }, col = 1, row = 3, apply = () => GameState.SmeltSpeed = Mathf.Max(GameState.SmeltSpeed, 1.3f) },
            // smelter phase 2 (Systems keys note, LOCKED): smelt slots and the bonus timer
            new Node { id = "slot2", name = "Slot 2", desc = "The engine smelts in 2 slots side by side (x2 every rate).", cost = 0, req = new string[0], col = 0, row = 3, apply = () => GameState.SmeltSlots = Mathf.Max(GameState.SmeltSlots, 2) },
            new Node { id = "slot3", name = "Slot 3", desc = "The engine smelts in 3 slots side by side.", cost = 0, req = new[] { "slot2", "logistics" }, col = 1, row = 3, apply = () => GameState.SmeltSlots = Mathf.Max(GameState.SmeltSlots, 3) },
            new Node { id = "slot4", name = "Slot 4", desc = "The engine smelts in 4 slots side by side.", cost = 0, req = new[] { "slot3" }, col = 3, row = 3, apply = () => GameState.SmeltSlots = Mathf.Max(GameState.SmeltSlots, 4) },
            new Node { id = "longburn1", name = "Long burn I", desc = "A shipped load burns 25% longer (bonus timer x1.25).", cost = 0, req = new[] { "drills" }, col = 1, row = 2, apply = () => GameState.LongBurn = Mathf.Max(GameState.LongBurn, 1.25f) },
            new Node { id = "longburn2", name = "Long burn II", desc = "Bonus timer x1.5.", cost = 0, req = new[] { "longburn1", "logistics" }, col = 3, row = 2, apply = () => GameState.LongBurn = Mathf.Max(GameState.LongBurn, 1.5f) },
            new Node { id = "longburn3", name = "Long burn III", desc = "Bonus timer x2.", cost = 0, req = new[] { "longburn2" }, col = 4, row = 2, apply = () => GameState.LongBurn = Mathf.Max(GameState.LongBurn, 2f) },
            new Node { id = "capacity1", name = "Engine capacity I", desc = "The chamber holds 6 more coal and the hopper 12 more ore.", cost = 150, req = new string[0], col = 0, row = 4, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            // v7.5 labs (row 5)
            new Node { id = "labs", name = "Labs", desc = "Unlocks the lab: feed it parts and queued research starts from its stock. Each lab makes research 50% faster.", cost = 150, req = new[] { "inserters" }, col = 1, row = 5, apply = () => U(BKind.Lab) },
            // turret placing (Systems E3 §9): the gun turret, after labs
            new Node { id = "turrets", name = "Gun turrets", desc = "Unlocks the gun turret: a 2x2 gun that guards the factory. It needs heat to place; load it with clips by hand (hold E).", cost = 150, req = new[] { "labs" }, col = 1, row = 6, apply = () => U(BKind.Turret) },
            new Node { id = "labspeed1", name = "Lab speed I", desc = "Each lab adds 75% research speed (was 50%).", cost = 600, req = new[] { "labs" }, col = 2, row = 5, apply = () => UnitsPerLab = Mathf.Max(UnitsPerLab, 2) }, // phase 2: +1 unit side by side per lab
            // column 1
            new Node { id = "automation", name = "Automation", desc = "Unlocks the assembler and its gear, plug and clip recipes.", cost = 200, req = new[] { "drills" }, col = 1, row = 0, apply = () => { U(BKind.Assembler); RecipeOn[0] = RecipeOn[3] = RecipeOn[4] = true; RecipeOn[5] = Done.Contains("logistics"); } }, // phase 2: gear, plug, clip (+ cam)
            new Node { id = "refining1", name = "Refining I", desc = "The engine makes 0.4 bars per ore at x1 (was 0.3).", cost = 200, req = new[] { "drills" }, col = 1, row = 2, apply = () => GameState.ForgeYield = Mathf.Max(GameState.ForgeYield, 0.4f) },
            new Node { id = "logistics", name = "Logistics", desc = "Unlocks the splitter, with ore filters.", cost = 150, req = new[] { "belts" }, col = 1, row = 1, apply = () => { U(BKind.Splitter); CamOn = true; RecipeOn[5] = Done.Contains("automation"); } }, // phase 2: the Cam recipe
            new Node { id = "capacity2", name = "Engine capacity II", desc = "The chamber holds 6 more coal and the hopper 12 more ore.", cost = 450, req = new[] { "capacity1" }, col = 1, row = 4, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            // column 2
            new Node { id = "electronics", name = "Electronics", desc = "Circuit recipe: 1 gear + 2 copper bar + 1 iron bar.", cost = 600, req = new[] { "automation" }, col = 2, row = 0, apply = () => RecipeOn[1] = true },
            new Node { id = "fastbelts", name = "Fast belts", desc = "Belts and crossings run 30% faster.", cost = 900, req = new[] { "logistics" }, col = 2, row = 1, apply = () => BeltMult = Mathf.Max(BeltMult, 1.3f) },
            new Node { id = "deepdrill", name = "Deep drilling", desc = "Unlocks the big drill for big veins (3x speed).", cost = 1200, req = new[] { "drills" }, col = 2, row = 2, apply = () => U(BKind.BigDrill) },
            new Node { id = "sockets2", name = "Charge sockets II", desc = "Socket 4 charges in one burn (was 2).", cost = 800, req = new[] { "capacity2" }, col = 2, row = 3, apply = () => SocketCap = 4 },
            new Node { id = "tolerance1", name = "Engine tolerance I", desc = "The red zone moves up 12 heat, and the engine takes a bit more past the red before it can melt.", cost = 1000, req = new[] { "capacity2" }, col = 2, row = 4, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
            // column 3
            new Node { id = "refining2", name = "Refining II", desc = "0.5 bars per ore at x1.", cost = 1500, req = new[] { "refining1" }, col = 3, row = 2, apply = () => GameState.ForgeYield = Mathf.Max(GameState.ForgeYield, 0.5f) },
            new Node { id = "fasthands", name = "Fast hands", desc = "Inserters and the combo arm work 40% faster.", cost = 1200, req = new[] { "automation" }, col = 3, row = 1, apply = () => { InserterMult = Mathf.Max(InserterMult, 1.4f); ArmMult = 1.4f; } },
            new Node { id = "capacity3", name = "Engine capacity III", desc = "The chamber holds 6 more coal and the hopper 12 more ore.", cost = 2700, req = new[] { "capacity2" }, col = 3, row = 3, apply = () => GameState.Level[(int)Upg.Capacity]++ },
            new Node { id = "tolerance2", name = "Engine tolerance II", desc = "Red zone up 12 more, and a bit more room past the red.", cost = 3000, req = new[] { "tolerance1" }, col = 3, row = 4, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
            // column 4
            new Node { id = "optics", name = "Optics", desc = "Lens recipe: 1 circuit + 2 cut aurite + 1 gear.", cost = 4000, req = new[] { "electronics" }, col = 4, row = 0, apply = () => RecipeOn[2] = true },
            new Node { id = "refining3", name = "Refining III", desc = "0.6 bars per ore at x1.", cost = 4000, req = new[] { "refining2" }, col = 4, row = 2, apply = () => GameState.ForgeYield = Mathf.Max(GameState.ForgeYield, 0.6f) },
            new Node { id = "sockets3", name = "Charge sockets III", desc = "Socket all 6 charges in one burn.", cost = 3500, req = new[] { "sockets2", "tolerance1" }, col = 4, row = 3, apply = () => SocketCap = 6 },
            // column 5
            new Node { id = "chargeforge", name = "Charge forge", desc = "Unlocks the forge: 1 lens + 2 cut aurite make one charge (slow).", cost = 6000, req = new[] { "optics" }, col = 5, row = 0, apply = () => U(BKind.Forge) },
            new Node { id = "tolerance3", name = "Engine tolerance III", desc = "Red zone up 12 more, and a bit more room past the red.", cost = 8000, req = new[] { "tolerance2" }, col = 5, row = 4, apply = () => GameState.Level[(int)Upg.Tolerance]++ },
        };

        public static Node Find(string id) { foreach (var n in Nodes) if (n.id == id) return n; return null; }
        public static bool Available(Node n) { if (Done.Contains(n.id) || Active == n) return false; foreach (var r in n.req) if (!Done.Contains(r)) return false; return true; }

        // v7.2: a research queue. Click nodes to line them up (a chain is fine); each starts when its
        // parents are done and you carry its parts. Parts are taken when it starts.
        public static readonly List<Node> Queue = new List<Node>();
        public static bool Queued(Node n) => Queue.Contains(n);
        static bool Planned(string id) { if (Done.Contains(id) || (Active != null && Active.id == id)) return true; foreach (var q in Queue) if (q.id == id) return true; return false; }
        public static bool Queueable(Node n) { if (Done.Contains(n.id) || Active == n || Queue.Contains(n)) return false; foreach (var r in n.req) if (!Planned(r)) return false; return true; }
        static bool Ready(Node n) { foreach (var r in n.req) if (!Done.Contains(r)) return false; return true; }
        public static void Dequeue(Node n)
        {
            if (!Queue.Remove(n)) return;
            Telemetry.Log("research_unqueue", "id", n.id);
            // anything that needed it comes off too
            bool changed = true;
            while (changed) { changed = false; foreach (var q in Queue.ToArray()) if (!QueueOk(q)) { Queue.Remove(q); changed = true; } }
        }
        static bool QueueOk(Node n) { foreach (var r in n.req) if (!Planned(r)) return false; return true; }
        // phase 2: research needs a lab, always (keys come only from lab stock). It can be started without one; it waits.
        public static bool LabNeeded => Lab.Working == 0;
        // Click: start it now if you can, otherwise put it in the queue. Returns 1 started, 2 queued, 0 nothing.
        public static int Click(Node n)
        {
            if (Queue.Contains(n)) { Dequeue(n); return 0; }
            if (Active == null && Available(n) && Affordable(n)) return Research(n) ? 1 : 0;
            if (!Queueable(n)) return 0;
            Queue.Add(n);
            Telemetry.Log("research_queue", "id", n.id, "queue", Queue.Count);
            return 2;
        }
        static void StartFromQueue()
        {
            if (Active != null) return;
            foreach (var n in Queue) if (Ready(n) && Affordable(n)) { Queue.Remove(n); Research(n); return; }
        }
        public static Node Waiting { get { foreach (var n in Queue) return n; return null; } }

        public static bool Research(Node n)
        {
            if (!Available(n)) return false;
            if (Active != null) { Telemetry.Log("research_denied", "id", n.id, "why", "busy", "busy_with", Active.id); return false; }
            if (!Affordable(n)) { Telemetry.Log("research_denied", "id", n.id, "cost", CostText(n, true), "embers_needed", EmberCost(n), "embers", GameState.Embers); return false; }
            GameState.Embers -= EmberCost(n);
            Active = n; UnitsStarted = UnitsDone = 0;
            Telemetry.Log("research_start", "id", n.id, "cost", CostText(n, false), "embers", EmberCost(n), "units", Units(n), "unit_s", UnitTime(n), "labs", Lab.Working);
            return true;
        }

        // Returns the node that just finished, if any. Each working lab (lab_cap of them) runs UnitsPerLab units at once;
        // a unit starts when its lab holds its keys (they are eaten then), so a starved lab pauses the research.
        public static Node Tick(float dt)
        {
            if (Active == null) { StartFromQueue(); return null; }
            int cap = Knobs.GetI("lab_cap", 4), used = 0, total = Units(Active); float ut = UnitTime(Active);
            foreach (var l in Lab.All)
            {
                if (l == null || l.wrecked || !l.Powered) continue;
                if (used++ >= cap) break;
                while (l.units.Count < UnitsPerLab && UnitsStarted < total && l.HasKeysFor(Active, UnitsStarted)) { l.EatKeysFor(Active, UnitsStarted); UnitsStarted++; l.units.Add(0f); }
                float sp = l.Speed; // C1-4 review: at the heat share
                for (int i = l.units.Count - 1; i >= 0; i--) { l.units[i] += dt * sp; if (l.units[i] >= ut) { l.units.RemoveAt(i); UnitsDone++; } }
            }
            if (UnitsDone < total) return null;
            var n = Active; Active = null; UnitsStarted = UnitsDone = 0;
            foreach (var l in Lab.All) if (l != null) l.units.Clear();
            Done.Add(n.id);
            n.apply();
            Telemetry.Log("research", "id", n.id, "embers", EmberCost(n), "researched", Done.Count);
            Fight.OnResearch(); // Build A item 5: the tier-1 research set earns the first breach charge
            return n;
        }

        // B1 (playtest 2026-12-04): only a node whose text says "Unlocks the <building>" unlocks it. "Better inserters" mentions
        // inserters but only speeds them up, and the old lookup sent the player there. null = no research unlocks it.
        public static string UnlockedBy(BKind k)
        {
            string nm = GameState.BNames[(int)k].Replace(" x2", "").ToLower();
            foreach (var n in Nodes)
            {
                string d = n.desc.ToLower();
                if (d.StartsWith("unlocks") && (d.Contains("the " + nm + " ") || d.Contains("the " + nm + ",") || d.Contains("the " + nm + ":") || d.Contains("the " + nm + "."))) return n.name;
            }
            return null;
        }

        // B1: why a building is locked, said the real way: the tutorial's own step ("place 20 belts (18/20)") or the research
        // that unlocks it. Used by the hotbar, the builder and the craft window.
        public static string LockedText(BKind k)
        {
            var how = Tutorial.HowToUnlock(k);
            if (how != null) return $"Locked: {how}";
            var by = UnlockedBy(k);
            return by != null ? $"Locked: research \"{by}\" (T)" : "Locked";
        }

        public static void Reset()
        {
            Done.Clear(); Active = null; UnitsStarted = UnitsDone = 0; Queue.Clear(); CamOn = false;
            for (int i = 0; i < Unlocked.Length; i++) Unlocked[i] = false;
            for (int i = 0; i < RecipeOn.Length; i++) RecipeOn[i] = false;
            // v6.6: nothing is unlocked. You start with your hands. v7.1: except the chest, you need somewhere to put things.
            Unlocked[(int)BKind.Chest] = true;
            Unlocked[(int)BKind.Wall] = true; // v8 slice 2: walls from the start, built by hand
            Unlocked[(int)BKind.Belt] = Unlocked[(int)BKind.Inserter] = Unlocked[(int)BKind.Drill] = true;
            Unlocked[(int)BKind.Underground] = true; // M1 v2 C1-3 part 2: open until C1-5's research gate
            Unlocked[(int)BKind.Tap] = Unlocked[(int)BKind.Shaft] = Unlocked[(int)BKind.BurnerArm] = true; // M1 v2 C1-4: the same
            Unlocked[(int)BKind.Lab] = true; // phase 2: research needs a lab, so the lab is open from the start (the Labs tech is cut)
            if (!EngineCore.SmelterOn) Unlocked[(int)BKind.Smelter] = true; // M1 v2 C1-1: stone smelters from the start
            UnitsPerLab = 1;
            SocketCap = 2; ArmMult = 1f; BeltMult = InserterMult = DrillMult = Crude;
        }
    }

    // v6.6 Factorio-style hand crafting: recipes take items from what you carry (no credits) and take time.
    // Parts go back into your stack; buildings go into stock. The queue runs while you play.
    public static class Craft
    {
        public class Recipe
        {
            public string name; public bool building; public BKind kind; public OreType item; public int amount = 1;
            public OreType[] ins; public float time;
            public System.Func<bool> on; public string lockedBy = "";
            public BKind[] bins; public System.Func<bool> binsOn; // M1 v2 C1-2: buildings it eats from stock (not made on the way)
            public BKind[] Bins => bins != null && (binsOn == null || binsOn()) ? bins : null;
            public bool On => on == null || on();
        }

        static Recipe P(OreType o, float t, System.Func<bool> on, string lk, params OreType[] ins) => new Recipe { name = Ore.Name(o), item = o, ins = ins, time = t, on = on, lockedBy = lk };
        static Recipe WithBins(Recipe r, System.Func<bool> on, params BKind[] b) { r.bins = b; r.binsOn = on; return r; }
        static bool HasBins(Recipe r) { var b = r.Bins; if (b == null) return true; foreach (var k in b) { int need = 0; foreach (var u in b) if (u == k) need++; if (GameState.Stock[(int)k] < need) return false; } return true; }
        static Recipe B(BKind k, float t, params OreType[] ins) => new Recipe { name = GameState.BNames[(int)k], building = true, kind = k, amount = k == BKind.Belt || k == BKind.Underground || k == BKind.Shaft ? 2 : 1, ins = ins, time = t, on = () => Tech.Unlocked[(int)k], lockedBy = Tech.UnlockedBy(k) ?? "" };
        const OreType Fe = OreType.Iron, Cu = OreType.Copper, Au = OreType.Aurite, FeB = OreType.IronBar, CuB = OreType.CopperBar, AuC = OreType.AuriteCut, G = OreType.Gear, Ci = OreType.Circuit, Le = OreType.Lens, Pl = OreType.Plug;

        // smelter phase 2 (Systems keys note Q3, LOCKED): Factorio's prices, everything from bars (1 bar per ore in the engine;
        // before first light you hand-smelt 2 ore -> 1 bar). Gear is the base. Times are Factorio's hand times.
        public static readonly Recipe[] Parts =
        {
            P(FeB, 2.5f, null, "", Fe, Fe),
            P(CuB, 2.5f, null, "", Cu, Cu),
            P(AuC, 3f, null, "", Au, Au),
            P(G, 0.5f, null, "", FeB, FeB),
            P(Ci, 0.5f, () => Tech.RecipeOn[1], "Electronics", FeB, CuB, CuB),
            P(Le, 8f, () => Tech.RecipeOn[2], "Optics", Ci, AuC, AuC, G),
            P(Pl, 5f, null, "", G, FeB),                                        // the tier 0 key
            P(OreType.Cam, 6f, () => Tech.CamOn, "Logistics", G, G, FeB, CuB), // the tier 1 key
        };
        static Recipe[] builds;
        public static Recipe[] Builds => builds ?? (builds = new[]
        {
            B(BKind.Belt, 0.5f, G, FeB),                       // x2
            B(BKind.Inserter, 0.5f, G, FeB),                   // crude (half speed) until Better inserters
            B(BKind.BurnerArm, 0.5f, G, FeB),                  // M1 v2 C1-4: Factorio's burner inserter [mine, to be tuned]
            WithBins(B(BKind.Tap, 2f, G, G, G, G, G, CuB, CuB, CuB, CuB, CuB), null, BKind.Smelter), // C1-4: 5 gears + 5 copper bars + 1 stone smelter [mine]
            B(BKind.Shaft, 0.5f, FeB, FeB, CuB, CuB),          // C1-4: 2 iron + 2 copper bars make 2 Ground Shafts [mine]
            B(BKind.Splitter, 1f, Ci, Ci, Ci, Ci, Ci, FeB, FeB, FeB, FeB, FeB, FeB, FeB, G, G),
            WithBins(B(BKind.Underground, 1f, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB), null, BKind.Belt, BKind.Belt, BKind.Belt, BKind.Belt, BKind.Belt), // M1 v2 C1-3: 10 iron bars + 5 belts make 2 (Factorio)
            WithBins(B(BKind.Drill, 2f, G, G, G, FeB, FeB, FeB), () => OrePatches.On, BKind.Smelter), // M1 v2 C1-2: the burner drill eats a stone smelter
            B(BKind.BigDrill, 2f, Ci, Ci, Ci, G, G, G, G, G, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB),
            B(BKind.Assembler, 0.5f, G, G, G, G, G, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, CuB, CuB, CuB),
            B(BKind.Forge, 6f, Ci, Ci, Le),
            B(BKind.Rack, 2f, FeB, FeB, FeB, FeB),
            B(BKind.Chest, 0.5f, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB),
            B(BKind.Lab, 2f, G, G, G, G, G, G, G, G, G, G, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB),
            B(BKind.Arm, 5f, G, G, G, CuB, CuB),
            B(BKind.Wall, 0.5f, FeB, FeB, FeB, FeB, FeB),
            B(BKind.Smelter, 0.5f, OreType.Stone, OreType.Stone, OreType.Stone, OreType.Stone, OreType.Stone), // M1 v2 C1-1: Factorio's stone furnace
            // fight spec §9 (LOCKED 13:55): Factorio's gun turret, 50 bars
            B(BKind.Turret, 8f, G, G, G, G, G, G, G, G, G, G, CuB, CuB, CuB, CuB, CuB, CuB, CuB, CuB, CuB, CuB,
                FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB, FeB),
        });
        public static Recipe For(BKind k) { foreach (var r in Builds) if (r.kind == k) return r; return null; }
        public static Recipe ForItem(OreType t) { foreach (var r in Parts) if (r.item == t) return r; return null; }
        // bars in one item / one placed building, through its recipe chain (raw ore counts half: the 2:1 hand smelt)
        public static float BarsOf(OreType t, int depth = 0)
        {
            if (t == FeB || t == CuB) return 1f;
            if (Ore.Raw(t)) return 0.5f;
            var r = ForItem(t); if (r == null || depth > 6) return 0f;
            float s = 0f; foreach (var i in r.ins) s += BarsOf(i, depth + 1); return s / Mathf.Max(1, r.amount);
        }
        public static float BarsIn(BKind k) { var r = For(k); if (r == null) return 0f; float s = 0f; foreach (var i in r.ins) s += BarsOf(i); return s / Mathf.Max(1, r.amount); }

        // v7: one click plans the whole chain (bars -> gears -> belt), Factorio-style. Ingredients are taken when queued;
        // inner steps feed the next step, only the last one lands in your stack or stock.
        public class Job { public Recipe r; public bool inner; public int group; public List<OreType> taken; public BKind[] bins; }
        public static readonly List<Job> Queue = new List<Job>();
        public static float T;
        static int nextGroup;
        public static float Time(Recipe r) => r.time;
        public static float Time(BKind k) => For(k).time;

        // "2 iron bar + 1 gear" (with what you carry next to each, when have is true)
        public static string Ingredients(Recipe r, bool have)
        {
            var en = Engineer.I; var sb = new StringBuilder(); var seen = new List<OreType>();
            foreach (var t in r.ins)
            {
                if (seen.Contains(t)) continue; seen.Add(t);
                int n = 0; foreach (var u in r.ins) if (u == t) n++;
                if (sb.Length > 0) sb.Append(" + ");
                sb.Append($"{n} {Ore.Name(t).ToLower()}");
                if (have && en) sb.Append($" ({en.CountOf(t)})");
            }
            return sb.ToString();
        }

        public static string UsedIn(OreType t)
        {
            var sb = new StringBuilder();
            foreach (var r in Parts) if (System.Array.IndexOf(r.ins, t) >= 0) sb.Append((sb.Length > 0 ? ", " : "") + r.name);
            foreach (var r in Builds) if (System.Array.IndexOf(r.ins, t) >= 0) sb.Append((sb.Length > 0 ? ", " : "") + r.name.Replace(" x2", "s"));
            return sb.Length > 0 ? sb.ToString() : "nothing by hand (feed it to the engine)";
        }

        static int[] Inventory()
        {
            var inv = new int[Ore.All.Length]; var en = Engineer.I;
            if (en) foreach (var t in en.carry) inv[(int)t]++;
            return inv;
        }

        // Depth-first: make what's missing from parts you can make by hand.
        static bool Plan(Recipe r, int[] inv, List<Recipe> plan, int depth)
        {
            if (r == null || !r.On || depth > 6 || !HasBins(r)) return false;
            var seen = new List<OreType>();
            foreach (var t in r.ins)
            {
                if (seen.Contains(t)) continue; seen.Add(t);
                int n = 0; foreach (var u in r.ins) if (u == t) n++;
                while (inv[(int)t] < n)
                {
                    var sub = ForItem(t);
                    if (!Plan(sub, inv, plan, depth + 1)) return false;
                    inv[(int)t] += sub.amount;
                }
                inv[(int)t] -= n;
            }
            plan.Add(r);
            return true;
        }

        public static bool CanMake(Recipe r) => Engineer.I && Plan(r, Inventory(), new List<Recipe>(), 0);
        // How many steps a click would queue (1 = you have everything)
        public static int Steps(Recipe r) { var p = new List<Recipe>(); return Plan(r, Inventory(), p, 0) ? p.Count : 0; }
        // C4 P1: how many times the recipe can be made now from what you carry (missing parts made on the way), up to cap
        public static int CountCanMake(Recipe r, int cap)
        {
            if (!Engineer.I || r == null) return 0;
            var inv = Inventory(); var p = new List<Recipe>(); int n = 0;
            while (n < cap) { p.Clear(); if (!Plan(r, inv, p, 0)) break; n++; }
            return n;
        }

        public static bool Add(Recipe r)
        {
            var inv = Inventory(); var start = (int[])inv.Clone(); var plan = new List<Recipe>();
            if (!Engineer.I || !Plan(r, inv, plan, 0)) { Telemetry.Log("craft_denied", "recipe", r.name, "on", r.On); return false; }
            var en = Engineer.I; var taken = new List<OreType>();
            // net use = start - end (inner outputs were added to inv and used again)
            for (int i = 0; i < start.Length; i++)
            {
                int use = start[i] - inv[i];
                if (i == (int)r.item && !r.building) use += 0; // the final output isn't in inv
                for (int k = 0; k < use; k++) { en.Take((OreType)i, 1); taken.Add((OreType)i); }
            }
            var bins = r.Bins; if (bins != null) foreach (var k in bins) GameState.Stock[(int)k]--; // taken now, given back on a cancel
            int g = ++nextGroup;
            for (int i = 0; i < plan.Count; i++)
                Queue.Add(new Job { r = plan[i], inner = i < plan.Count - 1, group = g, taken = i == plan.Count - 1 ? taken : null, bins = i == plan.Count - 1 ? bins : null });
            if (r.building) GameState.Bought[(int)r.kind]++;
            Telemetry.Log("craft_queue", "recipe", r.name, "steps", plan.Count, "queue", Queue.Count);
            return true;
        }
        public static bool Add(BKind k) => Add(For(k));

        // Cancelling any step cancels its whole chain and gives the parts back.
        public static void Cancel(int i)
        {
            if (i < 0 || i >= Queue.Count) return;
            int g = Queue[i].group; bool head = false;
            var en = Engineer.I;
            for (int j = Queue.Count - 1; j >= 0; j--)
            {
                var q = Queue[j]; if (q.group != g) continue;
                if (j == 0) head = true;
                if (q.taken != null && en) foreach (var t in q.taken) en.Add(t);
                if (q.bins != null) foreach (var k in q.bins) GameState.Stock[(int)k]++; // M1 v2 C1-2
                if (!q.inner && q.r.building) GameState.Bought[(int)q.r.kind] = Mathf.Max(0, GameState.Bought[(int)q.r.kind] - 1);
                Queue.RemoveAt(j);
            }
            if (head) T = 0;
            Telemetry.Log("craft_cancel", "group", g);
        }

        public static void Tick(float dt)
        {
            if (Queue.Count == 0) { T = 0; return; }
            T += dt;
            var q = Queue[0];
            if (T < q.r.time) return;
            T = 0;
            Queue.RemoveAt(0);
            if (q.inner) return; // fed straight into the next step
            if (q.r.building) GameState.Stock[(int)q.r.kind] += q.r.amount;
            else { var en = Engineer.I; if (en) for (int k = 0; k < q.r.amount; k++) en.Add(q.r.item); }
            Telemetry.Log("craft_done", "recipe", q.r.name); SimCues.Fire(Cue.Craft);
        }

        public static float Progress => Queue.Count == 0 ? 0 : T / Queue[0].r.time;
    }

    // The quickbar: 10 slots, each holds an item id (Pack.cs: a building kind, a carried item, a clip, the gun) or -1.
    // Hover an item in the pack and press 1-0, or drag it onto a slot (C4 P2). A slot is a shortcut, not storage.
    public static class Quick
    {
        public static readonly int[] Slot = new int[10];
        // C4 P2: a non-building item in hand (ore, a part, clips, the gun); a building in hand is Builder.sel / on
        public static int HeldItem = Item.None;
        // C4 P3 (D3): how many of the held item the next tray click puts in (a pack click = that stack, right-click = half); 0 = one stack
        public static int HeldN;
        public static bool TrayPutSent; // C4 P3b: a tray click's Put is on its way; its result trims HeldN (kept on a fail)
        // fires when what is in hand changes (a building, an item, or -1): Coder 2's gun listens here
        public static event System.Action<int> HeldChanged;
        static int heldWas = Item.None;
        public static int InHand => Builder.I && Builder.I.on ? (int)Builder.I.sel : HeldItem;
        public static void TickHeld() { int h = InHand; if (h != heldWas) { heldWas = h; HeldChanged?.Invoke(h); } }
        public static bool Ok(int id) => id >= 0 && (!Item.IsBuilding(id) || InM1((BKind)id));
        // put a non-building item in hand (a building goes through the Builder)
        public static void Hold(int id, int n = 0)
        {
            if (Builder.I) Builder.I.on = false;
            HeldItem = id; Held2 = -1; HeldN = Mathf.Max(0, n);
            Telemetry.Log("hold", "item", Item.Name(id));
        }

        public static void Reset()
        {
            BKind[] d = { BKind.Belt, BKind.Inserter, BKind.Chest, BKind.Splitter, BKind.Drill, BKind.BigDrill, BKind.Assembler, BKind.Forge, BKind.Wall, BKind.Lab }; // v8: the wall takes the combo arm's slot (combos are off); 9F: the forge takes the rack's
            for (int i = 0; i < 10; i++) Slot[i] = (int)d[i];
            // C4 P1 (spec 10 v05): row 2, iso only, player-filled; starts with the first five buildings
            BKind[] d2 = { BKind.Belt, BKind.Inserter, BKind.Drill, BKind.Smelter, BKind.Chest };
            for (int i = 0; i < 10; i++) Row2[i] = i < d2.Length ? (int)d2[i] : -1;
            Held2 = -1; HeldItem = Item.None; HeldN = 0; TrayPutSent = false;
        }

        public static readonly int[] Row2 = new int[10];
        public static int Held2 = -1; // the row-2 slot whose item is in hand, -1 = none (row 1's highlight is off while set)

        public static void Set2(int i, BKind k)
        {
            if (!InM1(k)) return;
            for (int j = 0; j < 10; j++) if (Row2[j] == (int)k) Row2[j] = -1;
            Row2[i] = (int)k;
            Telemetry.Log("row2_set", "slot", (i + 1) % 10, "kind", k.ToString());
        }

        // a row-2 slot can go in the hand: unlocked or in stock (the smelter has no hand recipe in P1: only with stock)
        public static bool Pick2(int i)
        {
            int k = Row2[i]; if (k < 0 || !InM1((BKind)k)) return false;
            if ((BKind)k == BKind.Smelter && EngineCore.SmelterOn) return GameState.Stock[k] > 0; // the old loop: no hand recipe
            return Tech.Unlocked[k] || GameState.Stock[k] > 0;
        }

        public static void Clear2(int i)
        {
            if (Row2[i] < 0) return;
            Telemetry.Log("row2_clear", "slot", (i + 1) % 10, "kind", ((BKind)Row2[i]).ToString());
            Row2[i] = -1;
            if (Held2 == i) Held2 = -1;
        }

        // Spec 9F (locked, director 2026-12-02, card ui-hotbar-icons-m1): the Rack and the Combo arm are out of the hotbar and the
        // build menu in M1 (the Rack fed the burn card hand, gone; combos are parked). They come back with their feature.
        public static bool InM1(BKind k) => k != BKind.Rack && k != BKind.Arm;

        public static void Set(int i, BKind k) => Set(i, (int)k);
        public static void Set(int i, int id)
        {
            if (!Ok(id)) return;
            for (int j = 0; j < 10; j++) if (Slot[j] == id) Slot[j] = -1;
            Slot[i] = id;
            Telemetry.Log("quickbar_set", "slot", (i + 1) % 10, "kind", Item.Name(id));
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
        public static int Lines, HandMined, DrillMined; // DrillMined: M1 v2 C1-2 burner drills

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
            Log("session_start", "version", Application.version, "build", "graybox-v8.2-draft1", "screen", Screen.width + "x" + Screen.height, "editor", Application.isEditor);
            Application.quitting += () => { Log("session_end", "minutes", (UnityEngine.Time.realtimeSinceStartup - started) / 60f, "runs", GameState.Runs, "meltdowns", GameState.Meltdowns, "researched", Tech.Done.Count); w?.Close(); w = null; };
        }

        public static void Placed(BKind k, Vector2Int t, bool add)
        {
            placed[(int)k] += add ? 1 : -1;
            Log(add ? "place" : "remove", "kind", k.ToString(), "x", t.x, "y", t.y);
        }

        public static void Log(string ev, params object[] kv)
        {
            Tutorial.Tele(ev, kv); // the tutorial counts what the game logs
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
                "stage", sh ? sh.index + 1 : 0, "quota", sh ? sh.quota : 0, "shipped", sh ? sh.shipped : 0,
                "researched", Tech.Done.Count, "researching", Tech.Active != null ? Tech.Active.id : "", "embers", GameState.Embers, "affordable_tech", AffordableTech(), "craft_queue", Craft.Queue.Count,
                "engine_count", EngineCore.I ? EngineCore.I.Count : 0, "runs", GameState.Runs, "hand_mined", HandMined);
        }

        static int AffordableTech() { int n = 0; foreach (var t in Tech.Nodes) if (Tech.Available(t) && Tech.Affordable(t)) n++; return n; }
    }
}
