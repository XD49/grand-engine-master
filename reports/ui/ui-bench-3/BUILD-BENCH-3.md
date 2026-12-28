# BUILD-BENCH-3: the bench, build page

UI Designer, 25 Dec 2026. For the coder. The director locked it on 24 December: bench on the right, a click on the picture makes the thing, no button. Why it looks so: [UI-BENCH-3](UI-BENCH-3.md).

![Sizes](sheet/1_sizes.png)
![States](sheet/2_states.png)

## Gaps first
- **Nothing here was tried in Unity.** Sizes come from my Python drawing. Code facts are read from `origin/survival/hud-sleeper-1`, not played.
- **The game has only two of the four things:** clothes and sledge. Magazine and pickaxe have no code. The machine part is not an item yet. Build from a list, so each can come later.
- **Magazines: build against the new rule, not the old counter.** The director decided on 25 December that they lie in the pack, 6 to a place, with no other cap. The game still counts them on the gun (`Gun.RifleMags`, `spareMagsMax`). If the magazine is not a pack item yet when you start, leave it out of the list.
- **The clothes' price is not settled.** Systems says coat + 3 cloth, or 6 cloth without a coat. The director has not seen the 6. Show what the code asks.
- **Pictures that are stand-ins:** magazine, clothes, pickaxe, sledge, and the flat signs for powder, metal, cloth, reeds, log, machine part.
- **Narrow screens:** at 16:10 it fits. At 4:3 the bench lies over the pack by 120 px. Not solved.
- Lines marked **(mine)** are small gaps I filled for you. The director did not see them.

## Sizes
Px at 1920 x 1080, from the top left. Pinned to the **right** edge, scaled with the screen height.

| Part | Place and size |
|---|---|
| Panel | x 1464 to 1920. Bottom edge y 888, it grows upward. Height = 48 + 75 x rows |
| Title | 48 high. Text 20 px, from x 1476 |
| Places | 69 x 69, step 75, six across. First one 6 px in from the panel's left. The picture is 57, set in 6 |
| Card | 456 wide, x 996 to 1452. Its top is 48 px over the pointed place, never above y 150. Its bottom never goes below y 609, so it stays off the pack |
| Card title | 48 high. Name 24 px at 12 px in. Time ("3 s") 20 px, at the right, 12 px in |
| Card, first row | 75 high. What it does, one or two lines, 20 px |
| Card, one row for each need | 75 high. Picture 57 at 12 px in, name 24 px at 84, "has / takes" 24 px, 20 px in from the right |

**Pages.** Up to 18 things: one page, no tabs, as many rows as needed, title "bench". From 19: five rows, and a row of six tabs on top, title "bench: gun". The tabs: gun, body, tools, camp, parts, machines. A tab with more than 30 things scrolls. **The first build has four things, so it needs no tabs and no scrolling.**

**Order.** A thing never changes its place. A new one comes at the end of its tab.

**Sprites:** [sheet/sprites](sheet/sprites). Panel and card are one title, rows a and b in turn, and the last row. All have 24 px of shadow at the left and right, the title also on top, the last row 18 px below. They are cut at 1 x, from the pack panel you already have. At 4K they go soft. The hatch and the frame are flat colour. The signs are white, 114 px: colour them 222, 230, 238.

**Pictures of things** are in [_items](_items): `mag1`, `coat1`, `a_pick`, `a_sledge`.

## States of one place

| State | What he sees |
|---|---|
| Empty | Bare metal. No click |
| Can be made | The picture in colour |
| Cannot be made | The picture grey, at 85%, with `cannot_hatch.png` over it |
| Pointed at | Frame 3 px, colour 226, 233, 240. The card comes at once, and goes when he leaves |
| Being made | Lighter from the left, 63 wide at full, colour 150, 160, 170 at 30%. A 6 px white bar at its foot runs with it. The frame stays until it is done, also when he points elsewhere **(mine)** |
| Tab open | The same frame, and a 5 px bar at its foot |
| Tab with something he can make | White dot, 11 px, at its top right |

