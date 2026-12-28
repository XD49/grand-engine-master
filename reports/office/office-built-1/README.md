# OFFICE-BUILT-1: what he decided and what is not in the play build

Decisions dated 16 December or later, checked against `survival/sleeper-1` 3ef998a2c. 29 December. Read only; nothing was run or played.

**Weak points first**
- "Not built" rests on word searches. Code under an unexpected name can be missed, most of all on side branches.
- "Built" means the code is there and is reached in the play build. Nobody looked at the screen or listened.
- Play build = the menu "GE > Play the sleeper world". Pressing Play on the bare Survival_Loop scene gives less.
- Two helpers read the notes. The Office Lead checked at the source: ice blue, the pack weight, "seen poorly", the charger's vent, the pile switch, how long dead machines stay, the restart, and which branches merge.
- Sizes are guesses. Left out as ordered: the crash rebuild's layers, the 12 km world, biomes.

The full lists, with every BUILT line, his words, dates, places and searches:
- [PART-A-H.md](PART-A-H.md): notes A to H. 50 built, 11 partly, 25 not built, 3 disagree, 7 unsure.
- [PART-I-Z.md](PART-I-Z.md): notes I to Z. 43 built, 9 partly, 26 not built, 2 disagree, 8 unsure.
- Do not add the two up: the same thing often stands in both. The tables below have each thing once. "A-N5" = item N5 in PART-A-H; "Z-N3" = item N3 in PART-I-Z.

## 1. Made already, on a branch: do not build again
"Clean" = merges as text into 3ef998a2c, tested today. It does not say that it works.

| What he decided | Branch | Merge | Item |
|---|---|---|---|
| Craft slice: wreck metal, bench, clothes, ammo | survival/craft-slice-1 | clean, in order 7 | A-N3, Z-P7 |
| No snow under a roof | survival/roof-1 | conflict, in order 7 | A-P2 |
| Camera in tight spaces | survival/cam-tight-1 | clean, in order 7 | A-P3 |
| Fire words with tonight's wind | survival/fire-words-1, log-side-1 | clean, in order 7 | A-P5 |
| Full map on M | survival/map-1 | clean, off by default | A-N8, Z-N5 |
| Machines pile up to climb (a try) | survival/swarm-pile-1 | clean, off by default | Z-N4 |
| Keep the land on restart | survival/land-keep-1 | clean | |
| View closes while watched, spawn follows the light | survival/raidlight-1 | conflict, off by default. Touches the raid he called fun | Z-N2 |
| Normal walk without the gun | survival/walk-unarmed-1 | conflict. Changes how his body moves | Z-N1 |
| Interesting things to see on the way (placeholders) | survival/beat-place-1 | conflict | A-N12 |
| Charger's weak point at the back (a try) | coder4/charger-back-1 | not tested | Z-N3 |
| Eating, fed state, using an injector | coder4/food-2, and Playground/Food | not tested | A-N1, Z-N7 |
| Swimming costs stamina, going under, current | survival/water-1b | not tested | Z-N14 |
| Vehicles | coder4/veh-1, veh-2 | not tested | A-N24 |

## 2. Not built or half built, small, no crash code

| What | Now | Touches something he played? | Item |
|---|---|---|---|
| Machines glow ice blue only (28 Dec: "The enemy use only Ice blue for their glowy energy source..") | orange: SwarmRig.cs:999, SwarmBreaker.cs:77, SwarmSleeper.cs:152 and 181 | their look, not what they do | A-N5 |
| Over 500 weight he walks slowly, no run, jump or dodge | weight is counted and the sign shows, nothing happens; the rule is only in Playground/Pack/PackLoad.cs | walking, only over 500 | Z-P1 |
| Blizzard and trees help hide him from the Watcher | "seen poorly" exists (GazeRig.cs:62), nothing sets it | makes hiding easier | Z-P3 |
| Wind grows with height, 20 to 50 m | an older, weaker rule | cold high up | A-P6 |
| Dead machines stay after the fight | sink after 8 s (SwarmRig.cs:49) | look, and frame cost not known | Z-N12, A-N19 |
| A tumble hurts by speed | costs him nothing in the play build | climbing ("approve for now") | Z-N13 |
| Sleeper ice in four steps | only gets clearer; needs art | raid look | A-N6 |
| The axe always swings | refused when the aim is out of reach | the axe he approved: ask first | A-P1 |
| Climbing gear to find or make | only a playground test key gives it | WHERE it is found is not decided | A-N4, A-P7 |

## 3. Not built, a day or more, no crash code
- Carried flashbang (A-N2, Z-N9). Thrown flare that pulls machines (Z-N8).
- Drop grades and colours, a light on each drop, ammo drops (A-N7, Z-P4; the search part is crash code).
- Bench as icons in tabs (A-N10). First ammo at the bench (Z-N22, in the craft slice).
- Building in the world: walls, hearth, stairs, columns, floor, roof (A-N9, Z-N25, Z-N26, Z-N23). Code exists, only in the build test scenes.
- One hauling system, bodies brought home (A-N19). Water kills small machines, ice breaks and grows back (Z-P5, Z-N15).
- Binoculars and scan read-out (Z-N10). Scouts that call the Watcher (Z-N18). A big swarm one (Z-N11). Brute (A-N25).
- Second gun, mods, levels, elements (Z-N21, A-N22). Balance tiers and co-op (A-N23).
- Real save game (Z-P8). Sleep (A-N18, old). Smoke indoors (A-N20). Falling stone, then oil (Z-N16).
- Clothes seen on the body, mast, cliff loot (A-N16, A-N14, A-N13): art and land.

## 4. Not built, and it is crash code (Coder 3)
Sleepers come back at a new place (Z-N6). The pilot's look (A-N15). The wreck cut up with the axe, new wrecks over time (Z-N24). The Watcher as a tower (Z-N17, waits).

## 5. By the notes, wait until he has played the combined world
The raid that never ends (Z-P2), the F12 raid test (Z-N19), one raid curve (Z-N20), the Watcher tower (Z-N17), own behaviour per enemy type (A-N21).

## 6. Note and code disagree (no judgement)
- **Death: settled, no clash.** CORRECTED 29 Dec: his decision of 25 Dec (first-gun-rifle-and-restart) is back at the wake-up spot, same world, everything fresh. It replaces the bed note of 19-20 Dec. The code is right (A-B37). The first version of this page missed it.
- **Swarm size.** He decided 80 alive, 20 hunters, 5 biters (19 Dec). numbers.csv has 40, 12, 3, a Lead preset of 20 Dec. He played the raid with the smaller numbers and called it fun. Ruled by the home Lead 29 Dec: the sheet stays.
- **A machine's bite.** "One number" for patrol and raid (25 Dec). Health is one row; bite is 14 in the raid and 8 on patrol. The note may mean the bite time, which is one.
- **Axe wear.** The axe wears out. The note says "Guns do not wear out" and puts the axe in the weapon system; it does not say if the axe counts.
- **Old notes only.** The climb angle in free-climb-by-gear is out of date (the newer note and the code agree), and a comment in LoopCraft.cs:22 is wrong about the sledge.

## 7. For the office Coder, if it has a free day after the gate and the merges
By your rule (small, no crash code, no liked behaviour): **A-N5, ice blue glow, behind a switch that is off.** It changes only the look. Machines he has already played would look different, so he should turn it on himself first.
