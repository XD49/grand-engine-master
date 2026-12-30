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

## Not proven

- Frame cost with ten small fires: not measured yet.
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
