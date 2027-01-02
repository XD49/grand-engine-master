using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;

[assembly: TablesFrom(typeof(GE.Survival.Shepherd.EnemyTables))]

namespace GE.Survival.Shepherd
{
    // Three tables of StreamingAssets/Tables. A new enemy, plate or tier is a row, no code line.
    //   enemies.csv         health: the body's. core_kill_part_chance: when it dies through the core, the chance that each other part is destroyed.
    //                       core_blast, core_blast_m: the harm and the reach of that blast.
    //   enemy_parts.csv     enemy: a row of enemies. kind: plate, component (a module), core, body, solid (iron: a round does nothing), head (a harder hit on the body, shepherd.head_crit_x) or lamp (can be shot out; nothing to take). health: the part's own (0 = none: core, body, solid).
    //                       part_x: a hit's number times this harms the part. body_x: times this harms the body. covers: the parts a plate lies over;
    //                       such a part is open when ONE plate over it is off; with a side named, only to a round that comes in at that side of the machine.
    //                       stops: each job that ends when it is lost (EnemyLife.Works): the
    //                       Shepherd's are blows, rail (planting its staff), wall, walk, life. Move a word to another row and that part does the job.
    //   shepherd_tiers.csv  health: the Shepherd's. walk_least, walk_most: rollers awake on patrol. wake_s: one blow each so many seconds.
    //                       cap: awake at once. wall: rollers in the guard wall.
    public static class EnemyTables
    {
        static void Tables() { foreach (var s in Specs()) TableReader.Define(s); }
        public static TableSpec[] Specs() => new[]
        {
            new TableSpec("enemies").Number("health", 1f, 100000f).Number("core_share", 0f, 5f).Number("core_kill_part_chance", 0f, 1f).Number("core_blast", 0f, 1000f).Number("core_blast_m", 0f, 50f).Text("source", 400, true),
            new TableSpec("enemy_parts").Text("enemy", 40).OptionalWord("kind", EnemyPart.Plate, EnemyPart.Component, EnemyPart.Core, EnemyPart.Body, EnemyPart.Solid, EnemyPart.Lamp, EnemyPart.Head).Number("health", 0f, 100000f).Number("part_x", 0f, 20f).Number("body_x", 0f, 20f).List("covers", 8).OptionalWord("side", EnemyPart.Front, EnemyPart.Back, EnemyPart.Left, EnemyPart.Right).List("stops", 8).Text("source", 400, true),
            new TableSpec("shepherd_tiers").Number("health", 1f, 100000f).Whole("walk_least", 0, 60).Whole("walk_most", 0, 60).Number("wake_s", 0.1f, 120f).Whole("cap", 0, 200).Whole("wall", 0, 60).Text("source", 400, true),
        };
    }

    public sealed class EnemyPart
    {
        public const string Plate = "plate", Component = "component", Core = "core", Body = "body", Solid = "solid", Lamp = "lamp", Head = "head"; // head: a hit on it is a harder hit on the body
        public const string Front = "front", Back = "back", Left = "left", Right = "right"; // the machine's own sides
        public string Id, Kind, Side; public string[] Stops; public float Health, PartX, BodyX; public string[] Covers; public int At;
    }

    public sealed class EnemyKind
    {
        public string Id; public float Health, CoreShare, CoreKillPartChance, CoreBlast, CoreBlastM; public EnemyPart[] Parts;
        readonly Dictionary<string, EnemyPart> by = new Dictionary<string, EnemyPart>();
        public EnemyPart this[string id] => by.TryGetValue(id, out var p) ? p : throw new KeyNotFoundException($"ENEMY {Id}: no part {id} in enemy_parts.csv");
        public EnemyPart CorePart => Parts.First(p => p.Kind == EnemyPart.Core);

        /// <summary>From the two tables. A row that cannot be right is an error at once, never a quiet guess</summary>
        public static EnemyKind From(Table enemies, Table parts, string id, Func<EnemyPart, float> plateHealth = null)
        {
            var r = enemies[id] ?? throw new KeyNotFoundException($"ENEMY {id}: no row in enemies.csv");
            var k = new EnemyKind { Id = id, Health = r.Number("health"), CoreShare = r.Number("core_share"), CoreKillPartChance = r.Number("core_kill_part_chance"), CoreBlast = r.Number("core_blast"), CoreBlastM = r.Number("core_blast_m") };
            k.Parts = parts.Rows.Where(p => p.Text("enemy") == id).Select((p, i) => new EnemyPart { Id = p.Id, At = i, Kind = p.Has("kind") ? p.Text("kind") : "", Health = p.Number("health"), PartX = p.Number("part_x"), BodyX = p.Number("body_x"), Covers = p.List("covers").ToArray(), Side = p.Has("side") ? p.Text("side") : "", Stops = p.List("stops").ToArray() }).ToArray();
            foreach (var p in k.Parts) { k.by[p.Id] = p; if (p.Kind == EnemyPart.Plate && p.Health <= 0f && plateHealth != null) p.Health = plateHealth(p); } // a plate with 0 in the table: worked out from the rifle's magazines
            if (k.Parts.Count(p => p.Kind == EnemyPart.Core) != 1 || k.Parts.Count(p => p.Kind == EnemyPart.Body) != 1) throw new InvalidOperationException($"ENEMY {id}: it needs one core and one body in enemy_parts.csv");
            if (k.CoreShare > 0f ? k.CorePart.PartX <= 0f : k.CorePart.BodyX <= 0f) throw new InvalidOperationException($"ENEMY {id}: nothing can hurt its core: with a core_share its core needs part_x, without one body_x");
            foreach (var p in k.Parts)
            {
                if (p.Kind.Length == 0) throw new InvalidOperationException($"ENEMY {p.Id}: no kind");
                if ((p.Kind == EnemyPart.Plate || p.Kind == EnemyPart.Component || p.Kind == EnemyPart.Lamp) && p.Health <= 0f) throw new InvalidOperationException($"ENEMY {p.Id}: a {p.Kind} needs health");
                if (p.Kind == EnemyPart.Solid && (p.BodyX > 0f || p.Health > 0f || p.Stops.Length > 0)) throw new InvalidOperationException($"ENEMY {p.Id}: solid iron takes no harm and does no job");
                if (p.Covers.Length > 0 && p.Kind != EnemyPart.Plate) throw new InvalidOperationException($"ENEMY {p.Id}: only a plate covers");
                foreach (var c in p.Covers) if (!k.by.ContainsKey(c)) throw new InvalidOperationException($"ENEMY {p.Id}: it covers {c}, which {id} has not");
            }
            return k;
        }
    }

    public sealed class ShepherdTier
    {
        public int Tier, WalkLeast, WalkMost, Cap, Wall; public float Health, WakeS;
        public static ShepherdTier From(Table t, int tier)
        {
            var r = t["tier_" + tier] ?? throw new KeyNotFoundException($"SHEPHERD: no row tier_{tier} in shepherd_tiers.csv");
            return new ShepherdTier { Tier = tier, Health = r.Number("health"), WalkLeast = r.Whole("walk_least"), WalkMost = Math.Max(r.Whole("walk_least"), r.Whole("walk_most")), WakeS = r.Number("wake_s"), Cap = r.Whole("cap"), Wall = r.Whole("wall") };
        }
    }
}
