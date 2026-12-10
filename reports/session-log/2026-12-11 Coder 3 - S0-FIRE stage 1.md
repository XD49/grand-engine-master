# 2026-12-11 Coder 3: S0-FIRE stage 1, the fire rules as pure functions (no scene)

Branch `survival/fire`, off the trunk 4957fe59. Code commit 1cc04d9c. New folder `_Survival/Fire`, assembly `GE.Survival.Fire`. It depends only on Core and in practice uses nothing from it yet. No Snow, Dig, Dig2 or Survival_One file was touched.

**Full editor suite:** 766 tests on 1cc04d9c after a forced domain reload in the open editor: 765 passed, 1 skipped (the old casino-words ignore), 0 failed. This report is added in a docs-only commit after that.

## Cons first
- **Nobody has played it.** Every number is my first calibration against rough real-world figures (a campfire is about 10-15 kW, 2-3 kg of wood an hour). Whether keeping it alive is fun or a chore can only be shown in the stage 2 scene.
- **Readability is not solved by the rules.** The fire gives `Looks`: flame height, glow, smoke, steam and soot. It also has a debug `Fading` reason (no fuel, wet, wind, drowning). Whether the director can tell "too wet" from "too windy" by looking at grey-box flames is the stage 2 risk the brief names.
- **The snow grid sits behind a small interface** (`IFireSnow`: `DepthAt`, `Melt`), because the one grid is still being merged on survival/snowmerge. The tests use an even-depth stand-in. Stage 2 must put the real grid behind it and check:
  - that a melt pit shows in the snow;
  - that the melted snow is the same snow the drift and the walker see.
- **The heat is one number in the Snow scene's unit** (°C felt at 1 m, like `FireSettings.heatAt1m`), plus `HeatAt` for a point. It does **not** feed Snow's "feels like" yet: Fire cannot see Snow, and I was told not to touch Snow. Stage 2 has to wire the two together.
- **Radiation is not one-sided yet.** "The side facing the fire is warm, your back cold" needs the player's facing; `HeatAt` only knows the lee side, the windward side, a wall behind you and a wall in between.
- **Embers last long:** a small fire left alone was dead only after 147 game minutes. That is a generous revive window; one setting (`coalCoolPerS`) shortens it.
- **Some timings are long in game minutes.** With the 30-minute day, a soaked log needs 1 h beside a steady fire, and a fire on 1 m of snow with no base drowns over about 30 min. These are real-time-ish; the scene's time scale will decide if they feel right.
- **A fire on deep snow sinks only about 0.12 m before it drowns.** The pit is shallow; the meltwater does the killing.
- **Oil is very strong:** 2 litres alight is about 1,440 kW for under 10 minutes, which is real but about 60 campfires. Spread from a burning spill to nearby wood is `Spread.Catches` with the spill's kW; the scene must call it.
- **Pieces in the fire have no position.** A fire is a bag of pieces; spread between fires and pieces is the scene's job, asked through `Spread.Catches`.
- **Rule 8 is damage only, as agreed.** No clothes steaming or burning.
- **Lighting:** a match lights the thinnest dry tinder and is used up even when it fails. There is no strike chance; it fails only for a clear reason (wind over 4 m/s at the fire, no dry tinder, no matches).

## The rules (all numbers in `BurnSettings`)
1. **Fuel and wetness.** Each piece has kg, water, thickness, oil and a lit flag. It burns only at water/wood ≤ 0.25, and is smothered at 0.7. Up to 35% of the fire's output goes into drying the wet wood in it; that heat is lost to the fire, and it shows as steam. `Burn.DryBeside` dries wood laid near the fire by the felt heat at its spot.
2. **One heat field.** `HeatC` is about 2.5 °C per kW at 1 m (a steady fire is about 30-40 °C, like the Snow scene's fire). `HeatAt(point, wind, wallBehind, blocked)`:
   - falls to 0 at the reach (2 m × √kW);
   - is up to +50% on the lee side and −50% on the windward side in full wind;
   - is +40% with a wall behind you.
3. **Size.** The fire is ember, small, steady or big by output (2.5 / 8 / 22 kW). Burning wood leaves glowing coals. Coals with dry tinder revive a fire without a match. With no flame the coals cool to ash; then the fire is dead and needs a match.
4. **Wind.** It carries off 0.45 kW per m/s at the fire. Above 8 kW the wind also feeds the fire, fully from 22 kW. Shelter (0-1) and the fire's own pit lower the wind at the fire.
5. **Snow and water.**
   - The fire melts the snow under it through `IFireSnow`.
   - With no base it sinks, and the meltwater pools. The pool soaks the wood, takes heat and quenches the coals. It drains slowly into snow and fast into bare ground.
   - A base (stones or green logs) melts less and keeps the fuel out of the water.
   - Snowfall and thrown snow either boil off (costing heat) or soak the wood.
6. **Spread.** `Spread.Catches` lights a neighbour only if it is dry (or oiled) and enough of the fire reaches it for its thickness. A small fire lights a branch beside it, but not a log.
7. **Oil.** `OilSpill`:
   - it spreads with its volume, soaks into snow, and floats on meltwater;
   - a flame lights it, and a spark lights only the oil lying on top;
   - `Spread.ShotSparks` gives sparks only off metal (35%) or stone (15%), never from the bullet itself;
   - oil poured on wood (`PourOil`) burns first, wet or not, with black soot.
8. **It burns you.** `HurtPerS` applies inside the flame radius of a small or bigger fire.

Matches: `Strike(settings, ref int matches, weather)`; 4 at the start (`startMatches`).

## Numbers from the tests
- **Wet vs dry logs:** wet logs gave 8.8 kW over 30 min, against 23.5 kW for dry ones, with steam showing.
- **Small fire in 10 m/s for 6 min:** open, down to 1.7 kW embers ("wind"); sheltered (0.8), still small at 6.6 kW.
- **Big fire in 10 m/s:** 1.74 kg burned in 10 min against 1.20 kg in calm, and hotter (28 vs 23 kW).
- **1 m of snow for 45 min:** with no base, embers at 1.6 kW, sunk 0.12 m, pool up to 2.9 kg. With a base, steady at 12.4 kW, with a 0.16 m pit.
- **Heavy snowfall (5 mm/h) for 20 min:** a small fire drops to 0.2 kW, against 3.3 kW without snowfall. 4 kg of thrown snow puts it out.
- **Drying beside the fire:** 1 h beside a steady fire (15 °C felt) dries a soaked log from 0.60 to 0.24.

## Tests (`Fire/Tests/FireTests.cs`, 18)
- matches counted, wind and tinder;
- the fire grows, burns down, and keeps its wood;
- wet wood; drying beside the fire;
- embers revive, a dead fire needs a match;
- wind blows out small, feeds big;
- deep snow drowns, a base saves it; thin snow drains;
- thrown snow and snowfall;
- heat field;
- spread;
- oil soak and spark, shot sparks, burning oil;
- flame hurts;
- looks;
- same input gives the same fire.

## Stage 2 (waits for Coder 4's merge)
The Survival_Fire scene:
- grey-box flame, smoke and steam driven by `Looks`;
- the real snow grid behind `IFireSnow`;
- `HeatAt` wired into "feels like";
- pieces as world objects to pick up, lay beside the fire and throw in;
- an oil can and a metal plate;
- the debug key.
