# Check: UI-PACK-2, drop and full pack

**PASS WITH NOTES.** The wood case is right. Other things behave differently today, and the page does not say so.

Checked at `2b4a77a15`: the page, its pictures, `LoopInventory.cs`, `InventoryView.cs` and SYS-CARRY-1. Nothing was run.

1. **Only wood goes into his arms when the pack is full.** A stone, a reed or a tin is refused, and nothing is taken. Line 27 shows the stick only. The page needs a rule for the rest, or the sign will promise a take that does not come.
2. **If the text "the inventory is full" goes (line 31), its sound goes too.** The refused sound is started by that text (`LoopInventory.cs:424`). The coder must be told to keep the sound.

Holds up: 40 places. A click over the panel, the bar or the left list never drops. The weights 470 and 337 fit SYS-CARRY-1.
