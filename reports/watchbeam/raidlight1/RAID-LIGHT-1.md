# RAID-LIGHT-1: the raid follows the Watcher's light

Branch survival/raidlight-1, cut from survival/sleeper-1 @ 923aeb373. Not merged anywhere. Two tries on it, each with its own switch:
the raid follows the light (`RaidLight.follow`, on in this branch) and the view closes in while he is watched (`WatchedView.on`, OFF).

## Weak points first

0. **The trips home are one seed.** Only the last pair started equal (first section below). In it the light brings 22 machines near him instead of 6, and he dies either way.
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
13. **With the light on, waves are made close to him while he flees**: 26 to 48 m from his eye, where the fog hides only 9 to 19 %. Before, 91 to 131 m at the far rock, one at 46 m. They can be seen appearing.
14. The raid's table is over about 75 s after he leaves (far rock). The machines at him bite on.
15. The way map was rebuilt 22 to 27 times a run with the light on, never with it off. That may be part of the frame cost; not traced.
16. **The rock and fire runs below were made without SLEEPER-FIX-1** (70c76666c) and are not repeated. No run has both switches on while he flees. The trips home above have the fix.
17. New since b913298cf: the map now waits to move back until no machine pile stands on it. It compiles and the trips ran with it, but no run made that exact moment happen, so it is not proven.

## He takes the core and runs at once, both trips from the same start

**Core taken BEFORE clearing: he dies either way, after 20 s with the light on and 22 s with it off.** The light brings many more machines round him, but here he is dead before they matter: the first few that catch him are enough.

| | light on | light off |
|---|---|---|
| machines alive at the take: by itself / forced to | 12 / 12 | 14 / 12 |
| wave at the take, next wave in | 7, 7.0 s | 7, 7.0 s |
| **does he get home** | **no, dead after 20 s, 31 m** | **no, dead after 22 s, 33 m** |
| his speed: average / from the 15th second | 1.5 m/s / 0.9 to 1.2 m/s, slope 14 degrees | 1.5 m/s / 0.9 to 1.2 m/s, slope 14 to 17 degrees |
| came within 25 m | **22** | **6** |
| reached him (4 m) | 8 | 3 |
| bites | 7 | 7 |
| **what killed him** | **small machines, 7 bites** | **small machines, 7 bites** |
| the charger | never touched him; 26 m off at 15 s | never touched him; 68 m off at 15 s |
| health / warmth at the end | 0 / 91 | 0 / 90 |
| the light on him / off him | 7 / 12 s | 10 / 12 s |
| loose snow at his feet, out and back (8 points each) | 0.20 / 0.20 m | 0.20 / 0.20 m |

- **Weak: one pair, one seed.** The bot does not shoot and does not dodge; a player would. The difference in machines round him (22 against 6) is what the light does here. 20 against 22 s is not a difference one pair can prove.
- **How the start was made the same (forced, test code):** at the take, the first trip writes down where every machine stands. In both trips the machines are taken away and those 12 put back in those places. The seed is set again at the take and before each wave. The next wave came at 7.0 s in both by itself.
- **Not forced:** where the Watcher looks (22 m from him at the take, in both), and the bot's own steps.
- About 5 points of health go in the first 5 s without a bite, in both. Probably the jump off the block; not looked into.
- Waves 8 and 9 came during the run in both, 28 machines in all in each trip. With the light on they are made on the light's side.
- **He is slow.** 1.5 m/s on average, with the snow and the slope in it. The machines' 2.0 to 2.35 m/s is their set speed without snow; snow slows them too. Their real speed here was not measured.
- **My label was wrong:** the log's share "held by others (the cold)" is not the cold, it is the hurt walk. Under 60 health he walks at 0.7 of his speed, with a stumble that takes it down to 0.53; under 25 health he crawls (0.3) (FireScene/ColdBody.cs:136-138, values in Fire/Cold.cs:27 and :44). His health was 52 to 54 when the share fell. The code says so on purpose; it is not a bug.
- With the light off the log counts 8 hits by small machines against 7 bites; not looked into.
- He got 33 m at most, so these trips say nothing about the ground near the crash.

![same start, light on](samestart_on.jpg)
![same start, light off](samestart_off.jpg)

## The trip home with the core, first six trips (starts NOT equal)

**Core taken BEFORE the raid was cleared: he dies, light on or off (4 of 4 trips). Core taken AFTER it was cleared: he gets home, light on or off (2 of 2 trips).**
The office's taught bot (office/corehome-1 @ 2266063e8) lights the sleeper, fights from the top, takes the core and goes back 362 m along his own footsteps. Seed 1, one trip each.

**What these trips do not show: what the light adds.** They did not start equal. When he took the core in the run-home pair, 8 machines were alive with the light on and 21 with it off. The light had pulled for 0 s until then, so that difference is not the light's. One trip each cannot separate the two.

