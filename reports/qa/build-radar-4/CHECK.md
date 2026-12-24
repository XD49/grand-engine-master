# Check: BUILD-RADAR-4 v2 (second look)

**PASS WITH NOTES.** All points of the first look are repaired. Note 1 is one more line for the coder.

Checked at `d2e0606d9` on main, against `origin/survival/sleeper-1` (`e8fe272f2`). Newest park note: add 192. Nothing was run in Unity.

1. **With a log in his arms he would still walk under the map.** The page warns that `LoopHaul` and the map must not switch `WalkerInput` back on for each other. That is not the whole clash. While he hauls, `WalkerInput` is already off, and `LoopHaul.Keys` moves him and turns the view itself every frame (`Loop/LoopHaul.cs:145`, `:150` to `:166`). So `LoopHaul` must also stop its own keys while the map is up. The page's checks do not try this case.
2. **For the Lead: the open fire on a windy night is a point for the director.** The page and picture 10 now show it: in 6 m/s of open wind neither fire has amber. The UI Designer's pick is to keep it so. He approved heat 1, but his pictures showed both fires glowing at night.

**Holds up:**
- **The hit:** `SwarmLife.Bites` and `SwarmBreaker.PlayerHits` count every bite and every charger hit. Health is not watched, so cold cannot knock the map away. His own blast is marked (mine).
- **The fire:** I ran the page's script. It gives 7.9 to 8.8 m at night in shelter, 9.9 m by day and nothing in the open, for the 12 kW fire. My own count was 8.2, 9.9 and nothing. The 40 kW wreck also has nothing in the open.
- The 89% shelter is on the page as the crash hull's value.
- `LoopHaul.cs:144` does what the page says: input off, mouse locked again in the same frame.
- The F3 key is named. Pictures 8 and 9 say on the still that unwalked ground stays dark.
- The approved pictures 2 to 5 are not touched.

**Not proved:** the camp's wind rule was read and worked out, not watched running.

## Older check

# Check: BUILD-RADAR-4, the build page of the full map

**SEND BACK.** The locked look is kept, but two code facts would build the wrong thing: a bite would not knock the map away, and the fire widths at night leave out the camp's wind rule.

Checked at `362a928db` on main, against `origin/survival/sleeper-1` (`e8fe272f2`), which holds the HUD branch the page read. Code paths below start at `GrandEngine/Assets/_Survival/`. Nothing was run in Unity.

## To repair

1. **`LoopGun.Hp` is not what a machine hits.** (page line 36)
   - A bite takes `ColdBody.Health` (`Swarm/SwarmLife.cs:392`). A charger does the same (`Swarm/SwarmBreaker.cs:323`).
   - `LoopGun.Hp` falls only by his own blast and by the gun playground's rushers (`Loop/GunPlay/LoopGun.cs:744`, `:995`).
   - Built as written, the third fairness rule fails, and so does the page's own check 2.
   - Cold takes the same `ColdBody.Health`, so a fall of that number alone cannot tell a bite from cold. The game does count hits apart: `Bites` (`SwarmLife.cs:71`) and `PlayerHits` (`SwarmBreaker.cs:51`).
2. **The page uses a wind rule that the crash world switches off.** (lines 118 to 125)
   - The page cuts the fire's heat by 3% for each m/s of wind. `Camp/WindShelter.cs:61` sets that to 0 and uses its own cut instead: heat x exp(-wind / 6.2) (`:84`).
   - It is on in the sleeper world by its default. The Loop scene holds `CampRig`, which adds it (`Camp/CampRig.cs:43`), and the settings file does not turn it off.
   - The crash logs agree. SYS-WRECK-2 section 7 reads +31 in calm air and +17 in 6 m/s, about half. The page's rule would keep 82%.
3. **So a night fire in the open has no amber at all.** Worked out by me with the camp's rule and the page's own air, wind and clothes:

   | 12 kW fire | The page | The camp's rule |
   |---|---|---|
   | Night, 6 m/s, no shelter | 7.7 m | **nothing**; beside the fire he feels about -12 |
   | Night, sheltered as in the picture (89% at the fire) | about 9 m | about 8.2 m |
   | Day | 9.9 m | 9.9 m |

   - 40 kW in the open at night also gives nothing.
   - The line "that is a fire of 1 or 3 kW" is therefore wrong. In the open it is every fire I tried: 3, 12 and 40 kW.
   - "He finds it because it is big enough by itself" holds only for a sheltered fire.
   - The code advice itself is right. `ReadingAt` already passes through the camp's rule, so the built map would tell the truth. The numbers and the words are wrong.
4. **"Partly sheltered" is almost fully sheltered.** The picture's fire has 89% shelter, the value of the crash hull. The page should say so, because the whole result depends on it.
5. **Setting `Move` to zero is not enough.** (line 35)
   - `WalkerInput.Update` writes `Move` again every frame, and turns the camera with the mouse in the same place. The page wants both still, and also wants `WalkerInput` left on. It does not say how.
   - Esc also frees the mouse there (`Core/WalkerInput.cs:22`). The page uses Esc to drop the map.

## Notes

6. **M is also a key of the F3 test mode** (`Hold/HoldRig.cs:578`). It is free as long as F3 is off.
7. **Pictures 8 and 9 are titled "The full map to build" and show height lines everywhere.** The page says unwalked ground stays dark. The stills do not say it.

## Holds up

- `WalkerInput.OnDisable` frees the mouse. `ReadingAt`, `Groups`, `IsAlive`, `SwarmBreaker.All`, `GazeState.Locked` and `LoopSound.Refused` exist as named.
- The warm edge, the caps and the +6 for clothes are the game's numbers. I ran the page's own rule and got its widths: 8.6 to 9.1 m at night, 9.9 m by day.
- The page follows the lock: circle G, heat 1, range only, no fire icon, no small radar, no pause, no walking.
- The line of dots is marked as an idea, not approved, on the page and on picture 7. It is not in pictures 8 and 9.
- The three changed places in BUILD-PACK-3 fit the lock. Its note on the thermal sign is right: heat 1 has no place for it, and only the director can bring it back.
- My own note of 2.7 m in the UI-RADAR-4 check came from the mock-up's older fire rule. It is replaced by the table above.

## For the Lead

- On a windy night the map does not show a fire that burns in the open. That follows from heat 1 and the camp's wind rule together. The approved pictures show both fires glowing at night, so the director has not seen this case.

## Not proved

- The camp's rule was read in the code and compared with Systems' log numbers. It was not watched running.
- My widths are for flat ground.
