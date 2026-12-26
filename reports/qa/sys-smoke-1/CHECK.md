# Check: SYS-SMOKE-1, an indoor fire needs a way out for its smoke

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
