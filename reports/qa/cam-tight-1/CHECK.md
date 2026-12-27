# Check: CAM-TIGHT-1, second pass, the page notes and the climb under a roof (Coder 5)

**PASS WITH NOTES as a proposal. The six page notes are mended. In the new climb the mended camera is better than the play camera, but its "0.00 s covered" leaves out a moment where his own back fills the picture.**

Checked at `a3253ad6b`, 27 December, park read to add 547. I read the page, both climb files and the gate. I opened the new rooms sheet and 20 of the 96 climb stills. I ran no Unity. It is merged into nothing.

**Faults**

1. **The count for "covered" does not count his own body.** That is how the gate is written (`CwProbeHullCam.cs`, `CamCovered`). In the mended climb the camera comes within 0.65 m of his head in the small hut and 0.61 m in the long room. His back and rifle then fill the middle of the picture and his head is out at the top (stills `climb_hut26_04`, `climb_long16_03`). The page says 0.00 s and 0.32 s there. Stills are 0.5 s apart, so it lasts under 1 s in the hut.
2. **The climb stills are not on the branch.** They lie uncommitted in Coder 5's folder. The page shows no climb picture and does not say so.
3. **"His head does not reach the roof" undersells the run.** His head bone stops 0.28 m under the roof and he hangs there for the rest of the 8 s. So the run does show the camera with him up against the roof.

**What the stills show**

- Small hut, play camera: from 2.5 s on, his head is at the left edge or outside it until the end.
- Small hut, mended: after the close moment all of him is in the picture until the end.
- The play camera's red times match the file: 0.77 s in the small hut, 2.55 s in the long room.

**Not proved**

- The play camera's walks under the 1.88 m roof, and the frame time at the 0.50 m move. Both wait on the Lead.
- Climbing on other seeds, in a corridor, or with the tipped option.

**For the Lead**

- The rooms sheet is now labelled and can go on a card. A climb row, play against mended, should go with it and include the close moment.

---

## Older check

### Check: CAM-TIGHT-1, the camera in tight places (Coder 5)

**PASS WITH NOTES as a proposal. Standing in rooms the picture is much better: 38 bad turns of 56 fall to 7. Three things are not said on the page: in the hull it is worse than the older proposal, walking under a low roof has no "before", and the camera has a half-metre jump.**

Checked at `312a5f209`, 27 December, park read to add 544. I read the camera code, the gate and the line files, and opened all five sheets. I ran no Unity. The table's totals match the line files. It is merged into nothing.

**Faults**

1. **In the hull this is a step back from HULL-PICTURE-1.** That proposal had 1 bad turn of 32 on the same four seeds and limits (my check in `reports/qa/hull-picture-1/CHECK.md`). This one has 4 of 32. The page gives the 4 but not the 1. The tipped option gives 0 on seeds 2 and 4.
2. **Walking under the roof the game itself makes is red in 4 of 8 legs.** The roof is 1.88 m up on walls two pieces high. His body is under half in frame for 0.83 to 0.86 s on the way into all three rooms, and 0.56 s in the corridor. The limit is 0.5 s. The page says so, but the play camera was never walked there. So nobody knows if this is better or worse than now.
3. **The camera moves 0.50 m in one frame in the corridor, on the way out.** The play camera's largest there is 0.37 m. The gate prints it and the page leaves it out. The cause is not read. It may be a long frame while a still is saved.
4. **"At most 2 changes a leg, never back and forth in one turn" is wrong.** Under the low roof the corridor has 3 changes in one leg. Two changes in one full circle is also there and back: over at 3.4 m and back at 7.2 m.
5. **The aim is not better, and the choice of pose costs some of it.** 14 of 112 aim turns are at fault, 12 on the play camera, 10 with the tipped option. The cause given holds in the lines I read: the muzzle is at the wall.
6. **The hull aim line leaves out the start view.** There seeds 3 and 4 have 2 of 16 each. The page gives only the level view.
7. **The rooms sheet does not say which room or turn each picture is.** It needs that before it goes on a card.

**What the pictures show**

- Rooms: the mended rows show more of his body and less roof.
- Corridor, mended, just after the way out: he stands half out of the right edge of the picture.
- Hut, both cameras, before the door: he is almost out of the picture at the bottom. There is no roof there, and the rule only acts under a roof. So a wall at his back in the open is not mended.

**Not proved**

- Climbing under a built roof (the page says so).
- Rooms on seeds other than 1.
- That `-cwCamPlay` equals the play camera. By reading, the three switches lead back to the old rule. No run shows it.
- The cost in a real frame. It is about four times the play camera's, 0.37 against 0.09 ms, on a loaded PC in batch.

**For the Lead**

- The choice between the two poses is the director's: his own view kept with the body cut off, or the body in frame with the view tipped down. The card should show both, with the counts: 7 or 2 bad turns of 56 in rooms, 4 or 0 in the hull. The tipped option ran only on hull seeds 2 and 4, the two that were red.
- It does not hold the first play (your add 523).
