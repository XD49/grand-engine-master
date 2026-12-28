# Check: FOOD-2, second check: food and injectors in the pack

**PASS.** All five old notes are in.

Checked: branch `coder4/food-2` at `b46899f07`, code `b6622bbb0`: the report, both gate logs and six stills. I ran nothing.

- The report now says first that this is the old screen layout, with the state signs at the bottom left.
- It names the four numbers that the director was never asked.
- The pack gate's text is saved and passes in two Plays. The food gate passes too.
- The width test now follows the real width of the pack, and it also tests the window that is open.
- The stills carry the build `b6622bbb0`.

**Not proved:** nobody has played it.

---

## Older check: FOOD-2, food and injectors in the pack

**PASS WITH NOTES.** Both gate changes are fair. The pictures show the state signs in their old place.

Checked: branch `coder4/food-2` at `539f1209d` and the report at `0d7fd0064`, the food code, the gate text and seven stills. I ran nothing.

1. **The state signs still stand at the bottom left, with a countdown** (`day_under_roof_injector_going_in.png`, `fire_bar_heating.png`).
   - Decided on 24 Dec: all state signs go to the top, small, and a shortening line replaces the countdown (`ui-ammo-and-stamina-picks`).
   - The cold as frost on the life bar is the old look too. Decided: a second, amber bar.
   - The report does not say that this is the old HUD.
2. **The pack gate's new run has no saved text.** The report says two Plays and 111 checks passed on this commit. The file in the branch, `reports/pack1/pack_gate.txt`, is from an older run.
3. **The stills carry the wrong build.** They say `692e4512a`, but the smaller letters on 16:10 came in with `539f1209d`. FOOD-1 had the same fault.
4. **The list beside the pack is checked against two typed widths** (565 and 469).
   - They match the two stills. If the pack's size changes, the gate will not notice.
   - Its own window is narrower (325), and there the letters are not checked. No screen narrower than 16:10 was tried.
5. **Two things from my FOOD-1 check are still not in the report:** after a hurt he cannot begin to eat for 5 s (the design says only "not in a fight"), and the 3 s, 20 s and self-heating food are numbers the director was never asked about.

The two changes you asked about, in `PlaygroundFoodGate.cs`:
- **Closing the test panel first: fair.** With the panel open, 1 to 0 belong to the lanes, and the message says so. The gate checks that message before it closes the panel. If the food did not reach his hand, the next lines would fail.
- **The list's height and place: fair.** It checks more than before: the height for two states, level with the pack, not under it, and that the lines end inside.

Holds up: all numbers from FOOD-1 are the same and pass in two Plays. An injector is only used up at the end, and putting it down keeps it. His arms eat and inject. Switched off, nothing is left behind.

For the Lead: "a meal gives stamina when too heavy too" is on and nobody has decided it. The report says so.

Not proved: how it plays. The playground only, not the game's world.
