# LAG-1 and the built player (Coder 6, 1 Jan 2027)

Trunk 67923c3d4, branch survival/lag-build-1, home PC (Ryzen 5 7600, RTX 5060 Ti, 32 GB), 1920 x 888, no frame cap.
His 51 switch rows, seed 1. The walk is 500 m straight out of the hull at 300 degrees, 4 m/s, through 667 trees.
PC quiet: no other Unity ran in any run used here (looked every 11 to 16 s, 0 seen).

## Weak points first

1. All times are from the home PC. His laptop is about 2 to 3 times slower (Coder 2's figures), and no build has run on it yet.
2. The walk moves him by placing him. It does not press keys, fight or build.
3. The build drops one shader set of the game: the blue ring on the enemies' glow (GE/SwarmGlowRing, FOG_EXP2 + INSTANCING_ON). The log asks for it 432 times in one run. The ring is probably wrong or missing in the build. I have no close picture of an enemy in the build. It must be mended before he plays one.
4. The trunk as it is refuses to build: the hull's skin shader GE/Survival/WallPlate has no row in BuildKeep. A material in my own folder keeps it, for this proof only.
5. Off/on tests swing by about 0.4 ms. A saving below that is not proven.
6. Two rows of the off/on tests ("all things on the ground", "only their shadows") found 0 parts. They are void; the stones and reeds have their own rows.

## A. The built player

**Does it build?** Yes: 0 errors, 245 MB, 16 minutes the first time. No exception in any timed run.
BUILD-1's lost sets (wood, bloom, fog) are there: wood, fire, bloom and fog look the same in both at the hull, 200 m and 400 m.
Still missing: the ring above, and sets for three particle shaders (Particles/Unlit, Particles/Simple Lit, GE/ParticleVeil: DOTS_INSTANCING_ON + PROCEDURAL_INSTANCING_ON). I saw no harm from those three in the pictures.

**Does it start his world?** Yes: the sleeper world, seed 1, 4 of 4 start switches on, 51 of 51 rows taken, all sheets read. World ready 17 s after the start (the very first start takes longer: it works out the rivers once).

**Frame times, mean ms**

| place | build (3 runs) | editor (2 runs) |
|---|---|---|
| hull | 8.4 to 8.9 | 12.9 / 11.5 |
| 0-100 m | 10.1 to 11.0 | 14.5 / 14.6 |
| 100-200 m | 10.1 to 10.8 | 18.4 / 14.2 |
| 200-300 m | 9.9 to 11.2 | 15.1 / 14.5 |
| 300-400 m | 7.2 to 7.9 | 12.3 / 12.3 |
| 400-500 m | 5.3 to 6.3 | 8.9 / 8.4 |

One of the three build runs is a development build; it is the slowest of the three.
Frames over 33 ms on the walk: build 5 to 6 in the whole walk, editor 64 and 14.
Two single hitches of about 250 ms stay in the build (see C1).

**Memory on the walk, seen from outside**

| | asked for | in memory |
|---|---|---|
| build | 2.1 GB | 1.3 to 1.4 GB |
| editor | 3.7 GB | 2.9 GB |

The editor climbed to 9.3 GB while my own profiler recorded at the end of the run. That is my tool, not his play.

**How he changes a switch or a number.** Tried, both taken at the next start:
- a switch: `my-switches.csv` beside the exe
- a number: `GrandEngine_Data/StreamingAssets/Balance/numbers.csv`
- a table: `GrandEngine_Data/StreamingAssets/Tables/*.csv`

There is no change while it runs. He closes the game, edits, starts again (17 s here).

**Missing in a build**
- no key to quit (Alt+F4 only)
- it opens in a 1600 x 900 window; full screen needs a start option
- no GE menus, no Inspector, so no live sliders
- the MixPlay / WalkPlay presets are not read
- the play log goes to the user's AppData folder, not to the project
- the F12 test-line panel still works

**My view.** Give him the build for play and keep the editor for tuning. It is the largest gain of all: about a third off the frame and about 1.5 GB less memory. To make it fit to hand over: the WallPlate row, the ring's shader, a quit key, full screen, one start file. About 3 to 4 hours, then one run on the laptop.

## B. What is drawn

**The card is not the limit.** A picture of half the width and height saves nothing. The processor is.
All drawing of the world costs 3.6 ms of 10 to 11. The other 6 to 7 ms are scripts, physics, particles and HUD.

| | hull | 60 m off, back at the wreck | mid-forest |
|---|---|---|---|
| draw calls | 2,440 | 3,368 | 3,570 |
| of them the stones | 1,108 | 1,717 | 1,813 |
| of them the darkening step (SSAO) | 983 | 1,482 | 1,348 |
| the standing forest | 384 | 471 | 427 |
| the sun's shadows | 259 | 299 | 827 |
| the crash site | 188 | 320 | 105 |
| reeds | 120 | 119 | 79 |
| triangles, millions | 4.6 | 4.8 | 5.0 |
| shadow casters | 326 | 296 | 800 |

The rows overlap: SSAO draws the solid things a second time, the stones too.

**What stands at 60 m (the laptop's worst spot, 3,617):** 5,341 drawn parts, 3,264 of them hand stones (cobble) of one part each. Half of all draw calls there are stones.

| off, one at a time | hull | 60 m | forest |
|---|---|---|---|
| all drawing | 3.6 ms | 3.7 | 3.6 |
| stones | 0.56 | 0.39 | 0.74 |
| SSAO | 0.43 | 0.35 | 0.44 |
| sun's shadows | 0.3 | 0.2 | 0.3 |
| shadows of the other lights | 0.2 | 0 | 0 |
| all lights but the sun | 0.6 | 0 | 0 |
| reeds, HUD canvases, physics step, bloom | within the noise | | |

**So "too much tree or stick?"** Partly: trees and litter together cost 2 to 4 ms of 7 to 11 in the forest, the trees more than the litter. Whole runs of the build with the tables changed, mean ms:

| | as he plays | no litter | no trees, no litter |
|---|---|---|---|
| hull | 8.4 to 8.7 | 7.9 | 6.6 to 7.2 |
| 0-100 m | 10.1 to 10.4 | 9.8 | 8.3 |
| 100-200 m | 10.1 to 10.4 | 9.4 | 7.4 |
| 200-300 m | 9.9 to 10.6 | 8.2 | 6.1 |
| 300-400 m | 7.2 to 7.3 | 6.3 | 4.8 |
| 400-500 m | 5.3 | 4.7 | 3.9 |

"No trees" also takes away everything that counts trees: their feet, colliders, wood and the litter under them.

**Graphics memory (development build).** 502 MB at the hull, 707 at 500 m, 697 back at the hull 25 s later.
So about 200 MB are taken on the walk and hardly any is given back within 25 s.
The ground behind him IS dropped as objects (drawn parts fall from 4,836 to 3,670). Meshes explain +15 MB and textures +10 MB. The other ~180 MB I could not name.
I did not walk further, so I do not know if it stops growing. A 2 km walk would show it.
Largest named: ground meshes 46 MB, the river stand-in 21 MB (one mesh), screen-size pictures 76 MB.

## C. Ranked: most frames for the least work

Hours are my guesses. "Home" is measured, "laptop" is Coder 2's measurement where there is one.

| # | what | gives | hours | risk | whose |
|---|---|---|---|---|---|
| 1 | he plays the build, not the editor | about a third of the frame, ~1.5 GB | 3 to 4 | a shader lost without a word; look at each new build | me |
| 2 | the enemies' ground map is read whole in one frame when he comes within 90 m of a sleeper and again when he is past 110 m | the ~250 ms hitch (editor 310 to 350), each time | 4 to 8 | spread over frames, enemies use the old map for a moment | Swarm |
| 3 | fire: WoodFireRig.Update | home 2.2 / 1.7 ms, laptop 4.6 / 0.8 | the office's | the fire is locked as played | office |
| 4 | snow: SnowRig.Update and flakes that hit things | home 1.2 + 0.8, laptop 2.4 to 4.5 + 1.7 | the office's | look of the snow | office |
| 5 | the stones: one instanced draw per 64 m cell instead of one object drawn each | half of all draw calls, home 0.4 to 0.7 ms | 4 to 6 | a taken stone must vanish at once; the aim outline needs its own part | Items |
| 6 | the pretend log burnt for a balance sheet (LogFlame) | laptop 1.0 ms for about the first 6,000 frames | 0.5 | none in play; the sheet's two rows stay empty unless asked | CrashWatch |
| 7 | SSAO from depth alone, without drawing all twice | up to 0.4 ms and 1,000 to 1,500 draw calls | 0.5 | the dark in corners changes: he must look | settings |
| 8 | my HUD: WorldHud.LateUpdate and LoopInventory.Update | home 0.6 + 0.45 ms, laptop ~1.0 for the first | 2 to 3 | low | me |
| 9 | garbage: LookTest.LateUpdate and Walker.Update make 60 to 75 % of the 640 to 740 KB a frame | fewer collections, ~0.3 ms | 1 to 2 | low | Fire scene, Coder 5 |
| 10 | a low stone mesh: the stones are Unity's full sphere | 0.9 to 1.4 M of 4.6 to 5.0 M triangles, few ms since the card is idle | 1 | the stone's outline | Items |

Not worth it now: fewer shadow lights (0.2 ms), reeds, HUD canvases, physics step, bloom, picture size.

**My pick, in order:** 1, 2, 6, then 5 with 10 in the same hour. 7 as an OFF switch he can look at.

Pictures, tables, logs (disk only): `C:/Users/User/AppData/Local/Temp/claude/s/916411075309/scratchpad/lag/` (compare.png: editor against build).
