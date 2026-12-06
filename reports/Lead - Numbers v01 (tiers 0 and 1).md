# Numbers v01: tiers 0 and 1 (Lead)
Mon 7 Dec 2026. **PROPOSAL for the director. No department works from this yet.**

**The rule for this page: start with Factorio's own numbers, unchanged.** You asked for that several times: copy first, make it our own later. The ratios are what make "build more" the answer, so I do not tune them before we have played them. Only the parts that are ours (the Engine, heat, the fight) get new numbers.

Where each number comes from:
- **[data]** from `reports/explore/research/Factorio base tech tree data.md` (Factorio 2.0.77).
- **[memory]** Factorio's value as I remember it. It was not in the research file and must be checked before a coder uses it.
- **[mine]** my proposal for our own parts. Untested.

One tile is one metre.

---

## 1. Speeds

| Thing | Number | Source |
|---|---|---|
| Stone smelter | 1 bar every 3.2 s | [data] |
| Burner drill | 0.25 ore a second, burns coal | [data] |
| Heat-fed drill | 0.5 ore a second, no fuel | [data] |
| One belt lane | 7.5 items a second; two lanes 15 | [data] |
| Smelters fed by one full lane | 24 | [data] |
| Burner drills to feed one smelter | 1.25 | from the two lines above |
| Burner arm | about 0.8 items a second | [data] |
| Fitter 1 | half the speed of crafting by hand | [data] |
| Hand mining | about 0.5 ore a second | [memory] |

## 1b. Ore patches and the starting map (director, 7 Dec: as in Factorio)

| Thing | Number | Source |
|---|---|---|
| Ore | A patch of ore tiles. Each tile holds an amount and runs out | Factorio's system |
| Burner drill | 2 x 2 tiles, mines the tiles under it | [memory] |
| Heat-fed drill | 3 x 3 body, mines a 5 x 5 area | [data] |
| Starting patches | One each of iron, copper, coal and stone, within a short walk of the Engine | [mine] |
| Size of a starting patch | About 20 x 20 tiles, enough for a row of ten or more drills on each side | [mine] |
| Ore in a starting patch | Enough for all of Milestone 1 with plenty left; it runs thin in tier 2, which is the reason for the first expedition | [mine] |
| Starting map | About 300 x 300 m of buildable ground around the Engine, with the Sump outside the patches | [mine] |

The patch sizes and the map size are guesses. The amount per tile sets when the home ore runs thin, so it is the dial for when the first expedition happens.

## 2. Recipes

| Item (working name) | Recipe | Time | Source |
|---|---|---|---|
| Stone smelter | 5 stone | 0.5 s | [data] |
| Burner drill | 3 gears + 3 iron bars + 1 stone smelter | 2 s | [data] |
| Burner arm | 1 gear + 1 iron bar | - | [data] |
| Gear | 2 iron bars | 0.5 s | [checked 7 Dec] |
| Belt | 1 iron bar + 1 gear, makes 2 | 0.5 s | [checked 7 Dec] |
| Copper wire | 1 copper bar, makes 2 | 0.5 s | [checked 7 Dec] |
| Control plate | 1 iron bar + 3 copper wire | 0.5 s | [checked 7 Dec: was 6 s from memory, the game data says 0.5 s] |
| Arm (heat-fed) | 1 control plate + 1 gear + 1 iron bar | 0.5 s | [checked 7 Dec] |
| Lab | 10 control plates + 10 gears + 4 belts | 2 s | [checked 7 Dec] |
| Fitter 1 | 3 control plates + 5 gears + 9 iron bars | 0.5 s | [checked 7 Dec] |
| Underground belt | 10 iron bars + 5 belts, makes 2 | 1 s | [checked 7 Dec] |
| Splitter | 5 control plates + 5 iron bars + 4 belts | 1 s | [checked 7 Dec] |
| Heat-fed drill | 3 control plates + 5 gears + 10 iron bars | 2 s | [checked 7 Dec] |
| Turret | 10 copper bars + 10 gears + 20 iron bars | 8 s | [checked 7 Dec] |
| Wall | 5 bricks | 0.5 s | [checked 7 Dec] |
| Clip | 4 iron bars | 1 s | [checked 7 Dec] |
| First study pack | 1 copper bar + 1 gear | 5 s | [data] |

