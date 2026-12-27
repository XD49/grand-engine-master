# WATER-1, step 1: what the game knows about water, and the plan

**Since this page was written:** the Lead cut the work in two. Step A (he swims, never walks under water) is built: see [STEP-A.md](STEP-A.md). Step B is all the rest below. The numbers come from `reports/systems/sys-water-1/`. For step A the core and the rifle stay as they are, so the question below waits for step B. Step B is built too: see [STEP-B.md](STEP-B.md). The question below was built as A.

Read at 3c907c0f7. Everything here is **read from the code, not run**, except where a run is named.
No number here is tuned. Stand-ins are marked and wait for SYS-WATER-1.

## Weak points first

1. **The game has no flow.** No direction and no speed exist anywhere. It has to be made (step 3).
2. **Breaking ice is not in the game's world.** `IceField` (cracks, holes, pulling himself out) sits only in the test scene Survival_IcePlay. It is written for that pad's one water level. In the one world the ice never breaks today.
3. **Everything stands on the bed.** The ground answers "surface" with the bed under open water. He, machines, breakers, logs and items all ask that one question, so all of them walk or lie on the bottom.
4. **Each kind of body is moved by its own code.** There is no shared place to push "a body". Step 3 needs one small hook in each of five systems, some of them other coders'.
5. **Logs and items are not free physics bodies while they rest.** A log at rest is held still by the wood rules. Floating has to wake it.
6. **I have not counted how deep the rivers are.** The settings say 0.6 m at the reference size, and more downstream. If most are under the waist, "takes him off his feet" will be rare. Step 2 counts it on seeds 1 to 3.

7. **The core is not in his hands.** It goes into the pack as an item (`CrashWatchSleepers`, `GiveCore`). So "he lets go of the core" has to mean that it leaves the pack. See the question below.

## One question for the Lead

He starts to swim with a core in the pack. What happens to it?
- **A: the core leaves the pack and floats, and the current takes it.** This follows the director's words. He can lose a raid's prize by stepping off a bank.
- **B: he is stopped at the swim depth with a line that says why.** Nothing is lost by accident, but it is a wall in the water.

I build A unless told otherwise, with the core lying on the water where he can see it and take it back.

## What the game knows now

| Question | Answer today | Where |
|---|---|---|
| Depth at a point | Yes. Level minus ground, eased between 4 grid points. Zero where the ice carries (5 cm or more). | `GroundData.WaterDepth` |
| Water level at a point | Yes, per grid point near him, and from the land generator anywhere. | `GroundData.WaterAt`, `TerrainGen.WaterLevel` |
| Where ice is | Yes, thickness per point: 30 cm in the middle of still water, a quarter of that at the shore, 15 cm on rivers, open at mouths and on steep or fast stretches. | `ValleyMap.WaterLevelM`, `GroundData.IceAt` |
| Ice he broke | The ground can store it per point and the save carries it. Nothing in the one world writes it. | `GroundData.ChangeIce`, `OneSave` |
| Flow direction | Not offered, but it is there: each river line runs downstream point by point, with its own direction. | `ValleyMap.rTan` |
| Flow speed | Not there. The parts for it are: slope, width, depth and drained area at each line point. | `rSlope`, `rHalf`, `rWet` |
| Lakes and ponds | Still water: no line, so no flow. | `waters` |

## What happens to a body in water today

| Body | Today |
|---|---|
| He, speed | Free to 0.15 m deep, then slower down to x0.35 at 0.8 m. Never slower than that, however deep. No sprint. |
| He, depth | No limit. He walks the bed under 2.8 m (retest-5, run). |
| He, wet and cold | Soaks at 0.5 a second, fully from 1.2 m deep. Fully wet feels 15 deg colder. Dries in about 11 minutes, faster by a fire. |
| He, underwater banks | The slope rule reads the bed, so a steep bed stops him. That is the hang on the lake's west bank (retest-5, run). |
| He, shooting | Nothing stops it. The gun already refuses while `MoveAct.Busy`. |
| Small machines | Walk the bed. Water closes their path only in the ice scene. |
| Breaker | Wades slowly from 0.2 m, on the bed. |
| Logs, sticks | Lie on the bed. |
| Items, clothes boxes | Lie where they were put. |

## The plan

**Step 2a, one place for the numbers.** New `Core/WaterSettings`: every water number with a live panel row, ready for the balance sheet. The five wade and wet numbers stay where they are until Systems' table says to move them.

**Step 2b, swimming.** Touches `Walker` and `MoveBody`.
- The walker can already be held up with no floor under him (`riding`, made for loose snow). Swimming uses the same hold, at the water's level less his float depth.
- Wading gets slower all the way to the swim depth. Deeper than that he floats, with a gap between "in" and "out" so he does not flicker.
- While he swims the slope rules, prints, snow packing, jump, dive and sprint are off.
- Stamina drains. At zero he goes under and loses health through the same health and death path as the cold.
- Wet goes to full.
- The gun refuses through its own "busy" answer, with its own words.
- Held wood and a dragged log are let go at the moment he floats. The core leaves the pack (question above).
- Pose: a stand-in (the body tilted forward) with one named state that Coder 5's clips can take over.

**Step 2c, getting out.** A shelving bank needs nothing: he touches the bed and wades. For a steep bank or an ice edge the ice scene's "push toward it for a moment" rule moves out of `IceField` into the walker's side, with the water's level at that point instead of the pad's one level.

**Step 2d, ice that breaks in the one world.** Moves `IceField` off its test pad. This is the largest single piece of step 2, because it also touches the ice picture and assumes the pad's fixed grid, while the world's grid slides with him. It comes after 2b and 2c pass, so swimming does not wait for it.

**Step 3a, the flow.** Touches `ValleyMap` (reading only) and `TerrainGen`. A new question, `Flow(x, z)`, gives direction and speed. Direction comes from the nearest line. Speed comes from slope and depth by one rule, falling to none at the banks, in lakes and past the river's mouth. **The rule and its numbers are Systems'.** The land itself does not change.

**Step 3b, the current on bodies,** one at a time, each with its own check:

| Body | What it touches |
|---|---|
| He | `MoveBody`: a drag while wading, off his feet past the waist, carried while swimming |
| Logs and sticks | `WoodBodies`: they float, wake and drift, and settle again on a bank |
| Loot and items | the item rig: drifts and stops at a bank |
| Small machines | `SwarmRig`: carried off, then dead in the water; their paths keep out of deep water |
| Breaker | `SwarmBreaker`: too heavy to carry, wades as now |
| Dead bodies | only those that lie loose; the frozen dead stay where they are |

Far bodies stop moving when he is away. How far is a number.

## The checks

- A swim gate: he walks and swims across the lake's south tip at (23, 36 to 52) on seed 1. His head is never under while he has stamina.
- He gets out on a shelving bank, on the west bank where he hung, and over an ice edge.
- He lets go of a log and of a core. The gun refuses.
- Each body in step 3b, put in a river, ends downstream.
- Loop, legs and edge gates before and after, on the same seeds.

## What I need from others

- **Systems:** float and swim depths, swim speed, stamina drain, health loss, the flow rule, and who weighs what in the current.
- **Coder 5:** clips for swimming, treading water, going under, and climbing out over an edge.
- **The raider coder and Coder 3:** a word before I touch `SwarmRig` and `SwarmBreaker` in step 3b.
