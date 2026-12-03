# Coder 1: Valheim + Factorio world plan (tech view)
Coder 1, 2026-12-03. Answers the Lead's six questions on the combined plan in "Lead - How Factorio keeps outposts running (research).md", part 3. Opinion only: no code was changed.

## What our code is today (the starting point)
- **Every building is a MonoBehaviour** (`Building` in Grid.cs). It holds both the data (origin, dir, hp, contents) and the view (transform, renderers). There are 11 types: BeltTile, Splitter, Crossing, Machine, Drill, Inserter, ComboArm, Chest, Rack, Wall and EngineCore. The factory logic is about 1,500 lines (Deposit.cs, Machines2.cs, Builder.cs), plus EngineCore.
- **The Grid is one global dictionary of 1 m tiles plus one list**. `Grid.Update` ticks every building every frame, scaled by `Power.At(b)`.
- **Every item on a belt is a GameObject** (`BeltTile.Item.vis`).
- **The heat/frost circle** is one radial field from the engine (Power.cs, plus the frost ground shader on a single ground Plane).
- **The state is spread over statics** in GameState (71 public statics), Power, Fight, Shift, Pacing and EngineTree. There is no save/load; only the relics persist, in PlayerPrefs.
- **Fight's raid director** measures everything from the engine's 4 sides (SideOfPos, Out(side), EdgeFar, Fronts). The raiders steer over the grid themselves; there is no NavMesh.

## 1. The sim/view split: I agree
It's the right shape. Factorio's "everything runs, but idle costs nothing" plus Valheim's "only near zones have GameObjects" fits a factory that's about 4x smaller than Factorio. Additions and changes:
- **Tick the factory slower: 10-20 Hz, not 30-60.** Our ore moves slowly, so the views can interpolate between ticks. That is 3-6x cheaper and leaves room for 3-5 km of outposts.
- **No determinism needed.** We have no multiplayer, so we can skip Factorio's lockstep discipline. Save → load must still give the same state, and a test checks that.
- **Not everything goes into the sim.** The engine's rev game, the player, the gun, near raiders, camera and sound stay frame-rate MonoBehaviour code. They read and write the sim (the engine takes fuel from sim inventories, raiders damage sim buildings). Only the factory, the world, trains and outpost state become data.
- **Risks the plan doesn't list:**
  - **Inserters and arms picking from a belt line.** With gap lists, "the item at this spot" becomes a search on the line. Factorio solved it, but it's the fiddliest part. Splitters and crossings join lines.
  - **Two systems at once.** A half-ported factory (some buildings data, some MonoBehaviour) is the worst state. Port the whole home base in one go on a branch. Merge only when the bots match today's numbers.
  - **Bots, the tutorial, telemetry and tests** all read Building components today. They must be moved over in the same step, or we lose our safety net.
  - **Terrain height.** Belts and rails on slopes are a big extra cost. Valheim's hills are not free for a factory game. See decisions.
  - **Raiders far away have no colliders.** Away from the player there are no GameObjects, so a raid on a far outpost has to be a sim rule (pressure, damage rolls), not real Siphons walking.
  - **Feature freeze.** While the home base is ported (about 3 weeks), new factory features would have to be built twice. That collides with the Milestone 1 polish plan.

## 2. What survives and what gets rewritten
| Part | Fate |
|---|---|
| Rules and numbers (recipes, rates, knobs.csv, Tune, tiers, research, the upgrade tree) | **Kept** as is |
| EngineCore rev game, heat H, StartHeat, luck, the F camera, relic, voice | **Kept.** The engine becomes a view on a sim "engine" record for fuel, queue and heat |
| Building logic (Drill, Machine, Inserter, ComboArm, Chest, Rack, Splitter, Crossing) | **Moved**: each type splits into a data class (tick, inventories) and a view class (mesh, animation). Most of the logic code moves over; maybe 60% survives line for line |
| BeltTile + items as GameObjects | **Rewritten** as belt lines with gap lists; the view draws only near items (pooled or instanced) |
| Grid (one global dictionary) | **Rewritten** as a zone-keyed store (64 m zones), and the tick list becomes a list of awake entities |
| Power.At / heat / frost circle | **Generalised**: heat sources list (the engine plus warm halts at outposts); the frost shader per ground chunk |
| Builder (placing, ghosts) | **Adapted**: it places data, and the view follows |
| GameState and other statics | **Gathered** into one WorldState object that saves (most statics stay as properties over it) |
| Fight: player combat, gun, Gleaner AI near the player | **Kept** (Coder 2) |
| Fight: raid director (sides, fronts, breaches) | **Rewritten** around zone pressure; outposts can be hit (Coder 2) |
| HUD, menus, sound | **Kept**; a world map and a trends screen are new |

