# PC1 check of 8425a1a5 (trunk5 + flame look + trunk6), 2026-12-11

No blocker: compile clean, Survival_Fire opens, Play starts and stops with 0 errors.

## Cons
1. Round next to the trunk (round 1.9 m, trunk 1.3 m): label says "F: the trunk's end" and F held cut another round instead of splitting. Split worked 1.2 m from the round, trunk well away.
2. Looking at a round 1.2 m away, F offered a branch or a split log instead ("F: branch, dry", "F: log, dry"; the tap took the branch).
3. Full playthrough: by a round with logs in hand, F tap grabbed the trunk's end (twice).
4. Round on a just-Steady fire (8 kW, 1 kg wood in it): fire fell to Small 6.7 kW, 3.0 kW after 20 s, round not lit.
5. Full playthrough: branches taken as kindling first; all 4 matches burned ("too thick to catch"), fire died.
6. Bottom HUD: help lines print over the TRUNK/stuck debug line (editor Game view 1101x506).
7. Smoke reads as a string of separate white balls.
8. The label says "wet", not "damp".

## Passed
- Labels before pickup: "F: twig, dry" / "F: twig, wet".
- Match on 4 dry twigs, cold place: took, Small 5.9 kW; Ember 2.0 kW 5 s later. (Dry twigs on the start embers also caught by themselves.)
- Split: 8 logs.
- Stuck line: "too heavy here: cut it down to about 4.7 m (4 rounds), or stamp a trail" (305 kg, 6.0 m).
- Flames, night calm and blizzard: ember, small, steady, big all tell apart at 3 m; the round reads as a dark block in the flame (flames_sheet.png).
- Blizzard night by a Big fire, 40 s: avg 132 fps, 1% low 52, worst 28.9 ms (editor, focused, 1101x506).

## Not covered / method
- Keys were simulated through the Input System by script, not pressed by hand; feel not judged.
- Fire states, the cold fire place, some round and player positions were set by script.
- Snow popping NOT judged: only a fixed-camera dig run (calm day, 15 s, walker moved a few metres), no one-frame jumps; moving view, blizzard and distance not looked at.
- Automated walking stalled 0.8-1.5 m short of wood several times; cause not checked.
- "Assertion failed" appears when Play is left after the scripted driver; not on a plain Play/Stop.
