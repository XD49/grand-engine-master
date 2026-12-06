# UI Designer: Revving screen build sheet v01 (for Coder 1)
Approved by the director on 6 Dec: **v04 with T1 rev trace** (locked row ui-rev-screen-v04).

Files:
- Annotated frame: `UI - Revving screen build sheet v01.png`
- Clean frame: `UI - Revving screen build v01 - frame.png`
- Script: `tools/ui-mockups/rev_screen_build_v01.py`
- Textures: `ArtSource/UI/RevScreen/` (not in Assets; you import them)

All pixel values are at the 2048x960 reference size. Scale them by screen height, and anchor them as stated.

## 1. Camera
- The REV section view is **pitched down about 8°**. In the mock the picture moves up 140 px, which is 14.6 % of the height, assuming a 60° vertical FOV.
- **Rule:** the housing bottom must land at or above about 80 % H, and the flywheel bottom at or above about 85 % H. Nothing moving may sit under the band (top at 86.7 % H).
- Check this on a real capture and nudge the pitch until it is true.

## 2. Rects
| Part | Anchor | px (x0,y0 - x1,y1 / centre, R) | % of screen |
|---|---|---|---|
| Band, outer iron frame | bottom | 252,822 - 1570,960 | x 12.3-76.7 %, y 85.6-100 % |
| Band glass (inner) | bottom | 262,832 - 1560,954 | x 12.8-76.2 %, y 86.7-99.4 % |
| S1 wave + firing dots | bottom | 262,832 - 680,954 | x 12.8-33.2 % |
| S2 map radar | bottom | 702,832 - 1120,954 | x 34.3-54.7 % |
| S3 rev trace | bottom | 1142,832 - 1560,954 | x 55.8-76.2 % |
| Dividers (iron posts) | bottom | 22 px wide between the scopes, y 830-956 | |
| REV gauge | bottom-right corner | centre (2048,960), face R 470, shift lights on R 496, hub R 120 | R = 49.0 % H |
| HEAT gauge | bottom-left corner | centre (0,960), face R 250 | R = 26.0 % H |

All three scopes are the same size: 418 x 122 px.

## 3. Colours
| Use | Hex |
|---|---|
| Scope glow (the only colour in the scopes) | #B9DEFF |
| Scope glass | #06090C, alpha 245 |
| Iron / iron high / iron low | #404248 / #787A80 / #1E1F23 |
| Gauge face | #121418, alpha 225 |
| Hub | #1E2126, outline #5A5E66 |
| Ticks and numbers (big / small) | #ECECEC / #AAACB2 |
| Needle | #FFECC8 |
| Gear digit | #F2B226 |
| Shift window (green) | #5AC86E |
| Shift lights | 4 green #5AC86E, 3 amber #F2B226, 3 red #DC3C2D; off #32363C |
| Red zone / danger | #DC3C2D |
| Flame by heat | heat < 0.75: lerp #FFC828 to #FF6E28; 0.75-1.0: lerp #FF6E28 to #78BEFF |
| P1 shock ring | #DCF0FF |

The scope alpha levels are:
- trace line 255;
- grid 28 (vertical) and 22 (horizontal);
- warm ring 220;
- radar wireframe 80;
- missed-shift mark 70.

## 4. Lines and the bezel
**Scope lines:**
- The trace, wave and sweep lines are **2 px**. Good-shift marks are 3 px; missed-shift marks are 1 px.
- The grid is 1 px: the vertical step is 24 px and the horizontal step 12 px.
- Glow: draw the line, then add it twice more blurred (Gaussian about 6 px), additive.

**Bezel:**
- The iron rim is 10 px around the glass, with corner radius 8 on the glass and 14 on the outer edge. A 2 px #787A80 outline sits on the iron, and a 2 px #0E1012 edge on the glass.
- Rivets are 6 px and #787A80 with a #1E1F23 edge:
  - along the top rail, every 46 px, 4 px above the glass;
  - two on each side post;
  - two on each divider, at 12 px from the top and from the bottom.

**Gauges:**
- The arcs (shift window and red zone) are 22 px wide, 18 px inside the face edge.
- Big ticks are 5 px; small ticks are 2 px. There are 41 ticks, from 0 to 8 thousand.
- The needle is 8 px (rev) and 7 px (heat), with no smoothing, as in the Lab.

## 5. What each scope reads from the sim
**S1, wave + firing dots:**
- **Signal:** the engine's chuff, meaning the combustion pulse per cylinder firing. The cheapest source is the sim's firing events: each one adds a decaying pulse (about 80 ms) to a waveform, with a small rev-driven ripple on top. If Sound exposes the engine bus amplitude, use that instead; it must match what you hear.
- **Layout:** the wave scrolls right to left with "now" at 40 px from the right edge. The window is about 3 s. The wave uses about 70 % of the scope height, peak to peak.
- **Firing dots:** one dot (6 px) under each firing event, in the bottom 22 px of the scope. The dot's height shows the cylinder: 1 lowest, 4 highest, 4 px apart. The firing order 1-3-4-2 then reads as a stair pattern.

