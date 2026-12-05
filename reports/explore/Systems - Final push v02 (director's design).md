# Final push v02 (the director's design), written up by Systems
Systems Designer, 2026-12-06. **Proposal only. Nothing is locked or briefed. All numbers are a first guess, to be tuned in the Fight Gym.**

This replaces v01 ("12 pushes, the count pauses under 90%"). The Master is alone: the Hands crew the walls, and the first Hand cranks a fallen face (bible §8). Enemy names follow the Enemy bible v01.

**The loop in one line:** rev into the red to make the quota, get pulled off the lever by a wave, fight, run back before the bonus runs out, and rev again. That's 6 minutes of the Helldivers extraction.

---

## 1. The numbers
### 1a. The quota: the Turnover bar
- The bar needs **360 s at the needed rate** (call the needed rate 100%).
- Each second it fills by **output ÷ needed rate**:
  - at 100% it fills in exactly 6:00;
  - above 100% it fills faster, capped at 125% (the best possible push is ~4:50);
  - under 100% it fills slower, so the push runs long.
- **On screen:** the bar, and a rate needle with a mark at 100%. The needle sits green above the mark and amber under it. The UI shows the numbers; no casino words.

### 1b. Base output: what your factory gives
**Output = base × multiplier.** Each of the 4 faces gives a quarter of the base.

| Factory | Base (% of the needed rate) | Multiplier to reach 100% | Feel |
|---|---|---|---|
| **Optimised** (full buses, all four Lines feeding) | **85%** | ×1.2 (step 2, the safe red) | Hard, fair: you can hold it if you get back in time |
| Decent (one bus short) | 72% | ×1.4 (step 4) | You live in the risky red |
| **Early try** (buses not optimised) | **60%** | ×1.7 (step 7, the deep red) | It only works with luck and nerve; expect stalls and a long push |

- **Siphons that reach the feed belts cut the base by 5% per group of 4** until you kill them. That ties the fight to the output, so the thieves are a real pull off the lever.

### 1c. The multiplier: rev into the red
This uses today's engine: the red band, the hidden limit inside it, and push steps (`Multiplier = 1 + PushStep × Steps`). The Turnover sets `PushStep` to 0.1, up to 8 steps.

