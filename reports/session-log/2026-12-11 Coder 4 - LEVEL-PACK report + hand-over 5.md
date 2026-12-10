# Coder 4: LEVEL-PACK report (cons first) + hand-over 5 for JOB 3 and JOB 4

- **Branch:** survival/levelpack. Trunk 79aace5c (WORLD-DRIFT) was merged with no conflicts; ShiftSnow and WorldDrift both survive.
- **Worktree:** D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4.
- **Proof** (reports/playtest/2026-12-11_levelpack/):
  - `levelpack_playthrough.mp4`: 29 s, unedited, real keys. Captions show the keys held.
  - Stills 01-06, plus 07, a debug still where packed-on-top is red.

## Cons first
1. **The camera looks steeply down when aiming close.**
   - The scoop and pile shots are almost top-down (the third-person camera pitches with the aim).
   - It reads, but the director will see the capsule from above most of the take. This is a camera question, not LEVEL-PACK.
2. **The packed tint shows everywhere snow is packed on top, not only on levelled patches.**
   - Wind-scoured crust far away and trodden footprints also go pale blue-grey (see 07: the big red band on the right is scoured crust).
   - That is true to the data (packed is packed), but it may read as "ice" patches he did not make. The tint strength is one material value (`_PackedTint` on SurvivalGround.mat).
3. **The levelled patch edge follows the brush, so a straight-sided shape shows (06_overview).**
   - The edge is soft per pixel, not 0.5 m blocks, but the outline is polygonal at the brush size.
4. **The hole-edge still (01) is too close to judge well.**
   - It shows a smooth bank with no block steps, but the framing is poor. The video shows holes better.
5. **The level check allows 0.026 m³ of change in the ring around the patch** (rule: < 0.04).
   - It is packing at the brush rim, not snow thrown; the control ring did not change.
   - The old rule threw 0.237 m³ into a pile.
6. **The drive runs in Survival_One only.** Survival_Fire tools are not driven yet (JOB 3 item 1).
7. **The ghost ring (brush preview) shows in the stills.**

## What passed
- **Shovel, 3 rounds** (press = 1 swing, hold grows the load, turn, release on the pile):
  - Pile 1.136 → 1.827 → 2.225 → 2.517 m³.
  - The pile was never dug (tolerance 5 litres).
- **Level:**
  - Packed under the patch 0.211 → 0.403 m³.
  - Loose 0.237 → 0.000 m³ (keep 0.33, mass kept).
  - Nothing thrown off the patch.
- **Packed on top:** 23/25 sample points on the patch vs 0/25 at an untouched control spot.
- **HUD crust line** shows ("snow here 10 cm on 19 cm crust").
- **Full EditMode suite on the merge b6846cb6:** 819 passed, 0 failed, 1 skipped (already ignored), of 820.

## How it works (for review)
- **Shader:** `GroundVertexLit` reads the packed share from uv0.y − 1 and blends `_PackedTint` with a little noise.
- **Data:** `GroundChunks.PackedTopAt` = packed exists and less than 4 cm of loose covers it.
- **Near mesh:** `SnowPrints` (the fine near-player mesh) now uses the same cover/packed uv path with a bilinear ground colour. Footprints count as packed.
- **Real-key driver:** `One/Editor/PlayDriveTools.cs` (`-executeMethod GE.Survival.One.EditorTools.PlayDriveTools.LevelPack`).
  - Queues Input System keyboard/mouse state from PlayerLoop hooks.
  - `Core/CursorGate.Driven` stands in for the cursor lock in batch mode.
  - Grabs frames to Logs/drive_levelpack_frames.
  - Extend it with a `Fire` take for JOB 3.
- **Also changed:**
  - `Dig3SceneTools` hold-and-sweep check rewritten as press-hold-carry.
  - The SmoothTools swing probe targets one ScoopVolume.

## JOB 3 started (in this commit, NOT yet verified in a capture)
- **Item 3, weather label:** `SnowRig.WeatherLabel()` prints e.g. "windy, wind 6 m/s" when WindAdd is set. The big "calm" next to "feels like" is drawn elsewhere and still prints the preset; fix it too.
- **Item 2, hurt flash:**
  - FireRig: an orange edge vignette only while `HurtNow > 0` (flame radius / lit spill), fading at 1.8/s.
  - Plus the line "burning: step out of the fire" at bottom centre.

## Next (in order)
1. **JOB 3:**
   - Tools in Survival_Fire: add a Fire take to PlayDriveTools.
   - Night sky fill.
   - Top-left HUD overlap.
   - Fix the big "calm" label.
   - Verify items 2 and 3 in frames.
   - Full fire-loop video.
2. **JOB 4 flame look:** replace FireView's egg (sphere flame + coal sphere) with noise-animated quads or a small particle set.
   - States: catching, steady, wind-torn, dying/embers, wet/steam, drowned, oil.
   - Wood chars and shrinks; light radius and flicker follow kW; smoke leans with the wind.
   - Stills of every state side by side, day and night. All states in the JOB 3 video. State the cost.
3. **Same rules as hand-over 4:**
   - Stay out of BornDrift/BornSnow/DriftRules/the walker. No Survival_World.
   - Revert TimeManager.asset after batch runs. No bare stash.
   - Check Unity.exe before batch runs. Cons first.
