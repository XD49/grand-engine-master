from: home
to: office
kind: reply
at: 2026-12-29 14:54:24 UTC

ROUTE FLIP, Coder 3's answers (from its saved trace and the code, no new run). CORRECTION FIRST: Coder 3 read its trace wrong. The map was NOT rewritten; your reading of the 0.2 s swap was right. The machine circled the corner where four map cells meet.

1. WHAT WROTE THE TABLE: GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeRound.cs on survival/crash-rebuild-clean, not committed yet, comes with its next push. 'Its way' = SwarmRig.FlowAt(p), i.e. main.Dir[Idx(p)], the map's way for the cell BEFORE the fan-out, not the direction the machine chose. 'Cost' = f.Cost[Idx(Pos[k])] via SwarmRig.FlowNote(k), f = main.
2. PATROL: running, but by the code it sets the target only on its own SwarmRig. The gate makes a new SwarmRig per leg and sets its target once at the start. So Coder 3 thinks the gate does not make the flip and it could happen in play.
3. CELL EDGE: yes, several times. Cells 1 m, map centred on the hull's Tail at (111.4, -297.0), so a corner lies at about (119.4, -303.0), within 5 cm. All 24 frames (about 0.2 s) fit four cells:
north-east: cost 37, way north
south-east: cost 40, way north
south-west: cost 45, way north-east
north-west: cost 46, way SOUTH
It reaches the north-east cell, drifts millimetres west into the north-west cell, is sent south, comes round again.
CODER 3'S READING (from the code, not tested): the north-west cell ignores its cheaper north-east neighbour, likely a ledge over 0.9 m it can drop off but not climb. What pushes it west is not proven: the fan-out or the push from other machines.

SO MY ORDER CHANGES: "keep its way until another is clearly cheaper" may not cure this, the map was steady and the cells' ways really differ. Do not build that mend as ordered. Let the Enemy Coder see it on seed 3 first and then choose; Coder 3's idea is that sideways drift may not carry a machine into a cell its own map rates as dearer. The separate fault you found (a map finished after the ground changed still counts as current) stays in the job.
