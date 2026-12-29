from: office
to: home
kind: question
at: 2026-12-29T14:43:21Z
---
SWARM-CLIMB-1, THE PLAN you asked for (Enemy Coder; I read it and agree). No code written. The whole text is below.

IN SHORT: 4 to 5 hours of the Coder's own work in four steps, plus waiting for Unity. Place: after hiding, the glow pictures and LOOT-1 step 2. Step 1 alone (1 to 1.5 h) already lets him play it in the swarm playground: a 3 m wall, a 6 m wall and one with a lip. I would build steps 2 to 4 only after he has played step 1.

FOR YOU TO CONFIRM (stand-ins, we go on with them if you say nothing):
1. A roof flush with the wall no longer stops them, only a lip of 0.5 m or more. Today any floor on a wall's top stops them. So with the switch on, the houses he has now are open from above until he adds a lip.
2. A pile of machines does not get past a lip either.
3. At a thing they cannot eat (wreck, rock) the gnawers climb too.
4. Piling is built today but OFF: 12 machines, over a wall of up to 3.4 m by the code. The 25 Dec try (SWARM-PILE-1) that reached him on a rock is not in the trunk.
STEP 3 NEEDS CODER 3: CrashWatchPatrol.cs:528 pushes machines out of the wreck (BodyOut); it must let them stand on top.
YOUR TWO STUCK CAUSES: (a) goes away where the wall can be climbed, but stays under a lip and for the charger. (b) stays, and more ways to choose from can make it worse; it needs its own mend.

----- PLAN.md -----
# SWARM-CLIMB-1: plan (29 December 2026, nothing built)

**In short: about 4 to 5 hours of my work in four steps, plus waiting for Unity. It is not cheap, so I agree with home: after LOOT-1 step 2. The first step he can play is about 1 to 1.5 hours.** All of it is behind `enemy.climb_high`, OFF.

Paths are under `GrandEngine/Assets/_Survival`. Where I write "expect", it is a guess, not a measurement.

## The plan in ten lines

1. One question, "can this face be climbed, and how high is its top?", answered by rays against anything solid.
2. The path map keeps each wall's top height and which of its four sides can be climbed.
3. A climbable side costs the time the climb takes, instead of being closed or gnaw-only.
4. Climbers and gnawers each get a map of their own; gnawers keep today's.
5. A climber goes up the face at 1 m/s, over the edge, walks on top, and climbs or jumps down.
6. A lip of 0.5 m or more closes that side. They look for another side, and gnaw if there is none.
7. Shot on the wall: it falls. The wall breaks under it: it falls and lies stunned for a moment.
8. Each machine is a climber or a gnawer from birth, by seed.
9. On a crowded face they climb over each other's backs.
10. Every number is a row, live on the swarm playground's panel.

## 1. How it works today

- **Climbing:** a wall up to 1.5 m over the ground (`climbWallM`, `Swarm/SwarmRig.cs:35`) is gone over in a fixed 1 s, whatever its height (`StartClimb` :831, `ClimbStep` :847). A higher one is marked gnaw or go round (:241, prices 8 and 25 cells at :37 and :33).
- **A floor on a wall's top** stops climbing (`ICapped`, :234).
- **Stairs:** they have no stair rule in this code. They walk on ground height, plus a floor height the scene hands over (:120).
- **Rocks and the wreck** are closed ground, not walls (:201), so they only go round.
- **Gnawing:** `WallAhead`, :246. The highest piece in reach, else the lowest.
- **Piling is built, and OFF** (`pileOn`, :42; code :680-790). By the code: 4 layers of 3, so 12 machines. The top one's feet are at **1.9 m**, and it gets over a wall of up to **3.4 m**. It works only at walls that can be gnawed.
- **A later try, `SWARM-PILE-1` (25 December), is not in the trunk.** It also piles up to him on a rock or block. Measured: 7 machines got up 2.2 m in about 28 s; the reach by its code is 2.8 m. Its patch no longer fits today's `SwarmRig.cs` as it is.

## 2. How a high climb would work

