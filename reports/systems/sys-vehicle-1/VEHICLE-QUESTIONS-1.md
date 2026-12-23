# VEHICLE-QUESTIONS-1: what the director still has to decide

Systems, 24 Dec 2026. For the director, through the Lead.
Picture: `VEHICLE-QUESTIONS-1_sheet.png`. The full design is `SYS-VEHICLE-1.md`. Numbers come from `sys_vehicle1_sim.py`, and all of them are first tries.

SYS-VEHICLE-1 lists 23 rules he was never asked about. This page sorts them:
- **Five to decide now.** They change the shape of the game.
- **Five to decide after he has driven.** Asking now would be guessing.
- **One group waits for the first turret.**
- **The rest follow from what he already decided.** He only has to stop me if I read him wrong.

## 1. Cons first

- **He has not driven anything yet.** The vehicle playground exists, but it waits for the one body and the one HUD. So even these five answers are given without feel.
- **Two of the four test vehicles get stuck when they pull the sledge** (Coder 4's `tow.txt`). The hauler stops after 23 m on a 12 degree slope in loose snow. The hauler is the one that should pull. It needs more pull before he drives it.
- **Most answers lean on coal, and coal mining is not designed.** Until it is, every engine runs on logs, the poor fuel.
- **No vehicle before the monorail climbs a mountain.** The first ones only help on low ground.
- **How much of the map a sled can reach is not measured.** If it is little, questions 2 to 4 matter less.

## 2. Decide now

### 1. Is the last step a hanging monorail instead of the ground train?

**My answer: yes.** It is the only one that climbs, and the goal of the game is up.

| | Ground train (approved 5 Dec) | Hanging monorail (his idea, 23 Dec) |
|---|---|---|
| Steepest | Nearly flat | 40 degrees |
| 600 m up | Cannot | 3 min. On foot 17 |
| Work | Track and flat ground | A pylon each 30 m: 74 for 2.2 km |
| Fight | Machines attack the wagon he rides | Machines attack the pylons near him |

- **What a yes costs:** he loses driving over the enemy, and very long trains.
- **What a yes also means:** he must climb the line on foot first, to place the pylons.

### 2. Does each vehicle bring home the part for the next one?

**My answer: yes.** Sledge, motor sled, crawler, then rail. The part is always too heavy to carry.

- The sledge brings the track drive. The sled brings the heavy engine. The crawler brings the rail wheels.
- Each also costs metal and one core.
- **What a yes costs:** he cannot skip a step. If he hates the sled, he still needs it once.

### 3. Are modules changed only at home?

**My answer: yes.** Then he plans the trip before he leaves.

- **What a yes costs:** a wrong choice lasts the whole trip.
- A gun can still be lifted out of its mount anywhere.

### 4. Does a running engine draw machines, as a fire does?

**My answer: yes.** Machines already go for heat, so it needs no new rule. Speed then has a price.

- Noticed from 40 m. With the heater on, 60 m.
- Switched off, it goes cold and quiet.
- **What a yes costs:** he can never drive in peace near machines.

### 5. Do fires at home want coal too?

**My answer: yes, as a comfort only.** A coal heater burns until morning. The wood fire stays as it is: about two feedings a night.

- **What a yes costs:** a coal heater ends the night feeding. That small job is part of the tension.
- Coal opens together with stone: same pickaxe, same rock face.

## 3. Decide after he has driven

My answers are what the playground should start with.

| | Question | My answer to start with | What to watch for |
|---|---|---|---|
| 6 | Does a cold engine need time to start? | Yes. Cold 25 s, warm 5 s | Tension, or only waiting? |
| 7 | How many seats? | Sled 2, crawler 4 | Does the second seat have something to do? |
| 8 | What does each module take from him? | Rack, plating and gun mount: weight. Heater and light: he is noticed | Does he feel the loss, or only read it? |
| 9 | How many free places? | 1 to 4, by rarity. Modules have levels, like guns | Is it a choice, or does everything fit? |
| 10 | Is there a truck on wheels? | No. It has no grip in snow. It stays a test | Does he miss it? |

## 4. Decide when the first turret is built

- How a mount changes a gun: slower turning, 14 m of sight, 3 magazines.
- How long fuel lasts: a log 2 min 30 s, coal 10 min. A night is 10 min. It holds 2 loads.
- On logs it turns and fires at half speed.
- The rest of the turret list is in SYS-VEHICLE-1, section 4b.

My answer: start with these numbers and change them in play.

## 5. I would just do these

Each one follows from something he already decided. **He only needs to say no.**

| Rule | It follows from |
|---|---|
| A higher level gives pull, never speed | Modules never add speed |
| Machines never drop a vehicle or a module | Each machine drops exactly one named part |
| The crawler breaks pond ice, the sled crosses | The ice plan: any weight counts |
| It never breaks down by chance. He always sees the cause | A broken vehicle is never lost, so breaking must be fair |
| No skill level is needed to drive | The heavy part is already the lock |
| Only whole loads go in the tank, no sticks | Bulk travels on the sledge, not in the pack |
| Oil is the third fuel: farthest, but it burns if hit | "Coal or better" |
| When something falls short, the game shows why | "Always create demand" |

Two of these lean on my own reading: no skill level, and no breakdown by chance. The other six follow directly.

## 6. Where the 23 rules went

| Rule in SYS-VEHICLE-1, section 9 | Here |
|---|---|
| 1, 2 | Question 2 |
| 3, 6, 8, 9, 12, 14, 17, 23 | Section 5 |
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
- The towing result is from the file on `coder4/veh-1` (`99c958a4d`) and the Checker's note on it. I did not run it.
- The monorail numbers are guesses, picked for the length of the ride and the work of building it.
