# Check: OFFICE-SWEEP-1, bugs on seeds 2, 3, 7 and 13 (the office)

**SEND BACK for the page's top line and the missing logs.** The runs themselves look sound, and the maze find was right: the play branch has since taken the maze out.

Checked at `a6d649015` on `office/sweep-1`: `README.md`, `summary.txt`, and the code it names. I ran no Unity. Newest park note: add 223.

1. **"Nothing found would meet the director on seed 1" is wrong, not only too strong.** The maze did stand in his way on seed 1. `reports/sleeper1/hull_creep_old_route_seed1.txt` on `survival/sleeper-1` has the bot stuck at 18 points on the way to the hull, with a maze boulder at chest height at all 18.
   - cw34 passes on seed 1 in this build because the bot's route rule goes round the boulders.
   - So the title of bug 1, "not seed 1", and the sentence "the maze lies away from the hull" must change too. The maze is between the wake spot and the hull there.
2. **The logs are not in git.** The page lists `logs/`, but the commit holds only `README.md` and `summary.txt`. `.gitignore` line 7 drops every folder named `logs`. The stuck places, the boulder sizes, the crash angles and the maze lines are in neither the summary nor any other pushed file, so I could not check them. The stills the page speaks of are not there either.
3. **The maze explains only one of seed 2's two failures.** The page puts FAIL 2 and FAIL 4 on it. With the maze out, `cw34_seed2_maze_out.txt` on `survival/sleeper-1` passes check 2 but still fails check 4, helped 4 times. That is a second bug: no standing way from his place to the wood pile, cause unknown.
4. **The seed 7 angle is measured, but its cause is open, and the page's last line leaves out a known fact.** `OneRig.StartOver`, the call Alt+R makes, lays no new start in this world (`ONE-WORLD-1.md`, weak point 2). So today no key reaches this fault. The restart on death still to be built may reach it.
5. **"Known item 5" points at nothing.** The bug list ends at 4. It means check 5 of the walk gate, and it covers two different failures: F takes no piece (seeds 3 and 7), and the wood dropped short of the fire (seed 1).
6. **Two "read as the bot" lines are not proved.** These are the snags at the mid hull crate on seeds 3 and 7, and the F key on the thin tree. The page's own source calls the second "still open: bot aim or game". The office says a test of the crate is coming.
7. **The F key failure is listed for seed 13, and `summary.txt` has none there.** Both seed 13 walks fail check 3 only. The bot never left the crash, so it never reached the tree.

**Holds up:**
- The results table matches `summary.txt` for every gate and seed: 40 runs, second runs marked.
- `Free()` in `Expedition.cs` keeps boulders off the camp circle, the lying tree, water, steep ground and each other. Nothing there asks about the wreck. The page leaves out the last two.
- The new-start check in `CwProbeFix1.cs` compares places and counts, not the crash angle.
- cw26 sets the seed to 0 in its own scene.
- The commit adds two report files and changes no code.

**Not proved:** seeds other than 1, 2, 3, 7 and 13, and anything on `e355da9f3`, where the maze is out. Those reruns are coming.
