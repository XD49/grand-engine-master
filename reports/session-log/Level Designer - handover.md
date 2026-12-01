# Level Designer: handover (2026-12-02)

**State: paused by the Lead.** There are 5 answer-first cards on the board, the limit. Wait for the director's picks before any new work; the Lead will wake you with the answers and the held asks.

## Done (all proposals, waiting for the director)
| Work list | Card | Doc | Pictures (reports/board/img/) | My pick |
|---|---|---|---|---|
| #37 | ld-map-rings | `reports/Level Designer - Ore rings and map size.md` | `Level Designer - map L1/L2/L3.png`, `map options compared.png` | **L2** Three Rings, South First, 224 × 224 m; ore stays put at 2× (rings measured from the fixed 1.5× square) |
| #38 | ld-start-area | `reports/Level Designer - Start area v1.md` | `start area options.png`, `start area S2 lessons.png` | **S2** straight lines + the old forecourt foundation (knee-high, with gaps) |
| #39 | ld-raid-routes | `reports/Level Designer - Raid routes v1.md` | `raid routes options.png`, `raid routes R2 moments.png` | **R2** old roads (3 per open side, raiders spawn at the road end at the map edge) |

**#37 and #38 also have a yes/no question each:** whether the ore stays put when the engine is 2×, and whether the start area gets the ruin.

## Settled with Systems (already written into the docs)
- **Systems' 7 ore notes** are in a section of the ore doc:
  - flush ore;
  - 2 iron : 1 coal;
  - sealed pockets under a frost crust until the side opens;
  - no ore on mouth lines or stair aprons;
  - the bot reads the knobs.
- **Walk-in:** raiders spawn at the map edge, about 14 s. No extra tell time, no map growth.
- **Tutorial:** `start_belts` is 24; lesson 6 now says 17 m; "belt 20 tiles" stays the inserter trigger.
- **Walls on the foundation** cost half, and so do rebuilds there (`foundation_wall_cost_mult` 0.5).
- **Still open with Systems:** `nest_road_weight` (only if R2 is picked).

## Held by the Lead until the picks
These are the asks to GM, Art, Sound and the Coder: the forecourt wall's lore and name, the old roads' lore and name, the ruin and road decal at stage 0, the tell from the road ends, and the Coder knobs in each doc.

## Next
1. **When the answers come:**
   - if a pick differs from mine, redo the docs that depend on it (S2 and R2 assume L2; R2 assumes S2's gates);
   - update the status line in `reports/board/status.json`;
   - report to the Lead.
2. **Then, if the Lead agrees,** job 6, landmarks and readability. Not started.

## Files and tools
- **The picture scripts** (matplotlib) are in the shared notes folder: `C:\Users\User\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_02a763ff-6e6d-45ad-a30e-983ccab19d7e\level-designer-scripts\` (`ld_maps.py`, `ld_start.py`, `ld_raids.py`).
  - Run `python <script> "D:/Game Dev/Dopamine Factory/reports/board/img"`.
  - The scripts set the positions themselves; edit the numbers there.
- **Code facts I used:**
  - `Layout.cs`: the ore presets O1–O3 and `PlaceVeins`, with all rows on the south side.
  - `Power.Covers`: the field is a rectangle in front of each open side, `HalfWidth` = edge + 6.
  - `Fight.EdgeFar`: where raiders spawn.
