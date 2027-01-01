using System;
using System.Collections.Generic;

namespace GE.Survival.Gear
{
    // One shot that left the gun. Everything drawn for it comes from its seed, so every player's PC works out the same pellets and the same damage.
    public readonly struct Shot
    {
        public readonly GunNumbers Gun;
        /// <summary>1, or less when the gun had fewer rounds than a shot takes</summary>
        public readonly float Share;
        public readonly ulong Seed;

        public Shot(GunNumbers gun, float share, ulong seed)
        {
            Gun = gun;
            Share = share;
            Seed = seed;
        }

        /// <summary>All its pellets together, near, on the first body</summary>
        public float Damage => Gun.Roll(Draw(0)) * Share;

        /// <summary>What one pellet does to the nth body in its way (the first is 0) at this distance. 0: it does not get that far</summary>
        public float Hit(int body, float metres) => Damage / Gun.Pellets * Gun.ThroughX(body) * Gun.AtX(metres);

        /// <summary>Where a pellet goes, in degrees to the right and up from where he aims. bloomDeg comes on top, aimX is the share left when he aims</summary>
        public (float right, float up) Pellet(int i, float bloomDeg = 0f, float aimX = 1f)
        {
            // the root spreads them evenly over the round, not in a heap in the middle
            double r = Math.Sqrt(Draw(1 + 2 * i)) * (Gun.SpreadDeg + bloomDeg) * aimX;
            double a = Draw(2 + 2 * i) * 2.0 * Math.PI;
            return ((float)(Math.Cos(a) * r), (float)(Math.Sin(a) * r));
        }

        // the nth number of this shot, from 0 up to 1
        float Draw(int n)
        {
            unchecked
            {
                ulong x = Seed + (ulong)(n + 1) * 0x9E3779B97F4A7C15UL;
                x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL;
                x = (x ^ (x >> 27)) * 0x94D049BB133111EBUL;
                x ^= x >> 31;
                return (x >> 40) / (float)(1 << 24);
            }
        }
    }

    // When the gun in his hands fires. One player's, never saved. It knows no weapon type: one round, a burst and two shells are all in the numbers.
    // Held, every gun goes on firing at its own rate. Pressing faster than that gains nothing.
    public sealed class Trigger
    {
        // a stand-in: inside a burst the rounds come this much closer together, and the pause after it makes up for it
        public const float InBurstX = 0.5f;
        // a slow frame fires what it owes, but never more than this
        public const int MostAFrame = 3;

        double next;
        // rounds still to come of the burst he began
        int owed;
        bool was;

        /// <summary>A burst is under way</summary>
        public bool Busy => owed > 0;

        /// <summary>He reloads, swaps, falls or dives: the rest of a burst does not come. The wait for the next shot stays</summary>
        public void Stop()
        {
            owed = 0;
            was = false;
        }

        /// <summary>Every frame. The shots that leave now are added to `shots`, and their rounds are taken out of the gun. seed: from whoever owns the world</summary>
        public void Tick(Weapon w, double now, bool held, Func<ulong> seed, List<Shot> shots)
        {
            var n = w?.Numbers;
            if (n == null || n.FireRate <= 0f)
            {
                Stop();
                return;
            }
            // he begins to fire: nothing is owed for the time before
            if (!was && owed == 0)
                next = Math.Max(next, now);
            was = held;
            double round = 1.0 / n.FireRate;
            double close = n.ShotsAPull > 1 ? round * InBurstX : 0.0;
            double rest = round * n.ShotsAPull - close * (n.ShotsAPull - 1);
            int fired = 0;
            while (fired < MostAFrame && next <= now && (held || owed > 0))
            {
                if (owed == 0)
                    owed = n.ShotsAPull;
                float share = w.Shoot();
                if (share <= 0f)
                {
                    owed = 0;
                    break;
                }
                shots.Add(new Shot(n, share, seed()));
                fired++;
                owed--;
                next += owed > 0 ? close : rest;
            }
            if (fired == MostAFrame)
                next = Math.Max(next, now);
        }
    }
}
