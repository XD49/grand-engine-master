# SNOW-LOOK-2, pass 2 (every switch still OFF)

Coder 7, 1 Jan 2027. Branch `survival/forest-look-1`. Answers the Lead's verdict on pass 1 ("better, not yet beautiful snow") and the director's two additions (grain, ground wind).

## Weak points first

1. **Ground wind is the weakest part, and I cannot fully judge it.** On the white day it is white snow over white snow: in the stills the breeze (6 m/s) shows no difference I can see, and the blizzard shows as a soft pale veil that blurs the trunks' feet and the ground's shade. Measured over 10 frames, the ground part of the picture changes by 0.6 grey levels of 255 in the breeze and 3.1 in the blizzard, so the breeze is close to nothing on screen. It is not "Skyrim streamers" yet: there are no distinct ribbons with an edge, and it does not lift off crests or flow round trunks. I judged frames, not motion (I cannot watch a clip); the Lead must watch the two clips.
2. **Why it is faint, and what would fix it.** Blown snow is seen in nature because it passes in front of DARK things and because low sun lights it from behind. The white day has neither. It should read far better at night by a fire and under the low sun of DAY-LOOK-1; neither is filmed here. A brighter, streakier sheet by day would be a fake on a flat-lit day; I did not do that.
3. **Three runs of tuning, first two wrong.** Run 1: the blizzard sheet drew DARKER than the snow and stacked into hard horizontal bands far off. Both fixed (snow's own day colour; thinner when seen edge-on; gone past 23 m).
4. **Ripples: a few short wiggly lines remain** close at his feet (feet still, right of the figure). In run 1 they were long curved lines like ski tracks; now patchy, but the leftovers can still read as worm trails. Candidate to drop from the pick if the Lead dislikes them.
5. **Wells are softer but still the darkest thing on the ground.** No edge I can trace in the forest-edge still; close under the near trunk the patch is still clearly bluer-grey than today. Part of that patch is the game's own (today's still has it in grey).
6. **Grain is the gain.** Close at his feet the ground now reads as a bed of crystals, not paint. Past about 13 m it is gone by design, so the far ground is still a smooth sheet with swells.
7. **Sastrugi with points INTO the wind: still not done.** Ice: not done. Crest lift-off: not done.
8. **Cost was not measured alone** (Coder 4's searcher run was open during every bench run), and never on the laptop.

## What changed

| What | Lever | In nature | What I did |
|---|---|---|---|
| Dark smears at night | `look.snow_wells` (with the fire) | none: it was a fault | Cause: the wells and swells are drawn as a slope of light only. A fire is a LOW light, so it raked those false slopes and threw hard black lobes beside the trunks. The fire now sees the drawn slopes at a third; the sky's light still sees them in full. |
| Grain | `look.snow_kinds` | Snow is a bed of crystals a millimetre or so across. Close up it is speckled: most grains a hair lighter or darker, a few faces bright, small pits dark. | One crystal face per texel at 64 to the metre (the world's texture size, no texture file: made by rule), a coarser second layer at 32, fading out between 2.5 and 13 m where grains go under a pixel. Fine on powder, flatter on crust, smeared on the trail. I did NOT go to 128 near his feet: 64 already reads as grain in the feet still. |
| Wind ripples | `look.snow_kinds` | Across the wind the crust lies in small steps some 20 cm apart: a gentle rise on the wind's side, a short drop in the lee. | Normal and a tone only, in patches a metre or two across. |
| Crust and powder sheen | `look.snow_kinds` | Crust is hard and a touch glossy, powder matt; all snow is brighter seen at a flat angle (Fresnel). | Crust 0.10, trail 0.04, powder 0.025 of the open snow's light at grazing angles. |
| Glints | `look.snow_sparkle` | A crystal face is a tiny mirror: it flashes the light's own brightest point, so it is near white even by a fire. | Half as many, cold white (85% of the flash loses the fire's colour). Under the overcast day almost none (12%), by a fire or lamp more. |
| Wells and tails | `look.snow_wells`, `look.snow_blue` | UNVERIFIED as before: no source found for the shape of a tree well or its tail. | Well 14 cm over 0.32 m became 9 cm over 0.6 m; scour and tail wider and lower; the wells' share of shade nearly halved; blue halved (tint 1.2/1.0/0.72 became 1.1/1.0/0.86); total shade cap 0.42 became 0.32. |
| Ground wind | `look.snow_blown` | Loose dry snow creeps along the surface from about 4 to 5 m/s and is lifted into a running layer above about 8 to 10 m/s (from the Lead's brief; I checked no source: UNVERIFIED). It runs in gusts, not as a steady film. | See below. |

## Ground wind: how it is drawn, and its cost

- **Scrolling sheets, no particles.** Two flat grids (48 m square, 1 m cells, 4,608 triangles each) round each camera, 12 cm and 40 cm over the snow. Their height comes from the game's own snow (the window SnowLook already copies), so they follow every drift. The lower sheet comes in at 4 m/s, the upper from 8 m/s, both full at 13 m/s.
- **One wind.** They read the same wind direction and speed ForestLook reads from the weather (`rig.Snow.WindToward`, `Weather.WindMs`): the wind the fire and the cold read. No second wind.
- **Gusts.** Patches some 20 m across travel with the wind; between them the layer all but dies. The ground's own "blown" film uses the same gust pattern, so sheet and ground agree.
- **Lee of a trunk.** Thinner in the tail behind a trunk, only where `look.snow_wells` has drawn the trees' feet. "Lifts off drift crests" is NOT done: I have no crest signal fine enough; said plainly.
- **Round trunks and rocks.** It does not flow round them. It fades softly where it meets anything solid (depth fade), so it does not cut through a trunk as a hard line.
- **Wind at a place.** `SnowLook.WindAt(Vector3 place)` is the one call left for a local wind (the searcher's downwash). Today it returns the world's wind everywhere. Not wired to anything.
- **Cost.** Graphics card only: 2 draw calls, 9,216 triangles, transparent, one depth read and about five noise reads a pixel; no script work per frame beyond the two draw calls. Measured: day, forest camera, 1920x1080, home PC, NOT alone: today 6.64 ms, with `look.snow_blown` alone 6.91 ms (min 6.51 and 6.68): about +0.2 to +0.3 ms on the card, inside the run's noise of about 0.15. The whole pass 2 pick: 7.39 ms against 6.64 (+0.75; pass 1 measured +0.36). The wind in that run was the snowfall's 1.2 m/s, so the sheets were NOT drawn in the cost rows (they start at 4 m/s): the blizzard cost of the two sheets is NOT measured. Expect more there: two full-screen-wide transparent layers. Rows in `pass2_cost.csv`; the night rows are too noisy to use (today 9.98 ms median against 7.07 for the same picture again).
- **Clips** (animated webp, not in git): `reports/lead/snow-look-2/wind_breeze.webp` (the bench held the wind at 6 m/s; the snowfall's own wind was 1.2 m/s) and `reports/lead/snow-look-2/wind_blizzard.webp` (the game's blizzard, 15 m/s). 7 s each, forest edge camera, standing still, the pass 2 pick on.

## Hooks (exact lines, none made by me)

**1. Track rims: `Core/SnowPrints.cs`, `PressRim` (line 246).** Today the rim only eases the cut up to the untouched top; nothing rises above it. A real footprint pushes snow out: a raised lip a few cm high, lit on one side and shaded on the other. Wanted, draw only:

```csharp
// new rows beside RimSlope: public float LipShare = 0.25f, LipMaxM = 0.03f;
// in PressRim, after `t` is known and before the return: in the outer half of the band the drawn top goes ABOVE the untouched top
float lip = Mathf.Min(LipMaxM, want * LipShare) * Mathf.Sin(Mathf.PI * Mathf.Clamp01((t - 0.5f) * 2f));
return PressPoint(fi, fj, px, pz, top - want * (1f - Mathf.SmoothStep(0f, 1f, t)) + lip, true);
// and `if (t >= 1f) return false;` stays; PressPoint must accept a floor above the untouched top (a negative press) for rim points
```

The same for `PressSole` (line 307), which calls `PressRim` with `outM`. With a real lip in the mesh my shader needs nothing new: the lip is lit by its own normal.

**2. Trail tone: `Core/SnowPrints.cs`, the mesh build (line 693).** `bends` is uv1 and only x is used (`new Vector2(bend, 0f)`). Wanted: the press depth in y, so the shader can darken and smooth the print's floor at 10 cm fineness instead of my 0.5 m window:

```csharp
bends.Add(new Vector2(<the bend as today>, PressAt(fi, fj)));   // uv1.y = this fine point's press, m
```

**3. Real wells, tails and swells: `Core/BornDrift.cs`, `Make` (line 107).** The born drift works on the ground grid and never hears of the trees, so a pole leaves no mark. Wanted: a list of poles in, and after the point passes a small stamp per pole on the loose snow (total snow kept: what the well loses, the tail gets):

```csharp
public static float[,] Make(float[,] ground, float cell, Vector2 windToward, float windMs, float[,] startCover,
                            in DriftParams p, BornDriftSettings b, out float[,] packed, out BornDriftReport rep,
                            IReadOnlyList<(Vector2 at, float radiusM)> poles = null);   // null = as today
// after the point passes: for each pole, loose[i,j] += Well(d) + Scour(d, windToward) + Tail(d, windToward), clamped at 0
// the three shapes are SnowLook.Feet's (SnowLook.cs, "THE TREES' FEET"): copy the numbers from there
```

The caller is the forest's placement (`DeadForestView` knows `ForestTree.Pos` and `ButtCm`). Two limits to say to the office: the ground grid is 0.5 m and a pole is 0.2 m, so a real well needs either the fine print mesh or stays partly drawn; and the shapes are UNVERIFIED against nature.

## Proof that OFF changes nothing

Bench PASS: switches off at the end, no look object, 0 materials left on a bench shader, 0 snow windows, 0 errors in the log. Today against today-again, every pixel: day forest 0, day forest edge 0, night wide 0 different; night by the fire 12,154 pixels (the flames move; pass 1 had about 24,000 there). EditMode tests: 218 of 218 passed.

## Files

- `GrandEngine/Assets/_Survival/Look/Forest/SnowLook.cs`, `Resources/ForestGround.shader`, `Resources/SnowWindSheet.shader` (new), `Editor/ForestLookBench.cs` (parts `feet`, `wind`).
- Stills: on disk only (the commit guard keeps pictures out of git): `reports/lead/snow-look-2/pass2_pairs.png` (today left, pick right: feet, forest, forest edge, night by the fire, breeze, blizzard). Raw 1920x1080 stills in the scratch folder of this session.