| Step | Multiplier | Where the needle is | What the red costs |
|---|---|---|---|
| 0 | ×1.0 | Below the red | Nothing |
| 1-2 | ×1.1-×1.2 | The edge of the red (the safe margin) | Nothing; the engine roars |
| 3-4 | ×1.3-×1.4 | The red | **Strain:** +1 per second you stay there. At 30 strain, one face **knocks** and loses 10% of its share until you drop below step 3 for 5 s |
| 5-6 | ×1.5-×1.6 | Deep red | Strain ×2, **and the hidden limit can sit here** (as today's honest gauge) |
| 7-8 | ×1.7-×1.8 | Past where the limit usually is | Strain ×3. If you're over the limit: **STALL** |

**A stall:**
- The multiplier drops to ×1.0 and the bonus timer empties.
- The engine coasts down and needs a **hand-crank restart: 8-12 s of rhythm cranking (S1.3)**.
- During the restart the bar only fills at the base rate.
- Each stall also **scars one face: −5% of its share for the rest of the push**. That's the make-it-hard price: the risk is real, but it never ends the push on its own.

### 1d. The bonus timer
- **A rev-and-shift at the lever** (one rev, ~3 s) sets the bonus timer to full and lets you climb one step per rev.
- **When you leave the lever,** the timer drains. While any time is left, the multiplier holds.
- **When it hits 0,** the multiplier falls one step every 5 s, back down to ×1.0.

| Push time | Bonus timer when full |
|---|---|
| 0:00-2:00 | 50 s |
| 2:00-4:00 | 45 s |
| 4:00-6:00+ | 38 s |

- The waves (§2) pull you off every **40-60 s**. With an optimised factory, a clean trip off the lever fits inside the timer. With an early factory it doesn't, so you must climb higher before you leave.
- **The HUD** shows the bonus timer as a ring round the lever icon, visible from the walls. A low whistle-tone rises in the last 10 s. You can hear it while you fight.

### 1e. Knobs (range, first guess)
- `push_quota_s` 240-480, 360
- `push_fill_cap` 1.1-1.5, 1.25
- `push_step` 0.05-0.15, 0.1
- `push_steps_max` 6-10, 8
- `strain_knock_at` 15-60, 30
- `stall_crank_s` 6-15, 10
- `stall_scar` 0-0.1, 0.05
- `bonus_full_s` 30-60, 50 / 45 / 38
- `bonus_step_drop_s` 3-10, 5
- `siphon_feed_cut` 0-0.1, 0.05

---

## 2. The wave table (6 minutes)
**Who does what:**
- The Hands crew the wall slots and handle the fodder (Swarf, single Siphons) at a flat rate.
- **The player is pulled off by what the walls can't handle:** Whistles (kill one and the swarm scatters), Siphons on the feed (output), Knockers and Stokers breaking walls, Kindlers hunting the player at the lever.
- Every wave has **one pull**.

| Time | Wave | Who comes | The pull (what drags you off the lever) |
|---|---|---|---|
| 0:00 | **The heat spike** | The bowl's heat jumps, so the Swarf carpets wake on two sides (60). 8 Siphons slip in toward the feed belts | ~0:40: the Siphons reach the feed (−5% base) |
| 0:50 | 2 | 2 Whistles plant at the N and E walls (+80 Swarf), 4 Kindlers | ~1:30: the Whistles must die or the swarm doesn't stop |
| 1:40 | 3 | 2 Knockers charge the W wall; 2 Stokers lob clinker at the turrets | ~2:20: a wall breach |
| 2:30 | 4 | 120 Swarf, 3 Whistles, 12 Siphons | ~3:10: the feed and the Whistles at once; you choose |
| ~3:00 | **F2 · A face falls** | Raiders break a face; it stops (−25% base) | **Not your pull.** The first Hand leaves its slot and cranks it (§4) |
| 3:20 | 5 | 1 Old Knocker (it breaks walls), 2 Knockers, 3 Stokers | ~4:00: the walls open |
| 4:10 | 6 | A pack of 6 Kindlers comes **to the lever**, plus 150 Swarf | ~4:50: you fight *at* the lever, so revving and fighting overlap |
| 4:30 | **The Titan** (Lead call 12-06: IN) | One Ladle climbs out of a burst pit: the Titan moment of every extraction. 1 Bronze (spare). The Founder is dead by S3.12, so a Ladle is the only Titan left | It goes for a face |
| 5:00 | 7 · **Everything** | Swarf to the cap, 4 Whistles, 2 Old Knockers, 4 Stokers, Kindlers | Hold to the end. In the last minute, the Knockers you left alive out in the world strike in time with your engine (sound only) |
| 6:00+ | **Overtime** | If the bar isn't full yet: wave 7 again every 40 s, +15% each time | Every pull costs more |

- **The Founder doesn't join;** it's dead by S3.12, and the bible says there's only one. The 4:30 Ladle is the Titan.
- **Swarf cap:** ~60 live bodies; more wake as some die. Counts are totals per wave.
- **Wave size scales with the Hands you have:** about +10% enemies per 4 Hands over 12, so a big crew doesn't make it easy.

---

## 3. Failing, and what it costs (no instant game over)
| What goes wrong | What happens | Cost |
|---|---|---|
| You get back late | The multiplier slides one step per 5 s | Time: the push runs long, into overtime |
| Stall | Crank restart 8-12 s; the multiplier is reset | Time, and a −5% scar on one face for the rest of this push |
| A face falls | −25% base until it's cranked back | Time (the first Hand covers the first one) |
| **The Master goes down** | Up at the engine after 15 s. The multiplier is ×1.0 while you're down | Time |
| **The push breaks:** all 4 faces down for 20 s, *or* the bar not full by 12:00 | The engine falls back to idle and the Turnover is **scarred** | Repair = 25% of the Fittings' materials (~30 min of factory with the Hands). The bar resets. **You try again when ready.** The world goes on; raids come as usual |

So the punishment is **time, then a costly retry**, never a reload. An early try that fails tells you the factory isn't ready yet. Factory quality sets the difficulty, as the director asked.

---

## 4. The fallen face and the first Hand
- **~3:00 (F2):** raiders break into one face and it stops (−25% base). You **can't** go: you're needed at the lever, and the Kindlers are coming.
- **F3:** the first Hand (the one with the scorched handprint) leaves its wall slot and cranks the dead face back. It cranks **in your rhythm, with your stalls (S1.3)**.
  - It takes ~60 s, and the face comes back at 50%, then rises to 100% over 30 s.
  - Its wall slot is empty meanwhile, so that wall leaks; you feel the loss in play.
- **~30 s before the bar fills (F6):** its crank slows and stops, and its lamp goes out (the 40 s cutscene plays **right after the E1 beam and before E2**, per Storyline v07; the push never stops for a cutscene).
- **If you lose a second face,** no one comes. You crank it yourself (10 s) and lose your multiplier while you do.

---

## 5. What we can test in the Fight Gym today
**With today's code (no new code):**
- **Rev + red + the hidden limit + push steps:** the engine is in the Gym. Measure how many steps a tester can hold, and how often they stall at steps 5-8.
- **The round trip:** rev, run to the 25 m and 40 m posts, fight a pen spawn (Siphon / Kindler / Knocker ×5), and run back. Time it: the target is 40-60 s, inside the bonus timer.
- **Swarm load:** the 300-500 Swarm arena benchmark, with the swarm master as a stand-in Whistle (kill the master: does the swarm scatter?).
- **Fight at the lever:** spawn Kindler stand-ins at 12 m while revving. Can you do both?

**Needs a little code (a "Push drill" Gym mode; the Coder to re-cost, my guess ~0.5-1 day):**
- the bar, the bonus timer and the step drop;
- the waves from §2 as a script of pen spawns;
- a fallen-face switch (−25%).

Then the playtest question is: **does an 85% factory feel hard-but-fair, and does a 60% factory feel possible-but-brutal?**

---

## 6. Open
- ~~The Ladle at 4:30~~ **Lead call 12-06: IN.**
- **The red-line choice (GM picked this version, 12-06; bible §7):** the last input, after the bar fills.
  - When the bar fills, the waves freeze (the Witness's tick fills the sky), and the needle sits on the red line for a **10 s window**.
  - **Stop:** shift down. The world engine runs governed, and the open game starts at its normal level.
  - **Push past:** hold the rev through the red line for 3 s. In this window the hidden limit can't stall you, so it's a choice, never an accident. The open game then starts harder (raids +1 step, COLD timer −20%) **and richer** (warm ring +25%, engine output +15%), so overrun is a real trade, not just a challenge mode.
  - If the window runs out with no input, that counts as stop.
  - Stalls during the push itself never count as the choice.
- ~~Snapshot or live base?~~ **Lead call 12-06: LIVE buses**, so the Siphons on the feed matter.
- **Red-line choice: settled 12-06, the GM picked the 10 s window after the fill** (above). **Fail = scar and retry** (GM: each scar shows on the face like a new carving), and everything kneels **to the Engine**, facing past you (bible §7).
