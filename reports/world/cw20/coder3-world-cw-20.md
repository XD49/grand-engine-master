# WORLD-CW-20: searching the wreck and the frozen soldiers; embers catch fresh wood

Coder 3, 12-23. Branch `claude/coder3-crash-watcher-460f05`. Master switch still OFF. The laptop was not touched.
Bot facts: `reports/world/crash-watcher/` (`facts22_*` is the search; also `facts12drops_*`, `facts12worked_patrol_*`, `facts19*`, `facts20_*`, `facts21_*`).

## Gaps first

1. **The weight limit is not in this world yet.** It exists only in Coder 6's `e306d0b8e` (Playground). My search has a one-line hook for it, `CrashWatchSearch.PackTakes`. The bots tested the hook with a test rule of 150 kg, not with Coder 6's code.
2. **Found items do nothing yet, except the coat.** Tins, bars, injectors, matches, flare and blanket only enter the pack. Their effects are FOOD-1.
3. **He makes no search movement.** The crash world has the old body. The one call site for Coder 5 is ready: `FrozenDead.SearchMove`.
4. **The coat cannot be seen on him.** There is no art for it.
5. **One "on the fire" sentence can still be false.** Holding Q to set down the whole armful still uses the old 1.6 m. One piece at a time is now true.
6. **In every other world some frozen soldiers lie in the air.** On seed 1 it was 9 of 35, from 9 to 41 m up. The fault is in `Camp/FrozenDead.cs`. I corrected it only in the crash world; the real fix needs a grant.
7. **One exception was seen once and not explained:** `IndexOutOfRangeException` in `Core/GroundChunks.cs:214`, after a death far from camp. It was in the first search run. It did not come back in any later run. The file is shared, so I did not touch it.
8. **The found words say "cloth", the pack says "cloth scrap".** Same item.
9. **His feet still pass through flame on feeding trips:** 0.5, 4.0 and 3.3 s a night on seeds 1, 2 and 3. CW-19's files had 1.1, 2.2 and 2.6 s.
10. **Nobody has looked at the search on a screen.** Bots pressed the keys and read the state. Bots prove no bugs, not balance.

## 1. The search

- Hold F for 1.5 s within 2 m. Letting go early gives nothing. A searched place goes dark and is not offered again.
- The wreck has 8 places. The seed picks which crewman has the wreck's one injector.
- Of the frozen soldiers, 1 in 8 has an injector and 1 in 4 a ration bar, as well as the cloth.
- He carries 2 injectors at most. The third stays on the soldier.
- The coat goes on at once: +3 C. It does not add to the bench's clothes (+6, not +9). It is lost on death.
- A full pack loses nothing. What does not fit stays there, the game says so, and he can search again.
- Switch: `searchOn`. Off, the soldiers give only their cloth, as before. The numbers are live settings.

| Search gate | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Places in the wreck searched | 8 of 8 | 8 of 8 | 8 of 8 |
| Soldiers searched | 35 of 35 | 26 of 26 | 37 of 37 |
| Injectors, wreck + soldiers | 1 + 4 | 1 + 3 | 1 + 5 |
| Every item came out exactly once | pass | pass | pass |
| Second Play: clean, same contents | pass | pass | pass |
| Third Play: switch off | pass | pass | pass |

## 2. Late wood on a burnt-out fire (Checker's note 1)

CW-19's report should have said this. The two seeds had different causes.

- **Seed 2 was the rule.** No ember was left. A dead fire needs a flame. Now the game says: "the fire is out: the stick will not catch, it needs a flame".
- **Seed 3 was a fault.** 16 ember segments were left and the wood touched them, but the last ember died about 7 s later, before the wood caught.

The Lead's ruling: hot embers always catch. The change is in `Fire/WoodFire.cs`, so **it applies to every scene that uses the wood fire**.

| | Old | New |
|---|---|---|
| `emberHolds` | did not exist | on |
| An ember under fresh wood that touches it | could die first | stays alive until the wood takes |
| Fresh wood with 7 / 2 / 0.5 s of glow left | never caught | catches in 20.2 / 20.8 / 21.0 s |
| `sureCatchS` / `sureCatchEmberS` / `sureGapM` | 15 s / 30 s / 0.05 m | unchanged |

- Soaked wood, burnt wood, a full gale and buried embers do not hold the glow. So there is no free banking.
- A second old fault is fixed: when the last ember in the world went out, wood touching it went on warming from nothing.
- The gate now tests this. Embers left and no catch is a FAIL. No embers and no words is a FAIL.

| Second, later piece | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Ember segments left | 16 | 0 | 16 |
| Result | in flame after 8 s | did not catch, the game said why | in flame after 14 s |

## 3. The words when he sets wood down

They now match where the wood lands, for one piece at a time (hook `LandsOn` in `FireScene/WoodFireHold.cs`). Who should own these words: whoever owns `WoodFireHold.cs`, with the scene only answering "does it land on the fire?".

Tested at one crash fire on each seed: on the flames, beside the fire inside the old 1.6 m, on embers, on the last moment of the glow, on a dead fire. All 15 were true. The follow-up words on a dead fire came after 1.2 to 3.0 s.

## 4. Full gate on the final code

Compile: 0 errors. Exceptions: 0 in every run. Fire tests: 79 of 79. In an earlier run `CostOfABurningStand`, a speed test on forest code I did not change, missed its limit once (0.208 ms against 0.200).

| Check | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Set-downs that ended on the fire | 30 of 30, twice | 30 of 30 | 30 of 30 |
| Night with patrol, wood fed and caught | 5 of 5 | 5 of 5 | 5 of 5 |
| Lowest warmth / health that night (CW-19) | 93 / 100 (93 / 99) | 95 / 99 (95 / 99) | 94 / 99 (93 / 99) |
| Patrol, he shoots at once: length (CW-19) | 20.5 s (14.6) | 13.5 s (16.6) | 11.1 s (10.1) |
| ... lowest health | 100 | 100 | 100 |
| Fires end on their hour | pass | pass | pass |
| ... of these, put out by the hour rule | 3 fires | 4 fires | 1 fire |
| Old body, jump on Space | pass | pass | pass |

Patrol when he waits (seed 1 only): first bite at 40.5 s, as before. Lowest health 35; it was 43. All three were killed. One run each, and I changed no patrol number.

## 5. The rest of the Checker's notes

- The raid's reset between Plays is now on this branch. I merged `survival/siege-join` `14ab78a70`. It also brings the scrap names.
- The drop facts still carry the title "WORLD-CW-11". It is only a label; I left it.
- Space = jump and Left Ctrl = dodge are decided, not a gap.
