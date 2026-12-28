# Check: LEAVE-1, the machines that leave and his death in the raid (second read)

**PASS WITH NOTES.** Six of my eight notes are answered. The new runs say what the page says. Three small things are missing on the page.

Checked at `b8d614c4f` on `survival/env-1`: the page, the code change, leaving runs 10 to 14, death runs 3 and 4, and the last raid clock run. I ran no Unity.

1. **The fix for two players does nothing yet in the game.** The new line reads the list `SwarmLife.Players`. In this branch only a gate puts anybody in that list (`SwarmGateTwoPlays.cs` line 124). The rule reads right, and it knows only the host's own death. The page says that no test has two players. It does not say that the list is empty in play.
2. **"All five were taken away within 25 s" of his death is partly the test's doing.** At 25 s the test turns his view away, and the last machine went in that same second. How long they stay while he looks at them after his death is not measured.
3. **L8 and L9 are set up by hand, and the page does not say how.** The test gives the machine a new home. For both tests it switches the scene's look off and holds the camera at 500 m. So L9 proves the 150 m rule, not that the crash world's camera behaves so.
4. **Meeting him on the way home is common.** It happened in runs 8, 10, 12 and 13, to 2, 2, 3 and 5 machines. The bot stood 80 m from the sleeper each time.

**Holds up:**
- L9: taken away at 150.0 m in runs 13 and 14, from 110 m on, with 0 frames out of his picture.
- L8: he waits 45 m off. It walks 10 s, turns on him at 24 m, and is 12 m from him 6 s later. The same in both runs.
- Run 13: 36 of 41 taken away and 5 hunt him. Run 14: 41 of 41. No kills counted, none left over.
- Runs 10 to 12: red in L8 and L9 only, and run 11 also at 6 of 7 nearer to home. In run 11 the log shows the camera at 46 m, which fits the cause on the page.
- Death gate, run 4: 5 were there, he is up after 4.5 s, the first leaves 8.0 s after his death. Run 3 was red because it counted too late, as the page says.
- The raid clock gate is green again.

**Closed:** my notes 1, 2, 4, 5, 6 and the code part of 8.

**Still open:** the 90 s wait (tested with 8 s), and the crash world's land.

**For the Lead, asked before:** do only walls hold the machines at home, or any building? The code counts walls only.

---

## Older check: LEAVE-1, the machines that leave and his death in the raid (first read)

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
