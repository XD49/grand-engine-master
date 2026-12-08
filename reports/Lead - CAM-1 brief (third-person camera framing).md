# CAM-1: third-person camera framing and the character's stance

**From:** home Lead, Wed 9 Dec 2026. **For:** Coder 3, after EXP-1b.
**Branch:** `coder3/cam-1` from the tip of `origin/explore/frontier-ring1`. Nothing to main.

## Why

The director sent two reference shots of a squad shooter's over-the-shoulder camera and asked for our camera and character to frame the same way. We match the **framing, distance and stance** (numbers below). We do **not** copy that game's character, armour, cape or colours: our character stays the masked Master.

## Target framing (measured from the reference shots, 16:9)

| | Moving (gun down) | Aiming |
|---|---|---|
| Character on screen | whole body, feet just inside the bottom edge | head to hips only; legs are off screen |
| Character height | about 55-60% of the screen height | head + torso fill the bottom 50% |
| Character centre, x | 0.42 of the width (a little left of centre) | 0.38-0.40 |
| Head top, y from the top | about 0.38 | about 0.50 |
| Camera | behind and a little above head height, pitched down about 10-12° | tight over the right shoulder, level, about 1 m behind the head |
| Horizon, y from the top | about 0.35 | about 0.55 |
| Field of view (estimate) | about 70° | about 55° |
| Crosshair | none shown | screen centre; the character never covers it |

Our bench stills today (`reports/playtest/2026-12-09_char1_*`): moving, the character is about 38% of the height in the walk and under 35% in the run, and the camera sits too high. Aiming is close already but the character sits too low and too far left.

## Work

1. In `Bench_Master`, tune the camera to the table by knobs. If `fight_cam_*` knobs are shared with ring 1, do NOT change them: add `master_cam_*` bench knobs with the new values and list, in your note, the exact `fight_cam_*` values Coder 1 should take over. Blend between the two framings in about 0.25 s.
2. The camera must not clip the ground or walls: a sphere cast from the head to the camera, pull in on a hit.
3. Run: the camera pulls back at most 10% and the field of view opens about 5°. No more; the character must stay big.
4. Stance: gun down when moving (held low across the body, two hands), gun up at the shoulder when aiming. Use a grey box gun (a 0.8 m box with a grip) parented to the right hand until the Lead sends a model. Left hand on the fore-end by simple two-bone IK if it fits the cap.
5. The fire clip stands about 50° side-on. Square it up: aim layer so the shoulders face the aim point within 15°.
6. A measure tool that prints, for each framing: character height as % of the screen, centre x, head-top y, horizon y. Report the numbers against the table.

## Hand-in

Stills `reports/playtest/2026-12-09_cam1_{move,run,aim,aim_fire}.png`, each beside its target numbers, and a 10 s clip. Note `reports/session-log/2026-12-09 Coder 3 - CAM-1.md`. Suite counts. Cap about 250 lines. Say what you could not check (Play mode in batch).

## Director's verdict on our stills (9 Dec, after the brief)

"Our character is too far left and the camera is a bit too far. In both views." Confirmed: match the reference framing, not the costume.
So in BOTH framings: move the character toward the centre (moving 0.42, aiming 0.40 of the width; never further left) and bring the camera closer (the table's sizes are minimums; if in doubt, closer). Show old and new side by side for both.
