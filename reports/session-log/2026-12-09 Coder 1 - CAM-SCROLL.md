# 2026-12-09 Coder 1 - CAM-SCROLL (hand-over)

Branch `coder1/cam-scroll`, tip **bfa422fe** (pushed). The ring 1 tip (532af846, EXP-3) is merged in.
Full edit-mode suite on that tip: **376 passed / 0 failed / 1 skipped**.

## Commits
| sha | what |
|---|---|
| 8b2946c8 | a. CAM-1/CAM-2 camera: moving 1.85/0.4/1.8, FOV 70, start pitch 12; aim variant C 1.7/0.5/1.84, ads x0.786; 0.25 s smoothstep blend (its own clock, `fight_cam_blend_s`; the gun's `fight_ads_in_s` is untouched); run pull-back x1.1 and +5 deg; sphere cast r 0.2 from 1.6 m. `cam_framing_v2 0` = the old values (`fight_cam_v1_*`). |
| 0c250ad6 | b. SCROLL-1: wheel out in third person = 2 pull-back steps (`cam_scroll_step_m` 0.6), then a 0.4 s glide up to the build view at its closest zoom; in the build view the wheel zooms as before, and wheel-in at the closest zoom glides back down. B uses the same glide. Not while aiming, in a window or down; no hand-over mid-glide; one step per 0.08 s for smooth pads. Knobs `cam_scroll_on/glide_s/third_steps/step_m/tick_s`. Tests: Scroll1Tests (4). |
| 086fb8c6 | c. `master_run_v` 6 -> 4.5. |
| 07683fb7 | e. SAVE-1: a save of another version is not loaded: a warning line, a fresh world, the file kept (`Ring1Save.CurrentVersion` 1). Test added. |
| 52ccb41f | d. Dusk sky: new `GrandEngine/DuskSky` sky shader = the render fog colour at the horizon, x0.8 overhead (`ring1_dusk_sky_grad/top/band`). `ring1_dusk_fog_end_frac` 0.7. Snow flakes fade out from 10 m to 22 m, and flakes above eye height fade sooner (`ring1_snow_fade_*`). Ore glint: smoothness 0.62, metallic 0.45 under ring 1 (`ring1_ore_smooth/metal`). |
| (latest) | Snow: flakes capped at 1.2% of the screen (`ring1_snow_max_screen`), flakes at the lens fade (`ring1_snow_near_m` 0.8), storm streak 0.09 -> 0.05. Still: `c1-snow-small-calm-vs-storm.png` (storm streak still 0.09 in that still). |
| b7477a10, bfa422fe | Tests: MasterTests now expects 4.5. The storm tests already set their own knob on the tip, so I dropped my duplicate line. |

## Stills (reports/playtest/)
- Glide up: `c1-scroll-glide-up-sheet.png` (step 2, mid-glide, build at the closest zoom). Glide down: `c1-scroll-glide-down-sheet.png`.
- Camera moving vs aim C, gun and stance through MasterBody: `c1-cam-moving-vs-aimC.png`.
- Run clip at 4.5 m/s (idle/walk/run weights 0/0/1): `c1-run-clip-4p5.png`.
- Dusk sky + snow fade: `c1-camscroll-03-snowfade.png`; dusk lift 1 for comparison: `c1-camscroll-04-lift1.png`.
- Ore at 30 m, glint off vs on: `c1-ore-glint-off-vs-on.png`.
- FEEL-1: `c1-feel1-frost-full.png`, `c1-feel1-red-edge.png`.

## Checked in Play
- The real wheel path, driven by injected mouse events: 2 steps, then build, then zoom; back in: zoom to the closest, then third, then steps down to 0. It works.
- Gun and stance: the grey-box gun shows. Moving holds it low at the right; aiming shoulders it. Both come through MasterBody.
- FEEL-1:
  - Full frost: wind plays at 0.40.
  - Red edge: shows on a 20-25 damage hit.
  - No console errors from Play. The 100 errors in the console are old edit-mode test noise (`renderer.material` in LeverStand).

## What feels wrong / open
- **Dusk sky:** it was already the fog colour (solid clear = fog colour). The real problem is that the fog colour itself reads near-black, (20,27,40) on screen, next to the lit snow at about 1.6x that. The sky now has the gradient, but it looks almost the same as before. To lift it, `ring1_dusk_lift 1` (still 04) is the knob. I left it at 0 because it is a mood call.
- **Snow after the build view:** the snow box follows the build camera 30 m back, so third person has no flakes for a few seconds after you come back. This happened with B before too.
- **B from the build view:** it lands at whatever third-person step you had, not at step 0.
- **Aim pitch:** the bench aim pitch (4 deg down) has no place in the game, because the mouse owns pitch. It is kept as a knob only (`fight_cam_aim_pitch_deg`). The start pitch is 12.
- **FEEL-1 frost:** at full frost it nearly whites out the whole screen; the character is barely visible. It reads, but it is too much in my view.
- **FEEL-1 red edge:** it tints the whole screen and has a hard rectangular band about 25 px in from the edges, not a soft fade.
- **Ore glint:** it reads at 30 m as a pale sheen, closer to "pale slab" than "faint glint". `ring1_ore_smooth` 0.4 would be subtler.

## What I could not check
- Sound loudness: I can't hear in this session. I read the volumes only (wind 0.40).
- Camera kick feel, and foot slide by eye: stills only. The step phase follows speed / `run_clip_v` by construction.
- The red edge's real 0.35 s flash: I stretched it to 4 s for the still.
- The glide at the real 0.4 s: the stills were taken with the glide slowed to 4 s.

## Next
RAID-4, from this branch. STORM-1 waits for the director.
