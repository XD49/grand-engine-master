# Art - Engine grey box v06 plan (Art, 2026-12-03)

The director, on the silhouettes sheet: "keep crown E and take pick 4's tall towers", and "I think the crown can be higher as well, but same design".

## Outputs
- **Sheet:** `reports/board/img/Art - Engine grey box v06.png`. It shows 3 crown heights × 5 views: from the ground, from the Pulpit, far front at 110 m, far front with the beam on, and the far-front silhouette.
- **Model:** `tools/blender/make_art_engine_greybox_v06.py`.
  - It opens the SIGNED v05 `.blend` (1.25x) and changes only the towers and the crown height.
  - It saves `ART_EngineGreyBox_v06.blend` at +25% (Art's pick).
  - Numbers are in `renders/ART_EngineGreyBox_numbers_v06.json`.
- **Renders:** `ART_EngineGreyBox_<c100|c125|c150>_<view>_v06.png`.
  - The `_v06b` ground and Pulpit renders are the same cameras aimed higher. The v06 ground and Pulpit renders kept v05's aim, which cuts off the tower tops and the crown; they are kept but are not on the sheet.
- **Sheet script:** `tools/art2d/compose_engine_greybox_v06.py`.

## Towers (DRAFT, as pick 4)
- **Position:** the same 4 corners (±8.5, ±8.5) as v05, still coming down to step 2 (6.6 m) on a plinth.
- **Shape:** round shaft, r 2.0 m (v05: 1.6, made heavier like pick 4), with 5 bands at 10.6, 14.6, 18.6, 22.6 and 26.6 m.
- **Cap:** wide flat cap, r 2.6 m, from 29.0 to **29.8 m**.
- **Exhaust:** the DRAFT exhaust still runs into the towers.

## Crown E heights (from the ground; pyramid top 13.2 m)
| Option | Crown height | Crown top | Towers above crown top | Rib stretch |
|---|---|---|---|---|
| v05 | 9.50 m | 22.70 m | 7.10 m | 1.00 |
| **+25% (Art pick)** | **11.88 m** | **25.08 m** | **4.72 m** | 1.30 |
| +50% | 14.25 m | 27.45 m | 2.35 m | 1.61 |

- **Same design:** 12 ribs, the wide 5.2 m base, 4 hoops, and the hollow post.
- **Only the ribs stretch.** The stretch is about the crown base (13.55 m). The hoops move with it.
- **Riding up unchanged:** the collar, the cap and the DRAFT Governor balls (D3b).
- **Unchanged and still DRAFT:** the beam (D4) and the Governor balls.

## Checks
- **Beam:** it reads at all 3 heights from 110 m. It rises from the hollow post above the tower caps.
- **Silhouette:**
  - At v05 height and at +25%, the crown stands on its own between the towers.
  - At +50%, the crown top comes within 2.35 m of the tower caps, and the Governor balls touch the back towers' outline from the front. It starts to read as one block.
- **From the Pulpit:** the crown sits mostly behind the crosshead stack (the signed L30 shape) at every height; the towers dominate that view.

## Pick
**+25%.** The crown is clearly taller, and it still stands clear of the towers in silhouette. If the director wants +50%, the towers should go up too: about 2 m more would keep the same gap.

## Next (Job 2, after the director picks)
1. Render the signed shape from the 3 standard cameras.
2. Have Codex paint 3 detail directions directly over those renders, all in the concept gallery look: carved Ancient stone with dark bronze, heavy cast iron, and a mix.
   - The director dropped Plainwork on 2026-12-03 ("dieter ram style doesnt work. Go back to the concep gallery style"), so there is no Plainwork direction.
   - L13 and L21 stay as they were.
3. The director picks one; Art builds it back into Blender as modules and textures.
