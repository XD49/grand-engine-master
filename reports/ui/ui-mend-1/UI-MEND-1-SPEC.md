# UI-MEND-1: the exact words, key, colour and place for the ten rows

26 December 2026, UI Designer. For Coder 6, the Checker and the Lead.
Rows 1 to 7, 9, 15 and 16 of `reports/ui/ui-audit-1/UI-AUDIT-1.md`, as the Lead ruled. PROMPT-TAKE-1 is folded in (row 5). Nothing approved is changed.
Mended the same day after the Checker's eight notes (`reports/qa/ui-mend-1/CHECK.md`): rows 4, 5, 15, 16, the order, the loose lines that stay, and the list of files.

## Weak points first
- **All of it comes from reading the code** at 3c907c0f7. I ran nothing and I drew nothing.
- **Three mends break something if done alone.** They are marked **TRAP** in the table (rows 2, 15 and 16).
- **I correct my own audit in two places.** Row 4: the take line does say "Q let go" for 4 seconds, so the key was not wholly unsaid. Row 15: I wrote "search"; the word is now "hold to search", as the wreck finds have it.
- **"F make the warm clothes" is a stand-in.** The locked bench has F open the panel only. When BUILD-BENCH-3 is built, that word goes.
- **Two things go a little past the ten rows,** because the rows need them: the claim on F at the soldier (row 15), and the key words cut out of the loose lines of rows 4 and 16. The Lead allowed both on 26 December.

## The same for every plate
- One plate at a time. No key, no plate, at the wood he looks at and at the bench.
- Plate, letter, word and hold bar are the ones in `HudLook.asset`. No new part and no new size.
- Letter, word and hold bar are all **white (0.894, 0.918, 0.941)**, the colour the prompt word has now.
- "Place" is the point in the world handed to `PromptAt`. The plate stands 46 px to the right of it, as today. If the point is behind the camera, the plate keeps its own place beside the aim mark, as today.
- "Hold bar: none" means `HudState.None`. "Empty bar" means 0: it tells him that this is a hold.

## The table

