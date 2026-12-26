# Check: SYS-TUMBLE-1, the mends (Systems)

**PASS.** All eight notes are mended, on the page and in the picture. The card item can go to the director.

Checked at `c68d2837d`, 27 December, park read to add 480. Only the page, the picture and its script changed. I opened the new picture: it has the left Ctrl row, and it says ways 2 and 3 both fit his yes. Coder 6's mend `e3e52a707` is not in `4ec04a121`, as the page says.

**Still true for whoever builds the link**

- The tumble at (20.2, -229.0) is not read yet. The card says the cost waits for it.
- The deep water gap is by reading, and must be mended with the link.
- His yes does not name a push off the slope. With one link the push would cost health too. The card does not tell him that.

Nothing was run.

---

## Older check

### Check: SYS-TUMBLE-1, what a tumble down a slope costs (Systems)

**PASS WITH NOTES.** That a tumble costs health is decided, the code reading holds, and the numbers count again. Notes 1 to 3 should be mended before the card goes to the director.

Checked at `bfbf6ae83`, 27 December, park read to add 480. I read the page, the picture, both scripts, Coder 6's draft and the tumble code, and ran `sums.py`. I ran no Unity.

1. **The page leaves out a cost he already pays today.** At (20.2, -229.0) Coder 6's draft also has left Ctrl: a free fall of 6.2 to 6.4 m, read three times. It costs 54 twice and 26 once. The page's row for that place has only the tumble and says "Today 0". So getting off that hang by key already takes about half his health, whichever way is picked.
2. **"Way 2 is what he agreed to" is too wide.** The words he agreed to are "tumble with damage by height lost". They do not say the same amount as a fall. Way 3 also goes by height lost. The page's own point 3 says the amount is open. The picture has the same sentence under way 2.
3. **The card leaves out the page's own condition.** The page says not to switch it on before the tumble at (20.2, -229.0) is read, because the game holds him there. The card should carry that in one line.
4. **The yes of 23 December was about running out of stamina.** A fall off a wall that ends on a slope fits that yes. A push off the slope does not: that is his own key. The page says one link covers all three causes. That is true of the code, not of the decision.
5. **A tumble that ends in deep water would be charged in full, by reading.** Since WATER-1, deep water takes a free fall and he is not hurt. `TumbleStep` knows no water. Whoever builds the link must know this. Not run.
6. **The code tumbles him on faces up to 75 degrees.** The rule he agreed to says 42 to 60, and a free fall on steeper faces. Under way 2 the cost is the same. Under way 3 a face of 61 to 75 degrees would cost less than the free fall in that rule.
7. **The hang places come from a branch with Coder 6's mend in it** (`0c04e061f`). That mend is not in `343d49fe9`. The page should say that these are the places left after the mend. Also, "no health in 48 tries" on seed 2 is two places, not the whole seed.
8. **One measured tumble exists and is not on the page.** Coder 2 read health 100 to 68 and 100 to 62 after tumbles in the playground (park, update 348). The heights are not given there.

**Your three questions**

- **Decided?** Yes. `free-climb-by-gear` has the rule as the Lead's ruling, and then the director's "Yes. Agree." to it. My line 320 in `DECISIONS.md` did not name the tumble. I have added a line that does.
- **Paid twice?** No, by reading. Each real drop in the tumble is charged once by the walker, and `TumbleStep` takes that sum off the tumble's own. The result cannot go under zero.
- **The three causes?** Right: `FreeClimberSlope.cs:218`, `FreeClimberPush.cs:100`, `FreeClimberFall.cs:268`. I found no fourth.

**Holds up**

- The free climber's files, `FallHurt.cs` and `MoveSettings.cs` are the same at `343d49fe9` and at the play branch `4ec04a121`. So the reading holds for the play branch.
- The world listens only for free falls. The playground listens for both.
- All table numbers match `sums.py`, and the picture matches the page.
- "10 health at 2 m" is the director's. The other numbers are the Lead's.

