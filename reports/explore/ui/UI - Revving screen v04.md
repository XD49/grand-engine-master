# UI Designer: Revving screen v04 (6 Dec, the director on v03: "taller band", one height, split in 3, camera may move)
Drawn on the real clean REV plate (`2026-12-06_02-52_rev_view_clean.png`), today's flat look. Script: `tools/ui-mockups/rev_screen_v04.py`.

## Files (`reports/explore/ui/UI - Revving screen v04 - ...`)
- `T1 rev trace.png`: wave + map radar + rev trace (UI pick, the Lead's lean)
- `T2 shift timing.png`: wave + map radar + shift timing
- `T1 at the perfect shift (P1).png`
- `sheet.png`: all three, plus the lifted plate with no UI

## The band
- **One band** between the two corner gauges: x 262-1560, y 832-954 (124 px at 2048x960, about 3x the v03 strip).
- It has one height, one iron bezel with rivets, and iron dividers. It is split into **3 equal glass scopes**.
- **Left: sound wave with firing dots.** There is one dot under each chuff, and the dot's height shows which cylinder fired.
- **Middle: map radar**, as Map scope v01 (approved, unchanged): the tilted wireframe ground, the Engine as a plus, the warm ring, the sweep, a raid pack with its heading, and a corner mark for the raid side.
- **Right: the third scope**, in two variants:
  - **T1 rev trace (UI pick):** the last 20 s of revs as a chart recorder, with the green window as a faint lane. Every shift leaves a tall mark: bright with a dot when it was good, dim when it missed. It shows your record as Master, and it pairs with the P1 shock ring.
  - **T2 shift timing:** a centre window, with early shifts to the left and late ones to the right. The last 8 shifts are dots stacked by age, the newest the biggest. It teaches timing, but it repeats what the wave already shows.

## Camera move for Coder 1
- The picture moves **up by 140 px, which is 14.6 % of the frame height**. That is the REV camera **pitched down about 8 degrees**, assuming a 60 degree vertical FOV.
- After the move the housing ends at about y 770 and the flywheel at about y 820, so the band (top at y 832) covers no moving part.
- The Master is partly under the rev gauge, which is allowed.
- In the mock the new strip at the bottom is the floor row stretched. The real camera will show real floor there, and the band covers most of it.

## Kept (approved)
- The corner gauges: rev R 470 bottom right, heat R 250 bottom left.
- The X1 flame rim (on the gauge rims only, not the band).
- The P1 shock ring.
- The scope style: one glow colour #B9DEFF, black glass, bezel and rivets, no text. The needles stay mechanical.

## Checked against locks
- **gm-rev-camera R1 v2:** this is the same section view; only the pitch is nudged, as the director allowed.
- **Never on the engine's moving parts:** checked on the renders.
- **Lever box needle = heat:** kept.
- **Red:** used only for the red zone and danger.
- **No casino words:** there are no words at all.
- **Lean HUD:** untouched.
