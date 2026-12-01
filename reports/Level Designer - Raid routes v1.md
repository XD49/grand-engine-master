# Level Designer: raid routes in the world (v1, proposal)

> **Superseded 2026-12-02:** the director picked **R3 Smoke fronts**. See `Level Designer - Raid routes v2 (R3 smoke fronts).md`.

Level Designer, 2026-12-02. Work list #39. Built on L2 (`Level Designer - Ore rings and map size.md`) and S2 (`Level Designer - Start area v1.md`). Both are still waiting for the director, so if they change, this changes too.
**Pictures:**
- `reports/board/img/Level Designer - raid routes options.png`: R1, R2 and R3 side by side.
- `reports/board/img/Level Designer - raid routes R2 moments.png`: R2 at about 10 min, 50 min and 1 h 47.

**Who owns what:** I own where raids come from, the ground they cross, and where walls and break-ins make sense. Systems owns when a raid comes and how big it is (the Director, Noise, points, group gaps). Code is the Coder's.

## What's already locked, and what this has to serve
- **Round 7 (sys-first-raid):** "not so telling… felt like natural stuff happening". Raids come as groups at random gaps, from **1–2 directions, from where the nests are**, and **1 group in 4 comes in 30–60° off the main line**. The only tell is in the world: a rumble, a shriek, dust. Words like "wave" and "raid" are never in player text.
- **The base can be destroyed, Factorio-style,** and rebuilding costs the full price.
  - Siphons go for ore, then drill buffers, then drills.
  - Knockers walk a straight line to the engine.
  - Hunters go for you.
- **Wall v3:** a 4 m wall. A group picks **the first wall tile on the line from its spawn to its target** and chews that one tile, so the first hole opens in about 10–15 s.
- **Loop v3:**
  - first thieves at 8–12 min;
  - the first nest at about 50 min, "at the edge of the side";
  - the big raid at about 1 h 47, from **two directions**;
  - the next side's breach at about 2 h 15. **The player chooses** which side opens.
