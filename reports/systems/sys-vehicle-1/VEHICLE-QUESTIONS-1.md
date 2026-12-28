# VEHICLE-QUESTIONS-1: what the director still has to decide

Systems, 24 Dec 2026. For the director, through the Lead.

**Answered, 24 Dec: he said yes to all five questions in section 2.** Each one below is now decided at the price written under it. Section 3 still waits until he has driven.

Picture: `VEHICLE-QUESTIONS-1_sheet.png`. The full design is `SYS-VEHICLE-1.md`. Numbers come from `sys_vehicle1_sim.py`, and all of them are first tries.

SYS-VEHICLE-1 lists 23 rules he was never asked about. This page sorts them:
- **Five to decide now.** They change the shape of the game.
- **Six to decide after he has driven.** Asking now would be guessing.
- **One group waits for the first turret.**
- **Seven I would just do.** Four follow from what is decided. Three are my own small rules.

## 1. Cons first

- **He has not driven anything yet.** The vehicle playground exists, but it waits for the one body and the one HUD. So even these five answers are given without feel.
- **Two of the four test vehicles get stuck when they pull the sledge** (Coder 4's `tow.txt`). The hauler stops after 23 m on a 12 degree slope in loose snow. The hauler is the one that should pull. It needs more pull before he drives it.
- **Most answers lean on coal, and coal mining is not designed.** Until it is, every engine runs on logs, the poor fuel.
- **No vehicle climbs a mountain.** The monorail that did was replaced on 27 December. The first ones only help on low ground.
- **How much of the map a sled can reach is not measured.** If it is little, questions 2 to 4 matter less.

## 2. Decided, 24 Dec

### 1. Is the last step a hanging monorail instead of the ground train?

**Replaced on 27 December: no.** The one shared rail lies on the ground, with a toothed track where it is steep. What follows is the answer of 24 December.

**Then decided: yes.** It is the only one that climbs, and the goal of the game is up.

| | Ground train (approved 5 Dec) | Hanging monorail (his idea, 23 Dec) |
|---|---|---|
| Steepest | Nearly flat | 40 degrees |
| 600 m up | Cannot | 3 min. On foot 17 |
| Work | Track and flat ground | A pylon each 30 m: 74 for 2.2 km |
| Fight | Machines attack the wagon he rides | Machines attack the pylons near him |

- **What a yes costs:**
  - He loses driving over the enemy, and very long trains.
  - The cars carry small loads.
  - 2.2 km takes 148 loads of stone and steel, or 13 crawler trips.
  - One broken pylon stops the whole line.
- **What a yes also means:** he must climb the line on foot first, to place the pylons.

### 2. Does each vehicle bring home the part for the next one?

**Decided: yes.** Sledge, motor sled, crawler, then rail (on the ground since 27 December). The part is always too heavy to carry.

- The sledge brings the track drive. The sled brings the heavy engine. The crawler brings the rail wheels.
- **What a yes costs:** each engine vehicle also takes metal and one core of its tier. And he cannot skip a step. If he hates the sled, he still needs it once.

### 3. Are modules changed only at home?

**Decided: yes.** Then he plans the trip before he leaves.

- **What a yes costs:** a wrong choice lasts the whole trip.
- A gun can still be lifted out of its mount anywhere.

### 4. Does a running engine draw machines, as a fire does?

**Decided: yes.** Machines already go for heat, so it needs no new rule. Speed then has a price.

- Noticed from 40 m. With the heater on, 60 m.
- Switched off, it goes cold and quiet.
- **What a yes costs:** he can never drive in peace near machines.

### 5. Do fires at home want coal too?

**Decided first: yes, as a comfort only. Replaced on 24 Dec: one crate of coal lasts three nights.** The wood fire keeps the plan he approved to try: about two feedings a night.

- **Changed after his yes:** the card and its picture showed a coal heater that burns until morning. SYS-COAL-1 then proposed less. **Approved on 24 Dec instead: one crate of coal burns three nights (SYS-COAL-2).** That replaces the answer above.
- **Today in the code a log burns 50 minutes,** so the night feeding is already gone.

- **What a yes costs:** a heater that burns until morning would end the night feeding. That small job is part of the tension.
- Coal opens together with stone: same pickaxe, same rock face.

## 3. Decide after he has driven

My answers are what the playground should start with.

| | Question | My answer to start with | What to watch for |
|---|---|---|---|
| 6 | Does a cold engine need time to start? | Yes. Cold 25 s, warm 5 s | Tension, or only waiting? |
| 7 | How many seats? | Sled 2, crawler 4 | Does the second seat have something to do? |
| 8 | What does each module take from him? | Rack, plating and gun mount: weight. Heater and light: he is noticed | Does he feel the loss, or only read it? |
| 9 | How many free places? | 1 to 4, by rarity. Modules have levels, like guns | Is it a choice, or does everything fit? |
| 10 | Is there a truck on wheels? | Not yet. It stays a test. See below | Does he want it for its speed? |
| 11 | Does a skill level limit which vehicle he may drive? | No. See below | Does driving need something to grow in? |

**The truck (10).** It is the fastest of the four in Coder 4's test, and it drives well on packed snow.

| Where | What it did |
|---|---|
| Packed snow | 13.3 m/s, and up 25 degrees |
| 30 cm of loose snow | 7.4 m/s |
| 60 cm of loose snow | Mostly stuck: 20 m in 14 s |
| Loose slope, 15 degrees or more | Does not get up |
| Towing on a loose slope | Loses grip |

- It is faster than the 10 m/s I set as the limit for the sled. Too much speed skips the cold and the map.
- It would pay only on packed roads. The four steps already cover the rest.

**The skill level (11). My answer goes against his own system, so he must decide it.**
- He wants vehicles on the same system as the weapons.
- For weapons he decided a skill level per type, raised by use. It limits which gun he can use.
- **Why I would leave it out:** the heavy part he must bring home is already the lock. A second lock would mean driving around only to raise a number.
- **What a no costs:** driving well earns him nothing, while shooting well does.
- **In co-op:** a new player can drive a friend's crawler on the first day.

## 4. Decide when the first turret is built

- How a mount changes a gun: slower turning, 14 m of sight, 3 magazines.
- How long fuel lasts: a log 2 min 30 s, coal 10 min. A night is 10 min. It holds 2 loads.
- On logs it turns and fires at half speed.
- A wooden wall holds small machines, but not a wall breaker. Stone does. This is my own proposal.
- The rest of the turret list is in SYS-VEHICLE-1, section 4b.

My answer: start with these numbers and change them in play.

## 5. I would just do these

**He only needs to say no.**

**These follow from something already decided:**

| Rule | It follows from |
|---|---|
| A higher level gives pull. The top speed never rises | Modules never add speed. I use the same rule for levels. With more pull, a loaded sled does go faster, up to the same top speed |
| Machines never drop a vehicle or a module | Each machine drops one named part (confirmed by the Lead, not in the director's own words) |
| The crawler breaks pond ice, the sled crosses | The approved ice plan. At a 6 cm edge the sled crosses only alone: with one small machine within 4 m, the ice breaks |
| When something falls short, the game shows why | Every action gets an answer he can see or hear |

**These are my own rules.** They are small, so I would try them and let him judge in play:

| Rule | Why |
|---|---|
| It never breaks down by chance. He always sees the cause | A breakdown from nowhere feels unfair |
| Only whole loads go in the tank, no sticks | One free pack holds sticks worth 30 logs. The sledge and the rack would lose their job |
| Oil is the third fuel. It goes farthest, but it burns if hit | "Coal or better" leaves room for one better fuel. He did not name oil |

## 6. Where the 23 rules went

| Rule in SYS-VEHICLE-1, section 9 | Here |
|---|---|
| 1, 2 | Question 2 |
| 3, 6, 8, 12, 14, 17 | Section 5 |
| 9 | Question 11 |
| 23 | Section 5. Where a wood wall fails is in section 4 |
| 4, 16 | Question 9 |
| 5 | Question 8 |
| 7 | Question 3 |
| 10 | Question 4 |
| 11 | Question 6 |
| 13 | Question 7 |
| 15, 21 | Question 1. The rail wheels are in question 2 |
| 18 | Question 5 |
| 19, 20, 22 | Section 4 |

Question 10 is new. The truck is in Coder 4's playground and in Art's three hulls, but not in my design.

## 7. Not checked

- I did not open Unity and did not drive.
- The towing result is from the file on `coder4/veh-1` (`99c958a4d`) and the Checker's note on it. I did not run it. The truck numbers are from `gate.txt` in the same place.
- The monorail numbers are guesses, picked for the length of the ride and the work of building it.
