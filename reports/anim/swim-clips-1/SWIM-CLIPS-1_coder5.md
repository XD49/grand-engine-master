# SWIM-CLIPS-1: the body for swimming (Coder 5)

Branch `survival/swim-clips-1`, with `survival/sleeper-1` @ `bdc570eb2` merged in. 27 December.

## Weak points first

1. **Four of the eight things asked have no clip.** Wade waist deep, wade chest deep, enter by walking, and going under are not on Mixamo. Climbing out (bank, ice edge) has no water clip either. See the list.
2. **The stills are five poses per clip on the bare body.** No pack, no rifle, no water. I looked at every sheet. I did not see the clips move, so "heavy and loaded" is not judged.
3. **The two falls into a pool rise high before they drop.** The hips go up to 2.8 m and 3.8 m over the root in the pose. They are a jump or a tumble, not a walk in. I would not use them as they are.
4. **"Floating" is a man upright, waving his arms and legs.** It reads as a man hanging in the air. It is weak for going under.
5. Nothing is wired. No controller, prefab or settings file is changed. Coder 4 wires them.
6. The import tool was changed in two rules (below). A later full ANIM-1 build will now also read the six swim files; they join no state.

## What is on the branch

Six clips in `GrandEngine/Assets/_Survival/Art/Characters/Mannequin_v03/Clips/`, from Mixamo on our rigged body, FBX binary, with skin, 30 frames a second, no keyframe reduction. All six import as Humanoid on the clip rig's avatar, like every other clip. Numbers per clip: `swim_clips_numbers.txt` (heights of hips, head, hands and feet over the root, for placing the water line).

| asked | clip file | length | loop | what the sheet shows | still |
|---|---|---|---|---|---|
| tread water | `swim tread` | 3.00 s | yes | upright, knees cycling, arms sculling in front. Hips 1.0 m, head 1.5 m over the root | `swim_tread.png` |
| swim forward | `swim forward` | 4.53 s | yes | breaststroke, body flat, head up. Downloaded In Place. Hips 0.67 m, head 0.8 to 0.9 m | `swim_forward.png` |
| climb out (first half) | `swim to edge` | 5.00 s | no | swims 1.0 m forward, then comes upright with both hands on an edge at chest height. He does not climb out. The path is kept in the pose | `swim_to_edge.png` |
| enter | `swim fall in a`, `swim fall in b` | 3.00 s, 2.27 s | no | a tumble backward and a jump with tucked knees. Not a walk in (weak point 3) | `swim_fall_in_a.png`, `swim_fall_in_b.png` |
| going under | `swim floating` | 3.60 s | yes | upright, limbs waving (weak point 4) | `swim_floating.png` |
| wade, waist deep | none | | | **not on Mixamo** | |
| wade, chest deep | none | | | **not on Mixamo** | |
| enter (walk to swim) | none | | | **not on Mixamo** as a walk | |
| climb out on a bank | none for water | | | ours already: `climb to top`, `climb braced to crouch`, `climb low a` to `d`; not tried from water | |
| climb out over an ice edge | none for water | | | the same | |

Searches made on Mixamo while signed in (26 December): swim, water, wade, drown, pool, mud, trudge, underwater, sinking, slow walk, floating, snow.

## Code changed (my files)

- `Anim/Mix/Editor/MixImport.cs`: `swim tread`, `swim forward` and `swim floating` loop; `swim to edge` and the two falls keep their path in the pose, as the climbs do. `ClipRig`, `ImportClips` and the pose sampler are opened to the new tool.
- `Anim/Mix/Editor/SwimClips.cs` (new): imports `swim*.fbx` and writes the sheets and the numbers. Run: `-batchmode -executeMethod GE.Survival.AnimMix.EditorTools.SwimClips.SheetsAndQuit`. Ran three times, exit 0, no compile error, no exception. The first two runs drew one stiff pose five times (a batch run does not redraw the skinned body between poses); the tool now bakes each pose to a plain mesh.

## What I would do for the gaps (not done, not decided)

- Wading: our walk clip, slowed, with the arms held up and out. That is code on the walk, not a clip.
- Enter: a blend from the wade to `swim tread` by depth, no clip.
- Going under: `swim tread` slowed, sinking by code; `swim floating` only if it reads in motion.
- Climbing out: `swim to edge`, then one of our climb clips from the edge.

These are my ideas. Nobody has ruled on them.
