# HAUL-WEIGHT-1: hauling by weight

Branch `survival/haul-weight-1`, cut from the play trunk 3ef998a2c. Step B is built for the playground. The play world keeps today's rules: `haul.by_weight` is 0 in numbers.csv.
The step A page (what existed before) is at the bottom.

## Weak points first

1. **Without holding a key he does not see what he pulls uphill.** The look back shows it (see "The look back"), but it is unjudged and off. No fixed camera was good enough, so `haul.camera` stays 0.
2. **The feel is unjudged.** All shares, limits and the two far points of the curve are my stand-ins.
3. **Slope and loose snow are proven on the playground's own ramps only** (tables below). Loose snow was measured under the sledge, not under a dragged log.
4. **Far piles as data work in the playground only** (`haul.park_m` 32 there, 0 in the sheet). A parked pile neither dries nor gets wet, and the crash world's wood refill counts pieces, so it must learn about parked ones first.
5. **The rule on or off in the middle of a play is proven, a save is not.** Nothing here is kept in the world save.
6. **The switch off is proven by the crash night and the old playground gate, not by every old gate.**
7. **The pack and the look back are not tried with a real mouse.** The one-minute checks are below. A laptop's touchpad often has no middle button.
8. **The hand is on the rope and the log by calculation, not by a clip.** He uses one hand, the fingers do not close, and the log's end touches his hip. The axe's handle sticks out a little below his back.
9. **Rock size.** Two kinds since `../small-drops-look-1/README.md`: the hand rock in the pack and the big one for the arms or the sledge. The river has no big rocks yet.

## How to play it

1. Open the project on this branch, menu `Survival/Playground`, press Play.
2. The camp is 29 m behind him. Beside it: a sledge, a thin tree, a thick tree, a grey rock and a rust-brown ore boulder. The axe is in the bar.
3. Fell or break, then: **F** takes, **hold F** at a rock fills the arms, **Q** at the sledge lays it on, **hold Q** lays all on. **F** at the sledge's front takes the rope, **Q** lets it go. **F** at its back takes one off, **hold F** takes all off.

To feel the old rules in the same place: start Unity with the environment variable `GE_HAUL=off`.

## One-minute checks with a real mouse

The pack. In the playground, wait until the axe is in the bar, then press Tab.

1. **Click the matches, then click an empty place.** Right: the pointer stays visible, the matches move there, the number 5 goes with them.
2. **Click "Bench" in the pack.** Right: the pack closes and W walks at once.
3. **Press Tab, click the matches, then click outside the plate.** Right: they lie on the snow once, and Esc closes the pack once.

What I am least sure of is the pointer in step 1. `Core/WalkerInput.cs` takes the mouse again on any left click while it runs. The pack switches it off, but no test without a window can show the pointer.

The look back. While playing, tick `Look Back` on the `Haul Yard` component (it sits on the same object as `Playground World`), or set `haul.look_back` to 1 in numbers.csv before Play. Take the sledge's rope with F, hold W, then hold the middle mouse button.


## What is built

| Asked | Built | Where |
|---|---|---|
| Weight | kg = real size x a density row per material | `Fire/WoodFire.cs`, `haul.*` rows |
| One speed rule | felt kg = kg x the share of the way; the sum goes through one curve that now falls until 200 kg | `Loop/HaulRules.cs`, `Loop/HaulWeight.cs` |
| Sledge | any bulk or counted piece, limit in kg, the load is plain data without a body | `Loop/HaulWeight.cs` |
| Rock and ore | one boulder each, 4 blows of the axe a piece; it wears the axe | `Loop/HaulSource.cs` |
| Readout | "5 logs · 35 kg"; counted things have no kg: "12 sticks"; mixed: "1 rock · 13 kg, 2 sticks" | `HaulRules.Words` |
| Many pieces | piles farther than 32 m become data, one pile a frame at most | `Loop/HaulPark.cs` |
| What crafting asks | kg and counts near a point, take, put (contract with Coder 5) | `Loop/HaulStock.cs` |

No new key. The one change of a key's meaning, with the switch on only: at the sledge F takes and Q sets down, as everywhere else; before, F did both.

## The ground's part, measured

The same sledge with 101 kg on it, 116 kg with its own weight. Speeds have the snow's and the wind's own slowing taken out.

