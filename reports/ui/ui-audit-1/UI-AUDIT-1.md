# UI-AUDIT-1: every text and mark on screen in the combined world

26 December 2026, UI Designer. For the Lead, the Checker and Coder 3. No redesign, no new pictures.
Mended the same day after the Checker's five notes (`reports/qa/ui-audit-1/CHECK.md`): rows 2, 3 and 10, new rows 15 and 16, and the list of coming lines.

## Weak points first
- **The stills are not on main.** The office's are on `office/retest-5` (42a0f4ac0). Coder 3's are on `survival/sleeper-1` (3c907c0f7). I read them there.
- **Coder 3's stills cannot judge the HUD.** Not one shows the new HUD. They show the old text HUD, a test caption, or nothing. Only the office's stills carry the new HUD.
- **I did not open all 591 of Coder 3's stills.** I looked at one still for each of the 207 names, first seed only, most of them small. A mark that appears on another seed only would be missed.
- The office's 136 stills I looked at all, small; the marks in the table I enlarged.
- **The causes come from reading the code** at 3c907c0f7. I ran nothing. The office's stills are from two older builds (fbb1c412a and 3427b01ba).
- **The order says "stamina line beside him". That is replaced.** The director chose the glass by his hands on 24 December. I judged by the glass.

## Result
- **Debug text on the new HUD: none found** in the office's stills. The debug text is in Coder 3's test stills only.
- **Placement: nothing is in the wrong place.** Ring, signs, bars, item bar and gun block stand where they were approved. No information is drawn on his body.
- **Faults to mend: 11**, rows 1 to 9, 15 and 16. Row 1 is half mended already. Rows 15 and 16 come from the code; no still shows them.

## The table
Kinds: **a** debug or test text, **b** not in the approved HUD, **c** against the approved layout, **d** a prompt missing where a key acts.
`3427/` = `reports/office/retest-5/3427b01ba/`. `cw/` = `reports/world/crash-watcher/`.

| # | Kind | Still | What | Where on screen | What it should be |
|---|---|---|---|---|---|
| 1 | d | `3427/` seed1 07, 08; seed2 07, 08; seed3 06, 07 | No prompt at the rifle, though F takes it | Beside the rifle | "F take the rifle". Built on `survival/hud-rifle-prompt` (82b3feb19), **not merged** into sleeper-1 yet |
| 2 | b | Same stills, and every still with the beam near | The word RIFLE: teal, a plain system font, tilted with the camera | Floating in the world, beside the rifle | The approved drop card (UI-DROP-1): the name on a steel plate within about 12 m, with F on that name. The plate is not built. **Until then a stand-in:** the word and the prompt must not both show, as they do in the fix's own still. My pick: the prompt stays, because it names the key. The Lead's call |
| 3 | b | `3427/` seed1, 2, 3: 01 and 02 | "nothing to strike in reach" | Loose line over the item bar | No text. The refusing sound already plays with it. Any left click with nothing near brings it, so **his first click into the window will too**. Only until the rifle is in his hands; then the gun owns the left button |
| 4 | d | `3427/` seed1 10 to 12, seed2 10 to 12 | He drags a tree and nothing says how to let go. Q does it | Nothing there | "Q let go", in the prompt plate, for the first seconds. That is how it works for wood in his arms already |
| 5 | b | `3427/` seed2 10, 11 ("stick, dry"), 12 ("kindling, dry") | A prompt plate with no key, while he drags | Beside the thing he looks at | No plate. A plate is for a key that acts |
| 6 | b | `3427/` seed1 13, seed2 13 | "let the thin tree go" | Loose line over the item bar | No text. He sees the tree fall |
| 7 | b | `3427/` seed1 09, seed2 09 and 13, seed3 08; `seed3/s3_full/` 20, 21 | The key letter F is amber. In the code the hold bar is amber too | In the prompt plate | White, both. Amber means heat only, and the approved file has them white |
| 8 | b | `3427/` seed1 09, seed2 09 and 13, seed3 08 | State words: "take stick, burning", "take stick, dry" | In the prompt plate | "take stick" and "take burning stick". Say "wet" only when it is wet. **This one is my pick, not a locked rule** |
| 9 | b | `seed3/s3_full/` 20, 21 | "take cobble" | In the prompt plate | "take stone". The pack's own recipe says "stone" |
| 10 | b | All stills with the beam | The rifle's beam is teal | From the rifle up to the top edge | White. Gear takes its grade's colour, and white is Normal (UI-DROP-1, approved); teal is for ammo and materials. The Lead told me in a message that this is a Coder job for after his first play. That is written nowhere in the repo |
| 11 | b | `outside/s1_full_first_play_black` | "Starting ..." in a plain system font | Middle of a black screen | The HUD's font. Small, can wait |
| 12 | a | `outside/s1_full_first_play_nocam` | "Display 1 No cameras rendering" | Middle of the game window | Nothing. It is Unity's own text, seen in one picture, 0.31 s at most. He will only see it if he plays in the editor |
| 13 | a | `cw/`: fix1, gaps, gaze 2 to 6, hull, rifle 1 and 1b, rock at noon, sleeper 3 and 4, sound, walk 3 and 4 | "FORCED: ..." in amber | Top left | Nothing in a play. It is the tests' own stamp: it is in the tests' editor files only, so **he cannot meet it** |
| 14 | b | `cw/`: the seedN stills, cw2 and the other older groups, oldnose, hull, walk 3 and 4, way | The old text HUD: "feels like", wind, "fire +31°", "wind chill", the clock, the block of key help | Top middle, top right, bottom left | Gone, and it is gone in the office's newer stills. **Retake these stills or mark them old** |
| 15 | d | No still (code: `FrozenDead.cs` 123) | The frozen soldier: "a frozen soldier: hold F to search" and "searching..." show only as the loose line | Loose line over the item bar | "F search" in the prompt plate with the hold bar, at the soldier, as the wreck finds have it |
| 16 | d | No still (code: `ClothesTeach.cs` 172 to 200) | The bench and the warm clothes: "the bench: sticks 3 / 8, F lays it", "F: make the warm clothes", "F at its end: drag the whole tree to the bench" show only as the loose line | Loose line over the item bar | "F lay the wood", "F make the warm clothes", "F drag it to the bench" in the prompt plate |

