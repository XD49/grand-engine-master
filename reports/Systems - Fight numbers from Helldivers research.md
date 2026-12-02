# Systems: fight numbers from the Helldivers research (2026-12-02)

**Director:** we should be in the action, with close-range weapons. Enemies we can kill from far away are wrong, and enemies should be tough and hit hard. Copy the most normal enemy attack and health first, and research before coding.

**Picture for the card:** `ArtSource/Board/Fight/fight_ttk.png` (script `make_fight_ttk.py`).
- Left: time to kill against range, today vs proposed.
- Right: how many hits down you, today vs proposed.

## 1. What Helldivers 2 does (research)
Source: helldivers.wiki.gg, patch 1.007.203, read 2026-12-02. These are wiki values; the pages flag a few as possibly out of date.

**Starter guns**

| gun | damage per shot | fire rate | mag | reload | notes |
|---|---|---|---|---|---|
| Liberator (rifle) | 90 | 640 RPM (10.7/s) | 45 | 2–3 s | small spread |
| Defender (SMG) | 110 | 520 RPM | 45 | 2–2.8 s | wider spread, more falloff |
| Punisher (shotgun) | 9 pellets × 54 | 80 RPM | 16 shells | loaded one by one | |
| Diligence (marksman) | 165 | 350 RPM | | | the "long gun" |

Sources:
- https://helldivers.wiki.gg/wiki/AR-23_Liberator
- https://helldivers.wiki.gg/wiki/SMG-37_Defender
- https://helldivers.wiki.gg/wiki/SG-8_Punisher
- https://helldivers.wiki.gg/wiki/R-63_Diligence

