# WORLD-CW-12 report (Coder 3, 12-22)

Branch claude/coder3-crash-watcher-460f05 (pushed; sha in the Lead's message). Switch still OFF. Laptop not touched. No windowed play. No Fire/ file changed.

## Gaps first
1. THERE IS NO LEVEL FLOOR. The hull lies on the raw ground. Under the hull fire the ground drops 22 / 43 / 17 cm across one metre (seeds 1 / 2 / 3). The most level metre of roofed floor in any hull part: seed 1 tail 3 cm, seed 3 tail 1 cm, seed 2 nowhere under 26 cm. I could not prove "level floor on all three seeds"; I proved the nights work on the slope instead. A real level floor needs the ground flattened under the hull (terrain, not my folder) or a floor piece in the model (LD).
2. On seed 2 the fed wood does not stay put: 20 of 30 test drops and 5 of 6 night feeds came to rest off the hot wood (7 to 84 cm at 3 s). It still caught every time in the nights, and he lived. It is luck of the slope, not design.
3. Fed wood never rolled TO him: 90 drops and 30 night feeds, none. But on seed 1 a set-down piece lies pointing at him: its near end rested 0.31 to 0.6 m from his feet (flame burns within 0.3 m). That is where the hand lays it from 1.3 m, not sliding. A player who stands nearer than about 1 m will get burnt by his own piece.
4. He still touches flame for 1.0 to 1.3 s a night on seeds 2 and 3 (0 on seed 1): about 0.1 s each time he walks past the fire on the way in or out. Health lost: 1. The nose has only about 1 m between the fire and the wall.
5. The old probe hid a real fault: the straight walk back from the pile took him up onto the hull roof on seed 2 (3.7 m above the fire, shelter 0, dead at 01:50). A player can do the same. The hull's outer skin can be walked up.
6. The rig used to pick his place by a 1.1 m high gap (he cannot walk through that). Now his place must be reached standing (1.8 m). The way on foot from his place to the pile is 6.9 / 9.9 / 9.2 m, not the straight 5.3 / 7.0 / 6.9 m.
7. Miss one is still softer than the target: lowest warmth 66 / 52 / 84, never shivering (under 45). Seed 2 is the nearest to it.
8. The hull spot moved on all three seeds (new rules below), so the CW-11 alone / open / miss-two nights were measured on the old spots and were not rerun. Seed 1's new place has shelter 0.86 (it was 1.00).
9. The probe's man: he walks a searched path (0.25 m grid round the wreck's colliders), waits 1.6 s facing the fire, then sets down. "Stuck" 0 times and helped 0 times in the six nights. He does not pick a rolled piece up again; a player would.
10. The three drop tests ran just before the "reached standing" change; the night headers show the same spots (same slope, clearance and height numbers).
11. Fire tests not rerun (no Fire/ change). Batch compile: 0 errors.

## What changed (all in CrashWatch/)
- CrashWatchRig.PickHullSpot: first, he never stands downhill of the fire (fire at most 3 cm above his feet); second, his way out passes at least 1.1 m from the fire (new fireClearOfWayM); then level floor (new fireFloorTiltM 0.04, never met); then shelter as before.
- CrashWatchRig.HullCells: his place is reached standing (1.8 m head room all the way).
- CrashWatchRig.WayOnFoot: a searched way on foot round the wreck (used by the probe only).
- CwProbe: real trips (virtual keyboard: W + Shift along the way, the game's own take and set-down), no put-back, no re-placing; -cw10 drops = 30 set-downs per seed; -cwModel = the old modelled trip. Files facts12*.

## Drops (30 a seed, real hold, aimed on the middle / 15 cm off / 30 cm off)
| Seed | Slope under the fire | On the fire | Off (worst) | At rest within 0.5 m of his feet | Nearest burning piece to his feet |
|---|---|---|---|---|---|
| 1 | 22 cm | 26 | 4 (22 cm) | 5 | 0.31 m |
| 2 | 43 cm | 10 | 20 (37 cm) | 0 | 1.33 m |
| 3 | 17 cm | 29 | 1 (23 cm) | 0 | 1.02 m |

## Nights, real trips, no help (facts12worked_*, facts12miss1_*)
| Case | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Fed fire in the hull | lives, lowest 91, 5 trips | lives, lowest 74, 6 trips | lives, lowest 92, 5 trips |
| Miss one | lives, lowest 66 at 01:58 | lives, lowest 52 at 02:13 | lives, lowest 84 at 02:19 |
| Pieces on the fire at 3 s | 5 of 5, 5 of 5 | 1 of 6, 1 of 4 | 5 of 5, 5 of 5 |
| Feet in flame | 0 s | 1.3 s, 1.2 s | 1.3 s, 1.0 s |
| Trip time | about 6 s | about 9.6 s | about 8 s |
A trip costs 3 warmth in the evening and up to 15 in the blizzard. Seed 3's death by fire (CW-11) did not come back.

## Trees: the radius (question a)
1. By warmth alone any dead tree already costs more than a wreck trip: felling takes 16 to 34 s in the open (48 to 100 warmth in the blizzard) against 3 to 15 for a wreck trip. Cost is the wrong test, because one tree is worth 570+ pieces.
2. To make a tree out of reach on one bar of warmth: 25 m in the blizzard (36 m for the thin burnt trees), 55 to 65 m in the cold evening from 22:00, about 100 m in the first mild hour (20:00 to 21:00). Hauling the stem is not in these numbers and makes them smaller.
3. Today the nearest fellable tree is 40 / 5.0 / 5.1 m from the hull fire, and 11 / 9 / 38 m from the wake spot, which has its own lit fire. The radius must count from every lit fire, so about 65 m round the whole wreck (100 m if the first hour is to be closed too).

## Proposal
Ask LD or the terrain owner for one flat pad (3 m) under the nose, or let me pick the tail on seeds where it is level (1 to 3 cm on seeds 1 and 3). Not done: it moves the fire 70 m from the pile plan and needs your word.
