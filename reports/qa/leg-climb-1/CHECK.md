# Check: LEG-CLIMB-1, no hold when he walks down a bank (Coder 6)

**PASS WITH NOTES as a mend for after the first play. The counts match the logs, and the mend stops the odd climb on the bank by the crash. On steeper banks it swaps the climb for a long slide, with a body jump and sometimes lost health.**

Checked at `a71ef0722`, 27 December, park read to add 547. I read the page, the change, the bank logs and the gate lines, and opened all four sheets. I ran no Unity. It is merged into nothing. It merges into today's play branch without a clash.

**The three questions**

1. **Holds before and after: they match.** Seed 1: 11 of 20 before, 0 after. Seed 2: 14 of 18 before, 2 after, both at Coder 4's place going up. Crash bank: 3 of 3 before, 0 of 3 after, with the rifle too.
2. **Gear on: nothing changes, by reading.** Both new tests stop at once when he has the gear. The edge gate's gear line on seed 1 is the same, 3 of 6. No other gear run was made.
3. **Is the cost fair for the first play?** That is the Lead's call, and it is already made: "BANK-PORT-1 goes in AFTER the first play" (add 334). This is that mend on the new base. Nothing in these logs speaks against that ruling.

**Faults**

1. **CORRECTED 27 December: Space at the top of a slope did not get worse. My first wording was wrong.** I wrote that it "got worse": 2 jumps of 6 presses before, 9 of 12 after. The edge gate wants a jump at every press (`HudEdge.cs:42`), and the director decided "Space at an edge jumps" (climb-play-verdict-12-22). So 9 of 12 is nearer to right, and the line is still red. It is a change he will feel. The cause I named stands: `AtSlope` asks `Under`, and `Under` now says no when the key points down. Coder 6 found the error, and their page now gives both counts.
2. **The slide is long, and the page gives one example.** On seed 2 he now ends 5.8 to 10.3 m down on six of the nine ways, where he was 2.4 to 4.5 m down before. The old test stopped a held walk after 3.5 s, so part of this is the test. While he slides holding W he can no longer catch the bank with bare hands (log: "no catch: he goes down it on his feet").
3. **The body jump reads 38 to 42 cm in the logs, not 30.** 30 cm is the limit in `MixBody.cs`. His own fall in that frame comes on top. It is there in 2 of 20 walks on seed 1, and in 9 of 18 on seed 2 against 2 before.
4. **Sheet 2 does not show the walk down the bank.** It has six stills, about 0.2 s, on nearly flat snow. The log proves the walk; the picture does not.

**What holds**

- Sheet 1 shows the odd climb: he turns round, goes on hands and feet, then stands up.
- On the bank by the crash the mended walk has no body jump and no lost health.
- Legs gate passed on seeds 1, 2 and 3.

**Not proved**

- That the odd climb is what the director saw. The page says so.
- Lost health on the play branch, so "it can hurt him" has no "before".
- The whole climb gate with the mend.
- The long river walks. Coder 6 sends them later.
- The edge gate on seeds 2 and 3: it found no place to test.

**For the Lead**

- When this joins, the body jump in `MixBody.cs` needs an owner first. It is not Coder 6's file.
