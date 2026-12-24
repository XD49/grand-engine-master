# UI-RADAR-1: three looks for the radar

A look study. No Unity work. Nothing here was tested in the game.

**Weak points first**
- Look 3 breaks a locked rule: "No minimap. The full map opens on M only." It is here only to compare.
- Look 2 needs a radar in his hand. The game has no such thing. His rifle must go down.
- Look 1 changes an approved picture. The approved map on M (UI-MAP-2) is made of coarse dots.
- Look 1 leaves out the paths, his fire and the wreck, which the approved map shows. They must come back in, and the picture will be fuller.
- Binoculars and a scanner do not exist in the game. I found neither in the code of main or of the sleeper HUD branch.
- I read the Lead's note on NOMIAD. I did not watch the trailer.

All pictures on one sheet: [0_radar_looks.png](0_radar_looks.png)

| Look | Where it lives | For | Against |
|---|---|---|---|
| **1 Fine lines (my pick)** [day](1_fine_lines_on_M_day_1080p.png), [night](1_fine_lines_on_M_night_1080p.png) | The map on M | No new thing, no new key, the largest | Covers the fight while open |
| 2 A slate [day](2_slate_in_the_hand_day_1080p.png), [night](2_slate_in_the_hand_night_1080p.png) | His hand | He still sees the world | Shows only what is ahead, rifle down |
| 3 Dots [day](3_dots_in_the_corner_day_1080p.png), [night](3_dots_in_the_corner_night_1080p.png) | A corner of the screen | Always there | Breaks the rule, a raid is one red cloud |

**Why look 1.** It fits what is already agreed. It has room for all 8 contacts. The nearly broken version on the sheet keeps the wish for an old, worn radar, and better parts would bring the fine lines.

**What all three share**
- He is the pale arrow. Ahead is up.
- Red dart: small machine. Red diamond: big one. Blue: the sleeper. The shapes differ, so colour is not needed.
- The white box closing on him means the Watcher holds him. It never shows where the Watcher is.
- No number of machines is ever given.
- In look 1 the marks never go out between turns. That comes from UI-MAP-3, which is still a proposal.
- The sleeper is drawn a little further from him than it is, because true scale would put the two marks on each other.
- In look 2, a machine too far to the side is held at the edge.

**The moving one.** 8 s of look 1: `ui-radar-1_look_1.mp4` in the shared notes folder (not in git). Six moments: [5_look_1_in_motion.png](5_look_1_in_motion.png). Only the radar moves. The world behind it is a still.

**Rough sketches**
- [The Watcher locks on](6_lock_on_sketch.png). New on the approved screen. The white line at the top already says he is held, so it may say it twice.
- [Binoculars](7_binoculars_sketch.png). One box, one distance.
- [A scan of a sleeper](8_scan_sketch.png). Its height, the ice and the core. It should not say how many machines will come.

**Real or mine**
- Real: the world, the man and the HUD, from test stills on `survival/hud-sleeper-1` and `survival/sleeper-1`. The day still was forced by the test: noon, a warm thaw, kept alive. The night still is on open ground, so no sleeper stands in it.
- Real art: the ring round look 1 is Art's.
- Mine: the raid, its places, its speed (2.2 m/s, big one 1.5), all distances, and the slate, which floats because no hands are made.

**Measured** (number against its ground, day / night): look 1 raid number 7.1 / 7.1, ring number 14.9 / 14.9, look 2 raid number 8.5 / 8.6, look 3 raid number 6.0 / 6.1. The glass is dark and solid, so fog does not change these. I did not draw a blizzard.

**Questions for the director**
1. Which look: 1, 2 or 3? My pick: 1.
2. If 1: are the fine lines there from the start, or do they come with better parts, and the first radar is nearly broken? My pick: better parts.

Made by `tools/ui-mockups/ui_radar_1.py` and `ui_radar_1_device.py`.
