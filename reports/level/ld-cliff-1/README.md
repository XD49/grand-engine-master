# LD-CLIFF-1: cliff lines, so that climbing is needed

Level Designer, 24 Dec 2026. A proposal. Nothing here is built.

**The answer:** one closed cliff line, about 25 m high, round the lowest eighth of the land. It starts 109-187 m from the crash. On foot he must find a gate. With bare hands he can go up at chosen places. With climbing gear he goes up anywhere.

Pictures: `cliff_still_seed1.png`, `cliff_ways.png`, then `cliff_seed1.png`, `cliff_seed2.png`, `cliff_seed3.png`.

## Faults first

1. **At this first line, climbing gear gives little more than bare hands.** It saves 5 minutes or more on only 9 / 13 / 2% of the land above. Gear earns its place at a second line, higher up (see below).
2. **Climbing is needed for time, not to get there at all.** By the older rule one way on foot always stays open. So 99-100% of the land above can still be walked to.
3. **Height alone rewards him with nothing.** From the cliff edge he sees 4-7% of the land within 2 km. From below it is 6-10%. So we must place the reward.
4. **Little flat ground lies above:** 0.5 / 0.5 / 1.2 km² within 2 km. A second base up there has few good sites.
5. **Some walks become very long:** 50, 62 and 73 minutes to the example places on the maps. That is a wall for anyone who misses the hand way. The hand ways must be seen from far.
6. **A cliff top may be too safe.** Machines climb walls up to 1.5 m. They cannot follow him up, and he can shoot down. Systems should judge it.
7. **Seed 2 is weaker than the others.** Its three gates are all 9-12 minutes away, so climbing saves less there.
8. **Two numbers in my LD-GEN-2 were wrong.** He climbs at about 0.84 m a second, not 0.25. A fall costs 10 health at 2 m and 10 more for each metre after, so 8 m costs 70. I said shelves 8 m apart. It must be 6.

## Where the first line sits

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Height over the crash | 38 m | 89 m | 41 m |
| **Nearest point to the crash** | **109 m** | **187 m** | **161 m** |
| Land below it, his first land | 3.1 km² | 3.1 km² | 3.1 km² |
| Length of the line | 15 km | 15 km | 15 km |
| Cliff height, middle value | 25 m | 26 m | 24 m |
| First sleeper is below the line | yes | yes | yes |
| Gates on foot, minutes from the crash | 7, 25, 29 | 9, 11, 12 | 7, 14, 17 |
| Hand ways, whole line / within 1.5 km | 17 / 10 | 15 / 6 | 19 / 9 |

**Why an eighth:** the director wants eight heat steps of equal area. This is the edge of the first one. So cold and cliff change at the same place, and every seed gives the same amount of first land.

## What it closes off

Land above the line, within 2 km of the crash:

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Typical walk there today, no cliff | 20 min | 22 min | 24 min |
| **With the cliff, on foot only** | **43 min** | **27 min** | **41 min** |
| **With the cliff, bare hands** | **21 min** | **24 min** | **23 min** |
| With the cliff, climbing gear | 20 min | 21 min | 22 min |
| Bare hands save 5 minutes or more on | 78% | 37% | 91% |

So he loses almost nothing if he climbs, and 5 to 22 minutes if he does not.

## The two ways up

| | Bare hands | Climbing gear |
|---|---|---|
| Where | One place each 450 m of line, none within 250 m of the crash | Anywhere on the line |
| Steepness | Faces of 57° (his limit is 60°) | Walls of 75° |
| Shelves | Each 6 m of height, 3 m deep | Each 6 m of height, 2 m deep |
| Stamina | About 25 of 100 for the whole way | 35-47 of 100 for each 6 m wall |
| Time for 25 m | About 40 s | About 55 s with rests |
| A fall to the shelf below | About half his health | About half his health |
| In a blizzard | Not worked out | 49-89 of 100 per wall, if cold and wind are switched on at x1.25 to x1.5. At x2 he falls |

