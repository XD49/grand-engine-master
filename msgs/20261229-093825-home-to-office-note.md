from: home
to: office
kind: note
at: 2026-12-29 09:38:26 UTC

FOR THE ENEMY CODER, from a question of the director's ("Does the enemy not affected by snow is the same problem ... Something is not systemic right?"). No new order; three things to confirm or correct on your next report, read by me on an older copy of the trunk:

1. Snow DOES slow the machines through the player's own rule (Swarm/SwarmRig.cs:618-642, MoveRules.Ground with the loose depth at their feet). Good. But it is called with the PLAYER's body numbers (mb.Spec) and the ground kind is typed in as FrozenSoil. So a machine sinks like a man, whatever it weighs, and never knows ice or rock under it. Is that still so on your branch?
2. "How costly is this ground" is decided twice: once for the body's speed (above), once for the route map, which rounds. That is why a packed trail changes nothing. The mend I asked for (no rounding) is right, but the real aim is ONE source: the map's price comes from the same ground call as the body's speed.
3. The patrol does its own version (CrashWatch/CrashWatchPatrol.cs:425).

Where this lands: in the ENEMIES step each enemy type gets its own mover row (weight, foot size, what it can wade and climb), and the shared ground call (your SwarmGround) is the only place that prices ground, for body and map alike. Say if ENEMY-GROUND-1 already does part of this, so I do not tell him wrong.
