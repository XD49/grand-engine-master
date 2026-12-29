# FIRE-SHADOW-RANK-1: the two brightest real fires cast shadows

Branch `survival/haul-weight-1`. Behind the switch `fire.shadow_brightest`, off: as before.

## Weak points first

1. **At the hull the hull fire does not cast.** It gives 11 kW; crash fires 5 m and 14 m from it give 27 each. By the rule those two cast, all the time. The hull fire takes a place when one of them burns down, or when he feeds it well past them.
2. **The hull fire's light still goes out among many small fires.** Only the 8 fires nearest the camera have a lamp at all. With six burning sticks round him the hull lamp was off in 58 of 76 looks. The rule keeps the lamp on only for the two fires that cast. Not changed for the others.
3. **The frame time:** see below.

## What the log said before any change (seed 1, night, 8 m from the hull fire)

- Standing, no burning sticks: the hull fire cast in 1 of 19 looks. Two crash fires had the places, and swapped with it as he moved.
- Walking among six burning sticks: the hull fire cast in 0 of 76 looks; the sticks had both places nearly always.

## The rule

| Row | Value (stand-ins) | What |
|---|---|---|
| `fire.shadow_min_kw` | 5 kW | a fire under this never casts. A burning stick gives 1 to 3 kW, the hull fire 11, a crash fire 27 to 32 |
| `fire.shadow_area_m` | 30 m | the area round him: the hull lamp's 10 m reach + 20 |
| `fire.shadow_margin` | 0.25 | another fire takes a place when it gives this share more |
| `fire.shadow_fade_s` | 0.8 s | one shadow fades out, then the other in; never three |

- **A real fire is told by its kW, not its kilos.** The kilos count cold wood lying beside a burning stick too.
- **Brightest = most kW.** By night the lamp's strength is set from the kW, flames or coals.
- **A fire keeps its place by where it burns**, because the drawing of fires changes places in its list whenever one goes out. That gave a one-frame blink of light and shadow in my second run; mended, and six fires going out one after another are now part of the test.
- **The 1.6 m rule holds only for a flame in his own hand.** Before, it also took the shadow from a big fire he stood close to.

## Proof (`reports/hud1/shadows_after.txt`, on the PC)

- Same walk, switch on: the two brightest cast in 74 of 75 looks each. The one other look is the moment the switch was thrown. After it no burning stick cast.
- Three built fires round him, 150 s: never more than two cast. The dimmest cast nothing until the stick fire fell from 48 to 12 kW; then that one faded out and the dimmest in. The biggest step of a shadow in one frame was 0.042, which is the 0.8 s fade itself.
- Clip, on the PC only: `reports/world/fire-shadow-1/walk_off_left_on_right.mp4`, 20 s.

## Frame time: it rises a little

The order was that it must not rise. Measured at the hull by night on the PC (RTX 5060 Ti, 1920 x 1080, middle of 180 pictures each, off and on taking turns to go first), a picture took:

| Where he stands | Off | On |
|---|---|---|
| six burning sticks round him, facing the hull fire | 5.88 ms | 6.17 ms |
| six burning sticks round him, facing away | 6.93 ms | 7.10 ms |
| no burning sticks, facing the hull fire | 5.70 ms | 5.66 ms |
| no burning sticks, facing away | 6.60 ms | 6.95 ms |

Two lamps cast in both. A likely reason, not measured: a big fire's lamp reaches further than a stick's, so more of the world is drawn into its shadow. The laptop was not measured.

In code: `FireScene/FireShadowPick.cs` (the rule and its rows), three small places in `FireLampShadows.cs`, two in `FireView.cs`, one line in `WoodFireRig.cs`. The probe is `Hud/Editor/HudShadows.cs`.
