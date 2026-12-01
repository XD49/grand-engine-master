# Systems: the first loop on one page (v1)

Systems Designer, 2026-12-01. Milestone 1, work list task #1. **Superseded by `Systems - Loop v2.md`**: the director sent v1 back because the breach at minute 20 is too early for a long game.
Diagram: `ArtSource/Board/Loop/loop_v1.png` (source `loop_v1.html`).

- **Built from what v8.2 already has** (`reports/Coder - state of the build.md`). Every item below is marked **in** (works today), **tune** (works, numbers change) or **wire** (a small change for Build A). There are no new systems.
- **Names:** locked: **Siphon** (was Gleaner), **Driver** (was Diver). **Draft (GM loop names v0, they lock after the god name):** **Knocker** (was Brute), **Noise** (was Attention, the raid pressure), **Power Stroke** (was strike, the revved call-down), **pry bar** (was breach charge), **Blowlamp** (was Lantern-bearer), **Relief Driver** (was the drop pod).
- **Locked decisions this follows:** factory first (rising split), veins never run out, every call-down is revved, and the 14 approved rules (`Systems - decision log.md`).

![The first loop](../ArtSource/Board/Loop/loop_v1.png)

## The loop in one line
**Build, feed the engine, ship. The ship stores a Power Stroke and draws Noise. A raid comes; you drop into third person and defend with the gun and the revved Power Stroke. You keep what you saved, collect the drops, mend, upgrade, and the next raid is bigger.** One cycle takes about 3 to 4 minutes.

## The seven beats

| # | Beat | What the player does | State |
|---|---|---|---|
| 1 | **Build** | Places drills, belts, inserters and walls from above (B, keys 1–7). | in |
| 2 | **Feed the engine** | Coal is fuel, ore is what it smelts. By hand at first, then by belt and inserter into a mouth. | in |
| 3 | **Burn and ship** | Hold F to ignite, Q to rev, E to shift, push or hold F to ship. Bars fly out; the ship **stores a Power Stroke** and adds **Noise**. | in |
| 4 | **The tell** | Lights on the horizon and a rumble for 5–8 s, then the swoop into third person. | **wire** (today the raid lands with no tell) |
| 5 | **Raid** | Shoot Siphons with the gun (3 hits each). Knockers need the Power Stroke: hold Q to rev, shift with E, release; it lands 2 s later. | in; **wire** the Power Stroke to the same Q/E gas-and-shift as the burn (locked: every call-down is revved) |
| 6 | **Reward** | Kill drops roll on every kill. Ore you saved stays yours. A **raid-held bounty** pays out when the last raider falls. | in (drops); **wire** (bounty and the raid report) |
| 7 | **Mend and upgrade** | Walk past wrecked buildings to mend them. Spend parts on research; pick a reward at each stage clear. | in |

**The bridge between the halves:** a good ship makes a strong Power Stroke (beat 3 → beat 5), and a big ship draws a bigger raid. The win causes the next fight. That is the tension we want in every cycle.

## Minute by minute (first 30 minutes, a first-time player)

