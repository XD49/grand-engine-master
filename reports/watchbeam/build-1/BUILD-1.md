# BUILD-1: the sleeper world in a normal build

Branch `survival/build-1`, cut from survival/sleeper-1 at 498873ce1. A normal build (not a development build), 1920x1080, seed 1, RTX 3060 Laptop.
**Result:** 0 errors in the player log over 10.9 minutes from 20:00 and 2.9 minutes from noon, with the Watcher locking on 16 and 2 times.

## Weak points first
1. **A tester played, not a person.** Its keys go through the Input System. Forced: health and warmth held up, a 0.25 s trigger, wood taken and set down by the game's own calls, the Watcher called to him once. Each still says what was forced.
2. **The first version of this page counted feeding wrongly (found by the Checker).** It said "9 of 9 fed". On trips 2 to 4 the tester had pulled its own burning stick out of the fire and put it back. New wood was fed 3 times there. The tester is mended; the numbers below are new. Its line "one stick a trip is too little" was wrong too.
3. **The plain game (tester not compiled in) stood for 100 s with 0 errors. Nobody walked in it.** The walks used the same build with the tester added.
4. **One seed, one route, one laptop.** No raid at a camp was played, no save was loaded in the build.
5. **"In the forest" is one tree with 12 sticks under it.** The world has no denser place near the crash that also has loose wood. At 20:00 that picture is almost black.
6. **The wood's shadow is nearly invisible, before and after alike:** in the editor 0 pixels at noon, 11 from the moon and 45 from the fire at 20:00. "Same as before" is shown; "a clear shadow" is not. In the build the snow never stands quite still, so its shadow counts (0 to 380) are mostly noise.
7. **The wood pile at night never came to rest in the editor** (166,000 pixels moved; the same layer drawn twice also differed by 109,000). It is not used as proof.
8. **A strict test build still names one missing set**, 138 lines (its own section below). I judge it harmless; that is read from the code, not proved.
9. **Large black ground by the wreck at noon** is in the editor too, at the same places: `12_ground_noon.jpg`. The build does not cause it. I did not look for the cause, and it has no owner.
10. **The build's guard is narrow.** It checks each shader name and each keyword written in the code, one at a time. It does not check keywords used together: a see-through URP Lit that also glows would pass and could still be drawn wrong. The walks met no such material.
11. **The HUD is in the pictures of the wood proof.** The tester switches it off, and the game shows it again. My label "HUD hidden" was wrong. It is in the before and the after alike.

## Feeding a fire works, also a very low one
The 11 failed trips before that were the tester looking down at a fixed 40 degrees. The game counts wood as "on a fire" only when the crosshair's point is near a burning fire (`WoodFireHold.FireNearAim`) and the piece lands by hot wood (`CrashWatchRig.LandsOnFire`). The tester now turns the crosshair onto the hottest wood and presses Q. No game code changed.

**New, cold wood caught 12 times of 12 in the build:** once in each of the three first runs (7.7 kW), and these 9 (one branch of 0.14 kg each):

| Fire when fed | Hot after | Run |
|---|---|---|
| 7.6 kW, twice | 1 s | w4, w5 |
| 2.0, 1.5, 1.2 and 1.1 kW | 7 s | w4, w6 |
| 0.6 kW | 9 s | w4 |
| 0.4 kW | 16 s | w6 |
| 0.1 kW | 29 s | w6 |

All 9 were in flames 6 s after that. Wood set down when the fire was out did not catch. The game says so: "the fire is out: the stick will not catch, it needs a flame" (trips 6 and 7 of w5, `facts/player_w5_lines.txt`; my own fact line shows only the words before it, "set the stick down"). The words did turn to "Lasts the night" (trip 3 of w4 at 04:43, trip 1 of w6 at 03:26, both close to dawn).

Weak here: one kind of wood, one place, no wind at the fire, and the branch comes into the hand by the game's own call, not by F.

