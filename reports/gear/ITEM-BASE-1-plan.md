# ITEM-BASE-1: the build plan (version 4: the Lead's rulings of 1 Jan and the new doubling rule are in)

Coder 6, 1 Jan 2027. No code before joint-17 and the Lead's yes. Built on the joint-17 tip (Coder 3's two tree lines in `LoopGun.cs` stay).
**Switch `gear.items`. OFF = the joint-17 play, line for line.** ON = the rifle and its magazine on the new base, at the approved numbers. ON needs `play.one_window` and Coder 5's `gear.worn_by_hand` ON too; without them it stays off and says so in the log.

## Weak points first
1. A mod can be put in a gun only by a test call in this build. The bench screen for mods has no design and no owner yet.
2. A row with numbers needs no code. A mod with a `does` word needs code once for that word.
3. Pistol, launcher and axe stay on the old code. Shotgun and long rifle need their own firing (pellets, bolt), so they are more than a row the first time.
4. The grid's ammo box keeps a count of magazines, not which kind. The office must change it before the hard magazine is in the world.
5. A save made ON and opened OFF keeps a plain rifle and plain magazines. Mods and bonuses are lost.
6. All of this stands on Coder 5's WORN-BY-HAND-1 (`survival/worn-by-hand-17`). If that is not in joint-17, the plan waits or grows.

