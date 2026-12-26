# Check: CORE-F-1, one hold of F at the core does one thing (Coder 4)

**PASS WITH NOTES. On seed 1 one hold does one thing, and the screen says when he must let go. The page does not say how wide "aims at the core" is.**

Checked at `87709770c` (`coder4/core-f-1`, game code `0375cb1cf`, gate `13485ec27`), 27 December, park read to add 489. I read the page, the three logs, the whole game change against `395e1f927`, the gate's last mends, and opened all five stills. I ran no Unity.

1. **The core wins F in a wide field, also when his crosshair is on something else.** The page says "while he aims at the core within reach".
   - By the code that is 2.8 m and 22 degrees to each side, counted flat. Looking up or down does not matter (`SwarmSleeper.cs`, `TakeIt`; `takeM`, `takeDeg`).
   - The stills show it. In `seed1_2_sticks` and `seed1_3_stones` the crosshair is on or beside the things on the ground and the core is at the top edge. F takes the core.
   - So beside a freed core he cannot pick up sticks or stones, or dip a stick, while he faces it. He must turn away or take the core first.
   - The width is old. New is that it now shuts out everything else but the rifle. It follows from the Lead's rule, but the page should say it.
2. **A search that finds nothing also uses up the hold.** The log has "a dead crewman: nothing", and then the core asks for a new press. The page's rule names only "took something" and "no room in the pack".
3. **A core he has dropped is not tested.** By the code the same claim holds there too, so a dropped core also shuts out what lies round it. The page should name it with the full pack as read, not run.
4. **Nothing is run on the play branch.** It clashes with `6b1f8b485` in `Editor/CwProbe.cs` only; I repeated the trial merge. The hold gate must run once on the merged commit, as the page asks. Seed 1 only.
5. **One still says something that is not exact.** `seed1_2_sticks_claim_off` reads "the game before the mend" and shows the new prompt. The page says so. Please do not send that still on to the director.

**Holds up**

- The hold gate on the fix: 45 lines ok, none red. The control: 27 ok and 18 red, 45 in all, with the same gate file.
- On the control the same hold took the core after a case, the ammo box, the rifle, a search and a soldier. On the fix none does, and a new press takes it in 1.23 s each time.
- Both holes of my first check are closed: the ammo box, and turning to the core later in the same hold.
- With a used hold down, the plate reads "F let go, then hold to take the core" (`seed1_11_used_hold`). That is what the Lead asked for (add 480).
- The gate's four last mends make it stricter or right a fault in it. None loosens a check. No game code changed after `0375cb1cf`.
- The life gate has no red line and no exception. C3 holds the real key for 1.2 s and reads the drawn prompt.
- The three things "seen, not changed" are in the logs as the page says.

**Not proved:** a full pack; a dropped core; a run on the play branch; any seed but 1; the earlier red 2c on `a6d778e36` (its file is not here).

**For the Lead**

- It can go to Coder 3 in the order of add 480, after the walked-off mend, with one run of `-cwCoreF` on the merged commit.
- Point 1 is a result of your rule. Say if you want it otherwise; I raise no fault.

---

## Older check

### Check: CORE-F-1, the two holes closed in code (Coder 4)

**No verdict yet: nothing of this is run, and the page is still to come.** By reading, both holes are closed.

Checked at `a711aaa00` (`coder4/core-f-1`), 27 December, park read to add 479. I read the change against `bc71e819b` and the three new holds. I ran no Unity.

1. **A hold that took nothing can now count as used.** With a full pack, the ammo box and the case set the mark before they know if anything fits ("no room in the pack"). After that he must let go of F before the core answers. The rule on the page of code says the opposite: "a hold that did nothing still goes on to the core". Small, by reading.
2. **The rifle, the search and the soldier taken first, then the turn, have no hold of their own.** They set the same mark as the case, so test 10 speaks for them by reading. The page should say so.

**Holds up, by reading**

- The mark is now read every frame, and a used hold stays used until F is let go.
- The ammo box sets the mark on each held beat.
- A search ends at once when the core takes F.
- Tests 10 and 11 start with the core out of the aim and turn to it 0.6 s into the hold. On the older code they should go red.
- `d142c7d60` changes only the gate. So its run is a fair test of whether the new holds can fail.
- Tests 7 and 8 now print in which hold it was searched.

**Still open**

- The Lead's yes or no to the rule that a used hold needs a new press.
- The prompt goes on asking for a hold that does not answer. Coder 4 leaves it and will say so on the page.

---

## Older check

### Check: CORE-F-1, the code only (Coder 4)

**No verdict yet: the last run and the page are still to come.** By reading, the core does get F as the Lead ordered. The second rule, "a hold that already took something needs a new press", holds for wood and for a dipped stick. It does not hold for the rifle, a case, a search, a soldier or the ammo box.

Checked at `bc71e819b` (`coder4/core-f-1`), 27 December, park read to add 479. I read the whole change against `395e1f927`, the new gate, C3, and every other place in the game that reads F. I ran no Unity and have seen no output file.

1. **Take something, keep F down, turn to the core: the core is taken too.**
   - The rifle, a case, a search and a soldier each mark one single frame as "did something".
   - The sleeper looks at that mark only while the core is in his aim, and only one frame back (`SwarmSleeper.cs:351`).
   - So if he turns to the core a moment later with F still down, the mark is too old and the hold goes on.
   - Wood and the dipped stick are safe: their mark is renewed every frame while F is down.
2. **Magazines held out of the sleeper's ammo box set no mark at all** (`CrashWatchMags.cs`, the box part of `HoldFTick`). This is the likeliest place to meet it, because that box stands 1 m beside the sleeper's block.
3. **The gate would not see 1 or 2.** Its test 5 turns to the core only after taking wood. Its test 9 has the core in the aim already when the rifle is taken. No test uses the ammo box.
4. **The prompt says something that does not work.** While a used hold is still down, the HUD goes on saying "F hold to take the core", with no bar and no answer until he lets go. By reading (`WorldHud.cs`), not seen.
5. **A search that the core interrupts may look unfinished.** If the core comes into his aim in the middle of a search of the same place, the count stops but the searching pose is not ended until F is up (`CrashWatchSearch.cs:202-205`). The soldier's code does end it. Small, by reading.
6. **Tests 7 and 8 have a loose control.** With the claim off they allow a second hold. The page should say in which hold the place was searched. Only the first shows the old fault.
7. **It does not merge cleanly.** `CwProbe.cs` clashes with the play branch (`4ec04a121`). The game files merge by themselves.

**The two things beyond the Lead's words**

- **Case, crewman and soldier give way to the core:** this is inside the ruling. Add 476 says the core claims F while aimed at and in reach, and names only the rifle as going first. The HUD already showed the core before them.
- **A new press after a hold that took something:** this is Coder 4's own rule. It fits "one hold does one thing", but nobody ordered it. The Lead should say yes or no.

**Holds up, by reading**

- The bag does nothing while the core has F, and until he lets go after the take.
- The rifle in reach still goes first, in the code and in the prompt.
- The claim is cleared when Play starts again.
- C3 now holds the real key and reads the prompt that is drawn.
- Each hold is also run with the claim taken off, so a check can be seen to fail.
- The next run's new cold stick for each hold is the right mend for test 4.

**Not proved:** everything that needs the run. That includes the held stick beside the fire.
