# LD-CLIFF-TEST-3: the 16 m mast on the test stretch, and the banks at the wall ends

Level Designer, 24 Dec 2026. For the Lead and the Checker. **Planning only. Nothing is built.** It adds to LD-CLIFF-TEST-2. The ground file and the piece list there stay as they are.

## Faults first

1. **No place at hand way A puts the mast against the sky from the crash.** The hill behind is 7 to 10 m higher than the mast's top there. A mast of about 26 m would be needed.
2. **The drifted banks are not on this page.** Art is making them now on this same ground (ART-CLIFF-11, not pushed when I wrote this). I stopped, so that there are not two sets. Art's page must carry the before and after picture.
3. **Art's drifts lie over my round bank.** I have not checked that he cannot walk up them. My file stays at 46 degrees underneath.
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

- **At A the mast still reads.** It is dark, and the hill is snow.
- **In day fog A's hill is gone.** It stands about 940 m from the crash, and the game's day fog hides everything past 820 m. So the hill matters only on a clear day.
- At A the mast begins to rise over the hill after about 40 m of walking.
- **The best ground is at the right end of the East wall**, columns 14 to 16. The top 7 m stand on the sky there. That is beside way B, not A.

**My pick:** put the mast at way B for the test, on its right side. It is just as far from the crash, and it works on a clear day too.

## Checked, and not checked

- **Checked with rays** against Art's real wall pieces and the shaped ground: what the wall hides.
- **Checked by numbers:** the skyline, on the generator's own land up to 2.6 km behind.
- **Seen in Blender:** the picture above, without fog.
- **Not checked:** the mast on this ground in day fog, the look on a phone-sized screen in the game, and the walk past the stays.

Scripts in `tools/level/ld_gen8`: `mast_sky.py` (skyline along both walls), `mast16.py` (rays), `mast_foot.py` (ground under the foot), `mast16_still.py` and `mast16_draw.py` (picture).
