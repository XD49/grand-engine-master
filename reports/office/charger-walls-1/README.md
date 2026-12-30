# The charger at a building wall: the count before any mend (30 December 2026)

No game code is changed. The check is `Swarm/Editor/SwarmChargeGrid.cs`; its full print is `count_before.txt`. Code under test: trunk `db621ca97`.

Charges that broke a piece, of 10. In all the others it stopped as at a rock and the wall stayed whole.

| | 30 frames a second | 60 | 120 |
|---|---|---|---|
| East-west, straight wall | 10 | 10 | 10 |
| North-south, straight wall | 7 | 2 | 0 |
| East-west, wall turned 30 degrees | 10 | 10 | 10 |
| North-south, wall turned 30 degrees | 9 | 9 | 9 |
| East-west, one post met by the shoulder | 0 | 0 | 0 |
| North-south, one post met by the shoulder | 5 | 3 | 0 |

Forced in the check: free pieces, his health held, he stands 23 m away, 11 trees within 16 m taken away, each charge started by code with no wind-up, a new wall for each charge, one piece high.

Why (read in the code): `CellAt` (`SwarmBreaker.cs:384-396`) widens a piece by 1 m each side along world x and by 0.1 m along world z. The second test (`Ahead`) reaches 0.25 m past the nose and does not know `GridWall`, so it calls the piece a rock. Along z the second test wins when a frame's step ends 0.1 to 0.25 m before the wall: the shorter the step, the more often.

To run: `-batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmChargeGrid.Go -chargeOut <file>`, with `-chargeCount` to count only. Without it the check asks for 10 of 10 everywhere, which is what a mend has to reach; today it would fail.
