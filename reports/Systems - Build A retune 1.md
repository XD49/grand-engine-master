# Systems: Build A retune 1 (after the Coder's first pass)

Systems Designer, 2026-12-01. Input: `Coder - Build A first pass.md` and bot log `bot_2026-12-01_13-58-26.txt` (40 min, items 1, 3, 5, 6 and 8 in; the tension director, item 2, not in yet).
These are numbers for the Coder. Nothing here is a director decision.

## 1. Raid pressure overshoots: why, and the new numbers

**What the log shows:**
- **15 raids in 40 minutes = one every 2.2 minutes.** Loop v3 plans one about every 4 minutes in tier 0.
- **From minute 10, every raid is 12–14 Siphons, plus Knockers.** That is today's Attention code: Attention sits at 90–100, which gives the shortest gap (`RaidGapHot` 120 s), the biggest size (2 + 10 × 1.0 = 12) and Knockers from `BruteFrom` 600 s. Loop v3 plans 10 → 23 Siphons over tier 0 and **no Knockers before the first nest** (SD-021).
- **5 of the 9 lost raids had 0–2 kills.** The bot was down, or mid-burn, when the raid hit: 12–14 Siphons walked off with 90–144 ore each time. These are the real bad raids.
- The 6 held raids were clean: 0–2 got away.

**So the main cause is too many, too big raids, not the bite.** Item 2 (the tension director) fixes that properly. Until it lands, these stopgaps keep the bot runs readable.

| Knob | Today | **Retune 1** | Why |
|---|---|---|---|
| `Fight.RaidGapHot` | 120 s | **240 s** (until item 2) | no gap under 4 min, as v3 plans |
| `Fight.BruteFrom` | 600 s | **off until the first nest** (item 7); until then, 2,400 s | no Knockers in tier 0 (SD-021) |
| `Fight.RaidSizeNow` | 2 + 10 × Att/100 | **min(that, 6 + 0.45 × play minutes)** (until item 2) | about 10 at 8 min, 24 at 40 min, as v3 |
| `Fight.BiterEvery` | 4 | **5** | one notch only. The gap and size fixes above do most of the work |
| `Gleaner.ChargeHit` | 15 | **12** | a Knocker charge takes 12% of your health, not 15% |
| `Fight.RegenDelay` / `RegenRate` | 8 s / 3 per s | **7 s / 4 per s** | a little more room between fights inside one raid |
| Siphon carry | 10 | **8** | a lost raid costs about 60–90 s of output, as planned, not 2–3 min |
| `Fight.RaidHeld` | 0 downs and ≤ 1/4 got away | **0 downs and ≤ 1/3 got away** | 2 of 14 escaping should still count as held |
| **New: the tell waits for the burn** | a raid can start mid-burn | **if a burn is running, the tell starts when it ships (at most 20 s later)** | a burn can't be stopped, so a raid during it is a down you can't answer. This goes into the tension director's "Never" list too |

**Targets for the next 40-minute run** (same as before):
- About 1 down per 5 raids late in tier 1. None in the first 3 raids.
- More raids held than lost.
- A lost raid costs 60–90 s of output.

**If the run misses:**
- Still more than 1 down per 3 raids: `BiterEvery` 6, then `ChargeHit` 10.
- 0 downs: `BiterEvery` back to 4.

## 2. Research runs about 4× too fast: the numbers are off, not only the bot

**Bot against Loop v3:**

| Gate | v3 plan (a person) | Bot | Bot is faster by |
|---|---|---|---|
| Automation (tier 1 starts) | ~0:40 | 9.1 min | 4.4× |
| Labs | ~0:50 | 14.9 min | 3.4× |
| Tier 1 complete (17 techs) | ~2:08 | 32.7 min | 3.9× |

**Is it the bot?** Partly. The bot does not learn, read or hesitate. A first-time person is maybe **1.5–2× slower** (R8 measures this). Even at 2×, a person would finish tier 1 at about 65 minutes, **half the planned time**. So the numbers are off too.

**What's off in `techs.csv`:**
- **Part costs are tiny next to output.** A tier-0 tech costs 2 gears + 3 iron bars. From minute 18 the bot carries 300–400 iron bars. Parts stop being a gate after about 15 minutes.
- **Research time is short.** All 17 techs take 495 s in total (8 min) before labs, and labs make it 2–4× faster.
- **Embers don't gate.** Column 2 asks 2 each; the bot had 19 by minute 24.
- **The real gates today** are hand-crafting gears before Automation, and the bot's own wish-list order.

**Proposed costs (for `techs.csv`, R8 checks them).** The rule, as in Factorio: research costs grow with the factory, and hand-crafted gears stay few before Automation (no chore).

| Column | Today (each tech) | **Retune 1 (each tech)** | Time today → new | Embers |
|---|---|---|---|---|
| 0 (tier 0) | Gear 2, IronBar 3; 15 s | **Gear 2, IronBar 20, CopperBar 10** | 15 → **60 s** | 0 |
| Automation | Gear 2, CopperBar 2, IronBar 2; 25 s; needs drills | **Gear 6, IronBar 40, CopperBar 20**; **needs drills, belts and inserters** | 25 → **150 s** | 0 |
| 1 (other) | Gear 2, CopperBar 2, IronBar 2; 25 s | **Gear 15, IronBar 40, CopperBar 25** (gears now machine-made) | 25 → **180 s** | 1 |
| 2 | Gear 4, IronBar 4; 45 s | **Gear 30, IronBar 60, Circuit 6** (Electronics itself: no circuits) | 45 → **300 s** | 4 |
| 3 | Circuit 3, Gear 4; 90 s | **Circuit 20, Gear 30** | 90 → 400 s | 6 |

**Expected effect:** about 3–4× slower research. With labs, research time for the 17 techs goes from about 3 min to about 15–20 min. The rest of the slowdown comes from parts: the 17 techs need about 270 gears, 700 iron bars (plus about 540 more inside the gears) and 30 circuits, so the player must build a real gear and circuit line. That is tier 1's job.

**Labs:** keep `LabBoost` 0.5 (0.75 with Lab speed I), but count **at most 4 labs** in tier 1 (today 10). Ten labs would undo most of the time cost.

**A bot "think time" knob (ask to the Coder):** add a 2–4 s pause between the bot's build decisions. Then the bot's pace line is close to a person's, and R8 can say "tier 1 complete at 1:55, target 2:08" directly.

**Order of work:**
1. Put these costs into `techs.csv`.
2. Run 40 minutes with think time on. Expect Automation at about 25–35 min.
3. Then the 2:20 h run (R1b).

**Risk:** stages and quotas also run ahead (stage 4 by minute 20). They only give gifts now, so they don't gate anything, but the gift pops may come too often. Check after this retune; `quota` in `knobs.csv` is the knob.
