# UI: Heat carry-over, how it reads on screen (explore)
**UI Designer**, 2026-12-03. My answer to the director's brief `reports/_brief - heat carry-over (from night).md`, written on its own. **Nothing here is locked; it's all PROPOSED.** Numbers (how long it stays hot, where base sits, the overheat line) belong to Systems. I only use marks for them.
Sketch: `reports/explore/img/UI Designer - Heat carry-over sketch.png` (made by `tools/ui-mockups/wbheat.py`, at real HUD size).

## Short answer
- **The idea works well on screen.** Today the top-right engine gauge counts burn time down to "until cold". With carry-over, the gauge gets something it lacked: **a state that changes slowly and that you can read at a glance** (hot, base, going cold, cold).
- The HUD barely grows. **No new widget**: the same gauge, the same corner, the same words.
- **The world shows it first; the HUD echoes it**, as ch 9 §7 says:
  - the pistons keep moving at a speed set by the heat;
  - the Lectern needle is heat (Locked);
  - the frost and lamps show cold.
- **Pick: Option A.**

## Option A (pick): the gauge ring is the heat
HUD v1 piece 2 stays where it is and the same size. Only what the arc means changes.
| State | Arc | Centre text (L2 + L3) | World |
|---|---|---|---|
| 1 Hot, fading | brass up to the **base mark**, **white-heat** `#FFD98A` above it, with a soft glow. The white-heat part **is** the bonus; it shrinks back to the mark as it cools | "0:35" / "hot" (time left in the hot part) | fast pistons, a hotter glow (Art), a hotter sound (Sound) |
| 2 Base | brass to the mark, no white-heat | "2:10" / "until cold" (today's words) | pistons turn at normal speed |
| 3 Going cold | the arc under the mark turns **cold** `#9CC8F0` | "0:24" / "until cold" | pistons slow down |
| 4 Cold | empty ring | "cold" in cold blue, alone | pistons stopped, power cut, frost creeps back |

- **The base mark is a fixed bone tick**, always shown. It gives "no bonus" a place you can see, so the player learns "above the tick = paying more".
- **The timer always counts the next change** (hot → base → cold), and its L3 word says which (the ladder rule "a number says what it counts").
- **Buff and luck have no number, %, odds or pips on screen.** "No live odds" is Locked, and a luck meter is casino-adjacent. The size of the white-heat arc is the only read. Exact values go in the F12 block, next to the Surge odds.
- **The warm edge never shrinks** (Locked): the gauge is the engine's heat, not the build area. Nothing on the HUD may hint that the frost line moves back when the engine cools.

### Overheat risk before a back-to-back ignition
- **Only while a re-ignite could overheat,** a thin **red** arc (`#E8553C`, HUD danger red) appears on the gauge past the overheat line (sketch 5). It's red because overheat is real danger, so the red rule is kept. It's gone once the heat drops below the line.
- **The prompt band at the Lectern:** normally **"F  Ignite"**. When there's risk: **"F  Ignite · running hot"**, with a thin red underline. It uses plain words, no "!", no "WARNING" and no %. It's the same fixed band (918-958); nothing new pops up.
- **On F, the RevGauge opens with the needle at the carried heat**, not at 0 (sketch 6). The same thin red overheat arc is drawn inside the Lab gauge's ring, so the player sees how much room is left before they rev. The Lab look itself is unchanged.
- If an overheat actually happens, that's an L0 moment word (CAPS, at most 2 words). It's not picked yet, and it joins the open meltdown/cracked GAP in ch 9 §9. No words go on screen until a card picks them.

### Coming back to press F
The order of reads, from what the player sees first:
1. Pistons moving or still.
2. The Lectern needle (heat).
3. The top-right gauge.
4. The prompt band.

So the player knows the state before they press F, and the RevGauge starting at the carried heat confirms it. Nothing extra appears on screen during the walk back.

## Point 8: how the time left reads (director's addition)
The director wants the engine's on-time (hot → base → cold) shown as a slider or graph, because an engine that dies too early gets annoying.
**The ring alone doesn't carry it.** The ring shows heat level, not time. During base the heat is flat, so the ring sits still on its mark for minutes and only the number moves. The player can't see time passing or how much is left.

**Pick (add to Option A): a time-left strip under the gauge, plus one number** (sketch, row "Point 8"):
- **Size and place:** a thin strip, 180 × 8 px, centred under the gauge circle, about 10 px below it. It's inside the gauge's own corner and stays clear of the tray plate on the left.
- **Segments by time, not by heat:**
  - **Hot** in white-heat `#FFD98A`;
  - **Running** (base) in brass `#D8A24A`;
  - **Cooling** in cold `#9CC8F0`.
  
  Their lengths are the real durations from Systems' numbers, so a long base reads as long.
- **It drains from the left.** A bone tick marks "now", and the used part turns steel_lo. Nothing pulses or glows on the strip.
- **One number: always the total time until cold** (L2 "3:20" + L3 "until cold"; "cooling" in the last 20 s). The strip's white-heat segment already shows how much hot is left, so the number no longer switches between "hot" and "until cold". That fixes the two-timers risk below.
- **What the strip makes visible:**
  - **Ship again:** the strip refills, so the reward for coming back is seen at once.
  - **Upgrades:**
    - a longer base shows as a longer brass part;
    - "falls back to normal faster" shows as a shorter hot part;
    - the player sees the gain without a stat screen.
- **Never a number for the bonus.** The strip is time, not luck.

**Lined up with the other departments:**
- **Numbers (Systems).** Hot ~60 s → Running (base) ~2 min → Cooling 20 s → Cold, about 3:20 after a ship. The strip's three segments use exactly these lengths, so the full strip reads "3:20 until cold" (sketch).
- **Words (GM): Hot / Running / Cooling / Cold.** The HUD shows only the two that need the player:
  - while **Hot** and **Running**, the L3 word stays "until cold" (the strip's colour already says which);
  - in **Cooling** (Systems' 20 s warning), the L3 word turns to **"cooling"** in cold blue;
  - at the end the gauge reads **"cold"**.
  
  "Running" and "hot" stay off the HUD as words. They're fine in the codex and in hints. In the top row of the sketch, the old "base" and "going cold" are now called Running and Cooling.
- **Raid pause (Systems).** While a raid is on, cooling pauses. **The strip and the number hold still**, with no extra icon or word, because the Blow-by beats already say a raid is on. When the raid ends, they move again. The player learns "a raid doesn't cost me engine time" by watching the strip stop.
- **The world (Art).** In Cooling, the three mouths go dark one at a time, with a "last breath" about 10 s before cold. **The HUD adds nothing at the last breath**: no flash and no pulse. The world and the sound carry it, and the HUD keeps only the blue word and the last bit of the strip. This follows ch 9 §7 (the world shows it first).
- **Cold:** the strip is empty and hidden, and the gauge reads "cold" (state 4).

Other way, not picked: a small heat-over-time graph (a curve) in the gauge or in the F12 block. A curve is good for tuning, so Systems may want one in F12, but it's too much to read in a HUD corner.

## Option B: today's gauge plus a state row
Keep the gauge as it is (burn time) and add a stencil row under it: **HOT / RUNNING / COLD** plus 4 bonus pips (sketch, bottom).
- Good: it spells the state out for a brand-new player.
- Against:
  - it adds a row and a word to a corner HUD v1 keeps quiet;
  - the pips make "luck" visible as a meter, which is close to the casino rule;
  - "RUNNING" is a new on-screen word.

Not the pick. Its only use would be if the first playtest shows players can't tell base from hot in Option A.

## How it sits with what's Locked
| Locked item | Effect |
|---|---|
| HUD v1 four corners, gauge at top right | kept; only the arc's meaning changes (PROPOSED change to piece 2's "reads": heat instead of burn time) |
| No live odds / no casino words | kept: no bonus number, odds or pips |
| Red = danger only | red only for overheat risk |
| Ghost-only rule (can't-build = dim grey + hatch) | untouched. Cold does **not** grey out the build area (the warm edge never shrinks). If Systems decides that a cold engine (power cut) blocks building, the ghost there stays the locked dim grey + hatch with "Too cold to build" (PROPOSED §10A), never red or blue. |
| RevGauge = Lab look | kept; only the needle's start point and one thin red arc |
| Lectern needle = heat | it already shows carry-over in the world, so it needs no change |
| Integrity 0 = dark; the Power row "BLACKOUT" in red | **GAP:** an engine going cold also cuts power. If that reuses the red "BLACKOUT" row, every cold engine looks like damage. Proposal: a cold engine shows only the cold gauge (4), and the red "BLACKOUT" stays for integrity 0. Systems and Coder 1 should confirm which is which. |
| After-ship lift is speed-only | fits: the white-heat arc reads as "running fast"; it promises no reward number |
| "Until cold" words | kept for base and going cold; "hot" is the one new L3 word (plain, engine word) |

## Risks (UI)
- **Two timers in one.** Without the strip, the centre number changes meaning at base (hot time → time until cold). **The point 8 strip removes this:** the number is always "until cold", and the strip shows the hot part.
- **Glow budget.** White-heat on the gauge plus a hot engine in the world plus the shift lights could all shout at once. Keep the gauge glow soft (a 6 px blur), with no pulse.
- **Upgrades** ("falls back to normal faster") need no new HUD: the arc just drains faster.

## Open for the director
1. Option A or B (pick A).
2. Overheat prompt "F  Ignite · running hot": yes/no.
3. Point 8: the time-left strip under the gauge, with one "until cold" number (my pick), or the ring and number only.
4. Cold engine: cold gauge only, with "BLACKOUT" kept for integrity 0 (my pick), or one shared power-cut look.
