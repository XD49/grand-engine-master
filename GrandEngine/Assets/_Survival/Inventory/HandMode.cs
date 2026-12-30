using System;

namespace GE.Survival.Inventory
{
    // PACK-WINDOW-1 (the director, 12-30): "Keep ten places but we have 2 modes. Work mode and Fight mode - workmode use 10 short cut
    // key - fight mode changes to 1-4 common shooter key. Change the mode by pressing Tab".
    // The one place that holds the mode. Every reader of the number keys asks Press, so a press never does two things.
    // Stand-ins (his to change): start in work mode; to fight draws the weapon last held (none: empty hands); back to work brings the
    // last bar place; in fight mode a key with no slot (5 to 0) or an empty slot does nothing; Tab does nothing while the window is open.
    // Pure: no engine. The caller turns a Pick into the hand (today's Select for the bar; drawing a weapon waits for the gun frames).
    public sealed class HandMode
    {
        public enum Mode { Work, Fight }
        public struct Pick
        {
            public int Place; // a place in the inventory's numbering (bar, pack, then gear), or -1: nothing
            public bool Nothing => Place < 0;
            public static readonly Pick None = new Pick { Place = -1 };
        }

        public static HandMode Live; // the play scene's one mode while the switch is on; null: number keys are today's

        public Mode Now { get; private set; } = Mode.Work;
        public int LastBar { get; private set; } = -1;    // the bar place last picked in work mode
        public int LastWeapon { get; private set; } = -1; // the gear place last drawn in fight mode
        public int Version { get; private set; }

        readonly Func<int, int> slotOfKey; // key 1-9 -> index into the inventory's Gear, or -1

        public HandMode(Func<int, int> slotOfKey) { this.slotOfKey = slotOfKey ?? (_ => -1); }

        // number key k: 1-9, and 10 for the 0 key
        public Pick Press(Inventory v, int k, bool windowOpen)
        {
            if (v == null || k < 1 || k > 10) return Pick.None;
            if (Now == Mode.Work)
            {
                int place = k - 1; if (place >= v.BarSlots) return Pick.None;
                LastBar = place; return new Pick { Place = place };
            }
            int g = k <= 9 ? slotOfKey(k) : -1;
            if (g < 0 || g >= v.Gear.Length || v.Gear[g].Empty) return Pick.None;
            LastWeapon = v.Size + g; return new Pick { Place = LastWeapon };
        }

        // Tab: the other mode, and what goes into his hands with it
        public Pick Tab(Inventory v, bool windowOpen)
        {
            if (windowOpen || v == null) return Pick.None;
            Now = Now == Mode.Work ? Mode.Fight : Mode.Work; Version++;
            if (Now == Mode.Fight) return Holds(v, LastWeapon) ? new Pick { Place = LastWeapon } : Pick.None;
            return LastBar >= 0 && LastBar < v.BarSlots && !v.Slots[LastBar].Empty ? new Pick { Place = LastBar } : Pick.None;
        }

        // a weapon place that went empty (moved, dropped) is forgotten so the next Tab does not draw nothing
        static bool Holds(Inventory v, int place) { int g = place - v.Size; return g >= 0 && g < v.Gear.Length && !v.Gear[g].Empty; }

        public string Sign => Now == Mode.Work ? "WORK" : "FIGHT"; // the small sign's text (stand-in words)
    }
}
