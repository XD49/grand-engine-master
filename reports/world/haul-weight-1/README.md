# HAUL-WEIGHT-1: hauling by weight

Branch `survival/haul-weight-1`, cut from the play trunk 3ef998a2c. This is step A: what exists and what is missing. Nothing in the game is changed by this commit.
All of it is read from the code; nothing was run for this page.

## Weak points first

1. **Four ways of carrying, four different rules.** Hands: full weight. Dragging: half the weight, and a second slowing on top. Sledge: a small share by friction and slope. Pack: nothing at all below 500 kg.
2. **Weight stops mattering at 50 kg.** The curve is 10 kg = full speed, 30 kg = 0.75, 50 kg = 0.5, then flat. 60 kg and 600 kg feel the same.
3. **The sledge costs almost nothing on flat ground.** Four logs of 20 kg plus the sledge feel like 6 kg, so he does not slow at all.
4. **The sledge counts logs, not kilos.** It holds 4 logs and nothing else, whatever they weigh.
5. **There is no ore, and no rock he can break.** Stones exist only as small cobbles for the pack and as fixed boulders.
6. **Splitting a log loses most of its weight.** A 1 m log of 13 to 40 kg becomes 8 sticks of about 0.25 kg each, 2 kg in all.
7. **Every loose wood piece costs time every frame,** also when it lies still far away. Several loops go through the whole list. This is the 18 to 20 ms the laptop showed at about 1,180 pieces.
8. **The new HUD says nothing about the sledge,** and shows no weight for wood.
9. **The playground does not read numbers.csv.** Only the crash world does.

## What exists today

| Thing | How it works now | Where |
|---|---|---|
| Log, stick, kindling | Real pieces with thickness, length and kg. F takes, Q sets down, hold Q puts all down, G throws | `FireScene/WoodFireHold.cs` |
| Weight of a piece | Real size x 500 kg per m3, plus its water. The 500 is written in two places | `Fire/WoodFire.cs`, `Fire/WoodCut.cs` |
| Tree size | The stem's real shape gives its kg. The axe cuts it into pieces, so a thicker tree already gives heavier logs | `Fire/WoodCut.cs`, `FireScene/WoodAxe.cs` |
| Hands | Up to 40 kg; heavier, or longer than 2.5 m, is dragged | `LoopSettings.carryMaxKg`, `ArmfulSettings` |
| Dragging | Half the weight as load, then x 1 / (1 + pull / 250 N) | `FireScene/WoodFireDrag2.cs` |
| Sledge | Grey boxes, a rope, 4 logs. Made only at the bench (4 logs + 6 reeds). Its load is already plain data with no physics | `Loop/LoopHaul.cs` |
| Sledge keys | F on the front takes the rope, F again lets go. F with a log lays it on, F at the back takes one off | `Loop/LoopHaul.cs` |
| Speed curve | One curve on the walker, fed by hands, drag and sledge. No run above 30 kg | `Move/MoveSettings.cs` |
| The 500 limit | In the playground's own pack only: above 500 kg he walks at 0.6 and climbs at half. It stands aside when the world's pack is there | `Inventory/View/CarrySettings.cs`, `Playground/Pack` |
| Pack weights | A row per item: stone 20 kg, metal 20 kg, coal 10 kg, pickaxe 8 kg, others 1 kg. No ore row | `Resources/CarrySettings.asset` |
| Rock | `cobble` (pack), `edge_rock` and `boulder` (fixed) | `Items/ItemTable.cs` |

## What is missing for his test

1. One rule from kilos to speed for hands, drag, sledge and pack.
2. A curve that keeps falling after 50 kg.
3. A sledge that takes any heavy piece, with a limit in kg, in the playground from the start.
4. Rock and ore pieces, and a source of each to break.
5. The readout "5 logs · 35 kg".
6. Pieces that cost nothing while they lie still.

## What I build in step B

**The switch:** row `haul.by_weight` in numbers.csv, 0 in the play world. The playground sets it to 1. With 0 the old code runs unchanged.

**The rule:** felt kg = kg x the share of the way it is carried. The sum goes through the one curve he already knows.

| Way | Share (stand-ins) | Limit (stand-ins) |
|---|---|---|
| Hands | 1 | 40 kg (today's) |
| Pack | 0.25 | 500 kg (today's) |
| Drag | 0.35 + loose snow + slope, no second slowing | none |
| Sledge | 0.10 + loose snow + slope, its own 15 kg counted | 300 kg |

The curve keeps his three points and goes on: 100 kg = 0.3, 200 kg = 0.15.

**The keys, no new one:** F takes (a piece, the rope, a piece off the sledge). Q puts down (a piece, the rope, a piece on the sledge). Hold F or hold Q does it for all. Today's rule "F takes only, Q sets down" then holds for the sledge too.

**Rock, ore, metal:** the same kind of piece as wood, marked so that it can never warm or burn. Holding, dragging, setting down and loading are then the same code.

## Open, with my pick

- **Should the pack slow him?** My pick: yes, at a quarter of its weight. Today it never does below 500 kg.
- **Sticks from a log.** He said sticks are counted, with no weight in recipes. My pick: leave the lost weight as it is.
