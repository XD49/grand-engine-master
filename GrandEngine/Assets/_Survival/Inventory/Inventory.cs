using System.Collections.Generic;

namespace GE.Survival.Inventory
{
    // LOOP-D (first loop, step D; Lead 12-17): the carried things. The bar (the first barSlots, keys 1-0; 10) and 30 pack places (PACK-WINDOW-1)
    // and the pack. Only one-hand things go in (the caller decides what fits: Loop's rules); logs and big pieces stay hauled.
    // A place holds one kind, up to that kind's stack. Each thing in it is kept as itself (a WoodPiece keeps its wood, water and
    // char), so what comes out is what went in. Pure data: no Unity objects, tested on its own.
    public sealed class Slot
    {
        public string Id;                                   // the kind ("stick", "twig", "kindling", ...); null = empty
        public readonly List<object> Things = new List<object>();
        public int Count => Things.Count;
        public bool Empty => Id == null || Things.Count == 0;
    }

    // TIER-0 point 7 (Lead 12-17): a thing that wears. Each landed strike costs 1 (the caller says what lands); at 0 it breaks and
    // the caller takes it out. Generic: any tool put in as a Worn has it (Left out of Max); a thing that is not a Worn never wears.
    public sealed class Worn
    {
        public readonly string Id; public readonly int Max; public int Left;
        public Worn(string id, int max) { Id = id; Max = max < 1 ? 1 : max; Left = Max; }
        public float Share => Left / (float)Max;
        public bool Full => Left >= Max;
        public bool Use(int n = 1) { Left = Left - n < 0 ? 0 : Left - n; return Left <= 0; } // true: broken
        public override string ToString() => Id;
    }

    public sealed class Inventory
    {
        public readonly int BarSlots, PackSlots;
        public readonly Slot[] Slots;
        public int Selected;                                // the bar place in the hand (0..BarSlots-1)
        public System.Func<string, int> StackOf = _ => 10;  // how many of a kind one place holds
        public int Version { get; private set; }            // bumps on every change (views redraw on it)
        // PACK-WINDOW-1 step 3: the gear places (the window's equipment slots), after the bar and the pack in Moves' numbering; each holds one
        // thing. Not in RoomFor, CountOf or Total: nothing lands there by itself and nothing there is spent. Empty unless the window sets them
        public Slot[] Gear = new Slot[0];
        public void SetGear(int n) { Gear = new Slot[n < 0 ? 0 : n]; for (int i = 0; i < Gear.Length; i++) Gear[i] = new Slot(); Version++; }
        /// <summary>May a place (Moves' number) take a kind: the caller's rule (two-hand things off the bar and out of the pack, a gear slot's own
        /// kinds). By default the bar and the pack take anything and the gear places nothing</summary>
        public System.Func<int, string, bool> Takes;
        internal void Changed() => Version++;
        // PLAY-FIX-3 (the director, 31 Dec): a thing taken in the hand is out of its place, and the place stays its own: it goes back there, and
        // another kind picked up meanwhile takes the next empty place (this one only when there is no other). -1: nothing is out
        public int OutPlace { get; private set; } = -1; public string OutId { get; private set; }
        public void Out(int place, string id) { OutPlace = place >= 0 && place < Slots.Length ? place : -1; OutId = OutPlace < 0 ? null : id; }
        /// <summary>From the hand back into its place; that is taken or full: as any new thing. Out: the place, -1 when full</summary>
        public int PutBack(string id, object thing)
        {
            int i = OutPlace; bool own = i >= 0 && OutId == id; Out(-1, null); if (!own) return Add(id, thing);
            var s = Slots[i]; if (!s.Empty && (s.Id != id || s.Count >= StackOf(id))) return Add(id, thing);
            if (s.Empty) { s.Id = id; s.Things.Clear(); } s.Things.Add(thing); Version++; return i;
        }
        /// <summary>The window holds a stack by the mouse: the hand takes nothing out of a place meanwhile</summary>
        public bool Dragging;
        /// <summary>PACK-FIRST-1 (the director 12-31, switch pack.pickups_to_pack): a thing that comes in by itself joins a stack of its kind wherever
        /// that lies, the bar too; else it takes a pack place, never an empty bar place. The bar changes only by his hand. With the pack full it is
        /// refused though the bar has room. Off (the default): the bar fills first, as before. Each pack has its own (one player's pack; a box has none)</summary>
        public bool PackFirst;

        public Inventory(int barSlots = 10, int packSlots = 30)
        {
            BarSlots = barSlots < 1 ? 1 : barSlots; PackSlots = packSlots < 0 ? 0 : packSlots;
            Slots = new Slot[BarSlots + PackSlots]; for (int i = 0; i < Slots.Length; i++) Slots[i] = new Slot();
            Takes = (place, id) => place >= 0 && place < Slots.Length;
        }
        public int Size => Slots.Length;
        /// <summary>PACK-SAVE-1: the places were filled from a save: the views draw anew</summary>
        public void Touch() => Version++;
        public Slot SelectedSlot => Slots[Selected];

