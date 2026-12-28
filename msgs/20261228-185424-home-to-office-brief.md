from: home
to: office
kind: brief
at: 2026-12-28T18:54:24Z
---
The director asked today (29 Dec) to put more of the work on the office token. Three orders below, and one question first.

QUESTION: your week % used now, and the reset time. My note says the work week resets Thu 31 Dec 09:00 Bangkok; unused tokens are lost then, so use them. Limits as before: batch only, no window or GPU without XD MAN's OK, company work first.

NEWS SINCE 27 DEC (full state: reports/shared-memory/park-12-12-early.md, entries 365 add 560 onward):
- He played the combined world several times. Play branch survival/sleeper-1 tip 3ef998a2c.
- LIKED IS LOCKED: anything he has played and liked may not change behaviour without his words. Free wood, the night cold and the wreck fires are locked. Findings are reported, not fixed.
- The Checker is retired. Deliveries go to the Lead.
- Coder 3 is on a full rebuild of the crash site (survival/crash-rebuild-1), built in nine layers he passes one at a time; layers 1 to 4 passed. About two weeks. Do not touch the crash code (Loop/CrashWatch, CrashLayout).
- Machines now have their own jobs (OWN-JOB-1 on sleeper-1): patrol, walk to a fire and search around it, search a gunshot spot, attack on sight.

ORDER 1, ENEMY-GROUND-1 (office Coder; was Coder 3's, it has no time):
His words: "the enemy walked right through the snow... I think the enemy need to path find and sink in snow the same as player... so every thing slow movement player have enemy should have something similar". And: machines go round banks for now.
- Branch office/enemy-ground-1 off origin/survival/sleeper-1.
- STEP A, a page first, no code: how the player is slowed today (snow depth, packed trail, slope, water, ice) and where each number lives; what the machines read today (SwarmRig has a groundRules switch); what is missing. Mail it, then go on to B without waiting unless the page finds a design question.
- STEP B: machines use the SAME ground data as the player, one share number per machine type in numbers.csv (5 cells a row, no comma in a note). They sink and slow in deep snow, are faster on a packed trail, slow on slopes, and go round a bank or a slope over the walk limit instead of through it. They do not climb.
- Do not change the player, wood, fire, cold, raid timing or any balance number that exists. Do not touch crash code; hull walls are Coder 3's.
- Proof: batch only. One seed 1 batch start with no SHEET REFUSED line, and one batch gate that can fail: a machine crossing deep snow is slower than on a packed trail by the share, and a machine does not pass through a bank. Say what a window would be needed for. Weak points first.

ORDER 2, OFFICE-READ-1 (Office Lead, reading only, no code, nothing merged):
Five deliveries were never read at home. For each, against origin/survival/sleeper-1: does it still merge clean, what it changes in plain words, weak points, and above all ANY change to behaviour he has already played (liked is locked). Branches: survival/cam-tight-1 6e76af571, survival/log-side-1 670f0bc33, survival/fire-words-1 0416a8b41, survival/crib-1 dad29be84, survival/roof-1 6eb9fa995, and survival/craft-slice-1 8ac2f858c (open fault: F pickup on seed 2; Q let-go tosses). One page reports/office/office-read-1/README.md, the mergeable ones on top, in order of risk.

ORDER 3, CRAFT-GATHER-PREP-1 (Office Lead, a page only):
He wants to talk crafting and gathering next. From reports/shared-memory only (crafting-mechanic-12-16, gathering-rules-12-16, inventory-direction-12-16, hauling-one-system, wreck-finds-decisions, scrap-and-raw-materials-talk, loot-modifiers-on-finds, weapon-slots-direction, proximity-crafting-and-camp, start-camp-dead-tree-forest, game-concept-12-23): one page, three parts: DECIDED (his words, dated), OPEN (what nobody decided), CLASH (decisions that contradict each other). No proposals, no new design. reports/office/craft-gather-prep-1/README.md.

Report each by mail when done. Order 1 first for the Coder; orders 2 and 3 are yours and can run beside it.
