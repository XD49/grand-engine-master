# SLEEPER-STATE-1: from the crash to the first sleeper, its core, and the raid, in one world

Coder 3, 24 Dec 2026. A list only. Nothing built for it. Read from the code of my branch (f183e8990 plus unpushed work) and from branch names. **Nothing here was run for this list.**

**Short answer: the pieces exist, but in two different worlds.** The crash, the cold, the rifle and the Watcher's gaze are in the crash world (scene Survival_Loop with the crash switch on). The sleeper, its thaw, the core, the raid and the walls are in the siege playground (Survival_SiegePlay). **No sleeper stands in the crash world today, and nothing can be built there.** My guess for a first rough walk he can play: **about 25 to 35 hours of code over three coders, plus his "go" on two open questions: where he fights with no walls (the hull and rocks, or walls brought in), and whether the crash world gets the new body.**

*Corrected after the Checker's notes (reports/qa/sleeper-state-1/CHECK.md): the chase and the leaving machines added (5b, 5c), piece 15 rewritten for Coder 5's finished join, the escape run's red line named, piece 3 corrected.*

## What I do not know

1. **Whether the raid runs well on the crash world's land.** The raid's gates run on the flat siege field. Slopes, hulls, drifts and rocks are new to the machines. I have only seen 3 patrol machines there.
2. **The frame time of a 40 machine raid in the crash world.** Coder 2 measured a raid on the field. Nobody measured it with the hulls, the snow and the Watcher's light together.
3. **Whether a save holds a taken core, a running raid or the wanted number.** Coder 2's LOAD-1 page is about slabs. I did not read it for this.
4. **What "surviving the raid" means in the one world.** On the field it ends at 150 m from the sleeper. Under the Watcher's raid that rule is off, and the wanted rule that replaces it is not built.
5. **Where he stands to fight.** No walls in the crash world. The hull? Rocks? The Level Designer and Systems have pages. I do not know what is decided.
6. **Whether Coder 5's new body and ONE-1's one player work with the rifle and the raid.** The crash world keeps the old body by order.
7. **The other coders' open work.** I list branches by name and date, not by reading them.

## Missing or broken, most blocking first

