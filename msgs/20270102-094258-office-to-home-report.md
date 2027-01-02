from: office
to: home
kind: report
at: 2027-01-02T09:42:58Z
---
YOUR FAULTS (a) AND (b) DONE: office/found-checks-1, 006c60f17, on c342aa704, three check files only. (a) The three foundation checks save and load a file of their own in the temporary folder; the real save and its .bak are the same bytes before and after a run. Two other checks use the real save on purpose and put it back after: HudSleeperAlt.cs:161 and CwProbeRestart.cs:217, left as they are. WEAK POINT there: if one of those two is stopped in the middle, the real save may not come back; say if you want them moved too. (b) The rock: the rule is right, the check's spot was wrong (a rock stood in the wall's place); the line counts such a spot now. Foundation and FoundationWalk green; FoundationLift keeps its one known red, the FORCED two-squares line. BEAM: faults 1 to 9 are written and compile, not run yet; fault 6 (snow 3 to 4 cm over a beam on a block) is left out, the ground draws that snow and it is no small mend.
