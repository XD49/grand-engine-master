# NIGHT-FLAKES (try, survival/night-flakes, on trunk cdaf6b92): flakes take the night air, near flakes fade
Only `SnowRig.MakeFlakes` and the flake light, plus the FlameSheet `-flameSet flakes` tool.

1. **Night light.**
   - The flakes are still unlit particles, but their material colour now follows the air (fog) colour.
   - By night they are 2.2x the night air (about the brightness of the moonlit snow on the ground). By day they are white, as before.
   - The tint is set as each frame starts to draw. OneRig (execution order 5000) writes the night air after SnowRig's LateUpdate, so a LateUpdate tint always saw the valley's white sky colour. My first run had exactly that bug.
2. **No firelight on flakes.** Skipped: it needs lit particles or a pass over up to 8000 flakes a frame, which is not cheap.
3. **Near flakes.** URP camera fading on the flake material: a flake fades out from 1.5 m to 0.4 m from the camera. This works by day and night.

## Numbers (960x540 stills; the share of pixels 40 levels over the view's median brightness, before -> after)
- Night snowfall: 8.2% -> 2.1% (fire in view), 7.0% -> 1.4% (no fire).
- Night blizzard: 4.2% -> 2.0%, 4.0% -> 1.5%.
- Day snowfall: 34.9% -> 35.0%, 42.3% -> 42.0% (unchanged, except the near blobs are gone).
- Cost: LightFlakes 0.09 us a call, 0 bytes. Camera fading is a per-pixel depth fade in the particle shader, for the flakes only.
- Suite 895 of 896 passed (0 failed). ONE check PASSED (drift p99 1.88 ms). PerfCheck PASSED.
- Sheet: `reports/playtest/2026-12-11_flame/night_flakes/night_flakes_before_after.png`. It shows night snowfall and blizzard, each with and without a fire in view, plus day snowfall, before and after, with the new night fire from cdaf6b92.

## Cons
- **Night snowfall now reads much quieter.** Flakes are grey-blue specks against the dark air. Steady snowfall at night looks close to calm, and the blizzard reads mostly as faint streaks. If he wants night storms to feel heavy, raise FlakeNight from 2.2 to about 3.
- **Flakes don't brighten near the fire.** Real flakes would sparkle orange in the firelight. Skipped as not cheap.
- **Day near blobs are gone too.** That is a day look change, but only for flakes within 1.5 m of the eye. The far day look is unchanged.
- **Soft blobs between 1.5 and about 3 m are still there**, smaller, and at night now dim.
- **The tint changes for all cameras in a frame** (one material), which is fine with one view camera.

## Pass 2 (Lead: firelight on flakes the cheap way, blizzard a step up)
- **Flake.shader (new, Snow/Resources).**
  - Unlit, alpha-blended and fogged. The near fade (1.5 m to 0.4 m) is now in the shader.
  - It adds orange to a flake by its distance from one fire: (1 - d/reach)^2.
  - Inputs are two shader globals, `_GE_FlakeFire` (position and reach) and `_GE_FlakeFireColor`.
- **FireView** sets those globals for the fire nearest the eye, once a frame (a nearer fire's Show takes over).
  - Reach is 3 m (embers) to 8 m (Big): Steady about 6 m.
  - The colour is (1, 0.55, 0.25) x 0.9 x sqrt(kW/14), at night only.
  - A fire that turns off gives the light up.
- **Blizzard at night:** 3x the air (FlakeNightBlizzard). Snowfall stays at 2.2x.
- **The fog trap:** one comment line where the fog colour is read.
- **Two fires would cost** one more pair of globals, plus one more distance and add per flake pixel (a few ALU). On the CPU it is the same one-a-frame set. N fires would be a small array.
- **Cost:** FireView.Show 0.032 ms a call (0.035 before; within noise), 0 bytes. LightFlakes 0.09 us.
- **Checks:** suite 895 of 896 passed (0 failed), ONE check PASSED (p99 1.87 ms), PerfCheck PASSED.
- **Sheet rows:** night snowfall Steady at 10 m and at 3 m, snowfall without a fire, blizzard with and without a fire, and day with and without a fire. Each is before and after.

### Cons (pass 2)
- **The firelit flakes are subtle.** Within about 6 m of a Steady fire, flakes turn warm cream-orange. But the flake box (40 x 40 m round the eye) puts few flakes in that sphere, so at 10 m it is a scatter of warm specks, not a lit curtain. It does not yet "carry a night storm near home".
  - Next steps would be a stronger add, a linear fall-off, a longer reach, or more flakes near the eye.
- **The blizzard at 3x still reads as faint grey streaks**, far quieter than before. In the stills it is barely different from 2.2x.
- **One fire only.** A second fire nearer the eye takes the light, so the farther fire's flakes go dark.
- **My sheet tool had a bug, now fixed.** The scene's own home fire took the light in the frame of each shot, so the first pass-2 stills showed no firelight. In the game, rendering happens after every fire has updated, so the game code was not affected.
