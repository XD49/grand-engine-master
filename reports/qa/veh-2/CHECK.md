# Check: VEH-2, engine heat, engine sounds, modules at home

**PASS WITH NOTES.** All three decided rules are built and pass in two Plays. Some gaps are not on the pages.

Checked: branch `coder4/veh-1` at `ebca7d513`, code `1cedc228a`: three pages, three gate texts, five stills and the engine and module code. I ran nothing and listened to nothing.

1. **An engine pulls far more machines than a fire, not only from further.** The page gives only the distances (40 m and 14 m).
   - `heat_gate.txt`: a wood fire of 8 pieces, 11 m away, brought 4 of 24. A hot engine at 25 m brought all 24.
   - With both, 24 and 22 ended at the engine.
   - The decision is "a running engine draws machines, as a fire does". This belongs in the question to the director.
2. **The swarm gate's four runs have no saved text.** So "it was red before my work" rests on the table alone. The page also leaves out that a later commit, `3e588dec8`, changes two of those checks and was not run. Your message says it.
3. **"40 m is my starting number" is not right.** 40 m, and 60 m with a heater, are in SYS-VEHICLE-1 (lines 211 and 228). They are still not decided.
4. **"Uphill the pitch drops" is not true for the heavy crawler.** Its pitch and speed at 15 degrees are the same as on the flat (1.12, 89%, `sound.txt`). It holds for the other three.
5. **The number of slots can be changed anywhere.** The buttons 0 to 4 are not locked away from home (`VehicleHome.cs`, `ModuleRows`), and fewer slots switch a module off. Page 3 names only loading and undo as ways round the lock.
6. **Stills 1 to 4 show no build and no word that all 24 are raiders.** With the game's own mix it is 8.

Holds up:
- Off and cold it draws nobody. Warm in 5 s, let go after 19.8 s. Nobody was drawn from further than 40.0 m. No machine stood inside the hull in either Play.
- Modules go in and out at home and are locked at 15.5 m, on all four vehicles.
- Every number in the sound table is the one in the file. The loudest moment is 0.33.

For the Lead:
- Machines cannot hurt a vehicle yet, so a hot engine has no price so far.
- What "home" is in the game is open.
- Nobody has listened to the sounds.
