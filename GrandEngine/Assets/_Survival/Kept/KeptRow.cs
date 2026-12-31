using System;
using System.Collections.Generic;

namespace GE.Survival.Kept
{
    [Flags]
    public enum KeptState : ushort
    {
        None = 0,
        Gone = 1,        // taken or used up: the seed's thing is not there
        Felled = 2, Searched = 4, Asleep = 8, Dead = 16,
        Held = 32,       // the place is "holder id + slot" (a pack, a sledge), not a spot on the land
        Born = 64,       // a grown thing's row: it keeps its exact birth place
        Kind24 = 128,    // Kind holds only the low 24 bits of the name's hash: read from an old list whose thing this build's table does not have
    }

    // one row of the store (design section 3): a thing that differs from what the seed grows. As-of: the game time its numbers were true.
    public sealed class KeptRow
    {
        public ulong Id;
        public uint Kind;                 // KeptId.Name(thing-table id)
        public uint Layer;                // KeptId.Name(layer), grown rows; 0 for a made thing
        public float X, Y, Z;             // where it is now (world), unless Held
        public ulong Holder; public int Slot;
        public float Turn;
        public KeptState State;
        public int Count = 1;
        public double AsOf;
        public float BornX, BornY, BornZ; // Born rows: where the seed laid it (BornY is NaN when an old list gave no height)
        public const byte PartWood = 1, PartLaid = 2; // KEPT-2: whose made thing it is: a wood piece (its number today, 4 bytes), an item laid by hand (its member number)
        public SortedDictionary<byte, byte[]> Parts; // the part blocks (Fuel, Container, Placeable, Enemy): none yet, kept and written back as they are

        // not saved
        public bool Paired;               // a Born row: its id is the one this PC works out for the thing at its birth place
        public bool FromFile;             // came from the save's things section and its page has not come in since

        public bool Is(KeptState s) => (State & s) != 0;
        public bool Grown => Is(KeptState.Born);
        public bool Has(byte part) => Parts != null && Parts.ContainsKey(part);
        public int PartInt(byte part) => Parts != null && Parts.TryGetValue(part, out var b) && b.Length >= 4 ? System.BitConverter.ToInt32(b, 0) : 0;
        public void SetPart(byte part, int v) => (Parts ??= new SortedDictionary<byte, byte[]>())[part] = System.BitConverter.GetBytes(v);
        public KeptRow Clone() { var r = (KeptRow)MemberwiseClone(); if (Parts != null) { r.Parts = new SortedDictionary<byte, byte[]>(); foreach (var kv in Parts) r.Parts[kv.Key] = (byte[])kv.Value.Clone(); } return r; }
    }
}
