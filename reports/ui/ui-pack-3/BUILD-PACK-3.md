# BUILD-PACK-3: the clicks in the pack, build page

UI Designer, 25 Dec 2026. For the coder. The director locked the table on 24 December: "Yes, build these clicks". Why each one: [UI-PACK-3](UI-PACK-3.md).

![The clicks](1_the_mouse.png)

## Gaps first
- **Nothing here was tried in Unity.** Code facts are read from `origin/survival/hud-sleeper-1`, not played.
- **The stop at 600 and the slow walk over 500 are not in the world.** Only the playground has them (`PlaygroundPack.Room`). The clicks work without them, but he can then carry any weight.
- **A clash, not settled: dropped things may jump straight back.** Q and a click outside drop things right before him. The director also agreed on 25 December that materials and ammo are taken by walking over them. The Lead has to settle it. My pick: what he dropped himself is not taken by walking. He takes it with F. **Do not build the walk-over and these drops together before that answer.**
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
| Pack full | No word and no sign. A thing he already has still goes on its stack. A new small thing goes into his arms, as today |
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

## What changes in the code
1. `InventoryView.Press`: the right button puts one down. Today it takes the stack back. It also needs Shift, the double click, and the check for "by hand" with a stack on the mouse.
2. `InventoryView`: draw the stack at the mouse, its place dark, and the new title words. `moving` (orange) goes, also for the weight.
3. **`LoopInventory.Keys`: with the pack open and the mouse over a thing, Q belongs to the pack.** The numbers belong to the pack as long as it is open.
4. **`LoopGun`: the keys 1 to 4 do not check if the pack is open.** They must.
5. `WorldHud.MakePack`: listen to `Refused` and play the sound.
6. `InventoryView.Move` already does "one down": call it with 1.
7. Copy the stop at 600 from `PlaygroundPack.Room` when the world gets it. That is a separate job.

## If it is too much at once
Build Shift + left, right click for one, and Q first. That was my pick on the card.

## Done when
- Each row of the two tables gives what it says, with an empty, a half full and a full pack.
- The count of all things is the same before and after any click that does not drop.
- With the pack open, no number key changes the weapon.
