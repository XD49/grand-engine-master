# GM: Storyline timeline v01 (DRAFT for the whiteboard)
**Grand Mechanist, Sat 5 Dec.**
- **Director's ask (~15:30, via the Lead):** turn the story into a "more substantial game design divide and conquer section" on a horizontal timeline. Each story point gets the mechanic it needs, including what "we haven't thought about yet", "to see the scope of the coder works".
- **Sources:**
  - `world-book/Story - the whole game v01 (director, PROPOSED).md`;
  - `world-book/Story arc - reading the carvings v02.md`;
  - `world-book/GM - Story v01 cross-check.md`;
  - `Lead - Game plan from the story v01 (DRAFT).md` (M0-M8, open items 1-26);
  - the spec files named in each row.
- **This is a DRAFT for the director to move things around in.** Nothing here is locked, and no new big system is invented: a gap is marked UNTHOUGHT.

**How to read a row (one whiteboard card per row):**
- **ID:** M<stage>.<n>. **Needs** = arrows from the cards named.
- **Status:**
  - **LOCKED**: the director decided it;
  - **DESIGNED**: a spec exists (path given; most are still PROPOSED);
  - **IDEA**: talked about, no spec;
  - **UNTHOUGHT**: no design yet.
- **Coder size (a GUESS, total work, not what's left):** S < 1 day · M 1-3 · L 3-7 · XL 7+.
- **Dept:** who designs it (Sys = Systems, LD = Level Designer, C1/C2 = Coder 1/2 for tech plans).
- **Paths** are under `reports/` (explore = `reports/explore/`, wb = `reports/world-book/`).

---

## M1 The Waking (0:00-1:45): *wonder, "I woke something"*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M1.1 | The Rule: the town fears the Engine. The apprentice hauls coal; Glowplugs hit the supply group; he runs and gets lost in the snow | **Prologue**: told in 3-4 carving-style stills (Lead ★B) or a played 3-5 min level (A) | IDEA (Lead plan Q7) | GM, UI | S (told) / L (played) | — |
| M1.2 | He crawls into a stepped ruin; marks everywhere; a cold machine; one picture plate he can read | **The cold open**: the ruin start state; the **how-to picture plates** at the Lectern readable from the start | Ruin: DESIGNED (`explore/GM - Engine ruin v05 spec.md`, `wb/Rebuild sequence v03.md`) · plates: IDEA (quick pick, cross-check B2) | GM, LD, UI | M | M1.1 |
| M1.3 | He feeds it and pulls the lever like a drum; CLANK; it answers and roars | **Tier 0 hand crank / jump start** | DESIGNED (`explore/Systems - Jump start.md`, `Jump start crank tuning sheet.md`, `First hour script v02.md`) | Sys | M | M1.2 |
| M1.4 | It's warm. Slow down and the cold creeps back | **Heat = build area** (radial, LOCKED) + **the cold on the Master's body** (meter / frost timer only outside the ring / mood) | Ring: LOCKED · body cold: DESIGNED for outside the ring (`explore/Systems - Factory and raid numbers v01.md` §3: `warmth_s` 90, hot bricks); inside home: IDEA (Lead Q3) | Sys, UI | M | M1.3 |
| M1.5 | Glowing bars drop out: days of town work in minutes | **Continuous smelter** + the bar shelf | LOCKED (`explore/Systems - Continuous smelter spec v02 (LOCKED).md`, `Smelter phase 2 keys and recipes v01.md`) | Sys | L | M1.3 |
| M1.6 | A carving shows a drill; he picks the ore; it turns on the Engine's warmth | **First drill**, any ore (Q10); every building needs heat | LOCKED (heat) · DESIGNED (`explore/Systems - First hour script v02.md`) | Sys | S | M1.4, M1.5 |
| M1.7 | Iron and coal, then gears, belts, copper, research | **The M1 buildings** (11 kinds) + Lab keys | LOCKED (ROADMAP §3; smelter phase 2) | Sys | L | M1.5 |
| M1.8 | Siphons come for fuel, Glowplugs for his heat: what you build, you must protect | **Base raids**: Noise, smoke fronts, walls, the pistol and clips, the turret | LOCKED/DESIGNED (`explore/Systems - Fight specs E3 ammo turrets v01.md`, `Starter gun spec v01.md`, `LD - Gun turret s0 + pads v01.md`) | Sys, LD | L | M1.7 |
| M1.9 | How do turrets eat? | **Turret feeding** (clips by hand / a feed line / Engine power) | IDEA (parked, Lead item 21) | Sys | M | M1.8, M4.2 |
| M1.10 | New raiders: a Whistle calls, a Slinger shells, Swarf pours out | **Caller, ranged raider, Swarmling + swarm master** | DESIGNED (Fight specs E3 §6-8; `explore/Systems - Swarmling behaviour + swarm master v02.md`) · names IDEA (`explore/GM - New raider names v01.md`) · placement parked (item 23) | Sys | L | M1.8 |
| M1.11 | Carvings of lamp lines: the Siphons are doing a rite they forgot | **Carvings**: read after doing + the codex (Service Book) | IDEA (`wb/Story arc - reading the carvings v02.md` §2; `explore/GM - Who the Siphons are v01.md`; codex look `UI - Codex UI directions.md`) | GM, UI | M | M1.2 |
| M1.12 | He lets it stall: the base goes dark until he mends it | **Failure and the mend** | DESIGNED (`explore/Systems - Failure and the mend spec v01.md`) | Sys | M | M1.3 |
| M1.13 | Fight feel in 3rd person | Third person (phase 1) | LOCKED (main POV) | C1 | (in M0/phase 1) | — |

**Open story questions (M1):**
- Who the Master is: D, the Apprentice (cross-check Q1; Lead item 6).
- The prologue: played or told (item 7).
- The cold: home rule (item 3).
- Readable plates at the start (item 9).
- Turret feeding (item 21).
- Raider names (item 25).

## M2 The First Sump (1:45-3:00): *terror, then pride*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M2.1 | The factory needs something from beyond the ridges | **The expedition** (= a "raid": the Master goes out): finds, haul, banking at warm spots | Numbers DESIGNED (`explore/Systems - Factory and raid numbers v01.md` §1-2, `GM - Factory and raid v01.md`) · what it is in play: IDEA (Lead Q4: same world ★ / a gated area) | Sys, LD | L | M3.1, M3.2 |
| M2.2 | Darker snow, wrong silence, engine parts and bones | **Travel and the cold outside**: frost timer, hot bricks, coats | DESIGNED (Factory and raid numbers §3; travel time per ring `explore/Systems - World rules fixes B and D v01.md` D) | Sys | M | M1.4, M3.2 |
| M2.3 | Meanwhile, home | **The base while he's away** (fights alone ★ / pauses / hit harder) | IDEA (Lead Q5) | Sys | M | M1.8, M3.4 |
| M2.4 | He falls out there | **Downed away from home**: keep half the unbanked haul; how he gets back | DESIGNED in part (Factory and raid numbers §1: "keep half") · respawn and the walk back: UNTHOUGHT | Sys | M | M2.1 |
| M2.5 | The first Sump: the hardest fight of his life, the herald Knocker | **Nest fight + Knocker boss** | DESIGNED (`explore/Systems - Nest raids 1-5 v02.md`, `Knocker v2 spec v01.md` approved for now) | Sys | L | M2.1 |
| M2.6 | The Power Stroke saves him | **The first call-down** | LOCKED name · DESIGNED (`explore/GM - Call-down names (G2).md`; rules in the old build) | Sys | M | M2.5 |
| M2.7 | He takes the first pry bar from the Knocker | **Pry bar** (not "key") | LOCKED (Pry bar; hour 3 "the north seal will give") · story wording IDEA (quick pick, item 8) | GM | S | M2.5 |
| M2.8 | The cleared Sump stays warm | **The Warm Crater** (a warm spot now; a fuel later) | LOCKED (fight) · resource IDEA | Sys | S | M2.5 |
| M2.9 | The factory steps up: steel, then Clinker | **Tiers 2-3** | DESIGNED (`explore/Systems - Tier 3 content plan.md` DECIDED Clinker; `Hours 2-3 pacing sheet v02.md`, `Third hour pacing sheet.md`) | Sys | L | M1.7 |
| M2.10 | The R1 shadow: something huge in the smoke, not moving | **Far impostor** in the Cold Smoke | DESIGNED (lore: `Mechanist - God Engine look and reveal v0.md`) | GM, Art | S | M3.2 |

**Open story questions (M2):**
- The expedition in play (item 4).
- The base while away (item 5).
- What dying out there costs, and how he gets home (UNTHOUGHT part of M2.4).
- Where the swarm master and the Knocker sit (item 23).

## M3 The World (tech, no new story; before M4, save/load right after M1)
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M3.1 | One long world: he can stop and come back | **Save/load** | LOCKED timing (right after M1, item 26) · spec UNTHOUGHT | C1 | M | M0 |
| M3.2 | Home → Outskirts → Wilds → Deep, out to the Cold Smoke | **3-5 km seeded world**: rings by distance plus noise, 64 m zones, streaming | LOCKED (world-size) · tech DESIGNED in part (`explore/Coder 1 - Valheim + Factorio world plan (tech view).md`, `Coder 1 - Train ride and 3 km world (tech answer).md`) · the approved test plan: UNTHOUGHT | C1, LD | XL | M3.1 |
| M3.3 | Places worth finding: shrines, bone canyons, frozen forests, wrecks | **World content**: POIs and biomes per ring | Lore DESIGNED (`wb/04 - Places.md`, `Mechanist - World environment v0.md` §3b) · placement rules: UNTHOUGHT | GM, LD | L | M3.2 |
| M3.4 | Far places keep working | **Far sim sleep/wake** (outposts as rates) | DESIGNED (Coder 1 tech answer §2; `explore/Lead - How Factorio keeps outposts running (research).md`) | C1 | L | M3.2 |
| M3.5 | He finds his way | **World map** (seals, outposts, the Line) | IDEA | UI | M | M3.2 |

## M4 Beyond the World (3-8 h): *terror, "the world wants me dead"*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M4.1 | The pry opens a second face; it rebuilds | **Breach raid + pry + face rebuild**, free face order | DESIGNED (`explore/Systems - Game structure v02.md` §1, `Rebuild timing v01.md`, `wb/Rebuild sequence v03.md`) | Sys, GM | L | M2.7 |
| M4.2 | Shafts carry power across the snow | **Line shafts (T4)** | DESIGNED (`explore/Systems - Tier 4 content plan.md`; `GM - West face (side 2).md`) | Sys | L | M4.1 |
| M4.3 | New machines need more | **T5 coolant, T6 throughput** | UNTHOUGHT (only the tier names in Game structure v02) | Sys | L | M4.2 |
| M4.4 | Expeditions are the job; each place is stranger | **Raid finds buy gear** (coats, bricks, guns) | DESIGNED (Factory and raid numbers §2) | Sys | M | M2.1 |
| M4.5 | A tractor hauls back what he finds | **The tractor**: a drivable warm vehicle | IDEA (named as a warm spot in Factory and raid numbers §3; no spec) | Sys, C2 | L | M3.2 |
| M4.6 | A rich vein far away: shaft, drill, wall, a little warmth | **Outposts** (power by shaft, own warm spot) | IDEA (Game structure v02; cross-check A2) | Sys, LD | L | M4.2, M3.4 |
| M4.7 | He comes home to a dark outpost, the shaft broken | **Outpost raids while away** + broken-link warnings | UNTHOUGHT | Sys, UI | M | M4.6, M2.3 |
| M4.8 | Copy an outpost? | **Blueprints / copy-paste** | UNTHOUGHT (Lead item 16) | Sys, UI | L | M4.6 |
| M4.9 | A moving mountain in the Wilds; he runs | **Deadblock meeting 1** (sim token, impostor far off) | DESIGNED (`explore/GM - The Deadblock arc v02.md`, `Systems - Seizer arc numbers v01.md`) | Sys, GM | L | M3.2 |
| M4.10 | The factory mostly runs itself | **Turntable + Gantry/Hoist at scale** | DESIGNED (`explore/Systems - Turntable rules v04.md`, `Turntable at scale v01.md`, `Belt levels v01.md`) | Sys | L | M1.7 |
| M4.11 | Even rings on the shrine walls; four doors round one heart | **Run walls, seal-door rings** (carving content) | IDEA (Story arc v02) | GM | S | M1.11 |
| M4.12 | Starving people at the edge of the light; he opens the gate, or doesn't | **The lost ones: a choice** (turning away costs something) | UNTHOUGHT | GM, Sys | M | M4.1 |

**Open story questions (M4):**
- The lost ones become the Hands (item 11).
- Blueprints (item 16).
- What T5/T6 are.
- The tractor: drive feel and its warm bubble.
- Story beats follow the count of opened faces (item 10).

## M5 The Settlement + the Line (8-13 h): *weight, "people need me"*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M5.1 | The third face opens | Breach + rebuild (reuse) | DESIGNED (as M4.1) | Sys | S | M4.1 |
| M5.2 | The Hands carry, build, repair and fight where he points | **The Hands: workers who take jobs** (robots ★ / RTS orders) | UNTHOUGHT (lore and goods only: `explore/Systems - Game structure v01.md` side 3) | Sys, UI | XL | M4.12 |
| M5.3 | They need food, warmth, shelter, lamp oil | **Settlement needs**: Rations, Lamp oil, Spares, Work coats, Bunkhouse | IDEA (names in Game structure v01; the face load measure in v02) | Sys | L | M5.2 |
| M5.4 | Plan heat late and people freeze | **Hands die** (raids, cold); what a death costs | UNTHOUGHT (Lead item 12) | Sys | M | M5.2 |
| M5.5 | A carving shows iron roads: he builds the Line | **Trains (T8)**: rails, halts, one train per line (★ simple first) | IDEA (`explore/GM - Structure notes v01.md` §3, Game structure v02; tech: Coder 1 tech answer) | Sys, C1 | XL | M3.2, M3.4 |
| M5.6 | Outposts grow into drill towns with Hands, walls and a halt | **Drill towns** | UNTHOUGHT | Sys, LD | L | M4.6, M5.2, M5.5 |
| M5.7 | Raiders learn the Line: ambushes, torn rails | **Line raids** + which outpost to save | UNTHOUGHT | Sys | L | M5.5 |
| M5.8 | The best materials are down | **"Going deeper"**: what is below before side 4 | UNTHOUGHT | GM, Sys | L | M3.3 |
| M5.9 | He hunts the Deadblock with gadgets from its drops | **Deadblock meeting 2** (Bile Titan style) | DESIGNED (Seizer arc numbers (4); `explore/Systems - Seizer fight v2 (Bile Titan study).md`) | Sys | L | M4.9 |
| M5.10 | Shift songs, lit trains at dusk, a bed | **Home life**: art and sound only, or morale | IDEA | Sound, Art | S-M | M5.2 |
| M5.11 | City murals: rows of figures. Where did they go? | Figure murals (carving content) | IDEA (Story arc v02) | GM | S | M1.11 |

**Open story questions (M5):**
- How Hands are told what to do, and can they die (item 12).
- Train depth (item 13).
- What "going deeper" means.
- Morale: yes or no.

## M6 The Deep (13-17 h): *doubt, "what have I become?"*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M6.1 | The town walks in following the roar; the foreman: "You don't know what you've done" | **The town arrives**: a population jump + the foreman scenes | UNTHOUGHT (cross-check A1) | GM, Sys | L | M5.2, M5.3 |
| M6.2 | The roar is a bell: every rev asks how much is too much | **Doubt**: Noise (LOCKED) + does the town's fear do anything | UNTHOUGHT (Lead item 17) | Sys | M | M6.1 |
| M6.3 | He drives an armoured train down the old shaft lines | **The Deep**: armoured train + underground (★ tunnel scenes / a real layer) | UNTHOUGHT (train-ride feel only: `explore/GM - Rare ore rings and the train ride v01.md` §2) | C1, LD, Sys | XL | M5.5 |
| M6.4 | Dark tunnels, the facing temples, the deep Sumps | **Deep raids** (T11) + the Deep's places | IDEA (Game structure v02) | Sys, LD | L | M6.3 |
| M6.5 | A ring tightens and stops; figures scattered: they all died at once | Push murals, the Burnout wall | IDEA (Story arc v02) | GM | S | M1.11 |
| M6.6 | He breaks the last seal; the fourth face wakes | Breach + rebuild (reuse) | DESIGNED | Sys | S | M4.1 |
| M6.7 | Every face at full: tear out the early lines and rebuild properly | **Face load gauge**: own ground ≤40%, ≥60% by train | DESIGNED (Game structure v02 §2) | Sys | M | M5.5 |
| M6.8 | Heavier trains for the load | **Heavy trains (T10) + signals** | IDEA | Sys, C1 | L | M5.5 |

**Open story questions (M6):**
- The Deep: tunnel scenes or a real layer (item 14).
- Doubt as a mechanic (item 17).
- Side 4 = the Deep (A) or far ore (B).

## M7 The Vigil + the Turnover (17-18 h): *mastery, "I choose where to stop"*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M7.1 | Hold all four faces at full for five minutes while every raider comes | **The Vigil**: `vigil_hold_s` 300, the biggest raid (faces, outposts, camp, the Line) | DESIGNED (Game structure v02 §2) | Sys | L | M6.7, M5.7 |
| M7.2 | The Deadblock walks in with the flood | **Deadblock meeting 3** | DESIGNED (Deadblock arc v02; Seizer arc numbers (5)) | Sys | M | M5.9 |
| M7.3 | People on the walls; the foreman holds a gun for the first time | **Hands and the town fight** | UNTHOUGHT | Sys | M | M5.2, M6.1 |
| M7.4 | At the Lectern, a fresh carving shows his gauge and one figure pushing | **The Last Carving** | IDEA (Story arc v02) | GM, Art | S | M1.11 |
| M7.5 | The rite burns; the push ladder; stop or push for bronze | **Rite 180 s + turn 30 s**, ×1/1.25/1.5/2, the greed ending | DESIGNED (Game structure v02 §3; `explore/Systems - Endgame options v01.md`) | Sys | M | M7.1 |
| M7.6 | The floor gear: the Grand Engine was the starter; the Sleeper turns | **The twist set piece**: the Great Plan cleared, the God Engine under Home | IDEA (Story arc v02 §3; God Engine look and reveal v0, R2) | GM, Art, Sound | L | M7.5 |
| M7.7 | Heat rolls across the land; the snow melts | **The thaw** (★ in steps from Home outward / an ending film) | IDEA (Lead item 15) | Art, C1 | XL | M7.6, M3.2 |

**Open story questions (M7):**
- Does the greed save go on to the far gods (item 18)?
- The thaw (item 15).
- Play hours: ~18 h (Systems) vs 16-24 h (item 20). Systems' endgame flag says the Turnover lands at ~8.5 h at today's pace.

## M8 The Far Gods (18 h +): *open road*
| ID | Story beat | Mechanic it needs | Status | Dept | Size | Needs |
|---|---|---|---|---|---|---|
| M8.1 | The barrier opens | **Crossing the Cold Smoke** | UNTHOUGHT | Sys, LD | L | M7.7 |
| M8.2 | The bronze is the key: one per far god | **Bronze keys** 100/250/300/350 | DESIGNED (Game structure v02 §3) | Sys | S | M7.5 |
| M8.3 | Other God Engines sleep, each a different fault with its own raiders | **Far-god regions** (the Faults family) | IDEA (`explore/GM - Endgame options v01.md`) | GM, Sys | XL | M8.1 |
| M8.4 | A colder world next time | **NG+** | IDEA (Game structure v02) | Sys | M | M7.5 |
| M8.5 | The engine keeps working while he travels | **Governor idle upgrade** | IDEA (Lead plan M8) | Sys | M | M3.4 |

**Open story questions (M8):** how many far gods, and is each a new map (item 19)?

---

## Total coder size per stage (GUESS: S = 0.5, M = 2, L = 5, XL = 10 days; total work, not what's left)
| Stage | Days (guess) | Note |
|---|---|---|
| M1 The Waking | ~33 | Much is built or in the recode; the smelter is LOCKED and running |
| M2 The First Sump | ~24 | Mostly designed; the expedition-in-play decision gates it |
| M3 The World | ~24 | Pure tech; save/load first |
| M4 Beyond the World | ~47 | The widest stage: shafts, outposts, tractor, the Deadblock, scale |
| M5 Settlement + the Line | ~49 | Two XL systems that have no spec yet (the Hands, trains) |
| M6 The Deep | ~30 | One XL that has no spec yet (the Deep) |
| M7 Vigil + Turnover | ~27 | The thaw is the big one |
| M8 Far Gods | ~20 | Post-game; out of scope until M7 is real |
| **All** | **~250 coder-days** | About a year for one coder, ~6 months for two. Real co-op (~2-3 months) is extra |

## The 5 biggest systems with no design yet
1. **The Hands / the Settlement** (M5.2-5.4, M6.1, M7.3): workers, jobs, needs, deaths, the town's arrival. XL + L.
2. **Trains and the Line** (M5.5-5.7, M6.8): rails, halts, Line raids, then heavy trains and signals. Only an IDEA today. XL + L.
3. **The Deep** (M6.3-6.4, M5.8): the armoured train, the underground (scenes or a layer), deep raids. XL.
4. **Outposts** (M4.6-4.8): build, power by shaft, raided while away, copy-paste. Only an IDEA today. 3 × L/M.
5. **The thaw and the twist set piece** (M7.6-7.7): the world changes in one save. Only an IDEA today. XL + L.

**Runners-up:**
- the tractor (M4.5);
- the expedition rules (M2.1, M2.4);
- T5/T6 content (M4.3);
- crossing the barrier (M8.1);
- save/load (decided, no spec).

**For the whiteboard:**
- Stages left to right are the lanes. Each row is a card coloured by status.
- Draw the "Needs" column as arrows.
- The open questions go as sticky notes under each lane.
