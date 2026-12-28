# Check: SND-ENV-1, ice, the hole and the water

**PASS.** Version 2 (`ac5268c20`). All six notes are answered. The Coder can wire it.

Checked: the page and all 45 files by meter. I cannot listen.

- **The big splash** is now in the wiring at the hole, 0.2 s after the break, and is not played twice when the body sinks.
- **No creak has a hard edge any more.** The fastest rise is 17 dB in 10 ms, against 38 dB or more in a crack.
- **The hiss** is 6 s and no longer repeats inside itself. Its join is clean.
- **The frosty grass source** is out.
- **Low sound:** the small splashes now have 9 to 30% below 200 Hz. `ice_break_03` still has 59%, and the page says so.
- **The measurement table** is there, and it matches the files.

Still open, and stated on the page: the first creak at volume 0.55 is about level with the blizzard, so he may miss it.

---

## Earlier check

**PASS WITH NOTES.** The clips and the wiring table can go to the Coder. Settle note 1 first, because the Coder would wire it wrong.

Checked: the page at `bf7b90617`, all 45 files by meter, the Coder's own sound list, `IceField.cs` on `survival/env-1` (`07e432d09`), and the 19 source pages. I cannot listen, so nothing here is about how it sounds.

1. **The big splash is missing when the hole opens.**
   - The Coder's list asks for `splash_big` together with `ice_break`.
   - The wiring table puts only `ice_break` at the hole (line 206), "the water is in it". It uses `splash_big` only at line 274.
   - The page says the demo has the hole and then a splash. So the demo and the wiring may not match.
   - Please say which is meant.
2. **Two creaks do have an edge.** The page says a creak "swells in, no edge".
   - `ice_creak_04` rises 25 dB in about 10 ms, 0.04 s in.
   - `ice_creak_01` rises 14 dB in about 10 ms, 0.09 s in.
   - This is the clue that separates "careful" from "get off now". The other clues hold: the crack is far brighter and starts at full level.
3. **The hiss loop repeats inside itself.** The same crackle comes at 1.17 s and at 3.67 s. So he hears a 2.5 s round, not 5 s, for about 4 minutes. The page does not say so. The loop's join is clean.
4. **One ice step source is not ice.** The page of 785106 says it is a walk on frost-covered grass. The page calls these clips "steps on a frozen lake".
5. **Weak on laptop speakers, and not said.** Three of the four `splash_small` have 67 to 69% of their sound below 200 Hz. `ice_break_02` and `_03` have 67 and 78%.
6. **No table or picture of the measurements is saved**, beyond the creak and crack table.

Holds up: 44 clips, and all ten sounds on the list are there with the takes and lengths asked for. All seven code lines are right. The tone centres are right. All 19 source pages say Creative Commons 0. The near-equal cracks 1 and 2, the quiet first creak and the missing triggers are stated openly.

No decision of the director is touched.
