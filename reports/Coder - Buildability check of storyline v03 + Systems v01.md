# Coder 1: buildability check of Storyline v03 + Systems v01 (2026-12-06, review only, nothing locked)

Read: `explore/GM - Storyline v03 (but-therefore).md` and `Systems Designer - Fear, expeditions and endgame v01.md` (both main 799c5c27), plus the director's 12-06 decision: the Turnover is the most intense moment, and the settlement fights beside the player.

**Verdict: yes, it can become a game.** Nothing in either document is impossible. The cost is in the number of new systems, not in any single one. About **45-60 coder weeks** after Milestone 1, plus art and sound. The world and terrain work (my earlier notes: ~7-9 weeks) and trains (~6-7.5 weeks) are counted inside that. The simplifications in (c), all agreed in (d), take about 6-7 weeks off that. Weeks are rough, for one coder.

---

## (a) What fits the code we have

| Already in the code (main) | Used by |
|---|---|
| Sim/view split, commands, host-owned player state (co-op ready) | everything below; NPCs and the town fit as more sim state |
| Engine: smelter, BONUS → BASE → COLD cycle, ship ladder, pushes and the red line, revs and shifts, the lever | the COLD timer as the mission clock, red ships feeding Dread, the Turnover push ladder (T1) |
| Radial heat = build area, the freeze rule, frozen ore faces | warmth for bunkhouses, "no healing in the cold", the Smoke |
| Factory: drills, belts, inserters, chests, labs, research, forge | the factory half as is; relics are new items + a tech re-cost |
| Fight: raids by fronts, the Director (noise and strain), swarm, raiders, turrets, the Knocker, call-downs, the Blow-by smoke bank | home raids, guardians, Sumps' raids, the Vigil swarm, call-down rules |
| Tutorial, codex lines, telemetry, the bot and bot runs | the meter logs and bot targets Systems asks for (1h) |

**Not in the code yet** (all new): terrain and the round world, outposts and the far-rate model, shafts, Flywheels, fuel tiers past coal, trains, people (Hands, town, bunkhouses, needs), blueprints, expeditions and their events, the Drop, any NPC that fights on our side, dungeons, cut-scenes and scripted story beats.

---

## (b) The big new systems: cost and risk

