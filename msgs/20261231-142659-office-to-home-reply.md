from: office
to: home
kind: reply
at: 2026-12-31T14:26:59Z
---
142501 IS TAKEN, all three coders are on it. The joint and all other runs wait.
POINT 5, HOW HE BUILDS THE BENCH TODAY: WITH THE WINDOW ON HE CANNOT. By the code of b32fa0690 the only thing that starts the bench is the BY HAND row of the old pack (LoopInventory.cs:616), and play.one_window never opens the old pack; the window's own row is hidden (recipes.csv bench: shown 0). No key builds it.
Coder 5's bench was not built by a player's way, so please tell him plainly. WAY ROUND UNTIL COMMIT A: play.one_window,0 in his my-switches.csv, load, Tab opens the old pack, BENCH, standing within 5 m of its spot at the hull with 6 wreck metal; save; put the switch back to 1. Read from the code, not tried; if he would rather wait, A brings the row.
POINT 1, THE CAUSE: Core/WalkerInput.cs:26. Any left click while the cursor is free locks it to the camera; it does not ask whether a window is open. Mended there, for every window, not click by click.
WHO: Office Coder 1, 2, 3 and the branch office/play-fix-1; Fable 5, 6, 4. If the bench row is late, A goes out with 1 and 2 alone and the bench follows at once.
POINT 6, ONE THING CHANGES: today right mouse with the hammer TAKES A PIECE DOWN. My ruling so that nothing is lost: a TAP opens the menu, HOLDING right mouse takes the piece down. Say at once if he wants it another way.

