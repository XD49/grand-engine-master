# Check: GATES-1, why four scene gates fail on 14ab78a70

**PASS WITH NOTES.** The page is a fair diagnosis and says what it does not know. Its "run" rows have no saved proof yet, and two swarm questions it leaves open are partly answered elsewhere.

Checked at `abb098420` on `survival/watch-beam-1`: the page, `gates.txt`, every commit it names, and the fog code. I ran no Unity.

1. **No "run" row can be checked.** The FAIL lines of the old commits are only on Coder 2's laptop. Please save them as one file: commit, gate, line. The fog distances and the drift times belong in it too.
2. **The rifle line (Swarm check 2) does come and go.** Coder 4 ran the gate twice on the same `14ab78a70`: it passed once and failed once (`reports/vehicle/veh2/1_ENGINE_HEAT.md` on `coder4/veh-1`). Those runs have no saved text either.
3. **Swarm check 5 already has a corrected check.** `3e588dec8` on `survival/one-1` changes it, in test code only: the machines now climb a wall, so nobody gnaws it. ONE-1's list calls line 5 fixed. The page does not name this.
4. **The fog fault is narrower than the page says.** `SnowIntensity.cs` line 169 sets the fog only where no weather sim is live. The page does not say which scenes that is, or whether the world he plays has the fault.
5. **One of the catch lines is another fault.** At bearing -110 the tree is never taken: "F on the tree's end takes it to drag" fails. That is a grab, not a fire that does not catch. The page counts it under "catch 0 of 3".
6. **"The director's decision" for the cobbles is only relayed.** The commit says "director 12-17, via the Lead" for the whole wood change, and the cobble numbers stand under "Lead order".

Holds up:
- All 29 commits I looked up are in the history of `14ab78a70`, with the dates and jobs given.
- The line counts add up: 8, 11, 2, and the Loop lines in `gates.txt`.
- The commit texts say what the "read" rows claim: 3.5 cm, 8.1 cm, 3.9 and 4.1 cm, 22 of 33 cm, catches 1 to 2 of 3.
- The first pass of the stick line and the PERF-1 commits lie where the page puts them.

**WATCH-BEAM-1, my note 3 is closed:** the Swarm gate on the old code is in `gates.txt`, and check 5 fails there with the same line. My notes 1, 2, 4 and 5 stay open.

For the Lead: the page's three proposals (old Loop checks, clear-sky fog, climb lines to Coders 6 and 5) wait for your word.
