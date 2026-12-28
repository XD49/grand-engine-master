# ART-CLOTH-1: the cloth on the dead, and the clothes made from it

**APPROVED by the director with one fix.** His picks: the dead = **A**, the blanket over him. The clothes = **2 Mantle**, trousers included at the same cost. His feet stay bare until he finds boots. Ochre always means cloth; the real blanket is grey and never lies on a body.

## The fix: the Mantle's face cloth

His note: "please make cloth that cover the mouth not have any hole.. now it is like the mouth or chin is showing"

![front](mantle_front.jpg)

![play camera](mantle_play.jpg)

Aiming and running. Blender, not the game:

![aiming and running](mantle_poses.jpg)

Still weak:
- The strip round his eyes is open, and the grey there is the test body. What his eyes look like is still an open question.
- A few ragged bits of the hood stick through the cape at his right shoulder.
- From the play camera he is seen from behind. The face shows only when he turns to the camera, so that is cut in beside it.
- I looked at standing, aiming and running. Climbing, crouching and swinging were not looked at. Nothing was tried in the game.

What was wrong: his nose tip came through the cloth, and a dark sewn patch sat on the chin and looked like a mouth.

What I changed on 2:
1. The face cloth is one closed piece now. It goes from the neck, over chin, mouth and nose, to under the eyes.
2. It is the ochre cloth now. It was dark grey wool, which read as a hole.
3. The hood is turned so that no patch sits on the chin.
4. The cape stands a little wider, because the grey sleeve came through it at the left shoulder.
5. The foot rags are gone, as he picked.
6. It has 1 856 triangles without the pack (it had 2 508).
7. From behind with the pack on it shows 34 307 ochre pixels (it had 32 251). The table further down has the old number.

**Everything below is the card as he saw it, with the old Mantle.** The model file has the new one.

---

Three directions for each half. Blender, not the game.

![sheet](sheet.jpg)

## Weak points first

1. Nothing was tried in the game. The camera (1.85 m back, 0.4 m right, 70 degrees) and the day fog are copied from it by value.
2. **At night the cloth is no sign.** At 10 m without a lamp its colour is gone (0 ochre pixels for all). At 30 m nothing of it can be seen. This holds for my own Blender night. It is not copied from the game, so the game's night must be looked at.
3. **A and B look like a blanket, and a blanket is a find of its own** (it hangs up against the wind). He sees a blanket and gets cloth. See "Blanket or cloth" below.
4. **I went past the recipe.** The craft says coat + 3 cloth. I also drew trousers and foot rags in all three. Both are separate parts and can come off.
5. His face is still an open question. 1 leaves an eye slit, 2 covers the mouth inside a hood, 3 covers the chin. The grey behind it is the test body, not a face.
6. Coat and trousers read dark on the snow, close to the dead. The ochre is what tells him from them.
7. A, B and C are drawn on two bodies only (one sitting, one on his side). Every other pose at the crash needs its own cloth shape.
8. At 30 m the cloth is only 11 to 30 pixels high. The colour can be seen there, the kind of cloth cannot.
9. There is no rifle in the hands, so they are empty.
10. In 3 a loose corner of cloth stands off the right hip when he stands still. In 2 a small dark tip shows at the lifted hip when he runs.

**Changed on 25 December after the Checker:** the thigh no longer comes through the cloth in the run pose (2 and 3). The dark patch on the back of 1 and 2 was a sewn patch, not a hole; it is lighter now. Night and the body after the search are new on the sheet.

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

- **A, blanket pulled over him.** Weak: it hides the face and chest, so the man is less of a man. Good: the most colour, it sits on the body, and a searched body looks different at once.
- **B, blanket tied to a strut beside him.** Weak: it marks a place, not a body, and the bare strut stays when the cloth is taken. Good: the tallest sign (28 to 30 pixels at 30 m), so a low drift hides it last.
- **C, strips on neck, arm and shin.** Weak: at 30 m it is nearly lost. Good: it looks most like a man who tried to stay warm.

**My pick: A** on every body that has cloth. B only for one body that must be found from far away.

### After the search

This is my proposal, not a rule yet. It follows his rule that things drop to the ground first.

- He searches the body. The cloth goes from the body and lies beside him as a crumpled roll, with the approved low teal light of materials.
- He walks over it to pick it up. No name, no hand needed.
- The body stays bare. At 30 m a sitting body goes from 198 ochre pixels (A) to 33 when the roll lies there; on his side from 217 to 31. The sheet shows it.
- Until he picks the roll up, a small ochre spot and the teal light stay. With the roll gone, no ochre is left.
- In B the strut stays standing. In C the strips go.
- The teal light on the sheet is a stand-in for the approved drawing (UI-DROP-1).

### Blanket or cloth

My proposal, and it needs the director's yes (question 5): **ochre always means cloth.** The cloth on the dead is torn and too ragged to hang up. The real blanket is whole, grey, and lies folded in its locker, never on a body. The grey blanket is not drawn.

### Night

| ochre pixels, sitting body | now: the box | A | B | C |
|---|---|---|---|---|
| 10 m, no lamp | 0 | 0 | 0 | 0 |
| 4 m, small warm lamp at the player | 0 | 2908 | 2795 | 1198 |

The night and the lamp are stand-ins that I set by hand in Blender; neither comes from the game. At 10 m only the shape is left, and B's is the clearest. So bodies are searched by day, or close by with a light.

## (b) The made clothes

| | ochre pixels from behind, pack on | triangles without the pack |
|---|---|---|
| before: only the coat | 2 054 (the body ahead is part of this) | 928 |
| 1 Bound | 20 882 | 2 490 |
| 2 Mantle | 32 251 | 2 508 |
| 3 Blanket | 39 998 | 2 308 |

The pack hides the whole upper back, so each direction puts the cloth where the pack is not.

- **1 Bound:** strips round head, forearms and shins. Weak: from behind he sees mostly his head, the shins are at the edge of the picture. Good: it moves cleanly, nothing hangs.
- **2 Mantle:** a hood and a cape to the elbows, under the pack. Weak: the cape follows the arms, so it may crease badly in poses I did not test. Good: a new outline in every view, and it is always in the picture.
- **3 Blanket:** a blanket round the hips below the pack, a wool cap. Weak: it can read as a skirt, and it rides up when he runs. Good: the most colour from behind.

**My pick: 2.** It changes his outline the most, so he sees at once that he made something.

All three hang on the player's own skeleton, bones unchanged. Standing, running and aiming were looked at; climbing, crouching and swinging were not.
Two pictures of 256 x 256 for the clothes, one for the cloth on the dead, 128 pixels a metre.

Running, 1 2 3 from the front, then 1 2 3 from behind:

![run](run.jpg)

## Questions for the director

1. Which cloth on the dead: A, B or C?
2. Which clothes: 1, 2 or 3?
3. Do the made clothes include trousers, or only what coat + 3 cloth can give? My pick: with trousers, as part of the look. The cost stays the same.
4. Do they cover his feet? Bare feet are his harsh start on purpose, and only gear takes that away. My rags are **only a look**; they do not help him walk. Rags that change nothing would mislead him. My pick: feet stay bare until he finds boots.
5. Does ochre always mean cloth, with the real blanket grey and kept off the bodies? My pick: yes.

Files: `ArtSource/Props/MadeClothes/v01/` (`made_clothes.py`, `dead_cloth.py`, `paint_wear.py`, `paint_cloth.py`, `render_dead.py`, `render_wear.py`, `render_extra.py`, `render_face.py`, `sheet_cloth.py`), numbers in `numbers.json`.
