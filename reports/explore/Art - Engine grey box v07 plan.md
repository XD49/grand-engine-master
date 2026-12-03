# Art - Engine grey box v07 plan (Art, 2026-12-03)

The director on v06: "I like +25% but I think the tower is too big; I drew the height I think is nice to try."
The markup is in `reports/board/refs/Director markup - grey box v06 tower height*.png/.jpg`.

## Reading the drawing
- The red and blue outlines go over both front towers on the v06 +25% far-front silhouette.
- I measured the drawn tops against the 110 m camera at the front towers' depth (about 99 m from the camera).
  - The drawn tops sit at about **21.3 m** (20.8-21.4 m across the stroke width).
  - On screen they sit level with the Governor balls. The front towers stand nearer the camera than the balls, so the real height is lower than the balls look.
  - That is 3.8 m below the crown top. The Lead's estimate was ~23 m; I read it about 2 m lower.
- As asked, the drawing is used only as a height mark. The pick 4 shape stays the same: r 2.0 m shafts, wide flat caps r 2.6 m, the same corners, from step 2 (6.6 m).

## Outputs
- **Sheet:** `reports/board/img/Art - Engine grey box v07.png`. It shows 4 tower heights × the 5 v06 views; the director's drawing sits top right.
- **Model:** `tools/blender/make_art_engine_greybox_v07.py`.
  - It opens the SIGNED v05 `.blend` (1.25x) and sets crown E to +25%.
  - It rebuilds the towers at each height.
  - It saves `ART_EngineGreyBox_v07.blend` at the drawn height (21.3 m).
  - Numbers are in `renders/ART_EngineGreyBox_numbers_v07.json`.
- **Renders:** `ART_EngineGreyBox_<t195|t213|t232|t251>_<thirdp|pulpit|far|farbeam|sil>_v07.png`. The ground and Pulpit renders use the v06b aim.
- **Sheet script:** `tools/art2d/compose_engine_greybox_v07.py`.

## Tower heights (crown E +25%: 11.88 m tall, top 25.08 m)
| Option | Tower top | vs crown top | Bands kept |
|---|---|---|---|
| One step below | 19.5 m | -5.58 m | 10.6, 14.6 |
| **As drawn (Art pick)** | **21.3 m** | **-3.78 m** | 10.6, 14.6 |
| Halfway | 23.2 m | -1.88 m | 10.6, 14.6, 18.6 |
| Crown top | 25.08 m | 0.00 | 10.6, 14.6, 18.6 |

v06 towers were 29.8 m.

## Read
- **As drawn (21.3 m):** the caps sit level with the Governor balls from the front, and the crown is clearly the tallest point. The towers still frame the crown.
- **23.2 m:** the caps crowd the Governor balls.
- **25.08 m:** towers and crown merge into one block, as v06 +50% did.
- **19.5 m:** the towers start to sink into the side frames.
- **Beam:** it reads at all 4 heights.
- **From the Pulpit:** the towers still fill the view at every height, because they stand close to it.
- **Still DRAFT:** towers, beam (D4) and Governor balls (D3b).

## Next
Once the director locks a tower height, Job 2 (the Codex detail paint-overs) can start, in the concept gallery look: carved Ancient stone with dark bronze, heavy cast iron, and a mix.
