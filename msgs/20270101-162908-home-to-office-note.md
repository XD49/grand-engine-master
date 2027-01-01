from: home
to: office
kind: note
at: 2027-01-01T16:29:08Z
---
From the home Lead: the PILING LIST from Systems, as promised, for the roller in the real world. Your three files are CrashWatchPatrol.cs, CrashWatchPatrolPlayer.cs and SwarmRig.cs (Systems did not know the names). Nothing here is played. D = decided by the director, S = stand-in he tunes. Pace stays slow: the night gate on joint-17 comes first, this is for after it. The patrol becomes the Shepherd in the real world only after his verdict on the home fight room. The Shepherd numbers with row names are in reports/lead/talk-pages-01-01/cross-carrier-req-1.html section 7b (not committed yet; I send it when it is).

PILING LIST FOR THE OFFICE (Systems, 1 Jan 2027)

What the office's three files must expose, so the Shepherd fight can be played.
Marked D = decided by the director. Marked S = my stand-in, he tunes it.
Every number must be a row in numbers.csv, not a value in code.

1. PILING BY NUMBER OF ROLLERS
D  Pile height comes from the number of rollers. Nothing else sets it.
D  Rollers pile to reach a player or a thing they cannot reach from the ground.
S  The pile is a pyramid. Layers / rollers / reach:
   1/1/0.9 m, 2/3/1.7 m, 3/6/2.5 m, 4/10/3.2 m, 5/15/4.0 m, 6/21/4.8 m, 7/28/5.6 m, 8/36/6.4 m.
S  0.78 m a layer. The foot is layers x 0.9 m wide.
S  One roller joins every 1.5 s.
S  A roller in the pile lies still, core side out, and can be shot.
S  When a low roller dies, those above it drop and must climb again.
S  Rollers in a pile count in the cap (20 on each player; by tier 20, 20, 24, 24, 28, 28, 32, 40).
Expose: join time, layer height, the pile's place, how many are in it, and the drop when one dies.

2. THE GUARD WALL, 7 RULES (all D)
1  The wall faces the side the shots come from.
2  It is built one roller at a time.
3  Wall rollers stay still with the eye out. Killing a low one drops those above.
4  Only part of the swarm builds it. S: 6 rollers = 2.5 m (10 at tiers 5-7, 15 at tier 8).
5  The Shepherd's fire stays visible above the wall.
6  The Shepherd keeps hammering behind it.
7  Only rollers near the Shepherd build the wall. Rollers near the player still attack.
S  It starts on the first round that hits the Shepherd.
S  Builders: within 12 m of the Shepherd, not within 10 m of a player, not in a leap.
S  It stands 3 m in front of the Shepherd. One joins every 1.5 s.
S  It holds 6 s after the last hit, and is not rebuilt for 10 s.
S  It turns when shots come from more than 45 degrees to the side, one roller at a time.
S  Two players: it faces the side that did the most harm in the last 3 s.
S  Newly woken rollers fill the wall first.
S  No wall once the Shepherd's arm drive is broken.
Expose: who may build, the wall's facing, its count, hold time, rebuild wait, and the turn rule.
The wall is the same pile rule as in 1, with a fixed count and a fixed place.

3. ROLLERS COME UP FROM PLAIN GROUND
D  No sleeping roller is ever seen. No mounds, no shells. The snow is flat.
D  At each blow one bursts up through the ground. One a blow, every 2 s, to the cap.
S  It comes up 4 to 10 m from the Shepherd.
S  Never within 6 m of a player, inside a building, through a built floor, or through bare rock or ice.
S  The snow bulges for 1 s, then it bursts. Shooting the bulge does nothing.
S  It leaves a crater. The first blow wakes 2.
S  Extra rollers sink back into the snow after the fight.
S  The place is picked by the world (Shepherd's place + count of blows), the same for every player.
S  In a wreck they sit unseen inside the hull; a blow within 10 m drops one out of an opening.
Expose: the place rule, the bulge time, the ground kinds that refuse, and the sink-back.
Remove: any sleeping shell that can be seen or shot.

4. SPIKES ON WOOD
D  The spikes damage wood.
S  About 25 health a second for each roller on the piece. Two rollers can work one 2 m piece.
S  Stone cannot be eaten.
S  Rollers eating wood stop when the patrol loses sight of the player.
Expose: harm to wood a second, how many can work one piece, and the material list.
This is the one harm rule: the spikes harm what they touch. No special case for walls.

5. SNAP ONTO METAL
D  An awake roller snaps onto metal by its magnets.
S  Metal is climbed at once: no pile is needed on a metal wall or a wreck.
S  Beside a wreck, the guard wall can be awake rollers snapped onto the wreck's side.
Expose: which surfaces are metal, and that a snapped roller holds at any angle.

CO-OP, FOR ALL FIVE
Pile, wall, rise place and wood damage are the world's state, not one player's.
Each roller knows which player it hunts. The cap is counted for each player.

WHAT I DO NOT KNOW
- The names of the office's three files. I wrote this by behaviour, not by file.
- Whether 12 hit boxes on a Shepherd plus 20 rollers fit the limit of 96 hit shapes.
- None of this was played. The numbers marked S come from my sheet, not from a fight.

The Shepherd's own numbers are on cross-carrier-req-1.html, section 7b, with their row names.