**S2, map radar (Map scope v01):**
- The ground is a wireframe grid, 22 x 22 cells, tilted (the y scale is about 0.5 of x). It has a height bump from the terrain heightmap, at most 26 px.
- The **Engine** is a plus of 4 squares (6 px) at the centre.
- The **warm ring** is a dashed ellipse at its real world radius, scaled to the scope. In the mock it is 0.4 of the half-width.
- The **sweep** is a line from the centre that turns once every 4 s, with a 30-step fading tail.
- **Raid packs** are 6 px dots at their world positions. Show only packs that are inside the scope range, or show them pinned to the edge.
- Each pack has a **heading**: a dotted line of 6 dashes in the direction it is moving.
- The **raid side** is a corner triangle (16 px) in the corner the next raid comes from.
- The range is the map radius that fits the scope; the Lead or Systems sets it.

**S3, rev trace (T1):**
- It shows the last **20 s** of normalised rev (0-1 scaled to the scope height, with an 8 px margin), as a chart recorder that scrolls left.
- The **green shift window** is a faint lane (alpha 40) at the current gear's window.
- Every shift draws a full-height mark at the moment it happens:
  - **good** (the rev at the shift was inside the window): 3 px at alpha 255, with a 9 px dot at the top;
  - **missed:** 1 px at alpha 70.
- The marks scroll off with the trace.

## 6. Update rates
| Element | Rate |
|---|---|
| Needles | every frame, no smoothing |
| S1 wave | every frame, with a sample buffer of about 120 Hz |
| S1 dots | on each firing event |
| S2 sweep | every frame |
| S2 raid dots and heading | 4 Hz (they look like radar contacts) |
| S2 ground | static; rebuild only when the map changes |
| S3 trace | about 30 Hz sampling; a shift mark is added on each shift |
| Shift lights | every frame |

## 7. Reactions
**X1 flame rim**, on the two gauge rims only and never on the band or the engine:
- The rev gauge has 40 tongues on R 470, along 182-268°. The heat gauge has 22 tongues on R 250, along 272-358°.
- Tongue height is (30 + 70·rev) px on the rev gauge and (20 + 50·rev) px on the heat gauge, with a random 0.5-1.5x per tongue. Tongue width is 0.28 x the height.
- Colour comes from heat (section 3), at alpha 200, with an additive glow (blur about 8 px).
- The tongues flicker by re-rolling their heights at about 12 Hz.

**P1 shock ring**, on a good shift:
- Total time is **0.4 s**.
- A ring bursts from the rev hub, grows from R 260 to R 420, and fades from alpha 220 to 0. The ring is 10 px wide with a 14 px glow. Ease it out, with a fast start.
- The hub flashes #F0F8FF for 0.15 s. The new gear digit shows dark blue (#1E3C6E) on the flash, then returns to amber.

## 8. Bonus phase (the red state; red is allowed here by the director's exception)
- The rev rim arc (R 478, 10 px), the heat rim arc (R 258, 8 px) and the band's top edge (4 px) turn #DC3C2D.
- The S1 wave and dots turn red. S2 and S3 stay #B9DEFF.
- The flames burn orange-red.
- The bonus time left is a red arc round the hub (R 140, 14 px), which empties as it runs out. Its empty track is #3C1E1C.
- There are no words. It goes back to normal when the bonus ends.

## 9. Code or texture
**Draw in code:**
- all scope content: grid, wave, dots, radar wireframe, sweep, warm ring, blips, trace, marks;
- the arcs (shift window, red zone, bonus timer);
- the needles' rotation;
- the gear digit (an existing font);
- the shock ring;
- the glass fill;
- the shift-light tint.

**Textures** in `ArtSource/UI/RevScreen/`:

| File | What it is | Notes |
|---|---|---|
| `rs_bezel_9slice_b18.png` | iron frame with rivets, 64x64 | 9-slice, 18 px borders; the centre is glass |
| `rs_divider_20x128.png` | iron post between the scopes | stretch it vertically |
| `rs_rivet_16.png` | rivet | |
| `rs_rev_face_512.png` | rev face: ticks, numbers 0-8, light sockets | pivot bottom-right; the hub hole is cut out (draw the hub in code); no arcs or needle |
| `rs_heat_face_256.png` | heat face: colour arc, ticks, flame mark | pivot bottom-left |
| `rs_needle_16x256.png` | needle | pivot bottom centre |
| `rs_glow_dot_64.png` | soft white dot | tint it; use it for the shift lights and the scope glow if needed |
| `rs_flame_tongue_32x96.png` | white flame tongue | base at the bottom; tint it by heat; additive |

These are flat-look placeholders at today's style. The Art pass may replace them at the same sizes and pivots.

## Checked against locks
- **ui-rev-screen-v04 T1:** as approved, with the wave drawn taller as the Lead asked.
- **Scope style:** one glow colour, no text, bezel and rivets, needles stay mechanical.
- **gm-rev-camera R1 v2:** only the pitch is nudged.
- **Lever box needle = heat.**
- **Red:** used only for danger and the bonus phase.
- **No words** on screen.
- **Nothing written into GrandEngine/Assets.**
