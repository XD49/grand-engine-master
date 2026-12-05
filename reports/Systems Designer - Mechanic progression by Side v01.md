# Systems Designer: Mechanic progression by Side v01 (2026-12-06, DRAFT, nothing locked)

**Asked by:** the director's notes on Storyline v04, via the Lead. The GM writes Storyline v05 (mechanic layers) from this; cross-talk with the GM is open for this job.

**The frame (director, 12-06):**
- **Side 1:** factory + raids.
- **Side 2:** + the expedition (it's all about learning to go out).
- **Side 3:** + the settlement (the work is automatic, but you care for people's bodies and minds).
- **Side 4:** all three, optimised (deep expeditions, the train into the Deep, resources from all over the world).

**Rules:**
- Natural mechanics, like Minecraft.
- No scripted boss holds the Pry bar.
- No objectives and no map markers.
- The story comes from the places you unlock.

**Clock:** all hours here are on the **whole-game clock** (Storyline v04). Fuel v04 uses the factory-half clock; whole ≈ 2 × factory-half.

**Reuses:**
- Relics (Filings, Castings, Bronze), Wakes, Falls, Sumps and the Deadblock, as in Storyline v04.
- Nickel, Graphite and Mica in rings (`GM - Rare ore rings and the train ride v01.md`; Systems ring numbers 12-03). **Home has none** (director, 12-03).
- The COLD timer ladder and the Heat Sump (fuel v04).
- Heart and Dread (fear doc v01).

---

## 1. Knockers: a natural enemy type, and the Pry bar

### What a Knocker is
A big raider (6 raid points; placeholder art, no new enemy art). It carries a long bar of old dense iron and beats old stone with it, in time with your engine.

**Lore hook (for the GM):** it is knocking to be let in. It wants the heat it can hear behind the stone.

### Where Knockers tend to be
Like Minecraft, there are no hand-placed bosses. Instead there are **spawn rules tied to the kind of place**:

| place | Knockers | why there |
|---|---|---|
| **Old stone with heat behind it**: Stacks, sealed doors, causeway vaults, the split stack | **1 resident** per site from the Outskirts out; 2 in the Wilds; 3 in the Deep | they knock where heat is buried. The first Stack (~600 m) is simply the nearest big old stone, so the first Knocker is met there naturally, not by script |
| **Wakes** (fuel v04 / Storyline v04) | a Wake left alone for 30 min draws 1 Knocker. It kneels and knocks at the vent, and at 60 min the Wake seeds a Sump | it hears the new heat too |
| **Sumps** | 1 per Sump; 2 once the Sump is 2 h old | raider camps grow round old stone |
| **Base raids** | none before raid size step 3 (~3:30 whole). After that, 1 per raid at most, and only on the side with the loudest face | from Side 1's end, a raid can bring one, so the first one may come to you |
| **Home ring** | **never resident** | Home's old stone was opened long ago |

**Respawn:**
- A cleared site gets its Knocker back only when that site "warms" again: after you open a face or reach a fuel tier (the same trigger as a Wake), or **6 h** after it was cleared, whichever is later.
- This means you can't farm one site. You have to keep going further out.

**Tells** (no markers; see section 5):
- The knock is a dull double beat in time with the engine.
- You can hear it from about **300 m** away, and the sound is directional.
- It grows louder when you face it.

### What a Knocker drops: **Knock Iron** (draft name; the GM names it)
The Knocker's own bar, broken. It is old, dense iron that the engine can't smelt again (the Ancients' alloy). It is the only source.

| where the Knocker was | Knock Iron dropped |
|---|---|
| Base raid (from step 3) | 1 |
| Outskirts site or Wake | 2 |
| Sump | 2 + 1 per hour the Sump has lived (max 4) |
| Wilds | 3 |
| Deep (the bigger kin) | 5 |

### The Pry bar recipe
- **Pry bar:** 2 Knock Iron + 10 IronBar + 4 Gear. Made at any assembler. **Use: open the next sealed face.**
  - Make-it-hard: you need **two** Knockers' worth of iron (or one Sump Knocker), not one lucky kill.
- **Each further face needs a stronger bar.** The bar breaks in the seam when the face opens, so it is used up:

| bar (draft names) | opens | recipe | Knockers needed (about) | when (whole clock) |
|---|---|---|---|---|
| **Pry bar** | face 2 | 2 Knock Iron + 10 IronBar + 4 Gear | 1–2 | ~5:00 |
| **Heavy Pry bar** | face 3 | 6 Knock Iron + 20 SteelBar + 10 Gear | 3 (Wilds) | ~10:00–11:00 |
| **Great Pry bar** | face 4 | 12 Knock Iron + 30 SteelBar + 10 Nickel + 1 Castings | 3–4 (Wilds/Deep) | ~16:00 |
| **Seal Breaker** (the last seal in the Deep) | the Deep seal | 20 Knock Iron + 2 Bronze + 20 Nickel | 4 Deep kin | ~21:00 |

### Side 2+ recipes that ask for more Knock Iron
Knock Iron becomes a steady sink, so Knocker hunting is a loop and not a one-off:

| recipe | Knock Iron | Side |
|---|---|---|
| **Wall Gate** (a gate in a steel wall) | 1 | 2 |
| **Heavy Flywheel** (COLD timer 900 s) | 4 | 2 |
| **Outpost Anchor** (claims a Wake; see section 3) | 2 | 2 |
| **Great Flywheel** (1200 s) | 8 | 3 |
| **Hand's Crank Frame** (lets the Hands work a face; Side 3) | 3 per face | 3 |
| **Rail Spike set** (per 100 m of rail beyond the Wilds) | 1 | 3–4 |
| **Gun wagon** | 10 | 4 |
| **Face Fittings** (each) | 2–4 | 4 |

**Total need:**
- **Side 2:** ~15 (about 7–9 Knockers).
- **Side 3:** ~40.
- **Side 4:** ~100+, which needs Deep hunting or train-borne sorties.

Make-it-hard: **Knock Iron stacks to 10** and weighs as much as a stack of 20 bars (slower sprint, see section 2). You can't carry home a big haul on foot.

---

## 2. The first trip out is for ORE: Graphite

**Which ore:** **Graphite** (in the Ancients' lore, "the black that makes iron hard").

**What it does:** Graphite + iron makes **steel**: `2 IronBar + 1 Graphite → 1 SteelBar` at a **Steel Pot** (fed by the engine's heat, 6 s). Steel is the next gate for almost everything:
- the Long Shaft;
- the Heavy Flywheel;
- the Heavy Pry bar;
- steel walls;
- the Wide Sump;
- outpost Anchors.

This replaces the old "Graphite for bearings only" use. Bearings can still use it later.

**Why the Home ring can't supply it:**
- Home has only iron, copper, coal and stone (director 12-03: "Home has none").
- The Ancients mined near home first, so the near seams were emptied long ago. This is a visible tell: there are old empty pits in ring 2 with black scree at the bottom, enough for 5–10 Graphite by hand and nothing more. They show the player what Graphite looks like.
- Coal can't stand in: it's too dirty, and steel made with it cracks. (One player-facing plate shows a cracked bar next to coal.)

**Where:**
- **Thin Outskirts seams**, 150–250 units each, **200–600 m** out, 4–6 at a time.
- In the direction of the face that is richest in Graphite, the nearest seam is ~250 m out. In the other directions it is ~400 m.

**When:**
- The need starts at **~4:00 whole** (fuel v04: the Flywheel is at 1:30 factory-half = ~3:00 whole). The next techs on the tree (Long Shaft, Heavy Flywheel, steel walls) show Graphite in their cost, greyed out with a "?".
- The first trip happens at **~4:00–4:30**.
- This is the hinge from Side 1 into Side 2: the player leaves because the tree points outward, not because of a quest.

**The first trip, in numbers:**
- At this point the COLD timer is 600 s (Flywheel).
- Going 250 m at a 6.75 m/s sprint takes ~40 s each way. Mining 60 Graphite by hand takes ~2 min.
- Carry: Graphite stacks to 20 and you have 3 free slots, so **60 per trip**, and a full pack slows your sprint by 25%.
- Whole trip: **~4–5 min**, plus any fight. It fits in the timer with room for one raid. That's the right first-trip pressure.
- The first Heavy Flywheel (20 SteelBar) needs 20 Graphite. The first 100 m of Long Shaft needs ~14 SteelBar. So you make **3–4 hand trips** before an outpost pays.
- Make-it-hard: a seam has 150–250 units, so a second seam is needed by about trip 4.

**On the way (natural, not scripted):**
- The first Stack (~600 m) is past the nearest seam, and its knocking is audible from the seam.
- That's how the first Knocker is found: by sound, while out for ore.

---

## 3. Side 2 expedition needs: outside-only materials and what each unlocks

Everything in the table comes **only from outside the Home ring**. Each one opens one of the four things the director named: more raid resource, outposts, base expansion and walls.

| material | where (ring) | how you get it | what it unlocks |
|---|---|---|---|
| **Graphite** | Outskirts thin seams (200–600 m) | by hand, then an outpost drill | steel → **walls** (Steel Wall 2 SteelBar/tile), the Long Shaft, the Heavy Flywheel |
| **Knock Iron** | Knockers (section 1) | kill | the Pry bar → **base expansion** (face 2 = a new build front + new sockets); Wall Gates; Outpost Anchors |
| **Pitch** | Wakes, and seeps at 250–500 m | a Seep Tap at a Wake | fuel T2, R 105 → **base expansion** (bigger warm radius); Warm Halt burners |
| **Filings** (Relic) | Wakes (15–25 each) | clear and tap | research past tier 1; the **Outpost Anchor**; the Heat Sump |
| **Castings** (Relic) | Sumps cleared (4–8), Falls | fight | **raid resource**: tier-2 turrets, call-down shells, the Wide Sump |
| **Scrap** (raid drop, draft name) | raiders, everywhere | kill | **more raid resource**: from Side 2, the **Scrap Rack** (Graphite steel + 2 Castings) turns Scrap into Gear and ammo. Outside raiders drop 2× the Scrap of base raiders, so going out pays for the defence at home |
| **Mica** (thin, only on the Mica face's wedge) | Outskirts | by hand | **walls**: the **Wall Lamp** (sees through fog, +50% turret range at night); later Magneto II |

### The four unlocks, in order (whole clock)

| unlock | needs | when |
|---|---|---|
| **Walls** (Steel Wall, Wall Gate, Wall Lamp) | Graphite steel + 1 Knock Iron per gate + Mica per lamp | ~5:00 |
| **Base expansion** (face 2 opened, Pitch R 105) | Pry bar + Pitch | ~5:00–6:30 |
| **Outposts** (see below) | Outpost Anchor (2 Knock Iron + 10 Filings + 10 SteelBar) on a claimed Wake or seam; then a drill + a Warm Halt (Pitch burner, R 20) | ~6:00–8:00 |
| **More raid resource** (Scrap Rack, tier-2 turrets) | Castings + Scrap | ~7:00 |

**Outposts:**
- An outpost works only inside a Warm Halt. Away from you it runs as a rate (Factorio-style).
- Getting goods home: on foot, then by the trolley (Storyline v04 S2.7).

---

## 4. One ladder per mechanic, across the four Sides

| mechanic | Side 1 (0–5 h): factory + raids | Side 2 (5–11 h): + expedition | Side 3 (11–17 h): + settlement | Side 4 (17–24 h): all, optimised |
|---|---|---|---|---|
| **Factory** | hand crank → coal → drills, belts, copper, research (Plug/Cam) → shafts → pressed coal → the Flywheel (600 s) | steel (Graphite) → Long Shaft → Pitch (R 105) → face 2 → Heavy Flywheel (900 s) → Spirit at the end (R 130) | the Hands run lines as a rate; Great Flywheel (1200 s); face 3; Nickel parts; trains (gun wagon later) | Primer (R 170); face 4; Face Fittings (planned by you, built by the Hands); rich Deep seams feed a face's load |
| **Raids** | Siphons + Glowplug hunters; size steps 1–3; turrets; Heat Sump (~4:00); the first raid Knocker at step 3+ | Sumps grow raids (+10%/h, max +50%); walls + gates + lamps; Scrap Rack; call-down shells (Castings) | raids hit outposts and Lines too (raids ignore trains); the Hands man wall slots; Dread rises with losses | stroke steps (each stroke +1 raid size); the Deadblock's kin; the final push (12 pushes, everyone fights) |
| **Expedition** | none planned; ring-2 empty pits show Graphite; the knocking is heard from the yard edge late in the Side | **learn to go out:** Graphite trips → the first Knocker at the Stack (heard, not marked) → Wakes → outposts → Falls (after loud nights) → the trolley; trips sized by the COLD timer (600 → 900 s) | longer trips to find the lost; rescue sorties (Loads); the Throw + the Pull; Wilds Knocker hunts for Knock Iron | **deep:** the train into the Deep (fixed-track set piece + free rail elsewhere); Deep kin for the Seal Breaker; resources from every wedge (Nickel, Graphite, Mica rich seams); the Smoke creep makes the last trips urgent |
| **Settlement** | none (alone) | the lost appear at Falls and Wakes; taking them in = heat load (Storyline v04 S2) | **care:** body (warmth: each hut must be covered; food; rest) and mind (Heart / Dread meters, Tunings, Loads); the Hands work automatically at 1 building per 6 s × Heart | everyone works and fights; Heart sets the fire rate in the final push; Dread 60+ jams guns; tuned well, the settlement runs itself |

**Make-it-hard checks:**
- Every Side adds a mechanic and keeps the earlier ones live. Raids never stop and the COLD timer never goes away.
- Each new layer is gated by an **outside-only** material, so you can't skip the expedition.
- Nothing is a one-off chore: Knock Iron, Graphite and Castings each have a sink in every later Side.

---

## 5. How the player finds things without markers (tells in the world)

**The map:**
- The map shows only **what you have seen** (fog lifts as you walk). Climbing a high place (a Stack top, a rim) reveals a wide circle.
- **No icons appear on their own.** The player may drop their own pins: they are the player's marks, not objectives.

| what | tell | range |
|---|---|---|
| **Graphite** | black glittering scree on the snow; snow melts slightly darker over it; old empty pits in ring 2 teach the look | seen at ~40 m; pits at Home |
| **Nickel** | green-grey stain in the frost; rocks ring faintly when you walk on them | ~40 m |
| **Mica** | silver flakes that flash when the sky light moves | ~80 m on bright days |
| **Pitch / Wakes** | steam columns over the fog; ice splitting (a loud crack heard on the map side); lights coming on in the fog | ~400 m (steam over fog) |
| **Knockers** | the double knock in time with the engine; frost shaken off old stone near it | ~300 m (sound) |
| **Sumps** | raiders kneeling in rings; a brown haze; Siphon tracks in the snow leading to it | tracks from ~100 m |
| **Falls** | a slow cold-blue streak out of the Smoke after a loud night; the crater glow lights the fog from below | whole bowl (sky) |
| **The lost** (Side 3) | a lamp swinging low in the fog; a voice on the wind; footprints that end | ~150 m |
| **Old roads** (causeways) | straight raised lines under the snow, with bearing blocks every 20 m; they always lead to a seam, a Stack or a seal | follow them |
| **Sealed faces** | frost thicker on a sealed face; when you hold enough for a Pry bar, the seam on it creaks at night | at the engine |
| **Places** (story) | high lamps on Stacks, lit with no one there; seen from any high point | ~1 km |

**Carvings** (pull 1 in v04):
- They stay, but only as **pictures of places** (no text, no arrow). The player chooses to go.
- A new plate appears when a place becomes reachable, e.g. "a stack with a lamp" after the Flywheel. It is never a task list.

**Engine sounds as a guide:** from Side 2, the engine's beat changes a little when you face a place with buried heat (a Wake to be, a seal). It's a soft "warmer / colder" game, only within shaft reach + 300 m.

---

## 6. Changes from Storyline v04 (for the GM; PROPOSED)

| Storyline v04 | v05 suggestion |
|---|---|
| S1.17–S1.19: you go out to the Stack, and a Knocker guards it | You go out for **Graphite**. The Stack's knocking is heard from the seam, and the Knocker lives there naturally. Its Knock Iron (2), plus 0–1 more, makes the Pry bar at home. |
| The Pry bar comes from a boss | The Pry bar is **made** (section 1). Any Knocker's iron counts. A raid Knocker at step 3+ can start it early. |
| The second Knocker holds the second Pry bar | The Heavy Pry bar needs 6 Knock Iron from Wilds Knockers. The rim Stack still has residents (the place stays a story place). |
| Expedition pulls start in Side 1 | Side 1 = factory + raids only. The first trip (~4:00–4:30) is the bridge into Side 2. |

---

## 7. New knobs (draft)

| knob | value |
|---|---|
| `knocker_hear_m` | 300 |
| `knocker_resident_per_site` | 1 / 2 / 3 (Outskirts / Wilds / Deep) |
| `knocker_respawn` | the site warms again (face or fuel tier), min 6 h |
| `knocker_raid_from_step` | 3 (max 1 per raid) |
| `knockiron_drop` | raid 1 · Outskirts 2 · Sump 2 + 1/h (max 4) · Wilds 3 · Deep 5 |
| `knockiron_stack` | 10 (counts as 20 bars of weight) |
| `steel_pot` | 2 IronBar + 1 Graphite → 1 SteelBar, 6 s |
| `graphite_pit_home` | 5–10 by hand (ring-2 empty pits) |
| `carry_slots_free` | 3 × 20; a full pack = −25% sprint |
| `wake_knocker_draw_min` | 30 |

## 8. Open questions
1. Is Graphite (for steel) the right first-trip ore, or should it be Nickel? My pick: Graphite. Steel is the next gate, and carbon is the most natural "why".
2. Does the Pry bar break when used (consumed), or does it stay and need upgrading? My pick: consumed. That keeps Knocker hunting alive as a loop.
3. Raid Knockers from step 3 can let a strong player open face 2 without leaving home. My pick: keep it, but a raid gives only 1 Knock Iron, so you still need a trip or a second raid Knocker.
4. Should the engine's "warmer / colder" beat stay? Some may read it as a hidden marker. My pick: keep it, but only within shaft reach + 300 m, so it never finds things far out for you.
