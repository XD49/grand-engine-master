---
name: snow-approved
description: "12-09 director said yes to falling snow particles (right after ring 1 pass 1) and an interactive snow floor (own job after his Friday play)"
metadata:
  type: project
---

Director, Wed 9 Dec 2026: asked for snow particles and an interactive snow floor; said "yes" to the Lead's plan.

- SNOW-1: falling snow, one particle system on the camera, first job after pass 1 is whole.
- SNOW-2: snow floor as its own job after his Friday 11 Dec play. Flat version first (trail map ~60 m around the player, tracks from feet, sledge, enemy legs; snowfall refills them; snow melts where the one heat field is warm). Depth only if the flat one feels thin. No far or saved tracks.

**Why:** tone ([[dream-game-vision]], [[mood-beyond-the-fog]]) and the melt shows the warm radius in the world instead of UI ([[systemic-game]]).
**How to apply:** jobs are written in `reports/Lead - Ring 1 briefs (pass 1).md`, last section; neither delays the Friday slice.

**1 Jan 2027 (director asked):** "Can we have art work on snow shader proposal ... more realistic ? Subsurface ? ... Better tree generations and logs ?" Ordered at office Art as two picture proposals, SNOW-LOOK-1 and TREE-LOOK-1 (each idea before/after in the game scene, day + night, real reference photo, frame cost); nothing into the game before his yes.
**1 Jan (director):** "The tree i think should have more detail bark texture. And when cut we see the ring and lighter wood inside. Open one art session at home." Home Art session `local_60c8f669-9b37-4848-8cab-4f777e99e18e` (art-tree-look) does TREE-LOOK-1 (bark levels, cut faces with rings, shapes, logs; proposal only). SNOW-LOOK-1 is the office's (Fable), after joint-16's runs.
**1 Jan 2027 later (director, after the forest look stills):** "I think night is okay" (night set of FOREST-LOOK-1 goes to joint-17 behind switches). "what i ask for was new snow shader and new tree model with realistic texture (still low res). Snow is really big part of the screen during the day. We should have it beautiful snow." The Lead's forest-look brief had covered only air and light. Now: SNOW-LOOK-2 = in-game snow shader by home Coder 7 (`look.snow_*`, day judged first); office SNOW-LOOK-1 picture proposal dropped. Trees stay with Art's TREE-LOOK-1 (page ready, his answers owed).
**1 Jan 2027 (director, on snow pass 1):** "can we also add ground wind like skyrim too ? Where wind blow loose snow up from the ground... and yes add snow details. The flakes shader. So we can see that it is abit grainy". Both ordered in snow pass 2 at Coder 7: ground wind (loose snow streaming along the one world wind, by wind strength, judged in motion) and a grainy crystal surface with small cold glints.
**1 Jan 2027 (director, on snow pass 2):** "I cant see the snow grain .. can snow also have surface noise bump abit ? Realistic snow texture." Sent a phone screenshot of real snowfield photos (reports/lead/snow-look-2/ref/director_snowfield_ref_01-01.png): wind-carved lumps, ripples and scoured patches at every size, lit from the side, blue in the hollows. Lead's reading: pass 2 grain is too fine and too low in contrast; he wants medium-scale surface relief (bumps, crust, wind ripples) that reads from the play camera, not only crystals at the feet. Pass 3 ordered at Coder 7.
**1 Jan 2027, second reference (a snowboard game screenshot, overcast day, reports/lead/snow-look-2/ref/director_game_snow_ref_01-01.png):** "The snow should have grainny noise and faint blue shadow around". = coarse visible grain over the whole ground from the play camera, churned lumps beside packed snow, and a faint blue shade around bumps and under things, all in flat overcast light. So the white day must carry it too; not only the low sun.
**1 Jan 2027 (director, on pass 3b):** "I agree that the squeaky line doesn't work. It should be more organic and natural of how snow bump happen on the surface, and it shouldn't repeat. Now we see it repeat. ... the whole thing can be a little bit whiter ... we see faint grain in the white snow, but in the shadow we see a bit more." = no outline strokes, organic non-repeating bumps, snow a little brighter, grain faint in lit snow and stronger in shade. Pass 3c ordered. Blue-tinted shade approved (see washed-out-look).
**1 Jan 2027 (director, on pass 3c):** "I think I want the bump higher, and can we combine the old squeaky line too? I think squeaky line is not that bad, it's just that it repeat." = bumps stronger; the 3b drift lines come back as a layer over 3c's noise bumps, but non-repeating. Pass 3d ordered. HAZY SUN: he chose A = today's fog.
**1 Jan 2027 late (director, on pass 3d lines):** "Right" = pass 3d stays: higher bumps (BumpAmt 2) + drift lines (LineAmt 1), commit 913d09bad.