| Ground | Counts on him | Load share | Speed | Without a load |
|---|---|---|---|---|
| Flat, packed | 11.6 kg | x0.89 | 1.94 m/s | 2.18 m/s |
| 10 degrees up | 31.6 kg | x0.64 | 1.04 m/s | not measured |
| 20 degrees up (from the foot, so partly flat) | 44.2 kg | x0.53 | 0.63 m/s | 1.19 m/s |
| 10 degrees down | 11.6 kg | x0.89 | 2.23 m/s | not measured |
| Flat, 29 cm of loose snow under the sledge | 22.4 kg | x0.75 | 1.77 m/s | not measured |

- The gate works the kg out again from the land under the sledge; it matches the game within 0.1 kg on every line.
- Downhill the load never pushes him.
- On 20 degrees a loaded sledge that nobody holds slides off by itself (an older rule). He must take the rope before the slope.
- Found and mended here: leaving the scene with a loaded sledge gave an error, because the load was laid down in a scene that was closing.

Dragging a stem of 85 kg (26 cm thick, 3.2 m) by its end:

| Ground | Counts on him | Load share | Speed | Without a load |
|---|---|---|---|---|
| Flat, packed | 29.7 kg | x0.66 | 1.44 m/s | 2.18 m/s |
| 10 degrees up | 44.3 kg | x0.49 | 0.80 m/s | 1.62 m/s |
| 20 degrees up | 58.2 kg | x0.44 | 0.52 m/s | 1.19 m/s |

- Let go on 10 or 20 degrees, the stem stays where it is.

## The pictures

On the PC only: `reports/world/haul-weight-1/stills/`. `_play` is the game's own camera with the HUD, `_side` a free camera. White day with falling snow and fog; number 7 is at night by a fire. Taken by `LoopTools.HaulStills` with the graphics card and no window. The gate set the load (4 logs, 3 rocks, 2 ore, 145 kg) and gave him the axe.

- The HUD was drawn from a small 640 x 480 screen onto a wide picture. Where plates stand sideways, and how close the letters come to a plate's edge, can differ from the real game.

Found by the pictures and mended:

- **A log dragged to the sledge and put on it became invisible.** It still counted, but its settling body wrote its old place once more and it was drawn some 280 m away. The gate now measures every loaded piece: red before the mend, green after.
- **"nothing there to take" stood on the screen while he took the rope.** The playground's own stone pack answered the same F, and Q with "nothing in the hand". It now keeps quiet where the hauling yard is; the gate checks that it says nothing.

### Before and after: the hand and the load

`compare_hand/`, six sheets from the same places, before left and after right; the `_play` sheets have a third picture with the haul camera on.

| Asked | Before | After |
|---|---|---|
| Hand on the log's end | a body's width away | the wrist at most 5 cm from the top of the end, on the flat, 10 and 20 degrees |
| The end lifted to the hand | low, behind him | the end's middle 0.69 m over the snow, the far end on the snow (0.0 cm off) |
| Axe | upright in the air | against his back, head behind the right shoulder, beside the rifle |
| Rope | from the hip | from his hand, at most 4 cm off |
| Load in the play view uphill | out of the picture | in it only with `haul.camera` 1, from 9 m: refused |

Only with `haul.by_weight` on. With it off the drag, the axe and the camera are the old ones.

### The haul camera, second try

`compare_camera2/`, three sheets, each from one spot: today, near and tilted, steep. He stood still while 120 settings were measured in each place: 0 to 3 m back, 0 to 4 m up, 0 to 75 degrees down. "In" means the load's middle is in the picture above its lowest 8 percent (the item bar covers about that much), and his head is in it too.

| Place | Settings with the load's middle in | The nearest of them |
|---|---|---|
| Sledge, 10 degrees | 2 of 120 | 8.5 m from him, 75 degrees down |
| Sledge, 20 degrees | 0 of 120 | none |
| Dragged tree, 10 degrees | 28 of 120 | 3.6 m, 75 degrees down; or 4.4 m with no tilt |

- Today the camera is about 1.9 m from him, and the sledge's middle is behind it.
- 1 m back, 2 m up, 45 degrees down: the load is not in the picture on either slope, and he slides down behind the item bar.
- 3 m back, 75 degrees down, about 5 m from him: the sledge's front edge shows at the bottom, but he is seen from above and the way ahead is gone.
- A dragged tree alone could be shown from 4.4 m, by going back only. The sledge could not.


### The look back

`look_back/`, three sheets: the key up, held, up again. Hold the **middle mouse button** while the rope or a dragged log is in his hand. The picture swings round his right side in 0.35 s and looks back from 3 m in front of him. Letting go brings it back.