| Time | What happens | Beat | Feeling we want |
|---|---|---|---|
| **0:00–1:00** | You start at the south side of the relic. Hand-mine coal and iron next to the wall, drop them in a mouth, hold F. The engine wakes. | 1–2 | "It's alive." |
| **1:00** | **First ship.** A small burn (1 push). Bars fly out of the engine, the stage bar moves, 1 Power Stroke is stored. | 3 | First payout in the first minute. |
| **1:00–5:00** | Craft a drill (crude, half speed), a belt and an inserter. Drill → belt → engine. Ship again, a bit braver. Start the first research (Better drills). | 1–3, 7 | Relief: the machine does what your hands did. |
| **by 5:00** | **First automation running** (rule SD-003: under 8 minutes). | 1 | "Now it runs without me." |
| **6:00** | **Raid 1: 9 Siphons**, in 3 waves. The tell, the swoop. They run for drill buffers and the surge spill. Gun them down; try your stored Power Stroke on a pack. | 4–6 | A jolt, then a win you can handle. You learn: shipping arms you. |
| **7:00–9:30** | Back to build (H). Mend the drill they wrecked. Build walls (2 iron bars) on the path they used. A second drill line. Push a burn to x4. | 7, 1, 3 | "I'll be ready next time." |
| **9:30** | **Raid 2: 13 Siphons.** Walls slow them; the gun is enough if you are quick. | 4–6 | You are getting better. |
| **10:00** | **Knockers can come from now on.** | | |
| **10:00–13:00** | Assemblers make gears; a lab speeds research. Noise is rising from surges and ships, so the next raid comes sooner. | 1–3, 7 | The factory starts to hum. |
| **13:00** | **Raid 3: a Knocker + 12 Siphons.** The Knocker takes 12 gun hits and smashes walls. A revved Power Stroke drops it. | 4–6 | "Oh no" → the Power Stroke lands → relief. The first time the factory saves the fight (SD-006). |
| **13:00–16:30** | Milestones (×2 at 50 / 200 / 500 bars) pop. A big, greedy burn: push or ship? | 3 | The engine's gamble. |
| **16:30** | **Raid 4: a Knocker + 17 Siphons.** | 4–6 | Harder, but you have walls and 2 Power Strokes. |
| **~17:00** | **Stage 1 cleared** (2,000 points). A reward pick and a **pry bar**. | 7 | A big pop: the first chapter is done. |
| **19:30–22:00** | **The breach (your choice).** Hold E at the sealed east side; 20 s warning, 3 waves over 60 s. Win: the east side opens, its power goes live, a bounty of 12–24 ore (1 in 10 triples). Raids pause for 60 s. | 4–6 | The peak of the half hour, and you chose it. |
| **22:00–24:30** | Build on the east side: richer veins there. Two fronts now. | 1–2 | Growth, and a new worry. |
| **24:30** | **Raid 5: 2 Knockers + 17 Siphons**, leaning to the side with the most loot. | 4–6 | Choose which side to defend first. |
| **25:00–28:00** | Push for stage 2 (6,000 points). On fire from a perfect-shift streak, a big ship stores a strong Power Stroke. | 3 | Mastery of the engine. |
| **28:00** | **Raid 6: 2 Knockers + 24 Siphons.** The biggest yet; you have 3 Power Strokes stored. | 4–6 | The swarm. Helldivers chaos, but you are armed. |
| **30:00** | Stage 2 bar at about 60%, a new research ready, the east veins half built. | | "One more round." |

**Time split:** about 8 to 9 minutes of the 30 are in third person (6 raids of 45–90 s plus the 2.5-minute breach), **about 25 to 30%**. That matches the locked "factory first" split (about 75/25 at tier 0).

## The numbers (draft, to be tuned by the bot plans in task #10)

### Raids
| Knob | Today (v8.2 code) | Loop v1 | Why |
|---|---|---|---|
| First raid | 5–7 min | **5–7 min** (keep) | Time to build the first drill line first. |
| Gap between raids | 4 min at Noise 0 → 2 min at 100, ±35% | **keep** | Gives about 3.5 min at the Noise a normal player has. |
| Raid size | 2 + 10 × Noise/100 Siphons (2–12) | **points = (6 + 3 × raid number) × (1 + Noise/100)**; Siphon 1, Knocker 6 | Today's raids are too small to matter. This gives 9 points at raid 1 and 36 at raid 6 (2 Knockers + 24 Siphons) (rule SD-008). |
| Knockers | from 10:00, 1 + size/8 | **from 10:00, at most 1 at a time**, spaced across waves | Rule SD-008: no heavy spikes. |
| Arrival | all at once | **3 waves about 20 s apart** | A raid lasts 45–90 s and has a rhythm. |
| The tell | none (instant swoop) | **5–8 s of lights and rumble, then the swoop** | Rule SD-008; still no countdown. |

The raid sizes in the table above assume Noise 0, 10, 20, 30, 40 and 50 for raids 1 to 6.

