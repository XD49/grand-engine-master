# Check: SYS-SMOKE-1 third version, an indoor fire needs a way out for its smoke

**PASS.** All seven notes are mended. Two small lines are left. They need no new check.

Checked 26 Dec 2026: `d1154fad0`, the page, the picture and `smoke.py` (run again). Park read to add 429.

1. **Two logs in the back room can be smoky without a storm** (lines 134 and 162). The page says that with the slit two logs are clean except in a storm. That holds on level ground. If the closed end lies uphill, smoke is at his face from about 12 degrees of lean at 2 m behind the wall, and from about 4 degrees at the far end, in calm air. The hull may lean up to 28. Question 7 should say "in a storm, or when the hull leans".
2. **Weak point 3 is still written for a slit that does not count** (line 10). At twice the smoke the back room with thin wood is smoky only then. With the slit it holds 3.8 times, as the page's own table says.

Holds up:
- The two numbers that differ from mine are right, and mine were a little too high: 1.3 for the lean-to and 1.6 for the back room.
- The slit table, the torn gap table and the 51 kW come out of the script.
- The lean numbers for thin wood are right: 4 degrees without the slit. With it, never at 2 m, and about 13 degrees at the far end.
- The page says that the slit counting is a pick, names its weak side, and says the 10 cm line is its own.
- The first night must be run again after any change to the model. That is now on the page.

Not proved: nothing was run in Unity. The seed 1 place is my fit. The fire's side on the other seeds is unknown.

---

## Older check

### Check: SYS-SMOKE-1 second version, an indoor fire needs a way out for its smoke

**PASS WITH NOTES.** All ten points of the first check are answered, and the numbers follow from the script. Notes 1 to 4 should be mended before the director reads it.

Checked 26 Dec 2026: `ef77b33ad`, the page, the picture and `smoke.py` (run again, and with my own cases). The hull was measured again in Blender. Park read to add 429.

1. **On seed 1 the fire most likely lies in the back room** (line 109). A probe of 25 Dec measured the room round his hull place (`reports/anim/hull-cam-1/facts31fix1_seed1.txt` line 2, play branch). It meets the rack twice on one side, at 1.1 and 0.9 m, and the bunk on the other. Both stand only behind the inner wall. My best fit puts him about 1 m and the fire about 2 m behind it. An older probe of 22 Dec fits a fire about 1 m in front of the wall (`facts13_seed1.txt`), so the place has moved. The page's own reason, the line to the pile, does not settle it.
2. **The inner wall does not reach the roof in the model today** (line 101). It ends at 3.9 m and the roof is at 4.0 m. That leaves a slit about 12 cm high and 2.6 m wide. My first check missed this too. If the slit counts, the page's own formula gives, in the back room:

| Fire | Slit shut (page) | Slit open |
|---|---|---|
| 12 kW, calm / storm | 1.9 / 1.7 m | 3.3 / 3.0 m |
| 45 kW, calm / storm | 1.6 / 1.2 m | 2.0 / 1.6 m |

   So the page must say whether the slit counts. In Valheim a gap that small would not.
3. **Question 7 gives the wrong reason** (line 142). It asks for the gap "so the first night stays free of smoke". By the page's own table, thin wood on level ground is already clean there. The gap is needed for logs, and for a hull that leans. The gap itself works in the script: 1.4 m wide and up to the roof gives 3.3 m with thin wood and 3.0 m with two logs. In a storm it is 3.1 and 2.6 m.
4. **The tuned number is firm only for the 3 m room** (lines 11 and 90). How much more smoke each case takes before it reaches his face:

| Case | Holds up to |
|---|---|
| 3 m room, one hole, two logs | 2.1 times |
| Back room, thin wood, storm | 1.7 times |
| 3 m room, one hole, four logs | 1.6 times |
| Lean-to, two logs | 1.4 times |
| 2 m hut, one hole, two logs | 1.1 times |

   The page gives "about twice" for the first and says that four logs and the back room fail at twice. It does not say that the low hut has almost nothing to spare. That hut turns smoky at about 51 kW.
5. **"If its closed end lies uphill" needs a number** (line 115). A fire 2 m behind the wall loses the 14 cm at a lean of about 4 degrees. The hull may lean up to 28. On seed 1 the log gives 23 cm of height difference under the fire and his place, but not which way it falls.
6. **What the gap does to wind and warmth is not said** (line 117). His shelter and the flame's shelter in the hull are measured from the real walls. A new hole could change them, and "hull and fed fire survives the first night" is decided. This needs one run after any model change.
7. **Sleeping beside a smoky fire is left out.** The page reports that Valheim's smoke can kill a sleeper. Its own rule takes 1 health a second after 10 s, so 100 health lasts under two minutes. It does not say if he wakes.

Holds up:
- Every number in the tables and in the picture comes out of `smoke.py`.
- The fire sizes match the logs I read. The page says openly that the smoke number is tuned.
- Balls or a layer, health loss, embers and snow through the hole are now questions, and part 2 says that nothing in it is decided.
- The Valheim facts are mended: death, beams, sideways shafts, 64 m.

