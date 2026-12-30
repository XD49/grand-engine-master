using System;
using System.Collections.Generic;

namespace GE.Survival.Inventory
{
    /// <summary>play.one_window (PACK-WINDOW-1): the one pack and make window. Off: the old pack panel and the bench list, unchanged.
    /// The sheet row lives in Inventory/Make (MakeSheetRows); the value lives here so the pack's view can read it</summary>
    // play.one_window. It implies the two modes (play.two_modes, Loop/LoopModes.cs), which ask On and hear Turned
    public static class OneWindow { public static bool On { get => on; set { if (on == value) return; on = value; Turned?.Invoke(); } } static bool on; public static System.Action Turned;
        // the fight keys from the gear_slots rows (filled by Make when the switch turns on): a slot's key, 1-9 (0: none), and its gear index (-1: none)
        public static System.Func<string, int> KeyOf = _ => 0, GearOf = _ => -1; }

    // PACK-WINDOW-1 step 3: the ONE move. Every way a thing moves in the window (drag, right-click split, shift-click to the bar and
    // back, drag out or ctrl-click to drop) goes through here, and none of them can lose or double a thing:
    //   a move is all or nothing per thing: a thing leaves its place only into another place or into the caller's hands (Take: to drop);
    //   a place is addressed by one number: the bar and the pack (0 .. Size-1) and then the gear places (Size .. Size+Gear-1), so a
    //   weapon slot is a place like any other; a gear place holds one thing, and only what its rule takes (Takes);
    //   a grab (the first half of a drag) takes nothing: it remembers where from, what and how many; the drop checks again that it is
    //   still there (the window closed, he died, he was hit: the grab is only forgotten, nothing has moved).
    public static class Moves
    {
        public enum Result { Moved, Swapped, ToppedUp, Nothing, Refused }

        /// <summary>The place of a number: bar and pack first, then the gear places; null: no such place</summary>
        public static Slot At(Inventory v, int place) => place >= 0 && place < v.Size ? v.Slots[place] : place >= v.Size && place < v.Size + v.Gear.Length ? v.Gear[place - v.Size] : null;
        public static bool IsGear(Inventory v, int place) => place >= v.Size && place < v.Size + v.Gear.Length;
        public static int Places(Inventory v) => v.Size + v.Gear.Length;
        /// <summary>How many of a kind a place holds: its stack, or one in a gear place</summary>
        public static int Most(Inventory v, int place, string id) => IsGear(v, place) ? 1 : v.StackOf(id);
        static bool Takes(Inventory v, int place, string id) => id == null || v.Takes(place, id);

        /// <summary>n of a place to another. Empty target: up to its most moves. Same kind: tops it up, the rest stays. Another kind: only a
        /// whole stack changes places, and only when each fits the other's place. Refused: nothing has moved</summary>
        public static Result Move(Inventory v, int from, int to, int n)
        {
            var a = At(v, from); var b = At(v, to);
            if (a == null || b == null || a.Empty || n <= 0) return Result.Nothing;
            if (from == to) return Result.Nothing;
            string id = a.Id; if (n > a.Count) n = a.Count;
            if (!Takes(v, to, id)) return Result.Refused;
            if (b.Empty || b.Id == id)
            {
                int room = Most(v, to, id) - b.Count; if (room <= 0) return Result.Refused;
                int k = Math.Min(n, room); bool was = !b.Empty;
                for (int i = 0; i < k; i++) { var t = a.Things[a.Count - 1]; a.Things.RemoveAt(a.Count - 1); b.Things.Add(t); }
                b.Id = id; if (a.Count == 0) a.Id = null; v.Changed();
                return was ? Result.ToppedUp : Result.Moved;
            }
            // another kind there: the whole stack, both ways, or nothing
            if (n < a.Count) return Result.Refused;
            if (!Takes(v, from, b.Id) || b.Count > Most(v, from, b.Id) || a.Count > Most(v, to, id)) return Result.Refused;
            var ta = new List<object>(a.Things); var bid = b.Id;
            a.Things.Clear(); a.Things.AddRange(b.Things); a.Id = bid;
            b.Things.Clear(); b.Things.AddRange(ta); b.Id = id; v.Changed();
            return Result.Swapped;
        }

        /// <summary>Shift-click: the bar's stack to the pack, the pack's (or a gear place's) to the bar; its own kind first, then empty places.
        /// What does not fit stays where it was. Out: how many moved</summary>
        public static int Quick(Inventory v, int from)
        {
            var a = At(v, from); if (a == null || a.Empty) return 0;
            int lo, hi; if (from < v.BarSlots) { lo = v.BarSlots; hi = v.Size; } else { lo = 0; hi = v.BarSlots; }
            int moved = 0; string id = a.Id;
            for (int pass = 0; pass < 2 && !a.Empty; pass++)
                for (int i = lo; i < hi && !a.Empty; i++)
                {
                    var b = v.Slots[i]; if (pass == 0 ? b.Empty || b.Id != id : !b.Empty) continue;
                    int before = a.Count; Move(v, from, i, a.Count); moved += before - a.Count;
                }
            if (!a.Empty && IsGear(v, from)) for (int i = v.BarSlots; i < v.Size && !a.Empty; i++) { int before = a.Count; if (v.Slots[i].Empty) Move(v, from, i, a.Count); moved += before - a.Count; }
            return moved;
        }

        /// <summary>Out of the pack into the caller's hands (drag out of the window, ctrl-click): the caller lays them at his feet. Each thing
        /// is handed over exactly once</summary>
        public static List<object> Take(Inventory v, int from, int n, out string id)
        {
            var a = At(v, from); var l = new List<object>(); id = a?.Id;
            if (a == null || a.Empty || n <= 0) return l;
            for (int i = 0; i < n && a.Count > 0; i++) { l.Add(a.Things[a.Count - 1]); a.Things.RemoveAt(a.Count - 1); }
            if (a.Count == 0) a.Id = null; v.Changed(); return l;
        }

        /// <summary>The first half of a drag: nothing moves yet</summary>
        public struct Grab { public int From, N; public string Id; public bool Held; }
        public static Grab Hold(Inventory v, int from, int n) { var a = At(v, from); return a == null || a.Empty ? default : new Grab { From = from, N = Math.Min(Math.Max(1, n), a.Count), Id = a.Id, Held = true }; }
        /// <summary>Is the grab still good: its place still holds its kind (a hit, a death, a make may have taken some: then fewer move)</summary>
        public static bool Still(Inventory v, Grab g) { var a = At(v, g.From); return g.Held && a != null && !a.Empty && a.Id == g.Id; }
        /// <summary>The second half of a drag onto a place</summary>
        public static Result Drop(Inventory v, Grab g, int to) => Still(v, g) ? Move(v, g.From, to, Math.Min(g.N, At(v, g.From).Count)) : Result.Nothing;
        /// <summary>The second half of a drag out of the window: into the caller's hands, to lay at his feet</summary>
        public static List<object> DropOut(Inventory v, Grab g, out string id) { id = g.Id; return Still(v, g) ? Take(v, g.From, Math.Min(g.N, At(v, g.From).Count), out id) : new List<object>(); }
    }
}
