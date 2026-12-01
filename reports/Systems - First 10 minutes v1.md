# Systems: the first 10 minutes v1 (proposal, needs the director's yes)

Systems Designer, 2026-12-01. Input: `reports/Playtest 1 - director 2026-12-01.md`, sections A, E and F (items 1–4, 15–18, 20). Board card `sys-first10`, with a picture of the timeline.

**The director's verdict:** the first 5–10 minutes are "really bad". The engine dies about 10 s after ignition, fuel is tiny, hand mining takes minutes for a very short burn, mining feels bad, ore is too close and sits above the floor, and enemies are too easy. **Keep and lean on:** combos, the drill "ore slot machine", Siphons stealing, and enemies bursting in the lucky beam.

## Why it feels bad today (from the code)
- **The burn eats one item every 1.5 s** (`BurnEat`), and hand mining takes **1.4 s per ore** (`MineTime`) plus walking. So a minute of mining buys about a minute of burn at best. The first fill (about 6–12 items) burns out in **9–18 s**.
- **"Ignite within 10 s to keep it hot"** (`CoolGrace` 10) makes a second, tighter 10-second clock.
- **The starter veins are 5–6 tiles from the engine wall**, so one belt reaches them. Their base box is 0.5 m tall, so they sit above the floor.
- **A Siphon has 3 hp and is about 0.9 m tall**: three hits, and small on screen. The gun fires 5 shots a second.

## What the director's log shows (PC1, 39 min, from the playtest notes' log summary)
- **Ignite loads were tiny and coal-heavy:** 12, 12, 1, 3, 1, 5, 4, 6 between 1:28 and 7:57. Each one flamed out after 1.5–12 s, with 0–3 pushes.
- **Stage 1 had 11 flameouts and 0 ships. The first ship came at 20:41.** Stage 1 took 13.5 min, and the first research started at 14:30.
- **Only 1 raid in 39 min.** Raids come from ships, so no ships means no raids. The bots got several because they ship from minute 2.
- **Shifting works:** 126 shifts, 61 clean and 50 perfect. The skill part is fine; the problem is everything before it.
- **The read:**
  - The player didn't know a burn needs ore as well as coal. Coal alone makes nothing (the bot code even has a rule for it).
  - The player didn't know a burn needs a full load to last.
  - So every early burn was a short, empty flameout. That one gap delays shipping, research and raids by about 15–20 min.
- **So the fix is teaching the load, not only longer burns.** Three rules join the knobs below: `ignite_min_load`, `ignite_needs_ore` and `first_raid_by_min`.

## The target, minute by minute (a first-time player)
| Time | The player does | The player feels |
|---|---|---|
| **0:00–0:30** | Wakes beside the cold engine. A **spilled pile of coal and iron ore** lies at its foot. Picks it up fast (hold E) and loads the engine past the line on the gauge. | "I know what to do." |
| **0:30–1:30** | **First ignition: a long, safe burn (about 60 s).** Learns rev and shift with time to try. The first ship throws out bars. | "It's alive, and it's mine." |
| **1:30–3:00** | Walks about 10 m to the coal vein and **hand-mines in a rhythm**: a well-timed strike can roll a twin or a surge (the slot machine, by hand). The second burn is about 40 s. | "Mining is a little game, not a chore." |
| **3:00–4:30** | First research: **the drill**. Places it on coal. The drill's ore rolls (the slot machine) start. | "Now it works without me." |
| **4:30–6:30** | Lays the **first real belt (2–3 belts long)** from the drill to the engine, plus an inserter. The engine runs off the belt; chained burns keep it hot. | "I built a machine." |
| **6:30–8:00** | Adds iron. **A mixed feed makes the first combo.** First upgrade. | "One more upgrade." |
| **8:00–10:00** | **The first raid** (shipping calls it). A tell, then a small pack of **big, chunky Siphons** going for the ore. Fights them off; they burst. Back to the base. | "Nooo, not my stuff!", then relief. |

**Rules for this window:**
- The engine **never dies before the player understands why**.
- The first 2 burns are generous. From burn 3 on, it's the normal game.
- Every minute adds one new thing.

