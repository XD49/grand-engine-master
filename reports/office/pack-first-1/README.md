# PACK-FIRST-1: pickups go to the pack, never the bar

Office, 1 January 2027. Branch `office/pack-first-1`, from `office/joint-16` c849ae836. Switch `pack.pickups_to_pack`, **OFF**.

The director, 31 December: "things should enter inventory first and we need to be the one put the item in to hot bar itself... when i pickup it just auto go into hot bar. It should only go in to inventory."

## What it does with the switch on

1. A thing that comes in by itself joins a stack of its kind wherever that stack lies, the bar too (his "Yes").
2. Else it takes a pack place. It never takes an empty bar place.
3. With the pack full it is refused and stays where it was, though the bar has room. He reads the same words as today ("no room in the pack for it", "the inventory is full").
4. The bar changes only by his hand: drag, shift + click, as today.

"Comes in by itself" is everything that used the pack's one rule: picked up, looted, dropped by an enemy, made by hand or at the bench, taken from a storage box, magazines, berries.

Two things are kept as they are:

- **What he wakes with.** The start's matches still lie on the bar (also after a restart).
- **A thing that takes the place of the one in his hand stays in his hand:** the hot stone that is a cold stone while he lays it, the embers tin he fills, the stick he held when he empties his hand.

Things carried in the arms never pass this rule.

With the switch off nothing changes: every new call falls back to the old one.

## Where it is

| File | What |
|---|---|
| `Inventory/Inventory.cs` | `PackFirst` (one pack's own flag), the rule in `RoomFor`, `AddAt` (back to the hand's place), `AddToBar` (what he wakes with) |
| `Loop/PackFirst.cs` | the switch |
| `Loop/LoopInventory.cs` | his pack takes the switch; the matches; the stick from the bar goes back to its place |
| `Loop/LoopHotStone.cs`, `Loop/LoopEmbers.cs` | the stone and the tin stay in his hand |
| `Inventory/Tests/InventoryTests.cs` | six tests |
| `Hud/Editor/HudPackFirst.cs` | the play check, switch on and off |
| `reports/gate/SWITCHES.md` | the switch's entry |

Co-op: the flag lives on each pack, so each player's pack has its own. A storage box is a pack without the flag and fills as before. No input is read in the rule; it sits under the one `Add` call every action already uses.

## Not yet seen by him

Everything here. To turn it on: write `pack.pickups_to_pack,1` in his switches file. To try:

1. Pick up a rock with empty bar places: it lies in the pack, the bar is as it was.
2. Drag the rocks to the bar, pick up another: it joins the rocks on the bar.
3. Make a hammer: it lies in the pack. Drag it to the bar to build.
4. Take a stick in the hand from the bar, press its key again: the stick is back in its bar place.
5. Fill the pack, pick something new up: it stays on the ground with words, though the bar has room.

## Weak points

1. **The hammer's words are not changed.** They still say "take it in the hand to build (its place on the bar)" while the hammer now lies in the pack. `GridHammer.cs` is open at the Office Coder's seat for play-fix-6; one line there after his merge.
2. **His first build costs one drag more**, and so does every made tool (axe, shovel, torch).
3. **The hot stone and the embers tin are checked by tests of the pack's rule only**, not in play: a play check of them needs a lit fire and minutes of game time. The stick in the hand is checked in play.
4. **A stack of several hot stones in the hand:** the cold stone cannot go back to that place while hot ones still lie there, so it goes to its stack or the pack and his hand follows it for the laying, as today when the bar is full.
5. **The start's stones** go to 0 in play-fix-6 by the Office Coder. If they stayed, they too would need `AddToBar`.
6. **The rifle** is not a thing yet; it becomes one in rule B.
7. **Old saves:** the pack save (PACK-SAVE-1) is not in this base. It puts stacks back at their saved places and does not use this rule, by my reading of it; not run together.

## Checks

Compile outside Unity, editor assemblies included: 95 of 95 on ecb24ded0.

**RUN in Unity, green, on f1c734a45** (1 January, 01:17): fresh checkout, the switch list (74), the sheets, compile, the pack's tests (65 of 65), the play check with the switch on and with it off. The first run (ecb24ded0) was red on one line only: the check counted three errors the editor logs before he wakes (Unity's own search index on a fresh checkout, and two lines about there being no window). The check now counts errors from his waking on and shows the earlier ones; nothing in the game changed between the two runs. Not run: the pack rule together with the pack save (the joint's own gate), and nothing was seen by a person.
