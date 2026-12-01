# Systems: the first side (Loop v3)

Systems Designer, 2026-12-01. Milestone 1, work list task #1. **Draft for the director's yes** (board card `sys-loop`). Replaces `Systems - Loop v2.md`.
Diagram: `ArtSource/Board/Loop/loop_v3.png` (source `loop_v3.html`).

**What changed from v2 (the director's notes):**
- **The shape.** The factory loop is the core and never stops: build, test, research, build more. Raids are not a step in a circle. They **interrupt** the factory: drop everything, fight, come back to a damaged base. A raid you choose yourself is a second way out of the loop.
- **The scope.** Milestone 1 is the **whole first side**: tier 0 plus tier 1, everything before the east breach. That is about 1:45 h of factory time, so about **2:15 h of play**. The first 30 minutes are the first playtest window, not the whole milestone.
- **Kept from v2:** the whole-game strip, no breach inside the side, the first Knocker as a peak, and pry bars only from tier completion.

**Names:** locked: Siphon, Driver. Draft (GM loop names v0): Knocker, Noise, Power Stroke, pry bar, Relief Driver. "Burrow" (below) is a new draft word for the GM.

![The first side](../ArtSource/Board/Loop/loop_v3.png)

## The shape: one loop, two ways out

**The factory loop (always running, from above):**
1. **Build:** drills, belts, inserters, chests and walls; in tier 1 also assemblers, labs and splitters.
2. **Test and fix:** watch it run, fix jams and bad ratios, find the bottleneck.
3. **Feed and burn:** keep the engine fed. Burn and ship when you are ready: Q to rev, E to shift, hold F. A ship pays bars (parts for research), stores a **Power Stroke** and raises **Noise**.
4. **Research:** spend parts on the next tech.
5. Back to build, bigger.

The engine burn is the factory loop's pulse. It is the one big gamble inside it, and it **arms** the fight half (Power Strokes) while it **calls** it (Noise).

**Way out 1, the raid (it interrupts you):**
- The tell (5–8 s of lights and rumble), then the swoop into third person. You drop whatever you were doing.
- **The factory keeps running during the raid** (like Factorio), so Siphons rob a live base.
- You fight with the gun and the Power Stroke.
- **Back to a damaged base:** the raid report says what was lost and wrecked; wrecks are marked; walk past them to mend. Then the factory loop picks up where it was.

**Way out 2, a burrow (you choose to go):**
- From tier 1, a Siphon **burrow** can dig in at the edge of the side, one at a time. Its marker grows on the map.
- If you go out and clear it, you get an ore bounty, and Noise drops, so the next raid comes later and smaller.
- If you leave it, the next raid comes from it, a bit bigger.
- **This is a card option for M1.** It is small because it reuses the breach code (waves at a spot, then a bounty). If the director says "later", the diagram's dashed path stays a placeholder and Milestone 1 has raids only.

## Where the first side sits
- The game: 8–12 h of factory plus 8–12 h of fighting = **16–24 h** to wake the engine, then the open world.
- **Milestone 1 = tier 0 + tier 1 = the south side**, about 0–1:45 factory hours (about 2:15 h of play, at about 25% fighting). That is roughly 10% of the game.
- **Playtest window 1 = the first 30 minutes** (tier 0). Playtest window 2 = the whole side, ending at the east breach.

## The first side, against time (play time, a first-time player)

| Play time | Tier | New tech | Raids (draft) | Feeling |
|---|---|---|---|---|
| 0:00–0:05 | 0 | hands: mine, feed, burn, ship; first drill line by 5:00 | none | "It's alive. Now it runs without me." |
| 0:05–0:27 | 0 | Better drills, belts, inserters; Engine capacity I; Batch queue | every ~4 min: 10, 13, 17, 20, 23 Siphons | Raids are jolts; walls and buffers matter. |
| **0:27** | 0 | | **the first Knocker** (a herald, 1 Knocker + 28 Siphons) | **Peak 1.** The Power Stroke earns its place. |
| 0:31–0:40 | 0 | stage 2 clears | 30, 33 | "One more round: assemblers are next." |
| **0:40** | **1** | **Automation: assemblers** (gears by machine) | | The tier-1 door. Hands get freed again. |
| 0:40–1:00 | 1 | **Labs** (research runs itself), **Logistics** (splitters), Refining I, Fast smelting | every ~6 min: 36, 39, 42 | The factory sprawls; you rebuild by choice. |
| **~0:50** | 1 | | the first **burrow** (if in M1) | A fight you choose. |
| 1:00–1:20 | 1 | Engine capacity II, **Deep drilling** (big drill), stage 3 clears | from 1:00, a Knocker in every second raid: 45 (with a Knocker), 48, 51 (with a Knocker) points | Raids grow with your factory. |
| 1:20–1:40 | 1 | **Electronics: circuits**, Fast belts, Engine tolerance I, sockets II | a Knocker in every raid: 60–66 points | The base is a machine now. |
| **~1:47** | 1 | | **the big raid: 2 Knockers + 78 Siphons (90 points)** from two directions | **Peak 2**, the side's biggest fight before the breach. |
| 1:50–2:05 | 1 | Fast hands, Refining II, capacity III, tolerance II (the circuit techs) | 72–78 points, with a Knocker | Mastery: the side runs itself; you defend it. |
| **~2:08** | 1 | **stage 4 clears = tier 1 complete → the first pry bar** | | "The east is calling." |
| **~2:15** | → 2 | **the east breach: the finish line** (hold E at the east seal, 3 waves over 60 s; win and the east opens) | | **Peak 3, the end of Milestone 1.** |

**Time split:** about 20% fighting in tier 0 and about 30% in tier 1. This is the locked "rising split" (factory first, fighting grows).

## The numbers (draft, tuned by the bot plans in #10)

### Raids
| Knob | Today (v8.2) | Loop v3 |
|---|---|---|
| First raid | 5–7 min | keep |
| Gap | 4 → 2 min with Noise | **tier 0: about 4 min; tier 1: about 6 min** (fewer, bigger raids as the factory grows) |
| Size | 2 + 10 × Noise/100 Siphons | **points = 3.7 × √(play minutes) × (1 + Noise/100)**; Siphon 1, Knocker 6; the two peak raids × 1.3 |
| Noise (typical) | | 0 → 50 over tier 0, 50 → 90 over tier 1 |
| Knockers | from 10:00 | **one herald at about 0:27, then from 1:00 one in every second raid, from 1:20 one in every raid, 2 in the big raid** |
| Arrival | all at once | 3 waves about 20 s apart; at most 40 raiders alive |
| Sizes | 2–12 | 10 at the first raid, about 36 at the start of tier 1, about 90 at the big raid |

**A change to the progression plan:** that plan has Knockers ("Brutes") arrive in tier 2. Loop v3 brings them in during tier 1's second half, because Milestone 1 ends at the east breach and the director wants "a bigger raid too before we go to the second side". Tier 2 then brings Knocker packs and the armoured Siphon.

### Raids must matter (as v1/v2)
- An ignored raid costs about 60–90 s of output.
- A held raid pays about 30 s (kill drops plus a raid-held bounty of 8–16 ore, 1 in 10 triples).
- Each raid ends with a one-line report.

### Stages and quotas across the side
- Stages 1–2 (2,000 and 6,000) make up about tier 0. Stages 3–4 (18,000 and 54,000) make up about tier 1, which needs output to grow about 4 times through assemblers and labs (bot run R8 checks this).
- **The first pry bar comes when stage 4 clears (= tier 1 complete).** Stage gifts stay tier-safe.
- x3 per stage stops working past tier 2; that is for later, not M1.

### Power Stroke
Q gas + E shift, like the burn. Damage 4 / 8 / 14 / 8 by grade, × ship power 1.0–1.8. A perfect stroke kills a Knocker. 15 s floor, up to 3 stored. Engine capacity and tolerance techs in tier 1 make ships, and so strokes, stronger. That is the fight's tech growth in M1, with no new weapons.

## What Build A needs (changes from v2 in bold)
1. **The tell** (5–8 s), heavier for a Knocker.
2. **Raid size by points with the new time-based formula; gaps by tier (4 → 6 min); Knockers on the v3 schedule** (replaces `BruteFrom = 600`).
3. Raid-held bounty and the raid report line, **plus wreck markers after the raid** ("back to a damaged base").
4. The Power Stroke on Q/E, with the 15 s floor.
5. **The pry bar on stage 4 clear (tier 1 complete), not on every stage** (`Fight.OnStage`).
6. The bot fights in Fight mode (for #10).
7. **Only if the card picks it:** the burrow, reusing the breach waves and bounty, with a Noise drop when it is cleared.

**Not in Milestone 1:** the second side and beyond, Blowlamps, armour levels, turrets (tier 2), copy-paste. **[EQ-1]**, the tier-1 equipment roll in the progression plan, stays a placeholder until the director designs it.

## For Art (task #6), unchanged in substance
Two enemies (Siphon, Knocker). Knockers are rare in tier 0 and common late in tier 1. Ore spills are the only pickup. Damage looks: whole / damaged / wrecked, plus "being mended". Wreck markers after a raid are new. If the burrow is in, it needs a mound that grows at the side's edge.

## What the playtests should tell us
- **Window 1 (30 min):** did raids feel like interruptions you wanted to answer, or chores? Did the first Knocker feel like the high point?
- **Window 2 (the whole side):** did the factory keep pulling you back between raids? Did tier 1 feel like a new game (assemblers, labs)? Did the big raid feel earned? If burrows are in, did you go out by choice?
- At the breach: did you want to see the east?
