# Check: CORE-F-1, the page's four notes re-read (Coder 4)

**PASS. All four notes are mended. One line about the control run is still loose.**

Checked at `1f8ec8a04` (`coder4/core-f-play16`), 28 December, park read to add 512. I read the changed lines, the three added outputs and the control's commits. There is no new run.

1. The wrong line over the bar is on the page, now in two places: at a new bench, and beside the box under snow. The log shows both.
2. The page says the box was dug in part, 43 to 25 cm, and that the gate cleared the rest.
3. The FORCED list now names the heaped snow, the cleared rest and the frame's keys.
4. The three outputs are there. My count: 124 ok, 124 ok, and 95 ok with 29 red. No exceptions.

**Still loose:** the page says the control has "the crosshair rule taken out" and "ran on `3b3b1cce8`". The run is `4f1fa0118`. It has the gate of `3b3b1cce8` on older game code: eight game files differ, and `FKey.cs` is missing. So the 29 reds show that the gate fails on the old game, not on one rule taken out. The gate can fail either way.

**For the Lead:** the wrong line over the bar is not mended. It needs your order, as it is game code.

---

## Older check

### Check: CORE-F-1d, the hold gate with three new cases on join 16 (Coder 4)

**PASS WITH NOTES. On the play branch's game code the hold gate is green, 124 ok and no red, and the three missing cases are in it. The snow over the box was dug only in part, and one line on the screen says the wrong thing.**

Checked at `2efa48b83` (`coder4/core-f-play16`, run on `884250b4e`), 28 December, park read to add 511. I read the page, the gate's change and the log, and compared the log with join 16's own hold run. I ran no Unity.

1. **With a new bench in front of him and the crosshair on the core, the screen gives F two jobs.** The line over the bar says "left mouse or F: set the bench here". The prompt says "F hold to take the core". Only the core is taken; the bench stays up. So the bench line is wrong at that moment. The log shows it and the page does not name it.
2. **"The buried box dug out of the snow" is more than was run.** Three scoops took the snow from 43 to 25 cm. The gate then took the snow away itself before the box was opened. Digging it free and then opening it was not run. What the case does prove is that a digging hold belongs to the box and does not take the core.
3. **The page's FORCED line for the new cases is not whole.** The gate also heaped the snow on the box, and it switched the frame's keys on again for the frame he is setting down. In this world those keys are off, so that case cannot be met in play yet.
4. **Two claims have no output in the folder:** that the same gate passed twice on Coder 4's own branch, and that it gives 29 reds with the crosshair rule taken out (`4f1fa0118`). The 14 reds of the older control are in the folder, but they are from before the new cases.

**Holds up**

- Between join 16 (`743659fa7`) and the commit that ran, only the gate file differs.
- All 106 checks of join 16's run are here and green. The 18 others are the new cases: 4 for the bench, 7 for the frame, 7 for the snow over the box.
- In the new cases the core was inside the old reach and aim, 1.87 m off and 9 to 17 degrees beside the aim.
- With the crosshair on the core, a hold takes the core and leaves the bench or the frame in front of him.
- After each thing a new press on the core takes the core and nothing else, in 1.23 s.
- Case 4 now starts its search on another side. What it asks for is the same.
- No exception in the log.

**Not proved:** any seed but 1; a second run on this commit; a window; F held by hand; a full pack. The page says all of these.

**For the Lead**

- This closes the run you asked for on the merged commit. Nothing here holds the play branch.
- Your own gate by hand is still owed (park add 511).

---

## Older check

### Check: CORE-F-1c, one F rule for all, and the soldier's words (Coder 4)

**PASS WITH NOTES. This is the commit Coder 3 may take: `b94de069a`. On seed 1 the sledge, a building frame and the buried box now keep F from the core, and a hold that did something is used up. Setting down a new bench is in the code but was not run.**

Checked at `b94de069a` (`coder4/core-f-1`, game code `ab4673bca`, gate `f41f62890`), 28 December, park read to add 506. I read the page, the whole game change since `7a8a9c873`, the gate's changes since `34f14647c`, the two green logs, the control, the red lines of the four red runs and the life gate log. There are no new pictures. I ran no Unity.

1. **"The bench being placed" was not run, and the page does not say so.** The Lead named it. In the code it is there: while he carries a new bench to its place, F is the bench's wherever he looks, unless the crosshair is on the core (`LoopInventory.cs`, `PlacingBench`). The gate's two bench cases use a bench outline that already stands there. They lay wood on it.
2. **Two more parts of the rule are read, not run.** Digging the buried box out: the gate's box was already clear of snow, so only opening it was run. A frame he is still setting down: the gate ran only a frame that stands.
3. **The frame's hold case was won by the fire, not by the frame.** The fire lay in the same aim and is asked first. The page says so. The gate therefore asks the frame by itself, and that is ok. What the hold case does prove is that the hold is used up.
4. **A refused piece also uses up the hold.** The page says a press that fills a frame counts. By the code a press the frame refuses counts too (`BuildRig.cs`, `SkipKeysThisFrame`). This cannot be met in play yet, because frames have no working keys there.
5. **It must run once on the merged commit.** I repeated the trial merge with `fe0738cc4`. It clashes only in `Editor/CwProbe.cs`. No new use of F came onto the play branch or the ICE-CRACK-1 branch since this one was cut, so nothing there is outside the rule for that reason.
6. **The rifle is still not proved on the new rule.** In batch checks 2 and 2c are red again: no hit in 24 shots, and 15 of 30 far shots pass through. The older game code has the same two reds in batch. The page says this.