## Why the fire's words go missing
The words show only behind F12 (the Lead's order of 25 Dec), so no player meets this now. There are three cases, each seen in the log, and a short fourth:

| State of the fire | What the log says | Seen in |
|---|---|---|
| **Burning low, embers under 0.5 kW** | the rule gives a fire under 0.5 kW no words (`fireKw`) | w5, w6 |
| **Looked at from the edge** (seen only on embers without a flame, 1.15 kW and less; by the code it holds for any strength) | the crosshair must be within 12 to 17 degrees (it grows with the fire's width; 13 on these) of a point 15 cm above the middle of the hot wood. The tester looks straight at the hottest piece, and with embers at 1.15, 1.03 and 0.6 kW that was 13 degrees off: the words went away, and at 0.6 kW they blinked | w4 |
| **Out** | there is no fire to speak of | w5 |
| **He has just turned to it** | no words until the first count is done, a moment | w4 to w6, e.g. w6 at 20:36 and 13:03 |

**Fed again from embers:** the words stay away until the new wood catches: 17 s after it was laid at 0.4 kW, 30 s at 0.1 kW. In that time the fire tells him nothing, although the branch will catch and, in one case, last the night.

**The first runs' trips 3 and 4:** I repeated them, pulling the tester's own stick out again (w5, FORCED). Trip 4 came out the same: 0.48 kW left in the fire, no words; the stick back in, 0.64 kW, words. Trip 3 did not come out the same. The nearest to it is trip 2 of w5 (a stick of 0.041 kg, 1.9 kW; there 0.04 kg, 1.6 kW), and there the words were present. That miss stays unexplained; the edge of the look is only a guess.

Nothing is changed in the fire's words. If you want it, two small things in `FireScene/WoodFireLast.cs` would need your grant: measure the look to the nearest hot wood instead of the middle, and give embers under 0.5 kW a word of their own.

Facts: `facts/w4_new.txt`, `w5_repeat.txt`, `w6_low.txt`; the first runs: `w3_night.txt`, `w2_night.txt`, `w2_noon.txt`. Picture: `11_fed.jpg`.

## What a build was really missing (the Checker's note 1 on SNOW-EDGE-2)
My earlier "25 shaders left out" was wrong. I built the old way again and asked that build for all 24 names the running game looks up:

| Lost | What it did |
|---|---|
| **2 shaders by name:** URP Particles/Simple Lit, URP Unlit | 4,963 exceptions in half a minute; the rifle not drawn in his hand; no machines came |
| Keyword sets (glow, see-through, cut-out, fade) of shaders that were there | drawn wrong or not at all, no name missing |
| The wood's variants (BatchRendererGroup) | no wood |
| Bloom at normal quality | gone without a word |
| Fog | gone without a word |

The other 22 names were there: most lie in a Resources folder, or an asset points at them. Picture: `1_old_way.jpg`. Log: `facts/w_old.txt`, `facts/player_w_old_first60k.txt` (the first 60 kB of 3.9 MB).

## What was changed
- **The list: a folder of 19 materials** (`Loop/Resources/BuildKeep`), each one shader with one keyword set the code uses, and `look.asset` for bloom and the tone curve. **Not "Always Included Shaders":** that keeps every keyword set there is, a huge number for URP Lit. A new name or keyword in the code without a row stops the build and says which (`Loop/Editor/BuildKeep.cs`).
- **GraphicsSettings:** BatchRendererGroup variants "keep all" (the wood); fog modes chosen by hand, because the game turns fog on in code.
- **Scene list:** Survival_Loop first. Survival_Fire2 is still listed, but switched off.
- **`Loop/BuildStart.cs`:** a build throws the same four switches as the director's Play menu. Without it a build starts the OLD camp.
- **The lock light and the wood.** The light's own shadow passes cannot draw the wood. The editor left it out silently; the build logged an error. The wood is now on batch layer 1 (`WoodDraw.BatchLayer`, the Lead's grant, that file only) and the light leaves that layer out. The wood throws no shadow in the lock light, as before.
- **The tester** (`WatchBeam/BuildWalk`) compiles only with `GE_BUILDWALK`; the game never holds it.

The old comment in WoodDraw.cs ("now: strip") is corrected.

## Proof for the wood's layer
**1. Editor, one frame held still, drawn on layer 0 and on layer 1** (taken only when two frames running were equal; the HUD is in the picture):

| Place | Time | Wood pixels | Changed, whole picture |
|---|---|---|---|
| By a fire | 12:03 | 5,890 | 0 of 2,073,600 |
| By a fire | 20:06 | 6,535 | 0 of 2,073,600 |
| At the wood pile | 12:15 | 65 | 0 of 2,073,600 |
| Under a tree | 12:30 | 5,098 | 0 of 2,073,600 |
| Under a tree | 21:01 | 2,303 | 0 of 2,073,600 |

For this run only, the constant was made a variable. The committed file has a constant.

**In the Watcher's light.** At the places above he was wandering, his light off. So one more, with him locked and wood lying 2.1 m away, inside the light. Flames and his light move there even with time stopped, so I took 12 pictures of each layer in turn. A pixel counts as changed only when the two sets of 12 do not overlap:

| Time | Wood pixels | Changed, whole picture | Pixels that move by themselves |
|---|---|---|---|
| 12:56 | 34,521 | 0 of 2,073,600 | 159,841 |
| 21:52 | 36,378 | 0 of 2,073,600 | 191,591 |

So the wood in his light looks as before, up to that movement: a change smaller than it, in those moving pixels, would not show. Pictures: `9_light_noon.jpg`, `10_light_night.jpg`. A first try at this (`p_*2_wrong_before.txt`) was wrong: its "before" also took away his own shadow, which the game never did.

**2. The first four places from the build:** `5_wood_fire.jpg`, `6_wood_tree.jpg`. Only layer 1 exists there, so these are for the eye, not a before and after.

**3. Shadow and firelight,** layer 0 and 1 drawn in turn, twice, at the same four places: equal every time. By the fire at 20:00 the wood's mean brightness is 179.2 with the fire lamps on and 102.6 with no lamp, on both layers.

**4. The walk with the Watcher locking:** 0 errors, 16 locks at night, 2 at noon.

**5. Who else uses batch layer 1:** a grep over all .cs under Assets for `batchLayer` finds only WoodDraw.cs, WatchBeamRig.cs and the tester (BuildWalk.cs, which compares the layers). URP's own passes take all layers. The GPU Resident Drawer, which uses 28 and 29, is off in both pipeline assets.

My first try left out layer 0. That changed over 85% of the picture and flattened his body; it was dropped.

## Asked for by name, beyond shaders
- **Resources.Load:** only `Sfx/shave` and `Sfx/shave_01` do not exist (LoopWood.cs:173); the code falls back by design.
- **Files a build does not have:** the MixPlayTune and WalkPlayTune presets and the Playground tune files, so a build uses the asset values.
- **Camp/PlayLog.cs:37** wrote outside the game's folder in a build. Now a build writes under `Application.persistentDataPath/playlog`; the editor writes where it did (the Lead's grant, that line only). Seen in both kinds of run.
- **Reflection by name** (CrashWatchRig, ColdScene, LoopCraft, LoopGrip, LoopInventory, LoopRig, LoopSwing, LoopWood, PlayerCount): works in this Mono build. An IL2CPP build could strip some; not tested.
- **Scene names:** LookTest exists only in Survival_Fire2, Survival_SiegePlay is not in the list. Both are test scenes.
- **Models not readable** (tools, crates, the mannequin, stairs, rock slots): no error came in any run.

