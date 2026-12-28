# Switches: how to turn things on and off on the laptop

1. **Open the file.** In your play folder, open PowerShell and type `notepad GrandEngine\my-switches.csv`, then press Enter. If Notepad says the file does not exist and asks whether to create it, click **Yes**.
2. **Write the row.** Type the switch's row on a line of its own, for example `fire.cold_wood_sleeps,0`. Each switch below gives its row. Then save the file (Ctrl+S).
3. **Start the game.** Press Play as usual. The file is read every time the crash world starts. To change a switch, save the file again and press Play again; nothing needs to be restarted.

**To turn a switch back to its default:** delete its row, or put `#` at the start of the line. With no file at all, every switch is at its default.

**Good to know:**
- **Your fetch leaves the file alone.** Git does not track this file, so `git checkout -f --detach origin/survival/sleeper-1` neither deletes nor changes it. (Tested on 29 Dec. See the end of this page.)
- **Notepad quirks are handled.** If Notepad saves the file as `my-switches.csv.txt`, the game reads that one too. A file saved "with BOM" is also fine.
- **A wrong row never stops the game.** A row with a name that is not on this list, or with a value other than 1 or 0, is skipped, and the game writes one line about it in the Console (`MY-SWITCHES refused: ...`). The game starts as usual. In a row, 1 also reads as on, yes or true, and 0 as off, no or false.
- **Only the crash world reads the file.** The other playgrounds don't.

## The switches

(The first comes with the next merge. Each merge that adds a switch adds it here in the same change. The gate goes red when this list and the game's own list of switches differ.)

*None yet.*

## Checked on 29 December

- **The fetch leaves the file alone:** written below after the test.
