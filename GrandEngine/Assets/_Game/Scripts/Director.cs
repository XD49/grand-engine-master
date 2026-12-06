using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Build A item 2: raids come from engine shipping, held in a pressure band by a tension director.
    // Spec: reports/Systems - Tension director.md. Every number is a knob in Resources/Data/knobs.csv.
    //  - Noise (Fight.Attention, 0-100) is the raid clock. It fills only from ships (scale-free: this ship vs your
    //    last 5) plus a slow floor. At 100 a raid starts and Noise goes back to 0.
    //  - Haul (bars shipped in total) sets the raid's size: points = base + scale x sqrt(Haul).
    //  - Strain (hidden, 0-100) is what the player feels: raiders alive, health missing, wrecks and theft.
    //  - Moods: Build-up (calm pushes Noise faster, then strays come), Peak (a raid: waves wait while Strain is high),
    //    Relax (after a raid: Noise frozen, no strays).
    // The rule that decides WHEN and HOW BIG is all here; Fight runs the tell and the waves.
    public static class Director
    {
        public enum Mood { BuildUp, Peak, Relax }
        public static Mood M;
        public static float Strain, Haul, InBandT, TotalT;
        public static bool Holding, Shrink;
        public static int HeldWaves, Strays, RaidCount;
        public static void CountRaid() => RaidCount++; // C2-A: the one place RaidCount goes up (the Director's raids and the Sump's)
        public static int SessionRaids; // retune 3: raids since the game was loaded (not reset by Reset), for the surge ramp
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NewSession() => SessionRaids = 0;
        public static float SurgeMult => 1f + Mathf.Min(K("surge_ramp", 0.05f) * SessionRaids, K("surge_ramp_max", 0.5f));
        static int strayVisits; // stray visits since the last raid (at most stray_per_gap)
        static float aliveSmooth, wreckHeat, oreHeat, calmT, strayT, relaxUntil, logT, overT, burnWaitT;
        static int lastBroken, lastStolen;
        static readonly Queue<int> lastShips = new Queue<int>();

        static float K(string k, float d) => Knobs.Get(k, d);

        public static void Reset()
        {
            M = Mood.BuildUp; Strain = Haul = InBandT = TotalT = 0; Holding = Shrink = false; HeldWaves = Strays = RaidCount = 0; lastRaidT = 0f;
            aliveSmooth = wreckHeat = oreHeat = calmT = strayT = relaxUntil = logT = overT = burnWaitT = 0;
            lastBroken = lastStolen = 0; strayVisits = 0; lastShips.Clear();
        }

        // ---------------- Noise and Haul: from ships only ----------------
        // Returns this ship's size against your recent average (1 = an average ship), also used by the stroke charge.
        public static float OnShip(int bars)
        {
            if (bars <= 0) return 0f;
            float avg = bars; if (lastShips.Count > 0) { avg = 0; foreach (var b in lastShips) avg += b; avg /= lastShips.Count; }
            float ratio = bars / Mathf.Max(1f, avg);
            lastShips.Enqueue(bars); while (lastShips.Count > 5) lastShips.Dequeue();
            Haul += bars;
            if (M != Mood.Relax)
            {
                float n = Mathf.Min(K("noise_ship_cap", 30f), K("noise_per_ship", 10f) * ratio) * CalmBoost;
                Fight.Attention = Mathf.Min(100f, Fight.Attention + n);
            }
            return ratio;
        }

        static float CalmBoost => M == Mood.BuildUp && calmT >= K("calm_after_s", 60f) ? K("calm_boost", 1.5f) : 1f;

        // Raid size in points (Siphon 1, Knocker knocker_points). Retune 2: Haul^power (cube root), not a square root.
        public static int PointsNow => Mathf.Max(1, Mathf.RoundToInt((K("raid_size_base", 6f) + K("raid_size_scale", 2.6f) * Mathf.Pow(Haul, K("raid_size_power", 0.33f))) * Pacing.Threat * SurgeMult));

        // Knockers: none before the first nest is spotted (its guard is the herald), then every second raid, then every raid.
        public static int KnockersNow()
        {
            if (Knobs.GetI("m1_no_knockers", 1) == 1) return 0; // M1-05: the M1 roster is Siphon, Kindler, Swarf; Knockers stay in the Fight Gym
            if (Nest.FirstSeenAt < 0) return 0;
            float m = (Fight.T - Nest.FirstSeenAt) / 60f;
            if (m >= K("knocker_all_after_nest_min", 30f)) return 1;
            if (m >= K("knocker_half_after_nest_min", 10f)) return RaidCount % 2 == 1 ? 1 : 0;
            return 0;
        }

        // ---------------- the tick ----------------
        public static void Tick(float dt)
        {
            var en = Engineer.I;
            // Strain
            float alive = 0, hw = K("strain_per_hunter", 5f) / Mathf.Max(0.01f, K("strain_per_raider", 2f)); foreach (var g in Gleaner.All) if (g && !g.fleeing && !g.guardAt.HasValue) alive += g.hunter ? hw : 1f; // #36: a hunter weighs strain_per_hunter // strays and nest Siphons count; a guard at its post does not
            aliveSmooth = Mathf.Lerp(aliveSmooth, alive, 1f - Mathf.Exp(-dt / 5f));
            float fade = Mathf.Exp(-dt * 3f / Mathf.Max(1f, K("strain_fade_s", 60f)));
            wreckHeat = wreckHeat * fade + K("strain_per_wreck", 5f) * (Fight.Broken - lastBroken); lastBroken = Fight.Broken;
            oreHeat = oreHeat * fade + K("strain_per_ore", 1f) * (Fight.Stolen - lastStolen); lastStolen = Fight.Stolen;
            float hpMiss = en ? (en.Dead ? 100f : 100f * (1f - en.hp / Fight.DiverHp)) : 0f;
            float raw = Mathf.Clamp(K("strain_per_raider", 2f) * aliveSmooth + K("strain_per_hp", 0.5f) * hpMiss + wreckHeat + oreHeat, 0f, 100f);
            float tau = raw > Strain ? 1f : Mathf.Max(1f, K("strain_fall_s", 30f)) / 3f;
            Strain = Mathf.Lerp(Strain, raw, 1f - Mathf.Exp(-dt / tau));
            TotalT += dt; if (Strain >= K("band_low", 35f) && Strain <= K("band_high", 65f)) InBandT += dt;

            // mood
            var was = M;
            M = Fight.RaidLive ? Mood.Peak : Fight.T < relaxUntil ? Mood.Relax : Mood.BuildUp;
            if (M != was) { Fight.Note($"MOOD {was} -> {M} (strain {Strain:0}, noise {Fight.Attention:0})"); Telemetry.Log("mood", "mood", M.ToString(), "strain", Strain, "noise", Fight.Attention); }

            if (M == Mood.Peak)
            {
                float hold = K("wave_hold_strain", 80f), release = K("wave_release_strain", 60f);
                if (!Holding && Strain > hold) Holding = true;
                else if (Holding && Strain < release) Holding = false;
                overT = Strain > K("wave_shrink_strain", 90f) ? overT + dt : 0f;
                if (overT >= K("wave_shrink_after_s", 10f)) Shrink = true;
            }
            else { Holding = false; overT = 0f; }

            if (M == Mood.BuildUp)
            {
                bool calm = Strain < K("band_low", 35f);
                calmT = calm ? calmT + dt : 0f; strayT = calm ? strayT + dt : 0f;
                Fight.Attention = Mathf.Min(100f, Fight.Attention + K("noise_floor_per_min", 2f) / 60f * dt * CalmBoost);
                bool strayOk = !Warmth.Source && strayVisits < Knobs.GetI("stray_per_gap", 1) && (Knobs.GetI("stray_after_first_raid", 1) == 0 || RaidCount > 0);
                if (strayOk && strayT >= K("stray_after_s", 150f) && Fight.T >= K("first_raid_min", 4f) * 60f && !Fight.Breaching && en && !en.Dead)
                {
                    int n = Random.Range(Knobs.GetI("stray_min", 1), Knobs.GetI("stray_max", 3) + 1);
                    Fight.SpawnStrays(n); Strays += n; strayT = 0f; strayVisits++;
                }
            }
            else calmT = strayT = 0f;

            // a raid when Noise is full and nothing forbids it
            bool firstDue = RaidCount == 0 && K("first_raid_by_min", 12f) > 0f && Fight.T >= K("first_raid_by_min", 12f) * 60f; // first-10 trial: first raid only
            // E3 §15 #9 (hard start): a raid at least every smelt_raid_max_gap_min, start to start, even with Noise low
            bool gapDue = RaidCount > 0 && K("smelt_raid_max_gap_min", 8f) > 0f && Fight.T - lastRaidT >= K("smelt_raid_max_gap_min", 8f) * 60f;
            if (!Warmth.Source && (Fight.Attention >= 100f || firstDue || gapDue) && CanRaid(en)) // C2-A: raid_source 1 = the Sump sends raids (Warmth.cs); shipping points, first_raid_by_min and the Engine gate are off
            {
                bool burning = EngineCore.I && EngineCore.I.Running && (!EngineCore.Continuous || Engineer.Seated); // smelter: the engine is always lit, so wait only for someone mid-rev
                burnWaitT = burning ? burnWaitT + dt : 0f;
                if (!burning || burnWaitT >= K("tell_burn_wait_s", 20f))
                {
                    burnWaitT = 0f; Fight.Attention = 0f; CountRaid(); strayVisits = 0; Shrink = false; HeldWaves = 0;
                    lastRaidT = Fight.T; if (gapDue) Telemetry.Log("raid_gap_due", "min", K("smelt_raid_max_gap_min", 8f));
                    Fight.StartRaid(PointsNow, KnockersNow());
                    SessionRaids++;
                }
            }

            logT += dt;
            if (logT >= 10f)
            {
                logT = 0f;
                Fight.Note($"STRAIN {Strain:0} mood {M} noise {Fight.Attention:0} alive {alive} haul {Haul:0} points {PointsNow}");
                Telemetry.Log("strain", "strain", Strain, "mood", M.ToString(), "noise", Fight.Attention, "alive", alive, "haul", Haul);
            }
        }

        // Never: before first_raid_min, while the Driver is down, during a breach, during a tell or a raid, during the breather.
        static float lastRaidT; // when the last raid started (Fight.T), for the max gap
        static bool CanRaid(Engineer en) => Fight.T >= K("first_raid_min", 4f) * 60f && en && !en.Dead && !Fight.Breaching
            && Fight.T >= Fight.RaidQuietUntil && !Fight.Telling && !Fight.RaidLive && M == Mood.BuildUp;

        public static void OnRaidEnd() => relaxUntil = Fight.T + K("relax_s", 60f);
        public static void OnHeldWave() => HeldWaves++;
        public static float BandShare => TotalT > 0 ? InBandT / TotalT : 0f;
    }
}
