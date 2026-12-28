# EXP-1: a 1 km exploration test world on a bench

Written by the Lead, Wed 9 Dec 2026. For **Coder 2 on PC1**. Approved by the director today ("I agree"), with his additions: big trees, Valheim-style ground levelling, and world generation taken seriously. Serves ROADMAP: the exploration question for ring 2 ("is walking through this world interesting, and can you get lost and find your way back").

## What this is, and is not
- A **bench scene**, separate from ring 1. It answers a feel question. It is not the game's world code yet.
- No factory, no heat or cold, no save, no sound, no new art. Stand-in shapes only (boxes, cylinders, cones), clearly placeholders; real models come from Blender later.

## Where you work
- Branch `coder2/exp-1`, cut from `origin/explore/frontier-ring1` (tip c907aa27 or later). Only the Lead merges. Main is never touched by game code.
- **New files only:** `Assets/_Game/Scripts/Explore/`, `Assets/_Game/Scenes/Bench_Explore.unity`, tests in `Assets/_Game/Editor/Tests/ExploreTests.cs`, new knob lines `explore_*` appended to knobs.csv.
- Do not edit any existing script. You may call `Raider4Body` and set `Raider4Rig.GroundY`.

## Build (cap about 600 lines of C#)
1. **Ground from a seed.** 1 km x 1 km, height from layered noise, same seed = same world. Knobs: seed, largest height (start 25 m), size of the big landforms, roughness. It must contain, by rule and not by hand:
   - one long ridge too steep to walk (over 35 degrees), cut by one or two passes;
   - one frozen lake: a wide, dead-flat low area;
   - rolling ground elsewhere.
   - Use Unity Terrain or your own mesh chunks, whichever is smaller; say which and why in the note.
2. **Giant trees.** 30 to 60 m tall, trunk 2 to 4 m thick, sparse (about 40 in the square kilometre), in a few groves plus some lone ones, placed from the seed. They are the landmarks: the trunk shows in the fog near you, and the crown should read as a dark shape above the fog from far away. Give the fog a height fall-off knob so tall things show further than ground things.
3. **Fog.** The same sight distance as ring 1 (read the ring 1 fog knobs; do not change them).
4. **A walker.** A simple third-person capsule, run 6 m/s, with the camera values from the `fight_cam_*` knobs. Your own small controller; do not reuse the ring 1 player.
5. **Things to find**, placed from the seed, at least 150 m apart: 2 metal things (a box each), 2 warm things (a low cone each), 1 nest with 3 raiders (`Raider4Body`, wandering slowly within 30 m of the nest; no attack), and the start point with one mast.
6. **Masts.** N plants a mast where you stand (free on the bench). A mast is a thin 8 m pole with a light.
7. **The radar.** Hold Tab: the walker slows to half speed and a square screen shows in a screen corner (plain UI, no styling job).
   - A sweep every 4 s; range 80 m; blips appear as the sweep passes them and fade until the next sweep.
   - Three blip kinds only: warm, metal, moving (a thing counts as moving only if it moved since the last sweep). No names, no ground shape, no distance numbers.
   - Your masts show as steady marks at any range up to 300 m, so a chain of masts is the way home.
   - Knob `explore_radar_heard_m` (start 60): on each sweep, raiders within that distance walk to where the sweep was made. 0 switches it off. The director will judge if this is too much.
8. **Levelling tool** (the Valheim idea). Hold L: the ground in a 6 m circle moves toward the height under your feet, snapped to 0.5 m steps, at most 8 m up or down from the original ground, and it takes time (start: 2 s for a full circle). This is how flat building ground would be made; here we only test how it feels and looks.
9. **Raider feet on the ground:** set `Raider4Rig.GroundY` to the terrain height.
10. **Knobs** for every number above. No number typed in code.
11. **Tests (edit mode):** the same seed gives the same heights and the same places for trees and things; a different seed does not; the ridge has at least one walkable pass from one side to the other (a simple flood fill on slope is enough); the levelling tool never moves ground more than 8 m from the original; the radar's blip list equals the things in range, and a thing that did not move is not listed as moving.

