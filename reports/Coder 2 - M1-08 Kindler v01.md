# Coder 2 - M1-08 Kindler v01

M1-08: the Glowplug becomes the Kindler, the Siphon becomes a thief, and the cling sets `EngineCore.Clings` (the COLD timer runs ×4). It follows Locked row 2026-12-06 `lead-enemy-attacks-v01`. Branch `coder2/m1-08`, based on main ae69351f.

## The Kindler (Raider.cs HunterTick, Gleaner.cs view)
- **Lock-on → crouch → leap.** It takes the pounce turn (the existing token, flank dash and circling), the fins and head glow (lock-on), it crouches for **0.6 s** (`fight_kindler_crouch_s`, the lock's number), then leaps in a straight line.
- **A roll dodges the leap.** The roll is the Engineer's Space dash. For `fight_kindler_roll_s` (0.25 s) after a dash starts, the leap passes through.
- **It clings.** A landed leap does `fight_kindler_leap_dmg` (8), then it rides the Master's back. It drains `fight_kindler_drain_hp_s` (3 hp/s, landing in 1.5 hp chunks) and its fins open wide.
- **Shaken off by a roll or a hit.**
  - A dash while it clings throws it off.
  - So does any hit: a shot from anyone, or the wrench. The wrench reaches a Kindler on your back even though it is outside the front arc.
  - It lands 1.5 m away, stunned 1.2 s (`fight_kindler_shake_m` / `fight_kindler_shaken_s`): the moment to shoot it.
  - Then it hunts again.
- **It clings to the Engine** in two cases:
  - when the Master is down;
  - when it has had no pounce turn for `fight_kindler_engine_after_s` (12 s; 0 = only when the Master is down).
  - It walks to the Engine's nearest wall and clings. It stays until knocked off (a shot or the wrench), even after the Master gets up. When the raid ends (it flees), it lets go.
- **`EngineCore.Clings`** is set every sim step to the number of Kindlers clinging, to a player or to the Engine. A count from my step is cleared when no raiders are left. A value set by someone else, such as Coder 1's COLD test, is not overwritten when there are no raiders.
- **Size (grey box):** 3 m nose to tail, the body top at ~1 m (shoulder), two back fins whose tops stand at 1.5 m. Collider 1 × 1.2 × 3 m. While it rides the Master, their CharacterController ignores its collider. Without that, the overlap pushed the player along and off the map; found and fixed in Play.
- `fight_kindler_cling 0` brings back the old Glowplug pounce (25 damage + knock) unchanged.
- The GameObject is now named "Kindler", and the raid banner says "Kindlers". The code still uses `hunter`, and the telemetry keys stay `hunter_*`, so tools don't break. New telemetry: `kindler_cling` (on player/engine), `kindler_shaken` (by roll/hit/bash/time), `kindler_rolled`.

## The Siphon (thief)
- It **never hunts the Master** (`fight_siphon_thief 1`). E1 (shot → it turns on you), E2 (12 m aggro), biters and breach-player targeting are all off for Siphons. Knockers are unchanged.
- **Shoulders through.** A Master within 1.1 m in its path gets knocked aside (`fight_siphon_shoulder_knock` 5) and takes `fight_siphon_shoulder_dmg` 4. At most once per second.
- **Cornered with a full sack:** the Master is within 1.6 m and between it and home. It winds up and swings its claws **once** (`fight_siphon_hit`), backs off, then runs.
- Not done: "kneels 5 s at a running fire, rushes the coal". That is targeting (what a Siphon goes for) and needs a rule about which fire. The Siphon still goes for spills, chests, drills and the Engine as before.
- `fight_siphon_thief 0` brings back the old aggro.

## Knobs (appended, all PROPOSED for Systems to tune)
`fight_kindler_cling` 1, `fight_kindler_crouch_s` 0.6, `fight_kindler_leap_dmg` 8, `fight_kindler_drain_hp_s` 3, `fight_kindler_drain_tick` 1.5, `fight_kindler_roll_s` 0.25, `fight_kindler_shake_m` 1.5, `fight_kindler_shaken_s` 1.2, `fight_kindler_cling_max_s` 0 (off), `fight_kindler_cling_back_m` 1.3, `fight_kindler_cling_up_m` 0.7, `fight_kindler_engine_after_s` 12, `fight_siphon_thief` 1, `fight_siphon_shoulder_m` 1.1, `fight_siphon_shoulder_knock` 5, `fight_siphon_shoulder_dmg` 4, `fight_siphon_shoulder_cd_s` 1, `fight_siphon_corner_m` 1.6.
`hunter_pounce_tell_s` is no longer read (`fight_kindler_crouch_s` replaces it).

## Sounds (import list M1, mine: gun + Kindler)
Copied into `Resources/Sfx_engine/`, played by the new `FightSfx.cs`. The shared Sfx.cs is untouched; the old sounds stay as the fallback.
- **Gun B:**
  - `gun_b_shot_01..03` at 0.40, never the same twice in a row, 3D at the muzzle.
  - `gun_b_shot_low_01..03` for the **last 5 rounds** of the magazine. The list says "26-30 of 30", but the magazine is 45 here (`clip_rounds`).
  - `gun_b_empty` at 0.25 when the last round leaves. The empty magazine starts the reload at once, so the trigger never meets an empty magazine.
- **Kindler:**
  - `glowplug_tell_v2` at 0.50, with `glowplug_tell_b_v2` for a second tell within 0.35 s. The tell starts 0.1 s into the 0.6 s crouch, so its 0.5 s dodge click lands on the leap.
  - `glowplug_pounce` at 0.63 on the leap.
  - `kindler_death_b` at 0.40, 3D, on death.
- Not done: `Sfx.Die` by kind for Siphon/Knocker (shared Sfx.cs), and the Knocker tell path. Coder 1's or ask.

## Lines touched outside my files
None. Fight.cs, Raider.cs and Gleaner.cs are mine; FightSfx.cs and KindlerTests.cs are new.

## Checks
- Tests: 80 pass, 0 fail, 1 skipped. New: `Editor/Tests/KindlerTests.cs` (5 tests):
  - the size (3 m, fins at 1.5 m);
  - an Engine cling counts in Clings and gives ColdDrain ×4, and a hit knocks it off into the stun;
  - the wrench knocks it off;
  - a dead clinger leaves no stale count;
  - the crouch is 0.6 s.
- Tutorial bot: PASS. Fight bot: FIGHT PASS (shots 40, hits 14).
- Play check (a Kindler spawned 7 m from the player):
  - it leapt and clung: hp 100 → 91 at 2.8 s (leap + drain), Clings 1;
  - a dash threw it off (rolled 1), and it re-clung;
  - a hit threw it off into the stun, and it re-clung;
  - with the player downed, it walked to the Engine's south wall and clung: Clings 1, ColdDrain ×4;
  - it stayed on the Engine after the player got up.
- **Bot 20 min, speed 8, seed 2**, new rules vs the old ones (`fight_kindler_cling=0 fight_siphon_thief=0`), on the same first raid (10 Siphons + 3 Kindlers + 40 Swarmlings):
  - new rules: RAID HELD, 12 of 13 killed, 1 Siphon escaped with 8 ore, 0 downs;
  - old rules: RAID LOST, 13 killed, 2 downs.
  - Telemetry, new rules: 2 clings (1 on the player, 1 on the Engine), both shaken off by hits.
    - The player cling lasted 0.05 s. The bot aims at the Kindler and its shot landed as the Kindler did.
    - The Engine cling lasted ~5 s of game time.
  - No shoulders or corner swings this run: the bot keeps its distance.
  - One run each, so it's a smoke check, not balance.
- Not checked by hand: how it looks and feels (fins, the rider pose, the sounds' timing).
