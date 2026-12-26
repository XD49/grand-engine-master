# Check: UI-AUDIT-1, every text and mark on screen in the combined world (`db08613e9`)

**PASS WITH NOTES. The faults it lists are real. The mends for the RIFLE word and the loose line need changing first, and some lines are missing.**

Checked 26 Dec, park read to add 331. I read the page, the code at `3c907c0f7`, and 10 of the Office's 136 stills at full size. I did not open Coder 3's 591 stills. I ran nothing.

1. **Row 2 leaves out an approved rule.** The page wants the word RIFLE gone once the F prompt shows. The director approved the opposite form on 25 Dec: gear keeps its name on a steel plate, seen within about 12 m, and F sits on that name (`UI-DROP-1.md`, `BUILD-PACK-3.md` "Names and signs"). The word may not stand there twice. Which one goes until the plate is built is the Lead's pick, and the page should say it is a stand-in.
2. **"Drop the loose line for the rest" would take away the only words for two keys.** A frozen soldier says "a frozen soldier: hold F to search" only there (`FrozenDead.cs:123`). The clothes bench says "the bench: sticks 3 / 8, F lays it" and "F: make the warm clothes" only there (`ClothesTeach.cs`). `WorldHud.Prompt()` has no line for either. Both need a plate first.
3. **So two prompts of kind d are missing from the table:** the frozen soldier and the bench. `BUILD-BENCH-3.md` line 97 already asks for the bench one.
4. **"Lines that will come" is not complete.** Also in the code, on the same line, in his play:
   - "closer: the dead tree is 2.1 m away (reach 1.5 m)" (`LoopRig.cs:302`). It shows two raw measures.
   - "too strong for bare hands", "the dead tree cracks and falls whole: take it by one end (F) and drag it home" (`LoopRig.cs`).
   - The other clothes lines, such as "F at its end: drag the whole tree to the bench" (`ClothesTeach.cs`).
   - The ammo box: "from the box: a rifle magazine (2 in the pack); it has 3 left" (`CrashWatchPatrol.cs:159`).
   The numbers in these examples are mine.
5. **Row 10 does not name the right colour, and it is already decided.** Gear is white, blue, gold or orange-red by its grade, and teal is only for ammo and materials (`UI-DROP-1.md`, approved in full). I found no written source for "the Lead set it for after his first play". Please name it.
6. **Row 3 is right about the first click, but only until he has the rifle out.** With the gun in his hands the gun owns the left button (`LoopRig.cs:290`).

**Holds up:**
- Rows 3, 5, 6, 7, 8 and 9 show in the stills I opened, in the places the page names. So do rows 1, 2 and 10 in `seed1/07`.
- Row 7: the approved file has the key letter and the hold bar white (`1_screen_v4.psd` and `v5`). The game has both amber (`HudLook.asset`).
- Row 4: while he drags, Q lets go and no prompt says it. F answers "Q lets the tree go".
- Row 9: the name comes from the item table's "Cobble".
- Row 13: the amber "FORCED" stamp is made only in the test tools under `Editor`.
- The counts are right: 591 stills, 207 names, 136 Office stills.
- The rifle prompt is not in `3c907c0f7`.

**Not checked:** rows 11, 12 and 14 in the pictures, and the older stills with the frost over the HUD.

**For the Lead:**
- Which stays at the rifle until the plate is built: the word or the prompt?
- Rows 4 to 9 are not among the mends ordered for the play commit. Are they wanted before his first play? The page puts them there; that is your call.
- When cold hurts, frost covers the life and warmth bars. This is still open.