### Raids must matter (the Coder's bot saw only 0.3–9% of ore stolen)
| Target | Value (draft) | How |
|---|---|---|
| A raid you ignore | costs **about 60–90 s of factory output** | Siphons that escape keep the ore; wrecked drills stop until mended; engine bites crack integrity. |
| A raid you hold well | pays **about 30 s of factory output** | Kill drops (today +2 ore at 1 in 4) plus a **raid-held bounty** of 8–16 ore of the raided side's type, 1 in 10 triples. It reuses the breach bounty code. |
| A raid report | one line when the raid ends | "Raid held: 13 Siphons, 0 ore lost, +18 ore." It makes the reward beat readable. |

### Power Strokes
| Knob | Today | Loop v1 |
|---|---|---|
| Power Strokes stored | 1 per ship with at least one shift, up to 3 | keep |
| Input | hold Q, release in the window | **Q gas + E shift, the same as the burn** (locked revshift) |
| Damage by grade (short / clean / perfect / over) | 4 / 8 / 14 / 8, × ship power 1.0–1.8 | keep; a perfect Power Stroke should kill a Knocker (12 hp) |
| Floor between Power Strokes | none | **15 s** (rule SD-016) |

## What Build A needs (for the Coder's task #3; all small)
1. **The tell:** 5–8 s of lights and rumble before the swoop.
2. **Raid size by points**, Knockers spaced one at a time, **3 waves**.
3. **Raid-held bounty and the raid report line.**
4. **The Power Stroke on Q/E**, the same gesture as the burn, with the 15 s floor.
5. **Bot fights in Fight mode**, so the numbers above can be tested (task #10 will spell out the runs).

**Not in Milestone 1** (approved rules, but new systems): Blowlamps (SD-008), three armour levels (SD-007), power-field turrets (SD-015), copy-paste and blueprints (SD-004). They come after the loop is fun, unless a playtest shows we need one sooner. Copy-paste is the first candidate if building feels slow.

## What the playtest should tell us
- Did the first raid land at a good moment, or in the middle of something?
- Did a raid ever feel like it didn't matter? Did one feel unfair?
- Did you use the Power Stroke? Did it feel earned?
- Was there a minute with nothing to do?
- At minute 30, did you want one more round?

## For Art: what a raid must show (task #6, draft)
Answers for the grey-box colour plan. They match this page and the v8.2 code.

1. **Enemies in M1: two.**
   - **Siphon** is a fast swarmer (3 hits). It runs for loose ore: spills, chests and drill buffers. When it has nothing to take, it bites the engine wall. Its carried sack shows the stolen ore's colour; a full sack means it flees. It is not ranged, does not explode and does not spit.
   - **Knocker** is a slow tank (12 hits). It smashes walls and buildings in its path and needs a Power Stroke. **The player must spot the Knocker first.**
   - No ranged enemies, dens or exploders in M1. The Blowlamp (a ranged support) comes later.
2. **Buildings in a raid.**
   - **Targets:** the engine wall (bites crack integrity), drills (they rob the buffer), chests and spill piles.
   - **Blockers:** walls, chests, drills, assemblers, labs, smelters, forges and racks can be chewed or smashed in passing.
   - Belts and inserters are walked over and not targeted.
   - No turrets in M1.
3. **Pickups.**
   - Ore spills: the loot a dead Siphon carried, plus kill drops (2–12 ore). The raid-held bounty lands the same way.
   - No scrap and no repair kits. The Driver picks ore up by walking over it; collecting during the fight is optional. Uncollected ore is a lure, because Siphons go for loose ore first. It should read as ore-coloured piles, the same as the factory's own spills.
4. **Damage states.**
   - Today a building has hit points and then becomes **wrecked** (off, keeps nothing). A Driver walking past mends it.
   - Proposed for M1: **3 looks: whole / damaged (under half) / wrecked**, plus **being mended** as a visible state (a short glow or sparks while the Driver is close).
   - The engine shows its integrity separately (cracks).
5. **Top 3 things that must pop during a raid.**
   1. Where the raid is coming from: the side and the tell lights.
   2. Knockers: the big threat, and the reason to fire the Power Stroke.
   3. A Siphon carrying ore: a coloured sack on a fleeing enemy is a loss about to happen.
