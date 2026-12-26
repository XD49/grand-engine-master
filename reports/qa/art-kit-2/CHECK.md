# Check: ART-KIT-2, the page after my notes

**Slope part read at `28c43fe5d`, 26 Dec: PASS.** The new pieces, the six small buildings and the post depth come out of the script. Details are in `reports/qa/art-compound-1/CHECK.md`.

**PASS.** All six notes are settled. One small new note on a number.

Checked at `137f96a4c`, 26 Dec, park read to add 412. I ran `import_list.py` on a copy, tested its list my own way, ran the rays again, and opened the Blender files by script.

**Holds up:**
- **The import list.** 130 names (123 near, 7 far), the same file by my run. I took out one block and placed the whole building again: 178 tries on the post, 150 on the machine wall, 60 on daughter A. No piece was missing from the list. Two blocks side by side, 60 tries on each: none missing either.
- Art's pick is now all 223, because his own buildings can need any join. The page says what the 130 do not cover.
- **The cloth.** The mend costs no triangles (10,774 as before). My own rays into the post fell from 18 backs of faces to 6, of 2,059.
- `x` has both meanings, the rubble letters are corners, and the rubble's changed shape is weak point 11.
- The changed bolted Blender file: 39 pieces, right counts, no texture missing.

**One new note:**
1. **"109 to 29 of 12,327 rays" cannot be repeated from the files.** The stored `holes` shot now has the post in it, but it gives 2 of 1,231. The wider test is not stored. The fall itself I do confirm.

**Not checked:** Unity, breaking a block in the game, and the new pictures of the post.

---

## Older check

### Check: ART-KIT-2, the poured and bolted kit as pieces (Art)

**PASS WITH NOTES.** The pieces, names, counts and triangles all hold. The proposal at the end does not: 90 pieces are too few once a block can be broken.

Checked at `1c8cd83d5`, 26 Dec, park read to add 412. I ran `kit.py` and the `holes` shot, opened the three Blender files by script, wrote my own tests against the pieces, and opened all pictures but `built_post_day.jpg`.

1. **"Take only the 90 used pieces into Unity first" breaks when he takes a block out.** The 90 cover the buildings as they stand. The decision is that the player takes these buildings apart (memory `one-building-kit`). I took out one block at a time:
   - Daughter A: 33 of 120 tries need a piece outside the 90. The most common is `Block_ooox_xx`.
   - Rebel post: 36 of 178 tries. `Rubble_llll`, `Post_foot`, `Slit_arm` and `Bags_oooo`.
   - Building needs more too: four of the six sandbag pieces are outside the 90, among them the straight run and the single one.
2. **The 90 also leave out the far pieces.** Weak point 6 says sandbags need theirs early. The post uses six far pieces, and none is in the 90.
3. **The letter `x` means two opposite things, and the page does not say so.** On blocks, halves and bags, `x` is a side where a neighbour stands. On runners, grates and moulds, `x` is a side where nothing goes on. A coder who writes one rule for both gets it backwards.
4. **The rubble letters have no order on the page.** It says letters go +x, +y, -x, -y. Rubble letters are corners, and `kit.py` reads them (0,0), (1,0), (1,1), (0,1).
5. **The rebel post was not in the ray test, and the page does not say so.** My own rays there met the back of a face 18 times in 2,059, and 21 times in the post drawn before. In daughter A it was 9 in 39,863. I did not look for the cause.
6. **The kit's rubble is not quite the same shape as before.** Nearly all the differences I found in the daughters are rubble (167 of 182 rays). The page does not say it changed.

**Holds up:**
- **The names.** On all 58 blocks, cast blocks and halves, every `o` side has a face and every `x` side has none. No two of the 223 are the same shape turned.
- **The daughters: 14,426 and 14,777 triangles**, by my run too. Of about 40,000 rays into each, fewer than 1 in 200 stop more than 5 cm from where they did before. The machine wall is the same on every ray.
- The ray test: 14 to 30 backs of faces, against 18 to 28 before.
- The Blender files: 223 pieces, unturned, right triangle counts, no texture missing.
- For whole daughters the 90 are enough: 60 other layouts at each size needed no other piece.

**Not checked:** Unity, how the textures join, and the picture of the post built from the kit.
