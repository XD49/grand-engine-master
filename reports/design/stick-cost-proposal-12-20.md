# Stick stacks and build costs: Lead's proposal (20 Dec)

Asked by the director: manage the stick stack and the build cost "so we can build a lot of cool things".

## Today (Coder 2's facts)
| Thing | Value | Where |
|---|---|---|
| Sticks per slot, siege scene | 10 | `LoopSettings.stackStick` |
| Sticks per slot, one world | 50 | `LoopSettings.stackStickBuild` |
| Slots | 10 bar + 20 pack | `LoopSettings` |
| Wall piece | 3 sticks | `GridBuild.wallSticks` |
| Floor unit | 2 sticks | `GridBuild.floorSticks` |
| Stair | 3 sticks | STAIR-1 |
| Ammo box | 2 sticks | `GridBuild.boxSticks` |
| Start pack (playground) | 60 + 20 loose | `GridBuild` |

What that buys: a 2x2 tower two high with a floor and a step = 37 sticks. A 6x6 floor on 4 poles = 96 sticks, more than the start pack.

## Proposal
1. **One stack size everywhere: 50.** The siege uses 10 only because the wood rules are off there. Same rule as the speeds: the siege takes the one world's value.
2. **Costs by size of the piece, cheap enough to build big:**

| Piece | Now | Proposed | Why |
|---|---|---|---|
| Wall piece | 3 | 2 | The piece you place most |
| Floor unit | 2 | 1 | A floor is many units; 36 for a 6x6 |
| Stair | 3 | 2 | Same as a wall piece |
| Ammo box | 2 | 2 | Unchanged |

3. **Start pack unchanged** (60 + 20 loose).

What that buys: the 2x2 tower with floor and step = 23 sticks. The 6x6 on 4 poles = 52 sticks, inside the start pack. One full slot of sticks = 25 wall pieces or 50 floor units.

## What this does not settle
- **How fast sticks come in from the world.** I do not have the number of sticks per tree or per minute of gathering. Cheap pieces plus fast gathering would make walls free; that is a balance call after you play it.
- **Repair cost** of a gnawed piece: today a new piece at full price. Left as is.
- **Take-back** returns the full cost today, so building is never a loss. Left as is.

All four costs and the stack size are sliders or settings; nothing here needs new code beyond changing the numbers.
