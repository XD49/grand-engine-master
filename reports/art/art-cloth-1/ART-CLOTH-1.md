# ART-CLOTH-1: the cloth on the dead, and the clothes made from it

Blender, not the game. Three directions for each half. Nothing here is final.

![sheet](sheet.jpg)

## Weak points first

1. Nothing was tried in the game. The camera (1.85 m back, 0.4 m right, 70 degrees) and the day fog are copied from it by value.
2. In running pose a thigh comes through the cloth in one spot, in 2 (coat) and in 3 (blanket). See the strip at the bottom of this page.
3. I went past the recipe: I drew **trousers** and **rags on the feet** in all three. The craft says only coat + 3 cloth. If his feet stay bare, the rags are separate parts and come off.
4. His face is still an open question. 1 leaves an eye slit, 2 covers the mouth inside a hood, 3 covers the chin. The grey behind it is the test body, not a face.
5. Coat and trousers read dark on the snow, close to the dead. The ochre is what tells him from them.
6. A, B and C are drawn on two bodies only (one sitting, one on his side). Every other pose at the crash needs its own cloth shape.
7. At 30 m the cloth is only 11 to 30 pixels high. The colour can be seen there, the kind of cloth cannot.
8. There is no rifle in the hands, so they hang empty.

## (a) What tells him to search a body

The cloth is one army blanket: faded, dirty ochre with a dark stripe near one end, frost on it. The clothes are made of the same cloth with the same stripe.
Other things that lie at the crash (kit bags, lockers, an ammo case) stand in every picture, so that a false match would show.

Ochre pixels in a 1920 x 1080 picture:

| | sitting, 10 m | sitting, 30 m | on his side, 10 m | on his side, 30 m |
|---|---|---|---|---|
| now: the box | 277 | 22 | 181 | 11 |
| A blanket over him | 1614 | 198 | 1901 | 217 |
| B blanket on a strut | 1081 | 132 | 1174 | 161 |
| C strips on the limbs | 633 | 85 | 518 | 57 |

- **A, blanket pulled over him.** Weak: it hides the face and chest, so the man is less of a man. Good: the most colour, it sits on the body, and when he takes it the body lies bare.
- **B, blanket tied to a strut beside him.** Weak: it marks a place, not a body, and the bare strut stays when the cloth is taken. Good: the tallest sign (28 to 30 pixels at 30 m), so a low drift hides it last.
- **C, strips on neck, arm and shin.** Weak: at 30 m it is nearly lost. Good: it looks most like a man who tried to stay warm.

**My pick: A** on every body that has cloth. B only for one body that must be found from far away.

## (b) The made clothes

| | ochre pixels from behind, pack on | triangles without the pack |
|---|---|---|
| before: only the coat | 2 053 (the body ahead is part of this) | 928 |
| 1 Bound | 20 882 | 2 490 |
| 2 Mantle | 32 254 | 2 508 |
| 3 Blanket | 39 991 | 2 314 |

The pack hides the whole upper back, so each direction puts the cloth where the pack is not.

- **1 Bound:** strips round head, forearms and shins. Weak: from behind he sees mostly his head, the shins are at the edge of the picture. Good: it moves cleanly, nothing hangs.
- **2 Mantle:** a hood and a cape to the elbows, under the pack. Weak: the cape follows the arms, so it may crease badly in poses I did not test. Good: a new outline in every view, and it is always in the picture.
- **3 Blanket:** a blanket round the hips below the pack, a wool cap. Weak: the thigh comes through when he runs, and it can read as a skirt. Good: the most colour from behind.

**My pick: 2.** It changes his outline the most, so he sees at once that he made something.

All three hang on the player's own skeleton, bones unchanged. Standing, running and aiming were looked at; climbing, crouching and swinging were not.
Two pictures of 256 x 256 for the clothes, one for the cloth on the dead, 128 pixels a metre.

Running, 1 2 3 from the front, then 1 2 3 from behind:

![run](run.jpg)

## Questions for the director

1. Which cloth on the dead: A, B or C?
2. Which clothes: 1, 2 or 3?
3. Do the made clothes cover his feet, or do they stay bare until he finds boots?

Files: `ArtSource/Props/MadeClothes/v01/` (`made_clothes.py`, `dead_cloth.py`, `paint_wear.py`, `paint_cloth.py`, `render_dead.py`, `render_wear.py`, `sheet_cloth.py`), numbers in `numbers.json`.