**Falloff:** damage falls with bullet speed, down to 25% of full at long range. The wiki gives the formula with a "may be inaccurate" warning (https://helldivers.wiki.gg/wiki/Damage).

**The player**
- 125 hp, with no regeneration: you heal with stims.
- In medium armour, a basic bug's hit (35–40) downs you in **4 hits**. Light armour takes 3, heavy takes 5.
- Sources: https://helldivers.wiki.gg/wiki/Helldiver and https://helldivers.wiki.gg/wiki/Damage

**Basic enemies**

| enemy | health | hit | how it closes in | source |
|---|---|---|---|---|
| Scavenger (small bug) | 60 | 40 | rushes, strikes, backs off, comes again | https://helldivers.wiki.gg/wiki/Scavenger |
| Hunter | 130–160 | claw 35, pounce 35, tongue 30 + slow | flanks and pounces from **15–20 m** | https://helldivers.wiki.gg/wiki/Hunter |
| Warrior | 250–325, light armour | 55 | slow and direct, cuts you off | https://helldivers.wiki.gg/wiki/Warrior |
| Trooper (bot, for reference) | 125 | 35 per bullet, 5-round bursts | stays at range and backs off | https://helldivers.wiki.gg/wiki/Trooper |

Enemy speeds in m/s, melee swing rates and the Trooper's range were not on any page; these are unverified.

**Time to kill with the Liberator (body hits):** Scavenger 1 shot. Hunter 2 shots (0.1 s). Warrior 4–5 shots (0.3–0.4 s).

**Why the fights end up close**
- The bugs are melee, so the fight comes to you. Hunters jump the middle distance.
- Falloff and spread punish long shots.
- Ammo is limited (about 360 Liberator rounds before resupply), so you can't spray at range.
- Scavengers left alive call more bugs, so you have to deal with them.
- Bots are the exception: they fight at range.
- These points come from community guides, not the developers (e.g. https://www.gfinityesports.com/guides/helldivers-2-how-to-beat-terminids).

**The lesson:** each enemy dies fast, but it hurts you a lot. The danger is in the numbers and the closing speed, not in bullet-sponge health.

## 2. Our game today, and what is off
Values from Fight.cs:12–13, Gleaner.cs:38–39/130/375, and knobs.csv.

**The gun:** 5 shots/s, 1 damage per shot, a perfect straight ray to **35 m**, with no spread, no falloff and no ammo. You can kill anything at 35 m as fast as at 3 m.

**Enemies and player today**

| | health (shots) | its hit | hits to down the Driver |
|---|---|---|---|
| Siphon | 3 | bite 5 | **20** |
| Glowplug hunter | 8 | pounce 12, bite 6/s (pounce only 4 m) | 9 |
| Knocker | 12 | 15, charge 12 | 7 |

- The Driver has 100 hp and heals 8/s after 4 s.
- With `biter_every` 0, Siphons never attack the Driver.

**The verdict:** our time to kill is 2–4× slower than Helldivers, our enemies hit 4–5× softer, and there is no reason to get close. That is the opposite of what the director asked for.

## 3. Proposal, in our units
The aim: fights happen at **5–15 m**, a basic enemy dies in a **short burst**, and **3–4 hits** down you.

| knob | today | proposed | why (Helldivers reference) |
|---|---|---|---|
| `fight_fire_rate` | 5/s (const) | **10/s** | Liberator 10.7/s |
| `fight_gun_dmg` | 1 (const) | 1 | keep our unit: health is counted in shots |
| `fight_range_max` | 35 m (const) | **25 m** | no hits past this |
| `fight_falloff_from_m` | none | **12 m** | full damage up close |
| `fight_falloff_floor` | none | **0.25** at 25 m | the same 25% floor |
| `fight_spread_deg` | 0 | **2.0** (half-cone) | a Siphon is a sure hit up to ~10 m, about half the shots land at 15 m, and few land at 20 m |
| `fight_mag` / `fight_reload_s` | none | **30 / 1.8 s** | reloads break the stream; leave the spare ammo to the UI ammo work |
| `siphon_hp` | 3 | **3** | 3 shots = a 0.2 s burst |
| `siphon_hit` | 5 | **25** | 4 hits (Scavenger 40/125) |
| `siphon_swing_s` / `siphon_backoff_s` | 1.0 / none | **1.0 / 1.2** | strike, back off, come again |
| `siphon_aggro_m` | none (`biter_every` 0) | **8 m** | a Siphon within 8 m of the Driver turns and fights; further out it still steals |
| `siphon_speed` | 5 m/s | 5 | unchanged, it already rushes |
| `hunter_hp` | 8 | **6** | 0.5 s burst (Hunter ≈ 2.5× a Scavenger) |
| `hunter_pounce_dmg` | 12 | **25** | 4 hits |
| `hunter_bite_dps` | 6 | **20** (a claw of 12 every 0.6 s) | |
| `hunter_pounce_m` | 4 | **10** | Helldivers leaps 15–20 m; 10 suits our smaller yard |
| `hunter_leap_s` | 0.3 | **0.5** | a longer leap needs more air time to read |
| `hunter_speed` | 6 | 6 | unchanged |
| `knocker_hp` | 12 (const) | **12** | a 1.1 s burst (≈ Warrior) |
| `knocker_hit` | 15 (const) | **35** | 3 hits (Warrior 55/125) |
| `knocker_charge_hit` | 12 | **30** | |
| `knocker_speed` / charge | 2.4 / 4.8 | 2.4 / **6.0** | the charge closes the gap like a Warrior's cut-off |
| `fight_driver_hp` (DiverHp) | 100 | **100** | |
| `regen_delay` / `regen_rate` | 4 s / 8/s (knobs.csv:52–53; the code fallbacks of 7 / 4 in Fight.cs:17–18 are not used) | 4 s / 8/s | keep our regen in place of stims for now; check it after the first playtest |
| building damage (Siphon / Knocker) | 1/s / 5/s; `wall_hp` 60 | unchanged | this pass is about the player fight only |
| `nest_hp` | 45 (gun ×0.2) | unchanged | |
| `first_raid_hunter_dmg_mult` | 0.75 | 0.75 | keep the soft first raid |

**What the chart shows**
- Up close, kills are faster than today: Siphon 0.2 s vs 0.4, hunter 0.5 vs 1.4, Knocker 1.1 vs 2.2.
- At 15 m, kills take about as long as today.
- Past about 20 m, nothing dies, so the fight moves in to 5–15 m.
- The hits that down you drop from 20 / 9 / 7 to **4 / 4 / 3**.

**Code (Coder; most of these are consts today)**
1. Move the Fight.cs consts into knobs.
2. In `Shoot`: a random direction inside `fight_spread_deg`, the falloff scale on damage, and a cut at `fight_range_max`.
3. Add the mag and reload.
4. Move the Gleaner hit and health values into knobs.
5. Siphon: aggro within 8 m, then the strike / back-off / return loop.
6. Hunter: pounce at 10 m.
7. Knocker: charge speed 6.
8. The bot needs the same gun rules for its R-runs, and these numbers need a bot fight pass: downs per raid against the 1-per-4-raids target, then retune.

**Risks**
- The first raid (10 Siphons + 3 hunters) gets much more dangerous now that Siphons fight back. Check the first-raid downs with the bot before the director plays it. If it is too hard, set `siphon_aggro_m` to 5 first.
- Walls are 4 m and block shots (wall v3). With a 25 m cap, the player must step out from cover. That is the point, but it needs a playtest look.

## 4. Not in this pass
- A second weapon (Punisher-style shotgun, Diligence-style long gun) and ammo resupply. The UI ammo answers already cover the HUD side.
- Armour classes and stims. Our regen stands in for stims.
- Automaton-style ranged enemies: our raiders are all melee for now.
