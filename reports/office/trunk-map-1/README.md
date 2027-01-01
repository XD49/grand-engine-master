# The wreck's trunks stop the machines

Switch `crash.trunks_block`, OFF by default (reports/gate/SWITCHES.md). On top of office/map-read-1. **Compiled only. No run in Unity yet.**

## What was wrong
With `crash.real_logs` on, a trunk of the wreck is a still shape far from him and a real log within 18 m of him. The machines' rules knew only the still shape. Where their map was read while a trunk was a real log, and in the last metres straight to him, a machine could walk through a log he sees. This was found by reading the code; the check is to show it.

## What the switch does
- One rule for every trunk of the wreck he has not touched: its line and thickness, whether it is a still shape or a real log now. It closes cells of the map, stops a machine's body, and a thick one is in the way of a bite.
- Once he cuts or moves a trunk, only the cells round it are read again. A save from before the cut closes them again.
- His own cut or moved wood does not stop them, as before. That is not part of this.

Off, no trunk is under the rule and every new test is skipped. That is by reading; a run with it off is still to come.

## The check
`HudGate.Trunks -hoSeed n`, with `crash.trunks_block,1` in the play set. The trunk comes from the seed's own wreck.
1. Three machines are sent from the other side of a real log: none goes through, at least one comes round it to him.
2. The same with the rule off by hand: the check must see one go through, or it is blind.
3. Trunks go from real to still and back: no cell of the map changes.
4. He cuts it: its cells open. The line gives the ms.
5. A save from before the cut is loaded: they are closed again.

## Also here
The hull check prints every cell that turns its map line red, with the ground's height at the reading and now. **The three cells of the red run on seed 7 are not claimed as mended:** if the ground sank under them, this switch does not help.
