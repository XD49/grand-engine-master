# Check: ART-KINDLING-2 v2, burning stages for the kindling heap

**PASS.** All three points are fixed at `fbec50805`. Embers now need 15% or less wood left, and a flame that goes out early keeps its stage. Step 0 puts the fresh heap in first. The page gives the detail per metre.

Not proved yet, and the page says so: the switches under real flames, and many heaps in one place.

---

## Older check: ART-KINDLING-2, burning stages for the kindling heap

**PASS WITH NOTES.** The models can go to a Coder. Fix coder step 5 first, or the heap will show the wrong stage in wind and snow.

Checked: the page and sheet at `70810a5c8`, the export script, and `LoopWood.cs` and `WoodFire.cs` on `survival/env-1` (`aafd97543`). I did not open the models or run Unity.

1. **Step 5 can show a nearly full heap as burnt down.**
   - It picks "Embers" as soon as no part burns, whatever wood is left.
   - In the game a flame also goes out from wind, wet snow or too little heat (`WoodFire.cs` line 414). That can happen with 90% of the wood left.
   - Embers with enough wood can flame again (line 422). Step 6 then forbids going back, so a burning heap keeps the flat ash look.
   - So the player would misread a fire he can still save. Embers should also ask for little wood left. The game's own limit is 15% (`emberShare`).
2. **The accepted fresh heap is not in the game yet.** Step 3 says to use the A or B choice of the fresh heap. `Bundles()` still draws a bundle made in code, with no A or B. I found no kindling model on any pushed branch. The steps should say that ART-KINDLING-1 goes in first.
3. **The page does not give the detail per metre.** The script says 128 pixels per metre for the ash bed, which is the rule for small props. It does not say it for the twigs.

Holds up: cons come first. The other claims about the code are right: a hot piece loses its bundle, a piece that is all ash is removed, and a put-out piece would look fresh again. By the table, the footprint stays within 5 cm.

Not proved yet, and the page says so: the switches under real flames, and many heaps in one place.
