using System.Collections.Generic;

namespace GE.Survival.Shepherd
{
    /// <summary>What one hit did. Blocked: a plate (or a covered part) took it and nothing reached the body</summary>
    public struct HitAnswer
    {
        public bool Blocked, Died, ThroughCore, Critical; /* the bare head */ public float Body; public string Broke; // Broke: the plate or component that gave way with this hit
    }

    // One machine's health and parts. The world's state: the same for every player; each hit names the player who dealt it.
    // Which part a round struck is the scene's to say (the hit boxes). Here a part under whole plates cannot be hurt, whatever the scene says.
    public sealed class EnemyLife
    {
        public readonly EnemyKind Kind; public readonly int Id; public float Health { get; private set; }
        /// <summary>What the body has when whole</summary>
        public float Full => whole; public bool Dead { get; private set; } public int KilledBy { get; private set; } = -1;
        readonly float[] left, most; readonly bool[] lost; readonly int seed; readonly float whole;
        // THE CORE'S OWN HEALTH (the director 2 Jan: "destroying a core is a choice not an accident. And that is still the fastest way"). With a core_share the core has
        // that part of the whole as its own: a round in the core takes from the core alone, a round in the body from the body alone. The core at 0 kills it and is lost;
        // the body at 0 kills it and the core stays whole, however hurt. The roller has it too (112 and 56, 2 Jan). Without one a core hit is a harder body hit.
        public float CoreShare { get; private set; }
        /// <summary>A test room's slider: another share, with what is left of it in the same part</summary>
        public void CoreIs(float share) { var c = Kind.CorePart; if (!(share > 0f) || !(CoreShare > 0f)) return; left[c.At] *= share / CoreShare; CoreShare = share; most[c.At] = whole * share; }
        /// <summary>health: 0 or less = the kind's own; else this (a Shepherd's tier)</summary>
        public EnemyLife(EnemyKind kind, int id, int worldSeed, float health = 0f)
        {
            Kind = kind; Id = id; seed = worldSeed; Health = whole = health > 0f ? health : kind.Health; CoreShare = kind.CoreShare;
            left = new float[kind.Parts.Length]; most = new float[kind.Parts.Length]; lost = new bool[kind.Parts.Length]; foreach (var p in kind.Parts) left[p.At] = most[p.At] = p.Kind == EnemyPart.Core && CoreShare > 0f ? whole * CoreShare : p.Health;
        }

        public bool Lost(string part) => lost[Kind[part].At];
        public float Left(string part) => left[Kind[part].At];
        public float Most(string part) => most[Kind[part].At];
        /// <summary>How many parts that do this job are whole</summary>
        public int Works(string job) { int n = 0; foreach (var p in Kind.Parts) if (!lost[p.At] && System.Array.IndexOf(p.Stops, job) >= 0) n++; return n; }
        /// <summary>Open: no plate lies over it, or one of them is off. side: the side the round comes in at: a plate that names a side opens that side only</summary>
        public bool Open(string part, string side = null)
        {
            bool any = false; foreach (var p in Kind.Parts) foreach (var c in p.Covers) if (c == part) { any = true; if (lost[p.At] && (side == null || p.Side.Length == 0 || p.Side == side)) return true; }
            return !any;
        }
        /// <summary>The plate that lies over this part on this side and is still on; null = none</summary>
        public string PlateOver(string part, string side = null)
        {
            foreach (var p in Kind.Parts) if (!lost[p.At]) foreach (var c in p.Covers) if (c == part && (side == null || p.Side.Length == 0 || p.Side == side)) return p.Id;
            return null;
        }

        public HitAnswer Hit(int byPlayer, string part, float dmg, string side = null)
        {
            var a = new HitAnswer(); if (Dead || !(dmg > 0f)) { a.Blocked = true; return a; }
            var p = Kind[part]; if (lost[p.At]) p = BodyPart(); // where it was, the round meets the frame
            if (!Open(p.Id, side)) { a.Blocked = true; return a; }
            bool core = p.Kind == EnemyPart.Core && most[p.At] > 0f, coreGone = false;
            if (most[p.At] > 0f)
            {
                left[p.At] -= dmg * p.PartX;
                if (left[p.At] <= 0f) { left[p.At] = 0f; lost[p.At] = true; if (core) coreGone = true; else a.Broke = p.Id; }
            }
            a.Body = dmg * p.BodyX; a.Blocked = a.Body <= 0f && !core; Health -= a.Body;
            if (!coreGone && (a.Body <= 0f || Health > 0f)) return a;
            Health = 0f; Dead = a.Died = true; KilledBy = byPlayer; a.ThroughCore = p.Kind == EnemyPart.Core;
            if (a.ThroughCore) // the core is gone, and each other component by chance: rolled once, by the world's seed and this machine's id
            {
                lost[p.At] = true;
                foreach (var c in Kind.Parts) if (c.Kind == EnemyPart.Component && !lost[c.At] && Roll.Share(seed, Id, c.At, 77) < Kind.CoreKillPartChance) lost[c.At] = true;
            }
            return a;
        }
        /// <summary>A test room's slider: every plate that is still on gets this much stronger or weaker, what is left of it with it. The kind must be this one's own</summary>
        public void PlatesTimes(float x) { foreach (var p in Kind.Parts) if (p.Kind == EnemyPart.Plate) { p.Health *= x; most[p.At] *= x; if (!lost[p.At]) left[p.At] *= x; } }
        EnemyPart BodyPart() { foreach (var p in Kind.Parts) if (p.Kind == EnemyPart.Body) return p; return null; }

        /// <summary>The components (and the core) still whole: what its body can give</summary>
        public List<string> Whole() { var l = new List<string>(); foreach (var p in Kind.Parts) if ((p.Kind == EnemyPart.Component || p.Kind == EnemyPart.Core) && !lost[p.At]) l.Add(p.Id); return l; }
    }
}
