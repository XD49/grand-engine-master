# Coder 2 - evolution A + ammo (Factorio numbers first)

Coder 2, Sat 5 Dec 2026. Branch `coder2/evo-ammo`, cut from main 9ee68380. **Not merged.** The sha is in the mail to the Lead. The spec is `reports/explore/Systems - Fight specs E3 ammo turrets v01.md` §4 and §5; the director's ammo numbers (Factorio) replace the spec's own.

## 1. Evolution A (grown raiders)
- **evo comes from raid points (shipping), set in `Fight.StartRaid`:** `evo = clamp((points - evo_points_start) / (evo_points_full - evo_points_start), 0, 1)`. It's logged per raid in the RAID line, plus `raid_evo` telemetry.
- **Share:** each raid Siphon and Glowplug spawns grown with chance `evo x evo_grown_share_max`. Knockers stay normal unless `grown_knocker` = 1.
- **Grown:** x1.2 size (collider too), a darker shell, x2 hp (spawns full), x1.25 on every hit it lands (strike, charge, pounce, claw). Same AI.
- **Knobs (defaults in code):** `evo_points_start` 34, `evo_points_full` 90, `evo_grown_share_max` 0.5, `grown_scale` 1.2, `grown_hp_mult` 2, `grown_hit_mult` 1.25, `grown_tint` 0.6, `grown_knocker` 0.
- **Checked:**
  - A grown Siphon has 6 hp, scale 1.20, and hits for 31.25 (a normal one hits for 25).
  - A forced 90-point raid gave evo 1.00 and 5 of 10 raiders grown.
  - **With today's raid sizes (14-15 points), evo is 0, so nobody is grown yet.** The spec's ladder B (x1.8 points) isn't on: that's the E3 raid-size knobs, which aren't approved yet.
- **Fight Gym F4:** a "Grown" toggle on the raider pen spawns grown raiders, so you can look at them.

## 2. Ammo (Factorio numbers)
- **Start:** pistol + 10 clips, one of them loaded. 1 clip = 10 rounds (`clip_rounds`, which is also the mag), so 100 rounds.
- **Reload (R, or when the mag empties)** takes the next clip from your stock. **No endless ammo.** A part-used mag goes back as loose rounds, so a reload never wastes rounds.
- **Craft:** **J** (a test key: there's no hand-craft path for a non-ore item until C4) takes **4 iron bars** off your stack, and the clip lands after **1 s**. Presses queue.
- **0 rounds and 0 clips:** the left click is the **wrench bash**.
  - 2 damage, 0.6 s swing, 2 m reach, 100° arc, up to 3 raiders and Swarmlings.
  - A 1.5 m shove; a Siphon is stunned 0.4 s.
  - A bashed Knocker gives its tell and charges, the same as when it's shot.
- **HUD:** `mag / rounds carried` (e.g. `10 / 90`), `+n` while clips craft, and `WRENCH (J: clip)` when dry. It's a plain counter; there's no inventory UI.
- **Knobs (defaults in code):** `clip_rounds` 10, `start_clips` 10, `clip_iron_bars` 4, `clip_craft_s` 1, `clip_per_craft` 1, `ammo_endless` 0, `bash_dmg` 2, `bash_s` 0.6, `bash_reach_m` 2, `bash_arc_deg` 100, `bash_max` 3, `bash_push_m` 1.5, `bash_stun_s` 0.4.
- **Fight Gym F4:** "+10 clips" button; the Endless ammo toggle still works.
- **Checked:**
  - Start 10 / 90.
  - Reload at 3 left gives 10 in the mag, 8 clips and 3 loose.
  - With 9 bars, two clips queue and the third is refused; 2 clips land in about 2 s and 1 bar is left.
  - The bash takes a Siphon from 3 hp to 1 hp with a 1.6 m shove, and the Knocker starts its tell.

## 3. Checks (sha in the mail)
| Check | Result |
|---|---|
| Edit-mode tests | 49 passed, 1 skipped |
| Tutorial | PASS: done=True, steps in order, belt/drill/inserter/lab/wall True |
| bot20, ammo as built | **NOT golden: raid 1 LOST** (7 of 13 killed, 34 ore lost, 1 down, 9 ships). The bot fired its 100 rounds, then had nothing: BotPlayer doesn't craft clips. |
| bot20, `ammo_endless=1` | golden: 12 ships, 0 flameouts, 0 meltdowns, 0 place fails, raid held 13/13 |

**The golden failure is the bot, not the fight.** The bot needs about 190 shots for raid 1 (about 19-20 clips), so it has to craft about 10 clips (40 iron bars) before the raid. `Fight.QueueClip()` is the call. The bot's craft rule (spec §5: "the bot crafts clips when it has < 6") belongs in BotPlayer, which is Coder 1's file.

## 4. For the director (the numbers)
**At 4 iron bars a clip, raid 1 costs about 40 iron bars in ammo.** The bot forges about 100-130 bars in 20 min, half of them iron. That's roughly 60-80% of the iron to that point, against the spec's target of 15-30% (the spec's 1 bar gives 2 clips). As he said, it's Factorio first, tune in playtest. `clip_iron_bars` is the knob.

## Not done / notes
- **V for the bash (spec) clashes with V = Vent.** The bash is on the left click when dry, the spec's other trigger, and there's no key for it.
- **No new knobs.csv rows:** they aren't fight_* names, so the defaults are in code. I'll add rows when the director tunes.
- **The tutorial step "make 10 clips" (spec step 13) isn't built:** that's the tutorial, which isn't my file.
- **Not played by a human.**

## Files
`Fight.cs`, `Raider.cs`, `Gleaner.cs`, `HudFight.cs`, `FightGym.cs` (all mine). No shared files.

## Update 12-05 14:15: 1 iron bar = 1 clip
The director picked **1 iron bar -> 1 clip**. `clip_iron_bars` is now 1 (code default and knobs.csv). Raid 1's ~10 extra clips now cost about 10 iron bars, roughly 15-20% of the iron to that point, inside the spec's 15-30%.
