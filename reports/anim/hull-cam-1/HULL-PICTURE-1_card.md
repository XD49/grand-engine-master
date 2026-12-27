# For a director's card: the camera inside the hull, now and proposed (Coder 5, 27 December)

**Not in the first play.** The first play runs on the camera as it is; its fault is known: in 11 of 32 turns at his hull place (4 seeds, 8 turns each) the picture is bad (a near wall across more than a quarter of it, or less than half of him in the frame, for longer than half a second). Counts are the Checker's.

Each picture: left = the camera now, right = the proposed camera. The same seed, the same turn, standing at his hull place, aiming, rifle in his hands. **No pack is drawn on his body in this world.** One still each; nobody has seen the proposed camera move. Each still is marked NOW or PROPOSED and says the rifle and the aiming are forced by the probe. No crosshair is drawn in these stills: the white + marks the middle of the picture, where the gun aims.

| | bad turns of 32 |
|---|---|
| the camera now | 11 |
| proposed part 1 (it may go over his left shoulder) | 5 |
| proposed parts 1 and 2 (plus a looking-down pose where no room is behind him) | 1 |

**The aim, counted again on the mended gun** (GUN-KEEPOUT-1, `73a314bca`: the gun no longer takes the unseen capsule round him for a target). The same test as before: a turn where the middle of the picture is on his "body keep-out", or the round lands more than 0.3 m from that point. With the mended gun the first never happens, with either camera. Stills and counts below are from the mended gun.

| | turns of 32 with an aim fault |
|---|---|
| the camera now | 3 (seed 2 at 0, 180, 225) |
| proposed | 3 (seed 3 at 270; seed 4 at 90, 135) |

By single measures (4 a turn, 128 in all): 5 now, 12 proposed. How far the round lands from the +'s point: now 3.0, 31.5, 31.6, 60.6 and 81.4 m; proposed 0.5 to 4.2 m. So the camera now has fewer bad measures, and they are far worse.
Now: at seed 2, turns 0 and 180, the round stops in the hull's nose while the + is on the ground beyond. At seed 2, turn 225 (level view), the + is on nothing within 90 m, and the round lands on the ground 81 m short from the hip and on the hull's middle 61 m short when aiming.
Proposed: at seed 3, turn 270 (start view) and seed 4, turn 135, the + and the round are mostly on the same hull piece, 0.5 to 0.7 m apart. At seed 3, turn 270 (level view) and seed 4, turn 90, the round stops in the wall beside him, 2.4 to 4.2 m from the point.
Before the gun's mend the counts were 5 turns now and 9 proposed.

So the proposed camera is better for the picture (11 to 1). For the aim it is equal by turns (3 and 3) and worse by measures (5 to 12).

## What gets better

- Seed 1, turn 0: `card_seed1_turn0_before_after.png`. Now: the rifle, a wall across the right half, and the doorway, floor and firelight at the left; he is not in it. Proposed: he is in the picture down to the thighs, the doorway open ahead.
- Seed 2, turn 0: `card_seed2_turn0_before_after.png`. Now: only the rifle. Proposed: his head and shoulders at the right.
- Seed 3, turn 135: `card_seed3_turn135_before_after.png`. Now: a dark wall and the rifle's end. Proposed: he is in the picture down to the hips, at the right.
- Seed 4, turn 0: `card_seed4_turn0_before_after.png`. Now: only the rifle. Proposed: his head and shoulders at the right.

## What gets worse or changes

1. **He stands at the RIGHT of the picture in 10 of 32 turns** (the camera over his left shoulder). Now he is never there. All four pictures above show it.
2. **From the left shoulder a round can stop in a wall the crosshair does not show.** `card_seed4_turn90_before_after.png`: proposed, the + stands in the doorway, on the bunk 4.4 m away (start view; on the hull's nose 6.3 m away in the level view); the round stops in the wall at his right hand, 2.4 to 4.2 m from that point. Seen in 2 of the 10 left-shoulder turns.
3. **The looking-down pose (5 of 32 turns): he is seen from above, and the aim is on things 2.5 to 4.5 m away** (the snow bank, the ground, the hull wall). The round lands on the point in all 20 measures. `card_seed4_turn315_before_after.png`: the middle of the picture is on the ground 2.8 to 3.4 m away in three of the four measures and on the snow bank 4.18 m away in one. Now, in that turn, he is at the left edge and the land outside is in view.
4. **One turn turns bad in the picture that is good now** (seed 2, turn 45). Picture: a wall beside him is counted as cover with the proposed camera. The aim is good in that turn with both cameras on the mended gun. `card_seed2_turn45_before_after.png`. By my eye the proposed picture is the better one.
5. **Seed 3, turn 270, the proposed camera over the right shoulder:** the round lands 0.5 to 2.8 m from the point (the muzzle is in the wall beside him). `card_seed3_turn270_before_after.png`.
6. **Not tested with the proposed camera:** walking in and out through the mouth, climbing under a roof, the cost. Aim numbers: `HULL-PICTURE-1-AIM_coder5.md`.

The camera's feel is the director's to judge.
