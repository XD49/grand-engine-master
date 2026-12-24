# LD-CLIFF-TEST-3: the 16 m mast on the test stretch, and the banks at the wall ends

> **VOID as a rule, 24 December 2026.** The director rejected the closed cliff line and the planned ways ("too hand made"). Cold is the gate, cliffs come where the land makes them, and loot goes on cliffs. Kept for its numbers only. Do not build from this page.

Level Designer, 24 Dec 2026. For the Lead and the Checker. **Planning only. Nothing is built.** It adds to LD-CLIFF-TEST-2. The ground file and the piece list there stay as they are.

## Faults first

1. **No place at hand way A puts the mast against the sky from the crash.** The hill behind is 7 to 10 m higher than the mast's top there. A mast of 26 to 27 m would be needed.
2. **The before and after picture of the banks is Art's, not mine.** Art made the drifts on this same ground while I worked on this: [ART-CLIFF-11](../../art/art-cliff-11/ART-CLIFF-11.md). I made no second set.
3. **The banks are still big mounds.** They must hide the wall's ends and stay too steep to walk up. Art tested walking on all four: he gets 8.4 m up at most, of 24 m. **That does not keep him down if he may use his hands.** The game lets his hands go to 50 degrees, and 60 is decided. The Checker reached the top of all four banks at 48 degrees. The Lead has this question.
4. **My old place for the mast was wrong: 5.5 m to the side and 8 m behind the front.** Its snow foot hangs over the notch there, and one side of its steel stands where the ground jumps. The new place is below.
5. **Nothing here has run in Unity.** The steel in the picture is a plain dark grey, not Art's material.

![The mast at A and B](1_mast.jpg)

## Where the mast stands best

**10 m to the side of the notch's middle, and 14 m behind the front of the wall.** There the ground under the whole foot is level within 0.4 m, and both side stays meet the ground.

| Seen from the crash | Hand way A | Hand way B |
|---|---|---|
| Side of the notch, as he sees it | Left | Right |
| Distance from the crash | about 195 m | about 195 m |
| Hidden by the wall's edge, of 16 m | 2.0 m | 2.0 m |
| Against the sky | **none, the hill is 8 m higher** | **the top 6.4 m** |
| The hill that stands behind it | 740 m behind the mast | 120 m behind the mast |
| When he has walked half way | 9 m against the sky | 13 m against the sky |

- **At A the mast still reads in clear air.** It is dark, and the hill is snow. In day fog it is weak: Art's rock at 182 m is only 13 of 255 steps darker than the sky (UI-WIND-1), and the mast stands at 195 m.
- **In day fog A's hill is gone.** It stands about 940 m from the crash, and the game's day fog hides everything past 820 m. So the hill matters only on a clear day.
- At A the mast begins to rise over the hill after about 40 m of walking.
- **The best ground is at the right end of the East wall**, columns 14 to 16. The top 7 m stand on the sky there. That is beside way B, not A.

**My pick:** put the mast at way B for the test, on its right side. It is just as far from the crash, and it works on a clear day too.

## The drifts at the four wall ends

They lie over my round banks, so the ground file does not change. Place them as Art's page says, on the row 1 end walls. **The sheltered shape (S) goes on each wall's left end and the windy shape (W) on each right end,** as in Art's picture. Which side the wind really comes from is not decided.

## Checked, and not checked

- **Checked with rays** against Art's real wall pieces and the shaped ground: what the wall hides.
- **Checked by numbers:** the skyline, on the generator's own land up to 2.6 km behind.
- **Seen in Blender:** the picture above, without fog.
- **Not checked:** the mast on this ground in day fog, the look on a phone-sized screen in the game, and the walk past the stays.

Scripts in `tools/level/ld_gen8`: `mast_sky.py` (skyline along both walls), `mast16.py` (rays), `mast_foot.py` (ground under the foot), `mast16_still.py` and `mast16_draw.py` (picture).
