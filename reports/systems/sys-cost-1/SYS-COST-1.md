# SYS-COST-1: what each building costs

24 December. Picture: `SYS-COST-1_sheet.png`. Sums: `sums.py`. Nothing here was run in Unity.

## 1. Weak points first

1. **Trips are the wrong test for wood.** Every wood building here fits in one pack. A full free pack holds 245 sticks.
2. **The real cost is chopping.** One big tree takes about 3.9 minutes and gives 48 sticks. That is my sum from the code's numbers, not a timed run.
3. **Splitting at the tree makes hauling logs pointless for building.** A log weighs 200. The 8 sticks inside it weigh 16. Logs still matter for fires, the turret and the sledge.
4. **The first hut takes more than half the light** at the decided price: 11.6 of 20 minutes. With a tree far off, or a fight, there is little left of the day.
5. **The stairs were not on his card.** The 3 sticks are the code's price, and I keep it.
6. **The stone wall cannot be built today.** Mining is not designed. Its price is for later.
7. **The fence box has no price of its own.** The 12-20 park note says a floor resting on walls replaced it. I priced the same shape from walls and floors.
8. **The hut is for day two, not the crash day.** Decided 12-22: the first night is the wreck, and trees come on day two.
9. **50 m to the trees is the Lead's test distance, not a measured one.** The code's default is 125 to 145 m. At 130 m the hut takes 13 minutes.

## 2. The table

Weights are on the 500 scale: stick 2, kindling 0.5, loose stone 2, stone block 20. The kit takes 9, so 491 is free. A trip is 50 m out and 50 m back, about 1 minute in 0.2 m of snow.

| | **Cost** | In the code today | Weight | **Trips, full pack** | One full pack builds |
|---|---|---|---|---|---|
| **Campfire** | 3 loose stones, 2 sticks, 3 kindling | Stone slab: 3 stones. The fire: any wood | 11.5 | **1** | 42 |
| **Bench** | 12 sticks | 12 sticks | 24 | **1** | 20 |
| **Lean-to** | 24 sticks (decided) | 21 long pieces, up to 2.4 m | 48 | **1** | 10 |
| **Wood wall piece** | 3 sticks (decided) | 3 | 6 | **1** | 81 |
| **Floor or roof piece** | 2 sticks (decided) | 2 | 4 | **1** | 122 |
| **Stairs** | 3 sticks (the code's price) | 3 | 6 | **1** | 81 |
| **Fence box, 2x2** | 20 sticks (4 walls, 4 floors) | 20, from its pieces | 40 | **1** | 12 |
| **Stone wall piece** | 3 stone blocks | Not built | 60 | **1** | 8 |

**Bigger things made of these**

| | Cost | Weight | Trips |
|---|---|---|---|
| **First hut** (section 3) | 98 sticks | 196 | 1 |
| **Wood wall, 10 m long, 2 high** | 60 sticks | 120 | 1 |
| **Stone wall, 10 m long, 2 high** | 60 blocks | 1200 | **3** |
| **The hut with stone walls** | 66 blocks, 32 sticks | 1384 | **3** |

**So wood costs chopping, and stone costs hauling.** That gives the sledge a building job, and stone a different feel from wood.

## 3. The first shelter in one day (day two)

**The hut:** 4x4 cells outside, 2 walls high, one doorway, a roof. That is 22 wall pieces and 16 roof pieces. Inside it is about 2.6 x 2.6 m.

The sum adds the bench, the campfire and the stone axes he wears out. Trees are 50 m away.

| | Hut at **3 a wall, 2 a floor** (decided) |
|---|---|
| **Sticks** | 98 hut, 12 bench, 3 campfire, 3 for axes: **116** |
| **Big trees** | 2.4 |
| **Stone axes used** | 3, each 1 stick and 1 stone |
| **Chopping** | 9.3 min |
| **Walking and placing** | 2.3 min |
| **In all** | **11.6 min, 58% of the light** |
| **With the trees at 130 m** | 13 min, 66% |

- **What is left:** about 7 to 8.5 minutes of light for food, firewood and one look around.
- **Not in the time:** fights, firewood, looking for the tree and the moment it takes to make an axe.
- **Sticks found on the ground** are not counted. They make it a little shorter.
- **A 6x6 floor on four poles, two high,** costs 96 sticks: 2 big trees, 8 minutes of chopping.
- **The prices he did not take:** 6 and 6 is 22 minutes, 2 and 1 is 8. (Both without the axes' sticks.)

**The lean-to stays the quick one.** 24 sticks is half a tree, about 2 minutes of chopping. It blocks wind on one side only.

## 4. What is decided, what is mine

| | |
|---|---|
| **Decided, 24 Dec** | **3 sticks a wall, 2 a floor or roof.** This replaces the 6 of 18 Dec. **Lean-to from 24 sticks. He may split logs at the tree and carry only sticks** |
| **Decided before** | Three kinds of wood: log, stick, kindling. 1 m of log gives 8 sticks. 1 stick gives 3 kindling. A stack is 50. The slab goes under the fire. Wood wall first, stone later. Stair shape and floor reach. The bench costs sticks |
| **In the code, never confirmed by the director as a price** | Bench 12. Slab 3 stones. Stairs 3 |
| **Mine** | Campfire's 2 sticks and 3 kindling. 3 blocks a stone wall piece. Every time in section 3 |

- **The campfire price never blocks a fire.** Loose wood and a match still burn anywhere. The stones only make it a camp with a building grid.
- **The lean-to price replaces a decision of 12-12:** it was a shelter filled with real pieces of wood. Long poles are no longer a kind of wood, so sticks are the simple way.

## 5. How the time was counted

- One big tree: 50 strikes to fell, 6 logs, then 11 strikes a log to cut and split. That is 116 strikes.
- A strike takes 1.5 s and 2.25 of 100 stamina. With rests that is 2 s each. (The first version used 4, which is the bare fist's default. The Checker found it.)
- **I use 6 logs a tree, not 8.** The gate run of 12-18 got 6, and the Lead accepted it. SYS-CARRY-1 said 8 and is corrected.
- The stone axe breaks after 120 strikes, and splitting counts too. So it lasts about one tree. A new one costs 1 stick and 1 stone.
- Placing is counted at 2 s a piece, my guess.

## 6. Not verified

- No run in Unity, and nothing timed by a player.
- That the hut keeps him warm. Walls block wind in the code. I did not check what a roof does.
- Which big tree the current world puts nearest to a camp.

## 7. Questions for the director

Nothing is open on this page. He answered all three on 24 December.
