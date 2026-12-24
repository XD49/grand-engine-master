# Check: ART-CLOTH-1, the Mantle's face cloth closed

**PASS WITH NOTES.** The director's order is met: the mouth, the chin and the nose tip are covered. The notes are about what he has not seen yet.

Checked at `662792ce7`: the page, both stills, the script changes, `stats.json`. I also ran Art's `render_face.py`: standing, aiming and running, each from six sides (18 pictures, not kept). Newest park note: add 184.

1. **Three things he approved look different now, and he has not seen them.** The face cloth is ochre (it was dark grey), the hood is turned, and the cape is wider. He asked only for the hole to be closed. The page names all three. Only he changes what he approved, so he should see `mantle_front.jpg` before this look goes into the game.
2. **The ochre pixel table on the page is for the old Mantle.** The page says that everything below its line is the old one. The new cape is wider and the foot rags are gone, so the row for 2 needs a new count before anybody uses it.
3. **The page says that aiming and running were looked at, but it shows no picture of them.** My own pictures of both agree with it.

**Holds up:**
- No mouth, chin or nose tip shows in any of the 18 pictures. A small grey point in the middle of the cloth's top edge is the bridge of the nose, part of the open eye strip that the page names.
- 1 856 triangles without the pack equals the sum in `stats.json`. The old 2 508 fits too.
- Feet bare, trousers in, ochre for cloth: as he answered.
- The torn bits at the right shoulder are there, as the page says.
- Both stills say "Blender, not the game".

**For the Lead:** note 1 is one look for the director: the ochre face cloth, the turned hood and the wider cape, yes or no.

**Not proved, and the page says so:** climbing, crouching, swinging, and anything in the game.

## Older check

# Check: ART-CLOTH-1, the repairs

**PASS WITH NOTES.** All seven notes are answered. Notes 1 and 2 are one line each and should be on the page before the card.

Checked at `8b73a3c0c`: the page, both pictures, `numbers.json`, `stats.json` and the scripts. Newest park note: add 177.

1. **The two "10 m" pictures after the search are enlarged about 2.4 times, and the sheet does not say so.** The line higher on the sheet says that 10 m is "the real pixels of a 1920 picture". So the roll and its light look much larger there than he would see them (`sheet_cloth.py` crops 240 px to 580).
2. **The night is a stand-in, and the page does not say where it comes from.** It says that only the day fog and the camera are copied from the game. The night light is typed into `render_extra.py`. So "0 ochre pixels" holds for this Blender night, not for the game's night.
3. **"He sees from afar that it is done" is not shown.** There is no picture of the bare body at 30 m. Until he picks it up, the roll beside the body is ochre too.

**Holds up:**
- All pixel numbers on the page equal `numbers.json`, with the new night table. The four triangle numbers equal the sums in `stats.json`.
- After the search follows the director's rule: to the ground first, materials walked over, low teal light.
- The thigh no longer shows through in the run pictures. The back patch is lighter.
- The small new faults (weak point 10) are named.
- Trousers and feet are now questions 3 and 4, and the feet question names his barefoot rule.

**For the Lead:**
- "Ochre always means cloth, and the real blanket is whole and grey" is Art's proposal. It is not among the four questions. Somebody must say yes to it, because it fixes how the blanket will look.
- The pick for the feet is bare, but every picture shows rags. If he picks clothes 1, 2 or 3 from the picture, he picks a look with rags.

**Not proved:** the pixel numbers in a new render, climbing, crouching, swinging, and anything in the game.

## Older check

# Check: ART-CLOTH-1, cloth on the dead and the made clothes

**PASS WITH NOTES.** Both halves of the order are answered, with weak points first. Notes 1 to 3 should be on the page before the card.

Checked at `74fcd3b20`: the page, `sheet.jpg`, `run.jpg`, `numbers.json`, `stats.json` and the render script. Newest park note: add 176.

1. **The sign is a blanket, but a blanket is its own find.** The kept finds are "coat, tin of food, matches, flare, blanket, ammo case" (wreck-finds-decisions), and SYS-CARRY-1 gives the blanket its own weight. In A and B he sees a blanket and gets cloth. The page does not say so.
2. **Taking the cloth does not follow the drop rule.** A says "when he takes it the body lies bare". The director's rule: a searched body's things "drop to the ground first" (raid-fog-brute-drops), and materials are walked over. The page should say what the body and the cloth look like after the search. For B the bare strut is named.
3. **Night is neither shown nor named as missing.** All pictures are in the day fog. The numbers for 30 m hold for that fog only.
4. **Trousers are not in the questions.** The page admits that the trousers and foot rags go past the recipe. Question 3 asks only about the feet.
5. **Barefoot is an older decision, and the page does not name it.** "Base (barefoot) numbers STAY as the harsh tier 0; relief comes from gear" (playground-verdict-12-16). Question 3 should say whether the foot rags are only a look or also help him walk.
6. **A near-black patch with white stitches shows on the lower back of 1 and 2.** See `run.jpg`, from behind. It is much darker than the coat and can be taken for a hole. The page does not name it.
7. **The thigh in 3 may come through in more than one spot.** The page says one spot. From the front it is clear. From behind there is a second grey spot at the left hip. It may be frost on the cloth, so please look.

**Your three questions**
- Pixel numbers: all 20 on the page equal `numbers.json`. The heights 11 to 30 px at 30 m are right too. The four triangle numbers equal the sums in `stats.json`.
- 30 m: the pictures support "the colour can be seen, the kind of cloth cannot". They are enlarged two times, and the sheet says so. A shows most and C least, as the page says.
- Clean or comic: that is taste, so I give no view. As a fact, the cloth has torn edges cut by alpha, dirt and frost, as he asked for the mast's cloth.

**Holds up:**
- The sheet says "Blender, not the game".
- The recipe, coat + 3 cloth, is quoted right.
- The missing poses, the missing rifle and the open question of the face are named.

**Not proved:** the pixel numbers in a new render, climbing, crouching, swinging, night, and anything in the game.
