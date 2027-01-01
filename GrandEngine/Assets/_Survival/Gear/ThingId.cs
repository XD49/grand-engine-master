using System;
using System.Globalization;
using GE.Survival.Kept;

namespace GE.Survival.Gear
{
    // One single thing, the same on every player's PC and after every load. Id is the store's own number (Kept/KeptId.cs): grown from the
    // seed for what the land laid, or made by the world (maker 0) or by a player (his number + 1), so two players never make the same one.
    // World is the number of the world it was born in, because a character may carry it into another world.
    // It is saved as text: the thing saves keep numbers as floats, which would round it.
    public readonly struct ThingId : IEquatable<ThingId>
    {
        public readonly uint World;
        public readonly ulong Id;

        public ThingId(uint world, ulong id)
        {
            World = world;
            Id = id;
        }

        public static ThingId None => default;
        public bool Any => Id != 0;
        /// <summary>-1: it was not made, it grew from the seed</summary>
        public int Maker => KeptId.IsMade(Id) ? KeptId.Maker(Id) : -1;

        public override string ToString() => World.ToString("x", CultureInfo.InvariantCulture) + "." + Id.ToString("x", CultureInfo.InvariantCulture);

        public static bool Read(string text, out ThingId id)
        {
            id = default;
            var p = (text ?? "").Split('.');
            if (p.Length != 2)
                return false;
            if (!uint.TryParse(p[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint world))
                return false;
            if (!ulong.TryParse(p[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong n))
                return false;
            id = new ThingId(world, n);
            return true;
        }

        public bool Equals(ThingId o) => World == o.World && Id == o.Id;
        public override bool Equals(object o) => o is ThingId t && Equals(t);
        public override int GetHashCode() => unchecked((int)(Id ^ (Id >> 32)) * 397 ^ (int)World);
    }
}