**Holds up**

- Both green logs have 106 ok, no red and no exception. The control has 92 ok and 14 red, the same 106 lines.
- The 14 reds are what the page says: 5 for the sledge, 4 for the frame, 3 for the box, 1 for the soldier's words. The last is a switch the old code does not have.
- The control is the old game code with only the gate file changed.
- In every new case the core was inside the old reach and aim first, 1.87 m off and 9 to 20 degrees beside the aim.
- After each thing a new press on the core takes the core and nothing else, in 1.23 s.
- The soldier's wrong line is gone, and it comes back when the fix is taken off.
- The four red runs are in the folder with their counts, 7, 3, 1 and 3. After `ab4673bca` only the gate changed. Case 4 now looks for a place to stand every 10 cm; what it asks for is the same.
- My points 1, 2 and 3 of the last check are closed, but for the notes above.

**Not proved:** any seed but 1; a window; the play branch; a full pack; points 1 and 2 above.

**For the Lead**

- I do not hold it for the bench. It is one line that gives F to the bench, and I found nothing wrong in it by reading. If you want it proved, one more case in the run on the merged commit does it.
- 30 cm and 12 cm are still stand-ins and wait for the director.

---

## Older check

### Check: CORE-F-1, the thing under the crosshair wins F (Coder 4)

**PASS WITH NOTES. On seed 1 the crosshair rule works for all nine cases it was run on. By the code the sledge and a building frame are not in the rule, and the page does not say so.**

Checked at `77d4a6485` (`coder4/core-f-1`, game code `cff45a55a`, gate `7d34b93cc`), 27 December, park read to add 493. I read the page, the whole game change since `87709770c`, the two hold logs and the three life gate logs. There are no new pictures. I ran no Unity.

1. **The sledge is not under the crosshair rule.** This is by reading, not run.
   - F ropes the sledge, lets the rope go, and lays logs on it or takes them off (`LoopHaul.cs:245-254`).
   - `LoopInventory.UnderCross` does not ask about the sledge, and nothing adds it to `CrossHas`.
   - So with the crosshair on the sledge and the core within 2.8 m and 22 degrees, the core still has F. He cannot let the rope go there without turning away.
   - The Lead's rule is "the thing under the crosshair wins" (add 490).
2. **A building frame can still give one hold two uses.** This is by reading, not run.
   - With wood in his hands, a press of F fills the frame at once (`BuildRig.cs:68-72`). It does not ask whether the core owns F, and it does not mark the hold as used.
   - If the core is in the aim, the same hold then goes on to take the core.
   - It needs a frame of his own beside a freed core.
3. **The bench and a dropped bundle are in the code but not on the page.** `UnderCross` gives both of them F. The page's list leaves them out, and no case runs them.
4. **The rifle is not proved on this commit.** In batch, check 2 has 24 shots and no hit, and check 2c has 23 of 35 far shots passing through. The older game code gives the same two reds in batch (25 of 37 in 2c), so the new rule is not shown to be the cause. The page says this openly. The green runs were in a window on `0375cb1cf`.
5. **It must still run once on the merged commit.** I repeated the trial merge with `6b1f8b485`: it clashes only in `Editor/CwProbe.cs`. Mend 9 goes on first, so the join will be on a newer commit than that.

**Holds up**

- The hold gate has 82 ok and no red on the new rule. The same gate on the older game code has 56 ok and 26 red.
- The 26 reds are the right ones: three for each of eight things, the tap, and the box words. In each three, the third is red only because the core was already taken.
- The control differs from the fix only in the six game files of this change.
- In every new case the log shows the core inside the old reach and aim first, so the old rule would have taken it.
- A new press with the crosshair on the core takes the core in 1.23 s, and nothing else.
- The box words fix has its own control, and the wrong words come back with the fix off.
- The three later gate commits change no game code.
- The older cases are still green, and their faults still come back with the claim off.
- C3 of the life gate is ok with the real key.
- My earlier notes on the search that finds nothing and on the dropped core are closed.

**Not proved:** a full pack; the bench, the bundle, the sledge and a frame beside a core; the rifle in a window; any seed but 1; the play branch.

**For the Lead**

- Should points 1 and 2 be mended before it goes on the play branch, or after first play? The common things beside a core all work, so I do not hold it for them.
- 30 cm and 12 cm are stand-ins and wait for the director.
- The soldier's wrong line "nothing under the crosshair" needs your yes, as the page says.

---

## Older check

### Check: CORE-F-1, one hold of F at the core does one thing (Coder 4)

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
