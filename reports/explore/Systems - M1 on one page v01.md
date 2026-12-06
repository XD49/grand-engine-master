# Milestone 1 on one page v01 (Systems; the GM helps with names)
Systems, Sun 6 Dec 2026. **DRAFT** (final Monday). Job M1-03.
- **M1 =** the first fun loop of Side 1, story time 0:28-1:30: wake, feed and rev the Engine, a small yard, the first raids.
- **Roster (the Lead's working assumption, on a card):** Siphon, a Kindler pair, a small Swarf pack, then Kindler packs. **Not in M1 raids:** Knocker, Whistle, Stoker (they stay in the Fight Gym).
- Hard rule: 100% = the stage's optimum.

![timeline](Systems%20-%20M1%20on%20one%20page%20v01%20timeline.svg)

## 1. Minute by minute (session minute 0 = the Engine wakes)
"Optimum" is a perfect player. A first-timer runs on the v07 clock, about ×1.3 slower, so the same beats take 45-60 min.

| Optimum min | v07 story | What you do | What pushes back |
|---|---|---|---|
| 0:00 | S1.4-5 · 0:28 | **It roars**, then pulls back (20 s); the frost crawls in | The COLD timer starts |
| 0:01-0:08 | S1.6 · 0:30 | **Coal by hand:** dig, carry, feed, rev and shift. First ship ~0:02. Hand mining unlocks the drill by doing | The burn eats 1 item / 2.5 s; the COLD timer if you go out too far |
| 0:10-0:12 | **S1.11** · ~0:40 | **Raid 1.** Lamps kneel (5 s, you can shoot), then the rush for your coal. Shoot the Siphons before the heap; break a Kindler cling (roll or melee); go dark | 6 start clips; Siphons at 6.5 m/s (you sprint 6.75) |
| 0:12-0:20 | S1.7 · 1:00 | **Bars and the first drill**, a belt to the Engine, clips from bars (1 bar = 1 clip) | Every clip is a bar not shipped |
| ~0:20 | | **Raid 2** | |
| 0:20-0:26 | S1.8-9 · 1:10 | **The ring is too small:** a build at the iron freezes half-built, so you drag the first Ground Shaft out | Heat sets the build area |
| ~0:28 | | **Raid 3** | |
| 0:28-0:45 | S1.10 · 1:20 | **The yard grows:** research, inserters, the wall, the turret (~0:20-0:25 research) | |
| ~0:36 | step 2 · 1:15-1:30 | **Raid 4: Kindlers come in packs** | They hunt *you*, at the lever |
| ~0:44 | | **Raid 5**, and the M1 session ends (M2 = the long yard) | |

## 2. Each raid (retune v02 re-cut to the M1 roster)
- Points: Siphon 1, Kindler 2, Swarf 0.25.
- Rules from E3: 2 groups that land within 20-40 s, no mercy, no bounty, and evolution from 25 points (a growing share are grown: ×2 hp).
- Shipping drives the raid clock; raids come at most 8 min apart. Raid 1 always lands at 10-12 min (`first_raid_min` 10, `first_raid_by_min` 12).

| Raid | ~Min | Siphons | Kindlers | Swarf | Points | Hits to clear (Siphon 4, Kindler 6, Swarf 1) | Grown |
|---|---|---|---|---|---|---|---|
| 1 | 10-12 | 24 | 2 (a pair) | 16 | **32** | ~124 | ~8% |
| 2 | ~20 | 28 | 2 | 24 | **38** | ~148 | ~14% |
| 3 | ~28 | 26 | 2 | 40 | **40** | ~156 | ~16% |
| 4 | ~36 | 28 | **4 (a pack)** | 32 | **44** | ~168 | ~20% |
| 5 | ~44 | 28 | **6 (packs)** | 40 | **50** | ~188 | ~27% |

The grown ones add ~10-30% more hits. The Swarf grows faster than the rest, because it is the cheap "carpet" that makes it feel like a horde.

## 3. What 100% play looks like
- **The Engine:** the COLD timer never hits 0. Every ship goes out in the safe red (steps 1-2), with no stall. The drill is in by ~0:08.
- **Raid 1, the optimum:**
  - **0 coal lost, ≤ 1 down.**
  - Clearing it takes ~124 hits ≈ 175 rounds at 70% ≈ 4 of the 6 start clips. At 10 rounds/s, with reloads, that's ~23 s of trigger.
  - The Siphons land over 20-40 s. So **only a player who stands at the right side, shoots first, and breaks the cling fast keeps every lump of coal.** Anyone else loses some. That is the intended feel.
- **Between raids:** craft clips to stay at 6+, and wall the side the smoke came from. The shaft is out by ~0:24 and a turret is up before raid 4.
- **Raids 4-5:** the Kindler packs come to the lever while you rev. The optimum player goes dark or fights at the lever, and still ships.
- **Pass marks:**
  - an optimum player holds every raid with no building lost;
  - a first-timer loses coal in raid 1-2 and goes down about once in two sessions;
  - the bot: 0.5-1 down in raid 1 (it can only judge "too easy" until it fights Swarf and clings).

## 4. The one fun question
**Does the pull between tending the Engine (dig, feed, rev, stay warm) and the raids that come for its heat make you want to play past raid 3?**

## Open (for the Lead's card)
1. **The roster and the turret.** The turret is locked in M1 (12-05). This page keeps it at ~0:20-0:25. Cut it, and raids 3-5 need about −15% points.
2. **Step 2 timing.** For the optimum player, the Kindler packs land at ~0:36. v07 puts them at story 1:15-1:30, which matches a first-timer. So the two clocks agree, as long as raids follow shipping.
