# Coder 4: JOB 3 part 2, the Survival_Fire real-key drive (12-11)

Branch: survival/firedrive. Trunk 322cc599 (ENV-ALL) is merged in.

The video is one unedited take, cut into two parts:
- `reports/playtest/2026-12-11_firedrive/firedrive_part1.mp4` (2 min 35 s)
- `reports/playtest/2026-12-11_firedrive/firedrive_part2.mp4` (2 min 58 s)

About the video:
- Each part is under 20 MB. The frames are 1280x920: the game on top, captions in a black band under it, so no caption covers the HUD.
- The frames are real screen grabs of the Game view, HUD included.
- The stills and `drive_log.txt` are in the same folder.

How the take was played:
- Only the real keys and mouse went in: Input System state events, read by WalkerInput, OneRig, Dig2Rig and FireRig.
- Nothing in the take calls the rigs, and no fire values are set by hand.
- Long walks and waits are time-lapse. The caption says the speed ("time x4").

## Cons first

1. **NOT REACHED: the snow wall does not shelter the fire.** 26 shovel loads (2.46 m³ moved) built a wall 0.71 m high, 1.3 m upwind. Shelter went from 0.15 to 0.14. Why:
   - `SnowRig.ShelterAt` casts its rays from 0.5 m and 1.3 m above the fire.
   - A knee-high wall only blocks the 0.5 m ray, which counts at 0.6 weight.
   - The rays fan out (`raySpreadDeg`), so a hand-shovelled wall about 2 m wide blocks the centre rays only.
   - The flame keeps leaning. The video says so in its caption; it is not faked.

   Settings that would make it reachable, real-world sense first:
   - Lower the shelter ray heights to campfire height (about 0.25 m and 0.7 m instead of 0.5 m and 1.3 m), since a knee-high wall does shelter a campfire.
   - Or narrow `raySpreadDeg`.

   I have not changed these. `ShelterAt` is in SnowRig, which is shared with the felt-cold code, so this is the Lead's call. The scripted check's wall test still passes (shelter 0.78) because it uses the WallCollider.
2. **Too easy: one shovel of snow drowned a Big 27 kW fire.**
   - Standing by the wall, V took the deepest snow in reach (the wall). One scoop wet the wood to 3.71, against 0.70 to smother.
   - The scoop is not capped per throw: `throwScoopR 0.5` × `throwShare 0.6` × the wall's depth × `throwDensity 200`.
   - In take 3, standing on melted-bare ground, 30 shovels did not drown a 17 kW fire. So the result swings with where the player stands, not with what a shovel holds.
   - Fix: cap the kilograms per throw at about one shovel (around 4-6 kg of snow). I left this alone: it is a rule change and not asked for.
3. **The two tree fires (snow vs stones) are not in this take.**
   - In take 1 both died within a few minutes in the 7 m/s risen wind. One read "Dead 0 kW, 2/2 lit", which looks like a rules oddity: lit pieces on a dead fire.
   - Deep snow is missing too. The valley around camp has only about 15 cm of packed crust, not the deep loose snow a drowning fire needs.
   - The scripted check shows the contrast instead: 45 min on 120 cm of snow with no base, Small 2.8 kW sunk 7 cm, against stones at 3.8 kW (still `05_melt_pit_no_base_vs_stones.png`).
   - Settings that would make the drowning reachable by play:
     - a deep drift by the tree, or
     - `drainPerS` 0.004 → 0.001, so a 3 kW fire's own melt pool passes the 1.2 kg mark.
4. **Drying beside is now fast:** about 12-28 game s at 1.7-2.0 m from a Big 25 kW fire. That is right for a big fire on the lee side. With a small fire (1 kW, take 1) it takes about 9 minutes.
5. **The dig HUD is dark grey text.** It reads on day snow but barely at night (`night_02_away.png`). There is no overlap any more: the dig lines start at y 160, below the "feels like" block, and the fire readout sits under them.
6. **F picks up the nearest piece.** Near the felled tree that is usually a log. The drive laid the wrong piece down again (Q) and tried closer. A player meets the same thing, so it may be worth a "pick up what you aim at" rule.
7. **The scene starts in daylight at 17:12** (light 1.00). Night needs two presses of Shift+N.

## What was reached by the rules (take 4, the video)