## 3. Unlocks and research

| Unlock | Cost | Source |
|---|---|---|
| Fine work | Free: make 10 copper bars | [data] |
| Heat power | Free: make 50 iron bars | [data] |
| First study pack | Free: build 1 Lab | [data] |
| Fitter | 10 packs, 10 s each | [data] |
| Turret | 10 packs, 10 s each | [data] |
| Wall | 10 packs, 10 s each | [data] |
| First guns | 10 packs | [data] |
| Logistics (underground belt, splitter) | 20 packs | [data] |
| Heat-fed drill | 25 packs, 10 s each | [data] |
| Fast arm | 30 packs | [data] |

The seven of Milestone 1 cost 115 packs. One pack is 1 copper bar and 2 iron bars of metal.

## 4. Heat (ours)
Factorio's power numbers, with one heat equal to 10 kW so the figures stay small.

| Thing | Number | Source |
|---|---|---|
| One Tap gives | 90 heat (a steam engine gives 900 kW) | [data], converted |
| One Tap burns | 1 coal about every 4.4 s at full load, less when less is asked | [memory] for coal's energy, [mine] |
| Heat-fed drill needs | 9 heat (90 kW) | [data] |
| Fitter 1 needs | 7.5 heat (75 kW) | [data] |
| Lab needs | 6 heat | [memory] |
| Arm needs | about 1.3 heat | [memory] |
| So one Tap runs | 10 drills, or 12 Fitters | from the lines above |
| Ground Shaft | warms 5 x 5 tiles, reaches 7.5 tiles to the next | [data] |
| Too little heat | every machine slows by the same share; nothing switches off | [data] |
| **The Engine's free ring** | 30 heat inside about 12 m: one Lab and a few arms before your first Tap | [mine] |
| **Tap places on the first side** | 10 (900 heat). Further sides are unlocked later | [mine] |

The last line is the one to watch. Ten Taps must be more than Milestone 1 can use, or the Engine becomes a cap on "build more". 900 heat runs about a hundred drills, so I think it is safe for the first 30 minutes.

## 5. Warmth and the first raid (ours, on Factorio's shape)

| Thing | Number | Source |
|---|---|---|
| A Tap gives off | 30 warmth a minute at full load | [data] (the boiler) |
| A burner drill | 12 a minute | [data] |
| A heat-fed drill | 10 a minute | [data] |
| A Fitter | 4 a minute | [data] |
| A stone smelter | 2 a minute | [data] |
| A Sump spends, to send one attacker | 4 for a small one, 20 for a medium, 80 for a big one | [data] |
| No warmth reaching a Sump | no attack; there is no peace timer | [data] |
| Nearest Sump to home | 88.5 to 110 m | the old lock; kept for now |
| Siphon health, damage, pack size | the values in the game today | kept until a play test |

**When the first raid comes is not a number we set any more.** It falls out of how fast you build and how far the Sump is. My guess is minutes 12 to 20 for a normal start. If the first bot runs show it far outside that, the distance of the Sump is the dial to turn.

## 6. What I am unsure of
- Recipes in the crafting table were checked on 7 Dec against Factorio's own recipe data (wube/factorio-data, base/prototypes/recipe.lua). One was wrong: the control plate takes 0.5 s, not 6 s. Also from that file: the first study pack is 1 copper bar + 1 gear, 5 s; a burner drill is 3 gears + 1 stone smelter + 3 iron bars, 2 s; a burner arm is 1 iron bar + 1 gear; a stone smelter is 5 stone. The other [memory] lines (hand mining speed, burner drill size, heat needs, coal energy) are still unchecked.
- Factorio's player walks about 9 tiles a second and its belts move about 1.9. Our third-person run is slower. Distances that feel fine from above may feel long on foot, so ore may need to sit closer to the Engine than it does in Factorio.
- The free ring and the Tap places are guesses.

## 7. What I need from you
1. Factorio's numbers unchanged as the starting point for tiers 0 and 1: yes?
2. The Engine's free ring (enough for one Lab) and ten Tap places on the first side: right direction?