## The 138 lines of the strict build
- **Set:** `DOTS_INSTANCING_ON PROCEDURAL_INSTANCING_ON`, pass 2, vertex and fragment. Particles/Unlit 66 lines, GE/ParticleVeil 66, Particles/Simple Lit 6.
- **What pass 2 is:** the shadow pass in the first two; in Simple Lit the depth pass.
- **Which effects:** smoke, steam and sparks of a fire, the puffs where snow puts wood out, his breath, gun sparks and puffs, the falling snow.
- **Where it would show:** a missing shadow or depth of those particles, never the particles themselves. They are flat cards, which do not draw with this set. Read from the code, not proved. Left as it is.

## CostOfABurningStand: no commit turned it red
Limit 0.20 ms. Same laptop, the test alone, three runs each (`facts/forest_stand_test.txt`):

| Code | Editor code optimised | Editor code for debugging |
|---|---|---|
| Today (the branch underneath has the same) | 0.30, 0.34, 0.39 ms | 0.80, 1.03, 1.29 ms |
| First version of the forest code (072addf82) | 0.36, 0.37, 0.38 ms | 0.84, 1.04, 1.30 ms |

It was red on this laptop from the first version. The other PC noted 0.229 ms on 13 Dec, red too. Main has neither the forest code nor this test. The fire model is not touched.

**Changed on the Lead's word:** 0.45 ms for the 100 burning trees, 1.15 ms for the stand of 1,000 (its old limit of 0.5 was never met either). The test names this laptop and says that 0.20 and 0.5 were the first aims and never met. With the editor's code set to debugging it only tells its numbers. With these limits: 0.251 and 0.675 ms, all 79 fire tests pass (26 Dec 01:31; the last lines of `facts/forest_stand_test.txt`).

## Pictures and logs
`1_old_way` old against new · `2_rifle` · `3_footprints` · `4_beam` · `5_wood_fire` · `6_wood_tree` · `7_editor_wood` before and after · `8_hull_fire` · `9_light_noon` · `10_light_night` · `11_fed` · `12_ground_noon` editor against build (all .jpg)
In `facts/`: `w_*` the tester's facts from builds, `w2_*` and `w3_*` the first runs with the better aim, `w4_*` to `w6_*` the runs with new wood on a low fire, `p_*` the editor wood proof (`p_*3` in his light), `player_*` the player logs, `build_*` the build results, `strict_misses.txt`. Build size 186 MB (177 MB the old way).
