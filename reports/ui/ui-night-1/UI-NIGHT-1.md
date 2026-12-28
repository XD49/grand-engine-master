# UI-NIGHT-1: climb stamina, ammo, pick-ups

23 Dec 2026, UI Designer. Pictures only. Nothing in Unity changed.

**My picks: 1A (line by the hands) and 2A (belt + number by the aim point).**

Checked against locks: `Studio - Locked.md` has only old Engine-era HUD rows. Nothing there covers stamina, ammo or pick-ups.

## 1. Climb stamina

The numbers in the code now (Coder 6's branch):
- Full to zero is about 15 s of climbing, or about 50 s of hanging still.
- Hanging still on a wall does not refill it.
- At 30 of 100 he has about 4.6 s of climbing left.

The body, in both options:

| Stamina | What we see and hear |
|---|---|
| above 50 | calm breath |
| 50 to 30 | arms start to shake, breath clouds come faster |
| below 30 | arms shake hard, loud breath, a boot scrapes and grit falls |
| 0 | he falls (already decided) |

**1A, a line by the hands (my pick):** [picture](1A_climb_line_by_the_hands.png)
- Con: it is one more thing in the middle of the screen.
- Con: a white line can be hard to see against bright snow. It needs its dark backing.
- Pro: he sees it without looking away from the next hold.
- Why any mark: the body cannot say, at the bottom, how much is left for this wall.
- Appears: when he takes hold.
- Changes: turns red and beats with his breath below 30.
- Goes: 1 s after he stands, at once if he falls.

**1B, the line in the corner:** [picture](1B_climb_line_in_the_corner.png)
- Con: it is far from the hands, so the warning can be missed.
- Con: at low, a red line sits on the red life bar.
- Pro: it is nearly built. The test bar is already there.
- Appears, changes and goes like 1A.

Left out: dark screen edges (they fight the cold frost), and a second tube on his back (the rifle hangs there).

## 2. Ammo

The numbers in the code now: 45 rounds, 4.5 s of fire, 2 s to reload, 6 spares at most, 1 spare at the crash.

**2A, on the belt and by the aim point (my pick):** [picture](2A_ammo_belt_and_aim_point.png)
- Con: the belt is hard to read in the dark. In my picture I had to outline the magazines.
- Con: it needs a belt and six magazines on the body, so it is art and code work.
- Con: a number sits close to the target.
- Pro: walking shows nothing on the screen.
- Spares on the belt: always there, one shape each.
- Rounds number: appears when the rifle comes up, red at 10 or less, goes 1 s after the rifle comes down.
- Spare shapes: replace the number during a reload, and show for 2 s after a pick-up.

**2B, quiet corner:** [picture](2B_ammo_corner.png)
- Con: the eyes leave the fight to read it.
- Con: spares are never seen on him.
- Pro: cheapest. It is today's test text made small, with a fade.
- Appears: aiming, firing, reloading, taking ammo. Goes: 3 s after the last of these.

## 3. Picking things up

[picture](3_pick_up.png)

- Con: one word is still text. An icon alone would not say "search" clearly.
- Con: the new item bar slot is far from the body he searched.

| Thing | Prompt | Answer | Where it goes |
|---|---|---|---|
| Ammo case | F + "magazine", tap | lid opens and stays open, a click | belt, spare shapes 2 s |
| Ammo case, belt full | same | lid stays shut, the word goes dim, a dull knock | nowhere, six spares show 2 s |
| Dead crewman | F + "search", hold 1.5 s | hand brushes the snow off, line fills | see the next rows |
| Tin, matches, flare, blanket | (from the search) | item bar rises, new slot bright | item bar, 2 s, then fades |
| Coat | (from the search) | he puts it on | his body, no bar |

- The prompt appears within 2 m and goes when he steps away.
- An empty case or searched body shows no prompt.
- These replace today's test sentences ("took 1 rifle magazine", "hold F to search").
- The finds list follows SYS-WRECK-1, which the director has not answered yet.

## 4. All together

[picture](4_all_together.png)

- No mark covers another when all are forced on at once.
- In play the most is two, plus the life bar when he is hurt or cold. The aim point is not counted.
- Climbing hides the ammo marks, because the rifle is on his back.
- This frame uses 1A and 2A. It was not drawn for 1B and 2B.

## What is real in the pictures, and what I made

- The crash site is a real game still at 20:01. I cropped and enlarged it and left the test text out.
- The climber is a real Unity still, but an old daytime test seen from the side. I darkened it to night.
- The game camera is behind him, so **the 1A line's place still needs a check in the real climb view.**
- I moved the rifle to his back in the climb stills.
- The man with the rifle is cut from another old still, and he is aiming in every frame, even where he should walk or search.
- The case and the crewman are Art's grey boxes, pasted in and lit by me.
- I drew the belt, magazines, warmth gauge, breath, shaking and snow. The life bar and item bar are simple redraws.
- The coat, the lid moving, the hand movements and the sounds are not drawn.

## For the Lead to decide

1. Stamina: 1A or 1B?
2. Ammo: 2A or 2B?
3. The test text on the crash screen now ("feels like", the clock, the key list, the ammo debug line): I left all of it out. Is any of it needed in play?

Drawn by `tools/ui-mockups/ui_night_1.py`. Source stills are in `_raw/`.
