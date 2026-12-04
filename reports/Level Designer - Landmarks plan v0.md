# Landmarks plan v0 (Level Designer, 2026-12-02), for the Lead's go

Picture: `reports/board/img/Level Designer - Landmarks plan v0.png` (script `tools/level/ld_landmarks.py`).

**The problem:** the court is symmetric on every face (S2, locked), so every face looks the same. In third person during a raid, the player can't tell which face they are on, which way home is, or where the wall gaps are. In the iso view the face reads from the open quarter, but in third person it doesn't.

## Proposal: 3 landmark types, all on the locked layout (no layout changes)
| | What | Where | Why the player needs it |
|---|---|---|---|
| **A** | **Port masts**: a pair of tall masts (about 12 m) on the piers of each port. Each face gets one colour and one top shape (S brass ring, E copper fork, N blue disc, W violet cross). | Wall row 73, a ±14.5, beside each 25 m port, clear of the belt lanes. | **Which face am I on, and where is the way in?** Seen over the wall from ring 2 and the danger band. A sealed face's masts stay dark and light up when that face opens, so the masts double as a progress read. |
| **B** | **Corner ruins**: a broken stone block or a fallen pillar about 6 m high at each open wall corner. | The 4 corner gaps (about ±78, ±78), on the diagonals (the quarter borders). | **Where are the gaps in the wall, and which quarter am I in?** The corners are the only openings besides the ports. |
| **C** | **Home beacon**: the engine's plume and glow, rising high enough to be seen over the wall from anywhere. | Engine centre. I give the minimum height for the sight line (my estimate: plume top at least 30 m); Art and VFX make the look. | **Which way is home?** It's the one thing you always need in a fight, and it scales with the engine waking up. |

## Rules I'll check before building (in the grey box)
- From the iso camera (35° ortho), the masts must not hide the port, the belts or the hoppers. They need to be thin, and probably faded at the top like the walls.
- From third person at ring 2 and at the map edge, each A and C must be visible over the wall, through the Cold Smoke's fog. I'll test this with sight-line renders.
- Lore names stay off screen (that topic is parked). These are team names only.

## Build after the go
Stage-0 grey boxes in Blender (masts, ruins, beacon height marker), placed in grey box v09 (v08 stays untouched), plus a clash and sight-line check. Exported to ArtSource for the Coder. Art makes the final looks.

**Decision for the director (via the Lead):** are A, B and C all wanted, or only A + C (the cheapest set)? I'd pick all three; B is small.
