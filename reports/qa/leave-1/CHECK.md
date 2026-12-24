# Check: LEAVE-1, the machines that leave and his death in the raid

**PASS WITH NOTES.** The rule is built as SYS-WATCH-1 writes it, and the page is honest about its red runs. But two of its rules have never been tested, and in the crash world the machines will behave differently from the test.

Checked at `d0a910593` on `survival/env-1`: the page, all nine leaving runs, both death runs, both raid clock runs, the code and both gates. I ran no Unity.

1. **In the crash world, machines he looks at stay until they are 150 m away, also in thick fog.** The page says that they can vanish at about 45 m in fog. That comes from the siege field, where the camera draws only 45 to 46 m. The crash world sets the camera to 7,000 m (`CrashWatchSettings.cs` line 32, `CrashWatchRig.cs` line 527). The code asks what the camera draws, not what the fog hides.
2. **The 150 m rule has never been tested.** In all nine runs, the farthest machine that was taken away stood 119 m from him.
3. **"They stay up to 90 s, then leave" after his death is not tested.** The death gate watches for about 15 s after he dies, and the wait there is still 90 s. It proves that no wave comes, not that they go.
4. **The new test L8 does not test a meeting on the way home.** He is put on its birthplace while it is only 15 to 16 m away. That is already inside the 25 m, so it turns "after 0 s". L3 tests the same thing at 14 m. So the only proof for a meeting on the way is the trace of run 8.
5. **The last version of the leaving gate has run green once** (run 9). In that run no machine met him, so the new line that counts "met him" apart has not been used yet.
6. **Run 1 had five red lines, and the page names one.** The others: 13 machines taken away in his picture at 85 to 111 m, L3, L5 (no wall on the field) and L6. From run 2 on, the same distances count as "not in his picture", because the test now leaves out what the camera does not draw. The page does not name that change.
7. **Only walls hold them, not other buildings.** SYS-WATCH-1 says that at home they leave after 90 s "with nothing within 25 m", and speaks of buildings. In the code only wall pieces count (`GridWall`). A camp with a heater and a bench but no wall holds nobody. The page says "wall" and does not name the difference.
8. **With two players, two things go wrong.** While one lies dead, the machines take no notice of the other for 4.5 s. And "out of his picture" looks through one camera only. Co-op is planned, not built.

**Holds up:**

- Leaving: three of nine runs red, as the page says. Run 1 left 3 of 41, run 8 left 2, run 7 failed only the "nearer to home" line (27 of 28).
- Run 8's trace: two machines hunt him at 2 and 3 m, 36 and 40 m from their birthplace. The bot stood still.
- The page is right about "two of nine". The title of commit `3abb036f4` claims more than was proved, and the coder says so.
- Patrols stay, a running clock keeps them, the switch off keeps them, a wall 15 m away keeps 3 of 3.
- Death gate, second run: the clock ends once, does not start while he is down (4.4 s), and goes on with the next wave. In the first run he never died: that was the gate's fault.
- The raid clock gate is green twice. No exceptions in any run.
- The two lines for the eye fit Coder 3's file: `Blind(true)`, `LetGo` and `OnFreed` exist there. They have not been compiled together.

**For the Lead:**

- "A wall within 25 m holds them for ever" is the rule as written. It matters most at home: they stay as long as any wall stands and they cannot break it.
- Systems and the coder read "nothing within 25 m" differently (note 7). Somebody must say whether a heater or a bench counts.

**Not proved:** the 90 s wait, the crash world's land, walls he built himself, and the join with the eye.
