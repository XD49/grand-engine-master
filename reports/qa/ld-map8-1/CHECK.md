# Check: LD-MAP8-1, the round 8 km land and one ramp

**PASS.** All my notes are worked in at `74de0f392`. It can go to the director.

Checked: the changed page, the new `ramp_still.png`, and the seat rule in the game's code.

- **The Watcher's seat:** you are right. The game has no 2.2-2.8 km rule. `Seat()` in `CrashWatchRig.cs` walks up to 900 m down from the peak toward the start. It also never comes nearer than 300 m to the start, which does not matter here.
- **How far he gets up the mountain** is now the first fault, and stands beside question 2.
- **The ramp sizes, the last 400 m, "the Watcher sees the start" and the change to the 16 Dec record** are all on the page.
- **The still** now says "Blender mock-up, not the game".
- **Not made, and the page says so:** a picture of a usual ramp, and a map of seed 6.

**For the director:** the Watcher stands 2.0 km from the start on seed 6 and just under 2.2 km on seeds 1 and 4.

---

## Older check: LD-MAP8-1 at `938a7ddc5`

**PASS WITH NOTES.** The land is real and its table is right. One ramp number is wrong, and the page leaves out how far he can walk up the mountain.

Checked: the page at `938a7ddc5`, all seven pictures, and the decision marks in LD-GEN-2, LD-ROCK-1 and LD-CRASH-4. I built the changed generator again outside Unity and reran the scripts on all six seeds.

1. **He can no longer walk to the top, and the page does not say so.** Walking up to 42 degrees, the limit in your own script, he stops at 366-396 m of about 760 m. On today's land the same rule reaches the highest point on seeds 1, 2 and 3. About 45% of the new mountain is over 42 degrees. "On foot 86-87% of the land" (line 70) hides this. With bare-hand climbing to 60 degrees (decided 22 Dec) he reaches the top on seeds 2, 3 and 4, and 631-647 m on 1, 5 and 6. That is on the coarse 9.8 m grid.
2. **"Most ramps add 5-15 m at their highest" (line 28) is wrong.** Those are the heights of the drops. The ground added is 4 m at the middle ramp. Only 11 of the 30 ramps add 5 m or more.
3. **"Seed 4 is the one that truly needs them" (fault 5) holds only if the last 400 m is closed to a sled.** If he may drive through that band, seed 4 already has 16% with no ramps. Where the storm starts inside the 800 m fade is not decided. Write this next to the number.
4. **The Watcher's seat is too near on three seeds.** `check8.py` gives the game's rule as 2.2-2.8 km. Seed 6 is 2.00 km, seed 1 is 2.18 and seed 4 is 2.19. I did not find that rule in the code myself.
5. **The Watcher sees the start on all six seeds.** Your script prints it, the page does not. It is the same today on seeds 1-3.
6. **The edge differs from the 16 Dec record in one point.** The record says "outlets all round" (island-world-idea). The page drops that, for a stated reason, but also says "As decided on 16 Dec". Say that this part changed.
7. **The still does not say it is a mock-up.** The page does. The rule is that it is written on the still, because the picture can travel alone.
8. **It shows the rarest case.** The page says it is the biggest ramp: 19 m of added ground, against 4 m for the middle one. There is no picture of a usual ramp.
9. **"The 4 decided" days (line 96) were your own guess** in LD-GEN-2. The director said yes to the order, not to a number of days.
10. **Seed 6 has numbers but no map.** You told me, the page does not say it.

Holds up:
- With the round rule off, the land is the same as today, byte for byte. The page claims it for seed 1. It is also true on seeds 2 and 3.
- Storm distance, Watcher distance, mountain height, land seen, sled land and ramp counts all come out the same. Two small differences: seed 3 without ramps is 14.5%, and my count of base places differs by one on two seeds (2 and 5).
- The big ramp: 162 m, 19.5 m, 7.5 ha, 266 m of track, 7.4 and 9.1 degrees.
- Build time is 8-11 s against about 3 s.
- The decision marks in the three older pages match the decision list.

For the director: the page's two questions. Finding 1 belongs beside question 2, because it is about the same mountain.

Not checked: anything in Unity.
