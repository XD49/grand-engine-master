# M1 plan + token budget: baseline, plan B, plan C (home Lead, 5 Dec, APPROVED by the director 5 Dec ~01:15)
This adds to `Lead - Week plan 5-11 Dec (for approval).md` (the week's shape stays the same).

## 1. What a token costs, measured (not guessed)
- **Method:** I counted every model call in this PC's chat logs, then matched the counts against the weekly % we saw.
- **Last week:**
  - 1 Dec: 15,288 calls ≈ the 36% → 75% jump.
  - 2-3 Dec: ~9,700 calls took us from 75% to empty.
  - Since Fri's reset: 458 calls = 1%.
- **Rule of thumb: 1% of the week ≈ 400 calls. 100% ≈ 40,000 calls.** Big chats cost more per call (they re-read their whole context).

| Seat, one day | Calls (last week) | ≈ % of the week |
|---|---|---|
| Coder, busy day | 1,200-3,200 | **3-8%** |
| Lead, busy day | 1,200-3,200 | 3-8% |
| Art Director, render day | ~2,100 | ~5% |
| Systems / LD / UI / GM, active day | 600-1,200 | 1.5-3% |
| Token watch (hourly) + PA checks | ~300 | <1% |

- **Why we ran dry:** 1 Dec had 8 seats busy at once = ~38% in one day.
- **Not counted here:** Coder 2 on PC1 (it IS on the home account, director 5 Dec, so it's in the budget below) and the office (separate account).

## 2. Speed: estimates in "coder-days" were too long
- **Your note:** a 3-4 week job got done in 2-3 days.
- **So the real limit is not coding.** It is:
  1. your decisions and play time
  2. tokens
- **The plan below is built on that:**
  - Every coder always has **2+ days of already-approved work** queued, so nobody waits on you.
  - Your attention days (Sat/Sun/Mon) are for **decisions and play**, not watching code.

## 3. What is left in M1 (the full list), in order
**M1 is done when** you play 30 min and say "this is fun, move on" (ROADMAP), in **grey box**. Then **M1b** = the PS2 art + polish pass on the same content.

| # | Block | Items | Gate (your input) |
|---|---|---|---|
| 1 | **Foundation** | Recode part 1 → main; recode part 2 (co-op items + cut omens/gifts); new bot baseline | Your sign-off yes; play part 2 |
| 2 | **Fight core** | E1/E2 fight back; E3a-d harder raids (arrive together, no mercy, more/tougher, ladder B); Fight Gym; swarm test | Rate fights in the Fight Gym |
| 3 | **Swarm + new raiders** | Raider sim as plain data (if the test passes); Swarmling; Caller; ranged raider (GM names → Systems stats → Art grey box → code) | Names; stats; play each in the Fight Gym |
| 4 | **Guns + defence** | Pistol start + crafted ammo + melee at 0 ammo; Turret (fed ammo); gun/ammo research steps | Systems spec yes; play |
| 5 | **Building flow** | C4 hotbar + one-tab inventory + iso 2-row palette; C6 no back pile; C5 dolly-zoom switch; Build Gym | UI mockup yes; play |
| 6 | **Engine** | A1 needle follows heat; A2 hand-crank cold start; Engine v03b "Open Bore" into the game | Lab→Gym feel check |
| 7 | **Economy** | B1 research message fix; B2 research keys; D3 tray insert (no filter); Systems retune with no gifts | Systems spec yes |
| 8 | **First 10 min + HUD + sound** | Tutorial teaches the hotbar, ammo and turret; HUD v1 with the hotbar; loop sounds + the new raiders' sounds | UI/Sound cards |
| 9 | **The fun gate** | 30-min play + fixes | "This is fun, move on" |
| 10 | M1b | PS2 art for the M1 set, polish | Art cards |

**Rough calendar (baseline):**
| Week | Blocks | Your gates |
|---|---|---|
| **Week 1 (5-11 Dec)** | 1, 2, the specs + mockups for 3-5, start 5 | Sign-off; Fight Gym rating; specs + mockup yes |
| **Week 2 (12-18 Dec)** | 3, 4, finish 5 | Play the new raiders, guns, building |
| **Week 3 (19-25 Dec)** | 6, 7, 8, then 9 | **The fun gate ~Christmas** |
| Week 4+ | 10 (M1b) | Art cards |

**This week = about 1/3 of M1.**

## 4. Week 1 budget, built bottom-up
| Seat | Days busy | % per day | Week % |
|---|---|---|---|
| Lead (lean: Sonnet for routine mail, clear at 60%) | 7 | ~3.5 | **25** |
| Coder 1 (recode 2, quick fixes, C4) | 6 | ~5 | **30** |
| Coder 2 (Fight Gym, swarm test, E3), on the **home account** (director, 5 Dec) | 5 | ~5 | **25** |
| Systems (E3, ammo/turret, B2, raider stats specs) | 3 | ~3 | 9 |
| UI (hotbar + inventory mockup) | 2 | ~2.5 | 5 |
| LD (Gym sketches) | 1.5 | ~2.5 | 4 |
| GM (3 raider names) | 0.5 | ~2 | 1 |
| Token watch + PA checks | 7 | <0.5 | 2 |
| **Total** | | | **~100%** |

- **Daily checkpoints:** the week plan's targets (16 / 34 / 48 / 60 / 72 / 84 / 100%).
- **I check every morning** (sent to the PA) and at each decision batch.

## 5. Plan B: we use too much (over the target by 5+ points)
Cut in this order; each step saves ~5-10%:
1. **Seats:** design seats only on batch days; the Lead on Sonnet except for design.
2. **Build Gym:** keep B1 (placement yard); B2-B5 slip to week 2.
3. **The raider sim rewrite** slips to week 2 (keep the swarm test result).
4. **Pistol/ammo/turret placeholders** slip to week 2.
5. **C4** stays "started" (the hotbar works; the inventory slips).

**Never cut:** recode 1+2, the quick fixes, the Fight Gym, E3 harder raids. Those are this week's point.

## 6. Plan C: we finish early or have tokens left (under the target by 5+)
Pull forward in this order. **All already approved, so no one waits on you:**
1. D3 Factorio-style tray insert (small)
2. A1 needle follows heat (small)
3. The Swarmling + raider sim (if the swarm test passed)
4. C5 camera dolly-zoom switch
5. The Caller in grey box (after its name + stats yes)
6. A 60-min bot baseline + the Zoo map

**Rule:** extra work is pulled by **Thursday**, never as a late-night rush before the Friday reset.

## 7. Keeping you from being the wait
- **Sat afternoon + Sun 10:30/13:00:** one big batch of all the week's design calls: GM names, Systems specs, UI mockup, Gym sketches, E3 numbers. After that, week 1 needs only **play + yes/no** from you.
- **Weeknights:** play what landed (~30-45 min), answer the night batch, then a clean stop.