        // where one more of this kind would go: a place of the kind with room (bar first), else the first empty place (bar first); -1 full
        public int RoomFor(string id)
        {
            int max = StackOf(id);
            for (int i = 0; i < Slots.Length; i++) if (Slots[i].Id == id && Slots[i].Count > 0 && Slots[i].Count < max && Takes(i, id)) return i; // WEAPONS-OFF-BAR: every way in asks the place rule
            bool kept = OutPlace >= 0 && Slots[OutPlace].Empty && Takes(OutPlace, id); if (kept && OutId == id) return OutPlace;
            for (int i = PackFirst ? BarSlots : 0; i < Slots.Length; i++) if (Slots[i].Empty && !(kept && i == OutPlace) && Takes(i, id)) return i; // PACK-FIRST-1 with PLAY-FIX-3 (joint-16): the pack first, the place in the hand kept
            return kept && !(PackFirst && OutPlace < BarSlots) ? OutPlace : -1;
        }
        /// <summary>PACK-FIRST-1: a thing that takes the place of the thing in his hand (a hot stone gone cold, a filled tin, the stick he held put away):
        /// with PackFirst it goes back to that place when the place is empty or holds its kind with room, else as Add. Off: exactly Add</summary>
        public int AddAt(int place, string id, object thing)
        {
            if (!PackFirst || string.IsNullOrEmpty(id) || place < 0 || place >= Slots.Length) return Add(id, thing);
            var s = Slots[place]; if (!s.Empty && (s.Id != id || s.Count >= StackOf(id))) return Add(id, thing);
            if (s.Empty) { s.Id = id; s.Things.Clear(); }
            s.Things.Add(thing); Version++; return place;
        }
        /// <summary>PACK-FIRST-1: what he wakes with (the start's matches) lies where it always lay: the bar first, whatever PackFirst says</summary>
        public int AddToBar(string id, object thing) { bool was = PackFirst; PackFirst = false; try { return Add(id, thing); } finally { PackFirst = was; } }
        public bool HasRoom(string id) => RoomFor(id) >= 0;
        // in: the place it went to, -1 when full
        public int Add(string id, object thing)
        {
            if (string.IsNullOrEmpty(id)) return -1;
            int i = RoomFor(id); if (i < 0) return -1;
            var s = Slots[i]; if (s.Empty) { s.Id = id; s.Things.Clear(); }
            s.Things.Add(thing); Version++; return i;
        }
        // out: the last one in a place (null when empty); an emptied place forgets its kind
        public object TakeFrom(int i)
        {
            if (i < 0 || i >= Slots.Length || Slots[i].Empty) return null;
            var s = Slots[i]; var t = s.Things[s.Count - 1]; s.Things.RemoveAt(s.Count - 1);
            if (s.Count == 0) s.Id = null;
            Version++; return t;
        }
        // a thing taken out some other way (burnt up, dropped by death) leaves its place
        public bool Remove(object thing)
        {
            foreach (var s in Slots) if (s.Things.Remove(thing)) { if (s.Count == 0) s.Id = null; Version++; return true; }
            return false;
        }
        public int CountOf(string id) { int n = 0; foreach (var s in Slots) if (s.Id == id) n += s.Count; return n; }
        public int Total { get { int n = 0; foreach (var s in Slots) n += s.Count; return n; } }
        // the worn thing on top of a place (null: none, or it does not wear)
        public Worn WornAt(int i) => i < 0 || i >= Slots.Length || Slots[i].Empty ? null : Slots[i].Things[Slots[i].Count - 1] as Worn;
        // a worn thing used: in: the uses; out: true when it broke (it is gone from its place)
        public bool Wear(Worn w, int n = 1) { if (w == null) return false; bool broke = w.Use(n); if (broke) Remove(w); else Version++; return broke; }
        // two places swap (the pack view's move); a kind into a place of the same kind tops it up instead
        public void Swap(int a, int b)
        {
            if (a == b || a < 0 || b < 0 || a >= Slots.Length || b >= Slots.Length) return;
            var A = Slots[a]; var B = Slots[b];
            if (!A.Empty && A.Id == B.Id)
            {
                int max = StackOf(A.Id); while (A.Count > 0 && B.Count < max) { B.Things.Add(A.Things[A.Count - 1]); A.Things.RemoveAt(A.Count - 1); }
                if (A.Count == 0) A.Id = null; Version++; return;
            }
            var id = A.Id; var tmp = new List<object>(A.Things);
            A.Id = B.Id; A.Things.Clear(); A.Things.AddRange(B.Things);
            B.Id = id; B.Things.Clear(); B.Things.AddRange(tmp);
            if (A.Count == 0) A.Id = null; if (B.Count == 0) B.Id = null; Version++;
        }
        public List<object> Clear() { var all = new List<object>(); foreach (var s in Slots) { all.AddRange(s.Things); s.Things.Clear(); s.Id = null; } Out(-1, null); Version++; return all; }
    }
}
