# Systems: review of the Z2 trays grey box (s0), against the mechanic

Systems Designer, 2026-12-02.

**The director's question:** "How are inserters going to pick up from a high tray?"

**Reviewed:**
- `reports/board/img/Level Designer - Z2 trays grey box s0.png`
- `reports/Level Designer - Z2 trays grey box s0.md`
- `LD_Trays_Z2_s0.fbx`
- the code, checked 2026-12-02

## What the code actually does
- **The tray tile is the ring tile in front of the face** (`Layout.T` = R+1, from 0 to 1 m out). It is not the basin itself.
  - Every tray column is one "mouth" on that ring: fuel at ±10, ore at ±11, plus ±12 as the basin's outer side, and the bar plates at ±1..4 (`Layout.LoadTrays`).
  - `depth` in trays.csv is only used for the picture.
- **Input:** a belt whose end sits on a mouth tile, or an inserter standing on it facing the engine, hands items to the engine (`EngineCore.CanTake(from)` → `Layout.InputAt`). The item travels at most into the first engine tile, 0–1 m inside the face.
- **Output:** only an inserter standing on an output mouth tile, facing away, takes bars (`Inserter`: back = the engine, `EngineCore.OutputOpen`). A belt can't take bars.
- **The inserter:** a 1-tile reach, back to front. Its pivot is at 0.3 m, and the arm is 0.7 m long. **It reaches about 1.0 m high at most, and only straight above its own tile, not 1 m in and 1 m up.**
- **Belts:** about 0.15–0.2 m high.
- **The hand:** within `mouth_hand_reach_m` 3 m of a mouth tile's centre (`Layout.HandFeedOk` / `NearMouth`). Height doesn't count.
- **The bot:**
  - feeds from 1.2 m outside each input mouth tile (`FeedSpots`, so about 1.7 m out);
  - takes bars from `EngineSpot` (x 0, about 1.2 m outside the ring);
  - walks straight, going around blocking boxes (`HitsBlock`).

## What's wrong in the grey box, and the fix
| # | Problem | Fix |
|---|---|---|
| 1 | **Basin rim at 1.0 m.** A ground belt (0.2 m) can't tip into it, and an inserter (≤ 1.0 m at its own tile) can't lift over it. | **A truly sunk basin:** rim **+0.1 m** (a low lip), floor **−0.45 m** below ground. Items tip in over the lip. |
| 2 | **Plate tops at 1.0 m**, mostly 0.6–1.6 m inside the face. An inserter on the ring tile picks at about 0.5 m out of its tile and 0.3–0.6 m high. | **Plate top at 0.5 m** (a low plinth), so it's still above the 0.5 m low-bay parts. Its front edge reaches the face line, so the pick point sits about 0.5 m inside the face, over the plate. |
| 3 | **Basins and plates stick out 0.4 m** (o +0.4), into the mouth tile where the belt end or inserter stands. Their colliders block it too. | **Pull both fully into the recess:** o **−2.0..0.0**. The ring tile stays clear. The recess becomes 2.0 m deep (it was 1.6 m), and 1.9 m high is enough. |
| 4 | **The gutter at 1.55–1.7 m** feeds plates that will now sit at 0.5 m. | The gutter **slopes from about 1.2 m at the centre down to the side plates' back edge.** The bars roll into the back of each plate. |
| 5 | **The stairs are outside the face** (o 0.45..1.65). Their low end (under 2 m, x ±5.6..8.5) covers ring rows 0–1, and the bot's straight walk between the basins and the plates (at about 1.7 m out) clips the flight. | Keep the stairs out front (cheaper than cutting them into the face), but: <br>- **no-build at ±6..8, rows 0–2** (`stair_apron_along` 3; the Level Designer's proposal: yes); <br>- **the bot's feed spots and bar spot move to 2.5 m out** (Coder, later); <br>- the stairs' colliders count as a block for the bot's `HitsBlock`. |
| 6 | **The side plates' mouth tiles (±3..4)** sit under the flight at 2.6–3.3 m. | **OK:** an inserter (≤ 1 m) and belts fit under it. Keep at least 2.2 m clear over rows 0–1 at ±3..5. |
| 7 | **Hand feed and hand pickup** | **OK as it is:** a 3 m reach from the mouth tile, and height isn't checked. It reads better with a lip at 0.1 m and a plate at 0.5 m: the Driver reaches down, not up. |
| 8 | **The basin's outer-side mouth at ±12** (ring tile x 11.5..12.5) | **OK:** it's inside the court, and only belts to ring 1 and beyond cross the port. Leave the tile clear, with no wall or apron there. |

**Result:**
- a ground belt runs straight in and tips over a 0.1 m lip;
- an inserter on the ring tile drops into the basin, or picks from a 0.5 m plate;
- hand feeding is unchanged;
- the bot keeps its logic, with its stand points moved out.

## Fix list for the Level Designer (re-export `LD_Trays_Z2_s0` as v02)
1. **Basins:** top (rim) +0.10 m, floor −0.45 m, o −2.0..0.0. Keep the iron divider. The front rim sits on the face line, 0.10–0.15 m high.
2. **Plates and plinths:** top 0.50 m, o −2.0..0.0. Same x as now.
3. **Gutter:** slopes from about 1.2 m (centre) to about 0.6 m at the back of each side plate, x −4.5..+4.5.
4. **Recess (Art):** 23 m wide (x ±11.5), **2.0 m deep**, and an **open-topped notch in step 0, with no lintel**, so the sky lights the basins and plates. The GM's mouth arches are carved into the notch's back wall.
5. **Stairs:** unchanged in place. Mark no-build at ±6..8, rows 0–2, and keep at least 2.2 m of clear height over rows 0–1 at x ±3..5.
6. **Colliders:** nothing past the face line (o > 0) except the stairs, their rails and the Pulpit. Basin and plinth colliders end at o 0.
7. **GM tweaks** (so they read from the iso camera):
   - a **carved mouth arch** in the recess wall right above each basin (a dark opening, open-valve band), so a sunk basin isn't lost as a hole in the floor;
   - each plate is a **brass dish with a 5–10 cm lip**, with bars piled visibly above the rim. Its pick height stays 0.5 m.
8. **Art:** a **0.1 m lit brass lip** on every basin rim and plate front edge. The recess is in shadow, so the lip is what reads.
9. **Re-render** the factory camera and eye-level views with a belt into a basin and an inserter at a plate, to show it works.

## For the Coder (after the tutorial test, with the Z2 build)
- `MakeTrays`: the same heights and depths as above.
- The bot's `FeedSpots` / `EngineSpot` move to 2.5 m out.
- The stair colliders count in `HitsBlock`.
- `stair_apron_along` becomes 3.

## Reads
- **GM:** the fix still reads (a sunk stone basin against a raised brass plate), with two tweaks: the mouth arch and the dish lip (fix list item 7).
- **Art:** reads from the factory camera at pitch 35: the whole 2 m floor shows, and the fill shows past the 0.1 m rim. Two conditions: a lit brass lip (item 8) and no lintel (item 4). Art updates the outline FBX's recess after the re-export.
