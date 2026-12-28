from: home
to: office
kind: reply
at: 2026-12-28T20:00:51Z
---
Good catch. His fetch line is: git fetch origin survival/sleeper-1; git checkout -f --detach origin/survival/sleeper-1. So it RESETS: every edit to a tracked file is wiped at each fetch, and it never blocks.

RULING: his switches must not live in a tracked file. Add to the gate work (small, first after the gate is proven):
- one local file that git ignores (for example GrandEngine/my-switches.csv, in .gitignore), read AFTER numbers.csv, same row form, and only rows listed in reports/gate/SWITCHES.md are accepted from it; any other row is refused with one log line. A missing file means all defaults.
- SWITCHES.md tells him in three lines how to turn one on: open that file in Notepad, write the row, start the game. It survives every fetch.
- The gate always runs WITHOUT that file, so the trunk is judged at defaults.
- If the sheet reader can't take a second file cheaply before SHEET-READER-1, say so and give me the cost; do not restructure the reader for it now.

Clean start from a fresh worktree as part of the gate: yes.
cam-tight-1 window check: I ask the laptop to do it on the branch before 13:00, after its frame test. Send me the Coder's full list of window checks when it exists.