| Row | When it shows | Key | Exact words | Place | Hold bar | Loose line and the rest |
|---|---|---|---|---|---|---|
| **1** Rifle | `patrol.RifleInReach()` | F | `take the rifle` | `RifleAt` + 0.2 m up | None | As built on `survival/hud-rifle-prompt` (82b3feb19). Take it as it is |
| **2** The word RIFLE | Never | - | - | - | - | The word is not drawn. The beam, its glow and its foot stay as they are. **TRAP:** `DropNameTick` stops at once when `dropName` is missing, and it also drives the beam's pulse and width. So hide the word only, or move that first check |
| **3** Left click with nothing near | Never | - | - | - | - | Remove the text `nothing to strike in reach` (`LoopRig.cs` 301). **Keep** the refusing sound on the same line |
| **4** Dragging a tree | `fire.Dragged != null`, and one of: the first 4 s after the take; 4 s after he presses F; the tree's middle within 5 m of a bench that is set and not built, while the clothes are not made | Q | `let go` | The end he holds: `Dragged.A` if `dragByA`, else `Dragged.B` | None | The take line loses its last part: `took the thin tree by one end: drag it, walk into the fire to push it in`. F while he drags: the refusing sound stays, the text `Q lets the tree go` goes, the plate comes back. `NothingThere("")` cannot be used for that: it says "nothing there to take" |
| **5** Wood he cannot take | Never without a key | - | - | - | - | In the wood branch of `WorldHud.Prompt()`: if `take` is false, no plate for that wood. **`take` must also ask the reach** (PROMPT-TAKE-1, see below). Go on to `Carried(s)` instead, so "Q set down" and "Q lay on the fire" can still show. While he drags, no F plate for a bundle or a stone either: a tap of F does not take them then. (F held 0.35 s does gather stones and sticks in reach, also while he drags. No plate says so, and I leave that as it is) |
| **6** Tree let go | Never | - | - | - | - | Remove the text `let the ... go` (`WoodFireHold.cs` 199). Nothing in its place |
| **7** Colour | Every plate: F, Q, C, LMB | - | - | - | - | `HudLook.asset`: `prompt key` and `prompt hold`, both `color` and `warn`: from (0.910, 0.541, 0.157) to **(0.89411765, 0.91764706, 0.9411765, 1)**. Four values. Nothing else amber is touched |
| **9** Stone | As today | F | `take stone` | As today | None | `ShownName("cobble")` gives `stone`, so the pack says it too. The id stays `cobble`. Four loose lines print the raw id (`LoopInventory.cs` 188, 206, 247, 267): use `ShownName(id)` there |
| **15** Frozen soldier | `FrozenDead.I.Aimed != null` and no wreck find aimed at | F | `hold to search`; while `SearchT > 0` `searching`. Not on the key itself: after a search that leaves something, F still held does nothing until he lets go | `Aimed.At` + 0.3 m up (`CraftAsk.VerbAt`) | Empty bar, then `SearchT / searchHoldS` | Remove both loose lines: `a frozen soldier: hold F to search` and `searching...`. What he found stays a loose line. The name "frozen soldier" goes **on purpose**: he sees the body, and the plate stays short. The wreck finds keep their names, they are not in this branch. **TRAP:** see below |
| **16a** Bench not built | F would lay something now (see below) | F | `lay the wood` | `TheBench.At` + 0.5 m up (`CraftAsk.VerbAt`) | None | The count stays as the loose line, without the key: `the bench: thin dead wood 3 / 8`, or `the bench: sticks 3 / 12`. It goes when BUILD-BENCH-3 draws the count |
| **16b** Bench built, cloth enough, clothes not made | F would use the bench now (see below) | F | `make the warm clothes` | The same | None | Remove `F: make the warm clothes`. The line `the bench is built: F on it makes the warm clothes` goes too: he sees and hears it, and the plate has the key. The other wording (`F on it shows what it can make next`) stays until BUILD-BENCH-3, because nothing else says that key |
| **16c** Felled tree for the bench | `CraftAsk` says it, F would take it now, by the same reach test as row 5 | F | `drag it to the bench` | The end nearest to him (`CraftAsk.VerbAt`) | None | While the plate shows: no loose line. Else `F at its end: drag the whole tree to the bench` becomes `take it by its end: the whole tree goes to the bench`. Near the bench, `Q lets it go: then the axe cuts it to length for the bench` becomes `the axe cuts it to length for the bench`, because the Q plate says the rest |

The numbers 3, 8 and 12 are examples. `let the ... go` stands for the tree's name.

## Row 5: F would take the wood now (PROMPT-TAKE-1)
Today the plate asks `CanTake` only. `Take()` then refuses on reach, so "F take thin tree" shows at 1.09 m, where F says no.
- Into the pack (`OneHand` and room): as today, no new test.
- **A piece that is dragged:** the end nearest the aim, or the other end, is within `takeReachM` (0.95 m) of him. If it burns, only its cold end counts (`WoodFireRig.cs` 374 to 380).
- **A heavy log for the arms** (`logReachKg`, 5 kg, or more): the point where the aim meets it is within `logReachM` (1.5 m) of him (384 to 389).
- Best as one test that both `Take()` and the plate ask, so they cannot differ again. The numbers are the scenes' own values; read them, do not copy them.
- Out of reach there is no plate. F there still gives its refusal: "walk to its end", "step up to it".

## The traps that need more words
**Row 15: F at the soldier is not claimed.**
- At a wreck find, `FClaimed` stops the pack from acting on F. At the soldier it does not.
- So after 0.35 s of holding F, `GatherAll` runs as well. It gathers wood near him, or it says "nothing under the crosshair".
- Today "searching..." covers that line. Without "searching..." he would read it.
- Mend: `FClaimed` is also true while `FrozenDead.I.Aimed != null`.
- The price: a tap on F there no longer takes a stick that lies beside him. It is the same at the wreck finds today.

**Row 16: `CraftAsk.Verb` is true more often than F acts.** The plate would then name a key that does something else, or nothing.
- It looks only at the angle to the bench. `TapF` also asks `BenchWins()`: wood nearer to the aim wins. Ask both.
- While he drags, F never reaches the bench. No bench plate then.
- It counts any wood in his hands. The bench refuses burning, burnt, short, thin and thick wood. Ask `BenchPiece(piece, out _)` for the piece `UseBench` would take.
- Where the bench takes sticks, F also takes them out of the pack. `CraftAsk` looks at his hands only. So the plate shows with a cold stick in his hand **or** a stick in the pack.
- With the list open, no bench plate.
- `TapF` asks the sledge before the bench. If `haul.TapF()` would act (the rope in his hand, or the sledge under his aim), no bench plate. It matters only once he has a sledge.

