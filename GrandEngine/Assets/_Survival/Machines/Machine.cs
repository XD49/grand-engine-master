using System;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Gear;

namespace GE.Survival.Machines
{
    // What one hit did. The game shows it: the spark, the flinch, the plate that flies off
    public struct HitDone
    {
        /// <summary>The part or plate that took it; null: the bare body</summary>
        public string Took;
        /// <summary>Taken from the body's health</summary>
        public float Body;
        public bool PlateBroke;
        public bool PartLost;
        /// <summary>It halts now, for so long. 0: this hit does not stop it</summary>
        public float StopS;
        /// <summary>Away from the hit. 0: no push</summary>
        public float PushM;
        public bool BiteBroken;
        public bool Died;
        public bool CoreKill;
    }

    // One machine's health, plates, parts and stops. All of it is the world's: two players who shoot it share them, and each hit names its player.
    // It knows no weapon and no number of rounds: a hit comes with its damage and its kind of harm. Where the hit landed is the caller's to say.
    public sealed class Machine
    {
        public readonly MachineBook Book;
        public readonly MachineRow Row;
        public readonly int Tier;
        readonly Dictionary<string, float> left = new Dictionary<string, float>();
        readonly List<string> saved = new List<string>();
        double stopUntil = double.NegativeInfinity;
        double nextStop = double.NegativeInfinity;
        double nextPush = double.NegativeInfinity;

        public float Health { get; private set; }
        public bool Dead => Health <= 0f;
        /// <summary>The player whose hit killed it; -1: it lives</summary>
        public int KilledBy { get; private set; } = -1;
        /// <summary>After its death: the parts that are whole and still work</summary>
        public IReadOnlyList<string> Saved => saved;
        /// <summary>The same as things: an id for each</summary>
        public IEnumerable<string> Gives => saved.Select(id => Row.Part(id).Gives);

        public Machine(MachineBook book, string row, int tier = 1)
        {
            Book = book;
            Row = book.Machines[row];
            Tier = tier;
            float x = (float)Math.Pow(Row.TierX, tier - 1);
            Health = Row.Health * x;
            foreach (var p in Row.Parts)
                if (p.Kind != PartKind.core)
                    left[p.Id] = p.Health * x;
        }

        public float LeftOf(string part) => left.TryGetValue(part, out float v) ? v : 0f;
        public bool Lost(string part) => Row.Part(part) != null && (left.TryGetValue(part, out float v) ? v <= 0f : coreLost);
        bool coreLost;
        public bool Stopped(double now) => now < stopUntil;

        /// <summary>No plate over it, or one of them is gone. From which side the gap is, the shape of the machine says</summary>
        public bool Open(string part)
        {
            bool any = false;
            foreach (var plate in Row.Over(part))
            {
                if (left[plate.Id] <= 0f)
                    return true;
                any = true;
            }
            return !any;
        }

        /// <summary>place: the part or plate that is hit, null or a word it does not have: the bare body. harm: bullet, blast, cut or crush.
        /// seed: the world's, drawn from only when the machine dies. opening: he hits it through a hole that is no plate's (the charger's vent)</summary>
        public HitDone Hit(string place, float damage, string harm, int player, double now, ulong seed, bool opening = false)
        {
            var d = new HitDone();
            if (Dead || !(damage > 0f))
                return d;
            var part = place == null ? null : Row.Part(place);
            // what is behind whole plates is not reached: the first of them takes it
            if (part != null && part.Kind != PartKind.plate && !opening && !Open(part.Id))
                part = Row.Over(part.Id).First();
            // gone: what is behind it is the body
            if (part != null && left.TryGetValue(part.Id, out float has) && has <= 0f)
                part = null;
            d.Took = part?.Id;
            float took = damage * Book.Share(part?.Material ?? MachineBook.Body, harm);
            if (part?.Kind == PartKind.plate)
            {
                left[part.Id] -= took;
                if (left[part.Id] > 0f)
                    return d;
                d.PlateBroke = true;
                d.StopS = Row.StaggerS;
                stopUntil = Math.Max(stopUntil, now + Row.StaggerS);
                return d;
            }
            if (part?.Kind == PartKind.part)
            {
                left[part.Id] -= took;
                d.PartLost = left[part.Id] <= 0f;
            }
            bool core = part?.Kind == PartKind.core;
            d.Body = Math.Min(Health, took);
            Health -= d.Body;
            if (Health <= 0f)
            {
                Health = 0f;
                d.Died = true;
                d.CoreKill = core;
                KilledBy = player;
                Die(core, seed);
                return d;
            }
            d.BiteBroken = Row.HitBreaksBite;
            if (Row.StopS > 0f && now >= nextStop)
            {
                d.StopS = Row.StopS;
                stopUntil = Math.Max(stopUntil, now + Row.StopS);
                nextStop = now + Row.StopS + Row.RestS;
            }
            if (core && Row.PushM > 0f && now >= nextPush)
            {
                d.PushM = Row.PushM;
                nextPush = now + Row.StopS + Row.RestS;
            }
            return d;
        }

        // through the core: the core is lost, and each other part by chance. Any other way: all that he did not shoot is whole.
        // A whole part is still not sure to work. Plates are never ruined by the core
        void Die(bool core, ulong seed)
        {
            coreLost = core;
            for (int i = 0; i < Row.Parts.Count; i++)
            {
                var p = Row.Parts[i];
                if (Lost(p.Id))
                    continue;
                if (core && p.Kind == PartKind.part && Draws.Of(seed, 2 * i) < Row.CoreSpoils)
                {
                    left[p.Id] = 0f;
                    continue;
                }
                if (p.Gives != null && Draws.Of(seed, 2 * i + 1) < p.Works)
                    saved.Add(p.Id);
            }
        }
    }
}
