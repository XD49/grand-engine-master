# WOOD-BUDGET: the Deadtree stand against the fire (Coder 4, 2026-12-11)

- **Branch:** survival/wood-budget, from trunk 58f4315e.
- **Game code:** none changed.
- **What I added:** one editor probe, `FireScene/Editor/WoodBudget.cs` (`GE.Survival.FireScene.EditorTools.WoodBudget.Run`, lines start WOODB).
- **What it reads:** the live Survival_Fire scene: its stand, its BurnSettings with the x48 burn clock, its weather presets and its rising wind.

## Cons first

1. **Part 4 (work cost) is a model, not a played run for each case.**
   - It is built from the rules (blows, 0.9 s a blow, pull speed) and anchored to Coder 3's measured runs:
     - pole at 12 m whole in 0.6 min;
     - 5 m pole as an armful in 4.0 min;
     - 291 kg thick cut to 3.9 m, home in 2.3 min;
     - far tree 355 kg home in 547 s.
   - The 28 m pole and the 20 m thick are estimates, about ±30%.
   - Walking is assumed at 2.0 m/s (2.6 m/s x snow). Dragging a pole is assumed at 1.3 m/s, and thick lengths at 0.5 m/s (from the far-tree run).
2. **The need figures come from a fresh Burn, not the scene's fire.**
   - Stones under it, no snow under it, lit from twigs and 4 logs.
   - It is fed one piece whenever it drops under Steady, at most one piece every 5 s, for one real hour.
   - Pole rounds (1.06 kg, 11 cm) burn too fast to hold Steady in wind: only 65–75% of the time in snowfall-open and blizzard.
   - So the **split-log column (Steady 91–98% of the time) is the need figure**. Pole rounds are shown beside it.
3. **Day and night need the same wood.**
   - The burn rules have no air temperature and no light input.
   - If the director expects nights to eat more wood, that is not in the rules today.
4. **Survival_Fire adds +7 m/s to every weather preset after 6 min** (windRiseToMs).
   - So "calm" here is 8 m/s, snowfall 12 m/s and blizzard 22 m/s.
   - The preset-only winds are shown too, as the bottom 3 rows of the table in part 2.
5. **Stand mass is the cylinder of each standing stem** (dry wood at 360 kg/m³, plus 12% water as it lies).
   - Stubs are not counted. The 0.3 m in the snow is counted.
   - My sum for the far tree (317 kg dry = 355 kg as it lies) matches Coder 3's haul number.

## 1. Wood standing (dry kg)

| Kind | Count | Dry kg | Share | Each | From the fire |
|---|---|---|---|---|---|
| Thin poles (9–12 cm × 4.2–5.8 m) | 17 | **280** | 15% | 9–21 kg | 12.0–28.7 m |
| Thick (35–42 cm × 6.3–7.3 m) | 5 | **1,493** | **79%** | 258–362 kg | 15.2–25.1 m |
| Snags (21–26 cm × 1.5–2.9 m) | 3 | **112** | 6% | 19–58 kg | 19.0–22.5 m |
| **Stand total** | 25 | **1,885** | | | (2,111 kg as it lies) |
| Today's far tree (40 cm × 7.0 m) | 1 | 317 | | | 40 m |

**The stand's wood is in the five thick trunks.** One thick trunk holds as much as all 17 poles.

## 2. Fire need to hold Steady (dry kg per real minute)

| Weather (wind at the fire) | Lee (shelter 0.49) | Open wind |
|---|---|---|
| Calm (8 m/s) | **2.27** (pole rounds 1.87) | **2.87** (2.36) |
| Snowfall 3 cm/h (12 m/s) | **2.87** (2.41) | **4.10** (3.15, Steady 75%) |
| Blizzard 8 cm/h (22 m/s) | **4.33** (3.75, Steady 72%) | **6.27**, Steady only 91% (5.48, Steady 65%) |
| Preset wind only, lee: calm 1 / snowfall 5 / blizzard 15 m/s | 1.53 / 1.99 / 3.22 (pole rounds) | |

- Day and night are the same (con 3).
- Cross-check: Coder 3's "one pole = 8.6 real min of Steady" is 16.8 kg / 8.6 min = 1.95 kg/min. That matches the 1.87 here.
- A night is 10 real min. In calm lee it needs about **23 kg**, which is about 1.3 poles. In a blizzard in the open it needs about **63 kg**.

## 3. How long the stand lasts

One game day is 30 real min. A night is 10 real min.

