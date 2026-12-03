# Mechanist: World environment v0 (task #22)

Grand Mechanist, 2026-12-01. Status: **cold world LOCKED** (gm-environment, 2026-12-01; Frostpunk-like in concept is OK (a world kept alive by an engine's heat); the look must be our own visual identity, never Frostpunk's (director, 2026-12-03); the world turns peaceful at the end). Names updated to God Engines. Builds on the approved Lore whole picture v0.
Director's ask: "Can we design the environment too? Are we in a desert? What should this world look like?" Cold is liked; a desert only if it is on purpose.
Pictures: `reports/board/img/Mechanist - world cross-section.png` (mine, a diagram). Paintings per region come from Art (ComfyUI first look v02).

## 1. The answer in one line
**Yes, a desert, on purpose: a cold desert.** The world is dry because its water stopped moving, and cold because its fire went out. The only warm place is the ring around your engine.

## 2. Why it is a desert (the lore reason)
- The God Engines ran the world's weather. Their heat drove the winds, and their **cooling system moved the water**: the Ancients' rivers were the God Engines' coolant, pumped round the land and back.
- At the Fall the God Engines stalled. **The pumps stopped.** Rivers froze in the hills or dried into **salt pans** (white crust with a pale green stain, like dried coolant).
- No heat means little rain or snow. What does fall is **grey snow**: frost mixed with the God Engines' soot. It thickens toward the edge.
- So the land looks like a real high cold desert: dust, bare rock, salt flats, frost, thin wind. Real places to look at: the Gobi in winter, the Tibetan plateau, the Atacama altiplano.
- **Coolant green** is the world's water colour: frozen lakes are pale green-white ice. Art note: keep the ice pale and dull so it never clashes with the bright green "being mended" glow.

## 3. One rule that everything shows: the warm ring
- A running engine keeps a **warm ring** around it: thawed ground, dry grass, breath you can't see. Outside it, frost.
- **It is gameplay you can read at a glance.** If the engine stalls, frost creeps in from the ring's edge within about a minute and the Driver's breath shows. Relight it and the frost pulls back.
  - **SUPERSEDED (2026-12-02, Systems from the build):** a stall does not bring the frost back; machines just run at half speed. Only a meltdown's 25 s blackout lets the drawn frost creep in (look only), and it pulls back at 2 m/s on relight. See World Book ch1 GAP 6.
- **Day and night (locked sky cycle):** nights are colder, so frost pushes toward the ring after dark and pulls back at dawn. Dusks are long and orange.
- **Waking arms grows the ring.** Each side you open pushes the frost line further out, so the player sees their progress in the land itself.
- **The ring on a clock** (Systems' numbers, Loop v3 + bot runs R1b/R1c, first-time player; the bot is ~30% faster):
  | When | What the player does | The ring |
  |---|---|---|
  | 0:00–0:02 | Cold open, all by hand: mine, feed, crank. No raids (raids come only from shipping). | None. Deep frost on everything, breath shows. |
  | ~0:01–0:02 | **First ignition** (the tutorial's first burn) | **First heat:** frost melts back a small ring round the engine. The first big reward moment. |
  | 0:05–0:27 | Tier 0 machines; first drill line ~0:05; first raid ~0:10–0:12, then every ~8 min | Small ring; still breathes in and out with stalls and night. |
  | ~0:40 (bot 0:27) | **Automation**: the engine runs itself | Ring grows, step 1. |
  | ~2:00–2:10 | Tier 1 complete (east breach ~2:15) | Ring grows, step 2. |
  | Later | Each side woken | Ring grows a step per side (see above). |
  - So phase 0 is **not** long: deep cold by hand is only the first 1–2 minutes. That is on purpose: a short, harsh open makes the first heat land.
  - Art gets two fixed before/after pairs: before vs. after first ignition, and the ring at Automation vs. at tier 1.
- **After the Awakening the world thaws:** ice lakes melt, green rivers run again, grass comes back. The open world after the ending looks different from the one you fought through.

## 3b. Points of interest: why exploring is worth it (answers art-first-look "barren land")
Every one has a **reason to go** (loot or power), a **lore hook**, and a **look you can spot from far off** (smoke, glow, silhouette), so the cold desert reads as a map of places, not empty ground.
| Point | Where | Reason to go (game) | Lore | Look (for Art) |
|---|---|---|---|---|
| **Warm crater** | Outskirts, Wilds | Rich fuel deposit; a small warm zone where stalls are slower | A God Engine's spark that fell in the Fall and still smoulders | Steam column, moss ring, dark wet ground in the frost |
| **Dead small engine** | Everywhere, thicker further out | Salvage: Old Parts, one-off tech pieces | The Ancients' small household engines, frozen mid-stroke | Rusted block half buried, flywheel sticking up like a ruin |
| **Frozen caravan / wreck field** | Outskirts, Wilds, on old roads | Supply caches (ore, belts, ammo) | Ancients fleeing toward the last warm places | Line of wagons and haulers in a straight row, frost-capped |
| **Shrine** | Along old roads | Small lasting boost after a short rite (crank it, light it); lore page | Roadside stops where travellers kept the firing-order rite | Small lever box and a dial stone; lights up once you work it |
| **Coolant spring** | Wilds | Coolant for higher-tier machines; a place to build out | Where the world's water still moves, a little | Pale-green open pool in white ice, steam at the edge |
| **Flywheel plaza** | Wilds, Deep | A fight arena: a set-piece raid or boss guard; loot after | The Ancients' public squares round a great flywheel | Round paved plaza, a huge flywheel standing on edge in the middle |
| **Siphon nest** | Deep, edge | Clear it to stop raids from that side; stolen fuel to take back | The Siphons' camps, built from what they stole | Lanterns, patched tents on scrap, heat glow; reads at night |
| **God Engine temple** | Deep, far landmarks | Late-game goal; the way into the God Engines' story | The temples of the many God Engines, now cold | Huge silhouette on the horizon, seen from Home: gives the map a direction |
> **OPEN (2026-12-03, GM):** "warm crater" here (a fallen spark) is not the Locked Warm Crater (a cleared nest that becomes a fuel, sys-nest; tier 3 fuel = Clinker, PROPOSED). Both readings are logged in World Book ch4 open item 1. Not fixed here; it waits on that answer.
- **Spacing rule (draft, Systems to check):** something worth seeing every ~30–60 s of walking; a big landmark always on the horizon.
- **Before/after:** each point changes after the Awakening (craters cool into lakes, springs become rivers, plazas fill with grass), so the ending shows on the same map.

## 4. Region by region, from Home to the edge
Temperatures are a feel guide for Art and Sound, not numbers shown in the game.
| | **Home** | **Outskirts** | **Wilds** | **Deep** | **The edge** (name on the names card) |
|---|---|---|---|---|---|
| Ground | Packed tan-grey dust over dark iron rock; ore veins show as streaks; old paving with script dots round the engine | Frozen dirt, pale dry grass, old cobbles and gear plazas, frozen cart ruts | Dark iron rock and red scree, grey snow in the shade, salt pans, the first craters | High plateau of black iron rock, smooth like machined metal in places; open shafts | Deep grey soot-snow over half-buried script walls and giant engine parts |
| Biome | The last living patch: dry grass tufts and lichen, only inside the warm ring | Cold steppe; dead orchards in straight rows (the Ancients planted them) | Cold rock desert; life only round warm craters (steam, a moss ring) | Frost desert: hoarfrost on everything | Dead |
| Weather | Still and dry, light dust | Wind, morning frost, light grey-snow flurries | Gusty wind, drifting grey snow, morning ground mist | Strong wind, frequent grey snow, rime fog round the shafts | Grey snow always falling, smoke fog, short sight lines |
| Sky | Clear, pale cold blue, low sun; at night stars and engine glow on the smoke | Same blue; a brown band on the horizon toward the edge | Hazier; the sun dimmer; the brown band higher | Dim; the sun a pale disc; the smoke wall stands on the horizon | No sun: a brown-black ceiling; rust glow by day, black at night but for Siphon lanterns |
| Feel (day / night) | +8 °C / −2 °C (warm ring stays above freezing while the engine runs) | 0 / −8 | −5 / −15 | −15 / −25 | −30 and below |
| How the cooling shows | Frost creeps in when the engine stalls | Dry canals (the God Engines' coolant channels): white salt lines, green-stained stone | Frozen green streams; dead small engines rimed with frost | Rime on the giant temples, icicles from bore-tower lips, frozen oil seeps | Everything rimed; colour drains to grey |
| Culture (locked) | C on the engine, small A shrines | B + C | A + C | A + B + C, grandest | C, half buried |

## 5. Options for the director (the card)
| | **A. Cold desert** (recommended) | **B. Snow tundra** | **C. Hot desert** |
|---|---|---|---|
| What it is | Dry dust near Home, grey snow growing toward the edge | Snow everywhere from the start | Sand and heat; the "cold" is only a word |
| Fits "fighting the cold" | Yes: the cold grows as you go out, and the warm ring is your engine | Yes, but no contrast: Home looks like everywhere else | No |
| Readability | Good: tan dust near Home, grey snow outside; rust-red enemies stand out on both | White ground everywhere is tiring to look at for 16–24 h; ore piles and the yellow Driver read, but nothing changes as you travel | Rust-red enemies on orange sand read badly |
| Story | The desert is the result of the Fall, and it thaws at the end | Snow says "cold" but not "dead engine" | Contradicts the stalled, cooling god |
Pick: **A**. It is a desert on purpose, it makes the cold grow the further you travel, and it gives the ending a visible payoff (the thaw).

## 6. Notes for Art
- **Home ground should be tan-grey dust, not red.** The colour plan makes enemies rust red; red ground would hide them. Keep red for scree further out, where the snow is grey.
- The approved dust checker (#7A6C5A) already fits Home.
- The Wilds first look's white ground fits as the Wilds' grey snow; make it a little greyer (soot) and leave rock showing.
- Warm light is engine fire and Siphon lanterns only. Warm craters steam but glow dull, never brighter than a nest.
- Painting asks for v02 are in section 7.

## 7. What I asked Art to paint (v02)
1. The same Wilds view in A, B and C, so the director can see the choice.
2. One painting per region in A, Home to the edge, same camera height, for a strip.
3. Home at night with the engine stalled: frost creeping in at the ring's edge.
