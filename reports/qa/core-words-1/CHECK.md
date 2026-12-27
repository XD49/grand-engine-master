# Check: CORE-WORDS-1, the wrong line over the bar (Coder 4)

**PASS WITH NOTES. It may go to Coder 3. The four wrong lines are gone while the crosshair is on the core, and what F does is unchanged.**

Checked at `e0569c32c` (`coder4/core-words`, code `80c4246af`), 28 December, park read to add 514. I read the whole code change against `108674581`, recounted the three outputs and read the drawn lines in them. I ran no Unity.

1. **"These three lines were in the game already, in the same place" is not right.** They were in the code. The new HUD turns the core's own line off (`WorldHud.cs` sets `OldHud.Off`; `SwarmSleeper.cs` then says nothing over the bar).
   - In the gate's case 1, a hold on the core with nothing beside it, the line over the bar is empty.
   - So the core's line now shows over the bar only when a bench, the box or a soldier is there too. It stands together with the prompt "F hold to take the core". The page should say so; he will see it.
2. **"No line may offer F for another thing" is wider than the check.** The gate looks for seven phrases.
   - Just after he sets the bench down, "the bench: carry 4 pieces of thin dead wood to it (F on it)" stays for up to 6 s. The output shows it while F is the core's, and the check passes.
   - That line is true of the bench. It is a leftover, not one of the four faults.
3. **The clothes lines have no run behind them.** The page says so. In the code the change only holds the line back while F is the core's.

**Holds up**

- 147 ok and no red in both counted runs. Their check lines are the same.
- For the bench, the box under snow, the clear box and the soldier, the drawn line reads only "the core: hold F to take it". With the core's claim off, each old line comes back. So these checks can fail.
- Words only: in the box, soldier, bench and clothes code the action comes out the same as before. The core's hold and its time are unchanged.
- The first run's fault was in the gate: only the gate file differs between `a5fd1e37f` and `80c4246af`. The page does not count that run.
- The page names what is forced and that nobody has seen the line on a screen.
- It merges without a clash into the play branch as it is now (`da0fae0c1`) and into `survival/water-1b` (`097643e61`).

**Not proved:** other seeds, a screen, the left mouse on the bench while the crosshair is on the core, the clothes lines.

**For the Lead:** the soldier and the clothes lines were not in your order. Coder 4 says so. Both are the same fault and words only.
