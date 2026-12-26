# Check: CORE-F-1, the two holes closed in code (Coder 4)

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