| Place | Load in the picture | His speed, key up / held |
|---|---|---|
| Sledge, 10 degrees | yes, with the rope | 0.80 / 0.80 m/s |
| Sledge, 20 degrees | yes, with the rope | 0.46 / 0.46 m/s |
| Dragged tree, 10 degrees | yes, its near end behind him | 0.79 / 0.79 m/s |

- He keeps his way: the mouse was moved while the key was held, and he turned 0.00 degrees.
- **While it is held the mouse does nothing.** He walks blind and cannot steer with it.
- F and the crosshair still mean what lies ahead of him, not what the picture shows.
- With the row at 0 the key does nothing (checked in all three places).
- Q lets go of the load while the key is held, and the picture is ahead of him again at once. It jumps there, it does not swing.
- Not tried: in a narrow place, under a roof, among trees, and in the crash world with the row at 1. In the way of a wall it comes nearer to him.
- `Core/` is not changed. `Loop/HaulLook.cs` keeps the camera's own place, draws the swung one, and puts the own one back first thing in the next frame. The key is one line at its top.


## Numbers (all stand-ins unless said)

| Row | Value | |
|---|---|---|
| `haul.wood_kg_m3`, plank | 500 | today's 500 for wood |
| rock, ore, metal and plate | 2600, 4000, 7800 | real densities, rounded |
| `haul.hands_kg` | 40 | today's |
| pack share | 0.25 | agreed by the director to try |
| drag share, + per m of loose snow | 0.35, 0.6 | |
| sledge share, + per m of loose snow | 0.10, 0.3 | |
| sledge limit | 300 kg | |
| speed at 100 and 200 felt kg | 0.30, 0.15 | below 50 kg the curve is today's |
| glowing scrap | the plate row | |
| `haul.camera` | 0 (off) | 1 turns the haul camera on |
| `haul.camera_back_m`, `_up_m`, `_down_deg`, `_s` | 7.2, 0.5, 4, 0.8 | further back, higher, further down, in and out over |
| `haul.look_back` | 0 (off) | 1 turns the look back on |
| `haul.look_front_m`, `_side_m`, `_up_m`, `_s` | 3, 2.2, 2.4, 0.35 | in front, to his right, over his feet, round and back over |

## Proof

All without a window. The input system was pumped by the gate, the cursor counted as taken, and the axe was swung through its gate hook.

**`LoopTools.HaulWeightGate`: passed on the final code** (`runs/gate_final.txt`), and on two runs before. One run in between failed: the gate stood 0.8 m from a rock, the camera cannot look that far down, and the rock was at the edge of the crosshair rule. The gate now stands 1.4 m off; the game rule was not changed. With the hand and the haul camera in: one run red on the frame time alone (9.0 against 4.3 ms, other Unity runs on the PC), the next passed whole (4.7 against 4.8 ms).

| Asked | Result |
|---|---|
| Heavier is slower by the curve | empty 2.19 m/s; 33 kg in the arms 1.36 m/s (x0.62, the curve says x0.62); an 85 kg stem dragged x0.66 (curve x0.66) |
| The sledge beats the hands | the same 33 kg: 2.12 m/s on the sledge, 1.36 m/s in the arms; 93 kg 1.96 m/s; 274 kg 1.44 m/s |
| Same pieces and kg back | 15 pieces, 294.4 of 294.4 kg, same ids |
| A big tree gives more | 14 cm tree 29 kg, 32 cm tree 244 kg |
| Many pieces | 2000 far pieces became data in 10 s; the frame did not get longer (3.9 ms against 4.6 ms, nothing drawn) |
| Crafting's calls | counted, taken whole, refused when too little lies there, also off the sledge; a coat and ammo boxes picked up with F |
| Switch thrown in play | the old curve, the load beside the sledge, no parked piece left |

**Play world, switch off, seed 1, the crash night (`-cw34`):** passed. Warmth, felt cold and fire heat read the same as on the trunk at the clock lines compared (20:30 and 21:00). The hour he first feeds the fire moves from run to run: 22:13 and 00:24 on this branch, 20:54 and 23:21 on the trunk. Two runs each cannot prove that this branch adds nothing to it. What does speak for it: for wood the burning code is unchanged (density is still 500, and the two new stone checks are never true for wood). The first branch run was before the loot rows were added, the second on the final code. In the second trunk run the branch was switched under it after its world was up.

**The playground's pack: mended.** With the world's rigs there, the pack screen had two owners: the playground's test pack and the world's HUD. Every click was heard by both, Esc closed it and it opened again, and it showed the test pack's things. Now the test pack stands down there, and the one pack is his.

