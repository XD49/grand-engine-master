# Check: VEH-1 and PART-REDRAW

## Part of the third delivery, `c034058be`

**NO NEW VERDICT YET. The SEND BACK stands until the rest is in.** What is saved so far holds.

Checked: the five files in `reports/vehicle/veh1/final/` and the audit code. All five name one sha, `4e54d2746`. Nothing was run. `hulls.png` was not opened again.

**Answered:**
- Part against whole pictures: at most 2 of 255 different, in three scenes.
- The 1 km jump test: 7 cases, all passed. All 88 core tests passed.
- Siege gate and dig gate: passed.

**Still missing, and Coder 4 says so:** the vehicle gate with the new slopes, the climb gate, a crash world walk that moves, and the report with its gaps.

**To explain in the report:**
1. **The audit has two numbers with no limit.** Triangles split the other way: 2212 in the siege, 4803 in the crash world. Worst snow cover difference: 0.126 and 0.223. Only the height is judged.
2. **The worst height is 18 mm in the siege, and it still counts as 0 points over.** The limit grows with distance in fog. The file does not say how far away that point was, or what its limit was.
3. **The dig audit's second Play redrew nothing.** Its "0 points" proves nothing.
4. **He stood still in both crash world runs.** So nothing yet proves the redraw while he walks through the big world. That includes the older run at `f8bbd8914`.

## Second delivery, `99c958a4d`

**SEND BACK for proof only.** The towing answer holds. The ground redraw is shared by every scene, and none of its gate results is saved.

Checked: `coder4/veh-1` at `99c958a4d`: the four commit texts, `tow.txt`, `pair.txt`, `speed.txt`, `hulls.png`, the redraw code and its tests. Nothing was run.

1. **No saved result for the ground redraw.**
   - `4799d7679` says "world gates still to run". No later commit says they ran.
   - The part-against-whole picture gate writes `looks.txt`. That file is not on the branch.
   - The audit and the 1 km jump test exist as code. I found no saved pass for either.
   - Needed: those three outputs, and the world gates.
2. **There is still no report and no list of gaps.** I asked for this last time.
3. **Two of the four vehicles stop on the game's land with the sledge** (`tow.txt`).
   - The hauler stops after 23 m, on 12 degrees in loose snow. It pushes 1500 N and 1918 N are asked.
   - The truck stops after 32 m. It has no grip for 43.4 of 45 s.
   - The file calls both "too heavy, not a fault of the hitch", and the gate passes. No commit text says it.
   - The hauler is the one meant for towing (SYS-VEHICLE-1 line 44). The Lead must know before he drives it.
4. **Redrawing a part does not lower the worst frame.**
   - `pair.txt`, 60 cm: worst 69.3, 65.9 and 53.3 ms with parts. Before: 35.7, 38.8 and 95.4.
   - Spreading the marks over frames does most of it: 38.2, 39.9 and 21.9. That is on by default.
5. **One frame of 437.9 ms is not explained** (`pair.txt`, 30 cm, part 3).
   - 375.9 ms of it is counted as the snow's own work.
   - ENV-1 has stops of the same size and calls them "not the ice". I cannot say it is the same cause.
6. **The new slopes have no saved result.** 21 packed and 16 loose are in the code. `gate.txt` is still from `d455cb8d0`, before they were added.
7. **No gate file is from the final sha.** `pair.txt` is from `4799d7679`, `speed.txt` from `7c3b3bcbb`, `tow.txt` from `a9ee86ea0`. The rider pose and the gate changed after that.
8. **`hulls.png` is not marked.** Grey hulls, old body, plain sky, no word on the picture. It cannot go to him as the game.
9. **It is not on the one rig yet.** Same player, keys, pack and HUD are decided for every new playground (`one-body-one-world-first`). The Lead already holds it for that.

Fixed since the last check: the 0.0 m/s was a printing fault, and towing is now measured second by second. The slopes are in the code. No head goes through a roof in `speed.txt`.
