# SYS-SHEET-RAID-1: the raid curve, empty tables

> **26 December:** the tables now hold Systems' stand-ins. See [RAID-CURVE-2](../raid-tables-1/RAID-CURVE-2.md) and [ATTENTION-1](../raid-tables-1/ATTENTION-1.md). The rules and the loader plan below still count. Where this page says the cells are empty, or that tests keep them empty, it describes the first version. The picture below is also the first version. The row for a tier 4 siege is gone, and a row for a running daughter foundry is new.

A new tab, **Raid curve**, stands in the [Balance sheet v1](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit). It holds the raid rules decided on 25 December. The cells are empty: every number is the director's.

![The tab Raid curve](RAID-CURVE_picture.png)

## Weak points first

1. **Nothing in the game can read these tables yet.** They are not in `numbers.csv`, so today's game is unchanged.
2. **Exploring cannot raise anything in today's code.** Wanted only counts once the Watcher has found him. See [question 1](#open-questions).
3. **One cell is not empty.** Exploring starts at level 1, because the director has said so. All other number cells are empty.
4. **The number of rows is only room, not a proposal.** There are eight level rows and six ring rows. How many of each is not decided.
5. **Eight choices are mine and not decided.** They are listed under [My own choices](#my-own-choices), and the ones that touch the tables are marked in the tab.
6. **The old fixed raid stays in the tab Raid.** It is what the game plays today. It can go only when the game reads the new tables.

## The four tables

| Table | One row for | What it sets |
|---|---|---|
| How much comes | A level | From how much wanted the level counts, machines in one wave, seconds between waves, most alive at once |
| What comes | A distance ring from the start | Where the ring starts, whether the small machine comes, how many small ones for each big one, how often the charger comes |
| Where each action starts | An action | Its start level, and how much wanted it adds for each minute or shot |
| Bosses | A tier | Nothing. It is a placeholder for the name, the biome and the page of each fight |

- **There is no last wave.** Waves come at the pace of his level until he escapes or dies.
- **The big one is already agreed:** one after every five small ones. The tab Enemies says the same as "one machine in every 6".
- **Staying or camping at home has a row without a number.** It never raises anything.
- **A running factory at home is marked OPEN.**

## My own choices

None of these is decided. The director can change each one.

1. The level follows today's wanted number, 0 to 100.
2. The level also sets the most alive at once.
3. "How big" means how many machines are in a wave. The decision says the level sets how many, how often and how big. I do not read it as bigger machines, because the place decides which machines come.
4. An action adds wanted for each minute or each shot.
5. The place where the raid was called decides the ring, by straight distance from the start.
6. The ring stays the same for the whole raid, also when he runs into another one.
7. A start level never lowers his wanted.
8. A sleeper no longer remembers how far its raid got.

## What each column replaces

Read on `survival/sleeper-1` at 16c32a84f. The clock is `Swarm/RaidClock.cs`.

| Column | Today | Where |
|---|---|---|
| Level: from this much wanted | Nothing. The raid goes by time only. Wanted (0 to 100) exists but does not change the waves | `Wanted` in `GazeRig.cs`, line 46 |
| Level: machines in one wave | A fixed list of nine: 2, 3, 5, 8, 10, 12, 13, 15, 16 | `machines`, line 13 |
| Level: seconds between waves | A fixed list of nine times, 0 to 108 s | `atS`, line 12 |
| Level: most alive at once | 40, the same for the whole raid | `maxAlive`, line 15 |
| No last wave | After wave 9 the clock runs on but sends nothing | `Wave >= Waves`, line 77 |
| Ring: starts this far from the start | Nothing. The place does not matter | New |
| Ring: small machine comes | Always. It is the only machine a wave can send | `SwarmWaves.Send`, line 102 |
| Ring: small ones for each big one | Nothing. The big one is not in the game | New |
| Ring: charger with every ... wave | Once, with wave 8 | `breakerWave`, lines 14 and 89 |
| Action: starts at level | Every find sets wanted to 60 | `wantedFound` in `WatchGazeSettings.cs`, line 26 |
| Action: adds this much wanted | Being seen well adds 0.4 a second, and a new lock adds 10. No action adds anything | `riseWell` and `lockAdds`, same file; the call `AddWanted` in `GazeRig.cs`, line 91, is there but nothing uses it |
| Bosses | Nothing | Not read |

**These stay as they are:** how wanted falls when he hides, the sides and group size of a wave, how far out it appears, the pause after a flash, and the 90 s until leftover machines leave.

## How the loader would read them

This is a plan for later, not an order to a coder.

1. **One name for each cell,** in the same five columns as today's file: name, value, unit, lowest, highest.

| Table | Names, with row 1 as the example |
|---|---|
| Level | `raid.level1_from_wanted`, `raid.level1_machines`, `raid.level1_every_s`, `raid.level1_most_alive` |
| Ring | `raid.ring1_from_m`, `raid.ring1_small`, `raid.ring1_small_per_big`, `raid.ring1_charger_every` |
| Action | `raise.explore_start_level`, `raise.explore_adds` |
| Boss | None |

2. **An empty row is not sent.** So the number of filled rows is the number of levels or rings.
3. **A half-filled row is a fault in the level table and the ring table only.** The sheet would then show it red, and the game would refuse the file. In the action table each cell stands alone: with no start level the find sets wanted to 60 as today, and with nothing to add the action adds nothing. So the exploring row is no fault as it is now.
4. **While the level table or the ring table is empty, the game keeps today's fixed raid.** So the tables can be filled in any order.
5. **The rows must rise.** Each level needs more wanted than the one above it. Each ring starts further out. Ring 1 starts at 0 m. **The number for level 1 must be above 0,** because at wanted 0 he is free. Between 0 and that number he is still on level 1.
6. **When a raid begins,** the game finds the ring from the straight distance between the start and the place of the raid. The ring stays the same for that raid.
7. **Before each wave,** the game looks at his wanted at that moment and takes the level it stands on. So hiding lowers the level again. That row gives the size of this wave and the wait until the next.
8. **When an action brings the raid,** wanted jumps to the number of the action's start level. If it is already higher, it stays. That number also sets the shortest escape: out of sight, wanted falls 2 a second today, so a number of 60 takes 30 s.
9. **The lowest and highest allowed values** come together with the numbers. I have set none.

**What has to change in the code besides reading:**
- A wave must be able to hold more than one kind of machine.
- Today each sleeper remembers how far its raid got (`been`, line 47). With one wanted number I would drop that memory (my choice 8). Then a second raid at the same sleeper starts at the action's start level, not where the first one stopped.
- Wanted must be able to count before he is found, if the answer to question 1 is yes.

## Open questions

None of them stops the tables. They are for the talk about the numbers.

1. **Can exploring bring machines before the Watcher has found him?** Today wanted counts only after the find. My pick: no. Exploring fills wanted unseen, so the Watcher finds him at a higher level. Machines still come only after a find.
2. **Does a running factory at home raise it?** Open since the rule was made. My pick: leave it out until there is a factory to try it with.
3. **Does shooting count while he defends himself in a raid?** The new rule says a lot of shooting raises it. My older page [SYS-WATCH-1](../sys-watch-1/SYS-WATCH-1.md) says defending himself is never punished. My pick: count only shots fired while no raid runs.

**For the Lead, no question:** the tab Tiers and DECISIONS.md ("Every tier repeats the loop") still say eight tiers. The four of 25 December is decided for the biomes only. So the boss table has four rows, one for each biome tier. How many sleeper tiers there are has not been said again; the four siege rows are only room.

## Checked, and not checked

- `numbers.csv` is unchanged, so the loader sees no difference.
- Two tests watch the spare copy. They fail if a number of ours gets into these tables, or if a name from them reaches the game's file.
- The Google Sheet and the spare copy match, except for six formulas that are written differently: Start here B31, and Fire D19 to D23.
- **Corrected after the Checker's notes:** my first rules let a raid at level 1 end at once, and they called the exploring row a fault.
- Nothing was run in the game. The right-hand side of the table above is from reading the code.
- One other note was corrected: the 6 cloth for warm clothes without the coat was agreed by the director on 25 December. I had written that it was not seen yet.
