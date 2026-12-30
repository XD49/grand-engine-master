# GRID-PATH-1: what turned building grids do to the enemies

## For the director

- **Your 15-degree grids can work.** Enemies already cope with a wall at any angle. We tested one build turned 30 degrees: they climbed it and gnawed it like a straight one.
- Today's test building already lets each stone slab lie at any angle.
- **Small gaps between two builds are not a way in.** Every small machine treats a gap under 1 block as a closed wall. It gnaws there, or climbs if climbing is switched on.
- **You fit where they do not.** You need a gap of about 0.8 block. They need a bit more than 1 block.
- **They can bite you through a gap or a thin wall** if you stand close to it.
- **Wider gaps are a matter of luck.** Between 1 and 2.5 blocks they sometimes see the way in and sometimes not, depending on where the build stands. This is also true with straight grids, up to 2 blocks.
- **Three things need mending in enemy code before any of this is safe:**
  1. The charger often stops at your wall as if it were a rock, and the wall stays whole. This is wrong today, also with straight walls. We counted it: running north or south at a straight wall it broke a piece in 7 of 10 charges at 30 frames a second, in 2 of 10 at 60, and in none at 120. Running east or west it always broke the wall. A single post that it meets with its shoulder mostly survives.
  2. When a machine gnaws through the foot of a turned wall, too many pieces above fall with it.
  3. Solid foundations are new to them. As the code stands, a low foundation more than 4 blocks wide would stop them: they would neither climb it nor gnaw it.
- **Wind and fire do not care about the angle.** They notice a narrow gap only if the wind happens to blow straight through it.
- **My pick: free 15-degree grids.** Going down to 45 degrees saves almost no enemy work, because the same three things need mending.
- **Cost, as a guess:** about 3 days of enemy code for 15 degrees, 2.5 to 3 for 45 degrees, 1.5 to 2 for one world grid.

---

## For the coders

Text study only; no game file changed. Nothing was run in the game for it, except the charger count, added the same evening (`office/charger-walls-1`).

- **READ** = seen in the code. **WORKED OUT** = the code's rule computed outside the game (`gap_numbers.py`, here). **MEASURED** = an earlier run. **GUESSED** = my judgement.
- All lines are at trunk `db621ca97`, under `GrandEngine/Assets/_Survival`, unless marked **[P]** = the patrol's branch `a8dcfbfaa`.
- The patrol's branch carries an older swarm: same map, walls, gnawing and push rules (`Swarm/SwarmRig.cs` 224, 246, 362, 834, 898 [P]), but **no high climbing**.
- 1 block = 1 m (`Loop/Grid/GridBuild.cs:48`), one level = 1 m (`GridWall.cs:18`).

### Sizes beside the block

| Who | Real size | Gap it needs |
|---|---|---|
| Swarm, patrol, sleeper daughters | 1.05 long, 0.63 wide, 0.33 high (0.7 / 0.42 / 0.22 x 1.5: `SwarmRig.cs:58, 105`) | about 1.05: pushed 0.525 out of every wall (`:367`) |
| Charger | 2.0 wide, 1.3 high, 3.0 long (`SwarmBreaker.cs`, `bodyM`) | see point 1b |
| He | 0.35 radius (`Move/MoveSettings.cs:25`), 0.04 skin (`Core/Walker.cs:135`) | about 0.8 |

Pieces: post 0.5 x 0.5 x 1.0; plank arm 0.375 thick (`GridWall.cs:18`); floor 0.08 thick (`GridFloor.cs:14`).

### Who passes which gap between two builds

| Gap (blocks) | Swarm, patrol, daughters | Charger running north-south | Charger running east-west | He |
|---|---|---|---|---|
| 0 to 0.25 | Shut on their map, body does not fit; gnaw or climb | Smashes one piece, or crashes "on a rock" with the wall unhurt: the faster the frames, the more often (MEASURED) | Smashes a wall in front of its nose; a wall end or post met by its shoulder: "a rock", unhurt (MEASURED) | No |
| 0.25 to 0.5 | Same | Same | Same. Its **walk** (not its charge) can slip its whole body through | No |
| 0.5 to 1 | Same | Same | Same | From about 0.8 |
| 1 to 2.5 | Luck, see point 3; body fits from 1.05 | Fits only above 2 | As above | Yes |

