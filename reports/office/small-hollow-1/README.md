# A small fire melts a small hollow (30 December 2026)

**A burning stick or a torch lying on snow now melts a small, soft, round hollow and sinks into it. Today it opens a hole a metre wide at once.** As the fire gets hotter, the hollow turns into today's fire pit without a jump. It is behind `fire.small_hollow`, OFF. With it off nothing changes. How to turn it on: `reports/gate/SWITCHES.md`.

The home Lead's snow call (`SnowPrints.PressBowl`) draws the hollow in the fine snow layer. This branch only calls it.

## Proven

**By unit tests, on the game's own snow**
- Off, the snow is the same as today, cell for cell.
- A fire goes over into a pit at 2.5 kW. The largest move of the drawn snow in half a second is 10 mm down and 13 mm in half width.
- Planted fault: turned over all at once, that step is 399 mm and the check fails.
- A fire he left and a fire he stood by give the same hollow. A load reads it back. New snow still fills it.

**In the play world (seed 1, 14 cm of loose snow)**

| What | Result |
|---|---|
| A burning stick, off | a hole of 0.50 m radius at once, growing |
| The same stick, on | a hollow of 0.35 m radius, 14 cm deep after 60 s; the snow 0.8 m off stands |
| The stick in it | lies on its floor, never more than 2.9 cm over the drawn snow |
| A torch laid down, and one thrown | both get such a hollow and lie 0 to 3.9 cm over the snow |
| A fire fed a stick every 20 s | turns into a pit over a minute; largest step 6 mm down, 17 mm in half width |
| A stick that burned 40 s while he was away | 13 cm deep against 14 cm near him, same width; it lies on the floor a second after he is back |
| Save and load | the hollow does not move, the sticks still lie in it |

In play the fed fire jumped from 1.2 to 6.2 kW when the second stick caught, so it began to turn there and not at exactly 2.5 kW.

## Frame cost with ten small fires

Measured alone on the office PC, 30 December, `HudGate.HollowCost`: ten fires, the switch off and on in turn, four times each. Before the mend `6d6474ceb`, after it `4b0a2cccb` (fires lit together press their hollows in turn, `5f8c3e46c`).

| ms | off, middle | on, middle | off, 1 in 100 over | on, 1 in 100 over |
|---|---|---|---|---|
| Before | 9.64 | 9.85 | 19.6 | 24.9 |
| After | 9.67 | 9.91 | 18.6 | 20.7 |

So the switch costs about 0.2 ms on a middle frame, as before, and 2.1 ms on the slowest 1 in 100, down from 5.3. Before, 85 of the 93 slowest frames were ones that built the drawn snow again; after, none. The tiles built at once went from 54 at most to 22. Tests of the mend (`5f8c3e46c`): 274 passed, 0 failed, 8 skipped.

## Not proven

- The frame cost is one run of each commit, in the editor on the office PC.
- Snow much deeper or thinner than 14 cm, steep ground and ice were not tried in the play world.
- In the play check he was kept warm and well, machines were off and the weather was clear.

## Different from the pick

The pick was a hollow growing from 0.1 to 0.25 m radius. A stick is 0.7 m long and would lie across that like a bridge. So the hollow is as wide as the wood burns: 0.35 m for a stick, 0.25 m only for a stub.

## Numbers, all stand-ins

`fire.hollow_kw` 2.5, `fire.hollow_start_m` 0.1, `fire.hollow_m` 0.25, `fire.hollow_grow_s` 180, `fire.hollow_sink_s` 60, `fire.hollow_edge_m` 0.15, `fire.hollow_hang_m` 0.06, `fire.hollow_to_pit_s` 60.

## What the director should look at

1. Drop a burning stick on snow and watch it for a minute. Is the hollow the right size, and does it sink at the right speed?
2. Keep adding sticks. Does the turn into the big pit look natural?
3. The hollow is warm pink inside by day, from the stick's own light. Is that right?

## The square line round the hollow (30 December)

The line is not made by the hollow. One footprint pressed on untouched snow draws the same square with every switch off. Check: `HudGate.HollowSquare`; pictures in `office-stills/small-hollow-1/square`, `overview_contrast_up.png` shows ten of them side by side.

There are two faults, both in the snow drawing in Core, which this branch does not touch:

1. **The line by day** is a shadow. Where the fine snow layer takes over, the ordinary ground's points are sunk 0.3 m (`GroundChunks.cs:487`), and that sunken edge still casts a shadow. With the ground pieces casting none, or the sun's shadows off, the line is gone. With the fine layer casting none it stays. The drawn snow itself fits exactly there: 0.00 mm apart at every shared point, for the footprint, the bare bowl and one stick after 60 s.
2. **The dark dashes** come only with the big pit. Under 1 mm apart when the hollow has just become a pit; a minute later up to 6.4 mm, at 48 of 72 points between the fine layer and the ground and at 57 of 1626 between fine tiles.

Real walking draws it too: eleven real footprints, every switch off, have the line along both sides (`back2/steps_day.png`, `back2/overview.png`).

The pink in the old `4_he_was_away_day` is the light of a fire that still burns. Its flames were missing because the check had put him back 138 m up in the air: flames turn to the game's camera, and that one was far above. Put back on the ground, the flames stand from the first second, with the switch off and on (`HudGate.HollowBack`; pictures in `back2` and `final`).

After the merge of trunk `923c1fb4a`: `HudGate.Hollow` passed with 0 errors; unit tests 436, passed 428, failed 0, skipped 8.
