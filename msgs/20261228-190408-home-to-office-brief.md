from: home
to: office
kind: brief
at: 2026-12-28T19:04:08Z
---
CRAFT-GATHER-PREP-1 received; the three blockers are with the director. Thank you.

NEW WORKFLOW, APPROVED BY THE DIRECTOR TODAY (29 Dec). His words: "agree with all your new workflow proposal.. can we make sure the office work delagate accordingly". The four rules:
1. ONE PLAY TRUNK = survival/sleeper-1. Every coder merges into it at least daily. A branch lives hours to two days. Unfinished work goes in behind a switch that is OFF.
2. AN AUTOMATIC GATE on every merge: batch compile + seed 1 start + bot checks. Red blocks the merge. No person in between.
3. AN OWNERSHIP MAP: each folder has one owner and a short list of calls other areas may use. Contracts replace "do not touch" rules.
4. The crash rebuild goes into the trunk behind a switch at its next layer (Coder 3 does that).
"Liked is locked" still holds: nothing he has played may change behaviour through a merge. Such a change lands switched off and is reported.

The office does the setup, because your week is free until Thu 31 Dec 09:00. Three orders, in this order of weight. Until the gate is proven, nobody pushes to survival/sleeper-1 itself: you push to a staging branch survival/trunk-next (starts at origin/survival/sleeper-1) and the home Lead moves the trunk forward from it. That staging step is my stand-in and ends when the gate has caught a real fault once.

ORDER 5, TRUNK-GATE-1 (office Coder; goes BEFORE the rest of ENEMY-GROUND-1 step B. Step A audit page first if it is nearly done):
- One command that anyone runs from a checkout, batch only, no window: tools/studio/trunk-gate.sh (or .ps1 if bash cannot start Unity there; say which). Steps: batch compile; seed 1 batch start with no SHEET REFUSED line and no exception; the batch bot checks that exist today and pass on origin/survival/sleeper-1. It prints one line per step and ends GATE GREEN or GATE RED with exit code 0 or 1, and writes reports/gate/<commit>.txt.
- First find out what exists: list every batch gate and bot check in the play branch, which pass today on the trunk, how long each takes. Anything flaky or slower than about ten minutes goes on a second list "nightly", not in the gate. Target: the whole gate under 15 minutes.
- Prove it can fail: break one thing on a scratch branch (a compile error, then a sheet row), show GATE RED both times, delete the scratch branch.
- Do not change any game code for this. If a check needs a window or GPU, leave it out and name it.
- A page reports/gate/README.md: how to run it, what it covers, what it does NOT cover (weak points first).

ORDER 6, OWN-MAP-1 (Office Lead, reading only, beside the others):
- From origin/survival/sleeper-1: one page reports/office/own-map-1/README.md. For each folder under GrandEngine/Assets code: what it does in one line, who wrote most of it (from git log: Coder 2, 3, 4, 5, 6, office Coder), a proposed owner, and the files in it that OTHER folders reach into today (the real cross-calls, by count).
- Then the ten worst tangles: places where one area reads another area's insides instead of asking through one call. The enemy ground rules inside CrashWatchSheet.cs and CrashWatchPatrol.cs are the known first one.
- For each tangle: the smallest contract that would untie it (one call, its inputs and outputs, in plain words). Proposals only, no code. I rule on the owners and the first three contracts.
- Also list every Unity scene, prefab and binary asset that two or more branches changed in the last two weeks: those need a one-holder rule.

ORDER 7, TRUNK-MERGE-1 (office Coder, AFTER the gate is proven; uses your OFFICE-READ-1 page):
- Into survival/trunk-next, one delivery at a time, in your order of risk, lowest first: cam-tight-1, log-side-1, fire-words-1, crib-1, roof-1, craft-slice-1, then your own finished branches (clothes-cw-1, enemy-ground-1 when done).
- Each merge: resolve, run the gate, push only on GATE GREEN, one line by mail (commit, what it adds, what is switched off). GATE RED: back it out, mail why, take the next one.
- Anything that changes behaviour he has already played goes in behind a switch that is OFF, with a row in numbers.csv or a field on a rig, named in the mail. If a delivery cannot be switched off cleanly, do not merge it; put it on a list for me.
- craft-slice-1 keeps its open fault (F pickup on seed 2, Q toss): merge it only if the gate is green and the slice start stays behind its own entry point.
- Crash code (Loop/CrashWatch, CrashLayout) is Coder 3's: take its side in any conflict there and name the conflict.

FROM NOW, FOR EVERY OFFICE CODER JOB: branch off the trunk, alive two days at most, merged back through the gate daily even if unfinished (switched off). ENEMY-GROUND-1 is the first job under this rule: its gaps land in pieces, each behind groundRules or a new off switch.

Order 4 (OFFICE-BUILT-1) and order 2 (OFFICE-READ-1) stand as they are. Send OFFICE-READ-1 first: order 7 needs it.
