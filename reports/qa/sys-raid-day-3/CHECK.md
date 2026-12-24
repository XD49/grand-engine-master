# Check: SYS-RAID-DAY-3, the raid count with the ammo box

**Update at `96c28302b`: PASS.** The slots follow the stack of 6: twelve magazines take 2 slots. The page and the picture say what is open: if the box also stops at 6, he must come back to it.

**Late note, 25 Dec:** I passed this without the newest line of the park file (add 157). The Lead now reads the stack as 6 magazines in a slot, not 5, and a tap on an ammo case fills the pack up to 6. The slot counts on the page must follow. The rounds stay right.

**Update at `5bdbc4db5`: PASS.** The three lines are repaired on the page and in the picture. Both now say that the end of the cap is decided but not built, and that he fills up twice until then. SYS-RAID-DAY-2 says the same.

## Older check

**Update at `086b155ab` (no cap on magazines): PASS WITH NOTES.** The new sums are right. Three lines still speak from before the change.

Right: 128 + 450 - 230 = 348 rounds left. Ten magazines at 0.4 s take 4 s. With the 2 he brought that is 12 magazines, so 3 slots of 5. The page says that the fights were counted with 6 spare, and that 5 in a slot is a stand-in.

1. **Weak point 7 (line 16) now contradicts line 52.** Line 16: "He must fill up twice". Line 52: "he need not come back to the box". The 85 rounds in line 16 hold only if he takes 6 spare and leaves the rest.
2. **"The cap is gone" is decided, not built.** The build he played (`923aeb373`) still stops at 6 spare (`CrashWatchSettings.cs`). The page (line 29) and the sheet say it as if the game does it. Until magazines are in the pack, the old advice to fill up twice is the true one.
3. **The sheet puts "No cap on magazines" under the heading "The box in the raid he liked".** That raid had a cap of 12. "As many slots as he likes" is also too much, because the pack has 10 slots.

SYS-RAID-DAY-2 is right in the same commit: 1 + 5 magazines are all there are at the crash.

**For the Lead:** the open question about the player's own ammo box now weighs more. On the walls branch a new box costs 2 sticks and comes with 10 magazines. The cap was the only limit on what he carries away from it. Without the cap only sticks and pack slots limit him.

**Not proved:** no fight was counted again and nothing was run in Unity.

## Older check

**Update at `9fabc8a5a`: PASS.** All three notes are corrected on the page and the sheet, and the new rows are the ones I counted.

- **The new place for the box, beside the ice block, fits the numbers.** One fill covers the fight, and the second fill is where he waits for the last blast. By SYS-RAID-DAY-2 he has about 14 s from the ice off to the next wave. Taking the core took the bot 4 s, and a full fill takes about 2.4 s. It stays a pick; nobody has tried it.
- **The blast does not break the box.** The code kills or throws machines and opens ice on water (`SwarmSleeper.cs`, `Blast`). It does not touch the box.
- **I found no code on the play branch (`8ca10b18a`) that lets machines attack the box.** The swarm code names it only on a test panel. Read, not tried.

**PASS WITH NOTES.** The numbers are right. The page misses two things that matter for where the box goes and for how much ammo he can have.

Checked at `ebfe71991`: the page, the sheet, the script, the box code at `first-raid-fun-12-20` (`1ee9fd5a1`) and on the play branch (`8ca10b18a`). I ran `sums3.py` again: the output is the same, line for line. I did not run Unity.

1. **He can already build this box for 2 sticks, once the walls branch is in.** The build menu there has the ammo box (`GridBuild.cs`: `boxSticks` 2, and a new box comes with 10 magazines). `GridWorld.cs` on `coder4/walls-cw-1` puts that menu in the crash world, behind a switch that is off by default. I read this in the code; nobody has tested it there. Then ammo has no limit but sticks. The page does not say it, though it says that walls are allowed. I missed it too in my two walls checks.
2. **One fill before the fight is as good as standing by the box.** The page says the count takes him as standing by the box the whole fight, and its place for the box rests on that. I ran the same count with 315 rounds and no box, which is what he carries after one fill:

| Shots that hit | One fill, 315 rounds | Box all through (the page) |
|---|---|---|
| 15% | 47% | 51% |
| 20% | 93% | 93% |
| 25% | 100% | 100% |
| 25%, 1 s to the next machine | 80% | 80% |

   So the fight does not decide where the box stands. From 128 rounds, a fill takes about 2 s. He needs the box again only to leave with a full load.
3. **"100%" needs quick hands.** The short answer and the main table use 0.4 s to aim at the next machine. The page gives the 80% for 1 s, but not the 0.4 s behind the 100%.

**Your three questions:**
- **The box's numbers:** right. 10 magazines, 1.4 m (also in `Survival_SiegePlay.unity`), one magazine every 0.4 s. The play branch has the same three numbers.
- **6 spare, not 12:** the recorded decision is "Yes, ammo box at the sleeper", and it does not name the spares. So 6 is a fair base. 6 or 12 stays open.
- **The answer:** right as a count: 93% at 20%, 100% and 230 rounds at 25%, 80% with 1 s.

**For the Lead:**
- **Tension.** The page says that with the box, ammo gives none. The director named tension as part of the fun of that raid (`first-raid-verdict-12-20`: "I did feel the tension"), and also "ammo nearby". Whether the box takes too much away is for the director to feel.
- **The box in the build menu.** Should it stay there, full, for 2 sticks? No decision that I found covers the crash world.

**Not proved:** that a person hits one in four, the run home, the patrol, walls, and the place of the box. The page says all five.