## Which plate wins
The first that is true:
1. Death: none.
2. The rifle (1).
3. The sleeper's core.
4. Building.
5. The ammo case. A press takes it at once, so it stands before the two holds.
6. A wreck find, then the frozen soldier (15).
7. Q let go (4).
8. The tree he strikes.
9. The bench (16a, 16b). Not while F would act on the sledge.
10. The bundle.
11. The stone.
12. The match.
13. The felled tree for the bench (16c).
14. The wood he looks at.
15. The wood in his arms.

New are 2, the soldier in 6, 7, 9 and 13. The ammo case moves up one place, above the wreck finds. The rest keeps today's order.
The sledge has no plate today, and I add none.

## Loose lines that stay and are not refusals
The Lead ruled that the loose line is for refusals only. The lines in this table are exceptions. **The Lead allowed them on 26 December**, each until the date in the table.

| Line | Why I would keep it | Until |
|---|---|---|
| `took the thin tree by one end: drag it, walk into the fire to push it in` | Nothing else says that a whole tree can be fed to the fire | After his first play |
| `the bench: thin dead wood 3 / 8` when he looks at the bench, and `the bench: 4 / 8` or `the bench: 4 / 12 sticks` each time he lays wood (`LoopCraft.cs`) | Nothing else shows the count | BUILD-BENCH-3 |
| `the axe cuts it to length for the bench` and `this dead tree fits the bench: cut it to length with the axe` | Nothing else says what to do with the tree there | After his first play |
| `take it by its end: the whole tree goes to the bench`, `the bench is built: F on it shows what it can make next` | The only words for that step | BUILD-BENCH-3 |

## Files the rows touch
More than the HUD. **The Lead allowed this list on 26 December.**

| File | Rows |
|---|---|
| `Hud/World/WorldHud.cs` | 1, 4, 5, 15, 16 |
| `Hud/Resources/HudLook.asset` | 7 |
| `CrashWatch/CrashWatchMags.cs` | 2 |
| `Loop/LoopRig.cs` | 3 |
| `FireScene/WoodFireRig.cs` | 4 (take line; `dragByA` is private, the HUD needs the held end), 5 (reach) |
| `FireScene/WoodFireHold.cs` | 6 |
| `Loop/LoopInventory.cs` | 4 (F while he drags), 9, 15 (if the claim is made there), 16 (`BenchWins()` is private) |
| `Camp/FrozenDead.cs` | 15 |
| `CrashWatch/ClothesTeach.cs` | 16 |
| `Loop/LoopCraft.cs` | 16b (the line when the bench is done) |

What the private parts should be called is Coder 6's choice.

## Not in this branch
- **Row 8, the state words.** "take stick, dry" stays until the director answers.
- **Rows 10 and 11.** After his first play.
- **The other loose lines** in my audit's list of coming lines. The Lead ruled that only refusals stay, but those lines are not among the ten rows. They need a second pass.
- **Building with no key** ("wood wall: ..." and the reason) **and "too strong for bare hands".** These plates have no key either, but they are the only place that says why it does not work. They stay.
- **F at a built bench without enough cloth.** It opens the old list, and no plate says so. That belongs to BUILD-BENCH-3.

## What I will check on the stills
One still for each, with the new HUD on and no test text:
1. The rifle in reach: plate, no word, the beam still there. A second still shortly after, to see that the beam still pulses.
2. The first seconds of a drag, and one later with a stick under the aim: no plate.
3. F pressed while dragging.
4. A stone.
5. The soldier before the hold, and in the middle of it. Read the loose line too: it must be empty.
6. The bench with good wood in his hands, with wood it refuses, and built with enough cloth.
7. The felled tree at its end, and at its middle. A thin tree about 1.1 m from its end: no plate.
8. The ammo case with a soldier or a wreck find also in reach: the case first.
9. A click with nothing near, and a tree just let go: no line.
