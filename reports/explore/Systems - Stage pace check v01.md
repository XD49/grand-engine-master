# Stage pace check v01 (Systems)
Systems, Sun 6 Dec 2026.
- **The source:** PC1's 45 min bot on `coder1/stage-end`, with main's raid table (not m1-05). The bot aims at ~26-29%, so it's a first-timer or worse.
- **The targets:** `Systems - M1-11 stages 1-3 no gifts v01.md` §2. M1 one page v04 doesn't carry stage times; M1-11 does.

## 1. Stage times vs the lines
Stages are counted per stage: 2,000 / 6,000 / 18,000.

| Stage end | Best player (M1-11) | First-timer (M1-11) | Bot | Rate |
|---|---|---|---|---|
| 1 | ~0:15 | ~0:20 | **0:06.5** | ~310 /min |
| 2 | ~0:30 | ~0:40 | **0:19.8** (13.3 min) | ~450 /min |
| 3 | ~0:45 | ~0:58 | **not by 0:45** (14,090 / 18,000) | ~560 /min |

**Stage 3, projected:** 3,910 left ÷ ~560 a min ≈ 7 min, so **~0:52**.
- That's **inside M1-11's pass band** (stage 3 between 0:45 and 1:00), and close to the first-timer line.
- The lost raids at 28 and 36 cost some of that rate. A better aim would end it nearer 0:48.

**Verdict:**
- **Stage 3 is right.**
- **My stage 1 and 2 lines were wrong, not the game.** A hand-fed Engine makes 2,000 by ~6-7 min, before raid 1. Stage 2 lands with raid 2 (~20 min).
- **New lines** (replace M1-11 §2):
  - best player ~0:05 / ~0:15 / ~0:40;
  - first-timer ~0:07 / ~0:20 / ~0:52.

## 2. Is stage 3 at 18,000 right for a 30-minute playtest A?
- **Yes. Leave it.** In 30 min he sees **two stage ends**:
  - ~0:07: the ring grows 15 m, before raid 1;
  - ~0:20: the ring grows again, with raid 2.
- He doesn't see stage 3, and that's fine. Playtest A asks the fun question (v04 §4: does the pull make you want to play past raid 3?), not "can you finish M1".
- A stage 3 end inside 30 min would need the quota cut ~45%. That would make stages 1-2 trivial (stage 1 at ~4 min), against the hard rule.
- **Knob: `FirstQuota` 2000, leave it.** The only change is to the doc lines.
- **If the director wants stage 1 to land after raid 1** (wake → raid → first growth), the knob would be a stage 1-only quota ×2 (4,000 ≈ 0:12). **I don't recommend it.** The early growth before raid 1 gives him room for the first drill, which is the point.

## 3. Should a nest (with a Knocker herald) exist in M1's first 45 min? **No.**
- **Locked lead-roadmap-calls (12-06):** M1 raids = Siphon, Kindler, Swarf only; **the Knocker stays in the Fight Gym**. A Knocker herald at 41 min breaks it.
- **Locked milestones-are-fun-checks:** one new fun per milestone. The nest is a fight you choose to walk out to (sys-loop), and the roadmap puts expeditions in Side 2. It's a second, unproven fun inside M1.
- **The code today:** `nest_first_after_s` 600 after Automation, so it dug in at 41.3 min. And `knocker_half_after_nest_min` / `knocker_all_after_nest_min` then put Knockers into raids.
- **Fix for M1:** `nest_first_after_s` 600 → **0 = no nest** (or a separate `nests_on` 0 if 0 already means "now": Coder 2 checks).
  - With no nest, the Knocker knobs never fire.
  - Raid 5 at ~44 min then comes from the raid table (28 / 6 / 40), not from a nest.
- **The nest returns in the milestone that tests expeditions**, with its Warm Crater twist.

## 4. To note for the m1-05 report
- Raids 3 and 4 were lost at the bot's ~27% aim, on main's soft table.
- Judge them only on m1-05's table and the new Kindler numbers, against v04 §8.
