# Fight specs v01: E3 a-h, the pistol + crafted ammo + melee, the turret (Systems, explore)
Systems, 2026-12-05. **Everything here is PROPOSED** unless a row says LOCKED. ★ = my pick where there are options.
- **ROADMAP items:** M1 IN, "the side-1 raiders ... new for M1: the Caller, the ranged raider, the Swarmling", "the pistol + crafted ammo", the Turret (Locked `turrets-in-m1`, 12-05); Lead M1 plan blocks 2, 3 and 4.
- **Source:** `reports/Lead - Playtest 2026-12-04 plan (for approval).md` §E (approved 12-05 01:15). Knob values today are from `knobs.csv` on `main` (fb802b10).
- **Not in this file (on hold or other owners):** the engine/smelter idea, B2 research keys, the tray insert (D3), the inventory/hotbar UI (C4, UI's mockup). Where ammo touches them, I only say what the fight needs.
- **Names:** Swarmling, Caller, ranged raider, pistol, Repeater, clip, Hard rounds and Gun turret are **working names**. The GM names everything the player sees (engine words, no casino words).
- **Units:** health is counted in shots (gun damage 1 = one pistol round), as in sys-fight-numbers-v1. Speeds are in m/s. The Master sprints at 6.75.

---

## 0. The whole picture in one table
| Item | One line | Effort | Coder 2 order |
|---|---|---|---|
| E3a Arrive together | A raid lands as 2-4 big groups within 20-40 s | knobs (+ a small group rule) | 1 |
| E3b No mercy | No wave hold, no shrink, no first-raid softeners | knobs | 1 |
| E3c More, faster, tougher | Raid 1 = 24 Siphons + 5 Glowplugs; Siphon 4 hp, 6 m/s; points ×1.8 | knobs | 1 |
| E3d Ladder B + evolution | Ladder B on now; "grown" raiders take a growing share as you ship | switch + a variant rule | 1 (switch), 7 (grown) |
| Pistol + ammo + melee | A pistol, 10 clips to start, clips from iron bars; the wrench bash | ~1.5 days | 2 |
| E3h Swarmling | 1-shot fodder in packs of 16-40 | after the swarm spike | 3 |
| E3e Caller | Plants at the base edge and calls; kill it in 6 s or the next raid grows | ~1-2 days | 4 |
| E3f Ranged raider | Slow shelling raider that outranges turrets; you run out and kill it | ~1-2 days | 5 |
| Turret | Gun turret fed with the same clips, unlocked by early research | ~1.5 days (+ Coder 1's building half) | 6 |
| Gun/ammo upgrades | Repeater (today's gun) + Hard rounds, by research | knobs + 2 tech rows | 8 |

**The difficulty sum for raid 1 (12 min), pistol only, no turrets:** 24 Siphons × 4 + 5 Glowplugs × 10 = **146 hits** (+ 16 Swarmlings × 1 = 162 if Q2 is yes). At ~70% accuracy that's **~230 rounds ≈ 23 clips, ~65 s of trigger time** with the pistol. Today: 48 hits, under 5 s. So it's about 13× more work, spread over a 90-120 s fight. That's the director's "harder, not earlier". The bots tell us if it's too much (§11).

---

## 1. E3a: Arrive together
**What the player feels:** the smoke front rolls in, and then **a lot of them at once**, not a trickle of 2-3. You have to choose where to stand, and you can't clean up one group before the next one comes.

**Rules:**
- A raid is split into **groups by points**: one group per 25 points, at least 2, at most 4.
- All groups leave the front within a **20-40 s span** (today 60-150 s).
- The waves stay: `wave_count` 3, `wave_gap_s` 14 (the director's plan keeps them). Groups land inside the waves.
- **Target:** at least 80% of a raid's raiders are on the field within 40 s of the first one appearing.

**Knobs:**
| Knob | Now | New |
|---|---|---|
| `first_raid_groups` | 6 | **2** |
| `raid_span_min_s` | 60 | **20** |
| `raid_span_max_s` | 150 | **40** |
| `raid_pts_per_group` (new) | — | **25** |
| `raid_groups_min` / `raid_groups_max` (new) | — | **2 / 4** |
| `wave_count`, `wave_gap_s` | 3, 14 | kept |

**Coder 2 first:** the three knob changes (no code). Then check how groups and waves combine in the raid code, and add the per-points group rule only if raids after the first still trickle.

**Bot check (M1-R):** log `raid_group_spawn` with the time. Pass: 80% of a raid on the field within 40 s, in ≥ 90% of raids.

---

## 2. E3b: No mercy
**What the player feels:** when you're losing, it keeps coming. Holding on is your doing, not the game's.

**Rules:**
- No wave hold and no wave shrink.
- No first-raid softeners: the Glowplug hits full in raid 1, and the Siphon aggro is the same in every raid.
- **Strain stays** as a measure (for the bots, sound and later music). It no longer changes the raid.
- This overrides one part of the locked shape B (sys-pressure: "the wave held at Strain 80"). The director's yes to E3b is the newer call. The rest of shape B (surges and rests, relax 120 s, no strays) stays.

**Knobs:**
| Knob | Now | New |
|---|---|---|
| `wave_hold_strain` | 80 | **999** (off) |
| `wave_shrink` | 0.3 | **0** |
| `first_raid_hunter_dmg_mult` | 0.75 | **1** |
| `fight_siphon_aggro_m` | 8 (5 in raid 1) | **12** in every raid (E2) |

**Coder 2 first:** the knobs. If a first-raid-only aggro value is hard-coded anywhere, remove it.

**Bot check:** `wave_held` and `wave_shrunk` events = 0 in every run. Strain bands are still logged but are no longer a pass mark for the raid code (only for difficulty).

---

## 3. E3c: More, faster, tougher
**What the player feels:** the first raid is a real fight: ~146 hits to clear, about 23 pistol clips and 65 s of trigger, and you can only just outrun a Siphon.

**Rules:**
- **Raid 1 (lands ~12 min, director 12-04):** 24 Siphons + 5 Glowplugs (+ a Swarmling pack if Q2 is yes).
- Siphon: hp 3 → **4**, speed 5 → **6**. You sprint 6.75, so you gain only 0.75 m/s: you can escape, but not forever.
- **Later raids scale with it:** the raid points from shipping are multiplied by **1.8**. The M1 pack curve (16 → 28-34 at 0:40 → 38-46 at 1:20 → 44-52 at 1:45) becomes **34 → 50-60 → 70-85 → 80-95**.
- Points: Siphon 1, Glowplug 2, Knocker 14, Swarmling 0.25, Caller 4, ranged raider 5.
- **Alive caps:** the big raiders keep `max_alive` 30. Swarmlings get their own cap (`swarm_max_alive`, §6), so they never push the elites out.

**Knobs:**
| Knob | Now | New |
|---|---|---|
| `first_raid_siphons` | 10 | **24** |
| `first_raid_hunters` | 3 | **5** |
| `fight_siphon_hp` | 3 | **4** |
| `fight_siphon_speed` | 5 | **6** |
| `raid_points_mult` (new) | — | **1.8** (applies after raid 1) |
| `first_raid_by_min` | 12 | **12 kept** (this supersedes my M1 pack's 10) |

**Coder 2 first:** knobs, plus the one new multiplier on the raid-point formula.

**Bot check (M1-F):** first raid: ≤ 2 downs in 7 runs, fight length 90-150 s. Raids 2-6: 0.15-0.35 downs per raid.

---

## 4. E3d: Ladder B on + evolution
**What the player feels:** the raiders get bigger as your engine gets louder. Big ones are easy to spot, and at some point your pistol isn't enough and you want the next gun or the better rounds.

**Part 1, ladder B ON (it's built but off):** Siphon 1.3 m / 4 hp (E3c), Glowplug ~3 m / **10 hp**, pounce 12 m; Knocker ~5 m / **40 hp**, front plate ×0.25 within ±45°, hit 40, charge 35, points 14 (Locked of-sys-raider-size B; Coder list `reports/Systems - Raider ladder v1 Coder list.md` steps 1-3). No Seizer/Deadblock in M1.

**Part 2, evolution. Options:**
| | What | Feel | Cost |
|---|---|---|---|
| **A ★ Grown kinds** (Factorio small → medium → big) | Past an evolution threshold, a share of each kind spawns as a **grown** raider: ×1.2 size, darker shell, ×2 hp, ×1.25 hit. Same AI | You can see the threat: "a big one". The old gun is honestly worse against it | A scale + a tint on the director's models; no new animation |
| B Hidden hp creep | All raiders' hp ×(1 + 0.5 × evo) | Feels like your gun got weaker for no reason | Knob only |
| C Mix only (M1 pack) | Hp is fixed; only the share of Glowplugs, Knockers and new kinds grows | Gets harder, but your gun never stops being enough | Nothing |

**Rules (A):**
- Evolution comes from **raid points**, so it's driven by shipping (Locked: the raid rate comes from engine shipping, never play time): `evo = clamp((points − 34) / (90 − 34), 0, 1)`.
- The grown share per kind = `evo × 0.5`, so at most half are grown by the end of M1.
- Grown Siphon hp 8, grown Glowplug hp 20. There's no grown Knocker in M1 (it's already the heavy).
- The answer: Hard rounds (×1.5, §10) bring a grown Siphon back to 6 shots; the Repeater brings back the fire rate.

**Knobs:** `fight_ladder_b` 0 → **1** (or the existing switch name), `evo_points_start` 34, `evo_points_full` 90, `evo_grown_share_max` 0.5, `grown_scale` 1.2, `grown_hp_mult` 2, `grown_hit_mult` 1.25.

**Coder 2 first:** turn ladder B on (step 1 = knobs; steps 2-3 scale + plate are already built per the playtest plan). Grown kinds come late (item 7): a spawn-time flag on the raider data.

**Bot check (M1-F + M1-S):** time to kill per kind and grown/normal (Siphon ≤ 0.8 s with the pistol; Glowplug 1.5-3 s; Knocker 6-15 s side-on). Log `evo` per raid. **The upgrade check:** a bot with no Repeater or Hard rounds should take ≥ 1.5× the downs of an upgraded bot in raids after 1:15. If the two are equal, the upgrades don't matter and evolution needs to be stronger.

---

## 5. The pistol, crafted ammo and melee (E3g)
**What the player feels:** you're never unarmed, but every shot came out of your factory. Running low in a raid is scary, and a full ammo chest is a good feeling. If you run dry, the wrench still lets you fight.

### 5.1 The pistol (your start gun)
| Stat | Pistol (start) | Today's gun (becomes the Repeater, §10) |
|---|---|---|
| Fire | 6 shots/s, auto while held | 10/s |
| Mag | **10** (one clip) | 30 |
| Reload | 1.4 s | 1.8 s |
| Damage | 1, falloff from 12 m to 25% at 25 m | same |
| Spread | 1.5° | 2° |
| Sustained rate | 10 / (1.67 + 1.4) ≈ **3.3 hits/s** | ≈ 6.25 |

- The gun is a hotbar item (C4). Left click shoots, right click aims, R reloads.
- **No new gun feel work:** the pistol is today's gun with 4 knobs changed. Gun punch, hit-stop and sound stay; Sound may want a lighter shot for the pistol later (not M1-blocking).

### 5.2 Ammo
- **The item: a clip = 10 rounds**, stack size 100 (one-tab inventory, C4). Both guns and the turret use the same clips.
- **Rounds pool:** the gun draws from all the clips you carry, and **a reload never wastes rounds** (the leftovers go back as a part-used clip). HUD: `mag / rounds carried`.
- **The start:** you begin with the pistol + **10 clips** (100 rounds), like Factorio's 10 magazines.
- **The recipe:** **1 iron bar → 2 clips**.
  - By hand: 1 s per craft, from the inventory window. C4 needs a small "make" list; UI's mockup shows it (Q5).
  - In an Assembler: 1 s per craft (after Automation).
- **Why 1 → 2:** the bot hauls ~8-10 bars a minute (bot 40-60 min logs), roughly half of them iron. One raid costs ~23 clips (§0), so ~12 iron bars every 5-8 min ≈ 35% of the iron at that point. At 1 → 1 it would be ~70%, which starves research. **Target: ammo (gun + turrets) eats 15-30% of the iron bars in tier 0-1.**
- **The tutorial (step 13, ~9-10 min, before the raid):** "make 10 clips". That's 5 iron bars, giving 200 rounds for raid 1 (~230 needed at 70% accuracy). So you'll run close, and the wrench (§5.3) or a second craft mid-fight covers the gap. **Running close in raid 1 is on purpose.**
- **A down keeps your ammo** (the C6 spill rule drops ore, never clips or the gun).
- **Co-op ready:** craft, load turret and drop are commands (`Cmd`); each player's clips are their own, and turret clips belong to the turret.

### 5.3 Melee: the wrench bash
- **Key: V** (any time, with anything held). **With the gun empty and no clips, left click bashes too.**
- Damage 2, swing 0.6 s, reach 2.0 m, a 100° arc in front, hits up to 3 raiders, knockback 1.5 m. A Siphon is stunned 0.4 s.
- **What it does:** a Swarmling dies to 1 bash (3 per swing). A Siphon takes 2 bashes. A Glowplug takes 5, which is a bad trade on purpose. The Knocker's plate takes ×0.25.
- Feel: a heavy steel clank and a short hit-stop (the gun's `fight_hitstop_*` values). Bot rule: bash when ≥ 2 Swarmlings are within 2 m.

**Knobs:**
| Knob | Value |
|---|---|
| `gun_pistol_rate` / `_mag` / `_reload_s` / `_spread_deg` | 6 / 10 / 1.4 / 1.5 |
| `clip_rounds` | 10 |
| `clip_stack` | 100 |
| `start_clips` | 10 |
| `clip_per_iron` | 2 |
| `clip_hand_s` | 1.0 |
| `clip_asm_s` | 1.0 |
| `tut_make_clips` | 10 |
| `melee_dmg` | 2 |
| `melee_swing_s` | 0.6 |
| `melee_reach_m` | 2.0 |
| `melee_arc_deg` | 100 |
| `melee_max_hits` | 3 |
| `melee_knock_m` | 1.5 |
| `melee_stun_s` | 0.4 |
| `ammo_endless` (test switch, Fight Gym) | 0 |

**Coder 2 first:** the ammo pool + clip item and the end of endless reloads (`Fight.cs:22-35` refills from nothing today), then the pistol knobs, then the bash. The hand-craft entry waits for C4's inventory; until then a debug key gives clips in the Fight Gym.

**Bot check (new M1-A, ammo):**
- The bot crafts clips when it has < 6, and loads turrets.
- Pass: the bot never hits 0 rounds in raid 1 in ≥ 5 of 7 runs.
- Ammo share of iron is 15-30% at 0:30, 1:00 and 1:45.
- Melee kills ≤ 10% of kills (it's a safety net, not the main weapon).

---

## 6. E3h: the Swarmling (fodder)
**What the player feels:** everything you hit pops, and there are still 40 of them. You keep moving, and the wrench is suddenly great.

**Rules:**
- hp **1** (one pistol shot, one bash). Speed **6.5** (just under your sprint). Size ~0.7 m.
- Bite: **5** damage every 0.8 s at 1.2 m reach. Eight on you = 50/s, so you're down in about 2 s if you stand still.
- **Target:** the nearest player within 20 m; otherwise the nearest building (2 damage/s each). They don't steal ore (the Siphon stays the thief).
- They come in **packs of 16-40** that pour out of the smoke front together, as one group in E3a's count.
- Bodies drop and fade after 4 s; dust and sound carry the mass (Art/Sound, later).
- **Points:** 0.25 each, so a pack of 24 = 6 points.
- **Share:** from raid 2, 20% of a raid's points (≈ 40-60 Swarmlings at 1:00).
- **Raid 1:** see Q2.

**Knobs:** `swarm_hp` 1, `swarm_speed` 6.5, `swarm_bite` 5, `swarm_bite_s` 0.8, `swarm_reach_m` 1.2, `swarm_aggro_m` 20, `swarm_bld_dps` 2, `swarm_pack_min`/`_max` 16/40, `swarm_points` 0.25, `swarm_share` 0.2, `swarm_max_alive` **60** (raise to 150+ only if the spike holds 60 fps), `first_raid_swarmlings` 16 (0 if Q2 = no), `swarm_body_fade_s` 4.

**Coder 2 first:** the swarm tech spike in the Fight Gym F3 (300 at 60 fps on the director's PC, playtest plan). Build the Swarmling **as plain sim data** from the start (one flow field, no Animator, VAT stand-ins) so it doesn't get built twice. Use the poly-test stand-in models.

**Bot check:**
- F3: the fps meter at 50 / 100 / 300.
- M1-F: deaths caused by Swarmlings ≤ 40% of all downs.
- Swarmling time to kill ≤ 0.2 s per target at ≤ 12 m.
- A pack of 24 is cleared in 8-15 s by the gun + bash bot.

---

## 7. E3e: the Caller
**What the player feels:** a glowing raider plants itself at the edge of your base and starts a rising howl. You drop everything and go and kill it. If you do, the next raid is smaller; if you don't, it's bigger, and some come right now.

**Rules:**
- **Body:** ~2 m, hp **12** (no plate), speed **3**. It walks with a group but **avoids the player** (it keeps 10 m away if it can).
- **Where it plants:** 12 m outside the outermost building or wall, and **at least 2 m beyond any turret's range**. So turrets don't solve it: you have to go out.
- **The call:** **6 s** of a clear glow + a rising sound tell. While calling it can't move and takes ×1.5 damage.
- **Killed during the call (or before):** the next raid is **−10%** points.
- **Call finished:**
  - the next raid is **+25%** points (stacks to at most +50%);
  - **a pack of 12 Swarmlings comes now** from the nearest front point;
  - then the Caller walks back into the front and can call once more after 30 s.
- **When:** none in raid 1. One per raid from raid 2 (~18 min); two from 1:00 (two fronts or points ≥ 60).
- Points: 4.

**Knobs:** `caller_hp` 12, `caller_speed` 3, `caller_keepaway_m` 10, `caller_plant_out_m` 12, `caller_turret_clear_m` 2, `caller_call_s` 6, `caller_call_dmg_mult` 1.5, `caller_kill_next_mult` 0.9, `caller_done_next_mult` 1.25, `caller_bonus_cap` 1.5, `caller_now_swarm` 12, `caller_recall_s` 30, `caller_from_raid` 2, `caller_two_after_min` 60, `caller_points` 4.

**Coder 2 first:** in the Fight Gym F2 (the raider pen), with a grey stand-in: plant → call → result, with telemetry `caller_plant`, `caller_call_done`, `caller_killed` (time into the call). Then add it to the raid builder.

**Bot check:** the bot's rule is "a Caller calling within 40 m becomes the top target". Pass: the bot kills ≥ 60% of Callers before the call ends. A no-chase bot shows the next raid's points up +25%. Median time into the call at the kill is 3-5 s (if it's < 2 s, it's too easy).

---

## 8. E3f: the ranged raider
**What the player feels:** shells start landing from out of reach and chewing your turrets. You can't stand still. You run at it, it can't get away, and it pops.

**Rules:**
- **Body:** ~2.5 m, hp **15**, speed **1.5** (very slow). It plants for 1 s before each shot.
- **Range 35 m** (outranges the pistol's 25 m and the turret's 18 m). Minimum range 8 m: inside that it can't fire and tries to back off at 1.5 m/s, so you catch it easily.
- **The shell:** a lobbed arc, 1.2 s flight. A **red ground ring shows 1.0 s before impact** (the tell). 30 damage to the player within 2.5 m; 15 to buildings (a wall tile at 60 hp takes 4 shells). It fires every 4 s.
- **Targets:** the player if within range and in sight, otherwise the nearest turret, otherwise the nearest building.
- **When:** from the first raid after the Gun turret research is done (~25 min), one per raid; two from 1:15.
- Points: 5.

**Knobs:** `ranged_hp` 15, `ranged_speed` 1.5, `ranged_range_m` 35, `ranged_min_m` 8, `ranged_plant_s` 1, `ranged_every_s` 4, `ranged_flight_s` 1.2, `ranged_tell_s` 1.0, `ranged_dmg` 30, `ranged_bld_dmg` 15, `ranged_splash_m` 2.5, `ranged_after_turret` 1, `ranged_two_after_min` 75, `ranged_points` 5.

**Coder 2 first:** in the F2 pen with a stand-in: range, plant, shell + ground ring, min-range back-off. Telemetry `ranged_shot` (target kind, hit or miss), `ranged_killed` (distance the player ran).

**Bot check:** shells hitting the player ≤ 25% (the ring is dodgeable). Turret losses to ranged raiders 0-1 per raid while the bot chases them. Time from first shell to kill is 10-25 s.

---

## 9. The turret (Locked turrets-in-m1; numbers PROPOSED)
**What the player feels:** a turret holds a corner while you're somewhere else, and you like hearing it work. But it eats clips, it can't reach Callers or ranged raiders, and it plinks off a Knocker's plate. So you're still the main gun.

**Rules:**
- **Building:** the 11th M1 kind. 2×2, **needs heat to place** (Locked heat = build area: "future turrets need heat"), no power.
- **Cost (LOCKED 12-05, Factorio):** **10 gear + 10 copper bar + 20 iron bar** (50 bars), 8 s by hand. Was 10 iron bar + 4 gear + 5 copper bar. See `reports/explore/Systems - Smelter phase 2 keys and recipes v01.md`.
- **Unlocked by the research Gun turrets:** column 1, needs Better inserters (Labs is cut). Cost **20 Plug** (LOCKED, §15), spent per unit in a Lab. You can reach it at about 18-25 min, so **raid 1 (12 min) is gun only** and turrets arrive around raid 2-3.
- **Ammo:** holds up to **10 clips** (100 rounds). You fill it by hand (the held-item click from C4/D3: hold clips + click = put them in) or with an Inserter from a belt or chest. An empty turret shows an "empty" state (UI).
- **Fire:**
  - 4 shots/s, damage 1 (the same rounds; Hard rounds ×1.5);
  - range **18 m** (less than your 25);
  - turns 180°/s, 90% accuracy.
- **Target order:** a raider hitting a building → the nearest → Swarmlings last when anything else is in range (so it doesn't waste the mag on fodder).
- **hp 60** (like a wall tile). Raiders treat it as a building, and the Knocker goes for it first.
- **Why it helps but doesn't replace you:**
  - it drains: one turret in a full raid uses ~6-12 clips (6-12 iron bars at the locked 1 bar → 1 clip);
  - it can't reach Callers (§7) or ranged raiders (§8);
  - a Knocker's front plate cuts it to ×0.25.
- **No count cap** (Factorio has none); cost + ammo is the limit.
- **Bot target:** 3-6 turrets by 1:45.
- **Far raids (phase 3, World rule 1):** turret count and ammo count into the dice roll. Nothing to build now.

**Knobs:** `turret_rate` 4, `turret_dmg` 1, `turret_range_m` 18, `turret_turn_dps` 180, `turret_acc` 0.9, `turret_hp` 60, `turret_clips_max` 10, `turret_cost` "Gear*10 CopperBar*10 IronBar*20", `turret_size` 2; techs.csv row `turrets,Gun turrets,1,6,inserters,Plug*20,0,…` (unit time per the keys note).

**Who builds it:** the building half (placement, cost, sim entity, inserter feed) touches shared factory files, so that's **Coder 1** (split rule). The firing half (targets, shots, ammo use) is **Coder 2**. The Lead decides (Q4). It needs a grey box from the LD/Art (rule 17); until then a logged PLACEHOLDER box.

**Bot check (M1-S + F4 raid replay):**
- Turret kills = **25-45%** of all kills from 0:45. Over 60% means turrets replace you, so lower `turret_rate` first.
- The player gun is still ≥ 40% of kills.
- Turrets lost per raid 0-1 (defended).
- Ammo share of iron is in band (§5.2).

---

## 10. Gun and ammo upgrades (M1 research)
| Research (working name) | Column / needs | Cost | What |
|---|---|---|---|
| **Repeater** | col 1, needs Gun turrets | Gear 15, IronBar 40, CopperBar 25; 180 s | A second gun: **today's gun** (10/s, mag 30, reload 1.8 s, 2°). Same clips |
| **Hard rounds** | col 2, needs Repeater | Gear 20, IronBar 50, CopperBar 30; 240 s | New recipe: 2 clips + 1 copper bar → 2 hard clips. **×1.5 damage** (a grown Siphon takes 6 shots, not 8). Turrets take them too |

- **When they land:** reachable at ~35-50 min and ~60-80 min. They fit evolution: grown raiders start at points 34+, and most are grown by ~1:20.
- The gun you hold is a hotbar item, so you swap freely. The Repeater burns clips 1.7× faster, a fair trade.
- **Knobs:** `gun_rep_*` = today's `fight_*` gun values; `hard_dmg_mult` 1.5; `hard_cost` "Clip*2 CopperBar*1".
- **Coder 2:** gun data as two rows (pistol / Repeater), one ammo-kind flag. The 2 tech rows go in techs.csv (Coder 1's shared file, via the Lead).

**Bot check:** the upgrade check in §4, plus that both researches are done by 1:30 in the good-player bot.

---

## 11. Bot suite changes (for PC1, after the Coder builds)
| Run | New pass marks |
|---|---|
| M1-R | 80% of a raid on the field within 40 s; no wave holds/shrinks; raid 1 at 11-13 min |
| M1-F | Raid 1 ≤ 2 downs in 7, 90-150 s long; then 0.15-0.35 downs/raid; time to kill per kind (§4); Swarmling ≤ 40% of downs |
| **M1-A (new)** | No 0-round moment in raid 1 in ≥ 5/7; ammo 15-30% of iron; melee ≤ 10% of kills |
| M1-S | Turrets 25-45% of kills from 0:45, player ≥ 40%; Callers killed ≥ 60%; ranged hits on the player ≤ 25%; upgrades done by 1:30; the no-upgrade bot ≥ 1.5× downs after 1:15 |
| F3 (Fight Gym) | fps at 50 / 100 / 300 Swarmlings |

**Bot logic the Coder adds:** craft clips at < 6 (by hand before Automation, then from an Assembler chest); place 1 turret per front side and keep it filled; top targets in order Caller (calling) → ranged raider within 40 m → whatever is closest; bash when ≥ 2 Swarmlings within 2 m; dodge the ranged ground ring. Without these the numbers read worse than a player.

## 12. Build order for Coder 2 (proposal)
1. E3a/b/c knobs + ladder B on (an afternoon). The first bot baseline on the harder raids.
2. Ammo pool + pistol + start clips + the bash (ends endless ammo).
3. The swarm spike → the Swarmling as sim data.
4. Caller. 5. Ranged raider. 6. Turret firing (+ Coder 1's building half).
7. Grown kinds (evolution). 8. Repeater + Hard rounds.
Steps 4-5 can swap. Each is played in the Fight Gym and rated (1-5) before it joins raids.

## 13. Superseded values
| Item | Old (file) | New |
|---|---|---|
| `first_raid_by_min` | 10 (my M1 pack §2) | **12** (director 12-04) |
| Raid 1 makeup | 10 Siphons + 3 Glowplugs, 6 groups, ×0.75 (M1 pack, LOCKED build order) | 24 + 5 (+16 Swarmlings, Q2), 2 groups, ×1 (director's E3 yes) |
| Wave hold at Strain 80 | sys-pressure shape B | off (E3b) |
| Siphon hp / speed | 3 / 5 (sys-fight-numbers-v1, ladder B) | 4 / 6 (E3c) |
| "Hp and speed never scale over time" | M1 pack §4 | grown kinds by evolution (§4, if A) |
| Points curve 16 → 44-52 | M1 pack §2 | ×1.8: 34 → 80-95 |
| Siphon TTK ≤ 0.5 s | ladder v1 L1 band | ≤ 0.8 s with the pistol |
| Endless ammo | `Fight.cs:22-35` | the clip pool |

## 14. Questions for the director (through the Lead), ★ = Systems' pick
1. **Evolution (E3d):** A grown kinds ★ / B hidden hp creep / C mix only.
2. **Swarmlings in raid 1:** yes, a pack of 16 with group 2 (45 raiders, the plan's 40-60 peak) ★ / no, from raid 2.
3. **Ammo price:** 1 iron bar → 2 clips ★ (ammo ~15-30% of iron) / → 1 clip (ammo hurts, ~35-70% of iron).
4. **Turret timing:** research at ~18-25 min, raid 1 gun-only ★ / a turret from the start (raid 1 is easier).
5. **Hand crafting:** clips (and the turret) made from a small "make" list in the inventory window (C4 adds it) ★ / no hand craft: start with 20 clips, then Assemblers only.

## 15. Hard-mindset re-check (2026-12-05 14:55, PROPOSED)
The director: "a hard survival game; start from hard, the playtest softens".
- **Already locked:** clips are now **1 bar → 1 clip** (DIRECTOR).
- **Soft spots in v01, with the hard start ★:**

| # | v01 (soft) | Hard start ★ | Knob |
|---|---|---|---|
| 1 | Raid 1 bot check: ≤ 2 downs in 7 runs | **0.5-1 down per raid 1** (about one run in two goes down); raids 2-6: 0.3-0.6 | bot target |
| 2 | Start with 10 clips (Factorio's 10 mags) | **5 clips**: raid 1 needs ~18 crafted (~18 iron bars, ~21-28% of the iron by 12 min) | `start_clips` 5, `tut_make_clips` 15 |
| 3 | A down keeps all your clips | **A down drops half your clips** in a pickable pile (with the ore) | `down_clip_drop` 0.5 |
| 4 | Siphon 6 m/s vs sprint 6.75: you can outrun it | **Siphon 6.5**: you barely gain. **Swarmling 7.0**: faster than you, so you must turn and fight | `fight_siphon_speed` 6.5, `swarm_speed` 7.0 |
| 5 | The wrench: dmg 2 (a Siphon in 2 bashes) | **dmg 1**: a Siphon takes 4 bashes. The wrench is a last resort; it still kills Swarmlings in 1 | `melee_dmg` 1 |
| 6 | Killing the Caller: next raid −10% | **Kill = no change; a finished call = +25% and 12 Swarmlings now.** Killing it stops a loss; it doesn't earn a gift | `caller_kill_next_mult` 1.0 |
| 7 | Gun turrets at 10 Plug (~15 min) | **20 Plug**: ~20-25 min, so raid 1 and usually raid 2 are gun only | techs row |
| 8 | Evolution starts at 34 raid points, grown share up to 0.5 | **Starts at 25, up to 0.7**: grown raiders from raid 2-3 | `evo_points_start` 25, `evo_grown_share_max` 0.7 |
| 9 | Raids come at least every 10 min | **8 min** (the smelter spec's Noise cap) | `smelt_raid_max_gap_min` 8 |
| 10 | Raid 1 = 24 Siphons + 5 Glowplugs, Swarmlings optional | **+ the 16-Swarmling pack in raid 1** (Q2 yes): 162 hits, ~260 rounds | `first_raid_swarm` 16 |

- **Kept, already hard:** no hold or shrink on waves (E3b), full Glowplug damage in raid 1, the shell's 1 s tell, and the turret not reaching Callers or ranged raiders.
- **Engine side (the link):** a melt now loses the whole hot load and locks the revs for 45 s, so a raid during a red push is the worst moment. That's on purpose.
- **Watch in playtest:** #2 + #3 together can spiral (down → fewer clips → down). If bot raid-1 downs go over 1.2 on average, soften #3 first.

## World rules check
- **Rule 1 (far raids = dice):** turrets and ammo count in the dice later; nothing now. Pass.
- **Rule 2 (Strain per player; down = every player near the base down):** E3b keeps Strain as a per-player measure; Callers and evolution read raid points, not Strain. Pass.
- **Rule 5 (rebuild freeze):** raiders are frozen with the engine zone; Callers and shells pause too. Pass.
- **Co-op ready:** craft, load turret and bash are commands; clips are per player; Swarmlings are planned as sim data. Pass.
- **Rules 3, 4 and 6:** n/a.
