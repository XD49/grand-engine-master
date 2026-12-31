# FOREST-LOOK-1: what Unity's air and light can do for the dead tree forest

A proposal. Nothing here is in the game he plays: every switch is OFF by default.
Every picture is the real game in Unity: seed 1, the real forest near the wake place, the game's own camera. No Blender, no separate scene.

## Weak points first

1. **By day the gain is modest.** An overcast white day has no sun, so no light shafts exist in nature and I built none. The day picture changes by a greyer sky overhead, far mountains showing as grey layers, a thin mist low between the trunks and snow on the leaning trunks. Look at `pairs_abc.png`: it is better, it is not a new world.
2. **The big gain is at night by the fire**, most of all in the game's own night blizzard (`night_fire.png`, lower row). That is where the air lever earns its cost.
3. **The sky lever turns the farthest trunks pale against the sky** (camera a, `lever_airsky.png`). The decided look is dark poles on white. Near and middle trunks stay dark; the farthest ones go lighter than the sky behind them. I softened it once; it is not gone.
4. **The shafts are a screen trick.** Only trunks on the screen cut a dark ray out of the fire's glow, and the ray has a hard edge in places (`night_fire.png` upper right, `game_camera.png` night rows). In thick fog I weaken them on purpose.
5. **Falling snow in depth is nearly invisible by day** (white flakes on white air). It shows at night near the fire. The flakes move with the camera when he walks: unverified in motion, I only shot stills.
6. **Ground mist is subtle** at the approved fog. It is a soft pale layer, not a visible sheet.
7. **The loose logs and sticks get no snow** (camera d). They belong to another system (wood pieces), not to the forest's bark material. Needs a hook.
8. **Nothing was judged in motion and nothing was run on the director's laptop.** The cost below is this PC's graphics card.
9. **The pictures (png) are not in git.** This PC's rule since 29 Dec keeps pictures outside `GrandEngine` out of git. They are on the home PC in this folder of the worktree; `make_sheets.py` and the bench make them again.
10. The clear day is not shot: a second rule of the game turns Clear back by day, and it is not an approved look anyway.

## How the look is made today (two lines)

