# WORLD-CW-18: crash fires as heat stops, patrol sound, fight spots, wreck search, health at 0 warmth

Coder 3, 12-23. Branch `claude/coder3-crash-watcher-460f05`. Master switch still OFF.
Bot facts: `reports/world/crash-watcher/facts20_seed1..3.txt` (new run `-cw20`), `facts19*_seed*.txt`, `facts12worked_patrol_seed1..3.txt`.

## Update after the Lead's rulings (CW-18b, 12-23)

This part replaces gaps 1, 2 and 3 and the "flames ended" and "warm ring" columns below.

**Gaps**
1. **Gap 1 below was wrong.** F7 did not make the fed hull night easy. It was already easy at CW-17, before F7 burned: lowest warmth 91 / 88 / 92 on seeds 1-3. The low comes at 01:30-04:00, after F7 is out at midnight.
2. **The warm ring after the flames is not a steady 60 game minutes.** It lasts 19 to 115, about 65 in the middle. Shortest: seed 2, F10 (19) and F8 (25). Longest: seed 1 F9 and seed 2 F3 (115).
3. **The hour hold overrules the fire's own burn.** 10 game minutes past its hour, what still flames of the wood a crash fire was laid with drops to embers. Wood he adds is never touched. Setting `fireLateMin`, below 0 = off.
4. **The sound is a hand-over at 18 m, not a slow blend over 12-18 m.** Each unit is in one source or the other in the swarm's code. The near source is held up to the level of the far one, so nothing falls. Nobody has listened to it: loudness is computed, not heard.
5. The F7 test is seed 1 only.

**Sound.** Two causes. The near source faded with distance and the far one did not. And far counts flat distance, near counts true distance, so a unit above or below him was in neither. Lowest moment per 5 m band, waiting player, seed 1: 0.27 at 60 m, 0.35 at 40 m, 0.44 at 20 m, 0.46, 0.47, 0.50, 0.57 beside him. Biggest fall in all five runs: 0.00. The check is now 0.05 (was 0.12).

**F7 and the fed hull night (seed 1, patrol on)**

| F7 from the hull fire | Lowest warmth |
|---|---|
| 4.6 m (as built) | 94 at 03:04 |
| 15 m | 91 at 03:42 |
| 25 m | 91 at 01:33 |

Plan: F7 is 4.2 m from the nose entry point (`nose_in`). The plan names no hull fire spot, so this is the nearest point to compare. As built: 4.6 / 5.7 / 5.1 m on seeds 1 / 2 / 3. The build was not changed.

**Fire hours.** Minutes off the plan hour:

| Seed | F1 | F3 | F4 | F5 | F6 | F7 | F8 | F9 | F10 |
|---|---|---|---|---|---|---|---|---|---|
| 1 | +10 | -1 | 0 | +2 | +11 | +10 | 0 | +2 | -1 |
| 2 | +10 | -3 | -3 | -3 | +10 | +11 | +11 | +6 | +10 |
| 3 | -7 | -10 | -3 | -10 | +1 | +9 | 0 | -2 | +2 |

The wood is laid for 6% more burn time (`smallBurnTrim` 1.06) so none ends early; the hold catches the late side.

**Runs.** Compile 0 errors. `-cw19` seeds 1-3, wait seed 1, axe seed 2: pass. `-cw20` seeds 1-3: pass. Fed nights with the patrol, seeds 1-3: alive, lowest 94 / 96 / 93, no feed missed. No exceptions. The cw20 and fed runs came before the last sound fix, which touches only the patrol's sound.

## Gaps first (as reported at 856695f1f)

