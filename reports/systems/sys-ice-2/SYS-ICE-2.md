# SYS-ICE-2: the frozen lakes on the way to the first gate

For the Lead. Seeds 1 to 3 of the Level Designer's 8 km land, measured with the game's own ice formula and the rules of SYS-ENV-1.
Picture: `SYS-ICE-2_sheet.png`. Sums: `sums.py`. It reads the land from `../sys-wreck-2/land.py`.

**Short answer:** it is a poor short cut, and a real danger in two places only: at the shore and at the river mouths. By day he can see most of it. At night he cannot.

## 1. Gaps and cons first

- **The short cut is worth nothing.** Walking round the lake costs 5 seconds on seed 1 and 19 on seed 3. So there is no choice to make yet.
- **The straight line on seed 3 runs through open water.** It passes 4 m from a river mouth, and there is no ice there. That is 14 m of wading up to 1.5 m deep.
- **I was wrong in SYS-ENV-1.** I wrote that nothing is deep and that the edge only gives wet feet. These lakes are up to 3.7 m deep, and some shores fall to 1.4 m within the thin edge.
- **The game has no rule for water over his head.** The code only slows him and wets him. As I read it, he would walk along the lake bed.
- **The creak does not warn him.** Walking toward a mouth, the ice goes from silent to breaking within 0.3 m. That is one short step.
- **Ice does not break in the one world yet.** Only the ice playground has it. Today only the open water at the mouths is real.

## 2. The crossing in numbers

A day-one pack of 315 makes him 143 kg on the ice.

| | Seed 1, first gate | Seed 3, first gate | Seed 3, first sleeper |
|---|---|---|---|
| On the ice | 206 m | 159 m | 192 m |
| Time saved against walking round | **5 s** | **19 s** | **7 s** |
| Nearest river mouth to his line | 24 m | **4 m** | 14 m |
| Deepest point of the lake | 3.7 m | 1.7 m | 3.6 m |
| Middle of the lake, 30 cm | Holds 3,150 kg. Never breaks under him | The same | The same |

**Metres of his line that fail under him**

| | Seed 1 | Seed 3, gate | Seed 3, sleeper |
|---|---|---|---|
| The ice as it is made today: open water / breaks | 0 / 0 | 14 / 1 | 0 / 1 |
| My edge of 6 cm, 4 m wide (SYS-ENV-1) | 2 / 6 | 14 / 6 | **7 / 56** |
| How deep he goes in with that edge | 1.4 m | 1.5 m | 2.0 m |
| **With an empty pack,** the same edge | 2 / 0 | 14 / 0 | 7 / 0 |

- **The sleeper's 56 m** is a line that runs along the shore, on the thin edge the whole time.
- **On seed 2** the way to the first gate has no lake. Higher up there is one with 112 m of ice and 11 m of open water. Crossing it saves no time.

## 3. What it does to him

Falling in does not kill him. He climbs out soaked, as decided. The cold does the rest, and the depth decides.

| In made clothes (+6), if he makes no fire | Warmth empty | Dead |
|---|---|---|
| **Day,** knee deep, 0.3 m | Never | No |
| **Day,** 1 m | 1.4 min | 2.5 min |
| **Day,** 1.2 m or deeper | 1.1 min | 2.0 min |
| **Midnight,** 0.3 m | 57 s | 1.6 min |
| **Midnight,** 1 m | 37 s | 1.1 min |
| **Midnight,** 1.2 m or deeper | 34 s | 1.0 min |

In the dead man's coat (+3) these times are about a quarter shorter. **The first row changes more:** by day, knee deep, he is dead after 7.2 minutes. So in the coat even a wet leg needs a fire.

The seconds saved on the ice are printed by `../sys-wreck-2/land.py`.

**The way home** is 1.5 minutes from the near shore, and 3 to 4 from the far one.

- **By day, near shore:** he gets home cold. A lesson.
- **By day, far shore:** he does not get home. He must light a fire where he stands: one match, some kindling, a few sticks.
- **At night:** not even the near shore is close enough. He must have a fire within a minute.
- **With machines behind him:** a small machine within 4 m adds 60 kg. In the middle that is nothing. At the edge it breaks ice that would have held him.

**So: by day a mistake he can repair. At night a death, if he has no match.**

## 4. Can he tell before he steps on?

| Sign | By day | At night |
|---|---|---|
| **Open water at a mouth** | Yes. Dark, 12 m around it | Only close up. Not checked |
| **Thin ice is dark and bare** | Barely. The dark ring round a mouth is 3 m wide. He is through it in 2 seconds | No |
| **The creak** | No use when he walks toward a mouth: 0.3 m of warning | The same |
| **The crack** | Yes. 1.2 s to step back, about 2 m | Yes. The only warning he has |
| **Snow hides the shore line** | A dusting lies on the thin edge, so he may not know the lake has begun | No |

## 5. What I would change

Five small things, in this order. The first is a fault. The rest make it fair.

1. **No lake deeper than 1.2 m.** One number in the land generator. Nobody sees the bed under the ice. It closes the hole in the rules. Later, if we ever want swimming, it can go.
2. **Dark ice from 20 cm down, not 10.** One number (`iceThinBareM`, 0.05 to 0.15). The dark ring round a mouth grows from 3 to 9 m: five seconds of walking instead of two.
3. **He hears the river under the ice** within 30 m of a mouth. This is the sign that works at night. One new sound.
4. **The thin edge 2 m wide, not 4.** On seed 1 he then goes in 1 m deep, not 1.4. The sleeper's 56 m become 6.
5. **The Level Designer keeps ways and finds 35 m from any river mouth.** Then the line he is led along is safe, and the mouths punish only the curious. **Only this change removes seed 3's 14 m of open water.** Changes 1 to 4 do not.

**What it does not mend:** the lake is still no short cut. To make it one, the way round must cost a minute or more. That is a job for the land, and I would not do it now.

**What the lake is good for as it is:** flat ground for the sledge, a long open view, and a place to lead machines onto river ice.

## 6. Not verified

- **Nobody has walked it.** The ice playground has a pond, not a lake of this size.
- **The land is measured on a grid of 9.8 m.** The shore's shape follows the game's own smoothing, without its small wobble. So single metres can be off.
- **The mouths** are where the dump's rivers meet the lake. The game skips dry streams, so there may be fewer.
- **The cold** here is the game's own: -6 by day and down to -20.5 at night (`../cold_rules.py`). Before the Checker's note I used -4 and -14, and the times were too long. Wind is not counted here. SYS-ENV-1 used a warmer day, so its times are longer.
- **Night sight on ice.** I assume he cannot tell dark ice from dark snow. A still at night would settle it.

## 7. For the director

**One question, and only if you want it asked: may lakes be shallow everywhere, 1.2 m at most, so he can never go under?** My pick: yes. It keeps "falling in never kills him, the cold does".
