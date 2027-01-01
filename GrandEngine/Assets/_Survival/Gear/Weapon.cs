using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GE.Survival.Gear
{
    public enum Fit
    {
        Yes,
        NoSuchMod,
        NoSuchSlot,
        SlotFull,
        NotForThisWeapon,
        // the gun has a mod of this kind already
        KindTaken,
    }

    public readonly struct Bonus
    {
        public readonly string Row;
        public readonly float Value;

        public Bonus(string row, float value)
        {
            Row = row;
            Value = value;
        }
    }

    // One single weapon, wherever it lies: in a pack place, a weapon place, a box or on the ground. Loose magazines and loose mods are not
    // this: they are all alike, so they are names in a stack.
    //
    // Whose it is, in co-op:
    //   the world's:  the rows (GearBook), the making of ids, the draw of each hit's damage, and a weapon on the ground or in a box.
    //   a player's:   the weapons, mods and magazines he carries, and which magazine he wants next (Wants, kept on the weapon).
    //   Who holds a weapon is not written on it. It is looked up from where it lies.
    public sealed class Weapon
    {
        public readonly GearBook Book;
        public readonly ThingId Id;
        public readonly string Row;
        public readonly string Rarity;
        readonly List<string> mods = new List<string>();
        readonly List<Bonus> bonuses = new List<Bonus>();
        // what a newer build wrote and this one does not know: kept, so that a load and a save here lose nothing
        readonly List<string> unknown = new List<string>();
        GunNumbers numbers;

        /// <summary>The kind of magazine in it; null: none</summary>
        public string Loaded { get; private set; }
        public int Left { get; private set; }
        /// <summary>The kind he wants at the next reload; null: the same again</summary>
        public string Wants;
        /// <summary>The number of the player it was dropped for; -1: anyone</summary>
        public int DroppedFor = -1;

        internal Weapon(GearBook book, string row, ThingId id, string rarity)
        {
            Book = book;
            Row = row;
            Id = id;
            Rarity = rarity;
            Slots(Kind?.ModSlots ?? 0);
        }

        /// <summary>Null: this build has no such row. The weapon is kept whole, but it does not shoot</summary>
        public WeaponRow Kind => Book.Weapons.TryGetValue(Row, out var r) ? r : null;
        /// <summary>A mod's id for each slot; null: empty</summary>
        public IReadOnlyList<string> Mods => mods;
        public IReadOnlyList<Bonus> Bonuses => bonuses;
        public override string ToString() => Row;

        void Slots(int n)
        {
            while (mods.Count < n)
                mods.Add(null);
        }

        public Fit CanFit(int slot, string mod)
        {
            if (mod == null || !Book.Mods.TryGetValue(mod, out var m))
                return Fit.NoSuchMod;
            var kind = Kind;
            if (kind == null || !m.FitsType(kind.Type.Id))
                return Fit.NotForThisWeapon;
            if (slot < 0 || slot >= kind.ModSlots)
                return Fit.NoSuchSlot;
            if (mods[slot] != null)
                return Fit.SlotFull;
            foreach (var other in mods)
                if (other != null && Book.Mods.TryGetValue(other, out var o) && o.Kind == m.Kind)
                    return Fit.KindTaken;
            return Fit.Yes;
        }

        public Fit PutMod(int slot, string mod)
        {
            var can = CanFit(slot, mod);
            if (can != Fit.Yes)
                return can;
            mods[slot] = mod;
            Changed();
            return can;
        }

        /// <summary>The mod that was in the slot; null: none was</summary>
        public string TakeMod(int slot)
        {
            if (slot < 0 || slot >= mods.Count)
                return null;
            var was = mods[slot];
            mods[slot] = null;
            Changed();
            return was;
        }

        public void AddBonus(string row, float value)
        {
            bonuses.Add(new Bonus(row, value));
            Changed();
        }

        // fewer rounds fit: what is over is gone
        void Changed()
        {
            numbers = null;
            if (Numbers != null)
                Left = Math.Min(Left, Numbers.Rounds);
        }

        /// <summary>Worked out when the weapon changes, not every shot. Null: no such row in this build</summary>
        public GunNumbers Numbers => numbers ?? (numbers = Kind == null ? null : Count(Kind));

        GunNumbers Count(WeaponRow k)
        {
            var all = new List<Effect>();
            string harm = k.Type.Harm;
            Book.Magazines.TryGetValue(Loaded ?? "", out var mag);
            if (mag != null)
                all.AddRange(mag.Gives);
            foreach (var id in mods)
            {
                if (id == null || !Book.Mods.TryGetValue(id, out var m))
                    continue;
                all.AddRange(m.Gives);
                harm = m.Harm ?? harm;
            }
            foreach (var b in bonuses)
                if (Book.Bonuses.TryGetValue(b.Row, out var r))
                    all.Add(new Effect(r.Stat, r.Step, b.Value));
            return new GunNumbers
            {
                DamageMin = GearStats.Of(Stat.damage, k.BaseMin, all),
                DamageMax = GearStats.Of(Stat.damage, k.BaseMax, all),
                FireRate = GearStats.Of(Stat.fire_rate, k.FireRate, all),
                ReloadS = GearStats.Of(Stat.reload, k.ReloadS, all),
                FullM = GearStats.Of(Stat.reach, k.Type.FullM, all),
                FarM = GearStats.Of(Stat.reach, k.Type.FarM, all),
                FarX = k.Type.FarX,
                SpreadDeg = GearStats.Of(Stat.spread, k.Type.SpreadDeg, all),
                RaiseX = GearStats.Of(Stat.raise, 1f, all),
                Pellets = k.Type.Pellets,
                ShotsAPull = Math.Max(1, GearStats.Whole(Stat.shots_a_pull, 1, all)),
                RoundsAShot = Math.Max(1, GearStats.Whole(Stat.rounds_a_shot, 1, all)),
                Pierces = GearStats.Whole(Stat.pierces, 0, all),
                PiercedX = GearStats.Of(Stat.pierced, 1f, all),
                MagsALoad = Math.Max(1, GearStats.Whole(Stat.mags_a_load, 1, all)),
                RoundsInOne = mag == null ? 0 : Math.Max(1, GearStats.Whole(Stat.rounds, mag.Rounds, all)),
                Harm = harm,
            };
        }

        /// <summary>A shot leaves: the share of it that had rounds. 0: empty. Less than 1: one shell left where a shot takes two</summary>
        public float Shoot()
        {
            if (Numbers == null || Left <= 0)
                return 0f;
            int used = Math.Min(Left, Numbers.RoundsAShot);
            Left -= used;
            return used / (float)Numbers.RoundsAShot;
        }

        public bool Takes(string magazine) =>
            Kind != null && magazine != null && Book.Magazines.TryGetValue(magazine, out var m) && m.Family == Kind.Takes;

        /// <summary>A reload out of the `have` magazines of this kind in his pack. Out: how many it took, 0 when it cannot.
        /// keepLeft false: the rounds left in it are lost (the Lead's ruling of 1 January); true: they go on top when the kind is the same</summary>
        public int Load(string magazine, int have, bool keepLeft = false)
        {
            if (have <= 0 || !Takes(magazine))
                return 0;
            int kept = keepLeft && Loaded == magazine ? Left : 0;
            Loaded = magazine;
            numbers = null;
            int used = Math.Min(have, Numbers.MagsALoad);
            Left = Math.Min(Numbers.Rounds, used * Numbers.RoundsInOne + kept);
            return used;
        }

        // ---- the save: one line of text. Every part is name=value, so a later build can add one and an older one keeps it ----

        public string Out()
        {
            var p = new List<string>
            {
                "id=" + Id,
                "row=" + Row,
                "rarity=" + Rarity,
                "left=" + Left.ToString(CultureInfo.InvariantCulture),
            };
            if (Loaded != null)
                p.Add("loaded=" + Loaded);
            if (Wants != null)
                p.Add("wants=" + Wants);
            if (DroppedFor >= 0)
                p.Add("for=" + DroppedFor.ToString(CultureInfo.InvariantCulture));
            if (mods.Any(m => m != null))
                p.Add("mods=" + string.Join(",", mods));
            if (bonuses.Count > 0)
                p.Add("bonuses=" + string.Join(",", bonuses.Select(b => b.Row + ":" + b.Value.ToString("R", CultureInfo.InvariantCulture))));
            p.AddRange(unknown);
            return string.Join(";", p);
        }

        /// <summary>Null: the text is not a weapon's. A row, mod, magazine or bonus this build does not have stays on the weapon and does nothing</summary>
        public static Weapon In(GearBook book, string text)
        {
            var parts = new Dictionary<string, string>();
            var unknown = new List<string>();
            foreach (var part in (text ?? "").Split(';'))
            {
                int at = part.IndexOf('=');
                if (at <= 0)
                    return null;
                string key = part.Substring(0, at);
                if (Known.Contains(key))
                    parts[key] = part.Substring(at + 1);
                else
                    unknown.Add(part);
            }
            if (!parts.TryGetValue("row", out var row) || row.Length == 0)
                return null;
            if (!parts.TryGetValue("id", out var idText) || !ThingId.Read(idText, out var id))
                return null;
            if (!Number(parts, "left", 0, out int left) || !Number(parts, "for", -1, out int droppedFor))
                return null;
            var w = new Weapon(book, row, id, parts.TryGetValue("rarity", out var rarity) ? rarity : "normal");
            w.unknown.AddRange(unknown);
            if (parts.TryGetValue("mods", out var mods))
            {
                var each = mods.Split(',');
                w.Slots(each.Length);
                for (int i = 0; i < each.Length; i++)
                    w.mods[i] = each[i].Length > 0 ? each[i] : null;
            }
            if (parts.TryGetValue("bonuses", out var bonuses))
                foreach (var b in bonuses.Split(','))
                {
                    int at = b.IndexOf(':');
                    if (at <= 0 || !float.TryParse(b.Substring(at + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                        return null;
                    w.bonuses.Add(new Bonus(b.Substring(0, at), value));
                }
            parts.TryGetValue("loaded", out var loaded);
            parts.TryGetValue("wants", out w.Wants);
            w.Loaded = loaded;
            w.DroppedFor = droppedFor;
            w.Left = Math.Max(0, left);
            return w;
        }

        static readonly HashSet<string> Known = new HashSet<string> { "id", "row", "rarity", "left", "loaded", "wants", "for", "mods", "bonuses" };

        static bool Number(Dictionary<string, string> parts, string key, int none, out int value)
        {
            value = none;
            return !parts.TryGetValue(key, out var text) || int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}
