# HEAT-1: one heat rule from the material rows, hot stones (switch fire.hot_stones, OFF)

Branch office/heat-1, on survival/trunk-next 923c1fb4a.

## What it does
- **Fire/HeatRule.cs.** Any material's temperature follows its row in Tables/materials.csv:
  - `holds_heat`: J/kg/K;
  - `takes_heat`: W/m²/K in the flames;
  - `loses_heat`: W/m²/K to still air;
  - `density`;
  - the `at` pairs (wood: `fire_low:600;fire_high:900`).

  A lump's area is that of a ball of its weight. Exposure is 1 within the flame's edge and (edge/d)² past it. Each step is the exact exponential, so one long step equals many short ones.
- **Fire temperature:** `low + (high − low) × clamp01(kW / kwAtHigh)` × enclosure × air. Enclosure and air are both inputs, = 1 now; neither is built. There is no cap in code.
  - kwAtHigh = 30 (`fire.heat_kw_at_high`). His fires as measured on 30 Dec in the FIRE-LIGHT window run: the small one 4.7 kW, the big one 26.1 kW. So 30 sits above both, with room to grow.
- **FireScene/HotStones.cs (fire.hot_stones; needs fire.rocks):** cobbles round a fire take its heat, keep it, and give it back.
  - They take heat from the strongest wood group.
  - They give back what they lose to the air as felt warmth, by the wood's own law (feltCPerKw / d² per kW). This is added in WoodFireRig.HeatAtChest.
  - Only a cobble warmer than the air by more than keepC (0.5 C) has a number.
  - A cobble is known by its thing's key, so the same cobble is found again when its page is back.
- **Away (step 3):** when a burning fire's page leaves the window (WoodFireFreeze.OnPageOut), the cobbles it was charging go on taking its heat, as it was then, until the fire dies (WoodFireAway's DiesAt, game time). From that moment they cool.
  - If he only walked off and the fire burns on in the window, it charges them live.
  - A cobble taken into the pack only cools.
- **Wood SHOWS a temperature but does not READ one.** The fire debug readout shows each fire's temperature, but only when the switch is on. Wood takes its heat through HeatRule's catching step (below), bit for bit as before.
- **Off = today:**
  - every new call is behind HotStones.On;
  - numbers.csv has two new rows (`fire.stone_edge_m`, `fire.heat_kw_at_high`), read only with the switch on;
  - materials.csv gains the rock heat cells and wood's `at` pair, read only by HeatRule.

## Tests
- Fire/Tests/HeatRuleTests.cs: 9.
- FireScene/Tests/HotStonesTests.cs: 9 (5 for keeping heat, 4 for away).
- **Cost, measured:** 50 warm cobbles in view cost **62 µs a frame** for HotStones.Tend plus one felt-warmth reading. That is HotStonesTests.FiftyWarmCobblesInViewCostPerFrame, 3 000 frames, in the editor's batch run of 7078973fa on the office PC. A 60 fps frame is 16 667 µs, so this is about 0.4 % of one. With the switch off it costs nothing.
- Run of 49afc6720: Fire + FireScene + Items, 439 run, 431 passed, 0 failed (the 8 known CribStills picture skips).

