# Milestone 1 on one page v04 (Systems; the GM helps with names)
Systems, Sun 6 Dec 2026. **The Monday final.** Replaces v03.
- **M1 =** the first fun loop of Side 1, story time 0:28-1:30: wake, feed and rev the Engine, a small yard, the first raids.
- **Hard rule:** 100% = the stage's optimum. **No gifts, no mercy.**

**Tags:**
- **[L]** = a row in Studio - Locked.md.
- **[NL]** = NOT a Locked row: a Lead call in the session log (12-06), or a spec the Lead accepted. It's to lock or to confirm in playtest A.

**v04 folds in, from the session log of 12-06 (17:39-17:58):**
- the kneel rule;
- start_belts 14 + the pinned starter coal;
- the Ground Shaft after playtest A;
- no crouch: the hide = dark + still;
- dark × cling = ×6;
- the 6 knob changes;
- the COLD tutorial steps;
- the first-timer maths for raids 1 and 2 (§8).

## 1. Minute by minute (session minute 0 = the Engine wakes)
"Optimum" is a perfect player. A first-timer runs about ×1.3 slower (the v07 clock).

| Optimum min | v07 story | What you do | What pushes back |
|---|---|---|---|
| 0:00 | S1.4-5 · 0:28 | **It roars**, then pulls back (20 s); the frost crawls in | The COLD timer starts (§5) |
| 0:01-0:08 | S1.6 · 0:30 | **Coal by hand**, from the pinned starter cluster in front of a south tray. Dig, carry, feed, rev, shift. The first ship ~0:02 | Each ship buys 300 s; the burn eats 1 item / 2.5 s |
| 0:10-0:12 | **S1.11** · ~0:40 | **Raid 1** [L lead-roadmap-calls]. The Siphons kneel at the warm edge (5 s, shootable), then rush the coal. Kindlers leap: roll, shake them off, shoot in the stun | 6 start clips |
| 0:12-0:20 | S1.7 · 1:00 | **Bars and the first drill**, 14 belts to the Engine, **clips from bars** (1 bar = 1 clip) | Every clip is a bar not shipped |
| ~0:20 | | **Raid 2** | Clips crafted since raid 1 decide the loss (§8) |
| 0:20-0:26 | S1.8-9 · 1:10 | **The ring is too small** for the iron. **No Ground Shaft in M1 build A**: it comes after playtest A [NL]. Until then you build inside 50-65 m | Warm ring (§7) |
| ~0:28 | | **Raid 3** | |
| 0:28-0:45 | S1.10 · 1:20 | **The yard grows:** research, inserters, the wall, the turret (~0:20-0:25) [L turrets-in-m1] | |
| ~0:36 | step 2 | **Raid 4: Kindlers in packs** | |
| ~0:44 | | **Raid 5**, and the M1 session ends | |

