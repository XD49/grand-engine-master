# Check: SYS-CLIMB-1 again, the warmth table

**PASS WITH NOTES.** The warmth table repeats from the script, with the game's day air and wind.

Checked at `e900b791d`: the changed lines and `sums.py`, run again. The table is by day, so the fault in the night clock does not touch it.

1. **The page does not say that the +9 suit is not enough either.** Your script prints it: at the foot of the second line he has 3.1, 1.8 and 3.1 minutes in it. The page only says "something warmer".

---

## Older check: SYS-CLIMB-1 version 2, stamina on the two cliff lines

**PASS.** All five notes are answered.

Checked at `6e5e11919`: the page, the sheet and `sums.py`, which I ran again.

- Over 500, rest now gives nothing back. The second cliff is "No" in any weather, on the page and on the sheet.
- The high-ground note of 20 Dec is on the page. The rule stays switched off until he says yes, and question 3 says so.
- The storm sums now use the code's rule. They give 50 and 68, 66 and 91 for a 6 m wall. Coder 6 measured 49 to 50 and 66 to 68, 66 to 67 and 89 to 91. At x2 he fell, as the page says.
- Their pair of settings (x1.2 and x1.3) was not run. The page says so.
- The three gear spots are marked as not placed.

For the director: the three questions, after his answer on the cliff lines themselves. Those are not decided.

---

## Older check: SYS-CLIMB-1, stamina on the two cliff lines

**SEND BACK.** The rows for a pack over 500 forget a decided rule: over 500 his stamina does not come back.

Checked: the page, the sheet and `sums.py` at `1f20c870f`. I ran the sums again and read the climbing, moving and pack settings on `survival/one-1`.

1. **Over 500 he cannot rest on a shelf.** Decided 23 Dec: "no stamina regain" over 500 (inventory-direction-12-16). The code does it (`PlaygroundPack.cs` line 549), and Systems' own `FIRST-TABLE.md` says "Resting on a slope gives nothing back over 500".
   - The page says "Only just, with a full bar at every shelf: about 20 s of rest each". That rest gives nothing.
   - 25 m of wall costs 292 to 400 over 500. With one bar of 100 he falls. The answer is "no", in calm weather too.
   - The sheet says "Over that he only just makes it". That is wrong as well.
2. **The same fault is in section 2.** "A man who carries too much must stop on a shelf" does not help him. He makes the first cliff only if he starts with 50, or 78 in the worst storm.
3. **Question 3 touches a fun he named.** On 20 Dec he said high ground with ammo nearby is "very nice". The Lead's note under it says: any swarm ability that removes high-ground safety stays behind a switch, off, until he says otherwise (first-raid-verdict-12-20). The page says he liked it, but not that this note exists.
4. **A storm has been tested on the wall.** The page says the storm rows are sums. Coder 6 ran a blizzard: x1.00, x1.25 and x1.50 on a 6 m wall (`climb1d_gate.txt` lines 248 to 262, again in `climb1e_gate.txt`). The page should compare its x1.56 with those.
5. **"Reached with bare hands" is a promise about the land.** Nobody has placed the three gear spots. Only LD-CLIFF-1's plan supports it.

Holds up:
- Every number matches my run, apart from what the over-500 rows conclude.
- The settings are right: 0.25 x 2 a metre, 5 stamina a second after 2 seconds, `slopeCost` 1, weather switched off, 0.06 degrees a metre.
- 9, 13 and 2%, the cliff heights and 450 m match LD-CLIFF-1.
- Bare hands to 60 degrees, falling at zero stamina, and unlock places in 2 or 3 spots round home are agreed.
- The page says the cliff lines are not decided, and that the shelf and the 15 seconds are untested.

For the director: the page's three questions, after 1 to 3 are fixed. They wait for his answer on the cliff line itself.
