---
name: character-motion-heavy-loaded
description: "12-10 director's notes on the character check - body A picked by eye; motion must feel heavy and loaded, not cartoony; forward lean; deep snow = capped foot lift then dragging gait"
metadata:
  node_type: memory
  type: feedback
  originSessionId: fbdc3e53-c488-491d-a4bb-0098d222fd33
  modified: 2026-12-10T05:27:47.128Z
---

Director watched the ANIM-1 four-body video (Thu 10 Dec 2026) and said:
- Body A (the generator's own rig) looks best to him. The Lead, Art and Coder 3 had ranked B first; his eye decides the look.
- The run is too cartoony, "like floating". For us it must feel heavy and loaded.
- The walk: upper body leans forward a bit, like carrying a backpack or exhausted.
- Knee-deep snow: the foot rose impossibly high and the legs went buggy. Cap how high the foot can lift; past the depth where the foot can leave the snow, it is a different walk: dragging the foot through the snow, with more friction.
- He said these can be fixed later in fine tuning.

**Why:** the game is a hard, cold survival game; a light, bouncy character breaks the mood (see [[dream-game-vision]], [[realistic-movement-greybox-body]]).

**How to apply:** judge any locomotion clip or procedural layer against "heavy and loaded" before showing it. Stock mannequin clips are too light as they come. Deep-snow gait = step over while the foot can clear, then plough; the movement rule's drag should change at the same depth.

**12-10 evening (official play of Survival_Anim):** lean ON = liked; heavy run = on the right track. Base animation rotates the shoulders too much and too fast, "reads like a comic": cut shoulder twist amplitude and speed. (Real-world support: a loaded pack locks the torso, shoulders barely counter-rotate.)

**12-11 approved ("Yes wind and load affect walking speed"):** headwind and carried load slow the walk (MOVE-LOAD, Coder 3, survival/moveload). Lead's starting numbers: headwind free under 5 m/s, x0.90 at 10, x0.70 at 15, x0.45 at 20, floor x0.30; tailwind up to x1.05; load free to 10 kg, x0.75 at 30 kg, x0.50 at 50 kg; multiply with snow, floor x0.12. Before this, no Move rule used wind or load.

**Sun 13 Dec 2026 ~02:10, capsule -> mannequin DECIDED:** director's yes: the grey mannequin (body A, Humanoid IK) replaces the capsule starting with the cold-1 flashlight job (head look, arm aim, body turns past a limit, all by IK); it becomes the one player rig with the one-night scene; poses (axe, lift, trudge) come with the feature that needs them. Shoulder twist: he believed the 12-10 "comic" shoulder rotation was already damped; the Lead had no record of a fix, so Coder 3 was asked to check and damp it (start x0.4, low-pass) with before/after. Lead error to avoid: quoted his 12-10 morning "floaty run" note after he had already called the heavy run "on the right track" that evening; read the whole memory before citing it.

**Sun 13 Dec 2026 ~01:05 real:** (1) He tried the shoulder damp (calm and calmer): still wrong. His words: "the graph of the movement makes it look comicky". The fault is the motion CURVE (hand-keyed, snappy easing), not twist amount; damping cannot fix it; needs motion recorded from real bodies (Mixamo with careful retarget, or Tripo if its curves hold). (2) Run too fast: approved 4.0 -> 3.0 m/s base (walk 1.5 stays); "we make speed somewhere else as an unlock" = faster movement is a later unlock (gear/vehicle), not base speed.

**1 Jan 2027, DECIDED (director): 14 degree lean** for the unarmed walk hunch (clip A 8 / B 14); rifle held stays without it. Passed to Coder 5 for joint-17.

**2 Jan 2027 UPDATE (director): "no loaded feel anymore. I will be the judge of that."** Said when the Lead proposed a long roll recovery to fit the heavy loaded feel. Do not push a loaded/heavy feel onto player moves any more; he judges player feel himself by playing. Lead reading (mine): this withdraws the heavy-loaded direction as a Lead argument; whether existing run/walk weight changes is his call when he plays, not asked yet.
CONFIRMED by him 2 Jan: "From now on" = applies to new work only; existing run/walk are not to be changed for it.
**3 Jan 2027, DECIDED (director) from room 8 play, fast fix: "space bar in Fight mode should be dodge roll instead.. and remove dodge roll from ctrl... Ctrl is always crouch.. the current dodge roll felt unreponsive in real scenerio.. 1 in fight mode... space bar always leap.. plus directional input from the player.. leaping leave the player lie on the floor from the leap position.... the player will lie there untill player input movement then the character will standup and start running again. 2 however when leap.. if we time it right at the momemy right before landing.. we will trigger a dodge roll instead.. and we roll up to walk position with less speed lose and keeping momentum.."** = Fight mode: Space = instant leap in the held direction, lands lying until a move input; a timed press just before landing = roll to his feet keeping momentum; Ctrl = crouch always. Lead stand-ins (rows): 0.2 s safe window at the leap start, no direction = backward, ledge in front = climb, no shooting while lying, stand-up 0.5 s, roll window 0.20 s. Ordered from Coder 3 (first in queue), clips from Coder 5 after its file list. He first sent the note to Coder 4 by mistake; Coder 4 told to ignore.
