# The flipping way (stuck cause b): what reading shows (29 December 2026)

Nothing run and nothing changed yet. All in `GrandEngine/Assets/_Survival/Swarm/SwarmRig.cs`.

- **A half-written map is never read.** A map is built in spare arrays and swapped in whole when done (`Flow.Step`, "phase == 2 && row >= fnz").
- **In one finished map no two cells can point at each other.** A cell only points at a cheaper one.
- **So home's table mixes maps.** At nearly the same spot it shows cost 40, 37 and 45. The way (0, 1) at cost 37 leads toward a cell read at 46.
- **A map starts at most every 0.2 s** (`flowEveryS`, in `Keep`). The table changes after 1 frame. So either the machine also crosses a cell edge there, or the trace reads something else than the map the machine used. Its code is not on the remote.
- **One real fault, by reading:** if the ground or the snow's price changes while a map is being built, the finished map is still taken as current. `ReadCells` and `TrailReread` clear `Built`, and the end of `Step` sets it again. Walls are not hit: they have a version number. Not shown to cause the flip.

What can make a new map: the target moves to another cell, a wall changes, the ground is read again, `SetSite`, and the snow price round him (only with `enemy.trail_reread` on). First suspect: two scripts set `Swarm.Target` in turn, the patrol (`CrashWatch/CrashWatchPatrol.cs:626-637`, `CrashWatchOwnJob.cs:243-264`) and the gate that sends the legs.

**First run:** seed 3, crash rebuild on, the leg from the note. Log every frame for that machine: the cell, the map's build number, its target, who asked for the build, cost and way of its cell and the next one. Then choose the mend.

## Corrected later the same evening (home's Coder 3)

The table is **one** finished map, not several, and the patrol is not the cause. The machine circles the corner of four cells at about (119.4, -303.0): north-east 37 way north, south-east 40 way north, south-west 45 way north-east, north-west 46 way south. Something pushes it west as fast as its way takes it north. So "keep the way until another is clearly cheaper" is not the mend.

**From reading, not run:** north-west (46) lies right beside north-east (37) and yet points south. The map only does that where the step east is closed. The likeliest reason is a ledge: `StepCost` allows a drop of 2.5 m but a rise of only 0.9 m a cell. So a machine can slip west off it, but not step back.

**The run logs, per frame:** the four cells' heights and costs, the wanted way, the fan-out's part, the push from other machines (`Relax`, keep-apart), the wreck's body rule, and any side stop.

**Mend to test:** sideways drift (not the way itself) may not carry a machine into a cell its own map rates dearer. Check that a machine never gets stuck because of it, and that the fan-out still spreads.

## Corrected 30 December

The "one real fault" above is only half right. When the ground is read again (`ReadCells`) the map is made once more anyway. Only the snow on the trail (`TrailReread`, with `enemy.trail_reread` on) has the fault. The results are in `README.md`.