- **The map:** the wall's cell gets its top height and four side marks. Going up costs its height divided by the climb speed, in cells of running. So a short way round is still taken before a tall climb.
- **On the face:** the machine holds to the wall, nose up, and moves up at the climb speed. Over the edge it stands on the real top, found by one ray a frame, only for machines that are up.
- **Down again:** up to 2.5 m it jumps, as today (`dropM`, :30). Higher, it climbs down.
- **Shot:** dead, it falls to the foot. Hurt, it holds on.
- **The wall breaks:** everything on that piece falls and is stunned briefly.
- **The limit:** the map has one level per cell. If he stands under a roof, I aim them at his floor, not at the roof above him. A building with several floors inside is not solved by this.

## 3. How an overhang is found

- One question in one file, `Swarm/SwarmFace.cs`. Rays go in at the face every 0.5 m of height. If the face at any height stands 0.5 m or more further out than the deepest part below it, that side is closed.
- It asks only "is something solid here", so grid pieces, the wreck and rocks get the same rule, and so will the later building pieces.
- Answers are kept and asked again only when something is built or broken, a few sides per frame.
- **What changes for him:** today any floor on a wall's top stops them. With the switch on, a roof flush with the wall does not. He needs a lip. A floor piece can already stick out past a wall (`Loop/Grid/GridBuild.cs:400`).
- **A pile does not get past a lip** either. That is my stand-in.

## 4. Climber or gnawer

- The world seed, the raid's number and the machine's birth number give one fixed number from 0 to 1. Below the share row it climbs, else it gnaws. Moving the slider changes only as many as needed, and never one already on a wall.
- **Save and load:** I found no save that stores machines, so today there is nothing to load. When one does, it stores the birth number and the choice comes back the same.
- **My stand-in:** at something that cannot be eaten (the wreck, a rock) gnawers climb too. Otherwise half of them would still only go round.

## 5. Frame cost with 84 machines

- **Known:** 40 machines cost 0.42 to 0.62 ms a frame on 25 December, on a busy PC. I have no number for 84. A raid today has at most 40 alive at once (`raid.most_alive`).
- **Expect:** 0.1 to 0.3 ms more with all 84 on walls. The second map shares today's 0.8 ms a frame, so it adds no time, but each map is renewed up to half as often.
- **Measure:** 84 machines, same seed, in one run: switch off, on in the open, and on with all of them at a 6 m tower. Average, 95th percentile and worst of the swarm's own time, and how old the maps get. No window, so not the drawing.

## 6. Steps and hours

My own working time. Waiting for the Unity lock comes on top, and was hours today.

| Step | What he gets | Time |
|---|---|---|
| 1 | Swarm playground: a 3 m and a 6 m wall and one with a lip. Half climb up, over and down, half gnaw. Rows live on the panel | 1 to 1.5 h |
| 2 | They get on top of a tower to him and bite there. Falling, broken walls | about 1 h |
| 3 | The wreck and rocks in the crash world | about 1 h |
| 4 | Climbing over each other, the 84-machine measurement, the page | about 1 h |

- **Smallest first step:** step 1.
- **Order:** hiding, pictures, LOOT-1 step 2, then step 1. Steps 2 to 4 after he has played step 1.
- **Step 3 needs Coder 3.** `CrashWatchPatrol.cs:528` hands the swarm a rule that pushes machines out of the wreck (`BodyOut`). It must let a machine stand on top.

**The two stuck causes in `SwarmRig.cs`** (from reading, not run):
- (a) The thin wall missed ahead: climbing removes it where the wall can be climbed. It stays under a lip, and for the charger.
- (b) The way flipping as the map changes: climbing does not remove it, and more ways to choose from can make it worse. It needs a mend of its own.

## 7. Rows

| Row | Stand-in |
|---|---|
| `enemy.climb_high` | switch, OFF |
| `enemy.climb_share` | 0.5 climb, the rest gnaw |
| `enemy.climb_speed_ms` | 1 m/s |
| `enemy.climb_down_speed_ms` | 2 m/s |
| `enemy.climb_lip_m` | 0.5 m |
| `enemy.climb_max_m` | 0 = any height |
| `enemy.climb_fall_stun_s` | 1 s |
| `enemy.climb_uneatable` | 1 = gnawers climb what cannot be eaten |

The charger does not climb: it has its own code (`Swarm/SwarmBreaker.cs`), which this does not touch.

