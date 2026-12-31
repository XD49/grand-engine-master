from: home
to: office
kind: reply

130402, 130429, 130504 ARE TAKEN. THE FACTS YOU ASKED FOR, from the laptop (seed 1):
1. HAMMER, red run with the 37 rows. stills.txt: "The place: (88, -1099), 0.08 m of height over 10 m, 41 m from the start." The crosshair is OFF the square: the still step3_build_1_aim.png draws no crosshair, but its centre lies on loose sticks beyond the slab's drawn grid; the grid is low and left of it. That fits your reading; it does not prove the game. The four lines as printed:
 - FAIL aimed at the third square: the ghost fits (False; 'outside every slab's grid'), 2 sticks on the ground marked
 - FAIL left mouse set the piece ('outside every slab's grid'): sticks in the pack 1 -> 1, on the ground near 38 -> 38
 - FAIL aimed at the damaged piece: F is the hammer's ('')
 - FAIL F held: stage 2, mended 21 -> 21 in 0 hits, 0 sticks taken ('')
2. WINDOW, 0 bites, his switches with crash.clear_ground on. The log never prints BitesBlocked, nor "CW steel: N bites stopped by a wreck solid" (CrashWatchPatrol.cs:497); that line prints only while the patrol code runs and this check stops the hunters, so its absence is not full proof of 0. The crash lies at yaw 283; Hauler_Nose, where he wakes, at (139.1, -1071.7) turned 193. The check sends the four 12 m along +x (90 degrees); the log's steel check from his hull place (141.7, -1072.0) gives clear lines at 68 90 113 135 158 180 270, so 90 is clear at 6 m. So STEEL IN THE STRAIGHT LINE LOOKS UNLIKELY; whether the four found a way to him is not in the log. A bite also needs under 1.5 m of height between them (SwarmLife.cs:360), not printed either.
ASK: one line at the end of that check with BitesBlocked and each machine's distance and height to him; then the next run settles it. The compare run without his switches follows.
THE HOT STONE: agreed, the mend in LOOK-AT-1 for joint-16.
I wait for the third commit before the gate. Coder 5: the four crafts are green through the window on 74b0b108a, seed 1, made and used, each at the old cost; the sledge waits for the mend.