| Weather | Fire held Steady all the time | Fire only at night |
|---|---|---|
| Calm, lee | 830 min = **27.7 game days** | **83 nights** |
| Calm, open / snowfall, lee | 657 min = 21.9 days | 66 nights |
| Snowfall, open | 460 min = 15.3 days | 46 nights |
| Blizzard, lee | 435 min = 14.5 days | 44 nights |
| Blizzard, open | 301 min = **10.0 days** | **30 nights** |
| Poles only (280 kg), calm lee | 123 min = 4.1 days | 12 nights |
| Poles + snags (392 kg), calm lee | 173 min = 5.8 days | 17 nights |

- With today's far tree added (2,202 kg), every line is about 17% longer.
- A whole 30-minute session at Steady in calm lee burns about **68 kg, which is 3.6% of the stand**.

## 4. Work per kg delivered into the fire

The table counts blows at 0.9 s, walking and dragging, plus ~1.5 s per round or split for aiming and tapping.

| Case | Route | Total s | Dry kg | **s per kg** | Work per minute of fire (calm lee 2.27 → blizzard open 6.27) |
|---|---|---|---|---|---|
| Pole, 12 m (tree 1) | Armful of rounds, 5 trips (Coder 3, measured) | 240 | 16.8 | **14.3** | 32 s → 90 s (more than a minute: can't keep up) |
| Pole, 12 m | Drag home whole (36 s, measured); 16 rounds by the fire (38 s); feed in 4 trips (12 s) | 86 | 16.8 | **5.1** | 12 s → 32 s |
| Pole, 28 m (tree 19) | Walk 14 s; fell 3 s; drag 27 s; rounds 38 s; feed 12 s (model) | 94 | 17.7 | **5.3** | 12 s → 33 s |
| Thick, 20 m (tree 11, 258 kg) | Fell 5 blows; cut in two once; 2 drags of ~3.5 m at 0.5 m/s (~110 s); 23 rounds × 3 blows (97 s); carry big rounds one at a time (92 s) (model) | ~300 | 258 | **1.2** (1.5 if split into logs) | 3 s → 8 s |
| Far tree, 40 m (317 kg) | Home as 4 lengths in 547 s (Coder 3, measured); 21 rounds × 4 blows (107 s); carry (84 s) | ~740 | 317 | **2.3** | 5 s → 15 s |

- **A thick trunk at 20 m is about 4× less work per kg than a pole, and holds 15× more wood.**
- One thick trunk takes about 5 min of work. In calm lee that is about **11 nights of fire**, or ~2 real hours (~4 game days) held Steady all the time.
- With the drag-whole route, the pole at 28 m costs the same as the pole at 12 m. Distance barely matters inside the stand.

## 5. One page: where it runs out, and the one number

**Where it runs out.**
- It doesn't run out in any session we play.
- At Steady all the time, the stand lasts 10 game days in the worst weather (blizzard, open) and 28 in the best (calm, lee).
- With a fire only at night, it lasts 30 to 83 nights.
- The first 30-minute session uses under 4%.
- Most of the wood sits in 5 thick trunks that are also the cheapest per kg. That is what makes wood easy: one thick trunk is about 5 minutes of work for about 11 nights.

**The levers, one at a time** (all at calm lee unless said):
- **Tree count 25 → 8, same mix.**
  - About 600 kg: 9 game days, 26 nights.
  - The thick trunks still carry it, so still easy per kg.
- **Burn rate ×2** (burnClock 96).
  - Need 4.5 kg/min: 14 days, 41 nights, twice the work everywhere.
  - It also halves every fire test and tune we have done; it touches the whole fire, not the stand.
- **Pole share: thickShare 0.2 → 0** (the stand is poles and snags, and the thick trunks become poles).
  - **About 470 kg:** 7 game days at Steady all the time, **about 21 nights** in calm lee, **about 7–8 nights** in a blizzard in the open.
  - The work is about **5 s/kg**: **12–32 s of every minute of fire**. That is real work in bad weather, but not a chore in calm.

**My pick: thickShare = 0 near the camp.** Thick wood stays only farther out (the far tree at 40 m, and later stands on the map).
- Why: the one thing that makes it easy is cheap bulk next to the fire. Taking it away makes the stand ~4× smaller and the wood ~4× costlier, with one setting.
- Con:
  - The cut-in-two and haul-in-lengths work Coder 3 just built is only needed at the far tree.
  - A stand of only thin poles looks less like the director's misty dead-spruce reference.
  - It is still about 21 calm nights. Wood only gets scarce over several game days, not inside the first session.
  - To make wood scarce inside the first 30 minutes you'd need about 70 kg near the camp, which is about 4 poles. That is a different design (no stand at all), not a tuning.

## How to run it again

`Unity.exe -batchMode -projectPath <GrandEngine> -executeMethod GE.Survival.FireScene.EditorTools.WoodBudget.Run -logFile <log>`, then `grep "^WOODB" <log>`. It takes about 1 min and exits by itself.
