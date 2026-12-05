# Systems Designer: Materials and navigation pass v01 (2026-12-06, PROPOSAL, nothing locked)

**Asked by:** the director, via the Lead (12-06). This is a cut-and-clarity pass on materials, the Pry bar tiers, and the navigation rule.

**Out of scope:** the settlement (the director is still deciding it).

**Inputs:**
- `explore/GM - Storyline v05 (mechanic layers).md`
- `Systems Designer - Mechanic progression by Side v01.md`
- fuel v04
- the fear doc v01
- the game's `OreType` list and `techs.csv`

---

## 1. Materials

### 1a. The reference: Factorio (vanilla 1.1, the base game)

| kind | count | the items |
|---|---|---|
| raw resources | **7** (+ wood) | iron ore, copper ore, coal, stone, crude oil, water, uranium ore |
| solid intermediates | **~26** | e.g. iron/copper/steel plate, stone brick, cable, iron stick, gear, the 3 circuits, engine units, plastic, sulfur, battery, explosives, solid and rocket fuel, uranium products |
| fluids | **6** | steam, heavy oil, light oil, petroleum gas, lubricant, sulfuric acid |
| science packs | **7** | |

**Why it reads easily even with ~45 items:** every item is **made from the one before it** and **named for what it is** (plate, gear, circuit). There is one obvious use per step, and the raw list is short (7). Nothing comes from a monster or a ritual. Everything is mined or made.

**Our target**, with a factory ~4× shorter and fewer chores:
- about **half of Factorio's raw count**: **~4 home raws + ~4 outside raws**;
- **~5 enemy drops**, our addition: the fight half's loot;
- **~10–12 made items**.
- Every outside thing gates **one** clear thing.

### 1b. Every material we have now, with a verdict

**Rule:**
- Each **outside** material gates **one** clear thing, or it goes.
- **Names say what the thing is:** a real metal, mineral or engine part. No random words.

**Home (inside the warm ring)**

| material | from | the one thing it gates | verdict |
|---|---|---|---|
| Iron ore → **Iron bar** | home veins → the engine | everything basic | **keep** |
| Copper ore → **Copper bar** | home veins → the engine | circuits, the Recuperator | **keep** |
| **Coal** | home veins | fuel T0 | **keep** |
| **Wood** (Kindling) | the frozen forest | the emergency fuel (R 50) | **keep**; call the item "Wood" and the fuel "Kindling" |
| **Pressed coal** | 6 coal in a press | fuel T1 (shaft reach 300 m) | **keep** |
| **Gear** | iron | machines | **keep** |
| **Circuit** | iron + copper | smart machines (splitter filters, the Magneto) | **keep** |
| **Plug**, **Cam** | the assembler | research (our science packs) | **keep**, but rename for clarity: **Plug → Spark plug**, **Cam → Camshaft** (real engine parts) |
| **Clip** | the assembler | turret ammo | **keep**; the player name is "Ammo clip" |
| Aurite → Cut aurite → **Lens**, charge forge | parked tier 2 (`off`) | nothing live | **cut** (already parked). A made-up word |
| **Stem rods** | the Stems forest | story only | **cut as a material** (scenery) |

**Outside (the reasons to leave home)**

