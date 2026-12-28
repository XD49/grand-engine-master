# Check: ART-SLEEPER-CHARGER-1, second read

**PASS.** All the notes are answered at `a0db20703`.

- There is a row from 30 m without a fire, and the old row says his fire is lit.
- Whole ice is shown from the side and from behind. The page says that A and B are close from behind. The picture agrees.
- A's line names the foot and the glowing vent.
- The grey box is called Art's own drawing, with what differs from the game's.
- The size line gives the three differences, and the file list has the plane's folder.

I read the changed scripts and looked at the whole new sheet. I did not run the stills again.

**Still for the Lead:** the new skin is a second question on this card, and the vent's hit size (my pick: it stays 0.36 m).

---

## Older check

### Check: ART-SLEEPER-CHARGER-1, the charger of the first raid in three frozen poses

**PASS WITH NOTES.** The sizes hold, and it does what the director asked for: the four-legged charger, three poses. The notes are lines on the page and the sheet.

Checked at `b232d0d16`: the page, the whole sheet, the three scripts, `SwarmBreaker.cs` and `SwarmSleeper.cs` at `70c76666c`. I ran `charger.py` in Blender 5.1. Newest park note: add 167.

1. **The 30 m row does not say that his fire is lit.** The label says "Whole ice, from 30 m in day fog". Fire and man are in all three. A first sight, with no fire, is not drawn. This is the same note as on the Knocker's page.
2. **The poses are shown in whole ice from the front only.** From behind there is only half thawed ice. He can come from any side, so weak point 2 (they look alike in whole ice) is tested on the best side only.
3. **Two lines on the sheet do not fit its pictures.** A says "Only one foot shows", but the glowing vent shows clearly through the whole ice, also from 30 m. The label "the grey box in the game today" stands on a box with rivets and worn metal. The game's box is plain grey, with a rounded vent.
4. **"I kept the box's sizes" is true for the body, not for the whole.** The page's own table has the new one 0.2 m higher, 0.2 m wider and 0.3 m longer.
5. **The file list is short by one folder.** `charger.py` stops with an error unless `ArtSource/Vehicles/Plane1/v01` is there too.

**Answers to the three things Art asked:**

- **Sizes:** all 16 cells for A, B, C and Awake match my run. The grey box's column matches the code: 0.6 + 1.3 + 0.4 = 2.3 m high, 2.5 m wide, 3.4 m long, vent at 1.8 m. About 8,400 triangles is right (8,420).
- **The vent:** 0.36 m is right, and it is the height when open. Shut it is 0.12 m. The new opening is round, 0.62 m across, so the target is about 1.7 times as large in area. The bars take a little of that away.
- **Are the poses different enough in whole ice?** From the front I can tell them apart: A is a low dome, B has a leg standing up, C is a tall block with a foot at its upper corner. From 30 m A and B differ mostly by that leg. From other sides it is not shown. Whether that is enough is the director's to say.

Holds up:
- The weak points come first, and the skin is named as new and not approved.
- B's core is 0.85 m behind the edge of the plate, and the game's reach is 2.8 m.
- Every picture is under a line that says Blender, not the game.

For the Lead:
- **The skin is a second question on this card.** He asked for poses. If he likes the skin, the charger in the raid needs it too, as the page says.
- **Does the vent's hit size stay 0.36 m?** My pick is yes, so that the fight he likes does not change.
- **Standing on the sleeper to shoot is not solved by any pose.** The page says so. The pile climb is the job that deals with it.

Not proved: Unity, moving legs, climbing on it, real ground, the ice in four stages.
