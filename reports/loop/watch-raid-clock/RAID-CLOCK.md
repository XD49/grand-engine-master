# The Watcher's raid clock, and real machines for the light

Coder (raider), 24 Dec 2026. Branch `survival/env-1`. For Coder 3 (the gaze), Coder 2 (the light's cost) and the Checker.

## Gaps first
- **It has not run together with Coder 3's gaze.** The gate plays the gaze's part. The two branches are not merged.
- **Nothing here has run in the crash world.** `Begin(null, place)` and the crowd were tried on the siege field only.
- **The chase waves are not in it.** After wave 9 no wave comes. Machines that leave, and the raid on the base, are also later steps.
- **When nobody is killed, late waves are small.** At 40 alive a wave is cut. In the gate wave 7 sent 2 of 13.
- **With the switch on, machines run at the fire, not at him.** The usual hunters still go for him. "Go to where the eye last saw him" is step 3.
- **The frame time of the crowd is not usable from this PC.** It was busy: 17.7 ms with none, 15.3 ms with 40.
- **One old line of the life gate was red** (2c: 1 shot of 32 went through a far machine, at 67 m). It was red once before this work. Its cause is not found.
- The rows on the Alt+T panel are not looked at on a screen.

## What is built (all in `Swarm/`)
- **The switch:** `SwarmSleeper.WatcherRaid`, off by default, off again at each Play, on the Alt+T panel. Off = the raid as it was.
- **On:** a beat is seen and heard and makes no machine. A pulled or dropped core is silent.
- **The events:** `SwarmSleeper.Beat` (each beat, before any wave) and `SwarmSleeper.Blasted` (the last blast).
- **The clock:** `RaidClock`, outside the sleeper. Nine waves by Systems' table, one breaker with wave 8, at most 40 alive.
- **The calls:** `RaidClock.Ensure()?.Begin(sleeper, place)` on found, `End()` on free, `Hold(seconds)` for a flash. The last blast holds it 10 s by itself.
- **Two live sliders:** assault speed and assault size. One button starts and stops the clock without the gaze.

## Measured (`gates.txt`)
| | Result |
|---|---|
| Nine waves with the fire out | all came, the worst 0.03 s off the table |
| Last blast | the table waited 10 s |
| Free for 20 s, then found again | no wave, nobody removed, then wave 5 |
| Core carried 9 s, dropped 9 s | no beat, the swarm not led to it |
| Switched off in the middle | the old rules at once |
| Old checks | two sieges, two plays and the bot siege pass; life gate 28 of 29 |

## For Coder 2: real machines in the pool
Your code must reference the assembly `GE.Survival.Swarm`.
```csharp
var crowd = SwarmCrowd.Stand(poolMiddle, 6f, 40);   // real swarm machines on places inside 6 m; null = no ground yet
// wait a second, measure
crowd.Clear();                                      // gone, the swarm as it was
```
- They cost what a real wave costs: they think, find their way, move their legs and throw shadows. They do not bite.
- They are put back on their places every frame. None stands nearer than 1.5 m to the middle.
- With no swarm in the scene it makes its own and takes it away again.
- Here the swarm's own code took 0.10 ms with none and 0.48 ms with 40. The rest of the cost is drawing: that is your measure.
- Their legs throw no shadow, as in the game. Only the bodies do.
- For a real wave that comes and fights: `SwarmSleeper.WatcherRaid = true; RaidClock.Ensure().Begin(null, place);`
