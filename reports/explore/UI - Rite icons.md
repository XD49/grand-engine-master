# UI: the rite in six icons (world-book ch3, card 8) (S1 riveted square DECIDED 2026-12-03; rite names still PROPOSED)
**UI Designer**, 2026-12-03, from the Office Lead's task (it was on Art's list). The icons are Feed, Climb, Rev, Shift, Ship, Stop in time. The rite names are PROPOSED (P3-2).

**Pictures:**
- Options: `reports/board/img/UI Designer - Rite icons options v01.png`. It shows both styles at ×6, at hotbar size (×2 = 64 px at 1080p) and at the ×1 check (32 px).
- The page picture for GM (16:9, style B): `reports/board/img/UI Designer - Rite icons page v01.png`.
- The 32 px masters: `reports/board/img/rite-icons/rite_<name>_<A|B>_32.png`.

All of them are made by `tools/ui-mockups/rite_icons_v01.py`, drawn by hand pixel by pixel. I didn't use Codex: at 32 px, clean hand pixels beat a painted base.

## The six glyphs (engine parts only, no figures or faces)
| Rite | Shape | Accent |
|---|---|---|
| Feed | the tray's hopper mouth, with a lump of fuel dropping in | white-heat lump |
| Climb | four steps (the four strokes), with a tick mark cut on each step edge | white-heat top edge (the Pulpit) |
| Rev | a half-dial gauge with the needle swinging up and swing marks | white-heat needle |
| Shift | two meshing gears, the small one turning next | brass gear |
| Ship | the lever pulled down past the last tooth of its quadrant (hold F, about 50°) | brass grip |
| Stop in time | the same gauge, the needle stopped at a peg just before the red zone | **red** zone |

- **Red** appears only in "Stop in time", because the red zone is the Burnout's warning (Lectern, Locked). That keeps the danger-only rule.
- **Rev and Stop in time** use the same dial on purpose: the rite is one gauge, read twice. They are told apart by the swing marks and by the red band.

## Two styles
- **A, line on steel:** bone outlines on a flat steel tile, the same family as the hotbar.
- **B, carved boss (pick):** solid brass shapes cut into a round cast-iron boss with four rivets. It reads as the Ancients' own glyphs, matches the D1 Cast plate look, and holds as a solid shape at 32 px, where A's outlines start to break up.

## Open
- **GM, 2026-12-03:** the icons are on ch3 card 8 (PROPOSED) and the linked page is rebuilt. The lore check passes, and GM agrees with B.
1. A or B (pick B; GM agrees). The page picture is in B. A is one re-run of the script.
2. GM: the page caption stays "Feed. Climb. Rev. Shift. Ship. Stop in time."

## v02: dark bronze (2026-12-03, look rule; Art ch7 §3)
- Style B re-coloured: the shapes are dark bronze #6E5236, the rivets #5A4230, and the small Shift gear is worn #86673F. Brass appears only on the rubbed top edge (#B08A48) and the Ship lever grip (#D8A24A, a grip). White-heat accents and the red zone are unchanged.
- Pictures: `reports/board/img/UI Designer - Rite icons options v02.png`, `... page v02.png`, and the masters in `rite-icons-v02/`. Script `tools/ui-mockups/rite_icons_v02.py`. v01 is kept.
- The ch6 card 8 v02 plate still uses the v01 icons. Swap them in on the next run if GM wants.

## v03: square (director REVISE (a), 2026-12-02)
- The director's note: square works better; keep the carved-boss colours.
- **S1 riveted square (DECIDED)** vs S2 chamfered square. Same glyphs and colours as v02. The Ship grip is world brass #D8A24A, not the HUD yellow.
- Files: `UI Designer - Rite icons square options v03.png`, `... page v03.png` (S1), and `rite-icons-v03/`. Script `tools/ui-mockups/rite_icons_v03.py`. Card `of-ui-rite-icons-r2`.

## Final: S1 riveted square (DECIDED, director, of-ui-rite-icons-r2, 2026-12-03)
This is the spec for the set. The rite names stay PROPOSED (P3-2); only the look is decided.
- **Masters:** `reports/board/img/rite-icons-final/rite_<feed|climb|rev|shift|ship|stop>_32.png`, plus point-scaled `_64.png` copies (hotbar size at 1080p). Made by `tools/ui-mockups/rite_icons_final.py`, the same drawing as v03 S1 (pixel-identical).
- **Plate:** 32 × 32. Cast-iron square #22252A, 1 px ink #15171A outline, top/left bevel #62676F, bottom/right bevel #4C4F57, four 2 × 2 dark bronze #5A4230 corner rivets.
- **Glyph:** dark bronze #6E5236 with a 1 px ink #15171A cut below and right, and a rubbed brass top edge #B08A48.
- **Accents:** white-heat on Feed, Climb and Rev; worn #86673F on the Shift gear; world brass #D8A24A on the Ship grip; red only on Stop in time.
- **Checks:** 8 colours per icon. The script stops if an icon uses the HUD yellow #F2B226, or uses red outside Stop in time.
- **Scaling:** only whole-number nearest-neighbour (×1, ×2, ×6, ×8); never smooth scaling.
- **Page picture (16:9, S1):** `reports/board/img/UI Designer - Rite icons page v03.png`. Caption "Feed. Climb. Rev. Shift. Ship. Stop in time." (GM).
- S2, v01 and v02 are kept for history only.

- **Rivet colour update (2026-12-03):** the director picked **steel rivets** for D1 (R1: #8E9199 head, #B4B7BE lit, #4C4F57 shade). The Lead says steel applies to the rite icons too, so their four 2 × 2 corner rivets go from #5A4230 to steel. At 2 × 2: #8E9199 with the top-left pixel #B4B7BE. **Done (Lead go, 2026-12-03):** `reports/board/img/rite-icons-final-v02/rite_<key>_32_v02.png` and `_64_v02.png` (`tools/ui-mockups/rite_icons_final_v02.py`). The rivets are the only change. The Climb glyph covers its bottom-right rivet, as in v01. 9 colours each, no #F2B226, red only on Stop in time. The v01 masters in `rite-icons-final/` are unchanged. **Use v02.**
