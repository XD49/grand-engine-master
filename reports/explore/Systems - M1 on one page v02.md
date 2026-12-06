# Milestone 1 on one page v02 (Systems; the GM helps with names)
Systems, Sun 6 Dec 2026. **FINAL for review** (replaces v01). Job M1-03.
- **M1 =** the first fun loop of Side 1, story time 0:28-1:30: wake, feed and rev the Engine, a small yard, the first raids.
- **Locked 12-06:** M1 raids = Siphon, Kindler, Swarf. The first raid comes 10-12 min after the Engine wakes. The turret stays in M1. Storyline v07 is the spine.
- Hard rule: 100% = the stage's optimum. **No gifts, no mercy.**

![timeline](Systems%20-%20M1%20on%20one%20page%20v01%20timeline.svg)

## 1. Minute by minute (session minute 0 = the Engine wakes)
"Optimum" is a perfect player. A first-timer runs on the v07 clock, about ×1.3 slower.

| Optimum min | v07 story | What you do | What pushes back |
|---|---|---|---|
| 0:00 | S1.4-5 · 0:28 | **It roars**, then pulls back (20 s); the frost crawls in | The COLD timer starts (§5) |
| 0:01-0:08 | S1.6 · 0:30 | **Coal by hand:** dig, carry, feed, rev and shift. First ship ~0:02. Hand mining unlocks the drill by doing | Each ship buys 300 s; the burn eats 1 item / 2.5 s |
| 0:10-0:12 | **S1.11** · ~0:40 | **Raid 1.** The lamps kneel (5 s, you can shoot), then the rush for your coal. Break a Kindler cling; go dark (§6) | 6 start clips (§8); Siphons at 6.5 m/s (you sprint 6.75) |
| 0:12-0:20 | S1.7 · 1:00 | **Bars and the first drill**, a belt to the Engine, clips from bars (1 bar = 1 clip) | Every clip is a bar not shipped |
| ~0:20 | | **Raid 2** | |
| 0:20-0:26 | S1.8-9 · 1:10 | **The ring is too small:** a build at the iron freezes half-built, so you drag the first Ground Shaft out | Heat = build area (§7) |
| ~0:28 | | **Raid 3** | |
| 0:28-0:45 | S1.10 · 1:20 | **The yard grows:** research, inserters, the wall, the turret (~0:20-0:25) | |
| ~0:36 | step 2 | **Raid 4: Kindlers in packs**, hunting you at the lever | |
| ~0:44 | | **Raid 5**, and the M1 session ends | |

## 2. Each raid
- Points: Siphon 1, Kindler 2, Swarf 0.25.
- E3 rules: 2 groups within 20-40 s; no hold, no shrink, no bounty.
- Evolution from 25 points.
- Raids are at most 8 min apart; raid 1 lands at 10-12 min.

| Raid | ~Min | Siphons | Kindlers | Swarf | Points | Hits to clear (Siphon 4, Kindler 6, Swarf 1; + grown) |
|---|---|---|---|---|---|---|
| 1 | 10-12 | 24 | 2 | 16 | **32** | ~124, **~132** with ~8% grown |
| 2 | ~20 | 28 | 2 | 24 | 38 | ~148 (+14%) |
| 3 | ~28 | 26 | 2 | 40 | 40 | ~156 (+16%) |
| 4 | ~36 | 28 | **4** | 32 | 44 | ~168 (+20%) |
| 5 | ~44 | 28 | **6** | 40 | 50 | ~188 (+27%) |

## 3. What 100% play looks like
- **The Engine:** the COLD timer never hits 0. Every ship goes out in the safe red with no stall. The drill is in by ~0:08.
- **Raid 1:** **0 coal lost, ≤ 1 down.** ~132 hits ÷ 70% ≈ 190 rounds ≈ 4.2 of the 6 clips. You stand at the right side, shoot first, and break the cling in under 1.5 s.
- **Between raids:** clips back to 6+, a wall on the smoke side, the shaft out by ~0:24, a turret up before raid 4.
- **Raids 4-5:** go dark or fight at the lever, and still ship.

## 4. The one fun question
**Does the pull between tending the Engine (dig, feed, rev, stay warm) and the raids that come for its heat make you want to play past raid 3?**

---

## 5. Rule: the COLD timer
There is **one COLD timer: the Engine's warmth**, and in the ring it is yours too. It's the smelter's BASE countdown (`smelt_base_s` 300), made into a real loop.

| | Rule | Knob |
|---|---|---|
| **Start / refill** | Each ship sets it to **full, 300 s**. Nothing else refills it in M1 (no kill refill; the Recuperator is M2). There's no banking above full | `smelt_base_s` 300 |
| **Drain** | 1 s per s. **×1.5 while you're dark** (§6). **×4 while a Kindler clings to you** (it drinks the Engine's heat through you). The clock **keeps running in raids** | `dark_cold_mult` 1.5, `cling_cold_mult` 4 (new), `cool_pause_in_raid` 1 → **0** |
| **At 0** | The Engine goes **COLD**: the factory runs at 50% (locked A1), and the lever needs the hand crank (8-12 s of rhythm) before a ship can refill it. The ring does NOT shrink: that's §7, a proposal on a card | `cold_power` 0.5, crank as today |
| **On the body** | While COLD, standing outside the ring costs **4 hp/s, and you don't regen**. Inside the ring you're safe | `cold_hurt_hps` 4 (new) |
| **HUD** | The hot time on the engine ring, ice colours when COLD (locked lead-hud-less-info) | UI |

