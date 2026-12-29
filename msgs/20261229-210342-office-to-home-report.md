from: office
to: home
kind: report
at: 2026-12-29T21:03:42Z
---
GROUP B, THE FAIL LINES IN FULL (run in a window on e8887fb9b, 30 Dec; text as printed by the checks). Your three groups are read. Group A (14, then 3 and 4) is with the Office Coder after FIRE-LIGHT-1 and the hollow, real fault or old check first. They are not on the director's closed list; I take them as small upkeep of our own files, ahead of HEAT-1. Lamp look: nobody spends eyes on it.

## 01_sleeperworld.log
LOOPC exception UnityEngine.MissingReferenceException: The object of type 'UnityEngine.Transform' has been destroyed but you are still trying to access it.
LOOPC errors logged: 0
LOOPC FAIL 2: the rifle is in his hands (out False, on his back True)
LOOPC FAIL 2: his right hand is at it (70 cm from the rifle's own middle)
LOOPC FAIL 2: aiming, the body aims (the gun's own aim rule)
LOOPC FAIL 2: aiming, the rifle points along the view (77 deg off)
LOOPC FAIL 2: left mouse fires (45 to 45 in the magazine)
LOOPC FAIL 2: standing and aiming, the view jumps -35 deg: the rifle stays along the view through the turn step (at most 82 deg off; limit 12)
LOOPC FAIL 2: standing and aiming, the view jumps +35 deg: the rifle stays along the view through the turn step (at most 81 deg off; limit 12)
LOOPC FAIL 2: walking and aiming, the rifle stays along the view (at most 77 deg off; limit 12; it was 24 to 25 before the chest was held)
LOOPC FAIL 2: the same key again: the rifle is back in his hands (out False, on his back True)
LOOPC FAIL exception
LOOPC GATE FAILED

## 02_trailworld.log
LOOPC exception UnityEngine.MissingReferenceException: The object of type 'UnityEngine.Transform' has been destroyed but you are still trying to access it.
LOOPC errors logged: 0
LOOPC FAIL exception
LOOPC GATE FAILED

## 05_playgroundworld.log
LOOPC errors logged: 0
LOOPC FAIL 1: F on the log: not taken [0: aimed #68 trunk 2.0m] [180: aimed #68 trunk 2.0m] [35: aimed #68 trunk 2.0m] [-35: aimed #68 trunk 2.0m] [145: aimed #68 trunk 2.0m] [-145: aimed #68 trunk 2.0m] [70: aimed #68 trunk 2.0m] [-70: aimed #68 trunk 2.0m] 
LOOPC FAIL 1: his hands are full (''); the rifle on his back False (stow 0.00)
LOOPC FAIL 1: the log hauled 48 m in 37 s (1.30 m/s): it is 46.8 m from him, still in his hands False
LOOPC FAIL 2: W held 4 s and Space at the 45 rock slope with the log: no climb (starts 0 -> 0, on the wall True), refused 0 time(s), said 'the fire is down to embers: feed it'; he is +1.50 m up, the log still in his hands False
LOOPC FAIL 5: left mouse sets a wood wall piece: walls 0 -> 0, sticks 2 -> 2; 'the wood wall needs 3 sticks, you have 2'
LOOPC GATE FAILED

## 08_cw31.log
CWPROBE   FAIL 0: W held through the first-start black does not move him (W down 5.4 s before the lift, the black was up when the gate began: True; he moved 0.20 m; the black stayed 24.9 s, ready True; 1 input script held off)
CWPROBE   FAIL 1: the beam is in a clear line from his camera where he wakes (its point 1 m under its top, the beam 24.0 m high; HIDDEN by HULL_Nose)
CWPROBE RESULT cw38 seed 1: 2 FAILED

## 12_cwSwim.log
CWPROBE   FAIL 1: he crosses the lake on the straight line with W and stands on the far side
CWPROBE   FAIL 2: side 120 deg: in, out again, head and camera never under
CWPROBE   FAIL 2: side 120 deg: the drop into the water hurts nothing
CWPROBE   FAIL 2: a deep place was found and he was in the water on every side
CWPROBE   FAIL 4: row 13 going out, the ice edge on the line, from the water: in the water and out on dry ground or ice
CWPROBE   FAIL 4: row 13 coming home, off that edge: ends swimming, at the swimming depth
CWPROBE   FAIL 4: row 13 coming home with Space at the edge: ends swimming, at the swimming depth
CWPROBE   FAIL 4: row 7, the thin ice from the north: ends swimming, at the swimming depth
CWPROBE   FAIL 4: row 8, the thin ice from the south: ends swimming, at the swimming depth
CWPROBE   FAIL 4: rows 9 and 10, in from the west bank: ends swimming, at the swimming depth
CWPROBE   FAIL 4: rows 10 and 1, (27, 52) out to the west: in the water and out on dry ground or ice
CWPROBE   FAIL 4: rows 10 and 1, (27, 52) out to the west: no hurt
CWPROBE   FAIL 4: row 15, (27, 52) out to the east, the ice edge: in the water and out on dry ground or ice
CWPROBE   FAIL 4: row 15, (27, 52) out to the east, the ice edge: no hurt
CWPROBE   FAIL 4: row 16, (27, 52) out to the north: in the water and out on dry ground or ice
CWPROBE   FAIL 4: row 16, (27, 52) out to the north: no hurt
CWPROBE EXCEPTION UnityEngine.MissingReferenceException: The object of type 'UnityEngine.Transform' has been destroyed but you are still trying to access it.

## first exception with its calls, 01_sleeperworld

## first exception with its calls, 02_trailworld

## first exception with its calls, 12_cwSwim

