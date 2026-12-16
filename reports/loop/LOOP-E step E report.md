# LOOP-E: the stones, the axe, the bench (first loop, step E)

Branch survival/loop-c, on top of LOOP-D (bbd053c4). Approved calls (Lead 12-17): all five as written, plus "needs a hammer stone" in the help line and the axe onto the first free bar place.

## What it is
- **The stones.** Items/ItemsRig has a new "set by hand" mode. LoopC is a SurvivalValley, not TerrainOne, so ItemsRig could not place anything there before. Loop/LoopCraft lays the frozen stream stand-in 70 m crosswind of the fire, a grey ice band 40 x 3 m. On it go 2 edge rocks on its line, 5 cobbles on the near bar and 3 reed tufts back from it. They are laid again at the start and on every R.
- **The flake.** F on an edge rock with a cobble in the inventory strikes one flake per press, 3 per rock (live), and the cobble is kept.
  - With no cobble, the help line says "edge rock: needs a hammer stone (a cobble from the bar)". There is no popup.
  - A spent rock says "no good edge left".
- **Cobbles and reeds go in by the items' own F path** (ItemsRig.Take, Taken). Reeds stay "reeds" (cord for the sledge); the ITEMS-1 pack still counts them as kindling for its own use.
- **By hand.** The B pack screen now has a small grey "by hand" box with two lines. Each line shows its needs, is grey until the needs are met, and makes the thing on a click:
  - **AXE:** 1 stick + 1 flake (live), no binding. It lands on the first free bar place (Inventory.Add fills the bar first).
  - **BENCH:** puts a ghost at the aim point, 2.6 m ahead; F sets it.
- **The axe in the kit.**
  - "axe" is in the kit while an axe is in the inventory, kept in a per-run copy of the night settings (never the asset).
  - The dig rig's keys stay off, because they clash with the bar and the pack.
  - With the axe as the selected bar thing, the left mouse goes to the dig rig, and WoodAxe chops by its own numbers. Thin dead trees fall at the axe's own Need.
  - A burnt tree with the axe falls in burntAxeStrikes (live, start 3) and still shatters into burnt pieces (they are marked; the bench refuses them).
  - Bare hands work as before (step C).
- **The bench.**
  - It takes benchPieces (live, start 8) pieces of thin DEAD wood carried to the ghost in the hands. A piece must be cold, 4-18 cm thick, at least 0.6 m long and not burnt. F on the ghost sets the hand's piece.
  - A refusal says why in the help line: too short, too thick, burnt, or burning.
  - The ghost also guides the axe's cut ring to 1.0 m pieces (CUT-1b's ICutGuide hook).
  - When full, the bench is built: grey and fixed where it was set.
- **The bench's list.** F on the built bench shows only the next tier, the SLEDGE: big-wood logs lying by the bench, 0 / 4 (live), and cord (reeds), n / 6 (live). Then "not yet: big trees are felled and hauled in the next step". F closes it, and so does walking off.
- **Death and R.**
  - On death, wood drops as itself. Everything else (axe, flakes, cobble, reeds) drops as one grey bundle where he fell, and F takes it back.
  - R resets everything: the inventory, the axe and the kit, the bench, the bundles, and the stones (laid again, taken list cleared).

## Keys
There are no new keys. F gained, in this order: setting the bench ghost, closing the bench's list, the bench (set a piece / list), a dropped bundle, an edge rock (when it is the nearer aim), then the step D order. The left mouse chops only with the axe in the hand.

## Gate (LoopTools.Gate, batch): PASSED, 0 errors, 47 checks ok
Step E beats (step C and D beats unchanged, all ok):
- the walk to the stones: the stream 70 m from the fire, 64 m walked in 34 s on the walker's own autopilot (1.87 m/s)
- F on the edge rock with no cobble: no flake; the help line shows "needs a hammer stone"
- F on a cobble: into the inventory by the ItemsRig F path (the step D note 2 path now gate-tested)
- 3 flakes from one rock, the cobble kept; the 4th strike: "no good edge left"
- reeds stored as reeds
- by hand: the axe line lit; made the axe on place 6 (the first free bar place); sticks 7 -> 6, flakes 3 -> 2; the kit has the axe
- the axe's bar key: the axe in the hand (dig tool Axe)
- a thin dead tree (15 cm butt, 4 m) felled with the axe: 4 strikes = the axe's own need, 6 s
- a burnt tree (9 cm) with the axe: down in 3 strikes (sound wood that thick needs 4), shattered into 18 burnt pieces
- the bench: by hand -> a ghost; F set it 2.6 m ahead; a 0.4 m piece refused ("too short"); a burnt piece refused ("burnt wood is too brittle"); 8 pieces carried to it one at a time -> built
- F on the bench: only the SLEDGE (logs 0/4, cord 1/6); F again closes it
- the reach law matches the live fire's heat at its own kW (see below)
- death: a bundle where he fell (axe, flake), the kit loses the axe; F on the bundle: the axe back
- R: inventory 0, no axe, the bench gone, 10 stones laid again, no bundles