1. **The hull night got easier.** F7 (nose break) now burns 5 m from the hull fire until midnight. Fed hull nights: lowest warmth 93 to 96 on seeds 1-3 (never shivering).
2. **Two of five patrol runs flag the sound check.** The legs fall from 0.44 to 0.31 where the near sound takes over (12 m), then rise to 0.59. My own line was a fall of 0.12 at most; this is 0.13. It no longer goes near silent. Sound should hear it.
3. **Flames can straggle on a slope.** Seed 2: F10 kept 4-8 of 16 segments in flame until 23:53 (plan 22:15) and F8 until 22:00 (plan 21:30). Their warm rings still ended on time (22:44 and 22:06). Seeds 1 and 3: every fire within 0 to 19 game minutes of its hour.
4. **The bench stack is the model's orange stand-in markers** (MRK_Bench_Pallet, CrateA, CrateB). I made them solid. They are still orange. Art owes the real bench.
5. **The fight-spot stills are nearly black.** It is 21:30 at night. They show what he sees, which is little.
6. **Only the nose bank is solid.** The other 16 snow banks are still walk-through. The patrol units walk through all banks and through the bench (the swarm ignores mesh colliders: Swarm/ code, not touched).
7. **The plan fires have no scorch mark under them,** and the model's old scorch marks at F2 and the old F1, F3, F6, F8 places have no fire. Level Designer / Art.
8. **His feet pass through flame on fed-night trips** (1.4 to 3.0 s in all per night). The pile was turned 45 degrees about the hull fire to stay 4 m clear of F7. No hurt comes of it today.
9. **Things found do nothing.** Coat, tin, flare, blanket, powder tin enter the pack under their own name. As ordered.
10. **One patrol rule changed (mine to own):** past the route the units went for the strongest fire. With nine fires that could be one 35 m from him, and a unit stood there idle (seen in the wait run). Now they go for the burning fire nearest him within 15 m, else for him. Setting `patrolToFireM`.
11. He wakes 3 m from F1 and feels +30 C. His warmth rises 3.3 a second at the start. The axe lies 2.5 m from F1 (it was 0.5 m; I turned it away).

## 1. The fires

**Before this job (21bcab07f):** eight fires at the MODEL's points, not the plan's. F1, F5, F8 were log fires that burned to the morning. F2 22:00, F3 23:30, F4 01:00. F6 and F7 were not laid (the hull night removed them). F9 and F10 did not exist. Warmth at 1 m: about +17 C each at 20:00. So: not the plan's heat stops.

**Now built:** nine fires at the plan's places (LD-CRASH-3 update 6), each with its own hour, no log fire. One table: `CrashWatchSettings.crashFires` (place, hour, size). Switch `planFires` (off = the old way).

Seed 1, measured (seeds 2 and 3 are within 1 kW and 2 C at 20:00):

| Fire | m from wake | Pieces | kW at 20:00 | Feels at 1 m, 20:00 | Warm out to | Plan hour | Flames ended | Warm ring gone (under 2 m) | No glow |
|---|---|---|---|---|---|---|---|---|---|
| F1 wake fire | 3 | 6 | 18.5 | +32 C | 5 m | 23:30 | 23:31 | after 01:00 | after 01:00 |
| F3 engine | 31 | 9 | 23.5 | +29 C | 10 m (joins F5) | 22:00 | 21:53 | 22:54 | 23:47 |
| F4 wing fuel | 30 | 9 | 26.8 | +28 C | 6 m | 23:00 | 22:50 | 23:52 | 00:48 |
| F5 tail break | 37 | 8 | 22.3 | +28 C | 10 m (joins F3) | 22:30 | 22:25 | 23:32 | 00:27 |
| F6 fuel drums | 25 | 8 | 24.2 | +29 C | 6 m | 23:45 | 23:46 | 00:01 | after 01:00 |
| F7 nose break | 37 | 8 | 24.5 | +30 C | 8 m | 24:00 | 00:00 | 00:01 | after 01:00 |
| F8 impact scar | 97 | 7 | 17.1 | +28 C | 5 m | 21:30 | 21:25 | 22:54 | 22:48 |
| F9 ramp crates | 28 | 8 | 20.6 | +28 C | 5 m | 21:45 | 21:41 | 22:35 | 23:22 |
| F10 right engine | 52 | 8 | 22.1 | +28 C | 5 m | 22:15 | 22:07 | 23:13 | 00:04 |

