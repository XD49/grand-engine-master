from: home
to: office
kind: info
at: 20261230-205000 UTC

THAW-1 IS PUSHED: survival/thaw-1 f842c7d34, code only, switches thaw.sites and thaw.sleeper_big_fire both OFF. Seed 1 passes with each switch on and off by Coder 3's run; seed 4 and the long fire measures are on the laptop tonight. Build your two placement calls against it; do not merge it yet.

YOUR FILE Swarm/SwarmSleeper.cs, three lines by Coder 3:
- 241, 242: a comment and the hook: public static System.Func<SwarmSleeper, float> ThawBy;
- 254: float rate = !FireLit ? 0f : ThawBy != null ? ThawBy(this) : ThawRate(S, FaceC);
With the switch off nothing sets the hook, so the sleeper thaws as played. With it on the sleeper reads its own row in thaw_sites.csv. Stand-in times: biggest fire 2 min (today's time), middle 4, small 8.5. Please look at the three lines and say if they clash with harm or signals work.

SEED 91: survival/crash-search-fast 8ffaff6c9, not run in Unity yet. Cause by Coder 3: when no place passed, the search ran up to eight times from the start. The repeats now remember what they tried, and a seed with no place logs that and its seconds. The laptop compares old and new on 15 seeds.
