# Level Designer: start area v2, one court on every face (proposal)

Level Designer, 2026-12-02. This revises `Level Designer - Start area v1.md` after the director's answer on ld-start-area:
> "S2, try it first … the court should be symmetric with the other sides too; now it looks made only for this side."

**Picture:** `reports/board/img/Level Designer - start area v2 symmetric court.png`. The script is `tools/level/ld_court.py`.

## What changes from v1
| | v1 (S2) | **v2** |
|---|---|---|
| The old wall | a U in front of the south face only, with side arms back to the engine corners | **one square court around the whole engine**, 97 × 97 m. Its centre line is 25 m out from every 1.5× face |
| Gaps | S, SE, SW + one east side gap | **8 gaps, the same on every face:** an 8 m centre gate on each face, and a 6 m opening at each corner (the last 3 m of each side left open) |
| The other faces | — | **the same layout turned 90° each time:** pulpit, stair, tray, mouths and 4 ring-0 slots. Only the south opens first |
| Ore on the sealed faces | L2's 2 rich pockets per sealed side at 16–30 m | **those faces' ring-0 slots hold that side's richer ore under a frost crust**, in the same 4 places as the south. It thaws when the side opens (see the decision below) |

**What stays from v1:**
- the south face plays the S2 tutorial exactly: the spilled pile, the stair west, the coal pair 17 m out on the fuel mouth's line, a first belt of about 20 tiles, and the lesson table in v1;
- walls on the foundation cost half, and so do rebuilds there (Systems: `foundation_wall_cost_mult` 0.5);
- knee-high (0.6 m): you see and shoot over it, and it blocks walking only.

## Why this shape
- **It's symmetric, as the director asked.** The court reads as built for the whole engine, a temple yard (the GM will give it its lore and name), not a tutorial set.
- **Every face looks the same before you open it.** Opening the east later finds the same court waiting: the same wall line, the same slots. What you learned on the south side carries over.
- **The fit:**
  - ring 0 (14–20 m) sits inside the court;
  - ring 1 starts 5 m outside the wall;
  - the power field (22.5 m deep at the start) ends inside the wall;
  - the reserve ring (14.5 m) is untouched.
- **The corner openings matter for R3.** A front off a corner gets a way in there, so no corner of the court is a guaranteed safe pocket.

## Numbers for Art and the Coder
- **The foundation:** 8 straight pieces, each about 41.5 m, about 332 m in all. 0.6 m high, 1 m thick, on 1 m tiles, so walls snap onto it.
- **The gaps:** each centre gate is centred on its face's centre line, from −4 to +4. The corner openings run 3 m along each side from the corner.
- **Fixed in every world;** seeds change only what's past ring 0.
- Like everything else, it's measured from the fixed 1.5× square, so **it stays put if the engine is shown at 2×.** At 2×, the yard between the face and the wall is 18 m.

## Needs the director's decision
1. **The ore on the sealed faces:** the same 4 slots as the south, frozen (★ my pick, symmetric), or L2's 2 pockets at 16–30 m (they would straddle the new wall)?

## Asks already sent (2026-12-02)
- **GM:** the court wall's name and lore (draft: "the old forecourt wall"), and a name for the smoke fronts.
- **Art:** the stage-0 foundation with the numbers above, later the frost crust, and the front visuals.
