using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;

namespace GE.Survival.Gear
{
    public sealed class WeaponTypeRow
    {
        public string Id;
        public string Name;
        public int Pellets;
        public float FullM;
        public float FarM;
        public float FarX;
        public float SpreadDeg;
        public string Harm;
    }

    public sealed class WeaponRow
    {
        public string Id;
        public string Name;
        public WeaponTypeRow Type;
        public int Level;
        public float BaseMin;
        public float BaseMax;
        public float FireRate;
        public float ReloadS;
        public string Takes;
        public int ModSlots;
    }

    public sealed class MagazineRow
    {
        public string Id;
        public string Name;
        public string Family;
        public int Rounds;
        public IReadOnlyList<Effect> Gives;
    }

    public sealed class ModRow
    {
        public string Id;
        public string Name;
        public string Kind;
        public IReadOnlyList<string> Fits;
        public IReadOnlyList<Effect> Gives;
        // null: the weapon type's own
        public string Harm;
        public string About;

        public bool FitsType(string type) => Fits.Count == 0 || Fits.Contains(type);
    }

    public sealed class BonusRow
    {
        public string Id;
        public string Name;
        public Stat Stat;
        public Step Step;
        public float Least;
        public float Most;
        public float Weight;
        public IReadOnlyList<string> Fits;
    }

    // All weapon, magazine, mod and bonus rows, read once. World data: the same for every player, never changed in play.
    // A row that names something that is not there is left out and told in Faults; the others stay.
    // No static holds it: whoever makes the world makes one and hands it on.
    public sealed class GearBook
    {
        public readonly Dictionary<string, WeaponTypeRow> Types = new Dictionary<string, WeaponTypeRow>();
        public readonly Dictionary<string, WeaponRow> Weapons = new Dictionary<string, WeaponRow>();
        public readonly Dictionary<string, MagazineRow> Magazines = new Dictionary<string, MagazineRow>();
        public readonly Dictionary<string, ModRow> Mods = new Dictionary<string, ModRow>();
        public readonly Dictionary<string, BonusRow> Bonuses = new Dictionary<string, BonusRow>();
        public readonly List<string> Faults = new List<string>();
        readonly Dictionary<string, MagazineRow> plain = new Dictionary<string, MagazineRow>();

        /// <summary>`table` gives a table by its name: TableReader.Get in play</summary>
        public GearBook(Func<string, Table> table)
        {
            foreach (var r in table("weapon_types").Rows)
                Types[r.Id] = new WeaponTypeRow
                {
                    Id = r.Id,
                    Name = r.Text("name"),
                    Pellets = r.Whole("pellets"),
                    FullM = r.Number("full_m"),
                    FarM = r.Number("far_m"),
                    FarX = r.Number("far_x"),
                    SpreadDeg = r.Number("spread_deg"),
                    Harm = r.Text("harm"),
                };
            foreach (var r in table("magazines").Rows)
                ReadMagazine(r);
            foreach (var r in table("weapons").Rows)
                ReadWeapon(r);
            foreach (var r in table("mods").Rows)
                ReadMod(r);
            foreach (var r in table("bonuses").Rows)
                ReadBonus(r);
        }

        void ReadMagazine(TableRow r)
        {
            if (!Effects("magazines", r, out var gives))
                return;
            var m = new MagazineRow
            {
                Id = r.Id,
                Name = r.Text("name"),
                Family = r.Text("family"),
                Rounds = r.Whole("rounds"),
                Gives = gives,
            };
            Magazines[r.Id] = m;
            if (!plain.ContainsKey(m.Family))
                plain[m.Family] = m;
        }

        void ReadWeapon(TableRow r)
        {
            if (!Types.TryGetValue(r.Text("type"), out var type))
            {
                Fault("weapons", r.Id, $"no weapon type {r.Text("type")}");
                return;
            }
            if (!plain.ContainsKey(r.Text("takes")))
            {
                Fault("weapons", r.Id, $"no magazine of the family {r.Text("takes")}");
                return;
            }
            if (r.Number("base_min") > r.Number("base_max"))
            {
                Fault("weapons", r.Id, "base_min is above base_max");
                return;
            }
            Weapons[r.Id] = new WeaponRow
            {
                Id = r.Id,
                Name = r.Text("name"),
                Type = type,
                Level = r.Whole("level"),
                BaseMin = r.Number("base_min"),
                BaseMax = r.Number("base_max"),
                FireRate = r.Number("fire_rate"),
                ReloadS = r.Number("reload_s"),
                Takes = r.Text("takes"),
                ModSlots = r.Whole("mod_slots"),
            };
        }

        void ReadMod(TableRow r)
        {
            if (!Effects("mods", r, out var gives) || !KnownTypes("mods", r))
                return;
            Mods[r.Id] = new ModRow
            {
                Id = r.Id,
                Name = r.Text("name"),
                Kind = r.Text("kind"),
                Fits = r.List("fits"),
                Gives = gives,
                Harm = r.Has("harm") ? r.Text("harm") : null,
                About = r.Text("about"),
            };
        }

        void ReadBonus(TableRow r)
        {
            if (!KnownTypes("bonuses", r))
                return;
            if (!Effect.Name(r.Text("effect"), out var stat, out var step))
            {
                Fault("bonuses", r.Id, $"\"{r.Text("effect")}\" is not stat.step");
                return;
            }
            if (r.Number("least") > r.Number("most"))
            {
                Fault("bonuses", r.Id, "least is above most");
                return;
            }
            Bonuses[r.Id] = new BonusRow
            {
                Id = r.Id,
                Name = r.Text("name"),
                Stat = stat,
                Step = step,
                Least = r.Number("least"),
                Most = r.Number("most"),
                Weight = r.Number("weight"),
                Fits = r.List("fits"),
            };
        }

        bool Effects(string table, TableRow r, out List<Effect> into)
        {
            into = new List<Effect>();
            foreach (var word in r.List("gives"))
            {
                if (!Effect.Read(word, out var e))
                {
                    Fault(table, r.Id, $"\"{word}\" is not stat.step:number");
                    return false;
                }
                into.Add(e);
            }
            return true;
        }

        bool KnownTypes(string table, TableRow r)
        {
            foreach (var type in r.List("fits"))
                if (!Types.ContainsKey(type))
                {
                    Fault(table, r.Id, $"fits {type}, which is no weapon type");
                    return false;
                }
            return true;
        }

        void Fault(string table, string id, string what) => Faults.Add($"TABLE {table}.csv: {id} is left out: {what}");

        /// <summary>The plain magazine of a family: its first row</summary>
        public MagazineRow PlainMagazine(string family) => plain.TryGetValue(family, out var m) ? m : null;

        /// <summary>A new weapon, empty, without mods. Null: there is no such row</summary>
        public Weapon Make(string row, ThingId id, string rarity = "normal") =>
            Weapons.ContainsKey(row) ? new Weapon(this, row, id, rarity) : null;
    }
}
