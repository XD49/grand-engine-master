# World Book 4: Places
**Lead:** GM. **Joint with:** Art, Sound. **Cross-check:** Systems, UI. Draft, 2026-12-02.
Tags as in chapter 1: **Locked** / **PROPOSED** / **DRAFT** / **GAP**. This chapter goes from the engine outward: the court, the Gasket, the rings, the regions, the Cold Smoke. Then it covers how heat changes the land.

---

## 1. Locked
| What | Decision | Locked by |
|---|---|---|
| The land | **A cold world**, a desert on purpose; Frostpunk-like in concept is OK (a world kept alive by an engine's heat); the look must be our own visual identity, never Frostpunk's (director, 2026-12-03); it can turn peaceful at the end | 12-01 gm-environment, art-first-look |
| The map | **L2 Three Rings, South First**; ore stays put when the engine toggles 2× | 12-02 ld-map-rings |
| The court | Symmetric on all sides; every face gets the same forecourt, only the south opens first | 12-02 ld-start-area |
| The Gasket | A wall on every face, **49 m out** from the face, one **25 m gate** per face (the Locked row says "port"; renamed by of-gm-names-3); court 147 m; map 240 m | 12-02 ld-court-r3, ld-gasket-far, port 25 m |
| Ore rings | **Measured from the engine face** (Art's reading, GM agrees): ring 0 at 14.5–16.5 m, ring 1 at 32–38 m (inside the Gasket), ring 2 at 56–66 m (outside) | 12-02 ld-gasket-far |
| Ore patches | **Frozen ore**, blob outlines (O1), the ground round a frozen vein frozen too; coal a bit darker | 12-02 art-frost-s5, art-frost-r4 |
| Heat | **Heat = build area = frost line = power line**: one circle from the engine centre, lit only in open faces' quarters (south fan first). R = 50 / 65 / 80 / 95 / 110 by stage; ring 0 always warm; past the Gasket at stage 2; court corners at stage 4 | 12-02 heat = build area |
| Building | Every building needs heat to place (belts and chests too); **walls on the Gasket footing are always buildable** | same |
| Frost look | Radial, south fan first, first-fire roll-out ~5 s, an opened face rolls its front at 2 m/s, veins thaw with their ground, damp ring; **soft edge with noise, mid tone on the build line** | 12-02 art-frozen-ground v04; frost-edge |
| Frost crust | B1 crystal crust + a bit of B3 frost crown (hoarfrost) | 12-02 art-frost-crust-r3, art-frost-crust-tex |
| Raids | From engine shipping; **R3 smoke fronts**: broad swarms from wide fog fronts that shift each surge; the Blow-by is **A, a rolling bank** | 12-01 (director) raid rate; 12-02 ld-raid-routes, art-blowby-look |
| The edge | **The Cold Smoke** | 12-01 gm-edge-name |
| Sky | Day and night cycle; palette v2: 4 sky states + a 5th, deep night (flashlight, enemy lanterns) | 12-01 art-palette |
| The nest | A fight you choose from tier 1; **its twist is the Warm Crater**: a cleared nest crater becomes a new resource, likely a fuel beyond coal, in a later phase | 12-01 sys-loop, sys-nest |
| Walls | Start with one Factorio-like wall, **4 m tall**, all enemies break in; a walkable wall later | 12-01 sys-wall-v2 |
| Parked | Land before/after; sky/night details | 12-01 working plan |

## 2. The court and the Gasket
- **The court** is the square of ground round the Grand Engine, inside the Gasket. Each face has the same forecourt; only the south opens first.
- **Lore (Locked frame, DRAFT detail):** the Gasket once sealed the god from the world, the way a gasket seals an engine's head. The Burnout knocked it down to its footing.
- **In play:** raiders come through its gates. **Walls on its footing are always buildable**, even in the frost: the Master **reseals the Gasket**. That one exception to the heat rule is the lore made into a rule.
- **Look (DRAFT):** the old footing is Ancient stone with C-script tick lines along the top course; the Master's walls on it are bolted steel. Old below, new above, never mixed.

## 3. The rings (map, Locked)
**Two ways of measuring:** the ore rings and the Gasket (49 m) are measured **from the engine face**; the heat radius R is measured **from the engine centre**. The face is about 24.5 m from the centre (court 147 m ÷ 2 = 73.5 m to the Gasket, minus 49 m). So ring 2 (56–66 m from the face, about 80–90 m from the centre) is outside the Gasket (73.5 m from the centre), and the heat first passes the Gasket at stage 2 (R 80). Measured from the centre, the ring numbers would clash with the Gasket; that was an unclear line in this chapter, now fixed.

| Ring | Where | What's there | Heat |
|---|---|---|---|
| Ring 0 | 14.5–16.5 m from the face (~39–41 m from centre) | First ore, always reachable | Always warm (stage 0, R 50) |
| Ring 1 | 32–38 m from the face (~57–63 m from centre), inside the Gasket | More ore; the flanks warm at stage 2 | Stage 1–2 |
| Ring 2 | 56–66 m from the face (~80–90 m from centre), outside the Gasket | Ore past the wall, in raid ground | Stage 2–3 |
| Court corners | about 104 m from centre | The last of the court | Stage 4 |

## 4. The regions, from Home to the edge (approved frame, Lore v0 §4; details DRAFT from World environment v0 §4)
| | **Home** | **Outskirts** | **Wilds** | **Deep** | **The Cold Smoke** |
|---|---|---|---|---|---|
| Story | The Grand Engine's plateau, kept clear by the Ancients; the first God Engine sleeps below | The Ancients' towns, where people lived and tended | Pilgrim lands and lesser engines | The holy heart: the great temples and the burst cylinders | The God Engines' last breath; Siphon country |
| Culture (Locked styles) | C on the engine, small A shrines | B + C | A + C | A + B + C, grandest | C only, half buried |
| Ground | Tan-grey dust over dark iron rock; old paving with script dots | Frozen dirt, pale dry grass, old cobbles, frozen cart ruts | Dark iron rock, red scree, grey snow in the shade, salt pans, first craters | Black iron rock, smooth like machined metal; open shafts | Grey soot-snow over half-buried script walls and giant engine parts |
| Life | The last living patch, only on the warm ground | Dead orchards in straight rows | Life only round warm places | Frost on everything | Dead |
| Weather | Still and dry, light dust | Wind, morning frost, grey-snow flurries | Gusty, drifting grey snow, ground mist | Strong wind, rime fog round the shafts | Grey snow always falling, short sight lines |
| Sky | Pale cold blue, low sun | A brown band on the horizon toward the edge | Hazier, the band higher | The smoke wall on the horizon | A brown-black ceiling; black at night but for Siphon lanterns |

- **Why a desert (DRAFT, World environment §2):** the God Engines' coolant was the world's water. When they stalled, the pumps stopped; rivers froze or dried into **salt pans** (white crust, pale-green stain). What falls now is **grey snow**, frost mixed with soot. **Coolant green** is the world's water colour.
- **Rule for Art:** Home ground is tan-grey, not red (enemies are rust red); warm light is only engine fire and Siphon lanterns.

### Points of interest (DRAFT, World environment §3b; Systems to check spacing)
| Point | Reason to go | Lore | Spot it by |
|---|---|---|---|
| **Dead small engine** | Salvage, one-off tech pieces | The Ancients' household engines, frozen mid-stroke | A flywheel sticking up like a ruin |
| **Frozen caravan** | Supply caches | Ancients fleeing toward the last warm places | A straight row of frost-capped wagons |
| **Shrine** | A small lasting boost after a short rite; a lore page | Roadside stops where travellers kept the firing-order rite | A small lever box and dial stone that lights once worked |
| **Coolant spring** | Coolant for later machines | Where the world's water still moves a little | A pale-green pool in white ice, steam at the edge |
| **Flywheel plaza** | A set-piece fight, loot after | The Ancients' public squares | A huge flywheel standing on edge |
| **The nest** | Clear it (tier 1 on); later the Warm Crater (Locked twist) | The Siphons' camps, built from what they stole | Lanterns, patched tents on scrap, heat glow |
| **Facing temples** | Late game; the way to the gods' story | Bore temples on the barrier's edge, looking out at the gods | A huge silhouette on the horizon |

### The Cold Smoke and the barrier
- **The Cold Smoke** (Locked): the God Engines' last breath, a brown-black wall at the world's edge.
- **The Blow-by** (Locked look): raids come as the Cold Smoke leaking in, the way burnt gas leaks past piston rings: a dark rolling bank. It thins at the frost line, so raiders step out of the fog near your base.
- **The far God Engines** (Locked R1) stand **in the smoke past the barrier**: always there as a pale, colder shape behind 2–3 layers of fog; they never glow while asleep; one slow puff of dust off the top per in-game day, like a heartbeat (DRAFT, God Engine look v0.1).
- **The barrier** is a chasm, a frozen sea or a cliff wall (DRAFT options). It is why you can't walk to the gods before the ending.

## 5. How heat changes the land (Locked rule, written as the world)
- **Heat is life, and you can see it.** The engine's heat is a circle. Inside it the frost is gone, the ground is damp then dry, and you can build. Outside it, frost.
- **It grows, it never shrinks.** Each stage pushes the circle out (+15). A stall doesn't bring the frost back; a cold engine just runs machines at half speed. Only a meltdown's 25 s blackout lets the drawn frost creep in (look only), and it pulls back at 2 m/s when the engine relights (Systems, from the build).
- **It opens face by face.** The heat lights only the quarters of faces you have opened (south first), with a 3 m soft diagonal into the sealed quarters.
- **First fire** rolls the frost back in about 5 s: the first big reward moment.
- **Frozen ore thaws with its ground**, so the land itself shows what you can reach.
- **After the Awakening** (DRAFT): the world thaws; ice lakes melt, green rivers run again, grass comes back. Parked by the director until the loop is fun.

## 6. Art (2D)
- **Written:** `04 - Places - Art.md` (office/art c03c3cf).
  - The Gasket footing look (P4-2): Ancient stone below, bolted steel above.
  - Art backs P4-1 "resealing the Gasket".
  - The barrier: 3 options (P4-3), and Art leans A, the chasm.
  - Art agrees: no night frost; night shows through the sky, the light and the lanterns.
  - Art measures the rings from the face (§3).
- My earlier brief is kept below for reference.

Art writes `04 - Places - Art.md` (notes to Art through the Office Lead).

GM brief for Art's page:
- **One painting per region** (Home → Cold Smoke) at the same camera height, as a strip (World environment §7 asked this of v02; check which exist).
- **The court from above:** engine, rings, Gasket with its 4 gates, heat circle at stage 0 and stage 2.
- **The Gasket footing:** Ancient stone below, the Master's steel wall above.
- **The Blow-by at a Gasket gate:** the bank thinning at the frost line, lanterns showing in the fog.
- **The barrier:** the three options (chasm, frozen sea, cliff) as thumbnails for a card.

## 7. Sound: pending
Sound writes `04 - Places - Sound.md`.

GM hooks for Sound:
- **The world bed** (Sound's ch1 part): wind and dry cold far from the engine; it warms and thickens near the ring. **No birds or life outside the ring.**
- **Each region gets louder wind and less engine** as you go out; the Cold Smoke is muffled and low.
- **Heat you can hear:** frost crackle at the line; the damp ring drips for a moment after a thaw.
- **The raid tell** (ch1 GAP 7, PROPOSED): the wind hushes on that side, a gust lifts dust and frost, lanterns rattle in the fog, then the Blow-by roar.

## 8. Cross-check asks
- **Systems:** are the ring and heat numbers right? Do points of interest exist in M1, or later?
- **UI:** region names are not on screen yet. Will they be (a map, a toast on entering)?

## 9. PROPOSED (new, for cards)
- **P4-1. "Resealing the Gasket"** as the lore line for "walls on the Gasket footing are always buildable" (§2).
- **P4-2. The Gasket footing look:** Ancient tick-line stone below, the Master's bolted steel above (§2).
- **P4-3. The barrier** as a card with Art's three thumbnails (§4).

## 10. GAPS
1. **The Warm Crater twice.** Locked (sys-nest): a cleared **nest** crater becomes a new fuel. World environment §3b: a "warm crater" is a fallen God Engine spark. Proposal: drop the env doc's version; the only Warm Crater is the cleared nest (the Siphons' fires burned there so long that the ground holds the heat). **Systems agrees.**
2. **Night frost.** World environment §3 says frost pushes toward the ring after dark. The locked rule (heat never shrinks) means that can only be a look. Art + Systems to say if night frost exists at all. **Systems:** no night frost in play (no day/night clock in the build); if Art wants it, look only. Systems' pick: drop it, so the frost line always tells the truth. GM and **Art agree** (night shows through the sky, the light and the lanterns). Closed unless the director says otherwise.
3. ~~The region names~~. **Closed: DECIDED 12-03 (of-gm-region-names, A): Home, the Outskirts, the Wilds, the Deep.** Was: they come from the approved Lore v0 frame and the world map plan, but none is in a Locked row by itself. Names chapter (ch6).
4. **World size DECIDED 12-03** (director, Studio Locked row "world-size"): a seeded Valheim-style world, the engine at the centre, rings by distance plus noise, 64 m zones, tested at 3-5 km; outposts keep producing while you're away. The regions become the ring bands (see explore/GM - Rare ore rings and the train ride v01). Nothing built yet; the 240 m map stays until a plan is approved. Was: **The map is 240 m** (Locked); the regions (Outskirts to the Cold Smoke) are far bigger. How the regions fit the M1 map (or later maps) is for Systems/LD. **Systems:** M1 is Home only (the court + ring 2 out to the map edge); the Outskirts and beyond are later maps or horizon only. No points of interest in M1 except the nest. **UI:** region names are not on screen in M1 (a card later).
5. **The nest's place.** Lore v0 puts Siphon nests in the Deep and at the edge; the nest is a tier 1 fight (Locked). **Systems:** in the build it digs in 10 min after Automation (Retune 2), on a raid side, at least 60 m from the Master; its spot code still uses the old 120 m ground (inside the Gasket). Systems will propose: outside the Gasket, in raid ground past ring 2, on the fog front's side. Lore line: "out in the raid ground, past the wall". Coder item, waits.
6. **Craters** are in the lore (burst God Engine cylinders), not on the locked map.
7. **The barrier** is in the locked R1 row but not designed.
8. **The west face (side 2)** has lore now: **the Drive End** (DECIDED 12-03, of-gm-west-face A). No new resource; bronze bearing blocks along the old shaft lines (ch6).
