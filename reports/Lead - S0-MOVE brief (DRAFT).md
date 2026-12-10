# S0-MOVE: movement test (DRAFT, not approved, nobody has started)

Written by the Lead, Thu 10 Dec 2026. For the director to check first.

## Goal
Find out whether walking through this world feels good, with a body that does not distract.

## The body
- A plain grey mannequin on the standard human skeleton (Unity "Humanoid"). No face, no costume, clean hands.
- Not the masked character and not the capsule.
- Because it uses the standard skeleton, every animation we set up moves to the final character later without rework.

## Movement rules (realistic first, then tune)
| Ground | Speed against a firm-ground walk | Effort |
|---|---|---|
| Firm ground, packed snow, own old tracks | 100% | normal |
| Ankle-deep snow | about 80% | a little more |
| Knee-deep snow | about 50% | 3 to 5 times |
| Thigh-deep snow | about 20 to 25%, no running | very high |
| Bare ice | full speed, slow to start, stop and turn | normal |
| Steep slope up | slower by angle, then a scramble, then refused | high |
| Steep slope down | faster, then a slide | low |

- The same table drives enemies and vehicles later, each with its own leg length or ground clearance.
- Walking the same line packs the snow: a path you use becomes fast. Fresh snowfall undoes it slowly.
- Stamina is spent by effort, not by a sprint key alone.

## Animation
- Gaits: walk, run, deep-snow trudge (high knees, slow), careful ice steps, scramble.
- Feet land on the ground and each foot plant presses the track (replaces the distance-based tracks from S0-SNOW).
- Body leans into slope and wind. Small detail, do last.

## Camera
- Check it in a pit, under a roof, against a rock face and on a steep slope.

## Done
- Scene `Survival_Move` in `_Survival/Move`, own settings asset, tests, a Play check, stills, a short report: how to play, what feels wrong, real-version estimate.

## Needs the director
- Which mannequin and clips (see the Lead's message). Downloading anything needs his yes.
