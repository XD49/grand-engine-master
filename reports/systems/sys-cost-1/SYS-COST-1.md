# SYS-COST-1: what each building costs

24 December. Picture: `SYS-COST-1_sheet.png`. Sums: `sums.py`. Nothing here was run in Unity.

## 1. Weak points first

1. **Trips are the wrong test for wood.** Every wood building here fits in one pack. A full free pack holds 245 sticks.
2. **The real cost is chopping.** One big tree takes about 3.9 minutes and gives 48 sticks. That is my sum from the code's numbers, not a timed run.
3. **Splitting at the tree makes hauling logs pointless for building.** A log weighs 200. The 8 sticks inside it weigh 16. Logs still matter for fires, the turret and the sledge.
4. **Two prices are in force and they disagree.** The director said yes to 6 sticks a wall on 12-18. The code uses 3. The Lead proposed 2 on 12-20, and I found no answer to it.
5. **At 6 sticks the first hut does not fit in a day.** It takes 22 minutes, and the day has 20 minutes of light.
6. **The stone wall cannot be built today.** Mining is not designed. Its price is for later.
7. **The fence box has no price of its own.** The 12-20 park note says a floor resting on walls replaced it. I priced the same shape from walls and floors.
8. **The hut is for day two, not the crash day.** Decided 12-22: the first night is the wreck, and trees come on day two.
9. **50 m to the trees is the Lead's test distance, not a measured one.** The code's default is 125 to 145 m. At 130 m each row in section 3 grows by 1.6 minutes.

## 2. The table

Weights are on the 500 scale: stick 2, kindling 0.5, loose stone 2, stone block 20. The kit takes 9, so 491 is free. A trip is 50 m out and 50 m back, about 1 minute in 0.2 m of snow.

| | **Cost (my pick)** | In the code today | Weight | **Trips, full pack** | One full pack builds |
|---|---|---|---|---|---|
| **Campfire** | 3 loose stones, 2 sticks, 3 kindling | Stone slab: 3 stones. The fire: any wood | 11.5 | **1** | 42 |
| **Bench** | 12 sticks | 12 sticks | 24 | **1** | 20 |
| **Lean-to** | 24 sticks | 21 long pieces, up to 2.4 m | 48 | **1** | 10 |
| **Wood wall piece** | 2 sticks | 3 | 4 | **1** | 122 |
| **Floor or roof piece** | 1 stick | 2 | 2 | **1** | 245 |
| **Stairs** | 2 sticks | 3 | 4 | **1** | 122 |
| **Fence box, 2x2** | 12 sticks (4 walls, 4 floors) | 20, from its pieces | 24 | **1** | 20 |
| **Stone wall piece** | 3 stone blocks | Not built | 60 | **1** | 8 |

**Bigger things made of these**

| | Cost | Weight | Trips |
|---|---|---|---|
| **First hut** (section 3) | 60 sticks | 120 | 1 |
| **Wood wall, 10 m long, 2 high** | 40 sticks | 80 | 1 |
| **Stone wall, 10 m long, 2 high** | 60 blocks | 1200 | **3** |
| **The hut with stone walls** | 66 blocks, 16 sticks | 1352 | **3** |

**So wood costs chopping, and stone costs hauling.** That gives the sledge a building job, and stone a different feel from wood.

## 3. The first shelter in one day (day two)

**The hut:** 4x4 cells outside, 2 walls high, one doorway, a roof. That is 22 wall pieces and 16 roof pieces. Inside it is about 2.6 x 2.6 m.

The sum adds the bench and the campfire. Trees are 50 m away.

| Price: wall / floor | Sticks | Big trees | Stone axes used | Time | Share of the 20 min of light |
|---|---|---|---|---|---|
| **6 / 6** (12-18) | 243 | 5.1 | 5 | 22 min | 109% |
| **3 / 2** (code) | 113 | 2.4 | 3 | 11 min | 57% |
| **2 / 1** (Lead 12-20, my pick) | 75 | 1.6 | 2 | **8 min** | **41%** |

- **Why 2 / 1.** Under half the light goes to the hut. The rest is left for food, firewood and one look around.
- **3 / 2 also fits,** and takes a bit more than half the light. It is the choice if 2 / 1 plays too easy.
- **A 6x6 floor on four poles, two high,** costs 52 sticks at 2 / 1, 96 at 3 / 2 and 264 at 6 / 6. He asked for prices that let us "build a lot of cool things".
- **Sticks found on the ground** are not counted. They make every row a little shorter.
- **Each new axe costs 1 stick and 1 stone.** Making them is not in the time.
- **The time has no fights, no firewood and no search for the tree.**

**The lean-to stays the quick one.** 24 sticks is half a tree, about 2 minutes of chopping. It blocks wind on one side only.

## 4. What is decided, what is mine

| | |
|---|---|
| **Decided** | Three kinds of wood: log, stick, kindling. 6 sticks a wall, floor or roof cell (Lead's first number, his yes on 12-18). 1 m of log gives 8 sticks. 1 stick gives 3 kindling. A stack is 50. The slab goes under the fire. Wood wall first, stone later. Stair shape and floor reach. The bench costs sticks |
| **In the code, never confirmed by the director as a price** | Bench 12. Slab 3 stones. Wall 3, floor 2, stairs 3 |
| **Lead's proposal, not answered** | Wall 2, floor 1, stairs 2 |
| **Mine** | Lean-to 24 sticks. Campfire's 2 sticks and 3 kindling. 3 blocks a stone wall piece. Every time in section 3 |

- **The campfire price never blocks a fire.** Loose wood and a match still burn anywhere. The stones only make it a camp with a building grid.
- **The lean-to price changes something decided on 12-12:** it was a shelter filled with real pieces of wood. Long poles are no longer a kind of wood, so sticks are the simple way.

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

1. **Wall 2 sticks and floor 1, in place of the 6 and 6 of 12-18? And stairs 2?** My pick: yes. The first hut then takes a bit under half the light of one day.
2. **Lean-to from 24 sticks, in place of long poles?** My pick: yes. One kind of wood for all building.
3. **May he split logs at the tree and carry only sticks?** My pick: yes. Wood then costs chopping, and stone is the heavy one.