The early take is the one that answers the director's question (can he just run?). The run-home pair is the plainest case: he takes the core as soon as the ice is off and does not stop for machines. **He does not run from the first step:** he first walks to a point 4.5 m in front of the block, so only 3 m are gone after 5 s of the 23 s. **He does not shoot on the way, which a player would.**

| core taken | BEFORE clearing, goes home without stopping | | BEFORE clearing, stands and shoots | | AFTER clearing | |
|---|---|---|---|---|---|---|
| the light rule | **on** | **off** | on | off | on | off |
| **the raid at the sleeper**: s | 126 | 127 | 127 | 130 | 128 | 127 |
| sent / killed | 53 / 48 | 53 / 35 | 53 / 41 | 53 / 48 | 53 / 37 | 53 / 44 |
| within 25 m / reached him / bites | 0 / 0 / 0 | 34 / 4 / 2 | 12 / 1 / 1 | 6 / 1 / 0 | 1 / 1 / 1 | 13 / 0 / 0 |
| **after the thaw, before the core**: s | 6 | 6 | 6 | 6 | 49 | 64 |
| within 25 m / reached him / bites | 0 / 0 / 0 | 8 / 0 / 0 | 7 / 0 / 0 | 0 / 0 / 0 | 41 / 0 / 0 | 40 / 7 / 0 |
| **the walk home**: does he get home | **no, dead after 23 s, 34 m** | **no, dead after 23 s, 25 m** | no, dead after 37 s, 11 m | no, dead after 35 s, 11 m | yes, 258 s | yes, 260 s |
| within 25 m | 26 | 28 | 46 | 39 | 0 | 0 |
| reached him | 5 + the breaker | 11 | 2 + the breaker | 8 + the breaker | 0 | 0 |
| bites | 8 | 8 | 0 | 1 | 0 | 0 |
| health / warmth at the end | 0 / 91 | 0 / 91 | 0 / 85 | 0 / 86 | 68 / 0 | 51 / 0 |

- **Do the light and the machines stay with him?** Run-home, light on: the light is on him 11 s and off him 12 s of the 23 s. The machines are within 25 m from the 5th second to the end. Light off: on him 10 s, off him 12 s; machines within 25 m the whole time. He dies too early to say what happens over a longer run.
- **What killed him.** Run-home pair: the small machines, 8 bites at 14 points each. Stand-and-shoot pair: nearly all of it the charger (the wall breaker), 45 points a hit; only 0 and 1 bites there.
- **The two trips that got home also waited** 49 and 64 s before the take, until waves 8 and 9 had come and were dead. In the four early trips those waves were still to come. So "clearing first decides it" rests on one seed, and on the wait as well as the clearing.
- **After clearing, the walk home is empty.** No machine is alive, so the light has nothing to pull. He comes home at warmth 0 both times, but see the snow line below.
- **The raid clock still says "on" (wave 9) with nobody alive**, the whole way home. There is no sign that a raid is over. The office found the same.
- **Snow under him:** 0.20 m loose on the way out and on the way back over the same ground, at all 13 points measured in the run-home pair (7 and 6). That is only the first 34 m. In both trips that got home he is slowed to 0.7 m/s from about 57 to 17 m before the crash. My two logs did not record the snow depth there; the office's trace reads 0.58 m on the way back, a known fault in how the ground reloads, which the office is fixing. So the last 60 m, and the warmth 0 and the health he comes home with, say nothing about cold or speed.
- Two more run-home trips with the light on are void: the game pauses itself when its window loses the focus. The recorder now switches that off. No pause in the two run-home trips shown. The trip "after clearing, light off" had six such pauses on the way home, each over at once.

Pictures from an extra camera (no screen effects, no HUD). Trip forced: clock set to 12:00, seed 1. Weather: the game's own. Warmth and health are his own here, nothing held.

![run home, light on](runhome_on.jpg)
![run home, light off](runhome_off.jpg)

**Four test lines changed in `CrashWatch/Editor/CwProbeWalk.cs`, for whoever merges later** (the office changes the same file; all off by default):
1. `phase30 = "clearing what is left, on top"; ...`: `-cwEarly` skips the clearing.
2. `float tWarm = Time.time; while (!early && ...`: `-cwEarly` skips the warming up.
3. `System.Func<bool> homeStop = ...`: `-cwRunHome` makes him not stop for machines.
4. `var back = ...`: `-cwRunNow` skips the walk to the point in front of the block, he runs from the first step.
With `-cwEarly` the log's "cleared in ... s" is meaningless.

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
- The raid clock's own gate: all checks pass, no exceptions (siege scene, with nothing in the hook), on b913298cf and again on the merged code: `runs/raidclock_gate.txt`.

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