- Warmth gained at 1 m: +3.0 a second at 20:00, +1.8 at 21:00, +1.6 at 22:00 while it flames.
- After the flames, the embers keep a warm ring for about 60 game minutes (50 s of play). The Level Designer assumed 40.
- The blizzard at 23:36 ends every ring by about 00:01, whatever is left.
- **Relight:** one cold wreck piece laid on a dead fire catches in 7 to 9 s while embers glow (tried 14, 32, 37 and 90 game minutes after the flames). It does NOT catch once the glow is gone (79, 84, 90 minutes: no flame in 84 to 110 s).
- The pile by the hull did not catch from a crash fire (0 of 8 pieces hot, three seeds).

## 2. The patrol got quieter as it came: confirmed, fixed

- Cause: the near legs sound took over at 45 m, and a placed sound fades to nothing at 45 m. So at 44 m he heard almost nothing.
- Fix inside CrashWatch/: my patrol sets its own hand-over to 12 m (`patrolNearLegsM`). No Swarm/ edit.
- Heard at his ear now, far to near: 0.25 at 65 m, 0.32 at 45 m, 0.40 at 25 m, 0.44 at 15 m, 0.31 at 12 m, 0.35 at 8 m, 0.59 at 3 m.
- See gap 2 for the small fall left at 12 m.
- For Sound, if they want it gone in Swarm/: `SwarmLife.cs` about lines 543-578, `bedNearM` equals the source's max distance in `Core/Sfx.cs`.

## 3. Fight spots

- **Bench stack by the hold:** he gets on and stands, three seeds. One Space climb from 2.5 m out. He stood 1.05, 0.83 and 0.93 m above his start. The stack's top is 1.1 to 1.3 m over the bare ground, 0.9 to 1.3 over the snow by seed. On seeds 1 and 2 some sides are over the 1.10 m climb limit; the bot found a side that works on each.
- **Nose snow bank:** he walks up and stands, three seeds, no Space needed. 1.9 m over the snow under it. He stood 1.56, 3.99 (the ground slopes on seed 2) and 2.46 m above his start.
- Both were not solid before; he walked through them. Setting `solidParts`.
- Stills, his eye, looking down route A: `reports/world/crash-watcher/seed1..3_cw18_bench_route_a.png`, `seed1..3_cw18_bank_route_a.png` (and `_clear`).

## 4. Search

- 14 places: 7 crew, 1 locker, 6 kit bags, at the plan's places, Art's v01_grey models. Aim at one within 2 m and hold F 1.5 s.
- 5 ammo cases stay a tap of F. They now give 1 magazine and 1 powder tin.
- **ONE table:** `CrashWatchSettings.finds` (name, model, place, what it holds in words, e.g. `matches x2, cloth`). The director's choice is an edit there.
- Stand-in contents by the Systems proposal: coat (seat row), tin (hold 1), 2 matches + cloth (hold 2), flare (radio operator), tin + cloth (pilot), blanket (galley locker), cloth (two outer bodies, each kit bag).
- Seen and heard: the text "found: coat", a rustle, the prop goes dark. A searched place is not offered again.
- Bots, three seeds: 14 of 14 searched; none gave way before 1.0 s; pack counts right.
- A place that falls on a fire, his hull place, the pile or inside a wreck part is laid 0.5 to 1.0 m aside (1 to 3 per seed).
- The model's orange crew and locker markers are put away (9 of them).
- v02_stage1 not imported.

## 5. Health at 0 warmth

- The rule: health falls 1.5 times as fast as warmth was falling (`healthDrainX`, Loop night settings).
- Measured in the open at 20:08: **1.85 a second**. From 100 he is dead in 54 s.
- By the same rule: about 2.4 a second at 21:00, 3.0 at 23:30, 4.7 in the blizzard.
- Not 1.

## Runs

- Batch compile: 0 errors.
- `-cw20` seeds 1, 2, 3: PASS, 0 exceptions.
- `-cw19` seeds 1, 2, 3: PASS. Fights 13.1 to 13.5 s, 3 kills, no bite.
- `-cw19 -cw19wait` seed 1 and `-cw19 -cw19axe` seed 2: all pass but the sound line (gap 2). Wait run: first bite 41.4 s, lowest health 27, all three shot.
- Fed hull nights with the patrol on, seeds 1-3: alive, 0 feeds missed, 0 probe help, 0 exceptions.
