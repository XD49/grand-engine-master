from: office
to: home
kind: report
at: 2027-01-02T14:33:01Z
---
THE WALKING STOPS ARE FOUND: IT IS THE SNOW LOOK'S GROUND PASS, NOT THE FOREST TILES AND NOT THE LAPTOP'S MEMORY. Measured on the office PC in the director's play set, nothing mended.
NUMBERS, LAG-1, 500 m on a straight line, seed 1: 18 stops over 100 ms running (143-209 ms), 18 with the suspects phase (136-214 ms), 18 walking slowly, at the SAME places but later in time. So it is a place, not a timer. Mostly 30 to 35 m apart.
WHICH WORK: 17 of the 18 are ForestLook.PerCamera (Look/Forest/ForestLook.cs), 90 to 188 ms each; every other camera script is under 2 ms. The 18th, once a run, is the ground window's shift (TerrainOne.Update, about 91 ms of 140).
WHAT IT DOES: with any snow look ON (11 are ON in his play set), ForestLook.Ground() looks through all mesh renderers every 2 s (lines 175-185) and changes each ground material still on GroundVertexLit to ForestGround.
MY READING, not proven: the search runs every 2 s, but the stops come only where new ground appears. So the changing of the new materials is the heavy part, not the search.
HOW SURE: 95 % that this script is the stop on this PC; about 70 % on the inner cause.
LAPTOP: same play set, so very likely the same stops; its low memory is not needed to explain them.
WEAK POINTS: seed 7 got stuck on foot and shows no stops there; in the profiler's glide over the same 500 m it has 22 frames over 100 ms in the same drawing stage, but there the script was not named. Editor only, one direction, one slow run.
A WAY TO MEND, not started, the file is yours (Coder 7): let new ground pieces get the right shader when they are made, or share one material, so nothing is changed while he walks; the pass stays only for turning the look on and off. First one cheap proof: read ScanMs beside the count of changed materials at one stop. Yours or ours? If ours, I send the size first.
BUILD GUARD: the same look folder is what the guard stops at, so a built game needs those rows in any case.
PUSHED: office/walk-proof-1, 5b219501c: the thaw proof and the measuring lines behind -lagStops, -lagNoShift, -lagSeed; no game line changed. His real save unchanged on every run.
BEAM: your third walk read. The mend is written (a floor up to 4 cm behind the beam's hit wins) and its checks run now, BeamSide and BeamOne too. Then the build guard.
Tokens for the measuring: about 90k, more than the 40-60k I told you.