The swarm column is READ and WORKED OUT, the charger columns are READ, and MEASURED where they say so, "body does not fit" just under 1.05 is GUESSED (the push works in steps, one may squeeze through). East-west and north-south mean the world's x and z axes.

### 1. How each kind moves

**a. Swarm.** READ. No nav mesh and no steering rays.
- One shared map of 1 m squares **along the world's axes**, 128 m wide, centred on the site (`SwarmRig.cs:27-28`), so it lines up with no build's grid.
- It finds the cheapest way over that map (`:262-331`). A step up of more than 0.9 m or down of more than 2.5 m is closed (`:29-30, 222`).
- Within 6 m of him it runs straight, if the map squares between are open (`:502, 904-909`).
- A wall square costs 25 extra squares: it goes round if that is shorter, else it gnaws (`:32, 223`).
- Walls up to 1.5 m are climbed over in 1 s (`:35-37`). High climbing is behind `enemy.climb_high`, OFF.

**b. Charger.** READ. A straight line at him, no map.
- Walks 2.2 m/s, winds up within 20 m, charges at 12 m/s on a locked line for up to 34 m, stunned 2.5 s after a crash.
- One charge breaks one piece, whatever its strength (`SwarmBreaker.cs:206-213`). The angle of the wall does not matter to that.
- **Fault:** the wall test widens each piece by 1 m along world x but by only 0.1 m along world z (`:391`). So its width counts only when it runs north-south, and its reach ahead only when it runs east-west. **Corrected 30 Dec:** the first version of this page said north-south was fine. It is not: there the first test reaches 0.1 m past the wall and the second one 0.25 m ahead of the nose, so the second often wins, more often the shorter the frame's step.
- **Fault:** what the first test misses is met by a second, angle-correct test (`:271-281`). That one knows `SwarmWallCell` (the swarm playground's wall) but not `GridWall`, so a real building piece there counts as "a rock": it crashes and the wall takes nothing. MEASURED, 10 charges each at 30 / 60 / 120 frames a second, charges that broke a piece: straight wall north-south 7 / 2 / 0, east-west 10 / 10 / 10; wall turned 30 degrees north-south 9 / 9 / 9, east-west 10 / 10 / 10; one post met by the shoulder north-south 5 / 3 / 0, east-west 0 / 0 / 0.
- While walking it asks only the first test (`:183-184`), and its move has no collision (`:379`). So east-west it can walk with its shoulders through a wall end.

**c. Sleeper daughters.** READ. The same machines on the same map (`SwarmSleeper.cs:330-334`), plus chargers (`:335-339`). `CrashWatchSleepers.cs` only places the sleepers. The sleeper's own block is tested in its own axes, so it is angle-safe (`:134-138`).

**d. Patrol.** READ [P]. The same swarm machines.
- It gives them small goals round a circle (`CrashWatchPatrolSearch.cs:69-91`), checked with the map plus one ray. A blocked goal is left to the shared map (`:85, 90`).
- Its wreck and rock tests ask the real shapes, so they are angle-safe (`CrashWatchPatrol.cs:367-372, 537-545`).

### 2. Grid cells or colliders?

READ. Neither directly: they read a list of wall pieces (`Core/IBreakCell.cs`), which each piece joins by itself.
- For the **map**, each piece gives its box **along the world's axes** (`GridWall.cs:43-53`). Every map square that box touches becomes wall (`SwarmRig.cs:232-243`).
- For the **push**, the real turned collider is used (`:371-383`). Angle-safe.
- For **high climbing**, rays on real faces are used (`SwarmClimb.cs:77-92`). Angle-safe.
- Nothing in the enemy code reads a build's own cells or its angle.

A turned piece has a bigger world box, so walls look fatter on the map:

| Turned | World box of a straight piece (real: 1.00 x 0.38) |
|---|---|
| 0 | 1.00 x 0.38 |
| 15 | 1.06 x 0.62 |
| 30 | 1.05 x 0.82 |
| 45 | 0.97 x 0.97 |

### 3. Wedge gaps

WORKED OUT, 1,500 random placings for each number: how often the map shows a way through a gap.

| Gap | All on one grid line | Second build 15 off | 30 off | 45 off |
|---|---|---|---|---|
| under 1.0 | 0 % | 0 % | 0 % | 0 % |
| 1.05 | 5 % | 2 % | 1 % | 1 % |
| 1.25 | 24 % | 10 % | 10 % | 11 % |
| 1.5 | 51 % | 26 % | 27 % | 27 % |
| 2.0 | 100 % | 73 % | 75 % | 76 % |
| 2.5 | 100 % | 97 % | 96 % | 99 % |

- "All on one grid line" means both walls lie along the world's axes, but not lined up with the swarm's squares.
- I also tried 90 off. That number also counts ways round the corner's ends, so I leave it out.
- **Seen as open but too narrow:** practically never. The map needs 1.0, the body 1.05.
- **Seen as shut but wide enough:** often, up to about 2.5. They then gnaw beside an open gap.

**Does a machine in a wedge gnaw, climb or stand?**
- It gnaws. It looks 0.9 m ahead and gnaws the piece the map keeps for that square, if that is within 1.4 m (`SwarmRig.cs:249-259`). READ.
- That piece is out of reach at under 0.1 % of the places along a wall's foot, wedge or not, one storey high. WORKED OUT. There it slides on, or stands until others push it. So a wedge is **no trap by itself**.
- **Wide low blocks are the trap.** A top up to 1.5 m with no floor piece on it counts as "climb over" and is never gnawed (`:245, 253`). The climb needs open ground within 4 m on the far side (`:840-853`), else it is refused. More than about 4 m of such squares: no climb, no gnaw. READ; how it looks in play is GUESSED.
- The bite does not ask for a wall in between, except wreck steel in the crash scene (`SwarmLife.cs:344-358`; `CrashWatchPatrol.cs:396-405` [P]). It starts within 1.35 m and lands up to about 1.7 m.
- The patrol sees him through any gap its one ray passes (`CrashWatchOwnJob.cs:100-107` [P]).

**The patrol's "stands over 10 s": not this cause.** The building grid is in four scenes only (GridPlay, IcePlay, SiegePlay, Playground), not in the crash scene where those runs were made. READ.

**One more fault with turned walls.** When a piece is gnawed through, all that "rests on it" falls (`SwarmLife.cs:493-509`), decided by overlap of the world boxes. In a straight wall that is the one piece above. In a wall turned 15 to 45, the boxes of the neighbours overlap too: 1 piece at the foot, then 3, then 5 above it. A second build close by can be pulled down the same way. READ and worked out by hand, not seen in a run.

### 4. Climbing, the overhang and stacks

Only with `enemy.climb_high` ON.
- MEASURED (`reports/office/climb-grid-1`): at 3 m and 6 m walls, square and turned 30, all climbers got over (5 of 5, 6 of 6, 6 of 6, 7 of 7).
- The overhang rule asks rays along the wall's own face, so it turns with the wall (`SwarmFace.cs:28-41`). MEASURED: two floor pieces out stops them, square and turned; one piece out does not.
- **Wedge between two walls:** a climber needs a face 0.8 m wide and 0.6 m of foot room, so it does not climb inside a narrow wedge. It uses another side, or gnaws. READ.
- **A neighbour's floor over the wedge** also counts as an overhang, because the rays meet anything solid. So a second build can shut a side of the first. READ.
- **Whole-block step with a stair block:** a stair counts as a 1 m wall; they climb over it and do not walk it (`GridBuild.cs:40-42`). A 1-high wall on a 1-block foundation is 2 m to them: too high for the short climb. READ.
- **Machines on machines** (`pileOn`, OFF): a pile leans in only 4 world directions (`SwarmRig.cs:717-745`), so at a wall turned 45 it stands askew. READ; the look is GUESSED.
- **Solid foundations:** they must join the list of wall pieces, or be handed over as solid (`SwarmGround.cs:116-133`). If neither is done, the machines do not know them and walk through. READ.

### 5. Who assumes the world's axes?

| Code | World axes? | What a turned grid costs |
|---|---|---|
| Swarm map, walls | **Yes** (`SwarmRig.cs:232-243`) | Fat walls, gap luck |
| Falling pieces | **Yes** (`SwarmLife.cs:502`) | Too many fall |
| Charger | **Yes** (`SwarmBreaker.cs:391`) | Wrong already with square walls |
| Machine piles | **Yes** (OFF) | Askew piles |
| Wind on him and on the fire | No: 5 rays upwind, 20 degrees apart, at two heights, against real colliders (`Snow/SnowRig.cs:324-355`) | Nothing |
| Drifting snow | Grid walls are **not in it at all**; only the snow wall and the lean-to are (`SetWall`: `SnowRig.cs:285`, `BuildRig.cs:198`) | Nothing new: snow drifts through builds at any angle |
| Roof over the ground (`fire.roof`, OFF) | Squares of 1 m along the world, one ray up from each middle (`GridWoodSnow.cs:154-173`) | A turned roof's dry edge is stepped, up to about half a block off |
| Roof over fire and stored wood (same switch) | Same with 0.25 m squares (`:92-99`) | Hardly any |
| The placeholder drying board | Yes, a world box (`Fire/WoodFire.cs:257-259`) | Not part of the grid |
| Old post wall (OFF) | Yes, fixed 0.5 m world cells (`Camp/PostWall.cs:61`) | Would never line up with a turned build |
| His own aim and snapping | No, the slab's own axes (`GridBuild.cs:246-259, 630`) | On ground two slabs share, the slab with the **nearer middle** takes the piece (`:628`), not the wall he looks at |
| Pieces of two builds inside each other | Not checked (`GridBuild.cs:301-325`) | Possible today |

**Is a wedge a hole for the wind?** READ. Only if one of the 5 rays goes through it. Each such ray costs up to one fifth of the shelter: mostly one ray, two or three if he or the fire stands within about 1 m of the gap. The rays next to the middle one stand 0.7 m apart at 2 m, 1.5 m at 4 m, so a narrow gap mostly falls between them. As the wind turns, that loss can come and go. Fire and body use the same rule at different heights.

### 6. Recommendation

**Pick: free 15-degree grids.** All days are guesses, for enemy code with its tests.

| Work | 15 degrees | 45 degrees | One world grid |
|---|---|---|---|
| Charger: own axes, knows `GridWall` | 0.5 to 1 | 0.5 to 1 | 0.5 to 1 |
| Foundations: known to the map, wide low ones | 1 | 1 | 1 |
| Falling pieces by the real shape | 0.5 | 0.5 | 0 |
| Map squares by the real shape, not the world box | 0.5 | 0.5 | 0 |
| Extra tests at turned walls | 0.5 | 0.25 | 0 |
| **Total** | **about 3** | **2.5 to 3** | **1.5 to 2** |

Why not 45: at 45 the world box is fattest, and every fault above is there too.

**What would make free angles safe.** Options, not a design:
- **Nothing for gaps under 1 block.** The machines treat them as shut already.
- **A filler piece** that closes the wedge between two builds. It also closes it for the wind, for his own escape and for the bite.
- **A placing rule** instead: a second build either touches, or leaves 2.5 blocks or more, or lines up by the toggle. Then no gap is a matter of luck.
- Marking map squares by the real shape makes the luck smaller, not zero: the squares stay 1 m. Half-metre squares would help more, at about 4 times the map work (GUESSED, not measured).

### Points only a run can settle

| Question | Test |
|---|---|
| Does anyone stand for ever in a wedge? | `SwarmClimbGrid`: two rings turned 15, 30, 45 apart, gaps 0.25 to 2.5; count machines that neither move, gnaw nor climb for 10 s |
| The wide low foundation | Same scene: a solid 6 x 6 block, 1 high, he stands on it |
| Charger | DONE, see point 1b: `SwarmChargeGrid` on `office/charger-walls-1` |
| Too many falling pieces | Gnaw one foot piece of a 3-high wall, square and turned 15, 30, 45; count what falls |
