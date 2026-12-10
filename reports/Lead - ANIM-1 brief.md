# ANIM-1: character check

Written by the Lead, Thu 10 Dec 2026. Director approved on 10 Dec: step 1 starts now (Coder 3), the free reference mannequin download is OK, he checks the workflow at the Blender gates (not every production character). Steps 2 and 3 wait for his judgement of step 1.

## Why
Every animated character we have tried looked wonky: the masked character in this game, and Mixamo clips on our own model in Detective Disaster. We do not commit to any animation workflow until one method is shown to look right.

## The question
Which way of making a character and its animation gives a result the director accepts, and what does it cost per character?

## The idea
A wonky character has three possible causes. Past attempts changed all three at once. This check changes one at a time.

| Layer | What goes wrong there |
|---|---|
| Game side | Feet slide because code speed and animation speed differ; feet do not plant on slopes; clips switch without blending |
| Body | Fused fingers, messy surface, automatic rigging binds skin to the wrong bones |
| Clips | Made for other proportions; wrong mood; poor quality |

## Step 1: game side, on a body that is known to be correct
- **Who:** one coder. **Where:** `_Survival/Anim`, own scene `Survival_Anim`, on the valley.
- **Body:** a professionally made mannequin with its own clips. Nothing of ours.
- **Build:** walk and run matched to the real movement speed (no foot slide), smooth blends for start, stop and turn, feet planted on slopes and steps, the body turning the way it moves.
- **Structure (foundation):** the mover (capsule, rules, speeds) decides where the character is; the body only follows and never moves the character. Clips give the base motion; procedural layers on top adapt it to the world.
- **Procedural layers, in this order, each switchable for a before/after video:**
  1. Stride matched to speed (longer or shorter steps, not only faster playback).
  2. Feet placed on the real ground, hips lowered so both feet reach (slopes, steps, pit edges).
  3. Feet sink into snow to the depth of the track; knees lift higher as snow gets deeper; blend toward the trudge gait.
  4. Body leans with slope and with wind.
  5. Later, not in this step: hands to tools and to the ground, stumble and fall.
- **First task:** report what the project's Unity version offers for this (Animation Rigging package, Playables, any motion matching option) and name the choice before building.
- **Show:** a 30-second video: walk, run, stop, turn, up a slope, down a slope, across a pit edge, through knee-deep snow. One still with the feet in close-up on a slope.
- **Pass:** the director watches it and sees nothing wonky. If this step fails, the fault is in our code and no character art will fix it, so steps 2 and 3 wait.

## Step 2: the body
- **Who:** Art makes the bodies, the coder puts them into the step 1 scene unchanged.
- **Same clips, same code, three bodies of ours:**
  - A. Generated model with automatic rigging (what we did before).
  - B. Generated model, cleaned in Blender: separate fingers or mitten hands, skin binding fixed by hand at shoulders, elbows, hips, knees.
  - C. A simple body built for animation from the start: separate rigid parts (coat, arms, legs, hood), few bends. This fits our "rigid machines" art method and a heavily clothed person in the cold.
- **Show:** the same 30-second video for each, side by side with the mannequin.
- **Record:** hours of Art work per body.

## Step 3: the clips
- **Who:** the coder, on the body that won step 2.
- **Gaits the game needs that a basic set lacks:** deep-snow trudge, careful steps on ice, scramble up steep ground, carrying a load, swinging a tool.
- **Compare sources for the same two gaits (trudge and tool swing):**
  - Free library clips.
  - A bought, professionally made pack.
  - Generated motion (text or video to animation).
  - Editing a good walk in Blender into a trudge.
- **Show:** side-by-side video per source. Record cost and hours.

## Result
- One page: the method that passed, with cost per character and per new clip, and the limits it puts on character design (for example: stay near standard human proportions, mitten hands, rigid coat).
- The director picks. Only then does any real character work start.

## Where the director checks in Blender (step 2, bodies B and C)
Art prepares one .blend per body and stops at each gate until he has looked.
1. **Gate 1, skeleton, before any weights.** Rest pose (arms out, palms down, feet forward), joints placed at the real shoulder, elbow, wrist, hip, knee, ankle. Wrong joints here cannot be fixed by weights or by retargeting later.
2. **Gate 2, weights, before any clip.** The file holds a "stretch test" action: arms up, arms forward, elbow fully bent, wrist turn, deep squat, high knee, spine twist, head turn. He scrubs it, fixes or marks the bad weights. This is the gate where his time helps most.
3. **Gate 3, three clips on the body in Blender, before Unity.** Walk, run and one tool swing. Check hands against the body, feet against the floor, the coat against the legs.

## Rules
- Clean code area as the other stage 0 tests; no old code touched; the body uses Unity's standard human skeleton so clips move between bodies.
- No sound, no gameplay, no camera work beyond what the video needs.
- Each step ends with a video for the director. No step starts before the one before it is judged.

## Needs the director's yes
- Downloading a reference mannequin with clips for step 1 (free).
- Any bought pack in step 3: named with its price before buying.
- Any sign-in to an outside service: he does that himself.

## Guess at size
Step 1: about 1 day. Step 2: 1 to 2 days. Step 3: about 1 day. Not measured.
