# UI-TOP-4: the top of the screen on four real backgrounds

Pictures only. Nothing is built.

**Fixed, decided by the director on 24 Dec 2026 (UI-TOP-3):** layout C, the wanted line at 8 px, times as a line that gets shorter, what hurts him nearest to the ring with bad left and good right. Every picture here shows exactly that. Only the shade or the gutter behind the line is still open.

| Page | What it shows |
|---|---|
| `1_fog_1080p.png`, `1_fog_4k_crop.png` | White day with fog, its light is on him, wanted 60 |
| `2_white_1080p.png`, `2_white_4k_crop.png` | White-out blizzard, he hides, wanted 35 |
| `3_dark_1080p.png`, `3_dark_4k_crop.png` | Dark night, he hides, wanted 35 |
| `4_hearth_1080p.png`, `4_hearth_4k_crop.png` | Night by the fire, its light is on him, wanted 60 |
| `5_the_line_by_day.png` | The line by day: before, and two ways to fix it |
| `6_all_levels.png` | Every level on every background, and the eight signs |

## Faults first
- **The blizzard is not proved.** The still has no flying snow and is grey, not white. The blizzard rows in the table count only for that still.
- **In the fog and fire screens its light is on him, but no light falls round him.** The beam in those stills lands far away. I drew only the rays and the darker world. It says so on the pictures now.
- The Watcher's real beam and the rays of the halo are both white. In the blizzard the beam passes close to the ring, and the two can be mixed up for a moment.
- The dark shade makes the line about 8 px wider on each side, and it pulls the look more on a white day.
- The line glows less than before.
- At 100 by day, the line against the open sky further out is still only 2.5 to 2.7, and 1.8 to 2.2 while he hides. The shade carries it, not the sky.
- Eight signs at once are a lot. I forced all eight to show them.

## The fix by day
**1. A dark, uneven shade on both sides of the line. My pick.** Before, it was there only by day and only while he hides. Now it is there always and the line's own light no longer washes it out. The rays start outside it.

**2. A worn steel gutter the line lies in.** It is even stronger. But it is a second dial around the first one, and it covers the most sky.

The metal, the ring, the signs and their places are the same as in UI-TOP-3.

## Contrast of the line
My floor is 3. Each number is the weakest of seven places along the line, just outside it and just inside it.

| | hides, 35 | seen, 35 | seen, 60 | seen, 100 |
|---|---|---|---|---|
| Fog, before | 4.4 / 4.1 | 2.2 / 3.0 | 1.9 / 2.9 | 1.6 / 2.8 |
| Fog, now | 6.2 / 5.6 | 7.2 / 7.7 | 6.9 / 7.6 | 6.5 / 7.5 |
| Blizzard, before | 5.0 / 4.6 | 2.3 / 3.2 | 2.0 / 3.1 | 1.7 / 3.0 |
| Blizzard, now | 6.5 / 6.0 | 7.5 / 8.1 | 7.1 / 7.9 | 6.6 / 7.8 |
| Dark night, before | 8.5 / 8.8 | 3.9 / 6.9 | 3.0 / 6.7 | 2.2 / 6.2 |
| Dark night, now | 12.3 / 12.4 | 10.0 / 12.2 | 9.3 / 12.1 | 8.3 / 11.7 |
| By the fire, before | 8.5 / 8.8 | 3.9 / 6.9 | 3.1 / 6.7 | 2.2 / 6.2 |
| By the fire, now | 12.3 / 12.4 | 10.0 / 12.2 | 9.3 / 12.1 | 8.3 / 11.7 |

At 100 the line was also too weak at night (2.2). The same shade fixes that.

The weakest sign on its plate is 4.2 (frostbite, dark night).

## What is real and what is drawn
- **Real:** the world. Four game stills from Coder 3's crash and Watcher work, 19 to 20 December, 1280 x 720. The beams in them are the game's own. They are old grey-box stills.
- **Changed by me:** their test words are painted out. They are blown up 1.5 times for 1080p and 3 times for 4K. The world is dimmed where its light is on him (to 60 % by day, 72 % at night. The amount is mine). The game's own light code takes the day to 55 % and does not darken the night, so the fire screen is darker here than in the game.
- **Drawn by me:** the ring, the line, the rays, the signs and their numbers. The bottom of the screen is the approved v4 look.
- **The 4K crops:** the interface is drawn again at that size, from Art's metal and my ring at double size. It is not blown up. The small wear on the signs falls differently there.

## Not verified
- Not seen moving, not in the game, not on a TV.
- The feels-like numbers and winds are examples, not read from the stills.

## Question for the director
Shade or steel gutter for the line by day? My pick: the shade.

## Locks
Checked against `reports/Studio - Locked.md`. White light is only the Watcher's. Red is only for what hurts. The v4 look is not changed.

Made by `tools/ui-mockups/ui_top_4.py`.
