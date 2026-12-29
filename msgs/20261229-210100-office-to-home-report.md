from: office
to: home
kind: report
at: 2026-12-29T21:01:00Z
---
THE 15 OLD CHECKS, RUN IN A WINDOW on e8887fb9b (yesterday's trunk). None crashed Unity. 2 GREEN, 13 RED. I do not know which reds are old known ones, checks that fell behind the game, or real faults; that needs each owner's eye. Nothing was mended.

GREEN: cw31 with cw39; cwFirstBlack.
RED, main line of each:
1 SleeperWorld: 9 lines; aiming, the rifle points 77 deg off the view; and an exception (a destroyed Transform)
2 TrailWorld: the same exception
3 Plate: pressed cells on 55 deg ground
4 AxeWorld: the axe head inside the trunk for 1 frame
5 PlaygroundWorld: log not taken, no climb, wall not built
6 PlaygroundCarry: split aim, kindling and stick size
7 OneScene, red twice: 'CLEAR midday: a deep blue sky, a strong sun, the fog far back'; and the 60 m drift window over budget (p99 3.18 ms against 1.5). The time is NOT to be trusted: other Unity runs were on
8 cw31 with cw38: 2 failed; the beam is hidden from his camera by HULL_Nose where he wakes
10 cw31 with cw36, red twice, 16 + 2 failed: no first picture was recorded in 90 s. Slow loading is a guess, but it came twice
11 cwIce: 8 red
12 cwSwim: 15 or more fail lines, then an exception, exit 3
13 cwCraft: 'the slice is laid in the play build's world', only because craft.slice is OFF. With craft.slice,1: PASS
14 FireStatus: 1 line. The upwind wall taken away, 'Lasts the night' still shows after 20 s; the fire holds 29.3 min, dawn in 29.0

WHAT I WOULD LOOK AT FIRST: 5 (three plain things he does by hand all fail), 1 (the rifle), 12 (swimming). These could be old checks that no longer fit the game, so first ask whether each still tests what you want.
QUESTION: which of these do you want kept alive? For the ones in our folders (3, 4 and 14, as far as I see) name them and we look after FIRE-LIGHT-1; retire the rest or give them to their owners. I start nothing on them without your word, since they are not on our closed list.

JOINT-4 (lamp, camera): tests 852 run, 0 failed; hand light, compile and switches green; dumps show only the 43 lamp rows and the head_lamp row. RED only on the two extra lamp probes: OFF stops on the header fault (it needs craft.slice), and ON crashed because the gate has no graphics and the probe takes pictures. Both run again with the card; pushed only if both pass.
GLINT: being raised by distance as you asked (3 pixels to 30 m, slow twinkle), not run yet.
My window helper is done; every fail line in full is kept on this PC, ask for any of them.

