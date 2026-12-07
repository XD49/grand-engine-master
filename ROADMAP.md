# ROADMAP: Grand Engine Master

**Owner:** the home Lead. **Updated:** 2026-12-07 (Direction v2; the roadmap of 12-04 is in the git history).
**Read this before every task.** Every brief names the ROADMAP item it serves. Anything not on this page goes on the parked list, not into work.

## 1. Goal
A third-person, Factorio-pattern factory game with raids at home and Helldivers-style expeditions, in one long frozen world. You hijack the motion of an ancient Engine to heat your factory; the factory builds the weapons, armour, vehicles and capsules you fight with.

**Rule #1 (the director, 6 Dec): follow Factorio's base-game progression step by step, with our own machines. Copy first, make it our own after we have played it.**

## 2. Milestones (each proves one fun)
| # | Milestone | Proves | State | Done when |
|---|---|---|---|---|
| 1 | **The first 30 minutes.** Hand mining, smelters in count, two metals, ore patches, two-lane belts, heat as an amount (Engine, Taps, Ground Shafts), Lab and seven technologies, warmth brings Siphons, turrets and walls | The factory feeling | **NOW** | The director plays 30 min and wants to keep building |
| 2 | **Revving in the fight.** The great gun on the Engine, rev to reload, the first capsule call; steel and the second study pack | Revving as a reward | Next | The director says the rev pays |
| 3 | **The first expedition.** Warmth meter, cold bands, a Sump you go out to close, an outpost, the two middle enemies, Kindler and Knocker | The two games as one loop | Later | - |
| 4 | **The Armoury.** Machine-made weapons, parts, grades, turrets from weapons, the heated suit | Weapons as the factory's puzzle | Later | - |
| 5 | **The world.** Save and load, the 3-5 km world, vehicles, rail, the swarm and the train fight | The long game | Later | - |
| 6 | Real co-op; tiers 3 to 5; the story pass | - | Later | - |

## 3. Milestone 1 scope
See `reports/Lead - Milestone 1 v2.md`. Jobs and done lists: `reports/Lead - M1 v2 jobs.md`. Numbers: `reports/Lead - Numbers v01 (tiers 0 and 1).md`. What carries over from the old build: `reports/Lead - What survives v01.md`.

**OUT of M1:** revving, steel and tier 2, expeditions and the cold, the Armoury, vehicles, rail, the swarm, new art, new sound, polish, story, save and load.

## 4. Departments: now / next
| Seat | NOW | NEXT |
|---|---|---|
| Lead | Plan, design, numbers, merges | Milestone 2 page |
| Coder 1 | Stopped (C1-5b whiteout + rhythm mining merged 7 Dec). On call for fixes from the director's play | After the Fri reset: C1-6 new bot, DEL-2, scale job 2 |
| Coder 2 | Stopped (C2-B turret, wall, first guns merged 7 Dec). On call for fixes from the director's play | Milestone 2 fight work |
| QA (PC1) | Owed reports on the waiting branches, then each new branch | Bot baseline after C1-6 |
| Art and Layout | On call | Grey boxes for the Engine, Tap, Ground Shaft, smelter |
| UI, Sound, Grand Mechanist, Systems, Level Designer | **Parked** | Sound and UI return for the feel pass after M1 is fun |

## 5. Open decisions (the director)
- None blocking M1. Answered 7 Dec on the board: one coder job a day until the Fri 11 Dec reset; whiteout fog; rhythm hand mining moves onto the ore patches; one paid review for every job; the [mine] numbers stay and are tuned by play; seven technologies; the old tier-1 reward stays off; sound stays parked (freeze sound B is picked).

## 6. Locked
See `reports/Studio - Locked.md`, section "Direction v2" at the top.

## 7. Parked (designed, not in work)
The CRT-style world map (director, 7 Dec: the full view of the factory comes from a map, as in Factorio, since fog limits what you see); Tiers 3 to 5 in detail; the story pass and ending; the concept art of the Tap fire; the swarm train bench; rail; the enemy ecosystem rule book rewrite under the hijack story; the two open sound cards.

## 8. Work rules
- Read this first; every brief names its item here.
- Plan first, then the director's yes.
- `main` is the one trunk. Every work branch is cut from `main`. Only the Lead merges, after QA and review.
- Each job carries a done list; the coder ticks it, QA checks it, a reviewer reads the diff, the Lead merges.
- **Scale (the director, 7 Dec):** the factory must carry a very large number of items on belts, as Factorio does. Target for M1: 20,000 belt tiles, 50,000 items, 5,000 machines at 60 frames a second. Every factory job is measured on the stress map (see the jobs page, "Scale").
- **Tokens follow the playable build (director, 7 Dec):** each week the Lead names one playable target, front-loads the jobs the director feels when he plays, and keeps a small budget for first fixes. No day-by-day pacing. This week: Milestone 1 playable for the director on Tue 8 Dec.
- Tokens: four chats on, one on call. Clear a chat after each job. Keep about 15% of the week in reserve; on-call chats stop first, coders last.
- **Cost gate:** paid credits, GPU time over 30 min, and new 3D production need the Lead's OK and a locked design.
- No deletes or force-pushes without the director's yes. **Approved 7 Dec:** the old Engine-loop code is deleted in two jobs, DEL-1 after C1-4 and DEL-2 after C1-6 (see the jobs page); the tag `last-old-engine-loop` keeps it recoverable.
