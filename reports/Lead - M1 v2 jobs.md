# Milestone 1 v2: jobs (Lead)
Mon 7 Dec 2026. **Approved to start by the director ("planning is finished, let's go", 7 Dec 02:45).**

Read first, in this order:
1. `ROADMAP.md` (rewritten today)
2. `reports/Lead - Milestone 1 v2.md` (what M1 is)
3. `reports/Lead - Numbers v01 (tiers 0 and 1).md` (numbers; lines marked [memory] are being checked, see below)
4. `reports/Lead - What survives v01.md` (keep, rework, drop)
5. `reports/Studio - Locked.md`, the section "Direction v2" at the top. It wins over every older line below it.

---

## The team (approved 7 Dec)
| Seat | State | Job |
|---|---|---|
| Lead | on | Plan, design, numbers, merges |
| Coder 1 | on | Factory, shared files, the HUD |
| Coder 2 | on | Fight and enemies |
| QA (Playtester PC1) | on | Compile, tests, bot runs, checklists |
| Art and Layout (the Art Director chat) | on call | Grey boxes when a job names them |
| UI, Sound, Grand Mechanist, Systems, Level Designer | **parked** | Write a short hand-over file, then stop |

## How work is checked
1. Every job below has a **done list**. The coder ticks each line in the hand-over, with the test name or the file and line that proves it.
2. QA runs compile and the test suite on the branch and reports pass or fail with the output.
3. A short-lived reviewer reads the diff against the job.
4. The Lead reads the verdicts and the risky files, then merges.

## Rules that still hold
- One branch per job, cut from `main`. Only the Lead merges.
- Coder 1 owns the shared files (`Grid`, `Sim`, `Cmd`, `Power`, `GameState`, `Belts`, `Deposit`, `Progress`). Coder 2 asks before touching them.
- Every number is a knob in `knobs.csv`. No number typed into code.
- Rules code runs on the 20-a-second step with plain data: no `Time.time`, no unseeded random.
- **Home PC is free (director, 7 Dec ~04:50).** Coder 1 compiles and runs the tests before every push and gives the counts. Sound off at night. PC1 still runs the merge gate.
- Old Engine-loop code is **switched off by a knob, not deleted**, in this milestone.
- Keep hand-overs short. Clear your chat after each job is handed over.

---

## Coder 1, job C1-1: "Smelters in a row"
Branch `coder1/m1v2-smelters` from `main`.

**Goal:** from second one you can mine by hand, build stone smelters in count, and smelt two metals, with the Engine's smelting loop out of play.

**Done list:**
- [ ] A knob `engine_smelter_on` (default 0). At 0: no trays, crank, stages, quotas, cold timer, freeze or meltdown in play, and nothing else breaks. At 1 the old loop still runs, so old tests can keep passing.
- [ ] Hand mining works from the first second (no "first ship" lock).
- [ ] **Stone** is a resource: mined by hand, carried, stacked.
- [ ] **Stone smelter:** recipe 5 stone, 0.5 s, by hand. Placeable anywhere on the grid, any number. It burns coal as fuel. Iron ore to iron bar, copper ore to copper bar, stone to brick, 3.2 s each.
- [ ] The smelter window shows what can go in (ore slot, fuel slot, each with ghost icons of what it accepts) and the smelter shows the icon of what it is making, in the world.
- [ ] The rule that ties some buildings to the Engine's ring is off.
- [ ] Build camera looks straight down (90 degrees), turning in 90 degree steps. Third person unchanged.
- [ ] A wrong placement plays a loud error and shows one line of text saying why.
- [ ] Tests: smelter recipe and fuel, stone, mining unlocked, knob at 0 and at 1.
- [ ] The Engine-smelter tests still pass with the knob at 1.

**Not in this job:** ore patches (C1-2), two-lane belts (C1-3), heat (C1-4), research changes (C1-5).

**Next jobs, for your planning only:** C1-2 ore patches and the 300 m starting map; C1-3 two-lane belts and the underground belt; C1-4 heat as an amount, Taps, Ground Shafts; C1-5 free unlocks and the seven technologies; C1-6 the new bot.

---

## Coder 1, job C1-2: "Ore patches"
Branch `coder1/m1v2-patches`. Cut it from `main` once C1-1 is merged; until then cut it from `coder1/m1v2-smelters` (eb4bdd3d) and rebase later.

**Goal:** ore lies in patches as in Factorio. You place drills over a patch, in count, and the patch runs out.

**Done list:**
- [ ] A knob `ore_patches_on` (default 1). At 0 the old single ore spots still work, so old tests keep passing.
- [ ] An ore patch is a field of 1 m tiles; each tile holds an amount (knob `ore_tile_amount`, start 300 [mine]) and is gone at 0. Stored as plain arrays per patch, not one object per tile.
- [ ] Four starting patches: iron, copper, coal, stone. Each about 20 x 20 tiles with an uneven edge, seeded (same seed, same map). Centres 25 to 45 m from the Engine (knobs), not overlapping each other or the Engine.
- [ ] The buildable ground is 300 x 300 m around the Engine (knob). Buildings, the player and the build camera work to its edge.
- [ ] Hand mining takes from the tile you stand at or face, 0.5 ore a second (knob), and lowers that tile.
- [ ] **Burner drill:** 2 x 2 tiles, recipe 3 gears + 3 iron bars + 1 stone smelter, 2 s. It mines the ore tiles under it at 0.25 a second (knob), burns coal (fuel slot with a ghost icon), and puts the ore into the building or belt in front of it, or holds one stack if nothing is there. It can only be placed with at least one ore tile under it. It sleeps when out of fuel, blocked, or its tiles are empty.
- [ ] **Gear:** 2 iron bars, 0.5 s, by hand.
- [ ] Buildings other than drills can be placed on ore tiles (as in Factorio).
- [ ] Patches draw in instanced batches, with the amount shown by how full a tile looks (three steps is enough). In the build view the tile under the cursor shows its amount.
- [ ] The `Deposit.Frozen` ties to the Engine loop are off at `engine_smelter_on` 0.
- [ ] Scale: no memory handed out per step; a drill's knobs are read once on reload; ore tiles cost nothing while no one mines them.
- [ ] Tests: seeded patches are the same twice; a tile runs out and the drill moves to its next tile, then sleeps; drill without coal does nothing; hand mining lowers a tile; placement refused off ore, with the loud error and one line; knob at 0 keeps the old spots.

**Not in this job:** the heat-fed drill (C1-5), belts (C1-3), more than one patch of each kind, new ore far from home.

**Tell Coder 2 in your hand-over:** the building kind names for the burner drill and the stone smelter, so the warmth rates can key on them.

---

## Coder 1, job C1-3: "Two-lane belts at scale"
Branch `coder1/m1v2-belts`, cut from `coder1/m1v2-patches` until the earlier jobs are merged, then rebased onto `main`. This is the largest job of the milestone (your own estimate: 4 to 6 days for the scale part). Hand it over in three parts, each with its own sha, so QA can start early.

