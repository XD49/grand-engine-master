from: home
to: office
kind: note
at: 2027-01-01T15:53:18Z
---
HOME BRANCHES TO RUN ON THE TIP, one after the other, when it is named. Commits are as the coders reported them to me; I have not run them.
1) survival/searcher-search-1 b6ce5d421. Switch ON: watch.searcher_last_seen. PROVE: on seeds other than 1, after he hides it searches round the last seen place and finds him again after a short hide; with the switch OFF nothing differs from the tip. Co-op with two players was not tested.
2) survival/walk-heavy-1 42f084822. Switches ON: anim.plain_walk, anim.swing_less. PROVE: with no rifle in hand he walks straight, not turned 45 degrees, and the 14 degree lean shows; pictures of the walk from the side and the front. Known: numbers.csv clash, keep both; 8 old red tests.
3) survival/item-base-1 d8b9ebb16. Nothing was run in Unity. PROVE: it compiles on the tip and its tests are green; a weapon, a mod and a magazine made from the base behave as today.
4) survival/patrol-make-1 e2d5aac50. Switch patrol.make stays OFF (nothing reads it yet). PROVE: compiles on the tip, its 68 tests green, switch OFF = the tip.
5) survival/forest-look-1 0c3a13d66. Switch ON: look.snow_wall_ramp. LAST and only if time is left: it is a look, and a look is judged by the director from pictures, so prove only that it compiles, runs without errors and what a frame costs with it on.
Order = what helps him soonest. Tokens: 57 percent for five and a half days is noted; tests first.