Rows 15 and 16: the game already works out the key, the word, the place and the hold for the plate (`CraftAsk`), but the HUD does not read them yet. The bench's count stands in BUILD-BENCH-3. The 3 / 8 is an example.

Looked at and not a fault:
- The red flame sign left of the ring (`seed2/s2_full/` 08, 09, 26, 27). He is burning; bad signs stand left.
- The aim cross with the gun in his hands. It is in the approved file.
- The gun block goes away while he drags. The rifle is on his back then.
- The yellow shape low on the left in `3427/` seed2 13. It looks like the cut end of the tree, not a mark.

## Lines that will come, though no still shows them
Read in the code. They use the same loose line as rows 3 and 6, for 2.5 to 4 seconds.
- Taking the rifle: "took the rifle: 45 rounds in it, 1 magazine into the pack". The approved place for this is the small pick-up list at the right edge.
- Trees: "dead tree: 3 / 7" at every strike, "closer: the dead tree is 2.1 m away (reach 1.5 m)", "too strong for bare hands", "too tired to strike", "the dead tree cracks and falls whole: take it by one end (F) and drag it home". The second shows two raw measures.
- Clothes: "enough cloth for warm clothes: the bench by the fire needs ...", "this dead tree fits the bench: cut it to length with the axe", "Q lets it go: then the axe cuts it to length for the bench", and the lines of row 16.
- The ammo box: "from the box: a rifle magazine (2 in the pack); it has 3 left", "no room in the pack", "the ammo box is empty".
- The numbers in these lines are examples. The list is what I and the Checker found, not a proof that there is no other.
- Hurt by his own blast: "your own blast: -12 (88 left)", and at zero "knocked down by ... (the playground does not end the run)". **This is test text.** It only comes if he has a gun with a blast.
- I find no approved drawing of a loose line over the item bar at all. **For the Lead:** keep it for refusals he cannot see or hear (pack full, no matches, too tired), and drop it for the rest. That is my pick. **Not before rows 15 and 16 have their plates:** today the line holds the only words for those keys.

## Not seen in any still of the two folders
So nothing here is judged on the new HUD:
- The stamina glass. In the code it shows only when stamina is not full.
- The raid with the Watcher's halo, the sleeper with "hold to take the core", the bench, the open pack, the map, climbing, reloading, the injector, death.
- The heater on his body.
- Coder 6's older stills (`reports/hud1/sleeper/`) do show the halo, the raid and the pack. They show one more thing to decide: **when the cold hurts, the frost covers the HUD** and life and warmth can hardly be read.

## What to mend, in this order
I would do all of it before his first play. The Checker notes that rows 4 to 9 are not among the mends ordered for that build, so how far to go is the Lead's call.
1. Merge the rifle prompt, and show only one of the prompt and the word RIFLE (rows 1, 2).
2. "Q let go" while he drags, and no plate without a key (rows 4, 5).
3. The prompt plates for the frozen soldier and the bench (rows 15, 16).
4. Then the two loose lines (rows 3, 6).
5. White key letter and hold bar (row 7).
6. The words in the prompt (rows 8, 9).
7. Then one set of stills with the new HUD on: stamina, raid, sleeper, bench, pack, death. I check those the same way.
