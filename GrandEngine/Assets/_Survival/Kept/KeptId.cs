using System;

namespace GE.Survival.Kept
{
    // KEPT-1 (design: reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md, section 2): the two kinds of id in one 64-bit number.
    //   grown: top bit 0. A hash of (layer, kind, the 0.25 m cell of the birth place, the rank among the equal things born in that
    //     cell). Worked out from the seed's things, never stored for an untouched thing. KeptPair gives the ranks.
    //   made: top bit 1, then 15 bits maker, 48 bits counter. Maker 0 is the world, 1 and up the players of the save. No clock.
    // CellM and the hash are part of the id's form: changing either changes every grown id (old saves then pair by birth place).
    public static class KeptId
    {
        public const float CellM = 0.25f;
        public const ulong MadeBit = 1UL << 63;
        public const int WorldMaker = 0, LastMaker = 0x7FFE;
        // a row read from a save or from an old list that is not paired with its grown thing yet holds a number of this maker;
        // it is never written by NewId and never the id of a made thing
        public const int WaitingMaker = 0x7FFF;
        public const ulong LastCounter = (1UL << 48) - 1;

        public static bool IsMade(ulong id) => (id & MadeBit) != 0;
        public static bool IsWaiting(ulong id) => IsMade(id) && Maker(id) == WaitingMaker;
        public static int Maker(ulong id) => (int)((id >> 48) & 0x7FFF);
        public static ulong Counter(ulong id) => id & LastCounter;
        public static ulong Made(int maker, ulong counter)
        {
            if (maker < 0 || maker > WaitingMaker) throw new ArgumentOutOfRangeException(nameof(maker));
            if (counter == 0 || counter > LastCounter) throw new ArgumentOutOfRangeException(nameof(counter));
            return MadeBit | ((ulong)maker << 48) | counter;
        }

        // a name (a layer, a thing-table id) as 32 bits: FNV-1a, the hash the items already keep 24 bits of (ItemsRig.IdHash)
        public static uint Name(string s) { unchecked { uint h = 2166136261; foreach (char c in s) { h ^= c; h *= 16777619; } return h; } }

        // the 0.25 m cell of a place, one axis (in double: the same on every PC for the same float)
        public static int CellOf(float v) => (int)Math.Floor(v / (double)CellM);

        public static ulong Grown(uint layer, uint kind, int cellX, int cellZ, int rank)
        {
            unchecked
            {
                ulong h = Mix(((ulong)layer << 32) | kind);
                h = Mix(h ^ (((ulong)(uint)cellX << 32) | (uint)cellZ));
                h = Mix(h ^ (ulong)(uint)rank * 0x9E3779B97F4A7C15UL);
                h &= ~MadeBit;
                return h == 0 ? 1UL : h; // 0 means "no id"
            }
        }
        static ulong Mix(ulong z) { unchecked { z += 0x9E3779B97F4A7C15UL; z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL; z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL; return z ^ (z >> 31); } }
    }
}
