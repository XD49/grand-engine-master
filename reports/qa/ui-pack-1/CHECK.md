# Check: UI-PACK-1, using the pack

## Second check, at `0a31aff1b`

**PASS.** All six notes are answered on the page, and the sheet says the same.

- The slow walk and the stop at 600 are marked as playground only, on the page and on the sheet.
- The refused sound is listed as new.
- The clash of the number keys is named and left open.
- The three missing clicks are in the table.
- Half weights now all round up: 337, 517, 468.
- The title "drop 50 sticks" is marked as new and not drawn. Nobody has seen it yet.

Still for the director, through the Lead: "by hand" on top, and number keys for the bar or the weapons.

## First check


**PASS WITH NOTES.** The weights and the click table hold. Some things the page gives as today's game are not in the game's world yet.

Checked: `927d0c641` and the page as of `50c01d104`, the pictures, `ui_pack_1.py`, `weights.csv`. Code read on Coder 6's branch (`origin/claude/coder6-freeclimb-0f9443`). Nothing was run.

1. **The slow walk over 500 and the stop at 600 work only in the playground** (`PlaygroundPack.cs:220`, `PackLoad.cs:42`). In the world only the number changes colour and the sign shows (`WorldHud.cs:136`, `:188`). The rule is decided, but the page does not say it is not built there.
2. **"Refused sound" has no sound behind it in this code.**
   - Half a stack on another thing: the world does not listen to that refusal at all, so he hears and reads nothing. The playground shows words.
   - At 600: the playground shows words, "too heavy: nothing more over 600 kg". I found no sound call there.
3. **"The keys 1 to 0 take the thing on the bar" is not true where he has the guns.** In the gun, siege, swarm and grid scenes the number keys choose the weapon, and the bar gets none of them (`LoopGun.cs:241`, `:418`). The page does not name this clash.
4. **The name line takes a place that is in use.** While a stack is picked up, the title says "stick x50: a place, or outside = drop" (`InventoryView.cs:482`). The page does not say if that line goes. It is the only warning on screen for the wrong click in "Cons first".
5. **Three clicks are missing from the table:**
   - Right, with a stack picked up: it goes back.
   - Left on the panel's metal: nothing happens, and the stack stays picked up.
   - Half a stack on another thing: refused. Only the picture says it.
6. **Small:**
   - The first sum is 336.5 and the full pack 467.5. The pictures say 336 and 468, one rounded down and one up. The game shows one decimal.
   - Today no picture of the stack follows the mouse. The page does not list that as new.

Holds up:
- The other clicks: move, fill up, change places, half, drop outside, close without loss.
- 336, 516 and 468 from Systems' table, apart from the rounding. The flake's weight is marked as a guess.
- 10 + 30 places: decided 23 December. The order's "10 slots" was wrong.
- The panel is the one of UI-GRID-1 and UI-PSD-1 v5. The page now says that "by hand" on top has no recorded yes.
- The bench pictures now count the metal: 262. My own sum gives the same.

For the Lead:
- The director has not said yes to "by hand" on top, as far as I can find.
- Number keys: the bar or the weapons? The scenes and this page differ.

Not proved: how the clicks feel. Nobody has tried the name line.