## Gaps (named, not built)
- In the pack a cobble is a bare id with no state, so a carried cobble has no temperature. This waits for the kept-things store (one row per id with part blocks, home's ruling of 30 Dec).
- A cobble whose page leaves without its fire's page (the fire just across a page border) only cools.
- Ids: two cobbles with one key (camp stones set with one member number) each fall back to their thing. Their number is then lost when their page goes. Made ids (maker + counter) end this.

## Wood's special rules (wood keeps its own model; only its heat line goes through the shared catching step)
All lines are in Fire/WoodFire.cs (WF) at 49afc6720 unless named.
- WF:317 heat to catch = catchKjPerCm × min(cm, catchCapCm) × (1 + wetSlow × water/wood)
- WF:468 a cold segment warms: Heat += (Q − cool × Heat) · dt / cap; cooling coolKw × wind × cm^0.6 (WF:414, 421)
- WF:470 sure catch: wood a flame touches reaches 1 within sureCatchS (15 s; 30 s by embers only), × (1 + wetSlow × wet), lost in wind 5–10 m/s
- WF:471 wood no flame touches stops at noContactHeatMax 0.95: heat alone never lights it
- WF:472 it lights at Heat ≥ 1 if wet < smotherWet (0.7) and snow does not smother it
- WF:327-328 a match or flame lights the nearest segment unless wet ≥ smotherWet × 0.5; WF:522 a match fails on wood over tinderCm
- WF:870-883 Spark: a landing ember lights the thinnest dry, uncovered, cold thin piece in a radius
- WF:318 keep-burning need = keepKw × min(cm, 9)^1.5, raised by wind (WF:414, 417)
- WF:477 burning drops to ember: wood ≤ emberShare, or heat from the rest + its own − snow < need, or wet, or smothered
- WF:359-360 burn rate: alone ×0.4; kW = kjPerKg × 2√(Kg0·Kg) / life × rate
- WF:316, 353, 417 thicker burns slower: life = lifeS × LifeCm^lifePow; LifeCm = FireCm × FuelHeat.ThickOf (WF:52)
- WF:476 burn-down: kg falls by c√kg · dt · burnSpeed / lasts · rate · eat; its water goes as steam
- WF:415, 502 wind eats wood: 1 + windEatPerMs × min(wind, 12) (FIRE-ROCKS divides it)
- WF:363 an ember gives only its glowing share × Heat × the wind's fan
- WF:481 ember balance: heat in + its own − cooling − snow × emberSnowShare − cover
- WF:483 an ember touched by fresh catching wood is held alive
- WF:485 ember out under Heat 0.3: cold, charred, can catch again; WF:486 reflares at need × 1.2
- WF:484 ash at 2 % of its first kg (AshOut.Burnt, then Ash)
- WF:564, 585 a piece's own flame runs along it at full strength up to alongFullCm, (4/cm)^1.5 past that
- WF:445-447, 460 heat dries water first (dryBoost, dryAwayBoost without a flame); WF:453, 461 slower under a roof
- WF:429, 433-437 snow cover ≥ 0.6 or burial smothers; buried hot wood is quenched in quenchS and ends wet (WF:361 weaker after)
- WF:587-588 heat taken in is capped at takeMaxKw × the fire's size (WF:773)
- FireScene/WoodFireAway.cs:47-75 the away copy of the same burn, ember, ash and reflare rules (its catch cap at :66)

## Wet and snow numbers from the material row: left, with the reason
- **"Wet slows catching"** is `wetSlow` = 4 in WoodFireSettings (WF:120). Four places read it: WF:317, WF:470, WoodFireAway.cs:66, and Fire/ForestStand.cs:144 (tree crowns).
  - It is a scene-serialized setting (4 in every scene), not in numbers.csv.
- **"Snow on it"** is these settings:
  - snowWet 3 (WF:151);
  - snowKjPerKg 2950 (WF:153);
  - meltKjPerKg 360 (WF:156);
  - meltWetShare 0.5 (WF:167);
  - coverOutShare 0.6 (WF:165);
  - coverKwM2 12 (WF:166);
  - emberSnowShare 0.12 (WF:152);
  - snowCapKgM2 20 (WF:191);
  - shakeShare 0.8 (WF:192).

  They are scene-serialized too. Snow slows catching only through the water it leaves, which runs through wetSlow.
- **Why left:** moving them to wood's row would mean every scene's settings read the row at start, and the tree crowns too. The value would stay the same, but the source changes for five readers in two models. That is not "free", so per the order it is left and noted. If home wants it, it is one `at` pair per number on the wood row (`wet_slow:4;snow_wet:3;...`) and one read at WoodFire's start. Then the scene fields go.

## How a burning-at-top thing (oil, cloth: later) would light wood, without building it
- Wood catches from **HeatPiece** (WF:557-590), fed by the live list: every segment with kW > 0 (WF:366).
- For each source segment it reads:
  - its two ends and the piece's radius;
  - its kW;
  - whether it burns or glows (Burning lights within 15 s, embers within 30 s);
  - its throw power P (MakeGroups, WF:855, 868).
- **Reach** depends on the gap between surfaces, not on flame height:
  - reach = flameM × (1 + upReach × how straight above the target is) (WF:575);
  - touch = contactShare / (1 + (gap/reach)²), plus radiant radShare / (4πd²) (WF:580, 584);
  - wind skews it (WF:576);
  - CanCatch within contactGapM × (1 + 3·up) (WF:581); HotTouch within sureGapM × (1 + 3·up) (WF:582).
- **So an oil or cloth flame lights wood through wood's existing reach if it enters the live list as a segment:** two ends (the top of the thing), a radius, its kW from its own row, S = Burning, and P = 0.
  - It should join a Group, or the size cap (FireSizeAt, WF:773) falls back to 1.
  - Its own temperature, and when it starts burning, come from HeatRule and its row's `at` pairs (e.g. `catch:300`). Wood is the only material with its own model.
- **Shortcuts that skip the heat path** (for a fire-starter thing): `W.Light(piece, near, match: false)` (WF:322) and `W.Spark(at, radius, maxCm, maxWet, maxCover)` (WF:870).

## Still open
- **Oil (and cloth) onto the rule:** still open, its own later step: about 1 day, first piece only. Its row, its `at` pairs, and joining wood's flame reach as above.

## Wood on the shared step (home 30 Dec: way A, identical)
- **What changed:** wood's two heat lines moved into HeatRule as a second kind of step, `HeatRule.Catching`, which wood now calls.
  - This step is for a thing that heats until it catches; cloth and oil may use it later.
  - Its heat is 0 cold .. 1 catches, not degrees: heat + (in − cool × heat [− the snow on it − the snow round it]) × dt / what it takes to catch, never below 0.
  - The calls are at WoodFire.cs:468 (cold wood) and :481 (embers).
- **Proof, bit for bit:** Fire/Tests/WoodHeatSameTests.cs. One standard fire (three kindling, three sticks, two split logs, a match), 40 minutes at 0.1 s, in two weathers (a light wind of 2 m/s; a wind of 6 m/s with falling snow).
  - It records each piece's catch time, when the fire is out, the felt warmth at 1 m every 5 minutes, and a running hash of every segment's heat and wood.
  - The BEFORE fingerprint was taken on the code before the move, and the test asserts it; two runs of one code give the same hash.
  - HeatRuleTests also checks the step against the old lines on 20 000 random inputs.
  - Why the step works its sum in double, as measured: the same sum in float through a call drifted by a last bit in the editor (the run of 201e4804e: both hashes moved, the last felt figure 4.48364735 → 4.483647), and on Unity's Mono it differed from the old line on 252 of the 20 000 inputs, all in the ember step. Worked in double with the values passed in raw, it matched on all 20 000, and the editor run of af41f5944 gave both BEFORE hashes again: confirmed.
- **The honest limit:** wood's materials row feeds nothing yet.
  - What it takes to catch, how it cools and what comes in are still WoodFireSettings' numbers and wood's own flame reach. The row's holds/takes/loses cells are empty for wood.
  - The away copy (WoodFireAway.cs:70) keeps its exact solve for long gaps; it is the same law, taken in one jump.
  - Wood's own rules listed above (reach, drying, snow, embers, catch) are untouched.
- **B, a proposal; it stays here until the director asks for fires to feel different:** wood's heat from its row: holds_heat × the piece's kg × the degrees up to a catch temperature in its `at` cell (e.g. `catch:300`).
  - What the player would feel:
    - a thick piece takes longer to catch by its weight, where today only its thickness up to 20 cm counts;
    - wet wood would take its water's heat by weight (today: × (1 + 4 × wet));
    - kindling and sticks would catch at slightly different times;
    - a hot stone or a hot ember bed would warm wood by its temperature, so a cobble ring would help a fire start.
  - The standard fire's catch times and burn-out would move, so it is not bit for bit, and it needs new numbers he signs.
  - About 1-2 days, first piece only.

## FuelHeat: proposal, not built (touches Coder 6's Loop and a sheet row)
- **Today:** heat per kilo by kind lives in LoopCharcoal (Loop/LoopCharcoal.cs:230-231, `fire.charcoal_heat_x` 2.3 and burn_cm/lump_cm). It is handed to the fire through FuelHeat.Of / Thick (set at :237-238).
  - FuelHeat is read at WF:52 (ThickOf), WF:365 (Of), and WoodFireAway.cs:92, 108, 112, 175 (HeatOf).
- **Proposed:** a `heat_x` pair on the materials rows (wood 1, charcoal 2.3), with FuelHeat reading it and LoopCharcoal no longer setting Of.
  - This takes `fire.charcoal_heat_x` out of numbers.csv, where the director tunes it in play, and edits Coder 6's file.
  - So it needs home's yes; until then WoodFireAway counts charcoal by FuelHeat as now.

## Burnt-out hand-overs (ASH-1's lines) at 49afc6720
- WoodFire.cs 'g.S = SegState.Ash' is at WF:484 (the ash rule above).
- WoodFireAway.cs's line is not moved by HEAT-1. HEAT-1 adds only one call line in WoodFireFreeze.OnPageOut and none in WoodFireAway.
