# BENCH-FIXES-1: the three fixes from the director's bench verdict of 20 December (Coder 5)

Branch `survival/bench-fixes-1`, on `survival/sleeper-1` @ `3c907c0f7`. 26 December.

The Lead's order: left palm under the fore-end, the torso flip, a real dodge. In that order.

## Weak points first

1. **All three were already built on 20 and 21 December (ANIM-1d to ANIM-1h) and are in `survival/sleeper-1`.** I did not build them again. What I did today: ran their three gates on the trunk's tip and looked at the stills. So this page is a proof that they still stand, plus one doubt (point 2). **Corrected (the Checker's check, main `c66b5b95c`): I wrote that nobody had shown them to the director since. That was wrong.** By the Lead's notes he accepted this hand on 20 December after both drawings (Art's Grip_L_cup v2: "the finger straight up over is acceptable", "Pose final"; his words name the fingers, not the thumb), and he played `4ec00c79` and decided the one running roll for all directions. The Checker found no word from him on the torso flip after the fix; that one is still owed his eye.
2. **The left thumb does not match his second drawing, and I could not make it match.** His drawing (`ArtSource/Characters/BaseMesh/v03_zones/hand_poses/review/director_thumb_drawing_12-20.jpg`) shows a short post on the near face, rising from the bottom edge to about two thirds of the face. Today the thumb lies along the lower edge like a long finger: its tip is 1.9 cm up the 5 cm face, and from its second joint to its tip it runs 3.6 cm up and 8.3 cm forward. That is Art's Grip_L_cup v2 as the Lead wired it on 21 December; it has not changed (the gate's report is the same byte for byte).
   - I tried it more upright: 15 degrees more at the second joint, tip 4.0 cm up. Picture: `thumb_as_is_left_try_15deg_right_near.png` (left as it is, right the try). **The try is not better: it is a long thin finger slanting across the face, not a short post.** The thumb of this hand is about 9 cm from the second joint to the tip. A short post needs a shorter or bent thumb, so it is Art's hand pose or mesh, not a number of mine.
   - The try is a new setting, `cupThumbRise`, **0 by default: nothing in the game changes.** The gate's switch `BENCH_THUMB_RISE` sets it for one run only.
   - Which is right is the director's to say. This is my reading of his drawing, not his word. **He accepted the pose after that drawing (point 1), so my doubt about the thumb weighs less than I wrote: his last word on this hand is yes.**
3. **After a backward dodge the body now stands 10 degrees off the aim** 0.6 s after the get-up (stand and run; it was 0 in the kept report of 20 December). The other 14 directions are 0.
   - **The cause (the Checker, read from code; I checked the lines are there, I did not run it):** `MixBody.cs` 644 to 670. The eased turn back to the aim after a roll needs up to about 770 deg/s for a half turn, the body's cap is 540 deg/s, and what is left when the 0.35 s is over stays. The Checker's sum gives 10.2 deg left from 180 and 0 from 135; the gate reads 10 and 0. It began with `95810aaab` (23 December), which put `!eased` on the line that pulls the body in.
   - **It is not "for a moment", as I wrote.** `settleDeg` is 18, so by the code he stays 10 degrees off the aim until he moves or turns. The director would see him stand a little turned after a backward roll, for as long as he stands still.
   - **The dodge gate cannot go red on this:** it prints the facing after the roll but never judges it.
   - Not mended. Whether it is mended before the first play is the Lead's to say.
4. **The bench gate itself is red, on climbs, not on these three.** The same kind of lines as in the kept report (a foot jumps 3 to 6 cm at a hand-over), and more: "climb drop to freehang: the real camera moves about 150 cm in a frame, out of the picture 1.1 to 1.4 s", "climb hop: a hand goes 12.4 cm in a frame". The foot lines are the bench's own old climbs, held by the Lead ("MixPlay gate red lines"). **The camera jump is new and is not one of the held lines (the Checker): the kept report of 22 December (`d6c35f49e`) says 8.6 cm for "climb drop to freehang, whole" and never out of the picture, and the game uses this clip.** Not looked into here; who takes it is the Lead's to say. The full line is in `bench_gate_spin_and_end_on_3c907c0f7.txt`.
5. All of this is on the animation bench (`Survival_AnimMix`) with the grey stand-in rifle. Not looked at in the one world, and not with a real rifle model: the hand's place is measured against the stand-in's 4.6 cm wide, 5 cm high handguard.
6. A stray line of debug text ("ledges 0.5 / 1.0 m (Space)") is in the far-side still. It is the bench's own label.
7. No film.

## The three fixes on the tip

| fix | what the gate says on `3c907c0f7` | stills |
|---|---|---|
| left palm under the fore-end | hand gate PASSED. Palm 0 deg off the rifle's up, wrist 0.0 cm off its place standing, aiming and walking. Fingers stand up the far face and bend over the top; no thumb bone inside the handguard. | `hand_stand_aim_front.png`, `_below`, `_near`, `_far`, `hand_walk_ready_front.png` |
| the torso flip | five fast spins (800 deg/s, 200 and 360 deg, standing and walking, aiming and not): spine twist never over 70 deg (the limit), 0 sign flips, the body follows at 540 deg/s, the gun is back on the aim 0.08 to 0.18 s after the spin stops. | none (numbers only) |
| a real dodge | dodge gate PASSED. All 8 directions from a stand and from a run play the roll clip (state Roll F2), 3.01 m from a stand, the left wrist at most 2.1 cm off the fore-end. | `dodge_stand_forward_0.png` to `_3.png` |

Files: `hand_gate_on_3c907c0f7.txt`, `dodge_gate_on_3c907c0f7.txt`, `bench_gate_spin_and_end_on_3c907c0f7.txt`, `hand_gate_try_thumb_15deg.txt`.

## What changed in code

`Anim/Mix/MixSettings.cs` (`cupThumbRise`, 0), `Anim/Mix/MixBody.cs` (one line that uses it), `Anim/Mix/Editor/MixPlayTools.cs` (the hand gate reads `BENCH_THUMB_RISE`). Compiled clean. With the setting at 0 the hand gate was not run again; the one line does nothing at 0.