**Part 1, the stress map and the cheap wins:**
- [ ] A stress map whose size is a knob (1x = today's 1,000 belts and 200 machines; 20x = the target). It feeds coal, so the new smelters work.
- [ ] No list shift when an item leaves a line (head index or ring buffer).
- [ ] Knobs read in a building's tick are cached on reload.
- [ ] No memory handed out per step in the belt, arm, drill and smelter ticks (a test counts it).

**Part 2, two lanes:**
- [ ] A belt carries two lanes, left and right, 7.5 items a second each at full pack (knobs for speed and gap; Factorio: 1.875 tiles a second, 8 items a tile over both lanes).
- [ ] An arm drops onto the far lane, as in Factorio. A side-feeding belt fills the lane on its side. A drill or other direct output fills the lane nearest to it.
- [ ] Curves: the inner lane is shorter than the outer one.
- [ ] An arm takes from either lane, nearest first.
- [ ] **Underground belt:** an entry and an exit up to 4 tiles apart (knob), both lanes pass, recipe 10 iron bars + 5 belts for 2 [check before C1-5]. **Splitter:** two belts in, two out, even split per lane. Both exist as buildings now; the research gate comes in C1-5.
- [ ] A moving line costs by the number of its moving runs, not by its items.

**Part 3, drawing and rebuilds:**
- [ ] Placing or removing a belt rebuilds only the lines it touches.
- [ ] Belt tiles draw in instanced batches, not one object each; one central view pass handles awake, on-screen machines.
- [ ] Items draw in three distance tiers (near full; mid simple mesh, no shadow; far not drawn; distances are knobs), only for lines near the camera's view.
- [ ] **Fog (director, 7 Dec):** the world is heavy fog and snow, so the far tier starts where the fog closes. One knob `fog_far_m` (start 60 [mine]) sets the fog and the far tier together, for items, buildings and enemies. Plain render fog, no new art.

- [ ] **Build camera options (director, 7 Dec):** the grid is always square to the screen (no 45 degree turn; quarter turns only). The tilt is a knob `build_cam_pitch` with three presets on a key in the build view: straight down (90), steep (60), and the old tilt (35). Default 90 until the director has tried all three. The fog knob for the build view is separate from third person.

**For all parts:** tests for each rule above; the old belt tests are updated, not deleted, unless they test one-lane behaviour. Target, measured by QA on the 20x map: one rules step under 4 ms, 60 frames a second.

**Not in this job:** fast belts, filters, the research gate.

---

## Coder 1, job C1-4: "Heat as an amount"
Branch `coder1/m1v2-heat` from `main` once C1-3 is merged (until then from `coder1/m1v2-belts`). Locked design: the Engine gives motion, not heat. Its body warms a small free ring; Taps bolted on it turn motion and coal into heat; Ground Shafts carry heat across the ground like power poles; heat is an amount, and a shortage slows everything by the same share.

**Done list:**
- [ ] A knob `heat_amount_on` (default 1). At 0 the old warm-ring radius rules run, for the old tests.
- [ ] **Heat network:** makers and users joined through Ground Shafts form a network (plain data, rebuilt only when a Shaft, Tap or the ring changes, and only the networks touched). Each step: made = sum of what the makers can give, asked = sum of what awake users need, share = min(1, made / asked). Every user on the network runs at that share. Nothing switches off.
- [ ] **The Engine's free ring:** 30 heat (knob) for users within 12 m of the Engine's body (knob). It is a maker on any network that touches the ring, and feeds users inside the ring directly.
- [ ] **Tap:** recipe [mine, to be tuned] 5 gears + 5 copper bars + 1 stone smelter, 2 s. Placed only on a Tap place: 10 marked sites along the Engine's first side (positions in data; other sides locked). Gives up to 90 heat (knob), burns coal in step with the heat asked (full load: 1 coal every 4.4 s, knob), coal fed by hand or by an arm. With no coal it gives nothing. It sleeps when nothing asks.
- [ ] **Ground Shaft:** recipe [mine] 2 iron bars + 2 copper bars for 2, 0.5 s. One tile. Warms a 5 x 5 area (users whose body touches it are joined) and links to other Shafts and to Taps within 7.5 tiles (knobs).
- [ ] **Users:** each building kind has a knob `heat_need_<kind>` (heat-fed drill 9, Fitter 7.5, Lab 6, arm 1.3; burner drill, stone smelter, belts and chests 0). A user with a need and no network does not run and shows a "no heat" mark.
- [ ] The burner arm exists and needs no heat (coal-fed, about 0.8 items a second), so a start without heat is possible, as in Factorio.
- [ ] **Read-outs:** the Tap window shows heat given / 90 and its coal; a Shaft or any user shows its network's made, asked and share; in the build view a held Shaft shows its 5 x 5 area and its links.
- [ ] Grey boxes only for the Tap, the Shaft and the Tap places (the on-call Art seat replaces them later).
- [ ] Warmth for raids: nothing to do here; Coder 2's `Warmth.cs` reads kinds by name. Tell Coder 2 the kind names for the Tap and the Shaft in the hand-over.
- [ ] Scale: the per-step cost is by networks and awake users, not by Shafts; no memory per step; 2,000 Shafts on the stress map (size knob) with no step cost while nothing changes.
- [ ] Tests: share with enough heat, with half, with none; two networks do not mix; joining and cutting a Shaft; a Tap without coal; a Tap off a Tap place is refused with the loud error; the free ring runs one Lab; knob 0 keeps the old rules.
- [ ] Compiled and all tests green on the home PC before the push, with the counts in the hand-over.

**Not in this job:** unlocking further sides of the Engine, the outpost heat plant, revving, the heat-fed drill and Fitter as buildable things (C1-5; give them needs now so they work when they land).

---

## Coder 1, job C1-5: "Unlocks and the seven technologies"
**Roadmap item:** Milestone 1, rows 4 and 5. **Branch:** `coder1/m1v2-unlocks`, cut from main after DEL-1 merges. **Numbers:** the numbers page, sections 2 and 3 (recipes checked against Factorio's data on 7 Dec; the control plate is 0.5 s).

**What the player gets:** something new every few minutes for the first 30. You start with only what your hands can make. Three unlocks come free from playing; seven more come from the Lab.

**From the start (no unlock):** hand mining, stone smelter, burner drill, burner arm, belt, gear, chest, hand crafting of anything unlocked (from the pack, one at a time, at the recipe's time).

**The three free unlocks (Factorio's trigger technologies):**
| Unlock | Opens when | Gives |
|---|---|---|
| Fine work | you have made 10 copper bars | copper wire, control plate, arm (heat-fed), Lab |
| Heat power | you have made 50 iron bars | Tap, Ground Shaft |
| First study pack | you have built 1 Lab | the study pack recipe; the research screen opens |

**The seven technologies (first study pack only):**
| Technology | Packs | Seconds each | Gives |
|---|---|---|---|
| Fitter | 10 | 10 | Fitter 1 (makes any unlocked recipe) |
| Turret | 10 | 10 | Turret (Coder 2 builds it in C2-B; here only the unlock and recipe) |
| Wall | 10 | 10 | Wall (same) |
| First guns | 10 | 10 [mine] | Clip, the first hand gun (same) |
| Logistics | 20 | 10 [mine] | Underground belt, splitter |
| Heat-fed drill | 25 | 10 | Heat-fed drill |
| Fast arm | 30 | 10 [mine] | Fast arm |
No technology needs another one first [mine]; all seven show from the first study pack.

**Done list:**
- [ ] All recipes, unlock triggers, pack counts and times come from data files (`techs.csv`, a recipes file), not from code. Nothing outside these lists can be built or crafted in a new game.
- [ ] The three free unlocks fire on the count named above (bars MADE by smelters, not picked up), once, with a loud line on screen naming what opened. Test for each.
- [ ] A Lab takes study packs by arm or by hand, uses them at the technology's time, runs at its heat share (C1-4), and stops clean when the technology is done. Several Labs add up. Test.
- [ ] The research screen: seven technologies, each with its cost, what it gives and its progress; pick one, change it mid-way without losing the packs already spent on the other. **A finished research pulls you to the screen** (the director's play note): a loud line and the screen opens or flashes until looked at.
- [ ] Each of the seven unlocks exactly its list. Test: before = cannot place or craft, after = can.
- [ ] Hand crafting: pick a recipe, it takes the inputs from the pack and gives the result after the recipe's time; a queue of at least 5. If hand crafting already exists, say what you kept.
- [ ] The Fitter makes any unlocked recipe at Factorio's speed 0.5 (a 0.5 s recipe takes 1 s), fed and emptied by arms, shows what it makes on the machine (play note), asks 7.5 heat.
- [ ] Quick bar and build menu show only what is unlocked; a locked item is not shown at all [mine].
- [ ] The old technology list and its screen entries are gone from a new game (data rows removed, not hidden). List what you removed.
- [ ] Scale: unlock checks cost nothing per step when nothing changes (counters on events, no scans).
- [ ] EditMode tests green locally; a play-mode check with sound off: from a new game reach Fine work, Heat power and the first Lab by hand, and say how long it took.

**Not in this job:** the turret, wall and gun themselves (C2-B), the new bot (C1-6), steel and the second study pack, any new art.

## Coder 1, job C1-5b: "Whiteout and rhythm mining" (small)
Director's yes Mon 7 Dec (cards lead-fog-look and lead-hand-mining-rhythm; run both coders today so he can play on Tuesday). Serves ROADMAP milestone 1. Branch `coder1/m1v2-whiteout` from `main`. One push.

**Done list:**
- [ ] Whiteout: the sky colour gets close to the lit snow's brightness and the fog starts nearer, so in third person the far ground fades into white with no line at the horizon. Settings only (`fog_bright`, `fog_end_frac`, `fog_far_m` and what else it needs as knobs); no new art. The build view keeps thinner fog. The far-draw limit still hides behind the fog.
- [ ] Target picture: `reports/playtest/2026-12-07_fog_whiteout_paintover.png` (a rough paint-over, the idea only). Send one third-person screenshot looking away from the Engine and one in build view.
- [ ] Rhythm hand mining works on the ore patches: strike in time, twin and surge rolls, with the knobs you restored in DEL-1. Plain mining stays behind a knob (`hand_mine_rhythm`, default on).
- [ ] Tests: a strike in time on a patch gives ore and can roll a twin; the patch loses what was taken; the knob off gives plain mining.
- [ ] Compile and EditMode tests green on the home PC. Hand-over note with each line ticked. Then stop; one review follows.

---

## Coder 1, job PF-1: "Play fixes 1" (director's first play, Mon 7 Dec)
The director's own notes from his first play of main ee406414. Serves ROADMAP milestone 1. Branch `coder1/m1v2-playfix1` from `main`.

**Done list:**
- [ ] BLOCKER: with 22 stone in the pack the stone smelter cannot be crafted and is not in the Tab list. Find why, fix it, add a test that fails without the fix.
- [ ] Start items as Factorio: 1 burner drill, 1 stone smelter, 8 iron bars, beside the gun and 10 clips. Knobs.
- [ ] The Tab list shows every unlocked recipe; one you cannot afford is greyed and says what it needs. Locked ones stay hidden.
- [ ] All four starting patches (iron, copper, coal, stone) sit on side one, the side you start on, a bit further out than now, beyond the line of the old forecourt wall. Knobs for the distance band and the arc.
- [ ] The forecourt wall is switched off by a knob (not deleted). List anything that depended on it.
- [ ] Fog: standing on a starting patch you still see the Engine as a silhouette. Ease the gradation so you see further but not clearer. Screenshot from the furthest patch looking at the Engine.
- [ ] Hand mining highlights the ore tile or patch you are mining.
- [ ] Build view (B): the mouse wheel zooms in and out over a much wider range; zoomed out it must show clearly more than third person does. Thinner fog there as needed.
- [ ] Compile, full EditMode suite after a script reload, a short Play check from a new game up to a working smelter. Hand-over with each line ticked. One review follows.

---

## Deleting the old code (director's yes, Mon 7 Dec ~03:10)
Everything is recoverable from the tag `last-old-engine-loop` (39a9986c). Each deletion is its own small job on its own branch, with QA and review like any other. Nothing is deleted outside these two jobs.

**Job DEL-1, Coder 1, right after C1-4 (heat as an amount) is merged:**
- [ ] Delete the old Engine smelting loop: trays, crank, stages, quotas, cold timer, freeze, meltdown, and the old warm-ring radius rules that C1-4 replaced.
- [ ] Delete its tests, the old tutorial, and the old single ore spots.
- [ ] Remove the knobs `engine_smelter_on` and `ore_patches_on` and every branch on them; remove the knob rows nothing reads any more.
- [ ] The hand-over lists the files and line counts removed, and every place that still names `EngineCore`.
- [ ] Compile clean, all remaining tests pass.

**Job DEL-2, after C1-6 (the new bot) is merged:**
- [ ] Coder 1 deletes the old bot.
- [ ] Coder 2 deletes the raid clock driven by shipping (`raid_source noise`) and the fight code that assumes the Engine is the heat source, from the list in the C2-A hand-over.

**Kept until Milestone 2 decides:** the revving code, the Engine's body and view, and the enemies switched off for Milestone 1 (Kindler, Knocker, swarm, Caller, ranged raider).

---

## Coder 2, job C2-A: "Warmth brings them"
Starts after your pushes 2 and 3 are merged (review is running). Branch `coder2/m1v2-warmth` from `main`.

**Goal:** raids come from warmth that machines give off, not from Engine shipping.

**Done list:**
- [ ] A knob `raid_source` (`noise` = today's behaviour, `warmth` = new; default `warmth`).
- [ ] New file `Warmth.cs`, plain data on the fixed step. The map is cut into square cells (size is a knob, start at 16 m).
- [ ] Each working building adds warmth to its cell every step. Rates per minute are knobs, by building kind: smelter 2, burner drill 12, heat-fed drill 10, Fitter 4, Tap 30 (the Tap does not exist yet: read the rate by kind so it works when it does). Read the building list; do not edit Coder 1's files.
- [ ] Warmth spreads to neighbour cells and each cell soaks a little up (both knobs).
- [ ] A **Sump** stands in the world from the start, at a knob distance from the Engine (start 100 m). It soaks up the warmth of its cell.
- [ ] The Sump spends stored warmth to send Siphons: 4 each (knob). No warmth, no raid. No timer anywhere.
- [ ] Kindler, Knocker, swarm, Caller and ranged raider are off in M1 by knobs.
- [ ] A debug overlay (a key in build view) draws the warmth cells, so we can see why a raid came.
- [ ] Tests: no machines = no raid in 30 simulated minutes; N smelters give the expected warmth after a set time; the Sump sends a Siphon when it has 4; spread never creates warmth.
- [ ] No new use of the Engine as the heat source. List every place the old code still assumes it.

---

## Coder 2, job C2-B: "Turret, wall and first guns"
Director's yes Mon 7 Dec 08:31 (card lead-run-days: one coder job a day, this one first). Serves ROADMAP milestone 1. Branch `coder2/m1v2-defence` from `main`. One push if you can; tokens are tight (about 7% of the week above the reserve).

**Goal:** the first raid of the 30 minutes can be held with things the factory makes: turrets fed with clips, walls, and the Master's own gun.

**Read first:** `Unlocks.cs`, `techs.csv`, `recipes.csv` (Coder 1's, merged in C1-5). The technologies Turret, Wall and First guns exist there (10 packs each). `Fight.QueueClip` already checks `Unlocks.Has("firstguns")`. Building kinds from C1-4: `BKind.Tap`, `BKind.Shaft`, `BKind.BurnerArm` (the Tap's warmth rate can now be real).

**Done list:**
- [ ] Turret, wall and the hand gun with its clips can be built or made only after their technology is done. Before that they are not shown (the C1-5 rule: locked items are hidden). Use the ids in `techs.csv`; do not invent new ones.
- [ ] Recipes as on the numbers page: turret = 10 copper bars + 10 gears + 20 iron bars, 8 s; wall = 5 bricks, 0.5 s; clip = 4 iron bars, 1 s. If a row is already in `recipes.csv`, use it; if one is missing, add it and say so in the hand-over.
- [ ] Turret: needs no heat. Takes clips by hand and from an arm. Fires at raiders in range. Health 400, range 18 tiles, 10 shots a clip: all knobs, marked [memory] (Factorio's gun turret, not checked yet).
- [ ] Wall: ONE kind only (director, 1 Dec: "the same as Factorio first, a medium wall that could break"). 4 m tall, health 350 as a knob [memory]. Raiders chew through it when it is in their way; the hole is where they come in. The see-through fade behind the camera stays.
- [ ] Hand gun: the Master in third person fires clips from the pack. Clips are made by hand or in a Fitter. No clips, no shots.
- [ ] What Siphons steal, under the new factory: the Engine trays are gone (DEL-1). Rule that stays locked (card sys-siphon-take-ore): nearest loot first; nothing left to steal = they attack the nearest factory building. List what counts as loot now (chests, drill and smelter contents, loaded belts) and make it work.
- [ ] The old tier-1 reward (pry bar, "TIER 1 COMPLETE") stays off (director, 7 Dec, card lead-tier-reward). Remove nothing; leave it switched off.
- [ ] Kindler, Knocker, swarm, Caller and ranged raider stay off.
- [ ] Tests: locked = cannot be placed or made; a turret with clips kills a Siphon pack of 4 and an empty one does not fire; a wall takes 350 damage then opens; a Siphon with no loot attacks a building; clips leave the pack one per reload.
- [ ] Compile and EditMode tests green on PC1. Do not edit Coder 1's files beyond rows in the csv tables; list any line you had to touch.
- [ ] Hand-over note with each line ticked and its proof. Then stop: one review follows (director's rule, 7 Dec: one paid review for every job), then the Lead merges.

---

## Scale: many items on belts (director, 7 Dec)
The director's rule: Factorio is built so that a huge number of items can ride belts, and our tech must allow the same. This is a rule for every factory job from now on, and job C1-3 carries the first proof.

**What we have (read from the code, 7 Dec):** belts already merge into lines with one list of gaps (`Belts.cs`, Factorio's own method), buildings sleep when idle, items are drawn in instanced batches and are not objects, rules run at 20 steps a second on plain data. Measured before: 1,000 belts, about 1,100 items and 200 machines at 68 frames a second.

**What will not scale as it stands:**
1. `BeltLine.Tick` touches every item on a moving line each step (`Belts.cs:89`). Factorio touches only the ends of each moving run.
2. An item leaving a line shifts the whole list (`RemoveAt(0)`, `Belts.cs:99`).
3. One belt placed or removed rebuilds every line on the map (`Belts.Ensure`, `Belts.cs:140`).
4. Every item on the map is collected and drawn every frame, on screen or not, each casting a shadow (`ItemDraw.Collect`, `Belts.cs:237`).
5. Each belt tile has its own view object.

**Target for the end of Milestone 1 [mine, to be tuned on the director's PC]:** 20,000 belt tiles, 50,000 items on belts and 5,000 machines; one rules step under 4 ms; 60 frames a second in third person and in the build view.

**Added to job C1-3 (two-lane belts), done list:**
- [ ] A stress map whose size is a knob (1x = today's 1,000 belts; 20x = the target). QA runs it at 1x, 5x and 20x before the belt work and again after, and reports step ms, frame ms and garbage collections.
- [ ] A moving line costs by the number of its moving runs, not by its items. No per-item list shift when an item leaves.
- [ ] Placing or removing a belt rebuilds only the lines it touches.
- [ ] Items are collected for drawing only for lines near the camera's view, in three distance tiers as Satisfactory does: near full, mid simple mesh and no shadow, far not drawn (distances are knobs). See `reports/explore/research/Satisfactory conveyor tech.md`.
- [ ] Belt tiles draw in instanced batches, not one object each.
- [ ] No memory handed out per step in the belt, arm and machine ticks.

- [ ] Knobs read in a building's tick are cached on reload, not looked up each step.

**Coder 1's answer (7 Dec, from the code, not measured):** nothing in the base stops the target; a flat list of 25,000 buildings with sleepers skipped costs under 1 ms. The real costs are the view object per building (2 to 3 days: instanced belt tiles and one central view pass for awake, on-screen machines), the list shift per item (half a day), the whole-map line rebuild (1 to 2 days) and the knob lookups (2 hours). About 4 to 6 days inside C1-3.

**For every later factory job:** a new building kind sleeps when it has nothing to do, keeps its rules in plain data, and adds its count to the stress map.

## QA (PC1)
1. Finish and send what is still owed on the waiting branches: push 2 (`378ca2f7`) wrecker runs A to D, push 3 (`c292dda9`) compile and tests, Coder 1 stack (`b4a2e9db`) the four shots.
2. Then for each new branch the Lead names: compile, full tests, and the job's done list by hand where a test cannot show it. Report pass or fail per line.
3. **The old bot follows the Engine loop and is not a valid check for M1 v2.** Bot baselines pause until job C1-6.

## Checking the numbers
The recipe lines marked [memory] on the numbers page are checked against the Factorio wiki by a short-lived reviewer before C1-5 needs them. C1-1 uses only checked numbers (smelter 5 stone, 3.2 s).

## Art and Layout (on call, not started)
First job, when C1-4 is near: grey boxes for the turning Engine with ten Tap places on one side, the Tap, the Ground Shaft and the stone smelter. Later: the director's concept art of the Tap fire (it must look different from ordinary fire).

## Coder 1, job PF-2: Play fixes 2 (director's second play, 7 Dec)
Serves ROADMAP milestone 1. Branch `coder1/m1v2-playfix2` from main. Two pushes are fine: push 1 = items 1 to 5 (they block his play), push 2 = the rest.

Done list:
1. **Drill recipe shows all its needs.** The burner drill costs 3 gears, 3 iron bars and 1 stone smelter (the `eats` column, as Factorio). The greyed tile only showed the `ins`. Show `eats` too, in the tile and the tooltip. Test.
2. **Craft through, as Factorio.** Clicking a recipe whose parts are missing but can be hand-made from what the pack holds queues the parts first, then the item. The tile is not grey in that case; it shows a different tint, and the count of how many can be made counts through parts. A visible hand-craft queue with a progress bar per item (click a queue entry to cancel and get the materials back). Rules in the sim, test with a drill from bars + a smelter.
3. **Third person: open and use buildings.** E on the building under the crosshair (within reach) opens its window; the drill and smelter must be reachable this way. Show the "E: open" hint.
4. **Third person: mine by crosshair, as Minecraft.** The tile mined is the ore tile under the crosshair within `hand_mine_reach_m` (start 4), not the tile under the feet. The frame from PF-1 marks that tile. Right mouse held mines too (E stays). With the gun out, right mouse stays aim.
5. **Right mouse held on a building removes it into the pack**, in third person too (crosshair, same reach), with the same hold bar as the build view. Contents go to the pack.
6. **Q puts the held item away** (bare hands); in both views.
7. **Fog and patch distance.** Patches: every patch tile at most `ore_patch_far_m` 100 from the Engine centre and still wholly outside the 73.5 m line (narrow the band, widen the arc if needed; never overlap). `fog_far_m` 110. The Engine must still read as a silhouette from the furthest patch tile: screenshot. 20 seeds test.
8. **Drill and smelter show they work.** Visual only plus the sounds we already have (no new sound: sound is parked): the drill shakes or its head moves and throws a small dust puff per ore; the smelter glows at the mouth and gives off smoke while it burns; both go still and dark when idle or out of fuel. Cheap: no per-frame cost for machines outside the draw distance. Use an existing clip at low volume if one fits; say which.
9. **Build view tilt.** P already steps 90 / 60 / 35. Add a hint line in the build view ("P: tilt") and one more step, 45. Knob list `build_cam_pitch_steps`.
10. Compile, full EditMode suite after a script reload, a short Play check: new game → mine by crosshair → craft a drill through the queue → open the drill in third person. One review follows.

Not in this job: hand-craft times stay as Factorio (gear 0.5 s) unless the director says otherwise.

## Coder 1, job PF-3: Play fixes 3 (director's third play, 7 Dec)
Serves ROADMAP milestone 1. Branch `coder1/m1v2-playfix3` from main. **Check isPlaying before any recompile; the director may have the game running.** Push 1 = item 1 alone (it blocks his play); report its sha at once. Push 2 = items 2 to 8. Item 9 (one control scheme, placing in third person) waits for the director's answer: do not start it.

Done list:
1. **BLOCKER: a burner arm between a coal drill and a stone smelter moves nothing.** His setup (screenshot `reports/playtest/2026-12-07_pf3_director_arm.png` if present, else as described): burner drill on the coal patch, a burner arm next to it, a stone smelter behind the arm; the arm shows the no-fuel badge and never moves. Reproduce exactly this in a test first. Lead's reading of `BurnerArm.Tick`: with no fuel it sleeps before it ever picks coal up, so `EatHeldCoal` can never run. Rules to build (as Factorio's burner inserter): a new burner arm starts with a small burn reserve (`burner_arm_start_burn_s`, start 10); with no fuel it still reaches for coal at its source and eats the first piece; it keeps refuelling from the coal it carries. Also make sure an arm can take what a burner drill holds or puts out (if a drill only drops onto its out tile, the arm must pick from that tile or from the drill; say which rule you found and make the pictured layout work), and that coal reaches the smelter's fuel slot. Tests for each. Play check: the pictured layout runs for a minute.
2. **The drill's ghost shows its out side** with an arrow before placing (and every building with a facing shows its arrow in the ghost).
3. **Click area in the build view = the whole building as seen**, not only its base tiles (tilt 45 as the reference). Applies to open, pick up, rotate.
4. **R rotates a placed building in place**: mouse over it in the build view, crosshair on it in third person. Rules in the sim (a rotate command); contents kept; refuse when the new facing is blocked.
5. **Mining in the build view**: the ore tile under the mouse, right mouse held, same reach as third person.
6. **One reach for everything**: build, mine, open, pick up, rotate share `reach_m`. Factorio's character reach is 10 tiles for building and for opening; start `reach_m` 10 (replaces `hand_mine_reach_m`). Out of reach: the ghost or frame turns red and a short line says "Too far".
7. **Build view starts at tilt 45** (director likes it); P still steps.
8. Compile, full EditMode suite after a script reload, Play check, Play stopped at the end. One review follows.
9. (Waits for the director.) One control scheme for both views, and placing buildings in third person from the hotbar with the ghost at the crosshair; dragging an item from the pack to the hotbar; in the build view a picked-up building item becomes a ghost when the mouse leaves the window.

**PF-3 item 9, released (director's pick 7 Dec: the Lead's Factorio mapping). Push 3.**
One control scheme, the same in both views:
- **Left mouse = use what you hold.** A building item: place it (build view: at the mouse; third person: ghost at the crosshair, within `reach_m`). The gun: fire. Bare hands: open the building under the mouse or crosshair. E still opens too.
- **Right mouse held = take from the world.** Mine the ore tile; pick up the building (0.3 s hold). Gun out: aim.
- **Q = hold nothing** (item away; with the gun out, Q keeps its strike call; seated, engine gas).
- **R = rotate**, the held ghost or the placed building pointed at.
- **Hotbar 1-0 selects what you hold in both views**; in third person the selected building shows as a ghost at the crosshair, as Minecraft.
- **Pack window (Tab):** click an item to pick its icon up; drop it on a hotbar slot to assign it. In the build view, moving a picked-up building item off the window turns it into the placing ghost.
- **Your own shots never hurt your own buildings** (Lead call, as Factorio): check what bullets do to our buildings now; they must do no damage and the shot is not blocked from hitting a raider standing behind... keep it simple: no damage; say what you found. With the gun out, left mouse never opens or places.
- Update every on-screen hint to the new keys; remove hints for keys that changed. One test per rule that lives in the sim; Play check in both views.

## Coder 1, job PF-4: Play fixes 4 (director's fourth play, 7 Dec)
Serves ROADMAP milestone 1. Branch `coder1/m1v2-playfix4` from main. Check isPlaying before any recompile. Push 1 = part A, report its sha at once; push 2 = part B. One review of the whole job follows.

**Part A: bugs and small rules**
1. **Every unlocked recipe has a tile.** He was told two technologies were unlocked but could not find the study pack in the Tab window. Add the missing tiles, and a test that walks all recipes: each one that can be hand-made has a tile in `HudWindows.MakeGroups` (this is the third missing tile; the test ends that class of bug).
2. **The Fitter's window does not open** on click or E. Fix, plus a test that every openable building kind opens.
3. **An arm takes from both lanes of a belt**, near lane first, as Factorio. It only took the near lane (copper on the far lane was never picked). Test.
4. **Smelter stops after he walks away.** Second time it was out of ore; the first time is unexplained. Check that nothing in the rules depends on the Engineer's distance or on view culling (sleep and wake, ItemDraw, ViewCull): test a drill → arm → smelter → arm → chest chain with the Engineer 120 m away for 5 game minutes, output count equal to the same chain with him next to it. Report what you find even if it is clean.
5. **E picks up at once, in an area.** Tap or hold E: every loose item and belt item within `pickup_radius_m` (start 1.5) of the Engineer goes into the pack each step, no hold bar, so he can run along a belt holding E. Sim command. Buildings and ore tiles are not affected (right mouse).
6. **Smelter fuel by hand up to 50 coal** (`smelter_fuel_cap` 50; arms still stop at the small auto amount). Same cap for the burner drill.
7. **B keeps what he holds**: switching view with a building in hand keeps it selected with the ghost ready, both ways.
8. **Closing the pack with an item on the cursor puts it in the hand**, ready to place (Tab or Esc), in both views.
9. **The research window opens from the start** (T), before the first study pack and before a Lab: he can read the whole tree; starting research still needs what it needs now, and the window says what is missing ("Build a Lab to start research"). The unlock toast names the key: "T: research".
10. **Starting patches at half the distance**: band about 41-45 m, every ore tile within `ore_patch_far_m` 50; the 73.5 m line rule is dropped (the forecourt wall is off). No overlap, never on the Engine's footprint or the pod; 20 seeds test. Fog stays as it is (`fog_far_m` 110).
11. **A splitter can be placed onto a belt** of the same facing: it replaces the belt tile(s), the belt items stay on it, the replaced belts go back to the pack. Refuse on other facings as now.
12. **The no-heat badge shows a flame**, not the electricity sign, if we have or can draw a simple flame glyph in code in a few lines; if not, leave it and say so (UI is parked).

**Part B: bigger changes**
13. **Sizes: stone smelter, Fitter and Lab are 2x2.** Footprint, grey box, ghost, pick, arms reaching any of its tiles, out tiles, the start layout and every test that places them. Recipes and speeds unchanged.
14. **Heat you can see.** While holding a Tap or a Ground Shaft, and on a key in the build view (`K.HeatView`, start V), draw the heat layer: tiles that have heat are tinted warm, each Tap and Shaft shows its covered area, and Shafts on the same network are joined by lines, as Factorio's electricity view. Each Tap's window shows heat given / heat it can give. Cheap: built from the rules' heat data when it changes, not per frame.
15. Compile, full EditMode suite after a script reload, Play check of items 1, 2, 3, 5, 13, 14 with screenshots `reports/playtest/2026-12-07_pf4_*`, Play stopped.

Not in this job (Lead's list, next): the gun as a hotbar item with no separate fight mode; recipe needs shown as icons; names.

## Coder 1, job PF-5: Play fixes 5 (small; director, 7 Dec evening)
Serves ROADMAP milestone 1. Branch `coder1/m1v2-playfix5` from main. Check isPlaying before any recompile. Small job: the Lead reads the diff itself.

1. **The pack stays open while an item is on the cursor, in both views.** Today, moving a picked-up building off the pack window closes the pack (and in third person the mouse goes back to the camera), so the hotbar can never be reached. New rule, the same in both views:
   - The pack window never closes because the cursor left it. Only Tab or Esc close it (with the item then in the hand, as PF-4 item 8).
   - Cursor over the pack window or the hotbar: the item is an icon; a click drops it on that slot.
   - Cursor over the world: a building item shows as its placing ghost at the mouse point (third person too: while the pack is open the mouse is a cursor, so the ghost follows the mouse ray, not the crosshair), within `reach_m`; left click places one and the item stays on the cursor while stock lasts; R rotates. Moving back over the window turns it into the icon again.
   - Right click or Q with an item on the cursor puts it back.
   - A non-building item over the world stays an icon and a click does nothing.
2. **A Tap or Ground Shaft ghost shows what it would give before it is placed**: its own covered area drawn in the heat layer at the ghost's tile (warm if it would have heat there, cold if not), moving with the ghost.
3. **Belts draw above the ore patch tiles**, not under them (raise the belt or lower the patch tile top by a knob; no z-fighting).
4. Compile, full EditMode suite after a script reload, Play check of item 1 in both views (pick up, move out, move to the hotbar and drop, move out and place, back in), screenshots `reports/playtest/2026-12-07_pf5_*`, Play stopped.

## Coder 1, job PF-6: Ore patches, the director's look (ROADMAP item: Milestone 1, play fixes)
Branch `coder1/m1v2-ore-look`, cut from `main` after PF-5 is merged. The director tuned this on the Ore Patch Lab (`ArtSource/Board/World/ore_patch_lab.html`, the reference: port its "cluster" model, function for one patch at lines 121-137 and placement at ~150-160) and sent, Mon 7 Dec 21:30:

`model = cluster, size = 17, sizeVar = 0.35, rough = 0.48, grain = 7.5, stretch = 1, scatter = 0, rich = 0.5, dmin = 40, dmax = 100, arc = 90, count = 1, gap = -5`

1. `OrePatches.Shape` gets a second model behind a knob `ore_patch_model` (0 = the old wavy round, 1 = cluster, default 1). Cluster = 3 to 6 lumps inside the patch box, a tile is ore where the summed lump field plus value noise is above zero, as in the page. New knobs with the values above: `ore_patch_size` 17, `ore_patch_size_var` 0.35, `ore_patch_rough` 0.48, `ore_patch_grain` 7.5, `ore_patch_rich` 0.5.
2. Richness: a tile's amount = `ore_tile_amount` (300) x (0.5 + its richness 0..1), so the lump centres hold up to 450 and the edge 150 (Lead call: the patch total stays near today's).
3. Where they sit: one patch of each ore, centres 40 to 100 m (`ore_patch_min_m` 40, `ore_patch_max_m` 100), arc 90 degrees on side one. `ore_patch_gap_m` -5: two patches may reach into each other. Lead call: a tile holds one ore only, the patch placed first keeps it. Keep the Engine and pod gaps.
4. Each new game rolls a new seed (knob `ore_seed`, 0 = random, any other number = fixed, for tests and for showing the director the same map twice).
5. Lead call: no ore tile further than `fog_far_m` minus 5 from the Engine centre, and the nest spawn stays at least 15 m from any ore tile; if a roll breaks either, roll that patch again.
6. Tests: 200 seeds: four patches each, every patch 60+ tiles, no tile with two ores, none inside the Engine or pod gaps, rule 5 holds; knob 0 gives the old shapes. Compile, suite, Play check, three screenshots of three seeds from the build view at full zoom-out, `reports/playtest/2026-12-07_pf6_*`.
Rules as always: check isPlaying before any recompile; hands off the editor while the director plays.

**PF-6 change (director, Mon 7 Dec, after the brief):** item 3 is replaced. The patches sit on ALL FOUR sides of the Engine: each side (a 90 degree arc centred on that side) gets one patch of each ore (Iron, Copper, Coal, Stone), so 16 patches, centres 40 to 100 m, gap -5 within a side. Knob `ore_patch_sides` 4 (1 = side one only, as before). The 200-seed test checks 16 patches and that every side holds all four ores. Rule 5 (fog edge, nest 15 m clear) holds on every side; a side whose patch cannot fit near the nest rolls again.

**PF-6 addition (director, Mon 7 Dec): the nest spawns a lot further out, 200 m and more.**
7. `warmth_sump_m` 100 → 220. The ground must carry it: `ground_half_m` 150 → 260 (check `Layout.MapHalf`, the raid spawn ring `Fight.EdgeFar`, the ground plane and fog still hold; the Sump keeps its edge and ring gaps). Rule 5's "nest 15 m clear of ore" then holds by distance alone; keep the check.
8. Lead call: the first raid still comes near minute 20 of normal play. Warmth has twice the way to travel, so measure the first-raid minute with the bot model or the warmth test at 220 m and retune `warmth_spread_per_s` (and only that) until it lands between minute 18 and 24; report the number before and after. Also report how long a raid group walks from the Sump to the Engine at 220 m.
9. Test: Sump distance from the Engine >= 200 m on 200 seeds, and it is inside the ground.

## Coder 1, job PF-6 (full list, replaces the order above; the ore and nest items above still hold with the changes in part C)
From the director's fifth play, Mon 7 Dec ~23:00. Branch `coder1/m1v2-playfix6` from `main`. One push per part is fine. Weekly tokens are at 91%: build in this order, stop and report after part A if it runs long.

**Part A, blockers and feel**
1. Automatic feeding fills further. Arms and belts stopped at 2 ore / 2 coal in a smelter. Lead call (Factorio's numbers, not the full slot, so the first machine on a line does not swallow the belt): `smelter_auto_fuel` 5, `smelter_auto_ore` 5; Fitter and Lab take ingredients for 2 crafts ahead (check what they do now and report). All knobs.
2. Only drills have an out mouth. Smelter, Fitter and Lab put nothing onto a belt or into a neighbour by themselves: an arm takes it out. A drill facing a belt drops onto the near lane; an arm drops onto the far lane (Factorio). Update the ghosts (no out arrow on those three).
3. Sizes: Fitter 3x3, Lab 3x3, heat drill 3x3. Smelter stays 2x2, burner drill 2x2.
4. Fitter window as the smelter's: the recipe, each ingredient slot with its count, a progress bar, the output count. The director's Fitter "does not seem to work": find why on a new game (recipe not set? no heat? ingredients cap?), fix it, and say what it was. The window must show the reason when it stands still (no recipe / no heat / missing X / output full).
5. Clips can be made from the start (Factorio: the magazine needs no research). `clip` leaves `firstguns` in recipes.csv; First guns still gates the turret. Fix the tech's text.
6. Hold left mouse and drag, or walk, to keep placing the held building on each next free spot (as belts do), any building, both views.
7. Hold right mouse to remove: a belt goes after `pickup_belt_s` 0.1 s, and while the button stays down every next belt under the pointer goes at once (drag or walk along the line). Other buildings: first 0.3 s as now, next ones 0.15 s.
8. Placing a held belt or building onto one of the same kind with another facing turns the old one (no removal first). A belt of another facing replaces the belt in place, items kept where they can be.
9. Right click on an entry of the hand craft queue cancels it (refund as the cancel does now).
10. The build view opens facing the way the third person camera faces, snapped to the nearest 90 degrees (the grid stays square to the screen); back to third person keeps the facing too.
11. Coal. Our smelter burns as Factorio's (44.4 s a coal, 3.2 s a bar). The director has far too much coal. Report: coal a minute mined by one burner drill, coal a minute burnt by one smelter and by one burner drill (Factorio: a burner drill burns one coal in 26.7 s; make ours match if it does not). Lead call (make it hard): `smelter_coal_s` 44.4 → 22.
12. Ore tiles far away show only their top face. Say why (a distance tier? culling?), and make the sides draw in third person out to the fog.

**Part B, test stages**
13. A dev start menu (a key in the pause/Esc screen, knob `dev_start_stage`): 0 new game; 1 a drill, smelter and belt line running; 2 the Lab placed with a small working factory feeding it and some packs in stock (the director wants this one first); 3 two minutes before the first raid, turrets not yet built. Built by code on a fixed seed, no save files. Tests: each stage loads without errors and its machines run.

**Part C, ore look and nest (items 1-9 of the PF-6 brief above), with these changes**
14. Ore centres 40 to 75 m (`ore_patch_max_m` 75), not 100. All four sides, every ore on each side, cluster look.
15. Nest: `warmth_sump_m` 220 stays for this round (the director may ask for 300+ after he sees it; the ground must allow 320 by the knob alone). The first raid stays at the same minute as today.

**Not in this job (next, PF-7):** mouse wheel passes from third person at full zoom-out into the build view and back, with a little resistance at the end of each (Google Maps to Street View). Fight redesign: the director calls the two Siphon waves bland; talk first.
Rules as always: check isPlaying before any recompile; hands off the editor while the director plays; compile, suite, Play check in both views; screenshots `reports/playtest/2026-12-07_pf6_*`.

**PF-6 changes (director, Mon 7 Dec late): BUILD PART A ONLY, in this order. Parts B and C wait for his word.**
- **A0, first and most urgent: the Fitter.** It is where the game really starts (automation: plenty of belts and arms, the factory grows). (a) The Fitter can make EVERY recipe the hand can make that is unlocked (belt, burner arm, arm, gear, wire, control plate, study pack, clip, chest, underground, splitter, drill, smelter, Lab, Tap, Shaft, turret, wall, ... all of recipes.csv; a recipe that "eats" a building takes it as an ingredient). Add a test: every unlocked recipe can be set on a Fitter and comes out. (b) Its window: a recipe picker (tiles, as the hand craft grid), then per ingredient a slot with count, a progress bar, the output slot with count, and the reason when it stands still (no recipe / no heat / missing X / output full). Click slots to put in and take out as the smelter. (c) Arms feed it the right ingredients and take the product out. (d) Find why the director's Fitter did not work and say what it was.
- **Item 1 is changed (the director's call, he overrules the Lead):** automatic feeding fills the slot to its full cap. `smelter_auto_ore` and `smelter_auto_fuel` = the caps (50); the same for the Tap (`heat_tap_auto_fuel` 50), Fitter and Lab ingredient slots (to their caps), drill fuel. Early machines on a line hoarding is wanted.
- **Item 11 addition:** check the Tap's coal against Factorio's boiler and report. Factorio: a boiler burns one coal in 2.2 s at full load (1.8 MW) and that runs 20 electric drills (90 kW) or 24 assemblers (75 kW) or 30 labs (60 kW). Ours: `heat_tap_coal_s` 4.4 for 90 heat. Report how many heat drills / Fitters / Labs one Tap runs and the coal per machine-minute against Factorio's; set `heat_tap_coal_s` so the coal per machine-minute matches Factorio's, and say the number.

**PF-6 addition (director, Tue 8 Dec): remove the First guns technology for now** (it unlocks nothing since clips are made from the start). Take the `firstguns` row out of techs.csv, fix anything that names it (tests, tech tree layout, hints); six technologies remain. Goes with the next job Coder 1 gets (parts B/C or the next play fixes), not while the director plays.

**PF-6 fix, item 12 redone (director, Tue 8 Dec: "this is not the way"; screenshot shows near tiles flat and far tiles as tall slabs, with a visible step).** Take the distance rule out (`ore_tall_from_m`, `DrawTall`): an ore tile looks the same at every distance. Lead call: every tile is one low slab (`ore_tile_top_m`, under the belt top, as PF-5), and ore reads from the side by small rock lumps standing on the tiles: 2-3 instanced lumps a tile, 0.15 to 0.35 m high, random by tile hash, fewer as the tile runs low, none on a tile that carries a building or a belt. Same in both views; lumps past the fog are not drawn. Knobs `ore_lump_n`, `ore_lump_min_m`, `ore_lump_max_m`. Screenshots near, 30 m and 80 m in third person.

**PF-6 fix, item 12 corrected (director, Tue 8 Dec). The Lead misread the note: the one-face problem is the ITEMS ON BELTS, not the ore patch.**
- Ore patch: take the distance rule out (`ore_tall_from_m`, `DrawTall`); every tile is the same low slab at every distance (the director's yes). NO rock lumps (drop the paragraph above).
- Belt items: cause = `item_near_m` 20 (C1-3 part 3): items further than 20 m from the player draw as flat squares lying on the belt, so in third person only a top face shows. Fix (the director's own idea): the far tier depends on the view. Third person: one upright quad per item that faces the camera (yaw only), item colour, same height as the cube, no shadow: same cost as the flat square. Build view: the flat top square stays (later a sprite). `item_near_m` 20 → 30. Measure the stress map frame time before and after and report. Screenshots in third person of a belt at 10, 40 and 80 m.

**PF-6 fix, hand crafting dead in the director's play (Tue 8 Dec).** Cause (Coder 1, read-only on the live game): `Hud.makeGroups` (HudWindows.cs ~29) is a static cache of Craft.Recipe objects built once; `Craft.Reload()` (called by test SetUp/TearDown) makes new arrays; with domain reload off the stale cache survives into Play, `Cmds.CraftAdd` gets IndexOf = -1 and silently sends nothing. Fix on the next job: MakeGroups rebuilds when `Craft.Builds` is another array; Craft.Reload and FreshStatics clear the cache; `Cmds.CraftAdd` must never fail silently (log + Sfx.Deny + a "can't make" line); a test that crafts by the tile path after a Craft.Reload. Also look for the same pattern in other static caches that hold recipe or knob objects (Assembler.Recipes, throughCache, the Fitter window).

**PF-6 fix, small (director, Tue 8 Dec, two screenshots):** in the pack's MAKE grid, hovering a tile makes a second "1" (the can-make count) appear beside the first, as if the tile were drawn twice with a small offset. Find what draws twice on hover (Slot + Hover, or the count label at two scales) and make it draw once. Also confirm crafting by the tile works after the cache fix.

## Coder 1, job PF-7 (DRAFT, waits for the director's yes): after the sixth play, Tue 8 Dec
Director: "no more big bug for the factory now that I know of". Small list, branch `coder1/m1v2-playfix7` from `main`.
1. Long arm (Factorio long-handed inserter: reaches 2 tiles each way, same speed class as the arm, recipe 1 arm + 1 gear + 1 iron bar, unlock = start for now). Fuel-free like the burner arm? No: heat-fed as the arm. Fitter can make it.
2. A building cannot be placed on a tile the Engineer stands on (ghost red, "You are standing here").
3. E on an open building window closes it (E toggles).
4. Hand craft cache fix (stale `Hud.makeGroups`; CraftAdd never fails silently), see the note above.
5. Far belt items stand up in third person; ore tiles one look at every distance (note above).
6. Remove the First guns technology; doubled count on a hovered craft tile.
7. Siphons: the Sump always stands north (`warmth_sump_bearing_deg` 0) and raiders get stuck on the Engine and go home. Each new game picks a random bearing (knob -1 = random); raiders path round the Engine body to reach the factory and the Engineer (report what the path code does now and the smallest fix).
8. Test stage 2 only (part B item 13): start with the Lab placed and a small working factory.
NOT in PF-7 (next week's target, design first): Tap as a big machine on fixed places round the Engine with Shafts only from a Tap; pump and pipe; ore look on four sides + far nest (part C); fight redesign; icons for recipes; wheel zoom between views; bot + stress map; DEL-2.

**PF-7 APPROVED (director, Tue 8 Dec). Change to item 1:** the long arm unlocks with the technology that unlocks the Fitter (Factorio: Automation gives the assembler and the long-handed inserter), not from the start. After PF-7 is merged ALL departments stop until the Fri 11 Dec 22:00 reset; the Lead and the director plan only.
