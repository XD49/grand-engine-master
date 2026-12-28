# Check: VEH-1, the points left open, `ebca7d513`

**PASS WITH NOTES.** The main open point is answered: VEH-1 did not bring the freeze.

Checked: the report and the new rows in `final/audit.txt` and `final/walk.txt`. I ran nothing.

1. **He freezes about as often before VEH-1 as after it.** Before (`14ab78a70`): 4 of 16 walks came short. After: 3 of 16, both ways together. The cause is still unknown, and it may be a real fault in the game.
2. **The long walk is proved by one run of two.** One went 377 m with no height past the limit. The other stopped after 9 m.
3. **57 folded squares are past the limit on that walk.** The worst is 76.1 mm off, 121.4 m from him, where 13.1 mm is allowed. Before, the worst was 44.8 mm. Not fixed, and the report says so.
4. **The rows I missed are saved now:** vehicle, climb, both sieges and the ground he stands on. They match the report.

For the Lead: may the new redraw go into every scene with these folded squares, or must they be fixed first? The hauler that stops with its sledge is still without a decision.

---

## Older check: VEH-1 and PART-REDRAW

## Last part of the third delivery, `19b8e1c69`

**PASS WITH NOTES. The SEND BACK is lifted.** The proof I asked for is saved, and the report starts with its gaps. One thing is still open before every scene gets the new ground redraw (note 1).

Checked: the report, all eight files in `reports/vehicle/veh1/final/`, the audit's new code, `hulls.png` and `hauler_towing_30cm.png`. Nothing was run.

1. **Nothing shows if VEH-1 itself made him freeze with W held.**
   - "The old way" in the report is a switch (`GROUND_OLD=1`) inside the new code. It is not the game from before VEH-1.
   - He freezes both ways, so the switch cannot answer it.
   - Needed: the same walks on the commit before VEH-1 (`14ab78a70`). The report does not name this gap.
   - The failing siege is older. On `97ec2849f` and `219e5ff20`, before VEH-1, it passed 2 of 4 runs each, and the bot died at the same 35 m (`reports/raid-fix-1/GATES.md`). The report could say so.
2. **48 folded squares are past the limit in the crash world** (`walk.txt`). The worst is 44.8 mm off, 20.4 m from him, where 13.1 mm is allowed. The report says it openly. That the old way does the same is read from the code, not measured.
3. **The audited walk is the shortest useful one: 62 m.** The walks of 326 and 377 m ran without the audit. So the long walk through the big world is not proved.
4. **Three claims have no saved file.**
   - The audit rows for the vehicle (821762 pieces) and climb (328397). `audit.txt` still says they "follow".
   - Passed or failed for the two sieges with the audit. The report says 1 of 5 with parts; `walk.txt` shows 1 of 3.
   - "At most 20 mm off the snow data", 1728 points.
5. **The hauler stops with the sledge after 23 m, and it is the one meant for towing.** The truck stops after 24 m. The vehicle gate still says passed. The report puts this first and asks for a decision.
6. **The truck does not get up 15 degrees in loose snow without the sledge** (12 m of 29).
7. **Four long stops of 273 to 493 ms are not explained.** One came with no snow marks at all. All frame times are from a busy PC, so there is no clean frame time yet.

Answered since the last check:
- Cover and folded squares now have a limit that grows with distance. The far heights are inside theirs: 27.29 mm at 73.6 m, 40.1 mm allowed.
- He walks. No height is past the limit.
- dig3's second Play is called no proof.
- The slopes of 21 packed and 16 loose are saved, for all four vehicles, in both Plays.
- The 8 climb faults are word for word the ones of `c48cb579a`. I compared the two files.
- The pictures now say PLACEHOLDER.
- `8970db18d` changes audit code only. I read the difference.

For the Lead:
- The hauler: more push and grip, a lighter sledge, or leave it. Nobody has chosen.
- The siege gate is no safe yes or no for anybody. It passed 1 of 3 saved runs each way, and 2 of 4 before VEH-1.
- It is not on the one rig yet, as before.

Not proved: how any vehicle feels. No person has driven one.

## Part of the third delivery, `c034058be`

**(Older.) NO NEW VERDICT YET. The SEND BACK stands until the rest is in.** What is saved so far holds.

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
