# Check: ONE-WORLD-1 step a, the build the combined world is merged onto

**PASS WITH NOTES.** The black screen's source is found and cured. One of the three nights does not prove what the page says.

Checked at `64170fd93` (`survival/sleeper-1`), 25 Dec 2026, against `70c76666c`.

1. **The "fire alone" night is not a test of a fire.** In `night/night_nobank_open.txt` the fire burns at 9.0 kW and the file puts him 1.3 m from it. Yet "fire heat" is +0.0 on every line up to his death at 22:05. In the hull the same fire gives +33.0. On 22 Dec the same open test on seed 1 gave about +32 (`facts11open_seed1.txt`), and he lived until 02:14.
   - The heat rule uses only the distance along the ground (`WoodFire.cs`, `PoolFeltC`). A 9 kW fire warms out to about 4.6 m. So he was not beside that fire, or the game did not count it.
   - I could not find which without Unity. If it is the game, a burning fire gave no warmth, and that must be known before the merge.
   - `night_bank_off_open.txt` has the same fault.
2. **Weak point 4 draws the wrong lesson from it.** It says hull alone and fire alone die within one minute of each other, and calls that the rule of 12-20. The rule is that either one alone freezes before morning (`first-night-fire-and-shelter`). The 22 Dec runs show that for the fire. These runs do not.
3. **The rock gate measured 73 rocks, but the world now keeps 70.** `gates_one_world_1a.txt` line 134 counts at the lay, before the late look takes three away. So cw28 passed on rocks that are then removed.
4. **Rocks can vanish up to 15 s after the start.** The page says the group goes. It does not say whether he can see it happen.
5. **"Nothing in the game moved" is about the first night only.** The push does change the game: the crash world keeps its first start place, his hull place must be walkable, and three rocks go. The page lists all three, in other places.
6. **The weak hull night has no file.** Its numbers stand only on the page, which says so.

Holds up:
- The NaN: 20,606 of 88,733 rays, 363 of 400 asks, 6 of 696,972 plain places, as the page says. The new test is red on the old rule and green on the new one.
- Hull with a fed fire: alive at 07:12, lowest warmth 85, health 100, 5 trips, never stuck.
- Hull alone: dead at 22:06.
- cw31: 70 rocks for 70 after a new start, and the wake spot moved 0.00 m.
- cw22, 24, 25, 26, 28 and 29 read PASS. The three reds are named on the page.
- Outside Coder 3's folders only `ColdBody.cs`, `SnowRig.cs` and one new test changed, as listed.

For the Lead:
- Should the "fire alone" night be explained before the HUD merge? My pick: yes. It is one short run.
- What should a restart (Alt+R) do in the sleeper world? Today it only sets the clock back.

Not proved: any seed but 1, plain Play by hand, and notes 5 and 7 of SLEEPER-FIX-1, which are still owed.
