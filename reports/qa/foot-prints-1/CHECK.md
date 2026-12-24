# Check: FOOT-PRINTS-1, the corrected page

**PASS.** All seven page notes are in, and the gate passes again with 0 errors.

Checked at `4d639d942` on `survival/foot-prints-1`: only what changed since `da9698d7e`. I ran no Unity.

1. **One small thing in the gate, for later.** It wants at least one print on every pass. When less than 1 cm of loose snow is left, no print is pressed, and that is the rule. Pass 4 is already near it (17, 22 and 23 of about 32 in three runs), so a fifth pass or another line could go red with nothing wrong.

**Holds up:** the landing speeds now come from the new body's settings, with the same numbers (0.45 and 0.35). Loose snow and speeds are the same as in the run before.

**Still open:** the other crash-world gates have not run on this branch. The soft-edge line must become a real check in the same commit as Coder 2's fix.

## Older check

# Check: FOOT-PRINTS-1, his feet press prints again and his trail packs down

**PASS WITH NOTES.** The prints are back, each pass packs the path further, and the old numbers are unchanged. It answers all the Lead asked for in park add 213. Before it goes to the director, the other crash-world gates should run on it (note 1).

Checked at `da9698d7e` on `survival/foot-prints-1`: the page, both logs, both stills, `WorldFeet.cs` against the old body's `ColdMannequin.cs` and `BodyRig.cs`, and the gate. I ran no Unity. Newest park note: add 216.

1. **"It changes no file another gate reads" is true, but it changes the snow other gates walk on.** Every step in the crash world now presses the snow, and pressed snow changes his speed. The save also gets the prints. No other gate has run on this.
2. **The gate ran at a forced 30 frames a second, and the page does not say so** (`Time.captureFramerate = 30`). A landing is found from how far the toe moved in one frame, so slow frames could miss landings. Not tested.
3. **The cost of the prints is not measured or named.** Snow within 12 m of him is redrawn in the same frame it is pressed (`SnowPrints.NearAllM`).
4. **The pass 4 numbers in the table are not in the log.** The page says 23 prints of 31 landings. Both logs say 22 of 32.
5. **"Wider and deeper each time" is not quite right.** The width is 20 cm after pass 3 and after pass 4. The path does get deeper each time: 6.4, 9.3, 10.6, 11.2 cm.
6. **"Easier" rests on one run.** The same way walked again is 6 % faster, in both directions (1.85 to 1.96, 1.52 to 1.61 m/s). The check compares passes 1 and 3, which go the same way, so the slope does not fool it.
7. **"Read the same" after a load is about the prints as they are kept, not about how the walk reads them.** The soft edges come back as trail, so the walk reads a slightly wider path. Nobody walked the line after the load.
8. **The still after pass 1 has a wrong caption.** It says he is out of the picture. A grey figure stands at the far end of the line.
9. **The two landing speeds need not be copied.** The new body has the same two numbers in its own settings (`MixSettings.asset:426-427`). Today all are 0.45 and 0.35.

**On the soft edge (Coder 5 asked):** printing it as a known fault and staying green is right for now. The fault is in `Core/SnowPrints.cs` and older than this job. But the line can never go red, so **it must become a real check in the same commit as Coder 2's fix**.

**Holds up:**
- The cause: `87201f96e` switched off the old body, the only thing that pressed prints there.
- The print and the drag line are the old rule, line by line. The sizes are read from the old body in the scene. The packing (55 %, to 40 %, 4 s) is unchanged and was always in the mover.
- Four passes: 20.0, 9.3, 4.4, 2.3, 1.3 cm of loose snow. The stills show single prints after pass 1 and a joined path after pass 4.
- The office fix on this branch is the same change as `129d2f449`.
- It merges into `survival/sleeper-1` at `5db476ec6` without a clash.

**Not proved:** a red run with the feet taken out (from the code, checks 1 and 3 would go red), running, crouching, carrying, deep snow, slopes, night, other seeds.