| # | Piece | State today | Where | Owner | Hours (guess) |
|---|---|---|---|---|---|
| 1 | **A sleeper in the crash world**, about 400 m out | **Does not exist.** Sleepers are made only by the siege playground's scene tool and by gates | Playground only (Swarm/, Loop/Editor/SiegePlayTools) | Placing: me. Sleeper code: raider coder | 3-4 |
| 2 | **Where it stands** (the rule) | LD's first-sleeper rule is a page. Not in the game. My rock rule already leaves out its 28 m limit for that reason | reports/level/ only | Level Designer's rule, I build it | 2-3 |
| 3 | **The thaw needs a fire and wood at the sleeper** | The sleeper lays its own fire and log pile (layFire). The 90 m no-tree rule at the crash does not touch a sleeper 400 m out. Not tried together: the sleeper's fire with the crash world's fire rules (fire role is OFF there) | Playground only | Raider coder and me | 2-4 |
| 4 | **Taking the core, carrying it, dropping it under the Watcher's raid** | Take (hold F) works in the playground. With the Watcher's raid on, the carried and dropped core are silent on purpose. **Never tested** (my raid leftover) | My branch, untested | Raider coder's code, my test | 2-3 |
| 5 | **The raid's end** | The wanted rule is approved, **not built**: free only when wanted is 0, 30 s behind hard cover, 60 s in trees or blizzard. Today he is free when the eye loses him, which ends the raid too easily | Does not exist | Me | 4-6 |
| 5b | **The chase** (SYS-WATCH-1 section 2) | **Not built.** After wave 9 at 108 s nothing new comes. The chase after the assault, or as soon as he leaves with the core, is step 3 | Does not exist | Me, with the raider coder | 4-6 |
| 5c | **Machines that leave** | **Not built.** On "free" the living machines stay, so the wanted rule alone does not end the raid for him | Does not exist | Me, with the raider coder | 2-3 |
| 6 | **The raid's other ends** | The core's last blast should blind the eye. His death should end the clock. **Neither is built** | Does not exist | Me | 2 |
| 7 | **The raid in the crash world** | The raid clock (Systems' table, 9 waves, up to 40 alive) is joined to the gaze and gated **on the siege field only**. In the crash world only the 3 machine patrol has run | My branch (1cf7b34f5), field only | Me, with the raider coder | 3-5, more if the machines fail on slopes |
| 8 | **Something to defend with** | The rifle is in the crash world (from the cases, with spare magazines). **Walls and floors are not**: the building grid is in the siege playground only. No flashbang exists in code anywhere | Playground only; flashbang does not exist | Building: Coder 4 or the raider coder (Loop/Grid is not mine). Flashbang: nobody yet | Walls in: 3-5. Flashbang: 4-6 |
| 9 | **"Found" after about 10 s** | Built today, in its gate runs now, not pushed | My worktree | Me | 1 (to close) |
| 10 | **Rocks by LD's rule** | Built today, seed 1 passes, seeds 2 and 3 running, not pushed. No rock within 100 m of the start any more | My worktree | Me | 1-2 (to close) |
| 11 | **Crouch** | The crash world has the old body, no crouch key. The low rocks hide only a crouching man. The gate forces the crouch | New body: Coder 5's and ONE-1's branches, not in mine | Coder 5, then me | 2-3 after his "go" on the body |
| 12 | **The Watcher's light on him** | The director picked "all smoothed, small shadow". Not in main until Coder 2's three failed check lines are rerun | survival/watch-beam-1 (9 commits ahead of me) | Coder 2 | Coder 2's |
| 13 | **The way to the sleeper** | Nothing leads him 400 m to it. The mast and lamp are a test not yet made (LAMP-1). The first scout "met on the way" does not exist | Does not exist | LD's rule, me | LAMP-1 test 3-4; scout 4-6 |
| 14 | **The cold on the walk and in the raid** | Free day works. At midnight he dies in about a minute in the open. A raid at night away from a fire is not survivable. Not a bug: a rule to decide | Crash world | Director and Systems | 0 for code |
| 15 | **One build he can start** | Three switches are OFF on disk (crash, light, gaze). He needs one menu line or key that starts this world with all three on. Coder 5's ONE-1 sha 1 (survival/one-1) already joins siege-join (raid, walls), climb, pack and my crash world at 463eeb4d2, with 0 compile errors and the seed 1 crash probe passing. Left: my 39 commits that touch game code since 463eeb4d2 (gaze, raid clock join, Art's hulls, drifts, rocks) against that join, and watch-beam-1 (+9). **Its page names a red line that matters here: siege gate line 5, the escape run, "He dies on the way out", red in 3 of 4 runs. Old, chance, the raid side's** | survival/one-1 | Coder 5 holds the join; I merge mine into it or it into mine, as the Lead says | 2-4 for my part, if nothing clashes |
| 16 | **The HUD** | Old text HUD. Coder 6's built top is not on main | Coder 6's branch | Coder 6 | his |
| 17 | **The crash site itself** | Pushed (f183e8990), passes with the Checker's 8 notes. Open: Tail shelter outside the limit, seed 2 on a steep hillside, hull night not rerun | My branch | Me | 2-3 for the notes |

## Only on a bench or playground, not in the one world

- The sleeper, its thaw, its pulses and waves, the core on his back, the last blast.
- The raid of up to 40 machines and the wall breaker.
- Walls, floors, stairs, the crumbling floor.
- The first-raid setup the director liked on 20 Dec (easier raid, generous ammo).
- The new body with crouch and the free climb.
- The Watcher's gaze raid clock: gated on the siege field, never run in the crash world.

## In the one (crash) world today

Wake at the crash, three hulls, hull fire, the cold, the free day, cases with the rifle, a patrol of three machines, the Watcher with its beam and the gaze (found, locked, lost behind cover), cover rocks.

## The shortest road, as I see it

1. Put one sleeper in the crash world at about 400 m by LD's rule, with its own fire and wood (pieces 1 to 3).
2. Run the raid clock there and fix what the land breaks (7).
3. Build the wanted rule, the leaving machines and the two ends, so the raid can be survived and is over (5, 5c, 6), and test the core in the hand (4). The chase (5b) decides whether leaving with the core is a fight at all.
4. One start line with all switches on, on a merged branch (15).

Walls, the flashbang, the crouch, the mast and the scout are not needed for the first proof. **Without walls the fight is the rifle, the rocks and the hull only. That is a different fight from the one he liked on 20 Dec.**
