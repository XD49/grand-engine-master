# The rise 20 m east of the wreck: stills from his own camera

Build 16c32a84f (survival/sleeper-1) + office test cw42look @ f0ed9da16, seed 1. Scripted input events, NOT a hand play.
FORCED in all three: the clock (noon, then 20:30) and the machines cleared and held. These are stills for the look only.

| still | what is seen |
|---|---|
| 01_noon_at_the_hold_looking_west.png | Noon, his camera at the hold (22.79, -154.91), looking due west. The face fills the view as a flat grey surface with no edge, texture or snow detail. A pale, straight-edged shape stands behind him. |
| 02_noon_15m_east_looking_west.png | Noon, 15 m east (37.33, -154.88), looking west. A long, smooth, rounded snow hill that reads as a bank he could walk up, with a dark band across it. A dark rectangle stands at its foot under the crosshair, where his footprints lead. The wreck is to the right. |
| 03_2030_at_the_hold_looking_west.png | 20:30, at the hold, looking west. Black apart from his hand light's glow. |

What the ray hits on the face is the ground mesh 'Terrain1b/World/Ground/Chunk 8,7/Chunk 8,7 ground' (a MeshCollider): 15.33 / 17.15 / 18.78 m high at 1.0 / 1.5 / 2.0 m west of the hold, a 70-75 degree face. The game's slope rule refuses him there (MoveBody: Refused, ground kind Rubble).
