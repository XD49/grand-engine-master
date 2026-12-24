# Check: BEAT-PLACE-1, placeholder things in the crash world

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
