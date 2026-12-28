# Check: UI-HUD-1

**PASS WITH NOTES.** The layout is the one he asked for. Two pictures show states that do not fit the rules, and one injector state is missing.

Second round, 23 Dec: `18ad3f28b` is the version checked here. No newer one was committed when I looked, so the findings stand. The Lead has confirmed the injector on the right.

Checked: `reports/ui/ui-hud-1/UI-HUD-1.md`, both pictures, SYS-FOOD-2, and `LoopGun.cs` at `c48cb579a`.

1. **The 1 s of use has no state** (lines 109 to 114).
   - SYS-FOOD-2 lines 29 and 32: 1 s to use, and a breaker's knock-down stops it without losing the injector.
   - The table starts at "one goes in", after that second.
   - A coder cannot read from it what shows during the second, or when it is stopped.
2. **The sizes picture shows 2 injectors with a 0:09 wait** (`1_gun_block.png`, "Sizes, in px at 1080p").
   - He carries at most 2, so using one leaves 1.
   - The states above it in the same picture are right.
3. **"Cold" in the caption does not match the picture** (`2_whole_screen.png`, "a fight by the fire: hurt, cold, low, waiting").
   - The Heated tile is on and the heater ring is fully bright.
   - UI-BODY-1 says the ring is bright when warm and dim when cold.
4. **"Everything on at once" is not everything.** The 10-place bar at the bottom is missing, in the picture and in the text. The bar is decided (`inventory-direction-12-16`) and exists in the code.
5. **The second gun is not mentioned.**
   - `weapon-loot-decisions-12-19`: two guns and one melee tool are carried.
   - The report shows only the gun in his hands. It does not say that the other one is left out.
6. **An open point is written as a rule** (line 66: orange "stays for heat").
   - `food-and-healing-system`: orange = heat only was proposed, and "he did not answer".
   - The same goes for the ring as warmth (line 120).
7. **In the pictures the cons come last or are missing.** `1_gun_block.png` has them at the end. `2_whole_screen.png` has none.

Matches: place, order and countdown follow his words of 23 December. The position numbers add up. Rifle 45, low at 10, reload 2.0 s, pistol 14 and launcher 1 match the code. The untested parts are named (lines 52 and 136).