## 2. Each raid
- Points: Siphon 1, Kindler 2, Swarf 0.25.
- 2 groups within 20-40 s; no hold, no shrink, no bounty. Evolution from 25 points. Raids at most 8 min apart; raid 1 at 10-12 min [L lead-roadmap-calls]. The rest is [NL] (Coder 2's push 1 on coder2/m1-05).

| Raid | ~Min | Siphons | Kindlers | Swarf | Points | Hits to clear (Siphon 4, Kindler 6, Swarf 1; + grown) |
|---|---|---|---|---|---|---|
| 1 | 10-12 | 24 | 2 | 16 | **32** | ~132 |
| 2 | ~20 | 28 | 2 | 24 | 38 | ~148 |
| 3 | ~28 | 26 | 2 | 40 | 40 | ~156 |
| 4 | ~36 | 28 | **4** | 32 | 44 | ~168 |
| 5 | ~44 | 28 | **6** | 40 | 50 | ~188 |

## 3. What 100% play looks like
- **The Engine:** the COLD timer never hits 0. Every ship goes out in the safe red, with no stall.
- **Raid 1:** **0 coal lost, 0-1 down.** ~132 hits ÷ 70% ≈ 190 rounds ≈ 4.2 of the 6 clips. Each Kindler leap is rolled, and each Kindler dies inside one 0.9 s stun.
- **Between raids:** clips back to 6+, a wall on the smoke side, the turret before raid 4.

## 4. The one fun question
**Does the pull between tending the Engine (dig, feed, rev, stay warm) and the raids that come for its heat make you want to play past raid 3?**

---

## 5. Rule: the COLD timer [L systems-warm-ring-v01: "coded cold rules all keep"]
| | Rule | Knob |
|---|---|---|
| **Refill** | Each ship sets it to **full, 300 s**. Nothing else refills it in M1 | `smelt_base_s` 300 |
| **Drain** | 1 s per s. ×1.5 dark, ×4 under a Kindler cling (on you or on the Engine). **They multiply: dark + clung = ×6** [NL Lead call]. Runs in raids. **New, proposed [NL]: the total caps at ×6** (`cold_mult_cap` 6), so a cling on you and one on the Engine together don't stack to ×16-24 (§9) | `dark_cold_mult` 1.5, `cling_cold_mult` 4, `cool_pause_in_raid` 0 |
| **At 0** | COLD: the factory at 50%, the lever needs the 8-12 s crank, **the warm ring starts to fall** (§7) | `cold_power` 0.5 |
| **On the body** | While COLD, outside the ring = **4 hp/s, no regen** | `cold_hurt_hps` 4 |
| **HUD** | The engine ring, ice when COLD; the cold arc = the warm area left; at zero, 3 freeze steps (8 coal pips, crank, ship) [NL Lead call on UI Lean HUD v01] | UI |
| **Tutorial** | C1-C4 on the first real COLD / first full freeze (`Systems - Tutorial COLD step v01.md`). C4 has no "(0/8)": the HUD's 8 pips are the counter [NL Lead call] | Coder 1, after the lean HUD |

## 6. Rule: going dark [NL: the roadmap only; built on coder1/going-dark]
| | Rule | Knob |
|---|---|---|
| **Do** | **L** = the lamp off (a command, co-op ready [NL]). Sprinting, shooting, a bash, a craft or going down relights you | `dark_key` L |
| **Cost** | COLD drain ×1.5. Light radius 12 m → 4 m | `dark_cold_mult` 1.5, `lamp_r_m` 12 / `dark_r_m` 4 |
| **Hides you from** | **Kindlers only.** **Dark + still for 3 s** (M1 has no crouch [NL Lead call]): a Kindler further than 8 m loses you and searches 10 s. **After 8 s with no turn at you, it goes to cling to the Engine** (`engine_after_s` 8). So hiding saves your body and costs the Engine's warmth. It never breaks a cling | `hide_still_s` 3, `hide_lose_m` 8, `hunter_search_s` 10 |
| **Targets** | Siphons: the nearest coal/ore heap, chest or loaded belt. **Never the Engine hopper** [NL]. Kindlers: the warmest body within 40 m, else a running machine. Swarf: heat within 20 m, else the Engine face. The heat targeting + the Kindler hide are Coder 2's push 2 [NL] | `kindler_seek_m` 40, `swarf_seek_m` 20 |

## 7. Rule: the warm ring by fuel [L systems-warm-ring-v01]
- **Size:** R = fuel radius × (1 + 0.3 × stage). Coal (the only M1 fuel) = 50 / 65 / 80 m over stages 0-2.
- **Rise:** 2 m/s.
- **Fall when COLD:** R_full / 300 s, so **COLD to zero = 5 min**. Past the edge, buildings freeze: they keep their items and hp, and turrets stop. Cold never destroys anything.
- **Zero = full freeze:** only a 4 m ember zone stays warm. The full freeze shares the integrity-0 dark path [L].
- **Jump start:** 8 coal in the chamber + a 15-20 s crank + a ship. The starter seam never runs dry by hand. The dead-save audit (coder1/dead-save-audit) found no dead save.
- **The Ground Shaft** shrinks with the ring [L], but it is **built after playtest A** [NL].
- **The Siphon kneel** [L lead-enemy-attacks-v01; details NL Lead call 17:39]:
  - once per raid, 5 s, at the ring's moving edge, facing the Engine;
  - **no kneel when the Engine is COLD or at zero** (a cold Engine is easier to rob);
  - shootable; a hit doesn't break it.

## 8. First-timer maths, raids 1 and 2 (he loses coal, goes down ~0.5-1, isn't wiped)
**The base:**
- **The Master:** 100 hp; regen 8/s after 4 s untouched.
- **The pistol:** 10 rounds/s, 45 a clip.
- **Accuracy:** a first-timer hits **35%**, the optimum player 70%.
- **New Kindler** [NL: 6 knob changes accepted, applied on coder2/m1-05]: leap 15, drain 5/s, shaken-off stun 0.9 s, 6 hits to kill.
- **Siphon:** the shoulder does 8; the cornered claw does 25.

**Kindlers, per raid (2 of them):**
- **The first-timer** rolls 1 leap in 3, and takes ~2.5 s to roll free of a cling. In a 0.9 s stun he lands ~3 hits, so each Kindler needs ~2 landed clings.
- **One cling = 15 + 2.5 × 5 ≈ 27 hp.** 2 Kindlers × 2 clings ≈ **110 hp**, over ~60 s.
- **The bad moment:** both Kindlers cling within ~10 s, plus 1-2 Siphon shoulders. That's ~70 hp with no regen window, so he's down if he's already hurt. **~0.5-1 down per raid.**
- **The optimum player:** rolls every leap and kills each Kindler in one stun, so 0 hp.
- **The COLD cost:** ~10 s clung × ×4 = ~40 s off the 300 s; dark doesn't matter here, because you relight when you shoot.

**Ammo:**

| | Raid 1 (~132 hits) | Raid 2 (~148 hits: Kindlers ~14, Swarf on him ~12, Siphons ~128 incl. +14% grown) |
|---|---|---|
| He has | 6 start clips = 270 rounds | **only what he crafted since raid 1** (raid 1 empties the start clips) |
| Hits at 35% | ~94 | 3 clips: ~47 · 6 clips: ~94 · 9 clips: ~142 |
| After the Kindlers + Swarf | ~66 → ~16 of 24 Siphons killed | 3 clips: ~5 of 28 killed · 6 clips: ~15 · 9 clips: ~25 |
| Siphons that get home (the wrench catches ~2) | ~6 | 3 clips: ~21 · 6 clips: ~11 · 9 clips: ~1 |
| **Coal lost** (8 per sack) | **~48** (~110 at 25%) | **3 clips: ~170 · 6 clips: ~90 · 9 clips: ~10** |
| Downs | ~0.5-1 | ~0.5-1 |

**Why he isn't wiped, even at 170 coal:**
- Siphons never take from the Engine hopper or the loaded burn, so the next ship still goes and refills the COLD timer.
- The drills keep running.
- 170 coal ≈ 7 min of burn: a heavy loss, but you can win it back.
- The seam never runs dry by hand.

**The lesson:** raid 2's loss is set by how many bars he turned into clips. **That's the right pull** (clips vs ships), so no change.
- **One trouble hint proposed [NL]:** after raid 1, if he has 0 clips, show once: **"Out of rounds. Make clips from bars."**

## 9. Is ×6 under a cling while dark survivable?
- **Yes, alone.**
  - A cling never ends by itself, but the drain downs him in ~17 s at worst (15 + 5/s from full health).
  - So the most one cling can cost is ~17 s × 6 ≈ **100 s of the 300 s**.
  - In practice: ~2.5 s × 6 ≈ 15 s per cling.
  - And dark while clung is rare: shooting or a bash relights him.
  - **No cap is needed for ×6.**
- **The real risk is stacking:** one Kindler on him and one on the Engine (raid 4-5 packs). By the rule as written that's ×4 × ×4 × 1.5 = **×24: 300 s gone in 12.5 s**. That's a spiral, not a lesson.
- **Proposed [NL]:** clings don't stack: **the drain = the biggest cling × dark, capped at ×6** (`cold_mult_cap` 6).

## Open (for the Lead, Monday)
1. Lock rows still missing: going dark (§6), the Siphon kneel details, start_belts 14 + the pinned starter coal, the 6 knob changes, the COLD tutorial steps, the Ground Shaft timing. All are [NL] above.
2. ~~`cold_mult_cap` 6 and the clip hint~~ **Lead: yes to both.** The hint reads "Make clips from bars" (4 words), shown once when the gun is dry with no clips carried. Both are with Coder 1.
3. After playtest A: re-check the ×6 and the Kindler numbers against the real downs.
