# Check: UI-FRAME-1

**PASS WITH NOTES.** The life bar is built from the approved v05 files, the layout has not moved, and every contrast number is right. One picture breaks a carry rule: two logs sit in the item bar.

Checked: `reports/ui/ui-frame-1/` at `a7b786257`. I read the drawing code, ran the contrast measurement again and opened the sheets.

1. **Two logs are in the item bar.**
   - Slot 5 shows a log with the count 2, on every whole-screen picture (`tools/ui-mockups/ui_frame_1.py:169`).
   - Decided 12-16: "LOGS and big things are different: only by hauling, held one at a time" (`inventory-direction-12-16`). 12-18: "Log: hauled, never in the pack" (`wood-and-building-rules-12-18`).
   - SYS-CARRY-1 says the same. The log is new here; UI-STATE-1's bar had none.
2. **Three pictures can be mixed up, and the page names two.**
   - Match, stick and kindling are all pale wood bundles lying on the same diagonal (`4_four_lights.png`, "The item bar at true size").
   - The page lists only kindling and stick (line 20). The names are gone from the slots, so the picture works alone.
3. **The log picture reads as a grey metal bar at slot size.** It is a real model. Neither page nor sheet says so.
4. **The injector picture is hard to read in its slot.** The count window covers part of it, and it is dim while it waits. That dim state is not measured. The page says so (line 102).
5. **The life bar is darker at night than the approved one.**
   - The code dims it by about a quarter in the dark (`DIMM`).
   - Sheet 4 lists this as a con. The page does not.
6. **The key number is weak and the sheet does not call it a con.**
   - It fell from 10.3 to 4.6 on snow. The limit is 4.5.
   - The page says "passes by a hair". Sheet 1 has it only in the table.
   - The item count fell too, from 5.7 to 4.9.
7. **The picture contrast row is generous.** It measures only the brightest third, after the code has brightened the picture. The page admits it (line 101). So it does not prove that a picture is recognised.
8. **Glass goes further than his words.** He named "the guns and injector amount". The page also gives glass to the fed countdown. It is marked as UI's own rule.
9. **The open pack still has 20 places and no weight figure.** The weight limit is decided. SYS-CARRY-1 needs the figure on this screen.

**Which pictures are stand-ins**

| Kind | Items |
|---|---|
| Real model | Axe, log, stick, food tin, bench. Axe handle, axe head and sticks are thickened for the picture |
| Grey box from the game | Rifle, kindling |
| Cut from a body model | Coat |
| UI's own stand-in, no model | Injector, flare, match, flake, cobble |

The sheets label all of these. The page gives the thicker axe head; sheet 2 names only the handle and the sticks.

Reads clearly at slot size: axe, tin, flare. This is my reading of the stills, not a test with a player.

Matches:
- **Life bar:** the code uses the picture files in `ArtSource/Board/Cold/life_bar_v05/textures/`, unchanged since 14 December. The approval quote is real (`exploration-and-cold-pillars`). The ice spikes sit in other places than on the approved sheet, because that sheet drew its own.
- **Layout:** same position numbers as UI-TUBE-1. The brackets grow outward around them.
- **Contrast:** my run gives the same numbers in all rows and all four lights. Red rounds (4.1) pass only as big text, limit 3.
- **Status:** "A try, not decided" is on every sheet. No corner map.