## 3. My step order and cost
| Step | What | Coder 1 | Coder 2 |
|---|---|---|---|
| 0 | Golden numbers: bot and test baselines for today's factory (bars/h, ships, throughput) so the port can be checked | 0.5 wk | |
| 1 | **Sim/view split of the home base** on today's 240 m map, same gameplay, belt lines + sleeping machines included (belts are the biggest part; doing them now avoids porting them twice). Bots and tests match step 0 | 3 wk | 1 wk (Fight and Gleaner read and damage sim buildings) |
| 2 | **Save/load** of the sim + WorldState, save→load→compare test | 1-1.5 wk | |
| 3 | **Seed world 3-5 km**: ring rules + noise, flat ground chunks, 64 m zone streaming, Cold Smoke fog, ore rings | 2 wk | |
| 4 | **Outposts + trains + world map**: warm halts, rails (one line per route, simple stops, no signals yet), map with live train dots, click to open | 3 wk | |
| 5 | **Trends** (ring buffers per item) | 0.5 wk | |
| 6 | **Raids in the new world**: zone pressure, outposts can be hit, defence rules | | 3-4 wk (design with the GM from step 3) |
| | **Total** | **~10-11 weeks** | **~4-5 weeks, alongside** |

Calendar: about 11-12 weeks, close to the Lead's 8-12. Content per ring (Art, LD) runs alongside and is the long pole.

**Cut for the first 3-5 km test:**
- terrain height (flat ground with colour noise)
- rail signals and junctions
- trends
- map polish (dots and lines only)
- raids at outposts (none, or a simple dice roll)
- save versioning and migration
- more than one Location type per zone (ore rings only)

## 4. The smallest proof: about 6-8 working days
A separate test map (F1 Test maps), the live game untouched. It is written as plain C#, so it becomes the seed of the real sim rather than throwaway work:
- **Sim:** 3 outposts as data only (drill → belt line → smelter → chest), ticking at 10 Hz all the time.
- **World:** a 3 km seed disc with ring colours, flat 64 m ground chunks streaming around the player, and fog.
- **Train:** one rail loop through the 3 outposts, carrying bars home.
- **Map (M key):** the rings, the outposts, and the train as a moving dot.
- **Panel:** each outpost's bars so far and bars/min. Walk or ride away, then come back: the counts kept rising and the chest matches.
- **Frame time** with the 3 outposts running and the player 2 km from them.

The director sees it work: far outposts produce, the train moves on the map, the world streams in the fog.

## 5. Save/load with this split
- **Save = the sim data + the seed + the world clock.** Never GameObjects.
  - Per entity: type, origin, dir, hp, inventories and recipe progress.
  - Per belt line: its item gap list.
  - Per train: position on its route, cargo and schedule.
  - WorldState: stage, research, heat H and the ship clock, luck, raid pressure, and so on.
- **The untouched world comes back from the seed**, as in Valheim. Only buildings and changes are saved.
- **Format:** one compressed file (binary, or JSON + GZip to start) with a version header. At our size that's a few MB at most. Per-zone files only if it grows.
- **When:**
  - Autosave every few minutes. Copy the data at a tick boundary, then write it on a background thread, so there's no hitch.
  - Save on quit.
  - Never save the GameObject view.
- **Load:** rebuild the sim, then spawn views for the zones near the player.
- **Safety net:** an editor test that saves, loads and compares a checksum of the whole sim. Plus a bot run across a save/load in the middle.

## 6. What the director must decide first
1. **When:** before or after the Milestone 1 polished loop? Step 1 freezes new factory features for about 3 weeks. My advice: build the proof (section 4) first, then decide.
2. **Flat or hilly ground** for factories and rails. Flat (with cliffs or water as edges) is much cheaper.
3. **Does the world run while the game is closed?** My advice: no, only while playing, like Factorio.
4. **Raids at far outposts in the first version:** none, a dice roll, or full raids.
5. **Test radius** (3 or 5 km) and **what fills the rings**. The empty fog between outposts has to hold something every ~200 m: that's Art/LD cost.
6. **Getting out before trains:** walking at 4.5 m/s, 3 km takes about 11 minutes. A tractor or early rail is needed early, or the near rings must hold the first outposts.
