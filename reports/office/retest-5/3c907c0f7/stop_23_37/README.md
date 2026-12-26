# The cw30 stop near (23.0, 37.6), seed 1: the window run

- Game: survival/sleeper-1 @ 3c907c0f7.
- Test: `Stop70` @ b435ee23f (office/retest-5). 0 errors.
- Lines: `runlines/stop_run1.txt`, scrubbed. The test's own log: `stop.txt`.

## FORCED

- placed 12 m north of the stop at each try, on the line from sleeper 1, coming from his side
- the rifle in his hands from the start, as in cw30
- warmth held at 70 or more and health at 85 or more every frame
- the clock at midday
- with the core: put in the pack by the sleeper's own GiveCore; the raid NOT started
- input by the test's keyboard and mouse; walking, no Shift

## The tries

At the stop: W alone 10 s (the mouse still). If not 3 m past the stop toward home: Space with W held. Then A or D 1.5 s and W 4 s. The gate's own Space and 60° turn is not used.

| try | core | line | stop | W alone 10 s | Space | side step | result |
|---|---|---|---|---|---|---|---|
| 1 | yes | 0.0 | (22.8, 37.5) after 23.4 s | 8.10 m on | - | - | FREE by W alone |
| 2 | yes | +0.5 m | none | - | - | - | walked through |
| 3 | yes | −0.5 m | (22.7, 37.6) after 23.0 s | 7.16 m on | - | - | FREE by W alone |
| 4 | no | 0.0 | **(23.2, 47.0) after 5.2 s, 9.4 m before the stop** | **0.00 m** | 1.52 m on | D: 0.54 m sideways, then 1.91 m on in 4 s | moving again; not 3 m past the stop in the time |
| 5 | no | +0.5 m | none | - | - | - | walked through |
| 6 | no | −0.5 m | (22.7, 37.6) after 23.0 s | 7.32 m on | - | - | FREE by W alone |
| S | yes | 0.0 | (22.8, 37.5) after 23.4 s | 8.31 m on | - | - | FREE by W alone, so S was not reached |

## The ground at the stop

- 22–25° under him. Ahead: 50° at 0.5 m and 43–47° at 1 m. It rises 0.36–0.38 m at 0.5 m and 0.50–0.59 m at 1 m.
- The game: refused False, kind FrozenSoil or Rock, not sliding or scrambling.
- The controller: grounded, collision Sides + Below, slope limit 55°, step 0.30 m.
- Truly touching his own capsule (+0.05 m): only the Chunk 7,7 ground collider. No wreck and no rock object.
- Stills (midday): `try1_behind.png`, `try1_side.png`. He stands waist deep in a channel of water at its south end, before a snow lip at hip height.

## The hang in try 4

- At (23.19, 10.58, 46.98), in the same channel, on 25° snow (the game said 11.6°, FrozenSoil).
- Not refused; grounded; collision Below only. Nothing ahead at 1.0 or 1.6 m high.
- W held 10 s: he did not move. Space got him on.
- Try 1 had the same start and line and did not hang there.

## Limits

- This way in runs down the water channel. cw30's walker avoids water, so cw30 may have come in beside it; cw30's exact line is not known.
- That S backs him out is not shown.
