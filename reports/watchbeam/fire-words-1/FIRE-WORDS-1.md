# FIRE-WORDS-1: what the fire says when he looks at it

Branch `survival/fire-words-1`, off build-1. Not merged; nothing of it enters the play build before the director's first play.
The words show only behind F12. This page replaces the one the Checker read at 8619e6590.

## Weak points first

0. **Standing: a gate result is not proof for the game.** All fire words gates (status, flicker, small fires) burn in the Playground.
   What differs from Survival_Loop, read from the two scenes and the code, not measured:

   | | Playground (the gates) | Survival_Loop (the game) |
   |---|---|---|
   | **how long wood lasts** (`fuelLastsMul`) | **x1** (the scene's value; the gate's log says "wood lasts x1.0") | **x3** (CampRig sets it from CampSettings at the start) |
   | joining sticks (`buildPlayRules`) | on: more than 3 loose sticks become 3 bundles | off |
   | wind eats the wood | added by the gate itself, x(1 + 0.25 per m/s) | the same, from the camp |
   | place | flat bare yard, no roof, no hull | valley snow; the hull fire lies in the crash's hull |
   | weather, wind, clock | set and held by the gate | the game's own |
   | day and cold | held at noon, cold held (the gate moves the clock) | run |
   | wood | the camp's logs and the gate's sticks | wreck wood, branches, what he finds |

   So **0.92 and 35 % were fitted to five fires whose wood burns three times as fast as the game's.** **The Lead has declared both void** until
   they are fitted again on five new burns at x3. The fire-status and flicker gate now take the wood life from CampSettings and join no sticks, and
   are red if that does not take (compiled, not run). Left open: the hull and its roof, the game's own weather and clock. The gate needs a
   held wind to compare a count with a burn, and a hull stand-in would be a new thing to build. The small-fires gate now sets x3 itself, from the camp's settings; its first run was at x1. Joins happened in every FIRE-STATUS and flicker log that was looked at (1 to 5 a run,
   the first always 6 pieces into 3 bundles).
   The night walks run in Survival_Loop, so they do have the game's values.
1. **One small fire was counted about 60 % too long.** Night walk, 01:25: a stick was fed, the count said 208 s, the flames were gone after
   about 130 s (04:05 to 04:09). At 04:05 it still said 91 s. The words were right only because dawn was 279 s away; with dawn 150 s away it
   would have said "Lasts the night" and been wrong. The gate's line 6 does not see this: it burns four big logs, never sticks.
   Cause not known. Wood that moved early in the burn does not explain it (the Checker's point; the first version of this page called it
   likely): the game counts again about every second on the wood as it lies. At 03:41 and 04:05 the pile already had 2 pieces, and the fresh
   counts still said 109 and 91 s. Then, within about 3 seconds, all flames went out, the pile went from 2 pieces to 1 and from 2.33 to
   1.44 kW. What put them out the log does not show (`walk_night_2.txt`).
   **No test or gate covers a small fire yet.** A gate for 1, 2 and 4 sticks and a log with sticks is written, not run.
2. **A sixth burn can break the numbers.** 0.92 and 35 % are the Lead's stand-ins, fitted to five burns. The cause is logs that move as they
   burn, which the count cannot know ahead. Five new runs with these numbers are queued; they are the proof, not the five below.
3. **It may say "Will not last the night" at a fire that just lasts.** Four of the five burns held longer than the count, by 18 to 34 %.
   At such a fire, with dawn between the count and the real end, the words are wrong on the safe side.
4. **The old 26.6 min burn is not explained.** The count said 14.1 min. It would still be red at 35 % (`gate_old_26min.txt`).
   In one earlier run two logs caught late (43 s). That did not come back in five runs and is not explained either.
5. **Two of my own tests were wrong.** Full FireScene and Fire tests at ab71f77f4: 200 of 208 passed, 2 failed, 6 gave no result.
   Failed: the crib on seed 1 (known, CRIB-1) and "a cold log adds nothing", which started from a fire with no flame. The 6 are the
   cold log test below 5 kW, where the test's fire never flames. Both changed in 9ef25cccc (test file only), **not run yet**. The cold log test
   now starts at 10, 7 and 5 kW instead of 2, 1.2 and 0.7, so it says nothing about a fire as small as the one in point 1 at its end.
6. **Worst frame over the 2.5 ms limit in four of the five runs** (2.42, 2.53, 2.61, 2.52, 2.52 ms). The share of a frame is now 2.2 ms instead of 2.5. Not measured yet with 2.2.
7. **Forced silence is up to 1.4 s.** If the game forgets a fire he is already looking at, the words are gone for 1.1 to 1.4 s. The gate makes
   this happen; it did not come up in the walks. Walking up to a fire: 0.0 s in all five runs.
8. The look test does not repeat the old fault at 0.6 kW (the old rule lost it 0 of 720 times there). The first walk does show it near there:
   08:18, 0.58 kW, 13.2 degrees by the old way, and the words are up.

