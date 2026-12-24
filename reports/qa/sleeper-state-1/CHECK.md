# Check: SLEEPER-STATE-1, what is missing for the first sleeper in one world

**PASS WITH NOTES.** The main finding is right: no sleeper is made in the crash world. But two pieces are missing from the list, and a large part of the merge already exists.

Checked at `a20c96944`: the page against the code of that branch, and against the branches it lists but did not read. I ran no Unity.

1. **The chase is missing from the list.** SYS-WATCH-1 section 2 gives the raid two parts: the assault, and a chase that starts "after the assault, or as soon as he leaves with the core". The code says it is not there: "The chase waves after the table, and machines that leave, are step 3: not here" (`RaidClock.cs`, line 8). Without it, nothing new comes after the ninth wave at 108 s, and nothing new is sent after him because he ran with the core.
2. **Machines that leave are missing too.** On "free" the living machines stay (`RaidClock.cs`, the comment on `End`). SYS-WATCH-1 line 196 lets machines at his home go after 90 s with nothing within 25 m. For a sleeper in the wild I found no rule. So piece 5 alone does not end the raid for him.
3. **Piece 15 leaves out that Coder 5 has already joined most of it.** ONE-1 sha 1 on `survival/one-1` joined the climb, the pack, siege-join (raid and walls) and the crash world at `463eeb4d2`. Its page is `reports/one1/ONE-1_sha1_red_lines.md`: 0 compile errors, and the crash probe of seed 1 passes. The list shows only "+16". What is left is this branch's work since then, 32 commits in the game code, against ONE-1.
4. **That join has a red line that matters here.** Siege gate line 5, the escape run: "He dies on the way out", red in 3 of 4 runs, and in 3 of 7 before the join. The list does not name it, and it is the walk the director would play.
5. **The two open questions for his "go" are not named.** The short answer counts on them. The table has more than two candidates: the new body (11), the cold in a night raid (14), and where he stands to fight.
6. **"No fellable tree within 90 m of the crash" does not block piece 3.** The sleeper stands about 400 m out, and it lays its own fire and log pile (`SwarmSleeper.cs`, lines 58 and 197). The real unknown is the fire role that is off, and the page names it.

**Holds up:**
- Sleepers are made only by the siege playground's tool, the swarm tool and the gates.
- No flashbang in the game code of this branch or of the 30 newest branches.
- All three switches are off on disk. All five branch counts are right.
- 9 waves, at most 40 alive.
- "About a minute" at midnight in the open: 0.9 to 1.1 minutes by Systems' cold rules.
- Pieces 1 to 7 and 15 add up to 20 to 31 hours, as the short answer says. The chase and the leaving are not in it.

**For the Lead:**
- The page proposes a first proof without walls, and says itself that this is "a different fight from the one he liked on 20 Dec". That choice is yours or the director's.
- Which branch is the base, ONE-1 or this one, changes pieces 8, 11 and 15.

**Not proved:** the hours are guesses, and nothing was run. The page says both.