It also froze him: after a click on "Bench" the pack closed but his keys never came back. He walked 0.0 m in a second of W before, 1.8 m after.

| Gate | Before | After |
|---|---|---|
| `FreeClimbGate.PackWorld` (new): the playground as he plays it, 25 lines | 12 red | all green |
| `FreeClimbGate.Pack` (old): the test pack, now on the bare playground without the world's rigs, where it still lives | 13 red | passed |

The two lines about the lane key were out of date only where the world's rigs are. The new gate asks there that 6 picks the bar's sixth place and does not jump to a lane, with the test panel open and closed.

One line of the "after" run is a mended test, not a mended game: the axe has a picture and no letters, and the first version asked for letters. His walks are now all measured from the same flat place.


**Crash night after the invisible-log mend (`-cw34`, seed 1, switch off):** PASS. Run again after the hand and the haul camera: PASS.

**The look back:** `LoopTools.HaulStills` with `GE_HAUL_ONLY=up`, passed. After it was built, `HaulWeightGate`, `HaulGroundGate`, `FreeClimbGate.PackWorld` and the crash night (`-cw34`, seed 1, both switches off) passed too. The checks of the refused fixed cameras are out of the tests; `haul.camera` itself is still there at 0.

**Old playground gate with `GE_HAUL=off`:** the haul and sledge parts pass with the old keys. Three lines are red: the free cursor at the bench list, and two about setting a stone slab. The trunk shows the same three without a window, so they are not from this branch.

## Changed outside my folders, to be named

