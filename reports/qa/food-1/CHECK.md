# Check: FOOD-1

**PASS WITH NOTES.** Every built-in number is the one in SYS-FOOD-2, and the gate passed. Some rules are built but were never tested, and the hand-over does not say so.

Checked: branch `coder4/food-1` at `bf2bfdd03` (food code, playground code, gate text, two of the eight stills), and `coder4-food-1-handover.md`. Read with git show.

1. **Rules with no line in the gate** (`reports/food1/food_gate.txt`):
   - Food healing at 0.4 a second. The gate sets it to 0 for the injector test and never measures it.
   - A knock-down stops the injector and it is not lost (SYS-FOOD-2 line 32).
   - The officer's ration, hot or cold.
   - A food by a dead fire freezes again (line 77).
   - A hurt breaks off eating.
2. **The hand-over has no list of what is untested.** It names old faults and hook-up steps only.
3. **The "same 8 lines fail on the base" claim has no log** (hand-over, "Existing faults seen"). Only the food gate's text is in the delivery, so I cannot confirm that FOOD-1 did not add a climb fault.
4. **One rule is stricter than the design.** After a hurt he cannot start to eat for 5 s (`FoodRules.WhyNotEat`, "just hurt").
   - SYS-FOOD-2 line 75 says only "not in a fight". The 5 s is the healing wait.
   - The hand-over does not mention it.
5. **He was never asked about some of these numbers:** 3 s eating, 20 s heating, and food heating by itself at the fire. They are live rows in the Tab panel. SYS-FOOD-2 still calls the last one a proposal.
6. **His warmth is a stand-in** (hand-over). It uses the game's own cold functions, but not `ColdBody`.
   - `playground-standard`: a playground uses the game's own code.
   - The reason is given: `ColdBody` needs two rigs the playground does not have.
7. **The stills carry the base build's label** (`c48cb579a`), not `bf2bfdd03`. The food was not committed yet, so the label does not identify what is shown.
8. **With the Tab panel open, the climb sliders run into the injector square** (`tab_panel_and_camp.png`).

Matches: all three foods, 0.04 health per degree up to 1, half warmth, the 5 s wait, and the injector's 50 in 2.5 s, 1 s use, 15 s wait and carry 2. The injector square is on the right with its time above it, as decided. The state row shows a countdown and no names. The switch is off when new.
