# UI-MAP-HEAT-1: the full map as contour lines and heat

25 Dec 2026, version 3, after the Checker's notes, UI Designer. A look study, pictures only. Nothing was tried in Unity.

**In short: black screen, many real contour lines, and fire as the only colour.** It works best where the land is steep. Three things need an answer: the frost line at night, how much land he sees, and the machines.

## APPROVED by the director, 26 Dec: this is now the spec

His answers came through the Lead: yes to the look and to every pick. No code before he has played the combined world.

| Point | Decided | Picture |
|---|---|---|
| Look | Black, contour lines, heat the only colour | 1, 2, 3 |
| Frost line by day | One line with teeth, higher with better clothes | 1, 4, 5, 6 |
| Frost line at night | Gone all night | 2; panel A of 12 |
| Land | All contours from the start | all |
| Heat | Only inside his range | 3 |
| Range | 80, 120, 160 m now. A 300 m step comes later | 9: the first three panels now, the fourth later |
| Machines | None on the map | 1, 2, 3 |

**Not the spec:** 7 and 8 (machines), 11 and panels B and C of 12 (other frost lines at night). Picture 10 only compares with the old map. Where the text below or a label on a picture says something else, this block counts. So the label of picture 2, "No frost line: it is midnight", means all night, and "MY IDEA: 300 m" on picture 9 is now a later step.

**Still not settled, for whoever builds it:**
- The heights of the frost line (25, 50, 125 m) are Systems' sums. I know of no decision on the numbers themselves.
- When in the evening the line goes, and when it comes back, is not decided.
- Whether the line moves on a windy day (15, 40 and 110 m) is not decided. The pictures show a calm day.
- Whether the map shows rivers and ponds is not decided. The pictures have none.
- The cost in the game is unknown. No coder has looked.
- A small fire beside a big one is easy to miss (picture 13).

![Night, two fires](2_night_two_fires.png)

## Weak points first

1. **The game has no contour map, no heat range and no frost line.** What is built is the older full map, on the branch `survival/map-1`, switched off. No coder has looked at the cost of this one.
2. **By the game's own cold, the frost line has no good place.** "Not enough" in the strict sense means he feels below 0. Then the coat is never enough by day, and made clothes are just enough at the crash itself.
   - So I read it as "he can go up and come back by day". The heights are from SYS-CLOTHES-CRAFT-1: coat 25 m, warm clothes 50 m, mended suit 125 m.
   - They count a slope of 1 in 4, a calm day and only one minute at the top. Who stays longer does not come back warm.
   - Those heights are Systems' sums. Neither the Checker nor I found an approval of them in DECISIONS.
3. **At night a height line is the wrong tool.** The low ground is not safe either. In the suit at the height of the crash, away from a fire, his warmth is gone after 3.2 minutes at 19:00 and he is dead after 4.3. At 21:00 it is 1.9 and 2.8. So what counts at night is how far he is from a fire.
   - The heights at night: by the same meaning the suit is good for 25 m at 19:00, 10 m at 21:00 and nothing at midnight (SYS-COLD-GATE-1). My first page said "no ground is warm enough at night". That was wrong for the evening.
4. **The line follows height only, and the real cold also depends on wind.** On a windy day the heights are 15, 40 and 110 m, not 25, 50 and 125. The pictures show the calm day.
5. **It gives away the land.** The old rule was: ground he has not walked stays dark. Here all contours show from the first minute, 600 m left and right and 337 m up and down. That helps him choose a climb, but he has less to discover.
6. **The flat crash valley is the emptiest part of the picture.** Within 80 m of the crash the land is never more than 10 m higher. I drew extra weak lines every 2.5 m there. It is still quiet.
7. **A small fire runs into a big one beside it.** Up close it can be seen, at full screen it is easy to miss. At this scale a crash fire of 3 kW lies inside the glow of the big one, 10 m away. Picture 13 shows it. The other pictures leave the small ones out.
8. **Fires are drawn far bigger than they are.** The dot of a small camp fire covers about 14 m of land. It says "here", not "this wide".
9. **On cliffs the lines run together into a grey band.** I draw them weaker there. The band still reads as "steep", so I kept it.

## What is real, and what is mine

| | |
|---|---|
| **Real** | The ground: seed 1 round the crash, one height for each metre, from the game's own land code. Three places on it match the Level Designer's list to 0.1 m |
| **Real** | The places of the crash fires and of the sleeper at (−360, −120), and the approved ranges 80 and 160 m |
| **Mine** | His position, his steps and his fire, the far heat, the machines, and how hot each fire is |
| **Not checked** | The game turns the crash field on each seed. On seed 1 it is 15 degrees, so the wreck fires lie up to about 8 m off here |
| **Not drawn** | Rivers, ponds and snow drifts. The contours are the bare ground |

