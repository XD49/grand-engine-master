# Check: OFFICE-RELOCK-LATE-1, the late come-back case in cw24

**PASS WITH NOTES. It can go to Coder 3.** It tests the game's own rule: back in the light within the wait on the lost spot is the same lock.

Checked at `b56298f25` on `office/relock-late-1`: the 20 lines and the game code they test (`GazeRig.cs`). I ran no Unity. The numbers of the runs are the office's word: there is no page, and the logs are not in the repo.

1. **The "+10" check goes blind near the end of the wait.** Interest falls 2 a second while it does not see him. Back after 4.5 s or later it has fallen by 9 or more, so a wrong +10 stays inside the limit and reads green. At 3.95 s it catches it by only about 1 point. Comparing with the fallen value (interest at the loss minus 2 for each second) would close this. In today's code the +10 and the new count come from the same line, so the count check would still catch a real one.
2. **It can go red with nothing wrong.** He gets 1.3 s to walk back. If he ran further out, he is back after 5 s and the check fails, with no second try. Only seed 1 was run. A red here on another seed needs the log read first.
3. **The logs should be put in the repo** when Coder 3 takes it.

**Holds up:**
- The rule in the code: stepping back in during the wait locks without a new count and without the +10. Only a relock from the search adds them.
- The interest numbers fit: 59.6 to 51.7 in 3.95 s is the 2 a second in the settings.
- The false cases reach both checks, so 2 FAILED each is what the code should give.
- Test code only. The first relock commit is already on `survival/sleeper-1`, and this one merges there without a clash at `5db476ec6`.
