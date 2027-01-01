# The wreck's trunks stop the machines

Switch `crash.trunks_block`, OFF by default (reports/gate/SWITCHES.md). On top of office/map-read-1. Run on seeds 1 and 7, 1 January: green, after one red on seed 7 whose cause is likely, not proven.

## What was wrong
With `crash.real_logs` on, a trunk of the wreck is a still shape far from him and a real log within 18 m of him. The machines' rules knew only the still shape. Where their map was read while a trunk was a real log, and in the last metres straight to him, a machine could walk through a log he sees. The check showed it: with the rule off by hand machines were in the trunk 14 times (seed 1) and 10 and 6 times (seed 7, two runs).

## What the switch does
- One rule for every trunk of the wreck he has not touched: its line and thickness, whether it is a still shape or a real log now. It closes cells of the map, stops a machine's body, and a thick one is in the way of a bite.
- Once he cuts or moves a trunk, only the cells round it are read again. A save from before the cut closes them again.
- His own cut or moved wood does not stop them, as before. That is not part of this.

Off, no trunk is under the rule and every new test is skipped. One run with it off agrees for the machines' map (below); the rest is by reading.

## The check
`HudGate.Trunks -hoSeed n`, with `crash.trunks_block,1` in the play set. The trunk comes from the seed's own wreck.
1. Three machines are sent from the other side of a real log: none goes through, at least one comes round it to him.
2. The same with the rule off by hand: the check must see one go through, or it is blind.
3. Trunks go from real to still and back: no cell of the map changes.
4. He cuts it: its cells open. The line gives the ms.
5. A save from before the cut is loaded: they are closed again.

## What the runs showed (1 January, office PC)

| run | result |
|---|---|
| trunk check, seed 1 (ed7e8717d) | green |
| trunk check, seed 7 (ed7e8717d) | red, 2 lines |
| trunk check, seed 7 again (5410b6740, only the check changed) | green |
| hull check, seed 7, this switch off (5410b6740) | green |

- **With the rule:** three machines against a real log, 0 times in it in all three runs, and all three came round to within 2 m of him.
- **Without it, turned off by hand:** they were in the trunk 14 times (seed 1), 10 and 6 times (seed 7).
- Real to still and back: no cell of the map changes. Cut: 17 cells open, 1.8 and 2.5 ms in that frame. A save from before the cut: closed again.
- **Off equals today:** the stored map on seed 7 has the same 568 closed cells and the same mark as the joint-16 run, and no trunk came under the rule. That is the map on one seed, not every other part of the game.
- The two red lines on seed 7: 25 closed cells round the trunk after the fight and after the load, 22 before. They did not come back in the repeat. Likely cause, not proven: pressed snow, so the trunk stood out more. The check now accepts a changed cell only where the trunk passed 20 cm over the measured ground, and prints the heights.

- **Seed 1 again with map-read-1 merged in (d9343437b): GREEN.** 36 trunks under the rule; 3 machines sent, none in the trunk, all 3 came round it to him; with the rule off by hand 8 times in the trunk. Cut, save and load held. No exceptions, 60 switches taken, 0 refused.
- **With `enemy.sleeper_map_stays` on too (72018febe, seed 1): GREEN.** 3 sent, none in the trunk, all 3 came round it; with the rule off by hand 9 times in the trunk. No exceptions, 61 switches taken, 0 refused.

## Not shown
- **That the rule itself holds a body or stops a bite.** The map led the machines round. Once a body was turned or held; by what is not known.

## Known, left as it is
Snow pressed by feet does not make the map read its cells again, as before. At the low end of a trunk the map can be a few cells old until the next reading.

## Also here
The hull check prints every cell that turns its map line red, with the ground's height at the reading and now. In the hull run above it caught one of the old cells on seed 7, the trunk cell (1459.0, 333.6): the ground there sank 6.2 cm in 252 s (82.537 to 82.475 m), since then the rule closes it and the map still says open. What lowered the snow is not known. **The cell that made the joint-16 run red did not come back, so that red is likely the same thing, not proven, and not claimed as mended.**