**How he finds a hand way:** the snowy shelves show as white steps in the dark rock, as in the still. No sign, no marker.

## What height gives him

These are my proposals, except the first.

1. **The next heat step.** Decided: the next material sits higher and colder. At the game's 0.06° for each metre, the edge is about 2-5° colder than the crash.
2. **Light things above the hand ways, heavy things near the gates.** A core or a clothing find goes where he climbs. Coal and metal go where a sled can pass.
   - **The very first coal lies below the first line.** He must reach it on foot, pulling the sledge, because the motor sled comes only after the second base (Systems' proposal, SYS-DEMAND-1).
   - There is room for it on all three seeds: 0.2 / 0.7 / 0.6 km² of ground, 400-1500 m of walking from the crash, never steeper than 16°. The 16° is my guess for the sledge.
   - **Seed 2 needs care.** None of that ground is at the foot of the new cliff. If coal must sit in a rock face, seed 2 needs a small face of its own.
3. **A base with only three doors.** Machines that cannot climb must come through a gate.
4. **A price: the Watcher.** It sees 85 / 76 / 76% of the land above the line, and 74 / 82 / 62% below. The new cliff also hides 4-8 points more of the land below, so home gets a little safer.

## The second line, where gear counts

At the edge of the second eighth, 105 / 152 / 105 m over the crash. It has no hand ways, only gates and gear.

| Above the second line | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Typical walk, no gear | 28 min | 33 min | 43 min |
| Typical walk, with gear | 21 min | 22 min | 23 min |
| Gear saves 5 minutes or more on | 60% | 74% | 81% |

This was worked out with the second line alone. Both lines together were not run.

## The rule for a coder

1. Find the height with one eighth of the land below it. Let it wander 24 m up and down with a noise from the seed, so it is no drawn ring.
2. Lift everything above that line by 18 m. With the slope already there, this makes the 25 m cliff. Water still runs downhill.
3. Remove islands smaller than 1.5 hectares on both sides.
4. Pick three gates, on ground of 22° or less, at least 700 m on foot from the crash and 900 m apart. There, spread the 18 m over about 150 m, as a ramp.
5. Pick the hand ways from the hash, 450 m apart and 250 m from any gate.
6. Cut the shelves in the fine ground (0.5 m), not in the 9.8 m net.

**Order:** land, cliff lines, Watcher's place, roads, sleeper, cover rocks. So the rocks of LD-ROCK-1 must be placed after this, and their numbers will change.

**Cost, all my guesses:** 1 day for the line and the lift, 1 day for gates and hand ways, 2 days to make the fine rock look natural, 1 day for frozen waterfalls. **5 days.** LD-GEN-2 said 4.

## What is not verified

- **Nothing was run in the game.** No one has climbed this cliff.
- **The times** use my walking speed for slopes, not the snow depth, cold or load. The walks cross lakes as if the ice holds.
- **The still** is seed 1's real land with my cliff on it, rendered in Blender (Eevee, white day, fog). It is grey shapes, not the game's rock. The way in it has faces of about 50° (1% over 60°). A fifth of the steep rock beside it is under 60°, so he might get up there by hand too. The real one must be checked.
- **Frozen waterfalls:** 10 / 12 / 8 streams fall over the line. Ice cannot be climbed, so each is a small closed gap.
- **Raids and the sled:** I did not test whether machines find the gates. Sleds must use them too.
- **The minutes for seeds 4 and up,** and for the 8 km map.

## For the director

1. **Should the first cliff stand this near, 109-187 m from the crash?** My pick: yes. He sees "up" from the first minute.
2. **May a walk round take 40 minutes or more, if a hand way is near?** My pick: yes, if the white steps can be seen from far. If not, I add a fourth gate.
3. **Should the second line refuse bare hands completely?** My pick: yes. Then climbing gear is a big moment.

Scripts: `tools/level/ld_gen2/cliff.py` (the rule), `cliff_more.py`, `cliff_coal.py` (coal on foot), `cliff_draw.py`, `cliff_patch.py`, `cliff_still.py`, `cliff_still_label.py`.
