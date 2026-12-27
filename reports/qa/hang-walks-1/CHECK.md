# Check: HANG-WALKS-1, twenty cw34 walks into the hull (the raider coder)

**PASS WITH NOTES. The result holds: 0 of 10 walks stuck with the climb mend, 6 of 10 without it.**

Checked at `b100144dc` (`survival/hang-walks-1`), 28 December, park read to add 513. I recounted all twenty outputs, read the gate's code and compared the two commits. I ran no Unity.

1. **"No sprinting" is wrong.** Weak point 2 says it. The gate holds Shift down until he is 1.5 m from his place (`CwProbeNight.cs`, the first walk). So these are walks with the sprint key held, and a plain walk was not run here.
2. **The runs were not in turns.** By the file times, all ten with the mend came first (12:50 to 13:11), then all ten without (13:14 to 13:36). The page does not say so. The sticks are at the known place, so I do not think this changes the result.
3. **"The count before was 5 of 9, windowed" has no source on the page.** I find it in add 487. Those nine walks came from three different builds, two of them with the sheet loader. So it is not the same test as the ten here.
4. **What "stuck" means is not on the page.** The gate counts it when he moves less than 0.3 m in 2.5 s. A shorter stop is not seen. The times speak against hidden stops: every walk that did not stick took 21 or 22 s.
5. **The outputs do not name their commit.** Only the file names say which build ran.

**Holds up**

- The recount: 0 of 10 and 6 of 10, once each. Five at (-21.2, -153.5), one at (-20.4, -153.1). `counts.txt` gives 0 exceptions in all twenty.
- The game code of `7651f2d35` and `108674581` differs only in `FreeClimber.cs` and `FreeClimberSlope.cs`. The gate code is the same.
- "About 1 time in 90" is right: I get 1 in 92.
- The count is the one check 7 judges. The page says that check 7 itself did not run.
- No two outputs are the same, so they are twenty separate runs.
- It agrees with join 17: 0 hangs in 20 walks with the mend.

**Not proved**

- Seeds other than 1, other ways in, a plain walk, a window run. The full climb gate on this commit is still owed by Coder 6.

