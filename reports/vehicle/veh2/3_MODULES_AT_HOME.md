# VEH-2, job 3: modules are changed only at home

Branch `coder4/veh-1`, code `98421ce5d`. Test: `modules.txt`, two Plays, passed. Stills `5` and `6`.

## Not good, or not decided
- **What "home" is in the game is not decided.** Here it is a stand-in: a ring of posts round the start, 15 m, a slider.
- **Five of the six modules do nothing yet** and say so in the panel. The heater only makes machines notice the engine from 60 m instead of 40; it does not warm anyone.
- Loading a saved vehicle, or undoing changes, can still change its modules anywhere. That is the test panel, not a way he has in the game.
- How many slots a vehicle has (now 2, buttons 0 to 4) is a test choice. In the first version those buttons worked away from home, and fewer slots switched a module off. Now they are locked away from home too, and the test checks it.
- The modules are grey boxes with names. The names are hard to read in the stills.

## How it works
- There is one way to change a module. Outside home the slot is locked and says: "LOCKED: modules are changed only at home. home (stand-in) is 200 m away".
- While the vehicle moves it is locked too, and says so.

## Result
On all four vehicles modules go in and out at home, and are locked half a metre outside the ring.