This is the 5 km land that the crash world runs. If the land is changed to 8 km, the lines change with it.

## How to read it

- **Thin line:** every 5 m of height. **Brighter line:** every 25 m. On flat ground a weak line every 2.5 m.
- **Glowing point:** something burns. Hotter is bigger. The number is how far away it is.
- **Line with teeth:** the frost line. The teeth point to the cold side.
- **Dotted ring:** the edge of his heat range. Beyond it the contours go on, a little weaker, and heat is unknown.
- **Arrow, white dots, six-sided sign:** he, his steps, and the sleeper he found. They stay as before and do not fight the new look. Only their blue tint is gone.
- **Lines are made of dots, with a few slips.** That keeps the rough look he likes.
- **My addition:** a small height on the main tops, three on this screen. Without it a top looks the same as a pit.

## The pictures

**Day, in the coat**

![Day](1_day.png)

**Something burns at the edge of his range.** The map does not say what. This is the strongest picture for me: it gives him a place to go.

![Far heat](3_far_unknown_heat.png)

**The frost line, poor and better clothes**

![Coat](4_frost_line_coat.png)
![Warm clothes](5_frost_line_warm_clothes.png)
![Three clothes](6_frost_line_three_clothes.png)

- With the coat 52% of this screen lies below the line. With warm clothes it is 62%, with the mended suit 86%.
- **The step from coat to warm clothes is hard to see here.** The slopes are steep, so 25 m more height moves the line only a little. The suit is a big change.

**The frost line in the evening, in the mended suit**

![It comes down](11_frost_line_comes_down.png)
![Three choices](12_frost_line_night_choices.png)

- In B the dim line is almost lost between the contours. It would need another look.
- All other night pictures on this page are drawn at midnight, so they have no line.

**A small fire beside a big one**

![Small fire beside a big one](13_small_fire_beside_big.png)

**Machines, a try**

![Machines](8_machines_with_without.png)
![Five machines, full screen](7_machines_five.png)

- **Pro:** the short tail shows where they walk.
- **Con:** in a raid of 38 they are the first thing he sees, and the fires come second.
- **Con:** it breaks a rule he has set. The radar never shows a machine he cannot hear, and legs are heard to 80 m. Here they show to 160 m.
- **Con:** they weaken the rule "a glow means something interesting".
- **My pick: without machines.** If he wants them, only those he can hear.

**The range**

![Range](9_range.png)

- 80, 120 and 160 m are the steps he approved. On this big map 80 m is a small ring.
- **300 m is my idea, not approved.** The third sleeper lies 363 m from this spot, and the nearest one 305 m. So even 300 m reaches none of them.

**Old and new**

![Old and new](10_old_and_new.png)

- **Won:** no blue, real land, and one clear meaning for colour.
- **Lost:** the sweep, the round metal frame and the close view. The old map showed 80 m to each side, this one 600 m left and right and 337 m up and down. Near him it is less exact.
- **The frame:** I left it out because you asked for a black screen. It can come back.

## What this changes in BUILD-RADAR-4

- **Overtaken:** the round glass, the sweep, the colours, the scale, and warmth drawn as ground that warms him. Red machines too, if he picks none.
- **Still good:** M opens it, the game does not stop, he cannot walk, a hit closes it, and the Watcher is never on it.

## Questions for the director

1. **What does the frost line do at night?**
   - A. It is gone all night. **My pick, changed again:** the line is a tool for the day, when height decides. At night only the fires on the map matter. Con: a missing line can be read as "safe", so his warmth bar must tell him.
   - B. The day line stays, but dim. He can plan tomorrow's climb. Con: it still says 125 m, and at midnight he comes back from nowhere. That can kill him.
   - C. It comes down with the evening and is gone by midnight. It looks good, and he sees the night close in. Con: it draws the whole valley as the good side, and the valley kills him too.
     - The sleeper lies on that side, 335 m from his fire: 5.1 minutes there and back, and he is dead before that.
     - The nearest ground 10 m up is 101 m from his fire. There and back with one minute there is 2.5 minutes, longer than his warmth lasts at 21:00.
     - The heights count a slope of 1 in 4, and this valley is flat.
2. **How much land does he see?**
   - A. All contours from the start, as drawn. **My pick:** he can choose a mountain.
   - B. Only land he has come near. More to discover, but the first map is nearly empty.
3. **Machines on the map?**
   - A. None. **My pick.**
   - B. Only those he can hear, to 80 m.
   - C. All in his heat range.

## Checks

- Contrast against the ground round it: he 16.9, his fire 15.0 by day and 13.9 at night, frost line 15.1, a machine 3.4, the contours outside the ring 3.7 by day and 3.1 at night.
- To draw it again: `tools/ui-mockups/ui_map_heat_1.py`. The ground is saved beside this page in `ground_seed1.npz`.
