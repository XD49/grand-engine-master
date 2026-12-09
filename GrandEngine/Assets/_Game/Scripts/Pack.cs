using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // C4 P2 (spec C4 §1-2): one id space for what the pack and the hotbar hold.
    //   0..Kinds-1  a building (the BKind value, so the old quickbar ints still work)
    //   100 + ore   a carried item (ore, bar, part, key)
    //   200 clip, 201 gun, 202 charge
    // Coder 2's gun plugs in with Pack.AddStacks (its stack in the pack), Item.Verbs[Item.Gun] (its held-item keys) and
    // Quick.HeldChanged (what is in hand changed). Nothing here knows how the gun works.
    public static class Item
    {
        public const int None = -1, OreBase = 100, Clip = 200, Gun = 201, Charge = 202;
        public static int Of(BKind k) => (int)k;
        public static int Of(OreType t) => OreBase + (int)t;
        public static bool IsBuilding(int id) => id >= 0 && id < GameState.Kinds;
        public static bool IsOre(int id) => id >= OreBase && id < OreBase + Ore.All.Length;
        public static OreType OreOf(int id) => (OreType)(id - OreBase);

        // the held-item line's keys and verbs; buildings have theirs here, the gun's come from Coder 2
        public static readonly Dictionary<int, string[]> Verbs = new Dictionary<int, string[]>();
        static readonly string[] BuildVerbs = { "LMB", "Place", "RMB hold", "Remove", "R", "Rotate" };
        public static string[] VerbsFor(int id) => Verbs.TryGetValue(id, out var v) ? v : IsBuilding(id) ? BuildVerbs : null;

        public static readonly Dictionary<int, string> Names = new Dictionary<int, string>(); // Coder 2 may name the gun
        public static string Name(int id)
        {
            if (Names.TryGetValue(id, out var n)) return n;
            if (IsBuilding(id)) return GameState.BNames[id].Replace(" x2", "");
            if (IsOre(id)) return Ore.Name(OreOf(id));
            return id == Clip ? "Clip" : id == Gun ? "Gun" : id == Charge ? "Charge" : "";
        }

        // how many you have: a building's stock, what you carry, clips; anything else from the plugged stacks
        public static int Count(int id)
        {
            if (IsBuilding(id)) return GameState.Stock[id];
            if (IsOre(id)) { var en = Engineer.I; return en ? en.CountOf(OreOf(id)) : 0; }
            if (id == Clip) return Fight.Clips;
            if (id == Charge) return GameState.Catalysts;
            int n = 0; foreach (var s in Pack.Extras()) if (s.id == id) n += s.n; return n;
        }

        // Systems' stack sizes: ore 50, bars and parts 100, belts 100, other buildings 50, clips 100
        public static int StackSize(int id)
        {
            if (Inv1.On) { int st = Inv1.Stack(id); return st > 0 ? st : 1 << 20; } // INV-1: the sack's stacks (no slot: one stack)
            if (IsBuilding(id)) return (BKind)id == BKind.Belt ? 100 : 50;
            if (IsOre(id)) { var t = OreOf(id); return Ore.Raw(t) || t == OreType.Coal || t == OreType.Stone ? 50 : 100; }
            if (id == Clip) return 100;
            if (id == Gun) return 1;
            return 50;
        }

        public static Color ColorOf(int id) => IsBuilding(id) ? Hud.KindColor((BKind)id) : IsOre(id) ? Ore.Color(OreOf(id)) : id == Clip ? new Color(0.7f, 0.6f, 0.3f) : id == Charge ? new Color(0.8f, 0.35f, 1f) : new Color(0.5f, 0.5f, 0.55f);
    }

    public struct PackStack { public int id, n; public PackStack(int id, int n) { this.id = id; this.n = n; } }

    public static class Pack
    {
        // Coder 2: add the gun's stack here (n = 1). Called each time the pack is listed.
        public static event System.Action<List<PackStack>> AddStacks;
        // the cap (C4 P2, the director's 40-slot pick): knob pack_cap (0 = no cap). When full, pickups stop (mining, piles, taking
        // from chests, drills, belts and the shelf) with a "Pack full" line; nothing spills. Crafted items and a picked-up building's
        // contents still land (they show red past the cap).
        public static int Cap => Inv1.On ? Inv1.Slots : Mathf.Max(0, Ring1.On ? Knobs.GetI("ring1_pockets", 8) : Knobs.GetI("pack_cap", 40)); // R12: ring 1 pockets
        public static bool CapOn => Cap > 0;
        public static string FullText => Inv1.On ? Inv1.Full : "Pack full"; // INV-1: "Sack full"
        public static string FullSlots => Inv1.On ? Inv1.Full : $"Pack full ({Cap} slots)";
        public static int SlotsMax => CapOn ? Cap : 40;
        static int SlotsFor(int n, int size) => n <= 0 ? 0 : (n + size - 1) / size;
        static readonly int[] oreN = new int[Ore.All.Length]; // PF-6 A0: building items made the enum longer than 32
        // slots in use, without making the stack list (the HUD and the hints ask every frame)
        public static int SlotsUsed() => SlotsUsed(Engineer.I, null);
        // Lead review fix 2: whose pack (co-op: the command's player); `plus` = items this command has taken so far
        public static int SlotsUsed(Engineer en, List<OreType> plus)
        {
            if (Inv1.On) return Inv1.SlotsUsed(en, plus); // INV-1
            int s = 0;
            for (int i = 0; i < GameState.Kinds; i++) if (GameState.Stock[i] > 0 && Quick.InM1((BKind)i)) s += SlotsFor(GameState.Stock[i], Item.StackSize(i));
            s += SlotsFor(GameState.Catalysts, Item.StackSize(Item.Charge)) + SlotsFor(Fight.Clips, Item.StackSize(Item.Clip));
            System.Array.Clear(oreN, 0, oreN.Length);
            if (en) foreach (var t in en.carry) oreN[(int)t]++;
            if (plus != null) foreach (var t in plus) oreN[(int)t]++;
            foreach (var t in Ore.All) if (!(Sack.On && Sack.IsSackOre(t))) s += SlotsFor(oreN[(int)t], Item.StackSize(Item.Of(t)));
            foreach (var x in Extras()) s += SlotsFor(x.n, Item.StackSize(x.id));
            return s;
        }
        public static bool FreeSlot => FreeSlotOf(Engineer.I);
        public static bool FreeSlotOf(Engineer en) => !CapOn || SlotsUsed(en, null) < Cap;
        // how many more of t fit; `extra` = more of t already promised in this command
        public static int Room(OreType t, int extra = 0) => Room(t, Engineer.I, extra, null);
        // ... in en's pack, with `plus` (any ore) already taken by this command
        public static int Room(OreType t, Engineer en, int extra, List<OreType> plus)
        {
            if (Inv1.On) return Inv1.Room(t, en, extra, plus); // INV-1: one sack of slots for everything
            if (Sack.On && Sack.IsSackOre(t)) // R3: mined ore goes in the sack (ring1_sack_cap), not the pack slots; R10: less what this command took
            { int took = extra; if (plus != null) foreach (var u in plus) if (Sack.IsSackOre(u)) took++; return Mathf.Max(0, Sack.Room(en) - took); }
            if (!CapOn || Ore.IsBuild(t)) return 1 << 20; // PF-6 A0: a building item goes to stock
            int size = Item.StackSize(Item.Of(t));
            int cur = (en ? en.CountOf(t) : 0) + (plus != null ? CountIn(plus, t) : 0), have = cur + extra;
            int used = SlotsUsed(en, plus) - SlotsFor(cur, size) + SlotsFor(have, size);
            int partial = have % size == 0 ? 0 : size - have % size;
            return partial + Mathf.Max(0, Cap - used) * size;
        }
        public static int CountIn(List<OreType> l, OreType t) { int n = 0; foreach (var u in l) if (u == t) n++; return n; }

        static readonly List<PackStack> extras = new List<PackStack>();
        public static List<PackStack> Extras() { extras.Clear(); AddStacks?.Invoke(extras); return extras; }

        // everything you hold, one entry per stack (an item past its stack size takes more slots). C4 P3: the two lists are kept
        // and refilled (the HUD asks on every OnGUI event); don't keep the returned list past the call.
        static readonly List<PackStack> raw = new List<PackStack>(), outList = new List<PackStack>();
        static readonly List<PackStack> tail = new List<PackStack>();
        public static int SlotStacks; // INV-1: of the last Stacks() list, how many take a slot (they come first)
        public static List<PackStack> Stacks()
        {
            raw.Clear();
            raw.AddRange(Extras());
            for (int i = 0; i < GameState.Kinds; i++) if (GameState.Stock[i] > 0 && Quick.InM1((BKind)i)) raw.Add(new PackStack(i, GameState.Stock[i]));
            if (GameState.Catalysts > 0) raw.Add(new PackStack(Item.Charge, GameState.Catalysts));
            if (Fight.Clips > 0) raw.Add(new PackStack(Item.Clip, Fight.Clips));
            var en = Engineer.I;
            if (en) foreach (var t in Ore.All) { int c = en.CountOf(t); if (c > 0) raw.Add(new PackStack(Item.Of(t), c)); }
            var o = outList; o.Clear();
            if (Inv1.On) { tail.Clear(); for (int i = raw.Count - 1; i >= 0; i--) if (!Inv1.InSlots(raw[i].id)) { tail.Insert(0, raw[i]); raw.RemoveAt(i); } raw.AddRange(tail); } // INV-1: the sack's slots first, then home stock and worn things (order kept)
            SlotStacks = 0;
            foreach (var s in raw)
            {
                if (!Inv1.On || Inv1.InSlots(s.id)) SlotStacks += (s.n + Mathf.Max(1, Item.StackSize(s.id)) - 1) / Mathf.Max(1, Item.StackSize(s.id));
                int size = Mathf.Max(1, Item.StackSize(s.id)), left = s.n;
                while (left > 0) { o.Add(new PackStack(s.id, Mathf.Min(size, left))); left -= size; }
            }
            return o;
        }

    }
}
