# LAG-1: why the combined world gets slow

Measured on 14ba97dc9, seed 1, laptop, in the editor's Game window (1920 x 888), 12-28. **Nothing in the game is changed.** Branch `survival/lag-1`: the probe and this page only.

## Weak points first
- He is placed and slid between five spots at 6 m/s with health and warmth held; it is not a real walk. One stick is fed every 20 s in run 1.
- All in the editor. A built game was not measured. The profiler itself adds about 5 ms where it is on.
- The "less wood" test takes the wood away altogether: its fire sums, its bodies and its drawing. So it shows what the wood costs in all, not what one mend gives.
- The 877 ms freeze did not come again. Its cause is likely, not proved.
- The 21 s world load is not split up.
- The first wind-check test (run 3) was void: the game set the check again every frame. Only run 4 counts for it.

## The cause of the slow day
**It is not the day. It is the walk north.** Every dead tree's twigs and sticks become real pieces when he comes within 30 m (`Deadfall`, `realM` 30), and they stay real. One walk to F5 and back takes the wood from 295 to about 1,180 pieces and the physics bodies from 729 to about 2,400. The wood code goes over every piece, every frame.

| same place: hull, looking south | wood | mean ms | worst ms |
|---|---|---|---|
| before the walk, dusk | 295 | 22.6 | 44 |
| after it, night | about 1,180 | 40.8 | 104 |
| next day, clock 178 | about 1,170 | 44.7 | 120 |

Night rounds 1 to 4 were 41 to 57 ms, day rounds 35 to 47 ms. It never recovers.

| wood taken out by distance from him (run 2) | pieces | mean ms | worst ms |
|---|---|---|---|
| hull, all | 1,187 | 49.4 | 123 |
| hull, within 40 m | 346 | 25.1 | 75 |
| hull, within 15 m | 146 | 22.6 | 37 |
| F3, all | 1,190 | 52.9 | 181 |
| F3, within 40 m | 978 | 43.7 | 150 |
| F3, within 15 m | 205 | 23.7 | 53 |

**The slow spot at F3 to F5 is the same cause.** Most of the trees' wood lies there: 978 pieces within 40 m of F3.

## The top three costs in the slow state (F3, night, profiler on, frame 53 ms)
| | ms a frame | with 352 pieces |
|---|---|---|
| 1. The fire model's step (10 times a second), over all wood | 8.4 to 10.7 | 1.8 |
| 2. "Hands": bookkeeping of what can be picked up, over all wood though his hands are empty | 3.4 | 0.7 |
| 3. Drawing upkeep of the wood (`ShowWood`) | 1.2, later 3.3 to 4.4 | 0.6 |

Then: showing the fires 2.1, the dead trees' own tick 1.9, the wood's fixed step 1.3 to 2.5, aim 1.2, body sync 0.65. All the wood's parts together are about 23 ms of the 53, against about 6 with 352 pieces.
Items 2 and the trees' tick look up pieces in a plain list, so by the code their cost grows faster than the number of pieces.

## The hitches of 100 to 160 ms
**The wood's wind check.** Each square metre with wood asks for its wind shelter again every 2 s, and most ask in the same fire step. About 340 checks a second at 0.19 ms each.

| run 4, hull, about 1,183 pieces | mean ms | worst ms | garbage a frame |
|---|---|---|---|
| check on | 42.7 / 41.9 | 104 / 163 | 1,570 / 1,547 KB |
| check off | 43.0 / 37.4 | 63 / 66 | 861 / 779 KB |

## The long freezes
- **Start of play.** Mostly the crash site's own setup. Times with the profiler on:

| frame | most of it |
|---|---|
| 6.0 s | `CrashWatchRig.LayHullNight` 4.2 s, `CrashWatchSearch.Update` 1.0 s |
| 4.7 s | `CrashWatchRig.Update` 4.3 s |
| 4.2 s | `CrashWatchRig.Update` 2.8 s |
| 1.7 s | `CrashWatchRestart.RunFirst` 1.6 s |

  For some time after the start, the number sheet's own flame check (`CrashWatchSheet.LogFlame`) adds about 30 ms to each frame.
- **877 ms at clock 1727 (his play).** In his log Unity starts 8 shader compilers right before that frame and 3 right after, and free memory fell 0.6 GB. So: most likely a shader compiled at its first use, in the editor. Which one is not known. It did not come in his next play or here.

## What it is not
- **Not the graphics card or drawing:** the card needs 5 to 15 ms and is never waited for. Particles, the wreck's drawing, lamps and the HUD turned off one at a time changed nothing beyond the noise. No heat limit seen.
- **Not awake physics:** 0 to 6 bodies awake.
- **Not the wood he feeds:** 78 sticks fed in run 1, and the wood stayed at 1,130 to 1,190.
- **Memory, not shown to be a cause:** free memory was 0.76 to 1.43 GB in run 4, with bursts of page reads (up to about 1,600 a second in the samples I read), but the slow and fast states follow the wood. Garbage collection does add 4 to 14 ms to the worst frames. Processor speed was steady at 103 %.

## Coder 3's three suspects
1. The 5 s collider count: the wreck was read again only twice in run 1; the patrol's whole update is about 0.45 ms a frame. Not a cause.
2. Dropped wood: not a cause, see above.
3. Log lines: 100 lines of 400 letters took 13.4 ms, so 0.13 ms a line. Not a cause.

## Grows with time, not seen to cost frames yet
Snow prints: 0 to 3,093 objects over run 1; meshes 768 to 3,995; graphics memory 516 to 1,031 MB. The code keeps every pressed place, by design. Not a forgotten pile, so not touched.

## Proposed mends (none built)
| | what changes for the player | what it should give |
|---|---|---|
| A. Cold wood with no heat in reach leaves the wood's every-frame passes, until heat, a hand, a tool or moving snow touches it. It stays drawn where it lies. | Nothing seen or felt, if waking is right. The risk: a piece that wakes late would catch late or not get wet. | The most. The upper bound is the table above: 49 to about 25 ms at the hull, 53 to about 24 at F3. |
| B. The wind check only for wood near heat, or spread over the steps as on `survival/wind-rays-1` (switch off there, its red points still open; tested to 120 places, there are several hundred here) | Nothing seen; a fire's wind answer is up to 2 s old, as now | Worst frame about 104 to 163 down to about 65 ms |
| C. Quick look-up instead of the list search in "hands" and in the trees' tick | Nothing | At most the 5 ms those two take |
| D. The start's setup spread over frames or done behind the black start screen (Coder 3) | Shorter or no freezes at the start | Up to about 14 s of single frames |

A distance rule alone (wood asleep past 40 m) would mend the hull but not F3: 44 ms stays there.
My order: C and B first (small), then A. All of A to C is in FireScene/ and Fire/, which need the Lead's grant.

## On 9b6482daa
Nothing under Fire, FireScene, Camp, Core or Snow differs from 14ba97dc9, so the cause stands. Changed are the machines (`CrashWatchPatrol`, `CrashWatchOwnJob`, `SwarmRig`), the start (`CrashWatchRig`) and the sheet: the patrol's 0.45 ms and the start's times were **not** measured again there.

## Files
`facts/`: run 1 (about 29 min, day and night), run 2 (timers and less wood), run 3 (start freezes; its wind test is void), run 4 (wind check, log lines, memory and processor). Probe: `WatchBeam/Editor/LagProbe.cs`. The timers inside the wood code were temporary and are not on the branch.
