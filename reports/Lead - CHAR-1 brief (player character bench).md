# CHAR-1: the player character on a Unity bench, first draft with animation

Written by the Lead, Wed 9 Dec 2026. For **Coder 2 on PC1**, after EXP-1. Ordered by the director ("a real first draft with animation", made with Tripo, masked). Serves ROADMAP: the third-person view of ring 1 (the character is on screen all the time).

## What you get (on main)
- `ArtSource/Creatures/Master/tripo_v02/anim/tripo-out/master2anim-e314942b/model.fbx`: one skinned mesh, 8,346 triangles, one texture, a 67-bone skeleton with **Unity humanoid bone names** (Hips, Spine, Chest, UpperChest, Neck, Head, Left_UpperArm ...), and five clips in place (no root motion): `idle`, `walk`, `run`, `shoot`, `hurt`.
- `.../tripo_v02/rig/tripo-out/master2rig-c177e128/model.fbx`: the same model rigged, no clips.
- Look: `.../tripo_v02/target.png`. Stills of every clip: `.../tripo_v02/check/master_v02_anim_sheet.jpg`.
- Known from the Lead's Blender check: idle, walk and run are usable. `shoot` is a KNEELING shot and `hurt` is a fall to sitting: both are the wrong kind for us; keep them as clips but do not build on them. The imported size is not 1.8 m: scale on import so the figure stands 1.8 m tall.

## Where you work
- Branch `coder2/char-1` from the newest `origin/explore/frontier-ring1`. **New files only:** `Assets/_Game/Art/Master/` (copy the FBX), `Assets/_Game/Scripts/MasterBody/`, `Assets/_Game/Scenes/Bench_Master.unity`, tests, knobs `master_*`. Do not edit existing scripts (the ring 1 player is Coder 1's).

## Build (cap about 300 lines)
1. Import as **Humanoid** (avatar made from this model). Report every bone Unity could not map. One material, the texture point-filtered at PS2 size as a knob-free import setting (try 256 and 512 and say which reads better at the game camera).
2. `MasterBody`: one component a host can hold, the same idea as `Raider4Body`: `Attach(host)`, `SetMove(speed, turnDps, aiming)`. Idle, walk and run blended by speed (walk clip matched to about 1.6 m/s, run to 6 m/s: set clip speed so feet do not slide; report the foot slide you measure). No root motion; the host owns the position.
3. **Aim without a clip:** when aiming, the spine and right arm are turned by code toward the aim point (a simple upper-body turn + arm raise, by knobs), so the character can walk while aiming. This replaces the kneeling `shoot` clip. It will look stiff; that is accepted for a first draft.
4. Bench scene: flat checker ground, the game camera from the `fight_cam_*` knobs (walking and aiming), WASD to move, Shift to run, right mouse to aim. Speed on screen.
5. Tests (edit mode): the avatar is valid and human; the blend picks idle at 0, walk at 1.6, run at 6; aiming turns the chest toward the target within a tolerance.

## Done looks like
- Suite green plus your tests; the bench plays.
- Stills in `reports/playtest/` named `2026-12-09_char1_*`: standing, walking and running from the game camera, aiming from the aim camera, and one close-up of the worst skinning problem you can find (shoulders, hips, the cable coil). A short clip if you can.
- Finish note with: unmapped bones, foot slide numbers, what looks wrong, and the exact lines Coder 1 would add to put this body on the ring 1 player behind a knob.
- Push; report the tip with `git rev-parse HEAD`.

## Rules
- No new art, no model edits (tell the Lead what to change in the model instead), no sound, no deletes or force-pushes. Answer in English.
