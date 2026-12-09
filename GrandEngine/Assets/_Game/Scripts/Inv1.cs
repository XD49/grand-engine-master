using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // INV-1 (Lead/director 12-09): the sack rule. Behind ring1_inv_slots (ships 0 = today's sack + pockets exactly; N = N slots).
    //   The sack has N slots. A slot holds one kind, up to its stack size; the stack comes from the item's group in
    //   Resources/Data/inv1_items.csv (raw 2, bar 5, belt 10, clip 5, small machine 1: knobs inv1_stack_<group>), anything not
    //   listed: an item stacks inv1_stack_other, a building is a big machine (home stock, no slot). Worn (pick, pistol): no slot.
    //   Everything the player holds counts: carry, building stock in hand (belts, small machines), clips. No room: "Sack full".
    //   Hand or bench (director 12-09, revised): a recipe flagged hand in the csv (recipe:<id>,hand: pick, campfire, clip, the bench
    //   itself) is made anywhere from the sack only; every other ring 1 recipe needs a standing work bench (Inv1Bench.cs) within
    //   inv1_bench_m, and draws from the sack plus chests within inv1_bench_chest_m of that bench. Away: greyed, "Needs a bench".
    //   Big machines (group big: smelter, turret, any building not listed) never enter the sack. The craft lands on a sledge within
    //   inv1_sledge_m of the bench (a machine takes inv1_sledge_big slots), else in the home stock if the bench stands in the home
    //   build circle, else it is refused ("Needs the sledge"). A machine on a sledge within inv1_sledge_m of you can be placed
    //   where today's rules allow (FieldRule: home only). The sledge: inv1_sledge_slots of the same stacks.
    //   The data stays where it was (Engineer.carry, GameState.Stock, Fight.Clips): the slots are counted from it, so saves and
    //   every old reader keep working; old saves past the limit keep their items, nothing more goes in until under.
    //   One door for other jobs (GATHER-1): Inv1.Room / Inv1.Fits / Inv1.Give.
    public static class Inv1
    {
        public static bool On => Ring1.On && (Knobs.GetI("ring1_inv_slots", 0) > 0 || Start1.On); // START-1b: the zero start turns the slots on (it has no start stock to eat them)
        public static int Slots => Mathf.Max(1, Knobs.GetI("ring1_inv_slots", 0) > 0 ? Knobs.GetI("ring1_inv_slots", 0) : Knobs.GetI("ring1_zero_inv_slots", 10));
        public static int SledgeSlots => Mathf.Max(1, Knobs.GetI("inv1_sledge_slots", 20));
        public static float BenchM => Knobs.Get("inv1_bench_m", 4f);
        public static float ChestM => Knobs.Get("inv1_bench_chest_m", 4f);
        public static float SledgeM => Knobs.Get("inv1_sledge_m", 4f);
        public static int SledgeBig => Mathf.Max(1, Knobs.GetI("inv1_sledge_big", 4));
        public const string Full = "Sack full", NeedsBench = "Needs a bench", NeedsSledge = "Needs the sledge";

        public enum Group { Other, Raw, Bar, Belt, Clip, Small, Worn, Big }

        // ---- the item list (Resources/Data/inv1_items.csv) ----
        static Dictionary<int, Group> groups; static HashSet<string> hand;
        public static void Reload() { groups = null; hand = null; }
        static void Load()
        {
            if (groups != null) return;
            groups = new Dictionary<int, Group>(); hand = new HashSet<string>();
            var ta = Resources.Load<TextAsset>("Data/inv1_items");
            if (!ta) return;
            foreach (var raw in ta.text.Split('\n'))
            {
                var line = raw.Trim(); if (line.Length == 0 || line.StartsWith("name,")) continue;
                var f = line.Split(','); if (f.Length < 2) continue;
                string name = f[0].Trim(), g = f[1].Trim().ToLowerInvariant();
                if (name.StartsWith("recipe:")) { if (g == "hand") hand.Add(name.Substring(7)); continue; }
                if (!System.Enum.TryParse(g, true, out Group grp)) continue;
                if (name == "Gun") groups[Item.Gun] = grp;
                else if (name == "Clip") { groups[Item.Clip] = grp; groups[Item.Of(OreType.Clip)] = grp; }
                else if (System.Enum.TryParse(name, false, out BKind k) && (int)k < GameState.Kinds) groups[(int)k] = grp;
                else if (System.Enum.TryParse(name, false, out OreType t)) groups[Item.Of(t)] = grp; // an item that does not exist yet (wood) is skipped
            }
        }
        public static Group GroupOf(int id)
        {
            Load();
            if (groups.TryGetValue(id, out var g)) return g;
            if (Item.IsOre(id) && Ore.IsBuild(Item.OreOf(id))) return GroupOf((int)Ore.KindOf(Item.OreOf(id))); // a building item = its building
            if (Item.IsBuilding(id)) return Group.Big;
            if (id == Item.Charge) return Group.Worn; // charges are not in ring 1 (Lead): no slot
            return Group.Other;
        }
        public static bool IsHand(Craft.Recipe r) { Load(); return r != null && hand.Contains(r.id); }
        // the stack size of a slot; 0 = takes no slot (worn on the body, or a big machine)
        public static bool IsHand(string id) { Load(); return hand.Contains(id); }
        // PLAY3-4 (Coder 3 proposal, Lead's start): ring1_stacks_v2 1 = the bigger stacks (inv1_stack_<group>_v2: raw 10, bar 20,
        // belt 20, clip 5, small 1, other 10), so 10 slots carry a real load; 0 = the INV-1 sizes exactly
        static string SK(string g) => Knobs.Get("ring1_stacks_v2", 0f) > 0.5f ? "inv1_stack_" + g + "_v2" : "inv1_stack_" + g;
        public static int Stack(int id)
        {
            switch (GroupOf(id))
            {
                case Group.Raw: return Mathf.Max(1, Knobs.GetI(SK("raw"), 2));
                case Group.Bar: return Mathf.Max(1, Knobs.GetI(SK("bar"), 5));
                case Group.Belt: return Mathf.Max(1, Knobs.GetI(SK("belt"), 10));
                case Group.Clip: return Mathf.Max(1, Knobs.GetI(SK("clip"), 5));
                case Group.Small: return Mathf.Max(1, Knobs.GetI(SK("small"), 1));
                case Group.Other: return Mathf.Max(1, Knobs.GetI(SK("other"), 5));
                default: return 0;
            }
        }
        public static int IdOf(OreType t) => Ore.IsBuild(t) ? (int)Ore.KindOf(t) : t == OreType.Clip ? Item.Clip : Item.Of(t);
        public static bool InSlots(int id) => Stack(id) > 0;
        public static bool IsBig(BKind k) => GroupOf((int)k) == Group.Big;

        // ---- counting ----
        static int SlotsFor(int n, int size) => n <= 0 ? 0 : (n + size - 1) / size;
        // how many of id the player holds (a clip: the gun's clips + any carried clip item)
        public static int Held(int id, Engineer en)
        {
            if (Item.IsBuilding(id)) return GameState.Stock[id];
            if (id == Item.Clip) return Fight.Clips + (en ? en.CountOf(OreType.Clip) : 0);
            if (Item.IsOre(id)) return en ? en.CountOf(Item.OreOf(id)) : 0;
            return 0;
        }
        static readonly int[] oreN = new int[Ore.All.Length];
        // slots in use; `plus` = items this command has taken so far (not yet in the carry)
        public static int SlotsUsed(Engineer en, List<OreType> plus = null)
        {
            int s = 0;
            for (int i = 0; i < GameState.Kinds; i++) if (GameState.Stock[i] > 0 && InSlots(i)) s += SlotsFor(GameState.Stock[i], Stack(i));
            System.Array.Clear(oreN, 0, oreN.Length);
            if (en) foreach (var t in en.carry) oreN[(int)t]++;
            if (plus != null) foreach (var t in plus) oreN[(int)t]++;
            s += SlotsFor(Fight.Clips + oreN[(int)OreType.Clip], Stack(Item.Clip));
            foreach (var t in Ore.All) if (t != OreType.Clip && !Ore.IsBuild(t) && InSlots(Item.Of(t))) s += SlotsFor(oreN[(int)t], Stack(Item.Of(t)));
            return s;
        }
        public static int SlotsUsed() => SlotsUsed(Engineer.I);
        public static int FreeSlots(Engineer en) => Mathf.Max(0, Slots - SlotsUsed(en));
        // how many more of id fit; `extra` more of id and `plus` (any items) already promised in this command
        public static int Room(int id, Engineer en, int extra = 0, List<OreType> plus = null)
        {
            int size = Stack(id);
            if (size <= 0) return 1 << 20; // worn or home stock: no slot
            int inPlus = 0; if (plus != null) foreach (var u in plus) if (IdOf(u) == id) inPlus++;
            int cur = Held(id, en) + inPlus, have = cur + extra;
            int used = SlotsUsed(en, plus) - SlotsFor(cur, size) + SlotsFor(have, size);
            int partial = have % size == 0 ? 0 : size - have % size;
            return Mathf.Max(0, partial + Mathf.Max(0, Slots - used) * size);
        }
        public static int Room(OreType t, Engineer en, int extra = 0, List<OreType> plus = null) => Room(IdOf(t), en, extra, plus);
        public static int Room(BKind k, Engineer en) => Room((int)k, en);
        public static bool Fits(OreType t, int n, Engineer en) => !On || Room(t, en) >= n;
        public static bool Fits(BKind k, int n, Engineer en) => !On || Room((int)k, en) >= n;
        public static bool FullNow(Engineer en) => On && SlotsUsed(en) >= Slots;

        // put t in the sack, or (no room) leave it at the player's feet; a building item lands in stock. True = in the sack.
        public static bool Give(Engineer en, OreType t)
        {
            if (!en) return false;
            // play 12-09 (a picked-up drill gave SACK 24/10): with the slots off, the old sack cap holds too
            bool fits = On ? Room(t, en) > 0 : !(Sack.On && Sack.IsSackOre(t) && Sack.Count(en) >= Sack.Cap);
            if (fits) { en.Add(t); return true; }
            Spill.MakeAt(en.transform.position, t, 1);
            Telemetry.Log("inv1_spill", "item", t.ToString());
            return false;
        }

        // ---- the bench: a standing work bench near you, and chests near it ----
        static float Flat2(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.sqrMagnitude; }
        public static Bench BenchAt(Engineer en) => en ? Bench.Near(en.transform.position, BenchM) : null;
        public static bool AtBench(Engineer en) => BenchAt(en) != null;
        // null = the recipe can be made here; else why not (greyed in the window): no bench, or a big machine with nowhere to go
        public static string BenchWhy(Craft.Recipe r, Engineer en)
        {
            if (r == null) return null;
            if (!On) return Start1.On && !IsHand(r) && !AtBench(en) ? NeedsBench : null; // START-1: the bench gate without the slots
            if (!IsHand(r) && !AtBench(en)) return NeedsBench;
            if (r.building && IsBig(r.kind) && SledFor(en) == null && !BenchAtHome(en)) return NeedsSledge;
            return null;
        }
        static readonly List<Chest> near = new List<Chest>();
        // chests that feed a recipe: those within inv1_bench_chest_m of the bench you stand at (a hand recipe: none, the sack only)
        public static List<Chest> BenchChests(Engineer en, Craft.Recipe r = null)
        {
            near.Clear();
            if (!On || (r != null && IsHand(r))) return near;
            var at = BenchAt(en); if (at == null) return near;
            float m2 = ChestM * ChestM;
            foreach (var c in Chest.All) if (c != null && c.Alive && !c.wrecked && Flat2(c.Centre, at.Centre) <= m2) near.Add(c);
            return near;
        }
        // take one t for a craft: the sack first, then a chest by the bench; where it came from (null = the sack) for a refund
        public static bool TakeForCraft(Engineer en, OreType t, Craft.Recipe r, out Chest from)
        {
            from = null;
            if (en && en.Take(t, 1)) return true;
            if (SledRoute.TakeFromHooked(en, t)) return true; // SLED-2 B: then the sledge you pull (refunds go back through SledRoute)
            foreach (var c in BenchChests(en, r)) { int i = c.items.LastIndexOf(t); if (i >= 0) { c.TakeAt(i); from = c; return true; } }
            return false;
        }

        // ---- big machines: onto a sledge by the bench, else the home stock (a bench at home) ----
        public static bool BenchAtHome(Engineer en) { var at = BenchAt(en); return at != null && FieldRule.AtHome(at.origin, 1); }
        public static bool BigRoom(Sledge.Sled s) => Sledge.Used(s) + SledgeBig <= SledgeSlots;
        // INV-1b: big machines queued to land on s (their room is taken: a second craft at a field bench is refused, not sent home)
        public static int Reserved(Sledge.Sled s) { int n = 0; foreach (var q in Craft.Queue) if (q.sled == s && !q.inner) n += q.r.amount; return n; }
        static Sledge.Sled SledNear(Vector3 p, bool needRoom)
        {
            float m2 = SledgeM * SledgeM;
            foreach (var s in Sledge.All) if (Flat2(s.pos, p) <= m2 && (!needRoom || Sledge.Used(s) + (Reserved(s) + 1) * SledgeBig <= SledgeSlots)) return s;
            return null;
        }
        // the sledge a big machine made at your bench goes onto (null: none with room)
        public static Sledge.Sled SledFor(Engineer en) { var at = BenchAt(en); return at == null ? null : SledNear(at.Centre, true); }
        // a big machine finished: onto its sledge if that is still there with room, else the home stock
        public static void Land(BKind k, int n, Sledge.Sled s)
        {
            for (int i = 0; i < n; i++)
            {
                if (On && s != null && Sledge.All.Contains(s) && BigRoom(s)) { s.load.Add(Ore.OfKind(k)); Sledge.Version++; }
                else GameState.Stock[(int)k]++;
            }
        }
        // machines of kind k on a sledge within inv1_sledge_m of p (they can be placed from there)
        public static int OnSledge(BKind k, Vector3 p)
        {
            if (!On && !SledRoute.On) return 0;
            int n = 0; var t = Ore.OfKind(k);
            foreach (var s in Sledge.All) if (SledRoute.BuildsFrom(s, p, SledgeM)) foreach (var u in s.load) if (u == t) n++;
            return n;
        }
        public static int OnSledgeNear(BKind k) => Engineer.I ? OnSledge(k, Engineer.I.transform.position) : 0; // the build bar count
        // placing a building uses one: the home stock first, else a machine off a sledge near p
        public static void UseBuilt(BKind k, Vector3 p)
        {
            if (GameState.Stock[(int)k] > 0 || (!On && !SledRoute.On)) { GameState.Stock[(int)k]--; return; }
            var t = Ore.OfKind(k);
            foreach (var s in Sledge.All) if (SledRoute.BuildsFrom(s, p, SledgeM)) { int i = s.load.LastIndexOf(t); if (i >= 0) { s.load.RemoveAt(i); Sledge.Version++; return; } } // SLED-2 C: the sledge you pull too
            GameState.Stock[(int)k]--; // (the check said there was one)
        }

        // the clip (Fight.QueueClip, its own path): a bench unless recipe:clip is "hand", and room for one more clip (queued ones count)
        public static string ClipWhy(Engineer en)
        {
            if (!On) return null;
            if (!IsHand("clip") && !AtBench(en)) return NeedsBench;
            return Room(Item.Clip, en, Fight.ClipQueue) < 1 ? Full : null;
        }

        // the bench's wood (ring1_bench_wood) once wood exists (GATHER-1); until then the bench is scrap only
        public static Craft.Recipe[] Patch(Craft.Recipe[] rs)
        {
            int w = Knobs.GetI("ring1_bench_wood", 2);
            if (w <= 0 || !(Knobs.GetI("ring1_gather_on", 0) == 1 || Knobs.GetI("ring1_start_zero", 0) == 1 || Start1.On) || !System.Enum.TryParse("Wood", false, out OreType wood)) return rs; // GATHER-1: wood only once it can be gathered
            foreach (var r in rs) if (r.id == "bench_r1") { var l = new List<OreType>(r.ins); for (int i = 0; i < w; i++) l.Add(wood); r.ins = l.ToArray(); }
            int pw = Knobs.GetI("ring1_pick_wood", 2); // GATHER-1: the pick is 3 scrap + this many wood once wood can be gathered
            foreach (var r in rs) if (r.id == "pick") { var l = new List<OreType>(r.ins); for (int i = 0; i < pw; i++) l.Add(wood); r.ins = l.ToArray(); }
            return rs;
        }

        // INV-1's recipe rows (recipes.csv): off without the knob
        public static bool RowOff(Craft.Recipe r) => !On && !Start1.On && r != null && (r.id == "drill_r1" || r.id == "belt_r1" || r.id == "bench_r1");

        // picking a building back up: a small machine or a belt needs a slot (a big machine goes back to the home stock, as today)
        public static string PickUpWhy(Building b, Engineer en)
        {
            if (!On || b == null || b.wrecked) return null;
            var t = b is FieldMast ? OreType.FieldMast : b is Campfire ? OreType.Campfire : b is FieldBurner ? OreType.FieldBurner : b is Bench ? OreType.Bench : (OreType?)null;
            return (t.HasValue ? Room(t.Value, en) : Room((int)b.kind, en)) < 1 ? Full : null;
        }

    }
}
