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
        // C1-5: picking another research parks this one: its done units, and the units whose packs were already eaten (prepaid:
        // they run again without eating), so switching never loses packs. Resuming picks it up where it stopped.
        public struct Parked { public int done, prepaid; }
        public static readonly Dictionary<string, Parked> Paused = new Dictionary<string, Parked>();
        public static int Prepaid;
        public static bool ScreenAsked; // a research finished: the view opens the research screen and clears this
        public static float PausedProgress(Node n) => Paused.TryGetValue(n.id, out var p) ? (float)p.done / Units(n) : 0f;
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
        public static void UnitsLost(int n) { if (n > 0 && Active != null) UnitsStarted = Mathf.Max(UnitsDone + Prepaid, UnitsStarted - n); }
        // C1-5: no "Better X" research any more, so belts, arms and drills run at their knob speeds from the start (1 = as tuned)
        public static float BeltMult = 1f, InserterMult = 1f, ArmMult = 1f, DrillMult = 1f;

        // The effects live here; names, places, costs and times come from Resources/Data/techs.csv (see Pacing).
        static Node[] nodes;
        public static Node[] Nodes => nodes ?? (nodes = Pacing.LoadTechs(Builtin));
        public static void ReloadNodes() => nodes = null;
        // M1 v2 C1-5: the technologies (six since PF-7: First guns is gone, clips need no research). Each one opens its recipes.csv rows (Unlocks.Refresh); names, costs and times
        // come from techs.csv. The old Engine-loop nodes are gone with their rows.
        static readonly Node[] Builtin =
        {
            new Node { id = "fitter", name = "Fitter", desc = "Unlocks the Fitter.", req = new string[0], col = 0, row = 0, apply = Unlocks.Refresh },
            new Node { id = "turret", name = "Gun turret", desc = "Unlocks the gun turret.", req = new string[0], col = 0, row = 1, apply = Unlocks.Refresh },
            new Node { id = "wall", name = "Stone wall", desc = "Unlocks the stone wall.", req = new string[0], col = 0, row = 2, apply = Unlocks.Refresh },
            new Node { id = "logistics", name = "Logistics", desc = "Unlocks the underground belt and the splitter.", req = new string[0], col = 1, row = 0, apply = Unlocks.Refresh },
            new Node { id = "heatdrill", name = "Heat drill", desc = "Unlocks the heat drill.", req = new string[0], col = 1, row = 1, apply = Unlocks.Refresh },
            new Node { id = "fastarm", name = "Fast arm", desc = "Unlocks the fast arm.", req = new string[0], col = 1, row = 2, apply = Unlocks.Refresh },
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
        // PF-4 item 9: the tree can be read from the start; starting or queueing research waits for the first Lab (the study pack unlock)
        public static bool NoLabYet => !Unlocks.HasFree("studypack");
        public const string NoLabText = "Build a Lab to start research";
        // Click: start it now if you can, otherwise put it in the queue. Returns 1 started, 2 queued, 0 nothing.
        public static int Click(Node n)
        {
            if (Queue.Contains(n)) { Dequeue(n); return 0; }
            if (Available(n) && Affordable(n)) return Research(n) ? 1 : 0; // C1-5: while another runs, it switches (that one is parked)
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
            bool resume = Paused.TryGetValue(n.id, out var back);
            if (!resume && !Affordable(n)) { Telemetry.Log("research_denied", "id", n.id, "cost", CostText(n, true), "embers_needed", EmberCost(n), "embers", GameState.Embers); return false; }
            if (Active != null) Park();
            if (!resume) GameState.Embers -= EmberCost(n);
            Paused.Remove(n.id);
            Active = n; UnitsStarted = UnitsDone = resume ? back.done : 0; Prepaid = resume ? back.prepaid : 0;
            Telemetry.Log("research_start", "id", n.id, "cost", CostText(n, false), "embers", EmberCost(n), "units", Units(n), "unit_s", UnitTime(n), "labs", Lab.Working);
            return true;
        }

        // the running research steps aside: units in the labs stop (their packs stay paid), nothing is lost
        static void Park()
        {
            var a = Active;
            Paused[a.id] = new Parked { done = UnitsDone, prepaid = UnitsStarted - UnitsDone + Prepaid };
            foreach (var l in Lab.All) if (l != null) l.units.Clear();
            Telemetry.Log("research_park", "id", a.id, "done", UnitsDone, "prepaid", UnitsStarted - UnitsDone + Prepaid);
            Active = null; UnitsStarted = UnitsDone = Prepaid = 0;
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
                while (l.units.Count < UnitsPerLab && UnitsStarted < total && (Prepaid > 0 || l.HasKeysFor(Active, UnitsStarted)))
                {
                    if (Prepaid > 0) Prepaid--; else l.EatKeysFor(Active, UnitsStarted);
                    UnitsStarted++; l.units.Add(0f);
                }
                float sp = l.Speed; // C1-4 review: at the heat share
                for (int i = l.units.Count - 1; i >= 0; i--) { l.units[i] += dt * sp; if (l.units[i] >= ut) { l.units.RemoveAt(i); UnitsDone++; } }
            }
            if (UnitsDone < total) return null;
            var n = Active; Active = null; UnitsStarted = UnitsDone = Prepaid = 0;
            foreach (var l in Lab.All) if (l != null) l.units.Clear();
            Done.Add(n.id);
            n.apply();
            Telemetry.Log("research", "id", n.id, "embers", EmberCost(n), "researched", Done.Count);
            ScreenAsked = true; // C1-5 review: a finished research always pulls you to the research screen (the view opens it)
            // C1-5 review: Fight.OnResearch (the old tier-1/tier-2 pry bar and "TIER 1 COMPLETE") is off in the new game; its code stays
            // in Fight.cs for Coder 2 to decide in C2-B (it counted techs.csv columns 0-2, so the seven would earn a pry bar).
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
            var r = Craft.For(k); // C1-5: the recipe row says what opens it (a free unlock with its count, or a research)
            return r != null ? Unlocks.Why(r.unlock) : "Locked";
        }

        public static void Reset()
        {
            Done.Clear(); Active = null; UnitsStarted = UnitsDone = Prepaid = 0; Queue.Clear(); Paused.Clear(); ScreenAsked = false;
            Unlocks.Reset(); // M1 v2 C1-5: the "start" rows of recipes.csv (smelter, burner drill, burner arm, belt, gear, chest)
            UnitsPerLab = 1;
            SocketCap = 2; ArmMult = BeltMult = InserterMult = DrillMult = 1f;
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
            public System.Func<bool> on; public string id = "", unlock = "start"; // C1-5: the recipes.csv row and its unlock
            public BKind[] bins; public System.Func<bool> binsOn; // M1 v2 C1-2: buildings it eats from stock (not made on the way)
            public BKind[] Bins => bins != null && (binsOn == null || binsOn()) ? bins : null;
            public bool On => on == null || on();
        }

        const OreType Fe = OreType.Iron, Cu = OreType.Copper, Au = OreType.Aurite, FeB = OreType.IronBar, CuB = OreType.CopperBar, AuC = OreType.AuriteCut, G = OreType.Gear, Ci = OreType.Circuit, Le = OreType.Lens, Pl = OreType.Plug;

        // M1 v2 C1-5: every hand recipe comes from Resources/Data/recipes.csv (Unlocks.Load), with the unlock that opens it.
        static Recipe[] parts, builds;
        public static Recipe[] Parts => parts ?? (parts = Inv1.Patch(Unlocks.Load(false))); // INV-1: the bench's wood
        public static Recipe[] Builds => builds ?? (builds = Unlocks.Load(true));
        public static void Reload() { parts = builds = null; Hud.ClearMakeCache(); Assembler.Reload(); } // PF-7 item 4: no cache keeps the old recipe objects
        static int[] Stock() => (int[])GameState.Stock.Clone(); // PF-2: the planner works on a copy (an eaten building can be made on the way)
        // W2 F5: a building with a ring 1 row (unlock "ring1") uses that row under ring 1 and the plain row without it
        public static Recipe For(BKind k)
        {
            Recipe plain = null;
            foreach (var r in Builds) if (r.kind == k && !Inv1.RowOff(r)) { if (r.unlock != "ring1") { if (plain == null) plain = r; } else if (Ring1.On) return r; } // INV-1: drill_r1 / belt_r1 only under ring1_inv_slots
            return plain;
        }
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
        public class Job { public Recipe r; public bool inner; public int group; public List<OreType> taken, surplus; public BKind[] bins; public List<BKind> spareB; public Sledge.Sled sled; public List<OreType> outs; } // outs: SLED-2, what a finished craft still has to hand out (it waits in the maker) // surplus: C1-5 review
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
            // PF-2: the buildings it eats (the `eats` column: the burner drill eats a stone smelter), counted from stock
            var bins = r.Bins; var seenK = new List<BKind>();
            if (bins != null) foreach (var k in bins)
            {
                if (seenK.Contains(k)) continue; seenK.Add(k);
                int n = 0; foreach (var u in bins) if (u == k) n++;
                if (sb.Length > 0) sb.Append(" + ");
                sb.Append($"{n} {GameState.BNames[(int)k].Replace(" x2", "").ToLower()}");
                if (have) sb.Append($" ({GameState.Stock[(int)k]})");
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

        static int[] Inventory(Recipe r = null)
        {
            var inv = new int[Ore.All.Length]; var en = Engineer.I;
            if (en) foreach (var t in en.carry) inv[(int)t]++;
            if (SledRoute.On && SledRoute.Hooked(en) is Sledge.Sled hs) foreach (var t in hs.load) inv[(int)t]++; // SLED-2 B: then the sledge you pull
            if (Inv1.On) foreach (var c in Inv1.BenchChests(en, r)) foreach (var t in c.items) inv[(int)t]++; // INV-1: chests by your bench (a hand recipe: the sack only)
            return inv;
        }

        // Depth-first: make what's missing from parts you can make by hand.
        // PF-2: an eaten building (the `eats` column: a burner drill eats a stone smelter) missing from stock is planned
        // first from its own recipe, as Factorio crafts through; stock is the planner's copy of GameState.Stock.
        static bool Plan(Recipe r, int[] inv, int[] stock, List<Recipe> plan, int depth)
        {
            if (r == null || !r.On || depth > 6) return false;
            var bins = r.Bins;
            if (bins != null)
            {
                var seenK = new List<BKind>();
                foreach (var k in bins)
                {
                    if (seenK.Contains(k)) continue; seenK.Add(k);
                    int need = 0; foreach (var u in bins) if (u == k) need++;
                    while (stock[(int)k] < need)
                    {
                        var sub = For(k);
                        if (sub == null || sub == r || !Plan(sub, inv, stock, plan, depth + 1)) return false;
                        stock[(int)k] += sub.amount;
                    }
                    stock[(int)k] -= need;
                }
            }
            var seen = new List<OreType>();
            foreach (var t in r.ins)
            {
                if (seen.Contains(t)) continue; seen.Add(t);
                int n = 0; foreach (var u in r.ins) if (u == t) n++;
                while (inv[(int)t] < n)
                {
                    var sub = ForItem(t);
                    if (!Plan(sub, inv, stock, plan, depth + 1)) return false;
                    inv[(int)t] += sub.amount;
                }
                inv[(int)t] -= n;
            }
            plan.Add(r);
            return true;
        }

        // START-1b: you hold what it takes (missing parts made on the way); where you stand is not asked (the bench, the sledge)
        public static bool HasStuff(Recipe r) => Engineer.I && r != null && Plan(r, Inventory(r), Stock(), new List<Recipe>(), 0);
        public static bool CanMake(Recipe r) => Engineer.I && Inv1.BenchWhy(r, Engineer.I) == null && Plan(r, Inventory(r), Stock(), new List<Recipe>(), 0);
        // How many steps a click would queue (1 = you have everything)
        public static int Steps(Recipe r) { var p = new List<Recipe>(); return Engineer.I && Inv1.BenchWhy(r, Engineer.I) == null && Plan(r, Inventory(r), Stock(), p, 0) ? p.Count : 0; }
        // C4 P1: how many times the recipe can be made now from what you carry (missing parts made on the way), up to cap
        public static int CountCanMake(Recipe r, int cap)
        {
            if (!Engineer.I || r == null || Inv1.BenchWhy(r, Engineer.I) != null) return 0; // INV-1: no bench (or nowhere for a big machine)
            var inv = Inventory(r); var st = Stock(); var p = new List<Recipe>(); int n = 0;
            while (n < cap) { p.Clear(); if (!Plan(r, inv, st, p, 0)) break; n++; }
            return n;
        }

        public static bool Add(Recipe r)
        {
            var inv = Inventory(r); var start = (int[])inv.Clone(); var plan = new List<Recipe>(); var st = Stock();
            if (!Engineer.I || !Plan(r, inv, st, plan, 0)) { Telemetry.Log("craft_denied", "recipe", r.name, "on", r.On); return false; }
            if (Inv1.BenchWhy(r, Engineer.I) is string away) { Telemetry.Log("craft_denied", "recipe", r.name, "why", away); Denied = away; return false; } // INV-1
            var en = Engineer.I; var taken = new List<OreType>();
            List<(OreType t, Chest c)> fromChest = null; // INV-1: what came out of a chest by the bench (put back on a refusal)
            // net use = start - end (inner outputs were added to inv and used again)
            for (int i = 0; i < start.Length; i++)
            {
                int use = start[i] - inv[i];
                if (i == (int)r.item && !r.building) use += 0; // the final output isn't in inv
                for (int k = 0; k < use; k++)
                {
                    if (!Inv1.On) { if (!en.Take((OreType)i, 1)) SledRoute.TakeFromHooked(en, (OreType)i); }
                    else if (Inv1.TakeForCraft(en, (OreType)i, r, out var ch) && ch != null) { (fromChest ??= new List<(OreType, Chest)>()).Add(((OreType)i, ch)); continue; } // a chest's item is not refunded to the sack on a cancel
                    taken.Add((OreType)i);
                }
            }
            // INV-1: no room for what it makes: refused, everything goes back where it was ("Sack full"); big machines: a sledge or the home stock (BenchWhy)
            if (Inv1.On && !SledRoute.On && (r.building ? !Inv1.Fits(r.kind, r.amount, en) : !Inv1.Fits(r.item, r.amount, en))) // SLED-2: no refusal, it routes or waits in the maker
            {
                foreach (var t in taken) en.Add(t);
                if (fromChest != null) foreach (var (t, c) in fromChest) c.Take(t, c.origin);
                Telemetry.Log("craft_denied", "recipe", r.name, "why", Inv1.Full); Denied = Inv1.Full; return false;
            }
            // C1-5 review: what inner steps make beyond what the next step uses (4 wire for a plate that needs 3) lands with the result
            var surplus = new List<OreType>();
            for (int i = 0; i < start.Length; i++) for (int k = inv[i] - start[i]; k > 0; k--) surplus.Add((OreType)i);
            // eaten buildings taken from stock now (given back on a cancel); ones made on the way are inner steps, not taken
            List<BKind> takenB = null;
            for (int i = 0; i < st.Length; i++) for (int k = GameState.Stock[i] - st[i]; k > 0; k--) { (takenB ??= new List<BKind>()).Add((BKind)i); GameState.Stock[i]--; }
            var bins = takenB?.ToArray();
            // PF-2 review: spare buildings an inner step made (5 belts from three crafts of 2 = 1 spare) go to stock when the chain ends
            List<BKind> spareB = null;
            for (int i = 0; i < st.Length; i++) for (int k = st[i] - GameState.Stock[i]; k > 0; k--) (spareB ??= new List<BKind>()).Add((BKind)i);
            int g = ++nextGroup;
            for (int i = 0; i < plan.Count; i++)
                Queue.Add(new Job { r = plan[i], inner = i < plan.Count - 1, group = g, taken = i == plan.Count - 1 ? taken : null, surplus = i == plan.Count - 1 ? surplus : null, bins = i == plan.Count - 1 ? bins : null, spareB = i == plan.Count - 1 ? spareB : null, sled = i == plan.Count - 1 && Inv1.On && r.building && Inv1.IsBig(r.kind) ? Inv1.SledFor(en) : null });
            if (r.building) GameState.Bought[(int)r.kind]++;
            Telemetry.Log("craft_queue", "recipe", r.name, "steps", plan.Count, "queue", Queue.Count);
            return true;
        }
        public static bool Add(BKind k) => Add(For(k));
        public static string Denied; // INV-1: why the last Add said no ("Needs a bench", "Needs the sledge", "Sack full"), for the flash

        // Cancelling any step cancels its whole chain and gives the parts back.
        public static void Cancel(int i)
        {
            if (i < 0 || i >= Queue.Count) return;
            int g = Queue[i].group; bool head = false;
            foreach (var q0 in Queue) if (q0.group == g && q0.outs != null) return; // SLED-2: made already, waiting for room: nothing to cancel
            var en = Engineer.I;
            for (int j = Queue.Count - 1; j >= 0; j--)
            {
                var q = Queue[j]; if (q.group != g) continue;
                if (j == 0) head = true;
                if (q.taken != null && en) foreach (var t in q.taken) if (!SledRoute.On || !SledRoute.Give(en, t)) Inv1.Give(en, t); // INV-1: what does not fit drops at your feet (knob off: en.Add); SLED-2: routed first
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
            if (!q.inner && SledRoute.On && !(q.r.building && Inv1.On && Inv1.IsBig(q.r.kind))) // SLED-2 A: sack, hooked sledge, nearest chest, else it waits here
            {
                q.outs ??= SledRoute.Outs(q);
                while (q.outs.Count > 0 && SledRoute.Give(Engineer.I, q.outs[0])) q.outs.RemoveAt(0);
                if (q.outs.Count > 0) { T = q.r.time; return; }
                T = 0; Queue.RemoveAt(0);
                if (q.spareB != null) foreach (var k in q.spareB) GameState.Stock[(int)k]++;
                Telemetry.Log("craft_done", "recipe", q.r.name); SimCues.Fire(Cue.Craft);
                return;
            }
            T = 0;
            Queue.RemoveAt(0);
            if (q.inner) return; // fed straight into the next step
            if (q.r.building && Inv1.On && Inv1.IsBig(q.r.kind)) Inv1.Land(q.r.kind, q.r.amount, SledRoute.On && SledRoute.SledFits(SledRoute.Hooked(Engineer.I), Ore.OfKind(q.r.kind)) ? SledRoute.Hooked(Engineer.I) : q.sled); // SLED-2: the sledge you pull first // INV-1: onto the sledge by the bench, else home stock
            else if (q.r.building) GameState.Stock[(int)q.r.kind] += q.r.amount;
            else { var en = Engineer.I; if (en) for (int k = 0; k < q.r.amount; k++) en.Add(q.r.item); }
            if (q.surplus != null && Engineer.I) foreach (var t in q.surplus) Engineer.I.Add(t);
            if (q.spareB != null) foreach (var k in q.spareB) GameState.Stock[(int)k]++; // PF-2 review
            Telemetry.Log("craft_done", "recipe", q.r.name); SimCues.Fire(Cue.Craft);
        }

        public static float Progress => Queue.Count == 0 ? 0 : T / Queue[0].r.time;
        public static bool Waiting => Queue.Count > 0 && Queue[0].outs != null; // SLED-2: the head craft is made but has nowhere to go (sack, sledge, chests all full)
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
            Held2 = -1; HeldItem = Item.None; HeldN = 0;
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