Not proved: nothing was run in Unity. The place in note 1 is my fit, not a printed position. The fire's side on the other seeds is still open. "By reading the code, today's pieces can make the raised cap" was not tried by anyone.

---

## Older check

### Check: SYS-SMOKE-1, an indoor fire needs a way out for its smoke

**SEND BACK.** Two conclusions do not hold on the game's own numbers: "one roof hole is clean" and "the hull needs no change".

Checked 26 Dec 2026: `7c8108a87`, the page, the picture and `smoke.py` (run again). Park read to add 429. The four web pages were read by a subagent of mine. The hull was measured in Blender.

1. **The fires on the page are far smaller than a log fire in the game** (lines 69-76). The page calls 4 kW a small home fire and 10 kW a big one. In Coder 2's burns (`949976110`, wood x3) two logs give 40 to 46 kW from half a minute to a minute and a half after dusk. Four logs behind walls give about 57 to 62 kW. Only the hull's thin wreck wood is near the page's numbers: 12 kW at most in the walk I read.
2. **At log fire size the page's own script turns the result round.** Room 4 x 4 x 3 m, door shut:

| Fire | 1 hole | 2 holes | 3 holes | 4 holes |
|---|---|---|---|---|
| 40 kW | to the floor, at his face after 10 s | hangs at 1.2 m, face after 23 s | clean, 2.2 m | clean, 2.6 m |
| 60 kW | to the floor, 6 s | to the floor, 8 s | hangs at 1.2 m, 15 s | clean, 2.0 m |

   With an open 2 m doorway and no hole, 40 kW is at his face after 7 s. So "one roof hole: clean" (line 74) is not true for a fire of two logs. The director would answer questions 1, 2 and 5 on the wrong picture.
3. **The hull has an inner wall that the hull's answer leaves out** (lines 89 and 93). In `CrashSite_v05.fbx` a bulkhead stands about 4.5 m in from the mouth. Its doorway is 1.4 m wide and its top is 2.1 m above the floor. The 6 m behind it are a room with a low door, not an open end.
4. **Behind that wall the first night does get smoke.** I put about 20 m2, 3.5 m high and that doorway into the page's script. At 8 kW, the hull fire's size at the start of the walk, smoke hangs at 1.6 m and reaches his face after 97 s. In a storm it hangs at 1.3 m, after 64 s. At 12 kW it is 1.4 m, and 1.0 m in a storm. So "the hull needs no change" and "the first night does not get harder" (line 90) are shown only for a fire in front of the bulkhead. I did not find which side the fire lies on for each seed. The code picks the best sheltered level spot he can walk to.
5. **"Not found: whether smoke can kill him" is wrong** (line 35). Source [3] says smoke can kill a sleeping player. Source [4] says an unvented fire will kill you. Neither explains how. This bears on question 1. The other half is right: no page says that wind moves the smoke.
6. **The biggest choice is not among the questions.** The director said smoke must vent "in valheim" and earlier "just like valheim". The page picks a layer in a room and drops Valheim's balls (lines 33 and 108). It says so openly, but the six questions never ask him.
7. **Three rules are written as set but are also open questions.** Line 45 says snow through the hole "follows from the roof rule already decided", and question 4 asks it. Line 53 states that the flame sinks to embers, and question 2 asks it. Line 49 states the health loss, and question 1 asks it. The embers rule also makes an indoor fire less dependable, so it needs his yes.
8. **The page says a lean-to is a step up, but its own script shows it smoky with a bigger fire** (line 83). At 20 kW the 3 x 2 x 2 m lean-to hangs at 1.4 m and is at his face after 2 s. The page does not say so.
9. **Small source slips.** Source [1] does not say that the balls bump into roofs and walls as such; it says that beams can block them and that gaps under 1 m do not vent. It speaks of horizontal shafts, not "bent" ones. It also says that smoke is only made while a player is within 64 m, which the page leaves out.
10. **Hull size, small.** Inside it is 11 m long, 4.0 m wide and 3.8 m high for the first half, where the page has 3.7 m. It then narrows to about 1 m wide at the tip. The script uses 10 m, the page 11 m. This changes nothing by itself.

Holds up:
- Every number in the page's tables comes out of `smoke.py` as written.
- The model file measured is the one the play branch uses (same content, named `CrashSite_v02.fbx` there).
- The hull can lean up to 28 degrees. The two slope distances, 8 m and 3.5 m, are right for 4 kW.
- The build grid has no door piece.
- The other Valheim facts match their sources: size, speed, 60 s, 100 balls, 2 health a tick, 4 s, the 1 m gap, 70 % cover, the raised cap.
- "Camping at base never raises attention" is decided (memory `attention-follows-progress`).
- Weak points come first, and the picture says that nothing in it is from the game.

Not checked: ROOF-1's "kept 0.5 s", whether today's pieces can really make the raised cap, the fire's place in the hull on each seed, and wood at its old burn rate.
