# Jump start hand crank: tuning sheet (Systems, explore)
office-Systems, 2026-12-03. **For the director's "how many taps feels good" test.** The rule is decided (A, the Lab hand crank: `Systems - Jump start.md` §3b; build list `Systems - Jump start Coder list.md`). This sheet only says which knob does what and gives presets to try.

The numbers come from a small simulation of the Lab crank model: 20 runs per cell, including chuffs and the 65% catch chance. "Half-timed" means half the taps land within the window after a chuff. Real players will vary; the playtest decides.

---

## 1. The knobs, and how they feel
| Knob | What it changes | Feel | Range, default |
|---|---|---|---|
| `jump_crank_push` | Spin added per tap | **The main dial for tap count.** Lower = more taps, a heavier handle | 0.02–0.2, 0.05 |
| `jump_crank_bleed` | How fast spin bleeds off between taps | **Effort and rhythm.** Higher = you must tap fast or lose it all. It's a cliff: past ~0.06, slow tappers never catch | 0.02–0.22, 0.04 |
| `jump_crank_catch` | Spin needed for a catch at a chuff | The length of the last stretch. Higher = longer, more tense finish | 0.3–1, 0.6 |
| `jump_crank_window_s` | Time after a chuff that counts as "in time" | How forgiving the rhythm is | 0.08–0.3, 0.16 |
| `jump_crank_timing_mult` | Extra spin for an in-time tap | **How much rhythm pays.** 1 = rhythm doesn't matter; 2.5 = rhythm is nearly required | 1–2.5, 1.7 |
| `jump_crank_catch_odds` | Chance to catch at a chuff once fast enough (hidden) | Higher = fewer sputters at the end | 0.3–1, 0.65 |

## 2. Taps to relight by `jump_crank_push` (bleed 0.04, catch 0.6)
| push | 2 taps/s, blind | 2.5/s, blind | 3/s, blind | 2.5/s, half-timed | 3/s, mostly timed |
|---|---|---|---|---|---|
| 0.03 | never | never | never | never | 41 taps / 14 s |
| 0.04 | never | never | 67 / 22 s | 37 / 14 s | 23 / 8 s |
| **0.05** | never | 48 / 19 s | 35 / 11 s | **21 / 8 s** | 17 / 5 s |
| 0.06 | 45 / 22 s | 26 / 10 s | 22 / 7 s | 16 / 6 s | 12 / 4 s |
| 0.08 | 18 / 9 s | 17 / 7 s | 14 / 4 s | 11 / 4 s | 9 / 3 s |
| 0.10 | 13 / 6 s | 14 / 5 s | 10 / 3 s | 8 / 3 s | 7 / 2 s |

**Other dials** (push 0.05, 2.5/s, half-timed):
- `jump_crank_bleed`: 0.02 → 15 taps, 0.04 → 21, 0.06 → 60, 0.08 → never.
- `jump_crank_catch`: 0.4 → 13 taps, 0.5 → 16, 0.6 → 21, 0.7 → 29, 0.8 → 41.

## 3. Presets for the playtest
| Preset | push | bleed | catch | timing | Taps (with rhythm / blind at 3 a second) | Feel |
|---|---|---|---|---|---|---|
| **Quick** | 0.08 | 0.04 | 0.6 | 1.7 | ~9–11 / ~14 | A short rite; good if dark happens often |
| **Default** ★ | 0.05 | 0.04 | 0.6 | 1.7 | ~17–21 / ~35 | "Many taps": rhythm clearly pays, blind tapping still gets there |
| **Heavy** | 0.04 | 0.04 | 0.7 | 2.0 | ~22–39 / never blind | Rhythm almost needed; a real struggle under fire |
| **Epic** | 0.03 | 0.03 | 0.8 | 2.0 | ~38–95 / never blind | The biggest god; only for a late or story moment |

**Systems' pick to start: Default.** It matches the director's "many taps", and rhythm is rewarded but not required. It stays under the bot-check limit (relit within 60 s).

## 4. How to run the test
- Add the six knobs to the F12 tuning block with the presets as buttons. Show taps and seconds after each relight there only, never on the HUD.
- Try each preset 3 times: calm, then with a raid on, then tapping without timing.
- Ask one question: "too short / right / too long". Change `jump_crank_push` first, and touch the others only if the *feel* is wrong, not the length.
- Bot batch J2 (Coder list) prints this table from the real build.

## 5. Guards
- The bleed is a cliff: never ship above 0.06 without a playtest.
- Never show odds or a % on screen. The needle creeping toward the catch mark is the only read.
- Keep "Too heavy to crank by hand" meaning *direct* cranking only. The God Engine is cranked through the geared turning handle.
