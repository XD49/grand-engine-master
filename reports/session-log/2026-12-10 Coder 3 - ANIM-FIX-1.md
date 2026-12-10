# 2026-12-10 Coder 3: ANIM-FIX-1 torso twist calmed (Y)

Branch `survival/anim2`, off the trunk e9f3949b (the trunk has not moved since). Numbers and sheets in `reports/playtest/2026-12-10_animfix1/`.

## Cons first
- **Not checked by the director's eye yet.** The numbers say the swing is half; whether it still "reads like a comic" is his call. Y cycles three states so he can pick.
- **The brief's numbers gave a quarter, not half.** Cutting to 50% AND a 0.2 s low-pass multiply: at walk and run cadence the low-pass alone already takes the swing to about half (measured 0.45 walk, 0.50 run). So the default (CALM) is the low-pass only (`twistKeep` 1.0), which lands on "about half, slower". The brief's literal version (keep 0.5 + 0.2 s, about a quarter) is Y's second state, CALMER.
- **The low-pass lags the swing.** The shoulders now peak later than the hips (that is what "slower" means here). At a hard stop or a sharp turn the torso catches up over about 0.2 s. A lasting turn (the slow middle, 1 s) is kept as it is, so the body does not stay twisted.
- **The head's gaze swing did not drop** (walk 6.0 -> 5.9 deg, run 7.8 -> 8.5 deg peak to peak). The neck turns back by the full cut, so the head keeps the clip's own gaze, which is what the brief asked. If the director wants the head even steadier than the clip, `torso.headCounter` cannot do it; that would be a separate small pass.
- **The arms still swing as the clips (and the heavy run's arm calm) have them.** They now hang from a calmer chest, so they move less across the body, but their own swing is untouched. If the arms still look comic, that is the next pass.
- Stills only (front contact sheets); no video.

## What it does
- After the Animator, in `BodyRig`'s upper-body step (before the lean, the heavy run and the plough twist, which are unchanged):
  - **Measure:** the shoulder line (left to right upper arm) against the hip line (left to right upper leg), both flattened to the ground: the twist in degrees. No bone axes are assumed, so it works on any Humanoid body.
  - **Filter** (`LocoMath.TwistFilter`): the twist's slow middle (1 s) is kept; the swing about it is low-passed (0.2 s) and kept at `twistKeep`.
  - **Apply:** spine and chest turn about the up axis by half each of (shown - clip). The neck turns back by the same amount, so the gaze stays where the clip had it.
- Everything is in `AnimSettings.torso`: `on`, `strong`, `twistKeep` 1.0, `strongKeep` 0.5, `twistSmooth` 0.2 s, `twistMidSeconds` 1.0 s, `headCounter` 1.0.

## Keys (Survival_Anim)
- **Y** cycles: **CALM** (about half the swing, slower; the default) -> **CALMER** (about a quarter) -> **OFF** (the clips' own swing) -> CALM.
- The HUD line at y = 110 shows the state and the twist now (clip / shown).
- Added to `reports/PLAY-TONIGHT.md`.
- F4 lean and F11 heavy run are exactly as they were.

## Numbers (`AnimCheck.CheckTwist`, body A2b, review light, flat bare ground, load 0.5, heavy run on)

Shoulders over hips swing, peak to peak, as shown (the clip's own in brackets):

| | OFF | CALM (default) | CALMER |
|---|---|---|---|
| walk 1.5 m/s | 14.4 deg | 6.6 deg (14.0) = **0.45** | 3.3 deg (13.9) = 0.23 |
| run 4.0 m/s | 82.3 deg | 41.2 deg (83.5) = **0.50** | 20.6 deg (82.7) = 0.25 |
| head gaze swing walk / run | 6.0 / 7.8 deg | 5.9 / 8.5 deg | 5.9 / 7.9 deg |

- The run clip swings the shoulders 82 degrees peak to peak against the hips: that is the comic. The walk's 14 degrees is mild.

## Sheets
- `walk_twist_OFF.jpg`, `walk_twist_CALM.jpg`, `walk_twist_CALMER.jpg`, `run_twist_OFF.jpg`, `run_twist_CALM.jpg`, `run_twist_CALMER.jpg`: front view, six moments each.
- My read: on the run, OFF shows the chest turning almost side-on to the camera on each stride; CALM keeps it mostly square, the pack stays behind the body.

## How to rerun
- In batch: `-executeMethod GE.Survival.Anim.EditorTools.AnimCheck.CheckTwist`.
- From the open editor: the check now stops Play instead of quitting Unity when it is not in batch mode (`Done`), so it can run there (I ran it through the Pipeline `script eval`).

## Tests
- New: `TwistFilter_CutsAndSlowsTheSwing_KeepsTheMiddle`, `TwistFilter_KeepAllNoSmooth_IsTheClip` (also checks `YawBetween`'s sign).
- Full EditMode suite on the pushed sha: see the Lead message.

## Files
- `Anim/LocoMath.cs` (TwistFilter, YawBetween), `Anim/AnimSettings.cs` (TorsoSettings), `Anim/BodyRig.cs` (TorsoTwist), `Anim/AnimRig.cs` (Y, HUD), `Anim/Editor/AnimCheck.cs` (CheckTwist, Done), `Anim/Tests/LocoMathTests.cs`.