| State | Result |
|---|---|
| Tools 1-4 in Survival_Fire | Key 1 shovel works (26 throws, 2.46 m³). Pick: 2 strikes, ground 0.15 → −0.62 m, 1.86 m³ soil. Raise: soil 1.86 → 0, ground +0.33 m. Level (E stake): packed 0.051 → 0.210 m³ |
| Damp branch on embers | Does not catch: steam 0.20; drying takes 0.22 of 1.13 kW |
| Match, nothing dry | "the match burned down, nothing dry to catch" |
| Chop the dead tree | Down after 6 blows, 13 dry pieces |
| Three twigs, then a branch | The twigs catch from the coals with no match (Ember 1.1 kW, 3/5 lit); the branch catches → Small 3.0 kW |
| Feed it | 3 branches and a log → Big 23 kW, flame 1.44 m |
| The wind rises, the flame leans | 1 → 4.9 m/s at the fire (6-8 m/s open) |
| Damp wood laid beside | Wet 0.31 → 0.25 (burnable) in 12 game s, 2 m off on the lee side |
| Night | Light 0.00. The ground's shape reads a few metres out away from the firelight (`night_02_away.png`) |
| Oil and a spark | 2 l poured, 1.2 m from the plate. 2 shots, "a spark off the metal - the oil caught" |
| Burning cue | Only while standing in the lit oil: orange edges plus "burning: step out of the fire" (`hud_10_burning_cue.png`). Gone after stepping out |
| Wind label | True every time ("wind 7 m/s from the right / ahead left / behind") |
| HUD | Real grabs `hud_00`-`hud_12`: no overlap. The 520×84 info box shows "snow x1.00 wind x1.00 load x1.00" |
| Snow on the fire | Drowned: Big 27 kW → 0 kW, 0/10 lit, steam 0.64 (too easily, see con 2) |
| Snow wall | NOT REACHED (con 1) |
| Fire on deep snow vs on stones | Not by play (con 3); the scripted check shows it |

## The Lead's two scripted-check faults (fixed)

Both came from the ground, not from the fire code. Since 0fd3d0de the valley lays a 15 cm packed-snow base everywhere (`packedBase` in OneValleySettings, part of the level-pack/world-drift work), including under the start fire.

The start fire melted into that crust and its meltwater pool (1.8-3 kg) soaked every new piece:
- two logs made Steady 12 kW (Big 24 kW before);
- the night series topped out at Steady 18.8 kW, so `12_night_big` failed;
- at step 12 the main fire was an Ember at 2.5 kW.

Fixes:
1. **The start fire's spot is melted to the ground at setup** (`FireRig.Setup`, through GridFireSnow). A fire that has burned down to embers has long melted through 15 cm of crust.
2. **Hurt follows the heat** (`Burn.HurtPerS`):
   - It hurts whenever the fire is above Dead, at `hurtPerKw × kW`.
   - It reaches the flame radius, or the glowing bed (`emberBedR` 0.35 m, a new setting) when there are coals.
   - So embers burn a boot less than open flame. The unit test now says this: `StandingInTheFlameHurtsEmbersLessAndDeadNot`.
   - ENV-ALL walkers read the same rule through `FireRig.HurtAt`.

The Survival_Fire scripted check passes, all OK (0 errors):
- two logs make Big 25.0 kW;
- standing in the fire hurts 3.9 a second;
- `12_night_big`: Big 31.0 kW.

## Files

- `FireScene/Editor/FireDrive.cs` (new): the real-key take. Run it in a WINDOWED editor: `-executeMethod GE.Survival.FireScene.EditorTools.FireDrive.Take`.
- `Dig2Rig.cs`: in the one-grid scenes the dig HUD starts at y 160.
- `FireRig.cs`: the debug readout moves under the dig HUD, and the start fire's spot is melted to the ground.
- `Burn.cs`, `BurnSettings.cs`, `FireTests.cs`: hurt follows the heat.
- `tools/anim/make_video.py`: takes the frame size from the frames, puts the captions in the band, and can cut parts (first and last frame).

## Tests

- **Full EditMode suite:** 832 tests, 830 passed, 1 skipped, 1 failed. The failure was `WX2Tests.Glow_flickers_and_covers_by_day_only`, in old `_Game` code I did not touch: a random flicker came out at 0.911 against a limit of 0.900. It is flaky, and passed 9/9 in both re-runs of WX2Tests. Its random range should be clamped, which is a follow-up for whoever owns WX-2.
- **Survival_Fire scripted check:** PASSED.
