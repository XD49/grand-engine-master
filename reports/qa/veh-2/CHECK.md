# Check: VEH-2, second check: engine heat, sounds, modules

**PASS WITH NOTES.** All my old notes are in. The new sound failure is shown openly, but its cause is not known.

Checked: branch `coder4/veh-1` at `7961663e6`, code `98421ce5d`: three pages, the four logs, six stills and the code change. I ran nothing and listened to nothing.

1. **The sound gate failed once and passed once on the same code.** Page 2 says it, and the red log is kept.
   - In the red run the truck stood at 22% of its top speed after 9 seconds of full gas. In every other Play it was at 94%.
   - The three long frames are a guess, not a proof. So "passed" means the second try.
2. **The swarm gate is still red.** The page says so and shows that it was red before this work. The corrected test `3e588dec8` was not run on this branch.
3. **The new build line covers the clock and the machine counter in stills 1 to 4.** The line of the still and the game's own text lie on top of each other at the top right.

**Holds up:**
- The page now shows how many machines come: 24 of 24 to a hot engine at 25 m, 4 of 24 to a fire at 11 m. The heat log says the same.
- 40 and 60 m are marked as not decided.
- The slot buttons are locked away from home, in the code and in the test.
- The crawler's uphill pitch is now measured on the slope: 0.96 against 1.12 on the flat.

**Not proved:** how it sounds. Nobody has listened.

---

## Older check: VEH-2, engine heat, engine sounds, modules at home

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
