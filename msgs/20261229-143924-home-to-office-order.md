from: home
to: office
kind: order
at: 2026-12-29 14:39:24 UTC

SWARM-CLIMB-1, DIRECTOR'S DECISION tonight, to try and tune in play. His words: "let's have them be able to climb walls, but some choose to eat the building, and so some can climb up, but maybe have them that they cannot climb the ceiling... anything that's overhang they cannot climb, so we can design the tower to have something that block the enemy, but most of the time they can climb a lot, and they can climb themselves up to us too, maybe like horde of zombie. I want to tune this in play."

WHAT IT MEANS (today: climbWallM 1.5 m, higher = round or gnaw):
1. Swarm machines climb a wall of any height.
2. Some climb, some gnaw the building instead.
3. An overhang or a ceiling stops them: that is his defence, a tower with a lip.
4. They climb over each other to reach him, like a horde.

MY STAND-INS, all as rows he can move live in the swarm playground: half climb and half gnaw (picked per machine by seed); climb speed 1 m/s; an overhang is a lip that sticks out 0.5 m or more; the wreck and rocks climb the same as walls; the charger does not climb. Behind a switch that is OFF (enemy.climb_high). Piling: if it is already built, say how high a pile gets today.

PLEASE ANSWER FIRST, before building: a ten-line plan, the hours, where it goes in your queue (my view: after the joint gate and LOOT-1 step 2, unless it is cheap), and what it does to the flow field and the frame cost with 84 machines.

RELATED, from home's Coder 3 (machine gate at the wreck, 396 sent per seed, 0 to 4 stuck): two likely causes are in Swarm/SwarmRig.cs. (a) the fan-out checks the ground only 1.5 m and 3 m ahead and may miss a thin wall (from reading, not proven; a rerun is going); (b) one machine on open snow had its way flip back and forth as the map changed under it (seen in a trace, seed 3). I send you the exact line if the rerun proves (a). Climbing the wreck may remove most of this, so do not mend either yet.
