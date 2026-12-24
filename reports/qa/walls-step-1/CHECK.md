# Check: WALLS-STEP-1, the floor step of at most 0.3 m

**PASS WITH NOTES.** The step is capped and he crosses the floor with W only, where I could see the runs. The 20 degree gate is red, and the page says so first.

Checked at `e69c0f701` on `coder4/walls-cw-patrol`: the page, the code change, all three pictures, and the logs still on Coder 4's disk. I did not run Unity.

1. **The lost shelter has a clear likely cause in the code.** The page says the cause is not proven.
   - His body's lower shelter ray starts 0.5 m over his feet (`Snow/SnowTestSettings.cs:109`, `Snow/SnowRig.cs:314`).
   - The wall top stands 0.49 m over his ground with the cap, and 0.52 m without it. The ray passes just over the first and hits the second.
   - A fire's rays start at 0.25 m. In the same run the fire keeps its 0.59 while his body gets 0.00.
   - So the cap takes 3 cm, and those 3 cm take all his shelter at that spot. This makes cold less dependable there: seed 3, 20 degrees, 1 m above the box, wind up the slope.
2. **Half of the "now" runs cannot be checked any more.** Later runs with the cap off wrote over their logs.
   - Seen with the cap on: seed 3 at 20 degrees downhill, seed 3 at 10 uphill, seed 1 at 10 downhill. Their numbers match the page.
   - Not seen: seed 3 at 20 uphill, seed 3 at 10 downhill, seed 1 at 20 uphill. For the two on seed 3 the picture shows him at the far end.
   - Also not seen: "fails in all 3 of the last runs" (one seen), the two earlier runs that held, seed 1's 0.59, and "2 of 16 refused" (1 of 16 without the cap is seen).
   - The page names no log and quotes no gate line.
3. **"Crosses the whole floor" is a little more than the test asks.** A walk counts as done 0.5 m before the middle of the last floor, which is that floor's edge. On 20 degrees downhill he was still 0.33 m above the last floor when the walk ended, so that last step down is not shown.
4. **The question about 0.60 m walls is answered by an older rule.** Machines climb any wall up to 1.5 m (`SwarmRig.cs:35`, `climbWallM`; "Left loose for now" in DECISIONS). By that rule they can climb the 0.81 m wall as well as the 0.60 m one.
5. **The page leaves out the attack, though the gate ran it.** With the cap, 16 machines came to the box in all three runs I saw, and nobody bit him through a whole box. The first bite came at 21 s (seed 3, 20 degrees downhill), 16 s (seed 3, 10 uphill) and 26 s (seed 1, 10 downhill). Without the cap the older page has 23, 22 and 23 s. One run each, so the differences prove nothing.
6. **The slits are on the page only as something he sees through.** Whether wind or shots pass through them is not tested, and the page does not say so.

Holds up:
- The biggest step is 0.30 m in the capped runs, for walls and floors, over 40 floor joints.
- "Before" numbers match the logs of three runs with the cap off: 1.41, 0.41 and 1.46 m.
- `WallsWorldTwice`, `FloorGate` and `StairGate` passed with 0 errors.
- The cap and the hidden ramps work only on real land. Old scenes keep their rule.
- The pictures match the page, and what is forced is written on them.

For the Lead:
- The 20 degree gate stays red. Should finding 1 be repaired before this is merged? My pick is yes, since it touches the cold.

Not proved: the six cases with the crash patrol on, night, a floor laid by hand, and what the page lists as not tested.
