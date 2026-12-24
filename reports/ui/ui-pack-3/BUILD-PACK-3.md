# BUILD-PACK-3: the clicks in the pack, and drops, build page

UI Designer, 25 Dec 2026. For the coder. The director locked the table on 24 December: "Yes, build these clicks". Why each one: [UI-PACK-3](UI-PACK-3.md).

![The clicks](1_the_mouse.png)

## Gaps first
- **Nothing here was tried in Unity.** Code facts are read from `origin/survival/hud-sleeper-1`, not played.
- **The stop at 600 and the slow walk over 500 are not in the world.** Only the playground has them (`PlaygroundPack.Room`). The clicks work without them, but he can then carry any weight.
- **What he dropped himself he takes only with F,** never by walking over it (the Lead's ruling, 25 December). Other materials and ammo are taken by walking over them. So a dropped thing must remember that he dropped it.
- **Magazines are not a pack item in the game yet.** The director decided it on 25 December: 6 to a place, no other cap. The clicks must read the limit from the thing, so magazines work when they come.
- **There is no storage box yet.** Shift + left goes between pack and bar until then.
- **"No" has no answer today.** `InventoryView` sends `Refused`, but `WorldHud` does not listen. So he hears nothing.
- **The number keys clash with the guns** in the gun scenes. With the pack closed this is still open. With it open, this page settles it.
- Lines marked **(mine)** are small gaps I filled for you. The director did not see them.

## Sizes: nothing changes
The panel is approved and stays: place 69, step 75, ten across, three rows and the bar. This job changes only what the mouse and keys do.

## What he sees

| State | Look |
|---|---|
| Empty place | Dark metal, nothing on it |
| One thing | Its picture, no number |
| Two or more | Picture and number |
| Stack full (50 sticks, 6 magazines) | The same. No sign |
| Place in his hand | The frame, as today |
| **Stack picked up** | Its picture, 72 px, and its number hang on the mouse. Its own place goes dark (40, 42, 45 at 62%) with a thin 2 px frame. If only a part was taken, the place shows the rest and its number **(mine)** |
| Over 500 | The weight's number turns red: 250, 146, 132. Today it is orange |
| Pack full | No word and no sign. A thing he already has still goes on its stack. A new small thing he takes **with F** goes into his arms, as today. Things he walks over, and gear, stay on the ground: see [Taking it](#taking-it) |
| Mouse over a thing | The word "pack" turns into `metal, 6 x 20 = 120` |
| Mouse outside, stack picked up | The word "pack" turns into `drop 50 sticks` |

Today the picked-up place only gets an orange frame, and the title turns into a line of help. Both go: amber is for heat only.

**The things stay in their place in the data until he puts them down**, as today. So closing the pack loses nothing. The weight counts them all the time.

## Clicks with nothing on the mouse

| He does | What happens | Empty or full |
|---|---|---|
| **Left** on a stack | Picks up all of it | Empty place: nothing |
| **Right** on a stack | Picks up half, rounded up | One thing: picks that one up |
| **Shift + left** | The stack jumps to the other side: pack to bar, bar to pack. With a box open: to the box and back. First onto its own kind up to the stack limit, then into the first free place | Part fits: the rest stays. Nothing fits: refused |
| **Double left**, second click within 0.3 s **(mine)** | Gathers the same thing from all places into this one, up to the stack limit (6 for magazines). It then hangs on the mouse | Already full: just picked up |
| **1 to 0** over a thing | It changes places with that bar place. The same thing there: it fills up | Bar place empty: it moves there |
| **1 to 0** over nothing | Nothing. The weapon and the hand do not change **(mine)** | |
| **Q** over a thing, tap | One falls out before him | Last one: the place is empty |
| **Q** over a thing, held | The whole stack falls out. The same hold time as today, `allHoldS` | |
| **Q** over nothing | As today: puts down what is in his arms | |
| **Left** or **right** outside | Nothing | |

## Clicks with a stack on the mouse

| He does | What happens | Empty or full |
|---|---|---|
| **Left** on a free place | Puts all down | |
| **Left** on the same thing | Fills it up. The rest goes back to its own place, as today | It is full: all goes back |
| **Left** on another thing | A whole stack: the two change places | **Half a stack: refused.** It stays on the mouse **(mine)**. Today it goes back |
| **Right** on a free place or the same thing | **Puts one down.** The rest stays on the mouse. The last one empties the mouse | Full, or another thing: refused, it stays on the mouse |
| **Left** on its own dark place | Puts it back | |
| **Right** on its own dark place | Nothing **(mine)** | |
| **Left** outside | Drops all of it | |
| **Right** outside | Drops one, the rest stays on the mouse | |
| **Left** or **right** on "by hand" (axe, bench) | **Nothing.** Today a click there makes the axe | |
| **Left** or **right** on the panel's metal, the bench or its card | Nothing | |
| **Shift + left** | The same as left **(mine)** | |
| **1 to 0**, **Q** | Nothing | |
| **Tab** | Closes. The stack is back in its place | |

Not built: sweeping with a held button. Later, with the box: Shift + double left.

## Rules under it
- **Refused** = nothing moves, and `LoopSound.Refused` plays. No words.
- **His hand.** Before anything leaves or enters the place in his hand, call `HandBack`, as today. After it, the hand shows what is in that place now. Double left is the one exception.
- **A stick in his hand is not in the place.** So the bar counts one less, and double left leaves that stick in his hand.
- **Moving things inside the pack never changes the weight**, so it is never refused for weight.
- **From a box:** as many go over as fit under 600. It may pass 500, because he pointed at that stack. Hold F still stops at 500.
- **Coal:** 5 lumps in the pack at most, also with Shift + left from a box.
- **Dropped things** land as today (`DropOut`): wood as itself, the rest as one bundle.
- Nothing ever jumps to "by hand".

## Drops and picking up (locked 25 December)

The director approved the drop card in full. The looks and the measurements are in [UI-DROP-1](../ui-drop-1/UI-DROP-1.md).

![Taken: the light is out, the list is on the right](../ui-drop-1/7_taken_night_1080p.png)

### Gaps first
- **The game has none of this.** Nothing drops gear and there are no grades. A searched body puts its things straight in the pack.
- **The light was never seen moving,** nor beside the Watcher's beam. White is weak on bright snow.
- **The list and other panels want the same place.** An open bench covers it (x 1464 to 1920, down to y 888). So does the data column of the full map in UI-RADAR-2, which is not approved yet. What is lost is written under the list.
- **No sound was made for taking gear.** Everything taken uses today's pick-up rustle until Sound has more.
- **The dead man's coat goes on by itself today,** as the search ends. With drops it lies on the snow first, so this changes how he gets it.
- The item names in the pictures are examples.

### The light: A, in the frost
| What | Light at night | Tint on snow by day | Height | Cuts |
|---|---|---|---|---|
| Ammo, materials | teal 112, 206, 214 | 16, 104, 116 | 0.35 m | no name |
| Normal | white 240, 244, 248 | 255, 255, 255 | 0.9 m | 1 |
| Rare | blue 72, 146, 250 | 22, 74, 214 | 1.5 m | 2 |
| Special | gold 255, 214, 64 | 214, 158, 0 | 2.4 m | 3 |
| Unique | orange-red 255, 92, 40 | 214, 44, 4 | 3.8 m | 4 |

- **Teal is only for ammo and materials.** Nothing else uses it.
- A column of lit frost grains, brightest at the foot, with a soft pool on the snow.
- At night it adds light. By day it tints the snow darker, because nothing is brighter than snow. White is the exception: a brighter spot.
- In fog, gear keeps at least 55% of its strength, teal and white at least 90%.
- On a 1080p screen teal is never lower than 14 px, and white never lower than 22 px.
- One light for a heap of the same thing. Falling snow never buries a drop.

### Names and signs
- **Gear:** a dark steel plate, 40 px high, with the name in its colour (20 px) and the cuts under it. It shows within about 12 m. Plates stack and never cover each other.
- Farther away there is no name, only a small mark in the grade colour, 12 x 10 px.
- **Ammo and materials:** a small grey sign, close by only. No name.
- F sits on the nearest name, within 2.4 m.
- While he aims, the names fade and the lights stay.

### Taking it
| Thing | How | He sees | He hears |
|---|---|---|---|
| Ammo, materials | He walks over it | The light goes out, a line in the list | `LoopSound.PickUp`, the rustle of today, once for a heap **(mine)** |
| Gear | F | The same, with its name | The same rustle **(mine)** |
| A thing he dropped himself | Only F | As its kind | As its kind |

**When it does not fit.** Two limits count: the weight, 500, and the places.

| Thing | What happens | He sees | He hears |
|---|---|---|---|
| Ammo, materials, walked over | What fits goes onto its own stack, then into free places. The rest stays. It never goes into his arms | The light stays. Its small sign gets the grey hatch of "cannot", for 1 s | `LoopSound.Refused`, once as he steps on it. Again only after he has been 2 m away |
| Gear, F | It stays | The light and the name stay. The name gets the hatch, for 1 s | `LoopSound.Refused` |
| A small thing he dropped, F | Weight is free, places are not: into his arms, as today. Too heavy: it stays | As above | As above |

This second table is all **(mine)**, and the hatch on a drop is not drawn.

**The dead man's coat (mine):**
- It is gear: a name, F, and the Normal grade, so white with one cut.
- **F puts it on at once,** +3, if he wears no coat and no made clothes. It takes no place in the pack. That is the director's rule.
- If he already wears one, F puts it in the pack. It counts for the clothes at the bench.

**The light of a thing he dropped (mine):**
- One drop from the pack is always one kind, so it gets the light of that kind.
- If a bundle ever holds several kinds, it gets the light of the best thing in it. Any gear beats teal.

A searched body drops its things beside it. They do not go into the pack.

### The small list, right edge
- One line for each thing taken. 40 px high, a line every 46 px, flush to the right edge. The lowest line ends at y 888, above the injector.
- The newest is lowest.
- Gear shows its name, colour and cuts. Ammo and materials show their sign and "+2".
- The same thing adds up in its line, and its time starts again.
- A line fades after about 3 s.
- Five lines at most, y 664 to 888. The oldest goes first **(mine)**.
- **With the bench or the full map open: one line only,** the newest, y 848 to 888 **(mine)**. It is on top, and gone after 3 s.
  - On the bench it hides the lower half of the last row, at the right end.
  - On the full map it hides the second lowest running line and cuts the edges of the lines above and below it. Those are machines far away. The ones that close in stand higher and stay.
- Only things from the ground show here. Moving things in the pack or from a box does not **(mine)**.

### The thermal map
**Locked too: it is the picture he meant.** It belongs to the map and not to the pack, so its build facts stay in [UI-MAP-3](../ui-map-3/UI-MAP-3.md). It was drawn on the old tube. If UI-RADAR-2 is approved, it still has to be drawn on that map.

## What changes in the code
1. `InventoryView.Press`: the right button puts one down. Today it takes the stack back. It also needs Shift, the double click, and the check for "by hand" with a stack on the mouse.
2. `InventoryView`: draw the stack at the mouse, its place dark, and the new title words. `moving` (orange) goes, also for the weight.
3. **`LoopInventory.Keys`: with the pack open and the mouse over a thing, Q belongs to the pack.** The numbers belong to the pack as long as it is open.
4. **`LoopGun`: the keys 1 to 4 do not check if the pack is open.** They must.
5. `WorldHud.MakePack`: listen to `Refused` and play the sound.
6. `InventoryView.Move` already does "one down": call it with 1.
7. Copy the stop at 600 from `PlaygroundPack.Room` when the world gets it. That is a separate job.
8. Drops, their light, the names and the small list are new. They can be built after the clicks, as their own job.

## If it is too much at once
Build Shift + left, right click for one, and Q first. That was my pick on the card.

## Done when
- Each row of the two tables gives what it says, with an empty, a half full and a full pack.
- The count of all things is the same before and after any click that does not drop.
- With the pack open, no number key changes the weapon.
- Each grade shows its own light and height by day, at night and in 60 m fog.
- He walks over ammo and it is taken. He walks over a thing he dropped and it is not.
- Two of the same thing taken within 3 s make one line in the list.
- Every way of taking, and every refusal, is seen and heard. Standing on a heap that does not fit does not repeat the sound.
- With 40 full places and little weight, walking over a new kind leaves it on the ground.
- F on the coat makes him 3 degrees warmer.
