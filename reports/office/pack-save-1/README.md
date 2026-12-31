# PACK-SAVE-1: what he carries is saved

Switch `save.carried`, OFF by default. With it off the save file is today's, byte for byte (proven: the same moment saved
with the switch on and off; the on file is the off file plus one piece at the tail). Saving and loading stay his keys
ALT+F5 and ALT+F9.

## How he turns it on and what to try

Row `save.carried,1` in his switch rows. Then:

1. Fill the pack and the bar, wear things, use part of a magazine, set a box with things in it, a hearth, the bench.
2. ALT+F5. Close the game. Start it again.
3. The start asks "continue the last save" or "new world" (keys C or Enter, and N; two plain buttons, no art).
   Time stands while it asks. With no save it does not ask.
4. "Continue": everything is where it was. "New world": a fresh start; the old save stays until he saves again.

## What is kept

PLAYERS part, keyed by player id (0 today):

- every place of the pack and the bar, with kind, count and order; the place in his hand
- wood and kindling by kind, size, weight and water (a half dried stick comes back half dried); tools with their uses
- hot stones and ember tins with their heat, and whether they lie in the heater
- worn: head light (on or off, its cell), snowshoes, made clothes, the heater
- the rifle: in his hands or not, the rounds in it; spare magazines are the pack's
- his warmth and health

WORLD part:

- storage boxes with their place, turn and every thing inside
- stone hearths with place, size and stones paid
- thaw sites (how far thawed, emptied, when they come back)
- which frozen dead he has searched

Already kept before this job, by the land's own pages: loose wood with its burn state, fires, snow, prints, soot, opened
loot crates, the bench, his grid pieces.

## Picks, as ordered

- Wood in his arms or dragged is laid at his feet by a load; it is not put back into his arms.
- A piece that burns in his hands or arms when he saves is gone after the load.
- Death stays a fresh restart: the save is not read by a death.

## What is NOT kept

- a half-searched frozen body (it comes back unsearched or searched, never half)
- the sled's loads
- the bundles dropped on the ground
- `kept.store` on at the same time: not his rows, not built together, not checked

## An older build and a newer save

Proven by reading, not by a run: the older build reads the world, then the store's tail, and stops; it never reads this
section, which stands after everything it knows. A save without the section loads in this build as today (run, green).
Unknown blocks and other players' blocks are stepped over, so a later "look" record has room.

## Checked (seed 1, his 51 rows + save.carried; three real starts of the game)

- switch off = today's file; switch on = the same bytes plus one piece
- close, start, question, "continue": every line of pack, bar, box, hearth, worn things, rifle, thaw sites and dead the same
- 3 real seconds under the question: warmth and play time do not move
- save and load twice in a row: nothing doubles (things, wood at his feet, loose wood in the world)
- "new world": nothing loaded, the old save file the same bytes and time stamp
- a death by the game's own call empties the pack
- tests: Core, Inventory, One, Loop: 337 of 337

The check uses its own save file, never a real last save on this PC.

Two real bugs were found by the check and mended before he met them: magazines doubled after a load, and the arms' wood
was laid where he stood before the load.

## Not proven

- seed 19 was not run
- the death's whole way (dying of cold, the black screen, the respawn): no gate call for it, not played
- ALT+F5 and ALT+F9 by the keys; the question's keys C, Enter and N
- a save made while a window is open, a thing is dragged in the window, or he hauls: read in the code, not played
- a trunk he drags, and a burning piece in the hand at the save
- a second player
- an older build with a newer save: by reading only

## What only the director can see

- the question's picture at the start (no window in the checks); it is a plain stand-in
- whether the mouse is free on the question and the camera's again after it
- how the wood lies at his feet after a load

## Known weak points

- While the question is up the game's time scale is 0. That is not a game pause: sound and anything that runs on real
  time go on. The scale that stood before is put back, not 1.
- "Continue" waits until the crash site's things are laid, so the load comes a moment after the world shows.
