# The old bench list's four things in the one window (WINDOW-ROWS-1)

Office Coder, 31 Dec. Branch `office/window-rows-1`. It starts from the trunk bdcf8c8df and carries only the hauler row (`office/hauler-row-1` 178577cf2). No build-1, less-wood, PLACE-4 or box rules.

## What is in

- **Four rows in `Tables/recipes.csv`: snowshoes, heater, shovel and plate.**
  - Each row's `maker` is its own `BenchMakes` row, so the window runs the same code the old list ran (`Made()`, `Done()`, `Blocked()`). Nothing is written twice.
  - Each row is listed only while its own switch shows it (`gear.snowshoes`, `gear.heater`, `gear.shovel`). The plate shows with the shovel or the heater.
  - Station: `bench`. Make time in the window: 3 s, the same stand-in every row has.
- **Cost test** (`MakeBookTests.TheOldListsRowsTakeWhatTheOldListTakes`). Every row's parts equal the numbers the old list takes from `numbers.csv`: `shoes.cost_*`, `shovel.cost_*`, `plate.cost_metal` and `heater.cost_*`. The head light's parts are checked too.
- **With `play.one_window` on:**

  | Where | What happens now |
  |---|---|
  | F on the crash bench | Opens the window (the click already did) |
  | F on the built loop bench | Opens the window. The loop bench now counts as a `bench` station, so its rows are in reach. |
  | F-makes-clothes (FrozenDead's `BenchHook`) | Off. The clothes are the window's row. |
  | The build key with no hammer | Makes nothing. It says: "the hammer: make it in the pack window (I, or F at a bench)". |
  | The old pack's AXE and BENCH buttons | Not drawn, and they make nothing. Each says its line. |
  | The old logs+reeds sledge | See "Known gap" below |

- **With `play.one_window` off:** everything is as before.

## Known gap: the old sledge

The old sledge has no row. It takes logs lying by the bench plus reeds, and those numbers live in the loop's settings asset, not in the sheet. So a row could not state its cost (answer 2).

With `forest.rows` on, the hauler row is the sledge. With `forest.rows` off and the sledge ready, F on the loop bench still shows the old list with the sledge, so it can always be made.

## Lacks list (what the one window does not do yet)

| Thing | State |
|---|---|
| The storage box | **Not** a recipe: a hammer piece. Its plate is made in the window, then the hammer sets the box down, as today. |
| The hearth | **Not** a recipe: a hammer piece |
| The embers tin | **Not** made anywhere. Nothing to add. |
| Building with the hammer from the window | **Not** there. The window makes the hammer; building stays the hammer's own menu. |
| A storage box's things shown in the window | **Not** there |
| The window's own drawn look | **Half**: working panes, stand-in drawing |
| Weapon keys and the work/fight modes | **There** (PACK-WINDOW-1, `LoopModes`) |
| The red flash when hit | **Not** there |

## Proposal for after joint-16: one place for a cost

Today each of the four costs lives twice:

- in `numbers.csv` (`shovel.cost_stick` and the rest), which the old list reads;
- in the row's `parts` cell.

The new test keeps the two equal, but a tuner still has to change both. The proposal:

1. **The row's `parts` cell is the one source.**
2. `BenchMakes.Row.Parts` is read from the joined recipe row: `MakeBook.RecipeOf(id).Parts`.
3. The `*.cost_*` rows leave `numbers.csv` in the same change. The sheet-rows step will name any reader that is left.
4. The test then checks only that every `BenchMakes` row has a recipe row.

The joined row is the rule FOREST-ROWS-1 already agreed. This is about 15 lines in `Core/BenchMakes.cs` (home's file) and one line per cost class.
