# Check: NIGHT-FIX-1, first read of the code (Coder 3)

**NO VERDICT YET. The code does the three parts the director agreed to. Do not update the laptop folder before point 1 is read in the run logs.**

Checked at `354f311f3` (parts 1 and 2 `7a047272c`, part 3 `354f311f3`), 27 December, park read to add 551. I read the code change and what uses it. There is no page and no run log yet. I ran no Unity. The decision is in `first-night-fire-and-shelter` (27 Dec late).

**Faults and risks, by reading**

1. **The last gap reading now runs with him standing in the hull.** `GapsFinal` runs as the black lifts and lays snow plugs in gaps round the hull. Before, he stood 38.7 m away, and the logs I looked at say "0 cells more". Now he stands at the hull place itself. The code's own note above `GapsLateTick` warns of this: with him 3 m from the hull the same reading found 159 more cells on seed 3, and closing them ran on to 234. `GapsLateTick` skips the reading within 10 m. `GapsFinal` has no such guard. The risk is extra snow walls round him at the start. The log line "CW gaps: the last reading of this life" gives the count. It is needed on seeds 1, 2 and 3, at the first start and after a death.
2. **The world's night wind may not be put back after a death.** `ZoneWindBack` needs the night scene to be alive still. When the scene is loaded again, the night scene can be gone before the rig. Then the shared settings keep the zone's wind. The balance sheet writes 6 again at the next start, so play is right while the sheet is on. The sheet then keeps the low number as the one to put back at the end of Play. The order was not run.
3. **The bench help still goes by the old wake spot.** `ClothesTeach.Offer` looks for a place round `SpawnAt`, "where he woke". No fire burns there now, and it is about 39 m from him. The text still says "the bench by the fire".
4. **The wind goes by where HE is, not where the fire is.** Past 600 m from the crash, a fire he left at the hull also gets the 6 m/s wind. Within 400 m, every fire gets 2 m/s.

**What holds, by reading**

- Part 1: he is moved in the same step that lays the hull night, behind the black. The black waits for a burning fire within 8 m of him, and the hull fire is that fire now.
- If no hull spot is found, he wakes at the old place and F1 still burns.
- Part 2: the zone's wind is never above the world's. The sheet's check rows still read the world's 6 m/s.
- Part 3: at 6 m/s a fire with no shelter keeps 55% of its felt heat, before 38%. At 2 m/s it keeps 82%.
- An older last good numbers file is not refused for lacking the new row.

**Not proved**

- That he lives through the first night with a fire fed a few times, and that a fire never fed runs low.
- First black, and a death with a new start.
- How it looks in a window.

**For the Lead**

- The ruling says "the ONE start fire". The hull fire is his start fire now, but Coder 3 says eight other crash fires still burn in the open. Is that as meant?
- The axe lies about 39 m from where he now wakes. Coder 3 names this too.