`Fire/WoodFire.cs`, `FireScene/` (WoodFireRig, WoodFireDrag2, ArmfulSettings, WoodAxe, new WoodFireHaul), `Loop/HaulSheetRows.cs` (the haul rows; `CrashWatchSheet.cs` is the trunk's again), `Core/FollowCamera.cs` and `FollowCameraClip.cs` (three numbers for the haul camera, all 0 = as before), `Loop/Editor/` (LoopTools: no picture without a graphics card; Gun4PlayTools; PlaygroundWorldGate).

## Next

1. Two rock sizes: built, see `../small-drops-look-1/README.md`. The river has no big rocks yet.
2. Proof for the slope: done for the sledge and the drag (`LoopTools.HaulGroundGate`).
3. The rope in his hand and the hand on the log: done.
4. One owner for the playground's pack screen: done.
5. Seeing the load uphill: the look back is built, off; the director judges it.
6. Later: a two-hand grip with closed fingers, the length of the axe's handle.

---

# Step A: what existed before

Branch `survival/haul-weight-1`, cut from the play trunk 3ef998a2c. This is step A: what exists and what is missing. Nothing in the game is changed by this commit.
All of it is read from the code; nothing was run for this page.

## Weak points first

1. **Four ways of carrying, four different rules.** Hands: full weight. Dragging: half the weight, and a second slowing on top. Sledge: a small share by friction and slope. Pack: nothing at all below 500 kg.
2. **Weight stops mattering at 50 kg.** The curve is 10 kg = full speed, 30 kg = 0.75, 50 kg = 0.5, then flat. 60 kg and 600 kg feel the same.
3. **The sledge costs almost nothing on flat ground.** Four logs of 20 kg plus the sledge feel like 6 kg, so he does not slow at all.
4. **The sledge counts logs, not kilos.** It holds 4 logs and nothing else, whatever they weigh.
5. **There is no ore, and no rock he can break.** Stones exist only as small cobbles for the pack and as fixed boulders.
6. **Splitting a log loses most of its weight.** A 1 m log of 13 to 40 kg becomes 8 sticks of about 0.25 kg each, 2 kg in all.
7. **Every loose wood piece costs time every frame,** also when it lies still far away. Several loops go through the whole list. This is the 18 to 20 ms the laptop showed at about 1,180 pieces.
8. **The new HUD says nothing about the sledge,** and shows no weight for wood.
9. **The playground does not read numbers.csv.** Only the crash world does.

## What exists today

| Thing | How it works now | Where |
|---|---|---|
| Log, stick, kindling | Real pieces with thickness, length and kg. F takes, Q sets down, hold Q puts all down, G throws | `FireScene/WoodFireHold.cs` |
| Weight of a piece | Real size x 500 kg per m3, plus its water. The 500 is written in two places | `Fire/WoodFire.cs`, `Fire/WoodCut.cs` |
| Tree size | The stem's real shape gives its kg. The axe cuts it into pieces, so a thicker tree already gives heavier logs | `Fire/WoodCut.cs`, `FireScene/WoodAxe.cs` |
| Hands | Up to 40 kg; heavier, or longer than 2.5 m, is dragged | `LoopSettings.carryMaxKg`, `ArmfulSettings` |
| Dragging | Half the weight as load, then x 1 / (1 + pull / 250 N) | `FireScene/WoodFireDrag2.cs` |
| Sledge | Grey boxes, a rope, 4 logs. Made only at the bench (4 logs + 6 reeds). Its load is already plain data with no physics | `Loop/LoopHaul.cs` |
| Sledge keys | F on the front takes the rope, F again lets go. F with a log lays it on, F at the back takes one off | `Loop/LoopHaul.cs` |
| Speed curve | One curve on the walker, fed by hands, drag and sledge. No run above 30 kg | `Move/MoveSettings.cs` |
| The 500 limit | In the playground's own pack only: above 500 kg he walks at 0.6 and climbs at half. It stands aside when the world's pack is there | `Inventory/View/CarrySettings.cs`, `Playground/Pack` |
| Pack weights | A row per item: stone 20 kg, metal 20 kg, coal 10 kg, pickaxe 8 kg, others 1 kg. No ore row | `Resources/CarrySettings.asset` |
| Rock | `cobble` (pack), `edge_rock` and `boulder` (fixed) | `Items/ItemTable.cs` |

## What is missing for his test

1. One rule from kilos to speed for hands, drag, sledge and pack.
2. A curve that keeps falling after 50 kg.
3. A sledge that takes any heavy piece, with a limit in kg, in the playground from the start.
4. Rock and ore pieces, and a source of each to break.
5. The readout "5 logs · 35 kg".
6. Pieces that cost nothing while they lie still.

## What I build in step B

**The switch:** row `haul.by_weight` in numbers.csv, 0 in the play world. The playground sets it to 1. With 0 the old code runs unchanged.

**The rule:** felt kg = kg x the share of the way it is carried. The sum goes through the one curve he already knows.

| Way | Share (stand-ins) | Limit (stand-ins) |
|---|---|---|
| Hands | 1 | 40 kg (today's) |
| Pack | 0.25 | 500 kg (today's) |
| Drag | 0.35 + loose snow + slope, no second slowing | none |
| Sledge | 0.10 + loose snow + slope, its own 15 kg counted | 300 kg |

The curve keeps his three points and goes on: 100 kg = 0.3, 200 kg = 0.15.

**The keys, no new one:** F takes (a piece, the rope, a piece off the sledge). Q puts down (a piece, the rope, a piece on the sledge). Hold F or hold Q does it for all. Today's rule "F takes only, Q sets down" then holds for the sledge too.

**Rock, ore, metal:** the same kind of piece as wood, marked so that it can never warm or burn. Holding, dragging, setting down and loading are then the same code.

## Open, with my pick

- **Should the pack slow him?** My pick: yes, at a quarter of its weight. Today it never does below 500 kg.
- **Sticks from a log.** He said sticks are counted, with no weight in recipes. My pick: leave the lost weight as it is.

The logs in `runs/` are on the PC only, not in git (rule of 29 Dec).

## The trunk ba269c6f0 merged in (29 Dec)

Weak points first:
- The office gate script was not run: it makes a second checkout and D: had 9.8 GB free. Its steps ran in my own worktree instead.
- The fire's step may be up to about 8% slower than the trunk's: one test took 78 to 90 s with hauling, 76 to 79 s without. That is near the noise.
- `WindNearHeatSameAsEverywhere(2)` ran past its 180 s limit once (191 s, no wrong result) while other Unitys were running. Run again it took 84 and 78 s.

The 34 haul rows load in the play world the new way (`Loop/HaulSheetRows.cs`). Proof: `sheet_rows_proof.csv`. The play world was started with the real numbers.csv and with a copy where all 34 values were changed; both times the game read the file's value for all 34.

Green on c0e6ff8d8: 533 of 542 tests passed, 8 are skipped and 1 is the one above, green on the second run (Fire, FireScene, Hold, Haul, Items, Inventory, Core, Move); quiet start, walk, warmth rays, player rig, haul weight, haul ground, pack, the first night on seed 1.

What hauling needs in `FireScene/WoodFireRig.cs`, all else is the trunk's:

| line | what |
|---|---|
| 189 | `StoneKind()` as a third kind to draw |
| 232 | a stone's drawn radius is its own |
| 282 | with the weight rule on, a dragged load is not counted twice |
| 438, 439 | the dragged load follows the hand when the weight rule is on |
| 575 | a stone is drawn whole, with no fire parts |