## What the type holds
New folder `_Survival/Gear`, own assembly, needs only Core.
- **Tables, as in the spec:** `weapons.csv`, `magazines.csv`, `mods.csv`, `bonuses.csv` (empty). Mod slots, mod kinds and what a mod fits are cells, never code, so the director's answer changes only cells.
- **Magazine and loose mod:** a word in a pack stack, as the magazine is today. The row says what it does.
- **`Weapon`, the single thing:** item id (with the world's number), row, rarity, bonuses, mods by slot, loaded magazine kind, rounds left, wanted magazine kind, dropped for. It hangs on Coder 5's `GearThing`, the "thing that keeps its own state" which already lies in pack places, worn places, boxes and dropped bundles.
- **A weapon in the pack (the Lead's ruling b):** one slot, no stack. F puts it in the pack; he puts it in a weapon place himself. WORN-BY-HAND-1 already does this for the rifle, so it costs almost nothing extra: any weapon row may lie in `weapon_1` or `weapon_2`, not only the word "rifle".
- **`GearStats`:** (base + added) x (1 + increased) x each more, for any stat. Worked out when the weapon changes, not every shot. The damage roll is one call a round.
- **The harm row** stays at the target (`Harm.Take`). The gun does not apply it too.
- **Harm rows for the machine's parts**, added to `Tables/materials.csv` (bullet / blast / cut / crush): `machine_body` 1/1/1/1, `machine_core` 2/1/2/1, `machine_part` 1.5/2/2/2, `machine_plate` 0.35/1.5/0.2/1. They stand at the END, after `embers`, each with density 7800 (as metal), a source text and the heat cells empty, because `ThingTableTests` asks for that. Every row there today stays text for text, and nothing names the new rows until the enemy coder's switch is on.
- **What he has in his hands:** the pack's own gear places, one `WornGear` for each player (Coder 5's). I make no second list. No new statics.
- **Two data flags:** a reload loses the rounds left (1 = today); the magazine stack is 6, a cell in `things.csv`.

## What lands, in order (one commit each)
**First, alone, for the enemy coder (no switch, same play):**
1. `IHit.cs`: one more `Hit` that names the player and falls back to today's. `LoopGun` passes him at its three calls (Land, Blow, the shell). The four rows go to the end of `materials.csv`.
   - **Who doubles (two lines, same commit):** `IHit.cs` gets `bool OwnSums => false;`. In `LoopGun.Land` the doubling `(weak ? weakX : 1f)` becomes `(weak && !t.OwnSums ? weakX : 1f)`. The enemy coder's machines answer true when their switch is on. Every other target, and everything with it OFF, stays as today. Land is the only place that doubles: the shell and the blast do not.
   - **One effect with their switch ON:** a burst round's small blast takes its strength from the hit, so it is no longer doubled when the head is hit.
   - Their line numbers (684, 685, 741, 792) are those of `office/enemy-17`; I find them again on the joint-17 tip.
   - **There is a fourth call:** the axe of the crash world hits machines from `CrashWatchPatrol.cs` line 278, not through the gun. It names no kind of harm, so a core or a plate would take the axe as plain damage. It gets the player and "cut" in the same commit. All shares are 1 today, so nothing changes.

**Then, behind `gear.items`:**
2. Tables, type, formula, tests. No game file touched.
3. Magazine and rifle: the round at 14 (8 to 12, + 4), a reload takes one from the pack, the gun's own copy of the count goes. The axe's roll 50 to 62, cut, as a row too. `HasRifle` already follows the weapon place in Coder 5's work.
4. Save: the weapon's fields go through Coder 5's `ThingState`, so the pack, the worn places and the storage box keep them by one path. The item id is written as text there, because that form keeps numbers as floats and a long id would be rounded.
5. Co-op step 3: what is left after WORN-BY-HAND-1. Which thing is worn is per player there; the devices behind it (clothes, heater, rifle) are still one each in the code. Those move to the player, as agreed on PLAYERS-TYPE-1.

**With the enemy coder's steps:** my 1 lands before their 1 and 2. My 2 and 3 may land before or after them, since both are OFF. In the director's play set both switches go ON together, never theirs alone: with a round of 10, a small machine takes 12 body rounds.

## Files of others

| File | Owner | What |
|---|---|---|
| `Loop/GunPlay/LoopGun.cs` | this work; Coder 5 told | the player at three calls; rifle numbers, reload, damage |
| `Core/IHit.cs` | this work; Coder 4 told | one more `Hit`: which player (and item id), by default today's; and `OwnSums`, by default false |
| `Items/Harm.cs` | this work; office told | no code change expected |
| `Tables/materials.csv` | this work (Lead, 1 Jan) | the four machine rows added, old rows untouched |
| `CrashWatchMags.cs`, `CrashWatchPatrol.cs`, `CrashWatchSearch.cs` | Coder 3 | the axe's hit names player and "cut" (agreed); the pack-to-gun copy, the top-up of 6 |
| `Loop/Wear/*` (`ThingState.cs`, `WornGear.cs`), `Tables/wear.csv` | Coder 5 | the weapon on a `GearThing`, its save words, weapon rows in both weapon places |
| `things.csv`, `numbers.csv` | row owners | rows added only |
| `Camp/FrozenDead.cs`, `Loop/Heater.cs` | Coder 4, Coder 5 | step 5 |

Only called, never changed: `SwarmRig.cs`, `SwarmBreaker.cs`, `FirstRaid.cs`, `SwarmSheetRows.cs`.

**Not in this build:** recipes that use up a weapon, drops for one player, hard magazine and mods in the world, the bench screen, levels.

## Proof
- Landing 1: a target that answers `OwnSums` false is hit for 2x on the eye as today; one that answers true gets the plain hit, with the weak point still named.
- OFF: all tests and the three world gates equal to joint-17.
- OFF: a test that every old row of `materials.csv` is unchanged, text for text.
- ON with a test row at today's numbers: same hits, rounds, reload time and magazines left as OFF.
- ON with the real rows: a body round averages 14, 18, 22.5, 26.9, 34.9. Heavy rounds give 8 a second.
- Two restarts in a row leave nothing over. Save and load brings back every field.
- A weapon goes ground, pack, weapon place, box, pack, ground and keeps its id, mods, bonuses and rounds.
- A second player's magazines do not feed the first one's gun.

## Where I differ from the spec (all accepted by the Lead, 1 Jan)
1. The normal magazine keeps the id `magazine`.
2. The item id also carries the world's own number, because a character may move between worlds.
3. The holder is looked up from where the thing lies, not stored.
4. The four `rifle.*` rows in numbers.csv stay while OFF exists. When ON they are not read.
5. REPLACED later on 1 Jan: no ball is renamed. The target says whether it does its own sums (`OwnSums`), see landing 1.
6. The pack he plays with is the base, not `ItemsPack`.

## Open
- Coder 5's yes to the lines in `Loop/Wear`. I ask when I have read the joint-17 tip.
