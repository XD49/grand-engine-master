# Check: VEHICLE-QUESTIONS-1, what is left to decide on vehicles

## Second pass, `0e01116e7`

**PASS.** It can go to the director. All nine notes are fixed, on the page and the sheet.

Checked: the changed lines, the whole sheet, and the truck numbers against `gate.txt` (`99c958a4d`). They match.

- The skill level is now question 11. It names his weapon decision and says it goes against it.
- Section 5 is split: four rules follow from a decision, three are Systems' own.
- All 23 rules still have a place.

## First pass, `cddda2593`

**PASS WITH NOTES.** Fix notes 1 to 3 before the director sees it. All 23 rules have a place. Not all eight in section 5 follow from a decision.

Checked: main `cddda2593`: page and sheet. SYS-VEHICLE-1 and its sums (run again). Coder 4's `gate.txt`, `speed.txt` and `tow.txt` at `99c958a4d`. Nothing was driven.

**The eight in section 5:**

| Rule | Does it follow? |
|---|---|
| Level gives pull, never speed | Half. His rule is about modules, not levels. See note 4 |
| Machines never drop a vehicle or a module | Yes. "One named part each" is the Lead's confirmation, not the director's words |
| Crawler breaks pond ice, sled crosses | Yes, from the approved ice page. See note 5 |
| No breakdown by chance | Own reading, and the page says so |
| No skill level to drive | **No. See note 1** |
| Whole loads only, no sticks | **No. See note 2** |
| Oil is the third fuel, burns if hit | **No. See note 2** |
| The game shows why | Yes, but the better source is `every-action-answers` |

**Fix first:**
1. **"No skill level is needed to drive" goes against what he said, and the page does not tell him.**
   - He wants vehicles on the "same system as the weapons" (`game-concept-12-23`).
   - For weapons he decided a skill level per type that limits use (`weapon-loot-decisions-12-19`).
   - So this is an exception to his system. It is a question, not a rule to just do.
2. **Two more rules do not "follow directly" (line 102).**
   - No sticks: the basket rule is about ore, coal and charcoal. Sticks are pack items. He only said that engines burn logs.
   - Oil: "coal or better" names no fuel. That it goes farthest and burns if hit is Systems' own.
3. **"No grip in snow" is wrong for the truck (line 76, and the sheet).**
   - Measured: 13.3 m/s on packed snow, 7.4 m/s in 30 cm of loose snow, and up 25 degrees on packed snow.
   - It fails in 60 cm of snow, on loose slopes of 15 degrees and more, and when it tows on a loose slope.

**Smaller:**
4. **"Never speed" is true for the top speed only.** SYS-VEHICLE-1 line 100 says more pull makes a loaded sled faster.
5. **The sled crosses a 6 cm pond edge only when it is alone.** It uses 120 of 126 kg. Weights now add up over 8 m, so a towed sledge or a machine close by breaks it. No page says this.
6. **The price of the monorail is short.** SYS-VEHICLE-1 also names 148 loads for 2.2 km, one broken pylon that stops the line, and small loads. The page and the sheet leave these out. The sheet also leaves out the loss of very long trains.
7. **Question 2 hides a price on the sheet.** Each vehicle also costs metal and a core (page line 41). That is rule 2, and he was never asked it.
8. **"The wood fire stays as it is" is approved to try, not locked** (`fuel-day-clock-big-rounds`). SYS-VEHICLE-1 says so. This page does not.
9. **Rule 23 is only partly here.** Where a wood wall fails is Systems' proposal (SYS-VEHICLE-1, section 3a). It is not in section 5 or in any question.

Matches: the count of 23, the towing result, the turret fuel times on a 30-minute day, 74 pylons, 3 against 17 minutes. The monorail is marked as his idea and the train as approved.
