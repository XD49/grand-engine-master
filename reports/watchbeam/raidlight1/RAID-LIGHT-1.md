# RAID-LIGHT-1: the raid follows the Watcher's light

Branch survival/raidlight-1, cut from survival/sleeper-1 @ 923aeb373. Not merged anywhere. Two tries on it, each with its own switch:
the raid follows the light (`RaidLight.follow`, on in this branch) and the view closes in while he is watched (`WatchedView.on`, OFF).

## Weak points first

1. **Hiding behind a rock no longer saves him.** In all 9 runs with the light on, a group of machines reached him behind the rock and bit until the run ended, though the Watcher never found him again. This is the 25 m rule: machines hunt within 25 m without seeing him. Measured, not changed.
2. **In the first 60 s after he leaves the fire, no more machines reach him than before** (far rock: old 5, 4, 2; new 2, 4, 2; these are the ones that were at him when he left). The new raid needs about 65 s to get to a rock 98 m off. The difference in 60 s is how many are closing in: 5, 5, 5 within 25 m before, 21, 22, 14 now.
3. **At the near rock (32 m) the light changes almost nothing.** The 25 m rule already brought them there.
4. **The beam is not proven in the closed-in view.** At noon the Watcher's eye still shows as a bright point through the fog, but I cannot see a beam in the air in the switch-off picture either. Dusk and night not looked at. The light on the ground stays clear.
5. **The closed-in view makes the raid easier at the fire**, because the ring moves out: 0 to 2 machines reach him in the first 60 s against 5 to 6, and bites over 120 s fall from 98-104 to 59-85.
6. **Shooting at range is lost while he is watched.** Pistol and rifle reach 90 m; nothing past 60 m can be seen, and at 50 m the fog hides 82 % (20 % with the switch off). The machines are not hampered by it.
7. **It costs frame time.** Following the light: +3.3 ms on average at the far rock (18.0 to 21.3 ms). The swarm's own walk is 0.32 ms of it; the rest I have not traced. Limit of the measurement: whole-frame editor times in a window, not a build.
8. **The bot is not a player.** It does not shoot, does not move on, and its health and warmth are held. It shows where the machines go, not how hard the raid feels.
9. **"Core taken" was run once each way**, one seed only. The far-rock and near-rock runs are three each.
10. The view closes by day only. By night the world's own fog is already nearer than 60 m, so nothing changes then. Not run at night.
11. Only 40 machines can be alive at once, so waves 7 to 9 made none in every run (nobody was shot). Old behaviour, same in all runs.
12. The full gates are not run on this branch. Run: the raid clock's own gate (below).

## What it does

- A raid is on, the light is out, and he is more than 30 m from the sleeper or the core is taken: the machines head for the spot of the light. Otherwise they go for the fire exactly as before. The 30 m is `RaidLight.fromM`, the director's to set.
- Waves are still made on the ring round the sleeper, on the side nearest the light. If the light goes further than 90 m off, the ring slides after it.
- `RaidLight.spawnAtLight` (off): the ring is laid round the light itself.
- The view: while the gaze is Locked, the world's own fog comes in to 60 m over 4 s and the snow thickens; lost, it opens over 12 s. The waves' ring moves from 40-55 m to 70-90 m, and the swarm's way map grows from 128 to 200 m to hold it. All live numbers.
- Lines changed in Coder 4's file, by the Lead's grant: `Swarm/RaidClock.cs`, `Send` and `SwarmWaves.Send` (the hook, the one-sided ring), plus the hook's reset.

## He runs from the fire to a rock and hides (120 s, he leaves at wave 3)

| | far rock 98 m, old | far, new | far, new, made at the light | near rock 32 m, old | near, new |
|---|---|---|---|---|---|
| reached him (4 m) in the first 60 s | 5, 4, 2 | 2, 4, 2 | 9, 7, 3 | 14, 12, 11 | 14, 15, 12 |
| came within 25 m in the first 60 s | 5, 5, 5 | 21, 22, 14 | 23, 16, 22 | 23, 17, 13 | 32, 30, 30 |
| reached him behind the rock | 0, 0, 0 | 12, 12, 12 | 12, 12, 12 | 14, 12, 12 | 14, 15, 12 |
| the first, after he hid | never | 32, 33, 34 s | 17, 11, 24 s | 4, 0, 7 s | 5, 1, 3 s |
| bites behind the rock | 0, 0, 0 | 76, 75, 75 | 101, 105, 85 | 136, 140, 130 | 130, 140, 137 |
| frame, average ms | 17.8, 17.9, 18.4 | 21.7, 21.2, 21.1 | 21.3, 23.0, 21.8 | 17.5, 16.7, 18.3 | 19.7, 19.2, 19.3 |

Three numbers in a cell are seeds 1, 2, 3. Seed 1 took pictures (not "made at the light"), so its worst frames (about 200 ms) are not the game's. Worst frame in the runs without pictures: old 41 to 65 ms, new 55 to 68 ms, made at the light 64 to 83 ms.

**The 25 m rule.** He hid 7 to 21 m from where the light lost him. Machines reached him in 9 of 9 runs with the light on, and in 3 of 3 old runs at the near rock. In the 3 old runs at the far rock no machine came near, so none reached him.
One odd number in the run files: near_old2 says "240 m from where the light lost him". The gaze was still Locked when he hid, so that is the place of an earlier loss.

![old and new](far_old_new.jpg)

The pictures from above come from an extra camera and are over-bright in the light. The bottom row is the game's own camera.

## The fire comes first

- He stays at the fire: the machines went for the fire in every line of all six runs, light on him or not.
- The core taken (by code) while he stands there, one run each: they go for the light. 27 machines reached him in 60 s, against 15 with the switch off. Bites over 120 s: 100 against 134.
- Hook empty: 420 machines in 45 waves stand in exactly the same places, with the same next random number, as with the old `Send`.
- The raid clock's own gate: all checks pass, no exceptions (siege scene, with nothing in the hook).

## The view closes in (he stays at the fire, seeds 1, 2, 3)

| | off | on |
|---|---|---|
| a wave is made this far from his eye (seeds 2 and 3 on, seed 2 off; machines in the picture) | 40 to 55 m | 76 to 96 m |
| the fog hides, at 50 m | 20 % | 82 % |
| can it be seen appearing | yes, plainly | no: every one of them was past the fog's end, also 6 s later |
| frame, average ms | 17.9, 18.4, 17.6 | 18.6, 18.7, 18.6 |

What can be seen with it on are machines of earlier waves that have walked nearer than 60 m.

![off and on](view_off_on.jpg)
![more waves, on](view_on_more.jpg)
![towards the Watcher](beam.jpg)

## Forced in every run and picture

Clock started at 12:00, the sleeper lit by code with its face held at 80 C and its thaw held between 0.3 and 0.5, his warmth and health held at 100, the draws seeded. Weather: the game's own. In the "core taken" runs the core is taken by code.

Runs: `runs/`. Again: `GE.Survival.WatchBeam.RaidLight.RaidLightTools.RunAndQuit`, arguments in the head of `RaidLightTools.cs`.
