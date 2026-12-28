# Check: UI-STATE-1

**SEND BACK, section 2 only.** It says the survival game has no inventory, and it has one. The state row itself follows his decisions.

Checked: `reports/ui/ui-state-1/UI-STATE-1.md`, both pictures, SYS-FOOD-2, and the code at `c48cb579a`.

1. **"There is no inventory in the survival game yet" is false** (line 113).
   - `Assets/_Survival/Loop/LoopInventory.cs` has a bar of 10 and a pack of 20, with a drawn view opened by Tab.
   - It is in the build and siege playground scenes, on the coder branches. It is not on `main`.
   - Its pack is 5 wide and 4 high. The picture shows 10 wide and 2 high.
   - So the list was placed beside a pack that differs from the one in the game.
2. **The heat pack is missing in two pictures.**
   - `1_state_row_v1.png`, "white snow, warm and unhurt", and `2_inventory_detail.png`, "white snow, three states".
   - `ui-ammo-and-stamina-picks`: every body-UI page must include the heat pack.
   - Line 127 says his body and the heater pack were placed in the scenes. It does not say that two scenes lack it.
3. **An injector state that the rules do not give** (`2_inventory_detail.png`, both whole screens).
   - The square shows 2 injectors and a 0:09 wait.
   - He carries at most 2, so using one leaves 1. It shows 2 only if he picks one up during the wait.
   - `ui-hud-1/2_whole_screen.png` shows 1, which is right.
4. **Healing or waiting is not shown, and the gap is not named.**
   - SYS-FOOD-2 line 124 asks that the player can know whether he is healing or waiting after a hurt.
   - No tile or line covers it.
   - The list says "health return faster" (line 76) even during the 5 s wait.
5. **"Sheltered" and "Heated" have no number** (lines 23 and 24).
   - The code holds shelter as a scale, not yes or no.
   - The report gives no value at which either tile turns on.
6. **The 10-place bar is missing from the whole-screen pictures of the row.** Line 130 names the missing gun block, but not the bar.
7. **The cons differ between text and pictures.**
   - "It still looks like Valheim" and "Up to three lines is a lot of text" are only in the pictures.
   - In both pictures the cons come last.

Matches: no names in the row, detail in the inventory, and all meal numbers agree with SYS-FOOD-2. The untested parts are named (line 131).