## Done looks like
- Compiles; the suite stays green (last count: 320 passed, 0 failed, 1 skipped) plus your tests; the bench scene plays.
- Stills in `reports/playtest/` named `2026-12-09_exp1_*`: a grove in the fog from the ground, the ridge with a pass, the radar held up near the nest, a levelled pad on a slope, and one top-down picture of the whole square (no fog) so the director sees what the seed made. A short clip if you can.
- Numbers in the finish note: seconds to walk corner to corner, how far away a tree crown is still visible, ms per frame, and what the seed-to-world time is.
- Push, report the tip with `git rev-parse HEAD`, and write `reports/session-log/<real date> Coder 2 - EXP-1.md`: what is in, what is cut, every knob, and your honest notes on what looked wrong or dull.

## Rules
- Over the line cap: stop, push what works, report what is cut. Cut order if short: levelling tool last to go; raiders hearing the sweep first to go.
- If something blocks you for more than a few tries, stop and tell the Lead plainly.
- No deletes or force-pushes. Answer in English.

---

# EXP-1b: stop the hopping, and a mood pass

Added by the Lead, Wed 9 Dec 2026, after the director watched the EXP-1 clip: "the character keeps jumping up and down" and "set the mood a bit more: snow, and make the world less bright". Branch `coder2/exp-1b` from the newest `origin/explore/frontier-ring1`. Files under `Scripts/Explore/` and `explore_*` knobs only. Cap about 200 lines.

## 1. The hopping (a bug, found by the Lead in `ExploreBench.Tick`)
`vy = Walker.isGrounded ? -1f : ...` then `Walker.Move`. Going downhill at 6 m/s the capsule leaves the slope, falls, lands and leaves again: that is the hop. It is not a navigation problem.
- Fix: the ground is a height map, so glue the walker to it. Move in x and z, then set y from `W.Sample(x, z)` (keep the CharacterController only for trunks and walls, or drop it). No falling state at all on walkable ground.
- Slopes over the walk limit (knob, 35 degrees) refuse the move instead of sliding.
- The camera height follows the walker through a short smoothing (knob, about 0.15 s) so small bumps do not shake the view.
- Test: walking 200 m downhill on the seed's steepest walkable slope, the walker's height never differs from the ground height by more than 2 cm.

## 2. Mood pass (bench-only overrides; do NOT change the ring 1 fog knobs)
Aim: late dusk in a blizzard. Dark, cold, lonely. Not white.
- Sky and fog colour: a dark blue-grey (start about RGB 0.16, 0.19, 0.24), set by `explore_*` knobs on the bench camera and fog. Ground fog distance unchanged.
- Light: one dim, cold, low light (start intensity 0.35) and low ambient, so the snow ground reads mid-grey-blue, not white.
- Falling snow: one particle system that follows the camera, slanted by a wind knob, denser than feels comfortable (start 1,500 flakes in a 30 m box). Placeholder; SNOW-1 in the game replaces it later.
- Trees: trunks and crowns near-black. Crowns must read as dark shapes against the dark sky from 200 m: if they vanish, lift the sky a little, not the trees.
- Ground: break the flat colour with a low-contrast noise in the ground shading or a tiling grey texture made in code, plus scattered dark rocks from the seed (boxes, 0.5 to 3 m, about 300 in the square, denser near the ridge), so distance and slope can be read.
- Ridge: 60 m tall, steeper, dark rock colour on faces steeper than the walk limit, snow colour only on the flatter parts. It should show above the fog as a dark wall from far away.
- A small warm light on the walker (a lamp at the chest, range about 8 m, knob) and a warm light on each mast: the only warm colours in the scene.
- Radar: nothing new, but set `explore_radar_heard_m` to 0 for the stills and say so.

## Done
- Suite green; stills `reports/playtest/2026-12-09_exp1b_*`: the same six views as EXP-1, plus a clip of a downhill run that shows no hop. Finish note with every changed knob and what still looks wrong.
