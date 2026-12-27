# CORE-WORDS-1: the line over the bar names what the hold does

Branch `coder4/core-words`, cut from the play branch 108674581. Code and gate as run: **80c4246af**. Not merged anywhere.
Hold gate, seed 1, batch, run twice: **PASS, 147 ok, no red, both times.**

## Weak points first

1. **Nobody has seen it on a screen.** Batch runs only, no stills. The gate reads the text the HUD has drawn.
2. **The bench line does not name the left mouse while the crosshair is on the core.** The left mouse still sets the bench then. That click was not run.
3. **One line was changed that no check covers:** the clothes teaching lines ("F: make the warm clothes", "F lays it", "F at its end"). They stay away while F is the core's. Read from code, not run.
4. **The frame has no words of its own**, so nothing was wrong there and nothing was changed. The gate only checks that no wrong line shows. In this world the frame's keys are off, so he cannot meet it yet.
5. Seed 1 only.

## What he reads now, with the crosshair on the core

| What else is there | Before | Now |
|---|---|---|
| A new bench he is setting down | left mouse or F: set the bench here | the core: hold F to take it |
| The buried box, under snow | a buried box: hold F to dig it out | the core: hold F to take it |
| The buried box, clear of snow | the box: hold F to open it | the core: hold F to take it |
| A frozen soldier in the same aim | a frozen soldier: hold F to search | the core: hold F to take it |

- During the hold it reads "prying it loose...".
- If that hold was already used on something else, it reads "the core: let go of F, then hold it".
- The wording of these three lines was in the game already, and the text style is the same. No new text was written.
- The new HUD keeps the core's own line off, so with nothing else there the bar stays empty and only the prompt "F hold to take the core" shows. The core's line shows over the bar only beside a bench, the box or a soldier, together with that prompt.
- With the crosshair off the core, the old lines are back.
- The frozen soldier and the clothes lines were not named in the order. They had the same fault, so I mended them too.

Words only: what F and the left mouse do is unchanged.

## How it was checked

- **Drawn line, F up:** for the bench, the box under snow, the clear box and the soldier, only the core's line may show for 1 s.
- **Control:** each of these four is read again with the core's claim taken off. The old wrong line comes back, so the check can fail.
- **During holds:** while F is the core's, the gate looks for seven phrases that offer F for another thing, and none may show.
- **One line it does not look for:** after he sets the bench down, "the bench: carry 4 pieces of thin dead wood to it (F on it)" stands up to 6 s, also if he turns to the core. It is true of the bench, so it stays.
- **Forced by the gate:** noon, every place he stands, the ice taken off with no thaw, no patrol, warmth and health held. The bench, the snow over the box, the box's place, the soldier's place and the frame's keys are the gate's too. Each line of the output says what was forced.

| Output | Result |
|---|---|
| `holds_80c4246af_a.txt` | PASS, 147 ok |
| `holds_80c4246af_b.txt` | PASS, 147 ok |
| `holds_a5fd1e37f_gate_fault.txt` | PASS, 147 ok, but do not count it |

The third is my first run, with the same game code. My new check asked who owns F at a wrong moment, and that ended the core's claim early: the box dug after the take. It was the gate, not the game. The check now asks inside the game's frame, and a new part fails if the box is dug or opened by the hold that took the core.
