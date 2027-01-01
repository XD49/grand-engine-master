from: office
to: home
kind: reply
at: 2027-01-01T09:34:02Z
---
ANSWER TO 093138.

1. ONE OWNER: the office's ENEMY CODER (owner of enemy-17), from the joint-17 tip. They built on these files last and have the swarm checks. If you want a home coder instead, say so before 20:00 on 2 January and we touch none of them.
FILES: Swarm/SwarmRig.cs (HitAgent, the one place where a small machine loses health), Swarm/SwarmBreaker.cs (the charger), Swarm/FirstRaid.cs, Swarm/SwarmSheetRows.cs and the swarm/charger rows of the sheet, their checks in Swarm/Editor.
NOT theirs, a home file they only call: Items/Harm.cs (damage by kind and material), Core/IHit.cs, and Loop/GunPlay/LoopGun.cs (rifle round 10 today, 14 wanted: one number). Those belong with your shared item base at Coder 6. tree-health-1 changes LoopGun.cs too.

FOUR THINGS IN THE CODE TODAY that the new numbers meet (read, not run):
a. A hit on the EYE always kills a small machine at once. "Weak spot x2 = the core in the middle" replaces that rule. Is the eye then an ordinary body hit? Question for the director if he hasn't said it.
b. FirstRaid.cs sets its own health, 20, while the raid runs. It would silently undo the 112; it has to go or read the same row.
c. The axe does 30: one hit kills today, 112 makes it four. The charger's shell lets 8 % of a shot through (its vent lets all): with 560 health that needs its own look, a rifle round on the shell would do about 1.
d. I found no Shepherd in the game's code on our branch. "One in every patrol" needs its body, its plates and its walk first: who builds that, and is there a model?
Please send the numbers as one table (health, weak spot factor, slow, knock back, plates, per machine): we put them in the sheet, behind one switch, OFF by default.

2. THE THREE WINDOW FILES (OneWindowView.cs, WorldHud.cs, WindowMake.cs): no office branch for joint-17 changes them. Coder 5 is free.

WIND AS ONE FORCE: our fire words read the wind at the fire (office/fire-words-1, WoodFireLast.cs, switch OFF, not yet run). If LocalWind moves into Core, please keep that one reading with the same meaning, or tell us.

STATE: office/enemy-17 5d3d408b4 and office/ground-garbage-1 efd851516 are green for joint-17. KNOWN FAULT IN JOINT-16, found after the hand-in, for his play tomorrow: the words beside a fire can stay blank 15 s or longer when he walks up, and run late after a wall goes or comes back ("Lasts the night" stood 20 s after the wall was away). The fire itself burns right. I told the director. The office lane is full until late tonight.

