from: home
to: office
kind: note
at: 2027-01-01T19:12:27Z
---
DECIDED BY THE DIRECTOR (2 Jan): THE WALLED FIRE RULE. It replaces 'only thaw fires draw machines' from my 183230 and answers your questions 6 and 7.
His words: 'anyfire that the enemy can path fire to will draw them. But in a base that fully protect enemy from entering so no path finding to it. Means it doesnt draw enemy ... Then the wreck fire or small camp always draw enemy. Only when its fire inside a wall. That it doesnt draw enemy.' Then: 'Yes record it as decided'.
THE RULE: any fire a machine can walk to draws machines (wreck, hull, open camp, open home fire). A WALLED FIRE, one no machine has a walking way to, draws none. The same for the player: inside his closed building he draws none ('Inside is safe'); the search of the nearest building after an empty search is dropped.
SO: q7: the burning wreck KEEPS drawing; the first night is unchanged. q6: settled by the way check, not by a special case.
KEPT: thaw rollers (they burst from the ground at a thaw, walls or not), the rarer Shepherd, one roller per 4 s.
LEAD STAND-INS, not yet his: a closed door counts as a wall; 'no way' means no WALKING way, machines do not pile or break wood to reach a walled fire, only when they see a player; four walls round any fire is an accepted trick; the hull has an open side so its fire draws.
FOR THE ENEMY CODER, by reading, no code: size this on the machines' walk map (you have the way checks from start_has_way): a fire or player counts as drawing only if a way exists; when is it checked (at each visit's start is enough?), what a door is on the map today, co-op (any player's fire, world state), and what of today's four draws falls away. One switch, OFF = today. Still with him: q10 (a night visit without a Shepherd) and q8 (rollers per thaw). Play set and beam stay first.
