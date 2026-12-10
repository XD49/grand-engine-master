# Coder 3 hand-over: ANIM-FIX-1 and TEX-2 part 2 (queued, not started)

- **Written:** 2026-12-10, after PLAY-PREP. My context was about 85% full, so I wrote this instead of starting.
- **Wait:** do not touch the editor until the Lead says the playtest is over. The director is playing in this Unity.

## Where things are
- **Worktree:** `D:/Game Dev/GE-raider`, branch survival/anim, at trunk e9f3949b (origin/explore/frontier-ring1). Both jobs go on a new branch off the trunk.
- **Uncommitted:**
  - `reports/PLAY-TONIGHT.md` (the director's key sheet);
  - this file.
  - Everything else untracked there is old and not mine (ArtSource/Anim, the start1b pngs, the anim1 frames): leave it alone.
- **The editor:** open on Survival_Move. It reopens the scene named in `GrandEngine/Library/LastSceneManagerSetup.txt`; I edited that file to make it Survival_Move.

## ANIM-FIX-1: shoulder twist half as big and slower, with an old/new key
- **Where the twist comes from:** the comic shoulder swing is in the clips themselves (the UAL locomotion). It is not in our code.
  - Our only code twist is the plough twist (`AnimSettings.snow.ploughTwistDeg` = 7, `BodyRig.cs` around line 332). It only works in deep snow.
- **Plan:**
  - Run in `BodyRig`'s upper-body pass (around lines 314-337, which already turns spineB/chestB after the Animator).
  - Measure the chest's yaw relative to the hips about the body's up axis.
  - Low-pass it, so it is slower: a time constant around 0.15-0.25 s.
  - Then rotate spine and chest by **minus 50%** of the raw yaw, plus the smoothing difference. The result is half the amplitude, lagged.
  - Rotate neck/head back by the same amount, so the head still faces the move direction.
  - Do the same for the arms' swing only if the director still sees comic arms.
- **Settings:** in AnimSettings, e.g. `torso.twistKeep = 0.5`, `torso.twistSmooth = 0.2`, `torso.on`. No hand-typed numbers in code.
- **Key:** a free one in AnimRig. Free now: **Y**, **U**, **I**, **O**, **K**, **L**. Used: F1-F12, T, X, V, H, - and =. Show it on the HUD line at y = 70 or 90.
- **Keep:** the lean (F4) and the heavy run (F11) exactly as they are.
- **Check:**
  - Add a number to AnimCheck: chest-vs-hips yaw amplitude (peak-to-peak) during walk and run, old against new. Expect about half.
  - Add a LocoMath unit test for the filter.

## TEX-2 part 2: texture density, character beside props
- **Input:** read Art's table first, `ArtSource/Characters/AnimCheck/_gates/TEX2_density.md`. It may still be in progress; it is not mine.
- **Props:** take them from the existing art the trunk already imports: tool, crate or scrap pile, campfire, bench, sledge, one building. `ArtSource/ART-2_import_list.md` lists what is in Unity.
- **One key switches two modes:**
  - (a) Same density: every prop at the character's pixels per metre at 1024.
  - (b) The old ladder: character 1024, props 512.
- **Making the sizes:** reuse `Editor/TexSizes.cs`. It already makes real downscaled copies, box-filtered in linear light, with the importer settings copied.
  - Generalise it to any texture plus a list of sizes.
  - A target bigger than the source must **not** be upscaled. Use the source and print "needs N px, source has M" on screen.
- **Pixels per metre:** texture px divided by the object's size in metres along its UV. Prefer Art's table. If you have to compute it, use the mesh's UV area against its world surface area: `sqrt(uvArea * px^2 / worldArea)`.
- **On screen, per object:** name, texture size, px/m, and the shortfall if any.
- **Scene:** Survival_Anim is simplest. Place the props in a row beside the body on the flat, and reuse V for the views.
- **Stills:** reuse the `AnimCheck.CheckTex` pattern (frozen pose, same RT, crop, `tools/anim/tex_sheets.py`) into `reports/playtest/2026-12-10_tex2/`.

## Gotchas
- **Batch runs reformat `GrandEngine/ProjectSettings/TimeManager.asset`.** `git checkout` it before every commit.
- **Domain reload is off** (EnterPlayModeOptions = 1), so editor statics persist into Play. That is what makes the batch Play checks work.
- **A quick "every scene enters Play" check:** a temporary editor script.
  - It opens each scene, sets `isPlaying = true`, waits 12 s, counts Error/Exception logs, then calls `EditorApplication.Exit`.
  - Run it with `-batchmode -executeMethod` (with graphics).
  - I used it for PLAY-PREP and deleted it. Rewrite it if needed; it is about 25 lines.
- **Tests:** `-runTests -testPlatform EditMode -nographics -testResults x.xml`. Last run: 718/0/1, GE.Survival 100/100.
- **Shell:** `cd` resets between Bash calls; use absolute paths.