| System | What it needs | Weeks | Risk |
|---|---|---|---|
| **Settlement base**: Hands, bunkhouses, needs (warmth, lamp oil, rations) | people as sim counts (not agents), bunkhouse building, need checks in warmth, a few Hand figures for show | 2 | low |
| **Heart and Dread meters** | two numbers fed by events we already log (Systems 1d), effects table (1e), HUD | 1-1.5 | low; tuning is the work (bot targets in 1h help) |
| **Answers and Asks** (+ the uncle's Demands, the Jamming, the Walkout) | one page of laws, timed asks with checks, face jam = a face at 50% until a 30 s hold | 2 | low-medium |
| **Wakes** (engine growth wakes spots outside) | world events placed by rules on the map, tied to face/fuel steps; a Wake left alone becomes a Sump | 1.5 | medium (needs the world first) |
| **Falls** (timed drop sites) | a timed event + crater set piece + loot table + raider/Deadblock race | 1 | low-medium |
| **Sumps that grow** | Factorio-style spread rule, raid size by Sump age, clearing | 1.5 | medium (pressure balance, see c) |
| **The Drop and the Recall** | capsule call-down to a point in range, land streams in during the flight, 60 s beacon hold, pull home | 1-1.5 | low-medium (streaming) |
| **The advancing Smoke** | edge radius steps in after each stroke, eats what's past it, warning before | 1 | medium (feels unfair if it eats builds; see c) |
| **Face Fittings + blueprints + Hands building** | blueprint copy/paste (1.5), Hands build ghosts at a Heart-set rate (1.5 cheap / 3 full), 4 Fittings as buildings (1) | 4-5.5 | medium-high |
| **The four arm-end tests** (warm road, crush canyon, big fight, forward camp) | four different mini-modes, each a set piece | 6-8 | high (content cost; four new verbs) |
| **The Deep** | cheap: gun wagon on a fixed track, rail-shooter set piece, then the guardian on foot (2). Full: a free underground level (4) | 2-4 | medium / high |
| **The Vigil + the final push with settlement fighters** | one set piece: the Master pushes at the lever, Hands and town on wall gun slots, a small escort squad, the fallen face and the brother's crank, every raider at once | 3 | high (performance: big swarm + allies; the most tuned 6 minutes in the game) |
| **The Witness moment** | a silhouette in parted Smoke, camera, sound, two endings by the needle | 1 | low (art carries it) |
| Smaller: relics + tech re-cost (1), veins that run dry (0.5), no healing in cold (0.5), carvings that appear (0.5), the prologue (Flats, ambush, whiteout, Fall-in; 2-3) | | 4.5-5.5 | low-medium |

---

## (c) What I'd cut or simplify

1. **Merge the Vigil into the Turnover** (to settle with the GM, see d). One climax instead of two. It also makes the director's 12-06 call simple to build: the Master pushes at the lever; the town and the Hands fight for him. Biggest timer, most pushes, full rate.
2. **Hands build as a rate, not as robots.** Inside warmth, blueprint ghosts fill in at a rate set by Heart; a few figures work at the front ghost. No pathing or carrying. Saves ~1.5 weeks and a lot of bugs.
3. **The Deep as a fixed-track set piece**, not a free underground level. Same beats. Saves ~2 weeks.
4. **Settlement fighters = wall gun slots + one small escort squad (4-6).** No free-roaming crowd AI. Keeps the Vigil's frame rate.
5. **Don't stack every pressure in Side 4.** Sumps growing + the Smoke advancing + COLD + Demands + Jammings is a lot. Proposal: Sumps stop growing in Side 4 (the Smoke is Side 4's clock), and the Smoke only eats the outer band (the Cold Blocks), never land you were told was safe.
6. **The four arm-end tests are the biggest content risk.** Keep all four, but reuse: "big fight" and "forward camp" use the fight we have; "warm road" uses shafts; only "drive the crush" is truly new. If one must go, cut that one to a normal guardian fight.
7. **No tear-out in the rebuild** (Systems' rule 3). GM S4.5 should say "plans it, the Hands build it".

---

## (d) Where we disagreed, and how it was settled

Asked both on 12-06. No real fights: they agreed to every point, and Systems added numbers. Nothing locked; the GM edits v03 when the Lead says.

| # | Point | Coder asked | Settled |
|---|---|---|---|
| 1 | Vigil vs Turnover (director: the Turnover is the most intense) | Merge them: the Turnover burn **is** the Vigil | **GM yes.** Order: L1 (the Last Carving), then the Master pushes at the lever while the town and the Hands hold the walls; V2 a face falls; V3 the brother cranks it back while the Master keeps pushing; T2 the Witness at the peak. Two GM rules: the stop-at-the-red-line or overrun choice stays the **last input**, and V4 (the brother gone) lands **after** the choice. **Systems numbers:** a 360 s burn, a push every 30 s (12 pushes), a face under 90% pauses the count, raids non-stop. Its 1g (the meters decide who stands on the walls) stays |
| 2 | "He tears out the early lines" (GM S4.5) vs "nothing torn out" (Systems) | Side with Systems | **GM yes:** S4.5 becomes "the Great Rebuild: he plans it, the Hands build it" (Face Fittings from blueprints, built on top) |
| 3 | Arm-end directions differ between v03/Systems and the Lead's map v02 | Which is right? | **v03 + Systems are right** (the director, 12-05 22:40): N Intake, E Squeeze, S Power (the Drive End), W Exhaust, clockwise in stroke order. **Map v02 is out of date** and needs a redraw before world concept art |
| 4 | The Deep: a free underground level (~4 wks) | A fixed-track rail-shooter set piece | **GM yes:** the track runs on the old shaft lines; the brother on the gun; then the seal guardian and the Burnout wall on foot |
| 5 | Hands building | A rate, not robots | **Systems yes:** ghosts fill in, inside warmth only, 1 building per 6 s for the whole settlement × the Heart factor 0.75 / 1 / 1.25 |
| 6 | Settlement fighters | Wall gun slots + one small escort | **Systems yes:** wall gun slots are the main use, plus one 4-6 escort squad with follow-and-shoot, **in the final push only** |
| 7 | Too much pressure stacked in Side 4 | Stop Sump growth in Side 4; the Smoke eats only the outer band | **Systems yes:** no new Sumps seed in Side 4; live Sumps keep their bonus, frozen at that level. The Smoke stays outside ~1.8 km. Jammings only at Dread 85+, so a normal run never stacks all five |
| 8 | The Drop vs world streaming | No instant drop needed? | **Systems confirmed:** a 3-6 s flight; if the land isn't loaded yet, the capsule hangs at the top of its arc. The 60 s Recall stays |

**Left open (not ours to settle):** the arm-end resources and the four tests are Systems' and the director's; the Witness option and whether it may be drawn are the director's.

---

## Re-cost for roadmap v06 (2026-12-06, review only)

Read: `explore/GM - Storyline v06 (roadmap).md` and `Systems Designer - Materials and navigation pass v02.md`. Weeks are rough, for one coder, after Milestone 1. This time I counted bottom-up, beat by beat, so some outside-world work that the v03 table lumped together (or missed) now shows up.

### (1) New total, and what parking the settlement saved

**About 58-64 coder weeks after M1**, including the world (7-9) and trains (6-7.5). At v04 I said ~47-61.

- **Parking the settlement saved ~4-4.5 weeks:** settlement base 2 + Heart/Dread meters 1-1.5 + laws, Terms and the Choke 2 = 5-5.5 saved, minus ~1 because the Hands are now Factorio-style build drones that fetch parts from storage (v02 §4) instead of a flat ghost-fill rate.
- **Added since v04 (~+4.5):** Valheim navigation 2-2.5 (explored map, pins, compass strip, footprints, way lamps, the plume, the homing beat, whiteout rules); the 25 materials + the used-up Pry bar ladder 1.5; natural Knockers + the Old Knocker as a scaled Knocker 0.5.
- **Counted properly for the first time (~+5):** expedition core (haul, banking, dropped pile, no healing in cold) 1.5; outposts + far sim + outpost raids + thaw 2.5; Side 2 set pieces (Stacks, silent door, Firewall) 1.
- The total is higher than v04 because of the honest count, not because v06 is a bigger game. v06 is actually simpler than v04.

### (2) Weeks per Side

| Side | What it costs | Weeks |
|---|---|---|
| **Side 1** (factory + raids) | Ground Shaft (warm strip, drill reach) 1.5; Flywheel + Pressed coal as a fuel tier 1; Recuperator (kills feed COLD) 0.5; item renames + new items + tech re-cost 1; lever-box plates, carvings, Siphon shrine, the far lamp + knocking tells 0.5; the played prologue 2-3 | **6.5-7.5** |
| **Side 2** (+ expedition) | **world + terrain + streaming 7-9**; expedition core 1.5; navigation 2-2.5; outposts + far sim 2.5; Wakes, Falls, Sumps 3; Knockers, Old Knocker, roaming Deadblock + meeting 1 1.5; new materials + Pry bar ladder 1.5; trolley on a causeway 1; Wide Recuperator + tier-2 turrets 1; set pieces 1 | **22-24.5** |
| **Side 3** (+ distance) | **trains + auto signals + gun wagon 6-7.5**; blueprints 1.5; Hands + bunkhouse 2.5; the Throw + the Pull 1-1.5; Deadblock meeting 2 (one arena, reused call-downs) 2; rescued groups + burst pits + nomad camps 1.5 | **14.5-16.5** |
| **Side 4** (all of it) | four arm ends 4.5; the Deep (fixed track) 2; Face Fittings 1; strokes + Smoke steps + creep 1.5; the final push 3.5; three cutscenes + camera moves + the Witness 2; Primer T4 + the uncle's hold gate 0.5-1 | **15-15.5** |
| **Total** | | **~58-64** |

**Sides 1 + 2 playable first: ~29-32 weeks.** Side 2 is the expensive one because it carries the whole world foundation; Sides 3 and 4 then build on it.

### (3) The three riskiest items now

1. **The world: terrain, streaming, far sim (Side 2, 7-9 weeks).** Everything outside Home sits on it, and nothing in Side 2 can be tested properly until it exists. Mitigation: build it first in Side 2, with the seed checker and contact sheet from my earlier notes.
2. **Trains with auto signals (Side 3, 6-7.5 weeks).** The biggest single system and the bug magnet. It is already approved for late; keep it late.
3. **The Side 4 content block: four arm ends + the final push (~8 weeks).** Four different plays plus the most tuned six minutes in the game (big swarm + 24 wall gunners + escort, performance).

**Watch item:** the Hands as fetch-and-carry drones. Keep it cheap: the sim counts loads per minute from the distance to storage, and the visible Hands walk straight lines on local NavMesh only. No real logistics routing.

### (4) Side 1: what M1 already serves, and what it still lacks

**Already in main (checked by grep of the code, 0fd59e42):** the engine (smelter, COLD cycle, revs and shifts, the ship ladder, the lever); the crank, the stall and the mend; radial heat = build area and the freeze rule; drills, belts, inserters, chests, labs, research, the forge; raids by fronts with Siphons, Glowplugs and the Knocker; walls, turrets, call-downs; the codex, the tutorial, third person; Gear and Circuit items.

**Side 1 still lacks:**
- the **Ground Shaft**;
- the **Flywheel** and **Pressed coal** as a fuel tier (reach 300 m);
- the **Recuperator** (kills feed the COLD timer);
- the **renamed and new items:** Spark plug, Camshaft, Ammo clip, Firewood, plus the tech tree re-cost to the v06 chain, ending at the **Steel bar / Graphite wall** (~4:30);
- the **pistol** as the named player weapon (no class by that name; check what the player gun is today);
- the **story props:** a plate appearing at the lever box, the Siphon shrine on the Skirt, the far lamp on a stack and the knocking in time with the pistons (sound + one prop, no expedition yet);
- the **played prologue** (2-3 weeks; it needs a small hand-built outdoor scene, not the full world);
- **a little land around Home** (the Skirt), so shafts have somewhere to go before the full terrain system exists.
