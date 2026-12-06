# UI Designer: Revving screen v03 + Map scope v01 (6 Dec, scope style)
**Approved and kept:** the corner gauges (rev bottom right, heat bottom left), the X1 flame rim (now on the gauge rims only) and the P1 shock ring.

**The bottom band, redone in scope style:** glowing lines and dots on black glass in an iron bezel with rivets, in one glow colour (the UI's bluish white, #B9DEFF, to fine-tune). There is no text, and the needles stay mechanical.

Script: `tools/ui-mockups/rev_screen_v03.py`, drawn on the real REV plate.

## Files (`reports/explore/ui/`)
- `UI - Revving screen v03 - sheet.png`
- `- a wave + firing lights + radar.png`
- `- b UI mix wave-with-firing + map radar.png`
- `- b at the perfect shift (P1).png`
- `UI - Map scope v01.png`

## Where the scopes can sit (honest limit)
The engine housing reaches y 910 and the flywheel reaches the bottom edge. So the free floor is:
- a low strip under the housing, 38 px tall;
- a box beside the flywheel under the Master, 244 x 190 px.

The band is therefore two iron frames, split by the flywheel. Making it taller would cover the engine.

## Layouts
- **(a)** Strip: the sound-wave trace, plus the firing order 1-3-4-2 as four running lights in cylinder order (the one firing now is full, the last ones fade; no digits). Box: a small radar with the Engine at the centre, the warm ring (dashed), a sweep and raid blips, with a tick on the rim for the raid direction.
- **(b) UI pick:** Strip: one wide wave with a dot under each chuff; the dot's height says which cylinder fired, so sound and firing order sit in one trace and the strip has room to breathe. Box: the same radar, used as a small map.

## Map scope v01 (first mock)
- A round glass scope in an iron bezel with 24 rivets.
- Inside: tilted wireframe ground with hills, the Engine at the centre (four cylinders in a plus), the warm ring (dashed), outposts and ore as hollow squares, a slow sweep, a raid pack with a dotted heading to the warm ring, and a raid mark on the rim.

## Checked against locks
- ui-rev-screen + scope style: one colour, bezel and rivets, no text or OS look, needles kept.
- The refs followed: radar, wireframe terrain, blue phosphor panel.
- Nothing on the engine.
- R1 v2 view unchanged.
- Lever box needle = heat.
- Engine-world words only (no words at all).

**Open:**
- How the map opens (key and size).
- Whether the radar's raid blips come from the sim or only show a direction.
