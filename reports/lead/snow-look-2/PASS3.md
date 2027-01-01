# SNOW-LOOK-2 pass 3: surface relief (Coder 7, 1 Jan 2027)

The director on pass 2: "I cant see the snow grain .. can snow also have surface noise bump abit ? Realistic snow texture."
New switch `look.snow_relief` (OFF by default). The pass 2 grain is twice as strong. No new texture file: the relief is made by rule in the ground shader.

## Weak points first

1. **It is shading, not real height.** The lumps change the light (the normal) and the tone; the ground's outline against a trunk or his boots stays flat. Real height near the camera needs the ground mesh to be finer than it is (0.5 m grid; a 0.3 m lump needs about 0.1 m) or tessellation; both are the ground team's mesh, not mine. Not built. Needs a hook: a finer near patch in the ground mesh build.
2. **The snow gets a tone darker on average** with the relief on (hollows are shaded, crests lift less than hollows sink). On the white day the whole ground reads greyer than today's. One number to tune (hollow share 0.26); say if he wants it whiter.
3. **By the fire at night the relief barely shows.** At the play camera the fire is 12 m off and the night is dark on purpose; only the grain and the glints read. Nothing was forced.
4. **Low sun: shown now on a clear day** (`pass3_clear_low_sun.png`: noon, sun 12 degrees, today | sun path | 22 degrees | + every snow switch | + relief alone). On open ground the lumps catch the light and hold blue dents, close to his reference. Two limits: the game has NO clear day today (the bench held one in memory), and in the forest the floor is all in shade, so there the relief is as soft as on the white day. A faint arc shows round him in the forest clear still; cause not found yet.
5. **The carving direction is fixed** (added after the first send): the lumps follow one prevailing wind row (`ReliefWindTowardDeg` 90, the born snow's own west wind), so a passing front's veer does not turn them. They do not crawl as he walks.
6. **Curved ripple lines from pass 2 remain** in the forest with every snow switch on (`pass3_white_day_forest_all.png`, right of him).
7. Sizes and strengths are by eye against his reference, UNVERIFIED against measured sastrugi. Laptop cost unmeasured.

## What it does, with the real fact beside each

| Part | Real snow | In the game |
|---|---|---|
| Medium relief | Wind carves a snowfield into lumps and ridges (sastrugi) 0.3 to 2 m long; the steep sharp end faces INTO the wind, the tail runs downwind | Two sizes: 0.8 x 2.4 m and 0.3 x 0.85 m, stretched along the one world wind, upwind face steeper; flat floor between, clear crest. Fades out by 120 m and 75 m with no line |
| Patches | The wind does not work evenly: carved ground lies beside smooth | A 10 m patch pattern: full relief inside, 30% outside |
| Fine bump | The surface of old snow is a crust of small lumps | 7 cm and 3 cm bump on the normal, within 16 m |
| Grain | Snow is crystals, so close up it is speckled, not paper | Pass 2's grain at twice the strength |
| Scoured and soft | Where the wind strips the loose snow an old hard slab shows: greyer, slightly glossy. Soft new powder is matt | On the crests inside the worked patches: a touch greyer, a sheen at grazing angles |
| White day | With no sun the sky is the lamp. Overcast is brightest overhead, so a face tilted away from level is a tone darker; a dent sees less sky than a crest, so it is darker and bluer | Tilted faces up to 14% darker; hollows up to 26% darker with the pass 1 blue shade tint; crests 7% lighter |

## Proof (all from the play camera, opened and judged by me)

- `pass3_white_day_open.png`: white day, open ground, today | relief alone. The relief is plain: lumps with shaded hollows out to the trees.
- `pass3_relief_960.png`: the same still at 960 px wide. Still plain.
- `pass3_white_day_forest_all.png`: forest, today | every snow switch. Grain and relief both read; see weak point 6.
- `pass3_low_sun.png`: sunrise, sun 3 degrees up, today | sun path + bright overcast | + every snow switch. See weak point 4.
- `pass3_night_fire.png`: night by the fire, today | every snow switch. See weak point 3.

OFF = today, every pixel (today against today again after all switches): day forest 0, day open 0, night e 0; night g2 26,101 px (the flames move, as in passes 1 and 2).

## Cost (home PC, 1920x1080, median of 6 rounds of 30 draws; `pass3_cost.csv`)

NOT alone: another team's editor was open when the run started, so these are upper guides, not clean numbers.
- Day: today 6.697 ms, relief alone 6.879 (+0.18, inside the run's noise of about 0.2), every snow switch 7.302 (+0.61).
- Night: today 7.322 / 7.070 (two readings), relief alone 7.054, every snow switch 7.252.
- All on the card (a few noise look-ups a pixel of snow); nothing on the processor.

## Files

`Look/Forest/Resources/ForestGround.shader` (relief block, sky tilt term, grain x2), `SnowLook.cs` (`Relief`, `ReliefAmt`), `ForestLookSheetRows.cs` (`look.snow_relief`), `Editor/ForestLookBench.cs` (`s_relief`).
Ground wind: untouched, as ordered.
