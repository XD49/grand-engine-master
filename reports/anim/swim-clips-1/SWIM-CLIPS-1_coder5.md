# SWIM-CLIPS-1: the body for swimming (Coder 5)

Branch `survival/swim-clips-1`, with `survival/sleeper-1` @ `bdc570eb2` merged in. 27 December.

## Weak points first

1. **Only two of the eight things asked have a full clip: tread water and swim forward.** Six are gaps: wade waist deep, wade chest deep, enter by walking, climb out on a bank, climb out over an ice edge, going under. "swim to edge" is only the first half of a climb out. "swim floating" is a weak stand-in for going under, not a clip for it. The Lead gave me the gaps on 27 December; that work is not on this page yet.
1b. **Each clip holds the body at its own height, so a change of clip jumps unless the code moves the root.** See "Heights" below. Coder 4 must set a height per clip.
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
| swim forward | `swim forward` | 4.53 s | yes | body flat, head up, the arms stroke in turn (one forward, the other down); not a breaststroke as I first wrote. Downloaded In Place. Hips 0.67 m, head 0.8 to 0.9 m | `swim_forward.png` |
| climb out (first half) | `swim to edge` | 5.00 s | no | swims 1.0 m forward, then comes upright with both hands on an edge at chest height. He does not climb out. The path is kept in the pose | `swim_to_edge.png` |
| enter | `swim fall in a`, `swim fall in b` | 3.00 s, 2.27 s | no | a tumble backward and a jump with tucked knees. Not a walk in (weak point 3) | `swim_fall_in_a.png`, `swim_fall_in_b.png` |
| going under | `swim floating` | 3.60 s | yes | upright, limbs waving (weak point 4) | `swim_floating.png` |
| wade, waist deep | none | | | **not on Mixamo** | |
| wade, chest deep | none | | | **not on Mixamo** | |
| enter (walk to swim) | none | | | **not on Mixamo** as a walk | |
| climb out on a bank | none for water | | | ours already: `climb to top`, `climb braced to crouch`, `climb low a` to `d`; not tried from water | |
| climb out over an ice edge | none for water | | | the same | |

## Heights (the Checker's note 3, the Lead's order)

Read from `swim_clips_numbers.txt`. The water line per clip is my reading of where the surface should cut the pose (at the chin when upright, at the back when flat). It is a proposal; no water was drawn.

| clip | hips over the root | head over the root | water line I would use, over the root | root moved against `swim tread` so the water lines meet |
|---|---|---|---|---|
| `swim tread` | 1.00 to 1.02 m | 1.48 to 1.49 m | 1.40 m | 0 |
| `swim forward` | 0.66 to 0.68 m | 0.81 to 0.88 m | 0.75 m | up 0.65 m |
| `swim to edge` | 1.44 to 1.50 m | 1.44 m at the start, 1.89 m at the end | 1.50 m | down 0.10 m |
| `swim floating` | 1.32 to 1.35 m | 1.87 to 1.91 m | 1.80 m | down 0.40 m |

Without these moves the hips jump 0.33 m from tread to forward, 0.3 m from tread to floating and 0.8 m from forward to the edge.

## Loop seams (the Checker's note 2)

Measured in the fifth run: hips, head, hands and feet 1 ms before the clip's end against the start. `swim tread` 0.0 cm, `swim forward` 0.1 cm, `swim floating` see `swim_run_log.txt`. The most any of these moves in one frame inside the clips is 3.5 to 4.1 cm, so the seams are smaller than one frame's move. Not seen in motion.

## Source and licence

| our file | Mixamo name | Mixamo's description | In Place box |
|---|---|---|---|
| `swim tread.fbx` | Treading Water | (name only) | none offered |
| `swim forward.fbx` | Swimming | (name only) | ticked |
| `swim to edge.fbx` | Swimming To Edge | (name only) | none offered |
| `swim fall in a.fbx` | Falling Into Pool (the first of two) | (name only) | none offered |
| `swim fall in b.fbx` | Falling Into Pool (the second of two) | (name only) | none offered |
| `swim floating.fbx` | Floating | (name only) | none offered |

Source: mixamo.com (Adobe), downloaded 27 December on the character MANNEQUIN_V03 from the director's signed-in Chrome. Licence text: Adobe's "Mixamo | Common questions" page, helpx.adobe.com/creative-cloud/faq/mixamo-faq.html, under "What type of projects can I create with Mixamo?". It opens with the words that characters and animations may be used royalty free; I read only that line, not the full terms. The same holds for every other Mixamo clip in the game.

Run log: `swim_run_log.txt` (the fifth run; the four before it also ended with exit 0, their logs were not kept).

Searches made on Mixamo on 27 December for the gaps: wading (8 results, all waving), drowning (none), heavy (pull, push, lift), climbing (26, the ones we have), injured walk (10). Not yet looked at on the body.

Searches made on Mixamo while signed in (26 December): swim, water, wade, drown, pool, mud, trudge, underwater, sinking, slow walk, floating, snow.

## Code changed (my files)

- `Anim/Mix/Editor/MixImport.cs`: `swim tread`, `swim forward` and `swim floating` loop; `swim to edge` and the two falls keep their path in the pose, as the climbs do. `ClipRig`, `ImportClips` and the pose sampler are opened to the new tool.
- `Anim/Mix/Editor/SwimClips.cs` (new): imports `swim*.fbx` and writes the sheets and the numbers. Run: `-batchmode -executeMethod GE.Survival.AnimMix.EditorTools.SwimClips.SheetsAndQuit`. Ran five times, exit 0, no compile error, no exception (log of the fifth: `swim_run_log.txt`). The first two runs drew one stiff pose five times (a batch run does not redraw the skinned body between poses); the tool now bakes each pose to a plain mesh.

## What I would do for the gaps (not done, not decided)

- Wading: our walk clip, slowed, with the arms held up and out. That is code on the walk, not a clip.
- Enter: a blend from the wade to `swim tread` by depth, no clip.
- Going under: `swim tread` slowed, sinking by code; `swim floating` only if it reads in motion.
- Climbing out: `swim to edge`, then one of our climb clips from the edge.

These are my ideas. Nobody has ruled on them.
