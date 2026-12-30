# HARM-2: the axe cuts, the swarm's cascade and the charger's smash crush (office Coder, 30 Dec)

Branch office/harm-2 (behind the switch `harm.materials`, off). Step 1: the axe hits as "cut"; step 3: the cascade and the charger's smash as "crush", both still sure breaks.

## Gate of 1e1738d47
- compile, harm-play, tests (47 of 47): GREEN.
- harm-wall: RED on one row only. W1 (OFF) and W2 (ON) agree on every row (machine cut 4, charger cut 0.32, gnaw 0.12, cascade on the plank 1000000 and broke it), but the charger's smash on the plank is 0 in both, so W3 counts 6 of 8.

## Why the smash row reads 0: a game fault, reported, not mended
- The charger does charge. Its own lines: "BREAKER crashed into a rock (col pole) after a 14.4 m charge: stunned 2.5 s", then three more at 0.0 m. The same happened in the first run (bc14c3bfa, 11.4 m) where it was left to hunt him, so it is not the check's scene.
- In a charge, each step first asks `CellAt` for a wall cell ahead, then `Ahead()` for anything solid (`Swarm/SwarmBreaker.cs`, Charge state).
- `CellAt` (`SwarmBreaker.cs:387-391`) grows a cell's bounds by the body's width along world x but only 0.2 m along world z. Running along z it finds the grid wall piece only very late.
- `Ahead()` (`SwarmBreaker.cs:272-282`) meets the grid wall's own pole collider ("col pole", `Loop/Grid/GridWall.cs:80`) first, and calls it "a rock": the charger is stunned and the wall piece stands unhurt.
- The forced charge in 1e1738d47 (its commit message wrongly says the charger never charged) starts the charge straight away and runs along world z, towards -z. So this check proves the z way only. The Enemy Coder read the x way of the same lines as a fault too. Home decides; no mend here.

## Patrol "cut"
`CrashWatchPatrol.cs:263` stays blocked: survival/patrol-search-trunk has no HARM-1, so its hit has no kind to pass.
