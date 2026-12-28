# UI-RADAR-1: three looks for the radar

Version 2, 25 Dec: look 1 is redrawn after the Checker's notes. A look study. No Unity work. Nothing here was tested in the game.

**Weak points first**
- Look 3 breaks a locked rule: "No minimap. The full map opens on M only." It is here only to compare.
- Look 2 needs a radar in his hand. The game has no such thing. His rifle must go down.
- Look 1 changes an approved picture. The approved map on M (UI-MAP-2) is made of coarse dots.
- Look 1 leaves out the paths and the wreck, which the approved map shows. They must come back in, and the picture will be fuller. North, his home and the height lines are in now.
- **Looks 2 and 3 follow every machine live.** The approved radar is a sweep. So these two tell him more than he agreed to, and would need the same rule.
- **Machines far apart can still be counted,** in every look. The rule says the map never shows machine counts. No number is written, and close ones run together. More than that would hide where they are.
- **Blue means two things now:** the sleeper here, and rare drops since 24 Dec. The red of machines is also close to the orange-red of unique drops. The Lead is asked which one changes.
- Binoculars and a scanner do not exist in the game. I found neither in the code of main or of the sleeper HUD branch.
- I read the Lead's note on NOMIAD. I did not watch the trailer.

All pictures on one sheet: [0_radar_looks.png](0_radar_looks.png)

| Look | Where it lives | For | Against |
|---|---|---|---|
| **1 Fine lines (my pick)** [day](1_fine_lines_on_M_day_1080p.png), [night](1_fine_lines_on_M_night_1080p.png) | The map on M | No new thing, no new key, the largest | Covers the fight while open |
| 2 A slate [day](2_slate_in_the_hand_day_1080p.png), [night](2_slate_in_the_hand_night_1080p.png) | His hand | He still sees the world | Shows only what is ahead, rifle down |
| 3 Dots [day](3_dots_in_the_corner_day_1080p.png), [night](3_dots_in_the_corner_night_1080p.png) | A corner of the screen | Always there | Breaks the rule, a raid is one red cloud |

**Why look 1.** It fits what is already agreed. It has room for all 8 contacts. The nearly broken version on the sheet keeps the wish for an old, worn radar, and better parts would bring the fine lines.

**How look 1 shows machines**
- They are the red dots from UI-MAP-3, which the director liked on the board.
- The arm turns once in 4 s. It lights a dot, and the dot then waits there, smaller, until the next pass. It never goes out.
- **The dot and its number are where the machine was at the last pass,** up to 4 s ago. In the clip the number stands at 53 m, then jumps to 44, then 36.
- Only the nearest has a box and a number.
- With 30 machines, those closer than about 6 m run together. He sees groups and the gaps between them. It is drawn on the sheet.
- The large look 1 pictures are a **late radar, with good parts**. He starts with the nearly broken one.

**What all three share**
- He is the pale arrow. In look 1 north is up, as on the approved map. In looks 2 and 3 ahead is up.
- In look 2 a red dart is a small machine and a red diamond a big one. Blue is the sleeper, with its own shape.
- The white box closing on him means the Watcher holds him. It never shows where the Watcher is.
- No number of machines is ever written.
- The sleeper is drawn a little further from him than it is, because true scale would put the two marks on each other.
- In look 2, a machine too far to the side is held at the edge.

**The moving one.** 8 s of look 1: `ui-radar-1_look_1.mp4` in the shared notes folder (not in git). Six moments: [5_look_1_in_motion.png](5_look_1_in_motion.png). Only the radar moves. The world behind it is a still.

**Rough sketches**
- [The Watcher locks on](6_lock_on_sketch.png). New on the approved screen. The white line at the top already says he is held, so it may say it twice.
- [Binoculars](7_binoculars_sketch.png). One box, one distance.
- [A scan of a sleeper](8_scan_sketch.png). Its height, the ice and the core. It should not say how many machines will come. The director agreed to a scan of sleepers **and loot**. Only the sleeper is drawn.

**Real or mine**
- Real: the world, the man and the HUD, from test stills on `survival/hud-sleeper-1` and `survival/sleeper-1`. The day still was forced by the test: noon, a warm thaw, kept alive. The night still is on open ground, so no sleeper stands in it.
- Real art: the ring round look 1 is Art's.
- Mine: the place of his home. The height lines are real ground of seed 1, but not the ground in the still.
- Mine too: the raid, its places, its speed (2.2 m/s, big one 1.5), all distances, and the slate, which floats because no hands are made.

**Measured** (number against its ground, day / night): look 1 raid number 7.2 / 7.2, ring number 14.8 / 14.8, look 2 raid number 8.6 / 8.6, look 3 raid number 6.1 / 6.1. The glass is dark and solid, so fog does not change these. I did not draw a blizzard. The dots themselves are not measured in fine lines; by eye they are clear.

**Questions for the director**
1. Which look: 1, 2 or 3? My pick: 1.
2. You already decided that better tubes glitch less and are never quite clean. Should a better tube also turn the coarse dots into fine lines? My pick: yes.

Made by `tools/ui-mockups/ui_radar_1.py` and `ui_radar_1_device.py`.
