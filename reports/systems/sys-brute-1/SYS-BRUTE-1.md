# SYS-BRUTE-1: the big one in the swarm

For the director. Systems Designer, 25 December 2026. A proposal: nothing is built.
Every number marked * is a stand-in. They go into the balance sheet later.

![The big one](SYS-BRUTE-1_sheet.png)

## Weak points

1. **It makes the first raid harder.** At one hit in four, he holds until the ice is off in 76 of 100 raids. Without big ones it was 100.
2. **A person who hits less falls off fast.** At one hit in five, he holds in 25 of 100. Without big ones it was 93.
3. **How often a person hits is still a guess.** My count is a man who stands still, shoots the nearest and never aims at the eye. Nothing was run in Unity.
4. **There is little for it to drop today.** Finds with different stats are not built. Nothing uses a machine's named part yet. At first it can only drop magazines and gear that exists.
5. **The charger is in the same raid.** It comes with wave 8, about 14 s after the ice is off if he takes the core, and the director likes it. It is a third body beside the big one and the Knocker. The Lead must say if it stays in the first zone.
6. **The body is only a sketch.** Art has not drawn it. A body this wide may get stuck where small ones pass.

## What it is

- **A larger Swarf.** The small ones strip dead machines and wrecks. The big one carries home what they strip. That is why it has something to drop.
- **Name, to be chosen:** "the Hauler". It follows the rule that a machine is named after its job.
- **Size:** 1.7 times a small one*. It is 1.8 m long, and its back is 1.6 m high. A small one's back is under 1 m.
- **The mark:** what it carries is tied on its back, with one light on it. He can see what he will get before he shoots.
- **Not a small Knocker:** it is low and wide and runs on many thin legs. The Knocker stands on two legs, 5.3 m high, with a hammer. The big one has no hammer and never charges.

## How it behaves

1. **It comes straight at him.** The small ones circle and wait for their turn to bite. The big one does not wait.
2. **Shots do not push it back.** A small one that is hit backs off. The big one keeps coming.
3. **It rears up before it bites, for 0.8 s\*.** That is his moment to step away or to shoot its eye.

| | Small one | Big one |
|---|---|---|
| Health | 20 | **60\***, three small ones |
| Body hits to kill | 2 | **6** |
| Eye hits to kill | 1 | **2\***, an eye hit counts three times |
| Speed | about his walk, 2.2 m/s | **2.6 m/s\***. He gets away only at a run, 3.5 m/s |
| Bite | 14 health | **28\*** |
| Each tier | x1.3 health | the same x1.3: 60, 78, 101, 132 |

If the director picks 40 for a small one in the balance sheet, the big one is still three small ones: 120.

## How it is counted

**My pick: five small ones, then one big one, counted through the whole raid.** The big one takes a small one's place, so the raid does not grow.

| Machines in the raid | Small | Big |
|---|---|---|
| 27 | 23 | **4** |
| 40 | 34 | **6** |
| 53, all that come before the ice is off | 45 | **8** |

- The first big one comes with wave 3, about a minute after he lights the fire. The first two waves are small ones only.
- He kills about 4 big ones before the ice is off. The others are still on their way or still alive.

**The other ways I counted.** All rows have health 60, 578 rounds with the box, and hits of 25% and 30%. The raids are not one size: 53 machines in the first two rows, 63 in the third, 54 in the last.

| Way | Big before the ice is off | He holds at 25% | at 30% |
|---|---|---|---|
| No big ones, as today | 0 | 100% | 100% |
| **Every sixth machine is a big one (my pick)** | 8 | 76% | 97% |
| One big one is added to every five small | 10 | 40% | 77% |
| One big one in every five waves | 1 | 96% | 99% |

**Health is the number to turn first.** The same raid of 53, with three healths:

| Health of the big one | One hit in five | One hit in four |
|---|---|---|
| No big ones | 93% | 100% |
| **40** | 63% | 96% |
| **60 (my pick)** | 25% | 76% |
| 80 | 3% | 37% |

The bite changes almost nothing in my count, because he shoots the nearest one first.

## What it drops

- **Every big one drops what it carries.** It falls where the machine dies. He walks over a magazine or a part to take it. Only gear needs his hand (agreed on 25 Dec).
- **Three of every four\* carry supplies:** 1 magazine* and its own named part. The part waits until something uses it.
- **Always one of every four\* carries gear:** a gun, clothes or an injector. It is counted, not a chance. Which of the four it is changes each time.
- **So the first four big ones hold exactly one piece of gear.** He gets it if he kills that one. With a plain chance of one in four, 32 of 100 raids with four kills would give none.
- **If it leaves alive, it takes its load with it.**
- Small ones still drop only ammo and scrap. The colour and the light of a drop are on the UI Designer's page, UI-DROP-1.

A big one costs about 24 rounds at one hit in four. One magazine gives back 45.

## What it asks of him that the small ones do not

- **To choose.** Six shots at the big one are three small ones left alone.
- **To aim.** The eye saves him four of the six shots.
- **To move.** Standing still works against small ones. This one walks through his fire.
- **To go out.** The load lies where it fell, away from his safe place.

## Questions for the director

1. **How often?** Every sixth machine (my pick), or one big one in every five waves. Your words can be read both ways. The second gives one rare big one in a raid.
2. **Does every big one drop something?** My pick: yes, and one in four carries gear.
3. **How tough at first?** 60 (my pick) or 40. At one hit in four he holds 76 or 96 of 100 raids. At one hit in five he holds 25 or 63, against 93 without big ones. So 40 is also clearly harder for a weaker shot.

## What I checked, and what I did not

- The count is [sums.py](sums.py), with the results in [sums_out.txt](sums_out.txt). It uses the waves and bites of SYS-RAID-DAY-2 and 3. Each row is 300 raids.
- I read the size, health, bite and waves of the small ones in the code (`survival/sleeper-1`, 923aeb373). His run is 3.48 m/s: 2.4 x 1.45 in `Move/Settings/MoveSettings.asset`. (Corrected 25 Dec: I had written 4.0, the start value in the code, which the asset overrides.) I ran nothing there.
- Not counted: the charger, the run home, the axe, eye hits, his steps out of the way, and the swarm climbing on each other.