9. **The counted end jumps by up to 153 s from one second to the next.** The cause is shown for all three jumps the gate caught (50, 103 and 154 s,
   one fire): **the logs settle by 2 to 9 cm.** Counted again with the wood lying as it lay a second before, the jump is gone (within 1 s); with
   the old wind, or the old state of the wood, it stays. So it is the fire's own rule, very touchy to how logs lie, and not a fault in the count's inputs.
   With dawn just inside those jumps the words would turn twice (a band of 140 s of dawns; worst case back in 3 s); at the dawn shown they turned 0 times.
   Limits: one fire, one run, wood life x1 and sticks joined (the Checker). Not proved for a gusty night. No more runs for it now (Lead). `facts/flicker_cause_run1.txt` (one run; a second is under way).
    **Proposed against it, not built:** (a) it says "Lasts the night" only when the count reaches past dawn by 10 % of the time to dawn (now 15 s);
    (b) a better word must hold 10 s before it shows; a worse one shows at once. Tried by arithmetic on the four long looks we have (every fifth
    second kept, wood life x1, so only a first guess); dawns, in seconds of width, at which the words turn twice or more:

    | rule | look 1 | look 2 | look 3 | look 4 |
    |---|---|---|---|---|
    | now | 137 | 0 | 8 | 114 |
    | hold 10 s only | 34 | 0 | 7 | 113 |
    | hold 60 s only | 31 | 0 | 7 | 105 |
    | margin 5 % only | 60 | 0 | 0 | 74 |
    | margin 8 % only | 9 | 0 | 0 | 19 |
    | **margin 10 % only** | **0** | **0** | **0** | **0** |

    So a waiting time alone does not do it; the margin does. The 10 s is for the "Catching." flash and is a guess, no run tests it.
    The price: a fire that would last by less than 10 % says "Will not last the night".
10. **The 70 frames without words and the 0.6 s of "Catching." did not come back** in that run, so their cause is still open.
    Its third look, at a fire near 1 kW, never ran because its count was 0 s.

## The five runs (19c2117a0, share 0.95, limits then 10 % long, 30 % short)

| run | count at 0.95, min | real, min | | gate | the same count at 0.92 |
|---|---|---|---|---|---|
| 1 | 13.3 | 15.7 | 16 % short | passed | 18 % short |
| 2 | 12.6 | 17.0 | 26 % short | passed | 28 % short |
| 3 | 15.2 | 13.5 | **12 % long** | **red** | 9 % long |
| 4 | 16.9 | 24.8 | **32 % short** | **red** | 34 % short |
| 5 | 13.3 | 15.9 | 16 % short | passed | 19 % short |

The last column is arithmetic on the same burns, not new runs. When the same wood is burnt again with the logs moved as they really moved,
the end comes within 0.1 min of the real one in four, and within 0.2 in run 2 (17.2 against 17.0). Wind and shelter do not close the gap.
Every line of all five runs, that second burn included: `gate_095_run1.txt` to `run5.txt`.

**For the balance sheet, two rows, both marked "fitted to five burns":** share of the count believed 0.92; line 6, too short allowed 35 %.

## What changed since 8619e6590

- **Empty words.** The cause was a new look, not a running count: looking away dropped the answer. A fire now keeps its last words while it
  still burns, has not lost its flame and has not fallen by more than a third. Gate line 7: a fire that burnt down while he was away never
  said "Lasts the night" (0 frames in five runs). In both new walks 0 of 121 readings were empty.
- **Counted before he looks.** Only the nearest fire within 10.5 m, again after 5 s. With 30 fires burning: 0.12 to 0.28 ms a frame on the
  mean, 2.42 to 2.61 ms in the worst frame.
- **Only wood that is already hot counts.** New logs were hot after 21 to 30 s in the five runs; until then it never said "Lasts the night".
  In those seconds he hears the log drop, sees it darken, wet wood smokes, and he hears it catch. What the fire should say then is a
  question for the director.
- **A cold log draws nothing from the count:** it fell by exactly the seconds that passed, in all five runs.
- **A flameless fire over 0.5 kW** gives new wood 90 s to flame, not 20. Test: a wet branch on 1.01 kW flamed after 48 s. With cold wood
  no longer counted this rule has no say in play over 0.5 kW, so such a fire says "Will not last the night", as the Lead ruled.
- **Each log with its own shelter** was tried and taken out: up to 16 % too long.
- Line 6 is a share of the real time, both ways. Words: "Embers. Will not last." and "Catching." stay stand-ins behind F12.

## Other gates

The gate was blind since e8fe272f2 put the words behind F12; mended in caedd3cea. No other gate reads anything that commit hid.
That is by reading the code, not by running them.

## Still to come

The five new gate runs, the full tests again, and how often the shown words turn back and forth on an edge night (measured only).

Facts: `facts/tests_2.txt` (with the commits of fw_t1 and fw_t3), `walk_night_2.txt`, `walk_low_2.txt`, `gate_095_run1..5.txt`, `gate_old_26min.txt`.
`gate_095_run1..5.txt` are from 19c2117a0. The other files without `_2` belong to 8619e6590.
