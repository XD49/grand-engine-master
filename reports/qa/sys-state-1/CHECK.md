# Check: SYS-STATE-1, every state he can be in

**PASS WITH NOTES.** Fix notes 1 to 3 on the page and the sheet before the director sees them. Note 1 goes against a decision.

Checked: main `940cc54ca`: the page, the sheet and `sums.py` (run again). Code values read on `survival/one-1` `1e017d397`, not run.

**Fix first:**
1. **Cold food heals, and the page says it does not.**
   - Line 50: "Stamina, and no warmth". Sheet: "Cold tin: stamina only".
   - Decided 23 Dec: cold = "stamina + health return only, weaker" (`food-and-healing-system`).
   - SYS-FOOD-2 line 81: a cold tin gives back 18 health.
2. **A change to an approved layout is not asked.**
   - Heated and sheltered stand beside the number (lines 34 to 36). The approved row is Fed / Heated / Sheltered, bottom left (`food-and-healing-system`, `ui-ammo-and-stamina-picks`).
   - With worst first, fed also loses its fixed place.
   - UI-TOP-2 says both need his yes. This page does not say it, and section 9 does not ask it.
3. **Question 3 says more than he approved.**
   - Line 149: "The stamina glass you approved already shows it".
   - The glass was approved for climbing. UI-PSD-1 shows it only while he climbs.
   - Cutting the sign needs the glass on the ground too. The question must say so.

**Wrong or unclear sources:**
4. **The reason in line 45 is wrong for food.** It says food cannot heal "because warmth is under half". The half rule is for the fire only. Food stops when warmth is empty (SYS-FOOD-2, food rule 7). The result for frostbite is the same.
5. **Line 55 marks "warmth over half" as decided.** Decided is: no natural healing at feels-like 0 or colder. The half is from the code and SYS-FOOD-2. The decided rule is not named on the page.
6. **Line 49 marks "no stamina comes back" as code.** It is decided (`inventory-direction-12-16`).
7. **Line 132 says too heavy is in the code: "Yes".** I find it only in the playground pack. The page says this for fed, but not here.

**Unclear for the reader:**
8. **The drying times are for the hole only.** 28 s and 56 s start from 0.75 wet. From the river they are 19 s and 37 s. The page and the sheet do not say it.
9. **Two calls are not marked as Systems' own.** Water does not put oil off him (line 68), and death clears every state (line 140). Only the first is asked, in question 4.

Matches: all sums. Fire hurt (3 kW, 8 kW, 10 a second, embers 1), frostbite x1.5, wet 15 degrees, +5 for faster stamina, out of breath until 30, dive 18. Over 500 and 600, the 5 s wait, no hunger bar and no names on the screen match the decisions. The oil time against UI-TOP-2 (90 s, not 1:35) is said in section 7.
