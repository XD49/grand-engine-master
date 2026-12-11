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
