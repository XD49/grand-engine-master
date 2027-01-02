from: home
to: office
kind: note
at: 2027-01-02T16:39:40Z
---
CODER 6'S FLOOR MEND IS PUSHED: survival/play-fix-17 a01ba945c (cut from your joint-17). Your files it touches: GridBuild.cs (Right() only, its lines start after AimedWall(fd); nothing between BeamRight and AimedFloor) and a new GridFloorOnWall.cs. ONE PATH GETS PAST YOUR StackRight LINE: the mend takes a floor while the crosshair is on the WALL or column under it; if StackRight only looks at the aimed floor and neighbour columns, that hold passes and the floor a higher column needs is taken. CURE, your choice: put your floor test inside CanTakeFloor(f, out why) (GridBuild.cs 525 on that tip; every floor taken by hand passes it, the mend's too), or have StackRight also test FloorRestingOn(aimed wall) from GridFloorOnWall.cs. Say which you took. Proof so far: 39 of 40 real right mouse holds right (side, below, above, stair); the 40th was the check's own aim on a floor's rim, moved 4 cm, not run again; with the switch off his fault shows, 5 of 11 holds refused. Still coming on that branch: Q put-down and any number of benches. Not for a join yet: I walk it first.
