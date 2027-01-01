# SNOW-LOOK-2 pass 3c: no lines, no repeat, whiter, grain by light

Behind `look.snow_relief` as before (OFF = today; check passes). Bench: PASS, 0 errors, alone on the home PC.
Pictures on disk, not in git: `pass3c_feet.png`, `pass3c_feet_full.png`, `pass3c_forest.png`, `pass3c_open.png`, `pass3c_wide.png`, `pass3c_wide2.png`, `pass3c_clear_12.png`.

## Weak points first

1. **The bumps are now faint.** With every edge gone they read as soft mottling, not as clear lumps. On the white day that is close to the truth (flat light hides form), but it is less "bump" than pass 3b. The strength is one number; I can raise it, at the risk of blotches.
2. **The shade across a bump is not true sky shading.** It darkens the side the wind climbs and lightens the lee. It gives a wide gradient with no loop, which was the order, but it is a drawing rule.
3. **Near his feet the grain looks hatched**, stretched along the view at a low angle (`pass3c_feet_full.png`). Square grains seen flat.
4. **In shade on a clear day the grain is strong and very blue** (forest under the ridge at a 12 degree sun). That is "more in the shadow" as asked, but over a whole shaded hillside it is busy.
5. **Cost went up**: all snow switches 7.19 ms against today 5.72 (+1.47; pass 3b was +1.01). The smooth height is read three times per pixel.
6. **No repeat is shown only to the fog's edge.** The white day hides ground past about 60 m, so the wide stills cannot show a large field.
7. Still not real height; still no shade under his body (hooks as in PASS3B).

## What changed

- **No lines.** The three stepped lump layers and the edge shade are gone. One smooth height, no thresholds; a bump is shaded by a gradient across its whole width.
- **No repeat.** What repeated: three fixed lump sizes in rows along the wind on one lattice; and the grain's random table came round every 16 m. Now: four sizes whose strength changes from place to place, each on its own turned lattice, the whole field bent by a slow second noise; the drift swells bend too; the grain table is re-dealt every 16 m.
- **Whiter.** Row `ReliefWhiter` 0.07. Measured at his feet: today 177/179/180, now 182/184/187.
- **Grain by light.** Rows `GrainLit` 0.4 and `GrainShade` 1.5 (1 = pass 3b). Shade = hollows, wells, under trunks, cast shadow.

Real facts: wind-worked snow has no two bumps alike; under cloud, bumps nearly vanish ("flat light"); grain shows in shade because light comes from one side only.
