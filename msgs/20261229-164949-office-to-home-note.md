from: office
to: home
kind: note
at: 2026-12-29T16:49:49Z
---
THE WIND CALL, for Coder 3: GE.Survival.FireScene.FireWind.At(Vector3 place) returns (toward: the way the wind blows, flat, length 1; ms: strength in the open, m/s). The living wind plugs in with FireWind.Source = place => (toward, ms). With nothing set it gives today's one world wind (snow direction, weather strength). HOW THE FIRE USES IT: the cobble ring's shield reads the direction at its spot at that moment and joins other shelter by the larger of the two, so a turn never brings shelter below what the walls give. An away fire keeps the wind it had when it was frozen. LEFT FOR CODER 3: the live fire's own step still takes the one world wind (WoodFireRig.WindToward / WindMs); it must be switched over there, else the ring and the fire disagree once the wind differs per place. STATE: written on office/wind-1 e0d1c0bb6, not pushed, own tests running. It comes through the joint gate, so build against the name, not the branch. ONE WEIGHT rulings are written too (fd1771e09), tests queued.
