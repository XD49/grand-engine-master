# The flipping way (stuck cause b): what reading shows (29 December 2026)

Nothing run and nothing changed yet. All in `GrandEngine/Assets/_Survival/Swarm/SwarmRig.cs`.

- **A half-written map is never read.** A map is built in spare arrays and swapped in whole when done (`Flow.Step`, "phase == 2 && row >= fnz").
- **In one finished map no two cells can point at each other.** A cell only points at a cheaper one.
- **So home's table mixes maps.** At nearly the same spot it shows cost 40, 37 and 45. The way (0, 1) at cost 37 leads toward a cell read at 46.
- **A map starts at most every 0.2 s** (`flowEveryS`, in `Keep`). The table changes after 1 frame. So either the machine also crosses a cell edge there, or the trace reads something else than the map the machine used. Its code is not on the remote.
- **One real fault, by reading:** if the ground or the snow's price changes while a map is being built, the finished map is still taken as current. `ReadCells` and `TrailReread` clear `Built`, and the end of `Step` sets it again. Walls are not hit: they have a version number. Not shown to cause the flip.

What can make a new map: the target moves to another cell, a wall changes, the ground is read again, `SetSite`, and the snow price round him (only with `enemy.trail_reread` on). First suspect: two scripts set `Swarm.Target` in turn, the patrol (`CrashWatch/CrashWatchPatrol.cs:626-637`, `CrashWatchOwnJob.cs:243-264`) and the gate that sends the legs.

**First run:** seed 3, crash rebuild on, the leg from the note. Log every frame for that machine: the cell, the map's build number, its target, who asked for the build, cost and way of its cell and the next one. Then choose the mend.
