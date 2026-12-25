# Check: OFFICE-SWEEP-1, the bug sweep (the office), last two lines

**PASS.** Closed.

Checked at `35f0602d3`: the two changed lines, the only change since `c33173e00`. `DEB_Mid_Jam1` on seed 2 now reads "open", with back 1's first hold. Walk 2's first hold now says he moves away from his aim. Both match the trace.

Still open, and the page says so: the cause of the holds in walks 5, 7 and 13 on seed 1, and whether he fits at `DEB_Mid_Jam1` on seed 2.

## Older check

# Check: OFFICE-SWEEP-1, the bug sweep (the office), the changed lines

**PASS WITH NOTES.** All six notes are answered, but one new line goes further than its trace.

Checked at `c33173e00`: the changed lines of `README.md` against `traces-69ea87f19/cw42_walks_seed2.txt`. I did not reread the whole page. I ran no Unity.

1. **Seed 2: "no steered hold was there" is not shown.** The page now says nothing stands of "too narrow for him" at `DEB_Mid_Jam1`.
   - The first hold of back 1 is there: wreck (-21.2, -7.5), 0.00 m/s, touching both `DEB_Mid_Jam1` and `COL_BERM_Wedge_Mid_Front` (trace lines 71 and 72).
   - By the page's own rule the first hold of each walk is steered.
   - He started that walk from where walk 1 left him, so it does not prove a narrow place either. The honest word is "open", as the page says one section earlier.
2. **"The first hold of each walk was steered" needs a word on walk 2.** At that hold he moves at -0.59 along, which is away from his aim (trace line 115).

Holds up: the first holds of walks 1 and 2 were counted while he still moved, at 1.14 and 1.35 m/s, touching only the berm wedge.

Not checked: the fault in `Walk42` itself, in the code.

## Older check

# Check: OFFICE-SWEEP-1, the bug sweep (the office), second reading

**PASS WITH NOTES.** The seven old points are mended and the counts match the traces, but two causes on the page do not follow from its own logs (notes 1 and 2).

Checked at `ad1cbd5aa` on `office/sweep-1`: the whole `README.md`, and the traces named below. I ran no Unity. Newest park note: add 230.

1. **Section 7: only one of the four holds is shown to be the narrow gap.** The count of holds is right: 3 of 10 with the lath, 1 of 4 empty, 3 of 7 along the way rule's way.
   - Walk 10 is the gap. He asks toward south-south-east, the push test gives 0.00 to 0.17 of 0.60 m there, he touches both `COL_BERM_Wedge_Nose_Open` and `HULL_Nose`, and he is held three times.
   - Walks 5, 7 and 13 are not shown to be. He asks toward the west, west and south-west, and the push test at the same spot gives 0.60 of 0.60 m on those sides.
   - None of those three touches `HULL_Nose`. Walk 7 touches only the ground.
   - Half a second after the push test all three walk at 1.3 to 1.6 m/s again, away from the point they are aimed at.
   - So "3 of 7 along the way rule's way" is a count of stops, not of the gap. The one proved hold is in a straight-aimed walk. The cause of the other three is open, and the test's own steering is not ruled out.
   - "The nose gap is a stretch, not one spot" and the 2.4 m rest on those three.
   - The push test printed on the page is walk 10's only. The other three belong beside it.
   - The page's top line can stay: walk 10 and Coder 6's own measurement carry it.
   - Trace: `traces-69ea87f19/cw43_seed1_win2.txt`, lines 61 to 183.
2. **"So one group of 3 stands on a dead tree's spot" is contradicted by the log.** (The cw31 seed 1 part, FAIL 7.)
   - The lay after the Relay says "something stands there 2 (last: **dead tree**)". It refused that spot, so nothing had to be taken away later.
   - The first lay of the same run says "2 (last: **marker**)". It left out a different group.
   - So 70 is the usual world, and the faulty one is the first lay with 67. It lacks the group whose spot met the "marker".
   - The later section says "one of two ways" for the first lay, which is right. The third kind, "30 groups, last: dead tree", is missing there.
   - Trace: `traces-69ea87f19/cw31_cw19_seed1.txt`, lines 13, 17 and 26.
3. **None of the 14 walks on seed 1 arrived, and the page does not say it plainly.** Walks 1, 3, 9 and 11 were never held and still ran out of time.
4. **The night gate on seed 1 passed with one stick that the page leaves out.** On `69ea87f19` and on `044c93a59`: "02:22 he is STUCK on the way to the pile (3.6 m to go)". The log does not name the place.
5. **Some lines are out of date.**
   - "Every run was on 1f88dd04e": four builds are on the page now.
   - Bug 2: "Testing it there is on the list". It was tested, and the angle held.
   - Bug 1b: Coder 3's page at `16c32a84f` reports seed 2's night gate green on `819bd9abf`. The page should name the build its seed 2 bug was seen on.
6. **Two small numbers.**
   - cw34 stands 0.06 to 0.12 m from his place on the two newest builds, not 0.11 to 0.14.
   - Seed 2's walk 3 is held at (25.4, -131.7). The page gives two earlier sticks at (26.1 to 27.0, -131.3).

**Holds up:**
- Every gate result I compared with its trace: 70 traces, the last result line of each.
- Seed 13 without the maze: stuck 0 times, 445 m.
- Seed 2, walks 1 and 2 and back 1: held at the narrow place, 0.00 m/s again and again, touching both `DEB_Mid_Jam1` and `COL_BERM_Wedge_Mid_Front`.
- Seed 2 on `e355da9f3`: 58 sticks, helped 4 times.
- Seed 7: 240 then 225 in three runs, and 240 kept on `69ea87f19`. Frames in the rock 14, 0, 18 and 4.
- Three restarts: the memory, object and footprint numbers match both cw44 traces.
- No user names or home paths in the traces.

**Not proved:** why the first lay sometimes meets the "marker"; the page says so itself. Nothing here covers `819bd9abf`.

**For the Lead:** Coder 3's page says the exact nose spot is still not closed on `819bd9abf`, so the page's top line still fits the newest build.

## Older check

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
