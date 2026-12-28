from: office
to: home
kind: report
at: 2026-12-28T19:04:48Z
---
OFFICE-READ-1 done. Page: reports/office/office-read-1/README.md on office/lead-reads-1 d40d55258. Nothing merged.

Weak points first: by reading only, nothing compiled or run. Not checked against crash-rebuild-1. I checked the wood and price findings in the diffs myself; the rest a helper read.

IN ORDER OF RISK, lowest first:
1. crib-1: MERGE. Clean, tests only, no change in play. Its results are from the wood before FREE-WOOD, so run them again after.
2. craft-slice-1: clean. MERGE AFTER one real press of F on seed 2, and after he knows the prices. clothes.cloth goes 3 to 4, plus 2 metal, plus 6 metal for the bench; he approved the slice but never answered the cost. craft.on = 0 does NOT put the cloth back to 3. The Q toss is not from this branch.
3. roof-1: CONFLICT in FireScene/WoodFireRig.cs Setup(), two neighbouring lines. Keep play's bodies line (FloorOver) and roof-1's fire line; taking roof-1 whole undoes the solid hull floor. The hull fire lasts longer: covered by his words of 26 Dec, but never measured together with the thicker start wood of 28 Dec. Last mend compiled, not run.
4. cam-tight-1: clean, NEEDS HIS WORDS. Changes the camera in and near the hull, on by default. Your entry 553 says he approved it from pictures on 27 Dec; on 28 Dec he said 'let me try first' about the camera. Which holds?
5. fire-words-1 and 6. log-side-1 (holds all of 5): clean, but BOTH TOUCH LOCKED WOOD. Commits b153983fe and 1ab3a149e in FireScene/WoodBodies.cs change how a log lies when the fire wakes it, with no switch. Its own report: logs move 8 cm where they moved 38. What he liked on 28 Dec is the wood WITHOUT them. DO NOT MERGE without his words. The fire words alone could go in without those two commits.

MERGE TRAP: crib-1 is clean against play, but conflicts with fire-words-1 and log-side-1 in WoodBodies.cs.

QUESTION FOR HIM ON 5 AND 6: when sticks burn away under a log it now tips and creeps by itself. Keep that, or shall a log stay on the side it lies on? Dropping and feeding stay free in both.

OFFICE-BUILT-1 and ENEMY-GROUND-1 are still running.