- **Walk-in clash** (Systems' note 7): Systems' first-attack timing assumes 20–30 s of walk-in. On L2, spawning 10 m past ring 2 gives only about 10 s.

## The three options

| | **R1 Open edge** (today, made bigger) | **R2 Old roads** ★ | **R3 Smoke fronts** |
|---|---|---|---|
| Where they come from | anywhere on the spawn arc | the far end of **3 old roads** per open side, at the map edge | 2 wide fog "fronts" at the edge. Each surge, a front shifts sideways |
| The route | a straight line to the target | **along the road** to the forecourt gate, then off to the target | a broad fan, 30–40 m wide, from the front to the targets |
| Where break-ins happen | anywhere along the wall | **at the gates**, where a road meets the wall line | anywhere across the front's width |
| What the player learns | nothing to plan for; Factorio-like (biters path straight) | **"they come up the roads"**: you wall the gates thick and keep outposts off the roads | "they come from the smoke", a Helldivers-style swarm, hard to wall |
| Reads as natural? | ~ random spots, no reason | **✓ the roads are why they come that way** | ✓ looks natural, but the shift feels like a game rule |
| Walk-in (L2) | ~10 s from the arc | **~15 s** from the road end (enough: Systems agreed, no timer added) | ~14 s |
| Cost (Coder) | none (today's code) | a small one: a few waypoints per group + a flush road decal | a medium one: the moving front + fan spread + fog visuals |
| Risk | walls feel pointless, every tile is equal | raids get predictable if nothing varies: the off-line groups (1 in 4) and the nest's road keep it moving | the wall becomes paper: the chew-tile rule gives one hole per group, and a wide front makes many |

### My pick: R2, Old roads
- **It turns "from where the nests are" into something you can see.** The roads are the Ancients' roads that led to the engine, so raiders walking them looks like habit, not a spawn point. The lore fits the engine worship; the name is the GM's (draft: "the old roads").
- **The wall gets a job.** The S2 foundation's gaps are where the roads came in, so the break-ins happen at the gates. "Wall the gates thick" is a plan the player makes without being told. With wall v3's chew-tile rule, the line from road end to target crosses the wall at its gate.
- **Outposts become a choice:** one patch per road sits right beside it (exposed), and the rest sit at least 10 m away.
- **It settles the walk-in clash.** Spawning at the road end at the map edge gives about 15 s. Systems agreed (2026-12-02) that this is enough to run 60 m back; no extra tell time. A tell-lead knob comes later only if playtests need it.
- **It's the cheapest of the readable options:** waypoints and a decal, no new AI.

## R2 rules (for the test map, Milestone 1 = the south side)
1. **Roads:**
   - each open side has **3 old roads** (S, SE, SW on the south side);
   - they're **flush decals 4 m wide**, like ore: you can build on them and nothing blocks;
   - each runs from a forecourt gate out to the map edge, with 3–4 gentle bends;
   - the last 40 m before each gate is straight, so you can see down it from the forecourt and the Pulpit.
2. **Spawns:**
   - groups appear at a road's end, inside the Cold Smoke at the map edge;
   - each raid uses **1 road**, or **2 roads** for the big raids (Loop v3's two directions);
   - while a nest stands, its road is weighted ×2;
   - **1 group in 4** (`group_offline_share`, Systems) comes cross-country instead, from 30–60° off that road. That keeps it from becoming a script.
3. **Following:** Siphons follow the road until **their target is closer than 20 m off the road** (`road_leave_m`), then they go straight to it. Without a closer target, they go to the gate.
4. **Hunters skip the roads:** they spawn with their group, then flank toward you (as First raid fight).
5. **Knockers** walk the straight line from the road end to the engine. Because the roads point at the engine, they stay close to the road and **break the wall at or next to the gate**.
6. **Nests** (from tier 1) dig in **6–12 m off a road**, in the danger band. Walk the road and you find it. Once a nest stands, raids on that road start at the nest: a shorter walk-in, so the nest is the thing to clear.
7. **Patches near roads (my rule for L2):**
   - ring 1 and 2 patches keep **at least 10 m** from a road's centre line;
   - **one patch per road** sits right beside it. That one gets raided first: the risk choice.
8. **Sealed sides** have their roads too, frozen and empty. **No raids come from a sealed side.** When the player opens a side, its 3 roads go live, which gives tier 2's "2 fronts".
9. **Belts may cross roads.** A crossing is where a raid cuts a line first. The game doesn't say so; you learn it.

## Walls and break-ins (Milestone 1)
- **The wall line is the S2 foundation,** 25 m out: about 70 m, with the S, SE and SW gates and one east side gap.
- **The break-in spots are the gates.** With wall v3's 10–15 s chew, a gate walled 2 deep holds about twice as long. That's where you go to fight.
- **Ring-1 outposts** sit outside the wall. They need their own short wall on the road side, or you accept the losses. That's the "hardcore" choice (round 7).

## The tell (with Sound)
- The rumble, the shriek and the dust rise from **the end of the road the raid uses**. A dust column above the road is visible from the forecourt, and best from the Pulpit, 3.9 m up.
- **Ambience zones for Sound:** each road's end in the Cold Smoke is a spot sound can come from.

## For the Coder (only after R2 is locked)
| Knob | Default | What it does |
|---|---|---|
| `raid_routes` | R2 | R1 open edge, R2 old roads, R3 smoke fronts |
| `roads_per_side` | 3 | old roads on each open side |
| `road_w_m` | 4 | width of the flush road decal |
| `road_leave_m` | 20 | a raider leaves the road when its target is this close to it |
| `road_spawn` | edge | groups appear at the road end (map edge), not 10 m past ring 2 |
| `nest_road_weight` | 2 | a road with a nest on it is picked this much more often |
| `nest_off_road_m` | 6–12 | where a nest digs in |
| `patch_road_clear_m` | 10 | ring 1 and 2 patches keep this far from a road, except one per road |

- Roads are a list of waypoints per side (a CSV like `mouths.csv`).
- The breach-tile rule (wall v3) uses the line from the group's **last waypoint** to its target, so the hole lands at the gate.
- The bot needs no change: raiders still end at their targets.

## Needs the director's decision
1. **R1, R2 or R3** (my pick: R2).

## Asks (held by the Lead until the pick)
- **Systems:** the road weight for the nest (`nest_road_weight`). Already answered: no extra tell time; foundation walls at half price.
- **GM:** what the old roads were (pilgrim roads to the engine?) and their name.
- **Art:** the flush road decal at stage 0 (4 m, worn paving), and the frozen look on sealed-side roads.
- **Sound:** the tell from the road's end; ambience at each road end.
