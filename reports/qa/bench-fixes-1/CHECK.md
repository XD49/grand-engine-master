# Check: BENCH-FIXES-1, left palm, torso flip, real dodge (Coder 5)

**PASS WITH NOTES.** The three fixes stand on the tip and the logs say what the page says. But the page asks the director again about two things he already answered, and the 10 degrees after a backward dodge has a cause in the code.

Checked at `4b835f440` on `survival/bench-fixes-1`, 26 Dec, park read to add 407. I read the page, the code change and the four logs, compared them with the kept reports, and opened all 13 pictures and the director's second drawing. I ran nothing in Unity.

1. **The director accepted this hand on 20 December.** The page says "Which is right is the director's to say". `animation-redo-mixamo.md`, "Left hand pose accepted (12-20)": "the finger straight up over is acceptable." Pose final. Park update 282 says "cup v2 accepted by the director". Both come after his second drawing. His words name the fingers, not the thumb. So the thumb is a doubt about an accepted pose, not an open choice.
2. **"Nobody has shown them to the director since" is wrong.** The same memory has "Play verdict on 4ec00c79 (12-20)". That build holds the new hand and the new roll (`5da56839` is in it). He decided there: "every direction uses the same running roll; side rolls removed". The dodge has his verdict. I found no word from him on the torso flip after the fix, nor on the hand in play.
3. **The 10 degrees after a backward dodge: cause read from code.** `MixBody.cs` lines 644 to 670.
   - The body eases back to the aim in 0.35 s. For a half turn that needs up to about 770 degrees a second, and the cap is 540. When the time is up, the rest is left over.
   - I worked the same sum outside Unity: 10.2 degrees left from 180, none from 135. The gate reads 10 and 0.
   - It began with `95810aaab` (23 December), which put `!eased` on the line that used to pull the body round.
4. **It does not go away after "a moment".** The feet only square up when he is more than 18 degrees off (`settleDeg`). So by the code he stays 10 degrees off until he moves or turns.
5. **The dodge gate cannot go red on this.** It fails only when no roll begins or when the distances differ by over 5 cm. The facing is printed and never judged. "PASSED" says nothing about it.
6. **The 150 cm camera jump is new, not an old held line.** The kept bench report of 22 December (`d6c35f49e`) reads 8.6 cm for the whole "climb drop to freehang", with him in the picture all the time. Now it is 150 cm and he is out of the picture for 1.4 s. The page names it but puts it with "the bench's own old climbs". The game uses this clip too (`MixClimberWorld.cs:292`). Whether the game's camera jumps there is not known.
7. **Small:** the kept dodge report is from 20 December (`0e4c6f8bd`), not 21.

**Holds up:**
- The hand report is the same as the kept one, byte for byte.
- Palm 0 degrees off, wrist 0.0 cm off, and the stills show the palm under the fore-end.
- Five spins: twist at most 70 degrees, no sign flip, and the same numbers as on 22 December.
- All 16 dodges play the same roll, as he decided. 3.01 m from a stand.
- The thumb numbers, 1.9 cm and 4.0 cm. The picture of the try matches the page's words.
- At 0 the new line does nothing, by reading. The branch merges clean with `3c907c0f7`.

**Not proved:** any of it in the one world or with the real rifle, and the hand gate with the new line at 0. The page says so.

**For the Lead:** nothing here has to go into the first play for the three fixes, they are already in it. Two questions are yours: whether the 10 degrees is mended before he plays, and who looks at the 150 cm camera jump.

**Update, 26 Dec:** the page at `38519c860` is corrected on all seven notes. Only the page changed. The 10 degrees and the camera jump are not mended and wait for the Lead.
