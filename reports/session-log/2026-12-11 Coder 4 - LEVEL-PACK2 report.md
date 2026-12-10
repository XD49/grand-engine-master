# Coder 4: LEVEL-PACK2 report (cons first)

Branch survival/levelpack2, cut from trunk 82c6677c.

**Proof** is in reports/playtest/2026-12-11_levelpack/:
- `levelpack2_playthrough.mp4`: the same unedited real-key take, re-recorded, with captions at 64 px that wrap.
- Stills 01-06 and 08-11. The ghost rings are hidden in the stills.
- 07 is the debug still (packed-on-top in red).

## Cons first
1. **The camera is still steep in the take (48°), but no longer top-down.**
   - The capsule reads from behind and above, and the carried mound is visible beside it.
   - A cap of 40° would frame flatter, but then the nearest aim is about 2.1 m ahead instead of about 1.6 m.
   - It is one value: `Dig2Settings.feel.camPitchCapDeg`.
2. **At 5 m the packed patch is a quiet step.**
   - It reads as a flat, slightly greyer area with a sun sheen in clear weather (stills 08 and 10).
   - Mostly its edge and flatness give it away, not the colour.
   - Values on SurvivalGround.mat: `_PackedTint` (0.885 grey) and `_PackedGloss` (0.22).
3. **The packed look fades out between 14 and 40 m from the camera** (`_PackedNear` / `_PackedFar`).
   - Far scoured crust now looks like plain snow, with no lakes (stills 09 and 11).
   - A levelled patch seen from 40 m+ also looks plain.
4. **The carried mound is a grey-box sphere** (0.35 → 0.9 m wide, 0.22 → 0.6 m tall with the load).
   - It is not to scale with a real shovel: the game's scoop is about 0.39 m³.
   - The blade is carried level while loaded.
5. **The big "calm" label next to "feels like" still prints the preset.** It says "calm" in clear weather (stills 10 and 11). It is on the JOB 3 list.
6. **Aiming nearer than about 1.6 m on flat ground is no longer possible with a dig tool.** You step back to dig at your feet.

## The numbers (question 4): nothing is lost
The drive now measures the snow within 7 m of the player before the press, while held, and after the throw.

| | press spot snow (loose) | taken = on the blade | net within 7 m after the throw | landed from the pile centre | gain within 2.5 m of the landing | gain within 1 m of the pile centre (old measure) |
|---|---|---|---|---|---|---|
| round 1 | 0.384 m (0.234) | 0.965 | +0.000 | 0.25 m | 0.965 | 0.689 |
| round 2 | 0.165 m (0.083) | 0.747 | +0.000 | 0.65 m | 0.747 | 0.398 |
| round 3 | 0.023 m (0.000) | 0.567 | +0.000 | 0.72 m | 0.567 | 0.292 |

- **Where the rest went.** Every throw lands whole: the gain around the landing point equals the load, and nothing changes in density on landing.
  - The old measure used a fixed 1 m disc around a planned pile centre.
  - The throw lands at the crosshair at release, 0.25-0.72 m off that centre.
  - Each heap spreads about 0.55 m plus a sampling margin, so part of it fell outside the disc. That was my measurement, not a loss.
- **Why the loads shrink.** The holds are the same length, but each press spot has less snow.
  - The three press spots are 0.6 m apart, and a held scoop widens as it grows (radius ∝ √load).
  - So rounds 2 and 3 press into the rim of the earlier holes: 38 cm, then 17 cm, then 2 cm of snow at the spot.
  - The load also keeps growing during the carry while the button is held (0.70 → 0.97 in round 1). That is the hold rule: it grows to the cap from the press spot.
- **New drive check:** snow within 7 m is unchanged after each scoop-carry-throw (tolerance 2 cm³ + 2% of the load). It passes at +0.000.

## What changed
- **`GroundVertexLit`:**
  - Packed = snow × a neutral grey (no blue).
  - Plus a soft sun sheen (pow 24, strength `_PackedGloss`, shadowed).
  - Faded by distance from the camera (`_PackedNear` 14 m → `_PackedFar` 40 m).
- **`Dig2Rig`:**
  - The blade lump is a white sphere scaled by load/capacity.
  - A loaded blade is carried level (0° instead of 25°).
  - It sets the camera's `PitchCap` from `feel.camPitchCapDeg` (48°) while the rig takes input.
- **`FollowCamera`:** new opt-in `PitchCap` (default 999 = none).
  - The mouse can't push past it.
  - Above it, the pitch eases back down at 120°/s.
- **Drive:**
  - Mass accounting and the new check.
  - Stills 08-11 (calm and clear, 5 m and far).
  - Rings hidden in stills.
- **`tools/anim/make_video.py`:** optional 5th argument for the caption size, and captions wrap.

## Results
- The drive PASSED: one swing per press, the pile only grows, snow is kept, level packs in place, packed-on-top 23/25 vs 0/25.
- Full EditMode suite on this branch: 819 passed, 0 failed, 1 skipped (already ignored), of 820.
