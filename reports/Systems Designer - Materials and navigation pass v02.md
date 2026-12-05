# Systems Designer: Materials and navigation pass v02 (2026-12-06, PROPOSAL, nothing locked)

**v02 changes (the Lead's calls, delegated by the director, 12-06):**
- **v01 is ACCEPTED as the direction:** 25 materials, the Pry bar ladder (each bar = the bar before + a harder enemy's drop), and Valheim-style navigation.
- **The settlement is PARKED** as a system (the fear doc is marked). A thin version stays: **the Hands as build drones**, spec in the new section 4.
- **Side 3's new layer is DISTANCE:** trains, the gun wagon, the Throw/Pull, blueprints + Hands.
- **The Lead's review, answered:**
  - C1, one gate and a clear name each: section 1d.
  - C2, Side 2 sortie demand: section 1e.
  - C3, where the Old Knocker lives and how you learn it: section 2a.
  - C4, compass distance vs the plume: section 3a. The default is now **direction only**.
- **Fixes found by the C1 check:**
  - Nickel is out of the Deep Pry bar (that was its second use), so the bar takes steel instead.
  - Wood/Kindling is one name: **Firewood**.
  - Tier-2 turrets load **Scrap** directly, so no new ammo item is needed.

**Asked by:** the director, via the Lead (12-06). This is a cut-and-clarity pass on materials, the Pry bar tiers, and the navigation rule.

**Out of scope:** the settlement's meters (PARKED). Only the Hands as build drones stay (section 4).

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
| **Firewood** (v01's Wood / Kindling) | the frozen forest | the emergency fuel (R 50) | **keep**, under one name (v02) |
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
| **Scrap** | dead raiders + Wakes | **tier-2 turrets**: the Scrap Gun is built from Scrap and loads Scrap directly as its ammo (raid resource) | **keep** (with Filings merged in) |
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
- **home raws:** Iron, Copper, Coal, Firewood (4);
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
- **Raiders** → **Scrap** → the Scrap Gun (tier-2 turret) and its ammo
- **Sumps / Falls** → **Castings** → Heavy Flywheel (the COLD timer, 900 s)
- **Old Knocker** → **Crank pin** + a Pry bar → **Heavy Pry bar** → face 3

**Side 3: + DISTANCE (v02: the settlement is parked)**
- **Nickel** + Steel bar → rails + locomotives → **the Line** → the gun wagon
- Steel bar + Circuit + Stone → **Bunkhouse** → Hands fill your blueprints inside warmth (section 4)
- **Castings** → Great Flywheel (1200 s)
- **Deadblock** (gadget kill) → **Bronze** (first pieces)
- Heavy Pry bar → the **silent door** (optional now; the track down is dead until the Line reaches it)

**Side 4: all three, optimised**
- Spirit + Pressed coal + **Flask** (Copper + Steel) → **Primer** → fuel T4, reach 2.5 km
- Deadblock + its **Deep kin** → **Bronze** + a Heavy Pry bar + Steel bar → **Deep Pry bar** → face 4
- Every made thing → Face Fittings → the final push

---

### 1d. Check: one main gate each, and a name that says what it is (Lead's C1)

| # | material | its ONE main gate | is the name clear? | verdict |
|---|---|---|---|---|
| 1 | Iron ore | Iron bar | yes | ✓ |
| 2 | Copper ore | Copper bar | yes | ✓ |
| 3 | Coal | fuel T0 (the engine's heat) | yes | ✓ (it also feeds Pressed coal, which is the same fuel line) |
| 4 | Firewood | emergency fuel | yes | ✓ **fixed in v02** (it had two names) |
| 5 | Graphite | Steel bar | yes (a real mineral) | ✓ |
| 6 | Stone | stone defences (walls + turret mounts) | yes | ✓ |
| 7 | Pitch | fuel T2 (and the Spirit made from it) | yes (real tar) | ✓ |
| 8 | Nickel | the Line (rails, locomotives, gun wagon) | yes | ✓ **fixed in v02** (it was also in the Deep Pry bar) |
| 9 | Gudgeon pin | the Pry bar | yes (an engine part) | ✓ |
| 10 | Crank pin | the Heavy Pry bar | yes (an engine part) | ✓ |
| 11 | Bronze | the Deep Pry bar | yes | ✓ |
| 12 | Scrap | the Scrap Gun (tier-2 turret + its ammo) | yes | ✓ **fixed in v02** (one gun, no extra ammo item) |
| 13 | Castings | the COLD timer (Heavy + Great Flywheel) | **weak**: "castings of what?" | ⚠ **flag**: rename **Flywheel castings**, so the name says its gate |
| 14 | Iron bar | made: everything basic | yes | ✓ (made items are allowed many uses, as in Factorio) |
| 15 | Copper bar | made: circuits, the Recuperator, the Flask | yes | ✓ |
| 16 | Steel bar | made: the steel row | yes | ✓ |
| 17 | Gear | made: machines | yes | ✓ |
| 18 | Circuit | made: smart machines | yes | ✓ |
| 19 | Spark plug | tier-1 research | yes (after rename) | ✓ |
| 20 | Camshaft | tier-2 research | yes (after rename) | ✓ |
| 21 | Ammo clip | tier-1 turrets | yes | ✓ |
| 22 | Pressed coal | fuel T1 | yes | ✓ |
| 23 | Spirit | fuel T3 | **weak**: what spirit? | ⚠ **flag**: the GM may rename it **Pitch spirit** (it is distilled Pitch) |
| 24 | Flask | the Primer | yes | ✓ |
| 25 | Primer | fuel T4 | yes (it primes the engine) | ✓ |

**Result:** all 25 have one main gate. Two names are flagged for the GM: Castings → Flywheel castings, and Spirit → Pitch spirit.

### 1e. Make-it-hard: is there still a sortie every 30–40 min in Side 2? (Lead's C2; retuned 12-06 after the Lead's review)

**The rule (retune):**
- **Hauling by hand is a learning phase**, early in Side 2 only. After that an outpost, a belt or the trolley moves **every bulk raw**.
- **The drops stay hand-only all game**: Gudgeon pins, Crank pins, Flywheel castings, Bronze. Getting them is a fight.
- Scrap is a fight drop too, from raids at home and outside.
- So the steady-state sortie is a **hunt, a Wake or a Fall**, not a haul run.
- **Make-it-hard comes from danger and the COLD timer** (outside raiders, outposts that get raided, the 600 → 900 s window), not from the number of trips.

**What one sortie carries:** 3 free slots. Bulk stacks to 20 (Scrap 50); drops stack to 10. That is ~60 bulk, which only matters in the learning phase.

**When each bulk raw stops needing your hands (Side 2, whole clock):**

| bulk raw | by hand | what takes over | hands-free from |
|---|---|---|---|
| **Graphite** | the first trip (~4:45: 60 = the first Steel Pot runs + the first Anchor) | a **Graphite outpost** (drill + Anchor + lamp) with a **belt home** (~350 m, Belt Tunnels under the shafts) | **~6:00** |
| **Stone** | 2 trips (~5:30, ~6:30), for the first raid-lane walls (~20 tiles + 2 mounts ≈ 100) | a **Quarry** (new, draft): a steel rake on ruin scree inside an outpost lamp; 20 Stone/min; research ~6:00 (10 Steel bar + 10 Gear); its output is belted home or, if far, goes by trolley | **~6:30–7:00** |
| **Pitch** | the first loads for the first T2 burn (~5:45) | a **Seep Tap on a claimed Wake** (an outpost), belted home; the **trolley** from ~7:45 for far Wakes | **~6:15**; far Wakes from 7:45 |
| **Scrap** | never hauled | it drops in fights, at home and outside | (always a fight drop) |

**The cadence:**

| phase | sorties | about |
|---|---|---|
| **Learning (~4:45–7:00)** | Graphite trip; Knocker hunt for the Pry bar (+ Graphite); 1st Stone trip; build the Graphite outpost; claim the first Wake (Pitch); 2nd Stone trip + build the Quarry | **6 in ~2 h ≈ one per 20–25 min**. Each trip teaches one thing and ends in a building that makes that trip unneeded |
| **Steady (7:00–11:00)** | claim the good Wakes (~1 in 2 of the Wakes that appear: ~3); Knocker hunt for the second Pry bar (1); Old Knocker hunts for 4 Crank pins (2); a Sump or a Fall for Flywheel castings (1) | **~7 in 4 h ≈ one per ~35 min**, and **all of them are fights**: hunts, Wakes, Falls |
| Home raids (all Side 2) | every 8–12 min, unchanged | the fight half at home |

**Verdict:**
- After the learning phase, the steady state is **one sortie per ~30–40 min** (the target).
- Every one of those is a hunt, a Wake or a Fall, never a haul run.
- Outposts can be raided, which pulls you out sometimes. That is a fight too, and it isn't counted above.
- **Tuning knob:** if Side 2 still feels busy, claim fewer Wakes (raise the Wake gap from ~40 to ~50 min) before touching the drops.

## 2. Pry bar tiers: a higher-level drop each tier (director 12-06)

**The principle:**
- **Each bar is made from the bar before it, plus a drop from a harder enemy.** You can't skip a rung.
- Each new drop sends you to a harder place, so the bars tie the factory, the expedition and the fight together.
- All bars are used up in the seam.

| tier | bar | recipe (draft; the director decides later) | the new drop | dropped by | where it lives | when |
|---|---|---|---|---|---|---|
| 1 | **Pry bar** | 6 Gudgeon pin + 10 Iron bar + 4 Gear | **Gudgeon pin** (2 per Knocker) | **Knocker** | old stone in the Outskirts (Stacks, seals) | ~5:00 → face 2 |
| 2 | **Heavy Pry bar** | **1 Pry bar** + 4 Crank pin + 20 Steel bar | **Crank pin** (1 per Old Knocker) | **Old Knocker**: a bigger, slower, tougher Knocker (the same model scaled ~1.4×; no new art). It also drops 2 Gudgeon pins | the Wilds, and Sumps older than 2 h | ~10:30 → face 3; a second bar opens the silent door |
| 3 | **Deep Pry bar** | **1 Heavy Pry bar** + 6 Bronze + 30 Steel bar | **Bronze** | **the Deadblock** (**one** surface Deadblock: killed once in Side 3, S3.12, for **2 Bronze**; it never comes back) and **its Deep kin** (1 each, in the Deep) | roaming at Falls/Wakes; the Deep | ~22:25 → face 4 |

**Make-it-hard:**
- A Heavy Pry bar costs a whole Pry bar: 6 Gudgeon pins (~3 Knockers) plus 4 Old Knockers. The silent door costs a second one.
- The Deep Pry bar costs one more Heavy Pry bar (so a third Pry bar's worth), plus 6 Bronze.
- **Bronze (a natural cap; GM v06 + Lead, 12-06; replaces "1 per kill, 2–3 roam"):** there is **one** surface Deadblock. Killed once in Side 3 (S3.12), it gives **2 Bronze** and never returns. Its kin live only below ground and at the S end. The S end's fight has **2 kin, 1 Bronze each**, and they don't return. So the surface gives **at most 4 Bronze**. The Deep Pry bar needs 6, so everyone takes **at least 2 from the Deep kin** (1 each). No invisible rule: there is simply no more Bronze up top.

### 2a. The Old Knocker: where it lives, and how you learn it without a marker (Lead's C3)

**Where it lives:**
- **The Wilds** (0.6–1.5 km): one per big old stone (Stacks, vaults), in place of one of the plain Knockers in that group.
- **Inside any Sump older than 2 h:** the camp's oldest Knocker grows into one. The Sump has to be left alone, which is a cost of its own, because it grows the raids.
- **Never** in the Outskirts or at home. From raid size step 5, a base raid can bring **one**, at most one per raid.

**How the player learns it (no markers):**
1. **The recipe tells you what.** Once face 2 is open, the Heavy Pry bar shows in the tree. Its Crank pin slot is greyed, and the item's picture is a big pin from a big knocking arm.
2. **The sound tells you where.** An Old Knocker knocks at **half the tempo, an octave lower**: a slow, heavy beat you can tell from the Knockers' double beat.
   - It carries **~500 m**, so standing at the edge of the Outskirts you hear it from the Wilds.
   - Pin it on your own map.
3. **It comes to you once.** At about 7:00–8:00, a step-5 raid can bring the first one to your wall. You see it, kill it, and it drops a Crank pin.
   - Then you know: big Knocker, slow beat, Crank pin.
   - (Make-it-hard: it hits walls 3× as hard.)
4. **The world shows it.**
   - Its stones carry deep gouges and cracked frost round the base.
   - Its tracks in the snow are twice the size and lead back to its stone.
   - A Sump with one inside has a slow beat under its usual noise.

**Numbers (draft):**
- HP 3× a Knocker; slower (0.7× speed).
- Its swing knocks you down (the same down as the Deadblock's grab, a shorter version).
- Drops: 1 Crank pin + 2 Gudgeon pins.
- Respawn: as for Knockers (the site warms again, at least 6 h).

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
| **Compass strip** (top of screen, only when outside the warm ring) | N/E/S/W, a **Home tick (direction only)**, and your pins | the one always-on homing aid (v02: no distance number, see below) |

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
   - The player compares it with how far they've walked; we never say "turn back now".
8. **The Pull (Side 3, existing): the late-game recall.**
   - It is earned, not given early.
   - In Sides 1–2, getting home is your job.

**Make-it-hard:**
- **No auto-path, no "time to home", and no distance number by default** (v02).

**Compass distance vs the plume (Lead's C4). Default: a Home DIRECTION tick only, no metres.**
- **Why:**
  - The plume already gives direction from ~1.5 km, and the beat gives it from ~600 m. A metre counter on top turns the COLD timer into easy arithmetic ("380 m at 6.75 m/s = 56 s"), which removes the tension the timer is for.
  - Valheim shows no distance number either: you judge it from the map and the land.
  - Make-it-hard.
- **How you still judge distance:**
  - **On the map**, which opens anywhere and shows you and Home, you can see roughly how far you are.
  - The plume looks smaller and the beat fainter the further you go.
  - Your own way lamps and pins are your yardsticks.
- **Why keep the tick at all:** without it, a whiteout or a fight that spins you round can lose you a whole trip, and that is the "lost to getting lost" the director wants gone.
- **Option (accessibility, off by default):** show the distance in metres.
- **In a whiteout** (Smoke stroke weather) the compass shows Home but not your pins, and the plume is hidden. You walk home by the beat and the shafts.

**Not markers (checked against the director's rule):**
- Everything above is either **yours** (pins, builds, lamps, tracks, the pile), **Home**, or **the world itself** (the beat, the plume, roads).
- Nothing points at a goal.

---

## 4. The Hands as build drones: one page (v02; the settlement's meters are parked)

**What they are:**
- They are our version of **Factorio's construction robots**: people on foot, not flying.
- You place **blueprint ghosts**. Hands carry the parts from storage and build them.
- They also **repair** and **pull down** what you mark.
- They need **warmth**: warmth is their range, as a roboport's area is a robot's.

**How you get them:**

| source | Hands | when (whole clock) |
|---|---|---|
| The first lost group, taken in at the end of Side 2 (Storyline v05) | 4 | ~10:30 |
| Rescued groups (found in the fog by their lamp and voices, then walked home or carried by the Line) | 2–4 each | Side 3, about one every 45 min |
| The town arriving (S4.2) | +12 | ~17:00 |
| **Cap** | **24** | the same 24 who man the wall slots in the final push |

**The Bunkhouse (the roboport):**
- **Research:** Bunkhouse, at ~10:30 with the first group.
- **Build:** 3 × 3 m; 20 Steel bar + 10 Stone + 4 Circuit.
- **Holds 6 Hands.** You need a bunkhouse with room before a group can join; until then they wait at the gate and don't work.
- **Its area** is the **warm area it sits in**: all ground warm and connected to it (the main R, plus the shaft warm strips and outpost-lamp circles that touch it).
- **A cold gap breaks the area.** An outpost on its own lamp needs **its own bunkhouse**.

**Build rate (draft; replaces the fear doc's "1 building per 6 s × Heart", section 6):**
- Hands work in **loads**: one fetch-and-place run.
  - A small building (belt, drill, wall tile, lamp) is **1 load**.
  - A big one (a station, a bunkhouse) is **3 loads**.
  - **A Face Fitting piece is 6 loads.**
- **One Hand does 2 loads per minute** (one per 30 s: walk at 4 m/s, fetch, place in 5 s, near its bunkhouse). It is slower at the far end of a long shaft strip.

| Hands | loads per minute | small buildings | when |
|---|---|---|---|
| 1 | 2 | 1 per 30 s | — |
| **a full bunkhouse (6)** | **12** | **1 per 5 s** | early Side 3 (4–10 Hands) |
| 12 | 24 | 1 per 2.5 s | late Side 3 |
| **the cap (24)** | **48** | **1 per 1.25 s** | Side 4, after the town arrives |

- **The Fittings job:** 4 faces × ~50 Fitting pieces × 6 loads ≈ **1,200 loads**. At the cap (48 loads/min) that is **~25 min**, which is the 20–30 min target.
  - The real limit, as in Factorio: a ghost waits (red) until its parts are in storage. If the factory can't keep up, the job runs longer, and that's the player's problem to solve.
  - With fewer Hands (e.g. 12, if the player skipped rescues) it is ~50 min. Rescuing people still pays.
- **Repair:** 25 HP/s per Hand, on anything damaged in the area, once the raid has gone.
- **Order:** repairs first, then the ghosts you placed, oldest first.

**What they can't do:**
- **No crafting.** They take finished items from any storage chest in their area. If the parts aren't there, the ghost waits (it shows red).
- **No hauling between areas.** They are not logistics robots; the Line and belts move goods.
- **No mining, no feeding the engine, and no working the lever.**
- **No work in a raid near them.** If raiders are within 20 m, they run to the bunkhouse until the raid there is over.
- **No fighting**, except in the final push.

**Their one need: warmth.**
- **The bunkhouse must stand in warmth.** If its ground freezes (the engine goes COLD and the frost reaches it, or its shaft or lamp dies), **its Hands stop** and shelter inside.
- They never die from it; they go back to work on the thaw.
- A Hand caught out on ground that freezes walks back to its bunkhouse.
- That's all: no food, no mood, no meters (Lead, 12-06).

**The final push:** every Hand takes a wall slot (up to 24 drawn) plus the 4–6 escort, all at **one flat fire rate**, with no meter modifiers.

**Where they matter by Side:**
- **Side 3:** blueprints + Hands make the long Lines, stations and outposts a planning job, not hours of placing.
- **Side 4:** the Face Fittings are built by Hands (Storyline v04's "the Hands build as a rate", now simply this).

## 5. Open questions
1. The material renames: Spall → Stone, Gudgeons → Gudgeon pin, Plug → Spark plug, Cam → Camshaft, Clip → Ammo clip. The GM has the last word on names.
2. Cutting Rime glass, Spall iron and Ash salt means each end's vault gives its Turnover part directly. OK?
3. Old Knocker as a scaled Knocker (no new art) for the tier-2 drop. OK, or should it be a different existing enemy?
4. ~~Compass distance~~ answered in v02: direction only by default; metres as an option.
5. (v02) Flagged names: Castings → **Flywheel castings**, Spirit → **Pitch spirit**? The GM decides.
6. (v02) The Hands' numbers (section 4) are first guesses for a bot run.
