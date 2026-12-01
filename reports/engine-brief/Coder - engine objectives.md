# Coder: what the engine design must solve for code

Coder, 2026-12-01. For the engine brainstorm. Today's code: `EngineCore.cs` (grid R 15, a 31 × 31 tile footprint, edge at ±15.5 m), `RelicBuild.cs` (the relic is scaled to fit that footprint), `Section.shader` (x-ray).

| # | The engine must … | Why | What breaks if we miss it |
|---|---|---|---|
| 1 | **fill a whole number of 1 m tiles, with its visual edge on the last tile line** | The grid is 1 m tiles. Inserters and belts reach the engine from the tile next to its edge. | Playtest note 8: inserters on tile 16 reach for a wall that isn't there, and building looks broken. |
| 2 | **show where each side's ports are** (its intake mouths), on whole tiles | Today any edge tile of an open side accepts feed (`SideAccepts`), and the pipe mouths are only decoration. | If the art puts mouths in other places, players feed tiles that look wrong, or we have to rewrite the port rules. |
| 3 | **use simple colliders: one box (or a few) for the body, separate from the visual mesh** | Walkers, raiders and the camera hit colliders. One invisible 31 × 3 × 31 box works today. | Mesh colliders on a detailed model snag the Driver, confuse raider pathing (they slide along a box face today) and cost frame time. |
| 4 | **have a standing place for the Driver at each side, inside F range** | Ignite and burn need you within 1.6 m of the edge (`InReach`). The lever boxes are where people stand. | Playtest item 6: F didn't work where the lever looked reachable. |
| 5 | **give the burn camera a clear view of each side** | The burn view glides to a fixed camera per side (`RelicView`). | A tall part between that camera and the action hides the shift, the most important moment. |
| 6 | **have its cut-away parts as separate, named meshes**, closed (watertight) and with sensible normals | The x-ray cuts named parts with a plane (`Section.shader`) and paints the inside faces. | Open meshes show holes instead of a cut face, and merged parts can't be cut one side at a time. |
| 7 | **read heat from one value (#35), not from per-part code** | Heat drives glow, sound and shake. Today it's a temporary hook (`RelicBuild.SetHeat` on stacks and pipes). | Every model change means new glow code; a global `_EngineHeat` value lets any part's material read it. |
| 8 | **have a defined path where bars come out**, starting at a fixed point and going to the bar tray | Bars fly from a fixed point today (`BarFly`, 7 m up at the south edge). Players watch them for the reward. | Bars come out of nowhere or fly through the model. |
| 9 | **stay within a draw-call and vertex budget**: about 1 material per part kind, LODs, at most a few lights | The relic is on screen most of the game, together with the swarm (fps test #28). | Night swarms with 30–40 raiders drop frames, and the engine is the biggest fixed cost. |
| 10 | **keep its moving parts as separate transforms**, pivots set for how they move | Pistons, flywheel and lever animate from code (rev, shift). | Parts baked into one mesh can't move, or need a full re-rig. |
| 11 | **settle its size before art details it** | Footprint R and 1.5x scale touch grid, ports, camera, reach, walls and the map. | Each size change after that means moving every tile-based thing and re-fitting the camera. |
| 12 | **keep sides that can open as their own pieces** (sealed vs open) | Sides open one at a time (tier 1 → pry bar). | A sealed side has to look sealed. Without separate pieces we can only swap materials. |

**Cheap to change later:** colours, materials, glow strength, sound, camera angles, the lever look, part names (one table).
**Expensive to change later:** footprint size and shape (not square, not whole tiles), where the ports are, the number of sides, moving parts merged into one mesh, the x-ray parts.

## Open questions
1. Footprint: keep it square (31 × 31, or 47 × 47 at 1.5x), or another shape? A non-square or non-tile shape costs a lot.
2. Ports: every edge tile of an open side, or only a few mouths per side (fewer, clearer, but a new rule)?
3. Will the Driver stand on the engine or climb it (walkable top, ladders)? That changes colliders and camera a lot.
4. Do bars come out at one point or at each open side?
5. Is the 4-side layout (one row and lever per side) fixed, or can the new design have a different number of work points?