## 6. Rule: going dark
| | Rule | Knob |
|---|---|---|
| **Do** | Press **L**: the lamp goes off. You can walk and crouch. **Sprinting, shooting, a bash or a craft relights you at once** | `dark_key` L |
| **Cost** | The COLD timer drains ×1.5. Your light radius drops 12 m → 4 m (you see less, and so do your shots) | `dark_cold_mult` 1.5, `lamp_r_m` 12 / `dark_r_m` 4 (new) |
| **Hides you from** | **Kindlers only.** Dark + crouched and still for **3 s** = any Kindler further than **8 m** loses you. It searches your last spot for **10 s**, then picks the next warm target. Inside 8 m it always finds you. It **never** breaks a cling (that's a roll or a melee within 1.5 s) | `hide_still_s` 3, `hide_lose_m` 8, `hunter_search_s` 10 |
| **How raids pick targets** | **Siphons** go for the nearest coal/ore heap, chest or loaded belt (light doesn't matter). **Kindlers** go for the warmest body within 40 m: a lit Master (heat 3) > a Siphon lantern (1) > a dark Master (0, unless within 8 m); with no body, the nearest running machine. **Swarf** go for the nearest heat within 20 m (a lit Master or a running machine), otherwise they flow to the Engine face | `kindler_seek_m` 40, `swarf_seek_m` 20 (new) |
| **Limit** | There's no cap. The COLD timer is the limit: hide too long and the Engine goes cold | |

## 7. Rule: heat = build area, and the COLD shrink: PROPOSAL
> **PROPOSAL. It clashes with Locked 2026-12-04 lead-world-rules-calls (6)**: "Frost swell look-only; the rule edge moves at stage end" (Power.cs: R never drops). **The lock stands; this is on a card** (`reports/board/systems-cold-shrink.json`).
>
> **What COLD costs without the shrink (the lock as built):**
> - the factory at 50%;
> - no ship until the 8-12 s crank;
> - the raids keep coming at a half-speed yard;
> - 4 hp/s with no regen outside the ring.
>
> **Is that hard enough for M1? Yes, just.** The real price is time: a cold minute costs ~½ minute of output, plus the crank, while the raid clock keeps running. What it lacks is a *visible* threat to the yard: the frost swells but nothing stops.

The proposal (option B on the card):
- **Warm:** R = 50 m + 15 m per stage (locked, radial heat). The frost front rolls out at 2 m/s.
- **COLD (timer at 0):** the frost creeps **in at 1 m/s**, down to a floor of **R × 0.5** (25 m at stage 0, ~25 s). After the restart and the next ship it rolls back out at 2 m/s.
- **Builds past the frost edge freeze:**
  - they stop, with no power and no belt movement, and keep their items and hp;
  - half-built ghosts stop building;
  - nothing can be placed there.
  - **Nothing is destroyed by cold.** The price is time, plus a yard that raiders hit while it stands still.
- **Ground Shafts** carry the warm edge out along them as today. A shaft past the frost also freezes, so the edge falls back to the ring.
- **Knobs:** `cold_creep_mps` 1, `cold_floor_share` 0.5 (new), `heat_warm_mps` 2 (as now).

## 8. First-timer maths: raid 1 (he loses coal, he is not wiped)
- **His supply:** the pistol fires at 10 rounds/s; a clip holds 45 and a reload takes 1.5-2.2 s. 6 clips = 270 rounds. A first-timer crafts 0-1 more.
- **His accuracy:** **35%**. The bots hit 22-50% (bot20); a new human under fire hits about the same.
- **The raid:** ~132 hits, so he would need ~377 rounds ≈ **8.4 clips. He has 6, so he runs dry.**

| Step | Number |
|---|---|
| Hits he can land: 270 × 0.35 | **~94** |
| Spent on what jumps him first: 2 Kindlers (12) + 16 Swarf (16) | 28 |
| Left for the Siphons: 66 hits ÷ 4 | **~16 of 24 killed** |
| Siphons that reach the coal | **~8**, carrying 8 each = 64 coal |
| Loaded Siphons are slow, and the wrench (4 bashes) catches ~2 | **~48 coal lost** |
| Trigger time: 27 s + ~5 reloads (~10 s) | ~37 s, while the raid lands over 20-40 s, so he's still shooting when they reach the heap |
| Downs: Kindler pounce 25 + cling 5/s, Siphon hit 25, regen 8/s after 4 s | **~0.5-1 down** (half his clips drop, but he's nearly empty anyway) |

**Why he isn't wiped:**
- 48 coal is ~2 min of burn. Hand digging gets it back in ~40 s plus carrying.
- **Siphons never take from the Engine hopper** (they kneel to it; a lore fit), so whatever is loaded can still ship and refill the COLD timer.
- Worst case, 25% accuracy: ~14 Siphons get through and ~110 coal is lost. Still not wiped: he hand-digs 8 for the next ship within the 300 s.

**Verdict: no change to raid 1.** It's hard, and 100% is the optimum: an optimum player loses nothing, and a first-timer loses ~40-110 coal and goes down about once.
- **The one guard:** the hopper rule above. Without it, a 25% player can lose every lump and stall in the first raid, which is a spiral and not a lesson.
- **Code:** a Siphon's loot targets skip the Engine hopper and the loaded burn (`siphon_skip_hopper` 1, new).

## Open
1. ~~The Recuperator~~ **Lead call 12-06: out of M1.** v07 line 142 needs the GM to move it to M2.
3. **The cold-shrink card** (§7): keep the lock / shrink for real / shrink only from M2. Systems' lean: **only from M2**.
2. Heat A1 'luck' (`luck_per_heat`) and the stage-end offers are cut in M1-11 (stages 1-3 with no gifts), next.
