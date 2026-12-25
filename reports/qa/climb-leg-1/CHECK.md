# Check: CLIMB-LEG-1, the notes mended

**PASS.** All notes are answered, and the new logs say what the page says.

Checked at `d0dfb8810` (`claude/coder6-freeclimb-0f9443`): both pages and the twelve logs, now in git under `reports/climb/runs`. Only one remark in the code changed, no gate was run again. I ran no Unity. Newest park note: add 222.

- **Standing still:** run 2 has it (p11, 45 degrees, 0.17 m up, still held at the end), with the same fix as now. The page's own run does not. So it comes and goes, and the cause is not found. **This is a real open fault.**
- **The ledges with the fix off:** compared line by line with the fix on. 18 the same, two differ by 4 cm or less, one panel refused before, the wheel -0.63 m before and -1.96 m now.
- **The slope part:** red with the fix off (1 line), passed with it on. That red line is not one of the lines in the two red full runs.
- **The counter has no log.** The page now says it rests on Coder 6's word. So the two red gate runs are still not proved to be chance.
- **A machine on the kept ledge is not noticed:** the page and the remark say so.

**Correction to my check below:** the room check does not have to come into the play branch by itself. The jump's catch it belongs to (`7dc823476`) is not in `survival/sleeper-1` at all. Both come together or not at all.

## Older check

# Check: CLIMB-LEG-1, "the leg keep shooting up when climb" (Coder 6)

**PASS WITH NOTES.** The kick is found, it has a cause in the code, and the same slopes show it with the fix off and not with the fix on. Two claims on the page have no log.

Checked at `b4fe8e99c` (`claude/coder6-freeclimb-0f9443`) and `430eaab07` (`survival/hud-sleeper-1`): both pages, the code, the crash world log, the climb gate logs, both before and after strips. I ran no Unity. Newest park note: add 222.

1. **The logs are not in git.** The page and the message name `reports/climb/logs/`. That folder is ignored (`.gitignore` line 7, `**/[Ll]ogs/`), so the commit has none of them. I read them in Coder 6's own work folder; for anybody else the links are dead.
2. **Weak point 2 is not in the log it stands beside.** The page says that on 1 of 24 slopes he takes hold and stays, 0.17 m up. In `crash_world_run.txt` all 24 climbs with the fix on go up 2.01 m or more and end off the wall. So this fault comes from another run, with no log. Either say which run, or take the count apart: seen in some runs, not in this one.
3. **The ledge comparison has no log for "before".** "18 of 22 go up the same height", the panel that was refused, and the wheel's "-0.63 m" need a run with the fix off. The log has the 22 ledges once, with the fix on.
4. **A machine on the kept ledge is still not seen.** The new room check skips what he walks through, and he walks through all the swarm's boxes (`SwarmRig.cs:1059`). So it works for a block, as tested, and not for a machine. The code's own remark says "a machine or a new block". The page says a real machine is not tested; it should say it is not noticed.
5. **The counter in run 2 is not in the run 2 log.** The page uses it to call the two red runs chance. "The slope part alone also went red once with the fix off" has no log either. So "chance" is Coder 6's word. In both red runs the top of the 45 degree rock failed.

**Holds up:**
- With the fix off 5 climbs held, all 5 with a toe over his hips, the highest +0.60 m. With it on 24 held, none over, the highest -0.32 m.
- The strips show it: a leg behind his back at 2.7 and 2.9 s before, not after.
- The cause: the climb's rays skipped only his own parts. The hold's capsule and the gun boxes are neither, and physics lets him through both.
- 31 of 101 steep places held; the walker's false speed is there with the fix on too.
- ANIM-2: the red lines are the same in all three logs, word for word.
- The block test: up 0 of 20 promised ledges with the block.
- My four older notes: 1 is mended for blocks (note 4 above), 2 waits for the logs to be in git, 3 and 4 are done.

**For the Lead:**
- **Climbing these slopes bare-handed is already decided.** The director, 22 Dec: "we should be able to climb to 60 degree from the start and gear make it higher" (memory `free-climb-by-gear`). All 24 are 39 to 56 degrees. So the fix brings the game to the rule; it is not a new rule.
- **Take `430eaab07`, not `b4fe8e99c`, into the play branch.** The first joins `survival/sleeper-1` without a clash. The second has the room check as well, but clashes in one file (`GE.Survival.Hud.Editor.asmdef`).
- `430eaab07` was tested on the play build of `e8fe272f2`, before the 20:00 start and the newer merges.

**Not proved:** that this is the very kick the director saw (the page says so), and how it feels in his hand.
