# Check: BEAT-PLACE-1, with the second places file

**PASS WITH NOTES.** The right list is in now, and the gate passed on seeds 1 to 3. One thing must be settled before it meets the new sleeper list: on seed 2 four things stand in a raid ground.

Checked at `985394185` on `survival/beat-place-1`. I compared the files, read the gate lines, opened the three new pictures and measured the things against LD-SLEEPER-LIST-4. I did not run it.

1. **Seed 2: four things stand within 70 m of the new sleeper place 3.** They are K10 (40 m), K15 (52 m), K16 (59 m) and K08 (69 m), round scene (-92, 445). The things were placed before list 4 moved the sleepers. Seeds 1 and 3 are clear. All three seeds are also clear for 80 m round the new crash places. This is the Level Designer's to repair, in the file. LIST-5 will move sleepers again, so it should be measured after that.
2. **On the real walk he had nothing in front of him for 504 seconds in one stretch.** The whole walk took 948 seconds, and he met 2 different things. The page says this.
3. **One number of the gate is not on the page.** A thing was within 100 m and inside the screen for 16 seconds, 2% of the walk. The page gives only the 30% for the front half.
4. **The land is torn in `beat_1_day_nearest.png`.** In front of the thing there is a step with grey streaks and a flat brown wall. The page does not name it. The cause is not known. It may be land that was still loading.
5. **The night light can still not be seen** in `beat_2_night_tall_light.png`. The gate's line says that the light is on.
6. **The east of seed 2 is not measured by the gate.** Coder 5 says so. My own count there is 0% at 90° and 120°.
7. The gate still prints the old "42 to 44%" of the Level Designer.

Holds up: the places file is the same file as LD-BEAT-PLACE-2 on `main`. 155, 137 and 121 things, none hanging, none in water, none in the hull. The count by sum gives 47%, 34% and a mean of 57%, as I counted.

Not proved: the raid ground in the game, whether land or fog hides a thing, and seeds 2 and 3 on foot.

---

## Older check


**SEND BACK.** It loads the Level Designer's old list. The new one has been on `main` since `aa7b31f62`.

Checked at `d04a3b6ad` on `survival/beat-place-1`. I compared the files, read the loader and the gate, recounted the straight walks and opened the three pictures. I did not run it.

1. **Wrong list.** `Beat/Resources/Beat/beat_places.json` is byte for byte the file of LD-BEAT-PLACE-1. LD-BEAT-PLACE-2 says it stands "in place of LD-BEAT-PLACE-1". The report does not name which list it uses.

   | Things | Seed 1 | Seed 2 | Seed 3 |
   |---|---|---|---|
   | In the build | 110 | 51 | 71 |
   | New list | 155 | 137 | 121 |

   The file to take: `reports/level/ld-beat-place-2/beat_places_game_seeds1-3.json`.
2. **The "empty east" is partly the old list.** I counted the same 12 straight walks of 600 m, by distance and front half only. The old list gives the report's numbers again.

   | Seed 1, in front within 100 m | 90° | 120° | Mean of 12 |
   |---|---|---|---|
   | Old list | 18% | 15% | 45% |
   | New list | 47% | 34% | 57% |

   On seed 2 the new list is still empty that way: 0% at 90° and 0% at 120°. The Level Designer names that corner as too steep.
3. **All results by seed must be run again with the new list:** ground, water, hull, solid, the walk and the frame cost. The gate's line "the Level Designer counted 42 to 44%" is also old. The new page has 43 to 48% on walks of 600 m.
4. **The walk does not measure what he will meet.** The bot was blocked 47 times and set on by the gate for 188 of its 600 m. It took 956 seconds. What blocks him is not known (gap 4). The 3% must not be quoted as the game's number.
5. **The raid ground is not checked.** Named (gap 1). It must run after the merge with `survival/sleeper-1`.
6. **The tall kinds do not work as night marks.** In `beat_2_night_tall_light.png` the thing is a faint shadow at 45 m, and no light can be seen. Named (gap 6). The new list does not count on the glow.
7. **No gate result is in the commit.** "29 lines ok" can only be read in the report.

Holds up: Art's 20 shapes and `kinds.json` are the same files as on `main`, each kind has its own colour, no loot and no prompt, and one switch takes everything away.

Not proved: whether land or fog hides a thing within 100 m. The director's question "in sight all round or in front" is still open.