Hand-written URP shaders (`GE/Survival/GroundVertexLit` for the snow ground, URP Lit for the forest's one bark material) on URP 17 Forward+, HDR, with SSAO.
The look itself is pushed by code each frame: `OneRig` sets a flat ambient, the sun and a one-colour sky; `DayLook` sets straight-line fog by weather and biome; `SurvivalLook` adds bloom, ACES tone mapping and colour adjustment. A white day has no cast shadows.

## The levers

Cost = median extra milliseconds for one camera's draw at 1920x1080 on this PC (RTX 5060 Ti), day camera a / night camera e. "noise" = inside the spread of two runs of the same picture (about 0.25 ms by day, 0.1 ms at night). All cost is on the **graphics card** unless said. Switches are sheet rows `look.forest_<name>`, default 0.

### Atmosphere (first)

| Lever | Switch | In nature | Cost ms day / night | Risk | Needs a hook |
|---|---|---|---|---|---|
| Ground mist by depth and height | `airmist` | Cold air is heavy: fog and blown snow lie knee to head high and drift in patches | +0.3 / +0.1 | Subtle. The mist plane follows the slope under the camera, so it is wrong far off on broken ground (faded out by 90 m) | Depth texture (on in the PC render asset, OFF in the Mobile one) |
| The fire lights the air | `airglow` | Fog is tiny drops; each drop near a fire is lit by it, so the air glows warm round the flame | +0.6 / +0.5 | Four nearest point lights only. Small script cost: a light search twice a second (processor, tiny) | Same |
| Shafts: trunks cut dark rays out of the glow | `airshafts` | A trunk between the fire and lit fog leaves a dark ray behind it. By day none: an overcast sky has no single source | +0.5 / +0.5 (glow included) | Screen trick, hard edges, off-screen trunks cast nothing | Same |
| Falling snow in depth, lit by the fire | `airsnow` | Flakes near a fire are lit orange and fade a few metres off | noise / +0.1 | Nearly invisible by day. Unverified in motion | Same. Draws under the game's own flakes and flames |
| Sky and far haze | `airsky` | Under closed cloud over snow the low air is the lightest thing and the sky overhead a tone greyer | noise / +0.2 | Far trunks read pale (weak point 3) | Same |
| Fog that lies low | `lowfog` | Fog thins with height: trunk feet fade first, tops stay sharp | noise | Only on the forest's bark and my ground copy | `GroundVertexLit` (Core) and other materials |
| Sky light from above | `skylight` | Overcast light comes from the whole sky: upward faces lighter, undersides darker | noise | Changes the flat ambient: touches every model while on | None |
| Trunk shadows on snow by the fire | `fireshadow` | A fire is a low small light: each trunk throws a long shadow away from it | +0.5 by day (no fire, noise at night +0.2) | Strong, good. One fire | `GroundVertexLit` (Core) |
| Branches sway | `sway` | Thin dead twigs tremble in wind | noise | Not judged in motion | None |
| Old ground mist (first try) | `veil` | Same as airmist, drawn on the ground only | +0.3 / +0.2 | Replaced by `airmist`; not in the pick | - |
| Tone steps | `tonesteps` | Not nature: a finish | noise | Not in the pick | - |
| Grade | `grade` | Not nature: a colour finish, cool darks, warm lights | noise | Not in the pick; barely visible | `Loop/BuildKeep` `look.asset` must hold SplitToning + LiftGammaGain |

### Surface (second, kept small: all overlap SNOW-LOOK-1 or TREE-LOOK-1)

| Lever | Switch | In nature | Cost | Risk | Needs a hook |
|---|---|---|---|---|---|
| Snow caps on trunks | `snowcap` | Snow settles on anything flatter than a steep roof and on the windward side | noise | Faint on upright poles | Wood piece and log materials |
| Hoar frost | `hoar` | Fog freezes onto cold wood as white crystals, thickest on edges | noise | Overlaps TREE-LOOK-1 | `DeadForestView` vertex marks would do it better |
| Wet-dark and dry-grey wood | `wood` | Barkless dead wood dries silver-grey and darkens where wet | noise | Overlaps TREE-LOOK-1 | - |
| Snow sparkle | `sparkle` | Snow crystals are tiny mirrors; a few flash as you move | +0.2 | Overlaps SNOW-LOOK-1; not in the pick | Core ground shader |
| Blue-grey shade on snow | `shade` | Snow in shade is lit only by the sky, so it looks cool | noise | Overlaps SNOW-LOOK-1 | Core ground shader |
| Wind ripples | `ridges` | Wind carves small hard ridges along its path | +0.2 | Overlaps SNOW-LOOK-1; not in the pick | Core ground shader |

## The combined "best forest" set

`airmist, airglow, airshafts, airsnow, airsky, lowfog, fireshadow, skylight` plus the small surface set `snowcap, wood, sway, shade`.

**Cost: +1.2 ms by day, +0.9 ms at night, one camera's draw on this PC, all on the graphics card, one extra draw call.** The laptop is processor-bound with the card at 5 to 9 ms a frame, so there is room; how many ms it is on the laptop's weaker card is **unverified**.

Why: judged on air first. The fire's glow and shadows in fog are the clearest gain for the money. The sky and mist give the day its depth. Sparkle, ridges, tone steps and grade are left out: small gain, and the first two are SNOW-LOOK-1's ground.

My own position: take the night part (`airglow`, `airshafts`, `fireshadow`) first; it is the part that changes the picture. Treat the day part as a start, not a finish.

## The sheets (all in this folder, on the home PC)

Every tile is labelled with weather, time, fog and what the bench forced. Stills are taken the HDR way (the camera draws in the screen's HDR format, then to 8-bit png). HUD is off in all of them: the still comes from the camera's own draw.

- **The three that matter most:** `night_fire.png`, `game_camera.png`, `pairs_abc.png`.
- `set_today.png`, `set_combined.png`: the six cameras, all OFF and combined. `pairs_def.png`: d, e, f side by side.
- `lever_<name>.png`: each lever OFF against ON from the same camera (18 sheets).
- `fog_thinned.png`: fog end x2.5 forced by the bench, and the game's Calm weather. Not an approved look, labelled.
- `control.png`: my shaders with every lever at zero against today.
- Forced, and said on the tiles: the clock is paused at midday or midnight; the day blizzard is held by the bench (the game's night rule is switched off in memory meanwhile, never saved). The night blizzard is NOT held: the bench waits and the game brings it.

## Proof that OFF changes nothing

- Compile: Unity 6000.6.10f1 batch, no compile error, no shader error, in every run.
- `off_again_check.txt`: every camera shot with all switches off before any lever, and again after all had been on, time standing still: **12 of 13 identical in every pixel.** The one that differs (night blizzard, camera e, 7362 of 2 million pixels) is the fire's flames and flakes, which keep moving with time stopped.
- The bench's own check after the run: no look object left, 0 materials left on a bench shader, the bark back on URP Lit, ambient back on Flat.
- Existing tests: Unity EditMode, assemblies `GE.Survival.Core.Tests`, `GE.Survival.Frame.Tests`, `GE.Survival.Inventory.Tests`, with my code compiled in and all switches at their defaults: **218 of 218 passed**, 0 failed (05:56 to 05:57). These tests do not look at pictures; the pixel check above does that.
- I changed no file outside `GrandEngine/Assets/_Survival/Look/Forest/` and this folder. Unity re-wrote `Settings/SurvivalGround.mat` by itself (three property lines); I put it back each time and it is not in the commit.

## How the cost was measured

30 draws of the game's camera into a 1920x1080 HDR target, the card flushed by a one-pixel read-back, 7 rounds with the sets taken in turn, the first round thrown away, median taken (`cost.csv`: median, min, max). One camera's draw, not the whole game frame.
Run of 05:33 to 05:38 on 1 Jan: **alone**, no other Unity the whole time (checked every 20 s), 6.8 to 11.4 GB free.
After that run I changed three numbers (sky curve, glow ceiling in thick fog, shafts weaker in thick fog). They are the same sums with other constants; the cost was not measured again.

## When another Unity ran beside mine

- About 03:45: Coder 6's timing run and my bench overlapped and disturbed each other. No number in this report comes from that run.
- 05:30: second short air run beside one editor of Coder 4 (closed 05:31). Stills only.
- 05:40 to 05:55: the weather passes and the final stills run ran beside Coder 3's test and check runs. Stills only, no timing.
- The tests run: beside at most one other editor.

## Needs from others (I edited none of these)

- `Loop/BuildKeep`: no row needed for the shaders (they sit in a `Resources` folder and keep themselves). The `grade` lever would need SplitToning and LiftGammaGain in the `look.asset` row.
- `reports/gate/SWITCHES.md`: the 18 rows `look.forest_*` are not listed there yet.
- `Core/Shaders/GroundVertexLit.shader`: my ground shader is a whole copy with marked additions. If any ground lever is taken, the additions belong in the Core shader, or my copy will fall behind.
- Wood pieces and logs: their material needs the snow cap for camera d to work.
- The air layer draws before particles, so flames and the game's flakes get no mist over them.
- Co-op: the air layer's data is written per camera (ground height, slope, nearest lights). Nothing assumes one player.

## Not managed

- Any check in motion, or on the laptop.
- True light shafts through volume (mine are a screen trick).
- A far forest silhouette line, tree wells, drift lines behind trunks.
- A whole-frame cost in the game loop (I measured the camera's draw).
- The wake place is at 141.7, 152.8, -1072.0; the cameras stand about 60 m from it (`cams.txt`).
