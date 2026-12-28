---
name: climb-play-verdict-12-22
description: 12-22 director hand-played climbing in the playground: low climbs too slow, remove the crawl (climb instead), add a jump on Space, dodge only on Ctrl
metadata:
  type: project
---

12-22, director's first hand play of the playground climbing (laptop f42696e46). His words:
- "anything under 1.8 m is a bit too slow... we can just push ourself right up, no need to hang first"; "below 1 m the animation feels too slow: I press at the wall and the animation steps back and walks to the wall again. We need to find a different way."
- "The ledge grab animation seems to have the knee stuck inside the wall."
- "The transition into crawl is strange and funny... since the crawl looks like climbing anyway, can we just remove the crawl and make it a climbing instead? So after walking, at a certain degree it is all climbing."
- "When I press space and jump out of the wall the pose seems stuck... it should show it pushed out of the wall a bit."
- "We should be able to jump, a normal jump, so we can jump across a small gap in the floor. And we can remove the dodge from space bar and only have it on Ctrl."

**Why:** climbing must be quick and never take control away longer than the height deserves; one climbing language instead of crawl + climb.
**How to apply:** low obstacles = instant step-up/mantle, hang only above ~1.8 m (number is the Lead's reading); Space = jump on open ground, climb at a wall; dodge on Left Ctrl only. OPEN (Lead's question, not answered): does the low slope band (42-60 deg) need gear or is it bare hands. Related: [[free-climb-by-gear]], [[animation-redo-mixamo]].

## 12-23 second play (merged build 65752bec9, by hand)
"For climbing I think many of it is wrong currently. Nothing under 2.6 looks right right now."
- 0.4-0.6 m: no special animation; reach it with the NORMAL jump.
- 0.8-1.8 m: too rushed now; about 1.5 times longer; left hand must reach the ledge for support.
- 2.0-2.6 m: ledge grab is nice, but no dead hang: jump to the ledge and pull up as ONE continuous motion carried by the jump.
- Climb DOWN only when the drop is a bit above fall-damage height; trigger = walk straight at the ledge (auto, no key). Lower: just drop.
- Space at an edge must JUMP (across a hole), never climb down: "counter intuitive".
- Jump animation and the body's real up/down are out of sync.
**How to apply:** speed alone is not the measure; he judges whether the motion is what a real body would do at that height. Ordered from Coder 5 (plan first), Coder 6 for the top edge.

**12-23 play of 6b90ad184, DECIDED (director):** jump felt very low and short: "I want the jump to hang a bit longer... maybe it is a common feeling to have player can jump 1m same as Minecraft or Valheim" -> jump apex 1.0 m, ~0.85 s air (was 0.51 m / 0.45 s), live sliders; this overrides the Lead ruling against a higher jump for a heavy loaded man. Stamina warning shake "is too much, tone it down by 1/3" -> default two thirds, one strength slider. He wants to tune both himself in the Tab panel. Ordered: Coder 5 (jump), Coder 6 (shake + panel rows).
**12-23, amended minutes later:** "1m jump can look too floaty, so I want to try add just more air time first" -> height STAYS 0.51 m, default air time ~0.65 s (soft top); both sliders still in the panel so he can try 1 m himself.

**12-23 verdict on 6b90ad184 (played by hand):** "overall it is a lot better now". Two asks: (1) fall / tumble animation "a bit too funny", wants other choices -> Lead fetched 6 Mixamo clips into Coder 6 worktree fall2/ (Falling A, Falling B, Falling Down, Falling Back Death, Standing Up, Stand Up), Coder 6 builds a live clip picker in the Tab panel; (2) turning from the ledge into the climb-down hold (gear on, face 90) the legs push out from the wall for a moment -> Coder 6.

**12-23 DECIDED (director):** jump across a gap and catch the far ledge with the hands when the jump falls short: "yes it felt intuitive to have it". Bare hands, automatic catch, then the normal pull-up. Ordered from Coder 5 (after the jump air-time sha).

**12-23 phone video of 6b90ad184 (frame sheets in reports/lead/play-12-23/):** director tried to jump a 1 m gap from the 2.2 m block with gear on: got the turn-round hold instead of a jump; legs kick straight out behind him in the turn (the "leg push"); Space push-off threw him across the gap into an automatic climb of the opposite block. All three routed to Coder 6. Also found 12-23: second Play after a stamina fall had no jump/climb (static MoveAct.KnockedUntil, domain reload off); hotfix 7b06651a2 with Coder 2.

**12-23 DECIDED (director, after the phone video; corrects the Lead reading):** (1) he was not trying to jump the gap, but the gap jump is still wanted (Space at the edge jumps, walking off climbs down). (2) Leg push: "that whole beat can be removed, go straight to holding the ledge". (3) Push-off: to a neutral pose as fast as possible, not pushed so far; push-off into another ledge would be a FEATURE later, remove it for now ("now it looks like a bug"); he had spammed Space. Ordered from Coder 6.

**12-23 DECIDED (director):** the camera/body whip comes from pressing Space to climb with his back to the wall (walking backward). Fix: "the character should turn around smoothly instead" (still climbs the wall behind him, real blended turn, camera does not whip). Ordered from Coder 5. Also 12-23: gap catch built (a327069d3), second-Play fix 7b06651a2 on the laptop.

**12-23 DECIDED (director):** climb stamina shown as UI option 1A, a thin line beside him ("1A agree. For climbing"); spec reports/ui/ui-night-1/UI-NIGHT-1.md; ordered from Coder 6 with panel sliders; place to be checked in the real behind-the-back camera. Ammo 2A/2B asked next.

**12-23 night play (c48cb579a, laptop), director: "around 9/10", still wonky sometimes (legs crossing, moving before an animation ends).** His liked panel settings become defaults (shake 0.22, push-off 0.70, over-edge 0.37 s, jump 0.51 m / 0.65 s, line right 0.63 / up -0.26 / length 0.32 / 8.19 px, wall fall C hands+knees, slope tumble A roll, get-up slope B slow). Asks: jump clip and rise must be on one beat (clip starts late); sprint only on the ground, never mid-air; spine/waist spins 360 on walk-back climb-down and on landing; a slope fall must keep tumbling/sliding until walkable ground, not stand up mid-slope.
**DECIDED:** "dont force the camera rotation to the back of the character" when climbing: camera is mouse-only on the wall (he may need to shoot away from the wall); held keys must not flip meaning when the view turns. Body still turns smoothly to the wall. Coder 5 has four, Coder 6 the slope fall + defaults.

**28 Dec DECIDED (director, after playing the hull start):** "I agree that low angle should still be walking and we move climbing a more steeper angle...". The climb start angle goes up on every surface (was 42 degrees; Lead stand-in 55, one number in numbers.csv for him to tune); between them he walks, slowed, no hands. Cause found: the snow mound at the hull mouth (COL_BERM_NoseBank, sides 44-48 degrees, 1.2-2.3 m) started a hand climb. Built stairs are always walked; sheer faces stay as they are. Coder 6, STEP-OVER-1, own branch on 3fa10cf8a.

**28 Dec DECIDED, later the same night (director):** "we dont need to have to thin band of 55 to 60 anymore.. just have it as slow walk. and anything steeper need climbing gear". So: NO bare-hand slope climbing. He walks, slowed, up to one number (stand-in 60 degrees, numbers.csv); steeper needs the climbing gear. The 16 Dec walk limit of 50 and the hands crawl 42-50 are replaced. Land stays 0.25 speed from 42 up; model solids blend full to 0.6. Space onto a ledge and built stairs unchanged.
