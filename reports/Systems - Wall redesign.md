# Systems: the wall in third person (task #20)

Systems Designer, 2026-12-01. **Draft for the director** (board card `sys-wall`). Pictures: `ArtSource/Board/Wall/wall_*.png` (flat side views; Art makes the real shapes and mockups).

**The director's note:** "Wall needs redesign, it blocks the view and affects combat a lot. What is the wall's role in third person? Can we walk on it? Doors? If we can't see enemies, how can we shoot them?"

## Why today's wall hurts (facts from the code)
- A wall tile is 1 m wide and **1.5 m tall** (block 1.4 m + cap). The Driver is 1.8 m tall; **the gun fires from about 1.35 m**.
- The fight camera sits over the right shoulder: pivot 1.6 m up and 1 m right, **3.8 m back** (2.2 m when aiming), pitched 15° down, FOV 60° (42° aiming). So it is about 2.6 m off the ground.
- **The camera can see over a wall, but the gun can't shoot over it.** Shots near a wall hit the wall, and Siphons (about 0.9 m tall) hide behind it.
- **The camera snaps in:** a sphere cast pulls the camera forward when anything is between it and the Driver. Standing with a wall at your back pushes the camera into your shoulder.
- Today a wall's only job is "block Siphons; Knockers chew through". In the factory view that works. In third person it is a sight-blocker on your own side.

## What the wall is for in a fight (proposal)
Walls should **shape where raiders go** (lanes and choke points) and **slow** them, so the player picks the fight. They should never hide raiders from the player.

## The options (each has a picture)
| | What it is | Fight role | Cost / risk |
|---|---|---|---|
| **A. Low wall** (`wall_low.png`) | 0.9 m, chest-high | You shoot over it. Siphons **climb it slowly (1.5 s)**: a slow-down line in your field of fire. Knockers smash through. | Cheap. Doesn't stop theft by itself, only slows it. |
| **B. Rampart** (`wall_rampart.png`) | tall wall with a walkable top and ramp tiles | High ground: you see the whole swarm and shoot down. Raiders can't climb. A Knocker's charge knocks you off. | New movement (ramps, edges). More work; better as a later tier tech. |
| **C. Gate** (`wall_gate.png`) | a wall tile with a door | Opens for the Driver only. A walled base still has a way out to fight or reach a nest. Weaker than a wall, so raiders bash gates first: a chosen choke point. | Small. Needed with any closed wall. |
| **D. Grate** (`wall_grate.png`) | full-height bars | See and shoot through it; raiders can't pass. Less health, and Siphons can reach through to bite you if you stand at it. | Small. Keeps "stop them" and fixes sight. |
| **E. Camera fade** (`wall_fade.png`) | a rule for every wall | A wall between camera and Driver turns see-through (like the engine x-ray), and the camera no longer snaps in on walls. | Small (the x-ray shader exists). Fixes the camera whatever wall shape is picked. |

## Recommendation
**A + C + E for Milestone 1, with B later.**
- **Low walls** as the normal wall: shoot over them, and they slow raiders in your line of fire. That turns walls into fight tools.
- **Gates** so walling the base never traps you.
- **Camera fade** as a base rule for every wall.
- **Ramparts** as a tier-2 or tier-3 tech: "the fort" upgrade, when raids get big and there's time to build new movement.
- **Grates** are the runner-up to low walls: they keep "walls stop Siphons" if the director wants walls to block, not just slow.

## Numbers to start (knobs, for the Coder once picked)
- `wall_low_h` 0.9 m; `wall_climb_s` 1.5 (Siphons), Knockers break through.
- `gate_hp` 15 (wall 30); `gate_open_m` 2.0 (opens when the Driver is this close).
- `grate_hp` 20; `grate_bite_reach` 0.6 m.
- `cam_fade_dither` 0.75 (share of wall pixels clipped away; replaces `cam_fade_alpha` 0.25, see the Coder's answer below); the camera's sphere cast ignores walls (they fade instead).

## Open questions for Art and the Coder
- **Art:** low-wall and gate shapes in the PS2 style (scrap and engine parts); a climbing animation for Siphons; whether a grate reads at 128 px.
- ~~**Coder:** does the x-ray shader work on many wall tiles, and can the sphere cast skip walls?~~ **Answered (Coder, 2026-12-01):**
  - The x-ray shader cuts rather than fades, so it leaves no ghost. Use a **dithered clip** on wall tiles between the camera and the Driver instead. It stays opaque, sorts cleanly, fits the PS2 look and costs about the same as now, as long as all walls share one material. Add a shadow pass. About half a day.
  - Walls go on their own physics layer, and the camera's sphere cast skips it (IsoCamera.cs:55, about 5 lines). The gun and enemies still hit walls.
  - **Ship the fade and the sphere-cast skip together.** Without the fade, the camera sits behind a solid wall.