**In the card:** a need he lacks has a grey name (150, 156, 164), a grey picture, and a white line on top of its row, 438 x 4, colour 206, 214, 220. The numbers stay white. No red.

**Nothing can be made:** all places are grey and hatched. The panel still opens. No text.

## Clicks

| He does | What happens |
|---|---|
| Left click or F at the built bench, 2.8 m as today | Pack and bench open. The mouse is free. The click never swings the axe. With the gun up to his eye it still fires **(mine, from UI-BENCH-1)** |
| Left on a thing he can make | It starts, 3 s |
| Left on it again while it is made | It stops. Nothing is lost |
| Left on another thing while one is made | The first stops, the other starts **(mine)** |
| Left on a thing he cannot make | Nothing moves. `LoopSound.Refused` |
| Left on a tab | That tab opens. What is being made goes on **(mine)** |
| Left with a stack on the mouse, anywhere on the bench or card | Nothing. The stack stays on the mouse **(mine)** |
| Right click on the bench or card | Nothing **(mine)** |
| F or Tab | Closes both **(mine)** |
| He walks away, 1.5 m past his reach, as today | Closes both. A thing not finished stops, nothing is lost |

**Materials leave at the end of the 3 s, not at the start (mine).** Count them again then. If one is gone, it stops with the refused sound.

## What counts
- The pack and the bar, and what lies within **5 m** of the bench. The 5 is Systems' number (SYS-PRICE-1), the director has not seen it. Today only logs count, within 4.5 m (`benchLogReachM`).
- A home box counts once there is one. That is still a proposal.
- Wood in a fire never counts.
- The coat counts when he wears it, and when it is in the pack.
- What counts and lies near gets the thin pale line in the world.

## When it is done

| Thing | Where it goes | If that is full |
|---|---|---|
| Magazine | Pack: onto a place with fewer than 6, else into a free place | No such place: it lies on the bench |
| Warm clothes | On him at once | He wears them already: grey and hatched **(mine)** |
| Pickaxe | Pack. Its place has the frame for 1 s | It lies on the bench |
| Sledge | Beside the bench, as today | He has one: grey and hatched **(mine)** |

Sounds: work on the bench for the 3 s, then the thing's own sound. `SledgeMade` and `Refused` are in the code, and the clothes play `pickup_rustle`. The sound for the 3 s, the magazine and the pickaxe are missing.

## What changes in the code
1. **`LoopCraft.UseBench`: F must no longer make the clothes.** Today `BenchHook` makes them at once when he has the cloth. F should only open the panel, and the clothes become one thing in the list. Coder 4's branch `coder4/clothes-craft-1` says "F on it makes the warm clothes". That line changes too.
2. `ListShown`, `BenchList()` and the text box in `InventoryView` (`List`, `listAt`) go away. They are also used in:
   - `LoopInventory.cs` 121 (F closes it), 518 (`ListText`), 567 (`ListRect`), 588 and 589 (the old box), 634 (the click for the sledge)
   - `LoopRig.cs` 293 (when the mouse is free), `WorldHud.cs` 134 (through `ListText`)
   - five tests: `LoopFixPlay`, `LoopPlay`, `LoopPlayF`, `LoopTools`, `PlaygroundWorldGate`. They press F and look for the list, or read its words. They need new steps: open the panel, click the picture, wait 3 s.
3. `FreeForList` frees the mouse only when the sledge is ready. Now it is free whenever the bench is open.
4. **`InventoryView.At`: a point on the bench or card must not count as `Outside`.** Otherwise a click there drops the stack he moves.
5. `WorldHud.Prompt` has no line for the bench. Add the key and "make".
6. The ghost and the building of the bench stay as they are.

## Done when
- Each row of the clicks table gives what it says.
- The four states in the picture match by eye, day and night.
- The materials are the same before and after a stop, a walk away and a refused click.
