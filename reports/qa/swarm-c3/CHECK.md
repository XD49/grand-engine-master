# Check: the swarm life gate's line C3 (Coder 4)

**PASS WITH NOTES.** The cause is right: the core's prompt is on the screen, and the gate reads another line. The fault beside it is larger than the page says.

Checked at `36b71a6c8`, 27 December, park read to add 474: the page, the gate's log, the print lines, the still, and the code of the core, the bag and the HUD. I ran no Unity.

1. **The held F does more at the core than take wood.** The page names only wood. By the code (`LoopInventory.cs`, `Keys`, `GatherAll`, `TapF`) the same F also:
   - takes all of the aimed kind of ground thing, such as stones or scrap;
   - dips a stick from his hand into a burning fire in reach, and the core is thawed by a fire within 2.5 m;
   - takes one thing if he lets go early.
   None of these was run.
2. **The player sees and hears a refusal when he does it right.** In the run the bag said "nothing under the crosshair" 0.67 s into the hold. The one HUD draws that line (`WorldHud.cs:353`), and the bag plays its refusal sound with it (`LoopInventory.cs:424`). The page does not say this.
3. **"The old HUD's line" is not quite right.** The one HUD still draws that line, over the item bar. The still shows "machine scrap" there. What changed on 24 December is only that the core no longer writes to it.
4. **The patch was more than print lines.** It also raised the gate's own time limit from 2000 to 3000 s, laid two sticks, and held the real F key in place of the gate's switch. The page names the sticks and the key, not the time limit. No demand of a check was changed.
5. **"Taken after 1.5 s" is not the length of the hold.** The setting is 1.2 s, and the clock runs on over four frames after the key is let go.

**Holds up:** C3 is the only red line of the run; all eight frames; "aimed" true at 1.60 m; the change of 24 December (`4c55dfad0`) is the one line that silenced the core; the soldiers and the ammo case do claim F, the core does not.

**Not proved:** the prompt's order over the others (read only, as the page says); anything after `321f8f238`. The bag, the core and the HUD have not changed on the play branch since.

**For the Lead:** Coder 4 asks for a yes to two mends. One is in the gate: read the drawn prompt. One is in the game: the core claims F while it is aimed at. After the second, the gate should also show that the bag says nothing and takes nothing during the hold.