The gate makes the 8 bench pieces (cold dead sticks, 5-8 cm x 1 m) 3 m from the bench, then carries each one in the hands to the ghost. Felling and cutting a tree into eight 1 m lengths is the same axe path, but too slow for the gate.

## Fire size = reach (Lead 4): the proof, no new code
Method: the snow's own reading (air, wind, shelter) with the fire's heat put in as the camp fire's own heat field (its groups, flame caps, feltCPerKw kW / d², the felt cap, the wind's strip), scaled to 5 / 25 / 60 kW. The law is linear in kW under the cap. Checked against the live fire at its own kW: 11.3 / 2.5 C at 2 / 4 m, live and law the same. ColdBody's own rate and health numbers. The trip starts at full warmth and health at the warm radius and walks out and back at the measured walk speed.

air -4.7 C, wind 2.0 m/s (Snowfall), light 1.00; walk 1.87 m/s (measured on the walk to the stones); felt fire law: 2.75 C a kW at 1 m, cap 35 C, the wind's strip
| fire kW | warm radius (lee / crosswind) | out-and-back past it, walking | furthest from the fire | rewarm 0 -> 100 standing 1.2 m lee |
|---|---|---|---|---|
| 5 | 1.4 m / 1.2 m | 148 m out (158 s there and back) | 149 m | 314 s (fire heat 10.7 C) |
| 25 | 3.1 m / 3.0 m | 148 m out (158 s there and back) | 151 m | 45 s (fire heat 29.4 C) |
| 60 | 4.7 m / 4.6 m | 149 m out (159 s there and back) | 153 m | 42 s (fire heat 30.7 C) |

The law against the live camp fire (13.4 kW): 2 m lee: live 11.3 C, law 11.3 C; 4 m lee: live 2.5 C, law 2.5 C;

**What the numbers say (tell-first, per your rule 4):**
- Fire size clearly sets the **warm radius**: 1.4 -> 3.1 -> 4.7 m.
- It also sets **how fast he gets his warmth back** at the fire: 314 s at 5 kW against 42-45 s at 25-60 kW. Above about 25 kW the felt cap (35 C) flattens it.
- It does **not** change **how far out he can go and come back**: 149 / 151 / 153 m. That trip runs on the warmth he carries (full at the start in every case), and the fire only adds the 1.4-4.7 m of its radius.
- So "fire size = reach" holds today as a radius and a rewarm time, not as a trip length.
- I wrote no new code. If you want the trip to grow with the fire, one option is a "fully warmed" store that only a big fire fills (for example, warmth above 100 only within the radius of a fire over N kW). Your call.

## Stills (reports/loop)
- 09_stones_edge_rock: the frozen stream stand-in, edge rocks, cobbles, reeds; the help line "needs a hammer stone"
- 10_by_hand_list: B pack with the BY HAND box (axe lit, bench)
- 11_axe_in_hand: the axe on bar place 6, in the hand; help "hold left mouse: chop"
- 12_bench_ghost_carrying: the ghost with 3 / 8 pieces set (close view: the body is out of frame; the two pieces in front are the refused ones, lying)
- 13_bench_list_sledge: F on the bench: the sledge's needs only
- 14_bench_built: the bench, grey, built where it was set

## Files
- Items/ItemsRig.cs: set-by-hand mode (SetByHand, ClearByHand, ByHand, Aimed); search ByHand first
- Loop/LoopCraft.cs (new): the stones, the flake, by hand, the kit, the chop drive, the bench and its list
- Loop/LoopInventory.cs: F order, reeds id, TakeOne, the bundle, the BY HAND box and the bench list on the HUD
- Loop/LoopRig.cs: BurntIds; burnt trees felled by any means shatter; no bare-hands work with the axe in the hand; help lines
- Loop/LoopSettings.cs: step E numbers (all live)
- Loop/Editor/LoopTools.cs: the scene gets an ItemsRig and LoopCraft; StepE + ReachProof; the death/R beats extended

No FireScene, Terrain, One, LoopScene, Camp, Snow or ValleyNet edits.