## Knob changes (all become knobs in `knobs.csv`, so playtests can tune them)
| Knob | Today | **Proposal** | Fixes |
|---|---|---|---|
| `start_coal_pile` (new) | 0 | **20 coal + 10 iron ore on the floor** by the engine | item 2: the first burn needs no mining, and it has ore, so it makes bars |
| `ignite_min_load` (new) | 1 | **8 items in tier 0** (the gauge marks the line; F says "load more" until then) | the log: no more 1–5 item ignites |
| `ignite_needs_ore` (new) | off | **on in tier 0**: a coal-only load won't light; the hint says "Add ore: coal burns, ore becomes bars" | the log: coal-only burns made nothing, so 0 ships in stage 1 |
| `first_raid_by_min` (new) | — | **12**: the first raid comes by 12 min even if Noise is low (first raid only) | the log: 1 raid in 39 min. **Needs the director's OK:** it bends the locked "raids come from shipping" rule for the first raid only |
| `first_burn_floor_s` (new) | — | **60**: burn 1 can't flame out before 60 s; burn 2 before 40 s | items 1, 3 |
| `burn_eat_s` (was `BurnEat`) | 1.5 | **2.5** | item 2: each coal is worth more burn. A full chamber of 12 lasts 30 s |
| `cool_grace_s` (was `CoolGrace`) | 10 | **20** in tier 0, 10 from tier 1 | item 1: the second 10-second clock |
| `mine_time_s` (was `MineTime`) | 1.4 | **0.8** | item 2: hand mining keeps up with a burn |
| `mine_rhythm` (new) | — | **on**: a strike in the sweet spot (0.25 s window after the last) rolls 1 in 6 for a twin and 1 in 30 for a surge | items 4, 20: mining borrows the slot-machine feel |
| Starter vein distance | 5–6 tiles from the wall | **10–12** (big veins 26, far 36) | item 15: the first belt is 2–3 belts long. The power field must still cover the starter row |
| Ore patch height | 0.5 m box | **flush, 0.05 m** (decal-like) | item 16: build on top, no blocking |
| Siphon hp | 3 | **5** | item 17 |
| Siphon size | ~0.9 m | **~1.3 m** (×1.4) | item 17: reads as a chunky bug, Helldivers-like |
| Knocker hp / size | 12 / today | **24 / ×1.5** | item 17 |
| `raid_size_scale` | 2.2 | **1.8** | balances the hp rise: a raid takes about 35% more gun time than today. Harder, as asked, but not double |

- **Mining feel (item 4), not only numbers:** a hit chip burst, a short screen pulse on a twin, and the mining sound (Sound item 11).
- The rhythm strike uses the same reward pop as the drill rolls, so the hand and the drill teach one language.
- Fuel isn't a casino word in player text. The hints read "Feed the engine" and "Strike in time".

## Open questions
- **Bigger enemies vs the bot runs:** retune 5's bands assume 3-hp Siphons. The next bot run checks raids held at 60–85% with the new hp and scale.
- **Hand crank** (approved idea): it could open minute 0 (crank to wake the engine). That's not in this pass, to keep it small.
- **Coder cost (rough):**
  - the knobs and the starter pile: small;
  - the flush ore and the vein move: small;
  - the mining rhythm: about half a day;
  - the Siphon scale: small, but the Art proportions follow.

## Pass check (playtest window 1, then the bot)
- First ship by 2:00 (log: 20:41). Stage 1 done by about 6 min (log: 13.5). First research by about 3:30 (log: 14:30). At least 1 raid by 12 min.
- First ignition lasts at least 60 s.
- The engine never sits cold for more than 30 s in the first 5 min.
- First drill by about 3:30, first belt by about 5:00, first raid at 8–10 min.
- The bot: Automation still around 0:30–0:40, and raids held 60–85%.

## Update (#36): the first raid is the fight lesson
The 8–10 min first raid is now specified in `Systems - First raid fight.md`: 10 Siphons and 3 hunters (a new enemy that hunts the Driver) in 3 waves, with a dodgeable pounce. It's the tutorial's fight step, and it'll be folded into the tutorial series.

## Status (2026-12-02)
- **Locked as a trial by the director:** "try it with this first, can change later". The values apply everywhere, and the Coder is putting them in.
- **After the director plays,** Systems retunes from what they say and the bot log.
- **What to watch first:**
  - first ship by 2:00;
  - hand mining keeping up with a burn (`mine_time_s` 0.8);
  - the cooling clock (`cool_grace_s` 20).

## `mine_rhythm`, spelled out (agreed with the Coder, 2026-12-02)
- **Hold E:** plain strikes every `mine_time_s` (1 ore, no roll), as today.
- **Tap E once the pick is ready:**
  - **within `mine_sweet_s` 0.25 s of ready:** the sweet spot. Roll a twin (`mine_twin_odds` 1/6, 2 ore) or a surge (`mine_surge_odds` 1/30, `mine_surge_n` 5 ore, a glint on the vein);
  - **later:** a plain strike.
- **Early tap (off-beat):** the pick staggers. Ready moves `mine_offbeat_s` 0.2 s later, and the next strike can't roll. It also counts toward the "Strike in time for a twin" hint. This stops mashing from farming the window.
- **Target:** steady tapping gets about 1.3× the ore of holding; mashing gets less than holding.
