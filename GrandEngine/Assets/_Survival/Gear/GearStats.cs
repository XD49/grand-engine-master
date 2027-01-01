using System;
using System.Collections.Generic;
using System.Globalization;

namespace GE.Survival.Gear
{
    // What a magazine, a mod or a bonus can change. The names are the words of the tables.
    public enum Stat
    {
        // of one shot, all its pellets together
        damage,
        // shots a second
        fire_rate,
        // seconds
        reload,
        // in one magazine
        rounds,
        // metres with full damage
        reach,
        // degrees
        spread,
        // time to raise and to swap, as a share of today's
        raise,
        // bodies it goes on through after the first
        pierces,
        // what is left of the damage for each next body
        pierced,
        shots_a_pull,
        rounds_a_shot,
        // magazines one reload takes from the pack
        mags_a_load,
    }

    public enum Step
    {
        // on top of the base: +4
        added,
        // all of them summed, then once: 0.25 and 0.15 make x1.40
        increased,
        // each by itself: 0.30 makes x1.30, -0.20 makes x0.80
        more,
    }

    public readonly struct Effect
    {
        public readonly Stat Stat;
        public readonly Step Step;
        public readonly float By;

        public Effect(Stat stat, Step step, float by)
        {
            Stat = stat;
            Step = step;
            By = by;
        }

        /// <summary>"damage.more:0.3"</summary>
        public static bool Read(string word, out Effect e)
        {
            e = default;
            int at = word.IndexOf(':');
            if (at < 0 || !Name(word.Substring(0, at), out var stat, out var step))
                return false;
            if (!float.TryParse(word.Substring(at + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float by))
                return false;
            if (float.IsNaN(by) || float.IsInfinity(by))
                return false;
            e = new Effect(stat, step, by);
            return true;
        }

        /// <summary>"damage.more", a bonus row's effect: its number is rolled</summary>
        public static bool Name(string word, out Stat stat, out Step step)
        {
            stat = default;
            step = default;
            var p = word.Split('.');
            return p.Length == 2 && Word(p[0], out stat) && Word(p[1], out step);
        }

        // Enum.TryParse alone would take "3" too
        static bool Word<T>(string word, out T value) where T : struct, Enum =>
            Enum.TryParse(word, false, out value) && value.ToString() == word;
    }

    // (base + every added) x (1 + every increased) x each (1 + more). Never below 0.
    public static class GearStats
    {
        public static float Of(Stat stat, float from, IReadOnlyList<Effect> effects)
        {
            float added = 0f;
            float increased = 0f;
            float more = 1f;
            foreach (var e in effects)
            {
                if (e.Stat != stat)
                    continue;
                if (e.Step == Step.added)
                    added += e.By;
                else if (e.Step == Step.increased)
                    increased += e.By;
                else
                    more *= Math.Max(0f, 1f + e.By);
            }
            return Math.Max(0f, (from + added) * Math.Max(0f, 1f + increased) * more);
        }

        public static int Whole(Stat stat, int from, IReadOnlyList<Effect> effects) =>
            (int)Math.Round(Of(stat, from, effects), MidpointRounding.AwayFromZero);
    }

    // What a weapon does as it stands now: its row, the loaded magazine, its mods and its bonuses together.
    // The harm is only named here. The target takes its material's share of it (Items/Harm.cs), once.
    public sealed class GunNumbers
    {
        public float DamageMin;
        public float DamageMax;
        public float FireRate;
        public float ReloadS;
        public float FullM;
        public float FarM;
        public float FarX;
        public float SpreadDeg;
        public float RaiseX;
        public int Pellets;
        public int ShotsAPull;
        public int RoundsAShot;
        public int Pierces;
        public float PiercedX;
        public int MagsALoad;
        public int RoundsInOne;
        public string Harm;

        /// <summary>With all its magazines in</summary>
        public int Rounds => RoundsInOne * MagsALoad;
        public float Damage => (DamageMin + DamageMax) * 0.5f;
        public float DamageASecond => Damage * FireRate;
        /// <summary>The damage one magazine out of the pack carries</summary>
        public float DamageInOne => Damage * RoundsInOne / RoundsAShot;
        /// <summary>One shot's damage. u from 0 to 1 is drawn by whoever owns the world, so every player sees the same hit</summary>
        public float Roll(float u) => DamageMin + (DamageMax - DamageMin) * Math.Min(1f, Math.Max(0f, u));
        /// <summary>The share that is left at this distance</summary>
        public float AtX(float metres)
        {
            if (metres <= FullM)
                return 1f;
            if (metres >= FarM)
                return FarX;
            return 1f + (FarX - 1f) * (metres - FullM) / (FarM - FullM);
        }
        /// <summary>The share the nth body in the way takes, the first is 0</summary>
        public float ThroughX(int body) => body > Pierces ? 0f : (float)Math.Pow(PiercedX, body);
    }
}