| material | from | the one thing it gates | verdict |
|---|---|---|---|
| **Graphite** | Outskirts seams, ~350 m+ | **steel** (2 Iron bar + 1 Graphite) | **keep** |
| **Steel bar** | Graphite + iron in the Steel Pot | Long Shaft, Heavy Flywheel, bars, outposts | **keep** (made, not raw) |
| **Spall** (ruin stone) | ruin scree, 150–400 m | **stone defences**: walls + turret mounts | **keep, rename "Stone"**. Factorio has stone too; ours just isn't at home |
| **Pitch** | Wakes / seeps, 250–500 m | **fuel T2** (and Spirit is made from it) | **keep** |
| **Spirit**, **Primer** | made: Pitch → Still → Spirit; Spirit + pressed coal + Flask → Primer | fuel T3, T4 | **keep** (made) |
| Flask (brass + glass) | — | the Primer | **simplify**: Flask = 2 Copper bar + 1 Steel bar. No brass or glass items |
| **Nickel** | Wilds rings (0.6–1.5 km) | **the Line** (rails, locomotives, the gun wagon) | **keep** |
| **Mica** | thin wedge seams | Wall Lamp, Magneto II | **cut**. Two weak uses; lamps burn fuel, and the Magneto II can take Circuits |
| **Filings** (Relic) | Wakes | research past tier 1 / Anchors / Recuperator | **merge into Scrap**. It's the same idea (metal bits) with three uses |
| **Scrap** | dead raiders + Wakes | **tier-2 turrets and their ammo** (raid resource) | **keep** (with Filings merged in) |
| **Castings** (Relic) | cleared Sumps, Falls | **the COLD timer**: Heavy and Great Flywheel | **keep**, one use only (it was spread over shells, the Wide Sump and turrets) |
| Ancient flask parts | Falls | the Primer | **merge into Castings**; Falls just drop Castings |
| **Bronze** (Relic) | the Deadblock + its Deep kin | **the Deep Pry bar** (section 2) | **keep**, as a monster drop only. It is no longer a Falls drop or an S-end vein |
| **Gudgeons** | Knockers | **the Pry bar** | **keep, rename "Gudgeon pin"**; drop every other use (Long Shaft, gates, Anchors) |
| Deep Gudgeons | Deep kin | the Deep Pry bar | **merge into Bronze** (section 2) |
| **Crank pin** (new, replaces a count) | Old Knockers | **the Heavy Pry bar** | **add** (section 2) |
| Rime glass, Spall iron, Ash salt | the N / E / W end lands | one Turnover part each | **cut**. The vault past each end's test holds the **Turnover part itself**. Three names fewer, and the test stays |
| Anchor | — | outposts | **not a material** (it's a building): Outpost Anchor = 10 Steel bar + 1 lamp |
| Knock Iron | — | — | already dropped (GM v05) |

**Count after the pass:**
- **home raws:** Iron, Copper, Coal, Wood (4);
- **outside raws:** Graphite, Stone, Pitch, Nickel (4);
- **drops:** Gudgeon pin, Crank pin, Bronze, Scrap, Castings (5);
- **made:** Iron bar, Copper bar, Steel bar, Gear, Circuit, Spark plug, Camshaft, Ammo clip, Pressed coal, Spirit, Flask, Primer (12).
- **Total 25**, about half of Factorio's ~46, for a game ~4× shorter.
- **Cut or merged: 11 names** (Aurite, Cut aurite, Lens, Stem rods, Mica, Filings, Ancient flask parts, Deep Gudgeons, Rime glass, Spall iron, Ash salt).

### 1c. The chains, one per Side ("X makes Y makes Z")

**Side 1: factory + raids (all at home)**
- Coal → heat → Iron ore + Copper ore → Iron bar + Copper bar → Gear + Circuit → Spark plug + Camshaft → research
- Coal × 6 → Pressed coal → shaft reach 300 m
- Iron bar → Ammo clip → turrets
- **The wall:** the next techs show **Steel bar**, which needs Graphite, and home has none.

**Side 2: + the expedition (learn to go out)**
- **Graphite** + Iron bar → **Steel bar** → Long Shaft, Anchors, bars
- **Knocker** → **Gudgeon pin** → **Pry bar** → face 2
- **Stone** → walls + turret mounts
- **Pitch** → fuel T2 → **Spirit** → fuel T3
- **Raiders** → **Scrap** → tier-2 turrets + their ammo
- **Sumps / Falls** → **Castings** → Heavy Flywheel (the COLD timer, 900 s)
- **Old Knocker** → **Crank pin** + a Pry bar → **Heavy Pry bar** → face 3

**Side 3: + the settlement (materials unchanged here; the settlement is the director's call)**
- **Nickel** + Steel bar → rails + locomotives → **the Line**
- **Castings** → Great Flywheel (1200 s)
- **Deadblock** (gadget kill) → **Bronze** (first pieces)
- Heavy Pry bar → the **silent door** (optional now; the track down is dead until the Line reaches it)

**Side 4: all three, optimised**
- Spirit + Pressed coal + **Flask** (Copper + Steel) → **Primer** → fuel T4, reach 2.5 km
- Deadblock + its **Deep kin** → **Bronze** + a Heavy Pry bar + Nickel → **Deep Pry bar** → face 4
- Every made thing → Face Fittings → the final push

---

## 2. Pry bar tiers: a higher-level drop each tier (director 12-06)

**The principle:**
- **Each bar is made from the bar before it, plus a drop from a harder enemy.** You can't skip a rung.
- Each new drop sends you to a harder place, so the bars tie the factory, the expedition and the fight together.
- All bars are used up in the seam.

| tier | bar | recipe (draft; the director decides later) | the new drop | dropped by | where it lives | when |
|---|---|---|---|---|---|---|
| 1 | **Pry bar** | 6 Gudgeon pin + 10 Iron bar + 4 Gear | **Gudgeon pin** (2 per Knocker) | **Knocker** | old stone in the Outskirts (Stacks, seals) | ~5:00 → face 2 |
| 2 | **Heavy Pry bar** | **1 Pry bar** + 4 Crank pin + 20 Steel bar | **Crank pin** (1 per Old Knocker) | **Old Knocker**: a bigger, slower, tougher Knocker (the same model scaled ~1.4×; no new art). It also drops 2 Gudgeon pins | the Wilds, and Sumps older than 2 h | ~10:30 → face 3; a second bar opens the silent door |
| 3 | **Deep Pry bar** | **1 Heavy Pry bar** + 6 Bronze + 10 Nickel | **Bronze** | **the Deadblock** (1–3 per kill, gadgets from Side 3) and **its Deep kin** (1 each, in the Deep) | roaming at Falls/Wakes; the Deep | ~22:25 → face 4 |

**Make-it-hard:**
- A Heavy Pry bar costs a whole Pry bar: 6 Gudgeon pins (~3 Knockers) plus 4 Old Knockers. The silent door costs a second one.
- The Deep Pry bar costs one more Heavy Pry bar (so a third Pry bar's worth), plus 6 Bronze.
- **Bronze:** a strong Side 3 player can kill the Deadblock 2–3 times (2–9 Bronze). Everyone gets the rest from the Deep kin in S4.12 (6 kin = 6 Bronze), so the Deep is still needed by most players.

**For the GM (v05 beats this touches):**
- **S2.18:** the Heavy Pry bar now needs Crank pins from Old Knockers, not "20 Gudgeons".
- **S4.11–S4.14:** the plate shows **Bronze**, not Deep Gudgeons. The Deep kin are the Deadblock's kin, so the link is "the Bronze lives below". The silent door still opens with a Heavy Pry bar.

---

## 3. Navigation: the Valheim way (director 12-06)

**Why it works in Valheim:**
- It has a hunger clock too.
- You can pin anything you like on your own map.
- The game always shows **you** and your **spawn bed**.
- You lose time to fights, never to "where am I?".

**Our rule:**
- **No objective markers, ever.**
- **The player pins anything.**
- **Home is always shown.**

### 3a. The map and the compass (proposal)

| element | what it shows | why |
|---|---|---|
| **Map** (opens anywhere) | explored ground only (fog lifts where you've been); **you**; **Home** (the engine) always | Valheim's map; no hidden knowledge |
| **Your pins** | any spot, from 8 icons + a short note; they also show on the compass | you mark the seam, the Knocker, the Wake |
| **Your builds** | outposts, shafts, lamps, rails are drawn on the map automatically | they're yours, like Valheim's bed and portals |
| **Your haul pile** | where you fell, until you pick it up | Valheim's tombstone; it pairs with the dropped haul (`Spill`) |
| **High-point reveal** | climbing a Stack or a rim lifts the fog in a wide circle | rewards going up; still no markers |
| **Compass strip** (top of screen, only when outside the warm ring) | N/E/S/W, a **Home tick** with its **distance in metres**, and your pins | the one always-on homing aid. Distance, not time: you work out the COLD timer yourself |

### 3b. What else, so a 5–8 min trip isn't lost to getting lost

1. **The engine's beat is a homing sound.**
   - It can be heard out to ~600 m, panned in 3D, and it grows louder when you face home.
   - It's the same beat the Knockers knock to, so the player learns to read direction by ear.
2. **The heat column.**
   - The engine's exhaust plume is lit by its own fire and stands above the fog.
   - It can be seen from anywhere within ~1.5 km, day and night, and it grows taller with each face opened.
   - Valheim's equivalent is Yggdrasil's branch on the horizon.
3. **Shafts are roads home.**
   - Every shaft runs straight back to the engine, warm and with a lit strip.
   - Find any shaft and you can walk it home.
4. **The old causeways point home.**
   - The Ancients' raised roads all run straight to the engine (radial).
   - Standing on one, the beat is ahead or behind you.
   - The rule the player learns: all roads lead home.
5. **Way lamps (buildable).**
   - A lamp post costs 2 Iron bar + 1 Coal and burns for 20 min (Pitch: 60 min).
   - It is seen through fog at ~80 m and drawn on the map.
   - These are the player's own breadcrumbs, like Valheim's torches.
6. **Footprints in snow**
   - Your own tracks last **10 min** and show as a faint line, so you can backtrack.
   - Raiders' tracks lead to their Sump.
7. **The COLD timer gauge on the HUD while you're out.**
   - It's the same gauge as at home, shown small by the compass.
   - The player compares it with the Home distance; we never say "turn back now".
8. **The Pull (Side 3, existing): the late-game recall.**
   - It is earned, not given early.
   - In Sides 1–2, getting home is your job.

**Make-it-hard:**
- **No auto-path and no "time to home" estimate.** Distance only.
- **In a whiteout** (Smoke stroke weather) the compass shows Home but not your pins, and the plume is hidden. You walk home by the beat and the shafts.

**Not markers (checked against the director's rule):**
- Everything above is either **yours** (pins, builds, lamps, tracks, the pile), **Home**, or **the world itself** (the beat, the plume, roads).
- Nothing points at a goal.

---

## 4. Open questions
1. The material renames: Spall → Stone, Gudgeons → Gudgeon pin, Plug → Spark plug, Cam → Camshaft, Clip → Ammo clip. The GM has the last word on names.
2. Cutting Rime glass, Spall iron and Ash salt means each end's vault gives its Turnover part directly. OK?
3. Old Knocker as a scaled Knocker (no new art) for the tier-2 drop. OK, or should it be a different existing enemy?
4. The compass shows Home's distance in metres. OK, or a direction only (harder)?
