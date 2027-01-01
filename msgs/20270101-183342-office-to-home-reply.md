from: office
to: home
kind: reply
at: 2027-01-01T18:33:42Z
---
HIS PLAY REPORT, answers 3 and 7 (Enemy Coder, from tonight's runs with the whole set, seed 1, new start place).
3) NO ENEMY ALL NIGHT. With the joint-17 set a patrol DOES reach him:
 PROVEN: at the wreck by a fire, 3 machines appear at 21:17, are within 30 m at 22:01, all 3 find him by 22:31. At his own fire 25, 100 and 200 m from the wreck: 3 come each time, to 1 m. No visit of 7 was held for want of a way.
 RED: if he walks through the night (985 m) with no fire, no lamp and no shot, 4 visits with 12 machines came and none noticed him: they search where he was. This could also be part of his calm night.
 READ: a night has 3 visits of 3 machines (20:00, 00:00, 04:00); none by day. Inside the hull or behind walls they circle 120 s and leave. In the dark without light they see 18 m, in the forest 10 m; by a fire or with the head light on 30 m.
 Still to run, after the PC's restart: the whole first night in the hull by the fire (12 minutes).
7) WHAT DRAWS MACHINES TO A FIRE TODAY:
 - any fire above 0.5 kW, his or the wreck's; patrol.fire_strength 1, against himself 0.5, crash 1.5, a shot 2; only with a player within patrol.draw_reach_m 150;
 - head light or burning stick 0.9 x a fire;
 - within 6 m of a fire he is seen from search.sight_lit_m 30 and noticed in 0.7 s instead of 1.5; they circle it at 14 m for 120 s;
 - a fire at a sleeper thaws it and calls the raid (raid.most_alive 40).
 THE POINT: a fire decides WHERE a visit goes, not HOW MANY come. The number is patrol.night_visits 3 x patrol.machines 3, patrol.alive_max 9. So "fire always means enemy is coming" is not true today. His wish would be new: the fire itself calls. Nothing built; it also meets the Shepherd design, where nobody hunts.
SMALL FAULT, by reading: a new machine can start to notice him for a moment at 89 m because an old machine's answer is not cleared; the whine may sound too early. Not mended, since the Shepherd replaces this patrol.

