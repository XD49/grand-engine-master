# Check: UI-MEND-1-SPEC (ten prompt rows for Coder 6)

**PASS WITH NOTES.** The three traps are real and the code points cited are right; but one refused prompt stays, and notes 1 to 4 should be settled before Coder 6 builds those rows.

Checked at main `7406c810a` against the code at `3c907c0f7` and `82b3feb19`, by reading only. No Unity was run.

1. **The known false prompt stays: "[F] take thin tree" where F refuses.** Row 5 shows the plate whenever `take` is true, and `take` asks only `CanTake`. The 0.95 m reach to a tree's end is tested later (`WoodFireRig.cs` 380), and so is the arms' reach to a heavy log (from 384). The Lead folded this mend (PROMPT-TAKE-1) into UI-MEND-1 (park add 341). The spec asks for the reach only in row 16c and does not name PROMPT-TAKE-1.
2. **"F does nothing for them then" (row 5, while he drags) is true for a tap only.** Held 0.35 s, F runs `GatherAll`, which does not ask whether he drags (`LoopInventory.cs` 95 and 199). It then takes the stones or sticks in reach. Hiding the plate is still right for the tap; the reason given is not.
3. **Soldier before ammo case does not match F.** With both in reach, the press takes the case at once (`CrashWatchPatrol.cs` 459), while the plate says "hold to search". The hold then searches as well. The wreck finds have the same fault today.
4. **The bench plate can show when F acts on the sledge.** `TapF` asks the sledge first (`LoopInventory.cs` 122). With the rope in his hand, F lets the rope go (`LoopHaul.cs` 250). The sledge is not in "Which plate wins" or in the row 16 trap. It matters only once a sledge exists.
5. **Row 15, "while F is held": use `SearchT > 0`, not the key.** After a search that leaves something on the body, F still held does nothing until it is let go (`needUp`, `FrozenDead.cs` 119 and 133). A plate on the key alone would say "searching" with a bar that stands still.
6. **Row 15 is not quite "as the wreck finds have it".** They say the name first: "(name): hold to search" (`CrashWatchSearch.cs` 210). With the loose line gone, nothing on screen says "frozen soldier". Say whether that is meant.
7. **Four lines that are not refusals stay in rows 4 and 16.** They are the take line, the bench count, "the axe cuts it to length" and "the bench is built". The Lead ruled that the loose line is for refusals only. The page gives a reason for the count alone.
8. **The work is wider than "HUD/prompt files only" (add 341).** The rows need edits in `LoopRig`, `LoopInventory`, `LoopCraft`, `WoodFireRig`, `WoodFireHold`, `FrozenDead`, `ClothesTeach` and `CrashWatchMags`. `dragByA` and `BenchWins()` are private, so the HUD cannot read them yet. The page does not say this.

Holds up:
- **Row 2 trap:** `DropNameTick` returns first when `dropName` is missing, and the pulse and width of the beam are in the same method.
- **Row 15 trap:** the soldier is not in `FClaimed`; `GatherAll` runs at 0.35 s and can say "nothing under the crosshair". The mend and its price are stated correctly.
- **Row 16 trap:** `CraftAsk.Verb` asks only the angle and any wood in hand. `BenchWins()`, `BenchPiece` and sticks from the pack are as the page says.
- **Row 1** matches the built prompt word for word, with its place and its first rank.
- **Row 3:** text and refusing sound are on one line (`LoopRig.cs` 301). **Row 4:** `NothingThere("")` does say "nothing there to take". **Row 6:** `WoodFireHold.cs` 199.
- **Row 7:** exactly four values for the two prompt parts. Other amber parts, such as the reload line, are left alone.
- **Row 9:** the four raw-id lines are 188, 206, 247 and 267.
- **Both corrections to the audit are right.** The take line does end in "Q let go" and stands for 4 s.
- **The rest of the order** agrees with `TapF`: bench, bundle, then wood.

Not checked: how it looks or reads on screen; whether any gate reads the texts that go.

For the Lead:
- **The F claim at the soldier changes what a key does,** not only a text. A tap there no longer takes a stick beside him. The page asks you to allow or strike it.
- Is the loose line in note 7 allowed until BUILD-BENCH-3?
- Do you allow the wider file list in note 8?
